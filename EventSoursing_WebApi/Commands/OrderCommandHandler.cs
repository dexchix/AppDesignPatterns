using EventSoursing_WebApi.Aggregates;
using EventSoursing_WebApi.Commands;
using EventSoursing_WebApi.Repositories;

namespace EventSourcing_WebApi.CommandHandlers
{
    public class OrderCommandHandler
    {
        private readonly OrderRepository _repository;

        public OrderCommandHandler(OrderRepository repository)
        {
            _repository = repository;
        }

        // Обработчик создания заказа
        public Guid Handle(CreateOrderCommand command)
        {
            var order = new OrderAggregate(command.UserId, command.Items);
            _repository.Save(order);
            return order.Id;
        }

        // Обработчик отмены заказа
        public void Handle(CancelOrderCommand command)
        {
            var order = _repository.GetById(command.OrderId);
            order.Cancel();
            _repository.Save(order);
        }
    }
}