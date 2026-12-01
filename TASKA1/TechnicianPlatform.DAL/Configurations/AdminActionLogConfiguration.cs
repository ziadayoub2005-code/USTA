using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Configurations
{
    public class AdminActionLogConfiguration : IEntityTypeConfiguration<AdminActionLog>
    {
        public void Configure(EntityTypeBuilder<AdminActionLog> builder)
        {
            builder.ToTable("AdminActionLogs");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.AdminName).IsRequired().HasMaxLength(150);
            builder.Property(a => a.Action)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(40);
            builder.Property(a => a.TargetName).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Note).HasMaxLength(1000);
            builder.Property(a => a.CreatedAt).IsRequired();

            // The log keeps the Admin's name; the link to his account is cleared if the account row is ever removed.
            builder.HasOne(a => a.Admin)
                .WithMany()
                .HasForeignKey(a => a.AdminId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
