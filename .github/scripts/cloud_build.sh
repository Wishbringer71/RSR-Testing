#!/bin/bash
# Builds the plugin in a Linux cloud session, so a compiler error shows in the session instead of on the Windows
# runner of the CI. A fresh session has neither .NET nor Dalamud; this fetches what is missing - the newest .NET SDK
# (DOTNET_SDK_CHANNEL below) and the .NET 10 runtime the plugin and the own tools run on into $HOME/.dotnet, the Dalamud distribution into $HOME/.xlcore/dalamud/Hooks/dev, where the projects look on Linux
# (DalamudLibPath) - and builds RotationSolver in Release.
# Done by hand since A331 (22.10.2026); written down after Retainer-Repricer's tools/cloud-build.sh (27.10.2026, A423).
#
#   .github/scripts/cloud_build.sh            fetch what is missing, build
#   .github/scripts/cloud_build.sh --fetch    only fetch
#   .github/scripts/cloud_build.sh --generator  fetch what is missing, build the game-data generator
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
export PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dalamud="${DALAMUD_HOME:-$HOME/.xlcore/dalamud/Hooks/dev}"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

# The newest stable SDK builds - a newer release brings fixes and features (concept 24, "Abhängigkeiten auf dem
# neuesten Stand", A1073); check_package_updates.py holds this channel at it. The plugin still targets net10.0, because
# Dalamud runs .NET 10, so that runtime comes along for the tools that run beside it (refscan, revision_harness).
DOTNET_SDK_CHANNEL=11.0
DOTNET_RUNTIME_CHANNEL=10.0
if ! command -v dotnet >/dev/null || ! dotnet --list-sdks | grep -q "^${DOTNET_SDK_CHANNEL%.0}\."; then
	echo "fetching the .NET SDK $DOTNET_SDK_CHANNEL into $HOME/.dotnet"
	curl -sSL https://dot.net/v1/dotnet-install.sh -o "$work/dotnet-install.sh"
	bash "$work/dotnet-install.sh" --channel "$DOTNET_SDK_CHANNEL" --install-dir "$HOME/.dotnet" >/dev/null
fi
if ! dotnet --list-runtimes | grep -q "^Microsoft.NETCore.App ${DOTNET_RUNTIME_CHANNEL%.0}\."; then
	echo "fetching the .NET runtime $DOTNET_RUNTIME_CHANNEL into $HOME/.dotnet"
	curl -sSL https://dot.net/v1/dotnet-install.sh -o "$work/dotnet-install.sh"
	bash "$work/dotnet-install.sh" --channel "$DOTNET_RUNTIME_CHANNEL" --runtime dotnet --install-dir "$HOME/.dotnet" >/dev/null
fi
# The distribution's current version against the one fetched last: a copy fetched once stayed while the CI and the
# player built against newer Dalamud - 15.0.4.0 from 10.11.2026 here, 15.0.4.1 there (A972). Offline the copy stays.
latest="$(curl -sSL --max-time 20 https://goatcorp.github.io/dalamud-distrib/version 2>/dev/null || true)"
if [ ! -f "$dalamud/Dalamud.dll" ] || { [ -n "$latest" ] && [ "$latest" != "$(cat "$dalamud/.distrib-version" 2>/dev/null)" ]; }; then
	echo "fetching the Dalamud distribution into $dalamud"
	mkdir -p "$dalamud"
	curl -sSL https://goatcorp.github.io/dalamud-distrib/latest.zip -o "$work/dalamud.zip"
	unzip -q -o "$work/dalamud.zip" -d "$dalamud"
	[ -n "$latest" ] && printf '%s' "$latest" > "$dalamud/.distrib-version"
fi
echo "dotnet $(dotnet --version), Dalamud in $dalamud ($(cat "$dalamud/.distrib-version" 2>/dev/null || echo "version not recorded"))"
[ "${1:-}" = "--fetch" ] && exit 0

cd "$root"
# The CI's compiler switches (build.yaml calls this script too, A895): obsolete members, banned APIs, the documentation
# and reads before initialization fail the build here as there.
if [ "${1:-}" = "--generator" ]; then
	dotnet build -c Release RotationSolver.GameData/RotationSolver.GameData.csproj -nologo -v q \
		-warnaserror:CS0618,CS0612,CS0419,CS1570,CS1571,CS1572,CS1573,CS1574,CS1734
	exit
fi
# RS008: a text of today without a translation (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache"). main
# takes upstream's new texts in before they are translated in the working branch; there it stays a warning.
dotnet run Localization/Fork/SelfTest.cs
# RS010: a start value that depends on the order in which the build lists the files (concept 24, "Prüfungen der Struktur
# und Messung im Kampf"). An error in every build, the player's included; the self-test keeps the rule itself honest.
dotnet run .github/tools/initorder/SelfTest.cs
# A branch of a rotation no level reaches (concept 04, "A2′ · Wächter gegen widersprüchliche Level-Prädikate"). On main,
# where upstream's code arrives before it is judged, a finding is only printed.
dotnet run .github/tools/levelgates/LevelGates.cs --self-test
dotnet run .github/tools/levelgates/LevelGates.cs RotationSolver/Rotations .github/tools/levelgates/action_levels.json \
	.github/tools/levelgates/known.json || [ -n "${RSR_TEXTS_MAY_LACK_TRANSLATION:-}" ]
# The Beastmaster's TP plan against the rule it replaced (concept 01, "Die Rotation als Ganzes: Wohin die TP gehen").
dotnet run .github/tools/tpplan/TPPlan.cs --self-test

# Every function has a description that is no older than its code (concept 27). main takes upstream in first.
dotnet run .github/tools/funcdocs/FuncDocs.cs --self-test
python3 .github/scripts/audit/function_docs.py --self-test
python3 .github/scripts/audit/function_docs.py check ${RSR_TEXTS_MAY_LACK_TRANSLATION:+--report}
# As the release restores it (publish.yaml): a lock file that no longer fits its project fails here, not there.
dotnet restore --locked-mode RotationSolver/RotationSolver.csproj -v q
translations=",RS008"
[ -n "${RSR_TEXTS_MAY_LACK_TRANSLATION:-}" ] && translations=""
dotnet build -c Release RotationSolver/RotationSolver.csproj "-p:SolutionDir=$root/" -nologo -v q \
	-warnaserror:CS0618,CS0612,RS0030,CS0419,CS1570,CS1571,CS1572,CS1573,CS1574,CS1734,CS8600,CS8601,CS8602,CS8603,CS8604$translations
