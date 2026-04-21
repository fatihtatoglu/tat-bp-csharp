namespace Tat.Boilerplate.ApplicationTest;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.SharedKernel;

using Xunit;
using Xunit.Sdk;

public sealed class MessagingTest
{
    [Fact]
    public void Command_ShouldInitializeMetadata()
    {
        var command = new TestCommand();

        Assert.Equal(MessageType.Command, command.Metadata.Type);
        Assert.Equal("testcommand", command.Metadata.Name);
        Assert.NotEqual(Guid.Empty, command.Metadata.Id);
        Assert.Null(command.Metadata.CorrelationId);
    }

    [Fact]
    public void Request_ShouldInitializeMetadata()
    {
        var request = new TestRequest();

        Assert.Equal(MessageType.Request, request.Metadata.Type);
        Assert.Equal("testrequest", request.Metadata.Name);
    }

    [Fact]
    public void Response_ShouldInitializeMetadata()
    {
        var response = new TestResponse();

        Assert.Equal(MessageType.Response, response.Metadata.Type);
        Assert.Equal("testresponse", response.Metadata.Name);
    }

    [Fact]
    public void Message_ShouldThrow_WhenTypeIsNone()
    {
        var exception = Assert.Throws<ArgumentException>(() => new TestMessage(MessageType.None));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void Message_ShouldThrow_WhenCorrelationIdIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => new TestMessage(MessageType.Command, Guid.Empty));

