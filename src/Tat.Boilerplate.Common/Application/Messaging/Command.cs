namespace Tat.Boilerplate.Common.Application.Messaging;

public abstract class Command : Message
{
    protected Command()
        : base(MessageType.Command)
    {
    }
}