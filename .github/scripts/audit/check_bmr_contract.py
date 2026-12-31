#!/usr/bin/env python3
"""Do RSR's copies of BossModReborn's enums still carry BossModReborn's ordinals?

`BossModUpdater` casts the integers BossModReborn sends over IPC straight into `SpecialMode` and `PredictedDamageType`
(`RotationSolver/Engine/Data/BossModEnums.cs`): `(PredictedDamageType)damageType`, `(SpecialMode)...`. Nothing in the
compiler ties those numbers to BossModReborn's own enums (`BossMod/Encounters/AIHints.cs`, moved there in BossModReborn 6489ec632) - should BossModReborn insert
or reorder a member, a raidwide arrives here as a tankbuster, or a no-movement window as Pyretic, and every rule reading
them decides on the wrong event (CLAUDE.md, "Verträge"). This reads BossModReborn's files from its repository and
compares member by member: name and ordinal, in both directions. Before A362 nothing checked it.

The Crucible's preferred kinships come the same way (`BMRPreferredKinship.Kinship`, BossModReborn's `BST.Kinship` in
`BossMod/Automation/Actions/Definitions/Melee/BST.cs`) and are cast into `BeastmasterKinType`; a shifted member would
have the team recommend the wrong kin and hold the Soulkin familiar for the wrong fight (concept 21, K7, "Vertrag").
RSR names those members with the ending "kin" (`Soul` is `Soulkin`), `None` alike.

Third, the functions themselves (concept 03, "Schnittstelle unter neuem Namen"): RSR binds them by name, and one that
BossModReborn renames or drops only stops answering - its prediction is gone and looks like a quiet fight. Every name RSR
binds must be registered on BossModReborn's main branch, under a prefix `BossModIpc` knows. The presets are the one
exception: main has none any more, and RSR asks for them only while the former prefix answers.

Fourth, the settings of BossModReborn's AI that RSR sets for the time of a move (concept 03, "BossModReborn nach 7.5.8.39:
RSR schaltet die KI für das Fenster ein"): a renamed one is refused only in the fight, and the move is gone. Every name and
every value of the movement mode RSR writes must stand in BossModReborn's AIConfig.

Fifth, the lists BossModReborn sends as JSON (concept 08, "Die ganze Trefferliste"): RSR reads them into records named like
BossModReborn's, and a renamed or retyped field arrives empty without an error - a hit that names nobody. Every field of
such a record must stand in BossModReborn's record of the same name with a type JSON carries alike.

Sixth, the rank no attack may hit (concept 03, "BossModReborns Reihenfolge und Sperren"): RSR compares it as a number, and
a shifted one lets RSR strike what BossModReborn calls likely to wipe the party.

The files come from raw.githubusercontent.com (main branch), each tried three times. Unreachable, the check fails with
that reason rather than passing: a silent pass would look like an unchanged contract.

Usage: python3 .github/scripts/audit/check_bmr_contract.py [path-to-AIHints.cs [path-to-BST.cs [folder-of-IPCProvider*.cs-and-AIConfig.cs]]]
Exit code 1 when the ordinals differ, a member or a function is missing, or a file cannot be read.
"""
import re
import sys
import time
import urllib.request
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

BMR_RAW = 'https://raw.githubusercontent.com/FFXIV-CombatReborn/BossmodReborn/main/'
AIHINTS = 'BossMod/Encounters/AIHints.cs'
BST = 'BossMod/Automation/Actions/Definitions/Melee/BST.cs'
AICONFIG = 'BossMod/Automation/Movement/AIConfig.cs'
PROVIDERS = tuple(f'BossMod/Integrations/IPCProvider{part}.cs' for part in
                  ('', '.Configuration', '.Hints', '.Modules', '.Movement', '.Plans', '.Timeline'))

RSR_IPC = Path('RotationSolver/Integrations/IPC')
FORMER_ONLY = 'Presets.'
ORDER = Path('RotationSolver/Engine/Helpers/BossModOrder.cs')
AI_MOVES = tuple(Path('RotationSolver/Engine/Helpers') / name for name in ('PositionalMove.cs', 'DeathCounterMove.cs'))
AI_SETTING = re.compile(r'\("([A-Z]\w+)", (?:"(\w+)"|[^")]+(?:\(\))?)\)')


def same(member):
    return member


def kin(member):
    """RSR's name of a member of BossModReborn's BST.Kinship."""
    return member if member == 'None' else member + 'kin'


