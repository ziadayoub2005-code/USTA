using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.Controllers
{
    // The bell: list of the user's notifications, open one (marks it read), mark all read, and the unread count.
    [Authorize]
    public class NotificationsController : Controller
    {
        private const int PageSize = 10;

        private readonly INotificationService _notificationService;
        private readonly IServiceRequestService _requestService;

        public NotificationsController(INotificationService notificationService, IServiceRequestService requestService)
        {
            _notificationService = notificationService;
            _requestService = requestService;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            return View(await _notificationService.GetPageAsync(GetCurrentUserId(), page, PageSize));
        }

        // Called every 30 seconds by the bell. It also runs the request timeouts (Expired / NoShow),
        // so they happen while anyone is using the site.
        [HttpGet]
        public async Task<IActionResult> Count()
        {
            await _requestService.ProcessTimeoutsAsync();
            return Json(new { count = await _notificationService.GetUnreadCountAsync(GetCurrentUserId()) });
        }

        [HttpGet]
        public async Task<IActionResult> Open(int id)
        {
            var url = await _notificationService.OpenAsync(id, GetCurrentUserId());
            if (url == null)
                return NotFound();

            return LocalRedirect(Url.IsLocalUrl(url) ? url : "/");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            await _notificationService.MarkAllReadAsync(GetCurrentUserId());
            return RedirectToAction(nameof(Index));
        }
    }
}
