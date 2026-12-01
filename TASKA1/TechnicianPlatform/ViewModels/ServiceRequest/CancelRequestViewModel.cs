using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Field names follow ServiceRequest (Id, Description, CancellationReason).
    public class CancelRequestViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsTechnician { get; set; }
        public bool WillCountTowardsCancellations { get; set; }

        [MaxLength(500, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Cancellation Reason")]
        public string? CancellationReason { get; set; }
    }
}
