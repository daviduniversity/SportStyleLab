using System.ComponentModel.DataAnnotations;

namespace SportStyle.Catalog.Models
{
    // Характеристики (1:1 з Product)
    public class ProductSpecification
    {
        [Key] // Вказує, що це Primary Key
        public Guid ProductId { get; set; } // PK є одночасно і FK
        public string? Material { get; set; }
        public int? WeightInGrams { get; set; }
        public string? Color { get; set; }

        // Зв'язок 1:1
        public Product Product { get; set; } = null!;
    }
}