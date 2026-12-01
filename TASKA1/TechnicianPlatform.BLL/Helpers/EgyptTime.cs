namespace TechnicianPlatform.BLL.Helpers
{
    // Working hours are typed in Egypt time; dates are stored in UTC. These convert between the two.
    public static class EgyptTime
    {
        private static readonly TimeZoneInfo Zone = FindZone();

        public static DateTime ToEgypt(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

        public static DateTime ToUtc(DateTime egyptLocal) =>
            TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(egyptLocal, DateTimeKind.Unspecified), Zone);

        // Windows and Linux use different time zone ids.
        private static TimeZoneInfo FindZone()
        {
            foreach (var id in new[] { "Egypt Standard Time", "Africa/Cairo" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
            }
            return TimeZoneInfo.Local;
        }
    }
}
