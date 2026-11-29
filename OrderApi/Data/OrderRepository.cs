public class OrderRepository
{
    private readonly List<Order> _orders =
    [
        new() { Id = 1, Total = 250, Customer = new() { Id = 1, Name = "Ahmet" } },
        new() { Id = 2, Total = 120, Customer = new() { Id = 2, Name = "Ayşe" } },
        new() { Id = 3, Total = 75 } // Misafir sipariş, müşteri bilgisi yok
    ];

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);
}
