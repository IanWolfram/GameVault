#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

if ! docker info > /dev/null 2>&1; then
    echo "Start Docker Desktop, then run this script again." >&2
    exit 1
fi

if [ ! -f .env ]; then
    (
        umask 077
        printf 'MSSQL_SA_PASSWORD=Gv!%sAa1\n' "$(openssl rand -hex 24)" > .env
    )
fi

set -a
# This is a local file you control; it is excluded from Git.
source ./.env
set +a
: "${MSSQL_SA_PASSWORD:?Set MSSQL_SA_PASSWORD in .env or remove the empty .env and rerun}"

docker compose up --detach --wait --wait-timeout 180 sqlserver

# Override only this process; appsettings.json keeps the Windows LocalDB default.
export ConnectionStrings__GameVaultContext="Server=localhost,14333;Database=GameVaultDb;User Id=sa;Password=${MSSQL_SA_PASSWORD};MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=True"
exec dotnet run --launch-profile http "$@"
