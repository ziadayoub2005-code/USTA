using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface ITechnicianDocumentRepository : IGenericRepository<TechnicianDocument>
    {
        // With its profile, so the controller can check that the viewer is the owner or an Admin.
        Task<TechnicianDocument?> GetWithProfileAsync(int id);
    }
}
