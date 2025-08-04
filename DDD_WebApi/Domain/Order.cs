namespace DDD_WebApi.Domain
{
    public class Order
    {
        public Guid Id { get; }
        public OrderStatus Status { get; private set; }
        private readonly List<OrderItem> _items;

        public IReadOnlyCollection<OrderItem> Items => _items;

        private Order(Guid id, List<OrderItem> items)
        {
            Id = id;
            _items = items;
            Status = OrderStatus.New;
        }

        public static Order Create(List<OrderItem> items)
        {
            if (items.Count == 0)
                throw new Exception("Количество товаров должно быть положительно!");

            return new Order(Guid.NewGuid(), items);
        }

        public void Confirm()
        {
            if (Status != OrderStatus.New)
                throw new Exception("Заказ уже подтвержден!");

            Status = OrderStatus.Confirmed;
        }
    }
}