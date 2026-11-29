public class OrderServiceTests
{
    private readonly OrderService _service = new(new OrderRepository());

    [Fact]
    public void GetSummary_ReturnsCustomerName_ForRegisteredCustomer()
    {
        var summary = _service.GetSummary(1);

        Assert.Equal("Ahmet", summary.CustomerName);
        Assert.Equal(250, summary.Total);
    }

    [Fact]
    public void GetSummary_ReturnsGuestName_ForOrderWithoutCustomer()
    {
        var summary = _service.GetSummary(3);

        Assert.Equal(3, summary.Id);
        Assert.Equal(OrderService.GuestCustomerName, summary.CustomerName);
        Assert.Equal(75, summary.Total);
    }

    [Fact]
    public void GetSummary_Throws_WhenOrderDoesNotExist()
    {
        Assert.Throws<KeyNotFoundException>(() => _service.GetSummary(999));
    }
}
