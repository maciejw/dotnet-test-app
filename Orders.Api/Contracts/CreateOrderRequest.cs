using System.ComponentModel.DataAnnotations;

namespace Orders.Api.Contracts;

public sealed record CreateOrderRequest(
    [property: Required(AllowEmptyStrings = false)] string CustomerId,
    [property: MinLength(1)] IReadOnlyList<CreateOrderItemRequest> Items);
