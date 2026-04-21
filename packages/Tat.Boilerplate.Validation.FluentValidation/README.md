# Tat.Boilerplate.Validation.FluentValidation

`Tat.Boilerplate.Validation.FluentValidation` provides an `ICommandValidator<TCommand>` adapter for projects that define validation rules with `FluentValidation`.

## What It Does

- Wraps an `IValidator<TCommand>` as `Tat.Boilerplate.Application.Messaging.ICommandValidator<TCommand>`.
- Validates `Command` types asynchronously through FluentValidation.
- Returns distinct, non-empty validation messages.
- Returns `"Command cannot be null."` when the command instance is missing.
- Honors the supplied `CancellationToken`.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.Validation.FluentValidation" Version="*" />
```

## Usage

```csharp
using FluentValidation;

using Tat.Boilerplate.Application.Messaging;
using Tat.Boilerplate.Validation.FluentValidation;

public sealed class CreateOrderCommand : Command
{
    public string CustomerName { get; init; } = string.Empty;

    public int Quantity { get; init; }
}

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        this.RuleFor(command => command.CustomerName).NotEmpty().MaximumLength(64);
        this.RuleFor(command => command.Quantity).GreaterThan(0);
    }
}

var validator = new FluentValidationCommandValidator<CreateOrderCommand>(
    new CreateOrderCommandValidator());

var errors = await validator.ValidateAsync(
    new CreateOrderCommand { CustomerName = string.Empty, Quantity = 0 },
    CancellationToken.None);
```

## Notes

- Duplicate FluentValidation messages are collapsed with `Distinct()`.
- The validator instance passed to the constructor is required.
- This package depends on `FluentValidation`, `Tat.Boilerplate.Application`, and `Tat.Boilerplate.SharedKernel`.
