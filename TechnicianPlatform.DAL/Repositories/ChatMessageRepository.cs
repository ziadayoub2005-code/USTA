using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public class ChatMessageRepository : GenericRepository<ChatMessage>, IChatMessageRepository
    {
        public ChatMessageRepository(ApplicationDbContext dbContext) : base(dbContext) { }

        public async Task<List<ChatMessage>> GetAfterAsync(int serviceRequestId, int afterId) =>
            await _dbSet
                .AsNoTracking()
                .Where(m => m.ServiceRequestId == serviceRequestId && m.Id > afterId)
                .OrderBy(m => m.Id)
                .ToListAsync();
    }
}
