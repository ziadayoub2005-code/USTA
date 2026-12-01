using Stripe;
using Stripe.Checkout;
using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;

namespace TechnicianPlatform.BLL.Services
{
    // Stripe Checkout: the card is typed on Stripe's page, never on ours. A payment or top-up is saved only
    // from the signed "checkout.session.completed" webhook. Withdrawals use Stripe Connect (test mode).
    public class StripePaymentGateway : IPaymentGateway
    {
        private readonly StripeSettings _settings;

        public StripePaymentGateway(StripeSettings settings) => _settings = settings;

        private StripeClient Client => new(_settings.SecretKey);

        public async Task<string> CreateCheckoutUrlAsync(CheckoutRequest request)
        {
            var options = new SessionCreateOptions
            {
                Mode = "payment",
                SuccessUrl = request.SuccessUrl,
                CancelUrl = request.CancelUrl,
                ClientReferenceId = request.ReferenceId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    ["purpose"] = request.Purpose,
                    ["referenceId"] = request.ReferenceId.ToString()
                },
                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = _settings.Currency,
                            UnitAmount = ToMinorUnits(request.Amount), // Stripe takes the smallest unit (piasters).
                            ProductData = new SessionLineItemPriceDataProductDataOptions { Name = request.Name }
                        }
                    }
                }
            };

            var session = await new SessionService(Client).CreateAsync(options);
            return session.Url;
        }

        public CheckoutPaidDto? ReadPaidCheckout(string json, string signature)
        {
            var stripeEvent = EventUtility.ConstructEvent(json, signature, _settings.WebhookSecret, throwOnApiVersionMismatch: false);

            if (stripeEvent.Type != EventTypes.CheckoutSessionCompleted || stripeEvent.Data.Object is not Session session)
                return null;
            if (session.PaymentStatus != "paid")
                return null;
            if (!session.Metadata.TryGetValue("purpose", out var purpose)
                || !session.Metadata.TryGetValue("referenceId", out var id) || !int.TryParse(id, out var referenceId))
                return null;

            return new CheckoutPaidDto(session.Id, purpose, referenceId, (session.AmountTotal ?? 0) / 100m);
        }

        public async Task<string> CreateConnectedAccountAsync(string? email)
        {
            var account = await new Stripe.AccountService(Client).CreateAsync(new AccountCreateOptions
            {
                Type = "express",
                Email = email,
                Capabilities = new AccountCapabilitiesOptions
                {
                    Transfers = new AccountCapabilitiesTransfersOptions { Requested = true }
                }
            });
            return account.Id;
        }

        public async Task<string> CreateOnboardingUrlAsync(string accountId, string refreshUrl, string returnUrl)
        {
            var link = await new AccountLinkService(Client).CreateAsync(new AccountLinkCreateOptions
            {
                Account = accountId,
                RefreshUrl = refreshUrl,
                ReturnUrl = returnUrl,
                Type = "account_onboarding"
            });
            return link.Url;
        }

        public async Task<bool> CanReceivePayoutsAsync(string accountId)
        {
            var account = await new Stripe.AccountService(Client).GetAsync(accountId);
            return account.Capabilities?.Transfers == "active";
        }

        public async Task<string> TransferAsync(string accountId, decimal amountEgp, string idempotencyKey)
        {
            var amount = Math.Round(amountEgp / _settings.EgpPerPayoutUnit, 2, MidpointRounding.ToZero);
            var transfer = await new TransferService(Client).CreateAsync(new TransferCreateOptions
            {
                Amount = ToMinorUnits(amount),
                Currency = _settings.PayoutCurrency,
                Destination = accountId
            }, new RequestOptions { IdempotencyKey = idempotencyKey });
            return transfer.Id;
        }

        private static long ToMinorUnits(decimal amount) => (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
    }
}
