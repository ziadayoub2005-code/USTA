namespace TechnicianPlatform.BLL.DTOs
{
    // One technician card in the search results. Names follow TechnicianProfile and ServiceCategory (Name).
    public class TechnicianSearchItemDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int CancellationsCount { get; set; }

        // Computed
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public double? DistanceKm { get; set; }
        public int NoShowCount { get; set; }
        public bool IsWorkingNow { get; set; }
        public bool IsBusy { get; set; }

        // Can receive a request right now (inside working hours and not at a job).
        public bool IsAvailableNow => IsWorkingNow && !IsBusy;
    }
}
