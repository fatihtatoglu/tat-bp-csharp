namespace Tat.Boilerplate.Application.Idempotency;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class IdempotencyEntry
{
    public IdempotencyEntry(string key, string operation, IdempotencyStatus status, DateTime createdOn, DateTime? expiresOn = null)
    {
        key.ThrowIfNullOrWhiteSpace(nameof(key));
        operation.ThrowIfNullOrWhiteSpace(nameof(operation));
        status.ThrowIfEqualTo(IdempotencyStatus.None, nameof(status));
        createdOn.ThrowIfDefault(nameof(createdOn));

        if (expiresOn.HasValue && expiresOn.Value < createdOn)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresOn), expiresOn, "Expiration cannot be earlier than creation time.");
        }

        this.Key = key;
        this.Operation = operation;
        this.Status = status;
        this.CreatedOn = createdOn;
        this.ExpiresOn = expiresOn;
    }

    public string Key { get; }

    public string Operation { get; }

    public IdempotencyStatus Status { get; }

    public DateTime CreatedOn { get; }

    public DateTime? ExpiresOn { get; }
}
