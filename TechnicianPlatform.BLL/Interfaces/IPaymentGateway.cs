using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    // Card payments, top-ups and withdrawals through Stripe (test mode). Mocked in the tests.
    public interface IPaymentGateway
    {
        // Creates a hosted checkout page and returns its URL.
        Task<string> CreateCheckoutUrlAsync(CheckoutRequest request);

        // Verifies the webhook signature. Returns the paid checkout, or null when the event is something else.
        // Throws when the signature is not valid.
        CheckoutPaidDto? ReadPaidCheckout(string json, string signature);

        // Stripe Connect: the account a user withdraws to.
        Task<string> CreateConnectedAccountAsync(string? email);
        Task<string> CreateOnboardingUrlAsync(string accountId, string refreshUrl, string returnUrl);
        Task<bool> CanReceivePayoutsAsync(string accountId);

        // Sends EGP amount to the connected account; returns the Stripe transfer id.
        Task<string> TransferAsync(string accountId, decimal amountEgp, string idempotencyKey);
    }
}
