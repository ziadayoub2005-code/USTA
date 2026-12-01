using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Helpers;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    // Business rules of the request lifecycle. Data access goes through the repositories.
    // Team decision (replaces the old Accepted step of BR-11):
    //   Pending   -> the technician answers in the chat within 30 minutes and proposes an appointment + estimated price
    //   Scheduled -> the customer confirmed the appointment
    //   InProgress-> the technician arrived and pressed "start work" (he is busy: no new requests)
    //   Completed -> final price recorded
    // Pending can end as Rejected or Expired; Scheduled can end as NoShow. Both parties can cancel before Completed.
    public class ServiceRequestService : IServiceRequestService
    {
        private const int MaxPhotos = 3;

        // Timeouts are checked when pages are opened; at most once every 30 seconds and one check at a time.
        private static readonly SemaphoreSlim TimeoutLock = new(1, 1);
        private static DateTime _lastTimeoutCheckUtc = DateTime.MinValue;

        private readonly IServiceRequestRepository _requestRepository;
        private readonly ITechnicianProfileRepository _technicianRepository;
        private readonly IUserRepository _userRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IGenericRepository<RequestPhoto> _photoRepository;
        private readonly INotificationService _notificationService;
        private readonly RequestSettings _settings;
        private readonly IPaymentGateway _paymentGateway;
        private readonly IWalletRepository _walletRepository;
        private readonly CommissionSettings _commission;

        public ServiceRequestService(
            IServiceRequestRepository requestRepository,
            ITechnicianProfileRepository technicianRepository,
            IUserRepository userRepository,
            IReviewRepository reviewRepository,
            IPaymentRepository paymentRepository,
            IGenericRepository<RequestPhoto> photoRepository,
            INotificationService notificationService,
            RequestSettings settings,
            IPaymentGateway paymentGateway,
            IWalletRepository walletRepository,
            CommissionSettings commission)
        {
            _requestRepository = requestRepository;
            _technicianRepository = technicianRepository;
            _userRepository = userRepository;
            _reviewRepository = reviewRepository;
            _paymentRepository = paymentRepository;
            _photoRepository = photoRepository;
            _notificationService = notificationService;
            _settings = settings;
            _paymentGateway = paymentGateway;
            _walletRepository = walletRepository;
            _commission = commission;
        }

        #region Sending a request
        // Can the technician get a new request right now? (BR-04 + team decisions on working hours and busy).
        public async Task<ServiceResult> CanReceiveRequestsAsync(int technicianProfileId)
        {
            var techProfile = await _technicianRepository.GetForRequestAsync(technicianProfileId);
            return await CheckCanReceiveAsync(techProfile);
        }

        private async Task<ServiceResult> CheckCanReceiveAsync(TechnicianProfile? techProfile)
        {
            if (techProfile == null)
                return ServiceResult.Failure("Technician profile not found.");

            // BR-04: only approved technicians with an active, not deleted account.
            if (techProfile.ApprovalStatus != ApprovalStatus.Approved || !techProfile.User.IsActive || techProfile.User.IsDeleted)
                return ServiceResult.Failure("This technician is not available to receive requests at this time.");

            // Working hours are required, and a request is sent only inside them (Egypt time).
            if (!techProfile.WorkingHours.Any(w => !w.IsDayOff))
                return ServiceResult.Failure("This technician has not set his working hours yet.");

            if (!IsInsideWorkingHours(techProfile, EgyptTime.ToEgypt(DateTime.UtcNow)))
                return ServiceResult.Failure("The technician is outside his working hours now. Try again during his working hours.");

            // Team decision: a technician who owes the platform money receives no new requests until he pays.
            if (await _walletRepository.GetBalanceAsync(techProfile.UserId) < 0)
                return ServiceResult.Failure("This technician cannot receive requests right now.");

            // Busy: at a job now.
            if (await _requestRepository.IsTechnicianBusyAsync(techProfile.Id))
                return ServiceResult.Failure("The technician is busy with another job now. Try again later.");

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<ServiceRequest>> CreateRequestAsync(int customerId, int technicianProfileId, string description,
            double latitude, double longitude, DateTime? preferredAtEgypt, IEnumerable<string> photoFiles)
        {
            DateTime? preferredAtUtc = preferredAtEgypt.HasValue ? EgyptTime.ToUtc(preferredAtEgypt.Value) : null;

            var customer = await _userRepository.GetByIdAsync(customerId);
            if (customer == null)
                return ServiceResult<ServiceRequest>.Failure("Customer account not found.");

            var techProfile = await _technicianRepository.GetForRequestAsync(technicianProfileId);
            if (techProfile == null)
                return ServiceResult<ServiceRequest>.Failure("Technician profile not found.");

            if (techProfile.UserId == customerId)
                return ServiceResult<ServiceRequest>.Failure("You cannot send a request to yourself.");

            // Team decision: no new request while the customer owes money (wallet below zero) or has not paid a finished job.
            if (await _walletRepository.GetBalanceAsync(customerId) < 0)
                return ServiceResult<ServiceRequest>.Failure("You owe the platform money. Add money to your wallet before sending a new request.");
            if (await _requestRepository.HasUnpaidCompletedAsync(customerId))
                return ServiceResult<ServiceRequest>.Failure("Pay for your completed request before sending a new one.");

            var canReceive = await CheckCanReceiveAsync(techProfile);
            if (!canReceive.Succeeded)
                return ServiceResult<ServiceRequest>.Failure(canReceive.ErrorMessage!);

            // One open request at a time with the same technician.
            if (await _requestRepository.HasOpenRequestAsync(customerId, technicianProfileId))
                return ServiceResult<ServiceRequest>.Failure("You already have an open request with this technician.");

            if (preferredAtUtc.HasValue)
            {
                var timeCheck = CheckAppointmentTime(techProfile, preferredAtUtc.Value);
                if (!timeCheck.Succeeded)
                    return ServiceResult<ServiceRequest>.Failure(timeCheck.ErrorMessage!);
            }

            var photos = photoFiles.ToList();
            if (photos.Count > MaxPhotos)
                return ServiceResult<ServiceRequest>.Failure("You can add up to 3 photos.");

            var request = new ServiceRequest
            {
                CustomerId = customerId,
                TechnicianProfileId = technicianProfileId,
                Description = description,
                Latitude = latitude,
                Longitude = longitude,
                PreferredAt = preferredAtUtc,
                Status = RequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            foreach (var file in photos)
                request.Photos.Add(new RequestPhoto { FilePath = file, CreatedAt = DateTime.UtcNow });

            _requestRepository.Add(request);
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(techProfile.UserId, "You have a new service request. Answer within 30 minutes.", request.Id, true);
            return ServiceResult<ServiceRequest>.Success(request);
        }

        // The appointment must be in the future, at most MaxScheduleDays ahead, and inside the technician's hours that day.
        private ServiceResult CheckAppointmentTime(TechnicianProfile techProfile, DateTime appointmentUtc)
        {
            var now = DateTime.UtcNow;
            if (appointmentUtc <= now)
                return ServiceResult.Failure("The appointment must be in the future.");

            if (appointmentUtc > now.AddDays(_settings.MaxScheduleDays))
                return ServiceResult.Failure("The appointment can be at most 7 days ahead.");

            if (!IsInsideWorkingHours(techProfile, EgyptTime.ToEgypt(appointmentUtc)))
                return ServiceResult.Failure("The appointment must be inside the technician's working hours.");

            return ServiceResult.Success();
        }

        private static bool IsInsideWorkingHours(TechnicianProfile techProfile, DateTime egyptTime)
        {
            var time = TimeOnly.FromDateTime(egyptTime);
            return techProfile.WorkingHours.Any(w => w.DayOfWeek == egyptTime.DayOfWeek && !w.IsDayOff
                && w.StartTime <= time && w.EndTime > time);
        }
        #endregion

        #region Lists and details
        public async Task<PagedResult<ServiceRequest>> GetCustomerRequestsAsync(int customerId, RequestStatus? status, int page, int pageSize)
        {
            var data = await _requestRepository.GetCustomerPageAsync(customerId, status, page, pageSize);
            return PagedResult<ServiceRequest>.From(data, pageSize);
        }

        public async Task<PagedResult<ServiceRequest>> GetTechnicianRequestsAsync(int technicianUserId, RequestStatus? status, int page, int pageSize)
        {
            var techProfile = await _technicianRepository.GetByUserIdAsync(technicianUserId);
            if (techProfile == null)
                return new PagedResult<ServiceRequest> { PageSize = pageSize };

            var data = await _requestRepository.GetTechnicianPageAsync(techProfile.Id, status, page, pageSize);
            return PagedResult<ServiceRequest>.From(data, pageSize);
        }

        public async Task<ServiceRequest?> GetRequestDetailsAsync(int requestId)
        {
            return await _requestRepository.GetDetailsAsync(requestId);
        }

        public async Task<RequestPhoto?> GetPhotoAsync(int photoId)
        {
            return await _photoRepository.GetByIdAsync(photoId);
        }

        // Today's earnings = payments recorded today (UTC) for this technician's requests.
        public async Task<decimal> GetTodayEarningsAsync(int technicianUserId)
        {
            var todayStart = DateTime.UtcNow.Date;
            return await _paymentRepository.SumForTechnicianAsync(technicianUserId, todayStart, todayStart.AddDays(1));
        }

        public async Task<ServiceRequest?> GetActiveJobAsync(int technicianUserId)
        {
            return await _requestRepository.GetActiveJobAsync(technicianUserId);
        }
        #endregion

        #region Lifecycle
        // The technician proposes the appointment agreed in the chat with his estimated price (required, team decision).
        public async Task<ServiceResult> ProposeAppointmentAsync(int requestId, int technicianUserId, DateTime scheduledAtEgypt, decimal estimatedPrice)
        {
            var scheduledAtUtc = EgyptTime.ToUtc(scheduledAtEgypt);

            if (estimatedPrice <= 0)
                return ServiceResult.Failure("Please enter the estimated price.");

            var request = await _requestRepository.GetWithTechnicianAsync(requestId);
            if (request == null)
                return ServiceResult.Failure("Request not found.");

            if (request.TechnicianProfile.UserId != technicianUserId)
                return ServiceResult.Failure("Unauthorized action.");

            if (request.Status != RequestStatus.Pending)
                return ServiceResult.Failure("An appointment can only be proposed for a pending request.");

            var techProfile = await _technicianRepository.GetForRequestAsync(request.TechnicianProfileId);
            var timeCheck = CheckAppointmentTime(techProfile!, scheduledAtUtc);
            if (!timeCheck.Succeeded)
                return timeCheck;

            request.ProposedAt = scheduledAtUtc;
            request.EstimatedPrice = estimatedPrice;
            request.TechnicianRespondedAt ??= DateTime.UtcNow; // the technician answered: no expiry after 30 minutes
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(request.CustomerId, "The technician proposed an appointment and an estimated price. Please confirm it.", request.Id, true);
            return ServiceResult.Success();
        }

        // Pending -> Scheduled: the customer confirms the proposed appointment.
        public async Task<ServiceResult> ConfirmAppointmentAsync(int requestId, int customerId)
        {
            var request = await _requestRepository.GetWithTechnicianAsync(requestId);
            if (request == null)
                return ServiceResult.Failure("Request not found.");

            if (request.CustomerId != customerId)
                return ServiceResult.Failure("Unauthorized action.");

            if (request.Status != RequestStatus.Pending || request.ProposedAt == null || request.EstimatedPrice == null)
                return ServiceResult.Failure("There is no appointment to confirm.");

            if (request.ProposedAt <= DateTime.UtcNow)
                return ServiceResult.Failure("The proposed time has already passed. Ask the technician for a new one.");

            request.ScheduledAt = request.ProposedAt;
            request.Status = RequestStatus.Scheduled;
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(request.TechnicianProfile.UserId, "The customer confirmed the appointment.", request.Id, true);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RejectRequestAsync(int requestId, int technicianUserId)
        {
            var request = await _requestRepository.GetWithTechnicianAsync(requestId);

            if (request == null)
                return ServiceResult.Failure("Request not found.");

            if (request.TechnicianProfile.UserId != technicianUserId)
                return ServiceResult.Failure("Unauthorized action.");

            // Pending -> Rejected
            if (request.Status != RequestStatus.Pending)
                return ServiceResult.Failure("This request can no longer be rejected.");

            request.Status = RequestStatus.Rejected;
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(request.CustomerId, "The technician rejected your request.", request.Id, true);
            return ServiceResult.Success();
        }

        // Scheduled -> InProgress: the technician arrived. Only one job at a time.
        public async Task<ServiceResult> StartRequestAsync(int requestId, int technicianUserId)
        {
            var request = await _requestRepository.GetWithTechnicianAsync(requestId);

            if (request == null)
                return ServiceResult.Failure("Request not found.");

            if (request.TechnicianProfile.UserId != technicianUserId)
                return ServiceResult.Failure("Unauthorized action.");

            if (request.Status != RequestStatus.Scheduled)
                return ServiceResult.Failure("Work can only start on a scheduled request.");

            if (await _requestRepository.IsTechnicianBusyAsync(request.TechnicianProfileId))
                return ServiceResult.Failure("Finish your current job first.");

            request.Status = RequestStatus.InProgress;
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(request.CustomerId, "The technician arrived and started the work.", request.Id, false);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> CompleteRequestAsync(int requestId, int technicianUserId, decimal finalPrice)
        {
            if (finalPrice < 0)
                return ServiceResult.Failure("Final price cannot be negative.");

            var request = await _requestRepository.GetWithTechnicianAsync(requestId);

            if (request == null)
                return ServiceResult.Failure("Request not found.");

            if (request.TechnicianProfile.UserId != technicianUserId)
                return ServiceResult.Failure("Unauthorized action.");

            // InProgress -> Completed
            if (request.Status != RequestStatus.InProgress)
                return ServiceResult.Failure("Only a request in progress can be completed.");

            request.Status = RequestStatus.Completed;
            request.FinalPrice = finalPrice;
            await _requestRepository.SaveChangesAsync();

            await _notificationService.NotifyAsync(request.CustomerId, "The job is completed. You can now pay and rate the technician.", request.Id, false);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> CancelRequestAsync(int requestId, int currentUserId, string? reason)
        {
            var request = await _requestRepository.GetWithTechnicianAsync(requestId);

            if (request == null)
                return ServiceResult.Failure("Request not found.");

            bool isCustomer = request.CustomerId == currentUserId;
            bool isTechnician = request.TechnicianProfile.UserId == currentUserId;

            if (!isCustomer && !isTechnician)
                return ServiceResult.Failure("Unauthorized to cancel this request.");

            // BR-12: both can cancel while Pending, Scheduled or InProgress.
            if (request.Status != RequestStatus.Pending &&
                request.Status != RequestStatus.Scheduled &&
                request.Status != RequestStatus.InProgress)
            {
                return ServiceResult.Failure("This request can no longer be cancelled.");
            }

            // BR-13: a technician cancelling after Pending (Scheduled or InProgress) is counted.
            if (isTechnician && (request.Status == RequestStatus.Scheduled || request.Status == RequestStatus.InProgress))
            {
                request.TechnicianProfile.CancellationsCount += 1;
            }

            request.Status = RequestStatus.Cancelled;
            request.CancelledByUserId = currentUserId;
            request.CancellationReason = reason;

            // Saves the request and the technician's counter together (same DbContext in this request).
            await _requestRepository.SaveChangesAsync();

            var otherUserId = isCustomer ? request.TechnicianProfile.UserId : request.CustomerId;
            await _notificationService.NotifyAsync(otherUserId, "A request was cancelled by the other party.", request.Id, true);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RateRequestAsync(int requestId, int customerId, int stars, string? comment)
        {
            if (stars < 1 || stars > 5)
                return ServiceResult.Failure("Rating stars must be between 1 and 5.");

            var request = await _requestRepository.GetWithReviewAsync(requestId);

            if (request == null)
                return ServiceResult.Failure("Request not found.");

            // BR-14: Only customer, only Completed, only once
            if (request.CustomerId != customerId)
                return ServiceResult.Failure("Only the customer of this request can submit a rating.");

            if (request.Status != RequestStatus.Completed)
                return ServiceResult.Failure("Rating is only allowed after the service request is completed.");

            if (request.Review != null)
                return ServiceResult.Failure("You have already rated this request.");

            _reviewRepository.Add(new Review
            {
                ServiceRequestId = requestId,
                CustomerId = customerId,
                TechnicianProfileId = request.TechnicianProfileId,
                Stars = stars,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            });
            await _reviewRepository.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public PaymentQuoteDto GetPaymentQuote(decimal finalPrice)
        {
            var fee = _commission.CustomerFee(finalPrice);
            var commission = _commission.TechnicianCommission(finalPrice);
            return new PaymentQuoteDto(finalPrice, fee, finalPrice + fee, commission, finalPrice - commission);
        }

        public async Task<ServiceResult> ChooseCashAsync(int requestId, int customerId)
        {
            var request = await _requestRepository.GetWithPaymentAsync(requestId);
            var check = CheckCanPay(request, customerId);
            if (!check.Succeeded)
                return check;

            request!.CashRequestedAt ??= DateTime.UtcNow;
            _requestRepository.Update(request);
            await _requestRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> ConfirmCashReceivedAsync(int requestId, int technicianUserId, decimal amountReceived)
        {
            var request = await _requestRepository.GetWithPaymentAsync(requestId);
            if (request == null)
                return ServiceResult.Failure("Request not found.");
            if (request.TechnicianProfile?.UserId != technicianUserId)
                return ServiceResult.Failure("Only the technician of this request can confirm the cash payment.");
            if (request.Status != RequestStatus.Completed || request.CashRequestedAt == null)
                return ServiceResult.Failure("The customer has not chosen to pay cash for this request.");
            if (request.Payment != null)
                return ServiceResult.Failure("Payment has already been recorded for this request.");

            amountReceived = Math.Round(amountReceived, 2);
            if (amountReceived <= 0)
                return ServiceResult.Failure("Enter an amount greater than zero.");

            var fee = _commission.CustomerFee(amountReceived);
            var commission = _commission.TechnicianCommission(amountReceived);

            _paymentRepository.Add(new Payment
            {
                ServiceRequestId = request.Id,
                Method = PaymentMethod.Cash,
                Amount = amountReceived,
                CustomerFee = fee,
                TechnicianCommission = commission,
                TotalPaid = amountReceived + fee,
                // Team decision: less than the agreed estimate or the recorded final price goes to an Admin review.
                NeedsReview = amountReceived < (request.EstimatedPrice ?? 0) || amountReceived < (request.FinalPrice ?? 0),
                PaidAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            });

            // Both owe the platform their part; it comes out of their wallets (a negative balance is a debt).
            _walletRepository.Add(new WalletEntry
            {
                UserId = request.CustomerId, Amount = -fee, Type = WalletEntryType.CashServiceFee,
                ServiceRequestId = request.Id, CreatedAt = DateTime.UtcNow
            });
            _walletRepository.Add(new WalletEntry
            {
                UserId = technicianUserId, Amount = -commission, Type = WalletEntryType.CashCommission,
                ServiceRequestId = request.Id, CreatedAt = DateTime.UtcNow
            });
            await _paymentRepository.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<string>> StartCardPaymentAsync(int requestId, int customerId, string successUrl, string cancelUrl)
        {
            var request = await _requestRepository.GetWithPaymentAsync(requestId);
            var check = CheckCanPay(request, customerId);
            if (!check.Succeeded)
                return ServiceResult<string>.Failure(check.ErrorMessage!);

            if (request!.FinalPrice is not > 0)
                return ServiceResult<string>.Failure("This request has no final price to pay.");

            var quote = GetPaymentQuote(request.FinalPrice.Value);
            var url = await _paymentGateway.CreateCheckoutUrlAsync(new CheckoutRequest(
                CheckoutPurpose.Request, requestId, quote.Total, $"Taska request #{requestId}", successUrl, cancelUrl));
            return ServiceResult<string>.Success(url);
        }

        public async Task<ServiceResult> ConfirmStripeCheckoutAsync(string json, string signature)
        {
            CheckoutPaidDto? paid;
            try
            {
                paid = _paymentGateway.ReadPaidCheckout(json, signature);
            }
            catch (Exception)
            {
                return ServiceResult.Failure("Invalid Stripe signature.");
            }

            // Another event type, or not paid: nothing to save, but Stripe gets 200 so it does not resend it.
            if (paid == null)
                return ServiceResult.Success();

            return paid.Purpose switch
            {
                CheckoutPurpose.Request => await SaveCardPaymentAsync(paid),
                CheckoutPurpose.TopUp => await SaveTopUpAsync(paid),
                _ => ServiceResult.Success()
            };
        }

        private async Task<ServiceResult> SaveCardPaymentAsync(CheckoutPaidDto paid)
        {
            var request = await _requestRepository.GetWithPaymentAsync(paid.ReferenceId);
            if (request == null)
                return ServiceResult.Failure("Request not found.");

            // Stripe may send the same event more than once: one payment per request.
            if (request.Payment != null)
                return ServiceResult.Success();

            // BR-18: the customer paid the final price + the service fee.
            if (request.Status != RequestStatus.Completed || request.FinalPrice is not > 0)
                return ServiceResult.Failure("The paid amount does not match the request.");
            var quote = GetPaymentQuote(request.FinalPrice.Value);
            if (quote.Total != paid.Amount)
                return ServiceResult.Failure("The paid amount does not match the request.");

            _paymentRepository.Add(new Payment
            {
                ServiceRequestId = request.Id,
                Method = PaymentMethod.Card,
                Amount = quote.FinalPrice,
                CustomerFee = quote.CustomerFee,
                TechnicianCommission = quote.TechnicianCommission,
                TotalPaid = quote.Total,
                StripeSessionId = paid.SessionId,
                PaidAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            });

            // The platform holds the money: the technician's share goes to his wallet (it also pays off any debt).
            _walletRepository.Add(new WalletEntry
            {
                UserId = request.TechnicianProfile.UserId, Amount = quote.TechnicianNet, Type = WalletEntryType.CardEarning,
                ServiceRequestId = request.Id, StripeReference = paid.SessionId, CreatedAt = DateTime.UtcNow
            });
            await _paymentRepository.SaveChangesAsync();

            return ServiceResult.Success();
        }

        private async Task<ServiceResult> SaveTopUpAsync(CheckoutPaidDto paid)
        {
            if (await _walletRepository.ReferenceExistsAsync(paid.SessionId))
                return ServiceResult.Success();
            if (await _userRepository.GetByIdAsync(paid.ReferenceId) == null)
                return ServiceResult.Failure("Account not found.");

            _walletRepository.Add(new WalletEntry
            {
                UserId = paid.ReferenceId, Amount = paid.Amount, Type = WalletEntryType.TopUp,
                StripeReference = paid.SessionId, CreatedAt = DateTime.UtcNow
            });
            await _walletRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        // BR-18, FR-43: only the customer, only a Completed request, only one payment.
        private static ServiceResult CheckCanPay(ServiceRequest? request, int customerId)
        {
            if (request == null)
                return ServiceResult.Failure("Request not found.");
            if (request.CustomerId != customerId)
                return ServiceResult.Failure("Only the customer can process payment for this request.");
            if (request.Status != RequestStatus.Completed)
                return ServiceResult.Failure("Payment can only be recorded for completed requests.");
            if (request.Payment != null)
                return ServiceResult.Failure("Payment has already been recorded for this request.");
            return ServiceResult.Success();
        }
        #endregion

        #region Timeouts (Expired / NoShow)
        public async Task ProcessTimeoutsAsync()
        {
            if (DateTime.UtcNow - _lastTimeoutCheckUtc < TimeSpan.FromSeconds(30))
                return;
            if (!await TimeoutLock.WaitAsync(0))
                return; // another page is already checking

            try
            {
                _lastTimeoutCheckUtc = DateTime.UtcNow;
                await ProcessTimeoutsNowAsync(DateTime.UtcNow);
            }
            finally
            {
                TimeoutLock.Release();
            }
        }

        // Public for the tests: does the work without the 30-second throttle.
        public async Task ProcessTimeoutsNowAsync(DateTime nowUtc)
        {
            // No answer from the technician within ResponseMinutes (30), or the proposed time passed unconfirmed.
            var toExpire = await _requestRepository.GetPendingToExpireAsync(nowUtc.AddMinutes(-_settings.ResponseMinutes), nowUtc);
            foreach (var request in toExpire)
                request.Status = RequestStatus.Expired;

            // The technician did not start the job NoShowGraceMinutes (30) after the appointment.
            var noShows = await _requestRepository.GetScheduledNoShowsAsync(nowUtc.AddMinutes(-_settings.NoShowGraceMinutes));
            foreach (var request in noShows)
            {
                request.Status = RequestStatus.NoShow;
                // Team decision: counted and shown next to his rating; the stars do not change.
                request.TechnicianProfile.NoShowCount += 1;
            }

            if (toExpire.Count == 0 && noShows.Count == 0)
                return;

            await _requestRepository.SaveChangesAsync();

            foreach (var request in toExpire)
                await _notificationService.NotifyAsync(request.CustomerId, "Your request expired because the technician did not answer. Try another technician.", request.Id, true);

            foreach (var request in noShows)
            {
                await _notificationService.NotifyAsync(request.CustomerId, "The technician did not arrive at the appointment. The Admin has been informed.", request.Id, true);
                await _notificationService.NotifyAsync(request.TechnicianProfile.UserId, "You missed a confirmed appointment. It was recorded on your profile.", request.Id, true);
                await _notificationService.NotifyAdminsAsync("A technician did not arrive at a confirmed appointment.", request.Id, true);
            }
        }
        #endregion
    }
}
