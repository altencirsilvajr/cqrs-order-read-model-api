namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record ApiReadModelSnapshotResponse(
    string ProjectionStatus,
    int? ReadModelVersion,
    int? WriteModelVersion,
    long? ProjectionLagMilliseconds,
    DateTime? LastProjectedAtUtc,
    DateTime? LastEventOccurredAtUtc);
