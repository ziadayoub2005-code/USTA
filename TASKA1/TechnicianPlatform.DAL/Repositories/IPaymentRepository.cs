using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<decimal> SumForTechnicianAsync(int technicianUserId, DateTime fromUtc, DateTime toUtc);
        Task<decimal> SumAllAsync();
        Task<PageData<Payment>> GetPageAsync(int page, int pageSize);
    }
}
