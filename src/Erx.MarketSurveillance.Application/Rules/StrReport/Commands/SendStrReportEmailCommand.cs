using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Rules.StrReport.Commands
{
    public class SendStrReportEmailCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class SendStrReportEmailCommandHandler : IRequestHandler<SendStrReportEmailCommand, bool>
    {
        private readonly IMarketSurveillanceRepository<StrReportHeader> _headerRepository;
        private readonly IMarketSurveillanceRepository<StrReportDetail> _detailRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;

        public SendStrReportEmailCommandHandler(
            IMarketSurveillanceRepository<StrReportHeader> headerRepository,
            IMarketSurveillanceRepository<StrReportDetail> detailRepository,
            IDateTimeProvider dateTimeProvider,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService)
        {
            _headerRepository = headerRepository;
            _detailRepository = detailRepository;
            _dateTimeProvider = dateTimeProvider;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<bool> Handle(SendStrReportEmailCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var headers = (await _headerRepository.QueryDefinitionAsync(e => e.Where(
                    f => f.ReportDate == datetime.ToString("yyyy-MM-dd")),
                cancellationToken))
                .OrderBy(e => e.Id)
                .ToList();

            if (headers is null || !headers.Any())
            {
                await SendNoResultNotificationAsync();
                return true;
            }

            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            var template = new StrReportTemplate
            {
                ReportName = "STR Report",
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName,
                Tiers = new List<Tier>()
            };

            foreach (var header in headers)
            {
                var details = (await _detailRepository.QueryDefinitionAsync(e => e.Where(
                        f => f.HeaderId == $"{header.Id}-{header.ReportDate}"),
                    cancellationToken))
                    .OrderBy(e => e.Total)
                    .ToList();

                template.Tiers.Add(new Tier
                {
                    Id = header.Id,
                    Min = header.Min.ToString("C", CultureInfo.GetCultureInfo("th-TH")),
                    Max = header.Max.HasValue ? header.Max.Value.ToString("C", CultureInfo.GetCultureInfo("th-TH")) : "Inf",
                    Count = details.Count.ToString(),
                    Table = new StrReportTable
                    {
                        Headers = new List<string>
                        {
                            "Account ID",
                            "Thai Baht",
                            "Token",
                            "Total"
                        },
                        Data = (from t in details
                                select new List<string>
                            {
                                t.AccountId.ToString(),
                                t.Fiat.ToString("C", CultureInfo.GetCultureInfo("th-TH")),
                                t.Token.ToString("C", CultureInfo.GetCultureInfo("th-TH")),
                                t.Total.ToString("C", CultureInfo.GetCultureInfo("th-TH")),
                            }).ToList()
                    }
                });
            }

            await _emailService.SendTemplateEmailAsync(template);

            return true;
        }

        private async Task SendNoResultNotificationAsync()
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "STR Report",
                Body = "No data found meet criteria",
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }

    }
}
