using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.Authorization
{
    public class RequestPartyRequirement : IAuthorizationRequirement { }

    // Resource-based authorization: the decision needs the request itself (who its customer and technician are),
    // so it is checked after the request is loaded, not with an [Authorize] attribute.
    public class RequestPartyHandler : AuthorizationHandler<RequestPartyRequirement, ServiceRequest>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, RequestPartyRequirement requirement, ServiceRequest resource)
        {
            if (int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) &&
                (resource.CustomerId == userId || resource.TechnicianProfile?.UserId == userId))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
