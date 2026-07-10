namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record OrderFlowOverviewResponse(
    DateTime GeneratedAtUtc,
    ProjectionWorkerResponse ProjectionWorker,
    DashboardMetricsResponse Metrics,
    IReadOnlyList<OrderFlowListItemResponse> RecentOrders);
