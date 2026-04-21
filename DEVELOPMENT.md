# Development Rules

This repository favors explicit, older C# control flow over newer pattern shortcuts.
Follow the existing project shape first, then the rules below.

## C# Style

- Use file-scoped namespaces.
- Match namespaces to folder structure.
- Do not use `global using` files or declarations.
- Do not enable or rely on `ImplicitUsings`; every file should declare the namespaces it needs.
- Keep using directives local to the file. Group `System` usings before project/package usings and separate groups with a blank line.
- Do not use `is`, `is not`, or `notnull` in production code.
- Do not use the `??` null-coalescing operator.
- Prefer explicit null checks, `as` casts, `ReferenceEquals`, and existing guard extension methods.
- For optional string inputs that normalize to empty, use `string.IsNullOrWhiteSpace(value)` and assign `string.Empty`; do not perform null-only string normalization.
- For required string inputs, use guard extensions such as `ThrowIfNullOrWhiteSpace` instead of manual string checks.
- Do not call static guard helpers such as `ArgumentException.ThrowIf...` or `ArgumentNullException.ThrowIfNull` directly from feature code.
- Add or reuse guard extension methods under `Tat.Boilerplate.SharedKernel.Validation` for guard clauses.
- Keep explicit braces on control-flow blocks.
- Prefer full method and property bodies when that matches the surrounding code; do not introduce expression-bodied members just to shorten code.
- Use `this.` for instance member access when the surrounding type already follows that style.
- Use accessibility modifiers explicitly on non-interface members.
- Use PascalCase for types, methods, properties, and enum values.
- Use `I` + PascalCase for interfaces.
- Use camelCase for parameters, locals, and private instance fields.
- Use PascalCase for public static readonly fields and private constants.
- Avoid top-level statements in library and test projects.

## Architecture

- Domain types should stay framework-independent.
- Application should define ports and orchestration abstractions.
- Infrastructure should contain concrete implementations for framework, persistence, and runtime integration concerns.
- Keep concrete runtime integrations, DI-based dispatching, persistence details, and framework adapters under `Infrastructure`.
- Keep application contracts under `Application`; do not make application abstractions depend on infrastructure implementations.
- Keep domain events and policies in `Domain`; event publishing, persisting, and handler orchestration belongs to `Application.Eventing` and `Infrastructure.Eventing`.
- Keep cross-cutting application contracts under focused namespaces such as `Application.Time`, `Application.Context`, `Application.Caching`, `Application.Idempotency`, `Application.Outbox`, and `Application.Inbox`.
- Add concrete adapters for those contracts under matching `Infrastructure` namespaces.

## Async And Cancellation

- Async methods should end with `Async`.
- Public async or potentially long-running APIs should accept `CancellationToken`.
- Check cancellation at the boundary before doing work when the method accepts a token.
- Return `Task` or `Task<T>` from async abstractions; avoid `async void`.

## Tests

- Use xUnit.
- Test classes should be `public sealed`.
- Test method names should follow the existing `Subject_ShouldExpectedBehavior_WhenCondition` style.
- Keep test doubles private and nested in the test class unless they are reused across test files.

## Tooling

- Keep `EnableNETAnalyzers` enabled and `AnalysisLevel` set to `latest` in projects.
- Keep StyleCop analyzer references for package/library projects.
- Treat `.editorconfig` as the formatting baseline for indentation, spacing, naming, and analyzer preferences.
