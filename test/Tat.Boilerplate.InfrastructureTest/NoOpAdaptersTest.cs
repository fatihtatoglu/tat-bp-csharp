namespace Tat.Boilerplate.InfrastructureTest;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Auditing;
using Tat.Boilerplate.Application.Caching;
using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.Infrastructure.Auditing;
using Tat.Boilerplate.Infrastructure.Caching;
using Tat.Boilerplate.Infrastructure.Messaging;

using Xunit;

public sealed class NoOpAdaptersTest
{
    [Fact]
    public async Task NoOpAuditWriter_ShouldThrow_WhenCancellationRequested()
    {
        var writer = new NoOpAuditWriter();
        var entry = new AuditEntry("system", AuditActions.Created, "User", "42");
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => writer.WriteAsync(entry, source.Token));
    }

    [Fact]
    public async Task NoOpCacheStore_GetAsync_ShouldThrow_WhenKeyIsInvalid()
    {
        var cacheStore = new NoOpCacheStore();

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => cacheStore.GetAsync<string>(" ", CancellationToken.None));

        Assert.Equal("key", exception.ParamName);
    }

    [Fact]
    public async Task NoOpCacheStore_SetAsync_ShouldThrow_WhenOptionsAreNull()
    {
        var cacheStore = new NoOpCacheStore();

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => cacheStore.SetAsync("users:1", "value", null, CancellationToken.None));

        Assert.Equal("options", exception.ParamName);
    }

    [Fact]
    public async Task NoOpCacheStore_InvalidateAsync_ShouldThrow_WhenInvalidationIsNull()
    {
        var cacheStore = new NoOpCacheStore();

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => cacheStore.InvalidateAsync(null, CancellationToken.None));

        Assert.Equal("invalidation", exception.ParamName);
    }

    [Fact]
    public async Task NoOpCacheStore_ShouldThrow_WhenCancellationRequested()
    {
        var cacheStore = new NoOpCacheStore();
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => cacheStore.GetAsync<string>("users:1", source.Token));
    }

    [Fact]
    public async Task NoOpMessagePublisher_ShouldThrow_WhenMessageIsNull()
    {
        var publisher = new NoOpMessagePublisher();

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => publisher.PublishAsync<TestMessage>(null, CancellationToken.None));

        Assert.Equal("message", exception.ParamName);
    }

    [Fact]
    public async Task NoOpMessagePublisher_ShouldThrow_WhenCancellationRequested()
    {
        var publisher = new NoOpMessagePublisher();
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => publisher.PublishAsync(new TestMessage(), source.Token));
    }

    private sealed class TestMessage : Message
    {
        public TestMessage()
            : base(MessageType.Command)
        {
        }
    }
}
