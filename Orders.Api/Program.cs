using Microsoft.AspNetCore.Http.HttpResults;
using Orders.Api.Contracts;
using Orders.Domain;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("GetHealth");

app.MapPost(
        "/orders",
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

app.Run();

public partial class Program;
