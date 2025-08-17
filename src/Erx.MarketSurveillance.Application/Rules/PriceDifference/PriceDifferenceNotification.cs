using System;
using System.Collections.Generic;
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
using Serilog;

namespace Erx.MarketSurveillance.Application.Rules.PriceDifference
{
    internal class PriceDifferenceNotification : INotificationHandler<TradeNotification>
    {
        private readonly ILogger _logger;
        private readonly ICache _cache;
        private readonly ICalculator _calculator;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceRepository<MarketPriceDifference> _repository;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly PriceDifferenceOptions _options;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public PriceDifferenceNotification(
            ILogger logger,
            ICache cache,
            ICalculator calculator,
            IOptions<PriceDifferenceOptions> options,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMarketSurveillanceRepository<MarketPriceDifference> repository,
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

        public async Task Handle(TradeNotification request, CancellationToken cancellationToken)
        {
            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var key = $"{nameof(PriceDifferenceNotification)}_{request.Side}_{request.InstrumentId}";
                var previousTrade = await _cache.GetRecordAsync<TradeNotification>(key);
                if (previousTrade is null)
                {
                    await _cache.SetRecordAsync(key, request);
                    return;
                }

                if (previousTrade.Price == request.Price) return;

                var percentageDifference = _calculator.PercentageDifference(previousTrade.Price, request.Price);
                if (Math.Abs(percentageDifference) < _options.PriceDifferencePercentage)
                {
                    await _cache.SetRecordAsync(key, request);
                    return;
                }

                // send notification
                await SendNotificationAsync(previousTrade, request, percentageDifference);

                // save to db
                await _repository.CreateEntityAsync(cancellationToken, new MarketPriceDifference
                {
                    Id = request.OrderId.ToString(),
                    CurrentTrade = _mapper.Map<TradeDetail>(request),
                    PreviousTrade = _mapper.Map<TradeDetail>(previousTrade),
                    CreateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp),
                    PercentageDifference = percentageDifference,
                    ThresholdPercentageDifference = _options.PriceDifferencePercentage,
                    ThresholdTimespan = _options.Timespan
                });

                await _cache.SetRecordAsync(key, request);
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task SendNotificationAsync(TradeNotification previousTrade, TradeNotification currentTrade, decimal percentage)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Price Difference",
                Headers = new List<string>
                {
                    "Trade Time",
                    "Trade ID",
                    "Previous",
                    "Recent",
                    "Threshold %",
                    "Diff %",
                    "Instrument",
                    "Account",
                    "Side"
                },
                Data = new List<List<string>>
                {
                    new()
                    {
                        _dateTimeProvider.ConvertTimestampToThaiDateTime(currentTrade.Timestamp).ToString("yyyy-MM-dd HH:mm:ss"),
                        currentTrade.TradeId.ToString(),
                        previousTrade.Price.ToString("F8"),
                        currentTrade.Price.ToString("F8"),
                        _options.PriceDifferencePercentage.ToString("P"),
                        percentage.ToString("P"),
                        currentTrade.InstrumentId.ToString(),
                        currentTrade.AccountId.ToString(),
                        currentTrade.Side.ToString()
                    }
                },
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
