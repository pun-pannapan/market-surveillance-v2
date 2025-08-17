using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.InvestorTradePriceDifference.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.InvestorTradePriceDifference.Validators
{
    internal class InvestorTradePriceDifferenceQueryValidator : AbstractValidator<InvestorTradePriceDifferenceQuery>
    {
        public InvestorTradePriceDifferenceQueryValidator()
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
