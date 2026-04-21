namespace Tat.Boilerplate.InfrastructureTest;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Eventing;
using Tat.Boilerplate.Domain;
using Tat.Boilerplate.Infrastructure.Eventing;

using Xunit;

public sealed class EventPublisherTest
{
    [Fact]
    public void Constructor_ShouldThrow_WhenServiceProviderIsNull()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new EventPublisher(null));

        Assert.Equal("serviceProvider", exception.ParamName);
    }

    [Fact]
    public async Task PublishAsync_ShouldThrow_WhenEventIsNull()
    {
        var publisher = new EventPublisher(new StubServiceProvider());

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => publisher.PublishAsync(null, CancellationToken.None));

        Assert.Equal("event", exception.ParamName);
    }

    [Fact]
    public async Task PublishAsync_ShouldThrow_WhenCancellationRequested()
    {
        var publisher = new EventPublisher(new StubServiceProvider());
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => publisher.PublishAsync(new TestEvent("created"), source.Token));
    }

    [Fact]
    public async Task EventPublisher_ShouldCallHandlersRegisteredForEventType()
    {
        var handler = new TestEventHandler();
        var serviceProvider = new StubServiceProvider(
            typeof(IEnumerable<IEventHandler<TestEvent>>),
            new IEventHandler<TestEvent>[] { handler });
        var publisher = new EventPublisher(serviceProvider);
        var @event = new TestEvent("created");

        await publisher.PublishAsync(@event, CancellationToken.None);

        Assert.Single(handler.HandledEvents);
        Assert.Same(@event, handler.HandledEvents[0]);
    }

    [Fact]
    public async Task EventPublisher_ShouldComplete_WhenNoHandlersRegistered()
    {
        var publisher = new EventPublisher(new StubServiceProvider());

        await publisher.PublishAsync(new TestEvent("created"), CancellationToken.None);
    }

    [Fact]
    public async Task EventPublisher_ShouldPropagateHandlerFailure()
    {
        var expectedException = new InvalidOperationException("handler failed");
        var handler = new FailingEventHandler(expectedException);
        var serviceProvider = new StubServiceProvider(
            typeof(IEnumerable<IEventHandler<TestEvent>>),
            new IEventHandler<TestEvent>[] { handler });
        var publisher = new EventPublisher(serviceProvider);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => publisher.PublishAsync(new TestEvent("created"), CancellationToken.None));

        Assert.Same(expectedException, exception);
    }

    private sealed class TestEvent : Event
    {
        public TestEvent(string name)
        {
            this.Name = name;
        }

        public string Name { get; }
    }

    private sealed class TestEventHandler : IEventHandler<TestEvent>
    {
        public List<TestEvent> HandledEvents { get; } = new List<TestEvent>();

        public Task HandleAsync(TestEvent @event, CancellationToken cancellationToken)
        {
            this.HandledEvents.Add(@event);

            return Task.CompletedTask;
        }
    }

    private sealed class FailingEventHandler : IEventHandler<TestEvent>
    {
        private readonly Exception exception;

        public FailingEventHandler(Exception exception)
        {
            this.exception = exception;
        }

        public Task HandleAsync(TestEvent @event, CancellationToken cancellationToken)
        {
            throw this.exception;
        }
    }

    private sealed class StubServiceProvider : IServiceProvider
    {
        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public StubServiceProvider()
        {
        }

        public StubServiceProvider(Type serviceType, object service)
        {
            this.services.Add(serviceType, service);
        }

        public object GetService(Type serviceType)
        {
            if (this.services.TryGetValue(serviceType, out var service))
            {
                return service;
            }

            return null;
        }
    }
}
