namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record OrderFlowDetailResponse(
    Guid OrderId,
    string ProjectionStatus,
    WriteModelOrderResponse? WriteModel,
    IReadOnlyList<OutboxMessageResponse> OutboxMessages,
    ReadModelOrderSummaryResponse? ReadModel,
    ApiReadModelSnapshotResponse ApiReadModel);
