public class OrderService(OrderRepository repository)
{
    public OrderSummary GetSummary(int id)
    {
        var order = repository.GetById(id)
            ?? throw new KeyNotFoundException($"Sipariş bulunamadı: {id}");

        return new OrderSummary(order.Id, order.Customer.Name, order.Total);
    }
}
