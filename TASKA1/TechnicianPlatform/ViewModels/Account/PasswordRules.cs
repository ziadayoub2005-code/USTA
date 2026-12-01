namespace TechnicianPlatform.ViewModels.Account
{
    // Same rules as Identity's password options in Program.cs: 8+ chars, upper, lower, digit, symbol.
    public static class PasswordRules
    {
        public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$";
        public const string Message = "Password must be at least 8 characters and include uppercase, lowercase, a number and a symbol.";
    }
}
