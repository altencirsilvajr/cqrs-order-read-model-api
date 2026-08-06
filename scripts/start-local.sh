#!/usr/bin/env bash
set -Eeuo pipefail
script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$script_dir/.."
"$script_dir/project-local.sh" start 'api|http://localhost:5242|src/CqrsOrderReadModelApi.Web/CqrsOrderReadModelApi.Web.csproj' 'dashboard|http://localhost:5252|src/CqrsOrderReadModelApi.Dashboard/CqrsOrderReadModelApi.Dashboard.csproj';
echo 'API: http://localhost:5242 | Dashboard: http://localhost:5252'
