using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Authorization
{
    // Runs before every action for a signed-in user (registered globally in Program.cs):
    // an Admin without two-factor sign-in is sent to /two-factor/setup on every page (team decision: required for Admins).
    // The pages needed to get out of that state stay open (two-factor pages, logout, language).
    public class AccountGateFilter : IActionFilter
    {
        private static readonly HashSet<string> AlwaysOpen = new(StringComparer.OrdinalIgnoreCase)
        {
            "Account.Logout", "Account.AccessDenied", "Home.SetLanguage", "Home.Error", "Home.Privacy"
        };

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
                return;

            if (context.ActionDescriptor is not ControllerActionDescriptor action)
                return;

            if (user.IsInRole(UserRole.Admin.ToString()) &&
                user.FindFirst(AccountClaimsPrincipalFactory.TwoFactorEnabledClaim)?.Value != "true")
            {
                var open = action.ControllerName.Equals("TwoFactor", StringComparison.OrdinalIgnoreCase) ||
                           AlwaysOpen.Contains(action.ControllerName + "." + action.ActionName);
                if (!open)
                    context.Result = new RedirectToActionResult("Setup", "TwoFactor", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
