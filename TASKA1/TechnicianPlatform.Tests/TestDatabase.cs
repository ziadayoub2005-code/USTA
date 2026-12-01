using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TechnicianPlatform.DAL.Context;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Tests
{
    // A real ApplicationDbContext on SQLite in memory: the same mapping (Fluent API configurations, seed data,
    // constraints) as SQL Server, without touching the development database. Each test gets a new empty database.
    public sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;

        public ApplicationDbContext Context { get; }

        // Ids of the seeded rows used by the tests.
        public int CustomerId { get; private set; }
        public int OtherCustomerId { get; private set; }
        public int TechnicianUserId { get; private set; }
        public int TechnicianProfileId { get; private set; }
        public int AdminId { get; private set; }

        public TestDatabase()
        {
            // The in-memory database lives as long as this connection stays open.
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new ApplicationDbContext(options);
            Context.Database.EnsureCreated();
            Seed();
        }

        private void Seed()
        {
            var customer = NewUser("Customer One", "customer1@test.local", "01000000001");
            var otherCustomer = NewUser("Customer Two", "customer2@test.local", "01000000002");
            var technician = NewUser("Technician One", "tech1@test.local", "01000000003");
            var admin = NewUser("Admin One", "admin1@test.local", "01000000004");
            Context.Users.AddRange(customer, otherCustomer, technician, admin);
            Context.SaveChanges();

            // Role 3 = Admin (seed data): the Admins receive some notifications.
            Context.UserRoles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int> { UserId = admin.Id, RoleId = 3 });

            var profile = new TechnicianProfile
            {
                UserId = technician.Id,
                CategoryId = 1, // Electricity (seed data)
                DisplayName = "Technician One",
                WorkArea = "Cairo",
                ContactPhone = "01000000003",
                ApprovalStatus = ApprovalStatus.Approved,
                CreatedAt = DateTime.UtcNow
            };
            // Working every day, the whole day, so "inside working hours" is always true in the tests.
            foreach (var day in Enum.GetValues<DayOfWeek>())
                profile.WorkingHours.Add(new WorkingHour
                {
                    DayOfWeek = day,
                    StartTime = new TimeOnly(0, 0),
                    EndTime = new TimeOnly(23, 59, 59),
                    CreatedAt = DateTime.UtcNow
                });
            Context.TechnicianProfiles.Add(profile);
            Context.SaveChanges();

            CustomerId = customer.Id;
            OtherCustomerId = otherCustomer.Id;
            TechnicianUserId = technician.Id;
            TechnicianProfileId = profile.Id;
            AdminId = admin.Id;
        }

        private static User NewUser(string name, string email, string phone) => new()
        {
            FullName = name,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            PhoneNumber = phone,
            EmailConfirmed = true,
            IsActive = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };

        // Adds a request in the given status between the seeded customer and technician.
        public int AddRequest(RequestStatus status, decimal? finalPrice = null, DateTime? createdAt = null, DateTime? scheduledAt = null)
        {
            var request = new ServiceRequest
            {
                CustomerId = CustomerId,
                TechnicianProfileId = TechnicianProfileId,
                Description = "The light in the kitchen does not work.",
                Latitude = 30.0444,
                Longitude = 31.2357,
                Status = status,
                // The database checks: a completed request has a final price, a cancelled one records who cancelled it.
                FinalPrice = status == RequestStatus.Completed ? finalPrice ?? 100m : finalPrice,
                CancelledByUserId = status == RequestStatus.Cancelled ? CustomerId : null,
                // A Scheduled request has its appointment and estimated price.
                ScheduledAt = status == RequestStatus.Scheduled ? scheduledAt ?? DateTime.UtcNow.AddHours(2) : null,
                EstimatedPrice = status == RequestStatus.Scheduled ? 150m : null,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
            Context.ServiceRequests.Add(request);
            Context.SaveChanges();
            Context.ChangeTracker.Clear();
            return request.Id;
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
