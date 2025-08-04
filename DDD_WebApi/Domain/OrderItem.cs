namespace DDD_WebApi.Domain
{
    public class OrderItem
    {
        public Guid Id { get; }
        public Guid ProductId { get; }
        public int Quantity { get; private set; }
        public decimal Price { get; }

        public OrderItem(Guid productId, int quantity, decimal price)
        {
            if (quantity <= 0 || price <= 0)
                throw new Exception("Некорректные данные!");

            Id = Guid.NewGuid();
            ProductId = productId;
            Quantity = quantity;
            Price = price;
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new Exception("Количество должно быть > 0!");

            Quantity = newQuantity;
        }
    }
}
