using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TechnicianPlatform.Authorization;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Tests.Web
{
    // Resource-based authorization handlers: who may open a request and who may open a document.
    public class AuthorizationHandlerTests
    {
        private static ClaimsPrincipal UserWith(int id, string role) =>
            new(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Role, role)
            }, "Test"));

        private static async Task<bool> Allowed<TRequirement, TResource>(
            AuthorizationHandler<TRequirement, TResource> handler, TRequirement requirement, ClaimsPrincipal user, TResource resource)
            where TRequirement : IAuthorizationRequirement
        {
            var context = new AuthorizationHandlerContext(new IAuthorizationRequirement[] { requirement }, user, resource);
            await handler.HandleAsync(context);
            return context.HasSucceeded;
        }

        private static readonly ServiceRequest Request = new()
        {
            Id = 1,
            CustomerId = 10,
            TechnicianProfile = new TechnicianProfile { UserId = 20 }
        };

        [Theory]
        [InlineData(10, "Customer", true)]    // the request's customer
        [InlineData(20, "Technician", true)]  // the request's technician
        [InlineData(11, "Customer", false)]   // another customer
        [InlineData(21, "Technician", false)] // another technician
        [InlineData(1, "Admin", false)]       // Admins use their own pages
        public async Task RequestParty_OnlyItsCustomerAndTechnician(int userId, string role, bool expected)
        {
            var allowed = await Allowed(new RequestPartyHandler(), new RequestPartyRequirement(), UserWith(userId, role), Request);
            Assert.Equal(expected, allowed);
        }

        private static readonly TechnicianDocument Document = new()
        {
            Id = 1,
            DocumentType = DocumentType.NationalId,
            TechnicianProfile = new TechnicianProfile { UserId = 20 }
        };

        [Theory]
        [InlineData(20, "Technician", true)]  // owner
        [InlineData(1, "Admin", true)]        // any Admin
        [InlineData(21, "Technician", false)] // another technician
        [InlineData(10, "Customer", false)]   // a customer
        public async Task Document_OwnerOrAdmin(int userId, string role, bool expected)
        {
            var allowed = await Allowed(new DocumentOwnerOrAdminHandler(), new DocumentOwnerOrAdminRequirement(), UserWith(userId, role), Document);
            Assert.Equal(expected, allowed);
        }
    }
}
