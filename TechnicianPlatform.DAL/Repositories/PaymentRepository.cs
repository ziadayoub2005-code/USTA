using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<decimal> SumForTechnicianAsync(int technicianUserId, DateTime fromUtc, DateTime toUtc) =>
            await _dbSet
                .Where(p => p.ServiceRequest.TechnicianProfile.UserId == technicianUserId
                         && p.PaidAt >= fromUtc && p.PaidAt < toUtc)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

        public async Task<decimal> SumAllAsync() =>
            await _dbSet.SumAsync(p => (decimal?)p.Amount) ?? 0;

        public async Task<PageData<Payment>> GetPageAsync(int page, int pageSize) =>
            await _dbSet
                .AsNoTracking()
                .Include(p => p.ServiceRequest).ThenInclude(r => r.Customer)
                .OrderByDescending(p => p.PaidAt)
                .ToPageAsync(page, pageSize);

        public async Task<decimal> SumPlatformEarningsAsync() =>
            await _dbSet.SumAsync(p => (decimal?)(p.CustomerFee + p.TechnicianCommission)) ?? 0;

        public async Task<PageData<Payment>> GetNeedingReviewPageAsync(int page, int pageSize) =>
            await _dbSet
                .AsNoTracking()
                .Include(p => p.ServiceRequest).ThenInclude(r => r.TechnicianProfile)
                .Where(p => p.NeedsReview && p.ReviewedAt == null)
                .OrderBy(p => p.PaidAt)
                .ToPageAsync(page, pageSize);

        public Task<List<Payment>> GetForTechnicianAsync(int technicianProfileId) =>
            _dbSet
                .AsNoTracking()
                .Include(p => p.ServiceRequest)
                .Where(p => p.ServiceRequest.TechnicianProfileId == technicianProfileId)
                .OrderByDescending(p => p.PaidAt)
                .ToListAsync();
    }
}
