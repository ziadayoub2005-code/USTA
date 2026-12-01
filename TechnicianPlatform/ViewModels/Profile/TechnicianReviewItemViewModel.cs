using System;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Names follow Review and the reviewing customer's User.FullName.
    public class TechnicianReviewItemViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public int Stars { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
