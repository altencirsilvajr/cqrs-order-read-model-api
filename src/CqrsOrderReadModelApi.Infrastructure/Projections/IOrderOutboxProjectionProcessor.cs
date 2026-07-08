namespace CqrsOrderReadModelApi.Infrastructure.Projections;

public interface IOrderOutboxProjectionProcessor
{
    Task<int> ProcessPendingMessagesAsync(CancellationToken cancellationToken);
}
