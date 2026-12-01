using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Helpers;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    // In-request chat between the customer and the technician (BR-17, changed by team decision):
    // open from the moment the request is sent (Pending) so they can agree on the appointment, until it ends;
    // read-only afterwards. Contact details or moving the conversation outside Taska are refused and reported to the Admins.
    public class ChatService : IChatService
    {
        private const int MaxBodyLength = 2000;
        private const string NewMessageKey = "You have a new chat message.";

        private readonly IChatMessageRepository _chatRepository;
        private readonly IServiceRequestRepository _requestRepository;
        private readonly INotificationService _notificationService;
        private readonly INotificationRepository _notificationRepository;

        public ChatService(
            IChatMessageRepository chatRepository,
            IServiceRequestRepository requestRepository,
            INotificationService notificationService,
            INotificationRepository notificationRepository)
        {
            _chatRepository = chatRepository;
            _requestRepository = requestRepository;
            _notificationService = notificationService;
            _notificationRepository = notificationRepository;
        }

        public static bool IsOpen(RequestStatus status) =>
            status == RequestStatus.Pending || status == RequestStatus.Scheduled || status == RequestStatus.InProgress;

        public async Task<ServiceResult<List<ChatMessageDto>>> GetMessagesAsync(int serviceRequestId, int userId, int afterId)
        {
            var request = await _requestRepository.GetWithTechnicianAsync(serviceRequestId);
            if (request == null || !IsParty(request, userId))
                return ServiceResult<List<ChatMessageDto>>.Failure("Request not found.");

            var messages = await _chatRepository.GetAfterAsync(serviceRequestId, afterId);
            var dtos = messages
                .Select(m => new ChatMessageDto { Id = m.Id, SenderId = m.SenderId, Body = m.Body, CreatedAt = m.CreatedAt })
                .ToList();

            return ServiceResult<List<ChatMessageDto>>.Success(dtos);
        }

        public async Task<ServiceResult> SendAsync(int serviceRequestId, int senderId, string body)
        {
            body = (body ?? string.Empty).Trim();
            if (body.Length == 0)
                return ServiceResult.Failure("Message is required.");
            if (body.Length > MaxBodyLength)
                return ServiceResult.Failure("Message cannot exceed 2000 characters.");

            var request = await _requestRepository.GetWithTechnicianAsync(serviceRequestId);
            if (request == null || !IsParty(request, senderId))
                return ServiceResult.Failure("Request not found.");

            if (!IsOpen(request.Status))
                return ServiceResult.Failure("Chat is closed for this request.");

            // Team decision: no contact outside Taska. The message is not saved and the Admins are told at once.
            if (ChatContentFilter.ContainsContactInfo(body))
            {
                await _notificationService.NotifyAdminsAsync(
                    "A user tried to share contact details or move the conversation outside Taska.", request.Id, true);
                return ServiceResult.Failure("Sharing phone numbers, emails, links or other apps is not allowed. Keep the conversation inside Taska.");
            }

            bool senderIsTechnician = senderId == request.TechnicianProfile.UserId;
            var receiverId = senderIsTechnician ? request.CustomerId : request.TechnicianProfile.UserId;

            // The technician's first answer stops the 30-minute expiry.
            if (senderIsTechnician && request.Status == RequestStatus.Pending && request.TechnicianRespondedAt == null)
                request.TechnicianRespondedAt = DateTime.UtcNow;

            _chatRepository.Add(new ChatMessage
            {
                ServiceRequestId = serviceRequestId,
                SenderId = senderId,
                ReceiverId = receiverId,
                Body = body,
                CreatedAt = DateTime.UtcNow
            });
            await _chatRepository.SaveChangesAsync();

            // One unread "new message" notification per request is enough (not one per message).
            var unread = await _notificationRepository.GetUnreadAsync(receiverId);
            if (!unread.Any(n => n.ServiceRequestId == serviceRequestId && n.MessageKey == NewMessageKey))
                await _notificationService.NotifyAsync(receiverId, NewMessageKey, serviceRequestId, false);

            return ServiceResult.Success();
        }

        private static bool IsParty(ServiceRequest request, int userId) =>
            request.CustomerId == userId || request.TechnicianProfile.UserId == userId;
    }
}
