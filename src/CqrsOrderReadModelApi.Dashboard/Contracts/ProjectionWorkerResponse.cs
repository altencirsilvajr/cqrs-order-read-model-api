namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record ProjectionWorkerResponse(
    bool Enabled,
    int PollIntervalMilliseconds,
    int ProcessingDelayMilliseconds);
