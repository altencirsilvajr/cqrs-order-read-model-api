namespace CqrsOrderReadModelApi.Infrastructure.Persistence;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    private OutboxMessage(
        Guid id,
        Guid aggregateId,
        int aggregateVersion,
        string type,
        DateTime occurredAtUtc,
        string payload)
    {
        Id = id;
        AggregateId = aggregateId;
        AggregateVersion = aggregateVersion;
        Type = type;
        OccurredAtUtc = occurredAtUtc;
        Payload = payload;
    }

    public Guid Id { get; private set; }

    public Guid AggregateId { get; private set; }

    public int AggregateVersion { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTime? ProcessedAtUtc { get; private set; }

    public static OutboxMessage Create(
        Guid aggregateId,
        int aggregateVersion,
        string type,
        DateTime occurredAtUtc,
        string payload)
    {
        return new OutboxMessage(
            Guid.NewGuid(),
            aggregateId,
            aggregateVersion,
            type,
            occurredAtUtc,
            payload);
    }

    public void MarkProcessed(DateTime processedAtUtc)
    {
        ProcessedAtUtc = processedAtUtc;
    }
}
