#!/usr/bin/env python3
"""Copies the revision store's sources into a build directory, with the game version read from the harness.

The store's own file, the locks of stage 4 (LearnedLocks.cs) and the damage over time reading (DotReading.cs) are taken
as they are, except ReadGameVersion: it reads the game's memory, which outside the game is no memory at all. The store's
own file brings the check for a file kept unread. Every store declared in OtherConfiguration.cs is written to Stores.cs
with its table and gate, so a store added there needs no copy in Stubs.cs (A878); its file reader goes to Files.cs as it
stands there, with what it opens and parses with, so the harness reads files as the plugin does. With --mutant N, one of the defects the store is built
against is put in (MUTANTS), for the self-test.

Usage: prepare.py <build directory> [--mutant N]
"""
import re
import shutil
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from cli_args import option_value  # noqa: E402

ROOT = Path(__file__).resolve().parents[4]
SOURCE = ROOT / 'RotationSolver/Configuration'
STORE = re.compile(r'^\tprivate static readonly RevisedStore<(\w+)> (\w+) = new\(.*?\);\n', re.S | re.M)

# Each: (what the store says, what the defect says) - one per way the design could lose or double a reading.
MUTANTS = [
    ('merged.Count = Math.Max(mine.Count, theirs.Count);', 'merged.Count = mine.Count + theirs.Count;'),
    ('entry.Inherited = Combine(taken, current, true);', 'entry.Inherited ??= null;'),
    ('if (entry != null && TryKnown(entry, out var known) && Same(higher(known, value), known))', 'if (false)'),
    ('file = ReadFile<RevisionFile<TValue>>(path + ".bak");', 'file = null;'),
    ('&& current.Game == _game && current.Method == method && current.Clean > 0;', '&& current.Count > 0;'),
    # Stage 3: the old file brings a refuted value back; a save is refused once a value was refuted; the file's
    # taken-over layer returns over the refuted place.
    ('if (entry != null && TryKnown(entry, out var known) && Same(higher(known, value), known))',
     'if (entry != null && TryShow(entry, out var known) && Same(higher(known, value), known))'),
    ('if (TryKnown(before, out var was) && (!TryKnown(after, out var now) || !Same(higher(now, was), now)))',
     'if (TryShow(before, out var was) && (!TryShow(after, out var now) || !Same(higher(now, was), now)))'),
    ('&& (entry.Inherited == null || !SameHistory(entry.Inherited, refutedHere)))', '&& false)'),
    # Stage 3: the old file is written from what the readers see only, so a refuted value is lost with the revision file.
    ('if (entry.Refuted != null && TryKnown(entry, out var known))', 'if (false && TryKnown(entry, out var known))'),
    # The evidence across versions (concept 13, rule 2): what one version began is forgotten; counted for nothing; lost
    # after the refutation it helped to; a version that knows less replaces the evidence.
    ('entry.Begun = Combine(entry.Begun, ended, true);', 'entry.Begun = null;'),
    ('against = Combine(begun, current, true);', ';'),
    ('Raise(entry.Begun, ref value, ref found);', ';'),
    ('if (ended.Clean >= Math.Max(taken.Clean, SpreadReadings))', 'if (true)'),
    # Stage 4 (LearnedLocks.cs): a taken-over lock tried again and again; tried while the version is unreadable; a refuted
    # kind still locked; a resistance from elsewhere after a refutation unseen; the limit of a version not the lowest; a
    # fallback limit at a count the kind took; an action laying the status refuted although it did in this version, or
    # with the earlier sightings forgotten, or after fewer landings without it than it had with it.
    ('return seenHere || game == null || mark?.Tried == game ? LockState.Holds : LockState.TakenOver;',
     'return seenHere || game == null ? LockState.Holds : LockState.TakenOver;'),
    ('return seenHere || game == null || mark?.Tried == game ? LockState.Holds : LockState.TakenOver;',
     'return seenHere || mark?.Tried == game ? LockState.Holds : LockState.TakenOver;'),
    ('if (mark is { Refuted: true } && count <= mark.Value)', 'if (false)'),
    ('if (mark is { Refuted: true } && count <= mark.Value)', 'if (mark is { Refuted: true })'),
    ('mark.Value = here ? Math.Min(mark.Value, slept) : slept;', 'mark.Value = slept;'),
    ('|| found.Limit <= floor)', ')'),
    ('if (sighting.With == 0 && sighting.Without >= RefuteLandings', 'if (sighting.Without >= RefuteLandings'),
    ('sighting.Before = sighting.With;', ';'),
    # The landings with the property added up over every version; those without kept from a version that showed it too,
    # or begun anew with every version.
    ('sighting.Before = sighting.With;', 'sighting.Before += sighting.With;'),
    ('\t\t\t\tsighting.Without = 0;\n\t\t\t}\n\n\t\t\tsighting.With = 0;', '\t\t\t}\n\n\t\t\tsighting.With = 0;'),
    ('\t\t\t\tsighting.Without = 0;\n\t\t\t}\n\n\t\t\tsighting.With = 0;',
     '\t\t\t}\n\n\t\t\tsighting.Without = 0;\n\t\t\tsighting.With = 0;'),
    ('&& sighting.Without > sighting.Before)', ')'),
    # The damage over time per game version (DotReading.cs, A1043): a new version that does not move the running layer
    # aside; a merge that takes the oldest earlier layer instead of the newest; an unreadable version that starts a layer;
    # a read that prefers the layer before over a running one with readings.
    ('before = running;', ';'),
    ('before = against > 0 ? layer : against == 0 ? Join(before, layer) : before;',
     'before = against < 0 ? layer : against == 0 ? Join(before, layer) : before;'),
    ('if (game != null && game != running.Game)', 'if (game != running.Game)'),
    ('return Ticks > 0 ? (Ticks, TickAmount, TickGame)', 'return PreviousTicks == 0 ? (Ticks, TickAmount, TickGame)'),
    # Keys a revision does not revise (A1050): a run count taken over as a value, or dropped from the table on load.
    ('if (revised != null && !revised(id))\n\t\t\t\t\t{\n\t\t\t\t\t\tcontinue;', 'if (false)\n\t\t\t\t\t{\n\t\t\t\t\t\tcontinue;'),
    ('\t\t\t\t\t\tif (!revised(id))\n\t\t\t\t\t\t{\n\t\t\t\t\t\t\tshown[id] = value;', '\t\t\t\t\t\tif (false)\n\t\t\t\t\t\t{\n\t\t\t\t\t\t\tshown[id] = value;'),
    # The hits after a tankbuster marker (MeasureMarkerHit, A1047): a later reading in the version that confirmed the delay
    # counted for a refutation; a confirming reading keeps the gathered later ones; the
    # longest of them becomes the delay; a refutation after one reading.
    ('if (game == null || game == known.Game)', 'if (game == null)'),
    ('if (known.LaterReadings > 0 || known.LaterGame != null)', 'if (false)'),
    # The delay's tolerance back as a share: a hit laid 0.4 s later would count as the old delay (A1262).
    ('delay <= known.Delay + MarkerDelayScatter', 'delay <= known.Delay * Roll'),
    ('known.Delay = known.LaterShortest;', 'known.Delay = known.Latest;'),
    ('if (!scatters && known.LaterReadings >= SteadyReadings', 'if (!scatters && known.LaterReadings >= 1'),
    # A marker before hits at several times: its later readings refute; the longest delay, which a later reading of a new
    # version raises at once, taken for that scatter; the spread added up over versions, so a moved hit counts as scatter.
    ('if (!scatters && known.LaterReadings >= SteadyReadings', 'if (known.LaterReadings >= SteadyReadings'),
    ('scatters |= NoteSpread(known, delay, game);', 'scatters |= Math.Max(known.Latest, delay) > known.Delay + MarkerDelayScatter;'),
    ('var here = known.SpreadGame == game;', 'var here = known.SpreadGame != null;'),
    # A file held by another program at load (concept 13, "Die Werte und ihr Schutz"): the store written over all the
    # same; the file not recognised as kept unread.
    ('_writable = !kept;', '_writable = true;'),
    ('if (value != null || !existed || !File.Exists(path))', 'if (true)'),
]

