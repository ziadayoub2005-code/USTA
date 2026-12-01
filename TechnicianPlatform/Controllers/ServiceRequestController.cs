using TechnicianPlatform.Helpers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using TechnicianPlatform.Authorization;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.ViewModels.ServiceRequest;

namespace TechnicianPlatform.Controllers
{
    [Authorize]
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _requestService;
        private readonly IProfileService _profileService;
        private readonly IAuthorizationService _authorizationService;
        private readonly IWebHostEnvironment _environment;

        public ServiceRequestController(
            IServiceRequestService requestService,
            IProfileService profileService,
            IAuthorizationService authorizationService,
            IWebHostEnvironment environment)
        {
            _requestService = requestService;
            _profileService = profileService;
            _authorizationService = authorizationService;
            _environment = environment;
        }

        // Problem photos are stored outside wwwroot, like the technician documents (only the request's parties and Admins open them).
        private string PhotosFolder() => Path.Combine(_environment.ContentRootPath, "App_Data", "request-photos");

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out var id) ? id : 0;
        }

        // ================= CREATE REQUEST (FR-21) =================

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(int technicianId)
        {
            var tech = await _profileService.GetTechnicianPublicProfileAsync(technicianId);
            if (tech == null)
            {
                TempData["ErrorMessage"] = "Selected technician is not available to receive requests.";
                return RedirectToAction("Index", "Home");
            }

            // Inside his working hours and not busy right now (team decisions).
            var canReceive = await _requestService.CanReceiveRequestsAsync(technicianId);
            if (!canReceive.Succeeded)
            {
                TempData["ErrorMessage"] = canReceive.ErrorMessage;
                return RedirectToAction("PublicProfile", "Profile", new { id = technicianId });
            }

            var model = new CreateServiceRequestViewModel
            {
                TechnicianProfileId = tech.Id,
                DisplayName = tech.DisplayName,
                Name = tech.Category?.Name ?? string.Empty,
                WorkArea = tech.WorkArea
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(CreateServiceRequestViewModel model)
        {
            // Optional photos: up to 3, jpg / png / webp, 5 MB each (checked on the server too).
            var photos = (model.Photos ?? new List<IFormFile>()).Where(f => f != null && f.Length > 0).ToList();
            if (photos.Count > 3)
                ModelState.AddModelError(nameof(model.Photos), this.Localize("You can add up to 3 photos."));
            else if (photos.Any(f => !UploadRules.IsValid(f, UploadRules.PhotoTypes)))
                ModelState.AddModelError(nameof(model.Photos), this.Localize("Photos must be JPG, PNG or WEBP, up to 5 MB each."));

            if (!ModelState.IsValid)
                return View(model);

            var savedFiles = new List<string>();
            if (photos.Count > 0)
            {
                Directory.CreateDirectory(PhotosFolder());
                foreach (var photo in photos)
                {
                    var fileName = UploadRules.NewFileName(photo);
                    using (var stream = new FileStream(Path.Combine(PhotosFolder(), fileName), FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }
                    savedFiles.Add(fileName);
                }
            }

            var customerId = GetCurrentUserId();
            var result = await _requestService.CreateRequestAsync(
                customerId,
                model.TechnicianProfileId,
                model.Description,
                model.Latitude!.Value,
                model.Longitude!.Value,
                model.PreferredAt,
                savedFiles);

            if (!result.Succeeded || result.Data == null)
            {
                // The request was not created: its photos are removed again.
                foreach (var file in savedFiles)
                    System.IO.File.Delete(Path.Combine(PhotosFolder(), file));

                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to submit service request."));
                return View(model);
            }

            TempData["SuccessMessage"] = "Service request submitted successfully! The technician has been notified.";
            return RedirectToAction(nameof(Details), new { id = result.Data.Id });
        }

        // ================= LIST REQUESTS (FR-22, FR-26) =================

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CustomerRequests(RequestStatus? status = null, int page = 1)
        {
            await _requestService.ProcessTimeoutsAsync();
            const int pageSize = 10;
            var customerId = GetCurrentUserId();
            var requests = await _requestService.GetCustomerRequestsAsync(customerId, status, page, pageSize);

            var model = new CustomerRequestsListViewModel
            {
                Status = status,
                Page = requests.Page,
                TotalPages = requests.TotalPages,
                TotalCount = requests.TotalCount,
                Requests = requests.Items.Select(r => new ServiceRequestItemViewModel
                {
                    Id = r.Id,
                    Description = r.Description,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    DisplayName = r.TechnicianProfile?.DisplayName ?? string.Empty,
                    Name = r.TechnicianProfile?.Category?.Name ?? string.Empty,
                    FinalPrice = r.FinalPrice,
                    IsPaid = r.Payment != null,
                    IsRated = r.Review != null
                }).ToList()
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> TechnicianJobs(RequestStatus? status = null, int page = 1)
        {
            await _requestService.ProcessTimeoutsAsync();
            const int pageSize = 10;
            var technicianUserId = GetCurrentUserId();
            var jobs = await _requestService.GetTechnicianRequestsAsync(technicianUserId, status, page, pageSize);

            var model = new TechnicianJobsListViewModel
            {
                Status = status,
                Page = jobs.Page,
                TotalPages = jobs.TotalPages,
                TotalCount = jobs.TotalCount,
                Jobs = jobs.Items.Select(r => new ServiceRequestItemViewModel
                {
                    Id = r.Id,
                    Description = r.Description,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    FullName = r.Customer?.FullName ?? string.Empty,
                    FinalPrice = r.FinalPrice,
                    IsPaid = r.Payment != null,
                    IsRated = r.Review != null
                }).ToList()
            };

            return View(model);
        }

        // ================= REQUEST DETAILS (FR-22, FR-26) =================

        [HttpGet]
        public async Task<IActionResult> Details(int id, int? paid)
        {
            await _requestService.ProcessTimeoutsAsync();
            var currentUserId = GetCurrentUserId();
            var req = await _requestService.GetRequestDetailsAsync(id);
            // Resource-based authorization: only the customer or the technician of this request (RequestPartyHandler).
            if (req != null && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();
            if (req == null)
                return NotFound();

            bool isCustomer = req.CustomerId == currentUserId;
            bool isTechnician = req.TechnicianProfile?.UserId == currentUserId;

            // Back from Stripe: the webhook may need a few seconds to save the payment.
            if (paid == 1 && isCustomer)
            {
                if (req.Payment == null)
                    TempData["WarningMessage"] = "Your payment is being confirmed. Refresh the page in a few seconds.";
                else
                    TempData["SuccessMessage"] = "Payment recorded successfully.";
            }

            var model = new ServiceRequestDetailsViewModel
            {
                Id = req.Id,
                Description = req.Description,
                Status = req.Status,
                CreatedAt = req.CreatedAt,
                Latitude = req.Latitude,
                Longitude = req.Longitude,
                FinalPrice = req.FinalPrice,
                PreferredAt = req.PreferredAt,
                ProposedAt = req.ProposedAt,
                EstimatedPrice = req.EstimatedPrice,
                ScheduledAt = req.ScheduledAt,
                PhotoIds = req.Photos.Select(p => p.Id).ToList(),
                IsCurrentUserCustomer = isCustomer,
                IsCurrentUserTechnician = isTechnician,
                CustomerId = req.CustomerId,
                FullName = req.Customer?.FullName ?? string.Empty,
                IsCustomerDeleted = req.Customer?.IsDeleted == true,
                TechnicianProfileId = req.TechnicianProfileId,
                DisplayName = req.TechnicianProfile?.DisplayName ?? string.Empty,
                IsTechnicianDeleted = req.TechnicianProfile?.User?.IsDeleted == true,
                Name = req.TechnicianProfile?.Category?.Name ?? string.Empty,
                CancellationReason = req.CancellationReason,
                CancelledByName = req.CancelledByUser?.FullName,
                HasReview = req.Review != null,
                Stars = req.Review?.Stars,
                Comment = req.Review?.Comment,
                HasPayment = req.Payment != null,
                Method = req.Payment?.Method,
                Amount = req.Payment?.Amount,
                PaidAt = req.Payment?.PaidAt,
                CustomerFee = req.Payment?.CustomerFee,
                TechnicianCommission = req.Payment?.TechnicianCommission,
                TotalPaid = req.Payment?.TotalPaid,
                CashRequested = req.CashRequestedAt != null
            };

            return View(model);
        }

        // ================= LIFECYCLE ACTIONS =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> Propose(ProposeAppointmentViewModel model, [FromRoute] int id)
        {
            if (model.Id != id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter the appointment and the estimated price.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var result = await _requestService.ProposeAppointmentAsync(id, GetCurrentUserId(), model.ScheduledAt!.Value, model.EstimatedPrice!.Value);
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Appointment proposed. Waiting for the customer to confirm.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // Pending -> Scheduled: the customer confirms the technician's appointment and estimated price.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await _requestService.ConfirmAppointmentAsync(id, GetCurrentUserId());
            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Appointment confirmed.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // A problem photo: only the request's customer and technician, or an Admin.
        [HttpGet]
        public async Task<IActionResult> Photo(int id)
        {
            var photo = await _requestService.GetPhotoAsync(id);
            if (photo == null)
                return NotFound();

            var req = await _requestService.GetRequestDetailsAsync(photo.ServiceRequestId);
            if (req == null)
                return NotFound();

            // Resource-based authorization (RequestPartyHandler), Admins too.
            if (!User.IsInRole("Admin") && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();

            var path = Path.Combine(PhotosFolder(), Path.GetFileName(photo.FilePath));
            if (!System.IO.File.Exists(path))
                return NotFound();

            if (!new FileExtensionContentTypeProvider().TryGetContentType(path, out var contentType))
                contentType = "application/octet-stream";

            return PhysicalFile(path, contentType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> Reject(int id)
        {
            var technicianUserId = GetCurrentUserId();
            var result = await _requestService.RejectRequestAsync(id, technicianUserId);

            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Request rejected.";

            return RedirectToAction(nameof(TechnicianJobs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> Start(int id)
        {
            var technicianUserId = GetCurrentUserId();
            var result = await _requestService.StartRequestAsync(id, technicianUserId);

            if (!result.Succeeded)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "You are now at the job. Other customers cannot send you requests until you finish.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> Complete(int id)
        {
            var currentUserId = GetCurrentUserId();
            var req = await _requestService.GetRequestDetailsAsync(id);
            // Resource-based authorization: only the customer or the technician of this request (RequestPartyHandler).
            if (req != null && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();
            if (req == null || req.TechnicianProfile?.UserId != currentUserId || req.Status != RequestStatus.InProgress)
            {
                TempData["ErrorMessage"] = "Request cannot be completed at this stage.";
                return RedirectToAction(nameof(TechnicianJobs));
            }

            var model = new CompleteJobViewModel
            {
                Id = req.Id,
                Description = req.Description,
                FullName = req.Customer?.FullName ?? "Customer",
                FinalPrice = req.FinalPrice ?? 100
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> Complete(CompleteJobViewModel model, [FromRoute] int id)
        {
            // The id in the URL must be the id in the form (a changed hidden field is refused before any query).
            if (model.Id != id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var technicianUserId = GetCurrentUserId();
            var result = await _requestService.CompleteRequestAsync(model.Id, technicianUserId, model.FinalPrice);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to complete job."));
                return View(model);
            }

            TempData["SuccessMessage"] = "Job completed! Final price recorded.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            var currentUserId = GetCurrentUserId();
            var req = await _requestService.GetRequestDetailsAsync(id);
            // Resource-based authorization: only the customer or the technician of this request (RequestPartyHandler).
            if (req != null && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();
            if (req == null)
                return NotFound();

            bool isTechnician = req.TechnicianProfile?.UserId == currentUserId;
            bool willCount = isTechnician && (req.Status == RequestStatus.Scheduled || req.Status == RequestStatus.InProgress);

            var model = new CancelRequestViewModel
            {
                Id = req.Id,
                Description = req.Description,
                IsTechnician = isTechnician,
                WillCountTowardsCancellations = willCount
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(CancelRequestViewModel model, [FromRoute] int id)
        {
            if (model.Id != id)
                return BadRequest();

            var currentUserId = GetCurrentUserId();
            var result = await _requestService.CancelRequestAsync(model.Id, currentUserId, model.CancellationReason);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }

            TempData["SuccessMessage"] = "Request cancelled successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        // ================= RATING (FR-24, BR-14) =================

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Rate(int id)
        {
            var currentUserId = GetCurrentUserId();
            var req = await _requestService.GetRequestDetailsAsync(id);
            // Resource-based authorization: only the customer or the technician of this request (RequestPartyHandler).
            if (req != null && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();
            if (req == null || req.CustomerId != currentUserId || req.Status != RequestStatus.Completed || req.Review != null)
            {
                TempData["ErrorMessage"] = "Rating is not applicable for this request.";
                return RedirectToAction(nameof(CustomerRequests));
            }

            var model = new RateServiceRequestViewModel
            {
                ServiceRequestId = req.Id,
                DisplayName = req.TechnicianProfile?.DisplayName ?? "Technician",
                Name = req.TechnicianProfile?.Category?.Name ?? "Service",
                Stars = 5
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Rate(RateServiceRequestViewModel model, [FromRoute] int id)
        {
            if (model.ServiceRequestId != id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var customerId = GetCurrentUserId();
            var result = await _requestService.RateRequestAsync(model.ServiceRequestId, customerId, model.Stars, model.Comment);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to submit rating."));
                return View(model);
            }

            TempData["SuccessMessage"] = "Thank you for your rating and feedback!";
            return RedirectToAction(nameof(Details), new { id = model.ServiceRequestId });
        }

        // ================= PAYMENT: CASH OR CARD THROUGH STRIPE (FR-43, BR-18) =================

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Payment(int id)
        {
            var currentUserId = GetCurrentUserId();
            var req = await _requestService.GetRequestDetailsAsync(id);
            // Resource-based authorization: only the customer or the technician of this request (RequestPartyHandler).
            if (req != null && !(await _authorizationService.AuthorizeAsync(User, req, AuthPolicies.RequestParty)).Succeeded)
                return Forbid();
            if (req == null || req.CustomerId != currentUserId || req.Status != RequestStatus.Completed || req.Payment != null)
            {
                TempData["ErrorMessage"] = "Payment is not applicable for this request.";
                return RedirectToAction(nameof(CustomerRequests));
            }

            var quote = _requestService.GetPaymentQuote(req.FinalPrice ?? 0);
            var model = new SimulatedPaymentViewModel
            {
                ServiceRequestId = req.Id,
                DisplayName = req.TechnicianProfile?.DisplayName ?? "Technician",
                Amount = quote.FinalPrice,
                CustomerFee = quote.CustomerFee,
                TotalPaid = quote.Total,
                Method = PaymentMethod.Card
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Payment(SimulatedPaymentViewModel model, [FromRoute] int id)
        {
            if (model.ServiceRequestId != id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var customerId = GetCurrentUserId();

            // Card: the customer pays on Stripe's page; the payment is saved by the webhook below.
            if (model.Method == PaymentMethod.Card)
            {
                var successUrl = Url.Action(nameof(Details), "ServiceRequest", new { id, paid = 1 }, Request.Scheme)!;
                var cancelUrl = Url.Action(nameof(Payment), "ServiceRequest", new { id }, Request.Scheme)!;
                ServiceResult<string> start;
                try
                {
                    start = await _requestService.StartCardPaymentAsync(id, customerId, successUrl, cancelUrl);
                }
                catch (Exception)
                {
                    // Stripe unreachable or keys missing: never show Stripe's own error text.
                    start = ServiceResult<string>.Failure("Card payment is not available right now. Try again later or pay cash.");
                }

                if (!start.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, this.Localize(start.ErrorMessage!));
                    return View(model);
                }
                return Redirect(start.Data!);
            }

            // Cash: paid by hand; the technician confirms the amount he received, then the fees are taken.
            var result = await _requestService.ChooseCashAsync(model.ServiceRequestId, customerId);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Failed to record payment."));
                return View(model);
            }

            TempData["SuccessMessage"] = "Pay the technician in cash. He will confirm the amount he received.";
            return RedirectToAction(nameof(Details), new { id = model.ServiceRequestId });
        }

        // The technician confirms the cash he received (team decision). The 1% / 1.5% fees come out of the wallets;
        // an amount below the estimated or final price goes to an Admin review.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> ConfirmCash(int id, decimal amountReceived)
        {
            var result = await _requestService.ConfirmCashReceivedAsync(id, GetCurrentUserId(), amountReceived);
            if (result.Succeeded)
                TempData["SuccessMessage"] = "Cash payment confirmed.";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        // Stripe calls this after a checkout is paid (checkout.session.completed): a request payment or a wallet top-up. No user is signed in:
        // the request is trusted only through the Stripe signature (Stripe:WebhookSecret).
        [HttpPost("/payments/stripe/webhook")]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> StripeWebhook()
        {
            using var reader = new StreamReader(Request.Body);
            var json = await reader.ReadToEndAsync();
            var result = await _requestService.ConfirmStripeCheckoutAsync(json, Request.Headers["Stripe-Signature"].ToString());
            return result.Succeeded ? Ok() : BadRequest();
        }
    }
}
