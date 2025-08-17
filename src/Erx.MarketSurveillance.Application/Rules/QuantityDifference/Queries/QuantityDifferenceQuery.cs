using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Queries
{
    public class QuantityDifferenceQuery : IRequest<List<QuantityDifferenceQueryResult>>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class QuantityDifferenceQueryHandler : IRequestHandler<QuantityDifferenceQuery, List<QuantityDifferenceQueryResult>>
    {
        private readonly IMarketSurveillanceRepository<MarketQuantityDifference> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public QuantityDifferenceQueryHandler(
            IMarketSurveillanceRepository<MarketQuantityDifference> repository,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<QuantityDifferenceQueryResult>> Handle(QuantityDifferenceQuery request, CancellationToken cancellationToken)
        {
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime);
            var results = new List<QuantityDifferenceQueryResult>();

            while (fromDateTime <= toDateTime)
            {
                var value = await _repository.GetEntityByIdAsync(fromDateTime.ToString("yyyy-MM-dd"));
                var result = value?.Details.Select(e => new QuantityDifferenceQueryResult
                {
                    Token = e.InstrumentSymbol,
                    FromDateTime = new DateTime(value.FromDateTime.Ticks, DateTimeKind.Utc),
                    ToDateTime = new DateTime(value.ToDateTime.Ticks, DateTimeKind.Utc),
                    FromQuantity = e.YesterdayVolume,
                    ToQuantity = e.TodayVolume,
                    ThresholdPercentageDifference = e.ThresholdPercentageDifference,
                    PercentageDifference = e.PercentageDifference
                });

                if (result is not null)
                {
                    results.AddRange(result);
                }

                fromDateTime = fromDateTime.AddDays(1);
            }

            return results.OrderByDescending(e => e.FromDateTime).ToList();
        }
    }
}
