using System.Globalization;

namespace TechnicianPlatform.Helpers
{
    // One date format for every page. Dates are stored in UTC and shown in Egypt time.
    // Month names follow the interface language (نوفمبر / Nov); the calendar is Gregorian and digits stay 0-9.
    public static class DateText
    {
        private static readonly TimeZoneInfo EgyptTime = FindEgyptTimeZone();
        private static readonly CultureInfo Arabic = new("ar-EG");
        private static readonly CultureInfo English = new("en");

        public static string? Date(DateTime? utc) => Format(utc, "dd MMM yyyy");          // 14 Nov 2026
        public static string? DateTime(DateTime? utc) => Format(utc, "dd MMM yyyy, HH:mm"); // 14 Nov 2026, 01:03
        public static string? ShortDate(DateTime? utc) => Format(utc, "dd MMM");           // 14 Nov
        public static string? ShortDateTime(DateTime? utc) => Format(utc, "dd MMM, HH:mm"); // 14 Nov, 01:03
        public static string? Time(DateTime? utc) => Format(utc, "HH:mm");                 // 01:03

        // Now in Egypt time (limits of the date pickers, which are typed in Egypt time).
        public static System.DateTime EgyptNow() => TimeZoneInfo.ConvertTimeFromUtc(System.DateTime.UtcNow, EgyptTime);

        private static string? Format(DateTime? utc, string pattern)
        {
            if (utc == null)
                return null;

            var local = TimeZoneInfo.ConvertTimeFromUtc(System.DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), EgyptTime);
            var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? Arabic : English;
            return local.ToString(pattern, culture.DateTimeFormat);
        }

        // Windows and Linux use different time zone ids.
        private static TimeZoneInfo FindEgyptTimeZone()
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
