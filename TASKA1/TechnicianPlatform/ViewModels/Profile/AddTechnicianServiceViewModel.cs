using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Field names follow TechnicianService (Name, Price).
    // Validation rules: Validators/AddTechnicianServiceViewModelValidator.cs (FluentValidation).
    public class AddTechnicianServiceViewModel
    {
        [Display(Name = "Service Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}
