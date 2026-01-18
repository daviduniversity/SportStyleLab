using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportStyle.Catalog.Models;

namespace SportStyle.Catalog.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId);
            
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId);

            // === РОЗШИРЕНИЙ SEEDING ===
            builder.HasData(
                // 1. Nike (Дешевий)
                new Product 
                { 
                    ProductId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"), 
                    Name = "Nike Air T-Shirt", 
                    Description = "Зручна футболка",
                    Price = 500, 
                    BrandId = 1, // Nike
                    StockQuantity = 100 
                },
                // 2. Nike (Дорогий)
                new Product 
                { 
                    ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"), 
                    Name = "Nike Air Max Sneakers", 
                    Description = "Кросівки для бігу",
                    Price = 4500, 
                    BrandId = 1, // Nike
                    StockQuantity = 20 
                },
                // 3. Adidas (Середній)
                new Product 
                { 
                    ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"), 
                    Name = "Adidas Running Shorts", 
                    Description = "Шорти для тренувань",
                    Price = 1200, 
                    BrandId = 2, // Adidas
                    StockQuantity = 50 
                },
                // 4. Adidas (Дешевий)
                new Product 
                { 
                    ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"), 
                    Name = "Adidas Cap", 
                    Description = "Кепка літня",
                    Price = 600, 
                    BrandId = 2, // Adidas
                    StockQuantity = 30 
                },
                // 5. Nike (Дуже дорогий)
                new Product 
                { 
                    ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), 
                    Name = "Nike Pro Tech Fleece", 
                    Description = "Теплий костюм",
                    Price = 6000, 
                    BrandId = 1, // Nike
                    StockQuantity = 10 
                }
            );
        }
    }
}