using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Exchange;
using MediatR;

namespace Erx.MarketSurveillance.Application.Shared.Queries.GetInvestorsByAlphaPointId
{
    public class GetInvestorsByAlphaPointId : IRequest<List<GetInvestorsByAlphaPointIdResult>>
    {
        public List<int> AlphaPointIds { get; set; }
    }

    internal class GetInvestorsByAlphaPointIdHandler : IRequestHandler<GetInvestorsByAlphaPointId, List<GetInvestorsByAlphaPointIdResult>>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IApexService _apexService;

        public GetInvestorsByAlphaPointIdHandler(IExchangeRepository<Investor> investorRepository, IApexService apexService)
        {
            _investorRepository = investorRepository;
            _apexService = apexService;
        }

        public async Task<List<GetInvestorsByAlphaPointIdResult>> Handle(GetInvestorsByAlphaPointId request, CancellationToken cancellationToken)
        {
            var idDictionary = await _apexService.GetAccountNamesDictionaryAsync(request.AlphaPointIds.Distinct().ToArray());
            var oktaIds = idDictionary.Values.Select(e => e);
            var investorQuery = await _investorRepository.QueryDefinitionAsync(
                e => e.Where(f => oktaIds.Contains(f.OktaId)),
                cancellationToken);
            var investors = investorQuery.ToList();
            var results = new List<GetInvestorsByAlphaPointIdResult>();
            foreach (var (key, value) in idDictionary)
            {
                var investor = investors.FirstOrDefault(e => e.OktaId == value);
                if (investor is null) continue;
                results.Add(new GetInvestorsByAlphaPointIdResult
                {
                    AlphaPointId = key,
                    OktaId = value,
                    Investor = investor
                });
            }
            return results;
        }
    }
}
