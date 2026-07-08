using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.Application.Orders;

public interface IOrderWriteRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);
}
