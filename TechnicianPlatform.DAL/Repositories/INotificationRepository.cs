using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<int> CountUnreadAsync(int userId);
        Task<PageData<Notification>> GetPageAsync(int userId, int page, int pageSize);
        Task<Notification?> GetForUserAsync(int id, int userId);
        Task<List<Notification>> GetUnreadAsync(int userId);
    }
}
