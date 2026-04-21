namespace Tat.Boilerplate.Application.Auditing;

using System.Threading;
using System.Threading.Tasks;

public interface IAuditWriter
{
    Task WriteAsync(AuditEntry entry, CancellationToken cancellationToken);
}
