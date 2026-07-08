using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CqrsOrderReadModelApi.Infrastructure.Orders;

public sealed class EfCoreOrderProjectionStatusReader : IOrderProjectionStatusReader
{
    private readonly OrdersWriteDbContext _writeDbContext;

    public EfCoreOrderProjectionStatusReader(OrdersWriteDbContext writeDbContext)
    {
        _writeDbContext = writeDbContext;
    }

    public async Task<OrderProjectionState?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _writeDbContext.Orders
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.Id == orderId, cancellationToken);

        if (order is null)
        {
            return null;
        }

        var latestOutboxMessage = await _writeDbContext.OutboxMessages
            .AsNoTracking()
            .Where(message => message.AggregateId == orderId)
            .OrderByDescending(message => message.AggregateVersion)
            .ThenByDescending(message => message.OccurredAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return new OrderProjectionState(
            orderId,
            order.Version,
            latestOutboxMessage?.OccurredAtUtc ?? order.PlacedAtUtc,
            latestOutboxMessage?.ProcessedAtUtc is null);
    }
}
