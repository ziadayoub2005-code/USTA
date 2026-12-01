using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    // /login/recovery: one of the 10 recovery codes, when the phone with the authenticator app is not at hand.
    public class LoginWithRecoveryCodeViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Recovery Code")]
        public string RecoveryCode { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
