#!/usr/bin/env python3
"""Every merged upstream change has its written evaluation: what upstream wants, where it is better, what follows for the fork.

A merge that compiles says that upstream's change does not disturb. Whether it is better than the fork's own way, whether
the two together give more, and whether it shows a gap in the fork's concept is a second question, and a sync that asks
only the first one looks just as finished. upstream_reviews.json holds the answer per upstream commit and per part of it;
this script refuses a branch that carries an upstream commit without one (concept 24, "Bewertung jeder
Upstream-Änderung").

A commit is split into units, each with the files it covers. Checked per commit that the working branch holds:
- it has an entry, or it is part of the backlog - older than the check, not newer than BACKLOG_UNTIL, and named in
  TODO.md by the title the register gives;
- every changed file belongs to a unit, so a small change does not pass under the large one beside it;
- each unit answers "goal", "fork", "better", "synergy" and "counter" (the strongest argument that upstream's way is the
  better one) in a sentence of its own: a bare "none" is no answer, and the same sentence in two units is a copy;
- each unit names the concept sections it was held against, and they exist;
- the result names its archive entry or its TODO title, and it exists.
A commit of the backlog may point to another's evaluation instead ("with"), when the units there cover every file it
changes: deliveries of one translation service, versions of one package. A later commit may not - its content did not
exist when the evaluation was written.
A unit marked "mechanical" (moved, renamed, generated, packages, version) says instead how that was established; only such
a unit may name a whole folder tree.

NOT SEEN: whether an answer is true. That is the loop's work; the register makes its absence visible.

Usage: python3 .github/scripts/audit/check_upstream_reviews.py [--self-test] [--open]
  --open  lists the backlog, one commit per line.
"""
import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REGISTER = Path(__file__).with_name('upstream_reviews.json')
CONCEPTS = ROOT / 'docs/rotation-flow'
ANSWERS = ('goal', 'fork', 'better', 'synergy', 'counter')
VERDICTS = {'übernommen', 'verbessert', 'Fork bleibt', 'offen im TODO'}
# Shorter than this no reason stands beside a "none": the shortest honest answer names what was compared.
SHORTEST = 30
# The first upstream commit the fork was built on, and the last one merged before this check existed. They stand here and
# not in the register, so that no entry there can declare a new commit old.
BASE = '595ed0a447e39d6662740558244bd55a6f5cf530'
BACKLOG_UNTIL = '4003ce4d26a70c64987bcc9a00ad056fe67d6f2e'
FORK_ADDRESSES = re.compile(r'^(noreply@anthropic\.com|[0-9]+\+Wishbringer71@users\.noreply\.github\.com)$')


def git(*args):
    result = subprocess.run(('git', '-c', 'core.quotePath=false') + args, cwd=ROOT, capture_output=True, text=True,
                            encoding='utf-8', errors='replace')
    if result.returncode != 0:
        raise RuntimeError(f"git {' '.join(args)} failed: {result.stderr.strip()}")
    return result.stdout


def covers(pattern, path):
    """Whether <pattern> names <path>: "*" stays within one folder, "**" crosses folders."""
    parts = re.split(r'(\*\*|\*)', pattern)
    return re.fullmatch(''.join({'**': '.*', '*': '[^/]*'}.get(part, re.escape(part)) for part in parts), path) is not None


def headings(concepts):
    """The section titles of each concept file, by its number."""
    found = {}
    for number, text in concepts.items():
        found[number] = {line.lstrip('#').strip() for line in text.splitlines() if line.startswith('#')}
    return found


