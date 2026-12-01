using TechnicianPlatform.Validators;
using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Account
{
    // Admin self-registration (/Account/RegisterAdmin): same fields as a customer + the admin code.
    // Validation rules: Validators/RegisterAdminViewModelValidator.cs (FluentValidation).
    public class RegisterAdminViewModel
    {
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email Address")]
        [UniqueEmail(ErrorMessage = "Email is already registered.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        [UniquePhone(ErrorMessage = "Phone number is already registered.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Admin Code")]
        public string AdminCode { get; set; } = string.Empty;
    }
}
