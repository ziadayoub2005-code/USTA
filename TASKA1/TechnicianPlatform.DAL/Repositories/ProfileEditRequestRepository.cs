using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ProfileEditRequestRepository : GenericRepository<ProfileEditRequest>, IProfileEditRequestRepository
    {
        public ProfileEditRequestRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<ProfileEditRequest?> GetWithProfileAsync(int id) =>
            await _dbSet.Include(e => e.TechnicianProfile).FirstOrDefaultAsync(e => e.Id == id);

        // Pending edits first, newest first inside each group.
        public async Task<PageData<ProfileEditRequest>> GetPageAsync(int page, int pageSize) =>
            await _dbSet
                .AsNoTracking()
                .Include(e => e.TechnicianProfile).ThenInclude(t => t.Category)
                .Include(e => e.Category)
                .OrderBy(e => e.Status == EditRequestStatus.Pending ? 0 : 1)
                .ThenByDescending(e => e.CreatedAt)
                .ToPageAsync(page, pageSize);
    }
}
