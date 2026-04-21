namespace Tat.Boilerplate.Infrastructure.Eventing;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Domain;

internal sealed class EventHandlerDescriptor
{
    public EventHandlerDescriptor(Type enumerableHandlerType, Func<object, Event, CancellationToken, Task> handleAsync)
    {
        this.EnumerableHandlerType = enumerableHandlerType;
        this.HandleAsync = handleAsync;
    }

    public Type EnumerableHandlerType { get; }

    public Func<object, Event, CancellationToken, Task> HandleAsync { get; }
}
