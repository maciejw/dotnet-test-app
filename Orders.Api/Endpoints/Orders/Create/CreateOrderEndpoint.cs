using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Orders.Domain;

namespace Orders.Api.Endpoints.Orders.Create;

public static class CreateOrderEndpoint
{
    public static RouteGroupBuilder MapCreateOrder(this RouteGroupBuilder group)
    {
        group.MapPost(
                "",
                Results<Created<CreateOrderResponse>, ValidationProblem> (CreateOrderRequest request, OrderService orderService) =>
                {
                    var order = orderService.CreateOrder(
                        request.CustomerId,
                        request.Items.Select(item => new OrderItem(item.Name, item.Quantity, item.UnitPrice)));

                    var response = new CreateOrderResponse(order.Id, order.CustomerId, order.Total, order.Status.ToString());
                    return TypedResults.Created($"/orders/{order.Id}", response);
                })
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .WithName("CreateOrder");

        return group;
    }
}

public sealed record CreateOrderRequest(
    [property: Required(AllowEmptyStrings = false)] string CustomerId,
    [property: MinLength(1)] IReadOnlyList<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(
    [property: Required(AllowEmptyStrings = false)] string Name,
    [property: Range(1, int.MaxValue)] int Quantity,
    [property: Range(typeof(decimal), "0.01", "79228162514264337593543950335")] decimal UnitPrice);

public sealed record CreateOrderResponse(Guid Id, string CustomerId, decimal Total, string Status);
