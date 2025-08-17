using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.QuantityDifference.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Validators
{
    internal class QuantityDifferenceQueryValidator : AbstractValidator<QuantityDifferenceQuery>
    {
        public QuantityDifferenceQueryValidator()
        {
            RuleFor(e => e.FromDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-ddTHH:mm:ss");

            RuleFor(e => e.ToDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .NullableDateTimeFormat("yyyy-MM-ddTHH:mm:ss");
        }
    }
}
