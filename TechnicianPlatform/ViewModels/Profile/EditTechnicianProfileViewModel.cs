using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Field names follow TechnicianProfile / ProfileEditRequest.
    // Validation rules: Validators/EditTechnicianProfileViewModelValidator.cs (FluentValidation).
    public class EditTechnicianProfileViewModel
    {
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; } = string.Empty;

        [Display(Name = "Service Specialty")]
        public int CategoryId { get; set; }

        [Display(Name = "Work Area")]
        public string WorkArea { get; set; } = string.Empty;

        [Display(Name = "Contact Phone")]
        public string ContactPhone { get; set; } = string.Empty;

        [Display(Name = "Bio")]
        public string? Bio { get; set; }

        [Display(Name = "Latitude")]
        public double? Latitude { get; set; }

        [Display(Name = "Longitude")]
        public double? Longitude { get; set; }

        public bool IsApproved { get; set; }
        public bool HasPendingEditRequest { get; set; }

        public IEnumerable<SelectListItem> AvailableCategories { get; set; } = new List<SelectListItem>();
    }
}
