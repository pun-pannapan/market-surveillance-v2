using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.AmloReport.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.AmloReport.Validators
{
    public class AmloReportQueryValidator : AbstractValidator<AmloReportQuery>
    {
        public AmloReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-ddTHH:mm:ss");
        }
    }
}
