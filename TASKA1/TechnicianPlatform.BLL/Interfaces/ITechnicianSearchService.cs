using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface ITechnicianSearchService
    {
        // Empty values mean "condition not applied". Location is used only when both coordinates are given.
        Task<PagedResult<TechnicianSearchItemDto>> SearchAsync(
            string? searchTerm, int? categoryId, double? latitude, double? longitude, bool availableNow, int page, int pageSize);
    }
}
