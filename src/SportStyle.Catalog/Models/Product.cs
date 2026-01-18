using System.ComponentModel.DataAnnotations.Schema;

namespace SportStyle.Catalog.Models
{
    // Товар
    public class Product
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        // Зв'язок 1:N (до Brand)
        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        // Зв'язок 1:1 (до ProductSpecification)
        public ProductSpecification? Specification { get; set; }

        // Зв'язок 1:N (до ProductImage)
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        // Зв'язок M:N (до Category)
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}