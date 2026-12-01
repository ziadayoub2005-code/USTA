using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.Validators
{
    // Custom validation attribute (same technique as the course demo's UniqueNameAttribute):
    // the error appears under the Phone field before the action runs. See UniqueEmailAttribute for the details.
    public class UniquePhoneAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var phone = value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(phone))
                return ValidationResult.Success;

            var accountService = (IAccountService?)validationContext.GetService(typeof(IAccountService));
            if (accountService == null)
                return ValidationResult.Success;

            var inUse = accountService.IsPhoneInUseAsync(phone).GetAwaiter().GetResult();
            if (!inUse)
                return ValidationResult.Success;

            // A custom attribute translates its own message (MVC only translates its built-in attributes).
            var localizer = (IStringLocalizer<SharedResource>?)validationContext.GetService(typeof(IStringLocalizer<SharedResource>));
            return new ValidationResult(localizer?[ErrorMessage ?? string.Empty] ?? ErrorMessage);
        }
    }
}
