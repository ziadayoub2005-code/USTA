namespace TechnicianPlatform.BLL.DTOs
{
    public class ProfileEditRequestDto
    {
        public int CategoryId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string WorkArea { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
