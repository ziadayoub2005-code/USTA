namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "Stripe" section. The keys are only in User Secrets (test mode keys: sk_test_..., whsec_...).
    public class StripeSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public string PublishableKey { get; set; } = string.Empty;
        public string WebhookSecret { get; set; } = string.Empty;
        public string Currency { get; set; } = "egp";

        // Withdrawals: Stripe moves money to connected accounts in the platform's own currency (test account: USD),
        // so the EGP amount is divided by this rate. Test mode only.
        public string PayoutCurrency { get; set; } = "usd";
        public decimal EgpPerPayoutUnit { get; set; } = 50m;
    }
}
