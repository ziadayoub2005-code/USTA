using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.ViewModels.Complaints;

namespace TechnicianPlatform.Controllers
{
    // Complaints from customers and technicians (BR-15). A user sees only his own complaints.
    [Authorize(Roles = "Customer,Technician")]
    public class ComplaintController : Controller
    {
        private readonly IComplaintService _complaintService;

        public ComplaintController(IComplaintService complaintService)
        {
            _complaintService = complaintService;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var complaints = await _complaintService.GetMineAsync(GetCurrentUserId());
            return View(complaints);
        }

        // Posted from the floating "Support" form in the layout.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateComplaintViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                return RedirectBack(model.ReturnUrl);
            }

            var result = await _complaintService.CreateAsync(GetCurrentUserId(), model.Subject, model.Details, model.ServiceRequestId);
            if (result.Succeeded)
                TempData["SuccessMessage"] = "Your complaint was sent. An Admin will respond.";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectBack(model.ReturnUrl);
        }

        private IActionResult RedirectBack(string? returnUrl) =>
            !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
    }
}
