using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    public class RegisterCustomerViewModelValidator : AbstractValidator<RegisterCustomerViewModel>
    {
        public RegisterCustomerViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName).ValidFullName(l, "Full Name");
            RuleFor(x => x.Email).ValidEmail(l, "Email Address");
            RuleFor(x => x.PhoneNumber).ValidPhone(l, "Phone Number");
            RuleFor(x => x.Password).ValidPassword(l, "Password");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage(_ => l.Message("{0} is required.", "Confirm Password"))
                .Equal(x => x.Password).WithMessage(_ => string.Format(l["{0} does not match {1}."].Value, l["Confirm Password"].Value, l["Password"].Value));
        }
    }
}
