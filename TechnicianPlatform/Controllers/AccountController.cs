using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.Helpers;
using TechnicianPlatform.ViewModels.Account;

namespace TechnicianPlatform.Controllers
{
    public class AccountController : Controller
    {
        private const string GoogleProvider = "Google";

        // A deleted account proved its owner (password or Google): its id travels in TempData to the restore page.
        private const string RestoreUserKey = "RestoreUserId";

        #region Session: limits on sending emails (same Session technique as the course demo)
        // Password reset email: 5 per hour.
        private const string ResetHourKey = "Email.Reset.Hour";
        private const string ResetCountKey = "Email.Reset.Count";

        // Returns false when the limit is reached; otherwise counts this send.
        private bool TryCountEmail(string hourKey, string countKey, int maxPerHour, string? lastKey = null, int minSecondsBetween = 0)
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (lastKey != null)
            {
                var last = HttpContext.Session.GetString(lastKey);
                if (long.TryParse(last, out var lastSent) && now - lastSent < minSecondsBetween)
                    return false;
            }

            // A one-hour window that starts with the first send.
            var hourStart = long.TryParse(HttpContext.Session.GetString(hourKey), out var start) ? start : 0;
            var count = HttpContext.Session.GetInt32(countKey) ?? 0;
            if (now - hourStart >= 3600)
            {
                hourStart = now;
                count = 0;
            }
            if (count >= maxPerHour)
                return false;

            HttpContext.Session.SetString(hourKey, hourStart.ToString());
            HttpContext.Session.SetInt32(countKey, count + 1);
            if (lastKey != null)
                HttpContext.Session.SetString(lastKey, now.ToString());
            return true;
        }
        #endregion

        private readonly IAccountService _accountService;
        private readonly SignInManager<User> _signInManager;
        private readonly IProfileService _profileService;
        private readonly IEmailService _emailService;

        public AccountController(
            IAccountService accountService,
            SignInManager<User> signInManager,
            IProfileService profileService,
            IEmailService emailService,
            IMemoryCache cache)
        {
            _cache = cache;
            _accountService = accountService;
            _signInManager = signInManager;
            _profileService = profileService;
            _emailService = emailService;
        }

        private readonly IMemoryCache _cache;

