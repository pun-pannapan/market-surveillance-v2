using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Application.Options;
using Erx.MarketSurveillance.Domain.DataTransferObjects;
using Erx.MarketSurveillance.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Commands
{
    public class SendQuantityDifferenceEmailCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class SendQuantityDifferenceEmailCommandHandler : IRequestHandler<SendQuantityDifferenceEmailCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IMarketSurveillanceConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IMarketSurveillanceRepository<MarketQuantityDifference> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly QuantityDifferenceOptions _options;

        public SendQuantityDifferenceEmailCommandHandler(
            ILogger logger,
            IOptions<QuantityDifferenceOptions> options,
            IMarketSurveillanceConfiguration configuration,
            IEmailService emailService,
            IMarketSurveillanceRepository<MarketQuantityDifference> repository,
            IDateTimeProvider dateTimeProvider)
        {
            _logger = logger;
            _configuration = configuration;
            _emailService = emailService;
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _options = options.Value;
        }

        public async Task<bool> Handle(SendQuantityDifferenceEmailCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var value = await _repository.GetEntityByIdAsync(datetime.ToString("yyyy-MM-dd"));
            if (value is null)
            {
                await SendNoResultNotificationAsync();
                return true;
            }
            await SendNotificationAsync(value);
            return true;
        }

        private async Task SendNoResultNotificationAsync()
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();
            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Quantity Difference",
                Body = "Not enough data to process",
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }

        private async Task SendNotificationAsync(MarketQuantityDifference value)
        {
            var emails = await _configuration.GetMarketSurveillanceToEmailsAsync();
            var fromEmail = await _configuration.GetMarketSurveillanceFromEmailAsync();
            var fromName = await _configuration.GetMarketSurveillanceFromNameAsync();

            var reportThreshold = value.Details.FirstOrDefault().ThresholdPercentageDifference;

            await _emailService.SendTemplateEmailAsync(new EmailTemplate
            {
                ReportName = "Quantity Difference",
                Body = $"Threshold: {reportThreshold:P}",
                Headers = new List<string>
                {
                    "Instrument",
                    $"{value.FromDateTime.AddHours(7):yyyy-MM-dd} Quantity",
                    $"{value.ToDateTime.AddHours(7):yyyy-MM-dd} Quantity",
                    "% Difference",
                    "Remarks"
                },
                Data = (
                    from o in value.Details
                    select new List<string>
                    {
                        o.InstrumentSymbol,
                        o.YesterdayVolume.ToString("F8"),
                        o.TodayVolume.ToString("F8"),
                        o.PercentageDifference.ToString("P"),
                        Math.Abs(o.PercentageDifference) > reportThreshold ? "Exceeded threshold" : "Normal"
                    }).ToList(),
                ToEmails = emails,
                FromEmail = fromEmail,
                FromName = fromName
            });
        }
    }
}
