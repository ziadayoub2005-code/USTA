using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Field names follow TechnicianDocument (DocumentType); File is the uploaded file itself.
    public class UploadDocumentViewModel
    {
        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Document Type")]
        public DocumentType DocumentType { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Document File")]
        public IFormFile File { get; set; } = null!;
    }
}
