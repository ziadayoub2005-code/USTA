using System;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.Status
{
    // Names follow TechnicianProfile and ServiceCategory (Name).
    public class TechnicianStatusViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public int CancellationsCount { get; set; }

        // Computed
        public bool CanReApply { get; set; }
        public int RemainingWaitingDays { get; set; }
        public int CompletedJobsCount { get; set; }
        public bool HasNationalIdUploaded { get; set; }
    }
}