# The members of OtherConfiguration and of FileReplace the harness takes as they are, each with its file; the kept-unread
# check comes with Revision.cs. The writer stays a stand-in (Stubs.cs): FileReplace writes through the Windows kernel.
LIST_MEMBERS = (
    ('OtherConfiguration.cs', '\tprivate static T? ReadFile<T>(string path) where T : class\n'),
    ('OtherConfiguration.cs', '\tprivate static bool IsListEnvelope(string text)\n'),
    ('OtherConfiguration.cs', '\tprivate const int ListFileVersion = '),
    ('OtherConfiguration.ListFiles.cs', '\tprivate static T? ParseList<T>(string text) where T : class\n'),
)
REPLACE_MEMBERS = (
    ('FileReplace.cs', '\tprivate const int Attempts = '),
    ('FileReplace.cs', '\tprivate const int PauseMs = '),
    ('FileReplace.cs', '\tinternal static string? ReadText(string path)\n'),
)


def member(source, signature):
    """The member that starts with <signature>, its doc comment included: up to its closing brace at one tab, or to the
    semicolon that ends it where it has no block body."""
    assert source.count(signature) == 1, f'{signature.strip()!r} stands {source.count(signature)} times in its file'
    start = source.index(signature)
    doc = start
    while source.rfind('\t///', 0, doc) == source.rfind('\n', 0, doc - 1) + 1 and source[:doc].endswith('\n'):
        doc = source.rfind('\t///', 0, doc)
    rest = source[start + len(signature.rstrip('\n')):]
    end = '\n\t}\n' if rest.startswith('\n\t{\n') else ';\n'
    return source[doc:source.index(end, start) + len(end)]


