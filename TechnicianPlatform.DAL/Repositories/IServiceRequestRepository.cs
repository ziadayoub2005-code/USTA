using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IServiceRequestRepository : IGenericRepository<ServiceRequest>
    {
        Task<ServiceRequest?> GetWithTechnicianAsync(int id);
        Task<ServiceRequest?> GetWithReviewAsync(int id);
        Task<ServiceRequest?> GetWithPaymentAsync(int id);
        Task<ServiceRequest?> GetDetailsAsync(int id);
        Task<ServiceRequest?> GetActiveJobAsync(int technicianUserId);
        Task<bool> IsPartyAsync(int id, int userId);
        Task<int> CountAsync(params RequestStatus[] statuses);
        Task<int> CountCompletedForTechnicianAsync(int technicianProfileId);
        Task<List<ServiceRequest>> GetLatestForUserAsync(int userId, int count);
        Task<PageData<ServiceRequest>> GetCustomerPageAsync(int customerId, RequestStatus? status, int page, int pageSize);
        Task<PageData<ServiceRequest>> GetTechnicianPageAsync(int technicianProfileId, RequestStatus? status, int page, int pageSize);

        // Sending rules and timeouts
        Task<bool> HasOpenRequestAsync(int customerId, int technicianProfileId);
        Task<bool> HasAnyRequestAsync(int customerId, int technicianProfileId);

        // A Completed request of this customer with no payment yet.
        Task<bool> HasUnpaidCompletedAsync(int customerId);
        Task<bool> IsTechnicianBusyAsync(int technicianProfileId);
        Task<bool> HasOpenRequestsForUserAsync(int userId);
        Task<List<ServiceRequest>> GetPendingToExpireAsync(DateTime createdBefore, DateTime nowUtc);
        Task<List<ServiceRequest>> GetScheduledNoShowsAsync(DateTime scheduledBefore);

        // Admin
        Task<List<ServiceRequest>> GetRecentAsync(int count);
        Task<PageData<ServiceRequest>> GetAdminPageAsync(RequestStatus? status, int page, int pageSize);
        Task<ServiceRequest?> GetAdminDetailsAsync(int id);
    }
}
