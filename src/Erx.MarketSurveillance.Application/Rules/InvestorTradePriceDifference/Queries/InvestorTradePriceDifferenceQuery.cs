using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Shared.Queries.GetInvestorsByAlphaPointId;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.InvestorTradePriceDifference.Queries
{
    public class InvestorTradePriceDifferenceQuery : IRequest<List<InvestorTradePriceDifferenceQueryResult>>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class InvestorTradePriceDifferenceQueryHandler : IRequestHandler<InvestorTradePriceDifferenceQuery, List<InvestorTradePriceDifferenceQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.InvestorTradePriceDifference> _repository;
        private readonly IApexService _apexService;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public InvestorTradePriceDifferenceQueryHandler(
            IMarketSurveillanceRepository<Domain.Models.InvestorTradePriceDifference> repository,
            IApexService apexService,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _apexService = apexService;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<InvestorTradePriceDifferenceQueryResult>> Handle(InvestorTradePriceDifferenceQuery request, CancellationToken cancellationToken)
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

            var ids = results.Select(e => e.TradeDetail.AccountId).ToList();
            var investors = await _mediator.Send(new GetInvestorsByAlphaPointId
            {
                AlphaPointIds = ids
            }, cancellationToken);
            var instruments = await _apexService.GetInstrumentsAsync();
            var investorDictionary = investors.ToDictionary(k => k.AlphaPointId, v => v.Investor);

            var data =
                (from r in results
                 let i = investorDictionary.TryGetValue(r.TradeDetail.AccountId, out var i) ? i : default
                 where i is not null
                 let token = instruments.FirstOrDefault(e => e.InstrumentId == r.TradeDetail.InstrumentId)?.VenueSymbol ?? "N/A"
                 let email = i.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                                  ?? i.EmailAddresses.FirstOrDefault()?.Address
                 let name = string.IsNullOrWhiteSpace(i.AdditionalName)
                     ? $"{i.GivenName} {i.FamilyName}"
                     : $"{i.GivenName} {i.AdditionalName} {i.FamilyName}"
                 orderby r.CreateDateTime descending
                 select new InvestorTradePriceDifferenceQueryResult
                 {
                     Token = token,
                     CustomerCode = i.Id,
                     CustomerEmail = email,
                     CustomerName = name,
                     DateTime = new DateTime(r.CreateDateTime.Ticks, DateTimeKind.Utc),
                     Side = r.TradeDetail.Side,
                     LastTradePrice = r.TradeCompare.Price,
                     PercentageDifference = r.DifferentPercentage,
                     TradeId = r.TradeDetail.TradeId,
                     TradePrice = r.TradeDetail.Price
                 })
                .ToList();

            return data;
        }
    }
}
