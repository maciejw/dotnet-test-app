using Orders.Domain;

namespace Orders.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public void CreateOrder_AddsAndReturnsOrder()
    {
        var service = new OrderService();

        var created = service.CreateOrder("cust-123", new[] { new OrderItem("Coffee", 1, 10m) });
        var fetched = service.GetOrder(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Single(service.GetOrders());
    }

    [Fact]
    public void GetOrder_WithUnknownId_ReturnsNull()
    {
        var service = new OrderService();

        var order = service.GetOrder(Guid.NewGuid());

        Assert.Null(order);
    }

    [Fact]
    public void MarkPaid_WithKnownId_ReturnsTrueAndUpdatesOrder()
    {
        var service = new OrderService();
        var created = service.CreateOrder("cust-123", new[] { new OrderItem("Coffee", 1, 10m) });

        var result = service.MarkPaid(created.Id);

        Assert.True(result);
        Assert.Equal(OrderStatus.Paid, created.Status);
    }

    [Fact]
    public void MarkPaid_WithUnknownId_ReturnsFalse()
    {
        var service = new OrderService();

        var result = service.MarkPaid(Guid.NewGuid());

        Assert.False(result);
    }
}
