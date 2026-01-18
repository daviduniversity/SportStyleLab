using MediatR;

namespace SportStyle.Reviews.Application.Commands
{
    // Команда повертає ID створеного відгуку
    public record CreateReviewCommand(
        Guid ProductId, 
        string UserId, 
        string UserName, 
        int Rating, 
        string Content
    ) : IRequest<string>;
}


// У CQRS:
// Commands (Команди / Письменник): Тільки змінює дані.
// Queries (Запити / Читач): Тільки читає дані.