using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ServiceCategoryRepository : GenericRepository<ServiceCategory>, IServiceCategoryRepository
    {
        public ServiceCategoryRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<List<ServiceCategory>> GetActiveAsync() =>
            await _dbSet.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();

        public async Task<List<ServiceCategory>> GetAllWithTechniciansAsync() =>
            await _dbSet.AsNoTracking().Include(c => c.TechnicianProfiles).OrderBy(c => c.Name).ToListAsync();

        public async Task<bool> IsActiveAsync(int id) =>
            await _dbSet.AnyAsync(c => c.Id == id && c.IsActive);

        public async Task<bool> NameExistsAsync(string name, int exceptId) =>
            await _dbSet.AnyAsync(c => c.Name == name && c.Id != exceptId);
    }
}
