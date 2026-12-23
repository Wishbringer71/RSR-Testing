#!/usr/bin/env python3
"""The actions BossModReborn's fight modules treat as gazes, as RSR's list of gaze casts (concept 03, "Blicke ohne
Kennzeichen, aus BossModReborns Modulen", A772).

The sheet marks a gaze only sometimes (Action.VFX 25); Beatrice's Death Foreseen (#29821, #29828) carries fight-specific
cast effects instead. BossModReborn (FFXIV-CombatReborn/BossmodReborn, BSD-3-Clause) names gazes per fight with
`Components.CastGaze(module, (uint)AID.X ...)` and `Components.CastGazes(module, [(uint)AID.X, ...] ...)`; only these facts
are taken - which action ids, and whether the gaze is inverted (the player must look at it) - never its code.

Gazes a module builds itself (`GenericGaze`, A776) place the eye or decide the inversion at runtime: at a created figure,
by an icon, a status or an animation. RSR cannot read those, so their ids go to `Unsure` and count as no gaze, even with
the gaze mark or a gaze's name. A class that inverts nothing and puts the eye where its cast happens (`spell.LocXZ` in
`OnCastStarted`, without a module setting), or at the caster's position with the end of its bar (A1419), gives its cast
ids to `Gazes`; one that lands a set time after the bar stays unsure, since RSR would let go of the turn too early. RSR places the eye at the caster, at the cast's
location only for a ground-targeted action; the packet's place is the caster's for these (concept 13, A786, A789).

`Others` (A1265) are the enemy actions without a cast mark that carry a gaze's name but are another attack: a module reads
the id with a component for areas, single targets, raidwides or stacks. With it go the ids of the same module and sheet
name - the visible bar whose helper hits - unless one of that name there is a gaze, and twins on the sheet with the same
name, shape, range and cast time (the mechanic in another difficulty). A component that only counts casts says nothing.

  generate <BossmodReborn checkout>   writes RotationSolver/Engine/Data/Resources/GazeActions.g.cs.
  --check       the file in the tree: ids ascending and unique, none in both lists, every id an enemy action of the
                Action sheet (xivapi v2; skipped when xivapi cannot be reached), and written from the BossModReborn
                commit source_versions.json records as evaluated - recording a newer one without generating again
                left 15 gazes out for a month (A1054).
  --self-test   the module reading and the check against constructed cases.

Usage: python3 .github/scripts/audit/gaze_actions.py generate <bmr> | --check | --self-test
"""
import itertools
import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / 'RotationSolver/Engine/Data/Resources/GazeActions.g.cs'
VERSIONS = ROOT / '.github/scripts/audit/source_versions.json'
API = 'https://v2.xivapi.com/api'

AID_ENUM = re.compile(r'enum\s+AID\b[^{]*\{(.*?)\}', re.S)
ENUM_ENTRY = re.compile(r'\b(\w+)\s*=\s*(0x[0-9A-Fa-f]+|\d+)\b')
CAST_GAZE = re.compile(r'Components\.CastGaze\(\s*module\s*,\s*\(uint\)AID\.(\w+)\s*(\)|,(.*?)\)\s*[;{])', re.S)
CAST_GAZES = re.compile(r'Components\.CastGazes\(\s*module\s*,\s*\[(.*?)\](.*?)\)\s*[;{]', re.S)
AID_REF = re.compile(r'\(uint\)AID\.(\w+)')
LIST = re.compile(r'internal static readonly HashSet<uint> (\w+) =\s*\[([0-9, \n\t]*)\];')
GENERIC = re.compile(r'class (\w+)\([^)]*\)\s*:\s*Components\.GenericGaze\b')
NEXT_CLASS = re.compile(r'\n(?:(?:sealed|public|internal|abstract|private)\s+)*class \w+')
LISTS = ('Gazes', 'Inverted', 'Unsure', 'Others')
COMPONENT = re.compile(r'Components\.(\w+)\(\s*module\s*,\s*(\[.*?\]|\(uint\)AID\.\w+)', re.S)
# Components that say nothing about what the attack is, and the gaze ones.
SAYS_NOTHING = {'CastGaze', 'CastGazes', 'GenericGaze', 'CastCounter', 'CastCounterMulti', 'CastHint', 'CastHints'}
SHEET_FIELDS = 'Name,VFX@as(raw),Omen@as(raw),CastType,EffectRange,Cast100ms,IsPlayerAction'
GAZE_VFX = 25


