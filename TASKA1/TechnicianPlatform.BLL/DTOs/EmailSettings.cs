namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "Email" section of appsettings.json. The password is NOT in appsettings.json:
    // the team puts the Gmail App Password in User Secrets ("Email:Password").
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Address of the site, used for links inside notification emails.
        public string SiteUrl { get; set; } = string.Empty;
    }
}
