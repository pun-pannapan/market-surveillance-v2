using System;
using System.Globalization;
using FluentValidation;

namespace Erx.MarketSurveillance.Application.ExtensionMethods
{
    public static class Validators
    {
        public static IRuleBuilderOptions<T, string> DateTimeFormat<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] formats)
        {
            return ruleBuilder
                .Must(e => DateTime.TryParseExact(e, formats, null, DateTimeStyles.None, out _))
                .WithMessage(e => "{PropertyName} ('{PropertyValue}') Invalid datetime format, use \"" + string.Join(" or ", formats) + "\" format");
        }

        public static IRuleBuilderOptions<T, string> NullableDateTimeFormat<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] formats)
        {
            return ruleBuilder
                .Must(e => e is null || DateTime.TryParseExact(e, formats, null, DateTimeStyles.None, out _))
                .WithMessage(e => "{PropertyName} ('{PropertyValue}') Invalid datetime format, use \"" + string.Join(" or ", formats) + "\" format");
        }

        public static IRuleBuilderOptions<T, string> Url<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Uri.TryCreate(e, UriKind.Absolute, out _))
                .WithMessage("'{PropertyValue}' invalid URL format");
        }

        public static IRuleBuilderOptions<T, string> Guid<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => System.Guid.TryParse(e, out _))
                .WithMessage("'{PropertyValue}' invalid format");
        }
    }
}
