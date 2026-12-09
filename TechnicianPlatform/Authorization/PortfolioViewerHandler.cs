using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Authorization
{
    public class PortfolioViewerRequirement : IAuthorizationRequirement { }

    // Work photos: the technician himself, an Admin, or a customer who has sent him a request.
    // The rule itself is in ProfileService.CanViewPortfolioAsync (also used by the public profile page).
    public class PortfolioViewerHandler : AuthorizationHandler<PortfolioViewerRequirement, PortfolioPhoto>
    {
        private readonly IProfileService _profileService;

        public PortfolioViewerHandler(IProfileService profileService)
        {
            _profileService = profileService;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PortfolioViewerRequirement requirement, PortfolioPhoto resource)
        {
            if (!int.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return;

            var isAdmin = context.User.IsInRole(UserRole.Admin.ToString());
            if (await _profileService.CanViewPortfolioAsync(userId, isAdmin, resource.TechnicianProfileId))
                context.Succeed(requirement);
        }
    }
}
