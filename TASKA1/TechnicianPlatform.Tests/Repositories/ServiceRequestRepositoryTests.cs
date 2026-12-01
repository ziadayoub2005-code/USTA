using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.Tests.Repositories
{
    // Queries of ServiceRequestRepository on a real database (SQLite in memory).
    public class ServiceRequestRepositoryTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly ServiceRequestRepository _repository;

        public ServiceRequestRepositoryTests()
        {
            _repository = new ServiceRequestRepository(_db.Context);
        }

        public void Dispose() => _db.Dispose();

        [Fact]
        public async Task GetDetailsAsync_LoadsBothParties()
        {
            var id = _db.AddRequest(RequestStatus.Scheduled);

            var request = await _repository.GetDetailsAsync(id);

            Assert.NotNull(request);
            Assert.NotNull(request!.Customer);
            Assert.NotNull(request.TechnicianProfile);
            Assert.Equal(_db.TechnicianUserId, request.TechnicianProfile.UserId);
        }

        [Fact]
        public async Task GetDetailsAsync_UnknownId_ReturnsNull()
        {
            Assert.Null(await _repository.GetDetailsAsync(999));
        }

        [Fact]
        public async Task IsPartyAsync_OnlyCustomerAndTechnician()
        {
            var id = _db.AddRequest(RequestStatus.Scheduled);

            Assert.True(await _repository.IsPartyAsync(id, _db.CustomerId));
            Assert.True(await _repository.IsPartyAsync(id, _db.TechnicianUserId));
            Assert.False(await _repository.IsPartyAsync(id, _db.OtherCustomerId));
        }

        [Fact]
        public async Task GetCustomerPageAsync_PagesOfTen_FilteredByStatus()
        {
            for (var i = 0; i < 12; i++)
                _db.AddRequest(RequestStatus.Pending);
            _db.AddRequest(RequestStatus.Completed, 100m);

            var firstPage = await _repository.GetCustomerPageAsync(_db.CustomerId, RequestStatus.Pending, 1, 10);
            var secondPage = await _repository.GetCustomerPageAsync(_db.CustomerId, RequestStatus.Pending, 2, 10);
            var otherCustomer = await _repository.GetCustomerPageAsync(_db.OtherCustomerId, null, 1, 10);

            Assert.Equal(12, firstPage.TotalCount);
            Assert.Equal(10, firstPage.Items.Count);
            Assert.Equal(2, secondPage.Items.Count);
            Assert.All(firstPage.Items, r => Assert.Equal(RequestStatus.Pending, r.Status));
            Assert.Empty(otherCustomer.Items);
        }

        [Fact]
        public async Task CountAsync_CountsTheGivenStatuses()
        {
            _db.AddRequest(RequestStatus.Pending);
            _db.AddRequest(RequestStatus.Scheduled);
            _db.AddRequest(RequestStatus.InProgress);
            _db.AddRequest(RequestStatus.Completed, 50m);

            Assert.Equal(2, await _repository.CountAsync(RequestStatus.Scheduled, RequestStatus.InProgress));
            Assert.Equal(1, await _repository.CountAsync(RequestStatus.Completed));
        }
    }
}
