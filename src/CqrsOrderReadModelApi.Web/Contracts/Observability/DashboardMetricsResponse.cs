namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record DashboardMetricsResponse(
    int TotalOrders,
    int PendingOutboxMessages,
    int ProjectedSummaries);
