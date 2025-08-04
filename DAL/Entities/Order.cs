namespace DAL.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } // Кто заказал
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; } // "New", "Paid", "Shipped" и т.д.
        public List<OrderItem> Items { get; set; } = new();
    }

    public enum OrderStatus { New, Paid, Shipped, Cancelled }
}
