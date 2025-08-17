using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.StrReport.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.StrReport.Validators
{
    internal class StrReportQueryValidator : AbstractValidator<StrReportQuery>
    {
        public StrReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-ddTHH:mm:ss");
        }
    }
}
