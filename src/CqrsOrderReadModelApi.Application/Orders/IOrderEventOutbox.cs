using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.Application.Orders;

public interface IOrderEventOutbox
{
    Task EnqueueAsync(OrderPlaced orderPlaced, CancellationToken cancellationToken);
}
