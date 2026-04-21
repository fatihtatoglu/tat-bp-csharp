namespace Tat.Boilerplate.Application.Inbox;

using System.Threading;
using System.Threading.Tasks;

public interface IInboxStore
{
    Task<bool> ExistsAsync(string messageId, string consumer, CancellationToken cancellationToken);

    Task AddAsync(InboxMessage message, CancellationToken cancellationToken);

    Task MarkProcessedAsync(string messageId, string consumer, CancellationToken cancellationToken);

    Task MarkFailedAsync(string messageId, string consumer, string error, CancellationToken cancellationToken);
}
