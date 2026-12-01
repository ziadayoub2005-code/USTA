namespace TechnicianPlatform.BLL.DTOs
{
    // Bound from the "Commission" section (team decision): a 10% commission taken from the technician
    // on every payment (card and cash). The customer pays no fee. It is the platform's revenue.
    public class CommissionSettings
    {
        public decimal TechnicianPercent { get; set; } = 10m;

        // Rounded to the piaster, halves away from zero.
        public decimal TechnicianCommission(decimal amount) =>
            Math.Round(amount * TechnicianPercent / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
