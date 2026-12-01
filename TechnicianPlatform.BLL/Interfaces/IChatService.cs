using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IChatService
    {
        // Messages after "afterId" (0 = all), only for the two parties of the request.
        Task<ServiceResult<List<ChatMessageDto>>> GetMessagesAsync(int serviceRequestId, int userId, int afterId);
        Task<ServiceResult> SendAsync(int serviceRequestId, int senderId, string body);
    }
}
