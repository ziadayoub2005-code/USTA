using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TechnicianPlatform.ViewModels.Profile
{
    public class UploadPortfolioPhotoViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Portfolio Photo")]
        public IFormFile File { get; set; } = null!;
    }
}
