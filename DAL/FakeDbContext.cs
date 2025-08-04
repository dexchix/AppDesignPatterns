using DAL.Entities;

namespace DAL
{
    public static class FakeDbContext
    {
        public static List<Product> Products = new();
        public static List<User> Users = new();
        public static List<Order> Orders = new();
        public static List<OrderItem> OrderItems = new();

        private static List<Guid> ProductIds = [
            Guid.Parse("c4bc4670-503a-435a-bbb7-e8bbe0aa8358"),
            Guid.Parse("d8f63119-393a-4bc6-ad54-715a7ce67dcf"),
            Guid.Parse("e18f106e-0e8b-4000-be40-840411822e48"),
            Guid.Parse("01c6fd10-7184-4986-bb31-cb6c0440fbcb"),
            Guid.Parse("5db0caee-50f5-4a48-81aa-660d7976ef17"),
            Guid.Parse("7618f6ee-e47d-4194-bc93-669c6cff4148"),
            Guid.Parse("11d9f00e-06c3-4b44-9e83-2f0d6eef8eae"),
            Guid.Parse("31ebe95f-2d7d-44c4-96c1-a0966df1a5b4"),
            Guid.Parse("3ef856e9-0e9c-4670-ac13-6e51856d972d"),
            Guid.Parse("523d8f6f-f85a-4f4f-a749-44fac2876a87"),
        ];

        private static List<Guid> UsersIds = [
            Guid.Parse("b9f0c089-3a01-4ac9-809e-642be4c22ac5"),
            Guid.Parse("d16c2cf7-42db-4926-bb2b-adbf7db99d86"),
            Guid.Parse("f216bf90-8cb1-4e1a-b2aa-a10274753817"),
        ];


        static FakeDbContext()
        {
            Products.Add(new Product { Id = ProductIds[0], Name = "Шины Vandeta", Price = 20000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[1], Name = "iPhone 15", Price = 80000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[2], Name = "Сухари пшеничные", Price = 200, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[3], Name = "Перчатки боксерские", Price = 2000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[4], Name = "Шлем боксерский", Price = 5000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[5], Name = "Клюшка", Price = 4000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[6], Name = "Чехлы для сидений Renault", Price = 3500, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[7], Name = "Книга - Чистый код", Price = 999, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[8], Name = "Видеокарта RTX 4070", Price = 450000, StockQuantity = 10 });
            Products.Add(new Product { Id = ProductIds[9], Name = "Red dead redemtion 2", Price = 4500, StockQuantity = 10 });

            Users.Add(new User { Id = UsersIds[0], Email = "ivanov@mail.com", PasswordHash = "123" });
            Users.Add(new User { Id = UsersIds[1], Email = "petrov@mail.com", PasswordHash = "123" });
            Users.Add(new User { Id = UsersIds[2], Email = "bashirov@mail.com", PasswordHash = "123" });

            OrderItems.Add(new OrderItem { ProductId = ProductIds[0], Quantity = 1, UnitPrice = Products[0].Price });
            OrderItems.Add(new OrderItem { ProductId = ProductIds[1], Quantity = 1, UnitPrice = Products[1].Price });
            OrderItems.Add(new OrderItem { ProductId = ProductIds[2], Quantity = 1, UnitPrice = Products[2].Price });
            OrderItems.Add(new OrderItem { ProductId = ProductIds[3], Quantity = 1, UnitPrice = Products[3].Price });

            Orders.Add(new Order { CreatedAt = DateTime.Now, Id = Guid.Parse("6aebcaa2-f5dc-411e-b422-d318d8657258"), Items = OrderItems, Status = OrderStatus.New, UserId = UsersIds[0] });
        }
    }
}
