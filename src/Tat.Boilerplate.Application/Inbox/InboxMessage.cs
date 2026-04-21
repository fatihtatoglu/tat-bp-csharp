namespace Tat.Boilerplate.Application.Inbox;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class InboxMessage
{
    public InboxMessage(string messageId, string consumer, DateTime receivedOn, string payload = "")
    {
        messageId.ThrowIfNullOrWhiteSpace(nameof(messageId));
        consumer.ThrowIfNullOrWhiteSpace(nameof(consumer));
        receivedOn.ThrowIfDefault(nameof(receivedOn));

        if (string.IsNullOrWhiteSpace(payload))
        {
            payload = string.Empty;
        }

        this.MessageId = messageId;
        this.Consumer = consumer;
        this.Payload = payload;
        this.ReceivedOn = receivedOn;
    }

    public string MessageId { get; }

    public string Consumer { get; }

    public string Payload { get; }

    public DateTime ReceivedOn { get; }
}
