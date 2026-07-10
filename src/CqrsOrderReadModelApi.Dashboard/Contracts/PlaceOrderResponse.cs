namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record PlaceOrderResponse(
    Guid OrderId,
    int OrderVersion,
    DateTime PlacedAtUtc);
