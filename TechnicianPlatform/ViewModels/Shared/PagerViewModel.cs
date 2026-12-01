namespace TechnicianPlatform.ViewModels.Shared
{
    // Data for Views/Shared/_Pager.cshtml. RouteValues keep the current filter/search on every page link.
    public class PagerViewModel
    {
        public string Action { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public Dictionary<string, string> RouteValues { get; set; } = new();
    }
}
