using Hex_WebApi.Core.Ports.In;
using Microsoft.AspNetCore.Mvc;

namespace Hex_WebApi.Adapters.Web
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetOrders() => Ok(_service.GetOrders());

        [HttpPost("{id}/confirm")]
        public IActionResult ConfirmOrder(Guid id)
        {
            _service.ConfirmOrder(id);
            return Ok();
        }
    }
}
