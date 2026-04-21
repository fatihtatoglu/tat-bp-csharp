#!/usr/bin/env bash
set -euo pipefail

patterns=(
  "AKIA[0-9A-Z]{16}"
  "-----BEGIN (RSA |DSA |EC |OPENSSH |PGP )?PRIVATE KEY-----"
  "(password|passwd|pwd)[[:space:]]*[:=][[:space:]]*[\"']?[^\"'[:space:];]{8,}"
  "(secret|token|api[_-]?key)[[:space:]]*[:=][[:space:]]*[\"']?[A-Za-z0-9_./+=-]{16,}"
  "DefaultEndpointsProtocol=https;AccountName=[^;]+;AccountKey=[A-Za-z0-9+/=]{40,}"
)

exclude_paths=(
  ":(exclude)**/bin/**"
  ":(exclude)**/obj/**"
  ":(exclude)**/*.dll"
  ":(exclude)**/*.pdb"
  ":(exclude)**/*.nupkg"
  ":(exclude)scripts/security/scan-secrets.sh"
)

found=0
for pattern in "${patterns[@]}"; do
  if git grep -nI -E --untracked -e "$pattern" -- . "${exclude_paths[@]}"; then
    found=1
  fi
done

if [ "$found" -ne 0 ]; then
  echo "Potential secret or data leak pattern found. Review the matches above."
  exit 1
fi

echo "No secret patterns found."