def aid_values(texts):
    """{name: id} from every `enum AID` in the texts (one module directory shares its enums)."""
    values = {}
    for text in texts:
        for block in AID_ENUM.findall(text):
            for name, value in ENUM_ENTRY.findall(block):
                values[name] = int(value, 0)
    return values


def inverted(rest):
    """Whether the arguments after the action make the gaze inverted: `inverted: true` or `true` as the next one."""
    if rest is None:
        return False
    rest = rest.strip()
    return bool(re.search(r'\binverted\s*:\s*true\b', rest)) or bool(re.match(r'true\b', rest))


def generic_classes(text):
    """(name, body) of every class in the text that derives from `Components.GenericGaze`."""
    found = []
    for m in GENERIC.finditer(text):
        rest = NEXT_CLASS.search(text, m.end())
        found.append((m.group(1), text[m.start():rest.start() if rest else len(text)]))
    return found


def method(body, name):
    """The body of the override `name` in a class body, '' when it has none."""
    m = re.search(r'override void ' + name + r'\b[^{]*\{', body)
    if not m:
        return ''
    depth, i = 1, m.end()
    while depth and i < len(body):
        depth += {'{': 1, '}': -1}.get(body[i], 0)
        i += 1
    return body[m.end():i]


def at_caster(body, started):
    """Whether a gaze class puts the eye at the position of whoever casts, ending with the bar: in `OnCastStarted`, or over
    a list that method fills with the casters."""
    if re.search(r'new\(\s*caster\.Position\s*,\s*Module\.CastFinishAt\(\s*spell\s*\)', started):
        return True
    for kept in re.findall(r'(\w+)\.Add\(\s*caster\s*\)', started):
        for m in re.finditer(r'foreach\s*\(\s*var\s+(\w+)\s+in\s+' + kept + r'\s*\)', body):
            if re.search(r'new\(\s*' + m.group(1) + r'\.Position\s*,\s*Module\.CastFinishAt\(\s*\w+\s*\)', body[m.end():]):
                return True
    return False


def read_modules(texts):
    """(gazes, inverted gazes, unsure, unresolved names) for the texts of one module directory."""
    values = aid_values(texts)
    gazes, inverse, unsure, unknown = set(), set(), set(), []
    for text in texts:
        for name, _, rest in CAST_GAZE.findall(text):
            target = inverse if inverted(rest) else gazes
            if name in values:
                target.add(values[name])
            else:
                unknown.append(name)
        for names, rest in CAST_GAZES.findall(text):
            target = inverse if inverted(rest.lstrip(', ')) else gazes
            for name in AID_REF.findall(names):
                if name in values:
                    target.add(values[name])
                else:
                    unknown.append(name)
        for _, body in generic_classes(text):
            ids = {values[n] for n in AID_REF.findall(body) if n in values}
            started = method(body, 'OnCastStarted')
            at_cast = set()
            if (not re.search('invert', body, re.I) and not re.search(r'config', started, re.I)
                    and ('spell.LocXZ' in started or at_caster(body, started))):
                at_cast = {values[n] for n in AID_REF.findall(started + method(body, 'OnCastFinished')) if n in values}
            gazes |= at_cast
            unsure |= ids - at_cast
    return gazes, inverse, unsure, unknown


def other_attacks(texts, values):
    """The ids the module reads with a component for another kind of attack."""
    found = set()
    for text in texts:
        for component, names in COMPONENT.findall(text):
            if component not in SAYS_NOTHING:
                found |= {values[n] for n in AID_REF.findall(names) if n in values}
    return found


def namesakes(modules, rows, gazes, inverse, unsure):
    """The enemy actions without a cast mark and listed nowhere that share a gaze's name and are another attack.
    `modules`: (every id of a module directory's enums, the ids it reads as another attack)."""
    listed = gazes | inverse | unsure

    def marked(n):
        return rows[n]['VFX@as(raw)'] == GAZE_VFX or n in gazes or n in inverse

    names = {row['Name'] for n, row in rows.items() if row['Name'] and not row['IsPlayerAction'] and n not in unsure and marked(n)}
    candidates = {n for n, row in rows.items() if row['Name'] in names and not row['IsPlayerAction']
                  and row['VFX@as(raw)'] == 0 and n not in listed}
    found = set()
    for ids, others in modules:
        named = {n for n in ids if n in rows}
        for name in {rows[n]['Name'] for n in others & candidates}:
            same = {n for n in named if rows[n]['Name'] == name}
            if not any(marked(n) or n in unsure for n in same):
                found |= same & candidates

    def shape(n):
        return tuple(rows[n][k] for k in ('Name', 'CastType', 'EffectRange', 'Cast100ms'))

    shapes = {shape(n) for n in found if rows[n]['Cast100ms']}
    return found | {n for n in candidates if shape(n) in shapes}


