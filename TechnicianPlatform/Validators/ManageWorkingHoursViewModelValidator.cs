using FluentValidation;
using Microsoft.Extensions.Localization;
using TechnicianPlatform.ViewModels.Profile;

namespace TechnicianPlatform.Validators
{
    // One row per weekday (no duplicates); each working day needs start and end, with end after start.
    public class ManageWorkingHoursViewModelValidator : AbstractValidator<ManageWorkingHoursViewModel>
    {
        public ManageWorkingHoursViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.WorkingHours)
                .Must(days => days.Select(d => d.DayOfWeek).Distinct().Count() == days.Count)
                .WithMessage(_ => l["Each day can appear only once."].Value);

            RuleForEach(x => x.WorkingHours).SetValidator(new WorkingHourItemViewModelValidator(l));
        }
    }

    public class WorkingHourItemViewModelValidator : AbstractValidator<WorkingHourItemViewModel>
    {
        public WorkingHourItemViewModelValidator(IStringLocalizer<SharedResource> l)
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.DayOfWeek).IsInEnum().WithMessage(_ => l.Message("{0} is not valid.", "Day"));

            When(x => !x.IsDayOff, () =>
            {
                RuleFor(x => x.StartTime)
                    .NotNull().WithMessage(x => l.Message("{0} is required.", "Start Time") + " (" + l[x.DayOfWeek.ToString()].Value + ")");

                RuleFor(x => x.EndTime)
                    .NotNull().WithMessage(x => l.Message("{0} is required.", "End Time") + " (" + l[x.DayOfWeek.ToString()].Value + ")")
                    .Must((model, end) => end > model.StartTime)
                    .WithMessage(x => l["End time must be after start time."].Value + " (" + l[x.DayOfWeek.ToString()].Value + ")")
                    .When(x => x.StartTime.HasValue);
            });
        }
    }
}
