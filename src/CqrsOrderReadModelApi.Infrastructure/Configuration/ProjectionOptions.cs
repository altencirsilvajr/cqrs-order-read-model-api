namespace CqrsOrderReadModelApi.Infrastructure.Configuration;

public sealed class ProjectionOptions
{
    public const string SectionName = "Projection";

    public bool EnableBackgroundWorker { get; set; } = true;

    public int BatchSize { get; set; } = 20;

    public int PollIntervalMilliseconds { get; set; } = 500;

    public int ProcessingDelayMilliseconds { get; set; }
}
