using System.ComponentModel.DataAnnotations;
using TechnicianPlatform.Validators;

namespace TechnicianPlatform.ViewModels.Account
{
    // /login/external/complete: first Google sign-in. Google gives the name and the email; the phone number is asked here.
    // Field names follow User. Validation rules: Validators/ExternalLoginViewModelValidator.cs.
    public class ExternalLoginViewModel
    {
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        // Shown read-only: it is the email Google has verified (taken again from Google on submit, never from the form).
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        [UniquePhone(ErrorMessage = "Phone number is already registered.")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
