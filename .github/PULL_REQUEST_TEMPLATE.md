## Summary

Describe the change and the package or workflow it affects.

Related issue:

<!-- Pull requests should normally be linked to an agreed issue first. -->

## Package Impact

- [ ] `Tat.Boilerplate.SharedKernel`
- [ ] `Tat.Boilerplate.Domain`
- [ ] `Tat.Boilerplate.Application`
- [ ] `Tat.Boilerplate.Infrastructure`
- [ ] `Tat.Boilerplate.AspNetCore`
- [ ] `Tat.Boilerplate.Validation.DataAnnotations`
- [ ] `Tat.Boilerplate.Validation.FluentValidation`
- [ ] Build, packaging, or repository tooling
- [ ] Documentation only

## Checklist

- [ ] I followed `DEVELOPMENT.md`.
- [ ] I added or updated tests when behavior changed.
- [ ] I updated README/package documentation when public API or usage changed.
- [ ] I kept Domain framework-independent.
- [ ] I kept Application contracts independent from Infrastructure implementations.
- [ ] I did not include secrets, tokens, credentials, or sensitive data.

## Verification

Paste the commands run and the result.

```text
dotnet test Tat.Boilerplate.slnx
scripts/hooks/pre-commit.sh
```

## Breaking Changes

State any breaking change or write `None`.
