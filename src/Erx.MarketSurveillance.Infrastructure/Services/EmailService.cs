using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Infrastructure.Options;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using Serilog;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Infrastructure.Services
{
    internal class EmailService : IEmailService
    {
        private readonly ISendGridClient _client;
        private readonly SendGridOptions _options;
        private readonly ILogger _logger;

        public EmailService(ISendGridClient client, IOptions<SendGridOptions> options, ILogger logger)
        {
            _client = client;
            _logger = logger;
            _options = options.Value;
        }

        public async Task<bool> SendTemplateEmailAsync(EmailTemplate template)
        {
            _logger
                .ForContext("Options", _options, true);
            if (!_options.IsEnabled)
            {
                _logger
                    .ForContext("Options", _options, true)
                    .Information("SendGrid disabled - {0}", template.ReportName);
                return true;
            }

            var message = new SendGridMessage
            {
                TemplateId = _options.TemplateId,
                From = new EmailAddress(template.FromEmail, template.FromName)
            };
            message.AddTos(template.ToEmails.Select(e => new EmailAddress(e)).ToList());
            message.SetTemplateData(new
            {
                reportName = template.ReportName,
                body = template.Body,
                table = new
                {
                    headers = template.Headers,
                    data = template.Data
                }
            });
            var response = await _client.SendEmailAsync(message);
            var isSendEmailSuccess = response.StatusCode == HttpStatusCode.Accepted;

            if (!isSendEmailSuccess)
            {
                var body = await response.Body.ReadAsStringAsync();
                var bodyDictionary = await response.DeserializeResponseBodyAsync(response.Body);
                _logger
                    .ForContext("Response", body)
                    .ForContext("Body", bodyDictionary)
                    .Warning("Send email failed: {Status}", response.StatusCode.ToString());
            }

            _logger
                .ForContext("Options", _options, true)
                .Information("Sending {ReportName} Email: {Success}", template.ReportName, isSendEmailSuccess);
            return isSendEmailSuccess;
        }

        public async Task<bool> SendTemplateEmailAsync(StrReportTemplate template)
        {
            if (!_options.IsEnabled) return true;
            var message = new SendGridMessage
            {
                TemplateId = _options.StrTemplateId,
                From = new EmailAddress(template.FromEmail, template.FromName)
            };
            message.AddTos(template.ToEmails.Select(e => new EmailAddress(e)).ToList());
            message.SetTemplateData(new
            {
                reportName = template.ReportName,
                tiers = template.Tiers.Select(e => new
                {
                    id = e.Id,
                    count = e.Count,
                    min = e.Min,
                    max = e.Max,
                    headers = e.Table?.Headers,
                    data = e.Table?.Data
                })
            });
            var response = await _client.SendEmailAsync(message);
            return response.StatusCode == HttpStatusCode.Accepted;
        }
    }
}
