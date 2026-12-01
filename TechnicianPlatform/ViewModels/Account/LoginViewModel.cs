using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Email or Phone Number")]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }

        // Shown only when Google sign-in is configured (Authentication:Google in User Secrets). Not posted by the form.
        public bool ShowGoogleLogin { get; set; }
    }
}
