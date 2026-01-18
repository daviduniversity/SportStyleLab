using MediatR;
using SportStyle.Reviews.Domain;
using SportStyle.Reviews.Infrastructure;

namespace SportStyle.Reviews.Application.Commands
{
    public class CreateReviewHandler : IRequestHandler<CreateReviewCommand, string>
    {
        private readonly ReviewRepository _repository;

        public CreateReviewHandler(ReviewRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            // Мапінг Command -> Domain Entity
            var review = new ProductReview
            {
                ProductId = request.ProductId,
                Author = new ReviewAuthor 
                { 
                    UserId = request.UserId, 
                    UserName = request.UserName 
                },
                Rating = request.Rating,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(review);
            return review.Id;
        }
    }
}