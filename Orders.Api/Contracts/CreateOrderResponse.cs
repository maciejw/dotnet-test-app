namespace Orders.Api.Contracts;

public sealed record CreateOrderResponse(Guid Id, string CustomerId, decimal Total, string Status);
