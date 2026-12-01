using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Entities
{
    // One Admin decision. Names are copied at the time of the decision, so the log stays readable
    // even if an account is deleted later. Rows are never edited or removed.
    public class AdminActionLog : BaseEntity
    {
        public int? AdminId { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public AdminActionType Action { get; set; }
        public string TargetName { get; set; } = string.Empty;
        public int TargetId { get; set; }
        public string? Note { get; set; }

        public User? Admin { get; set; }
    }
}
