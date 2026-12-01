using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    // Two-factor sign-in with an authenticator app (TOTP, 6-digit codes), plus 10 one-time recovery codes.
    public interface ITwoFactorService
    {
        Task<TwoFactorStatusDto> GetStatusAsync(int userId);
        Task<string> GetOrCreateAuthenticatorKeyAsync(int userId);
        Task<ServiceResult<IEnumerable<string>>> EnableAsync(int userId, string code);
        Task<ServiceResult> DisableAsync(int userId);
        Task<ServiceResult<IEnumerable<string>>> RegenerateRecoveryCodesAsync(int userId);
    }
}
