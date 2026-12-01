using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    // Same password rules and messages as registration.
    public class ResetPasswordViewModelValidator : AbstractValidator<ResetPasswordViewModel>
    {
        public ResetPasswordViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Password).ValidPassword(l, "New Password");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage(_ => l.Message("{0} is required.", "Confirm Password"))
                .Equal(x => x.Password).WithMessage(_ => string.Format(l["{0} does not match {1}."].Value, l["Confirm Password"].Value, l["New Password"].Value));
        }
    }
}
