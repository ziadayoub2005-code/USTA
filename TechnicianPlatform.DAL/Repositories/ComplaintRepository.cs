using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ComplaintRepository : GenericRepository<Complaint>, IComplaintRepository
    {
        public ComplaintRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<List<Complaint>> GetByUserAsync(int userId) =>
            await _dbSet
                .AsNoTracking()
                .Where(c => c.SubmittedByUserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

        public async Task<Complaint?> GetDetailsAsync(int id) =>
            await _dbSet
                .Include(c => c.SubmittedByUser)
                .Include(c => c.HandledByAdmin)
                .FirstOrDefaultAsync(c => c.Id == id);

        // Open complaints first, newest first inside each group.
        public async Task<PageData<Complaint>> GetPageAsync(ComplaintStatus? status, int page, int pageSize)
        {
            var query = _dbSet.AsNoTracking().Include(c => c.SubmittedByUser).AsQueryable();
            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            return await query
                .OrderBy(c => c.Status == ComplaintStatus.Open ? 0 : 1)
                .ThenByDescending(c => c.CreatedAt)
                .ToPageAsync(page, pageSize);
        }
    }
}
