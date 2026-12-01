using System.Text.RegularExpressions;

namespace TechnicianPlatform.BLL.Helpers
{
    // Team decision: customer and technician talk only inside Taska. A chat message that shares a phone number,
    // an email, a link or asks to move to another app is refused, and the Admins are notified at once.
    public static class ChatContentFilter
    {
        // 8 or more digits, also Arabic-Indic digits, possibly split by spaces, dots or dashes (01 234 567 89).
        private static readonly Regex PhoneNumber = new(@"(?:[0-9٠-٩][\s.\-_/]*){8,}", RegexOptions.Compiled);

        private static readonly Regex Email = new(@"[A-Za-z0-9._%+\-]+\s*(@|\(at\)|\[at\])\s*[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex Link = new(@"(https?://|www\.|\b[a-z0-9\-]+\.(com|net|org|me|eg|io|link|ly)\b)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly string[] Words =
        {
            "whatsapp", "whats app", "watsapp", "telegram", "viber", "messenger", "signal", "instagram", "facebook",
            "واتس", "واتساب", "وتساب", "تليجرام", "تلجرام", "فايبر", "ماسنجر", "انستا", "فيسبوك", "فيس بوك",
            "رقمي", "رقم تليفوني", "رقم موبايلي", "نمرتي", "كلمني على", "كلمني ع", "ابعتلي على", "call me", "my number"
        };

        public static bool ContainsContactInfo(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return false;

            if (PhoneNumber.IsMatch(body) || Email.IsMatch(body) || Link.IsMatch(body))
                return true;

            var lower = body.ToLowerInvariant();
            return Words.Any(w => lower.Contains(w));
        }
    }
}
