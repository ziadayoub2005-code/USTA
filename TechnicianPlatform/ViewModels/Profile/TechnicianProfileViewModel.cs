using System;
using System.Collections.Generic;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.Profile
{
    // The technician's own profile page. Names follow TechnicianProfile, User (Email) and ServiceCategory (Name).
    public class TechnicianProfileViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string WorkArea { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string Name { get; set; } = string.Empty;
        public ApprovalStatus ApprovalStatus { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public int CancellationsCount { get; set; }
        public DateTime CreatedAt { get; set; }

        // Computed
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedJobsCount { get; set; }
        public bool HasPendingEditRequest { get; set; }

        public List<TechnicianServiceItemViewModel> Services { get; set; } = new();
        public List<WorkingHourItemViewModel> WorkingHours { get; set; } = new();
        public List<string> PortfolioPhotoUrls { get; set; } = new();
        // Id + path of each work photo, so the owner can delete one.
        public List<PortfolioPhotoItemViewModel> PortfolioPhotos { get; set; } = new();
        public List<TechnicianDocumentItemViewModel> Documents { get; set; } = new();
    }
}
