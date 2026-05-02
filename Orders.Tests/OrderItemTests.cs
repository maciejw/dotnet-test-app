using Orders.Domain;

namespace Orders.Tests;

public sealed class OrderItemTests
{
    [Fact]
    public void LineTotal_ReturnsQuantityMultipliedByUnitPrice()
    {
        var item = new OrderItem("Coffee", 3, 4.50m);

        Assert.Equal(13.50m, item.LineTotal);
    }
}
