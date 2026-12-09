using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITechnicianProfileRepository _technicianRepository;
        private readonly IServiceCategoryRepository _categoryRepository;
        private readonly IProfileEditRequestRepository _editRequestRepository;
        private readonly IGenericRepository<TechnicianService> _serviceRepository;
        private readonly IGenericRepository<WorkingHour> _workingHourRepository;
        private readonly IGenericRepository<PortfolioPhoto> _photoRepository;
        private readonly ITechnicianDocumentRepository _documentRepository;
        private readonly IServiceRequestRepository _requestRepository;

        public ProfileService(
            IUserRepository userRepository,
            ITechnicianProfileRepository technicianRepository,
            IServiceCategoryRepository categoryRepository,
            IProfileEditRequestRepository editRequestRepository,
            IGenericRepository<TechnicianService> serviceRepository,
            IGenericRepository<WorkingHour> workingHourRepository,
            IGenericRepository<PortfolioPhoto> photoRepository,
            ITechnicianDocumentRepository documentRepository,
            IServiceRequestRepository requestRepository)
        {
            _userRepository = userRepository;
            _technicianRepository = technicianRepository;
            _categoryRepository = categoryRepository;
            _editRequestRepository = editRequestRepository;
            _serviceRepository = serviceRepository;
            _workingHourRepository = workingHourRepository;
            _photoRepository = photoRepository;
            _documentRepository = documentRepository;
            _requestRepository = requestRepository;
        }

        public async Task<User?> GetCustomerProfileAsync(int userId)
        {
            return await _userRepository.GetCustomerProfileAsync(userId);
        }

        public async Task<ServiceResult> UpdateCustomerProfileAsync(int userId, string fullName, string phoneNumber)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ServiceResult.Failure("User not found.");

            if (await _userRepository.PhoneExistsAsync(phoneNumber, userId))
                return ServiceResult.Failure("Phone number is already associated with another account.");

            user.FullName = fullName;
            user.PhoneNumber = phoneNumber;

            await _userRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<TechnicianProfile?> GetTechnicianProfileByUserIdAsync(int userId)
        {
            return await _technicianRepository.GetFullByUserIdAsync(userId);
        }

        public async Task<TechnicianProfile?> GetTechnicianProfileByIdAsync(int technicianProfileId)
        {
            return await _technicianRepository.GetWithDetailsAsync(technicianProfileId);
        }

        public async Task<TechnicianProfile?> GetTechnicianPublicProfileAsync(int technicianProfileId)
        {
            return await _technicianRepository.GetApprovedPublicAsync(technicianProfileId);
        }

        public async Task<ServiceResult> RequestBasicDataUpdateAsync(int userId, ProfileEditRequestDto dto)
        {
            var profile = await _technicianRepository.GetByUserIdWithEditRequestsAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            if (!await _categoryRepository.IsActiveAsync(dto.CategoryId))
                return ServiceResult.Failure("Invalid service category.");

            // BR-08: If Approved, basic data edit waits for Admin review in ProfileEditRequest
            if (profile.ApprovalStatus == ApprovalStatus.Approved)
            {
                var existingPendingRequest = profile.EditRequests.FirstOrDefault(r => r.Status == EditRequestStatus.Pending);
                if (existingPendingRequest != null)
                {
                    existingPendingRequest.CategoryId = dto.CategoryId;
                    existingPendingRequest.DisplayName = dto.DisplayName;
                    existingPendingRequest.Bio = dto.Bio;
                    existingPendingRequest.WorkArea = dto.WorkArea;
                    existingPendingRequest.ContactPhone = dto.ContactPhone;
                    existingPendingRequest.Latitude = dto.Latitude;
                    existingPendingRequest.Longitude = dto.Longitude;
                }
                else
                {
                    _editRequestRepository.Add(new ProfileEditRequest
                    {
                        TechnicianProfileId = profile.Id,
                        CategoryId = dto.CategoryId,
                        DisplayName = dto.DisplayName,
                        Bio = dto.Bio,
                        WorkArea = dto.WorkArea,
                        ContactPhone = dto.ContactPhone,
                        Latitude = dto.Latitude,
                        Longitude = dto.Longitude,
                        Status = EditRequestStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else
            {
                // When still Pending review, can update basic fields directly
                profile.CategoryId = dto.CategoryId;
                profile.DisplayName = dto.DisplayName;
                profile.Bio = dto.Bio;
                profile.WorkArea = dto.WorkArea;
                profile.ContactPhone = dto.ContactPhone;
                profile.Latitude = dto.Latitude;
                profile.Longitude = dto.Longitude;
            }

            await _technicianRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> AddTechnicianServiceAsync(int userId, string serviceName, decimal price)
        {
            if (price <= 0)
                return ServiceResult.Failure("Price must be greater than zero.");

            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            _serviceRepository.Add(new TechnicianService
            {
                TechnicianProfileId = profile.Id,
                Name = serviceName,
                Price = price,
                CreatedAt = DateTime.UtcNow
            });
            await _serviceRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RemoveTechnicianServiceAsync(int userId, int serviceId)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            // The service must belong to this technician.
            var service = await _serviceRepository.GetByIdAsync(serviceId);
            if (service == null || service.TechnicianProfileId != profile.Id)
                return ServiceResult.Failure("Service not found or unauthorized.");

            _serviceRepository.Delete(service);
            await _serviceRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> SaveWorkingHoursAsync(int userId, List<WorkingHourDto> hours)
        {
            var profile = await _technicianRepository.GetByUserIdWithWorkingHoursAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            // Validate before deleting anything, so a bad day never wipes the saved schedule.
            foreach (var h in hours.Where(h => !h.IsDayOff))
            {
                if (h.StartTime == null || h.EndTime == null)
                    return ServiceResult.Failure("Each working day needs a start time and an end time.");
                if (h.EndTime <= h.StartTime)
                    return ServiceResult.Failure("End time must be after start time.");
            }

            foreach (var old in profile.WorkingHours.ToList())
                _workingHourRepository.Delete(old);

            foreach (var h in hours)
            {
                _workingHourRepository.Add(new WorkingHour
                {
                    TechnicianProfileId = profile.Id,
                    DayOfWeek = h.DayOfWeek,
                    IsDayOff = h.IsDayOff,
                    StartTime = h.IsDayOff ? null : h.StartTime,
                    EndTime = h.IsDayOff ? null : h.EndTime,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _workingHourRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> AddPortfolioPhotoAsync(int userId, string filePath)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            _photoRepository.Add(new PortfolioPhoto
            {
                TechnicianProfileId = profile.Id,
                FilePath = filePath,
                CreatedAt = DateTime.UtcNow
            });
            await _photoRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        // Returns the photo's path so the controller also deletes the file (work photos are public).
        // Documents have no remove: once uploaded they stay for Admin review (team decision).
        public async Task<ServiceResult<string>> RemovePortfolioPhotoAsync(int userId, int photoId)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult<string>.Failure("Technician profile not found.");

            var photo = await _photoRepository.GetByIdAsync(photoId);
            if (photo == null || photo.TechnicianProfileId != profile.Id)
                return ServiceResult<string>.Failure("Photo not found.");

            _photoRepository.Delete(photo);
            await _photoRepository.SaveChangesAsync();
            return ServiceResult<string>.Success(photo.FilePath);
        }

        public async Task<PortfolioPhoto?> GetPortfolioPhotoAsync(int photoId)
        {
            return await _photoRepository.GetByIdAsync(photoId);
        }

        // Work photos (team decision): only the technician himself, an Admin, or a customer who has sent him
        // a request (any status) sees them.
        public async Task<bool> CanViewPortfolioAsync(int userId, bool isAdmin, int technicianProfileId)
        {
            if (isAdmin)
                return true;

            var profile = await _technicianRepository.GetByIdAsync(technicianProfileId);
            if (profile == null)
                return false;
            if (profile.UserId == userId)
                return true;

            return await _requestRepository.HasAnyRequestAsync(userId, technicianProfileId);
        }

        public async Task<ServiceResult> AddDocumentAsync(int userId, DocumentType documentType, string filePath)
        {
            var profile = await _technicianRepository.GetByUserIdAsync(userId);
            if (profile == null)
                return ServiceResult.Failure("Technician profile not found.");

            _documentRepository.Add(new TechnicianDocument
            {
                TechnicianProfileId = profile.Id,
                DocumentType = documentType,
                FilePath = filePath,
                CreatedAt = DateTime.UtcNow
            });
            await _documentRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }

        // Counted in the database so the technician's requests are not loaded just to count them.
        public async Task<int> GetCompletedJobsCountAsync(int technicianProfileId)
        {
            return await _requestRepository.CountCompletedForTechnicianAsync(technicianProfileId);
        }

        public async Task<TechnicianDocument?> GetDocumentAsync(int documentId)
        {
            return await _documentRepository.GetWithProfileAsync(documentId);
        }

        public async Task<List<ServiceCategory>> GetActiveCategoriesAsync()
        {
            return await _categoryRepository.GetActiveAsync();
        }
    
        // Working hours are required before customers can find or send requests to the technician (team decision).
        public async Task<bool> HasWorkingHoursAsync(int userId)
        {
            var profile = await _technicianRepository.GetByUserIdWithWorkingHoursAsync(userId);
            return profile != null && profile.WorkingHours.Any(w => !w.IsDayOff);
        }
    }
}
