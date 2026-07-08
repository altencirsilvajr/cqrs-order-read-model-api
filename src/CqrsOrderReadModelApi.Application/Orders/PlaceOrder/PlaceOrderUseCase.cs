using CqrsOrderReadModelApi.Application.Abstractions;
using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.Application.Orders.PlaceOrder;

public sealed class PlaceOrderUseCase : IPlaceOrderUseCase
{
    private readonly IClock _clock;
    private readonly IOrderWriteRepository _orderWriteRepository;
    private readonly IWriteModelUnitOfWork _writeModelUnitOfWork;

    public PlaceOrderUseCase(
        IClock clock,
        IOrderWriteRepository orderWriteRepository,
        IWriteModelUnitOfWork writeModelUnitOfWork)
    {
        _clock = clock;
        _orderWriteRepository = orderWriteRepository;
        _writeModelUnitOfWork = writeModelUnitOfWork;
    }

    public async Task<PlaceOrderResult> ExecuteAsync(
        PlaceOrderCommand command,
        CancellationToken cancellationToken)
    {
        var order = Order.Place(
            command.CustomerName,
            command.TotalAmount,
            command.Currency,
            _clock.UtcNow);

        await _orderWriteRepository.AddAsync(order, cancellationToken);
        await _writeModelUnitOfWork.SaveChangesAsync(cancellationToken);

        return new PlaceOrderResult(order.Id, order.Version, order.PlacedAtUtc);
    }
}
