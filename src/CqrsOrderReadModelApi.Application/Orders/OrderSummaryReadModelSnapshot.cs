namespace CqrsOrderReadModelApi.Application.Orders;

public sealed record OrderSummaryReadModelSnapshot(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int LastProjectedVersion,
    DateTime LastProjectedAtUtc);
