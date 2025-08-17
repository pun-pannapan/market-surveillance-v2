using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Exchange;
using Erx.MarketSurveillance.Domain.Models;
using Erx.MarketSurveillance.Domain.Sec;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.StrReport.Commands
{
    public class UpdateStrReportCommand : IRequest<bool>
    {
    }

    internal class UpdateStrReportCommandHandler : IRequestHandler<UpdateStrReportCommand, bool>
    {
        private readonly IApexService _apexService;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMarketSurveillanceRepository<StrReportHeader> _headerRepository;
        private readonly IMarketSurveillanceRepository<StrReportDetail> _detailRepository;
        private readonly ISecRepository<DailyExchangeRate> _dailyExchangeRateRepository;

        public UpdateStrReportCommandHandler(
            IApexService apexService,
            IMarketSurveillanceConfiguration configuration,
            IDateTimeProvider dateTimeProvider,
            IMarketSurveillanceRepository<StrReportHeader> headerRepository,
            IMarketSurveillanceRepository<StrReportDetail> detailRepository,
            IExchangeRepository<Investor> exchangeRepository,
            ISecRepository<DailyExchangeRate> dailyExchangeRateRepository)
        {
            _apexService = apexService;
            _configuration = configuration;
            _dateTimeProvider = dateTimeProvider;
            _headerRepository = headerRepository;
            _detailRepository = detailRepository;
            _exchangeRepository = exchangeRepository;
            _dailyExchangeRateRepository = dailyExchangeRateRepository;
        }

        public async Task<bool> Handle(UpdateStrReportCommand request, CancellationToken cancellationToken)
        {
            var positionTask = await _apexService.GetAccountPositionsAsync();
            var rates = await GetDailyExchangeRateDictionaryAsync(cancellationToken);

            var pos =
                from p in positionTask
                let rate = rates.TryGetValue(p.Symbol, out var r) ? r : default
                select new
                {
                    p.AccountId,
                    p.AccountName,
                    p.ProductId,
                    p.Symbol,
                    p.Amount,
                    Rate = rate is default(decimal) ? "N/A" : rate.ToString("F8"),
                    Total = rate is default(decimal) ? p.Amount : p.Amount * rate
                };

            var groups =
                (from p in pos
                 group p by p.AccountId into g
                 select new
                 {
                     AccountId = g.Key,
                     OktaId = g.FirstOrDefault()?.AccountName,
                     Total = g.Sum(e => e.Total),
                     Positions = g.ToList(),
                     ThaiBaht = g.FirstOrDefault(e => e.Symbol == "THB")?.Total ?? 0m,
                     Token = g.Where(e => e.Symbol != "THB").Sum(e => e.Total)
                 }).ToList();

            var tiers = await _configuration.GetMarketSurveillanceStrTiersAsync();
            var headers = new List<StrReportHeader>();
            for (var i = 0; i < tiers.Count; i++)
            {
                var tierNumber = i + 1;
                var min = tiers[i];
                var max = i + 1 == tiers.Count ? null : (decimal?)tiers[i + 1];
                var tier =
                    (from t in groups
                     let tmpMax = max ?? decimal.MaxValue
                     where t.Total > min && t.Total <= tmpMax
                     select new
                     {
                         t.AccountId,
                         t.OktaId,
                         t.Total,
                         t.ThaiBaht,
                         t.Token
                     }).ToList();

                var oktaIds = tier.Select(e => e.OktaId).ToList();
                var investorQuery = await _exchangeRepository.QueryDefinitionAsync(e => e.Where(
                    f => oktaIds.Contains(f.OktaId)),
                    cancellationToken);
                var investors = investorQuery.ToDictionary(k => k.OktaId, v => v);
                var header = new StrReportHeader
                {
                    Id = tierNumber.ToString(),
                    CreateDateTime = _dateTimeProvider.UtcNow,
                    ReportDate = _dateTimeProvider.UtcNow.ToString("yyyy-MM-dd"),
                    Min = min,
                    Max = max,
                    Details = (from t in tier
                               let inv = investors.TryGetValue(t.OktaId, out var investor) ? investor : default
                               let email = inv is null
                                   ? default
                                   : inv.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                                   ?? inv.EmailAddresses.FirstOrDefault()?.Address
                               let name = inv is null
                                   ? default
                                   : inv.IsCorporate
                                       ? inv.CorporateNameEn
                                       : string.IsNullOrWhiteSpace(inv.AdditionalName)
                                          ? $"{inv.GivenName} {inv.FamilyName}"
                                          : $"{inv.GivenName} {inv.AdditionalName} {inv.FamilyName}"
                               where inv is not null
                               orderby t.Total
                               select new StrReportDetail
                               {
                                   Tier = tierNumber,
                                   Token = t.Token,
                                   Fiat = t.ThaiBaht,
                                   Total = t.Total,

                                   Id = inv.Id,
                                   Email = email,
                                   AccountId = t.AccountId,
                                   HeaderId = $"{tierNumber}-{_dateTimeProvider.UtcNow:yyyy-MM-dd}",
                                   Name = name,
                                   RiskLevel = inv.IsRiskLevel3 ? 3 : 2,
                                   CreateDateTime = _dateTimeProvider.UtcNow
                               }).ToList()
                };
                headers.Add(header);
            }

            await _headerRepository.UpdateEntityAsync(cancellationToken, headers.ToArray());
            foreach (var header in headers)
            {
                await _detailRepository.UpdateEntityAsync(cancellationToken, header.Details.ToArray());
            }

            return true;
        }

        private async Task<Dictionary<string, decimal>> GetDailyExchangeRateDictionaryAsync(CancellationToken token)
        {
            var dateTime = _dateTimeProvider.UtcNow.ToString("yyyyMMdd");
            var results = await _dailyExchangeRateRepository.QueryDefinitionAsync(e =>
                    e.Where(i => i.ThaiDate == dateTime), token);

            var usdThbRate = results.FirstOrDefault(e => e.Symbol1 == "USD" && e.Symbol2 == "THB");

            var rates = new Dictionary<string, decimal>();

            foreach (var rate in results.Where(e => e.Symbol2 == "THB"))
            {
                rates.TryAdd(rate.Symbol1, rate.Rate);
            }

            foreach (var rate in results.Where(e => e.Symbol2 != "THB"))
            {
                if (rates.ContainsKey(rate.Symbol1))
                    continue;

                var thbRate = rate.Symbol2 == "THB" ? rate.Rate :
                    rate.Rate * (usdThbRate is null ? default(decimal) : usdThbRate.Rate);
                rates.Add(rate.Symbol1, thbRate);
            }

            return rates;
        }
    }
}
