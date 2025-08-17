using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.NegativeBalance.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Validators
{
    public class NegativeBalanceQueryValidator : AbstractValidator<NegativeBalanceQuery>
    {
        public NegativeBalanceQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-ddTHH:mm:ss");
        }
    }
}
