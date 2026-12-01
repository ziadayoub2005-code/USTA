namespace TechnicianPlatform.DAL.Entities
{
    // Optional photo of the problem added by the customer (up to 3 per request).
    public class RequestPhoto : BaseEntity
    {
        public int ServiceRequestId { get; set; }
        public string FilePath { get; set; } = string.Empty;

        public ServiceRequest ServiceRequest { get; set; } = null!;
    }
}
