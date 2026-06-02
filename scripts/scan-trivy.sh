#!/usr/bin/env bash
set -euo pipefail

dotnet restore --use-lock-file
trivy fs --scanners vuln --pkg-types library .
trivy fs --scanners vuln,license --pkg-types library --format json -o trivy-report.json .

echo "JSON report written to trivy-report.json"
