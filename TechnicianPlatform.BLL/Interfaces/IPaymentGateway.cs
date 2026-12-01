using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    // Card payments through an external gateway (Stripe). Mocked in the tests.
    public interface IPaymentGateway
    {
        // Creates a hosted checkout page for the amount and returns its URL.
        Task<string> CreateCheckoutUrlAsync(int requestId, decimal amount, string successUrl, string cancelUrl);

        // Verifies the webhook signature. Returns the paid checkout, or null when the event is something else.
        // Throws when the signature is not valid.
        CheckoutPaidDto? ReadPaidCheckout(string json, string signature);
    }
}
