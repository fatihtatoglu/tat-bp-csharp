namespace Tat.Boilerplate.Application.Messaging;

public abstract class Command : Message
{
    protected Command()
        : base(MessageType.Command)
    {
    }
}
