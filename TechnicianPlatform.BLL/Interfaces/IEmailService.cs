namespace TechnicianPlatform.BLL.Interfaces
{
    // Sends the account emails (email confirmation link, password reset link).
    public interface IEmailService
    {
        // Returns false when the email could not be sent (for example no App Password in User Secrets yet).
        Task<bool> SendAsync(string toEmail, string subject, string htmlBody);
    }
}
