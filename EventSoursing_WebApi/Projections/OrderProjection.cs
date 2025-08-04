using DAL.Entities;
using DAL;
using EventSoursing_WebApi.Events;

namespace EventSoursing_WebApi.Projections
{
    public class OrderProjection
    {
        public void Apply(OrderCreatedEvent @event)
        {
            FakeDbContext.Orders.Add(new Order
            {
                Id = @event.OrderId,
                UserId = @event.UserId,
                Items = @event.Items,
                Status = OrderStatus.New,
                CreatedAt = @event.CreatedAt
            });
        }

        public void Apply(OrderCancelledEvent @event)
        {
            var order = FakeDbContext.Orders.FirstOrDefault(o => o.Id == @event.OrderId);
            if (order != null)
            {
                order.Status = OrderStatus.Cancelled;
            }
        }
    }
}