def unit_findings(unit, titles, archive, todo, said):
    """What is missing in one unit; <said> collects the answers given so far, to find copies."""
    found = []
    mechanical = unit.get('mechanical', '').strip()
    if not unit.get('files'):
        found.append('names no file')
    if mechanical:
        if len(mechanical) < SHORTEST:
            found.append('"mechanical" does not say how that was established')
        return found
    for pattern in unit.get('files', []):
        if '**' in pattern:
            found.append(f'covers a whole folder tree ({pattern}) without being mechanical')
    for name in ANSWERS:
        text = unit.get(name, '').strip()
        if len(text) < SHORTEST:
            found.append(f'"{name}" is no answer: {text!r}')
        elif text in said:
            found.append(f'"{name}" repeats the answer of another unit: {text[:60]!r}')
        else:
            said.add(text)
    if not unit.get('concepts'):
        found.append('names no concept section it was held against')
    for reference in unit.get('concepts', []):
        match = re.fullmatch(r'(\d\d) „(.+)“', reference)
        if not match or match.group(2) not in titles.get(match.group(1), ()):
            found.append(f'names a concept section that does not exist: {reference}')
    if unit.get('verdict') not in VERDICTS:
        found.append(f'verdict {unit.get("verdict")!r} is none of {", ".join(sorted(VERDICTS))}')
    where = unit.get('where', '')
    if unit.get('verdict') == 'offen im TODO':
        if not where or f'### {where}' not in todo:
            found.append(f'the TODO has no entry titled {where!r}')
    elif not re.fullmatch(r'A\d+', where) or not re.search(rf'^### {where} · ', archive, re.M):
        found.append(f'the archive has no entry {where!r}')
    return found


def findings(commits, changed, older, register, titles, archive, todo):
    """commits: the upstream commits the branch holds; changed: commit -> its files; older: those the backlog may hold."""
    found, waiting, said = [], [], set()
    reviews = register['reviews']
    for commit in commits:
        entry = reviews.get(commit)
        if entry is None:
            if commit in older:
                waiting.append(commit)
            else:
                found.append(f'{commit[:9]}: merged without an evaluation')
            continue
        units = entry.get('units', [])
        if 'with' in entry:
            units = reviews.get(entry['with'], {}).get('units', [])
            if entry.get('units') or not units:
                found.append(f'{commit[:9]}: "with" stands for units of its own and names an evaluation that has some')
            elif commit not in older:
                found.append(f'{commit[:9]}: merged after the check existed, so it needs an evaluation of its own')
        for number, unit in enumerate(entry.get('units', []), 1):
            found += [f'{commit[:9]}, unit {number}: {text}' for text in unit_findings(unit, titles, archive, todo, said)]
        patterns = [pattern for unit in units for pattern in unit.get('files', [])]
        missed = [path for path in changed(commit) if not any(covers(pattern, path) for pattern in patterns)]
        if missed:
            found.append(f'{commit[:9]}: {len(missed)} changed file(s) in no unit, first {missed[0]}')
    if waiting and f'### {register["backlog_title"]}' not in todo:
        found.append(f'{len(waiting)} older commit(s) without an evaluation, and TODO.md does not name them '
                     f'("{register["backlog_title"]}")')
    return found, waiting


