namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "Commission" section (team decision): 1% service fee paid by the customer,
    // 1.5% commission taken from the technician, on every payment (card and cash).
    public class CommissionSettings
    {
        public decimal CustomerPercent { get; set; } = 1.0m;
        public decimal TechnicianPercent { get; set; } = 1.5m;

        public decimal CustomerFee(decimal amount) => Percent(amount, CustomerPercent);
        public decimal TechnicianCommission(decimal amount) => Percent(amount, TechnicianPercent);

        // Rounded to the piaster, halves away from zero.
        private static decimal Percent(decimal amount, decimal percent) =>
            Math.Round(amount * percent / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
