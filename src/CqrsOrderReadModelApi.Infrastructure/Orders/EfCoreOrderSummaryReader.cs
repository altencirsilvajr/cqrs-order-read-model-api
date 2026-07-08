using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CqrsOrderReadModelApi.Infrastructure.Orders;

public sealed class EfCoreOrderSummaryReader : IOrderSummaryReader
{
    private readonly OrdersReadDbContext _readDbContext;

    public EfCoreOrderSummaryReader(OrdersReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<OrderSummaryReadModelSnapshot?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var summary = await _readDbContext.OrderSummaries
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.OrderId == orderId, cancellationToken);

        if (summary is null)
        {
            return null;
        }

        return new OrderSummaryReadModelSnapshot(
            summary.OrderId,
            summary.CustomerName,
            summary.TotalAmount,
            summary.Currency,
            summary.PlacedAtUtc,
            summary.LastProjectedVersion,
            summary.LastProjectedAtUtc);
    }
}
