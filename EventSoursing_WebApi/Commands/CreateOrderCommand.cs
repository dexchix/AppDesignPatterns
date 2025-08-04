using DAL.Entities;

namespace EventSoursing_WebApi.Commands
{
    public class CreateOrderCommand
    {
        public Guid UserId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}
