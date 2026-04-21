# Tat.Boilerplate.SharedKernel

`Tat.Boilerplate.SharedKernel` contains the smallest shared primitives used by the other Tat Boilerplate packages.

This package is intentionally framework-independent. It should not contain application orchestration, infrastructure adapters, persistence details, ASP.NET Core dependencies, or provider-specific implementations.

## What It Contains

- `Error` for stable failure codes and messages.
- `Result` and `Result<T>` for explicit success/failure return values.
- `CollectionExtensions.CombineHashCode()` for deterministic value-object hash generation.
- `Validation.GuardExtensions` for common guard clauses used across packages.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.SharedKernel" Version="*" />
```

## Usage

```csharp
using Tat.Boilerplate.SharedKernel;

var error = new Error("user_not_found", "User could not be found.");
var result = Result.Failure(error);

if (result.IsFailure)
{
    Console.WriteLine(result.Error.Code);
}
```

## Guard Usage

```csharp
using Tat.Boilerplate.SharedKernel.Validation;

public sealed class DisplayName
{
    public DisplayName(string value)
    {
        value.ThrowIfNullOrWhiteSpace(nameof(value));
        value.ThrowIfLengthOutOfRange(nameof(value), 2, 64);

        this.Value = value;
    }

    public string Value { get; }
}
```

## Rules

- Keep this package free of framework and runtime dependencies.
- Add generic guard clauses here when multiple packages need the same validation behavior.
- Required string inputs should use guard extensions such as `ThrowIfNullOrWhiteSpace`.
- Optional string inputs that normalize to empty should use `string.IsNullOrWhiteSpace(value)` and assign `string.Empty`.
