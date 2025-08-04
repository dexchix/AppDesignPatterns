using DAL.Entities;

namespace EventSoursing_WebApi.Events
{
    public class OrderCancelledEvent : Event
    {
        public Guid OrderId { get; }
        public OrderStatus OldStatus { get; }

        public OrderCancelledEvent(Guid orderId, OrderStatus oldStatus)
        {
            OrderId = orderId;
            OldStatus = oldStatus;
        }
    }
}
