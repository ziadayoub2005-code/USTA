using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface ITechnicianStatusService
    {
        Task<TechnicianProfile?> GetStatusByUserIdAsync(int userId);
        Task<ServiceResult> ReApplyAfterRejectionAsync(int userId);
        Task<bool> CanReApplyAsync(int userId);
        Task<int> GetRemainingWaitingDaysAsync(int userId);
    }
}
