namespace SportStyle.Catalog.Models
{
    // Категорія
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // Зв'язок M:N (до Product)
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}