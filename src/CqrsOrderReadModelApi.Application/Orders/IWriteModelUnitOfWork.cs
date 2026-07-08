namespace CqrsOrderReadModelApi.Application.Orders;

public interface IWriteModelUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
