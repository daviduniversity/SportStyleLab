using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SportStyle.Catalog.DTOs;
using SportStyle.Catalog.Models;
using SportStyle.Catalog.Interfaces;
using SportStyle.Catalog.Specifications;

namespace SportStyle.Catalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: api/products?sort=priceAsc&brandId=1&pageIndex=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProducts(
            [FromQuery] ProductSpecParams productParams)
        {
            var spec = new ProductsWithBrandsSpecification(productParams);
            
            // Використовуємо Generic Repository через UnitOfWork
            var products = await _unitOfWork.Repository<Product>().ListAsync(spec);

            // Мапимо Entity -> DTO
            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            return Ok(data);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
        {
            var spec = new ProductsWithBrandsSpecification(id);
            var product = await _unitOfWork.Repository<Product>().GetEntityWithSpec(spec);

            if (product == null) return NotFound(new { Message = "Товар не знайдено" });

            return _mapper.Map<ProductDto>(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(CreateProductDto createProductDto)
        {
            // Валідація FluentValidation спрацює автоматично перед цим методом
            // Якщо дані невалідні - повернеться 400 Bad Request

            var product = _mapper.Map<Product>(createProductDto); // Потрібно додати CreateMap у MappingProfile (див. нижче)

            _unitOfWork.Repository<Product>().Add(product);
            
            var result = await _unitOfWork.Complete();

            if (result <= 0) return BadRequest(new { Message = "Не вдалося створити товар" });

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
        }
    }
}