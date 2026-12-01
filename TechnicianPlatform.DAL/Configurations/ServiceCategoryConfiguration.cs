using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicianPlatform.DAL.Entities;

namespace TechnicianPlatform.DAL.Configurations
{
    public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
    {
        public void Configure(EntityTypeBuilder<ServiceCategory> builder)
        {
            builder.ToTable("ServiceCategories");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Name).IsUnique();

            builder.Property(c => c.Description).HasMaxLength(500);
            builder.Property(c => c.CreatedAt).IsRequired();

            // IsActive: default true comes from the entity initializer.
            // No HasDefaultValue(true) here, otherwise EF would never insert false.

            // Demo categories (fixed CreatedAt so migrations do not change on every build).
            var seedDate = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new ServiceCategory { Id = 1, Name = "Electricity",      IsActive = true, CreatedAt = seedDate },
                new ServiceCategory { Id = 2, Name = "Plumbing",         IsActive = true, CreatedAt = seedDate },
                new ServiceCategory { Id = 3, Name = "Air Conditioning", IsActive = true, CreatedAt = seedDate },
                new ServiceCategory { Id = 4, Name = "Gas",              IsActive = true, CreatedAt = seedDate },
                new ServiceCategory { Id = 5, Name = "Carpentry",        IsActive = true, CreatedAt = seedDate });
        }
    }
}
