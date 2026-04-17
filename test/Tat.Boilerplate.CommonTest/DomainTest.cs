namespace Tat.Boilerplate.CommonTest;

using System;
using System.Collections.Generic;

using Tat.Boilerplate.Common.Domain;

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

    private sealed class TestEntity : Entity<Guid>
    {
        public TestEntity(Guid id)
            : base(id)
        {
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
}
