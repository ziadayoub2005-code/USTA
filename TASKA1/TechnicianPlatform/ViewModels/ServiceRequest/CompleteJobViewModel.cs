using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // Field names follow ServiceRequest (Id, Description, FinalPrice) and User (FullName).
    // Validation rules: Validators/CompleteJobViewModelValidator.cs (FluentValidation).
    public class CompleteJobViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Final Price (EGP)")]
        public decimal FinalPrice { get; set; }
    }
}
