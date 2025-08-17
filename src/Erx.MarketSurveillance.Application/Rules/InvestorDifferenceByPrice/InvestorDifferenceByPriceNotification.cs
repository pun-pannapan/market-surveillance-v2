using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.InvestorDifferenceByPrice
{
    internal class InvestorDifferenceByPriceNotificationHandler : INotificationHandler<OrderNotification>
    {
        private readonly ILogger _logger;
        private readonly ICache _cache;
        private readonly ICalculator _calculator;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorDifferenceByPrice> _repository;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly InvestorDifferenceByPriceOptions _options;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public InvestorDifferenceByPriceNotificationHandler(
            ILogger logger,
            ICache cache,
            ICalculator calculator,
            IOptions<InvestorDifferenceByPriceOptions> options,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMarketSurveillanceRepository<Domain.Models.InvestorDifferenceByPrice> repository,
            IMapper mapper,
            IDateTimeProvider dateTimeProvider)
        {
            _logger = logger;
            _cache = cache;
            _calculator = calculator;
            _configuration = configuration;
            _emailService = emailService;
            _repository = repository;
            _mapper = mapper;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task Handle(OrderNotification request, CancellationToken cancellationToken)
        {
            if (request.StateChangedReason != ChangeReason.NewInputAccepted ||
                request.OrderType != OrderType.Limit ||
                request.LimitPrice == 0) return;

            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var timestamp = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp).AddMinutes(-_options.Timespan);
                var key = $"{nameof(InvestorDifferenceByPriceNotificationHandler)}_{request.AccountId}_{request.Side}_{request.InstrumentId}";
                var orders = await _cache.GetRecordAsync<List<OrderNotification>>(key) ?? new List<OrderNotification>();
                if (orders.Any(e => e.OrderId == request.OrderId)) return;
                orders.Add(request);
                orders = (from t in orders
                          let dt = _dateTimeProvider.ConvertTimestampToUtcDateTime(t.Timestamp)
                          orderby t.Timestamp
                          where dt >= timestamp
                          select t).OrderBy(e => e.Timestamp).ToList();

                await _cache.SetRecordAsync(key, orders, TimeSpan.FromMinutes(_options.Timespan));
                var firstOrder = orders.FirstOrDefault();
                if (firstOrder is null) return;

                var differencePercentage = _calculator.PercentageDifference(firstOrder.LimitPrice, request.LimitPrice);
                if (orders.Count < _options.Frequency || Math.Abs(differencePercentage) < _options.PriceDifferencePercentage) return;

                // send notification
                var body = $"Account ID: {request.AccountId} " +
                           $"First Order: {firstOrder.LimitPrice:F8} " +
                           $"Side: {request.Side} " +
                           $"Price: {request.LimitPrice:F8} " +
                           $"Threshold ThresholdFrequency: {_options.Frequency} " +
                           $"Threshold Percentage: {_options.PriceDifferencePercentage:P} " +
                           $"Percentage Difference: {differencePercentage:P}";
                await SendNotificationAsync(orders, body);

                // save to db
                var data = orders
                    .Select(e => new Domain.Models.InvestorDifferenceByPrice
                    {
                        Id = e.OrderId.ToString(),
                        ReportDate = _dateTimeProvider.ConvertTimestampToUtcDateTime(e.Timestamp).ToString("yyyy-MM-dd"),
                        CreateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(e.Timestamp),
                        DifferencePercentage = _calculator.PercentageDifference(firstOrder.LimitPrice, e.LimitPrice),
                        OrderDetail = _mapper.Map<OrderDetail>(e),
                        OrderCompare = _mapper.Map<OrderDetail>(firstOrder),
                        Side = e.Side,
                        ThresholdFrequency = _options.Frequency,
                        ThresholdPercentage = _options.PriceDifferencePercentage,
                        ThresholdTimespan = _options.Timespan
                    })
                    .ToArray();
                await _repository.UpdateEntityAsync(cancellationToken, data);
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task SendNotificationAsync(List<OrderNotification> orders, string body)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Investor Difference By Price",
                Body = body,
                Headers = new List<string>
                {
                    "Order ID",
                    "Order Time",
                    "Account ID",
                    "Instrument",
                    "Side",
                    "Price"
                },
                Data = (
                    from o in orders
                    select new List<string>
                    {
                        o.OrderId.ToString(),
                        _dateTimeProvider.ConvertTimestampToThaiDateTime(o.Timestamp).ToString("yyyy-MM-dd HH:mm:ss"),
                        o.AccountId.ToString(),
                        o.InstrumentId.ToString(),
                        o.Side.ToString(),
                        o.LimitPrice.ToString("F8")
                    }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
