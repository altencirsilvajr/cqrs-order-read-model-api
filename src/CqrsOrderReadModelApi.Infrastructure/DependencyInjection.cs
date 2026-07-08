using CqrsOrderReadModelApi.Application.Abstractions;
using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;
using CqrsOrderReadModelApi.Application.Orders.PlaceOrder;
using CqrsOrderReadModelApi.Infrastructure.Configuration;
using CqrsOrderReadModelApi.Infrastructure.Orders;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using CqrsOrderReadModelApi.Infrastructure.Projections;
using CqrsOrderReadModelApi.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CqrsOrderReadModelApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderReadModelApiInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<PersistenceOptions>()
            .Bind(configuration.GetSection(PersistenceOptions.SectionName));

        services
            .AddOptions<ProjectionOptions>()
            .Bind(configuration.GetSection(ProjectionOptions.SectionName));

        var projectionOptions = configuration
            .GetSection(ProjectionOptions.SectionName)
            .Get<ProjectionOptions>()
            ?? new ProjectionOptions();

        services.AddDbContext<OrdersWriteDbContext>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider
                .GetRequiredService<IOptions<PersistenceOptions>>()
                .Value;

            var writeModelPath = ResolvePath(
                serviceProvider.GetRequiredService<IHostEnvironment>().ContentRootPath,
                persistenceOptions.WriteModelPath);

            EnsureParentDirectory(writeModelPath);
            options.UseSqlite($"Data Source={writeModelPath}");
        });

        services.AddDbContext<OrdersReadDbContext>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider
                .GetRequiredService<IOptions<PersistenceOptions>>()
                .Value;

            var readModelPath = ResolvePath(
                serviceProvider.GetRequiredService<IHostEnvironment>().ContentRootPath,
                persistenceOptions.ReadModelPath);

            EnsureParentDirectory(readModelPath);
            options.UseSqlite($"Data Source={readModelPath}");
        });

        services.AddScoped<IOrderOutboxProjectionProcessor, OrderOutboxProjectionProcessor>();
        services.AddScoped<IOrderEventOutbox, EfCoreOrderEventOutbox>();
        services.AddScoped<IOrderProjectionStatusReader, EfCoreOrderProjectionStatusReader>();
        services.AddScoped<IOrderSummaryReader, EfCoreOrderSummaryReader>();
        services.AddScoped<IOrderWriteRepository, EfCoreOrderWriteRepository>();
        services.AddScoped<IGetOrderReadModelUseCase, GetOrderReadModelUseCase>();
        services.AddScoped<IWriteModelUnitOfWork, EfCoreWriteModelUnitOfWork>();
        services.AddScoped<IPlaceOrderUseCase, PlaceOrderUseCase>();
        services.AddSingleton<IClock, SystemClock>();

        if (projectionOptions.EnableBackgroundWorker)
        {
            services.AddHostedService<OrderOutboxProjectionWorker>();
        }

        return services;
    }

    private static string ResolvePath(string contentRootPath, string configuredPath)
    {
        if (Path.IsPathRooted(configuredPath))
        {
            return configuredPath;
        }

        return Path.GetFullPath(Path.Combine(contentRootPath, configuredPath));
    }

    private static void EnsureParentDirectory(string databasePath)
    {
        var directoryPath = Path.GetDirectoryName(databasePath);
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            return;
        }

        Directory.CreateDirectory(directoryPath);
    }
}
