using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITechnicianProfileRepository _technicianRepository;
        private readonly IServiceRequestRepository _requestRepository;
        private readonly IProfileEditRequestRepository _editRequestRepository;
        private readonly IServiceCategoryRepository _categoryRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IAdminActionLogRepository _logRepository;
        private readonly INotificationService _notificationService;

        public AdminService(
            IUserRepository userRepository,
            ITechnicianProfileRepository technicianRepository,
            IServiceRequestRepository requestRepository,
            IProfileEditRequestRepository editRequestRepository,
            IServiceCategoryRepository categoryRepository,
            IPaymentRepository paymentRepository,
            IReviewRepository reviewRepository,
            IAdminActionLogRepository logRepository,
            INotificationService notificationService)
        {
            _userRepository = userRepository;
            _technicianRepository = technicianRepository;
            _requestRepository = requestRepository;
            _editRequestRepository = editRequestRepository;
            _categoryRepository = categoryRepository;
            _paymentRepository = paymentRepository;
            _reviewRepository = reviewRepository;
            _logRepository = logRepository;
            _notificationService = notificationService;
        }

        // Every Admin decision is written to the log, in the same save as the decision itself.
        private async Task StageLogAsync(int adminId, AdminActionType action, int targetId, string targetName, string? note = null)
        {
            var admin = await _userRepository.GetByIdAsync(adminId);
            _logRepository.Add(new AdminActionLog
            {
                AdminId = adminId,
                AdminName = admin?.FullName ?? string.Empty,
                Action = action,
                TargetId = targetId,
                TargetName = targetName,
                Note = note,
                CreatedAt = DateTime.UtcNow
            });
        }

        // ================= DASHBOARD =================

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            return new AdminDashboardDto
            {
                CustomersCount = await _userRepository.CountInRoleAsync(UserRole.Customer.ToString()),
                TechniciansCount = await _technicianRepository.CountAsync(),
                TotalRequests = await _requestRepository.CountAsync(),
                PendingRequests = await _requestRepository.CountAsync(RequestStatus.Pending),
                ActiveRequests = await _requestRepository.CountAsync(RequestStatus.Scheduled, RequestStatus.InProgress),
                CompletedRequests = await _requestRepository.CountAsync(RequestStatus.Completed),
                TotalRevenue = await _paymentRepository.SumAllAsync(),
                PlatformEarnings = await _paymentRepository.SumPlatformEarningsAsync()
            };
        }

        public async Task<List<ServiceRequest>> GetRecentRequestsAsync(int count)
        {
            return await _requestRepository.GetRecentAsync(count);
        }

        // ================= REQUESTS =================

        public async Task<PagedResult<ServiceRequest>> GetRequestsAsync(RequestStatus? status, int page, int pageSize)
        {
            var data = await _requestRepository.GetAdminPageAsync(status, page, pageSize);
            return PagedResult<ServiceRequest>.From(data, pageSize);
        }

        public async Task<ServiceRequest?> GetRequestAsync(int serviceRequestId)
        {
            return await _requestRepository.GetAdminDetailsAsync(serviceRequestId);
        }

        // ================= CUSTOMERS =================

        public async Task<PagedResult<User>> GetCustomersAsync(string? searchTerm, int page, int pageSize)
        {
            var data = await _userRepository.GetPageInRoleAsync(UserRole.Customer.ToString(), searchTerm, page, pageSize);
            return PagedResult<User>.From(data, pageSize);
        }

        // Customers are deactivated instead of deleted.
        public async Task<ServiceResult> SetUserActiveAsync(int adminId, int userId, bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ServiceResult.Failure("User not found.");

            await StageLogAsync(adminId, isActive ? AdminActionType.ReactivateUser : AdminActionType.DeactivateUser, user.Id, user.FullName);

            user.IsActive = isActive;
            // A new security stamp makes the user's current sign-in cookie invalid (checked every minute),
            // so a deactivated account is signed out without waiting for the cookie to expire.
            if (!isActive)
                user.SecurityStamp = Guid.NewGuid().ToString();
            await _userRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        // ================= TECHNICIANS =================

        public async Task<PagedResult<TechnicianProfile>> GetTechniciansAsync(ApprovalStatus? status, int page, int pageSize)
        {
            var data = await _technicianRepository.GetPageAsync(status, page, pageSize);
            return PagedResult<TechnicianProfile>.From(data, pageSize);
        }

        public async Task<TechnicianProfile?> GetTechnicianAsync(int technicianProfileId)
        {
            return await _technicianRepository.GetForAdminAsync(technicianProfileId);
        }

        // BR-07: approve only a Pending profile that has a national ID document.
        public async Task<ServiceResult> ApproveTechnicianAsync(int adminId, int technicianProfileId)
        {
            var profile = await _technicianRepository.GetWithDocumentsAsync(technicianProfileId);
            if (profile == null)
                return ServiceResult.Failure("Technician not found.");
            if (profile.ApprovalStatus != ApprovalStatus.Pending)
                return ServiceResult.Failure("Only a pending technician can be approved.");
            if (!profile.Documents.Any(d => d.DocumentType == DocumentType.NationalId))
                return ServiceResult.Failure("A national ID document is required before approval.");

            return await SetApprovalAsync(adminId, profile, ApprovalStatus.Approved, AdminActionType.ApproveTechnician);
        }

        public async Task<ServiceResult> RejectTechnicianAsync(int adminId, int technicianProfileId)
        {
            var profile = await _technicianRepository.GetByIdAsync(technicianProfileId);
            if (profile == null)
                return ServiceResult.Failure("Technician not found.");
            if (profile.ApprovalStatus != ApprovalStatus.Pending)
                return ServiceResult.Failure("Only a pending technician can be rejected.");

            return await SetApprovalAsync(adminId, profile, ApprovalStatus.Rejected, AdminActionType.RejectTechnician);
        }

        public async Task<ServiceResult> SuspendTechnicianAsync(int adminId, int technicianProfileId)
        {
            var profile = await _technicianRepository.GetByIdAsync(technicianProfileId);
            if (profile == null)
                return ServiceResult.Failure("Technician not found.");
            if (profile.ApprovalStatus != ApprovalStatus.Approved)
                return ServiceResult.Failure("Only an approved technician can be suspended.");

            return await SetApprovalAsync(adminId, profile, ApprovalStatus.Suspended, AdminActionType.SuspendTechnician);
        }

        public async Task<ServiceResult> ReactivateTechnicianAsync(int adminId, int technicianProfileId)
        {
            var profile = await _technicianRepository.GetByIdAsync(technicianProfileId);
            if (profile == null)
                return ServiceResult.Failure("Technician not found.");
            if (profile.ApprovalStatus != ApprovalStatus.Suspended)
                return ServiceResult.Failure("Only a suspended technician can be reactivated.");

            return await SetApprovalAsync(adminId, profile, ApprovalStatus.Approved, AdminActionType.ReactivateTechnician);
        }

        // ReviewedAt is set on each Admin decision (start of the re-apply waiting period).
        private async Task<ServiceResult> SetApprovalAsync(int adminId, TechnicianProfile profile, ApprovalStatus status, AdminActionType action)
        {
            profile.ApprovalStatus = status;
            profile.ReviewedAt = DateTime.UtcNow;
            await StageLogAsync(adminId, action, profile.Id, profile.DisplayName);
            await _technicianRepository.SaveChangesAsync();

            // The technician hears about the decision on his account (bell + email).
            var message = action switch
            {
                AdminActionType.ApproveTechnician => "Your technician account was approved. Customers can now find you.",
                AdminActionType.RejectTechnician => "Your technician account was rejected. You can apply again after the waiting period.",
                AdminActionType.SuspendTechnician => "Your technician account was suspended by the Admin.",
                _ => "Your technician account was reactivated."
            };
            await _notificationService.NotifyAsync(profile.UserId, message, null, true, "/account-status");
            return ServiceResult.Success();
        }

        // ================= PROFILE EDIT REQUESTS (BR-08) =================

        public async Task<PagedResult<ProfileEditRequest>> GetEditRequestsAsync(int page, int pageSize)
        {
            var data = await _editRequestRepository.GetPageAsync(page, pageSize);
            return PagedResult<ProfileEditRequest>.From(data, pageSize);
        }

        // On approval the new values are copied to the profile; on rejection the profile is unchanged.
        public async Task<ServiceResult> ApproveEditRequestAsync(int adminId, int editRequestId)
        {
            var edit = await _editRequestRepository.GetWithProfileAsync(editRequestId);
            if (edit == null)
                return ServiceResult.Failure("Edit request not found.");
            if (edit.Status != EditRequestStatus.Pending)
                return ServiceResult.Failure("Only a pending edit request can be reviewed.");

            var profile = edit.TechnicianProfile;
            profile.CategoryId = edit.CategoryId;
            profile.DisplayName = edit.DisplayName;
            profile.Bio = edit.Bio;
            profile.WorkArea = edit.WorkArea;
            profile.Latitude = edit.Latitude;
            profile.Longitude = edit.Longitude;
            profile.ContactPhone = edit.ContactPhone;

            edit.Status = EditRequestStatus.Approved;
            edit.ReviewedAt = DateTime.UtcNow;
            await StageLogAsync(adminId, AdminActionType.ApproveEditRequest, profile.Id, profile.DisplayName);
            await _editRequestRepository.SaveChangesAsync();
            await _notificationService.NotifyAsync(profile.UserId, "Your profile changes were approved.", null, false, "/profile");
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RejectEditRequestAsync(int adminId, int editRequestId)
        {
            var edit = await _editRequestRepository.GetWithProfileAsync(editRequestId);
            if (edit == null)
                return ServiceResult.Failure("Edit request not found.");
            if (edit.Status != EditRequestStatus.Pending)
                return ServiceResult.Failure("Only a pending edit request can be reviewed.");

            edit.Status = EditRequestStatus.Rejected;
            edit.ReviewedAt = DateTime.UtcNow;
            await StageLogAsync(adminId, AdminActionType.RejectEditRequest, edit.TechnicianProfile.Id, edit.TechnicianProfile.DisplayName);
            await _editRequestRepository.SaveChangesAsync();
            await _notificationService.NotifyAsync(edit.TechnicianProfile.UserId, "Your profile changes were rejected.", null, false, "/profile");
            return ServiceResult.Success();
        }

        // ================= CATEGORIES =================

        public async Task<List<ServiceCategory>> GetCategoriesAsync()
        {
            return await _categoryRepository.GetAllWithTechniciansAsync();
        }

        public async Task<ServiceCategory?> GetCategoryAsync(int categoryId)
        {
            return await _categoryRepository.GetByIdAsync(categoryId);
        }

        public async Task<ServiceResult> SaveCategoryAsync(int adminId, int? categoryId, string name, string? description, bool isActive)
        {
            name = (name ?? string.Empty).Trim();
            if (name.Length == 0)
                return ServiceResult.Failure("Name is required.");

            if (await _categoryRepository.NameExistsAsync(name, categoryId ?? 0))
                return ServiceResult.Failure("A category with this name already exists.");

            ServiceCategory category;
            if (categoryId.HasValue)
            {
                var existing = await _categoryRepository.GetByIdAsync(categoryId.Value);
                if (existing == null)
                    return ServiceResult.Failure("Category not found.");
                category = existing;
            }
            else
            {
                category = new ServiceCategory { CreatedAt = DateTime.UtcNow };
                _categoryRepository.Add(category);
            }

            category.Name = name;
            category.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            category.IsActive = isActive;
            await _categoryRepository.SaveChangesAsync();

            // The new category has its Id only after the first save.
            await StageLogAsync(adminId, AdminActionType.SaveCategory, category.Id, category.Name);
            await _logRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        // ================= PAYMENTS & REVIEWS =================

        public async Task<PagedResult<Payment>> GetCashReviewsAsync(int page, int pageSize) =>
            PagedResult<Payment>.From(await _paymentRepository.GetNeedingReviewPageAsync(page, pageSize), pageSize);

        public Task<List<Payment>> GetTechnicianPaymentsAsync(int technicianProfileId) =>
            _paymentRepository.GetForTechnicianAsync(technicianProfileId);

        public async Task<ServiceResult> MarkCashPaymentReviewedAsync(int adminId, int paymentId, string? note)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null || !payment.NeedsReview)
                return ServiceResult.Failure("Payment not found.");
            if (payment.ReviewedAt != null)
                return ServiceResult.Success();

            payment.ReviewedAt = DateTime.UtcNow;
            _paymentRepository.Update(payment);
            await StageLogAsync(adminId, AdminActionType.ReviewCashPayment, payment.ServiceRequestId,
                $"Request #{payment.ServiceRequestId}", string.IsNullOrWhiteSpace(note) ? null : note.Trim());
            await _paymentRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<PagedResult<Payment>> GetPaymentsAsync(int page, int pageSize)
        {
            var data = await _paymentRepository.GetPageAsync(page, pageSize);
            return PagedResult<Payment>.From(data, pageSize);
        }

        public async Task<PagedResult<Review>> GetReviewsAsync(int page, int pageSize)
        {
            var data = await _reviewRepository.GetPageAsync(page, pageSize);
            return PagedResult<Review>.From(data, pageSize);
        }
    
        // ================= DELETED ACCOUNTS =================

        public async Task<PagedResult<User>> GetRestoreRequestsAsync(int page, int pageSize)
        {
            var data = await _userRepository.GetRestoreRequestsPageAsync(page, pageSize);
            return PagedResult<User>.From(data, pageSize);
        }

        // Team decision: the owner asks, an Admin accepts, and the account comes back with all its data and rating.
        public async Task<ServiceResult> RestoreAccountAsync(int adminId, int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsDeleted)
                return ServiceResult.Failure("User not found.");

            user.IsDeleted = false;
            user.DeletedAt = null;
            user.RestoreRequestedAt = null;
            await StageLogAsync(adminId, AdminActionType.RestoreAccount, user.Id, user.FullName);
            await _userRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(user.Id, "Your account was restored. Welcome back!", null, true, "/");
            return ServiceResult.Success();
        }

        // ================= DECISIONS LOG =================

        public async Task<PagedResult<AdminActionLog>> GetActionLogAsync(int? adminId, AdminActionType? action, int page, int pageSize)
        {
            var data = await _logRepository.GetPageAsync(adminId, action, page, pageSize);
            return PagedResult<AdminActionLog>.From(data, pageSize);
        }

        public async Task<List<User>> GetAdminsAsync()
        {
            var page = await _userRepository.GetPageInRoleAsync(UserRole.Admin.ToString(), null, 1, 100);
            return page.Items;
        }
    }
}
