namespace Tat.Boilerplate.Application.Outbox;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class OutboxMessage
{
    public OutboxMessage(string type, string payload, DateTime occurredOn, string headers = "")
    {
        type.ThrowIfNullOrWhiteSpace(nameof(type));
        payload.ThrowIfNullOrWhiteSpace(nameof(payload));
        occurredOn.ThrowIfDefault(nameof(occurredOn));

        if (string.IsNullOrWhiteSpace(headers))
        {
            headers = string.Empty;
        }

        this.Id = Guid.NewGuid();
        this.Type = type;
        this.Payload = payload;
        this.Headers = headers;
        this.OccurredOn = occurredOn;
    }

    public Guid Id { get; }

    public string Type { get; }

    public string Payload { get; }

    public string Headers { get; }

    public DateTime OccurredOn { get; }
}
