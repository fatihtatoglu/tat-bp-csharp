namespace Tat.Boilerplate.Validation.DataAnnotations;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Messaging;

public sealed class DataAnnotationsCommandValidator<TCommand> : ICommandValidator<TCommand>
    where TCommand : Command
{
    public Task<IReadOnlyCollection<string>> ValidateAsync(TCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (command == null)
        {
            return Task.FromResult<IReadOnlyCollection<string>>(new[] { "Command cannot be null." });
        }

        var context = new ValidationContext(command);
        var validationResults = new List<ValidationResult>();

        Validator.TryValidateObject(command, context, validationResults, validateAllProperties: true);

        var errors = validationResults
            .Where(validationResult => !string.IsNullOrWhiteSpace(validationResult.ErrorMessage))
            .Select(validationResult => validationResult.ErrorMessage)
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<string>>(errors);
    }
}
