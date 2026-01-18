using FluentValidation;
using SportStyle.Catalog.DTOs;

namespace SportStyle.Catalog.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto> // Створіть DTO
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Price).GreaterThan(0);
        }
    }
}