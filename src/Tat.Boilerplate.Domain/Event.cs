namespace Tat.Boilerplate.Domain;

public abstract class Event
{
    protected Event()
    {
        var name = this.GetType().Name.ToLowerInvariant();
        this.Metadata = new EventMetadata(name);
    }

    internal EventMetadata Metadata { get; }
}