def read_source(name):
    return (SOURCE / name).read_text(encoding='utf-8-sig').replace('\r\n', '\n')


def files_file():
    lines = ['// Written by prepare.py from OtherConfiguration.cs, OtherConfiguration.ListFiles.cs and FileReplace.cs.',
             'using ECommons.Logging;', 'using Newtonsoft.Json.Linq;', '', 'namespace RotationSolver.Configuration', '{']
    for head, members in (('\tinternal partial class OtherConfiguration', LIST_MEMBERS),
                          ('\tinternal static class FileReplace', REPLACE_MEMBERS)):
        lines += [head, '\t{']
        for name, signature in members:
            lines += ['\t' + member(read_source(name), signature).rstrip('\n').replace('\n\t', '\n\t\t'), '']
        lines += ['\t}', '']
    lines += ['}', '']
    text = '\n'.join(lines)
    # The pause gives another program time to let go of the file; the harness holds it itself, so waiting shows nothing.
    pause = re.compile(r'(const int PauseMs = )\d+;')
    assert len(pause.findall(text)) == 1, 'the pause between two attempts to read a file is not found'
    return pause.sub(r'\g<1>0;', text)


def stores(config):
    """Each store declaration of OtherConfiguration with the table and the gate it reads: (declaration, value type,
    table, gate or None)."""
    found = []
    for match in STORE.finditer(config):
        decl = match.group(0)
        table = re.search(r'\(\) => (\w+)', decl).group(1)
        gate = re.search(r'\b(\w+Gate)\b', decl)
        found.append((decl, match.group(1), table, gate.group(1) if gate else None))
    return found


def stores_file(config):
    found = stores(config)
    assert len(found) >= 3, f'{len(found)} stores found in OtherConfiguration.cs - the declaration pattern changed'
    lines = ['// Written by prepare.py from OtherConfiguration.cs.', 'namespace RotationSolver.Configuration', '{',
             '\tinternal partial class OtherConfiguration', '\t{']
    # The constants a declaration names, such as the method number of the damage tables (A1281).
    for name, constant in re.findall(r'^\t(?:private|internal) (const \w+ (\w+) = [^;]+;)$', config, re.M):
        if any(re.search(rf'\b{constant}\b', decl) for decl, *_ in found):
            lines.append(f'\t\tprivate {name}')
    gates = set()
    for decl, value, table, gate in found:
        lines.append(f'\t\tinternal static Dictionary<uint, {value}> {table} = [];')
        # Stores may share a gate (the hit series and their gaps, A1047): it is declared once.
        if gate and gate not in gates:
            gates.add(gate)
            lines.append(f'\t\tinternal static readonly object {gate} = new();')
        lines.append('\t' + decl.replace('\n\t', '\n\t\t').rstrip('\n'))
        lines.append('')
    lines += ['\t}', '}', '']
    return '\n'.join(lines)


