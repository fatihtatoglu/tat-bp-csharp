namespace Tat.Boilerplate.Application.Eventing;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Domain;

public interface IEventHandler<in TEvent>
    where TEvent : Event
{
    Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
}
