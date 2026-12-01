using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.Helpers;
using TechnicianPlatform.ViewModels.TwoFactor;

namespace TechnicianPlatform.Controllers
{
    // Two-factor sign-in with an authenticator app (Google Authenticator, Microsoft Authenticator, ...).
    // Required for Admins (AccountGateFilter sends them to Setup), optional for customers and technicians.
    [Authorize]
    public class TwoFactorController : Controller
    {
        private const string Issuer = "Taska";

        private readonly ITwoFactorService _twoFactorService;
        private readonly IAccountService _accountService;
        private readonly SignInManager<User> _signInManager;

        public TwoFactorController(
            ITwoFactorService twoFactorService,
            IAccountService accountService,
            SignInManager<User> signInManager)
        {
            _twoFactorService = twoFactorService;
            _accountService = accountService;
            _signInManager = signInManager;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var status = await _twoFactorService.GetStatusAsync(GetCurrentUserId());
            return View(new TwoFactorIndexViewModel
            {
                IsEnabled = status.IsEnabled,
                IsRequired = status.IsRequired,
                RecoveryCodesLeft = status.RecoveryCodesLeft
            });
        }

        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            var status = await _twoFactorService.GetStatusAsync(GetCurrentUserId());
            if (status.IsEnabled)
                return RedirectToAction(nameof(Index));

            return View(await BuildSetupModelAsync(new TwoFactorSetupViewModel { IsRequired = status.IsRequired }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(TwoFactorSetupViewModel model)
        {
            if (!ModelState.IsValid)
                return View(await BuildSetupModelAsync(model));

            var result = await _twoFactorService.EnableAsync(GetCurrentUserId(), model.Code);
            if (!result.Succeeded || result.Data == null)
            {
                ModelState.AddModelError(nameof(model.Code), this.Localize(result.ErrorMessage));
                return View(await BuildSetupModelAsync(model));
            }

            await RefreshSignInAsync();

            // Shown once, on the next page only.
            TempData["RecoveryCodes"] = string.Join(" ", result.Data);
            TempData["SuccessMessage"] = "Two-factor authentication is now on.";
            return RedirectToAction(nameof(RecoveryCodes));
        }

        [HttpGet]
        public IActionResult RecoveryCodes()
        {
            if (TempData["RecoveryCodes"] is not string codes)
                return RedirectToAction(nameof(Index));

            return View(codes.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegenerateRecoveryCodes()
        {
            var result = await _twoFactorService.RegenerateRecoveryCodesAsync(GetCurrentUserId());
            if (!result.Succeeded || result.Data == null)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            await RefreshSignInAsync();

            TempData["RecoveryCodes"] = string.Join(" ", result.Data);
            TempData["SuccessMessage"] = "New recovery codes were created. The old ones no longer work.";
            return RedirectToAction(nameof(RecoveryCodes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disable()
        {
            var result = await _twoFactorService.DisableAsync(GetCurrentUserId());
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            await RefreshSignInAsync();
            TempData["SuccessMessage"] = "Two-factor authentication is now off.";
            return RedirectToAction(nameof(Index));
        }

        // Turning 2FA on or off changes the security stamp: refresh the cookie so this browser stays signed in.
        private async Task RefreshSignInAsync()
        {
            var user = await _accountService.GetUserByPrincipalAsync(User);
            if (user != null)
                await _signInManager.RefreshSignInAsync(user);
        }

        private async Task<TwoFactorSetupViewModel> BuildSetupModelAsync(TwoFactorSetupViewModel model)
        {
            var key = await _twoFactorService.GetOrCreateAuthenticatorKeyAsync(GetCurrentUserId());
            // Creating the key changes the security stamp; without this the security stamp check (every minute)
            // would sign the user out while he is still setting up the app.
            await RefreshSignInAsync();

            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;

            model.SharedKey = FormatKey(key);
            // Standard authenticator link (Key Uri Format): the app reads it from the QR code.
            model.AuthenticatorUri = string.Format(
                "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6",
                UrlEncoder.Default.Encode(Issuer),
                UrlEncoder.Default.Encode(email),
                key);

            if (!model.IsRequired)
                model.IsRequired = (await _twoFactorService.GetStatusAsync(GetCurrentUserId())).IsRequired;

            return model;
        }

        // "ABCDEFGHIJKL" -> "abcd efgh ijkl" (easier to type in the app by hand).
        private static string FormatKey(string key)
        {
            var result = new StringBuilder();
            for (var i = 0; i < key.Length; i += 4)
            {
                if (i > 0)
                    result.Append(' ');
                result.Append(key.AsSpan(i, Math.Min(4, key.Length - i)));
            }
            return result.ToString().ToLowerInvariant();
        }
    }
}
