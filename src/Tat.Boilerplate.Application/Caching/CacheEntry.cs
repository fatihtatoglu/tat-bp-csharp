namespace Tat.Boilerplate.Application.Caching;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class CacheEntry<TValue>
{
    public CacheEntry(string key, TValue value, DateTime createdOn, DateTime? expiresOn = null)
    {
        key.ThrowIfNullOrWhiteSpace(nameof(key));
        createdOn.ThrowIfDefault(nameof(createdOn));

        if (expiresOn.HasValue && expiresOn.Value < createdOn)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresOn), expiresOn, "Expiration cannot be earlier than creation time.");
        }

        this.Key = key;
        this.Value = value;
        this.CreatedOn = createdOn;
        this.ExpiresOn = expiresOn;
    }

    public string Key { get; }

    public TValue Value { get; }

    public DateTime CreatedOn { get; }

    public DateTime? ExpiresOn { get; }
}
