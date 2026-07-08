namespace CqrsOrderReadModelApi.Application.Orders;

public interface IOrderProjectionStatusReader
{
    Task<OrderProjectionState?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
}
