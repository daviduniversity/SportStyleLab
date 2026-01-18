namespace SportStyle.Catalog.Models
{
    // Бренд
    public class Brand
    {
        public int BrandId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CountryOfOrigin { get; set; }
        
        // Зв'язок 1:N (Один бренд -> Багато товарів)
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}