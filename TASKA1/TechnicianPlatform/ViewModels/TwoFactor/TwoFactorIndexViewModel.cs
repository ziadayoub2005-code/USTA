namespace TechnicianPlatform.ViewModels.TwoFactor
{
    // /two-factor: the user's two-factor sign-in status.
    public class TwoFactorIndexViewModel
    {
        public bool IsEnabled { get; set; }
        public bool IsRequired { get; set; }
        public int RecoveryCodesLeft { get; set; }
    }
}
