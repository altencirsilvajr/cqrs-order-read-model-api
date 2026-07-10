using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CqrsOrderReadModelApi.Infrastructure.Projections;

namespace CqrsOrderReadModelApi.IntegrationTests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly string _databaseRootPath = Path.Combine(
        Path.GetTempPath(),
        "cqrs-order-read-model-api-tests",
        Guid.NewGuid().ToString("N"));

    protected virtual bool EnableBackgroundWorker => false;

    protected virtual int ProjectionPollIntervalMilliseconds => 500;

    protected virtual int ProjectionProcessingDelayMilliseconds => 0;

    public string WriteModelPath => Path.Combine(_databaseRootPath, "write-model.db");

    public string ReadModelPath => Path.Combine(_databaseRootPath, "read-model.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_databaseRootPath);

        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Persistence:WriteModelPath"] = WriteModelPath,
                ["Persistence:ReadModelPath"] = ReadModelPath,
                ["Projection:EnableBackgroundWorker"] = EnableBackgroundWorker.ToString(),
                ["Projection:PollIntervalMilliseconds"] = ProjectionPollIntervalMilliseconds.ToString(),
                ["Projection:ProcessingDelayMilliseconds"] = ProjectionProcessingDelayMilliseconds.ToString()
            });
        });

        if (!EnableBackgroundWorker)
        {
            builder.ConfigureServices(services =>
            {
                var descriptorsToRemove = services
                    .Where(descriptor =>
                        descriptor.ServiceType == typeof(IHostedService)
                        && descriptor.ImplementationType == typeof(OrderOutboxProjectionWorker))
                    .ToArray();

                foreach (var descriptor in descriptorsToRemove)
                {
                    services.Remove(descriptor);
                }
            });
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        if (Directory.Exists(_databaseRootPath))
        {
            TryDeleteDatabaseRoot();
        }
    }

    private void TryDeleteDatabaseRoot()
    {
        try
        {
            Directory.Delete(_databaseRootPath, recursive: true);
        }
        catch (IOException)
        {
            // The test host may still be releasing the SQLite file handle during teardown.
        }
        catch (UnauthorizedAccessException)
        {
            // Leaving a temp folder behind is acceptable for test cleanup fallback.
        }
    }
}
