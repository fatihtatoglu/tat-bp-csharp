#pragma warning disable SA1200 // Using directives should be placed correctly
using FluentValidation;
#pragma warning restore SA1200 // Using directives should be placed correctly

namespace Tat.Boilerplate.Validation.FluentValidation;

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Common.Application.Messaging;
using Tat.Boilerplate.Common.Validation;

public sealed class FluentValidationCommandValidator<TCommand> : ICommandValidator<TCommand>
    where TCommand : Command
{
    private readonly IValidator<TCommand> validator;

    public FluentValidationCommandValidator(IValidator<TCommand> validator)
    {
        // Technical Validation
        validator.ThrowIfDefault(nameof(validator));

        this.validator = validator;
    }

    public async Task<IReadOnlyCollection<string>> ValidateAsync(TCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (command == null)
        {
            return new[] { "Command cannot be null." };
        }

        var validationResult = await this.validator.ValidateAsync(command, cancellationToken);
        if (validationResult.IsValid)
        {
            return new List<string>();
        }

        return validationResult.Errors
            .Where(error => !string.IsNullOrWhiteSpace(error.ErrorMessage))
            .Select(error => error.ErrorMessage)
            .Distinct()
            .ToArray();
    }
}