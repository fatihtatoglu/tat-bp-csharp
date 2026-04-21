namespace Tat.Boilerplate.InfrastructureTest;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Caching;
using Tat.Boilerplate.Application.Idempotency;
using Tat.Boilerplate.Application.Inbox;
using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.Application.Outbox;
using Tat.Boilerplate.Infrastructure.Caching;
using Tat.Boilerplate.Infrastructure.Context;
using Tat.Boilerplate.Infrastructure.Messaging;
using Tat.Boilerplate.Infrastructure.Time;

using Xunit;

public sealed class FoundationAbstractionsTest
{
    [Fact]
    public void SystemClock_ShouldReturnUtcNow()
    {
        var before = DateTime.UtcNow;
        var clock = new SystemClock();

        var now = clock.UtcNow;

        var after = DateTime.UtcNow;

        Assert.InRange(now, before, after);
    }

    [Fact]
    public void DefaultExecutionContext_ShouldStoreContextValues()
    {
        var context = new DefaultExecutionContext("fatih", "correlation-1", "tenant-1");

        Assert.Equal("fatih", context.ActorId);
        Assert.Equal("correlation-1", context.CorrelationId);
        Assert.Equal("tenant-1", context.TenantId);
    }

    [Fact]
    public void DefaultExecutionContext_ShouldUseEmptyOptionalValues_WhenValuesAreNull()
    {
        var context = new DefaultExecutionContext("system", null, null);

        Assert.Equal("system", context.ActorId);
        Assert.Equal(string.Empty, context.CorrelationId);
        Assert.Equal(string.Empty, context.TenantId);
    }

    [Fact]
    public void DefaultExecutionContext_ShouldUseEmptyOptionalValues_WhenValuesAreWhiteSpace()
    {
        var context = new DefaultExecutionContext("system", " ", " ");

        Assert.Equal("system", context.ActorId);
        Assert.Equal(string.Empty, context.CorrelationId);
        Assert.Equal(string.Empty, context.TenantId);
    }

    [Fact]
    public void CacheEntry_ShouldStoreCacheValueAndExpiration()
    {
        var createdOn = DateTime.UtcNow;
        var expiresOn = createdOn.AddMinutes(5);

        var entry = new CacheEntry<string>("users:42", "Fatih", createdOn, expiresOn);

        Assert.Equal("users:42", entry.Key);
        Assert.Equal("Fatih", entry.Value);
        Assert.Equal(createdOn, entry.CreatedOn);
        Assert.Equal(expiresOn, entry.ExpiresOn);
    }

    [Fact]
    public void CacheEntryOptions_ShouldStoreExpirationAndTags()
    {
        var options = new CacheEntryOptions(TimeSpan.FromMinutes(5), new[] { "users", "profiles" });

        Assert.Equal(TimeSpan.FromMinutes(5), options.AbsoluteExpirationRelativeToNow);
        Assert.Equal(new[] { "users", "profiles" }, options.Tags);
    }

