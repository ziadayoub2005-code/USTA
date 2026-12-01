using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IWalletRepository : IGenericRepository<WalletEntry>
    {
        Task<decimal> GetBalanceAsync(int userId);
        Task<bool> ReferenceExistsAsync(string stripeReference);
        Task<PageData<WalletEntry>> GetPageAsync(int userId, int page, int pageSize);
    }
}
