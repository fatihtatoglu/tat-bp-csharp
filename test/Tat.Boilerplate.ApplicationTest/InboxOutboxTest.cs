namespace Tat.Boilerplate.ApplicationTest;

using System;

using Tat.Boilerplate.Application.Inbox;
using Tat.Boilerplate.Application.Outbox;

using Xunit;

public sealed class InboxOutboxTest
{
    [Theory]
    [InlineData(null, "consumer", "messageId")]
    [InlineData(" ", "consumer", "messageId")]
    [InlineData("message-1", null, "consumer")]
    [InlineData("message-1", " ", "consumer")]
    public void InboxMessage_ShouldThrow_WhenRequiredTextIsInvalid(string messageId, string consumer, string expectedParameterName)
    {
        var exception = Record.Exception(() => new InboxMessage(messageId, consumer, DateTime.UtcNow));
        var argumentException = Assert.IsAssignableFrom<ArgumentException>(exception);

        Assert.Equal(expectedParameterName, argumentException.ParamName);
    }

    [Fact]
    public void InboxMessage_ShouldThrow_WhenReceivedOnIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => new InboxMessage("message-1", "consumer", default));

        Assert.Equal("receivedOn", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void InboxMessage_ShouldNormalizePayload_WhenPayloadIsMissing(string payload)
    {
        var message = new InboxMessage("message-1", "consumer", DateTime.UtcNow, payload);

        Assert.Equal(string.Empty, message.Payload);
    }

    [Theory]
    [InlineData(null, "payload", "type")]
    [InlineData(" ", "payload", "type")]
    [InlineData("type", null, "payload")]
    [InlineData("type", " ", "payload")]
    public void OutboxMessage_ShouldThrow_WhenRequiredTextIsInvalid(string type, string payload, string expectedParameterName)
    {
        var exception = Record.Exception(() => new OutboxMessage(type, payload, DateTime.UtcNow));
        var argumentException = Assert.IsAssignableFrom<ArgumentException>(exception);

        Assert.Equal(expectedParameterName, argumentException.ParamName);
    }

    [Fact]
    public void OutboxMessage_ShouldThrow_WhenOccurredOnIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => new OutboxMessage("UserCreated", "{ }", default));

        Assert.Equal("occurredOn", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void OutboxMessage_ShouldNormalizeHeaders_WhenHeadersAreMissing(string headers)
    {
        var message = new OutboxMessage("UserCreated", "{ }", DateTime.UtcNow, headers);

        Assert.Equal(string.Empty, message.Headers);
    }
}
