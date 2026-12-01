namespace TechnicianPlatform.BLL.DTOs
{
    // What a card payment costs the customer and what the technician keeps.
    public record PaymentQuoteDto(decimal FinalPrice, decimal CustomerFee, decimal Total, decimal TechnicianCommission, decimal TechnicianNet);
}
