namespace Tat.Boilerplate.Application.Messaging;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public abstract class Message
{
    protected Message(MessageType type, Guid? correlationId = null)
    {
        this.SetMetadata(type, correlationId);
    }

    public MessageMetadata Metadata { get; private set; }

    private void SetMetadata(MessageType type, Guid? correlationId = null)
    {
        // Technical Validation
        type.ThrowIfEqualTo(MessageType.None, nameof(type));

        if (correlationId.HasValue)
        {
            correlationId.Value.ThrowIfDefault(nameof(correlationId));
        }

        var name = this.GetType().Name.ToLowerInvariant();
        this.Metadata = new MessageMetadata(name, type) { CorrelationId = correlationId };
    }
}
