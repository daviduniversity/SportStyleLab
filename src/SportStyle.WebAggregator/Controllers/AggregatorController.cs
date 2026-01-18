using Microsoft.AspNetCore.Mvc;
using SportStyle.WebAggregator.Models;
using SportStyle.WebAggregator.Services;

namespace SportStyle.WebAggregator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AggregatorController(CatalogClient catalogClient, ReviewsClient reviewsClient) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFullProductInfo(Guid id)
        {
            // 1. Синхронний HTTP виклик до Каталогу
            var productTask = catalogClient.GetProductAsync(id);
            
            // 2. Синхронний HTTP виклик до Відгуків
            var reviewsTask = reviewsClient.GetReviewsSummaryAsync(id);

            // Чекаємо обидва (Parallel execution)
            await Task.WhenAll(productTask, reviewsTask);

            var product = productTask.Result;
            var reviews = reviewsTask.Result;

            if (product == null) return NotFound();

            // 3. Aggregation (Об'єднання даних)
            var result = new ProductFullInfoDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                BrandName = product.BrandName,
                AverageRating = reviews?.AverageRating ?? 0,
                TotalReviews = reviews?.TotalReviews ?? 0
            };

            return Ok(result);
        }
    }
}

// lab5: Aggregator Pattern 
// Об'єднання даних з кількох джерел в одну відповідь.