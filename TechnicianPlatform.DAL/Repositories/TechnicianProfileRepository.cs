using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public class TechnicianProfileRepository : GenericRepository<TechnicianProfile>, ITechnicianProfileRepository
    {
        private const double EarthRadiusKm = 6371;
        private const double ToRadians = Math.PI / 180;

        public TechnicianProfileRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<TechnicianProfile?> GetByUserIdAsync(int userId) =>
            await _dbSet.FirstOrDefaultAsync(tp => tp.UserId == userId);

        public async Task<TechnicianProfile?> GetByUserIdWithEditRequestsAsync(int userId) =>
            await _dbSet.Include(tp => tp.EditRequests).FirstOrDefaultAsync(tp => tp.UserId == userId);

        public async Task<TechnicianProfile?> GetByUserIdWithWorkingHoursAsync(int userId) =>
            await _dbSet.Include(tp => tp.WorkingHours).FirstOrDefaultAsync(tp => tp.UserId == userId);

        // Everything the technician's own profile page shows.
        public async Task<TechnicianProfile?> GetFullByUserIdAsync(int userId) =>
            await _dbSet
                .Include(tp => tp.Category)
                .Include(tp => tp.User)
                .Include(tp => tp.Services)
                .Include(tp => tp.WorkingHours)
                .Include(tp => tp.PortfolioPhotos)
                .Include(tp => tp.Documents)
                .Include(tp => tp.Reviews).ThenInclude(r => r.Customer)
                .Include(tp => tp.EditRequests)
                .FirstOrDefaultAsync(tp => tp.UserId == userId);

        public async Task<TechnicianProfile?> GetStatusByUserIdAsync(int userId) =>
            await _dbSet
                .Include(tp => tp.Category)
                .Include(tp => tp.Documents)
                .FirstOrDefaultAsync(tp => tp.UserId == userId);

        public async Task<TechnicianProfile?> GetWithDetailsAsync(int id) =>
            await _dbSet
                .Include(tp => tp.Category)
                .Include(tp => tp.User)
                .Include(tp => tp.Services)
                .Include(tp => tp.WorkingHours)
                .Include(tp => tp.PortfolioPhotos)
                .Include(tp => tp.Reviews)
                .FirstOrDefaultAsync(tp => tp.Id == id);

        // BR-04: customers only see approved technicians (and not a deleted or deactivated account).
        public async Task<TechnicianProfile?> GetApprovedPublicAsync(int id) =>
            await _dbSet
                .Include(tp => tp.Category)
                .Include(tp => tp.Services)
                .Include(tp => tp.WorkingHours)
                .Include(tp => tp.PortfolioPhotos)
                .Include(tp => tp.Reviews).ThenInclude(r => r.Customer)
                .FirstOrDefaultAsync(tp => tp.Id == id && tp.ApprovalStatus == ApprovalStatus.Approved
                    && !tp.User.IsDeleted && tp.User.IsActive);

        // What the sending rules need: status, account, working hours.
        public async Task<TechnicianProfile?> GetForRequestAsync(int id) =>
            await _dbSet
                .Include(tp => tp.User)
                .Include(tp => tp.WorkingHours)
                .FirstOrDefaultAsync(tp => tp.Id == id);

        public async Task<TechnicianProfile?> GetForAdminAsync(int id) =>
            await _dbSet
                .Include(t => t.User)
                .Include(t => t.Category)
                .Include(t => t.Documents)
                .Include(t => t.Services)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<TechnicianProfile?> GetWithDocumentsAsync(int id) =>
            await _dbSet.Include(t => t.Documents).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<int> CountAsync() => await _dbSet.CountAsync();

        // Pending first so the Admin review queue is on top.
        public async Task<PageData<TechnicianProfile>> GetPageAsync(ApprovalStatus? status, int page, int pageSize)
        {
            var query = _dbSet.AsNoTracking().Include(t => t.User).Include(t => t.Category).AsQueryable();
            if (status.HasValue)
                query = query.Where(t => t.ApprovalStatus == status.Value);

            return await query
                .OrderBy(t => t.ApprovalStatus == ApprovalStatus.Pending ? 0 : 1)
                .ThenByDescending(t => t.CreatedAt)
                .ToPageAsync(page, pageSize);
        }

        // Fixed order: filter -> search -> sort -> paging. Everything runs in the database.
        public async Task<PageData<TechnicianSearchRow>> SearchAsync(
            string? searchTerm, int? categoryId, double? latitude, double? longitude,
            bool availableNow, DayOfWeek today, TimeOnly timeNow, int page, int pageSize)
        {
            // Only approved technicians appear (BR-04), with an active account that is not deleted,
            // and only once they have set their working hours (team decision).
            var query = _dbSet.AsNoTracking().Where(t => t.ApprovalStatus == ApprovalStatus.Approved
                && t.User.IsActive && !t.User.IsDeleted
                && t.WorkingHours.Any(w => !w.IsDayOff)
                // Team decision: a technician who owes the platform money is hidden until he pays.
                && (_dbContext.WalletEntries.Where(w => w.UserId == t.UserId).Sum(w => (decimal?)w.Amount) ?? 0) >= 0);

            // 1. Filter
            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            // "Available now only": inside working hours and not at a job.
            if (availableNow)
                query = query.Where(t =>
                    t.WorkingHours.Any(w => w.DayOfWeek == today && !w.IsDayOff && w.StartTime <= timeNow && w.EndTime > timeNow)
                    && !t.ServiceRequests.Any(r => r.Status == RequestStatus.InProgress));

            // 2. Search: display name or any service name; one row per technician.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(t => t.DisplayName.Contains(term) || t.Services.Any(s => s.Name.Contains(term)));
            }

            var useLocation = latitude.HasValue && longitude.HasValue;
            var latRad = (latitude ?? 0) * ToRadians;
            var lngRad = (longitude ?? 0) * ToRadians;
            var cosLat = Math.Cos(latRad);

            // Technicians without a location do not appear in a location search.
            if (useLocation)
                query = query.Where(t => t.Latitude != null && t.Longitude != null);

            // Straight-line (great-circle) distance in km, computed by SQL Server (BR-10).
            var projected = query.Select(t => new TechnicianSearchRow
            {
                Id = t.Id,
                DisplayName = t.DisplayName,
                CategoryName = t.Category.Name,
                CancellationsCount = t.CancellationsCount,
                AverageRating = t.Reviews.Average(r => (double?)r.Stars) ?? 0,
                TotalReviews = t.Reviews.Count,
                NoShowCount = t.NoShowCount,
                IsWorkingNow = t.WorkingHours.Any(w => w.DayOfWeek == today && !w.IsDayOff && w.StartTime <= timeNow && w.EndTime > timeNow),
                IsBusy = t.ServiceRequests.Any(r => r.Status == RequestStatus.InProgress),
                DistanceKm = useLocation
                    ? 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(
                        Math.Pow(Math.Sin((t.Latitude!.Value * ToRadians - latRad) / 2), 2) +
                        cosLat * Math.Cos(t.Latitude!.Value * ToRadians) *
                        Math.Pow(Math.Sin((t.Longitude!.Value * ToRadians - lngRad) / 2), 2)))
                    : null
            });

            // 3. Sort: nearest first with a location; otherwise name, then highest rating.
            var ordered = useLocation
                ? projected.OrderBy(t => t.DistanceKm).ThenBy(t => t.DisplayName)
                : projected.OrderBy(t => t.DisplayName).ThenByDescending(t => t.AverageRating);

            // 4. Paging
            return await ordered.ToPageAsync(page, pageSize);
        }
    }
}
