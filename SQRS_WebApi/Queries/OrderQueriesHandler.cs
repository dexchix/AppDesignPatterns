using DAL;
using SQRS_WebApi.DTO;

namespace SQRS_WebApi.Queries
{
    public class OrderQueriesHandler
    {
        public OrderDto GetOrderById(Guid orderId)
        {
            var order = FakeDbContext.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return null;

            var user = FakeDbContext.Users.FirstOrDefault(u => u.Id == order.UserId);

            return new OrderDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
                UserEmail = user?.Email ?? "Unknown",
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    ProductName = FakeDbContext.Products.FirstOrDefault(p => p.Id == i.ProductId)?.Name ?? "Unknown"
                }).ToList()
            };
        }

        public List<OrderDto> GetUserOrders(Guid userId)
        {
            return FakeDbContext.Orders
                .Where(o => o.UserId == userId)
                .Select(o =>
                {
                    var user = FakeDbContext.Users.FirstOrDefault(u => u.Id == o.UserId);
                    return new OrderDto
                    {
                        Id = o.Id,
                        CreatedAt = o.CreatedAt,
                        Status = o.Status,
                        UserEmail = user?.Email ?? "Unknown",
                        Items = o.Items.Select(i => new OrderItemDto
                        {
                            ProductId = i.ProductId,
                            Quantity = i.Quantity,
                            UnitPrice = i.UnitPrice,
                            ProductName = FakeDbContext.Products.FirstOrDefault(p => p.Id == i.ProductId)?.Name ?? "Unknown"
                        }).ToList()
                    };
                })
                .ToList();
        }
    }
}
