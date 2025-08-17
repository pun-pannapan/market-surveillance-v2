using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.FrequentOrder
{
    internal class FrequentOrderRuleNotification : OrderNotification
    {
        public bool IsCancelled { get; set; }
        public FrequentOrderRuleNotification CancelOrder { get; set; }
    }

    internal class FrequentOrderRuleNotificationHandler : INotificationHandler<OrderNotification>
    {
        private readonly ILogger _logger;
        private readonly ICache _cache;
        private readonly IMapper _mapper;
        private readonly IMarketSurveillanceRepository<Domain.Models.FrequentOrder> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly FrequentOrderOptions _options;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public FrequentOrderRuleNotificationHandler(
            ILogger logger,
            ICache cache,
            IMapper mapper,
            IOptions<FrequentOrderOptions> options,
            IMarketSurveillanceRepository<Domain.Models.FrequentOrder> repository,
            IDateTimeProvider dateTimeProvider,
            IEmailService emailService,
            IMarketSurveillanceConfiguration configuration)
        {
            _logger = logger;
            _cache = cache;
            _mapper = mapper;
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _emailService = emailService;
            _configuration = configuration;
            _options = options.Value;
        }

        public async Task Handle(OrderNotification request, CancellationToken cancellationToken)
        {
            if (request.OrderType != OrderType.Limit ||
                request.StateChangedReason is not (ChangeReason.NewInputAccepted or ChangeReason.UserModified)) return;

            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                var order = _mapper.Map<FrequentOrderRuleNotification>(request);
                order.DateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp);
                var key = $"{nameof(FrequentOrderRuleNotificationHandler)}_" +
                          $"{order.AccountId}_" +
                          $"{order.InstrumentId}_" +
                          $"{order.LimitPrice}";
                var orders = await _cache.GetRecordAsync<List<FrequentOrderRuleNotification>>(key) ??
                             new List<FrequentOrderRuleNotification>();
                var thresholdDateTime = order.DateTime.AddMinutes(-_options.Timespan);
                orders = (from v in orders
                          where v.DateTime > thresholdDateTime
                          select v)
                    .OrderBy(e => e.Timestamp)
                    .ToList();

                switch (order.StateChangedReason)
                {
                    case ChangeReason.NewInputAccepted:
                        if (orders.Any(e => e.OrderId == request.OrderId)) return;

                        orders.Add(order);
                        break;
                    case ChangeReason.UserModified when request.State == State.Canceled:
                        var o = orders.FirstOrDefault(e => e.OrderId == request.OrderId && !e.IsCancelled);
                        if (o is null) return;

                        var cancelTimespan = order.DateTime - o.DateTime;
                        if (cancelTimespan.TotalSeconds > _options.CancelWithinSeconds)
                        {
                            orders.Remove(o);
                            break;
                        }

                        o.CancelOrder = order;
                        o.IsCancelled = true;

                        var cancelledOrders = orders.Where(e => e.IsCancelled).ToList();
                        if (cancelledOrders.Count < _options.Frequency) break;

                        // send notification
                        await SendNotificationAsync(cancelledOrders, cancellationToken);

                        // save to db
                        await SaveDataAsync(cancelledOrders, cancellationToken);
                        break;
                }

                await _cache.SetRecordAsync(key, orders, TimeSpan.FromMinutes(_options.Timespan));
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task SendNotificationAsync(IEnumerable<FrequentOrderRuleNotification> orders, CancellationToken cancellationToken)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Frequent Order",
                Headers = new List<string>
                {
                    "Order Time",
                    "Cancel Time",
                    "Instrument",
                    "Order ID",
                    "Price",
                    "Side",
                    "Account"
                },
                Data = (
                    from o in orders
                    let e = o
                    let f = o.CancelOrder
                    select new List<string>
                    {
                        _dateTimeProvider.ConvertTimestampToThaiDateTime(e.Timestamp).ToString("yyyy-MM-dd HH:mm:ss"),
                        _dateTimeProvider.ConvertTimestampToThaiDateTime(f.Timestamp).ToString("yyyy-MM-dd HH:mm:ss"),
                        e.InstrumentId.ToString(),
                        e.OrderId.ToString(),
                        e.LimitPrice.ToString("F8"),
                        e.Side.ToString(),
                        e.AccountId.ToString()
                    }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }

        private async Task SaveDataAsync(IEnumerable<FrequentOrderRuleNotification> orders, CancellationToken cancellationToken)
        {
            var cancelledOrders = orders.Where(e => e.IsCancelled)
                .Select(e =>
                {
                    var value = _mapper.Map<Domain.Models.FrequentOrder>(e);
                    value.Id = e.OrderId.ToString();
                    value.ThresholdFrequency = _options.Frequency;
                    value.ThresholdTimespan = _options.Timespan;
                    value.ReportDate = e.CancelOrder.DateTime.ToString("yyyy-MM-dd");
                    value.CreateDateTime = e.CancelOrder.DateTime;
                    return value;
                })
                .ToArray();

            await _repository.UpdateEntityAsync(cancellationToken, cancelledOrders);
        }
    }
}
