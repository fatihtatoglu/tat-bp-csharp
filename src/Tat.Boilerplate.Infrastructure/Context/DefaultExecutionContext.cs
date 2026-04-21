namespace Tat.Boilerplate.Infrastructure.Context;

using Tat.Boilerplate.Application.Context;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class DefaultExecutionContext : IExecutionContext
{
    public DefaultExecutionContext(string actorId, string correlationId = "", string tenantId = "")
    {
        actorId.ThrowIfNullOrWhiteSpace(nameof(actorId));

        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(tenantId))
        {
            tenantId = string.Empty;
        }

        this.ActorId = actorId;
        this.CorrelationId = correlationId;
        this.TenantId = tenantId;
    }

    public string ActorId { get; }

    public string CorrelationId { get; }

    public string TenantId { get; }
}
