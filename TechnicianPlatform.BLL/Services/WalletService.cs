using TechnicianPlatform.BLL.DTOs;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;
using TechnicianPlatform.DAL.Repositories;

namespace TechnicianPlatform.BLL.Services
{
    public class WalletService : IWalletService
    {
        // Stripe refuses a charge below about 50 US cents (about 27 EGP), so the minimum is 50 EGP.
        private const decimal MinTopUp = 50m;
        private const decimal MaxTopUp = 100000m;

        private readonly IWalletRepository _walletRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPaymentGateway _paymentGateway;

        public WalletService(IWalletRepository walletRepository, IUserRepository userRepository, IPaymentGateway paymentGateway)
        {
            _walletRepository = walletRepository;
            _userRepository = userRepository;
            _paymentGateway = paymentGateway;
        }

        public async Task<WalletDto> GetWalletAsync(int userId, int page, int pageSize)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return new WalletDto
            {
                Balance = await _walletRepository.GetBalanceAsync(userId),
                HasPayoutAccount = !string.IsNullOrEmpty(user?.StripeAccountId),
                Entries = PagedResult<WalletEntry>.From(await _walletRepository.GetPageAsync(userId, page, pageSize), pageSize)
            };
        }

        public Task<decimal> GetBalanceAsync(int userId) => _walletRepository.GetBalanceAsync(userId);

        public async Task<ServiceResult<string>> StartTopUpAsync(int userId, decimal amount, string successUrl, string cancelUrl)
        {
            if (amount < MinTopUp || amount > MaxTopUp)
                return ServiceResult<string>.Failure("The amount must be between 50 and 100000 EGP.");

            var url = await _paymentGateway.CreateCheckoutUrlAsync(new CheckoutRequest(
                CheckoutPurpose.TopUp, userId, Math.Round(amount, 2), "Taska wallet top-up", successUrl, cancelUrl));
            return ServiceResult<string>.Success(url);
        }

        public async Task<ServiceResult<string>> StartPayoutSetupAsync(int userId, string refreshUrl, string returnUrl)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ServiceResult<string>.Failure("Account not found.");

            if (string.IsNullOrEmpty(user.StripeAccountId))
            {
                user.StripeAccountId = await _paymentGateway.CreateConnectedAccountAsync(user.Email);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();
            }

            return ServiceResult<string>.Success(await _paymentGateway.CreateOnboardingUrlAsync(user.StripeAccountId, refreshUrl, returnUrl));
        }

        public async Task<ServiceResult> WithdrawAsync(int userId, decimal amount)
        {
            amount = Math.Round(amount, 2);
            if (amount <= 0)
                return ServiceResult.Failure("Enter an amount greater than zero.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return ServiceResult.Failure("Account not found.");
            if (string.IsNullOrEmpty(user.StripeAccountId) || !await _paymentGateway.CanReceivePayoutsAsync(user.StripeAccountId))
                return ServiceResult.Failure("Set up your Stripe account for withdrawals first.");

            if (amount > await _walletRepository.GetBalanceAsync(userId))
                return ServiceResult.Failure("You cannot withdraw more than your balance.");

            var transferId = await _paymentGateway.TransferAsync(user.StripeAccountId, amount, $"withdraw-{userId}-{Guid.NewGuid():N}");

            _walletRepository.Add(new WalletEntry
            {
                UserId = userId,
                Amount = -amount,
                Type = WalletEntryType.Withdrawal,
                StripeReference = transferId,
                CreatedAt = DateTime.UtcNow
            });
            await _walletRepository.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }
}
