using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.TwoFactor
{
    // /two-factor/setup: scan the QR code (or type the key) in the authenticator app, then type the code it shows.
    public class TwoFactorSetupViewModel
    {
        // The secret key, grouped in fours to be easy to type by hand.
        public string SharedKey { get; set; } = string.Empty;

        // otpauth://totp/... link drawn as a QR code in the page.
        public string AuthenticatorUri { get; set; } = string.Empty;

        public bool IsRequired { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^\s*\d{3}\s?\d{3}\s*$", ErrorMessage = "The verification code must be 6 digits.")]
        [Display(Name = "Verification Code")]
        public string Code { get; set; } = string.Empty;
    }
}