        Assert.Equal("correlationId", exception.ParamName);
    }

    [Fact]
    public void Message_ShouldUseProvidedCorrelationId()
    {
        var correlationId = Guid.NewGuid();
        var message = new TestMessage(MessageType.Command, correlationId);

        Assert.Equal(correlationId, message.Metadata.CorrelationId);
    }

    [Fact]
    public void MessageMetadata_ShouldUseValueEquality()
    {
        var id = Guid.NewGuid();
        var createdOn = DateTime.UtcNow;

        var left = new MessageMetadata("sample", MessageType.Command)
        {
            Id = id,
            CreatedOn = createdOn,
        };

        var right = new MessageMetadata("sample", MessageType.Command)
        {
            Id = id,
            CreatedOn = createdOn,
        };

        Assert.Equal(left, right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public async Task NoOpCommandValidator_ShouldReturnNoErrors()
    {
        var validator = new NoOpCommandValidator<TestCommand>();

        var result = await validator.ValidateAsync(new TestCommand(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public void CommandHandler_ShouldThrow_WhenValidatorIsNull()
    {
        var exception = Assert.Throws<ArgumentException>(() => new TestCommandHandler((ICommandValidator<TestCommand>)null, _ => new TestRequest(), (_, _) => Task.FromResult(Result.Success(new TestResponse()))));

        Assert.Equal("commandValidator", exception.ParamName);
    }

    [Fact]
    public async Task CommandHandler_ShouldReturnValidationFailure_WhenValidatorReturnsErrors()
    {
        var toRequestCalled = false;
        var handleCoreCalled = false;

        var handler = new TestCommandHandler(
            new StubCommandValidator("first", "second"),
            command =>
            {
                toRequestCalled = true;
                return new TestRequest { Payload = command.Payload };
            },
            (_, _) =>
            {
                handleCoreCalled = true;
                throw new XunitException("HandleCoreAsync should not be called when validation fails.");
            });

        var result = await handler.HandleAsync(new TestCommand { Payload = "tat" }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("command_is_invalid", result.Error.Code);
        Assert.Equal("first; second", result.Error.Message);
        Assert.False(toRequestCalled);
        Assert.False(handleCoreCalled);
    }

    [Fact]
    public async Task CommandHandler_ShouldReturnFailure_WhenRequestConversionThrows()
    {
        var handleCoreCalled = false;

        var handler = new TestCommandHandler(
            new StubCommandValidator(),
            _ => throw new InvalidOperationException("conversion failed"),
            (_, _) =>
            {
                handleCoreCalled = true;
                throw new XunitException("HandleCoreAsync should not be called when request conversion fails.");
            });

        var result = await handler.HandleAsync(new TestCommand(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("command_cannot_convert_to_request", result.Error.Code);
        Assert.Equal("conversion failed", result.Error.Message);
        Assert.False(handleCoreCalled);
    }

    [Fact]
    public async Task CommandHandler_ShouldReturnFailure_WhenHandleCoreThrows()
    {
        var handler = new TestCommandHandler(
            new StubCommandValidator(),
            command => new TestRequest { Payload = command.Payload },
            (_, _) => throw new InvalidOperationException("handler failed"));

        var result = await handler.HandleAsync(new TestCommand(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("command_failed", result.Error.Code);
        Assert.Equal("handler failed", result.Error.Message);
    }

    [Fact]
    public async Task CommandHandler_ShouldSetCorrelationIds_WhenHandlingSucceeds()
    {
        TestRequest capturedRequest = null;
        var handler = new TestCommandHandler(
            command => new TestRequest { Payload = command.Payload },
            (request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(Result.Success(new TestResponse()));
            });

        var command = new TestCommand { Payload = "tat" };

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(capturedRequest);
        Assert.Equal(command.Metadata.Id, capturedRequest.Metadata.CorrelationId);
        Assert.Equal(command.Metadata.Id, result.Value.Metadata.CorrelationId);
    }

    [Fact]
    public async Task CommandHandler_ShouldNotSetResponseCorrelationId_WhenHandlingFails()
    {
        var expectedError = new Error("command_failed_custom", "Request handler failed.");
        TestRequest capturedRequest = null;
        var handler = new TestCommandHandler(
            command => new TestRequest { Payload = command.Payload },
            (request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(Result.Failure<TestResponse>(expectedError));
            });

        var command = new TestCommand { Payload = "tat" };

        var result = await handler.HandleAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Same(expectedError, result.Error);
        Assert.NotNull(capturedRequest);
        Assert.Equal(command.Metadata.Id, capturedRequest.Metadata.CorrelationId);
    }

    private sealed class TestMessage : Message
    {
        public TestMessage(MessageType type, Guid? correlationId = null)
            : base(type, correlationId)
        {
        }
    }

    private sealed class TestCommand : Command
    {
        public string Payload { get; init; } = string.Empty;
    }

    private sealed class TestRequest : Request
    {
        public string Payload { get; init; } = string.Empty;
    }

    private sealed class TestResponse : Response
    {
    }

    private sealed class StubCommandValidator : ICommandValidator<TestCommand>
    {
        private readonly IReadOnlyCollection<string> errors;

        public StubCommandValidator(params string[] errors)
        {
            this.errors = errors;
        }

        public Task<IReadOnlyCollection<string>> ValidateAsync(TestCommand command, CancellationToken cancellationToken)
        {
            return Task.FromResult(this.errors);
        }
    }

    private sealed class TestCommandHandler : CommandHandler<TestCommand, TestRequest, TestResponse>
    {
        private readonly Func<TestCommand, TestRequest> toRequest;
        private readonly Func<TestRequest, CancellationToken, Task<Result<TestResponse>>> handleCoreAsync;

        public TestCommandHandler(
            Func<TestCommand, TestRequest> toRequest,
            Func<TestRequest, CancellationToken, Task<Result<TestResponse>>> handleCoreAsync)
        {
            this.toRequest = toRequest;
            this.handleCoreAsync = handleCoreAsync;
        }

        public TestCommandHandler(
            ICommandValidator<TestCommand> commandValidator,
            Func<TestCommand, TestRequest> toRequest,
            Func<TestRequest, CancellationToken, Task<Result<TestResponse>>> handleCoreAsync)
            : base(commandValidator)
        {
            this.toRequest = toRequest;
            this.handleCoreAsync = handleCoreAsync;
        }

        protected override Task<Result<TestResponse>> HandleCoreAsync(TestRequest request, CancellationToken cancellationToken)
        {
            return this.handleCoreAsync(request, cancellationToken);
        }

        protected override TestRequest ToRequest(TestCommand command)
        {
            return this.toRequest(command);
        }
    }
}
