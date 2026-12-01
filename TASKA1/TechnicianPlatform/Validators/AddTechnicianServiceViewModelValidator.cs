using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Profile;

namespace TechnicianPlatform.Validators
{
    public class AddTechnicianServiceViewModelValidator : AbstractValidator<AddTechnicianServiceViewModel>
    {
        public AddTechnicianServiceViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Name)
                .RequiredText(l, "Service Name")
                .MinLength(l, "Service Name", 3)
                .MaxLength(l, "Service Name", 150);

            // Price > 0 (database check), at most 100000 (kept from before), 2 decimal places.
            RuleFor(x => x.Price)
                .InclusiveBetween(0.01m, 100000m).WithMessage(_ => l.Message("{0} must be between {1} and {2}.", "Price (EGP)", "0.01", "100000"))
                .TwoDecimals(l, "Price (EGP)");
        }
    }
}
