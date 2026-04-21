namespace Tat.Boilerplate.Application.Messaging;

using System.Threading;
using System.Threading.Tasks;

public interface IMessagePublisher
{
    Task PublishAsync<TMessage>(TMessage message, CancellationToken cancellationToken)
        where TMessage : Message;
}
