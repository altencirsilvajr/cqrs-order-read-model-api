namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record ReadModelOrderSummaryResponse(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int LastProjectedVersion,
    DateTime LastProjectedAtUtc);
