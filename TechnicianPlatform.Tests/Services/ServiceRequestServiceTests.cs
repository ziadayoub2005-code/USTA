using Microsoft.EntityFrameworkCore;
using Moq;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Helpers;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.BLL.Services;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.Tests.Services
{
    // Business rules of the request lifecycle (BR-04, BR-11..BR-14, BR-18 and the team decisions on appointments,
    // working hours, busy technicians, expiry and no-shows), checked through the real service + repositories +
    // database (SQLite in memory). Email sending and the Stripe gateway are mocked (Moq).
    public class ServiceRequestServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly ServiceRequestService _service;
        private readonly Mock<IPaymentGateway> _gateway = new();

        public ServiceRequestServiceTests()
        {
            var context = _db.Context;
            var notifications = new NotificationService(
                new NotificationRepository(context), new UserRepository(context),
                Mock.Of<IEmailService>(), new EmailSettings());

            _service = new ServiceRequestService(
                new ServiceRequestRepository(context),
                new TechnicianProfileRepository(context),
                new UserRepository(context),
                new ReviewRepository(context),
                new PaymentRepository(context),
                new GenericRepository<RequestPhoto>(context),
                notifications,
                new RequestSettings(),
                _gateway.Object);
        }

        public void Dispose() => _db.Dispose();

        private ServiceRequest Load(int requestId) =>
            _db.Context.ServiceRequests.AsNoTracking().Single(r => r.Id == requestId);

        private RequestStatus StatusOf(int requestId) => Load(requestId).Status;

        private int NotificationsFor(int userId) =>
            _db.Context.Notifications.AsNoTracking().Count(n => n.UserId == userId);

        // An appointment two hours from now, written in Egypt time (as typed in the page).
        private static DateTime InTwoHoursEgypt() => EgyptTime.ToEgypt(DateTime.UtcNow.AddHours(2));

        private Task<ServiceResult<ServiceRequest>> Create(DateTime? preferredAtEgypt = null, int photos = 0) =>
            _service.CreateRequestAsync(_db.CustomerId, _db.TechnicianProfileId, "Broken socket", 30.0, 31.0,
                preferredAtEgypt, Enumerable.Range(0, photos).Select(i => $"photo{i}.jpg"));

        #region Sending a request (BR-04 + working hours, busy, one open request)
        [Fact]
        public async Task Create_ApprovedTechnicianInsideHours_IsPendingAndNotifiesHim()
        {
            var result = await Create(photos: 2);

            Assert.True(result.Succeeded);
            Assert.Equal(RequestStatus.Pending, StatusOf(result.Data!.Id));
            Assert.Equal(2, _db.Context.RequestPhotos.Count());
            Assert.Equal(1, NotificationsFor(_db.TechnicianUserId));
        }

        [Theory]
        [InlineData(ApprovalStatus.Pending)]
        [InlineData(ApprovalStatus.Rejected)]
        [InlineData(ApprovalStatus.Suspended)]
        public async Task Create_TechnicianNotApproved_Fails(ApprovalStatus status)
        {
            _db.Context.TechnicianProfiles.Single().ApprovalStatus = status;
            _db.Context.SaveChanges();

            Assert.False((await Create()).Succeeded);
            Assert.Empty(_db.Context.ServiceRequests);
        }

        [Fact]
        public async Task Create_ToHimself_Fails()
        {
            var result = await _service.CreateRequestAsync(_db.TechnicianUserId, _db.TechnicianProfileId, "x", 30, 31, null, Array.Empty<string>());
            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task Create_TechnicianWithoutWorkingHours_Fails()
        {
            _db.Context.WorkingHours.RemoveRange(_db.Context.WorkingHours);
            _db.Context.SaveChanges();

            var result = await Create();

            Assert.False(result.Succeeded);
            Assert.Equal("This technician has not set his working hours yet.", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_OutsideWorkingHours_Fails()
        {
            foreach (var w in _db.Context.WorkingHours)
                w.IsDayOff = w.DayOfWeek != EgyptTime.ToEgypt(DateTime.UtcNow).DayOfWeek ? w.IsDayOff : true;
            // Keep one working day (not today) so he still "has working hours".
            var otherDay = _db.Context.WorkingHours.First(w => !w.IsDayOff);
            Assert.NotNull(otherDay);
            _db.Context.SaveChanges();

            var result = await Create();

            Assert.False(result.Succeeded);
            Assert.Equal("The technician is outside his working hours now. Try again during his working hours.", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_TechnicianBusyAtAJob_Fails()
        {
            _db.AddRequest(RequestStatus.InProgress);

            var result = await _service.CreateRequestAsync(_db.OtherCustomerId, _db.TechnicianProfileId, "x", 30, 31, null, Array.Empty<string>());

            Assert.False(result.Succeeded);
            Assert.Equal("The technician is busy with another job now. Try again later.", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_SecondOpenRequestWithSameTechnician_Fails()
        {
            _db.AddRequest(RequestStatus.Scheduled);

            var result = await Create();

            Assert.False(result.Succeeded);
            Assert.Equal("You already have an open request with this technician.", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_MoreThanThreePhotos_Fails()
        {
            Assert.False((await Create(photos: 4)).Succeeded);
        }

        [Fact]
        public async Task Create_PreferredTimeInThePast_Fails()
        {
            var result = await Create(EgyptTime.ToEgypt(DateTime.UtcNow.AddHours(-1)));
            Assert.Equal("The appointment must be in the future.", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_PreferredTimeMoreThanSevenDaysAhead_Fails()
        {
            var result = await Create(EgyptTime.ToEgypt(DateTime.UtcNow.AddDays(8)));
            Assert.Equal("The appointment can be at most 7 days ahead.", result.ErrorMessage);
        }
        #endregion

        #region Lifecycle: Pending -> Scheduled -> InProgress -> Completed
        [Fact]
        public async Task FullLifecycle_FollowsTheAllowedOrder()
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            Assert.True((await _service.ProposeAppointmentAsync(id, _db.TechnicianUserId, InTwoHoursEgypt(), 200m)).Succeeded);
            Assert.Equal(RequestStatus.Pending, StatusOf(id));
            Assert.True((await _service.ConfirmAppointmentAsync(id, _db.CustomerId)).Succeeded);
            Assert.Equal(RequestStatus.Scheduled, StatusOf(id));
            Assert.True((await _service.StartRequestAsync(id, _db.TechnicianUserId)).Succeeded);
            Assert.True((await _service.CompleteRequestAsync(id, _db.TechnicianUserId, 250m)).Succeeded);

            var saved = Load(id);
            Assert.Equal(RequestStatus.Completed, saved.Status);
            Assert.Equal(200m, saved.EstimatedPrice);
            Assert.Equal(250m, saved.FinalPrice);
            Assert.NotNull(saved.ScheduledAt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task Propose_WithoutEstimatedPrice_Fails(int price)
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            Assert.False((await _service.ProposeAppointmentAsync(id, _db.TechnicianUserId, InTwoHoursEgypt(), price)).Succeeded);
            Assert.Null(Load(id).ProposedAt);
        }

        [Fact]
        public async Task Propose_ByAnotherUser_Fails()
        {
            var id = _db.AddRequest(RequestStatus.Pending);
            Assert.False((await _service.ProposeAppointmentAsync(id, _db.CustomerId, InTwoHoursEgypt(), 100m)).Succeeded);
        }

        [Fact]
        public async Task Confirm_WithoutProposal_Fails()
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            Assert.False((await _service.ConfirmAppointmentAsync(id, _db.CustomerId)).Succeeded);
            Assert.Equal(RequestStatus.Pending, StatusOf(id));
        }

        [Fact]
        public async Task Confirm_ByAnotherCustomer_Fails()
        {
            var id = _db.AddRequest(RequestStatus.Pending);
            await _service.ProposeAppointmentAsync(id, _db.TechnicianUserId, InTwoHoursEgypt(), 100m);
            _db.Context.ChangeTracker.Clear();

            Assert.False((await _service.ConfirmAppointmentAsync(id, _db.OtherCustomerId)).Succeeded);
        }

        [Theory]
        [InlineData(RequestStatus.Pending)]
        [InlineData(RequestStatus.InProgress)]
        [InlineData(RequestStatus.Completed)]
        public async Task Start_OnlyFromScheduled(RequestStatus status)
        {
            var id = _db.AddRequest(status);

            Assert.False((await _service.StartRequestAsync(id, _db.TechnicianUserId)).Succeeded);
            Assert.Equal(status, StatusOf(id));
        }

        [Fact]
        public async Task Start_WhileAtAnotherJob_Fails()
        {
            _db.AddRequest(RequestStatus.InProgress);
            var id = _db.AddRequest(RequestStatus.Scheduled);

            var result = await _service.StartRequestAsync(id, _db.TechnicianUserId);

            Assert.False(result.Succeeded);
            Assert.Equal(RequestStatus.Scheduled, StatusOf(id));
        }

        [Theory]
        [InlineData(RequestStatus.Pending)]
        [InlineData(RequestStatus.Scheduled)]
        [InlineData(RequestStatus.Completed)]
        public async Task Complete_OnlyFromInProgress(RequestStatus status)
        {
            var id = _db.AddRequest(status);

            Assert.False((await _service.CompleteRequestAsync(id, _db.TechnicianUserId, 100m)).Succeeded);
            Assert.Equal(status, StatusOf(id));
        }

        [Fact]
        public async Task Complete_NegativePrice_Fails()
        {
            var id = _db.AddRequest(RequestStatus.InProgress);
            Assert.False((await _service.CompleteRequestAsync(id, _db.TechnicianUserId, -1m)).Succeeded);
        }

        [Fact]
        public async Task Reject_FromPending_Succeeds()
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            Assert.True((await _service.RejectRequestAsync(id, _db.TechnicianUserId)).Succeeded);
            Assert.Equal(RequestStatus.Rejected, StatusOf(id));
        }
        #endregion

        #region BR-12 / BR-13: cancellation and the technician's cancellation count
        [Theory]
        [InlineData(RequestStatus.Pending)]
        [InlineData(RequestStatus.Scheduled)]
        [InlineData(RequestStatus.InProgress)]
        public async Task Cancel_ByCustomer_WhileOpen_Succeeds(RequestStatus status)
        {
            var id = _db.AddRequest(status);

            Assert.True((await _service.CancelRequestAsync(id, _db.CustomerId, null)).Succeeded);
            var saved = Load(id);
            Assert.Equal(RequestStatus.Cancelled, saved.Status);
            Assert.Equal(_db.CustomerId, saved.CancelledByUserId);
            Assert.Equal(1, NotificationsFor(_db.TechnicianUserId));
        }

        [Theory]
        [InlineData(RequestStatus.Completed)]
        [InlineData(RequestStatus.Rejected)]
        [InlineData(RequestStatus.Cancelled)]
        [InlineData(RequestStatus.Expired)]
        [InlineData(RequestStatus.NoShow)]
        public async Task Cancel_AfterTheRequestEnded_Fails(RequestStatus status)
        {
            var id = _db.AddRequest(status);

            Assert.False((await _service.CancelRequestAsync(id, _db.CustomerId, null)).Succeeded);
            Assert.Equal(status, StatusOf(id));
        }

        [Fact]
        public async Task Cancel_ByOutsider_Fails()
        {
            var id = _db.AddRequest(RequestStatus.Pending);
            Assert.False((await _service.CancelRequestAsync(id, _db.OtherCustomerId, null)).Succeeded);
        }

        [Theory]
        [InlineData(RequestStatus.Scheduled, 1)]
        [InlineData(RequestStatus.InProgress, 1)]
        [InlineData(RequestStatus.Pending, 0)]
        public async Task Cancel_ByTechnician_CountsOnlyAfterPending(RequestStatus status, int expectedCount)
        {
            var id = _db.AddRequest(status);

            Assert.True((await _service.CancelRequestAsync(id, _db.TechnicianUserId, "Busy")).Succeeded);
            Assert.Equal(expectedCount, _db.Context.TechnicianProfiles.AsNoTracking().Single().CancellationsCount);
        }
        #endregion

        #region Timeouts: Expired after 30 minutes without an answer, NoShow 30 minutes after the appointment
        [Fact]
        public async Task Timeouts_PendingWithoutAnswerFor30Minutes_Expires()
        {
            var old = _db.AddRequest(RequestStatus.Pending, createdAt: DateTime.UtcNow.AddMinutes(-31));
            var recent = _db.AddRequest(RequestStatus.Pending, createdAt: DateTime.UtcNow.AddMinutes(-10));

            await _service.ProcessTimeoutsNowAsync(DateTime.UtcNow);

            Assert.Equal(RequestStatus.Expired, StatusOf(old));
            Assert.Equal(RequestStatus.Pending, StatusOf(recent));
            Assert.True(NotificationsFor(_db.CustomerId) >= 1);
        }

        [Fact]
        public async Task Timeouts_TechnicianAnswered_DoesNotExpire()
        {
            var id = _db.AddRequest(RequestStatus.Pending, createdAt: DateTime.UtcNow.AddMinutes(-31));
            var request = _db.Context.ServiceRequests.Single(r => r.Id == id);
            request.TechnicianRespondedAt = DateTime.UtcNow.AddMinutes(-25);
            _db.Context.SaveChanges();
            _db.Context.ChangeTracker.Clear();

            await _service.ProcessTimeoutsNowAsync(DateTime.UtcNow);

            Assert.Equal(RequestStatus.Pending, StatusOf(id));
        }

        [Fact]
        public async Task Timeouts_ProposedTimePassedUnconfirmed_Expires()
        {
            var id = _db.AddRequest(RequestStatus.Pending);
            var request = _db.Context.ServiceRequests.Single(r => r.Id == id);
            request.TechnicianRespondedAt = DateTime.UtcNow.AddMinutes(-20);
            request.ProposedAt = DateTime.UtcNow.AddMinutes(-1);
            request.EstimatedPrice = 100m;
            _db.Context.SaveChanges();
            _db.Context.ChangeTracker.Clear();

            await _service.ProcessTimeoutsNowAsync(DateTime.UtcNow);

            Assert.Equal(RequestStatus.Expired, StatusOf(id));
        }

        [Fact]
        public async Task Timeouts_TechnicianDidNotArrive_IsNoShowCountedAndAdminNotified()
        {
            var late = _db.AddRequest(RequestStatus.Scheduled, scheduledAt: DateTime.UtcNow.AddMinutes(-31));
            var onTime = _db.AddRequest(RequestStatus.Scheduled, scheduledAt: DateTime.UtcNow.AddMinutes(-10));

            await _service.ProcessTimeoutsNowAsync(DateTime.UtcNow);

            Assert.Equal(RequestStatus.NoShow, StatusOf(late));
            Assert.Equal(RequestStatus.Scheduled, StatusOf(onTime));
            var profile = _db.Context.TechnicianProfiles.AsNoTracking().Single();
            Assert.Equal(1, profile.NoShowCount);
            Assert.Equal(0, profile.CancellationsCount);
            Assert.Equal(1, NotificationsFor(_db.AdminId));
        }
        #endregion

        #region BR-14 / BR-18: rating and payment
        [Fact]
        public async Task Rate_CompletedByItsCustomer_OnlyOnce()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 200m);

            Assert.True((await _service.RateRequestAsync(id, _db.CustomerId, 5, "Great")).Succeeded);
            _db.Context.ChangeTracker.Clear();
            Assert.False((await _service.RateRequestAsync(id, _db.CustomerId, 4, null)).Succeeded);
            Assert.Single(_db.Context.Reviews.AsNoTracking());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public async Task Rate_StarsOutOfRange_Fails(int stars)
        {
            var id = _db.AddRequest(RequestStatus.Completed, 200m);
            Assert.False((await _service.RateRequestAsync(id, _db.CustomerId, stars, null)).Succeeded);
        }

        [Theory]
        [InlineData(RequestStatus.InProgress)]
        [InlineData(RequestStatus.NoShow)]
        public async Task Rate_NotCompleted_Fails(RequestStatus status)
        {
            var id = _db.AddRequest(status);
            Assert.False((await _service.RateRequestAsync(id, _db.CustomerId, 5, null)).Succeeded);
        }

        [Fact]
        public async Task Payment_UsesTheFinalPrice_OnlyOnce()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 350m);

            Assert.True((await _service.ProcessPaymentAsync(id, _db.CustomerId, PaymentMethod.Cash, 1m)).Succeeded);
            _db.Context.ChangeTracker.Clear();
            Assert.False((await _service.ProcessPaymentAsync(id, _db.CustomerId, PaymentMethod.Cash, 350m)).Succeeded);

            var payment = _db.Context.Payments.AsNoTracking().Single();
            Assert.Equal(350m, payment.Amount);
        }

        [Fact]
        public async Task CashPayment_WithCardMethod_IsRefused()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 350m);
            Assert.False((await _service.ProcessPaymentAsync(id, _db.CustomerId, PaymentMethod.Card, 350m)).Succeeded);
            Assert.Empty(_db.Context.Payments);
        }

        [Fact]
        public async Task StartCard_CompletedRequestOfTheCustomer_ReturnsStripeUrlForFinalPrice()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 350m);
            _gateway.Setup(g => g.CreateCheckoutUrlAsync(id, 350m, "ok", "back")).ReturnsAsync("https://checkout.stripe.com/x");

            var result = await _service.StartCardPaymentAsync(id, _db.CustomerId, "ok", "back");

            Assert.True(result.Succeeded);
            Assert.Equal("https://checkout.stripe.com/x", result.Data);
        }

        [Theory]
        [InlineData(RequestStatus.InProgress, true)]
        [InlineData(RequestStatus.Completed, false)]
        public async Task StartCard_NotCompletedOrNotTheCustomer_Fails(RequestStatus status, bool isCustomer)
        {
            var id = _db.AddRequest(status, 350m);
            var result = await _service.StartCardPaymentAsync(id, isCustomer ? _db.CustomerId : _db.TechnicianUserId, "ok", "back");

            Assert.False(result.Succeeded);
            _gateway.Verify(g => g.CreateCheckoutUrlAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Webhook_PaidCheckout_SavesCardPaymentOnce()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 350m);
            _gateway.Setup(g => g.ReadPaidCheckout("json", "sig")).Returns(new CheckoutPaidDto("cs_test_1", id, 350m));

            Assert.True((await _service.ConfirmCardPaymentAsync("json", "sig")).Succeeded);
            _db.Context.ChangeTracker.Clear();
            Assert.True((await _service.ConfirmCardPaymentAsync("json", "sig")).Succeeded); // Stripe resends the event

            var payment = _db.Context.Payments.AsNoTracking().Single();
            Assert.Equal(PaymentMethod.Card, payment.Method);
            Assert.Equal(350m, payment.Amount);
            Assert.Equal("cs_test_1", payment.StripeSessionId);
        }

        [Fact]
        public async Task Webhook_AmountNotTheFinalPrice_IsRefused()
        {
            var id = _db.AddRequest(RequestStatus.Completed, 350m);
            _gateway.Setup(g => g.ReadPaidCheckout("json", "sig")).Returns(new CheckoutPaidDto("cs_test_2", id, 1m));

            Assert.False((await _service.ConfirmCardPaymentAsync("json", "sig")).Succeeded);
            Assert.Empty(_db.Context.Payments);
        }

        [Fact]
        public async Task Webhook_BadSignature_IsRefused()
        {
            _gateway.Setup(g => g.ReadPaidCheckout(It.IsAny<string>(), It.IsAny<string>())).Throws(new InvalidOperationException());

            Assert.False((await _service.ConfirmCardPaymentAsync("json", "bad")).Succeeded);
            Assert.Empty(_db.Context.Payments);
        }
        #endregion
    }
}
