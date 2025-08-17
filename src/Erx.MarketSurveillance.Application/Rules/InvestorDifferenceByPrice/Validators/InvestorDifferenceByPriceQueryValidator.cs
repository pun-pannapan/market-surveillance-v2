using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.InvestorDifferenceByPrice.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.InvestorDifferenceByPrice.Validators
{
    internal class InvestorDifferenceByPriceQueryValidator : AbstractValidator<InvestorDifferenceByPriceQuery>
    {
        public InvestorDifferenceByPriceQueryValidator()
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
