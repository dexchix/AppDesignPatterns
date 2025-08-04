using DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using SQRS_WebApi.Commands;
using SQRS_WebApi.Queries;

namespace SQRS_WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderCommandHandler _commandHandler;
        private readonly OrderQueriesHandler _queries;

        public OrderController()
        {
            _commandHandler = new OrderCommandHandler();
            _queries = new OrderQueriesHandler();
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(Guid id)
        {
            var order = _queries.GetOrderById(id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetUserOrders(Guid userId)
        {
            var orders = _queries.GetUserOrders(userId);
            return Ok(orders);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderCommand command)
        {
            try
            {
                var orderId = _commandHandler.Handle(command);
                return CreatedAtAction(nameof(GetOrder), new { id = orderId }, new { OrderId = orderId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public IActionResult UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
        {
            try
            {
                _commandHandler.UpdateOrderStatus(id, request.Status);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class UpdateOrderStatusRequest
    {
        public OrderStatus Status { get; set; }
    }
}
