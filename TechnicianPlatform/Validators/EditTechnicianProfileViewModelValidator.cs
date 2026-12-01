using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Profile;

namespace TechnicianPlatform.Validators
{
    public class EditTechnicianProfileViewModelValidator : AbstractValidator<EditTechnicianProfileViewModel>
    {
        public EditTechnicianProfileViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.DisplayName)
                .RequiredText(l, "Display Name")
                .MinLength(l, "Display Name", 3)
                .MaxLength(l, "Display Name", 150);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage(_ => l.Message("{0} is required.", "Service Specialty"));

            RuleFor(x => x.WorkArea)
                .RequiredText(l, "Work Area")
                .MinLength(l, "Work Area", 3)
                .MaxLength(l, "Work Area", 200);

            RuleFor(x => x.ContactPhone).ValidPhone(l, "Contact Phone");

            RuleFor(x => x.Bio).MaxLength(l, "Bio", 1000);

            RuleFor(x => x.Latitude).ValidLatitude(l, "Latitude").When(x => x.Latitude.HasValue);
            RuleFor(x => x.Longitude).ValidLongitude(l, "Longitude").When(x => x.Longitude.HasValue);

            // Latitude and longitude are entered together or not at all.
            RuleFor(x => x.Latitude)
                .NotNull().WithMessage(_ => l["Latitude and Longitude must be entered together."].Value)
                .When(x => x.Longitude.HasValue);
            RuleFor(x => x.Longitude)
                .NotNull().WithMessage(_ => l["Latitude and Longitude must be entered together."].Value)
                .When(x => x.Latitude.HasValue);
        }
    }
}
