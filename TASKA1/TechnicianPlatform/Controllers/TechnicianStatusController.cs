using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.ViewModels.Status;

namespace TechnicianPlatform.Controllers
{
    [Authorize(Roles = "Technician")]
    public class TechnicianStatusController : Controller
    {
        private readonly ITechnicianStatusService _statusService;
        private readonly IProfileService _profileService;

        public TechnicianStatusController(
            ITechnicianStatusService statusService,
            IProfileService profileService)
        {
            _statusService = statusService;
            _profileService = profileService;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : 0;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return NotFound();

            var canReApply = await _statusService.CanReApplyAsync(userId);
            var remainingDays = await _statusService.GetRemainingWaitingDaysAsync(userId);
            var completedCount = await _profileService.GetCompletedJobsCountAsync(profile.Id);
            var hasNationalId = profile.Documents.Any(d => d.DocumentType == DocumentType.NationalId);

            var model = new TechnicianStatusViewModel
            {
                Id = profile.Id,
                DisplayName = profile.DisplayName,
                Name = profile.Category?.Name ?? string.Empty,
                ApprovalStatus = profile.ApprovalStatus,
                ReviewedAt = profile.ReviewedAt,
                CanReApply = canReApply,
                RemainingWaitingDays = remainingDays,
                CancellationsCount = profile.CancellationsCount,
                CompletedJobsCount = completedCount,
                HasNationalIdUploaded = hasNationalId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReApply()
        {
            var userId = GetCurrentUserId();
            var result = await _statusService.ReApplyAfterRejectionAsync(userId);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            else
            {
                TempData["SuccessMessage"] = "Your application has been resubmitted and is now pending Admin review!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
