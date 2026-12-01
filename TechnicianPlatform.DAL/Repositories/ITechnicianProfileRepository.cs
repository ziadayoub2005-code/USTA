using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface ITechnicianProfileRepository : IGenericRepository<TechnicianProfile>
    {
        Task<TechnicianProfile?> GetByUserIdAsync(int userId);
        Task<TechnicianProfile?> GetByUserIdWithEditRequestsAsync(int userId);
        Task<TechnicianProfile?> GetByUserIdWithWorkingHoursAsync(int userId);
        Task<TechnicianProfile?> GetFullByUserIdAsync(int userId);
        Task<TechnicianProfile?> GetStatusByUserIdAsync(int userId);
        Task<TechnicianProfile?> GetWithDetailsAsync(int id);
        Task<TechnicianProfile?> GetApprovedPublicAsync(int id);
        Task<TechnicianProfile?> GetForAdminAsync(int id);
        Task<TechnicianProfile?> GetWithDocumentsAsync(int id);
        Task<int> CountAsync();
        Task<PageData<TechnicianProfile>> GetPageAsync(ApprovalStatus? status, int page, int pageSize);
        Task<TechnicianProfile?> GetForRequestAsync(int id);
        Task<PageData<TechnicianSearchRow>> SearchAsync(string? searchTerm, int? categoryId, double? latitude, double? longitude,
            bool availableNow, DayOfWeek today, TimeOnly timeNow, int page, int pageSize);
    }

    // One row of the nearby search (computed in SQL).
    public class TechnicianSearchRow
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CancellationsCount { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public double? DistanceKm { get; set; }
        public int NoShowCount { get; set; }
        // Inside his working hours right now (Egypt time).
        public bool IsWorkingNow { get; set; }
        // At a job now (a request InProgress).
        public bool IsBusy { get; set; }
    }
}
