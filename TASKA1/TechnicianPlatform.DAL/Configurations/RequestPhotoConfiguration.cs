using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Configurations
{
    public class RequestPhotoConfiguration : IEntityTypeConfiguration<RequestPhoto>
    {
        public void Configure(EntityTypeBuilder<RequestPhoto> builder)
        {
            builder.ToTable("RequestPhotos");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.FilePath).IsRequired().HasMaxLength(500);
            builder.Property(p => p.CreatedAt).IsRequired();

            builder.HasOne(p => p.ServiceRequest)
                .WithMany(r => r.Photos)
                .HasForeignKey(p => p.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
