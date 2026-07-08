namespace CqrsOrderReadModelApi.Web.Contracts;

public sealed record PlaceOrderResponse(
    Guid OrderId,
    int OrderVersion,
    DateTime PlacedAtUtc);
