#!/usr/bin/env python3
"""The shipped rotations ask the enemy they attack, not the target selected in the game.

CurrentTarget is whatever the player has selected, and Target falls back to the player himself. With a party member
selected, or healed under "Hard target for all actions", both are that member while the rotation keeps attacking an enemy:
boss, time to kill and own debuff are then read off a friend, and Arcane Circle, Battle Voice or
Ogi Namikiri wait for something that never comes (concept 03, "Der Gegner, den du angreifst", A1334). AttackTarget is the
enemy in every case. Upstream writes these rotations too, so a merge can bring the selected target back: this fails then.

Reads code only, comments and strings left out, in the shipped rotations and the job base classes; other authors'
rotations are not checked. ALLOWED holds the places that mean the player's own selection, each with its reason; an entry
nothing uses any more fails as well.

Usage: check_attack_target.py [--self-test]
"""
import re
import sys

import layout

SELECTED = re.compile(r'(?<![\w.])(?:CurrentTarget\b(?!\s*=>)|Target\??\.(?!Target\b))|\bSvc\.Targets\.Target\b')
NOISE = re.compile(r'//[^\n]*|/\*.*?\*/|"(?:\\.|[^"\\\n])*"', re.S)

ALLOWED = {
    ('BLM_Reborn.cs', 'CurrentTarget'): 'manual targeting: the enemies around the target the player selected are counted',
    ('BST_Reborn.cs', 'CurrentTarget'): 'Capture before a fight only on the enemy the player selected himself',
}


def findings(name, text):
    code = NOISE.sub(lambda m: re.sub(r'[^\n]', ' ', m.group()), text)
    return [(code.count('\n', 0, m.start()) + 1, m.group().rstrip('?.')) for m in SELECTED.finditer(code)]


def check(files):
    """files: (name, text) pairs; returns the messages."""
    out, used = [], set()
    for name, text in files:
        lines = text.split('\n')
        for number, what in findings(name, text):
            key = (name, what)
            if key in ALLOWED and (name != 'BST_Reborn.cs' or 'CapturePvE' in lines[number - 1]):
                used.add(key)
                continue
            out.append(f'{name}:{number}: {what} is the target selected in the game, which can be a party member - '
                       f'ask AttackTarget, or after CanUse the action\'s own Target.Target: {lines[number - 1].strip()[:120]}')
    out += [f'{name}: the exception for {what} is no longer used' for name, what in ALLOWED if (name, what) not in used]
    return out


def self_test():
    kept = [('BLM_Reborn.cs', 'if (CurrentTarget == null)'),
            ('BST_Reborn.cs', 'CurrentTarget is { } a && CapturePvE.Target.Target?.GameObjectId == a.GameObjectId')]
    good = ('RPR_Reborn.cs', '// CurrentTarget?.IsDying()\nvar a = AttackTarget?.IsDying(); var b = GluttonyPvE.Target.Target?.IsDying();\n'
            'Name = "Target health."; var t = target.IsDying(); return X.Target.HasStatus();')
    assert not check(kept + [good]), check(kept + [good])
    for bad in ('var a = CurrentTarget?.IsDying() ?? false;', 'if (Target.IsBossFromTTK())', 'x = !Target?.HasStatus(true);',
                'var a = Svc.Targets.Target;', '/* note */ y = CurrentTarget;'):
        assert len(check(kept + [('RPR_Reborn.cs', bad)])) == 1, bad
    assert len(check(kept + [('BST_Reborn.cs', 'HostileOf(CurrentTarget)')])) == 1, 'another reader beside the exception'
    assert len(check(kept[:1])) == 1, 'an exception nothing uses'
    print('self-test ok: the selected target is found in each form, comments, strings, an action\'s own target and the '
          'named exceptions are not, an unused exception is')


def main():
    if '--self-test' in sys.argv:
        self_test()
        return
    files = [p for p in layout.job_files() if not layout.is_third_party(p)]
    if len(files) < 50:
        sys.exit(f'only {len(files)} rotation files found')
    problems = check((p.name, p.read_text(encoding='utf-8-sig')) for p in files)
    if problems:
        print('\n'.join(problems))
        sys.exit(1)
    print(f'ok: {len(files)} files ask the enemy they attack')


if __name__ == '__main__':
    main()
