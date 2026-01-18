using SportStyle.WebAggregator.Models;
using System.Net;

namespace SportStyle.WebAggregator.Services;

public class ReviewsClient(HttpClient client)
{
    public async Task<ReviewSummaryDto?> GetReviewsSummaryAsync(Guid productId)
    {
        try
        {
            // Викликаємо GET /api/reviews/{productId}
            // Цей ендпоінт повертає JSON з полями averageRating та totalReviews (створював в лаб4 цей ендпоінт)
            return await client.GetFromJsonAsync<ReviewSummaryDto>($"/api/reviews/{productId}");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Якщо відгуків немає або товар не знайдено в сервісі відгуків,
            // повертаємо null (це нормально, агрегатор підставить 0 рейтинг)
            return null;
        }
    }
}