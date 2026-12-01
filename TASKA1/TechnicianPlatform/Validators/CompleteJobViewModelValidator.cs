using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.ServiceRequest;

namespace TechnicianPlatform.Validators
{
    public class CompleteJobViewModelValidator : AbstractValidator<CompleteJobViewModel>
    {
        public CompleteJobViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage(_ => l["Request not found."].Value);

            // Final price: 0 or more (database check), at most 1000000 (kept from before), 2 decimal places.
            RuleFor(x => x.FinalPrice)
                .InclusiveBetween(0m, 1000000m).WithMessage(_ => l.Message("{0} must be between {1} and {2}.", "Final Price (EGP)", 0, 1000000))
                .TwoDecimals(l, "Final Price (EGP)");
        }
    }
}
