namespace TechnicianPlatform.BLL.DTOs
{
    // A paid Stripe Checkout session read from a verified webhook.
    // Purpose: "request" (ReferenceId = service request) or "topup" (ReferenceId = user).
    public record CheckoutPaidDto(string SessionId, string Purpose, int ReferenceId, decimal Amount);

    // What a Stripe Checkout page is created for.
    public record CheckoutRequest(string Purpose, int ReferenceId, decimal Amount, string Name, string SuccessUrl, string CancelUrl);

    public static class CheckoutPurpose
    {
        public const string Request = "request";
        public const string TopUp = "topup";
    }
}
