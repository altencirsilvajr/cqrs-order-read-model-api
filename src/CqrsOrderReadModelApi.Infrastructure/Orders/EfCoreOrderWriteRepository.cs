using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Domain.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;

namespace CqrsOrderReadModelApi.Infrastructure.Orders;

public sealed class EfCoreOrderWriteRepository : IOrderWriteRepository
{
    private readonly OrdersWriteDbContext _writeDbContext;

    public EfCoreOrderWriteRepository(OrdersWriteDbContext writeDbContext)
    {
        _writeDbContext = writeDbContext;
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        return _writeDbContext.Orders.AddAsync(order, cancellationToken).AsTask();
    }
}
