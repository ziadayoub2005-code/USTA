using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class WalletRepository : GenericRepository<WalletEntry>, IWalletRepository
    {
        public WalletRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        // Summed in memory: a wallet has few rows, and this also works on SQLite (used by the tests).
        public async Task<decimal> GetBalanceAsync(int userId) =>
            (await _dbSet.Where(w => w.UserId == userId).Select(w => w.Amount).ToListAsync()).Sum();

        public Task<bool> ReferenceExistsAsync(string stripeReference) =>
            _dbSet.AnyAsync(w => w.StripeReference == stripeReference);

        public async Task<PageData<WalletEntry>> GetPageAsync(int userId, int page, int pageSize) =>
            await _dbSet.AsNoTracking()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.CreatedAt).ThenByDescending(w => w.Id)
                .ToPageAsync(page, pageSize);
    }
}