# (RSR file, RSR enum, BossModReborn file, BossModReborn enum, RSR's name of a BossModReborn member)
CONTRACTS = (
    (Path('RotationSolver/Engine/Data/BossModEnums.cs'), 'SpecialMode', AIHINTS, 'SpecialMode', same),
    (Path('RotationSolver/Engine/Data/BossModEnums.cs'), 'PredictedDamageType', AIHINTS, 'PredictedDamageType', same),
    (Path('RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs'), 'BeastmasterKinType', BST, 'Kinship', kin),
)

COMMENT = re.compile(r'//[^\n]*|/\*.*?\*/', re.DOTALL)
DOC_ATTR = re.compile(r'\[[^\]]*\]')


def members(source, name):
    """The members of enum `name` in C# source, name -> ordinal, implicit ordinals counted as the compiler does; None
    when the enum is not there."""
    match = re.search(r'\benum\s+' + name + r'\b[^{]*\{(?P<body>[^}]*)\}', COMMENT.sub('', source))
    if not match:
        return None
    result = {}
    next_value = 0
    for part in DOC_ATTR.sub('', match.group('body')).split(','):
        part = part.strip()
        if not part:
            continue
        member, _, value = part.partition('=')
        member = member.strip()
        if value.strip():
            next_value = int(value.strip(), 0)
        result[member] = next_value
        next_value += 1
    return result


def compare_enum(rsr_source, rsr_name, bmr_source, bmr_name, rename=same):
    """Every difference between RSR's enum `rsr_name` and BossModReborn's `bmr_name`, as lines; `rename` gives RSR's
    name of a BossModReborn member. Empty when both sides agree."""
    ours, theirs = members(rsr_source, rsr_name), members(bmr_source, bmr_name)
    if ours is None or theirs is None:
        return [f'{rsr_name}: not found in {"RSR" if ours is None else "BossModReborn"}']
    problems = []
    theirs = {rename(member): value for member, value in theirs.items()}
    for member, value in theirs.items():
        if member not in ours:
            problems.append(f'{rsr_name}.{member} = {value} in BossModReborn has no member in RSR')
        elif ours[member] != value:
            problems.append(f'{rsr_name}.{member} is {value} in BossModReborn, {ours[member]} in RSR')
    for member, value in ours.items():
        if member not in theirs:
            problems.append(f'{rsr_name}.{member} = {value} in RSR is gone from BossModReborn')
    return problems


def compare(rsr_source, bmr_source):
    """Every difference of the two enums from AIHints.cs, as lines; empty when both sides agree."""
    problems = []
    for name in ('SpecialMode', 'PredictedDamageType'):
        problems += compare_enum(rsr_source, name, bmr_source, name)
    return problems


def bound_functions(sources, names):
    """What RSR binds: every [EzIPC("…")] of the BossMod subscribers, and what BossModIpc's prefix is put before."""
    found = set()
    for source in sources:
        found |= set(re.findall(r'\[EzIPC\("([^"]+)"', source))
        found |= set(re.findall(r'\$"\{BossModIpc\.Prefix\}\.([A-Za-z.]+)"', source))
    probe = re.search(r'const string Probe = "\.([^"]+)"', names)
    return found | ({probe.group(1)} if probe else set())


def compare_functions(sources, names, provider):
    """Every function RSR binds that BossModReborn does not register, and a prefix RSR does not know, as lines."""
    provider = COMMENT.sub('', provider)
    prefix = re.search(r'const string Prefix = "([^"]+)\."', provider)
    if not prefix:
        return ["BossModReborn's IPC prefix was not found in IPCProvider.cs"]
    problems = []
    known = re.findall(r'const string (?:Renamed|Former) = "([^"]+)"', names)
    if prefix.group(1) not in known:
        problems.append(f'BossModReborn registers under "{prefix.group(1)}.", BossModIpc knows {", ".join(known) or "none"}')
    registered = set(re.findall(r'\b(?:Register\w*|Event(?:<[^>()]*>)?)\(\s*"([^"]+)"', provider))
    bound = bound_functions(sources, names)
    if not bound:
        problems.append('no function RSR binds was found - the subscribers moved')
    problems += [f'{name}: RSR binds it, BossModReborn does not register it'
                 for name in sorted(bound - registered) if not name.startswith(FORMER_ONLY)]
    return problems


