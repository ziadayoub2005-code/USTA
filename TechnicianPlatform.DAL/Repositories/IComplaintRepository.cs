using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IComplaintRepository : IGenericRepository<Complaint>
    {
        Task<List<Complaint>> GetByUserAsync(int userId);
        Task<Complaint?> GetDetailsAsync(int id);
        Task<PageData<Complaint>> GetPageAsync(ComplaintStatus? status, int page, int pageSize);
    }
}
