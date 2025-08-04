using SQRS_WebApi.DTO;

namespace SQRS_WebApi.Commands
{
    public class CreateOrderCommand
    {
        public Guid UserId { get; set; }

        public List<OrderItemDto> Items { get; set; }
    }
}
