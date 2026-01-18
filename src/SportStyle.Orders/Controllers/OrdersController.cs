using Microsoft.AspNetCore.Mvc;
using SportStyle.Orders.Entities;
using SportStyle.Orders.Services;

namespace SportStyle.Orders.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // POST: api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
        {
            if (request.Order == null || request.Customer == null)
                return BadRequest("Invalid data"); // HTTP 400

            try
            {
                var orderId = await _orderService.PlaceOrderAsync(request.Order, request.Customer, ct);
                
                // HTTP 201 Created
                return CreatedAtAction(nameof(GetOrder), new { id = orderId }, new { OrderId = orderId });
            }
            catch (Exception ex)
            {
                // Логування помилки...
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // GET: api/orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(long id, CancellationToken ct)
        {
            var order = await _orderService.GetOrderAsync(id, ct);
            
            if (order == null)
                return NotFound(); // HTTP 404

            return Ok(order); // HTTP 200
        }
    }

    // DTO для запиту
    public class CreateOrderRequest
    {
        public Order Order { get; set; }
        public Customer Customer { get; set; }
    }
}