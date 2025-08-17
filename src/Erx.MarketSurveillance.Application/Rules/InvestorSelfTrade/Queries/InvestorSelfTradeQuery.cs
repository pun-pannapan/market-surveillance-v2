using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Shared.Queries.GetInvestorsByAlphaPointId;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade.Queries
{
    public class InvestorSelfTradeQuery : IRequest<List<InvestorSelfTradeQueryResult>>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class InvestorSelfTradeQueryHandler : IRequestHandler<InvestorSelfTradeQuery, List<InvestorSelfTradeQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorSelfTrade> _repository;
        private readonly IApexService _apexService;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public InvestorSelfTradeQueryHandler(
            IMarketSurveillanceRepository<Domain.Models.InvestorSelfTrade> repository,
            IApexService apexService,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _apexService = apexService;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<InvestorSelfTradeQueryResult>> Handle(InvestorSelfTradeQuery request, CancellationToken cancellationToken)
        {
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime);
            toDateTime = toDateTime == DateTime.MinValue
                ? new DateTime(fromDateTime.Year, fromDateTime.Month, fromDateTime.Day).AddDays(1)
                : toDateTime;

            var results = (await _repository.QueryDefinitionAsync(e => e.Where(
                        f => f.CreateDateTime >= fromDateTime &&
                             f.CreateDateTime <= toDateTime),
                    cancellationToken))
                .ToList();

            var ids = results.Select(e => e.OrderBuyer.AccountId).ToList();
            ids.AddRange(results.Select(e => e.OrderSeller.AccountId));
            var investors = await _mediator.Send(new GetInvestorsByAlphaPointId
            {
                AlphaPointIds = ids
            }, cancellationToken);
            var instruments = await _apexService.GetInstrumentsAsync();
            var investorDictionary = investors.ToDictionary(k => k.AlphaPointId, v => v.Investor);

            var data =
                (from r in results
                 let buyer = investorDictionary.TryGetValue(r.OrderBuyer.AccountId, out var i) ? i : default
                 let seller = investorDictionary.TryGetValue(r.OrderSeller.AccountId, out var i) ? i : default
                 where buyer is not null && seller is not null
                 let token = instruments.FirstOrDefault(e => e.InstrumentId == r.OrderBuyer.InstrumentId)?.VenueSymbol ?? "N/A"
                 let buyerEmail = buyer.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                                  ?? buyer.EmailAddresses.FirstOrDefault()?.Address
                 let sellerEmail = seller.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                                  ?? seller.EmailAddresses.FirstOrDefault()?.Address
                 orderby r.CreateDateTime descending
                 select new InvestorSelfTradeQueryResult
                 {
                     DateTime = new DateTime(r.CreateDateTime.Ticks, DateTimeKind.Utc),
                     Token = token,
                     TradeId = r.TradeId,
                     Buyer = new TraderInformation
                     {
                         IpAddress = r.OrderBuyer.IpAddress,
                         Email = buyerEmail
                     },
                     Seller = new TraderInformation
                     {
                         IpAddress = r.OrderSeller.IpAddress,
                         Email = sellerEmail
                     }
                 })
                .ToList();

            return data;
        }
    }
}
