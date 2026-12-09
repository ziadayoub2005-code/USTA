using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.StaticFiles;
using TechnicianPlatform.Authorization;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.Helpers;
using TechnicianPlatform.ViewModels.Profile;

namespace TechnicianPlatform.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        private readonly IAccountService _accountService;
        private readonly IWebHostEnvironment _environment;
        private readonly IAuthorizationService _authorizationService;
        private readonly IServiceRequestService _requestService;

        public ProfileController(
            IProfileService profileService,
            IAccountService accountService,
            IWebHostEnvironment environment,
            IAuthorizationService authorizationService,
            IServiceRequestService requestService)
        {
            _profileService = profileService;
            _accountService = accountService;
            _environment = environment;
            _authorizationService = authorizationService;
            _requestService = requestService;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : 0;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Only redirects by role; nothing to await.
            if (User.IsInRole(UserRole.Technician.ToString()))
                return RedirectToAction(nameof(TechnicianProfile));

            return RedirectToAction(nameof(CustomerProfile));
        }

        // ================= CUSTOMER PROFILE =================

        [HttpGet]
        public async Task<IActionResult> CustomerProfile()
        {
            var userId = GetCurrentUserId();
            var user = await _profileService.GetCustomerProfileAsync(userId);
            if (user == null)
                return NotFound();

            var model = new CustomerProfileViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                CreatedAt = user.CreatedAt,
                TotalRequests = user.CustomerRequests.Count,
                CompletedRequests = user.CustomerRequests.Count(r => r.Status == RequestStatus.Completed),
                ReviewsCount = user.GivenReviews.Count
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditCustomer()
        {
            var userId = GetCurrentUserId();
            var user = await _profileService.GetCustomerProfileAsync(userId);
            if (user == null)
                return NotFound();

            var model = new EditCustomerProfileViewModel
            {
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Email = user.Email ?? string.Empty
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCustomer(EditCustomerProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetCurrentUserId();
            var result = await _profileService.UpdateCustomerProfileAsync(userId, model.FullName, model.PhoneNumber);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to update profile."));
                return View(model);
            }

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction(nameof(CustomerProfile));
        }

        // ================= TECHNICIAN PROFILE =================

        [HttpGet]
        public async Task<IActionResult> TechnicianProfile()
        {
            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return RedirectToAction(nameof(CustomerProfile));

            var totalReviews = profile.Reviews.Count;
            var avgRating = totalReviews > 0 ? profile.Reviews.Average(r => r.Stars) : 0;
            var completedCount = await _profileService.GetCompletedJobsCountAsync(profile.Id);
            var hasPendingEdit = profile.EditRequests.Any(e => e.Status == EditRequestStatus.Pending);

            var model = new TechnicianProfileViewModel
            {
                Id = profile.Id,
                UserId = profile.UserId,
                DisplayName = profile.DisplayName,
                Email = profile.User.Email ?? string.Empty,
                ContactPhone = profile.ContactPhone,
                WorkArea = profile.WorkArea,
                Bio = profile.Bio,
                Name = profile.Category?.Name ?? string.Empty,
                ApprovalStatus = profile.ApprovalStatus,
                ReviewedAt = profile.ReviewedAt,
                CancellationsCount = profile.CancellationsCount,
                AverageRating = Math.Round(avgRating, 1),
                TotalReviews = totalReviews,
                CompletedJobsCount = completedCount,
                HasPendingEditRequest = hasPendingEdit,
                CreatedAt = profile.CreatedAt,
                Services = profile.Services.Select(s => new TechnicianServiceItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Price = s.Price
                }).ToList(),
                WorkingHours = profile.WorkingHours.OrderBy(w => w.DayOfWeek).Select(w => new WorkingHourItemViewModel
                {
                    DayOfWeek = w.DayOfWeek,
                    DayName = w.DayOfWeek.ToString(),
                    IsDayOff = w.IsDayOff,
                    StartTime = w.StartTime,
                    EndTime = w.EndTime
                }).ToList(),
                PortfolioPhotos = profile.PortfolioPhotos.Select(p => new PortfolioPhotoItemViewModel
                {
                    Id = p.Id,
                    FilePath = p.FilePath
                }).ToList(),
                Documents = profile.Documents.Select(d => new TechnicianDocumentItemViewModel
                {
                    Id = d.Id,
                    DocumentType = d.DocumentType,
                    CreatedAt = d.CreatedAt
                }).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditTechnician()
        {
            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return NotFound();

            var categories = await _profileService.GetActiveCategoriesAsync();
            var pendingEdit = profile.EditRequests.FirstOrDefault(r => r.Status == EditRequestStatus.Pending);

            var model = new EditTechnicianProfileViewModel
            {
                DisplayName = pendingEdit?.DisplayName ?? profile.DisplayName,
                CategoryId = pendingEdit?.CategoryId ?? profile.CategoryId,
                WorkArea = pendingEdit?.WorkArea ?? profile.WorkArea,
                ContactPhone = pendingEdit?.ContactPhone ?? profile.ContactPhone,
                Bio = pendingEdit?.Bio ?? profile.Bio,
                Latitude = pendingEdit?.Latitude ?? profile.Latitude,
                Longitude = pendingEdit?.Longitude ?? profile.Longitude,
                IsApproved = profile.ApprovalStatus == ApprovalStatus.Approved,
                HasPendingEditRequest = pendingEdit != null,
                AvailableCategories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = this.Localize(c.Name),
                    Selected = c.Id == (pendingEdit?.CategoryId ?? profile.CategoryId)
                })
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTechnician(EditTechnicianProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _profileService.GetActiveCategoriesAsync();
                model.AvailableCategories = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = this.Localize(c.Name) });
                return View(model);
            }

            var userId = GetCurrentUserId();
            var dto = new ProfileEditRequestDto
            {
                CategoryId = model.CategoryId,
                DisplayName = model.DisplayName,
                Bio = model.Bio,
                WorkArea = model.WorkArea,
                ContactPhone = model.ContactPhone,
                Latitude = model.Latitude,
                Longitude = model.Longitude
            };

            var result = await _profileService.RequestBasicDataUpdateAsync(userId, dto);
            if (!result.Succeeded)
            {
                var categories = await _profileService.GetActiveCategoriesAsync();
                model.AvailableCategories = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = this.Localize(c.Name) });
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to update profile."));
                return View(model);
            }

            if (model.IsApproved)
            {
                TempData["SuccessMessage"] = "Your basic profile updates were submitted and are pending Admin review. Customers will continue seeing your existing data until approved.";
            }
            else
            {
                TempData["SuccessMessage"] = "Profile details updated successfully!";
            }

            return RedirectToAction(nameof(TechnicianProfile));
        }

        // ================= PUBLIC PROFILE (FR-20) =================

        [HttpGet]
        public async Task<IActionResult> PublicProfile(int id)
        {
            var profile = await _profileService.GetTechnicianPublicProfileAsync(id);
            if (profile == null)
                return NotFound();

            var totalReviews = profile.Reviews.Count;
            var avgRating = totalReviews > 0 ? profile.Reviews.Average(r => r.Stars) : 0;
            var canReceive = await _requestService.CanReceiveRequestsAsync(profile.Id);
            var canSeeWorkPhotos = await _profileService.CanViewPortfolioAsync(
                GetCurrentUserId(), User.IsInRole(UserRole.Admin.ToString()), profile.Id);

            var model = new TechnicianPublicProfileViewModel
            {
                Id = profile.Id,
                DisplayName = profile.DisplayName,
                Name = profile.Category?.Name ?? string.Empty,
                WorkArea = profile.WorkArea,
                Bio = profile.Bio,
                CancellationsCount = profile.CancellationsCount,
                NoShowCount = profile.NoShowCount,
                CanReceiveRequests = canReceive.Succeeded,
                UnavailableReason = canReceive.ErrorMessage,
                AverageRating = Math.Round(avgRating, 1),
                TotalReviews = totalReviews,
                Services = profile.Services.Select(s => new TechnicianServiceItemViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Price = s.Price
                }).ToList(),
                WorkingHours = profile.WorkingHours.OrderBy(w => w.DayOfWeek).Select(w => new WorkingHourItemViewModel
                {
                    DayOfWeek = w.DayOfWeek,
                    DayName = w.DayOfWeek.ToString(),
                    IsDayOff = w.IsDayOff,
                    StartTime = w.StartTime,
                    EndTime = w.EndTime
                }).ToList(),
                CanSeeWorkPhotos = canSeeWorkPhotos,
                PortfolioPhotos = canSeeWorkPhotos
                    ? profile.PortfolioPhotos.Select(p => new PortfolioPhotoItemViewModel { Id = p.Id, FilePath = p.FilePath }).ToList()
                    : new List<PortfolioPhotoItemViewModel>(),
                Reviews = profile.Reviews.OrderByDescending(r => r.CreatedAt).Select(r => new TechnicianReviewItemViewModel
                {
                    FullName = r.Customer?.FullName ?? string.Empty,
                    Stars = r.Stars,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList()
            };

            return View(model);
        }

        // ================= SERVICES MANAGEMENT (FR-10, BR-08) =================

        [HttpGet]
        public async Task<IActionResult> ManageServices()
        {
            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return NotFound();

            ViewBag.Services = profile.Services.Select(s => new TechnicianServiceItemViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Price = s.Price
            }).ToList();

            return View(new AddTechnicianServiceViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(AddTechnicianServiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Keep the first validation message across the redirect.
                TempData["ErrorMessage"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                return RedirectToAction(nameof(ManageServices));
            }

            var userId = GetCurrentUserId();
            var result = await _profileService.AddTechnicianServiceAsync(userId, model.Name, model.Price);
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Service added successfully!";

            return RedirectToAction(nameof(ManageServices));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveService(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _profileService.RemoveTechnicianServiceAsync(userId, id);
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Service removed successfully!";

            return RedirectToAction(nameof(ManageServices));
        }

        // ================= WORKING HOURS MANAGEMENT (FR-12, BR-08) =================

        [HttpGet]
        public async Task<IActionResult> ManageWorkingHours()
        {
            var userId = GetCurrentUserId();
            var profile = await _profileService.GetTechnicianProfileByUserIdAsync(userId);
            if (profile == null)
                return NotFound();

            var existingHours = profile.WorkingHours.ToDictionary(w => w.DayOfWeek);
            var list = new List<WorkingHourItemViewModel>();

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                if (existingHours.TryGetValue(day, out var wh))
                {
                    list.Add(new WorkingHourItemViewModel
                    {
                        DayOfWeek = day,
                        DayName = day.ToString(),
                        IsDayOff = wh.IsDayOff,
                        StartTime = wh.StartTime,
                        EndTime = wh.EndTime
                    });
                }
                else
                {
                    list.Add(new WorkingHourItemViewModel
                    {
                        DayOfWeek = day,
                        DayName = day.ToString(),
                        IsDayOff = (day == DayOfWeek.Friday),
                        StartTime = new TimeOnly(9, 0),
                        EndTime = new TimeOnly(18, 0)
                    });
                }
            }

            return View(new ManageWorkingHoursViewModel { WorkingHours = list });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageWorkingHours(ManageWorkingHoursViewModel model)
        {
            // FluentValidation: unique days, start and end on working days, end after start.
            if (!ModelState.IsValid)
                return View(model);

            var userId = GetCurrentUserId();
            var dtos = model.WorkingHours.Select(h => new WorkingHourDto
            {
                DayOfWeek = h.DayOfWeek,
                IsDayOff = h.IsDayOff,
                StartTime = h.IsDayOff ? null : h.StartTime,
                EndTime = h.IsDayOff ? null : h.EndTime
            }).ToList();

            var result = await _profileService.SaveWorkingHoursAsync(userId, dtos);
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Working hours saved successfully!";

            return RedirectToAction(nameof(TechnicianProfile));
        }

        // ================= PORTFOLIO PHOTOS & DOCUMENTS (FR-11, FR-13) =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPortfolioPhoto(UploadPortfolioPhotoViewModel model)
        {
            if (!ModelState.IsValid || !UploadRules.IsValid(model.File, UploadRules.PhotoTypes, UploadRules.SmallMaxBytes))
            {
                TempData["ErrorMessage"] = "Please upload a JPG, PNG or WEBP image up to 1 MB.";
                return RedirectToAction(nameof(TechnicianProfile));
            }

            // Work photos are private (outside wwwroot): shown only through Photo() after the PortfolioViewer check.
            var uploadsFolder = PortfolioFolder();
            Directory.CreateDirectory(uploadsFolder);

            var fileName = UploadRules.NewFileName(model.File);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var userId = GetCurrentUserId();
            var result = await _profileService.AddPortfolioPhotoAsync(userId, fileName);

            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Portfolio photo uploaded successfully!";

            return RedirectToAction(nameof(TechnicianProfile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePortfolioPhoto(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _profileService.RemovePortfolioPhotoAsync(userId, id);
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
            {
                // The file is deleted too, not only the row.
                var file = Path.Combine(PortfolioFolder(), Path.GetFileName(result.Data!));
                if (System.IO.File.Exists(file))
                    System.IO.File.Delete(file);
                TempData["SuccessMessage"] = "Photo removed.";
            }

            return RedirectToAction(nameof(TechnicianProfile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocument(UploadDocumentViewModel model)
        {
            if (!ModelState.IsValid || !UploadRules.IsValid(model.File, UploadRules.DocumentTypes, UploadRules.SmallMaxBytes))
            {
                TempData["ErrorMessage"] = "Please upload a PDF, JPG or PNG file up to 1 MB.";
                return RedirectToAction(nameof(TechnicianProfile));
            }

            // Documents are stored outside wwwroot so they can never be opened by a direct link.
            var uploadsFolder = DocumentsFolder();
            Directory.CreateDirectory(uploadsFolder);

            var fileName = UploadRules.NewFileName(model.File);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var userId = GetCurrentUserId();
            var result = await _profileService.AddDocumentAsync(userId, model.DocumentType, fileName);

            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = model.DocumentType == DocumentType.NationalId
                    ? "National ID uploaded for Admin review."
                    : "Certificate uploaded for Admin review.";

            return RedirectToAction(nameof(TechnicianProfile));
        }

        // Opens a work photo only for the technician, an Admin or a customer who has sent him a request.
        [HttpGet]
        public async Task<IActionResult> Photo(int id)
        {
            var photo = await _profileService.GetPortfolioPhotoAsync(id);
            if (photo == null)
                return NotFound();

            // Resource-based authorization (PortfolioViewerHandler).
            if (!(await _authorizationService.AuthorizeAsync(User, photo, AuthPolicies.PortfolioViewer)).Succeeded)
                return Forbid();

            // Older rows kept "/uploads/portfolio/name"; only the file name is used.
            var path = Path.Combine(PortfolioFolder(), Path.GetFileName(photo.FilePath));
            if (!System.IO.File.Exists(path))
                return NotFound();

            if (!new FileExtensionContentTypeProvider().TryGetContentType(path, out var contentType))
                contentType = "application/octet-stream";
            return PhysicalFile(path, contentType);
        }

        // Opens a document only for the technician who owns it or for an Admin.
        [HttpGet]
        public async Task<IActionResult> Document(int id)
        {
            var document = await _profileService.GetDocumentAsync(id);
            if (document == null)
                return NotFound();

            // Resource-based authorization: the owner or an Admin (DocumentOwnerOrAdminHandler).
            if (!(await _authorizationService.AuthorizeAsync(User, document, AuthPolicies.DocumentOwnerOrAdmin)).Succeeded)
                return Forbid();

            var path = Path.Combine(DocumentsFolder(), Path.GetFileName(document.FilePath));
            if (!System.IO.File.Exists(path))
                return NotFound();

            if (!new FileExtensionContentTypeProvider().TryGetContentType(path, out var contentType))
                contentType = "application/octet-stream";

            return PhysicalFile(path, contentType);
        }

        private string PortfolioFolder() =>
            Path.Combine(_environment.ContentRootPath, "App_Data", "portfolio");

        private string DocumentsFolder() =>
            Path.Combine(_environment.ContentRootPath, "App_Data", "documents");
    }
}
