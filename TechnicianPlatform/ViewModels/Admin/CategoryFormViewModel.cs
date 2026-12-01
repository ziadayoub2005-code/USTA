using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Admin
{
    // Create / edit a category. Field names follow ServiceCategory (Id, Name, Description, IsActive).
    public class CategoryFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(100, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
