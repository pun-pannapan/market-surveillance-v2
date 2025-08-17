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
using Serilog;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSplitOrder
{
    internal class InvestorSplitOrderNotification : INotificationHandler<TradeNotification>
    {
        private readonly ILogger _logger;
        private readonly ICache _cache;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorSplitOrder> _repository;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly InvestorSplitOrderOptions _options;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public InvestorSplitOrderNotification(
            ILogger logger,
            ICache cache,
            IOptions<InvestorSplitOrderOptions> options,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMarketSurveillanceRepository<Domain.Models.InvestorSplitOrder> repository,
            IMapper mapper,
            IDateTimeProvider dateTimeProvider)
        {
            _logger = logger;
            _cache = cache;
            _configuration = configuration;
            _emailService = emailService;
            _repository = repository;
            _mapper = mapper;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task Handle(TradeNotification request, CancellationToken cancellationToken)
        {
            if (request.Quantity != _options.Quantity) return;

            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var timestamp = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp).AddMinutes(-_options.Timespan);
                var key = $"{nameof(InvestorSplitOrderNotification)}_{request.AccountId}_{request.InstrumentId}_{request.Side}";
                var orders = await _cache.GetRecordAsync<List<TradeNotification>>(key) ?? new List<TradeNotification>();
                if (orders.Any(e => e.OrderId == request.OrderId)) return;
                orders.Add(request);
                orders = (from t in orders
                          let dt = _dateTimeProvider.ConvertTimestampToUtcDateTime(t.Timestamp)
                          where dt >= timestamp
                          select t).OrderBy(e => e.Timestamp).ToList();
                await _cache.SetRecordAsync(key, orders, TimeSpan.FromMinutes(_options.Timespan));

                if (orders.Count < _options.Frequency) return;

                // send notification
                await SendNotificationAsync(orders);

                // save to db
                var data = orders
                    .Select(e => new Domain.Models.InvestorSplitOrder
                    {
                        Id = e.OrderId.ToString(),
                        ReportDate = _dateTimeProvider.ConvertTimestampToThaiDateTime(e.Timestamp).ToString("yyyy-MM-dd"),
                        TradeDetail = _mapper.Map<TradeDetail>(e),
                        ThresholdFrequency = _options.Frequency,
                        ThresholdQuantity = _options.Quantity,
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

        private async Task SendNotificationAsync(IEnumerable<TradeNotification> orders)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Investor Split Order",
                Headers = new List<string>
                {
                    "Trade Time",
                    "Instrument",
                    "Trade ID",
                    "Side"
                },
                Data = (
                    from o in orders
                    let time = _dateTimeProvider.ConvertTimestampToThaiDateTime(o.Timestamp)
                    select new List<string>
                    {
                        time.ToString("yyyy-MM-dd HH:mm:ss"),
                        o.InstrumentId.ToString(),
                        o.TradeId.ToString(),
                        o.Side.ToString()
                    }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
