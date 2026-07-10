namespace CqrsOrderReadModelApi.Web.Contracts.Observability;

public sealed record OrderFlowDetailResponse(
    Guid OrderId,
    string ProjectionStatus,
    WriteModelOrderResponse? WriteModel,
    IReadOnlyList<OutboxMessageResponse> OutboxMessages,
    ReadModelOrderSummaryResponse? ReadModel,
    ApiReadModelSnapshotResponse ApiReadModel);
