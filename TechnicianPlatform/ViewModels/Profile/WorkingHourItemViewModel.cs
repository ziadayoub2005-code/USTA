using System;

namespace TechnicianPlatform.ViewModels.Profile
{
    public class WorkingHourItemViewModel
    {
        public DayOfWeek DayOfWeek { get; set; }
        public string DayName { get; set; } = string.Empty;
        public bool IsDayOff { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
    }
}
