using DAL.Entities;
using EventSoursing_WebApi.Events;

namespace EventSoursing_WebApi.Aggregates
{
    public class OrderAggregate : Aggregate
    {
        public Guid UserId { get; private set; }
        public List<OrderItem> Items { get; private set; } = new();
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Создание нового заказа
        public OrderAggregate(Guid userId, List<OrderItem> items)
        {
            ApplyChange(new OrderCreatedEvent(Guid.NewGuid(), userId, items));
        }

        // Восстановление из событий
        public OrderAggregate() { }

        public void Cancel()
        {
            if (Status == OrderStatus.Shipped)
                throw new InvalidOperationException("Заказ уже отправлен!");

            ApplyChange(new OrderCancelledEvent(Id, Status));
        }

        protected override void When(Event @event)
        {
            switch (@event)
            {
                case OrderCreatedEvent e:
                    Id = e.OrderId;
                    UserId = e.UserId;
                    Items = e.Items;
                    Status = OrderStatus.New;
                    CreatedAt = e.CreatedAt;
                    Version = 0;
                    break;

                case OrderCancelledEvent e:
                    Status = OrderStatus.Cancelled;
                    Version++;
                    break;
            }
        }
    }
}
