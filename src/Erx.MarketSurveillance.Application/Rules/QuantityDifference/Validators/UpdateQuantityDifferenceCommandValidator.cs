using Erx.MarketSurveillance.Application.ExtensionMethods;
using Erx.MarketSurveillance.Application.Rules.QuantityDifference.Commands;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Validators
{
    internal class UpdateQuantityDifferenceCommandValidator : AbstractValidator<UpdateQuantityDifferenceCommand>
    {
        public UpdateQuantityDifferenceCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
