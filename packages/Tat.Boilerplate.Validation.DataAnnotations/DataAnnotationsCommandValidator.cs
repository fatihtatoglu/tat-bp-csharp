namespace Tat.Boilerplate.Validation.DataAnnotations;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Common.Application.Messaging;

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

        List<string> errors = new List<string>();
        foreach (var validationResult in validationResults)
        {
            if (!string.IsNullOrWhiteSpace(validationResult.ErrorMessage))
            {
                errors.Add(validationResult.ErrorMessage);
            }
        }

        return Task.FromResult<IReadOnlyCollection<string>>(errors);
    }
}