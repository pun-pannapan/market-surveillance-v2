using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade
{
    internal class InvestorSelfTradeNotification : INotificationHandler<TradeNotification>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorSelfTrade> _repository;
        private readonly IMarketSurveillanceRepository<InvestorSelfTradeTemp> _tempRepository;
        private readonly ICache _cache;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public InvestorSelfTradeNotification(
            IMarketSurveillanceRepository<Domain.Models.InvestorSelfTrade> repository,
            IMarketSurveillanceRepository<InvestorSelfTradeTemp> tempRepository,
            ICache cache,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMapper mapper,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _tempRepository = tempRepository;
            _cache = cache;
            _configuration = configuration;
            _emailService = emailService;
            _mapper = mapper;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task Handle(TradeNotification request, CancellationToken cancellationToken)
        {
            try
            {
                var dupKey = $"{nameof(InvestorSelfTradeNotification)}.Trade.{request.TradeId}.{request.ExecutionId}";
                if (await _cache.KeyExistsAsync(dupKey)) return;
                await _cache.SetRecordAsync(dupKey, true, TimeSpan.FromMinutes(10));

                await SemaphoreSlim.WaitAsync(cancellationToken);
                var order = await TryGetTradeRecordAsync(request.OrderId);
                if (order is null) return;

                var key = $"{nameof(InvestorSelfTradeNotification)}_Trade_{request.TradeId}";
                if (!await _cache.KeyExistsAsync(key))
                {
                    var model = request.Side == Side.Buy
                        ? new Domain.Models.InvestorSelfTrade { OrderBuyer = order.OrderDetail, TradeBuyer = _mapper.Map<TradeDetail>(request) }
                        : new Domain.Models.InvestorSelfTrade { OrderSeller = order.OrderDetail, TradeSeller = _mapper.Map<TradeDetail>(request) };
                    await _cache.SetRecordAsync(key, model, TimeSpan.FromMinutes(10));
                    return;
                }

                var trade = await _cache.GetRecordAsync<Domain.Models.InvestorSelfTrade>(key);
                switch (request.Side)
                {
                    case Side.Buy when trade.OrderBuyer is null:
                        trade.OrderBuyer = order.OrderDetail;
                        trade.TradeBuyer = _mapper.Map<TradeDetail>(request);
                        break;
                    case Side.Sell when trade.OrderSeller is null:
                        trade.OrderSeller = order.OrderDetail;
                        trade.TradeSeller = _mapper.Map<TradeDetail>(request);
                        break;
                    default:
                        return;
                }

                if (trade.OrderSeller is null ||
                    trade.OrderBuyer is null ||
                    string.IsNullOrWhiteSpace(trade.OrderSeller.IpAddress) ||
                    string.IsNullOrWhiteSpace(trade.OrderBuyer.IpAddress) ||
                    trade.OrderSeller.IpAddress != trade.OrderBuyer.IpAddress)
                {
                    return;
                }

                await SendNotificationAsync(trade, request);

                trade.Id = Guid.NewGuid().ToString("N");
                trade.ReportDate = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp)
                    .ToString("yyyy-MM-dd");
                trade.CreateDateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(request.Timestamp);
                trade.IpAddress = trade.OrderSeller.IpAddress;
                trade.TradeId = request.TradeId;
                await _repository.CreateEntityAsync(cancellationToken, trade);

                await _cache.SetRecordAsync(key, trade, TimeSpan.FromMinutes(5));
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task<InvestorSelfTradeTemp> TryGetTradeRecordAsync(int orderId)
        {
            var tries = 0;
            do
            {
                await Task.Delay(5000);
                var order = await _tempRepository.GetEntityByIdAsync(orderId.ToString());
                if (order is not null) return order;
                tries++;
            } while (tries < 15);
            return default;
        }

        private async Task SendNotificationAsync(Domain.Models.InvestorSelfTrade trade, TradeNotification tradeNotification)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Investor Self Trade",
                Headers = new List<string>
                {
                    "Trade ID",
                    "Buyer Account",
                    "Buyer IP",
                    "Seller Account",
                    "Seller IP",
                    "Instrument"
                },
                Data = new List<List<string>>
                {
                    new()
                    {
                        tradeNotification.TradeId.ToString(),
                        trade.OrderBuyer.AccountId.ToString(),
                        trade.OrderBuyer.IpAddress,
                        trade.OrderSeller.AccountId.ToString(),
                        trade.OrderSeller.IpAddress,
                        tradeNotification.InstrumentId.ToString()
                    }
                },
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
