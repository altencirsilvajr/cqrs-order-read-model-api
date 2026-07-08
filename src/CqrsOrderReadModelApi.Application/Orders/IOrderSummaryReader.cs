namespace CqrsOrderReadModelApi.Application.Orders;

public interface IOrderSummaryReader
{
    Task<OrderSummaryReadModelSnapshot?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
}
