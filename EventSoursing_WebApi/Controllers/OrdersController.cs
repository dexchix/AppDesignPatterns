using DAL;
using EventSourcing_WebApi.CommandHandlers;
using EventSoursing_WebApi.Commands;
using Microsoft.AspNetCore.Mvc;

namespace EventSoursing_WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderCommandHandler _handler;

        public OrdersController(OrderCommandHandler handler)
        {
            _handler = handler;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] CreateOrderCommand command)
        {
            try
            {
                var orderId = _handler.Handle(command);
                return Ok(new { OrderId = orderId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/cancel")]
        public IActionResult CancelOrder(Guid id)
        {
            try
            {
                _handler.Handle(new CancelOrderCommand { OrderId = id });
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(Guid id)
        {
            var order = FakeDbContext.Orders.FirstOrDefault(o => o.Id == id);
            return order is not null ? Ok(order) : NotFound();
        }
    }
}
