using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IAdminActionLogRepository : IGenericRepository<AdminActionLog>
    {
        Task<PageData<AdminActionLog>> GetPageAsync(int? adminId, AdminActionType? action, int page, int pageSize);
    }
}
