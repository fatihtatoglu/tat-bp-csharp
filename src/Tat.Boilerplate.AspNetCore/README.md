# Tat.Boilerplate.AspNetCore

`Tat.Boilerplate.AspNetCore` is reserved for ASP.NET Core adapters, middleware, and web integration helpers.

The package currently establishes the NuGet and dependency boundary for web-facing integrations. Concrete middleware and DI extensions can be added here without leaking ASP.NET Core dependencies into Domain or Application packages.

## Intended Scope

- Exception handling middleware and Problem Details mapping.
- Correlation ID and trace-context propagation middleware.
- Execution context population from `HttpContext`.
- Request audit middleware.
- Idempotency middleware.
- Request logging hooks.
- Health check registration extensions.
- DI extensions for web-specific registrations.

## Package Reference

```xml
<PackageReference Include="Tat.Boilerplate.AspNetCore" Version="*" />
```

## Dependencies

- `Tat.Boilerplate.Application`
- `Tat.Boilerplate.SharedKernel`
- `Microsoft.AspNetCore.App`

## Planned Usage Shape

```csharp
using Tat.Boilerplate.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Future extension point.
builder.Services.AddTatBoilerplateAspNetCore();

var app = builder.Build();

// Future middleware registration.
app.UseTatBoilerplate();

app.Run();
```

## Rules

- Keep ASP.NET Core-specific code here.
- Do not place provider-specific Redis, SQL, SQS, or OpenTelemetry implementations here unless they are strictly web adapters.
- Keep reusable application contracts in `Tat.Boilerplate.Application`.
- Keep concrete non-web infrastructure in `Tat.Boilerplate.Infrastructure` or future provider packages.
