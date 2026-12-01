using System;
using System.Collections.Generic;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Names follow User.
    public class CustomerProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        // Computed
        public int TotalRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int ReviewsCount { get; set; }
    }
}
