namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record OrderFlowListItemResponse(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int WriteModelVersion,
    int? ReadModelVersion,
    string ProjectionStatus,
    long? ProjectionLagMilliseconds,
    bool OutboxProcessed,
    DateTime? OutboxOccurredAtUtc,
    DateTime? OutboxProcessedAtUtc,
    DateTime? LastProjectedAtUtc);
