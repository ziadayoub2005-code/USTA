using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.Models;
using TechnicianPlatform.ViewModels.Home;
using TechnicianPlatform.ViewModels.ServiceRequest;

namespace TechnicianPlatform.Controllers
{
    public class HomeController : Controller
    {
        private const int PageSize = 10;

        private readonly ITechnicianSearchService _searchService;
        private readonly IProfileService _profileService;
        private readonly IServiceRequestService _requestService;
        private readonly IAccountService _accountService;

        public HomeController(
            ITechnicianSearchService searchService,
            IProfileService profileService,
            IServiceRequestService requestService,
            IAccountService accountService)
        {
            _searchService = searchService;
            _profileService = profileService;
            _requestService = requestService;
            _accountService = accountService;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        // Not signed in: the welcome (splash) page; each role goes to its own home (NFR-03).
        public async Task<IActionResult> Index(TechnicianSearchViewModel model)
        {
            if (User.Identity?.IsAuthenticated != true)
                return View("Splash");

            if (User.IsInRole(UserRole.Admin.ToString()))
                return RedirectToAction("Dashboard", "Admin");

            if (User.IsInRole(UserRole.Technician.ToString()))
                return await TechnicianHome();

            return await CustomerHome(model);
        }

        #region Session: last search and last location
        // Kept on the server (Session) for the customer's visit, like the course demo (SetString / SetInt32).
        // A plain visit to the home page (no query string) restores them; any search (even an empty one) replaces them.
        private const string SessionCategory = "Search.CategoryId";
        private const string SessionTerm = "Search.Term";
        private const string SessionLatitude = "Search.Latitude";
        private const string SessionLongitude = "Search.Longitude";
        private const string SessionAvailableNow = "Search.AvailableNow";

        private void SaveSearchToSession(TechnicianSearchViewModel model)
        {
            if (model.CategoryId.HasValue) HttpContext.Session.SetInt32(SessionCategory, model.CategoryId.Value);
            else HttpContext.Session.Remove(SessionCategory);

            if (!string.IsNullOrWhiteSpace(model.SearchTerm)) HttpContext.Session.SetString(SessionTerm, model.SearchTerm);
            else HttpContext.Session.Remove(SessionTerm);

            HttpContext.Session.SetInt32(SessionAvailableNow, model.AvailableNow ? 1 : 0);

            // Turning the location button off removes the saved location too.
            if (model.Latitude.HasValue && model.Longitude.HasValue)
            {
                HttpContext.Session.SetString(SessionLatitude, model.Latitude.Value.ToString(CultureInfo.InvariantCulture));
                HttpContext.Session.SetString(SessionLongitude, model.Longitude.Value.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                HttpContext.Session.Remove(SessionLatitude);
                HttpContext.Session.Remove(SessionLongitude);
            }
        }

        private void RestoreSearchFromSession(TechnicianSearchViewModel model)
        {
            model.CategoryId = HttpContext.Session.GetInt32(SessionCategory);
            model.SearchTerm = HttpContext.Session.GetString(SessionTerm);
            model.AvailableNow = HttpContext.Session.GetInt32(SessionAvailableNow) == 1;

            if (double.TryParse(HttpContext.Session.GetString(SessionLatitude), NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) &&
                double.TryParse(HttpContext.Session.GetString(SessionLongitude), NumberStyles.Float, CultureInfo.InvariantCulture, out var lng))
            {
                model.Latitude = lat;
                model.Longitude = lng;
            }
        }
        #endregion

        // Customer home: search by name and/or nearest location, filter by category, 10 per page.
        private async Task<IActionResult> CustomerHome(TechnicianSearchViewModel model)
        {
            if (Request.Query.Count == 0)
                RestoreSearchFromSession(model);
            else
                SaveSearchToSession(model);

            var user = await _accountService.GetUserByIdAsync(GetCurrentUserId());

            model.FullName = user?.FullName ?? string.Empty;
            model.Categories = await _profileService.GetActiveCategoriesAsync();
            model.Results = await _searchService.SearchAsync(
                model.SearchTerm, model.CategoryId, model.Latitude, model.Longitude, model.AvailableNow, model.Page, PageSize);
            model.Page = model.Results.Page;

            return View("CustomerHome", model);
        }

        private async Task<IActionResult> TechnicianHome()
        {
            await _requestService.ProcessTimeoutsAsync();

            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return RedirectToAction("Login", "Account");

            var activeJob = await _requestService.GetActiveJobAsync(userId);
            var latest = await _requestService.GetTechnicianRequestsAsync(userId, null, 1, 5);

            var model = new TechnicianHomeViewModel
            {
                DisplayName = profile.DisplayName,
                ApprovalStatus = profile.ApprovalStatus,
                HasWorkingHours = await _profileService.HasWorkingHoursAsync(userId),
                NoShowCount = profile.NoShowCount,
                CompletedJobsCount = await _profileService.GetCompletedJobsCountAsync(profile.Id),
                AverageRating = profile.Reviews.Count > 0 ? Math.Round(profile.Reviews.Average(r => r.Stars), 1) : 0,
                TodayEarnings = await _requestService.GetTodayEarningsAsync(userId),
                ActiveJob = activeJob == null ? null : new ServiceRequestItemViewModel
                {
                    Id = activeJob.Id,
                    Description = activeJob.Description,
                    Status = activeJob.Status,
                    CreatedAt = activeJob.CreatedAt,
                    FullName = activeJob.Customer?.FullName ?? string.Empty
                },
                Jobs = latest.Items.Select(r => new ServiceRequestItemViewModel
                {
                    Id = r.Id,
                    Description = r.Description,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    FinalPrice = r.FinalPrice,
                    FullName = r.Customer?.FullName ?? string.Empty
                }).ToList()
            };

            return View("TechnicianHome", model);
        }

        // Language switch (Arabic / English), kept in a cookie for one year.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string culture, string? returnUrl)
        {
            if (culture != "ar" && culture != "en")
                culture = "en";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture("en", culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

            return LocalRedirect(string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/" : returnUrl);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
