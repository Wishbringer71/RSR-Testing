#!/usr/bin/env python3
"""The casts BossModReborn's fight modules treat as a raidwide or a tankbuster, as RSR's shipped lists (concept 13, "Die
mitgelieferten Listen: Upstream, cactbot und BossModReborn", A1682).

A module that runs predicts these hits itself; the list carries the fights where no module runs, and what only the list
answers: whether a cast is measured, whether it holds a limit break or a channel, whether a heal goes before it. Taken from
BossModReborn (FFXIV-CombatReborn/BossmodReborn, BSD-3-Clause) are the action ids, never its code.

  generate <BossmodReborn checkout>   writes RotationSolver/Engine/Data/Resources/BossModCasts.g.cs from BossMod/Modules:
                                area: the cast bar named by Components.RaidwideCast, RaidwideCasts, RaidwideCastDelay and
                                RaidwideCastsDelay (the delayed ones name the bar first, the hit second: the bar is what RSR
                                reads); tank: SingleTargetCast(s), SingleTargetCastDelay, SingleTargetEventDelay and
                                SingleTargetDelayableCast(s) unless their hint or damage type says something else,
                                CastSharedTankbuster, and BaitAwayCast with `tankbuster: true`. A raidwide that sets
                                everybody to 1 HP is none: no mitigation changes it. Only ids the other shipped
                                lists do not hold; an id called both, by a module or by another list, goes to neither; ids
                                upstream retired from its list stay out, and so does an id most modules that know it do not
                                treat so: Stone (#970) is a tankbuster in one module and trash in six.
  --check                       the file in the tree: sorted, unique, no retired id, none in a second shipped list, every id an
                                enemy action of the Action sheet (xivapi v2; skipped when xivapi cannot be reached), and
                                written from the BossModReborn commit source_versions.json records as evaluated.
  --self-test                   the module reading and the check against constructed cases.

Usage: python3 .github/scripts/audit/bossmod_casts.py generate <dir> | --check | --self-test
"""
import re
import subprocess
import sys
from collections import Counter
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import cactbot_casts  # noqa: E402
import gaze_actions  # noqa: E402

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / 'RotationSolver/Engine/Data/Resources/BossModCasts.g.cs'
UPSTREAM = ROOT / 'RotationSolver/Engine/Data/Resources/ActionLists.cs'
REPO = 'FFXIV-CombatReborn/BossmodReborn'
AREA, TANK = 'HostileCastingArea', 'HostileCastingTank'

CALL = re.compile(r'Components\.(RaidwideCasts?|RaidwideCasts?Delay|SingleTargetCasts?|SingleTargetCastDelay|SingleTargetEventDelay'
                  r'|SingleTargetDelayableCasts?|CastSharedTankbuster|BaitAwayCast)\(\s*module\s*,')
AID_REF = re.compile(r'\(uint\)AID\.(\w+)')
HINT = re.compile(r'"([^"]*)"')
TO_ONE_HP = re.compile(r'hp (?:set|reduced) to 1\b', re.I)
DAMAGE_TYPE = re.compile(r'PredictedDamageType\.(\w+)')


def arguments(text, start):
    """The top-level arguments from `start` to the call's closing parenthesis."""
    depth, quoted, current, found = 0, False, '', []
    for i in range(start, len(text)):
        c = text[i]
        if quoted:
            quoted = c != '"'
        elif c == '"':
            quoted = True
        elif c in '([{':
            depth += 1
        elif c in ')]}':
            if depth == 0:
                found.append(current)
                return [a.strip() for a in found]
            depth -= 1
        elif c == ',' and depth == 0:
            found.append(current)
            current = ''
            continue
        current += c
    return []


def kind_of(component, args):
    """The list a component's cast belongs to, or None when it says neither."""
    rest = ' , '.join(args[1:])
    if component.startswith('Raidwide'):
        return None if TO_ONE_HP.search(rest) else AREA
    if component == 'CastSharedTankbuster':
        return TANK
    if component == 'BaitAwayCast':
        return TANK if re.search(r'\btankbuster\s*:\s*true\b', rest) else None
    damage = DAMAGE_TYPE.search(rest)
    if damage and damage.group(1) != 'Tankbuster':
        return None
    hint = HINT.search(rest)
    return TANK if hint is None or 'tankbuster' in hint.group(1).lower() else None


def read_module(text, values):
    """{list name: set of ids} one file announces, its action names resolved with `values`."""
    found = {AREA: set(), TANK: set()}
    for call in CALL.finditer(text):
        args = arguments(text, call.end())
        kind = kind_of(call.group(1), args) if args else None
        if kind is not None:
            found[kind].update(values[name] for name in AID_REF.findall(args[0]) if values.get(name))
    return found


