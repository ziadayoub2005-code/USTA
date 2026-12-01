namespace TechnicianPlatform.BLL.DTOs
{
    // What a card payment costs the customer and what the technician keeps.
    public record PaymentQuoteDto(decimal FinalPrice, decimal TechnicianCommission, decimal TechnicianNet);
}
