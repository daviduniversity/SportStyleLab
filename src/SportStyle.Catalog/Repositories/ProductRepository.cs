using SportStyle.Catalog.Data;
using SportStyle.Catalog.DTOs;
using SportStyle.Catalog.Models;

namespace SportStyle.Catalog.Repositories
{
    // Демонстрація складного LINQ запиту
    public class ProductRepository : GenericRepository<Product>
    {
        public ProductRepository(CatalogDbContext context) : base(context) { }

        public IEnumerable<ProductDto> GetProductsWithBrandsJoined()
        {
            // LINQ Join (альтернатива Include)
            var query = from p in _context.Products
                        join b in _context.Brands on p.BrandId equals b.BrandId
                        select new ProductDto
                        {
                            Name = p.Name,
                            Price = p.Price,
                            BrandName = b.Name // Дані з пов'язаної таблиці
                        };
            return query.ToList();
        }
    }
}