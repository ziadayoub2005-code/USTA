using System;

namespace TechnicianPlatform.BLL.DTOs
{
    public class WorkingHourDto
    {
        public DayOfWeek DayOfWeek { get; set; }
        public bool IsDayOff { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
    }
}
