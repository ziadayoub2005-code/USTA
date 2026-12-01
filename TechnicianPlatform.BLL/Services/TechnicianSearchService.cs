using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Helpers;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    // Nearby search. The query itself (filter -> search -> sort -> paging, all in SQL) is in the repository.
    public class TechnicianSearchService : ITechnicianSearchService
    {
        private readonly ITechnicianProfileRepository _technicianRepository;

        public TechnicianSearchService(ITechnicianProfileRepository technicianRepository)
        {
            _technicianRepository = technicianRepository;
        }

        public async Task<PagedResult<TechnicianSearchItemDto>> SearchAsync(
            string? searchTerm, int? categoryId, double? latitude, double? longitude, bool availableNow, int page, int pageSize)
        {
            // Working hours are in Egypt time.
            var egyptNow = EgyptTime.ToEgypt(DateTime.UtcNow);
            var data = await _technicianRepository.SearchAsync(searchTerm, categoryId, latitude, longitude,
                availableNow, egyptNow.DayOfWeek, TimeOnly.FromDateTime(egyptNow), page, pageSize);

            // Mapping: repository row -> DTO used by the view.
            return new PagedResult<TechnicianSearchItemDto>
            {
                TotalCount = data.TotalCount,
                Page = data.Page,
                PageSize = pageSize,
                Items = data.Items.Select(r => new TechnicianSearchItemDto
                {
                    Id = r.Id,
                    DisplayName = r.DisplayName,
                    Name = r.CategoryName,
                    CancellationsCount = r.CancellationsCount,
                    AverageRating = r.AverageRating,
                    TotalReviews = r.TotalReviews,
                    DistanceKm = r.DistanceKm,
                    NoShowCount = r.NoShowCount,
                    IsWorkingNow = r.IsWorkingNow,
                    IsBusy = r.IsBusy
                }).ToList()
            };
        }
    }
}
