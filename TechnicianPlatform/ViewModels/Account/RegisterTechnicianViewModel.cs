using TechnicianPlatform.Validators;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechnicianPlatform.ViewModels.Account
{
    // Field names follow User (FullName, Email, PhoneNumber) and TechnicianProfile (CategoryId, WorkArea, ContactPhone, Bio).
    // Validation rules: Validators/RegisterTechnicianViewModelValidator.cs (FluentValidation).
    public class RegisterTechnicianViewModel
    {
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email Address")]
        [UniqueEmail(ErrorMessage = "Email is already registered.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Account Phone Number")]
        [UniquePhone(ErrorMessage = "Phone number is already registered.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Service Specialty")]
        public int CategoryId { get; set; }

        [Display(Name = "Work Area")]
        public string WorkArea { get; set; } = string.Empty;

        [Display(Name = "Contact Phone")]
        public string ContactPhone { get; set; } = string.Empty;

        [Display(Name = "Bio")]
        public string? Bio { get; set; }

        public IEnumerable<SelectListItem> AvailableCategories { get; set; } = new List<SelectListItem>();
    }
}
