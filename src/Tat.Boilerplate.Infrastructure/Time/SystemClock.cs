namespace Tat.Boilerplate.Infrastructure.Time;

using System;

using Tat.Boilerplate.Application.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow
    {
        get
        {
            return DateTime.UtcNow;
        }
    }
}
