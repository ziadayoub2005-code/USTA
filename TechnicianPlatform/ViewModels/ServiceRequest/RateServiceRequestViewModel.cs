using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Field names follow Review (ServiceRequestId, Stars, Comment),
    // TechnicianProfile (DisplayName) and ServiceCategory (Name).
    public class RateServiceRequestViewModel
    {
        public int ServiceRequestId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [Range(1, 5, ErrorMessage = "{0} must be between {1} and {2}.")]
        [Display(Name = "Stars")]
        public int Stars { get; set; } = 5;

        [MaxLength(1000, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Comment")]
        public string? Comment { get; set; }
    }
}
