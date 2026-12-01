using TechnicianPlatform.Helpers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.ViewModels.Admin;
using TechnicianPlatform.ViewModels.Complaints;

namespace TechnicianPlatform.Controllers
{
    // Admin console. Several Admin accounts may exist; every action here needs the Admin role (NFR-03).
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private const int PageSize = 10;

        private readonly IAdminService _adminService;
        private readonly IComplaintService _complaintService;
        private readonly IServiceRequestService _requestService;

        public AdminController(IAdminService adminService, IComplaintService complaintService, IServiceRequestService requestService)
        {
            _adminService = adminService;
            _complaintService = complaintService;
            _requestService = requestService;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        // Shows the result of an action as the same success / error banner used everywhere.
        private void SetResultMessage(ServiceResult result, string successMessage)
        {
            if (result.Succeeded)
                TempData["SuccessMessage"] = successMessage;
            else
                TempData["ErrorMessage"] = result.ErrorMessage;
        }

        // ================= DASHBOARD =================

        public async Task<IActionResult> Dashboard()
        {
            await _requestService.ProcessTimeoutsAsync();
            var model = new AdminDashboardViewModel
            {
                Stats = await _adminService.GetDashboardAsync(),
                RecentRequests = await _adminService.GetRecentRequestsAsync(10)
            };
            return View(model);
        }

        // ================= REQUESTS =================

        public async Task<IActionResult> Requests(RequestStatus? status, int page = 1)
        {
            await _requestService.ProcessTimeoutsAsync();
            ViewBag.Status = status;
            return View(await _adminService.GetRequestsAsync(status, page, PageSize));
        }

        public async Task<IActionResult> RequestDetails(int id)
        {
            var request = await _adminService.GetRequestAsync(id);
            return request == null ? NotFound() : View(request);
        }

        // ================= CUSTOMERS =================

        public async Task<IActionResult> Customers(string? searchTerm, int page = 1)
        {
            ViewBag.SearchTerm = searchTerm;
            return View(await _adminService.GetCustomersAsync(searchTerm, page, PageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCustomerActive(int id, bool isActive, string? searchTerm, int page = 1)
        {
            var result = await _adminService.SetUserActiveAsync(GetCurrentUserId(), id, isActive);
            SetResultMessage(result, isActive ? "Account activated." : "Account deactivated.");
            return RedirectToAction(nameof(Customers), new { searchTerm, page });
        }

        // ================= TECHNICIANS =================

        public async Task<IActionResult> Technicians(ApprovalStatus? status, int page = 1)
        {
            ViewBag.Status = status;
            return View(await _adminService.GetTechniciansAsync(status, page, PageSize));
        }

        public async Task<IActionResult> Technician(int id)
        {
            var profile = await _adminService.GetTechnicianAsync(id);
            return profile == null ? NotFound() : View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveTechnician(int id)
        {
            SetResultMessage(await _adminService.ApproveTechnicianAsync(GetCurrentUserId(), id), "Technician approved.");
            return RedirectToAction(nameof(Technician), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectTechnician(int id)
        {
            SetResultMessage(await _adminService.RejectTechnicianAsync(GetCurrentUserId(), id), "Technician rejected.");
            return RedirectToAction(nameof(Technician), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuspendTechnician(int id)
        {
            SetResultMessage(await _adminService.SuspendTechnicianAsync(GetCurrentUserId(), id), "Technician suspended.");
            return RedirectToAction(nameof(Technician), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReactivateTechnician(int id)
        {
            SetResultMessage(await _adminService.ReactivateTechnicianAsync(GetCurrentUserId(), id), "Technician reactivated.");
            return RedirectToAction(nameof(Technician), new { id });
        }

        // ================= PROFILE EDIT REQUESTS =================

        public async Task<IActionResult> EditRequests(int page = 1)
        {
            return View(await _adminService.GetEditRequestsAsync(page, PageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveEditRequest(int id, int page = 1)
        {
            SetResultMessage(await _adminService.ApproveEditRequestAsync(GetCurrentUserId(), id), "Edit request approved.");
            return RedirectToAction(nameof(EditRequests), new { page });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectEditRequest(int id, int page = 1)
        {
            SetResultMessage(await _adminService.RejectEditRequestAsync(GetCurrentUserId(), id), "Edit request rejected.");
            return RedirectToAction(nameof(EditRequests), new { page });
        }

        // ================= CATEGORIES =================

        public async Task<IActionResult> Categories(int? editId)
        {
            ViewBag.Categories = await _adminService.GetCategoriesAsync();

            var model = new CategoryFormViewModel();
            if (editId.HasValue)
            {
                var category = await _adminService.GetCategoryAsync(editId.Value);
                if (category != null)
                {
                    model.Id = category.Id;
                    model.Name = category.Name;
                    model.Description = category.Description;
                    model.IsActive = category.IsActive;
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCategory(CategoryFormViewModel model, [FromRoute] int? id)
        {
            // The id in the URL must be the id in the form (a changed hidden field is refused before any query).
            if (model.Id != id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _adminService.GetCategoriesAsync();
                return View(nameof(Categories), model);
            }

            var result = await _adminService.SaveCategoryAsync(GetCurrentUserId(), model.Id, model.Name, model.Description, model.IsActive);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? string.Empty));
                ViewBag.Categories = await _adminService.GetCategoriesAsync();
                return View(nameof(Categories), model);
            }

            TempData["SuccessMessage"] = "Category saved.";
            return RedirectToAction(nameof(Categories));
        }

        // ================= PAYMENTS & REVIEWS =================

        public async Task<IActionResult> Payments(int page = 1)
        {
            return View(await _adminService.GetPaymentsAsync(page, PageSize));
        }

        // Cash payments below the estimated or final price (team decision).
        public async Task<IActionResult> CashReviews(int page = 1)
        {
            return View(await _adminService.GetCashReviewsAsync(page, PageSize));
        }

        // All payments of one technician (cash and card) side by side, to compare the cash amounts he reports.
        public async Task<IActionResult> TechnicianPayments(int id)
        {
            ViewData["TechnicianProfileId"] = id;
            return View(await _adminService.GetTechnicianPaymentsAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkCashReviewed(int id, string? note, int page = 1)
        {
            SetResultMessage(await _adminService.MarkCashPaymentReviewedAsync(GetCurrentUserId(), id, note), "Payment marked as reviewed.");
            return RedirectToAction(nameof(CashReviews), new { page });
        }

        public async Task<IActionResult> Reviews(int page = 1)
        {
            return View(await _adminService.GetReviewsAsync(page, PageSize));
        }

        // ================= COMPLAINTS (BR-16) =================

        public async Task<IActionResult> Complaints(ComplaintStatus? status, int page = 1)
        {
            ViewBag.Status = status;
            return View(await _complaintService.GetAllAsync(status, page, PageSize));
        }

        public async Task<IActionResult> Complaint(int id)
        {
            var complaint = await _complaintService.GetByIdAsync(id);
            if (complaint == null)
                return NotFound();

            ViewBag.Complaint = complaint;
            return View(new RespondComplaintViewModel { Id = complaint.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RespondComplaint(RespondComplaintViewModel model, [FromRoute] int id)
        {
            if (model.Id != id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Complaint = await _complaintService.GetByIdAsync(model.Id);
                return View(nameof(Complaint), model);
            }

            var result = await _complaintService.RespondAndCloseAsync(model.Id, GetCurrentUserId(), model.AdminResponse, model.ActionTaken);
            SetResultMessage(result, "Complaint answered and closed.");
            return RedirectToAction(nameof(Complaint), new { id = model.Id });
        }
    
        // ================= DELETED ACCOUNTS (restore requests) =================

        [HttpGet]
        public async Task<IActionResult> RestoreRequests(int page = 1)
        {
            return View(await _adminService.GetRestoreRequestsAsync(page, PageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreAccount(int id, int page = 1)
        {
            SetResultMessage(await _adminService.RestoreAccountAsync(GetCurrentUserId(), id), "Account restored.");
            return RedirectToAction(nameof(RestoreRequests), new { page });
        }

        // ================= DECISIONS LOG =================

        [HttpGet]
        public async Task<IActionResult> Log(int? adminId, AdminActionType? action, int page = 1)
        {
            ViewBag.Admins = await _adminService.GetAdminsAsync();
            ViewBag.AdminId = adminId;
            ViewBag.Action = action;
            return View(await _adminService.GetActionLogAsync(adminId, action, page, PageSize));
        }
    }
}
