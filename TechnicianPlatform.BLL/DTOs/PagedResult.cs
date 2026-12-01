using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.DTOs
{
    // One page of results; Page is 1-based and already clamped to the valid range.
    public class PagedResult<T>
    {
        // Wraps one page read by a repository.
        public static PagedResult<T> From(PageData<T> data, int pageSize) =>
            new() { Items = data.Items, TotalCount = data.TotalCount, Page = data.Page, PageSize = pageSize };

        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
