using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Entities
{
    public class Payment : BaseEntity
    {
        public int ServiceRequestId { get; set; }
        public PaymentMethod Method { get; set; }
        // Final price of the request (card), or the amount the technician says he received (cash).
        public decimal Amount { get; set; }

        // Commission (team decision): 10% of the amount, taken from the technician (platform revenue).
        public decimal TechnicianCommission { get; set; }

        // Cash: the received amount is below the estimated or the final price, so an Admin must look at it.
        public bool NeedsReview { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime PaidAt { get; set; }

        // Stripe Checkout session id of a card payment (null for cash). Unique, so a repeated webhook is not saved twice.
        public string? StripeSessionId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}