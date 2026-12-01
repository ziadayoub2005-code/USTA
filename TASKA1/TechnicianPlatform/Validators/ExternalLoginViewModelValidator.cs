using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    // Same rules and messages as the customer registration form (the email comes from Google).
    public class ExternalLoginViewModelValidator : AbstractValidator<ExternalLoginViewModel>
    {
        public ExternalLoginViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName).ValidFullName(l, "Full Name");
            RuleFor(x => x.PhoneNumber).ValidPhone(l, "Phone Number");
        }
    }
}
