namespace Tat.Boilerplate.Application.Idempotency;

using System;
using System.Threading;
using System.Threading.Tasks;

public interface IIdempotencyStore
{
    Task<IdempotencyEntry> GetAsync(string key, CancellationToken cancellationToken);

    Task<bool> TryAcquireAsync(string key, string operation, TimeSpan? expiration, CancellationToken cancellationToken);

    Task MarkCompletedAsync(string key, CancellationToken cancellationToken);

    Task MarkFailedAsync(string key, string reason, CancellationToken cancellationToken);

    Task ReleaseAsync(string key, CancellationToken cancellationToken);
}
