namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record WriteModelOrderResponse(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int Version);
