using Orders.Api.Endpoints.Orders.Create;

namespace Orders.Api.Endpoints.Orders;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders");
        group.MapCreateOrder();
        return app;
    }
}
