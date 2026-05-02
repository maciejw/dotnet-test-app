using System.ComponentModel.DataAnnotations;

namespace Orders.Api.Contracts;

public sealed record CreateOrderItemRequest(
    [property: Required(AllowEmptyStrings = false)] string Name,
    [property: Range(1, int.MaxValue)] int Quantity,
    [property: Range(typeof(decimal), "0.01", "79228162514264337593543950335")] decimal UnitPrice);
