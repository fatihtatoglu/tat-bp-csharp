namespace Tat.Boilerplate.Common.Application.Messaging;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface ICommandValidator<TCommand>
    where TCommand : Command
{
    Task<IReadOnlyCollection<string>> ValidateAsync(TCommand command, CancellationToken cancellationToken);
}