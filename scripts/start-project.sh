#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet clean src/SspQuickBooks.slnx
dotnet build src/SspQuickBooks.slnx
dotnet run --project src/SspQuickBooks.Api