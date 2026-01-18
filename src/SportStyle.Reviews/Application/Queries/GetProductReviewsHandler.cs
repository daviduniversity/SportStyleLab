using MediatR;
using SportStyle.Reviews.Infrastructure;

namespace SportStyle.Reviews.Application.Queries
{
    public class GetProductReviewsHandler : IRequestHandler<GetProductReviewsQuery, ProductReviewsVm>
    {
        private readonly ReviewRepository _repository;

        public GetProductReviewsHandler(ReviewRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductReviewsVm> Handle(GetProductReviewsQuery request, CancellationToken cancellationToken)
        {
            // 1. Отримуємо список
            var reviews = await _repository.GetByProductIdAsync(request.ProductId);
            
            // 2. Отримуємо агреговану статистику (через Mongo Aggregation)
            var stats = await _repository.GetStatisticsAsync(request.ProductId);

            return new ProductReviewsVm(stats.Average, stats.Count, reviews);
        }
    }
}