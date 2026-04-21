# Tat.Boilerplate.Application

`Tat.Boilerplate.Application` contains application-layer contracts and orchestration abstractions.

This package defines ports. It should not contain Redis, SQL, SQS, HTTP, or framework-specific concrete implementations. Concrete adapters should live in `Tat.Boilerplate.Infrastructure`, `Tat.Boilerplate.AspNetCore`, or future provider packages.

## What It Contains

- Auditing contracts: `IAuditContext`, `IAuditWriter`, `AuditEntry`, `AuditActions`.
- Caching contracts: `ICacheStore`, `CacheEntry<T>`, `CacheEntryOptions`, `CacheInvalidation`.
- Context contracts: `IExecutionContext`.
- Eventing contracts: `IEventPublisher`, `IEventPersister`, `IEventHandler<TEvent>`.
- Idempotency contracts: `IIdempotencyStore`, `IdempotencyEntry`, `IdempotencyStatus`.
- Inbox and outbox contracts: `IInboxStore`, `IOutboxStore`, `InboxMessage`, `OutboxMessage`.
- Messaging primitives: `Command`, `Request`, `Response`, `Message`, `CommandHandler`, `ICommandValidator<TCommand>`.
- Persistence contracts: `IDbConnectionFactory`, `IUnitOfWork`.
- Time contract: `IClock`.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.Application" Version="*" />
```

## Dependencies

- `Tat.Boilerplate.Domain`
- `Tat.Boilerplate.SharedKernel`

## Messaging Usage

```csharp
using Tat.Boilerplate.Application.Messaging;

public sealed class CreateOrderCommand : Command
{
    public string CustomerId { get; init; } = string.Empty;
}

public sealed class CreateOrderRequest : Request
{
    public string CustomerId { get; init; } = string.Empty;
}

public sealed class CreateOrderResponse : Response
{
    public Guid OrderId { get; init; }
}
```

## Command Handler Usage

```csharp
using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.SharedKernel;

public sealed class CreateOrderHandler : CommandHandler<CreateOrderCommand, CreateOrderRequest, CreateOrderResponse>
{
    protected override CreateOrderRequest ToRequest(CreateOrderCommand command)
    {
        return new CreateOrderRequest { CustomerId = command.CustomerId };
    }

    protected override Task<Result<CreateOrderResponse>> HandleCoreAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var response = new CreateOrderResponse { OrderId = Guid.NewGuid() };

        return Task.FromResult(Result.Success(response));
    }
}
```

## Unit Of Work Usage

```csharp
using Tat.Boilerplate.Application.Persistence;

public sealed class CreateOrderService
{
    private readonly IUnitOfWork unitOfWork;

    public CreateOrderService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public void Execute()
    {
        this.unitOfWork.Begin();

        try
        {
            // write operations
            this.unitOfWork.Commit();
        }
        catch
        {
            this.unitOfWork.Rollback();
            throw;
        }
    }
}
```

## Rules

- Keep contracts here and concrete implementations outside this package.
- Public async or long-running APIs should accept `CancellationToken`.
- Async methods should end with `Async`.
- Required string inputs should use guard extensions.
- Optional string inputs that normalize to empty should use `string.IsNullOrWhiteSpace(value)` and assign `string.Empty`.