        // The Session limit can be skipped by clearing cookies, so the same limit is also kept per IP address
        // (in memory, one-hour window from the first try).
        private bool TryCountForIp(string action, int maxPerHour)
        {
            var key = $"limit:{action}:{HttpContext.Connection.RemoteIpAddress}";
            var count = _cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return new int[1];
            })!;
            lock (count)
            {
                if (count[0] >= maxPerHour)
                    return false;
                count[0]++;
                return true;
            }
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Each role has its own home: Home/Index sends Admin, Technician and Customer to the right page.
            return RedirectToAction("Index", "Home");
        }

        #region Login (password, then the two-factor code when it is on)
        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return await LoginView(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return await LoginView(model);

            var found = await _accountService.FindUserForLoginAsync(model.EmailOrPhone);
            if (!found.Succeeded || found.Data == null)
            {
                ModelState.AddModelError(string.Empty, this.Localize(found.ErrorMessage ?? "Invalid login credentials."));
                return await LoginView(model);
            }

            // Deleted account (team decision): with the right password the owner may ask to restore it.
            if (found.Data.IsDeleted)
            {
                if (!await _accountService.CheckPasswordAsync(found.Data, model.Password))
                {
                    ModelState.AddModelError(string.Empty, this.Localize("Invalid login credentials."));
                    return await LoginView(model);
                }

                TempData[RestoreUserKey] = found.Data.Id;
                return RedirectToAction(nameof(RestoreAccount));
            }

            // Checks the password, counts failed tries (5 -> locked for 15 minutes, NFR-04) and, when two-factor
            // sign-in is on, stops before signing in and asks for the code (unless this device is remembered).
            var result = await _signInManager.PasswordSignInAsync(found.Data, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToLocal(model.ReturnUrl);

            if (result.RequiresTwoFactor)
                return RedirectToAction(nameof(LoginWith2fa), new { returnUrl = model.ReturnUrl, rememberMe = model.RememberMe });

            ModelState.AddModelError(string.Empty, this.Localize(result.IsLockedOut
                ? "Account is temporarily locked. Try again later."
                : "Invalid login credentials."));
            return await LoginView(model);
        }

        // The Google button is shown only when Authentication:Google:ClientId and ClientSecret are set.
        private async Task<IActionResult> LoginView(LoginViewModel model)
        {
            var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
            model.ShowGoogleLogin = schemes.Any(s => s.Name == GoogleProvider);
            return View(nameof(Login), model);
        }

        [HttpGet]
        public async Task<IActionResult> LoginWith2fa(bool rememberMe, string? returnUrl = null)
        {
            // Only after the password (or Google) step: Identity keeps the user in a short-lived two-factor cookie.
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
                return RedirectToAction(nameof(Login));

            return View(new LoginWith2faViewModel { RememberMe = rememberMe, ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWith2fa(LoginWith2faViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
                return RedirectToAction(nameof(Login));

            var code = model.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            // RememberMachine keeps a cookie on this device for 30 days, so the code is not asked again here.
            // A wrong code counts as a failed try (same lockout as the password).
            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(code, model.RememberMe, model.RememberMachine);

            if (result.Succeeded)
                return RedirectToLocal(model.ReturnUrl);

            ModelState.AddModelError(string.Empty, this.Localize(result.IsLockedOut
                ? "Account is temporarily locked. Try again later."
                : "The verification code is invalid."));
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> LoginWithRecoveryCode(string? returnUrl = null)
        {
            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
                return RedirectToAction(nameof(Login));

            return View(new LoginWithRecoveryCodeViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _signInManager.GetTwoFactorAuthenticationUserAsync() == null)
                return RedirectToAction(nameof(Login));

            // Each recovery code works once.
            var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(model.RecoveryCode.Replace(" ", string.Empty));

            if (result.Succeeded)
                return RedirectToLocal(model.ReturnUrl);

            ModelState.AddModelError(string.Empty, this.Localize(result.IsLockedOut
                ? "Account is temporarily locked. Try again later."
                : "The recovery code is invalid."));
            return View(model);
        }
        #endregion

        #region Registration (signed in straight away; the email must then be confirmed)
        [HttpGet]
        public IActionResult RegisterCustomer()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new RegisterCustomerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCustomer(RegisterCustomerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.RegisterCustomerAsync(model.FullName, model.Email, model.PhoneNumber, model.Password);
            if (!result.Succeeded || result.Data == null)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Registration failed."));
                return View(model);
            }

            return await SignInNewAccountAsync(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> RegisterTechnician()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            var model = new RegisterTechnicianViewModel { AvailableCategories = await CategoryItemsAsync() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterTechnician(RegisterTechnicianViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableCategories = await CategoryItemsAsync();
                return View(model);
            }

            var result = await _accountService.RegisterTechnicianAsync(
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.Password,
                model.CategoryId,
                model.WorkArea,
                model.ContactPhone,
                model.Bio);

            if (!result.Succeeded || result.Data == null)
            {
                model.AvailableCategories = await CategoryItemsAsync();
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Registration failed."));
                return View(model);
            }

            // His profile stays Pending until an Admin approves it (BR-03).
            return await SignInNewAccountAsync(result.Data);
        }

        private async Task<IEnumerable<SelectListItem>> CategoryItemsAsync()
        {
            var categories = await _profileService.GetActiveCategoriesAsync();
            return categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = this.Localize(c.Name) });
        }

        // Admin self-registration: reachable only by its direct link and needs the admin code.
        [HttpGet]
        public IActionResult RegisterAdmin()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new RegisterAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterAdmin(RegisterAdminViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.RegisterAdminAsync(model.FullName, model.Email, model.PhoneNumber, model.Password, model.AdminCode);
            if (!result.Succeeded || result.Data == null)
            {
                if (result.ErrorMessage == "Invalid admin code.")
                    ModelState.AddModelError(nameof(model.AdminCode), this.Localize(result.ErrorMessage));
                else
                    ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Registration failed."));
                return View(model);
            }

            // Then: confirm the email, then set up two-factor sign-in (required for Admins), then the dashboard.
            return await SignInNewAccountAsync(result.Data);
        }

        // Like the course demo: the new account is signed in right away (SignInAsync).
        // Team decision: no email confirmation; the account can be used as soon as it is created.
        // (An Admin is then sent to set up two-factor sign-in by AccountGateFilter.)
        private async Task<IActionResult> SignInNewAccountAsync(User user)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["SuccessMessage"] = "Account created successfully.";
            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Forgot / reset password (link sent by email)
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!TryCountEmail(ResetHourKey, ResetCountKey, 5) || !TryCountForIp("forgot-password", 5))
            {
                TempData["ErrorMessage"] = "Too many attempts. Please wait a little and try again.";
                return RedirectToAction(nameof(ForgotPassword));
            }

            var user = await _accountService.FindByEmailAsync(model.Email.Trim());
            if (user != null && user.IsActive && !user.IsDeleted)
            {
                var token = await _accountService.GeneratePasswordResetTokenAsync(user);
                var link = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, code = EncodeToken(token) }, Request.Scheme)!;

                var body = EmailBody(
                    this.Localize("We received a request to reset your Usta password. Click the button below to choose a new one."),
                    this.Localize("Reset Password"),
                    link,
                    this.Localize("If you did not ask for this, you can ignore this email; your password stays the same."));

                if (!await _emailService.SendAsync(user.Email!, this.Localize("Reset your Usta password"), body))
                {
                    TempData["ErrorMessage"] = "We could not send the email. Please try again later.";
                    return RedirectToAction(nameof(ForgotPassword));
                }
            }

            // The same message whether the email exists or not, so the page does not reveal who has an account.
            TempData["SuccessMessage"] = "If an account exists for this email, we sent a password reset link to it.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        [HttpGet]
        public IActionResult ResetPassword(string? email, string? code)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code))
            {
                TempData["ErrorMessage"] = "The link is invalid or has expired.";
                return RedirectToAction(nameof(ForgotPassword));
            }

            return View(new ResetPasswordViewModel { Email = email, Token = code });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var token = DecodeToken(model.Token);
            var result = token == null
                ? null
                : await _accountService.ResetPasswordAsync(model.Email, token, model.Password);

            if (result?.Succeeded != true)
            {
                var message = result?.ErrorMessage ?? "The link is invalid or has expired.";
                if (message == "The link is invalid or has expired.")
                {
                    TempData["ErrorMessage"] = message;
                    return RedirectToAction(nameof(ForgotPassword));
                }

                ModelState.AddModelError(string.Empty, this.Localize(message));
                return View(model);
            }

            TempData["SuccessMessage"] = "Your password has been reset. You can now sign in.";
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Google login
        // The Google button posts here; Google shows its own sign-in page and comes back to ExternalLoginCallback.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLogin(string? returnUrl = null)
        {
            // Google is not configured (no Client ID / Secret in User Secrets): nothing to challenge.
            var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
            if (!schemes.Any(s => s.Name == GoogleProvider))
                return RedirectToAction(nameof(Login));

            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(GoogleProvider, redirectUrl);
            return Challenge(properties, GoogleProvider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                TempData["ErrorMessage"] = "Google sign-in was cancelled or failed.";
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Google sign-in was cancelled or failed.";
                return RedirectToAction(nameof(Login));
            }

            var linkedUser = await _accountService.FindByExternalLoginAsync(info.LoginProvider, info.ProviderKey);

            // A deleted account: Google proved its owner, who may ask to restore it.
            if (linkedUser != null && linkedUser.IsDeleted)
            {
                TempData[RestoreUserKey] = linkedUser.Id;
                return RedirectToAction(nameof(RestoreAccount));
            }

            // A deactivated account stays out, even through Google.
            if (linkedUser != null && !linkedUser.IsActive)
            {
                TempData["ErrorMessage"] = "Your account has been deactivated.";
                return RedirectToAction(nameof(Login));
            }

            // Already linked: sign in (asks for the two-factor code when it is on).
            if (linkedUser != null)
                return await ExternalSignInAsync(info, returnUrl);

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Google did not share your email address.";
                return RedirectToAction(nameof(Login));
            }

            // An account with this email already exists: link Google to it.
            if (await _accountService.IsEmailInUseAsync(email))
            {
                var linked = await _accountService.LinkExternalLoginAsync(email, info);
                if (!linked.Succeeded)
                {
                    TempData["ErrorMessage"] = linked.ErrorMessage ?? "Google sign-in was cancelled or failed.";
                    return RedirectToAction(nameof(Login));
                }

                return await ExternalSignInAsync(info, returnUrl);
            }

            // First time: ask for the phone number, then create a Customer account (team decision).
            return View("ExternalLogin", new ExternalLoginViewModel
            {
                FullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
                Email = email,
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginViewModel model)
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Google sign-in was cancelled or failed.";
                return RedirectToAction(nameof(Login));
            }

            // The email always comes from Google, never from the form.
            var email = info.Principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            model.Email = email;

            if (!ModelState.IsValid)
                return View("ExternalLogin", model);

            var result = await _accountService.RegisterExternalCustomerAsync(model.FullName, email, model.PhoneNumber, info);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage ?? "Registration failed."));
                return View("ExternalLogin", model);
            }

            return await ExternalSignInAsync(info, model.ReturnUrl);
        }

        private async Task<IActionResult> ExternalSignInAsync(ExternalLoginInfo info, string? returnUrl)
        {
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: false);

            if (result.Succeeded)
                return RedirectToLocal(returnUrl);

            if (result.RequiresTwoFactor)
                return RedirectToAction(nameof(LoginWith2fa), new { returnUrl, rememberMe = false });

            TempData["ErrorMessage"] = result.IsLockedOut
                ? "Account is temporarily locked. Try again later."
                : "Google sign-in was cancelled or failed.";
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Delete the account / ask to restore it (team decision)
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DeleteAccount()
        {
            var user = await _accountService.GetUserByPrincipalAsync(User);
            if (user == null)
                return RedirectToAction(nameof(Login));

            ViewData["HasPassword"] = !string.IsNullOrEmpty(user.PasswordHash);
            return View(new DeleteAccountViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteAccount(DeleteAccountViewModel model)
        {
            var user = await _accountService.GetUserByPrincipalAsync(User);
            if (user == null)
                return RedirectToAction(nameof(Login));

            if (!model.Confirm)
                ModelState.AddModelError(nameof(model.Confirm), this.Localize("Please confirm that you want to delete your account."));

            if (ModelState.IsValid)
            {
                var result = await _accountService.DeleteAccountAsync(user.Id, model.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignOutAsync();
                    TempData["SuccessMessage"] = "Your account was deleted. Your data is kept; sign in again to ask for it back.";
                    return RedirectToAction(nameof(Login));
                }
                ModelState.AddModelError(string.Empty, this.Localize(result.ErrorMessage));
            }

            ViewData["HasPassword"] = !string.IsNullOrEmpty(user.PasswordHash);
            return View(model);
        }

        // Reached only after the owner of a deleted account proved himself (password or Google).
        [HttpGet]
        public async Task<IActionResult> RestoreAccount()
        {
            if (TempData.Peek(RestoreUserKey) is not int userId)
                return RedirectToAction(nameof(Login));

            var user = await _accountService.GetUserByIdAsync(userId);
            if (user == null || !user.IsDeleted)
            {
                TempData.Remove(RestoreUserKey);
                return RedirectToAction(nameof(Login));
            }

            ViewData["Requested"] = user.RestoreRequestedAt != null;
            ViewData["FullName"] = user.FullName;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("RestoreAccount")]
        public async Task<IActionResult> RestoreAccountPost()
        {
            if (TempData[RestoreUserKey] is not int userId)
                return RedirectToAction(nameof(Login));

            var result = await _accountService.RequestRestoreAsync(userId);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
                ? "Your request was sent. An Admin will restore your account; then sign in again."
                : result.ErrorMessage;
            return RedirectToAction(nameof(Login));
        }
        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #region Email helpers
        // Identity tokens contain characters that break in a URL, so they travel Base64Url-encoded.
        private static string EncodeToken(string token) => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        private static string? DecodeToken(string? code)
        {
            if (string.IsNullOrEmpty(code))
                return null;

            try
            {
                return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return null;
            }
        }

        // A short HTML email in the interface language: a sentence, one button, and a note.
        private string EmailBody(string intro, string buttonText, string link, string note)
        {
            var html = HtmlEncoder.Default;
            var dir = System.Globalization.CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr";
            return
                $"<div dir=\"{html.Encode(dir)}\" style=\"font-family:Arial,sans-serif;font-size:15px;color:#1f2937;max-width:520px\">" +
                "<h2 style=\"color:#1D2B44\">Usta · أسطى</h2>" +
                $"<p>{html.Encode(intro)}</p>" +
                $"<p><a href=\"{html.Encode(link)}\" style=\"display:inline-block;background:#FFC400;color:#1D2B44;font-weight:bold;padding:10px 22px;border-radius:8px;text-decoration:none\">{html.Encode(buttonText)}</a></p>" +
                $"<p style=\"color:#6b7280;font-size:13px\">{html.Encode(note)}</p>" +
                "</div>";
        }
        #endregion
    }
}
