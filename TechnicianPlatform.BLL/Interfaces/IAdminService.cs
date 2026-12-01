using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IAdminService
    {
        // Dashboard
        Task<AdminDashboardDto> GetDashboardAsync();
        Task<List<ServiceRequest>> GetRecentRequestsAsync(int count);

        // Requests
        Task<PagedResult<ServiceRequest>> GetRequestsAsync(RequestStatus? status, int page, int pageSize);
        Task<ServiceRequest?> GetRequestAsync(int serviceRequestId);

        // Customers
        Task<PagedResult<User>> GetCustomersAsync(string? searchTerm, int page, int pageSize);
        Task<ServiceResult> SetUserActiveAsync(int adminId, int userId, bool isActive);

        // Technicians review (BR-03, BR-04, BR-07, BR-09)
        Task<PagedResult<TechnicianProfile>> GetTechniciansAsync(ApprovalStatus? status, int page, int pageSize);
        Task<TechnicianProfile?> GetTechnicianAsync(int technicianProfileId);
        Task<ServiceResult> ApproveTechnicianAsync(int adminId, int technicianProfileId);
        Task<ServiceResult> RejectTechnicianAsync(int adminId, int technicianProfileId);
        Task<ServiceResult> SuspendTechnicianAsync(int adminId, int technicianProfileId);
        Task<ServiceResult> ReactivateTechnicianAsync(int adminId, int technicianProfileId);

        // Profile edit requests (BR-08)
        Task<PagedResult<ProfileEditRequest>> GetEditRequestsAsync(int page, int pageSize);
        Task<ServiceResult> ApproveEditRequestAsync(int adminId, int editRequestId);
        Task<ServiceResult> RejectEditRequestAsync(int adminId, int editRequestId);

        // Categories (only an Admin creates or edits a category)
        Task<List<ServiceCategory>> GetCategoriesAsync();
        Task<ServiceCategory?> GetCategoryAsync(int categoryId);
        Task<ServiceResult> SaveCategoryAsync(int adminId, int? categoryId, string name, string? description, bool isActive);

        // Payments and reviews
        Task<PagedResult<Payment>> GetPaymentsAsync(int page, int pageSize);

        // Cash payments below the estimated or final price (team decision): the Admin compares them with the
        // technician's card payments, then marks them reviewed (and may suspend the technician).
        Task<PagedResult<Payment>> GetCashReviewsAsync(int page, int pageSize);
        Task<List<Payment>> GetTechnicianPaymentsAsync(int technicianProfileId);
        Task<ServiceResult> MarkCashPaymentReviewedAsync(int adminId, int paymentId, string? note);
        Task<PagedResult<Review>> GetReviewsAsync(int page, int pageSize);

        // Deleted accounts: restore after the owner asked for it
        Task<PagedResult<User>> GetRestoreRequestsAsync(int page, int pageSize);
        Task<ServiceResult> RestoreAccountAsync(int adminId, int userId);

        // Admin decisions log
        Task<PagedResult<AdminActionLog>> GetActionLogAsync(int? adminId, AdminActionType? action, int page, int pageSize);
        Task<List<User>> GetAdminsAsync();
    }
}
