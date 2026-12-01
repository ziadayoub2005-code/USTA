using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Complaints
{
    // Admin answer (BR-16). Field names follow Complaint (Id, AdminResponse, ActionTaken).
    public class RespondComplaintViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(2000, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Admin Response")]
        public string AdminResponse { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(500, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Action Taken")]
        public string ActionTaken { get; set; } = string.Empty;
    }
}
