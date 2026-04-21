namespace Tat.Boilerplate.Application.Messaging;

public abstract class Request : Message
{
    protected Request()
        : base(MessageType.Request)
    {
    }
}
