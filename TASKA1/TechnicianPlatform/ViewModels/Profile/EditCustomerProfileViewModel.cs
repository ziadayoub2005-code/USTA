using System.ComponentModel.DataAnnotations;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Field names follow User (FullName, PhoneNumber, Email).
    public class EditCustomerProfileViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [MaxLength(150, ErrorMessage = "{0} cannot exceed {1} characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "{0} is required.")]
        [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "{0} is not valid.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