RECORD = re.compile(r'\brecord\s+(?:struct\s+)?(?P<name>\w+)\((?P<fields>[^)]*)\)')


def json_kind(type_name):
    """How a C# type stands in JSON: number, bool, or its own name; an enum is text there (JsonStringEnumConverter)."""
    if type_name in ('float', 'double', 'int', 'uint', 'long', 'ulong', 'byte', 'short', 'ushort'):
        return 'number' if type_name in ('float', 'double') else 'integer'
    listed = re.fullmatch(r'List<(\w+)>', type_name)
    if listed:
        return f'list of {json_kind(listed.group(1))}'
    return type_name if type_name == 'bool' else 'text'


def records(source):
    """Every positional record in C# source: name -> {field: JSON kind}."""
    found = {}
    for match in RECORD.finditer(COMMENT.sub('', source)):
        pairs = [field.split('=')[0].split() for field in re.split(r',(?![^<]*>)', match.group('fields')) if field.strip()]
        kinds, last = {}, None
        for pair in pairs:
            last = pair[0] if len(pair) > 1 else last
            kinds[pair[-1]] = json_kind(last)
        found[match.group('name')] = kinds
    return found


def compare_records(source, provider):
    """Every field of RSR's list records that BossModReborn's record of that name does not have or sends as another kind."""
    ours, theirs = records(source), records(provider)
    if not ours:
        return ['no record RSR reads a list into was found - the subscriber moved']
    problems = []
    for name, fields in ours.items():
        if name not in theirs:
            problems.append(f'{name}: BossModReborn has no such record')
            continue
        problems += [f'{name}.{field}: {"gone from" if field not in theirs[name] else theirs[name][field] + " in"} BossModReborn, '
                     f'{kind} in RSR' for field, kind in fields.items() if theirs[name].get(field) != kind]
    return problems


def compare_rank(order, aihints):
    """The rank RSR never attacks (BossModOrder.Forbidden) against BossModReborn's PriorityForbidden, as lines."""
    ours = re.search(r'const int Forbidden = (-?\d+);', order)
    theirs = re.search(r'const int PriorityForbidden = (-?\d+);', aihints)
    if not ours or not theirs:
        return [f'the forbidden rank was not found in {"RSR" if not ours else "BossModReborn"}']
    return [] if ours[1] == theirs[1] else [f'the forbidden rank is {theirs[1]} in BossModReborn, {ours[1]} in RSR']


def ai_settings(sources):
    """What RSR writes into BossModReborn's AI settings: every ("Name", value) pair; a computed value counts as None."""
    return [(name, value or None) for source in sources for name, value in AI_SETTING.findall(COMMENT.sub('', source))]


def compare_ai_settings(sources, config):
    """Every setting RSR writes that BossModReborn's AIConfig does not have, and an unknown movement mode, as lines."""
    config = COMMENT.sub('', config)
    fields = set(re.findall(r'\bpublic\s+(?!override|const|static)[\w.\[\]<>]+\s+(\w+)\s*=(?!>)', config))
    modes = members(config, 'AIMovementMode') or {}
    written = ai_settings(sources)
    if not written:
        return ['no AI setting RSR writes was found - the moves changed their form']
    problems = [f'ai.{name}: RSR writes it, BossModReborn has no such setting' for name in sorted({n for n, _ in written} - fields)]
    return problems + [f'ai.MovementMode = {value}: BossModReborn has no such mode'
                       for name, value in written if name == 'MovementMode' and value not in modes]


def fetch(path):
    last = None
    for attempt in range(3):
        try:
            with urllib.request.urlopen(BMR_RAW + path, timeout=20) as response:
                return response.read().decode('utf-8-sig')
        except OSError as error:  # URLError and timeouts are OSErrors
            last = error
            time.sleep(2 * (attempt + 1))
    raise SystemExit(f"BossModReborn's {path} could not be read ({last}) - the contract is unchecked, not unchanged")


