namespace CqrsOrderReadModelApi.Application.Orders.PlaceOrder;

public interface IPlaceOrderUseCase
{
    Task<PlaceOrderResult> ExecuteAsync(PlaceOrderCommand command, CancellationToken cancellationToken);
}
