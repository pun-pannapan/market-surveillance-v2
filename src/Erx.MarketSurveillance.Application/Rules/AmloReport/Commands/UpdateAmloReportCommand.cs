using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.Exchange;
using Erx.MarketSurveillance.Domain.Models.MySql;
using Erx.MarketSurveillance.Domain.Sec;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.AmloReport.Commands
{
    public class UpdateAmloReportCommand : IRequest<bool>
    {
    }

    internal class UpdateAmloReportCommandHandler : IRequestHandler<UpdateAmloReportCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DailyExchangeRate> _rateRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IMarketSurveillanceRepository<Domain.Models.AmloReport> _amloReportRepository;
        private readonly AmloReportOptions _options;

        public UpdateAmloReportCommandHandler(
            ILogger logger,
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DailyExchangeRate> rateRepository,
            IExchangeRepository<Investor> investorRepository,
            IMarketSurveillanceRepository<Domain.Models.AmloReport> amloReportRepository,
            IOptions<AmloReportOptions> options)
        {
            _logger = logger;
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _rateRepository = rateRepository;
            _investorRepository = investorRepository;
            _amloReportRepository = amloReportRepository;
            _options = options.Value;
        }

        public async Task<bool> Handle(UpdateAmloReportCommand request, CancellationToken cancellationToken)
        {
            var toUtcDate = _dateTimeProvider.UtcNow.Date;
            var fromUtcDate = toUtcDate.AddDays(-1);

            var transactions = new List<Transaction>();
            transactions.AddRange(await _mySqlRepository.GetDailyDepositsAsync(fromUtcDate, toUtcDate));
            transactions.AddRange(await _mySqlRepository.GetDailyWithdrawsAsync(fromUtcDate, toUtcDate));
            transactions.AddRange(await _mySqlRepository.GetDailyTransfersAsync(fromUtcDate, toUtcDate));
            var rates = await GetDailyExchangeRateDictionaryAsync(_dateTimeProvider.ThaiTime.AddDays(-1), cancellationToken);

            var reportDate = _dateTimeProvider.ThaiTime.AddDays(-1).ToString("yyyy-MM-dd");
            var results = new List<Domain.Models.AmloReport>();
            foreach (var transaction in transactions)
            {
                var thbAmount = transaction.Symbol == "THB"
                    ? transaction.Amount
                    : (rates.TryGetValue(transaction.Symbol, out var thbRate)
                        ? transaction.Amount * thbRate
                        : default);

                if (thbAmount < _options.ThresholdAmount)
                    continue;

                var investor = (await _investorRepository.QueryDefinitionAsync(e =>
                      e.Where(i => i.OktaId == transaction.OktaId), cancellationToken))?.FirstOrDefault();
                results.Add(new Domain.Models.AmloReport
                {
                    Id = $"{transaction.TransactionId}-{transaction.AccountId}-{transaction.TransactionType}",
                    ReportDate = reportDate,
                    CreateDateTime = _dateTimeProvider.UtcNow,
                    CustomerId = investor?.Id,
                    CustomerName = (bool)(investor?.IsCorporate) ? investor?.CorporateNameEn : investor?.FullName,
                    CustomerEmail = investor?.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address,
                    AccountId = transaction.AccountId,
                    TransactionDateTime = new DateTime(transaction.CreatedOnTicks, DateTimeKind.Utc),
                    AssetId = transaction.ProductId,
                    AssetName = transaction.ProductName,
                    Symbol = transaction.Symbol,
                    Quantity = transaction.Amount,
                    TransactionNumber = transaction.TransactionId,
                    TransactionType = transaction.TransactionType,
                    Amount = thbAmount
                });
            }
            await _amloReportRepository.UpdateEntityAsync(cancellationToken, results.ToArray());
            return true;
        }

        private async Task<Dictionary<string, decimal>> GetDailyExchangeRateDictionaryAsync(DateTime rateDate, CancellationToken token)
        {
            var dateTime = rateDate.ToString("yyyyMMdd");
            var results = (await _rateRepository.QueryDefinitionAsync(e =>
                    e.Where(i => i.ThaiDate == dateTime), token)).ToList();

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
