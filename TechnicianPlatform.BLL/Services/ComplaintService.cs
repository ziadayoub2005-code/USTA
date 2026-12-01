using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    // Complaints (BR-15, BR-16). Statuses are Open / Closed and ActionTaken is free text (OQ-12 still open).
    public class ComplaintService : IComplaintService
    {
        private readonly IComplaintRepository _complaintRepository;
        private readonly IServiceRequestRepository _requestRepository;
        private readonly IAdminActionLogRepository _logRepository;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;

        public ComplaintService(
            IComplaintRepository complaintRepository,
            IServiceRequestRepository requestRepository,
            IAdminActionLogRepository logRepository,
            IUserRepository userRepository,
            INotificationService notificationService)
        {
            _complaintRepository = complaintRepository;
            _requestRepository = requestRepository;
            _logRepository = logRepository;
            _userRepository = userRepository;
            _notificationService = notificationService;
        }

        public async Task<ServiceResult> CreateAsync(int userId, string subject, string details, int? serviceRequestId)
        {
            subject = (subject ?? string.Empty).Trim();
            details = (details ?? string.Empty).Trim();
            if (subject.Length == 0 || details.Length == 0)
                return ServiceResult.Failure("Subject and details are required.");

            // A linked request must belong to the submitter (customer or technician of it).
            if (serviceRequestId.HasValue && !await _requestRepository.IsPartyAsync(serviceRequestId.Value, userId))
                return ServiceResult.Failure("Request not found.");

            _complaintRepository.Add(new Complaint
            {
                SubmittedByUserId = userId,
                ServiceRequestId = serviceRequestId,
                Subject = subject,
                Details = details,
                Status = ComplaintStatus.Open,
                CreatedAt = DateTime.UtcNow
            });
            await _complaintRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<List<Complaint>> GetMineAsync(int userId)
        {
            return await _complaintRepository.GetByUserAsync(userId);
        }

        public async Task<List<ServiceRequest>> GetMyRequestsForComplaintAsync(int userId)
        {
            return await _requestRepository.GetLatestForUserAsync(userId, 50);
        }

        public async Task<PagedResult<Complaint>> GetAllAsync(ComplaintStatus? status, int page, int pageSize)
        {
            var data = await _complaintRepository.GetPageAsync(status, page, pageSize);
            return PagedResult<Complaint>.From(data, pageSize);
        }

        public async Task<Complaint?> GetByIdAsync(int complaintId)
        {
            return await _complaintRepository.GetDetailsAsync(complaintId);
        }

        // Every complaint needs an Admin response and an action before it is closed (BR-16).
        public async Task<ServiceResult> RespondAndCloseAsync(int complaintId, int adminId, string adminResponse, string actionTaken)
        {
            adminResponse = (adminResponse ?? string.Empty).Trim();
            actionTaken = (actionTaken ?? string.Empty).Trim();
            if (adminResponse.Length == 0 || actionTaken.Length == 0)
                return ServiceResult.Failure("Response and action are required.");

            var complaint = await _complaintRepository.GetByIdAsync(complaintId);
            if (complaint == null)
                return ServiceResult.Failure("Complaint not found.");
            if (complaint.Status == ComplaintStatus.Closed)
                return ServiceResult.Failure("Complaint is already closed.");

            complaint.AdminResponse = adminResponse;
            complaint.ActionTaken = actionTaken;
            complaint.HandledByAdminId = adminId;
            complaint.Status = ComplaintStatus.Closed;

            // Admin decisions log, saved together with the response.
            var admin = await _userRepository.GetByIdAsync(adminId);
            _logRepository.Add(new AdminActionLog
            {
                AdminId = adminId,
                AdminName = admin?.FullName ?? string.Empty,
                Action = AdminActionType.RespondComplaint,
                TargetId = complaint.Id,
                TargetName = complaint.Subject,
                Note = actionTaken,
                CreatedAt = DateTime.UtcNow
            });
            await _complaintRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(complaint.SubmittedByUserId, "The Admin responded to your complaint.", null, true, "/complaints");
            return ServiceResult.Success();
        }
    }
}
