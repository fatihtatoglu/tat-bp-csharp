namespace Tat.Boilerplate.Common.Domain;

using System;
using System.Collections.Generic;

public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : IEquatable<TId>
{
    protected Entity(TId id)
    {
        this.CreatedOn = DateTime.UtcNow;
        this.ModifiedOn = DateTime.UtcNow;

        this.Id = id;
    }

    public TId Id { get; }

    public DateTime CreatedOn { get; protected set; }

    public DateTime ModifiedOn { get; protected set; }

    public static bool operator ==(Entity<TId> left, Entity<TId> right)
    {
        return left is null ? right is null : left.Equals(right);
    }

    public static bool operator !=(Entity<TId> left, Entity<TId> right)
    {
        return !(left == right);
    }

    public bool Equals(Entity<TId> other)
    {
        if (other == null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (this.GetType() != other.GetType())
        {
            return false;
        }

        if (EqualityComparer<TId>.Default.Equals(this.Id, default(TId)) || EqualityComparer<TId>.Default.Equals(other.Id, default(TId)))
        {
            return false;
        }

        return this.Id.Equals(other.Id);
    }

    public override bool Equals(object obj)
    {
        return this.Equals(obj as Entity<TId>);
    }

    public override int GetHashCode()
    {
        return this.Id.GetHashCode();
    }
}