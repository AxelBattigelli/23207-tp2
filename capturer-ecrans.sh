#!/usr/bin/env bash
set -euo pipefail

racine="$(cd "$(dirname "$0")" && pwd)"
sortie="${1:-"$racine/captures"}"

dotnet run --project "$racine/src/Stationnement.Prototype/Stationnement.Prototype.csproj" -- --capturer "$sortie"
echo "Captures écrites dans $sortie"
