using System;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Names follow ServiceRequest, User (customer), TechnicianProfile, ServiceCategory, Review and Payment.
    public class ServiceRequestDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public decimal? FinalPrice { get; set; }

        // Appointment (team decision): the customer's preferred time, the technician's proposal and estimated price,
        // and the confirmed appointment.
        public DateTime? PreferredAt { get; set; }
        public DateTime? ProposedAt { get; set; }
        public decimal? EstimatedPrice { get; set; }
        public DateTime? ScheduledAt { get; set; }

        // Ids of the problem photos (opened through /requests/photos/{id}).
        public List<int> PhotoIds { get; set; } = new();

        public bool IsCurrentUserCustomer { get; set; }
        public bool IsCurrentUserTechnician { get; set; }

        // Customer (User)
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsCustomerDeleted { get; set; }

        // Technician (TechnicianProfile) and specialty (ServiceCategory)
        public int TechnicianProfileId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool IsTechnicianDeleted { get; set; }
        public string Name { get; set; } = string.Empty;

        // Cancellation
        public string? CancellationReason { get; set; }
        public string? CancelledByName { get; set; }

        // Review
        public bool HasReview { get; set; }
        public int? Stars { get; set; }
        public string? Comment { get; set; }

        // Payment
        public bool HasPayment { get; set; }
        public PaymentMethod? Method { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? PaidAt { get; set; }
        public decimal? CustomerFee { get; set; }
        public decimal? TechnicianCommission { get; set; }
        public decimal? TotalPaid { get; set; }

        // The customer chose cash and the technician has not confirmed the amount yet.
        public bool CashRequested { get; set; }

        // Computed action flags (team decision on the lifecycle: Pending -> Scheduled -> InProgress -> Completed)
        public bool CanPropose => IsCurrentUserTechnician && Status == RequestStatus.Pending;
        public bool CanConfirm => IsCurrentUserCustomer && Status == RequestStatus.Pending && ProposedAt.HasValue;
        public bool CanReject => IsCurrentUserTechnician && Status == RequestStatus.Pending;
        public bool CanStart => IsCurrentUserTechnician && Status == RequestStatus.Scheduled;
        public bool CanComplete => IsCurrentUserTechnician && Status == RequestStatus.InProgress;
        public bool CanCancel => Status == RequestStatus.Pending || Status == RequestStatus.Scheduled || Status == RequestStatus.InProgress;
        public bool CanRate => IsCurrentUserCustomer && Status == RequestStatus.Completed && !HasReview;
        public bool CanPay => IsCurrentUserCustomer && Status == RequestStatus.Completed && !HasPayment && !CashRequested;
        public bool CanConfirmCash => IsCurrentUserTechnician && Status == RequestStatus.Completed && !HasPayment && CashRequested;
        // "Request again": the same technician, after this request has ended.
        public bool CanRequestAgain => IsCurrentUserCustomer && !CanCancel;

        // Phone numbers are never shown (team decision): customer and technician talk only in the chat.
        // Chat: open from the moment the request is sent until it ends; read-only afterwards.
        public bool ChatOpen => Status == RequestStatus.Pending || Status == RequestStatus.Scheduled || Status == RequestStatus.InProgress;
    }
}
