using System.Net;
using System.Net.Http.Json;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class PlaceOrderOutboxTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public PlaceOrderOutboxTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_orders_should_persist_order_placed_in_the_transactional_outbox()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Northwind",
            totalAmount = 210.50m,
            currency = "usd"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(payload);

        using var scope = _factory.Services.CreateScope();
        var writeDbContext = scope.ServiceProvider.GetRequiredService<OrdersWriteDbContext>();

        var outboxMessage = await writeDbContext.OutboxMessages
            .SingleAsync(message => message.AggregateId == payload!.OrderId);

        Assert.Equal("OrderPlaced", outboxMessage.Type);
        Assert.Equal(1, outboxMessage.AggregateVersion);
        Assert.Null(outboxMessage.ProcessedAtUtc);
        Assert.Contains("\"OrderId\":\"", outboxMessage.Payload, StringComparison.Ordinal);
    }

    private sealed record PlaceOrderResponse(
        Guid OrderId,
        int OrderVersion,
        DateTime PlacedAtUtc);
}
