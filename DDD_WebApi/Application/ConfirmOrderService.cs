using DDD_WebApi.Domain;

namespace DDD_WebApi.Application
{
    public class ConfirmOrderService
    {
        private static readonly List<Order> _orders = new();

        public void Execute(Guid orderId)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null) throw new Exception("Order not found");

            order.Confirm();
        }

        public Guid CreateTestOrder()
        {
            var order = Order.Create(
                items: new List<OrderItem>
                {
                new OrderItem(
                    productId: Guid.NewGuid(),
                    quantity: 2,
                    price: 1000
                )
                }
            );

            _orders.Add(order);
            return order.Id;
        }
    }
}
