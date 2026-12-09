using System.Text.Encodings.Web;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly EmailSettings _emailSettings;

        public NotificationService(
            INotificationRepository notificationRepository,
            IUserRepository userRepository,
            IEmailService emailService,
            EmailSettings emailSettings)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _emailSettings = emailSettings;
        }

        public async Task NotifyAsync(int userId, string messageKey, int? serviceRequestId, bool sendEmail, string? url = null)
        {
            _notificationRepository.Add(new Notification
            {
                UserId = userId,
                MessageKey = messageKey,
                ServiceRequestId = serviceRequestId,
                Url = url ?? (serviceRequestId.HasValue ? "/requests/" + serviceRequestId.Value : "/notifications"),
                CreatedAt = DateTime.UtcNow
            });
            await _notificationRepository.SaveChangesAsync();

            if (sendEmail)
                await SendEmailAsync(userId);
        }

        public async Task NotifyAdminsAsync(string messageKey, int? serviceRequestId, bool sendEmail, string? url = null)
        {
            var adminIds = await _userRepository.GetIdsInRoleAsync(UserRole.Admin.ToString());
            foreach (var adminId in adminIds)
                await NotifyAsync(adminId, messageKey, serviceRequestId, sendEmail, url ?? (serviceRequestId.HasValue ? "/admin/requestdetails/" + serviceRequestId.Value : "/admin"));
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _notificationRepository.CountUnreadAsync(userId);
        }

        public async Task<PagedResult<Notification>> GetPageAsync(int userId, int page, int pageSize)
        {
            var data = await _notificationRepository.GetPageAsync(userId, page, pageSize);
            return PagedResult<Notification>.From(data, pageSize);
        }

        public async Task<string?> OpenAsync(int notificationId, int userId)
        {
            var notification = await _notificationRepository.GetForUserAsync(notificationId, userId);
            if (notification == null)
                return null;

            notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync();
            return notification.Url;
        }

        public async Task MarkAllReadAsync(int userId)
        {
            foreach (var notification in await _notificationRepository.GetUnreadAsync(userId))
                notification.IsRead = true;
            await _notificationRepository.SaveChangesAsync();
        }

        // A short email in Arabic and English with a link to the notifications page (the details are on the site).
        private async Task SendEmailAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.Email) || user.IsDeleted)
                return;

            var link = HtmlEncoder.Default.Encode(_emailSettings.SiteUrl.TrimEnd('/') + "/notifications");
            var body =
                "<div style=\"font-family:Arial,sans-serif;font-size:15px;color:#1f2937;max-width:520px\">" +
                "<h2 style=\"color:#1D2B44\">Usta · أسطى</h2>" +
                "<p dir=\"rtl\">لديك إشعار جديد على أسطى. افتح الموقع لمعرفة التفاصيل.</p>" +
                "<p dir=\"ltr\">You have a new notification on Usta. Open the site to see the details.</p>" +
                $"<p><a href=\"{link}\" style=\"display:inline-block;background:#FFC400;color:#1D2B44;font-weight:bold;padding:10px 22px;border-radius:8px;text-decoration:none\">أسطى / Usta</a></p>" +
                "</div>";

            await _emailService.SendAsync(user.Email, "أسطى: إشعار جديد / Usta: New notification", body);
        }
    }
}
