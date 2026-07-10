namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record OutboxMessageResponse(
    Guid Id,
    string EventType,
    int AggregateVersion,
    DateTime OccurredAtUtc,
    DateTime? ProcessedAtUtc,
    bool IsPending);
