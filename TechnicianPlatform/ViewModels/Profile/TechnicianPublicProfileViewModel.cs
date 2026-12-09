using System;
using System.Collections.Generic;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Public profile seen by customers. The technician's phone is not shown here.
    public class TechnicianPublicProfileViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string WorkArea { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public int CancellationsCount { get; set; }
        public int NoShowCount { get; set; }

        // Can a customer send him a request right now (inside working hours, not at a job)? If not, why.
        public bool CanReceiveRequests { get; set; }
        public string? UnavailableReason { get; set; }

        // Computed
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }

        public List<TechnicianServiceItemViewModel> Services { get; set; } = new();
        public List<WorkingHourItemViewModel> WorkingHours { get; set; } = new();
        // Work photos are shown only to the technician, Admins and customers who have sent him a request.
        public bool CanSeeWorkPhotos { get; set; }
        public List<PortfolioPhotoItemViewModel> PortfolioPhotos { get; set; } = new();
        public List<TechnicianReviewItemViewModel> Reviews { get; set; } = new();
    }
}
