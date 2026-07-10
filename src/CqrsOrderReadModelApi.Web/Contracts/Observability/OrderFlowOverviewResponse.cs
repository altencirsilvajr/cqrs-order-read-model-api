namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record OrderFlowOverviewResponse(
    DateTime GeneratedAtUtc,
    ProjectionWorkerResponse ProjectionWorker,
    DashboardMetricsResponse Metrics,
    IReadOnlyList<OrderFlowListItemResponse> RecentOrders);
