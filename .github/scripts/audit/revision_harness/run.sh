#!/bin/bash
# Runs the revision store's C# code outside the game against random runs of readings, saves, loads, patches, unreadable
# versions and files, deletions by hand and sessions of an older RSR - the runs of learned_store_model.py, against the
# code instead of the design (concept 13, "Stufe 1") - the locks of stage 4 against an oracle (Locks.cs), the damage over time per game version against one (Dot.cs), and the hits after a tankbuster marker per game version
# against one (Markers.cs), the keys a revision passes through unrevised (Passthrough.cs), and a revision file held by
# another program while the store loads (Program.cs, RunHeld). Needs a .NET SDK that builds net10.0, the .NET 10 runtime and Newtonsoft.Json from the Dalamud
# distribution (.github/scripts/cloud_build.sh --fetch); the pre-push gate runs it after its build, the CI's check runner has neither.
#
#   run.sh               the runs; fails on a broken check
#   run.sh --self-test   each defect in prepare.py's MUTANTS put in: fails when one goes unseen
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
export PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
# In memory where there is room: the runs write thousands of small files, and on a disk they wait for it.
work="$(mktemp -d -p /dev/shm 2>/dev/null || mktemp -d)"
trap 'rm -rf "$work"' EXIT

# Builds the harness into a folder of its own and runs it there: its files under the temporary folder stay apart, so the
# mutants can run beside each other.
run() {
	local dir="$1" runs="$2"
	shift 2
	mkdir -p "$dir/tmp"
	cp "$here/revtest.csproj" "$here/Stubs.cs" "$here/Program.cs" "$here/Locks.cs" "$here/Dot.cs" "$here/Markers.cs" "$here/Passthrough.cs" "$dir/"
	# The clock its report lines read, as the plugin has it (concept 24, "Uhren: Dauern in Weltzeit, Anzeigen in Ortszeit").
	cp "$here/../../../../RotationSolver/Engine/Helpers/LocalClock.cs" "$dir/"
	python3 "$here/prepare.py" "$dir" "$@" || return 2
	dotnet build "$dir/revtest.csproj" -c Release -v q -o "$dir/bin" >"$dir/build.log" 2>&1 || { cat "$dir/build.log"; return 2; }
	TMPDIR="$dir/tmp" dotnet "$dir/bin/revtest.dll" "$runs"
}

# One mutant: caught when the run fails, by a finding or by an exception; one that does not build (2) proves nothing.
mutant() {
	local code=0
	run "$work/m$1" 150 --mutant "$1" >"$work/m$1.log" 2>&1 || code=$?
	rm -rf "${work:?}/m$1"
	case "$code" in
	0) echo "self-test FAILED: mutant $1 went unseen"; return 1 ;;
	2) echo "self-test FAILED: mutant $1 did not build"; tail -5 "$work/m$1.log"; return 1 ;;
	esac
}

if [ "${1:-}" = "--self-test" ]; then
	count="$(python3 -c "import sys; sys.path.insert(0, '$here'); import prepare; print(len(prepare.MUTANTS))")"
	export here work
	export -f run mutant
	seq 0 $((count - 1)) | xargs -P "$(nproc)" -I{} bash -c 'mutant {}'
	echo "self-test ok: each of $count defects is caught"
	exit 0
fi

run "$work/run" 300
