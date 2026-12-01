using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<decimal> SumForTechnicianAsync(int technicianUserId, DateTime fromUtc, DateTime toUtc);
        Task<decimal> SumAllAsync();
        Task<PageData<Payment>> GetPageAsync(int page, int pageSize);

        // Commission + service fees: what the platform earned.
        Task<decimal> SumPlatformEarningsAsync();

        // Cash payments that need an Admin review (received amount below the estimated or final price).
        Task<PageData<Payment>> GetNeedingReviewPageAsync(int page, int pageSize);

        // All payments of one technician (cash and card), newest first, to compare them.
        Task<List<Payment>> GetForTechnicianAsync(int technicianProfileId);
    }
}
