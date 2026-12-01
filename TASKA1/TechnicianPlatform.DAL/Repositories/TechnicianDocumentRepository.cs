using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class TechnicianDocumentRepository : GenericRepository<TechnicianDocument>, ITechnicianDocumentRepository
    {
        public TechnicianDocumentRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<TechnicianDocument?> GetWithProfileAsync(int id) =>
            await _dbSet.Include(d => d.TechnicianProfile).FirstOrDefaultAsync(d => d.Id == id);
    }
}
