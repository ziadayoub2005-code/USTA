using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    // Users are created and their passwords handled by Identity (UserManager); this covers the other reads.
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByPhoneAsync(string phoneNumber);
        Task<User?> GetWithTechnicianProfileAsync(int userId);
        Task<User?> GetCustomerProfileAsync(int userId);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(string phoneNumber, int? exceptUserId = null);
        Task<int> CountInRoleAsync(string roleName);
        Task<PageData<User>> GetPageInRoleAsync(string roleName, string? searchTerm, int page, int pageSize);
        Task<List<int>> GetIdsInRoleAsync(string roleName);
        Task<int> CountActiveInRoleAsync(string roleName);
        Task<PageData<User>> GetRestoreRequestsPageAsync(int page, int pageSize);
    }
}
