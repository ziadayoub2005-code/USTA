namespace TechnicianPlatform.DAL.Repositories
{
    // Basic operations shared by every table. Add/Update/Delete only stage the change;
    // SaveChangesAsync writes everything staged in this request at once.
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> SaveChangesAsync();
    }
}
