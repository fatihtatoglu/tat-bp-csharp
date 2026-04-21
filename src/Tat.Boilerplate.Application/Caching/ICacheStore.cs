namespace Tat.Boilerplate.Application.Caching;

using System.Threading;
using System.Threading.Tasks;

public interface ICacheStore
{
    Task<CacheEntry<TValue>> GetAsync<TValue>(string key, CancellationToken cancellationToken);

    Task SetAsync<TValue>(string key, TValue value, CacheEntryOptions options, CancellationToken cancellationToken);

    Task InvalidateAsync(CacheInvalidation invalidation, CancellationToken cancellationToken);
}
