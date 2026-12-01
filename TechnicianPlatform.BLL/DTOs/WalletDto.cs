using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.BLL.DTOs
{
    public class WalletDto
    {
        public decimal Balance { get; set; }
        public bool HasPayoutAccount { get; set; }
        public PagedResult<WalletEntry> Entries { get; set; } = new();
    }
}
