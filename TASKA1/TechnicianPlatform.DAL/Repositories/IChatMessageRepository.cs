using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Repositories
{
    public interface IChatMessageRepository : IGenericRepository<ChatMessage>
    {
        // Messages of one request newer than afterId (the chat page asks every few seconds).
        Task<List<ChatMessage>> GetAfterAsync(int serviceRequestId, int afterId);
    }
}
