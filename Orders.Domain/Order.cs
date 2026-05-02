namespace Orders.Domain;

public sealed class Order
{
    public Guid Id { get; }
    public string CustomerId { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderItem> Items { get; }
    public decimal Total { get; }

    private Order(Guid id, string customerId, IReadOnlyList<OrderItem> items)
    {
        Id = id;
        CustomerId = customerId;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        Status = OrderStatus.Draft;
        Items = items;
        Total = items.Sum(item => item.LineTotal);
    }

    public static Order Create(string customerId, IEnumerable<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            throw new ArgumentException("Customer id is required.", nameof(customerId));
        }

        var materializedItems = items?.ToList() ?? throw new ArgumentNullException(nameof(items));

        if (materializedItems.Count == 0)
        {
            throw new ArgumentException("At least one order item is required.", nameof(items));
        }

        foreach (var item in materializedItems)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new ArgumentException("Item name is required.", nameof(items));
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException("Item quantity must be greater than zero.", nameof(items));
            }

            if (item.UnitPrice <= 0)
            {
                throw new ArgumentException("Item unit price must be greater than zero.", nameof(items));
            }
        }

        return new Order(Guid.NewGuid(), customerId, materializedItems);
    }

    public void MarkPaid()
    {
        Status = OrderStatus.Paid;
    }
}
