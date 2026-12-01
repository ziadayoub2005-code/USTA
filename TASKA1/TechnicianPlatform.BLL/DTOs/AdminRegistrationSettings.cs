namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "AdminRegistration" section of appsettings.json.
    // An Admin account can be registered only with this code (page /Account/RegisterAdmin).
    public class AdminRegistrationSettings
    {
        public string Code { get; set; } = string.Empty;
    }
}
