namespace Tat.Boilerplate.Domain;

using System;

internal sealed class EventMetadata
{
    public EventMetadata(string name)
    {
        this.Name = name;
        this.Id = Guid.NewGuid();
        this.OccurredOn = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public string Name { get; }

    public DateTime OccurredOn { get; }
}
