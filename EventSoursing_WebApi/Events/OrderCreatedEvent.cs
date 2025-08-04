using DAL.Entities;

namespace EventSoursing_WebApi.Events
{
    public class OrderCreatedEvent : Event
    {
        public Guid OrderId { get; }
        public Guid UserId { get; }
        public List<OrderItem> Items { get; }
        public DateTime CreatedAt { get; }

        public OrderCreatedEvent(Guid orderId, Guid userId, List<OrderItem> items)
        {
            OrderId = orderId;
            UserId = userId;
            Items = items;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
