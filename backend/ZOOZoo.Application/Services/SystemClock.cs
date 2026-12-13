using ZOOZoo.Application.Abstractions;

namespace ZOOZoo.Application.Services;

public sealed class SystemClock(TimeProvider timeProvider) : IClock
{
    public DateTime Now => timeProvider.GetLocalNow().LocalDateTime;
}
