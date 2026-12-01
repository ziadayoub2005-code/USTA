using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.BLL.Services
{
    // Sends email through Gmail SMTP (smtp.gmail.com:587, TLS) with the App Password from User Secrets.
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(EmailSettings settings, ILogger<SmtpEmailService> logger)
        {
            _settings = settings;
            _logger = logger;
        }

        public async Task<bool> SendAsync(string toEmail, string subject, string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(_settings.Password) || string.IsNullOrWhiteSpace(_settings.SenderEmail))
            {
                _logger.LogWarning("Email not sent: Email:SenderEmail or Email:Password is missing (User Secrets).");
                return false;
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                message.To.Add(toEmail);

                using var client = new SmtpClient(_settings.Host, _settings.Port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_settings.SenderEmail, _settings.Password)
                };

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                // The address is not logged; only the reason.
                _logger.LogError(ex, "Email could not be sent.");
                return false;
            }
        }
    }
}
