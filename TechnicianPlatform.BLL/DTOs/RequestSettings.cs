namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "Requests" section of appsettings.json (team decisions).
    public class RequestSettings
    {
        // A Pending request with no answer from the technician ends as Expired after this many minutes.
        public int ResponseMinutes { get; set; } = 30;

        // A Scheduled request not started this many minutes after its appointment ends as NoShow.
        public int NoShowGraceMinutes { get; set; } = 30;

        // A customer can ask for an appointment up to this many days ahead.
        public int MaxScheduleDays { get; set; } = 7;
    }
}
