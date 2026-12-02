using OrderFlow.Application.Abstractions;

namespace OrderFlow.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}
