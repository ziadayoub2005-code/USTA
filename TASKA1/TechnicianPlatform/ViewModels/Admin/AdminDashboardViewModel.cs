using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public AdminDashboardDto Stats { get; set; } = new();
        public List<TechnicianPlatform.DAL.Entities.ServiceRequest> RecentRequests { get; set; } = new();
    }
}
