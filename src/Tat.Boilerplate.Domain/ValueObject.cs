namespace Tat.Boilerplate.Domain;

using System;
using System.Collections.Generic;
using System.Linq;

using Tat.Boilerplate.SharedKernel;

#pragma warning disable S4035 // DDD base value object intentionally owns equality semantics for all derived value objects.
public abstract class ValueObject : IEquatable<ValueObject>
{
    public static bool operator ==(ValueObject left, ValueObject right)
    {
        return ReferenceEquals(left, null) ? ReferenceEquals(right, null) : left.Equals(right);
    }

    public static bool operator !=(ValueObject left, ValueObject right)
    {
        return !(left == right);
    }

    public override bool Equals(object obj)
    {
        if (obj == null)
        {
            return false;
        }

        var other = obj as ValueObject;
        if (other == null)
        {
            return false;
        }

        return this.Equals(other);
    }

    public bool Equals(ValueObject other)
    {
        if (other == null)
        {
            return false;
        }

        return this.GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        return this.GetEqualityComponents().CombineHashCode();
    }

    protected abstract IEnumerable<object> GetEqualityComponents();
}
#pragma warning restore S4035
