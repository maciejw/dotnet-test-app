namespace Orders.Domain;

public sealed class OrderService
{
    private readonly Dictionary<Guid, Order> _orders = new();

    public Order CreateOrder(string customerId, IEnumerable<OrderItem> items)
    {
        var order = Order.Create(customerId, items);
        _orders[order.Id] = order;
        return order;
    }

    public IReadOnlyCollection<Order> GetOrders()
    {
        return _orders.Values.ToArray();
    }

    public Order? GetOrder(Guid id)
    {
        return _orders.GetValueOrDefault(id);
    }

    public bool MarkPaid(Guid id)
    {
        var order = GetOrder(id);
        if (order is null)
        {
            return false;
        }

        order.MarkPaid();
        return true;
    }
}
