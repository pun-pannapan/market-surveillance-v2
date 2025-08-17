using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.StrReport.Commands;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.StrReport.Validators
{
    internal class SendStrReportEmailCommandValidator : AbstractValidator<SendStrReportEmailCommand>
    {
        public SendStrReportEmailCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
