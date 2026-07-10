using System.Net;
using System.Net.Http.Json;
using CqrsOrderReadModelApi.Infrastructure.Projections;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class OrderObservabilityEndpointTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public OrderObservabilityEndpointTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Overview_should_include_recent_order_and_worker_settings()
    {
        using var client = _factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Observability Corp",
            totalAmount = 142.30m,
            currency = "usd"
        });

        createResponse.EnsureSuccessStatusCode();

        var overviewResponse = await client.GetAsync("/api/observability/overview?take=5");

        Assert.Equal(HttpStatusCode.OK, overviewResponse.StatusCode);

        var payload = await overviewResponse.Content.ReadFromJsonAsync<OrderFlowOverviewResponse>();
        Assert.NotNull(payload);
        Assert.False(payload!.ProjectionWorker.Enabled);
        Assert.Equal(0, payload.ProjectionWorker.ProcessingDelayMilliseconds);
        Assert.True(payload.Metrics.TotalOrders >= 1);
        Assert.Contains(payload.RecentOrders, order => order.CustomerName == "Observability Corp");
    }

    [Fact]
    public async Task Order_detail_should_expose_write_outbox_and_read_model_state()
    {
        using var client = _factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Flow Detail Corp",
            totalAmount = 91.10m,
            currency = "brl"
        });

        var createdOrder = await createResponse.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(createdOrder);

        var pendingResponse = await client.GetAsync($"/api/observability/orders/{createdOrder!.OrderId}");
        var pendingPayload = await pendingResponse.Content.ReadFromJsonAsync<OrderFlowDetailResponse>();

        Assert.Equal(HttpStatusCode.OK, pendingResponse.StatusCode);
        Assert.NotNull(pendingPayload);
        Assert.Equal("Pending", pendingPayload!.ProjectionStatus);
        Assert.NotNull(pendingPayload.WriteModel);
        Assert.Single(pendingPayload.OutboxMessages);
        Assert.True(pendingPayload.OutboxMessages[0].IsPending);
        Assert.Null(pendingPayload.ReadModel);

        using (var scope = _factory.Services.CreateScope())
        {
            var processor = scope.ServiceProvider.GetRequiredService<IOrderOutboxProjectionProcessor>();
            await processor.ProcessPendingMessagesAsync(CancellationToken.None);
        }

        var projectedResponse = await client.GetAsync($"/api/observability/orders/{createdOrder.OrderId}");
        var projectedPayload = await projectedResponse.Content.ReadFromJsonAsync<OrderFlowDetailResponse>();

        Assert.Equal(HttpStatusCode.OK, projectedResponse.StatusCode);
        Assert.NotNull(projectedPayload);
        Assert.Equal("Projected", projectedPayload!.ProjectionStatus);
        Assert.NotNull(projectedPayload.ReadModel);
        Assert.False(projectedPayload.OutboxMessages[0].IsPending);
        Assert.Equal(1, projectedPayload.ApiReadModel.ReadModelVersion);
    }

    private sealed record PlaceOrderResponse(
        Guid OrderId,
        int OrderVersion,
        DateTime PlacedAtUtc);

    private sealed record OrderFlowOverviewResponse(
        DateTime GeneratedAtUtc,
        ProjectionWorkerResponse ProjectionWorker,
        DashboardMetricsResponse Metrics,
        IReadOnlyList<OrderFlowListItemResponse> RecentOrders);

    private sealed record ProjectionWorkerResponse(
        bool Enabled,
        int PollIntervalMilliseconds,
        int ProcessingDelayMilliseconds);

    private sealed record DashboardMetricsResponse(
        int TotalOrders,
        int PendingOutboxMessages,
        int ProjectedSummaries);

    private sealed record OrderFlowListItemResponse(
        Guid OrderId,
        string CustomerName,
        decimal TotalAmount,
        string Currency,
        DateTime PlacedAtUtc,
        int WriteModelVersion,
        int? ReadModelVersion,
        string ProjectionStatus,
        long? ProjectionLagMilliseconds,
        bool OutboxProcessed,
        DateTime? OutboxOccurredAtUtc,
        DateTime? OutboxProcessedAtUtc,
        DateTime? LastProjectedAtUtc);

    private sealed record OrderFlowDetailResponse(
        Guid OrderId,
        string ProjectionStatus,
        WriteModelOrderResponse? WriteModel,
        IReadOnlyList<OutboxMessageResponse> OutboxMessages,
        ReadModelOrderSummaryResponse? ReadModel,
        ApiReadModelSnapshotResponse ApiReadModel);

    private sealed record WriteModelOrderResponse(
        Guid OrderId,
        string CustomerName,
        decimal TotalAmount,
        string Currency,
        DateTime PlacedAtUtc,
        int Version);

    private sealed record OutboxMessageResponse(
        Guid Id,
        string EventType,
        int AggregateVersion,
        DateTime OccurredAtUtc,
        DateTime? ProcessedAtUtc,
        bool IsPending);

    private sealed record ReadModelOrderSummaryResponse(
        Guid OrderId,
        string CustomerName,
        decimal TotalAmount,
        string Currency,
        DateTime PlacedAtUtc,
        int LastProjectedVersion,
        DateTime LastProjectedAtUtc);

    private sealed record ApiReadModelSnapshotResponse(
        string ProjectionStatus,
        int? ReadModelVersion,
        int? WriteModelVersion,
        long? ProjectionLagMilliseconds,
        DateTime? LastProjectedAtUtc,
        DateTime? LastEventOccurredAtUtc);
}
