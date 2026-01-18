namespace SportStyle.WebAggregator.Models;

public class ProductFullInfoDto
{
    public Guid ProductId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string BrandName { get; set; }

    // Дані з сервісу відгуків
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
}

// DTO для отримання даних з сервісів (спрощені)
public record CatalogProductDto(Guid ProductId, string Name, decimal Price, string BrandName);
public record ReviewSummaryDto(double AverageRating, int TotalReviews);