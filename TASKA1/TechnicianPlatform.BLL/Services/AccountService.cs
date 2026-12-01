using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    // Passwords, roles, email confirmation and reset tokens go through Identity (UserManager);
    // other reads go through the repositories.
    // Team decision: no email confirmation; every account (and every Google account) is confirmed when it is created.
    public class AccountService : IAccountService
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly ITechnicianProfileRepository _technicianRepository;
        private readonly IServiceCategoryRepository _categoryRepository;
        private readonly AdminRegistrationSettings _adminSettings;
        private readonly IServiceRequestRepository _requestRepository;
        private readonly INotificationService _notificationService;

        public AccountService(
            UserManager<User> userManager,
            IUserRepository userRepository,
            ITechnicianProfileRepository technicianRepository,
            IServiceCategoryRepository categoryRepository,
            AdminRegistrationSettings adminSettings,
            IServiceRequestRepository requestRepository,
            INotificationService notificationService)
        {
            _userManager = userManager;
            _userRepository = userRepository;
            _technicianRepository = technicianRepository;
            _categoryRepository = categoryRepository;
            _adminSettings = adminSettings;
            _requestRepository = requestRepository;
            _notificationService = notificationService;
        }

        public async Task<ServiceResult<User>> RegisterCustomerAsync(string fullName, string email, string phoneNumber, string password)
        {
            if (await IsEmailInUseAsync(email))
                return ServiceResult<User>.Failure("Email is already registered.");

            if (await IsPhoneInUseAsync(phoneNumber))
                return ServiceResult<User>.Failure("Phone number is already registered.");

            var user = new User
            {
                FullName = fullName,
                UserName = email,
                Email = email,
                PhoneNumber = phoneNumber,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return ServiceResult<User>.Failure(errors);
            }

            await _userManager.AddToRoleAsync(user, UserRole.Customer.ToString());
            return ServiceResult<User>.Success(user);
        }

        public async Task<ServiceResult<User>> RegisterTechnicianAsync(string fullName, string email, string phoneNumber, string password, int categoryId, string workArea, string contactPhone, string? bio)
        {
            if (await IsEmailInUseAsync(email))
                return ServiceResult<User>.Failure("Email is already registered.");

            if (await IsPhoneInUseAsync(phoneNumber))
                return ServiceResult<User>.Failure("Phone number is already registered.");

            if (!await _categoryRepository.IsActiveAsync(categoryId))
                return ServiceResult<User>.Failure("Selected service specialty is invalid or inactive.");

            var user = new User
            {
                FullName = fullName,
                UserName = email,
                Email = email,
                PhoneNumber = phoneNumber,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return ServiceResult<User>.Failure(errors);
            }

            await _userManager.AddToRoleAsync(user, UserRole.Technician.ToString());

            var technicianProfile = new TechnicianProfile
            {
                UserId = user.Id,
                CategoryId = categoryId,
                DisplayName = fullName,
                WorkArea = workArea,
                ContactPhone = contactPhone,
                Bio = bio,
                ApprovalStatus = ApprovalStatus.Pending,
                CancellationsCount = 0,
                CreatedAt = DateTime.UtcNow
            };

            _technicianRepository.Add(technicianProfile);
            await _technicianRepository.SaveChangesAsync();

            return ServiceResult<User>.Success(user);
        }

        // Finds the account for the login form (email or phone). The password, the lockout (5 failed tries -> 15 minutes)
        // and the two-factor step are then checked by SignInManager.PasswordSignInAsync in the controller.
        public async Task<ServiceResult<User>> FindUserForLoginAsync(string emailOrPhone)
        {
            var user = emailOrPhone.Contains('@')
                ? await _userManager.FindByEmailAsync(emailOrPhone)
                : await _userRepository.GetByPhoneAsync(emailOrPhone);

            if (user == null)
                return ServiceResult<User>.Failure("Invalid login credentials.");

            if (!user.IsActive)
                return ServiceResult<User>.Failure("Your account has been deactivated.");

            return ServiceResult<User>.Success(user);
        }

        // Admin self-registration (team decision): allowed only with the admin code from appsettings.json.
        public async Task<ServiceResult<User>> RegisterAdminAsync(string fullName, string email, string phoneNumber, string password, string adminCode)
        {
            if (string.IsNullOrWhiteSpace(_adminSettings.Code) || adminCode?.Trim() != _adminSettings.Code)
                return ServiceResult<User>.Failure("Invalid admin code.");

            if (await IsEmailInUseAsync(email))
                return ServiceResult<User>.Failure("Email is already registered.");

            if (await IsPhoneInUseAsync(phoneNumber))
                return ServiceResult<User>.Failure("Phone number is already registered.");

            var admin = new User
            {
                FullName = fullName,
                UserName = email,
                Email = email,
                PhoneNumber = phoneNumber,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _userManager.CreateAsync(admin, password);
            if (!created.Succeeded)
                return ServiceResult<User>.Failure(string.Join(", ", created.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(admin, UserRole.Admin.ToString());
            return ServiceResult<User>.Success(admin);
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetWithTechnicianProfileAsync(userId);
        }

        public async Task<User?> GetUserByPrincipalAsync(ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        public async Task<bool> IsEmailInUseAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }

        public async Task<bool> IsPhoneInUseAsync(string phoneNumber)
        {
            return await _userRepository.PhoneExistsAsync(phoneNumber);
        }

        #region Password reset (link sent by email)
        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<string> GeneratePasswordResetTokenAsync(User user)
        {
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<ServiceResult> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return ServiceResult.Failure("The link is invalid or has expired.");

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
            {
                // An invalid token is reported as an expired link; other errors are the password rules.
                if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
                    return ServiceResult.Failure("The link is invalid or has expired.");
                return ServiceResult.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            // Whoever opened the link from the user's email owns the account: the reset also ends a lockout,
            // and opening the link proves the email address, so it is confirmed too.
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
            }

            return ServiceResult.Success();
        }
        #endregion

        #region Account deletion and restore
        public async Task<bool> CheckPasswordAsync(User user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        // Team decision: the account is closed (IsDeleted) but every piece of data stays: name, email, phone, requests,
        // ratings and payments, so money can still be sent to him and a restored account keeps its rating.
        public async Task<ServiceResult> DeleteAccountAsync(int userId, string? password)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || user.IsDeleted)
                return ServiceResult.Failure("User not found.");

            // Accounts with a password confirm with it (a Google-only account has none).
            if (await _userManager.HasPasswordAsync(user) &&
                (string.IsNullOrEmpty(password) || !await _userManager.CheckPasswordAsync(user, password)))
                return ServiceResult.Failure("The password is not correct.");

            if (await _requestRepository.HasOpenRequestsForUserAsync(userId))
                return ServiceResult.Failure("You cannot delete your account while you have an open request.");

            if (await _userManager.IsInRoleAsync(user, UserRole.Admin.ToString()) &&
                await _userRepository.CountActiveInRoleAsync(UserRole.Admin.ToString()) <= 1)
                return ServiceResult.Failure("The last Admin account cannot be deleted.");

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.RestoreRequestedAt = null;
            await _userManager.UpdateAsync(user);
            // Signs the account out everywhere (the cookie is checked every minute).
            await _userManager.UpdateSecurityStampAsync(user);
            return ServiceResult.Success();
        }

        // The owner of a deleted account asks to get it back; the Admins are told and one of them accepts.
        public async Task<ServiceResult> RequestRestoreAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null || !user.IsDeleted)
                return ServiceResult.Failure("User not found.");

            if (user.RestoreRequestedAt != null)
                return ServiceResult.Success();

            user.RestoreRequestedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            await _notificationService.NotifyAdminsAsync("A user asked to restore a deleted account.", null, true, "/admin/restorerequests");
            return ServiceResult.Success();
        }
        #endregion

        #region Google login
        public async Task<User?> FindByExternalLoginAsync(string loginProvider, string providerKey)
        {
            return await _userManager.FindByLoginAsync(loginProvider, providerKey);
        }

        // An existing account with the same email gets the Google login added (Google has verified the email).
        public async Task<ServiceResult<User>> LinkExternalLoginAsync(string email, UserLoginInfo login)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return ServiceResult<User>.Failure("Invalid login credentials.");

            if (!user.IsActive)
                return ServiceResult<User>.Failure("Your account has been deactivated.");

            var added = await _userManager.AddLoginAsync(user, login);
            if (!added.Succeeded)
                return ServiceResult<User>.Failure(string.Join(", ", added.Errors.Select(e => e.Description)));

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
            }

            return ServiceResult<User>.Success(user);
        }

        // First Google sign-in with a new email (team decision): a Customer account, email already confirmed,
        // no password. The phone number is asked on the "complete your account" page.
        public async Task<ServiceResult<User>> RegisterExternalCustomerAsync(string fullName, string email, string phoneNumber, UserLoginInfo login)
        {
            if (await IsEmailInUseAsync(email))
                return ServiceResult<User>.Failure("Email is already registered.");

            if (await IsPhoneInUseAsync(phoneNumber))
                return ServiceResult<User>.Failure("Phone number is already registered.");

            var user = new User
            {
                FullName = fullName,
                UserName = email,
                Email = email,
                PhoneNumber = phoneNumber,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return ServiceResult<User>.Failure(string.Join(", ", createResult.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, UserRole.Customer.ToString());
            await _userManager.AddLoginAsync(user, login);
            return ServiceResult<User>.Success(user);
        }
        #endregion
    }
}
