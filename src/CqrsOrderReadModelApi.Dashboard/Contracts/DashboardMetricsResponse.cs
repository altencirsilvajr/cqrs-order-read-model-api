namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record DashboardMetricsResponse(
    int TotalOrders,
    int PendingOutboxMessages,
    int ProjectedSummaries);
