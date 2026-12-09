namespace TechnicianPlatform.Authorization
{
    // Names of the resource-based policies (checked with IAuthorizationService.AuthorizeAsync(User, resource, policy)).
    public static class AuthPolicies
    {
        // Only the customer or the technician of a service request (BR-17).
        public const string RequestParty = "RequestParty";

        // A technician document: only its owner or an Admin.
        public const string DocumentOwnerOrAdmin = "DocumentOwnerOrAdmin";
        public const string PortfolioViewer = "PortfolioViewer";
    }
}
