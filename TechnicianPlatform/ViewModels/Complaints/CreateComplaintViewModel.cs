using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Complaints
{
    // Field names follow Complaint (Subject, Details, ServiceRequestId).
    public class CreateComplaintViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(200, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Subject")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(2000, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Details")]
        public string Details { get; set; } = string.Empty;

        [Display(Name = "Request")]
        public int? ServiceRequestId { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
