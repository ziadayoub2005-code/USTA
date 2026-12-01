using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IServiceCategoryRepository : IGenericRepository<ServiceCategory>
    {
        Task<List<ServiceCategory>> GetActiveAsync();
        Task<List<ServiceCategory>> GetAllWithTechniciansAsync();
        Task<bool> IsActiveAsync(int id);
        Task<bool> NameExistsAsync(string name, int exceptId);
    }
}