def self_test():
    config = ('\tprivate static readonly RevisedStore<float> AreaRevision = new(nameof(A), 1, Math.Max,\n'
              '\t\tIsValid, s => s, () => A, null, "area table");\n\n'
              '\tprivate static readonly RevisedStore<R> BRevision = new(nameof(B), 1,\n'
              '\t\tR.Higher, R.IsValid, r => r.U,\n\t\t() => B, BGate, "b table");\n')
    assert [(v, t, g) for _, v, t, g in stores(config)] == [('float', 'A', None), ('R', 'B', 'BGate')]
    try:
        stores_file(config)
    except AssertionError:
        pass
    else:
        raise AssertionError('two stores must not pass for the three OtherConfiguration holds')
    shared = config + ('\tprivate static readonly RevisedStore<int> CRevision = new(nameof(C), 1, Math.Max,\n'
                       '\t\tc => c > 1, c => c, () => C, BGate, "c table");\n')
    assert stores_file(shared).count('object BGate') == 1, 'a gate two stores share is declared twice'
    named = shared.replace('nameof(C), 1,', 'nameof(C), Method,') + '\tprivate const int Method = 2;\n\tprivate const int Other = 3;\n'
    assert 'const int Method = 2;' in stores_file(named) and 'int Other =' not in stores_file(named), \
        'the constant a store names comes with it, no other'
    text = stores_file((SOURCE / 'OtherConfiguration.cs').read_text(encoding='utf-8-sig'))
    assert 'AimedHitPotentialGate' in text and 'TankbusterRevision' in text, 'the stores of the plugin are found'
    sample = ('\tprivate static void A()\n\t{\n\t}\n\n\t/// <summary>B.</summary>\n'
              '\tprivate static bool B()\n\t{\n\t\treturn true;\n\t}\n\n\tprivate static void C()\n\t{\n\t}\n')
    taken = member(sample, '\tprivate static bool B()\n')
    assert taken.startswith('\t/// <summary>B.') and taken.endswith('\t}\n') and 'C()' not in taken and 'A()' not in taken, \
        f'a method is taken with its doc comment and nothing after it: {taken!r}'
    sample = '/// <summary>The class.</summary>\nclass X\n{\n\t/// <summary>D.</summary>\n\tprivate static bool D(string s)\n\t\t=> s.Length > 1\n\t\t\t&& s[0] == 1;\n\n\tprivate int E;\n'
    taken = member(sample, '\tprivate static bool D(string s)\n')
    assert taken.startswith('\t/// <summary>D.') and taken.endswith('== 1;\n'), f'a member without a block body: {taken!r}'
    try:
        member(sample, '\tprivate static bool F()\n')
    except AssertionError:
        pass
    else:
        raise AssertionError('a member that is gone must not pass')
    files = files_file()
    revision = (SOURCE / 'OtherConfiguration.Revision.cs').read_text(encoding='utf-8-sig')
    assert 'Thread.Sleep' in files and 'bool KeptUnread(' not in files, 'the file reader of the plugin is taken, once'
    assert 'bool KeptUnread(' in revision and 'AddSystemWarning' in revision, \
        'the kept-unread check of the plugin comes with Revision.cs'
    places = [read_source(name) for name in ('OtherConfiguration.Revision.cs', 'DotReading.cs', 'LearnedLocks.cs')] + [files]
    for number, (before, _) in enumerate(MUTANTS):
        assert any(before in place for place in places), \
            f'mutant {number}: "{before}" is no longer in the store, its files, the locks or DotReading - update MUTANTS'
    print('self-test ok: stores, tables and gates are taken from OtherConfiguration.cs; a shared gate is declared once; '
          'the file reader and the kept-unread check are taken as the plugin has them; every defect of the mutant run still has its place')
    return 0


def main():
    if sys.argv[1:] == ['--self-test']:
        return self_test()
    target = Path(sys.argv[1])
    mutant = option_value(sys.argv, '--mutant')
    mutant = int(mutant) if mutant is not None else None
    shutil.copy(SOURCE / 'LearnedRevision.cs', target / 'LearnedRevision.cs')
    shutil.copy(SOURCE / 'TankbusterReading.cs', target / 'TankbusterReading.cs')
    shutil.copy(SOURCE / 'TankbusterMarkerHit.cs', target / 'TankbusterMarkerHit.cs')
    locks = (SOURCE / 'LearnedLocks.cs').read_text(encoding='utf-8-sig')
    dot = (SOURCE / 'DotReading.cs').read_text(encoding='utf-8-sig')
    text = (SOURCE / 'OtherConfiguration.Revision.cs').read_text(encoding='utf-8-sig')
    text = text.replace('using FFXIVClientStructs.FFXIV.Client.System.Framework;\n', '')
    start = text.index('\tprivate static unsafe string? ReadGameVersion()')
    end = text.index('\tprivate static bool IsVersionText')
    text = text[:start] + '\tprivate static string? ReadGameVersion() => Harness.Game;\n\n' + text[end:]
    config = (SOURCE / 'OtherConfiguration.cs').read_text(encoding='utf-8-sig')
    files = files_file()
    if mutant is not None:
        before, after = MUTANTS[mutant]
        if before in text:
            text = text.replace(before, after, 1)
        elif before in files:
            files = files.replace(before, after, 1)
        elif before in dot:
            dot = dot.replace(before, after, 1)
        else:
            assert before in locks, f'mutant {mutant}: "{before}" is no longer in the store, its files, the locks or DotReading - update MUTANTS'
            locks = locks.replace(before, after, 1)
    (target / 'Revision.cs').write_text(text, encoding='utf-8')
    (target / 'Files.cs').write_text(files, encoding='utf-8')
    (target / 'Stores.cs').write_text(stores_file(config), encoding='utf-8')
    (target / 'LearnedLocks.cs').write_text(locks, encoding='utf-8')
    (target / 'DotReading.cs').write_text(dot, encoding='utf-8')
    return 0


if __name__ == '__main__':
    sys.exit(main())
