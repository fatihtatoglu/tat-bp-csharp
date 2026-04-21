namespace Tat.Boilerplate.Application.Auditing;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class AuditEntry
{
    public AuditEntry(string actorId, string action, string targetType, string targetId, string details = "")
    {
        actorId.ThrowIfNullOrWhiteSpace(nameof(actorId));
        action.ThrowIfNullOrWhiteSpace(nameof(action));
        targetType.ThrowIfNullOrWhiteSpace(nameof(targetType));
        targetId.ThrowIfNullOrWhiteSpace(nameof(targetId));

        if (string.IsNullOrWhiteSpace(details))
        {
            details = string.Empty;
        }

        this.Id = Guid.NewGuid();
        this.ActorId = actorId;
        this.Action = action;
        this.TargetType = targetType;
        this.TargetId = targetId;
        this.Details = details;
        this.OccurredOn = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public string ActorId { get; }

    public string Action { get; }

    public string TargetType { get; }

    public string TargetId { get; }

    public string Details { get; }

    public DateTime OccurredOn { get; }
}
