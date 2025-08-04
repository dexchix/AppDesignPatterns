using Hex_WebApi.Core.Models;

namespace Hex_WebApi.Core.Ports.In
{
    public interface IOrderService
    {
        List<Order> GetOrders();
        void ConfirmOrder(Guid orderId);
    }
}
