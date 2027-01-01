#!/usr/bin/env bash
# DefenseTrace.log names the commit it was written by, so an uploaded trace can be matched to its code. The commit comes
# from a git call in Directory.Build.props; if that call fails the build still succeeds and the trace says "unknown".
# This makes the failure visible: the generated assembly info has to carry exactly the commit that is checked out.
# The Release build alone: a Debug folder left from another day names another commit.
# One place for the CI (build.yaml) and the pre-push gate (concept 24, "Kosten der CI", option 7, A1190).
set -euo pipefail
expected="$(git rev-parse --short=9 HEAD)"
info="$(find RotationSolver/obj/Release -name 'RotationSolver.AssemblyInfo.cs' | head -n 1)"
if [ -z "$info" ]; then echo "No generated assembly info found for RotationSolver."; exit 1; fi
if ! grep -qF "AssemblyMetadataAttribute(\"SourceCommit\", \"$expected\")" "$info"; then
	cat "$info"; echo "RotationSolver.dll does not name commit $expected."; exit 1
fi
echo "RotationSolver.dll names commit $expected."
