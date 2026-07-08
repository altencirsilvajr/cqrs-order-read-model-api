namespace CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;

public sealed record GetOrderReadModelResult(
    OrderReadProjectionStatus ProjectionStatus,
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
