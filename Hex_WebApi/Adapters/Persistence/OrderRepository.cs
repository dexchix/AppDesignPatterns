using DAL;
using Hex_WebApi.Core.Models;

namespace Hex_WebApi.Adapters.Persistence
{
    public class OrderRepository
    {
        public List<Order> GetOrders() => new List<Order>();

        public Order GetOrder(Guid id)
            => new();

        public void UpdateOrder(Order order)
        {
            var index = FakeDbContext.Orders.FindIndex(o => o.Id == order.Id);
        }
    }
}
