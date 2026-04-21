#!/usr/bin/env bash
set -euo pipefail

solution="Tat.Boilerplate.slnx"

echo "pre-push: data leak scan"
scripts/security/scan-secrets.sh

echo "pre-push: dependency vulnerability check"
scripts/security/check-vulnerabilities.sh

echo "pre-push: static code analysis"
dotnet restore "$solution"
dotnet build "$solution" --no-restore -warnaserror
dotnet format analyzers "$solution" --no-restore --verify-no-changes --verbosity minimal
