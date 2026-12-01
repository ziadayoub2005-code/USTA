using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    public class TechnicianStatusService : ITechnicianStatusService
    {
        private const int WaitingPeriodDays = 7;
        private readonly ITechnicianProfileRepository _technicianRepository;

        public TechnicianStatusService(ITechnicianProfileRepository technicianRepository)
        {
            _technicianRepository = technicianRepository;
        }

        public async Task<TechnicianProfile?> GetStatusByUserIdAsync(int userId)
        {
            return await _technicianRepository.GetStatusByUserIdAsync(userId);
        }

        public async Task<bool> CanReApplyAsync(int userId)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null || profile.ApprovalStatus != ApprovalStatus.Rejected)
                return false;

            if (profile.ReviewedAt == null)
                return true;

            var daysPassed = (DateTime.UtcNow - profile.ReviewedAt.Value).TotalDays;
            return daysPassed >= WaitingPeriodDays;
        }

        public async Task<int> GetRemainingWaitingDaysAsync(int userId)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null || profile.ApprovalStatus != ApprovalStatus.Rejected || profile.ReviewedAt == null)
                return 0;

            var daysPassed = (DateTime.UtcNow - profile.ReviewedAt.Value).TotalDays;
            var remaining = WaitingPeriodDays - (int)Math.Floor(daysPassed);
            return remaining > 0 ? remaining : 0;
        }

        public async Task<ServiceResult> ReApplyAfterRejectionAsync(int userId)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Profile not found.");

            if (profile.ApprovalStatus != ApprovalStatus.Rejected)
                return ServiceResult.Failure("Only rejected profiles can re-apply.");

            // BR-09: the remaining days are shown on the status page.
            if (!await CanReApplyAsync(userId))
                return ServiceResult.Failure("You can re-apply after the waiting period ends.");

            // ReviewedAt keeps the date of the last Admin decision.
            profile.ApprovalStatus = ApprovalStatus.Pending;

            await _technicianRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }
}
