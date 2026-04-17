namespace Tat.Boilerplate.Common.Application.Messaging;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public sealed class NoOpCommandValidator<TCommand> : ICommandValidator<TCommand>
    where TCommand : Command
{
    public Task<IReadOnlyCollection<string>> ValidateAsync(TCommand command, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyCollection<string>>(Array.Empty<string>());
    }
}