using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.FrequentOrder.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.FrequentOrder.Validators
{
    internal class FrequentOrderRuleQueryValidator : AbstractValidator<FrequentOrderRuleQuery>
    {
        public FrequentOrderRuleQueryValidator()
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
