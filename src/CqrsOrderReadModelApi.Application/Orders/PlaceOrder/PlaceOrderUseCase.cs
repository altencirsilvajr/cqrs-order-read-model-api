using CqrsOrderReadModelApi.Application.Abstractions;
using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.Application.Orders.PlaceOrder;

public sealed class PlaceOrderUseCase : IPlaceOrderUseCase
{
    private readonly IClock _clock;
    private readonly IOrderEventOutbox _orderEventOutbox;
    private readonly IOrderWriteRepository _orderWriteRepository;
    private readonly IWriteModelUnitOfWork _writeModelUnitOfWork;

    public PlaceOrderUseCase(
        IClock clock,
        IOrderEventOutbox orderEventOutbox,
        IOrderWriteRepository orderWriteRepository,
        IWriteModelUnitOfWork writeModelUnitOfWork)
    {
        _clock = clock;
        _orderEventOutbox = orderEventOutbox;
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
        var orderPlaced = OrderPlaced.From(order);

        await _orderWriteRepository.AddAsync(order, cancellationToken);
        await _orderEventOutbox.EnqueueAsync(orderPlaced, cancellationToken);
        await _writeModelUnitOfWork.SaveChangesAsync(cancellationToken);

        return new PlaceOrderResult(order.Id, order.Version, order.PlacedAtUtc);
    }
}
