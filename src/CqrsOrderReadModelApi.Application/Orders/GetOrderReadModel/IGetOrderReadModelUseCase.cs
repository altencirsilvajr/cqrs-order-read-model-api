namespace CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;

public interface IGetOrderReadModelUseCase
{
    Task<GetOrderReadModelResult> ExecuteAsync(GetOrderReadModelQuery query, CancellationToken cancellationToken);
}
