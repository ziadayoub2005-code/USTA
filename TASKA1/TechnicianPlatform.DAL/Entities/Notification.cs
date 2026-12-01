namespace TechnicianPlatform.DAL.Entities
{
    // In-app notification (bell). MessageKey is an English sentence that is a key in SharedResource.ar.resx,
    // so it is shown in the interface language.
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public string MessageKey { get; set; } = string.Empty;
        public int? ServiceRequestId { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;

        public User User { get; set; } = null!;
    }
}
