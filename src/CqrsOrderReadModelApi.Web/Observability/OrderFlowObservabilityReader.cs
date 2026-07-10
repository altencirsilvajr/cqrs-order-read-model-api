using CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;
using CqrsOrderReadModelApi.Infrastructure.Configuration;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using CqrsOrderReadModelApi.Web.Contracts.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CqrsOrderReadModelApi.Web.Observability;

public sealed class OrderFlowObservabilityReader
{
    private readonly IGetOrderReadModelUseCase _getOrderReadModelUseCase;
    private readonly ProjectionOptions _projectionOptions;
    private readonly OrdersReadDbContext _readDbContext;
    private readonly OrdersWriteDbContext _writeDbContext;

    public OrderFlowObservabilityReader(
        IGetOrderReadModelUseCase getOrderReadModelUseCase,
        IOptions<ProjectionOptions> projectionOptions,
        OrdersReadDbContext readDbContext,
        OrdersWriteDbContext writeDbContext)
    {
        _getOrderReadModelUseCase = getOrderReadModelUseCase;
        _projectionOptions = projectionOptions.Value;
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
    }

    public async Task<OrderFlowOverviewResponse> GetOverviewAsync(int take, CancellationToken cancellationToken)
    {
        var normalizedTake = Math.Clamp(take, 1, 25);

        var orders = await _writeDbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.PlacedAtUtc)
            .Take(normalizedTake)
            .ToListAsync(cancellationToken);

        var orderIds = orders
            .Select(order => order.Id)
            .ToArray();

        var readModels = await _readDbContext.OrderSummaries
            .AsNoTracking()
            .Where(summary => orderIds.Contains(summary.OrderId))
            .ToDictionaryAsync(summary => summary.OrderId, cancellationToken);

        var latestOutboxMessages = await _writeDbContext.OutboxMessages
            .AsNoTracking()
            .Where(message => orderIds.Contains(message.AggregateId))
            .GroupBy(message => message.AggregateId)
            .Select(group => group
                .OrderByDescending(message => message.OccurredAtUtc)
                .First())
            .ToDictionaryAsync(message => message.AggregateId, cancellationToken);

        var recentOrders = new List<OrderFlowListItemResponse>(orders.Count);

        foreach (var order in orders)
        {
            var queryResult = await _getOrderReadModelUseCase.ExecuteAsync(
                new GetOrderReadModelQuery(order.Id),
                cancellationToken);

            latestOutboxMessages.TryGetValue(order.Id, out var outboxMessage);
            readModels.TryGetValue(order.Id, out var readModel);

            recentOrders.Add(new OrderFlowListItemResponse(
                order.Id,
                order.CustomerName,
                order.TotalAmount,
                order.Currency,
                order.PlacedAtUtc,
                order.Version,
                readModel?.LastProjectedVersion,
                queryResult.ProjectionStatus.ToString(),
                queryResult.ProjectionLagMilliseconds,
                outboxMessage?.ProcessedAtUtc is not null,
                outboxMessage?.OccurredAtUtc,
                outboxMessage?.ProcessedAtUtc,
                readModel?.LastProjectedAtUtc));
        }

        return new OrderFlowOverviewResponse(
            DateTime.UtcNow,
            new ProjectionWorkerResponse(
                _projectionOptions.EnableBackgroundWorker,
                _projectionOptions.PollIntervalMilliseconds,
                _projectionOptions.ProcessingDelayMilliseconds),
            new DashboardMetricsResponse(
                await _writeDbContext.Orders.CountAsync(cancellationToken),
                await _writeDbContext.OutboxMessages.CountAsync(
                    message => message.ProcessedAtUtc == null,
                    cancellationToken),
                await _readDbContext.OrderSummaries.CountAsync(cancellationToken)),
            recentOrders);
    }

    public async Task<OrderFlowDetailResponse?> GetOrderFlowAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _writeDbContext.Orders
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.Id == orderId, cancellationToken);

        if (order is null)
        {
            return null;
        }

        var outboxMessages = await _writeDbContext.OutboxMessages
            .AsNoTracking()
            .Where(message => message.AggregateId == orderId)
            .OrderBy(message => message.OccurredAtUtc)
            .ToListAsync(cancellationToken);

        var readModel = await _readDbContext.OrderSummaries
            .AsNoTracking()
            .SingleOrDefaultAsync(summary => summary.OrderId == orderId, cancellationToken);

        var queryResult = await _getOrderReadModelUseCase.ExecuteAsync(
            new GetOrderReadModelQuery(orderId),
            cancellationToken);

        return new OrderFlowDetailResponse(
            orderId,
            queryResult.ProjectionStatus.ToString(),
            new WriteModelOrderResponse(
                order.Id,
                order.CustomerName,
                order.TotalAmount,
                order.Currency,
                order.PlacedAtUtc,
                order.Version),
            outboxMessages
                .Select(message => new OutboxMessageResponse(
                    message.Id,
                    message.Type,
                    message.AggregateVersion,
                    message.OccurredAtUtc,
                    message.ProcessedAtUtc,
                    message.ProcessedAtUtc is null))
                .ToArray(),
            readModel is null
                ? null
                : new ReadModelOrderSummaryResponse(
                    readModel.OrderId,
                    readModel.CustomerName,
                    readModel.TotalAmount,
                    readModel.Currency,
                    readModel.PlacedAtUtc,
                    readModel.LastProjectedVersion,
                    readModel.LastProjectedAtUtc),
            new ApiReadModelSnapshotResponse(
                queryResult.ProjectionStatus.ToString(),
                queryResult.ReadModelVersion,
                queryResult.WriteModelVersion,
                queryResult.ProjectionLagMilliseconds,
                queryResult.LastProjectedAtUtc,
                queryResult.LastEventOccurredAtUtc));
    }
}
