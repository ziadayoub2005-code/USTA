using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.BLL.Services;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.Tests.Services
{
    // Removing work photos (ProfileService on SQLite in memory). Work photos are public, so the owner can delete them;
    // documents have no remove at all (team decision).
    public class ProfileServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly ProfileService _service;

        public ProfileServiceTests()
        {
            var context = _db.Context;
            _service = new ProfileService(
                new UserRepository(context),
                new TechnicianProfileRepository(context),
                new ServiceCategoryRepository(context),
                new ProfileEditRequestRepository(context),
                new GenericRepository<TechnicianService>(context),
                new GenericRepository<WorkingHour>(context),
                new GenericRepository<PortfolioPhoto>(context),
                new TechnicianDocumentRepository(context),
                new ServiceRequestRepository(context));
        }

        public void Dispose() => _db.Dispose();

        private int AddPhoto(int profileId, string path)
        {
            var photo = new PortfolioPhoto { TechnicianProfileId = profileId, FilePath = path, CreatedAt = DateTime.UtcNow };
            _db.Context.PortfolioPhotos.Add(photo);
            _db.Context.SaveChanges();
            return photo.Id;
        }

        [Fact]
        public async Task RemovePortfolioPhoto_Owner_DeletesRowAndReturnsPath()
        {
            var photoId = AddPhoto(_db.TechnicianProfileId, "/uploads/portfolio/id-card.jpg");

            var result = await _service.RemovePortfolioPhotoAsync(_db.TechnicianUserId, photoId);

            Assert.True(result.Succeeded);
            // The controller uses this path to delete the public file as well.
            Assert.Equal("/uploads/portfolio/id-card.jpg", result.Data);
            Assert.False(_db.Context.PortfolioPhotos.AsNoTracking().Any(p => p.Id == photoId));
        }

        [Fact]
        public async Task RemovePortfolioPhoto_AnotherTechniciansPhoto_IsRefused()
        {
            var other = new User { FullName = "Technician Two", Email = "tech2@test.local", UserName = "tech2@test.local", PhoneNumber = "01000000005", CreatedAt = DateTime.UtcNow };
            _db.Context.Users.Add(other);
            _db.Context.SaveChanges();
            var otherProfile = new TechnicianProfile { UserId = other.Id, CategoryId = 1, DisplayName = "Technician Two", WorkArea = "Giza", ContactPhone = "01000000005", CreatedAt = DateTime.UtcNow };
            _db.Context.TechnicianProfiles.Add(otherProfile);
            _db.Context.SaveChanges();
            var photoId = AddPhoto(otherProfile.Id, "/uploads/portfolio/other.jpg");

            var result = await _service.RemovePortfolioPhotoAsync(_db.TechnicianUserId, photoId);

            Assert.False(result.Succeeded);
            Assert.Equal("Photo not found.", result.ErrorMessage);
            Assert.True(_db.Context.PortfolioPhotos.AsNoTracking().Any(p => p.Id == photoId));
        }

        [Fact]
        public async Task RemovePortfolioPhoto_UnknownPhoto_IsRefused()
        {
            var result = await _service.RemovePortfolioPhotoAsync(_db.TechnicianUserId, 9999);

            Assert.False(result.Succeeded);
            Assert.Equal("Photo not found.", result.ErrorMessage);
        }

        // Work photos (team decision): the technician, an Admin, or a customer who has sent him a request.
        [Fact]
        public async Task CanViewPortfolio_OwnerAndAdmin_Yes()
        {
            Assert.True(await _service.CanViewPortfolioAsync(_db.TechnicianUserId, false, _db.TechnicianProfileId));
            Assert.True(await _service.CanViewPortfolioAsync(_db.AdminId, true, _db.TechnicianProfileId));
        }

        [Fact]
        public async Task CanViewPortfolio_CustomerWithoutRequest_No()
        {
            Assert.False(await _service.CanViewPortfolioAsync(_db.CustomerId, false, _db.TechnicianProfileId));
        }

        [Fact]
        public async Task CanViewPortfolio_CustomerWithAnyRequest_Yes_OtherCustomer_No()
        {
            _db.Context.ServiceRequests.Add(new ServiceRequest
            {
                CustomerId = _db.CustomerId,
                TechnicianProfileId = _db.TechnicianProfileId,
                Description = "Broken socket",
                Status = DAL.Enums.RequestStatus.Expired, // any status counts, even a finished one
                CreatedAt = DateTime.UtcNow
            });
            _db.Context.SaveChanges();

            Assert.True(await _service.CanViewPortfolioAsync(_db.CustomerId, false, _db.TechnicianProfileId));
            Assert.False(await _service.CanViewPortfolioAsync(_db.OtherCustomerId, false, _db.TechnicianProfileId));
        }
    }
}
