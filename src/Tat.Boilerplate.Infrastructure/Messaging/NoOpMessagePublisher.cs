namespace Tat.Boilerplate.Infrastructure.Messaging;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class NoOpMessagePublisher : IMessagePublisher
{
    public Task PublishAsync<TMessage>(TMessage message, CancellationToken cancellationToken)
        where TMessage : Message
    {
        message.ThrowIfNull(nameof(message));
        cancellationToken.ThrowIfCancellationRequested();

        return Task.CompletedTask;
    }
}