def self_test():
    assert covers('a/*.cs', 'a/b.cs') and not covers('a/*.cs', 'a/b/c.cs') and covers('a/**', 'a/b/c.cs')
    titles = headings({'11': '# Raise\n## Die Regel\n'})
    archive, todo = '### A7 · Sync (23.12.2026)\n', '### Backlog · N\n### Swiftcast · N\n'
    good = {'files': ['a/*.cs'], 'concepts': ['11 „Die Regel“'], 'verdict': 'verbessert', 'where': 'A7',
            **{name: f'{name}: a sentence long enough to carry its reason' for name in ANSWERS}}
    files = {'new': ['a/x.cs'], 'old': ['a/x.cs']}

    def run(unit=None, commit='new', todo=todo, units=None):
        reviews = {} if unit is None and units is None else {commit: {'units': units or [unit]}}
        return findings([commit], files.get, {'old'}, {'reviews': reviews, 'backlog_title': 'Backlog'}, titles, archive, todo)

    assert run(good) == ([], []), run(good)
    assert run()[0], 'a new commit without an entry must be refused'
    assert run(commit='old') == ([], ['old']), 'an old one waits while the TODO names it'
    assert run(commit='old', todo='')[0], 'an old one the TODO does not name must be refused'
    for change, why in (
            ({'synergy': 'keine'}, 'a bare "none"'),
            ({'counter': ''}, 'no counterargument'),
            ({'better': good['goal']}, 'a copied answer'),
            ({'concepts': []}, 'no concept'),
            ({'concepts': ['11 „Gibt es nicht“']}, 'a concept section that does not exist'),
            ({'files': ['b/*.cs']}, 'a changed file in no unit'),
            ({'files': ['a/**']}, 'a folder tree without being mechanical'),
            ({'verdict': 'stört nicht'}, 'a verdict that answers only whether it disturbs'),
            ({'where': 'A8'}, 'an archive entry that does not exist'),
            ({'verdict': 'offen im TODO', 'where': 'Nichts'}, 'a TODO title that does not exist')):
        assert run({**good, **change})[0], f'{why} must be refused'
    assert run({**good, 'verdict': 'offen im TODO', 'where': 'Swiftcast'}) == ([], []), 'an open result with its TODO entry'
    assert run({'files': ['a/**'], 'mechanical': 'only moved: git finds every file at 100 % similarity'}) == ([], [])
    assert run({'files': ['a/**'], 'mechanical': 'moved'})[0], 'mechanical without how that was established'
    assert run(units=[good, dict(good)])[0], 'the same answers for two units are a copy'

    def run_with(commit, entry, touched='a/x.cs'):
        return findings([commit, 'full'], {commit: [touched], 'full': ['a/x.cs']}.get, {'old'},
                        {'reviews': {'full': {'units': [good]}, commit: entry}, 'backlog_title': 'Backlog'}, titles, archive,
                        todo)[0]

    assert not run_with('old', {'with': 'full'}), 'an old delivery may share the evaluation that covers its files'
    assert run_with('new', {'with': 'full'}), 'a later one may not'
    assert run_with('old', {'with': 'full'}, touched='b/y.cs'), 'a file the shared evaluation does not cover'
    assert run_with('old', {'with': 'nowhere'}), 'an evaluation that does not exist'
    assert run_with('old', {'with': 'full', 'units': [good]}), 'both at once'
    print('self-test ok: a commit without an evaluation, a bare "none", a copy, an uncovered file, an unknown concept, '
          'archive or TODO entry and a later commit pointing to an older evaluation are refused; a full unit, a founded mechanical one and the named backlog pass')
    return 0


def main(argv):
    if '--self-test' in argv:
        return self_test()
    register = json.loads(REGISTER.read_text(encoding='utf-8'))
    log = git('log', '--no-merges', '--format=%H %ae', f'{BASE}..HEAD').split('\n')
    commits = [line.split()[0] for line in log if line and not FORK_ADDRESSES.match(line.split(' ', 1)[1])]
    older = set(git('rev-list', BACKLOG_UNTIL).split())
    changed = {}
    for block in git('log', '--no-merges', '--format=%x00%H', '--name-only', f'{BASE}..HEAD').split('\0')[1:]:
        commit, _, names = block.partition('\n')
        changed[commit] = [name for name in names.split('\n') if name]
    titles = headings({path.name[:2]: path.read_text(encoding='utf-8') for path in sorted(CONCEPTS.glob('[0-9][0-9]-*.md'))})
    found, waiting = findings(commits, changed.__getitem__, older, register, titles,
                              (ROOT / 'AUDIT_LOG.md').read_text(encoding='utf-8'),
                              (ROOT / 'TODO.md').read_text(encoding='utf-8'))
    unknown = [commit for commit in register['reviews'] if commit not in changed]
    found += [f'{commit[:9]}: evaluated, but not in this branch - the full id of a merged commit is needed' for commit in unknown]
    if '--open' in argv:
        for commit in waiting:
            print(git('log', '-1', '--date=short', '--format=%h %ad %s', commit).strip())
    for text in found:
        print(text)
    print(f'{len(commits)} upstream commit(s) in this branch, {len(commits) - len(waiting)} evaluated, '
          f'{len(waiting)} waiting in the TODO; {len(found)} finding(s)')
    return 1 if found else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