    [Fact]
    public void CacheInvalidation_ShouldRequireValue_WhenInvalidatingKey()
    {
        var exception = Assert.Throws<ArgumentException>(() => new CacheInvalidation(CacheInvalidationType.Key));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void CacheInvalidation_ShouldAllowAllWithoutValue()
    {
        var invalidation = new CacheInvalidation(CacheInvalidationType.All, reason: "deployment");

        Assert.Equal(CacheInvalidationType.All, invalidation.Type);
        Assert.Equal(string.Empty, invalidation.Value);
        Assert.Equal("deployment", invalidation.Reason);
    }

    [Fact]
    public void CacheInvalidation_ShouldUseEmptyOptionalValues_WhenTypeIsAllAndValuesAreWhiteSpace()
    {
        var invalidation = new CacheInvalidation(CacheInvalidationType.All, " ", " ");

        Assert.Equal(CacheInvalidationType.All, invalidation.Type);
        Assert.Equal(string.Empty, invalidation.Value);
        Assert.Equal(string.Empty, invalidation.Reason);
    }

    [Fact]
    public async Task NoOpCacheStore_ShouldCompleteSetAndInvalidation()
    {
        var cacheStore = new NoOpCacheStore();
        var options = new CacheEntryOptions(TimeSpan.FromMinutes(5), new[] { "users" });
        var invalidation = new CacheInvalidation(CacheInvalidationType.Tag, "users", "user updated");

        await cacheStore.SetAsync("users:42", "Fatih", options, CancellationToken.None);
        await cacheStore.InvalidateAsync(invalidation, CancellationToken.None);

        var entry = await cacheStore.GetAsync<string>("users:42", CancellationToken.None);

        Assert.Null(entry);
    }

    [Fact]
    public async Task NoOpMessagePublisher_ShouldComplete_WhenMessageIsValid()
    {
        var publisher = new NoOpMessagePublisher();

        await publisher.PublishAsync(new TestMessage(), CancellationToken.None);
    }

    [Fact]
    public void IdempotencyEntry_ShouldStoreStatusAndExpiration()
    {
        var createdOn = DateTime.UtcNow;
        var expiresOn = createdOn.AddMinutes(10);

        var entry = new IdempotencyEntry("command-1", "CreateUser", IdempotencyStatus.Pending, createdOn, expiresOn);

        Assert.Equal("command-1", entry.Key);
        Assert.Equal("CreateUser", entry.Operation);
        Assert.Equal(IdempotencyStatus.Pending, entry.Status);
        Assert.Equal(createdOn, entry.CreatedOn);
        Assert.Equal(expiresOn, entry.ExpiresOn);
    }

    [Fact]
    public void IdempotencyEntry_ShouldThrow_WhenStatusIsNone()
    {
        var exception = Assert.Throws<ArgumentException>(() => new IdempotencyEntry("command-1", "CreateUser", IdempotencyStatus.None, DateTime.UtcNow));

        Assert.Equal("status", exception.ParamName);
    }

    [Fact]
    public void OutboxMessage_ShouldStorePayloadAndHeaders()
    {
        var occurredOn = DateTime.UtcNow;

        var message = new OutboxMessage("UserCreated", "{ \"id\": 42 }", occurredOn, "{ \"trace\": \"1\" }");

        Assert.NotEqual(Guid.Empty, message.Id);
        Assert.Equal("UserCreated", message.Type);
        Assert.Equal("{ \"id\": 42 }", message.Payload);
        Assert.Equal("{ \"trace\": \"1\" }", message.Headers);
        Assert.Equal(occurredOn, message.OccurredOn);
    }

    [Fact]
    public void OutboxMessage_ShouldUseEmptyHeaders_WhenHeadersAreWhiteSpace()
    {
        var message = new OutboxMessage("UserCreated", "{ \"id\": 42 }", DateTime.UtcNow, " ");

        Assert.Equal(string.Empty, message.Headers);
    }

    [Fact]
    public void InboxMessage_ShouldStoreConsumerAndPayload()
    {
        var receivedOn = DateTime.UtcNow;

        var message = new InboxMessage("message-1", "UserProjection", receivedOn, "{ \"id\": 42 }");

        Assert.Equal("message-1", message.MessageId);
        Assert.Equal("UserProjection", message.Consumer);
        Assert.Equal("{ \"id\": 42 }", message.Payload);
        Assert.Equal(receivedOn, message.ReceivedOn);
    }

    [Fact]
    public void InboxMessage_ShouldUseEmptyPayload_WhenPayloadIsWhiteSpace()
    {
        var message = new InboxMessage("message-1", "UserProjection", DateTime.UtcNow, " ");

        Assert.Equal(string.Empty, message.Payload);
    }

    private sealed class TestMessage : Message
    {
        public TestMessage()
            : base(MessageType.Command)
        {
        }
    }
}
