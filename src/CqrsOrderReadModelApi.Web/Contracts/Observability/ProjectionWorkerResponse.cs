namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record ProjectionWorkerResponse(
    bool Enabled,
    int PollIntervalMilliseconds,
    int ProcessingDelayMilliseconds);
