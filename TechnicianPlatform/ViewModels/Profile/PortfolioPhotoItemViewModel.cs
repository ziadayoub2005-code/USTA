namespace TechnicianPlatform.ViewModels.Profile
{
    // One work photo on the technician's own profile page. Names follow PortfolioPhoto.
    public class PortfolioPhotoItemViewModel
    {
        public int Id { get; set; }
        public string FilePath { get; set; } = string.Empty;
    }
}
