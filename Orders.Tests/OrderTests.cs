using Orders.Domain;

namespace Orders.Tests;

public sealed class OrderTests
{
    [Fact]
    public void Create_WithValidInput_SetsExpectedFieldsAndTotal()
    {
        var items =
            new[]
            {
                new OrderItem("Coffee", 2, 10m),
                new OrderItem("Tea", 1, 5m)
            };

        var before = DateTimeOffset.UtcNow;
        var order = Order.Create("cust-123", items);
        var after = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal("cust-123", order.CustomerId);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(items, order.Items);
        Assert.Equal(25m, order.Total);
        Assert.InRange(order.CreatedAtUtc, before, after);
    }

    [Fact]
    public void Create_WithNullCustomerId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create(null!, new[] { new OrderItem("Coffee", 1, 1m) })
        );

        Assert.Equal("customerId", ex.ParamName);
    }

    [Fact]
    public void Create_WithWhitespaceCustomerId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create("   ", new[] { new OrderItem("Coffee", 1, 1m) })
        );

        Assert.Equal("customerId", ex.ParamName);
    }

    [Fact]
    public void Create_WithNullItems_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => Order.Create("cust-123", null!));

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void Create_WithEmptyItems_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create("cust-123", Array.Empty<OrderItem>())
        );

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void Create_WithBlankItemName_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create("cust-123", new[] { new OrderItem("", 1, 1m) })
        );

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void Create_WithNonPositiveQuantity_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create("cust-123", new[] { new OrderItem("Coffee", 0, 1m) })
        );

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void Create_WithNonPositiveUnitPrice_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Order.Create("cust-123", new[] { new OrderItem("Coffee", 1, 0m) })
        );

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void MarkPaid_SetsStatusToPaid()
    {
        var order = Order.Create("cust-123", new[] { new OrderItem("Coffee", 1, 1m) });

        order.MarkPaid();

        Assert.Equal(OrderStatus.Paid, order.Status);
    }
}
