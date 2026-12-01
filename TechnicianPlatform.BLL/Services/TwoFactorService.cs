using Microsoft.AspNetCore.Identity;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.BLL.Services
{
    // All the two-factor work goes through Identity (UserManager): the secret key, the code check and the recovery codes
    // are stored in the Identity tables (AspNetUserTokens, Users.TwoFactorEnabled). No new table.
    public class TwoFactorService : ITwoFactorService
    {
        private const int RecoveryCodesCount = 10;

        private readonly UserManager<User> _userManager;

        public TwoFactorService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<TwoFactorStatusDto> GetStatusAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return new TwoFactorStatusDto();

            return new TwoFactorStatusDto
            {
                IsEnabled = user.TwoFactorEnabled,
                IsRequired = await _userManager.IsInRoleAsync(user, UserRole.Admin.ToString()),
                RecoveryCodesLeft = user.TwoFactorEnabled ? await _userManager.CountRecoveryCodesAsync(user) : 0
            };
        }

        // The secret shared with the authenticator app (shown as a QR code and as a key typed by hand).
        public async Task<string> GetOrCreateAuthenticatorKeyAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new InvalidOperationException("User not found.");

            var key = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(key))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                key = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            return key!;
        }

        // Turned on only after the user proves the app works: he types the code it shows.
        public async Task<ServiceResult<IEnumerable<string>>> EnableAsync(int userId, string code)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return ServiceResult<IEnumerable<string>>.Failure("User not found.");

            var cleanCode = (code ?? string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
            var valid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, cleanCode);
            if (!valid)
                return ServiceResult<IEnumerable<string>>.Failure("The verification code is invalid.");

            await _userManager.SetTwoFactorEnabledAsync(user, true);
            var codes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodesCount);
            return ServiceResult<IEnumerable<string>>.Success(codes ?? Enumerable.Empty<string>());
        }

        public async Task<ServiceResult> DisableAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return ServiceResult.Failure("User not found.");

            // Team decision: two-factor sign-in is required for Admins, so an Admin cannot turn it off.
            if (await _userManager.IsInRoleAsync(user, UserRole.Admin.ToString()))
                return ServiceResult.Failure("Two-factor authentication is required for Admin accounts.");

            await _userManager.SetTwoFactorEnabledAsync(user, false);
            // A new secret: the old one in the app stops working if 2FA is turned on again later.
            await _userManager.ResetAuthenticatorKeyAsync(user);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult<IEnumerable<string>>> RegenerateRecoveryCodesAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || !user.TwoFactorEnabled)
                return ServiceResult<IEnumerable<string>>.Failure("Two-factor authentication is not enabled.");

            var codes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodesCount);
            return ServiceResult<IEnumerable<string>>.Success(codes ?? Enumerable.Empty<string>());
        }
    }
}
