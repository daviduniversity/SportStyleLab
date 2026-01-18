using SportStyle.Catalog.Models;

namespace SportStyle.Catalog.Specifications
{
    public class ProductsWithBrandsSpecification : BaseSpecification<Product>
    {
        // Конструктор для отримання СПИСКУ товарів (з фільтрами та пагінацією)
        public ProductsWithBrandsSpecification(ProductSpecParams productParams)
            : base(x =>
                (string.IsNullOrEmpty(productParams.Search) || x.Name.ToLower().Contains(productParams.Search)) &&
                (!productParams.BrandId.HasValue || x.BrandId == productParams.BrandId)
            )
        {
            AddInclude(x => x.Brand); // Eager Loading (Вимога)
            AddOrderBy(x => x.Name);
            ApplyPaging(productParams.PageSize * (productParams.PageIndex - 1), productParams.PageSize);

            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                switch (productParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDescending(p => p.Price);
                        break;
                    default:
                        AddOrderBy(n => n.Name);
                        break;
                }
            }
        }

        // Конструктор для отримання ОДНОГО товару за ID
        public ProductsWithBrandsSpecification(Guid id) : base(x => x.ProductId == id)
        {
            AddInclude(x => x.Brand);
        }
    }
}