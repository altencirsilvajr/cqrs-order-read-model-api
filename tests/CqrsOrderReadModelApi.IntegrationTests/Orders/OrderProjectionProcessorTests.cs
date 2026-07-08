using System.Net;
using System.Net.Http.Json;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using CqrsOrderReadModelApi.Infrastructure.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsOrderReadModelApi.IntegrationTests.Orders;

public sealed class OrderProjectionProcessorTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public OrderProjectionProcessorTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Process_pending_messages_should_project_order_summary_into_the_read_model()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/orders", new
        {
            customerName = "Tailspin",
            totalAmount = 501.25m,
            currency = "eur"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<PlaceOrderResponse>();
        Assert.NotNull(payload);

        using (var scope = _factory.Services.CreateScope())
        {
            var processor = scope.ServiceProvider.GetRequiredService<IOrderOutboxProjectionProcessor>();
            await processor.ProcessPendingMessagesAsync(CancellationToken.None);
        }

        using var verificationScope = _factory.Services.CreateScope();
        var readDbContext = verificationScope.ServiceProvider.GetRequiredService<OrdersReadDbContext>();
        var writeDbContext = verificationScope.ServiceProvider.GetRequiredService<OrdersWriteDbContext>();

        var orderSummary = await readDbContext.OrderSummaries
            .SingleAsync(summary => summary.OrderId == payload!.OrderId);

        var outboxMessage = await writeDbContext.OutboxMessages
            .SingleAsync(message => message.AggregateId == payload.OrderId);

        Assert.Equal("Tailspin", orderSummary.CustomerName);
        Assert.Equal(501.25m, orderSummary.TotalAmount);
        Assert.Equal("EUR", orderSummary.Currency);
        Assert.Equal(1, orderSummary.LastProjectedVersion);
        Assert.NotNull(outboxMessage.ProcessedAtUtc);
    }

    private sealed record PlaceOrderResponse(
        Guid OrderId,
        int OrderVersion,
        DateTime PlacedAtUtc);
}
