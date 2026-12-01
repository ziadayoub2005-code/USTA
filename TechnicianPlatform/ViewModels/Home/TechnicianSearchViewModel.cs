using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.ViewModels.Home
{
    // One page and one ViewModel for filter + search + sort + paging.
    // Input names: CategoryId, Latitude, Longitude, SearchTerm, AvailableNow, Page.
    public class TechnicianSearchViewModel
    {
        public int? CategoryId { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? SearchTerm { get; set; }
        // Only technicians inside their working hours and not at a job right now.
        public bool AvailableNow { get; set; }
        public int Page { get; set; } = 1;

        // Display
        public string FullName { get; set; } = string.Empty;
        public List<ServiceCategory> Categories { get; set; } = new();
        public PagedResult<TechnicianSearchItemDto> Results { get; set; } = new();

        public bool UsesLocation => Latitude.HasValue && Longitude.HasValue;
    }
}
