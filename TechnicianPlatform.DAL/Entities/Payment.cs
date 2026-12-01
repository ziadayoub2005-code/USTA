using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Entities
{
    public class Payment : BaseEntity
    {
        public int ServiceRequestId { get; set; }
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }

        // Stripe Checkout session id of a card payment (null for cash). Unique, so a repeated webhook is not saved twice.
        public string? StripeSessionId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}