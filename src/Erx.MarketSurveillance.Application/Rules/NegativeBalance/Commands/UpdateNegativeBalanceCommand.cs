using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Exchange;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Commands
{
    public class UpdateNegativeBalanceCommand : IRequest<bool>
    {
    }

    internal class UpdateNegativeBalanceCommandHandler : IRequestHandler<UpdateNegativeBalanceCommand, bool>
    {
        private readonly IApexService _apexService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMarketSurveillanceRepository<Domain.Models.NegativeBalance> _negativeBalanceRepo;
        private readonly IExchangeRepository<Investor> _investorRepo;

        public UpdateNegativeBalanceCommandHandler(
            IApexService apexService,
            IDateTimeProvider dateTimeProvider,
            IMarketSurveillanceRepository<Domain.Models.NegativeBalance> negativeBalanceRepo,
            IExchangeRepository<Investor> investorRepo)
        {
            _apexService = apexService;
            _dateTimeProvider = dateTimeProvider;
            _negativeBalanceRepo = negativeBalanceRepo;
            _investorRepo = investorRepo;
        }

        public async Task<bool> Handle(UpdateNegativeBalanceCommand request, CancellationToken cancellationToken)
        {
            var result = await _apexService.GetNegativeBalancesAsync();
            var reportDate = _dateTimeProvider.UtcNow.ToString("yyyy-MM-dd");
            var balances = new List<Domain.Models.NegativeBalance>();
            foreach (var record in result)
            {
                var investor = (await _investorRepo.QueryDefinitionAsync(e =>
                                    e.Where(i => i.OktaId == record.AccountName), cancellationToken))?.FirstOrDefault();
                if (investor is null)
                    continue;
                balances.Add(new Domain.Models.NegativeBalance
                {
                    Id = $"{reportDate}-{record.AccountId}-{record.ProductId}",
                    OMSId = record.OMSId,
                    AccountId = record.AccountId,
                    AccountName = record.AccountName,
                    CustomerId = investor?.Id,
                    CustomerName = investor.IsCorporate ? investor?.CorporateNameEn : investor?.FullName,
                    CustomerEmail = investor is not null && investor.EmailAddresses.Any() ? investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address : default,
                    ProductId = record.ProductId,
                    Symbol = record.Symbol,
                    Balance = record.Balance,
                    Hold = record.Hold,
                    Available = record.Available,
                    UsdValue = record.USDValue,
                    ReportDate = reportDate,
                    CreateDateTime = _dateTimeProvider.UtcNow
                });
            }

            await _negativeBalanceRepo.UpdateEntityAsync(cancellationToken, balances.ToArray());

            return true;
        }
    }
}