def collect(checkout):
    """Every module file with the actions of its own enum, or those of the nearest folder that declares one."""
    root = Path(checkout) / 'BossMod/Modules'
    texts = {p: p.read_text(encoding='utf-8-sig') for p in sorted(root.rglob('*.cs'))}
    folders = {}
    for path, text in texts.items():
        if gaze_actions.AID_ENUM.search(text) and not CALL.search(text):
            folders.setdefault(path.parent, []).append(text)
    known = Counter()
    for text in texts.values():
        known.update(set(gaze_actions.aid_values([text]).values()))
    named = {AREA: Counter(), TANK: Counter()}
    unresolved = 0
    for path, text in texts.items():
        if not CALL.search(text):
            continue
        values = gaze_actions.aid_values([text])
        folder = path.parent
        while not values and folder != root.parent:
            values = gaze_actions.aid_values(folders.get(folder, []))
            folder = folder.parent
        unresolved += 0 if values else 1
        for name, ids in read_module(text, values).items():
            named[name].update(ids)
    return {name: mostly(counts, known) for name, counts in named.items()}, unresolved


def mostly(named, known):
    """The ids at least half of the modules that declare them treat this way."""
    return {x for x, count in named.items() if 2 * count >= known[x]}


def shipped_elsewhere():
    """{list name: ids} the other two shipped lists hold."""
    upstream = cactbot_casts.parse_generated(re.sub(r'//[^\n]*', '', UPSTREAM.read_text(encoding='utf-8-sig')))
    cactbot = cactbot_casts.parse_generated(cactbot_casts.OUT.read_text(encoding='utf-8-sig'))
    return {name: set(upstream[name] or []) | set(cactbot[name] or []) for name in (AREA, TANK)}


def select(lists, shipped, retired):
    """What this list adds: ids no other list holds, none called both kinds, none retired."""
    area_any, tank_any = lists[AREA] | shipped[AREA], lists[TANK] | shipped[TANK]
    return {AREA: lists[AREA] - shipped[AREA] - tank_any - retired.get(AREA, set()),
            TANK: lists[TANK] - shipped[TANK] - area_any - retired.get(TANK, set())}


def render(lists, source):
    lines = [
        '// <auto-generated>',
        f'// Written by .github/scripts/audit/bossmod_casts.py from {source}; do not edit, generate it again.',
        '// </auto-generated>',
        'namespace RotationSolver.Engine.Data.Resources;',
        '',
        '/// <summary>',
        '/// The casts BossModReborn\'s modules treat as a raidwide or a tankbuster and neither upstream\'s lists nor cactbot\'s hold',
        '/// (concept 13, "Die mitgelieferten Listen: Upstream, cactbot und BossModReborn", A1682).',
        '/// </summary>',
        'internal static class BossModCasts',
        '{',
    ]
    for i, name in enumerate((AREA, TANK)):
        ids = sorted(lists[name])
        lines += [f'\tpublic static readonly uint[] {name} =', '\t[']
        lines += ['\t\t' + ', '.join(str(x) for x in ids[start:start + 10]) + ',' for start in range(0, len(ids), 10)]
        lines += ['\t];'] + ([''] if i == 0 else [])
    return '\n'.join(lines + ['}']) + '\n'


def problems(lists, shipped, retired, rows):
    found = cactbot_casts.problems(lists, retired, rows)
    area, tank = set(lists[AREA] or []), set(lists[TANK] or [])
    for name, own in ((AREA, area), (TANK, tank)):
        for x in sorted(own & shipped[name]):
            found.append(f'{name}: {x} is in another shipped list already')
    for x in sorted((area & (tank | shipped[TANK])) | (tank & shipped[AREA])):
        found.append(f'{x} is listed as a raidwide and as a tankbuster')
    return found


def check(fetch=cactbot_casts.fetch_json):
    text = OUT.read_text(encoding='utf-8')
    lists = cactbot_casts.parse_generated(text)
    retired = cactbot_casts.retired_ids(cactbot_casts.CONFIG.read_text(encoding='utf-8'))
    rows = cactbot_casts.sheet_rows({x for ids in lists.values() for x in ids or []}, fetch)
    found = problems(lists, shipped_elsewhere(), retired, rows)
    old = cactbot_casts.stale(text, REPO, cactbot_casts.recorded_versions())
    if old:
        found.append(old)
    for p in found:
        print(p)
    if rows is None:
        print('xivapi is not reachable: the ids were not held against the Action sheet this run.')
    if not found:
        print(f'{OUT.relative_to(ROOT)}: ' + ', '.join(f'{n} {len(v)}' for n, v in lists.items())
              + ' cast(s), sorted, unique, in no other list, none retired' + ('' if rows is None else ', every one an enemy action') + '.')
    return 1 if found else 0


