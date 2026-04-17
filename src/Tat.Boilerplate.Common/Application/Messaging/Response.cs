namespace Tat.Boilerplate.Common.Application.Messaging;

public abstract class Response : Message
{
    protected Response()
        : base(MessageType.Response)
    {
    }
}