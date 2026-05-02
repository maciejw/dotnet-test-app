using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Orders.Api.IntegrationTests;

public sealed class OrdersEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OrdersEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostOrders_WithValidRequest_ReturnsCreatedOrder()
    {
        using var client = _factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new CreateOrderRequest(
            "cust-123",
            new[] { new CreateOrderItemRequest("Coffee", 2, 10m), new CreateOrderItemRequest("Bagel", 1, 6m) });

        var response = await client.PostAsJsonAsync("/orders", request, cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.StartsWith("/orders/", response.Headers.Location!.OriginalString, StringComparison.Ordinal);

        var created = await response.Content.ReadFromJsonAsync<CreateOrderResponse>(cancellationToken);

        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("cust-123", created.CustomerId);
        Assert.Equal(26m, created.Total);
        Assert.Equal("Draft", created.Status);
    }

    [Fact]
    public async Task PostOrders_WithInvalidRequest_ReturnsValidationProblemDetails()
    {
        using var client = _factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new CreateOrderRequest(
            string.Empty,
            new[] { new CreateOrderItemRequest(string.Empty, 0, 0m) });

        var response = await client.PostAsJsonAsync("/orders", request, cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(cancellationToken);

        Assert.NotNull(problem);
        Assert.Equal("One or more validation errors occurred.", problem.Title);
        Assert.Contains("CustomerId", problem.Errors.Keys);
        Assert.Contains("Items[0].Name", problem.Errors.Keys);
        Assert.Contains("Items[0].Quantity", problem.Errors.Keys);
        Assert.Contains("Items[0].UnitPrice", problem.Errors.Keys);
    }

    [Fact]
    public async Task OpenApi_OrdersPost_DeclaresValidationProblemDetailsResponse()
    {
        using var client = _factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;

        var openApi = await client.GetFromJsonAsync<JsonObject>("/openapi/v1.json", cancellationToken);

        Assert.NotNull(openApi);

        var postOperation = openApi["paths"]?["/orders"]?["post"]?.AsObject();
        Assert.NotNull(postOperation);

        var responses = postOperation["responses"]?.AsObject();
        Assert.NotNull(responses);
        Assert.True(responses.ContainsKey("201"));
        Assert.True(responses.ContainsKey("400"));

        var createdSchemaRef = responses["201"]?["content"]?["application/json"]?["schema"]?["$ref"]?.GetValue<string>();
        Assert.NotNull(createdSchemaRef);
        Assert.Contains("CreateOrderResponse", createdSchemaRef, StringComparison.Ordinal);

        var validationSchemaRef = responses["400"]?["content"]?["application/problem+json"]?["schema"]?["$ref"]?.GetValue<string>();
        Assert.NotNull(validationSchemaRef);
        Assert.Contains("ValidationProblemDetails", validationSchemaRef, StringComparison.Ordinal);
    }

    public sealed record CreateOrderRequest(string CustomerId, IReadOnlyList<CreateOrderItemRequest> Items);

    public sealed record CreateOrderItemRequest(string Name, int Quantity, decimal UnitPrice);

    public sealed record CreateOrderResponse(Guid Id, string CustomerId, decimal Total, string Status);

}
