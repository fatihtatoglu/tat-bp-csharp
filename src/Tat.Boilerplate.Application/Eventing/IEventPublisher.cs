namespace Tat.Boilerplate.Application.Eventing;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Domain;

public interface IEventPublisher
{
    Task PublishAsync(Event @event, CancellationToken cancellationToken);
}
