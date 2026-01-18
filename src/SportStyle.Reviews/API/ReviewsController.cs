using MediatR;
using Microsoft.AspNetCore.Mvc;
using SportStyle.Reviews.Application.Commands;
using SportStyle.Reviews.Application.Queries;

namespace SportStyle.Reviews.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReviewsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReviewCommand command)
        {
            // Контролер "тонкий", він просто пересилає команду медіатору
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { productId = command.ProductId }, new { id });
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> Get(Guid productId)
        {
            var result = await _mediator.Send(new GetProductReviewsQuery(productId));
            return Ok(result);
        }
    }
}