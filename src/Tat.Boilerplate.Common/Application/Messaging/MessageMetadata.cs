namespace Tat.Boilerplate.Common.Application.Messaging;

using System;
using System.Collections.Generic;

using Tat.Boilerplate.Common.Domain;

public class MessageMetadata : ValueObject
{
    public MessageMetadata(string name, MessageType type)
    {
        this.Name = name;
        this.Type = type;

        this.Id = Guid.NewGuid();
        this.CreatedOn = DateTime.UtcNow;
    }

    public string Name { get; init; }

    public MessageType Type { get; init; }

    public Guid Id { get; init; }

    public DateTime CreatedOn { get; init; }

    public Guid? CorrelationId { get; internal set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return this.Id;
        yield return this.CreatedOn;
        yield return this.Name;
        yield return this.Type;
        yield return this.CorrelationId;
    }
}