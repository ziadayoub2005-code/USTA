using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public class AdminActionLogRepository : GenericRepository<AdminActionLog>, IAdminActionLogRepository
    {
        public AdminActionLogRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        // Filter (Admin, decision) then newest first, 10 per page.
        public async Task<PageData<AdminActionLog>> GetPageAsync(int? adminId, AdminActionType? action, int page, int pageSize)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();
            if (adminId.HasValue)
                query = query.Where(a => a.AdminId == adminId.Value);
            if (action.HasValue)
                query = query.Where(a => a.Action == action.Value);

            return await query.OrderByDescending(a => a.CreatedAt).ToPageAsync(page, pageSize);
        }
    }
}
