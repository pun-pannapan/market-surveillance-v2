using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.NegativeBalance.Commands;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Validators
{
    public class SendNegativeBalanceEmailCommandValidator : AbstractValidator<SendNegativeBalanceEmailCommand>
    {
        public SendNegativeBalanceEmailCommandValidator()
        {
            RuleFor(e => e.DateTime)
              .Cascade(CascadeMode.Stop)
              .NotEmpty()
              .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
