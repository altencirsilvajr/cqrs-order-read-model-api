namespace CqrsOrderReadModelApi.Application.Orders;

public sealed record OrderProjectionState(
    Guid OrderId,
    int WriteModelVersion,
    DateTime LastEventOccurredAtUtc,
    bool HasPendingMessages);
