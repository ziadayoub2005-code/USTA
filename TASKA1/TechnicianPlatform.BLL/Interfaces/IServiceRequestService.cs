using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IServiceRequestService
    {
        // preferredAtEgypt: the time as the customer typed it (Egypt time); null = as soon as possible.
        // photoFiles: stored file names (already saved by the controller).
        Task<ServiceResult<ServiceRequest>> CreateRequestAsync(int customerId, int technicianProfileId, string description,
            double latitude, double longitude, DateTime? preferredAtEgypt, IEnumerable<string> photoFiles);
        Task<ServiceResult> CanReceiveRequestsAsync(int technicianProfileId);
        Task<PagedResult<ServiceRequest>> GetCustomerRequestsAsync(int customerId, RequestStatus? status, int page, int pageSize);
        Task<PagedResult<ServiceRequest>> GetTechnicianRequestsAsync(int technicianUserId, RequestStatus? status, int page, int pageSize);
        Task<ServiceRequest?> GetRequestDetailsAsync(int requestId);
        Task<RequestPhoto?> GetPhotoAsync(int photoId);
        Task<decimal> GetTodayEarningsAsync(int technicianUserId);
        Task<ServiceRequest?> GetActiveJobAsync(int technicianUserId);

        // Lifecycle (team decision): Pending -> Scheduled -> InProgress -> Completed
        Task<ServiceResult> ProposeAppointmentAsync(int requestId, int technicianUserId, DateTime scheduledAtEgypt, decimal estimatedPrice);
        Task<ServiceResult> ConfirmAppointmentAsync(int requestId, int customerId);
        Task<ServiceResult> RejectRequestAsync(int requestId, int technicianUserId);
        Task<ServiceResult> StartRequestAsync(int requestId, int technicianUserId);
        Task<ServiceResult> CompleteRequestAsync(int requestId, int technicianUserId, decimal finalPrice);
        Task<ServiceResult> CancelRequestAsync(int requestId, int currentUserId, string? reason);
        Task<ServiceResult> RateRequestAsync(int requestId, int customerId, int stars, string? comment);
        Task<ServiceResult> ProcessPaymentAsync(int requestId, int customerId, PaymentMethod method, decimal amount);

        // Card payment (Stripe): checks the same rules as cash and returns the Stripe checkout page URL.
        Task<ServiceResult<string>> StartCardPaymentAsync(int requestId, int customerId, string successUrl, string cancelUrl);

        // Stripe webhook: verifies the signature and saves the card payment once.
        Task<ServiceResult> ConfirmCardPaymentAsync(string json, string signature);

        // Expired (no answer in 30 minutes) and NoShow (technician did not arrive). Checked when pages are opened.
        Task ProcessTimeoutsAsync();
    }
}
