using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.ViewModels.ServiceRequest;

namespace TechnicianPlatform.ViewModels.Home
{
    // Technician home (T-35): stats, active job and latest requests. No online switch, no bidding.
    public class TechnicianHomeViewModel
    {
        public string DisplayName { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        // Working hours are required: without them customers cannot find or send requests to him.
        public bool HasWorkingHours { get; set; }
        public int NoShowCount { get; set; }

        // Computed
        public int CompletedJobsCount { get; set; }
        public double AverageRating { get; set; }
        public decimal TodayEarnings { get; set; }

        public ServiceRequestItemViewModel? ActiveJob { get; set; }
        public List<ServiceRequestItemViewModel> Jobs { get; set; } = new();
    }
}
