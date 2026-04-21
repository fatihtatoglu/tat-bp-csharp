namespace Tat.Boilerplate.Application.Caching;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class CacheInvalidation
{
    public CacheInvalidation(CacheInvalidationType type, string value = "", string reason = "")
    {
        type.ThrowIfEqualTo(CacheInvalidationType.None, nameof(type));

        if (string.IsNullOrWhiteSpace(value))
        {
            value = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            reason = string.Empty;
        }

        if (type != CacheInvalidationType.All && value.Length == 0)
        {
            throw new ArgumentException("Cache invalidation value is required.", nameof(value));
        }

        this.Type = type;
        this.Value = value;
        this.Reason = reason;
    }

    public CacheInvalidationType Type { get; }

    public string Value { get; }

    public string Reason { get; }
}
