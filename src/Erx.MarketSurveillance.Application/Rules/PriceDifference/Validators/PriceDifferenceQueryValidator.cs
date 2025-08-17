using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.PriceDifference.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.PriceDifference.Validators
{
    internal class PriceDifferenceQueryValidator : AbstractValidator<PriceDifferenceQuery>
    {
        public PriceDifferenceQueryValidator()
        {
            RuleFor(e => e.FromDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss");

            RuleFor(e => e.ToDateTime)
                .NullableDateTimeFormat("yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss");
        }
    }
}
