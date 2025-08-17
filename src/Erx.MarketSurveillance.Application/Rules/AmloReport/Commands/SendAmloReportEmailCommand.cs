using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.AmloReport.Commands
{
    public class SendAmloReportEmailCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class SendAmloReportCommandEmailHandler : IRequestHandler<SendAmloReportEmailCommand, bool>
    {
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IMarketSurveillanceRepository<Domain.Models.AmloReport> _repo;
        private readonly IEmailService _emailService;

        public SendAmloReportCommandEmailHandler(
            IMarketSurveillanceConfiguration configuration,
            IMarketSurveillanceRepository<Domain.Models.AmloReport> repo,
            IEmailService emailService)
        {
            _configuration = configuration;
            _repo = repo;
            _emailService = emailService;
        }

        public async Task<bool> Handle(SendAmloReportEmailCommand request, CancellationToken cancellationToken)
        {
            var amloRecords = await _repo.QueryDefinitionAsync(
                                    e => e.Where(i => i.ReportDate == request.DateTime), cancellationToken);

            if (amloRecords is null || !amloRecords.Any())
            {
                await SendEmailAsync(new EmailTemplate
                {
                    ReportName = "Amlo Report",
                    Body = "No data found meet criteria"
                });
                return true;
            }

            await SendEmailAsync(new EmailTemplate
            {
                ReportName = "Amlo Report",
                Body = "",
                Headers = new List<string>
                {
                    "Customer Id",
                    "Customer Name",
                    "Customer Email",
                    "Datetime",
                    "Asset",
                    "Transaction No.",
                    "Transaction Type",
                    "Quantity",
                    "Value in THB"
                },
                Data = (
                   from a in amloRecords
                   select new List<string>
                   {
                        a.CustomerId,
                        a.CustomerName,
                        a.CustomerEmail,
                        a.TransactionDateTime.AddHours(7).ToString(),
                        a.Symbol,
                        a.TransactionNumber.ToString(),
                        a.TransactionType.ToString(),
                        a.Quantity.ToString("N8"),
                        a.Amount.ToString("N8")
                   }).ToList(),
            });

            return true;
        }

        private async Task SendEmailAsync(EmailTemplate emailTemplate)
        {
            emailTemplate.ToEmails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            emailTemplate.FromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            emailTemplate.FromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(emailTemplate);
        }
    }
}
