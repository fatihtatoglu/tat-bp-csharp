# Tat.Boilerplate.Validation.DataAnnotations

`Tat.Boilerplate.Validation.DataAnnotations` provides an `ICommandValidator<TCommand>` implementation for command objects that use `System.ComponentModel.DataAnnotations`.

## What It Does

- Validates `Tat.Boilerplate.Common.Application.Messaging.Command` instances with standard .NET data annotation attributes.
- Returns validation messages as `IReadOnlyCollection<string>`.
- Returns `"Command cannot be null."` when the command instance is missing.
- Honors the supplied `CancellationToken`.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.Validation.DataAnnotations" Version="*" />
```

## Usage

```csharp
using System.ComponentModel.DataAnnotations;

using Tat.Boilerplate.Common.Application.Messaging;
using Tat.Boilerplate.Validation.DataAnnotations;

public sealed class CreateOrderCommand : Command
{
    [Required]
    [StringLength(64)]
    public string CustomerName { get; init; } = string.Empty;

    [Range(1, 1000)]
    public int Quantity { get; init; }
}

var validator = new DataAnnotationsCommandValidator<CreateOrderCommand>();

var errors = await validator.ValidateAsync(
    new CreateOrderCommand { CustomerName = string.Empty, Quantity = 0 },
    CancellationToken.None);
```

## Notes

- Validation is performed with `Validator.TryValidateObject(..., validateAllProperties: true)`.
- Only non-empty validation messages are returned.
- This package depends on `Tat.Boilerplate.Common`.
