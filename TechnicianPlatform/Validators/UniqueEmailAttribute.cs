using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.Validators
{
    // Custom validation attribute (same technique as the course demo's UniqueNameAttribute):
    // the error appears under the Email field before the action runs.
    // The service asks the BLL (not the DbContext) so the Presentation layer never touches the database.
    // AccountService still checks again when it creates the account (final guard), and the database has a unique index.
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var email = value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(email))
                return ValidationResult.Success; // "required" is checked by its own rule

            var accountService = (IAccountService?)validationContext.GetService(typeof(IAccountService));
            if (accountService == null)
                return ValidationResult.Success;

            // ValidationAttribute is synchronous; ASP.NET Core has no synchronization context, so waiting here is safe.
            var inUse = accountService.IsEmailInUseAsync(email).GetAwaiter().GetResult();
            if (!inUse)
                return ValidationResult.Success;

            // A custom attribute translates its own message (MVC only translates its built-in attributes).
            var localizer = (IStringLocalizer<SharedResource>?)validationContext.GetService(typeof(IStringLocalizer<SharedResource>));
            return new ValidationResult(localizer?[ErrorMessage ?? string.Empty] ?? ErrorMessage);
        }
    }
}
