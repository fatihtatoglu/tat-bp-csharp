namespace Tat.Boilerplate.Application.Caching;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed class CacheEntryOptions
{
    public CacheEntryOptions(TimeSpan? absoluteExpirationRelativeToNow = null, IEnumerable<string> tags = null)
    {
        if (absoluteExpirationRelativeToNow.HasValue && absoluteExpirationRelativeToNow.Value <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(absoluteExpirationRelativeToNow), absoluteExpirationRelativeToNow, "Expiration must be greater than zero.");
        }

        if (tags == null)
        {
            tags = Enumerable.Empty<string>();
        }

        this.AbsoluteExpirationRelativeToNow = absoluteExpirationRelativeToNow;
        this.Tags = tags.ToArray();
    }

    public TimeSpan? AbsoluteExpirationRelativeToNow { get; }

    public IReadOnlyCollection<string> Tags { get; }
}
