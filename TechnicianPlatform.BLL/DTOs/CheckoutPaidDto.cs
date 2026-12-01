namespace TechnicianPlatform.BLL.DTOs
{
    // A paid Stripe Checkout session read from a verified webhook.
    public record CheckoutPaidDto(string SessionId, int RequestId, decimal Amount);
}
