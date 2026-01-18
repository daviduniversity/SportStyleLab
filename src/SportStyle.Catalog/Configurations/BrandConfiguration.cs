using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportStyle.Catalog.Models;

namespace SportStyle.Catalog.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.HasKey(b => b.BrandId);

            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Повертаємо Seeding для брендів, щоб Товару було на що посилатися
            builder.HasData(
                new Brand { BrandId = 1, Name = "Nike", CountryOfOrigin = "USA" },
                new Brand { BrandId = 2, Name = "Adidas", CountryOfOrigin = "Germany" }
            );
        }
    }
}