def self_test():
    ours = 'public enum SpecialMode { Normal = 0, Pyretic = 1 }\npublic enum PredictedDamageType { None = 0, Tankbuster = 1 }'
    same = 'public enum SpecialMode\n{\n    Normal, // free\n    Pyretic,\n}\npublic enum PredictedDamageType { None, Tankbuster }'
    assert compare(ours, same) == [], 'implicit ordinals and comments read like explicit ones'
    inserted = 'public enum SpecialMode { Normal, Frozen, Pyretic }\npublic enum PredictedDamageType { None, Tankbuster }'
    found = compare(ours, inserted)
    assert any('Pyretic is 2' in p for p in found) and any('Frozen' in p for p in found), \
        'a member inserted before ours shifts the ordinal and is reported, and the new one too'
    gone = 'public enum SpecialMode { Normal }\npublic enum PredictedDamageType { None, Tankbuster }'
    assert any('Pyretic = 1 in RSR is gone' in p for p in compare(ours, gone)), 'a member BossModReborn dropped is reported'
    assert any('not found in BossModReborn' in p for p in compare(ours, 'enum Other { A }')), 'a missing enum is reported'
    explicit = 'public enum SpecialMode { Normal = 0, Pyretic = 0x1 }\npublic enum PredictedDamageType { None, Tankbuster }'
    assert compare(ours, explicit) == [], 'hex values are read'
    kins = 'public enum BeastmasterKinType : byte\n{\n    /// <summary></summary>\n    None = 0,\n    Beastkin = 1,\n    Soulkin = 2,\n}'
    bst = 'public enum Kinship : byte\n{\n    None,\n    Beast,\n    Soul\n}'
    assert compare_enum(kins, 'BeastmasterKinType', bst, 'Kinship', kin) == [], \
        'a kinship named with the ending "kin" in RSR matches, None alike'
    assert compare_enum(kins, 'BeastmasterKinType', bst, 'Kinship') != [], 'without the renaming the names differ'
    shifted = 'public enum Kinship : byte { None, Beast, Vile, Soul }'
    found = compare_enum(kins, 'BeastmasterKinType', shifted, 'Kinship', kin)
    assert any('Soulkin is 3' in p for p in found) and any('Vilekin' in p for p in found), \
        'a kinship inserted before Soul shifts it and is reported, and the new one too'
    unnamed = 'public enum BeastmasterKinType : byte { None = 0, Beast = 1, Soulkin = 2 }'
    assert any('Beastkin = 1 in BossModReborn has no member' in p
               for p in compare_enum(unnamed, 'BeastmasterKinType', bst, 'Kinship', kin)), \
        'a member of RSR without the ending is reported'
    names = 'const string Renamed = "New";\nconst string Former = "Old";\nconst string Probe = ".HasModule";'
    subs = ['[EzIPC("Hints.A", true)]\n[EzIPC("Presets.Create", true)]', 'x($"{BossModIpc.Prefix}.Plan.Changed")']
    good = ('public const string Prefix = "New.";\nRegister("Hints.A", () => 1);\nvar e = Event("Plan.Changed");\n'
            'RegisterTransition("HasModule", 1);')
    assert compare_functions(subs, names, good) == [], 'registered functions, an event and a helper that registers are read'
    assert bound_functions(subs, names) == {'Hints.A', 'Presets.Create', 'Plan.Changed', 'HasModule'}, 'event and probe are bound too'
    for missing in ('Hints.A', 'Plan.Changed', 'HasModule'):
        found = compare_functions(subs, names, good.replace(f'"{missing}"', f'"{missing}2"'))
        assert len(found) == 1 and missing in found[0], f'a renamed function is reported: {missing}'
    assert compare_functions(subs, names, good.replace('Register("Hints.A"', '// Register("Hints.A"')) != [], \
        'a registration in a comment does not count'
    assert any('registers under "Third."' in p for p in compare_functions(subs, names, good.replace('"New."', '"Third."'))), \
        'a prefix RSR does not know is reported'
    assert compare_functions([''], '', good) != [], 'finding nothing on our side is a finding, not a pass'
    assert compare_functions(['[EzIPC("PresetsOther.A", true)]'], names, good) != [], 'only the presets are exempt'
    moves = ['Take(P, [("MovementMode", "Full"), ("Side", side.ToString())], [("Follow", "false")]);']
    config = 'enum AIMovementMode { Full, Side }\nclass C {\n public AIMovementMode MovementMode = AIMovementMode.Full;\n' \
             ' public bool Follow = true;\n public Positional Side = Positional.Any;\n}'
    assert compare_ai_settings(moves, config) == [], 'written settings BossModReborn has pass'
    assert ai_settings(moves) == [('MovementMode', 'Full'), ('Side', None), ('Follow', 'false')], 'a computed value is read too'
    for name in ('Follow', 'Side'):
        found = compare_ai_settings(moves, config.replace(f' {name} =', f' {name}2 ='))
        assert len(found) == 1 and f'ai.{name}:' in found[0], f'a renamed setting is reported: {name}'
    assert compare_ai_settings(moves, config.replace('{ Full,', '{ Whole,')) != [], 'a renamed movement mode is reported'
    assert compare_ai_settings(moves, config.replace(' public bool Follow', ' // public bool Follow')) != [], \
        'a setting in a comment does not count'
    assert compare_ai_settings([''], config) != [], 'finding no written setting is a finding, not a pass'
    ours = 'internal sealed record Hit(string Type, float In, List<ulong> Players, bool A);'
    theirs = 'private readonly record struct Hit(AIHints.Kind Type, float In, List<ulong> Players, int More, bool A);'
    assert compare_records(ours, theirs) == [], 'an enum arrives as text, a field RSR leaves out is no finding'
    for old, new in ((' In,', ' Soon,'), ('float In', 'bool In'), ('List<ulong>', 'List<string>'), ('struct Hit', 'struct Blow')):
        assert len(compare_records(ours, theirs.replace(old, new))) == 1, f'a changed field or record is reported: {new}'
    assert compare_records('', theirs) != [], 'finding no record on our side is a finding, not a pass'
    assert compare_rank('const int Forbidden = -4;', 'public const int PriorityForbidden = -4; // wipe') == [], 'the same rank'
    assert len(compare_rank('const int Forbidden = -4;', 'public const int PriorityForbidden = -5;')) == 1, 'a shifted rank is reported'
    assert compare_rank('const int Forbidden = -4;', '') != [], 'a rank that is gone is a finding, not a pass'
    print('self-test ok: implicit and explicit ordinals, an inserted member, a dropped member and a missing enum; '
          'kinships matched with the ending "kin", a shifted and a misnamed one reported')


