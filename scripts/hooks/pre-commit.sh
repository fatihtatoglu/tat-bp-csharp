#!/usr/bin/env bash
set -euo pipefail

solution="Tat.Boilerplate.slnx"

echo "pre-commit: format check"
dotnet restore "$solution"
dotnet format "$solution" --no-restore --verify-no-changes --verbosity minimal

echo "pre-commit: lint/build"
dotnet build "$solution" --no-restore -warnaserror

echo "pre-commit: unit tests"
dotnet test "$solution" --no-build --verbosity minimal
