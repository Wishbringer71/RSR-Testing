#!/usr/bin/env python3
"""Do the identifiers the documents name still exist in the tree? (concept 20, "Aktualität der Dokumente", D1)

A concept that names `DataCenter.AggroedMembers` as the place where aggro is collected describes a
tree that does not exist - the field is called `TargetedPartyMembers`. Nothing fails from that: the
sentence reads well, the next pass looks for the wrong name, finds nothing, and concludes the block
is missing.

Until 15.12.2026 this check only reported, with a word list that let a line pass when it said
"entfernt", "künftig" or named another tool - because no word list can separate a proposal from a
typo. The report stayed unread: `FewestStrong`, `EndFillWindow` and `_shopSwap` stood renamed in
concept 21, `EffectEndTime` in concept 08 (concept 20, K1). What separates them now is a list:
every name in backticks that the tree does not have stands in doc_identifiers_foreign.json with
its source (another tool, a game sheet, a removed name the text names as removed), or the run fails;
an entry no document names any more fails too, so the list does not age either.

Scope: every tracked .md except the archive, CHANGELOG.md, the generated action matrix and the
closed audit 06 (check_doc_currency.documents).

Usage: python3 .github/scripts/audit/check_concept_identifiers.py [--strict]
Exit code 1 with --strict for a name neither in the tree nor in the list, or a list entry no
document names.
"""
import json
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from check_doc_currency import documents, tracked  # noqa: E402

ROOT = Path(__file__).resolve().parents[3]
FOREIGN = Path(__file__).resolve().parent / 'doc_identifiers_foreign.json'

CONCEPT_DIR = Path('docs/rotation-flow')
# The generator project counts too: a concept naming `StaticCodeGenerator.GenerateRotations` was
# reported only because this list did not include the folder the class lives in.
SOURCE_DIRS = ('RotationSolver', 'RotationSolver.GameData',
               'RotationSolver.SourceGenerators', '.github')
SOURCE_PATTERNS = ('*.cs', '*.py', '*.resx', '*.yaml', '*.props', '*.csproj')

# `Name` or `Type.Member` - the member is what gets looked up. Short names produce noise without
# adding findings, so five characters is the floor.
CANDIDATE = re.compile(r'`([A-Z][A-Za-z0-9]*(?:\.[A-Za-z][A-Za-z0-9]*)*)`')
MIN_LENGTH = 5

def strip_comments(text):
    """C# source without its comments: a renamed member often survives in a comment, and a comment is no member."""
    out, i, n = [], 0, len(text)
    while i < n:
        if text.startswith('//', i):
            j = text.find('\n', i)
            i = n if j < 0 else j
        elif text.startswith('/*', i):
            j = text.find('*/', i + 2)
            i = n if j < 0 else j + 2
        elif text[i] == '"':
            j = i + 1
            while j < n and text[j] not in '"\n':
                j += 2 if text[j] == '\\' else 1
            out.append(text[i:j + 1])
            i = j + 1
        else:
            out.append(text[i])
            i += 1
    return ''.join(out)


# The checks that name the stale identifiers as their own examples, and the lists of foreign names: read as
# source, they made the stale names look present.
OWN = ('check_concept_identifiers.py', 'check_doc_currency.py', 'doc_identifiers_foreign.json',
       'doc_quotes_foreign.json')


def tree_text(dirs=SOURCE_DIRS, patterns=SOURCE_PATTERNS):
    """Everything the identifiers could live in, as one blob - this is a membership test, not a parse."""
    parts = []
    for directory in dirs:
        base = Path(directory)
        if not base.is_dir():
            continue
        for pattern in patterns:
            for path in base.rglob(pattern):
                if path.name in OWN or 'bin' in path.parts or 'obj' in path.parts:
                    continue
                try:
                    text = path.read_text(encoding='utf-8', errors='replace')
                except OSError:
                    continue
                parts.append(strip_comments(text) if path.suffix == '.cs' else text)
    return '\n'.join(parts)


def missing_in(text, blob, foreign=(), used=None, min_length=MIN_LENGTH):
    """Returns [(identifier, line number)] for names neither in the tree nor in the list; records list hits in used."""
    out = []
    for number, line in enumerate(text.split('\n'), 1):
        for match in CANDIDATE.finditer(line):
            name = match.group(1)
            member = name.split('.')[-1]
            if len(member) < min_length or member in blob:
                continue
            if name in foreign:
                if used is not None:
                    used.add(name)
                continue
            out.append((name, number))
    return out


def selftest():
    """Constructed cases, because a silent pass is otherwise indistinguishable from a clean tree."""
    blob = strip_comments('class Present { public int TargetedPartyMembers; } // was AggroedMembers\n'
                          '/* AggroedMembers */ string s = "a // b";')
    if 'AggroedMembers' in blob or 'a // b' not in blob:
        raise AssertionError('comments were read as source, or a string with // was cut')

    if missing_in('Die Groesse `TargetedPartyMembers` steht bereit.', blob):
        raise AssertionError('an identifier that exists was reported')

    found = missing_in('Gefuellt wird `DataCenter.AggroedMembers` je Bild.', blob)
    if not any(name.endswith('AggroedMembers') for name, _ in found):
        raise AssertionError('an identifier that does not exist went unnoticed')

    if not missing_in('`CalculateDamageFactor` wurde entfernt.', blob):
        raise AssertionError('a missing name passed because its line says "entfernt" - the word list is gone')

    used = set()
    if missing_in('BossMod liest `ActionDefinitions.Instance`.', blob, {'ActionDefinitions.Instance': 'BMR'}, used):
        raise AssertionError('a listed foreign name was reported')
    if used != {'ActionDefinitions.Instance'}:
        raise AssertionError('a listed name that a document names was not recorded as used')

    if missing_in('Der `Pull` bleibt offen.', blob):
        raise AssertionError('a short word was reported despite the length floor')

    print('self-test ok: an existing identifier passes; a missing one is caught, also on a line saying "entfernt";'
          '\n  a listed foreign name passes and counts as used; names below the length floor are not counted.')


def main(argv):
    selftest()
    blob = tree_text()
    if not blob:
        print('no source files found - the check cannot say anything')
        return 0
    foreign = json.loads(FOREIGN.read_text(encoding='utf-8'))
    used = set()
    total = 0
    for doc in documents(tracked(ROOT)):
        found = missing_in((ROOT / doc).read_text(encoding='utf-8'), blob, foreign, used)
        if not found:
            continue
        print('%s:' % doc)
        for name, number in found:
            print('  line %-5d `%s`' % (number, name))
        total += len(found)
    stale = sorted(set(foreign) - used)
    for name in stale:
        print('doc_identifiers_foreign.json: no document names `%s` any more - remove the entry' % name)
    if total or stale:
        print('\n%d identifier(s) named without a counterpart in the tree and not in the list, %d list '
              'entr(y/ies) unused.\nEach is either a name that changed, or a foreign name to list with '
              'its source.' % (total, len(stale)))
        return 1 if '--strict' in argv else 0
    print('Every identifier the documents name exists in the tree or stands in the list with its source.')
    return 0


if __name__ == '__main__':
    try:
        sys.exit(main(sys.argv[1:]))
    except BrokenPipeError:
        sys.stderr.close()
        sys.exit(0)
