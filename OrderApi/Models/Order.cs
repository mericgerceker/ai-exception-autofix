public class Order
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    // Misafir siparişlerde müşteri bilgisi bulunmaz; bu yüzden null olabilir.
    public Customer? Customer { get; set; }
}