def sheet(fetch):
    """Every row of the Action sheet with the fields `namesakes` reads; None where a page cannot be read."""
    rows, after = {}, 0
    while True:
        answer = fetch(f'{API}/sheet/Action?limit=500&after={after}&language=en&fields={SHEET_FIELDS}')
        if answer is None:
            return None
        page = answer.get('rows', [])
        if not page:
            return rows
        for row in page:
            rows[row['row_id']] = row['fields']
        after = page[-1]['row_id']


def modules_of(bmr):
    found = []
    for directory in sorted({p.parent for p in (bmr / 'BossMod/Modules').rglob('*.cs')}):
        texts = [p.read_text(encoding='utf-8', errors='replace') for p in sorted(directory.glob('*.cs'))]
        values = aid_values(texts)
        found.append((set(values.values()), other_attacks(texts, values)))
    return found


def collect(bmr):
    gazes, inverse, unsure, unknown = set(), set(), set(), []
    for directory in sorted({p.parent for p in (bmr / 'BossMod/Modules').rglob('*.cs')}):
        texts = [p.read_text(encoding='utf-8', errors='replace') for p in sorted(directory.glob('*.cs'))]
        g, i, u, n = read_modules(texts)
        gazes |= g
        inverse |= i
        unsure |= u
        unknown.extend(f'{directory.relative_to(bmr)}: {x}' for x in n)
    return gazes - inverse, inverse, unsure - gazes - inverse, unknown


def render(gazes, inverse, unsure, others, source):
    def block(name, ids, doc):
        lines = [f'\t/// <summary>{doc}</summary>', f'\tinternal static readonly HashSet<uint> {name} =', '\t[']
        ordered = sorted(ids)
        for i in range(0, len(ordered), 10):
            lines.append('\t\t' + ', '.join(str(n) for n in ordered[i:i + 10]) + ',')
        lines.append('\t];')
        return lines

    lines = [
        '// <auto-generated>',
        f'// Written by .github/scripts/audit/gaze_actions.py from {source}; do not edit, generate it again.',
        '// </auto-generated>',
        'namespace RotationSolver.Engine.Data.Resources;',
        '',
        '/// <summary>',
        '/// The actions BossModReborn\'s fight modules treat as gazes (concept 03, "Blicke ohne Kennzeichen, aus BossModReborns',
        '/// Modulen", A772, A776): ids only, from its CastGaze and CastGazes components and its own gaze classes.',
        '/// </summary>',
        'internal static class GazeActions',
        '{',
    ]
    lines += block('Gazes', gazes, 'Gazes that hit whoever looks at the caster.')
    lines.append('')
    lines += block('Inverted', inverse, 'Inverted gazes, which hit whoever looks away from the caster.')
    lines.append('')
    lines += block('Unsure', unsure, 'Ids the modules use only in gazes they build at runtime (eye elsewhere, inversion '
                   'by icon, status or animation): no gaze for RSR.')
    lines.append('')
    lines += block('Others', others, 'Attacks of another kind that only share a gaze\'s name (A1265): no gaze for RSR.')
    lines.append('}')
    return '\n'.join(lines) + '\n'


def parse_generated(text):
    return {name: [int(n) for n in re.findall(r'\d+', body)] for name, body in LIST.findall(text)}


def fetch_json(url):
    try:
        out = subprocess.run(['curl', '-sS', '--max-time', '30', url], capture_output=True, text=True)
        return json.loads(out.stdout) if out.returncode == 0 and out.stdout else None
    except (OSError, ValueError):
        return None


