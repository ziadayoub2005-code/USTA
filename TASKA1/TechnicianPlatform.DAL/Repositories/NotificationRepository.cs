using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<int> CountUnreadAsync(int userId) =>
            await _dbSet.CountAsync(n => n.UserId == userId && !n.IsRead);

        // Unread first, then newest.
        public async Task<PageData<Notification>> GetPageAsync(int userId, int page, int pageSize) =>
            await _dbSet.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderBy(n => n.IsRead)
                .ThenByDescending(n => n.CreatedAt)
                .ToPageAsync(page, pageSize);

        // A user opens only his own notifications.
        public async Task<Notification?> GetForUserAsync(int id, int userId) =>
            await _dbSet.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        public async Task<List<Notification>> GetUnreadAsync(int userId) =>
            await _dbSet.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
    }
}
