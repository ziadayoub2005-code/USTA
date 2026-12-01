namespace TechnicianPlatform.BLL.DTOs
{
    // Dashboard numbers (OQ-15 still open: only figures the data already supports).
    public class AdminDashboardDto
    {
        public int CustomersCount { get; set; }
        public int TechniciansCount { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ActiveRequests { get; set; }
        public int CompletedRequests { get; set; }
        public decimal TotalRevenue { get; set; }

        // Service fees + technician commissions.
        public decimal PlatformEarnings { get; set; }
    }
}
