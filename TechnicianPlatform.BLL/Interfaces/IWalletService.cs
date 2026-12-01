using TechnicianPlatform.BLL.DTOs;

namespace TechnicianPlatform.BLL.Interfaces
{
    // Every customer and technician has a wallet (team decision). A negative balance is a debt: the customer
    // cannot send requests and the technician cannot receive them until money is added.
    public interface IWalletService
    {
        Task<WalletDto> GetWalletAsync(int userId, int page, int pageSize);
        Task<decimal> GetBalanceAsync(int userId);

        // Add money by card: returns the Stripe checkout page URL. The money is added by the webhook.
        Task<ServiceResult<string>> StartTopUpAsync(int userId, decimal amount, string successUrl, string cancelUrl);

        // Withdrawals go to the user's Stripe Connect account (test mode): returns the Stripe setup page URL.
        Task<ServiceResult<string>> StartPayoutSetupAsync(int userId, string refreshUrl, string returnUrl);
        Task<ServiceResult> WithdrawAsync(int userId, decimal amount);
    }
}
