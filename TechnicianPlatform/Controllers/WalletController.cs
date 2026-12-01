using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.Helpers;

namespace TechnicianPlatform.Controllers
{
    // Wallet of a customer or a technician (team decision): balance, history, add money and withdraw through Stripe.
    [Authorize(Roles = "Customer,Technician")]
    public class WalletController : Controller
    {
        private const int PageSize = 10;
        private readonly IWalletService _walletService;

        public WalletController(IWalletService walletService) => _walletService = walletService;

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int? added = null, int? setup = null)
        {
            if (added == 1)
                TempData["WarningMessage"] = "Your money is being added. Refresh the page in a few seconds.";
            if (setup == 1)
                TempData["SuccessMessage"] = "Your Stripe account is set up. You can withdraw when it is active.";
            return View(await _walletService.GetWalletAsync(CurrentUserId, Math.Max(page, 1), PageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TopUp(decimal amount)
        {
            ServiceResult<string> result;
            try
            {
                result = await _walletService.StartTopUpAsync(CurrentUserId, amount,
                    Url.Action(nameof(Index), "Wallet", new { added = 1 }, Request.Scheme)!,
                    Url.Action(nameof(Index), "Wallet", null, Request.Scheme)!);
            }
            catch (Exception)
            {
                result = ServiceResult<string>.Failure("Card payment is not available right now. Try again later or pay cash.");
            }

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }
            return Redirect(result.Data!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetupPayouts()
        {
            ServiceResult<string> result;
            try
            {
                result = await _walletService.StartPayoutSetupAsync(CurrentUserId,
                    Url.Action(nameof(Index), "Wallet", null, Request.Scheme)!,
                    Url.Action(nameof(Index), "Wallet", new { setup = 1 }, Request.Scheme)!);
            }
            catch (Exception)
            {
                result = ServiceResult<string>.Failure("Withdrawals are not available right now. Try again later.");
            }

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }
            return Redirect(result.Data!);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(decimal amount)
        {
            ServiceResult result;
            try
            {
                result = await _walletService.WithdrawAsync(CurrentUserId, amount);
            }
            catch (Exception)
            {
                result = ServiceResult.Failure("Withdrawals are not available right now. Try again later.");
            }

            if (result.Succeeded)
                TempData["SuccessMessage"] = "Your withdrawal was sent to your Stripe account.";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }
    }
}
