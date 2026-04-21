namespace Tat.Boilerplate.Application.Idempotency;

public enum IdempotencyStatus
{
    None = 0,

    Pending = 1,

    Completed = 2,

    Failed = 3,
}
