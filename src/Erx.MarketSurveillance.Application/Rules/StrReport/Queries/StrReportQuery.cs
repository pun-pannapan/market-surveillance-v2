using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.StrReport.Queries
{
    public class StrReportQuery : IRequest<List<StrReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class StrReportQueryHandler : IRequestHandler<StrReportQuery, List<StrReportQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<StrReportHeader> _headerRepository;
        private readonly IMarketSurveillanceRepository<StrReportDetail> _detailRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public StrReportQueryHandler(
            IMarketSurveillanceRepository<StrReportHeader> headerRepository,
            IMarketSurveillanceRepository<StrReportDetail> detailRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _headerRepository = headerRepository;
            _detailRepository = detailRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<StrReportQueryResult>> Handle(StrReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var headers = (await _headerRepository.QueryDefinitionAsync(e => e.Where(
                    f => f.ReportDate == datetime.AddHours(7).ToString("yyyy-MM-dd")),
                cancellationToken))
                .OrderBy(e => e.Id)
                .ToList();

            var results = new List<StrReportQueryResult>();
            foreach (var header in headers)
            {
                var details = await _detailRepository.QueryDefinitionAsync(e => e.Where(
                        f => f.HeaderId == $"{header.Id}-{header.ReportDate}"),
                    cancellationToken);
                var strDetails = details
                    .OrderBy(e => e.Total)
                    .Select(e => new StrReportQueryResult
                    {
                        CustomerCode = e.Id,
                        Tier = e.Tier,
                        RiskLevel = e.RiskLevel,
                        CustomerName = e.Name,
                        CustomerEmail = e.Email,
                        ThaiBahtBalance = e.Fiat,
                        TokenBalance = e.Token,
                        TotalAssetBalance = e.Total
                    });

                results.AddRange(strDetails);
            }

            return results;
        }
    }
}
