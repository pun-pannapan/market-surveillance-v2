using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade.Queries;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade.Validators
{
    internal class InvestorSelfTradeQueryValidator : AbstractValidator<InvestorSelfTradeQuery>
    {
        public InvestorSelfTradeQueryValidator()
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
