namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record WriteModelOrderResponse(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int Version);
