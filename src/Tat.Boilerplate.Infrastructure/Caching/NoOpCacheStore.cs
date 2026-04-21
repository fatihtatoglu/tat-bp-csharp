namespace Tat.Boilerplate.Infrastructure.Caching;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Caching;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class NoOpCacheStore : ICacheStore
{
    public Task<CacheEntry<TValue>> GetAsync<TValue>(string key, CancellationToken cancellationToken)
    {
        key.ThrowIfNullOrWhiteSpace(nameof(key));
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<CacheEntry<TValue>>(null);
    }

    public Task SetAsync<TValue>(string key, TValue value, CacheEntryOptions options, CancellationToken cancellationToken)
    {
        key.ThrowIfNullOrWhiteSpace(nameof(key));
        options.ThrowIfNull(nameof(options));
        cancellationToken.ThrowIfCancellationRequested();

        return Task.CompletedTask;
    }

    public Task InvalidateAsync(CacheInvalidation invalidation, CancellationToken cancellationToken)
    {
        invalidation.ThrowIfNull(nameof(invalidation));
        cancellationToken.ThrowIfCancellationRequested();

        return Task.CompletedTask;
    }
}
