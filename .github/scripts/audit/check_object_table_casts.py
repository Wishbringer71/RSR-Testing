#!/usr/bin/env python3
"""Guard against reading a figure's cast from a loop over the whole object table without HasNativeState.

Dalamud's IsCasting and the other cast getters read Struct->GetCastInfo() unchecked. A figure whose class gives no cast
info throws a NullReferenceException there, and the target update ends for that frame (A291). The target lists leave
such figures out (ObjectHelper.HasNativeState); a loop straight over Svc.Objects sees every figure of the game. One
such loop came back in ActionPenaltyWatch.Update and threw twice in his session of 06.12.2026 (A1028).

Reported: a `foreach (var x in Svc.Objects)` whose body reads a cast getter and does not call HasNativeState.
Not caught: a cast getter read in a function the loop calls (concept 24, A1028: none found but LongestCopy, which catches).

Usage: check_object_table_casts.py [--self-test]
"""

import re
import sys
from pathlib import Path

ROOTS = [Path('RotationSolver')]
LOOP = re.compile(r'foreach\s*\(\s*var\s+\w+\s+in\s+(?:ECommons\.DalamudServices\.)?Svc\.Objects\s*\)')
CAST = re.compile(r'\.(IsCasting|IsCastInterruptible|CastActionId|CastActionType|CastTargetObjectId|CurrentCastTime|'
                  r'TotalCastTime|BaseCastTime|CastRotation|CastLocation)\b')
GUARD = re.compile(r'\bHasNativeState\s*\(')


def body_after(text, start):
    """The loop's body from its first brace to the matching one, or the single statement up to ';'."""
    i = start
    while i < len(text) and text[i] not in '{;':
        i += 1
    if i >= len(text) or text[i] == ';':
        return text[start:i + 1]
    depth = 0
    for j in range(i, len(text)):
        depth += {'{': 1, '}': -1}.get(text[j], 0)
        if depth == 0:
            return text[i:j + 1]
    return text[i:]


def findings(text):
    """(line, getter) for each unguarded loop."""
    found = []
    for loop in LOOP.finditer(text):
        body = body_after(text, loop.end())
        read = CAST.search(body)
        if read and not GUARD.search(body):
            found.append((text.count('\n', 0, loop.start()) + 1, read.group(1)))
    return found


def self_test():
    bad = "foreach (var obj in Svc.Objects)\n{\n if (obj is IBattleChara c && c.IsCasting) {}\n}"
    good = "foreach (var obj in Svc.Objects)\n{\n if (obj is IBattleChara c && c.HasNativeState() && c.IsCasting) {}\n}"
    nested = "foreach (var o in ECommons.DalamudServices.Svc.Objects)\n{\n if (x) { var id = c.CastActionId; }\n}"
    other = "foreach (var obj in Svc.Objects)\n{\n if (obj.OwnerId == id) { n++; }\n}\nvar a = b.IsCasting;"
    assert findings(bad) == [(1, 'IsCasting')], findings(bad)
    assert findings(good) == [], "a guarded loop passes"
    assert findings(nested) == [(1, 'CastActionId')], "the fully named table and a nested block are read"
    assert findings(other) == [], "a getter after the loop is not the loop's"
    print("self-test ok: an unguarded cast read in a loop over the table is found; a guarded one, one after the loop pass")


def main(argv):
    if '--self-test' in argv:
        self_test()
        return 0
    self_test()
    bad = []
    for root in ROOTS:
        for path in sorted(root.rglob('*.cs')):
            for line, getter in findings(path.read_text(encoding='utf-8', errors='replace')):
                bad.append(f"{path}:{line}: reads {getter} in a loop over Svc.Objects without HasNativeState")
    for entry in bad:
        print(entry)
    if bad:
        print(f"{len(bad)} loop(s) over the object table read a cast without HasNativeState (concept 24, A291, A1028).")
        return 1
    print("No loop over the object table reads a cast without HasNativeState.")
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
