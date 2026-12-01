namespace TechnicianPlatform.DAL.Enums
{
    // One movement in a user's wallet. Positive amounts are money the platform owes the user,
    // negative amounts are money the user owes the platform.
    public enum WalletEntryType
    {
        CardEarning,     // + technician: card payment of a request, minus the technician commission
        CashCommission,  // - technician: commission on a cash payment
        CashServiceFee,  // - customer: service fee on a cash payment
        TopUp,           // + money added by card (Stripe)
        Withdrawal       // - money sent to the user's Stripe account
    }
}
