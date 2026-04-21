namespace Tat.Boilerplate.Application.Time;

using System;

public interface IClock
{
    DateTime UtcNow { get; }
}
