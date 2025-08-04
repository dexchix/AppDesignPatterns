using DAL;
using DAL.Entities;

namespace SQRS_WebApi.Commands
{
    public class OrderCommandHandler
    {
        public Guid Handle(CreateOrderCommand command)
        {
            if (command.UserId == Guid.Empty)
                throw new ArgumentException("User Id is required");
            if(command.Items is null || command.Items.Count == 0)
                throw new ArgumentException("Items is required");

            var user = FakeDbContext.Users.FirstOrDefault(u => u.Id == command.UserId);
            if(user == null)
                throw new InvalidOperationException("User not found");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = command.UserId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.New,
                Items = new List<OrderItem>()
            };

            foreach(var item in command.Items)
            {
                var product = FakeDbContext.Products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product == null)
                    throw new ArgumentException($"Product with ID {item.ProductId} not found");

                if (product.StockQuantity < item.Quantity)
                    throw new ArgumentException($"Not enough stock for product {product.Name}");

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                });
                product.StockQuantity -= item.Quantity;
            }

            FakeDbContext.Orders.Add(order);
            return order.Id;
        }

        public void UpdateOrderStatus(Guid orderId, OrderStatus status)
        {
            var order = FakeDbContext.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                throw new ArgumentException("Order not found");

            order.Status = status;
        }
    }
}
