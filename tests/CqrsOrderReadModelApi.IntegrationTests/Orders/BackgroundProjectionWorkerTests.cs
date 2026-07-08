using System.Net;
using System.Net.Http.Json;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class BackgroundProjectionWorkerTests : IClassFixture<WorkerEnabledWebApplicationFactory>
{
    private static readonly TimeSpan ProjectionTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);
    private readonly WorkerEnabledWebApplicationFactory _factory;

    public BackgroundProjectionWorkerTests(WorkerEnabledWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Background_worker_should_eventually_project_the_order_summary()
    {
        using var client = _factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Worker Corp",
            totalAmount = 712.40m,
            currency = "usd"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdOrder = await createResponse.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(createdOrder);

        var deadline = DateTime.UtcNow + ProjectionTimeout;
        OrderReadModelResponse? finalPayload = null;
        HttpStatusCode? finalStatusCode = null;

        while (DateTime.UtcNow < deadline)
        {
            var getResponse = await client.GetAsync($"/api/orders/{createdOrder!.OrderId}");
            finalStatusCode = getResponse.StatusCode;
            finalPayload = await getResponse.Content.ReadFromJsonAsync<OrderReadModelResponse>();

            if (getResponse.StatusCode == HttpStatusCode.OK
                && string.Equals(finalPayload?.ProjectionStatus, "Projected", StringComparison.Ordinal))
            {
                break;
            }

            await Task.Delay(PollInterval);
        }

        Assert.Equal(HttpStatusCode.OK, finalStatusCode);
        Assert.NotNull(finalPayload);
        Assert.Equal("Projected", finalPayload!.ProjectionStatus);
        Assert.Equal("Worker Corp", finalPayload.CustomerName);
        Assert.Equal(712.40m, finalPayload.TotalAmount);
        Assert.Equal("USD", finalPayload.Currency);
        Assert.Equal(1, finalPayload.ReadModelVersion);
        Assert.Equal(1, finalPayload.WriteModelVersion);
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
