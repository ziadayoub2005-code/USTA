using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.Authorization
{
    // Adds a claim to the sign-in cookie, so AccountGateFilter needs no database query on every page:
    // whether two-factor sign-in is on.
    // They are refreshed at sign-in, by RefreshSignInAsync, and by the security stamp check every minute.
    public class AccountClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole<int>>
    {
        public const string TwoFactorEnabledClaim = "taska:two_factor";

        public AccountClaimsPrincipalFactory(
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim(TwoFactorEnabledClaim, user.TwoFactorEnabled ? "true" : "false"));
            return identity;
        }
    }
}
