using System.Collections.Generic;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.ViewModels.ServiceRequest
{
    public class CustomerRequestsListViewModel
    {
        // Filter input "Status": empty = all statuses.
        public RequestStatus? Status { get; set; }

        public int Page { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalCount { get; set; }

        public List<ServiceRequestItemViewModel> Requests { get; set; } = new();
    }
}
