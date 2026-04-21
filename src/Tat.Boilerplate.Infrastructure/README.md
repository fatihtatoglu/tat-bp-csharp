# Tat.Boilerplate.Infrastructure

`Tat.Boilerplate.Infrastructure` contains runtime implementations for application-layer contracts.

This package is the default infrastructure adapter package. Provider-specific implementations such as Redis, SQL Server, PostgreSQL, SQS, or OpenTelemetry can be added later as separate packages.

## What It Contains

- Auditing: `NoOpAuditWriter`.
- Caching: `NoOpCacheStore`.
- Context: `DefaultExecutionContext`.
- Eventing: `EventPublisher`.
- Messaging: `NoOpMessagePublisher`.
- Persistence: `UnitOfWork`, `Repository`.
- Time: `SystemClock`.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.Infrastructure" Version="*" />
```

## Dependencies

- `Tat.Boilerplate.Application`
- `Tat.Boilerplate.Domain`
- `Tat.Boilerplate.SharedKernel`

## Unit Of Work Usage

```csharp
using Tat.Boilerplate.Application.Persistence;
using Tat.Boilerplate.Infrastructure.Persistence;

IDbConnectionFactory connectionFactory = new SqlConnectionFactory("connection-string");
using var unitOfWork = new UnitOfWork(connectionFactory);

unitOfWork.Begin();

try
{
    // repositories use unitOfWork.Connection and unitOfWork.Transaction while active
    unitOfWork.Commit();
}
catch
{
    unitOfWork.Rollback();
    throw;
}
```

## Repository Usage

```csharp
using System.Data;

using Tat.Boilerplate.Application.Persistence;
using Tat.Boilerplate.Infrastructure.Persistence;

public sealed class ProductRepository : Repository
{
    public ProductRepository(IDbConnectionFactory connectionFactory, IUnitOfWork unitOfWork)
        : base(connectionFactory, unitOfWork)
    {
    }

    public int Count(CancellationToken cancellationToken)
    {
        return this.UseConnection(
            (connection, transaction, token) =>
            {
                token.ThrowIfCancellationRequested();

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = "select count(*) from Products";

                return Convert.ToInt32(command.ExecuteScalar());
            },
            cancellationToken);
    }
}
```

## Transaction Behavior

- If `IUnitOfWork.IsActive` is true, `Repository` uses the unit-of-work connection and transaction.
- If `IUnitOfWork.IsActive` is false, `Repository` creates, opens, closes, and disposes its own connection for the operation.
- Read and write operations can run inside or outside a transaction depending on whether a unit of work is active.

## Rules

- Keep generic runtime implementations here.
- Keep provider-specific integrations in future dedicated packages when the dependency becomes concrete.
- Do not put application contracts here.
- Do not make Domain depend on Infrastructure.
