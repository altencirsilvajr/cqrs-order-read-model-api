using System.Text.Json;
using CqrsOrderReadModelApi.Application.Abstractions;
using CqrsOrderReadModelApi.Domain.Orders;
using CqrsOrderReadModelApi.Infrastructure.Configuration;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CqrsOrderReadModelApi.Infrastructure.Projections;

public sealed class OrderOutboxProjectionProcessor : IOrderOutboxProjectionProcessor
{
    private readonly IClock _clock;
    private readonly ProjectionOptions _projectionOptions;
    private readonly OrdersReadDbContext _readDbContext;
    private readonly OrdersWriteDbContext _writeDbContext;

    public OrderOutboxProjectionProcessor(
        IClock clock,
        IOptions<ProjectionOptions> projectionOptions,
        OrdersReadDbContext readDbContext,
        OrdersWriteDbContext writeDbContext)
    {
        _clock = clock;
        _projectionOptions = projectionOptions.Value;
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
    }

    public async Task<int> ProcessPendingMessagesAsync(CancellationToken cancellationToken)
    {
        var pendingMessages = await _writeDbContext.OutboxMessages
            .Where(message => message.ProcessedAtUtc == null)
            .OrderBy(message => message.OccurredAtUtc)
            .Take(_projectionOptions.BatchSize)
            .ToListAsync(cancellationToken);

        var processedCount = 0;

        foreach (var pendingMessage in pendingMessages)
        {
            if (!string.Equals(pendingMessage.Type, nameof(OrderPlaced), StringComparison.Ordinal))
            {
                continue;
            }

            if (_projectionOptions.ProcessingDelayMilliseconds > 0)
            {
                await Task.Delay(_projectionOptions.ProcessingDelayMilliseconds, cancellationToken);
            }

            var orderPlaced = JsonSerializer.Deserialize<OrderPlaced>(pendingMessage.Payload)
                ?? throw new InvalidOperationException(
                    $"Outbox message '{pendingMessage.Id}' could not be deserialized as '{nameof(OrderPlaced)}'.");

            var projectedAtUtc = _clock.UtcNow;
            var existingSummary = await _readDbContext.OrderSummaries
                .SingleOrDefaultAsync(summary => summary.OrderId == orderPlaced.OrderId, cancellationToken);

            if (existingSummary is null)
            {
                await _readDbContext.OrderSummaries.AddAsync(
                    OrderSummaryReadModel.Create(orderPlaced, projectedAtUtc),
                    cancellationToken);
            }
            else
            {
                existingSummary.Apply(orderPlaced, projectedAtUtc);
            }

            await _readDbContext.SaveChangesAsync(cancellationToken);

            pendingMessage.MarkProcessed(_clock.UtcNow);
            await _writeDbContext.SaveChangesAsync(cancellationToken);

            processedCount++;
        }

        return processedCount;
    }
}
