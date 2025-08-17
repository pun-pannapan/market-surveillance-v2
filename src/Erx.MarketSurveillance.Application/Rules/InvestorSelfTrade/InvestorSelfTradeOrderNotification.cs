using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade
{
    internal class InvestorSelfTradeOrderNotification : INotificationHandler<OrderNotification>
    {
        private readonly IMarketSurveillanceRepository<InvestorSelfTradeTemp> _repository;
        private readonly ICache _cache;
        private readonly IMapper _mapper;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public InvestorSelfTradeOrderNotification(
            IMarketSurveillanceRepository<InvestorSelfTradeTemp> repository,
            IMapper mapper,
            ICache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task Handle(OrderNotification request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.IpAddress) ||
                request.StateChangedReason is not (ChangeReason.NewInputAccepted or ChangeReason.UserModified))
                return;

            try
            {
                await SemaphoreSlim.WaitAsync(cancellationToken);
                if (await IsProcessedAsync(request)) return;
                switch (request.StateChangedReason)
                {
                    case ChangeReason.NewInputAccepted:
                        var currentOrder = await _repository.GetEntityByIdAsync(request.OrderId.ToString());
                        if (currentOrder is not null)
                            await _repository.DeleteAsync(currentOrder.Id, currentOrder.Id);

                        await _repository.CreateEntityAsync(cancellationToken, new InvestorSelfTradeTemp
                        {
                            Id = request.OrderId.ToString(),
                            OrderDetail = _mapper.Map<OrderDetail>(request)
                        });
                        break;
                }
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task<bool> IsProcessedAsync(OrderNotification order)
        {
            var key = $"{nameof(InvestorSelfTradeOrderNotification)}_{order.OrderId}_{order.StateChangedReason}";
            var result = await _cache.KeyExistsAsync(key);
            if (!result)
            {
                await _cache.SetRecordAsync(key, true, TimeSpan.FromMinutes(5));
            }

            return result;
        }
    }
}
