using Microsoft.EntityFrameworkCore;
using Moq;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Helpers;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.BLL.Services;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.Tests.Services
{
    // Chat rules (BR-17 + team decisions): open from Pending, no contact outside Taska, the technician's first answer
    // stops the 30-minute expiry.
    public class ChatServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly ChatService _service;

        public ChatServiceTests()
        {
            var context = _db.Context;
            var notificationRepository = new NotificationRepository(context);
            var notifications = new NotificationService(notificationRepository, new UserRepository(context),
                Mock.Of<IEmailService>(), new EmailSettings());
            _service = new ChatService(new ChatMessageRepository(context), new ServiceRequestRepository(context),
                notifications, notificationRepository);
        }

        public void Dispose() => _db.Dispose();

        [Theory]
        [InlineData("call me on 01012345678")]
        [InlineData("رقمي ٠١٠١٢٣٤٥٦٧٨")]
        [InlineData("010 1234 5678")]
        [InlineData("my mail is ali@gmail.com")]
        [InlineData("كلمني على الواتس")]
        [InlineData("see www.example.com")]
        [InlineData("add me on telegram")]
        public void Filter_FindsContactDetails(string body)
        {
            Assert.True(ChatContentFilter.ContainsContactInfo(body));
        }

        [Theory]
        [InlineData("I can come tomorrow at 5")]
        [InlineData("السعر حوالي 250 جنيه")]
        [InlineData("The socket in room 2 is broken")]
        public void Filter_AllowsNormalMessages(string body)
        {
            Assert.False(ChatContentFilter.ContainsContactInfo(body));
        }

        [Fact]
        public async Task Send_ContactDetails_IsRefusedAndAdminNotifiedAtOnce()
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            var result = await _service.SendAsync(id, _db.CustomerId, "whatsapp me 01012345678");

            Assert.False(result.Succeeded);
            Assert.Empty(_db.Context.ChatMessages);
            Assert.Equal(1, _db.Context.Notifications.Count(n => n.UserId == _db.AdminId));
        }

        [Fact]
        public async Task Send_WhilePending_IsAllowed_AndTechnicianAnswerIsRecorded()
        {
            var id = _db.AddRequest(RequestStatus.Pending);

            Assert.True((await _service.SendAsync(id, _db.CustomerId, "Can you come today?")).Succeeded);
            Assert.True((await _service.SendAsync(id, _db.TechnicianUserId, "Yes, at 5")).Succeeded);

            Assert.Equal(2, _db.Context.ChatMessages.Count());
            Assert.NotNull(_db.Context.ServiceRequests.AsNoTracking().Single(r => r.Id == id).TechnicianRespondedAt);
        }

        [Theory]
        [InlineData(RequestStatus.Completed)]
        [InlineData(RequestStatus.Expired)]
        [InlineData(RequestStatus.NoShow)]
        public async Task Send_AfterTheRequestEnded_IsRefused(RequestStatus status)
        {
            var id = _db.AddRequest(status);
            Assert.False((await _service.SendAsync(id, _db.CustomerId, "hello")).Succeeded);
        }

        [Fact]
        public async Task Send_ByOutsider_IsRefused()
        {
            var id = _db.AddRequest(RequestStatus.Pending);
            Assert.False((await _service.SendAsync(id, _db.OtherCustomerId, "hello")).Succeeded);
        }
    }
}
