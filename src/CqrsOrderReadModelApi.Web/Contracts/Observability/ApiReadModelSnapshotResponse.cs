namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record ApiReadModelSnapshotResponse(
    string ProjectionStatus,
    int? ReadModelVersion,
    int? WriteModelVersion,
    long? ProjectionLagMilliseconds,
    DateTime? LastProjectedAtUtc,
    DateTime? LastEventOccurredAtUtc);
