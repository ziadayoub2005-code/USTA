using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IProfileEditRequestRepository : IGenericRepository<ProfileEditRequest>
    {
        Task<ProfileEditRequest?> GetWithProfileAsync(int id);
        Task<PageData<ProfileEditRequest>> GetPageAsync(int page, int pageSize);
    }
}
