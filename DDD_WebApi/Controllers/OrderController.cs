using DDD_WebApi.Application;
using Microsoft.AspNetCore.Mvc;

namespace DDD_WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly ConfirmOrderService _service;

        public OrderController(ConfirmOrderService service)
        {
            _service = service;
        }

        [HttpPost("{id}/confirm")]
        public IActionResult ConfirmOrder(Guid id)
        {
            _service.Execute(id);
            return Ok("Заказ подтвержден!");
        }

        [HttpPost("test")]
        public IActionResult CreateTestOrder()
        {
            var orderId = _service.CreateTestOrder();
            return Ok($"Тестовый заказ создан: {orderId}");
        }
    }
}
