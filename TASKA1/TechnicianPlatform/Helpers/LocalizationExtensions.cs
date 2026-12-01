using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace TechnicianPlatform.Helpers
{
    // Translates a message written in English (the key in SharedResource.ar.resx) to the current interface language.
    // Used for messages added with ModelState.AddModelError, which the views show as they are.
    public static class LocalizationExtensions
    {
        public static string Localize(this Controller controller, string? message)
        {
            if (string.IsNullOrEmpty(message))
                return string.Empty;

            var localizer = controller.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<SharedResource>>();
            return localizer[message];
        }
    }
}
