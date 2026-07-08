namespace CqrsOrderReadModelApi.IntegrationTests;

public sealed class WorkerEnabledWebApplicationFactory : TestWebApplicationFactory
{
    protected override bool EnableBackgroundWorker => true;

    protected override int ProjectionPollIntervalMilliseconds => 25;
}
