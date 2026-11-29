public class OrderService(OrderRepository repository)
{
    public const string GuestCustomerName = "Misafir";

    public OrderSummary GetSummary(int id)
    {
        var order = repository.GetById(id)
            ?? throw new KeyNotFoundException($"Sipariş bulunamadı: {id}");

        var customerName = order.Customer?.Name ?? GuestCustomerName;

        return new OrderSummary(order.Id, customerName, order.Total);
    }
}
