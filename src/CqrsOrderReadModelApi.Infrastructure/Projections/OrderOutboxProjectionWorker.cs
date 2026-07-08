using CqrsOrderReadModelApi.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CqrsOrderReadModelApi.Infrastructure.Projections;

public sealed class OrderOutboxProjectionWorker : BackgroundService
{
    private readonly ILogger<OrderOutboxProjectionWorker> _logger;
    private readonly ProjectionOptions _projectionOptions;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public OrderOutboxProjectionWorker(
        ILogger<OrderOutboxProjectionWorker> logger,
        IOptions<ProjectionOptions> projectionOptions,
        IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _projectionOptions = projectionOptions.Value;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IOrderOutboxProjectionProcessor>();
                await processor.ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Order outbox projection worker failed.");
            }

            await Task.Delay(_projectionOptions.PollIntervalMilliseconds, stoppingToken);
        }
    }
}
