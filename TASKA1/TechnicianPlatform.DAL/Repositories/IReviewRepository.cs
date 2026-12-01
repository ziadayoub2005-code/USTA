using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<PageData<Review>> GetPageAsync(int page, int pageSize);
    }
}
