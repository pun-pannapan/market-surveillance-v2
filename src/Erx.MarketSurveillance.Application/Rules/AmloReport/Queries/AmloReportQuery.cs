using AutoMapper;
using Erx.MarketSurveillance.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.AmloReport.Queries
{
    public class AmloReportQuery : IRequest<List<AmloReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class AmloReportQueryHandler : IRequestHandler<AmloReportQuery, List<AmloReportQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.AmloReport> _repo;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMapper _mapper;

        public AmloReportQueryHandler(
            IMarketSurveillanceRepository<Domain.Models.AmloReport> repo,
            IDateTimeProvider dateTimeProvider,
            IMapper mapper)
        {
            _repo = repo;
            _dateTimeProvider = dateTimeProvider;
            _mapper = mapper;
        }

        public async Task<List<AmloReportQueryResult>> Handle(AmloReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var reportDate = datetime.ToString("yyyy-MM-dd");

            var records = (await _repo.QueryDefinitionAsync(
                                 e => e.Where(i => i.ReportDate == reportDate), cancellationToken))
                                 .ToList();

            return _mapper.Map<List<AmloReportQueryResult>>(records);
        }
    }
}
