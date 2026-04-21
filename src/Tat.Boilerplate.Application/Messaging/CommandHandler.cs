namespace Tat.Boilerplate.Application.Messaging;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.SharedKernel;
using Tat.Boilerplate.SharedKernel.Validation;

public abstract class CommandHandler<TCommand, TRequest, TResponse>
    where TCommand : Command
    where TRequest : Request
    where TResponse : Response, new()
{
    private readonly ICommandValidator<TCommand> commandValidator;

    protected CommandHandler()
        : this(new NoOpCommandValidator<TCommand>())
    {
    }

    protected CommandHandler(ICommandValidator<TCommand> commandValidator)
    {
        commandValidator.ThrowIfDefault(nameof(commandValidator));

        this.commandValidator = commandValidator;
    }

    public async Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        // Validate
        var validationErrors = await this.commandValidator.ValidateAsync(command, cancellationToken);
        if (validationErrors.Count > 0)
        {
            var error = new Error("command_is_invalid", string.Join("; ", validationErrors));
            return Result.Failure<TResponse>(error);
        }

        // Convert to Request
        TRequest request;
        try
        {
            request = this.ToRequest(command);

            request.Metadata.CorrelationId = command.Metadata.Id;
        }
        catch (Exception ex)
        {
            var error = new Error("command_cannot_convert_to_request", ex.Message);
            return Result.Failure<TResponse>(error);
        }

        // Execute
        try
        {
            var result = await this.HandleCoreAsync(request, cancellationToken);
            if (result.IsSuccess)
            {
                result.Value.Metadata.CorrelationId = command.Metadata.Id;
            }

            return result;
        }
        catch (Exception ex)
        {
            var error = new Error("command_failed", ex.Message);
            return Result.Failure<TResponse>(error);
        }
    }

    protected abstract Task<Result<TResponse>> HandleCoreAsync(TRequest request, CancellationToken cancellationToken);

    protected abstract TRequest ToRequest(TCommand command);
}
