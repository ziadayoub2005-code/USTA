using System.ComponentModel.DataAnnotations;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Field names follow Payment (ServiceRequestId, Method, Amount) and TechnicianProfile (DisplayName).
    // The name is kept (team convention). There are no card fields: the card is typed on Stripe's page.
    public class SimulatedPaymentViewModel
    {
        public int ServiceRequestId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal CustomerFee { get; set; }
        public decimal TotalPaid { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Payment Method")]
        public PaymentMethod Method { get; set; } = PaymentMethod.Card;
    }
}
