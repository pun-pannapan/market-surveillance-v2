using AutoMapper;
using Erx.MarketSurveillance.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Queries
{
    public class NegativeBalanceQuery : IRequest<List<NegativeBalanceQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class NegativeBalanceQueryHandler : IRequestHandler<NegativeBalanceQuery, List<NegativeBalanceQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.NegativeBalance> _repo;
        private readonly IMapper _mapper;
        private readonly IDateTimeProvider _dateTimeProvider;

        public NegativeBalanceQueryHandler(
            IMarketSurveillanceRepository<Domain.Models.NegativeBalance> repo,
            IMapper mapper,
            IDateTimeProvider dateTimeProvider)
        {
            _repo = repo;
            _mapper = mapper;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<NegativeBalanceQueryResult>> Handle(NegativeBalanceQuery request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var reportDate = datetime.AddHours(7).ToString("yyyy-MM-dd");

            var balances = (await _repo.QueryDefinitionAsync(
                                 e => e.Where(i => i.ReportDate == reportDate), cancellationToken))
                                 .ToList();

            return _mapper.Map<List<NegativeBalanceQueryResult>>(balances);
        }
    }
}
