namespace Tat.Boilerplate.Infrastructure.Eventing;

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Eventing;
using Tat.Boilerplate.Domain;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class EventPublisher : IEventPublisher
{
    private readonly ConcurrentDictionary<Type, EventHandlerDescriptor> handlerDescriptors;

    private readonly IServiceProvider serviceProvider;

    public EventPublisher(IServiceProvider serviceProvider)
    {
        serviceProvider.ThrowIfNull(nameof(serviceProvider));

        this.serviceProvider = serviceProvider;

        this.handlerDescriptors = new ConcurrentDictionary<Type, EventHandlerDescriptor>();
    }

    public async Task PublishAsync(Event @event, CancellationToken cancellationToken)
    {
        @event.ThrowIfNull(nameof(@event));
        cancellationToken.ThrowIfCancellationRequested();

        var descriptor = this.handlerDescriptors.GetOrAdd(@event.GetType(), CreateHandlerDescriptor);
        var handlers = this.GetHandlers(descriptor);
        foreach (var handler in handlers)
        {
            await descriptor.HandleAsync(handler, @event, cancellationToken);
        }
    }

    private static EventHandlerDescriptor CreateHandlerDescriptor(Type eventType)
    {
        var handlerType = typeof(IEventHandler<>).MakeGenericType(eventType);
        var enumerableHandlerType = typeof(IEnumerable<>).MakeGenericType(handlerType);
        var handleMethod = handlerType.GetMethod(nameof(IEventHandler<Event>.HandleAsync));

        if (handleMethod == null)
        {
            throw new InvalidOperationException($"Event handler must implement {handlerType.FullName}.");
        }

        var handlerParameter = Expression.Parameter(typeof(object), "handler");
        var eventParameter = Expression.Parameter(typeof(Event), "event");
        var cancellationTokenParameter = Expression.Parameter(typeof(CancellationToken), "cancellationToken");
        var handler = Expression.Convert(handlerParameter, handlerType);
        var @event = Expression.Convert(eventParameter, eventType);
        var call = Expression.Call(handler, handleMethod, @event, cancellationTokenParameter);
        var handleAsync = Expression
            .Lambda<Func<object, Event, CancellationToken, Task>>(call, handlerParameter, eventParameter, cancellationTokenParameter)
            .Compile();

        return new EventHandlerDescriptor(enumerableHandlerType, handleAsync);
    }

    private IEnumerable<object> GetHandlers(EventHandlerDescriptor descriptor)
    {
        var handlers = this.serviceProvider.GetService(descriptor.EnumerableHandlerType);

        var enumerableHandlers = handlers as IEnumerable;
        if (enumerableHandlers == null)
        {
            return Enumerable.Empty<object>();
        }

        return enumerableHandlers.Cast<object>();
    }
}
