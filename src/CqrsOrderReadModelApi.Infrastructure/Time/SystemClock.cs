using CqrsOrderReadModelApi.Application.Abstractions;

namespace CqrsOrderReadModelApi.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
