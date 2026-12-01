using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<User?> GetByPhoneAsync(string phoneNumber) =>
            await _dbSet.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);

        public async Task<User?> GetWithTechnicianProfileAsync(int userId) =>
            await _dbSet.Include(u => u.TechnicianProfile).FirstOrDefaultAsync(u => u.Id == userId);

        public async Task<User?> GetCustomerProfileAsync(int userId) =>
            await _dbSet
                .Include(u => u.CustomerRequests).ThenInclude(r => r.TechnicianProfile)
                .Include(u => u.GivenReviews)
                .FirstOrDefaultAsync(u => u.Id == userId);

        public async Task<bool> EmailExistsAsync(string email) =>
            await _dbSet.AnyAsync(u => u.Email == email);

        public async Task<bool> PhoneExistsAsync(string phoneNumber, int? exceptUserId = null) =>
            await _dbSet.AnyAsync(u => u.PhoneNumber == phoneNumber && u.Id != (exceptUserId ?? 0));

        public async Task<int> CountInRoleAsync(string roleName) =>
            await UserIdsInRole(roleName).CountAsync();

        public async Task<PageData<User>> GetPageInRoleAsync(string roleName, string? searchTerm, int page, int pageSize)
        {
            var ids = UserIdsInRole(roleName);
            var query = _dbSet.AsNoTracking().Where(u => ids.Contains(u.Id));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(u => u.FullName.Contains(term) || u.Email!.Contains(term) || u.PhoneNumber!.Contains(term));
            }

            return await query.OrderByDescending(u => u.CreatedAt).ToPageAsync(page, pageSize);
        }

        // Active, not deleted accounts in a role (for example the Admins who receive notifications).
        public async Task<List<int>> GetIdsInRoleAsync(string roleName)
        {
            var ids = UserIdsInRole(roleName);
            return await _dbSet.Where(u => ids.Contains(u.Id) && u.IsActive && !u.IsDeleted).Select(u => u.Id).ToListAsync();
        }

        public async Task<int> CountActiveInRoleAsync(string roleName)
        {
            var ids = UserIdsInRole(roleName);
            return await _dbSet.CountAsync(u => ids.Contains(u.Id) && u.IsActive && !u.IsDeleted);
        }

        // Deleted accounts whose owner asked to restore them, oldest request first.
        public async Task<PageData<User>> GetRestoreRequestsPageAsync(int page, int pageSize) =>
            await _dbSet.AsNoTracking()
                .Where(u => u.IsDeleted && u.RestoreRequestedAt != null)
                .OrderBy(u => u.RestoreRequestedAt)
                .ToPageAsync(page, pageSize);

        private IQueryable<int> UserIdsInRole(string roleName)
        {
            var normalized = roleName.ToUpperInvariant();
            return from ur in _dbContext.UserRoles
                   join r in _dbContext.Roles on ur.RoleId equals r.Id
                   where r.NormalizedName == normalized
                   select ur.UserId;
        }
    }
}
