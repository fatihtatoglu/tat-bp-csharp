# Tat.Boilerplate.Domain

`Tat.Boilerplate.Domain` provides framework-independent domain building blocks for DDD-style applications.

Domain code should model business concepts and rules. It should not depend on application services, infrastructure implementations, persistence frameworks, messaging providers, or ASP.NET Core.

## What It Contains

- `Entity<TId>` with identity, timestamps, equality, and domain-event collection.
- `ValueObject` with value-based equality.
- `Event` as the base domain event abstraction.
- `EventMetadata` for event metadata values.
- `Policy<TContext>` for asynchronous business policy checks that return `Result`.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.Domain" Version="*" />
```

## Dependencies

- `Tat.Boilerplate.SharedKernel`

## Entity Usage

```csharp
using Tat.Boilerplate.Domain;

public sealed class Order : Entity<Guid>
{
    public Order(Guid id)
        : base(id)
    {
    }

    public void MarkCreated()
    {
        this.RaiseDomainEvent(new OrderCreatedEvent(this.Id));
    }
}

public sealed class OrderCreatedEvent : Event
{
    public OrderCreatedEvent(Guid orderId)
    {
        this.OrderId = orderId;
    }

    public Guid OrderId { get; }
}
```

## Value Object Usage

```csharp
using System.Collections.Generic;

using Tat.Boilerplate.Domain;
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class Money : ValueObject
{
    public Money(decimal amount, string currency)
    {
        currency.ThrowIfNullOrWhiteSpace(nameof(currency));

        this.Amount = amount;
        this.Currency = currency;
    }

    public decimal Amount { get; }

    public string Currency { get; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return this.Amount;
        yield return this.Currency;
    }
}
```

## Rules

- Domain types must stay framework-independent.
- Domain events belong here; publishing and persistence belong to Application and Infrastructure.
- Domain policies can depend on `Result`, but not on infrastructure services.
