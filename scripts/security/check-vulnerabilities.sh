#!/usr/bin/env bash
set -euo pipefail

found=0

while IFS= read -r project; do
  echo "Checking $project"
  if ! output="$(dotnet list "$project" package --vulnerable --include-transitive 2>&1)"; then
    echo "$output"
    echo "Vulnerability check could not complete for $project. Ensure NuGet feeds and advisory data are reachable."
    exit 1
  fi

  echo "$output"

  if echo "$output" | grep -E "has the following vulnerable packages|Moderate|High|Critical|Low" >/dev/null; then
    found=1
  fi
done < <(find src packages test -name "*.csproj" -type f | sort)

if [ "$found" -ne 0 ]; then
  echo "Vulnerable package dependency found."
  exit 1
fi

echo "No vulnerable packages found."
