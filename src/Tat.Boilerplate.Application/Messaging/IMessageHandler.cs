namespace Tat.Boilerplate.Application.Messaging;

using System.Threading;
using System.Threading.Tasks;

public interface IMessageHandler<in TMessage>
    where TMessage : Message
{
    Task HandleAsync(TMessage message, CancellationToken cancellationToken);
}
