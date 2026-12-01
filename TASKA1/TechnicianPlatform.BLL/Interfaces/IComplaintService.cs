using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IComplaintService
    {
        // Customer / technician side (BR-15)
        Task<ServiceResult> CreateAsync(int userId, string subject, string details, int? serviceRequestId);
        Task<List<Complaint>> GetMineAsync(int userId);
        Task<List<ServiceRequest>> GetMyRequestsForComplaintAsync(int userId);

        // Admin side (BR-16)
        Task<PagedResult<Complaint>> GetAllAsync(ComplaintStatus? status, int page, int pageSize);
        Task<Complaint?> GetByIdAsync(int complaintId);
        Task<ServiceResult> RespondAndCloseAsync(int complaintId, int adminId, string adminResponse, string actionTaken);
    }
}
