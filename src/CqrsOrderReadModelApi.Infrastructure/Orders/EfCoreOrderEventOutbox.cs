using System.Text.Json;
using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Domain.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;

namespace CqrsOrderReadModelApi.Infrastructure.Orders;

public sealed class EfCoreOrderEventOutbox : IOrderEventOutbox
{
    private readonly OrdersWriteDbContext _writeDbContext;

    public EfCoreOrderEventOutbox(OrdersWriteDbContext writeDbContext)
    {
        _writeDbContext = writeDbContext;
    }

    public Task EnqueueAsync(OrderPlaced orderPlaced, CancellationToken cancellationToken)
    {
        var message = OutboxMessage.Create(
            aggregateId: orderPlaced.OrderId,
            aggregateVersion: orderPlaced.OrderVersion,
            type: nameof(OrderPlaced),
            occurredAtUtc: orderPlaced.PlacedAtUtc,
            payload: JsonSerializer.Serialize(orderPlaced));

        return _writeDbContext.OutboxMessages.AddAsync(message, cancellationToken).AsTask();
    }
}
