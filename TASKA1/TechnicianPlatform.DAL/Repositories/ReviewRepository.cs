using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<PageData<Review>> GetPageAsync(int page, int pageSize) =>
            await _dbSet
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.TechnicianProfile)
                .OrderByDescending(r => r.CreatedAt)
                .ToPageAsync(page, pageSize);
    }
}
