using MediatR;
using SportStyle.Reviews.Domain;

namespace SportStyle.Reviews.Application.Queries
{
    // Повертаємо ViewModel зі статистикою
    public record ProductReviewsVm(
        double AverageRating, 
        int TotalReviews, 
        List<ProductReview> Reviews
    );

    public record GetProductReviewsQuery(Guid ProductId) : IRequest<ProductReviewsVm>;
}