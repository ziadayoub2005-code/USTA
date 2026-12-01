namespace TechnicianPlatform.DAL.Enums
{
    // Team decision (request lifecycle): Pending -> Scheduled (appointment agreed in the chat) -> InProgress (the technician
    // arrived and pressed "start work") -> Completed. Pending can also end as Rejected or Expired (no answer in time);
    // Scheduled ends as NoShow when the technician does not arrive. Cancelled: by either party before Completed.
    public enum RequestStatus
    {
        Pending,
        Scheduled,
        InProgress,
        Completed,
        Rejected,
        Cancelled,
        Expired,
        NoShow
    }
}
