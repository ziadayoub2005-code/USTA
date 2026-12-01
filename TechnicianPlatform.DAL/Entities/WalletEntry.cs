using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Entities
{
    // The wallet is the list of these rows; the balance is their sum. Rows are never edited or removed.
    public class WalletEntry : BaseEntity
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public WalletEntryType Type { get; set; }
        public int? ServiceRequestId { get; set; }

        // Stripe checkout session or transfer id. Unique, so a repeated webhook is not saved twice.
        public string? StripeReference { get; set; }

        public User User { get; set; } = null!;
        public ServiceRequest? ServiceRequest { get; set; }
    }
}
