namespace Tat.Boilerplate.Application.Context;

public interface IExecutionContext
{
    string ActorId { get; }

    string CorrelationId { get; }

    string TenantId { get; }
}
