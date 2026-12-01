using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Field names follow the entities: ServiceRequest, TechnicianProfile (DisplayName, WorkArea), ServiceCategory (Name).
    public class CreateServiceRequestViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        public int TechnicianProfileId { get; set; }

        // Display only (TechnicianProfile.DisplayName / ServiceCategory.Name / TechnicianProfile.WorkArea)
        public string DisplayName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string WorkArea { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(2000, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Problem Description")]
        public string Description { get; set; } = string.Empty;

        // No default location: it must come from the customer's browser (FR-21).
        [Required(ErrorMessage = "{0} is required.")]
        [Range(-90, 90, ErrorMessage = "{0} must be between {1} and {2}.")]
        [Display(Name = "Latitude")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Range(-180, 180, ErrorMessage = "{0} must be between {1} and {2}.")]
        [Display(Name = "Longitude")]
        public double? Longitude { get; set; }

        // Empty = as soon as possible. Otherwise a time inside the technician's working hours, up to 7 days ahead
        // (checked by ServiceRequestService). Typed in Egypt time.
        [Display(Name = "Preferred Time")]
        public DateTime? PreferredAt { get; set; }

        // Optional photos of the problem: up to 3, jpg / png / webp, 5 MB each.
        [Display(Name = "Photos of the problem")]
        public List<IFormFile>? Photos { get; set; }
    }
}
