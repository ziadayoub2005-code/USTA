using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    // /login/2fa: the 6-digit code from the authenticator app, after the password was accepted.
    public class LoginWith2faViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^\s*\d{3}\s?\d{3}\s*$", ErrorMessage = "The verification code must be 6 digits.")]
        [Display(Name = "Verification Code")]
        public string TwoFactorCode { get; set; } = string.Empty;

        [Display(Name = "Remember this device for 30 days")]
        public bool RememberMachine { get; set; }

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
