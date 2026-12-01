using Stripe;
using Stripe.Checkout;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.BLL.Services
{
    // Stripe Checkout: the card is typed on Stripe's page, never on ours. The payment is saved only
    // from the signed "checkout.session.completed" webhook.
    public class StripePaymentGateway : IPaymentGateway
    {
        private readonly StripeSettings _settings;

        public StripePaymentGateway(StripeSettings settings) => _settings = settings;

        public async Task<string> CreateCheckoutUrlAsync(int requestId, decimal amount, string successUrl, string cancelUrl)
        {
            var options = new SessionCreateOptions
            {
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                ClientReferenceId = requestId.ToString(),
                Metadata = new Dictionary<string, string> { ["requestId"] = requestId.ToString() },
                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = _settings.Currency,
                            UnitAmount = (long)Math.Round(amount * 100m), // Stripe takes the smallest unit (piasters).
                            ProductData = new SessionLineItemPriceDataProductDataOptions { Name = $"Taska request #{requestId}" }
                        }
                    }
                }
            };

            var session = await new SessionService(new StripeClient(_settings.SecretKey)).CreateAsync(options);
            return session.Url;
        }

        public CheckoutPaidDto? ReadPaidCheckout(string json, string signature)
        {
            var stripeEvent = EventUtility.ConstructEvent(json, signature, _settings.WebhookSecret, throwOnApiVersionMismatch: false);

            if (stripeEvent.Type != EventTypes.CheckoutSessionCompleted || stripeEvent.Data.Object is not Session session)
                return null;
            if (session.PaymentStatus != "paid")
                return null;
            if (!session.Metadata.TryGetValue("requestId", out var id) || !int.TryParse(id, out var requestId))
                return null;

            return new CheckoutPaidDto(session.Id, requestId, (session.AmountTotal ?? 0) / 100m);
        }
    }
}
