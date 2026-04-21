# Tatoglu Boilerplate

Tatoglu Boilerplate is a set of small .NET packages for application building blocks, DDD primitives, infrastructure adapters, and validation integrations.

The repository is intentionally split into focused NuGet packages. Applications can reference only the packages they need, while provider-specific implementations such as Redis, SQL, SQS, or OpenTelemetry can be added later without changing the base contracts.

Development rules are documented in [DEVELOPMENT.md](DEVELOPMENT.md).

This project is licensed under the [MIT License](LICENSE).

Contribution guidance is documented in [CONTRIBUTING.md](CONTRIBUTING.md).

## Package Layout

```text
Tat.Boilerplate.SharedKernel
  -> no Tat package dependency

Tat.Boilerplate.Domain
  -> Tat.Boilerplate.SharedKernel

Tat.Boilerplate.Application
  -> Tat.Boilerplate.Domain
  -> Tat.Boilerplate.SharedKernel

Tat.Boilerplate.Infrastructure
  -> Tat.Boilerplate.Application
  -> Tat.Boilerplate.Domain
  -> Tat.Boilerplate.SharedKernel

Tat.Boilerplate.AspNetCore
  -> Tat.Boilerplate.Application
  -> Tat.Boilerplate.SharedKernel
  -> Microsoft.AspNetCore.App
```

Validation adapter packages live under `packages/` and depend on the application messaging contracts.

## Source Packages

### Tat.Boilerplate.SharedKernel

Path: `src/Tat.Boilerplate.SharedKernel`

The shared kernel contains the smallest reusable primitives:

- `Error`
- `Result`
- `Result<T>`
- `CollectionExtensions`
- `Validation.GuardExtensions`

Use this package when a project needs common result handling or guard clauses without depending on domain, application, infrastructure, or ASP.NET Core packages.

```xml
<PackageReference Include="Tat.Boilerplate.SharedKernel" Version="*" />
```

### Tat.Boilerplate.Domain

Path: `src/Tat.Boilerplate.Domain`

The domain package contains framework-independent DDD building blocks:

- `Entity<TId>`
- `ValueObject`
- `Event`
- `EventMetadata`
- `Policy<TContext>`

Use this package from domain model projects. Domain code should not reference application services, infrastructure adapters, persistence implementations, or web frameworks.

```xml
<PackageReference Include="Tat.Boilerplate.Domain" Version="*" />
```

### Tat.Boilerplate.Application

Path: `src/Tat.Boilerplate.Application`

The application package defines contracts and orchestration abstractions:

- Auditing: `IAuditContext`, `IAuditWriter`, `AuditEntry`
- Caching: `ICacheStore`, `CacheEntry<T>`, `CacheEntryOptions`, `CacheInvalidation`
- Context: `IExecutionContext`
- Eventing: `IEventPublisher`, `IEventPersister`, `IEventHandler<TEvent>`
- Idempotency: `IIdempotencyStore`, `IdempotencyEntry`
- Inbox and outbox: `IInboxStore`, `IOutboxStore`
- Messaging: `Command`, `Request`, `Response`, `CommandHandler`, `ICommandValidator<TCommand>`
- Persistence: `IDbConnectionFactory`, `IUnitOfWork`
- Time: `IClock`

Use this package from application services, command handlers, use cases, and adapter projects that need stable ports.

```xml
<PackageReference Include="Tat.Boilerplate.Application" Version="*" />
```

### Tat.Boilerplate.Infrastructure

Path: `src/Tat.Boilerplate.Infrastructure`

The infrastructure package contains default runtime implementations:

- `NoOpAuditWriter`
- `NoOpCacheStore`
- `DefaultExecutionContext`
- `EventPublisher`
- `NoOpMessagePublisher`
- `UnitOfWork`
- `Repository`
- `SystemClock`

Use this package when an application needs base infrastructure behavior without introducing a provider-specific package. Provider-specific adapters should be separate packages when they require concrete dependencies.

```xml
<PackageReference Include="Tat.Boilerplate.Infrastructure" Version="*" />
```

### Tat.Boilerplate.AspNetCore

Path: `src/Tat.Boilerplate.AspNetCore`

The ASP.NET Core package is the web adapter boundary. It is reserved for middleware and web integration helpers:

- exception handling middleware
- Problem Details mapping
- correlation and trace propagation
- execution context population from `HttpContext`
- audit middleware
- idempotency middleware
- request logging hooks
- health check and DI extensions

Use this package from ASP.NET Core applications. Keep reusable contracts in `Application`; keep web-specific code here.

