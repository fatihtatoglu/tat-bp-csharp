namespace Tat.Boilerplate.DomainTest;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Domain;
using Tat.Boilerplate.SharedKernel;

using Xunit;

public sealed class DomainTest
{
    [Fact]
    public void Entity_ShouldSetIdAndTimestamps_WhenCreated()
    {
        var before = DateTime.UtcNow;
        var entity = new TestEntity(Guid.NewGuid());
        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.InRange(entity.CreatedOn, before, after);
        Assert.InRange(entity.ModifiedOn, before, after);
    }

    [Fact]
    public void Entity_ShouldCollectAndClearDomainEvents()
    {
        var entity = new TestEntity(Guid.NewGuid());
        var domainEvent = new TestDomainEvent("created");

        entity.Mark(domainEvent);

        Assert.Single(entity.DomainEvents);
        Assert.Contains(domainEvent, entity.DomainEvents);

        entity.ClearDomainEvents();

        Assert.Empty(entity.DomainEvents);
    }

    [Fact]
    public void Entity_ShouldBeEqual_WhenTypeAndIdMatch()
    {
        var id = Guid.NewGuid();
        var left = new TestEntity(id);
        var right = new TestEntity(id);

        Assert.True(left.Equals(right));
        Assert.True(left == right);
        Assert.False(left != right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Entity_ShouldNotBeEqual_WhenTypeDiffers()
    {
        var id = Guid.NewGuid();
        var left = new TestEntity(id);
        var right = new OtherTestEntity(id);

        Assert.False(left.Equals(right));
        Assert.False(left == right);
        Assert.True(left != right);
    }

    [Fact]
    public void Entity_ShouldNotBeEqual_WhenIdIsDefault()
    {
        var left = new TestEntity(Guid.Empty);
        var right = new TestEntity(Guid.Empty);

        Assert.False(left.Equals(right));
    }

    [Fact]
    public void Entity_Operators_ShouldHandleNullValues()
    {
        TestEntity left = null;
        TestEntity right = null;
        var entity = new TestEntity(Guid.NewGuid());

        Assert.True(left == right);
        Assert.False(left != right);
        Assert.False(left == entity);
        Assert.True(left != entity);
    }

    [Fact]
    public void ValueObject_ShouldBeEqual_WhenEqualityComponentsMatch()
    {
        var left = new TestValueObject("Tat", 7);
        var right = new TestValueObject("Tat", 7);

        Assert.True(left.Equals(right));
        Assert.True(left == right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ValueObject_ShouldNotBeEqual_WhenEqualityComponentsDiffer()
    {
        var left = new TestValueObject("Tat", 7);
        var right = new TestValueObject("Tat", 8);

        Assert.False(left.Equals(right));
        Assert.False(left == right);
        Assert.True(left != right);
    }

    [Fact]
    public void ValueObject_ShouldNotBeEqual_ToNullOrDifferentObjectType()
    {
        var valueObject = new TestValueObject("Tat", 7);

        Assert.False(valueObject.Equals(null));
        Assert.False(valueObject.Equals("Tat"));
    }

    [Fact]
    public void Event_ShouldInitialize()
    {
        var domainEvent = new TestDomainEvent("created");

        Assert.Equal("created", domainEvent.Name);
    }

    [Fact]
    public async Task DomainPolicy_ShouldReturnResultFromCoreCheck()
    {
        var policy = new TestDomainPolicy(context => Task.FromResult(Result.Success()));

        var result = await policy.EvaluateAsync("context", CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task DomainPolicy_ShouldThrow_WhenContextIsNull()
    {
        var policy = new TestDomainPolicy(context => Task.FromResult(Result.Success()));

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => policy.EvaluateAsync(null, CancellationToken.None));

        Assert.Equal("context", exception.ParamName);
    }

    private sealed class TestEntity : Entity<Guid>
    {
        public TestEntity(Guid id)
            : base(id)
        {
        }

        public void Mark(Event domainEvent)
        {
            this.RaiseDomainEvent(domainEvent);
        }
    }

    private sealed class OtherTestEntity : Entity<Guid>
    {
        public OtherTestEntity(Guid id)
            : base(id)
        {
        }
    }

    private sealed class TestValueObject : ValueObject
    {
        public TestValueObject(string name, int version)
        {
            this.Name = name;
            this.Version = version;
        }

        public string Name { get; }

        public int Version { get; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return this.Name;
            yield return this.Version;
        }
    }

    private sealed class TestDomainEvent : Event
    {
        public TestDomainEvent(string name)
        {
            this.Name = name;
        }

        public string Name { get; }
    }

    private sealed class TestDomainPolicy : Policy<string>
    {
        private readonly Func<string, Task<Result>> checkAsync;

        public TestDomainPolicy(Func<string, Task<Result>> checkAsync)
        {
            this.checkAsync = checkAsync;
        }

        protected override Task<Result> CheckCoreAsync(string context, CancellationToken cancellationToken)
        {
            return this.checkAsync(context);
        }
    }
}