def problems(lists, rows):
    found = []
    for name in LISTS:
        ids = lists.get(name)
        if ids is None:
            found.append(f'{name}: list missing')
            continue
        if ids != sorted(set(ids)):
            found.append(f'{name}: not ascending and unique')
        if rows is not None and name != 'Unsure':
            for n in ids:
                row = rows.get(n)
                if row is None:
                    found.append(f'{name}: {n} is no row of the Action sheet')
                elif row.get('IsPlayerAction'):
                    found.append(f'{name}: {n} is a player action')
    for a, b in itertools.combinations(LISTS, 2):
        both = set(lists.get(a, [])) & set(lists.get(b, []))
        if both:
            found.append(f'in {a} and {b}: {sorted(both)}')
    if not lists.get('Gazes'):
        found.append('no gaze read')
    return found




def stale(text, versions):
    """The file's source commit against the BossModReborn commit recorded in source_versions.json."""
    m = re.search(r'from FFXIV-CombatReborn/BossmodReborn ([0-9a-f]{7,40}) ', text)
    recorded = next((s.get('commit', '') for s in versions.get('sources', [])
                     if s.get('repo') == 'FFXIV-CombatReborn/BossmodReborn'), None)
    if m is None:
        return ['no BossModReborn commit in the header']
    if recorded is None:
        return ['no BossModReborn entry in source_versions.json']
    if not recorded.startswith(m.group(1)):
        return [f'written from BossModReborn {m.group(1)}, source_versions.json records {recorded[:9]}: generate it again']
    return []


def sheet_rows(ids, fetch):
    rows = {}
    ordered = sorted(ids)
    for i in range(0, len(ordered), 100):
        chunk = ordered[i:i + 100]
        answer = fetch(f"{API}/sheet/Action?rows={','.join(str(n) for n in chunk)}&fields=IsPlayerAction")
        if answer is None:
            return None
        for row in answer.get('rows', []):
            rows[row['row_id']] = row.get('fields', {})
    return rows


def check(fetch=fetch_json):
    text = OUT.read_text(encoding='utf-8')
    lists = parse_generated(text)
    ids = set(lists.get('Gazes', [])) | set(lists.get('Inverted', [])) | set(lists.get('Others', []))  # Unsure holds helper rows without a name too
    rows = sheet_rows(ids, fetch)
    found = problems(lists, rows) + stale(text, json.loads(VERSIONS.read_text(encoding='utf-8')))
    for p in found:
        print(p)
    if rows is None:
        print('xivapi is not reachable: the ids were not held against the Action sheet this run.')
    if not found:
        print(f'{OUT.relative_to(ROOT)}: {len(lists["Gazes"])} gaze(s), {len(lists["Inverted"])} inverted, '
              f'{len(lists["Unsure"])} unsure, {len(lists["Others"])} namesake(s) of another kind'
              + ('' if rows is None else ', every id an enemy action of the Action sheet') + '.')
    return 1 if found else 0


