using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IAccountService
    {
        Task<ServiceResult<User>> RegisterCustomerAsync(string fullName, string email, string phoneNumber, string password);
        Task<ServiceResult<User>> RegisterTechnicianAsync(string fullName, string email, string phoneNumber, string password, int categoryId, string workArea, string contactPhone, string? bio);
        Task<ServiceResult<User>> FindUserForLoginAsync(string emailOrPhone);
        Task<ServiceResult<User>> RegisterAdminAsync(string fullName, string email, string phoneNumber, string password, string adminCode);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserByPrincipalAsync(ClaimsPrincipal principal);
        Task<bool> IsEmailInUseAsync(string email);
        Task<bool> IsPhoneInUseAsync(string phoneNumber);

        // Password reset
        Task<User?> FindByEmailAsync(string email);
        Task<string> GeneratePasswordResetTokenAsync(User user);
        Task<ServiceResult> ResetPasswordAsync(string email, string token, string newPassword);

        // Account deletion (team decision: closed, not erased; an Admin restores it when the owner asks)
        Task<bool> CheckPasswordAsync(User user, string password);
        Task<ServiceResult> DeleteAccountAsync(int userId, string? password);
        Task<ServiceResult> RequestRestoreAsync(int userId);

        // Google login
        Task<User?> FindByExternalLoginAsync(string loginProvider, string providerKey);
        Task<ServiceResult<User>> LinkExternalLoginAsync(string email, UserLoginInfo login);
        Task<ServiceResult<User>> RegisterExternalCustomerAsync(string fullName, string email, string phoneNumber, UserLoginInfo login);
    }
}
