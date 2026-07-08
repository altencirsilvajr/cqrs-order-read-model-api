using System.Net;
using System.Net.Http.Json;
using CqrsOrderReadModelApi.Infrastructure.Projections;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class GetOrderReadModelEndpointTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public GetOrderReadModelEndpointTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_order_should_return_pending_when_projection_has_not_caught_up()
    {
        using var client = _factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Pending Corp",
            totalAmount = 88.50m,
            currency = "usd"
        });

        var createdOrder = await createResponse.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(createdOrder);

        var getResponse = await client.GetAsync($"/api/orders/{createdOrder!.OrderId}");

        Assert.Equal(HttpStatusCode.Accepted, getResponse.StatusCode);

        var payload = await getResponse.Content.ReadFromJsonAsync<OrderReadModelResponse>();
        Assert.NotNull(payload);
        Assert.Equal("Pending", payload!.ProjectionStatus);
        Assert.Null(payload.CustomerName);
        Assert.Null(payload.ReadModelVersion);
        Assert.Equal(1, payload.WriteModelVersion);
        Assert.True(payload.ProjectionLagMilliseconds >= 0);
    }

    [Fact]
    public async Task Get_order_should_return_projected_summary_after_projection_runs()
    {
        using var client = _factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Projected Corp",
            totalAmount = 305.10m,
            currency = "brl"
        });

        var createdOrder = await createResponse.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(createdOrder);

        using (var scope = _factory.Services.CreateScope())
        {
            var processor = scope.ServiceProvider.GetRequiredService<IOrderOutboxProjectionProcessor>();
            await processor.ProcessPendingMessagesAsync(CancellationToken.None);
        }

        var getResponse = await client.GetAsync($"/api/orders/{createdOrder!.OrderId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var payload = await getResponse.Content.ReadFromJsonAsync<OrderReadModelResponse>();
        Assert.NotNull(payload);
        Assert.Equal("Projected", payload!.ProjectionStatus);
        Assert.Equal("Projected Corp", payload.CustomerName);
        Assert.Equal(305.10m, payload.TotalAmount);
        Assert.Equal("BRL", payload.Currency);
        Assert.Equal(1, payload.ReadModelVersion);
        Assert.Equal(1, payload.WriteModelVersion);
        Assert.Equal(0, payload.ProjectionLagMilliseconds);
    }

    private sealed record PlaceOrderResponse(
        Guid OrderId,
        int OrderVersion,
        DateTime PlacedAtUtc);

    private sealed record OrderReadModelResponse(
        string ProjectionStatus,
        Guid OrderId,
        string? CustomerName,
        decimal? TotalAmount,
        string? Currency,
        DateTime? PlacedAtUtc,
        int? ReadModelVersion,
        int? WriteModelVersion,
        DateTime? LastProjectedAtUtc,
        DateTime? LastEventOccurredAtUtc,
        long? ProjectionLagMilliseconds);
}