def self_test():
    module = ('public enum AID : uint\n{\n    DeathForeseen1 = 29821, // gaze\n    DeathForeseen2 = 29828,\n    Other = 0x10,\n'
              '    Look = 40000,\n    Pair1 = 41, Pair2 = 42,\n    Moon = 50, Glare = 51, GlareEnd = 52, Pop = 53, Eye = 54,\n'
              '    Kept = 55, Direct = 56, Late = 57, Turned = 58, Struck = 59,\n}\n'
              'sealed class A(BossModule module) : Components.CastGaze(module, (uint)AID.DeathForeseen1);\n'
              'sealed class B(BossModule module) : Components.CastGaze(module, (uint)AID.DeathForeseen2, maxCasts: 2);\n'
              'sealed class C(BossModule module) : Components.CastGaze(module, (uint)AID.Look, true);\n'
              'sealed class D(BossModule module) : Components.CastGazes(module, [(uint)AID.Pair1, (uint)AID.Pair2], inverted: true);\n'
              'sealed class E(BossModule module) : Components.CastGaze(module, (uint)AID.Missing)\n{\n}\n'
              'sealed class F(BossModule module) : Components.GenericGaze(module, (uint)AID.Other)\n{\n'
              '    public override void OnActorCreated(Actor actor) { _eye = [new(actor.Position)]; }\n'
              '    public override void OnEventCast(Actor caster, ActorCastEvent spell) { if (spell.Action.ID == (uint)AID.Moon) _eye = []; }\n}\n'
              'sealed class G(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Glare) { var loc = spell.LocXZ; Eyes.Add(new(loc)); }\n    }\n'
              '    public override void OnCastFinished(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.GlareEnd) { Eyes.Clear(); }\n    }\n}\n'
              'sealed class H(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (_config.Pop && spell.Action.ID == (uint)AID.Pop) { _gaze = new(spell.LocXZ); }\n    }\n}\n'
              'sealed class I(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID == (uint)AID.Eye) { Eyes.Add(new(spell.LocXZ, inverted: _flip)); }\n    }\n}\n'
              # The eye at the caster with the end of its bar, over a list and directly (A1419).
              'sealed class J(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override ReadOnlySpan<Eye> ActiveEyes(int slot, Actor actor)\n    {\n'
              '        foreach (var c in _casters) { if (c.CastInfo is ActorCastInfo ci) { _eyes.Add(new(c.Position, Module.CastFinishAt(ci))); } }\n    }\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Kept) { _casters.Add(caster); }\n    }\n}\n'
              'sealed class K(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Direct) { _eyes.Add(new(caster.Position, Module.CastFinishAt(spell))); }\n    }\n}\n'
              # Not one that lands a set time after the bar, not an inverted one, not an eye on someone else.
              'sealed class L(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Late) { _eyes.Add(new(caster.Position, Module.CastFinishAt(spell, 1.5f))); }\n    }\n}\n'
              'sealed class M(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Turned) { _eyes.Add(new(caster.Position, Module.CastFinishAt(spell), inverted: true)); }\n    }\n}\n'
              'sealed class N(BossModule module) : Components.GenericGaze(module)\n{\n'
              '    public override void OnCastStarted(Actor caster, ActorCastInfo spell)\n    {\n'
              '        if (spell.Action.ID is (uint)AID.Struck) { _eyes.Add(new(_target.Position, Module.CastFinishAt(spell))); }\n    }\n}\n')
    gazes, inverse, unsure, unknown = read_modules([module])
    assert gazes == {29821, 29828, 51, 52, 55, 56}, gazes
    assert inverse == {40000, 41, 42}, inverse
    assert unsure == {0x10, 50, 53, 54, 57, 58, 59}, unsure
    assert unknown == ['Missing'], unknown
    enums = 'public enum AID : uint\n{\n    Split = 7,\n}\n'
    user = 'class G(BossModule module) : Components.CastGaze(module, (uint)AID.Split, range: 20f);\n'
    assert read_modules([enums, user])[0] == {7}
    text = render({29821, 29828}, {40000}, {50}, {60}, 'test')
    assert parse_generated(text) == {'Gazes': [29821, 29828], 'Inverted': [40000], 'Unsure': [50], 'Others': [60]}, parse_generated(text)
    assert problems({'Gazes': [2, 1], 'Inverted': [], 'Unsure': [], 'Others': []}, None) == ['Gazes: not ascending and unique']
    assert problems({'Gazes': [1], 'Inverted': [1], 'Unsure': [], 'Others': []}, None) == ['in Gazes and Inverted: [1]']
    assert problems({'Gazes': [1], 'Inverted': [], 'Unsure': [1], 'Others': []}, None) == ['in Gazes and Unsure: [1]']
    assert problems({'Gazes': [1], 'Inverted': [], 'Unsure': [], 'Others': [1]}, None) == ['in Gazes and Others: [1]']
    assert problems({'Gazes': [1], 'Inverted': [], 'Others': []}, None) == ['Unsure: list missing']
    assert problems({'Gazes': [5], 'Inverted': [], 'Unsure': [], 'Others': []}, {5: {'IsPlayerAction': True}}) == ['Gazes: 5 is a player action']
    assert problems({'Gazes': [6], 'Inverted': [], 'Unsure': [], 'Others': []}, {}) == ['Gazes: 6 is no row of the Action sheet']

    def row(name, vfx=0, kind=1, reach=0, cast=50, player=False):
        return {'Name': name, 'VFX@as(raw)': vfx, 'Omen@as(raw)': 0, 'CastType': kind, 'EffectRange': reach, 'Cast100ms': cast,
                'IsPlayerAction': player}

    code = ('sealed class P(BossModule module) : Components.SimpleAOEs(module, (uint)AID.Fall, 6f);\n'
            'sealed class Q(BossModule module) : Components.RaidwideCasts(module, [(uint)AID.Fall2, (uint)AID.Wrath]);\n'
            'sealed class S(BossModule module) : Components.CastCounter(module, (uint)AID.Count);\n'
            'sealed class T(BossModule module) : Components.CastGaze(module, (uint)AID.Stare);\n')
    names = {'Fall': 100, 'Fall2': 101, 'Wrath': 102, 'Count': 103, 'Stare': 104}
    assert other_attacks([code], names) == {100, 101, 102}
    rows = {1: row('Eye', 25), 2: row('Mark', 25), 3: row('Lone', 25), 4: row('Glare', 25), 5: row('Own', 25),
            10: row('Eye', kind=2, reach=6), 11: row('Eye'), 12: row('Eye', kind=2, reach=6), 13: row('Eye', kind=2, reach=9),
            20: row('Mark', kind=2, reach=6), 21: row('Mark'), 22: row('Mark', 25), 30: row('Lone'),
            40: row('Glare', 7), 41: row('Elsewhere'), 50: row('Own', player=True), 51: row('Own')}
    modules = [({10, 11}, {10}), ({20, 21, 22}, {20}), ({30}, set()), ({40, 41}, {40, 41}), ({50, 51}, {51})]
    # The attack, its bar and its twin; not another shape, not beside a gaze of the name, not where only counted, not a
    # marked one, no other name, no player action.
    assert namesakes(modules, rows, set(), set(), set()) == {10, 11, 12, 51}, namesakes(modules, rows, set(), set(), set())
    assert namesakes(modules, rows, {11}, set(), set()) == {51}
    assert namesakes(modules, rows, set(), set(), {10}) == {51}
    pages = {0: {'rows': [{'row_id': 7, 'fields': row('A')}]}, 7: {'rows': []}}
    assert sheet(lambda url: pages[int(re.search(r'after=(\d+)', url)[1])]) == {7: row('A')}
    assert sheet(lambda url: None) is None
    head = '// Written by .github/scripts/audit/gaze_actions.py from FFXIV-CombatReborn/BossmodReborn 078172423 2026-12-12;'
    entry = {'sources': [{'repo': 'FFXIV-CombatReborn/BossmodReborn', 'commit': '078172423' + '0' * 31}]}
    assert stale(head, entry) == []
    older = {'sources': [{'repo': 'FFXIV-CombatReborn/BossmodReborn', 'commit': '30dea8fa2' + '0' * 31}]}
    assert stale(head, older) == ['written from BossModReborn 078172423, source_versions.json records 30dea8fa2: '
                                  'generate it again'], stale(head, older)
    assert stale('// no header', entry) == ['no BossModReborn commit in the header']
    assert stale(head, {'sources': []}) == ['no BossModReborn entry in source_versions.json']
    print('self-test ok: AID enums are read across a module directory, hex and decimal; CastGaze and CastGazes give '
          'their ids, inverted by name or position; unknown names are reported; a module\'s own gaze class gives its '
          'ids as unsure, or as gazes when it inverts nothing and places the eye at the cast without a setting, or at the '
          'caster with the end of its bar - not after it; the '
          'file round-trips; disorder, overlap of any two lists, a missing list, player actions and missing rows are '
          'reported; a file from another BossModReborn commit than the recorded one is reported, the same one not; a '
          'namesake another component reads counts as another attack with its bar and its twin, never beside a gaze of '
          'that name, with a mark of its own, or where a module only counts it')
    return 0


def main(argv):
    if argv[:1] == ['--self-test']:
        return self_test()
    if argv[:1] == ['--check']:
        return check()
    if len(argv) == 2 and argv[0] == 'generate':
        bmr = Path(argv[1])
        commit = subprocess.run(['git', '-C', str(bmr), 'log', '-1', '--format=%h %cs'], capture_output=True,
                                text=True).stdout.strip()
        gazes, inverse, unsure, unknown = collect(bmr)
        for u in unknown:
            print(f'unresolved action, left out: {u}')
        rows = sheet(fetch_json)
        if rows is None:
            print('xivapi is not reachable: nothing written.')
            return 1
        others = namesakes(modules_of(bmr), rows, gazes, inverse, unsure)
        OUT.write_text(render(gazes, inverse, unsure, others, f'FFXIV-CombatReborn/BossmodReborn {commit}'), encoding='utf-8')
        print(f'{OUT.relative_to(ROOT)}: {len(gazes)} gaze(s), {len(inverse)} inverted, {len(unsure)} unsure, '
              f'{len(others)} namesake(s) of another kind')
        return 0
    print(__doc__)
    return 2


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
