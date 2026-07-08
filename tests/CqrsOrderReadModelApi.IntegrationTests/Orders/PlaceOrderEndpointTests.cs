using System.Net;
using System.Net.Http.Json;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class PlaceOrderEndpointTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public PlaceOrderEndpointTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_orders_should_persist_the_order_in_the_write_model()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Acme Corp",
            totalAmount = 149.90m,
            currency = "brl"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(payload);
        Assert.NotEqual(Guid.Empty, payload!.OrderId);
        Assert.Equal(1, payload.OrderVersion);

        using var scope = _factory.Services.CreateScope();
        var writeDbContext = scope.ServiceProvider.GetRequiredService<OrdersWriteDbContext>();
        var order = await writeDbContext.Orders.FindAsync(payload.OrderId);

        Assert.NotNull(order);
        Assert.Equal("Acme Corp", order!.CustomerName);
        Assert.Equal(149.90m, order.TotalAmount);
        Assert.Equal("BRL", order.Currency);
    }

    private sealed record PlaceOrderResponse(
        Guid OrderId,
        int OrderVersion,
        DateTime PlacedAtUtc);
}
