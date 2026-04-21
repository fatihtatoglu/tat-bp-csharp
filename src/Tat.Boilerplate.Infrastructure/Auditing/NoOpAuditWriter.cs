namespace Tat.Boilerplate.Infrastructure.Auditing;

using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Auditing;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class NoOpAuditWriter : IAuditWriter
{
    public Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        entry.ThrowIfNull(nameof(entry));
        cancellationToken.ThrowIfCancellationRequested();

        return Task.CompletedTask;
    }
}
