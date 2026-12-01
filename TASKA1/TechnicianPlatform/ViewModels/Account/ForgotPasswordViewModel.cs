using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    // /forgot-password: a reset link is sent to this email.
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;
    }
}
