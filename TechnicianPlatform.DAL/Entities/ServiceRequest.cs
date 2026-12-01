using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Entities
{
    public class ServiceRequest : BaseEntity
    {
        public int CustomerId { get; set; }
        public int TechnicianProfileId { get; set; }
        public string Description { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public int? CancelledByUserId { get; set; }
        public decimal? FinalPrice { get; set; }

        // The customer chose to pay cash; the payment is saved when the technician confirms he received it.
        public DateTime? CashRequestedAt { get; set; }
        public string? CancellationReason { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Time the customer asked for (null = as soon as possible).
        public DateTime? PreferredAt { get; set; }
        // Appointment proposed by the technician in the chat, with his estimated price; confirmed by the customer.
        public DateTime? ProposedAt { get; set; }
        public decimal? EstimatedPrice { get; set; }
        // The confirmed appointment (status Scheduled).
        public DateTime? ScheduledAt { get; set; }
        // First answer of the technician (a chat message or a proposal); stops the 30-minute expiry.
        public DateTime? TechnicianRespondedAt { get; set; }

        public User Customer { get; set; } = null!;
        public User? CancelledByUser { get; set; }
        public TechnicianProfile TechnicianProfile { get; set; } = null!;
        public Review? Review { get; set; }
        public Payment? Payment { get; set; }
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
        public ICollection<RequestPhoto> Photos { get; set; } = new List<RequestPhoto>();
    }
}