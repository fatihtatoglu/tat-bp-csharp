namespace Tat.Boilerplate.Domain;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.SharedKernel;
using Tat.Boilerplate.SharedKernel.Validation;

public abstract class Policy<TContext>
{
    public Task<Result> EvaluateAsync(TContext context, CancellationToken cancellationToken)
    {
        context.ThrowIfNull(nameof(context));
        cancellationToken.ThrowIfCancellationRequested();

        return this.CheckCoreAsync(context, cancellationToken);
    }

    protected abstract Task<Result> CheckCoreAsync(TContext context, CancellationToken cancellationToken);
}
