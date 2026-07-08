namespace CqrsOrderReadModelApi.Application.Orders.PlaceOrder;

public sealed record PlaceOrderResult(
    Guid OrderId,
    int OrderVersion,
    DateTime PlacedAtUtc);
