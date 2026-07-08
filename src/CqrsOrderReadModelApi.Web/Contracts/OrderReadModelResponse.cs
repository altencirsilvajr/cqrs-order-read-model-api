namespace CqrsOrderReadModelApi.Web.Contracts;

public sealed record OrderReadModelResponse(
    string ProjectionStatus,
    Guid OrderId,
    string? CustomerName,
    decimal? TotalAmount,
    string? Currency,
    DateTime? PlacedAtUtc,
    int? ReadModelVersion,
    int? WriteModelVersion,
    DateTime? LastProjectedAtUtc,
    DateTime? LastEventOccurredAtUtc,
    long? ProjectionLagMilliseconds);
