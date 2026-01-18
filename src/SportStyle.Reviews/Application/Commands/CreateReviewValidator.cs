using FluentValidation;

namespace SportStyle.Reviews.Application.Commands
{
    public class CreateReviewValidator : AbstractValidator<CreateReviewCommand>
    {
        public CreateReviewValidator()
        {
            RuleFor(x => x.ProductId).NotEmpty();
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Рейтинг має бути від 1 до 5");
            RuleFor(x => x.Content).NotEmpty().MaximumLength(500);
        }
    }
}