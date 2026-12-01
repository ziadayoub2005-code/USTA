using System.Text.RegularExpressions;
using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    // Shared FluentValidation rules, matching the database constraints in TechnicianPlatform.DAL.
    // Every message uses the one format per error type ("{0} is required." ...) and goes through
    // Resources/SharedResource.ar.resx, so it is shown in Arabic when the interface is Arabic.
    // Messages ignore the model instance (_ =>), so the browser (client-side) validation shows them too.
    public static class RuleBuilderExtensions
    {
        public const string PhonePattern = @"^[0-9]{10,15}$";
        public const string LettersAndSpacesPattern = @"^[a-zA-Z؀-ۿ\s]+$";

        public static string Message(this IStringLocalizer l, string template, string field, params object[] args)
        {
            var values = new List<object> { l[field].Value };
            values.AddRange(args);
            return string.Format(l[template].Value, values.ToArray());
        }

        public static IRuleBuilderOptions<T, string> RequiredText<T>(this IRuleBuilder<T, string> rule, IStringLocalizer l, string field) =>
            rule.NotEmpty().WithMessage(_ => l.Message("{0} is required.", field));

        public static IRuleBuilderOptions<T, string?> MinLength<T>(this IRuleBuilder<T, string?> rule, IStringLocalizer l, string field, int min) =>
            rule.MinimumLength(min).WithMessage(_ => l.Message("{0} must be at least {1} characters.", field, min));

        public static IRuleBuilderOptions<T, string?> MaxLength<T>(this IRuleBuilder<T, string?> rule, IStringLocalizer l, string field, int max) =>
            rule.MaximumLength(max).WithMessage(_ => l.Message("{0} cannot exceed {1} characters.", field, max));

        public static IRuleBuilderOptions<T, string> ValidFullName<T>(this IRuleBuilder<T, string> rule, IStringLocalizer l, string field) =>
            rule.NotEmpty().WithMessage(_ => l.Message("{0} is required.", field))
                .MinimumLength(3).WithMessage(_ => l.Message("{0} must be at least {1} characters.", field, 3))
                .MaximumLength(150).WithMessage(_ => l.Message("{0} cannot exceed {1} characters.", field, 150))
                .Matches(LettersAndSpacesPattern).WithMessage(_ => l.Message("{0} must contain letters and spaces only.", field));

        public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule, IStringLocalizer l, string field) =>
            rule.NotEmpty().WithMessage(_ => l.Message("{0} is required.", field))
                .EmailAddress().WithMessage(_ => l.Message("{0} is not valid.", field))
                .MaximumLength(256).WithMessage(_ => l.Message("{0} cannot exceed {1} characters.", field, 256));

        // Digits only, 10 to 15 digits (an Egyptian mobile number has 11).
        public static IRuleBuilderOptions<T, string> ValidPhone<T>(this IRuleBuilder<T, string> rule, IStringLocalizer l, string field) =>
            rule.NotEmpty().WithMessage(_ => l.Message("{0} is required.", field))
                .Matches(PhonePattern).WithMessage(_ => l.Message("{0} is not valid.", field));

        // Same rules as Identity in Program.cs: 8+ characters, uppercase, lowercase, digit, symbol.
        public static IRuleBuilderOptions<T, string> ValidPassword<T>(this IRuleBuilder<T, string> rule, IStringLocalizer l, string field) =>
            rule.NotEmpty().WithMessage(_ => l.Message("{0} is required.", field))
                .MaximumLength(100).WithMessage(_ => l.Message("{0} cannot exceed {1} characters.", field, 100))
                .Matches(PasswordRules.Pattern).WithMessage(_ => l[PasswordRules.Message].Value);

        public static IRuleBuilderOptions<T, double?> ValidLatitude<T>(this IRuleBuilder<T, double?> rule, IStringLocalizer l, string field) =>
            rule.InclusiveBetween(-90.0, 90.0).WithMessage(_ => l.Message("{0} must be between {1} and {2}.", field, -90, 90));

        public static IRuleBuilderOptions<T, double?> ValidLongitude<T>(this IRuleBuilder<T, double?> rule, IStringLocalizer l, string field) =>
            rule.InclusiveBetween(-180.0, 180.0).WithMessage(_ => l.Message("{0} must be between {1} and {2}.", field, -180, 180));

        // At most 2 digits after the decimal point (database type decimal(18,2)).
        public static IRuleBuilderOptions<T, decimal> TwoDecimals<T>(this IRuleBuilder<T, decimal> rule, IStringLocalizer l, string field) =>
            rule.PrecisionScale(18, 2, true).WithMessage(_ => l.Message("{0} can have at most 2 decimal places.", field));
    }
}
