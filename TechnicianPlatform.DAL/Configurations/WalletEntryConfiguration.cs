using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Configurations
{
    public class WalletEntryConfiguration : IEntityTypeConfiguration<WalletEntry>
    {
        public void Configure(EntityTypeBuilder<WalletEntry> builder)
        {
            builder.ToTable("WalletEntries");
            builder.HasKey(w => w.Id);
            builder.HasIndex(w => w.UserId);

            builder.Property(w => w.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(w => w.Type).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(w => w.CreatedAt).IsRequired();
            builder.Property(w => w.StripeReference).HasMaxLength(255);
            builder.HasIndex(w => w.StripeReference).IsUnique().HasFilter("[StripeReference] IS NOT NULL");

            builder.HasOne(w => w.User).WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(w => w.ServiceRequest).WithMany().HasForeignKey(w => w.ServiceRequestId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
