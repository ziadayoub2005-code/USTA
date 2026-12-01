using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // The technician records the appointment agreed in the chat and his estimated price (both required).
    // Field names follow ServiceRequest (ScheduledAt, EstimatedPrice).
    public class ProposeAppointmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Appointment")]
        public DateTime? ScheduledAt { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Range(1, 1000000, ErrorMessage = "{0} must be between {1} and {2}.")]
        [Display(Name = "Estimated Price")]
        public decimal? EstimatedPrice { get; set; }
    }
}
