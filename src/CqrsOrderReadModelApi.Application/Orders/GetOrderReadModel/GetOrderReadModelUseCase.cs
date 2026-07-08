using CqrsOrderReadModelApi.Application.Abstractions;

namespace CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;

public sealed class GetOrderReadModelUseCase : IGetOrderReadModelUseCase
{
    private readonly IClock _clock;
    private readonly IOrderProjectionStatusReader _orderProjectionStatusReader;
    private readonly IOrderSummaryReader _orderSummaryReader;

    public GetOrderReadModelUseCase(
        IClock clock,
        IOrderProjectionStatusReader orderProjectionStatusReader,
        IOrderSummaryReader orderSummaryReader)
    {
        _clock = clock;
        _orderProjectionStatusReader = orderProjectionStatusReader;
        _orderSummaryReader = orderSummaryReader;
    }

    public async Task<GetOrderReadModelResult> ExecuteAsync(
        GetOrderReadModelQuery query,
        CancellationToken cancellationToken)
    {
        var summary = await _orderSummaryReader.GetByOrderIdAsync(query.OrderId, cancellationToken);
        var projectionState = await _orderProjectionStatusReader.GetByOrderIdAsync(query.OrderId, cancellationToken);

        if (summary is null && projectionState is null)
        {
            return new GetOrderReadModelResult(
                OrderReadProjectionStatus.NotFound,
                query.OrderId,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null);
        }

        if (summary is null && projectionState is not null)
        {
            return new GetOrderReadModelResult(
                OrderReadProjectionStatus.Pending,
                query.OrderId,
                null,
                null,
                null,
                null,
                null,
                projectionState.WriteModelVersion,
                null,
                projectionState.LastEventOccurredAtUtc,
                CalculateLagMilliseconds(projectionState.LastEventOccurredAtUtc));
        }

        var writeModelVersion = projectionState?.WriteModelVersion ?? summary!.LastProjectedVersion;
        var lastEventOccurredAtUtc = projectionState?.LastEventOccurredAtUtc ?? summary!.PlacedAtUtc;
        var hasLag = projectionState is not null
            && (projectionState.HasPendingMessages || summary!.LastProjectedVersion < projectionState.WriteModelVersion);

        return new GetOrderReadModelResult(
            hasLag ? OrderReadProjectionStatus.Stale : OrderReadProjectionStatus.Projected,
            summary!.OrderId,
            summary.CustomerName,
            summary.TotalAmount,
            summary.Currency,
            summary.PlacedAtUtc,
            summary.LastProjectedVersion,
            writeModelVersion,
            summary.LastProjectedAtUtc,
            lastEventOccurredAtUtc,
            hasLag ? CalculateLagMilliseconds(lastEventOccurredAtUtc) : 0);
    }

    private long CalculateLagMilliseconds(DateTime occurredAtUtc)
    {
        return Math.Max(
            0,
            (long)(_clock.UtcNow - occurredAtUtc).TotalMilliseconds);
    }
}
