using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Commands
{
    public class UpdateQuantityDifferenceCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class UpdateQuantityDifferenceCommandHandler : IRequestHandler<UpdateQuantityDifferenceCommand, bool>
    {
        private readonly IApexService _apexService;
        private readonly IMarketSurveillanceRepository<MarketQuantityDifference> _repository;
        private readonly ICalculator _calculator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly QuantityDifferenceOptions _options;

        public UpdateQuantityDifferenceCommandHandler(
            IApexService apexService,
            IMarketSurveillanceRepository<MarketQuantityDifference> repository,
            ICalculator calculator,
            IOptions<QuantityDifferenceOptions> options,
            IDateTimeProvider dateTimeProvider)
        {
            _apexService = apexService;
            _repository = repository;
            _calculator = calculator;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task<bool> Handle(UpdateQuantityDifferenceCommand request, CancellationToken cancellationToken)
        {
            // request.DateTime should be yesterday's date since this will be triggered by function at midnight (TH Time)
            var fromDate = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var toDate = fromDate.AddDays(1);

            var yesterday = await _apexService.GetTradeVolumeByUtcDateAsync(fromDate.AddDays(-1), toDate.AddDays(-1));
            var today = await _apexService.GetTradeVolumeByUtcDateAsync(fromDate, toDate);

            var instruments = yesterday.Select(e => e.InstrumentId).Union(today.Select(e => e.InstrumentId)).ToList();
            var x =
                from instrument in instruments
                let y = yesterday.FirstOrDefault(e => e.InstrumentId == instrument)
                let t = today.FirstOrDefault(e => e.InstrumentId == instrument)
                let yVolume = y?.Total ?? 0
                let tVolume = t?.Total ?? 0
                select new MarketQuantityDifferenceDetail
                {
                    InstrumentId = instrument,
                    PercentageDifference = _calculator.PercentageDifference(yVolume, tVolume),
                    YesterdayVolume = yVolume,
                    TodayVolume = tVolume,
                    InstrumentSymbol = y?.InstrumentSymbol ?? t?.InstrumentSymbol,
                    ThresholdPercentageDifference = _options.VolumeDifferencePercentage,
                    Product1Id = y?.Product1Id ?? t?.Product1Id ?? 0,
                    Product1Symbol = y?.Product1Symbol ?? t?.Product1Symbol,
                    Product2Id = y?.Product2Id ?? t?.Product2Id ?? 0,
                    Product2Symbol = y?.Product2Symbol ?? t?.Product2Symbol
                };

            var data = new MarketQuantityDifference
            {
                Id = fromDate.ToString("yyyy-MM-dd"),
                FromDateTime = fromDate,
                ToDateTime = toDate,
                CreateDateTime = _dateTimeProvider.UtcNow,
                Details = x.ToList()
            };

            await _repository.UpdateEntityAsync(cancellationToken, data);
            return true;
        }
    }
}