def self_test():
    values = {n: i for i, n in enumerate(['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N'], 1)}
    text = '''
sealed class One(BossModule module) : Components.RaidwideCast(module, (uint)AID.A);
sealed class Two(BossModule module) : Components.RaidwideCasts(module, [(uint)AID.B, (uint)AID.C], "Raidwide, x3");
sealed class Three(BossModule module) : Components.RaidwideCastDelay(module, (uint)AID.D, (uint)AID.E, 1.2d);
sealed class Four(BossModule module) : Components.SingleTargetCast(module, (uint)AID.F);
sealed class Five(BossModule module) : Components.SingleTargetCast(module, (uint)AID.G, "Single target damage");
sealed class Six(BossModule module) : Components.SingleTargetDelayableCast(module, (uint)AID.H, damageType: AIHints.PredictedDamageType.Raidwide);
sealed class Seven(BossModule module) : Components.BaitAwayCast(module, (uint)AID.I, new AOEShapeCircle(5f), true, tankbuster: true);
sealed class Eight(BossModule module) : Components.BaitAwayCast(module, (uint)AID.J, new AOEShapeCircle(5f), true);
sealed class Nine(BossModule module) : Components.CastSharedTankbuster(module, (uint)AID.K, 6f);
sealed class Ten(BossModule module) : Components.SimpleAOEs(module, (uint)AID.L, 6f);
sealed class Eleven(BossModule module) : Components.SingleTargetCast(module, (uint)AID.M, "TankBuster (x2)");
sealed class Twelve(BossModule module) : Components.RaidwideCast(module, (uint)AID.N, "HP set to 1, heal everyone to full!");
'''
    found = read_module(text, values)
    assert found == {AREA: {1, 2, 3, 4}, TANK: {6, 9, 11, 13}}, found
    assert read_module(text, {}) == {AREA: set(), TANK: set()}
    assert mostly(Counter({970: 1, 5497: 1, 2466: 2}), Counter({970: 7, 5497: 2, 2466: 2})) == {5497, 2466}
    chosen = select({AREA: {1, 2, 3, 4, 5}, TANK: {2, 6, 7, 8}}, {AREA: {1, 6}, TANK: {7, 3}}, {AREA: {4}, TANK: set()})
    assert chosen == {AREA: {5}, TANK: {8}}, chosen
    lists = cactbot_casts.parse_generated(render(chosen, 'FFXIV-CombatReborn/BossmodReborn 5fba58d03 2026-12-28'))
    assert lists == {AREA: [5], TANK: [8]}, lists
    empty = {AREA: set(), TANK: set()}
    assert not problems(lists, empty, {}, {5: False, 8: False})
    assert problems(lists, {AREA: {5}, TANK: set()}, {}, None) == [f'{AREA}: 5 is in another shipped list already']
    assert problems(lists, {AREA: {8}, TANK: set()}, {}, None) == ['8 is listed as a raidwide and as a tankbuster']
    assert problems(lists, empty, {}, {5: True, 8: False}) == [f'{AREA}: 5 is a player action']
    print('self-test ok: raidwide and tankbuster components give their cast bars, a delayed one not its hit, a hint or damage type '
          'that says otherwise, a hit to 1 HP and a plain bait none; an id called both kinds, held elsewhere, retired or trash in most modules stays out; the file '
          'round-trips; double and player-action entries are reported')
    return 0


def main(argv):
    if argv[:1] == ['--self-test']:
        return self_test()
    if argv[:1] == ['--check']:
        return check()
    if len(argv) == 2 and argv[0] == 'generate':
        commit = subprocess.run(['git', '-C', argv[1], 'log', '-1', '--format=%h %cs'], capture_output=True, text=True).stdout.strip()
        retired = cactbot_casts.retired_ids(cactbot_casts.CONFIG.read_text(encoding='utf-8'))
        read, unresolved = collect(argv[1])
        lists = select(read, shipped_elsewhere(), retired)
        OUT.write_text(render(lists, f'{REPO} {commit}'), encoding='utf-8')
        print(f'{OUT.relative_to(ROOT)}: ' + ', '.join(f'{n} {len(lists[n])} of {len(read[n])} read' for n in (AREA, TANK))
              + f'; {unresolved} file(s) without an action enum')
        return 0
    print(__doc__)
    return 2


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
