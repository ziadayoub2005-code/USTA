namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from "AdminRegistration:Code", kept in User Secrets (locally) or an environment variable (hosted site), never in appsettings.json.
    // An Admin account can be registered only with this code (page /Account/RegisterAdmin).
    public class AdminRegistrationSettings
    {
        public string Code { get; set; } = string.Empty;
    }
}