```xml
<PackageReference Include="Tat.Boilerplate.AspNetCore" Version="*" />
```

## Adapter Packages

### Tat.Boilerplate.Validation.DataAnnotations

Path: `packages/Tat.Boilerplate.Validation.DataAnnotations`

Provides an `ICommandValidator<TCommand>` implementation for commands that use `System.ComponentModel.DataAnnotations`.

```xml
<PackageReference Include="Tat.Boilerplate.Validation.DataAnnotations" Version="*" />
```

### Tat.Boilerplate.Validation.FluentValidation

Path: `packages/Tat.Boilerplate.Validation.FluentValidation`

Provides an `ICommandValidator<TCommand>` adapter for commands validated with `FluentValidation`.

```xml
<PackageReference Include="Tat.Boilerplate.Validation.FluentValidation" Version="*" />
```

## Typical Usage

For a domain model package:

```xml
<PackageReference Include="Tat.Boilerplate.Domain" Version="*" />
```

For an application layer:

```xml
<PackageReference Include="Tat.Boilerplate.Application" Version="*" />
```

For an application host that needs default infrastructure:

```xml
<PackageReference Include="Tat.Boilerplate.Infrastructure" Version="*" />
```

For an ASP.NET Core host:

```xml
<PackageReference Include="Tat.Boilerplate.AspNetCore" Version="*" />
```

For validation integration:

```xml
<PackageReference Include="Tat.Boilerplate.Validation.FluentValidation" Version="*" />
```

## Future Provider Packages

Provider-specific implementations should be added as separate packages when they introduce concrete dependencies:

- `Tat.Boilerplate.Caching.Redis`
- `Tat.Boilerplate.Persistence.SqlServer`
- `Tat.Boilerplate.Persistence.PostgreSql`
- `Tat.Boilerplate.Messaging.Sqs`
- `Tat.Boilerplate.Observability.OpenTelemetry`

This keeps `Application` stable and keeps consumers from pulling dependencies they do not use.

## Versioning And Publishing

NuGet package versions are produced only from Git tags. Project files do not need a hard-coded package version for releases.

Release tag format:

```text
v1.0.0
v1.1.0
v1.1.1
v2.0.0-alpha.1
```

When a `v*.*.*` tag is pushed, `.github/workflows/publish-nuget.yml` runs and derives the package version by removing the leading `v`.

Examples:

```text
v1.2.3 -> 1.2.3
v1.2.3-alpha.1 -> 1.2.3-alpha.1
```

The publish workflow:

- restores, formats, builds, and tests the solution
- runs data leak and vulnerability checks
- packs all projects under `src/` and `packages/`
- publishes `.nupkg` files to GitHub Packages
- writes repository metadata into each package with the publishing repository URL, tag, and commit SHA

The workflow expects a repository secret named `GH_TOKEN` with permission to publish packages.

Package metadata is centralized in `Directory.Build.props`. GitHub Packages visibility and repository package linking should be configured from the package settings after the first publish. The workflow keeps the package repository URL aligned with the GitHub repository, but it does not change package visibility.

Create and push a release tag:

```bash
git tag v1.0.0
git push origin v1.0.0
```

## Tests

Tests are split by package boundary:

- `test/Tat.Boilerplate.SharedKernelTest`
- `test/Tat.Boilerplate.DomainTest`
- `test/Tat.Boilerplate.ApplicationTest`
- `test/Tat.Boilerplate.InfrastructureTest`
- `test/Tat.Boilerplate.Validation.DataAnnotationsTest`
- `test/Tat.Boilerplate.Validation.FluentValidationTest`

Run all tests:

```bash
dotnet test Tat.Boilerplate.slnx
```

`test/Tat.Boilerplate.Test` is a shared test helper project and does not contain tests directly.

## Quality Gates

The repository includes Husky-style Git hooks under `.husky/`.

Enable hooks for the local clone:

```bash
git config core.hooksPath .husky
```

Pre-commit runs:

- `dotnet format Tat.Boilerplate.slnx --verify-no-changes`
- `dotnet build Tat.Boilerplate.slnx --no-restore -warnaserror`
- `dotnet test Tat.Boilerplate.slnx --no-build`

Pre-push runs:

- data leak scan with `scripts/security/scan-secrets.sh`
- dependency vulnerability check with `dotnet list package --vulnerable --include-transitive`
- static code analysis with `dotnet build -warnaserror`
- analyzer formatting verification with `dotnet format analyzers --verify-no-changes`

The pre-push vulnerability check depends on NuGet advisory data. If the machine is offline or the feed is unavailable, run the command again once package feeds are reachable.
