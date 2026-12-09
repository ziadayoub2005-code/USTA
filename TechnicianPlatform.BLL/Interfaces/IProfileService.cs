using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.BLL.Interfaces
{
    public interface IProfileService
    {
        Task<User?> GetCustomerProfileAsync(int userId);
        Task<ServiceResult> UpdateCustomerProfileAsync(int userId, string fullName, string phoneNumber);
        Task<TechnicianProfile?> GetTechnicianProfileByUserIdAsync(int userId);
        Task<TechnicianProfile?> GetTechnicianProfileByIdAsync(int technicianProfileId);
        Task<TechnicianProfile?> GetTechnicianPublicProfileAsync(int technicianProfileId);
        Task<ServiceResult> RequestBasicDataUpdateAsync(int userId, ProfileEditRequestDto dto);
        Task<ServiceResult> AddTechnicianServiceAsync(int userId, string serviceName, decimal price);
        Task<ServiceResult> RemoveTechnicianServiceAsync(int userId, int serviceId);
        Task<ServiceResult> SaveWorkingHoursAsync(int userId, List<WorkingHourDto> hours);
        Task<ServiceResult> AddPortfolioPhotoAsync(int userId, string filePath);
        Task<ServiceResult<string>> RemovePortfolioPhotoAsync(int userId, int photoId);
        Task<PortfolioPhoto?> GetPortfolioPhotoAsync(int photoId);
        Task<bool> CanViewPortfolioAsync(int userId, bool isAdmin, int technicianProfileId);
        Task<ServiceResult> AddDocumentAsync(int userId, DocumentType documentType, string filePath);
        Task<TechnicianDocument?> GetDocumentAsync(int documentId);
        Task<int> GetCompletedJobsCountAsync(int technicianProfileId);
        Task<List<ServiceCategory>> GetActiveCategoriesAsync();
        Task<bool> HasWorkingHoursAsync(int userId);
    }
}
