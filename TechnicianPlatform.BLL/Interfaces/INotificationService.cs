using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.BLL.Interfaces
{
    // In-app notifications (bell) and, for important events, an email.
    public interface INotificationService
    {
        // messageKey: an English sentence that is a key in SharedResource.ar.resx.
        Task NotifyAsync(int userId, string messageKey, int? serviceRequestId, bool sendEmail, string? url = null);
        Task NotifyAdminsAsync(string messageKey, int? serviceRequestId, bool sendEmail, string? url = null);

        Task<int> GetUnreadCountAsync(int userId);
        Task<PagedResult<Notification>> GetPageAsync(int userId, int page, int pageSize);
        // Marks it read and returns where it leads (null if it is not the user's).
        Task<string?> OpenAsync(int notificationId, int userId);
        Task MarkAllReadAsync(int userId);
    }
}
