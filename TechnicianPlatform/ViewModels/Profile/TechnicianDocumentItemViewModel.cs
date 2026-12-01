using System;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.Profile
{
    // Names follow TechnicianDocument.
    public class TechnicianDocumentItemViewModel
    {
        public int Id { get; set; }
        public DocumentType DocumentType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
