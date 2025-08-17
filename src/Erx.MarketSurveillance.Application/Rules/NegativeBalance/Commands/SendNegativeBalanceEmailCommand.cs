using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Commands
{
    public class SendNegativeBalanceEmailCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class SendNegativeBalanceEmailCommandHandler : IRequestHandler<SendNegativeBalanceEmailCommand, bool>
    {
        private readonly IMarketSurveillanceRepository<Domain.Models.NegativeBalance> _repo;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;

        public SendNegativeBalanceEmailCommandHandler(
            IMarketSurveillanceRepository<Domain.Models.NegativeBalance> repo,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService)
        {
            _repo = repo;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<bool> Handle(SendNegativeBalanceEmailCommand request, CancellationToken cancellationToken)
        {
            var reportDate = DateTime.Parse(request.DateTime).ToString("yyyy-MM-dd");

            var balances = await _repo.QueryDefinitionAsync(
                                    e => e.Where(i => i.ReportDate == reportDate), cancellationToken);

            if (balances is null || !balances.Any())
            {
                await SendNoResultNotificationAsync();
                return true;
            }

            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();

            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Negative Balance",
                Body = "",
                Headers = new List<string>
                {
                    "OMSId",
                    "CustomerId",
                    "CustomerName",
                    "CustomerEmail",
                    "Asset",
                    "Balance",
                    "Hold",
                    "Available",
                    "USDValue"
                },
                Data = (
                   from o in balances
                   select new List<string>
                   {
                        o.OMSId.ToString(),
                        o.CustomerId,
                        o.CustomerName ?? "",
                        o.CustomerEmail ?? "",
                        o.Symbol,
                        o.Balance.ToString("F8"),
                        o.Hold.ToString("F8"),
                        o.Available.ToString("F8"),
                        o.UsdValue.ToString("F8")
                   }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });

            return true;
        }

        private async Task SendNoResultNotificationAsync()
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Negative Balance",
                Body = "No data found meet criteria",
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
