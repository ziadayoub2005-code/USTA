using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Authorization
{
    public class DocumentOwnerOrAdminRequirement : IAuthorizationRequirement { }

    // Uploaded national ID and certificates are private: only the technician who uploaded them or an Admin opens them.
    public class DocumentOwnerOrAdminHandler : AuthorizationHandler<DocumentOwnerOrAdminRequirement, TechnicianDocument>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, DocumentOwnerOrAdminRequirement requirement, TechnicianDocument resource)
        {
            if (context.User.IsInRole(UserRole.Admin.ToString()))
            {
                context.Succeed(requirement);
            }
            else if (int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) &&
                     resource.TechnicianProfile?.UserId == userId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
