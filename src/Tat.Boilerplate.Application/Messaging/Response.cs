namespace Tat.Boilerplate.Application.Messaging;

public abstract class Response : Message
{
    protected Response()
        : base(MessageType.Response)
    {
    }
}
