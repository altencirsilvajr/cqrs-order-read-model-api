using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;

namespace CqrsOrderReadModelApi.Infrastructure.Orders;

public sealed class EfCoreWriteModelUnitOfWork : IWriteModelUnitOfWork
{
    private readonly OrdersWriteDbContext _writeDbContext;

    public EfCoreWriteModelUnitOfWork(OrdersWriteDbContext writeDbContext)
    {
        _writeDbContext = writeDbContext;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _writeDbContext.SaveChangesAsync(cancellationToken);
    }
}
