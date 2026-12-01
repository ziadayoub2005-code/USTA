using Microsoft.AspNetCore.Identity;

namespace TechnicianPlatform.DAL.Entities
{
    public class User : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Deleted by its owner (team decision): the account is closed but all its data stays, so it can be restored
        // by an Admin later (after the owner asks for it) with its rating and history.
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public DateTime? RestoreRequestedAt { get; set; }

        // Stripe Connect (test mode) account the wallet is withdrawn to.
        public string? StripeAccountId { get; set; }

        public TechnicianProfile? TechnicianProfile { get; set; }
        public ICollection<ServiceRequest> CustomerRequests { get; set; } = new List<ServiceRequest>();
        public ICollection<Review> GivenReviews { get; set; } = new List<Review>();
        public ICollection<Complaint> SubmittedComplaints { get; set; } = new List<Complaint>();
        public ICollection<Complaint> HandledComplaints { get; set; } = new List<Complaint>();
        public ICollection<ChatMessage> SentMessages { get; set; } = new List<ChatMessage>();
        public ICollection<ChatMessage> ReceivedMessages { get; set; } = new List<ChatMessage>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}