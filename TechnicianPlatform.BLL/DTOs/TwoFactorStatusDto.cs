namespace TechnicianPlatform.BLL.DTOs
{
    public class TwoFactorStatusDto
    {
        public bool IsEnabled { get; set; }

        // Admins must use two-factor sign-in (team decision); for customers and technicians it is optional.
        public bool IsRequired { get; set; }

        public int RecoveryCodesLeft { get; set; }
    }
}
