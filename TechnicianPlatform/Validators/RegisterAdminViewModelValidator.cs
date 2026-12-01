using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    // Same rules as the customer form; the admin code itself is checked on the server in AccountService.
    public class RegisterAdminViewModelValidator : AbstractValidator<RegisterAdminViewModel>
    {
        public RegisterAdminViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName).ValidFullName(l, "Full Name");
            RuleFor(x => x.Email).ValidEmail(l, "Email Address");
            RuleFor(x => x.PhoneNumber).ValidPhone(l, "Phone Number");
            RuleFor(x => x.Password).ValidPassword(l, "Password");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage(_ => l.Message("{0} is required.", "Confirm Password"))
                .Equal(x => x.Password).WithMessage(_ => string.Format(l["{0} does not match {1}."].Value, l["Confirm Password"].Value, l["Password"].Value));

            RuleFor(x => x.AdminCode)
                .NotEmpty().WithMessage(_ => l.Message("{0} is required.", "Admin Code"));
        }
    }
}
