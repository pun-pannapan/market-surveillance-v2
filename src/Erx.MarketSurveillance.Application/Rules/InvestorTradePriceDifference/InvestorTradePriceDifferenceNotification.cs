using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;

namespace Erx.MarketSurveillance.Application.Rules.InvestorTradePriceDifference
{
    internal class InvestorTradePriceDifferenceNotification : INotificationHandler<TradeNotification>
    {
        private readonly ICache _cache;
        private readonly ICalculator _calculator;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorTradePriceDifference> _repository;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly InvestorTradePriceDifferenceOptions _options;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public InvestorTradePriceDifferenceNotification(
            ICache cache,
            ICalculator calculator,
            IOptions<InvestorTradePriceDifferenceOptions> options,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMarketSurveillanceRepository<Domain.Models.InvestorTradePriceDifference> repository,
            IMapper mapper,
            IDateTimeProvider dateTimeProvider)
        {
            _cache = cache;
            _calculator = calculator;
            _configuration = configuration;
            _emailService = emailService;
            _repository = repository;
            _mapper = mapper;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task Handle(TradeNotification request, CancellationToken cancellationToken)
        {
            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var timestamp = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp).AddMinutes(-_options.Timespan);
                var key = $"{nameof(InvestorTradePriceDifferenceNotification)}_" +
                          $"{request.AccountId}_" +
                          $"{request.InstrumentId}_" +
                          $"{request.Side}";
                var trades = await _cache.GetRecordAsync<List<TradeNotification>>(key) ?? new List<TradeNotification>();
                if (trades.Any(e => e.OrderId == request.OrderId)) return;
                trades.Add(request);
                trades = (from t in trades
                          let dt = _dateTimeProvider.ConvertTimestampToUtcDateTime(t.Timestamp)
                          orderby t.Timestamp
                          where dt >= timestamp
                          select t).OrderBy(e => e.Timestamp).ToList();
                await _cache.SetRecordAsync(key, trades, TimeSpan.FromMinutes(_options.Timespan));
                var first = trades.FirstOrDefault();
                if (trades.Count < 2 || first is null) return;

                var percentageDifference = _calculator.PercentageDifference(first.Price, request.Price);
                if (trades.Count < _options.Frequency ||
                    Math.Abs(percentageDifference) < _options.PriceDifferencePercentage) return;

                // send notification
                var body = $"Account Id: {request.AccountId} " +
                           $"First Trade: {first.Price:F8} " +
                           $"Recent Trade: {request.Price:F8} " +
                           $"Threshold ThresholdFrequency: {_options.Frequency} " +
                           $"Threshold Percentage: {_options.PriceDifferencePercentage:P} " +
                           $"Percentage Difference: {percentageDifference:P} ";
                await SendNotificationAsync(trades, body);

                // save to db
                var data = trades
                    .Select(e => new Domain.Models.InvestorTradePriceDifference
                    {
                        Id = e.TradeId.ToString(),
                        ReportDate = _dateTimeProvider.ConvertTimestampToThaiDateTime(e.Timestamp).ToString("yyyy-MM-dd"),
                        DifferentPercentage = _calculator.PercentageDifference(first.Price, e.Price),
                        ThresholdFrequency = _options.Frequency,
                        ThresholdPercentage = _options.PriceDifferencePercentage,
                        TradeCompare = _mapper.Map<TradeDetail>(first),
                        TradeDetail = _mapper.Map<TradeDetail>(e),
                        CreateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(e.Timestamp)
                    })
                    .ToArray();
                await _repository.UpdateEntityAsync(cancellationToken, data);
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task SendNotificationAsync(IReadOnlyCollection<TradeNotification> orders, string body)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            var first = orders.FirstOrDefault();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Investor Trade Price Difference",
                Body = body,
                Headers = new List<string>
                {
                    "Trade Time",
                    "Trade ID",
                    "Instrument",
                    "Side",
                    "Price",
                    "% Diff"
                },
                Data = (
                    from o in orders
                    let time = _dateTimeProvider.ConvertTimestampToThaiDateTime(o.Timestamp)
                    let pd = _calculator.PercentageDifference(first!.Price, o.Price)
                    select new List<string>
                    {
                        time.ToString("yyyy-MM-dd HH:mm:ss"),
                        o.TradeId.ToString(),
                        o.InstrumentId.ToString(),
                        o.Side.ToString(),
                        o.Price.ToString("F8"),
                        pd.ToString("P")
                    }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
