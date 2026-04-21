namespace Tat.Boilerplate.Application.Eventing;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Domain;

public interface IEventPersister
{
    Task PersistAsync(Event @event, CancellationToken cancellationToken);
}
