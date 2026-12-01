using System;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    // One row in the customer / technician request lists.
    // Names follow ServiceRequest, User (customer: FullName, PhoneNumber),
    // TechnicianProfile (DisplayName, ContactPhone) and ServiceCategory (Name).
    public class ServiceRequestItemViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal? FinalPrice { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        // Computed
        public bool IsPaid { get; set; }
        public bool IsRated { get; set; }
    }
}
