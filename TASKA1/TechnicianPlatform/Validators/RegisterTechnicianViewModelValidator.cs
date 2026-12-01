using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Validators
{
    public class RegisterTechnicianViewModelValidator : AbstractValidator<RegisterTechnicianViewModel>
    {
        public RegisterTechnicianViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName).ValidFullName(l, "Full Name");
            RuleFor(x => x.Email).ValidEmail(l, "Email Address");
            RuleFor(x => x.PhoneNumber).ValidPhone(l, "Account Phone Number");
            RuleFor(x => x.Password).ValidPassword(l, "Password");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage(_ => l.Message("{0} is required.", "Confirm Password"))
                .Equal(x => x.Password).WithMessage(_ => string.Format(l["{0} does not match {1}."].Value, l["Confirm Password"].Value, l["Password"].Value));

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage(_ => l.Message("{0} is required.", "Service Specialty"));

            RuleFor(x => x.WorkArea)
                .RequiredText(l, "Work Area")
                .MinLength(l, "Work Area", 3)
                .MaxLength(l, "Work Area", 200);

            RuleFor(x => x.ContactPhone).ValidPhone(l, "Contact Phone");

            RuleFor(x => x.Bio).MaxLength(l, "Bio", 1000);
        }
    }
}
