using System.ComponentModel.DataAnnotations; // <--- Обов'язково додайте цей using

namespace SportStyle.Catalog.Models
{
    // Зображення (1:N з Product)
    public class ProductImage
    {
        [Key] // <--- Цей атрибут каже EF Core, що це Primary Key
        public long ImageId { get; set; }
        
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsDefault { get; set; }

        // Зв'язок 1:N
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}