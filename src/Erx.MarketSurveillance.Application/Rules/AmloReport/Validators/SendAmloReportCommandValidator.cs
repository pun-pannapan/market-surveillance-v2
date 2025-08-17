using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.AmloReport.Commands;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.AmloReport.Validators
{
    public class SendAmloReportCommandValidator : AbstractValidator<SendAmloReportEmailCommand>
    {
        public SendAmloReportCommandValidator()
        {
            RuleFor(e => e.DateTime)
              .Cascade(CascadeMode.Stop)
              .NotEmpty()
              .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
