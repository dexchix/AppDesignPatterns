namespace DAL.Entities
{
    public class OrderItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Цена на момент заказа (защита от изменений)
    }
}
