#!/bin/bash
# Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler": the settings store of the built plugin, run outside the
# game. The build does not notice a setting without a node; in the game the store then throws at start, every setting is at
# its default and nothing is saved. Run after cloud_build.sh, in the pre-push gate and in build.yaml.
#
#   .github/tools/settingscheck/run.sh          self-test, then the plugin in bin/Release
#   .github/tools/settingscheck/run.sh <file>   also: the values of that settings file before and after the import
set -euo pipefail
root="$(cd "$(dirname "$0")/../../.." && pwd)"
export PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dalamud="${DALAMUD_HOME:-$HOME/.xlcore/dalamud/Hooks/dev}"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
dotnet build -c Release "$root/.github/tools/settingscheck/settingscheck.csproj" -nologo -v q -o "$work/tool" >"$work/build.log" 2>&1 \
	|| { cat "$work/build.log"; exit 2; }
dotnet "$work/tool/settingscheck.dll" "$root/bin/Release" "$dalamud" "$work" "$@"
