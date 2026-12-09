using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ServiceRequestRepository : GenericRepository<ServiceRequest>, IServiceRequestRepository
    {
        public ServiceRequestRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<ServiceRequest?> GetWithTechnicianAsync(int id) =>
            await _dbSet.Include(r => r.TechnicianProfile).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<ServiceRequest?> GetWithReviewAsync(int id) =>
            await _dbSet.Include(r => r.Review).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<ServiceRequest?> GetWithPaymentAsync(int id) =>
            await _dbSet.Include(r => r.Payment).Include(r => r.TechnicianProfile).FirstOrDefaultAsync(r => r.Id == id);

        // Only the customer or the technician of the request can open it.
        // Who may see it (the customer or the technician) is decided by RequestPartyHandler in the web project.
        public async Task<ServiceRequest?> GetDetailsAsync(int id) =>
            await _dbSet
                .Include(r => r.Customer)
                .Include(r => r.TechnicianProfile).ThenInclude(tp => tp.Category)
                .Include(r => r.TechnicianProfile).ThenInclude(tp => tp.User)
                .Include(r => r.CancelledByUser)
                .Include(r => r.Review)
                .Include(r => r.Payment)
                .Include(r => r.Photos)
                .FirstOrDefaultAsync(r => r.Id == id);

        // The technician's current job: InProgress first, then the nearest Scheduled appointment.
        public async Task<ServiceRequest?> GetActiveJobAsync(int technicianUserId) =>
            await _dbSet
                .AsNoTracking()
                .Include(r => r.Customer)
                .Where(r => r.TechnicianProfile.UserId == technicianUserId
                         && (r.Status == RequestStatus.InProgress || r.Status == RequestStatus.Scheduled))
                .OrderBy(r => r.Status == RequestStatus.InProgress ? 0 : 1)
                .ThenBy(r => r.ScheduledAt)
                .FirstOrDefaultAsync();

        public async Task<bool> IsPartyAsync(int id, int userId) =>
            await _dbSet.AnyAsync(r => r.Id == id && (r.CustomerId == userId || r.TechnicianProfile.UserId == userId));

        // No status = all requests.
        public async Task<int> CountAsync(params RequestStatus[] statuses) =>
            statuses.Length == 0
                ? await _dbSet.CountAsync()
                : await _dbSet.CountAsync(r => statuses.Contains(r.Status));

        public async Task<int> CountCompletedForTechnicianAsync(int technicianProfileId) =>
            await _dbSet.CountAsync(r => r.TechnicianProfileId == technicianProfileId && r.Status == RequestStatus.Completed);

        public async Task<List<ServiceRequest>> GetLatestForUserAsync(int userId, int count) =>
            await _dbSet
                .AsNoTracking()
                .Where(r => r.CustomerId == userId || r.TechnicianProfile.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Take(count)
                .ToListAsync();

        public async Task<PageData<ServiceRequest>> GetCustomerPageAsync(int customerId, RequestStatus? status, int page, int pageSize)
        {
            var query = _dbSet
                .Include(r => r.TechnicianProfile).ThenInclude(tp => tp.Category)
                .Include(r => r.Review)
                .Include(r => r.Payment)
                .Where(r => r.CustomerId == customerId);

            // Empty status = no filter.
            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            return await query.OrderByDescending(r => r.CreatedAt).ToPageAsync(page, pageSize);
        }

        public async Task<PageData<ServiceRequest>> GetTechnicianPageAsync(int technicianProfileId, RequestStatus? status, int page, int pageSize)
        {
            var query = _dbSet
                .Include(r => r.Customer)
                .Include(r => r.Review)
                .Include(r => r.Payment)
                .Where(r => r.TechnicianProfileId == technicianProfileId);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            // Order: Pending, Scheduled, InProgress, then all finished together; newest first inside each group.
            return await query
                .OrderBy(r => r.Status == RequestStatus.Pending ? 0
                           : r.Status == RequestStatus.Scheduled ? 1
                           : r.Status == RequestStatus.InProgress ? 2
                           : 3)
                .ThenByDescending(r => r.CreatedAt)
                .ToPageAsync(page, pageSize);
        }

        // A customer has one open request at a time with the same technician.
        public Task<bool> HasUnpaidCompletedAsync(int customerId) =>
            _dbSet.AnyAsync(r => r.CustomerId == customerId && r.Status == RequestStatus.Completed && r.Payment == null);

        public async Task<bool> HasOpenRequestAsync(int customerId, int technicianProfileId) =>
            await _dbSet.AnyAsync(r => r.CustomerId == customerId && r.TechnicianProfileId == technicianProfileId
                && (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Scheduled || r.Status == RequestStatus.InProgress));

        // Any request, in any status: used to show a technician's work photos only to his customers.
        public async Task<bool> HasAnyRequestAsync(int customerId, int technicianProfileId) =>
            await _dbSet.AnyAsync(r => r.CustomerId == customerId && r.TechnicianProfileId == technicianProfileId);

        // Busy = the technician is at a job now (InProgress).
        public async Task<bool> IsTechnicianBusyAsync(int technicianProfileId) =>
            await _dbSet.AnyAsync(r => r.TechnicianProfileId == technicianProfileId && r.Status == RequestStatus.InProgress);

        // Open requests of a user as customer or as technician (an account cannot be deleted while it has one).
        public async Task<bool> HasOpenRequestsForUserAsync(int userId) =>
            await _dbSet.AnyAsync(r => (r.CustomerId == userId || r.TechnicianProfile.UserId == userId)
                && (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Scheduled || r.Status == RequestStatus.InProgress));

        // Pending requests that end as Expired: no answer from the technician in time,
        // or an appointment proposal whose time passed before the customer confirmed it.
        public async Task<List<ServiceRequest>> GetPendingToExpireAsync(DateTime createdBefore, DateTime nowUtc) =>
            await _dbSet
                .Include(r => r.TechnicianProfile)
                .Where(r => r.Status == RequestStatus.Pending
                    && ((r.TechnicianRespondedAt == null && r.CreatedAt <= createdBefore)
                        || (r.ProposedAt != null && r.ProposedAt <= nowUtc)))
                .ToListAsync();

        // Confirmed appointments the technician did not start in time.
        public async Task<List<ServiceRequest>> GetScheduledNoShowsAsync(DateTime scheduledBefore) =>
            await _dbSet
                .Include(r => r.TechnicianProfile).ThenInclude(t => t.User)
                .Where(r => r.Status == RequestStatus.Scheduled && r.ScheduledAt <= scheduledBefore)
                .ToListAsync();

        public async Task<List<ServiceRequest>> GetRecentAsync(int count) =>
            await AdminQuery().OrderByDescending(r => r.CreatedAt).Take(count).ToListAsync();

        public async Task<PageData<ServiceRequest>> GetAdminPageAsync(RequestStatus? status, int page, int pageSize)
        {
            var query = AdminQuery();
            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            return await query.OrderByDescending(r => r.CreatedAt).ToPageAsync(page, pageSize);
        }

        public async Task<ServiceRequest?> GetAdminDetailsAsync(int id) =>
            await AdminQuery()
                .Include(r => r.CancelledByUser)
                .Include(r => r.Review)
                .Include(r => r.Photos)
                .FirstOrDefaultAsync(r => r.Id == id);

        private IQueryable<ServiceRequest> AdminQuery() =>
            _dbSet
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.TechnicianProfile).ThenInclude(t => t.Category)
                .Include(r => r.Payment);
    }
}