def main():
    self_test()
    given = dict(zip((AIHINTS, BST), sys.argv[1:]))
    if len(sys.argv) > 3:
        given |= {path: Path(sys.argv[3]) / Path(path).name for path in (*PROVIDERS, AICONFIG)}
    bmr_sources = {}
    problems = []
    counts = []
    for rsr_file, rsr_name, bmr_file, bmr_name, rename in CONTRACTS:
        if bmr_file not in bmr_sources:
            bmr_sources[bmr_file] = (Path(given[bmr_file]).read_text(encoding='utf-8-sig') if bmr_file in given
                                     else fetch(bmr_file))
        rsr_source = rsr_file.read_text(encoding='utf-8-sig')
        problems += compare_enum(rsr_source, rsr_name, bmr_sources[bmr_file], bmr_name, rename)
        counts.append(f'{rsr_name} {len(members(rsr_source, rsr_name) or {})}')
    with ThreadPoolExecutor() as pool:
        *parts, ai_config = pool.map(
            lambda path: Path(given[path]).read_text(encoding='utf-8-sig') if path in given else fetch(path), (*PROVIDERS, AICONFIG))
    provider = '\n'.join(parts)
    sources = [path.read_text(encoding='utf-8-sig') for path in sorted(RSR_IPC.glob('BMR*_IPCSubscriber*.cs'))]
    names = (RSR_IPC / 'BossModIpc.cs').read_text(encoding='utf-8-sig')
    problems += compare_functions(sources, names, provider)
    lists = (RSR_IPC / 'BMRTimeline_IPCSubscriber.Hints.cs').read_text(encoding='utf-8-sig')
    problems += compare_records(lists, provider)
    problems += compare_rank(ORDER.read_text(encoding='utf-8-sig'), bmr_sources[AIHINTS])
    moves = [path.read_text(encoding='utf-8-sig') for path in AI_MOVES]
    problems += compare_ai_settings(moves, ai_config)
    if problems:
        print("RSR no longer matches BossModReborn - an IPC cast reads the wrong member, or a function does not answer:")
        for problem in problems:
            print(f'  {problem}')
        sys.exit(1)
    print(f'BossModReborn contract holds: {", ".join(counts)} members, same names and ordinals; '
          f'{len(bound_functions(sources, names))} functions bound, all registered but its former presets; '
          f'{len(records(lists))} list record(s) read, all fields there; '
          f'{len(set(name for name, _ in ai_settings(moves)))} AI settings written, all there')


if __name__ == '__main__':
    main()
