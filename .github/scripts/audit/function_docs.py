#!/usr/bin/env python3
"""What does a function do, where is it, who calls it - and does its description still fit the code? (concept 27)

Every function and type under RotationSolver*/ has a description from one of three places: the code itself where it is
short (derived, never out of date), the comment above it, or the register for a function of upstream without a comment -
a comment in upstream's file would be a line to merge at every sync. The register (docs/functions/register/) also holds,
per description, the fingerprint of the code and of the text and who compared the two. A change of either removes the
comparisons; two readers other than the writer make a description reliable.

Looking up:
  function_docs.py find <word> [<word> ...]     names and descriptions that hold every word
  function_docs.py show <name> [--no-graph]     description, state, place, callers and called; a called function whose
                                                text is younger than the last comparison is named as suspect. The calls
                                                come from the compiler (needs a build that restored; about half a minute
                                                at the first call after a change, then cached under .git)
Keeping up, after a change of the code:
  function_docs.py pending [--json]             functions whose text is missing or older than their code
  function_docs.py apply <file> --writer <id>   one JSON line per function: {"k": key, "x": text}, or {"k": key,
                                                "keep": true} where the text still fits the changed code. A function in
                                                a file upstream does not have gets its text as a comment in the code
  function_docs.py confirm <file> --reader <id> one JSON line per function: {"k": key, "ok": true} after comparing the
                                                whole function with its text, else {"k": key, "x": corrected text,
                                                "why": what was wrong}
  function_docs.py pages                        writes the register and the pages under docs/functions/
The guard:
  function_docs.py check [--report]             exit code 1 for a function without a description, a text older than its
                                                code, a second text beside a comment, a text in the register that belongs
                                                in the code, a page that is not what code and register give; --report
                                                only prints (main takes upstream in before it is described)
  function_docs.py --self-test

<id> names the context that wrote or read: a helper agent, or the stretch of a session between two compressions of its history. The
tool can refuse the writer as reader; whether a reader read, it cannot see.
"""
import argparse
import datetime
import hashlib
import json
import os
import re
import subprocess
import sys
import tempfile
import textwrap
from collections import defaultdict
from html import escape
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
DOCS = Path('docs/functions')
REGISTER = DOCS / 'register'
FOLDERS = DOCS / 'folders.json'
TOOL = Path('.github/tools/funcdocs/FuncDocs.cs')
CONCEPTS = Path('docs/rotation-flow')
READERS = 2
WIDTH = 120
ROW = 240
STATES = {'derived': 'abgeleitet', 'described': 'beschrieben', 'once': '1× bestätigt', 'reliable': '**verlässlich**',
          'stale': 'veraltet', 'missing': 'fehlt'}


def dotnet(arguments, **how):
    home = Path.home() / '.dotnet'
    env = dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT='1')
    if home.exists():
        env['DOTNET_ROOT'] = str(home)
        env['PATH'] = os.pathsep.join([str(home), env.get('PATH', '')])
    done = subprocess.run(['dotnet', *arguments], cwd=ROOT, env=env, capture_output=True, text=True, encoding='utf-8', **how)
    if done.returncode != 0:
        sys.exit(f'dotnet {" ".join(map(str, arguments[:3]))} failed:\n{(done.stderr or done.stdout)[-3000:]}')
    return done.stdout


def page_of(path):
    """The page and register file a source file belongs to: its folder."""
    parts = path.split('/')[:-1]
    if parts[0] == 'RotationSolver':
        parts = parts[1:] or ['Plugin']
    else:
        parts = [parts[0].split('.', 1)[1]] + parts[1:]
    return '.'.join(parts)


def digest(text):
    return hashlib.sha256(text.encode('utf-8')).hexdigest()[:12]


def merge(entries):
    """One item per key. The parts of a partial type are one type: its text is the first part's that has one, the
    part named after the type before the others."""
    items = {}
    for entry in entries:
        old = items.get(entry['Key'])
        if old is None:
            items[entry['Key']] = dict(entry, Files=[entry['File']])
            continue
        if entry['Kind'] != 'type' or old['Kind'] != 'type':
            raise SystemExit(f"two functions share the key {entry['Key']}: {old['File']}, {entry['File']} - Keys.Of must tell them apart")
        files = old['Files'] + [entry['File']]
        first = entry['File'].rsplit('/', 1)[-1] == entry['Name'].split('`')[0] + '.cs'
        if first or (entry['Text'] and not old['Text']):
            old = dict(entry, Text=entry['Text'] or old['Text'], Derived=entry['Derived'] or old['Derived'])
        elif entry['Derived'] and not old['Derived']:
            old['Derived'] = entry['Derived']
        old['Files'] = files
        old['Concepts'] = sorted(set(old['Concepts']) | set(entry['Concepts']))
        items[entry['Key']] = old
    return items


def scan():
    return merge(json.loads(line) for line in dotnet(['run', str(TOOL), 'scan', str(ROOT)]).splitlines() if line)


def load(folder=None):
    register = {}
    for path in sorted((folder or ROOT / REGISTER).glob('*.jsonl')):
        for line in path.read_text(encoding='utf-8').splitlines():
            entry = json.loads(line)
            if entry['k'] in register:
                raise SystemExit(f"{path.name}: {entry['k']} stands in the register twice")
            register[entry['k']] = entry
    return register


def upstream_files():
    """The files upstream has, or None where its branch is not fetched."""
    done = subprocess.run(['git', 'ls-tree', '-r', '--name-only', 'upstream/main'], cwd=ROOT, capture_output=True, text=True)
    return set(done.stdout.splitlines()) if done.returncode == 0 else None


# ---- the state of a description


def text_of(item, entry):
    """The text that counts: a register text with a reason stands above upstream's comment, else the comment, else the
    register, else what the code says of itself."""
    if entry and entry.get('x') and (entry.get('why') or not item['Text']):
        return entry['x']
    return item['Text'] or item['Derived']


def state_of(item, entry):
    if not item['Text'] and not (entry and entry.get('x')):
        return 'derived' if item['Derived'] else 'missing'
    if entry is None or entry['c'] != item['Code'] or (item['Text'] and entry.get('t') != digest(item['Text'])):
        return 'stale'
    return ['described', 'once', 'reliable'][min(len(entry['v']), READERS)]


def written(item, writer, now, text=None, why=None):
    entry = {'k': item['Key'], 'c': item['Code']}
    if item['Text']:
        entry['t'] = digest(item['Text'])
    if text:
        entry['x'] = text
    if why:
        entry['why'] = why
    return entry | {'w': writer, 's': now, 'v': []}


def settle(items, register, writer, now):
    """What follows from the code alone: an entry of a removed function goes, one of a renamed type moves along, a new or
    rewritten comment is a new text. A function whose code changed under the same text stays open."""
    result = {}
    gone = defaultdict(list)
    for key, entry in register.items():
        if key not in items and entry.get('x'):
            gone[entry['c'], key.rsplit('.', 1)[-1]].append(entry)
    for key, item in items.items():
        entry = register.get(key)
        if entry is None:
            moved = gone.get((item['Code'], key.rsplit('.', 1)[-1]), [])
            if len(moved) == 1 and not item['Text'] and item['Kind'] == 'function':
                entry = dict(moved[0], k=key)
        if entry and entry.get('x') and item['Text'] and not entry.get('why'):
            entry = {name: value for name, value in entry.items() if name != 'x'}
        if entry and entry.get('x') and not item['Text'] and entry.get('why'):
            entry = {name: value for name, value in entry.items() if name not in ('why', 't')}
        if item['Text']:
            if entry is None or entry.get('t') != digest(item['Text']):
                entry = written(item, writer, now)
        elif not (entry and entry.get('x')):
            continue
        result[key] = entry
    return result


def open_items(items, register):
    return [(item, state) for item in items.values() if (state := state_of(item, register.get(item['Key']))) in ('stale', 'missing')]


def problems(items, register, upstream):
    found = [f"{item['File']}:{item['Line']}: {item['Key']}: "
             + ('no description' if state == 'missing' else 'the code or its comment changed since the description was written')
             for item, state in open_items(items, register)]
    for key, entry in register.items():
        item = items.get(key)
        if item is None:
            found.append(f'register: {key} is not in the code any more')
        elif entry.get('x') and item['Text'] and not entry.get('why'):
            found.append(f"{item['File']}:{item['Line']}: {key}: a comment in the code and a second text in the register")
        elif entry.get('x') and upstream is not None and item['File'].startswith('RotationSolver') and item['File'] not in upstream:
            found.append(f"{item['File']}:{item['Line']}: {key}: upstream does not have this file, so the text belongs in the code")
        elif entry['w'] in [reader for reader, _ in entry['v']] or len({reader for reader, _ in entry['v']}) < len(entry['v']):
            found.append(f'register: {key}: confirmed by its writer or twice by one reader')
    return found


# ---- answers of a writer or a reader


def answer(items, register, upstream, lines, who, now, reading):
    """Applies the answers; returns the texts that go into the code and what was refused."""
    into_code, refused = [], []
    for line in lines:
        key = line.get('k')
        item, entry = items.get(key), register.get(key)
        if item is None:
            refused.append(f'{key}: no such function')
            continue
        text = ' '.join(str(line.get('x') or '').split())
        state = state_of(item, entry)
        if reading and line.get('ok') is True and not text:
            if state in ('derived', 'missing', 'stale'):
                refused.append(f'{key}: {STATES[state]} - nothing to confirm')
            elif entry['w'] == who:
                refused.append(f'{key}: {who} wrote this text')
            elif who in [reader for reader, _ in entry['v']]:
                refused.append(f'{key}: {who} confirmed it already')
            else:
                entry['v'].append([who, now])
        elif not reading and line.get('keep') is True and not text:
            if state != 'stale' or entry is None:
                refused.append(f'{key}: {STATES[state]} - nothing to keep')
            else:
                register[key] = written(item, who, now, entry.get('x'), entry.get('why'))
        elif text:
            if reading and not line.get('why'):
                refused.append(f'{key}: a correction needs "why"')
            elif upstream is not None and item['File'] not in upstream:
                into_code.append((item, text))
            elif item['Text'] and not line.get('why'):
                refused.append(f'{key}: has a comment in the code; a text beside it needs "why" the comment is wrong')
            else:
                register[key] = written(item, who, now, text, line['why'] if item['Text'] else None)
        else:
            refused.append(f'{key}: no answer in {json.dumps(line, ensure_ascii=False)[:120]}')
    return into_code, refused


def comment(text, indent):
    """The text as a documentation comment, wrapped with a tab counted as four columns."""
    text = escape(text, quote=False)
    if len(text) + 4 * len(indent) + len('/// <summary></summary>') <= WIDTH:
        return [f'{indent}/// <summary>{text}</summary>']
    lines = textwrap.wrap(text, WIDTH - 4 * len(indent) - 4, break_long_words=False, break_on_hyphens=False)
    return [f'{indent}/// <summary>', *(f'{indent}/// {line}' for line in lines), f'{indent}/// </summary>']


def insert_comments(source, places):
    """source with a comment above each (first line, text), from the bottom up so that the lines keep their numbers. A
    comment that stands there already is replaced when it is a documentation comment and kept when it is a // block."""
    newline = '\r\n' if '\r\n' in source else '\n'
    lines = source.split(newline)
    for start, text in sorted(places, reverse=True):
        top = start - 1
        indent = re.match(r'\s*', lines[top]).group()
        above = top
        while above and lines[above - 1].lstrip().startswith('///'):
            above -= 1
        lines[above:top] = comment(text, indent)
    return newline.join(lines)


# ---- the pages


def cell(text):
    return re.sub(r'([\\|<>*_`\[\]])', r'\\\1', text)


def shortened(text, limit=ROW):
    if len(text) <= limit:
        return text
    sentence = re.match(r'.*?[.!?](?=\s)', text)
    if sentence and len(sentence.group()) <= limit:
        return sentence.group()
    return text[:limit].rsplit(' ', 1)[0].rstrip(' ,;:(') + ' …'


def anchor(heading):
    return re.sub(r'[^\w\- ]', '', heading.lower()).replace(' ', '-')


def pages(items, register, folders, concept_titles):
    """Every page under docs/functions as {name: text}."""
    by_page = defaultdict(list)
    for item in items.values():
        by_page[page_of(item['File'])].append(item)
    states = {key: state_of(item, register.get(key)) for key, item in items.items()}
    result = {}
    for page, members in by_page.items():
        types = defaultdict(list)
        for item in members:
            types[item['Key'] if item['Kind'] == 'type' else item['Key'][:len(item['Key']) - len(item['Name'])].rstrip('.')].append(item)
        out = [f'# {page}', '', '<!-- Written by function_docs.py; changes here are overwritten. -->', '',
               folders.get(page, {}).get('de', ''), '', '[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)']
        for name in sorted(types, key=str.lower):
            here = types[name]
            own = next((i for i in here if i['Kind'] == 'type'), None) or items.get(name)
            out += ['', f'## {name or "Ohne Typ"}', '']
            if own:
                about = text_of(own, register.get(own['Key']))
                out += [cell(about) + f' ({STATES[states[own["Key"]]]})' if about else STATES['missing'], '']
            files = sorted({i['File'] for i in here})
            out.append(' · '.join(f'[{Path(f).name}](../../{f})' for f in files))
            functions = sorted((i for i in here if i['Kind'] == 'function'), key=lambda i: (i['Name'].lower(), i['Name']))
            if functions:
                out += ['', '| Funktion | Was sie tut | Stand |', '|---|---|---|']
                out += [f"| {cell(i['Name'])} | {cell(shortened(text_of(i, register.get(i['Key']))))} | {STATES[states[i['Key']]]} |" for i in functions]
        result[f'{page}.md'] = '\n'.join(out) + '\n'

    names = sorted((i for i in items.values() if i['Kind'] == 'type'), key=lambda i: (i['Name'].lower(), i['Key']))
    out = ['# Typen von A bis Z', '', '<!-- Written by function_docs.py; changes here are overwritten. -->', '',
           '[Inhaltsverzeichnis](README.md)', '', '| Typ | Was er ist | Seite |', '|---|---|---|']
    out += [f"| {cell(i['Key'])} | {cell(shortened(text_of(i, register.get(i['Key'])), 160))} | [{page_of(i['File'])}]({page_of(i['File'])}.md#{anchor(i['Key'])}) |" for i in names]
    result['types.md'] = '\n'.join(out) + '\n'

    by_concept = defaultdict(list)
    for item in items.values():
        for concept in item['Concepts']:
            by_concept[concept].append(item)
    out = ['# Von den Konzepten zum Code', '', '<!-- Written by function_docs.py; changes here are overwritten. -->', '',
           'Jede Funktion, deren Kommentare ein Konzept nennen, unter diesem Konzept.', '', '[Inhaltsverzeichnis](README.md)']
    for concept in sorted(by_concept):
        name, title = concept_titles.get(concept, ('', ''))
        out += ['', f'## Konzept {concept:02d}' + (f': {title}' if title else ''), '']
        if name:
            out += [f'[{name}](../rotation-flow/{name})', '']
        out += [f"- [{cell(i['Key'])}]({page_of(i['File'])}.md#{anchor(i['Key'] if i['Kind'] == 'type' else i['Type'])})" for i in sorted(by_concept[concept], key=lambda i: i['Key'].lower())]
    result['concepts.md'] = '\n'.join(out) + '\n'

    def counted(members):
        tally = defaultdict(int)
        for item in members:
            tally[states[item['Key']]] += 1
        return tally
    whole = counted(items.values())
    out = ['# Die Funktionen des Codes: Inhaltsverzeichnis', '', '<!-- Written by function_docs.py; changes here are overwritten. -->', '',
           'Was jede Funktion tut, wo sie steht und wie oft ihre Beschreibung am heutigen Code bestätigt ist. Regeln, Bedeutung',
           'der Stände und Grenzen: [Konzept 27](../rotation-flow/27-function-documentation.md).', '',
           'Suchen: `python3 .github/scripts/audit/function_docs.py find <Wort>`; Aufrufer und Aufgerufene einer Funktion:',
           '`python3 .github/scripts/audit/function_docs.py show <Name>`.', '',
           '- [Typen von A bis Z](types.md)', '- [Von den Konzepten zum Code](concepts.md)', '',
           '## Seiten', '', '| Seite | Was dort steht | Einträge | verlässlich | 1× bestätigt | beschrieben | abgeleitet |', '|---|---|---|---|---|---|---|']
    columns = ('reliable', 'once', 'described', 'derived')
    for page in sorted(by_page, key=str.lower):
        tally = counted(by_page[page])
        out.append(f"| [{page}]({page}.md) | {folders.get(page, {}).get('de', '')} | {len(by_page[page])} | " + ' | '.join(str(tally[c]) for c in columns) + ' |')
    out.append(f'| Zusammen | | {len(items)} | ' + ' | '.join(str(whole[c]) for c in columns) + ' |')
    if whole['stale'] or whole['missing']:
        out += ['', f"Veraltet: {whole['stale']} · ohne Beschreibung: {whole['missing']}."]
    result['README.md'] = '\n'.join(out) + '\n'
    return result


def register_files(items, register):
    result = defaultdict(list)
    for key in sorted(register):
        result[page_of(items[key]['File']) if key in items else 'gone'].append(json.dumps(register[key], ensure_ascii=False, separators=(',', ':')))
    return {f'{page}.jsonl': '\n'.join(lines) + '\n' for page, lines in result.items()}


def concept_titles():
    result = {}
    for path in sorted((ROOT / CONCEPTS).glob('[0-9][0-9]-*.md')):
        heading = path.read_text(encoding='utf-8').split('\n', 1)[0]
        result[int(path.name[:2])] = (path.name, heading.split('·', 1)[-1].lstrip('# ').strip())
    return result


def folders():
    path = ROOT / FOLDERS
    return json.loads(path.read_text(encoding='utf-8')) if path.exists() else {}


def expected(items, register):
    files = {DOCS / name: text for name, text in pages(items, register, folders(), concept_titles()).items()}
    return files | {REGISTER / name: text for name, text in register_files(items, register).items()}


def on_disk():
    return {path.relative_to(ROOT) for path in [*(ROOT / DOCS).glob('*.md'), *(ROOT / REGISTER).glob('*.jsonl')]}


def write(items, register):
    files = expected(items, register)
    (ROOT / REGISTER).mkdir(parents=True, exist_ok=True)
    for path, text in files.items():
        if not (ROOT / path).exists() or (ROOT / path).read_text(encoding='utf-8') != text:
            (ROOT / path).write_text(text, encoding='utf-8', newline='\n')
    for path in on_disk() - set(files):
        (ROOT / path).unlink()


# ---- looking up


def fingerprint(items):
    return digest(''.join(f"{key} {item['Code']}\n" for key, item in sorted(items.items())))


def graph(items):
    folder = Path(subprocess.run(['git', 'rev-parse', '--git-common-dir'], cwd=ROOT, capture_output=True, text=True, check=True).stdout.strip())
    folder = (ROOT / folder).resolve()
    cache = folder / f'function-graph-{fingerprint(items)}.tsv'
    if not cache.exists():
        with tempfile.TemporaryDirectory() as temporary:
            command = Path(temporary) / 'csc.json'
            command.write_text(dotnet(['build', 'RotationSolver/RotationSolver.csproj', '--no-restore', '-c', 'Release', f'-p:SolutionDir={ROOT}/',
                                       '-p:SkipCompilerExecution=true', '-p:ProvideCommandLineArgs=true', '-t:Compile', '-getItem:CscCommandLineArgs']), encoding='utf-8')
            pairs = dotnet(['run', str(TOOL), 'graph', str(ROOT), str(command)])
        for old in folder.glob('function-graph-*.tsv'):
            old.unlink()
        cache.write_text(pairs, encoding='utf-8')
    callers, called = defaultdict(list), defaultdict(list)
    for line in cache.read_text(encoding='utf-8').splitlines():
        source, target = line.split('\t')
        callers[target].append(source)
        called[source].append(target)
    return callers, called


def suspects(entry, called, register):
    """The called functions whose text was written after this one was last compared: it may rest on what they did before."""
    if not entry or not entry['v']:
        return []
    last = max(when for _, when in entry['v'])
    return [key for key in called if key in register and register[key]['s'] > last]


def matches(items, name):
    exact = [k for k in items if k == name]
    if exact:
        return exact
    plain = re.compile(r'(?:^|[.:])' + re.escape(name) + r'(?:$|[`(\[])', re.IGNORECASE)
    return [k for k in items if plain.search(k)]


def show(items, register, name, with_graph):
    keys = matches(items, name)
    if not keys:
        print(f'no function or type is called {name}; try: find {name}')
        return 1
    callers, called = graph(items) if with_graph else ({}, {})
    for key in keys[:12]:
        item, entry = items[key], register.get(key)
        state = state_of(item, entry)
        print(f"{key}\n  {item['File']}:{item['Line']} ({item['Lines']} lines)")
        print(f"  {STATES[state]}" + (f"; written {entry['s']}" + ''.join(f', confirmed {when} by {who}' for who, when in entry['v']) if entry and state != 'derived' else ''))
        text = text_of(item, entry)
        print(textwrap.fill(text or '-', 116, initial_indent='  ', subsequent_indent='  '))
        if item['Derived'] and item['Derived'] != text:
            print(textwrap.fill('In the code: ' + item['Derived'], 116, initial_indent='  ', subsequent_indent='  '))
        if item['Concepts']:
            print('  concepts ' + ', '.join(f'{c:02d}' for c in item['Concepts']))
        if with_graph and item['Kind'] == 'function':
            for title, others in (('called by', callers[key]), ('calls', called[key])):
                print(f'  {title} ({len(others)}): ' + ', '.join(others[:40]) + (' …' if len(others) > 40 else ''))
            for other in suspects(entry, called[key], register):
                print(f"  SUSPECT: the text of {other} is younger ({register[other]['s']}) than the last comparison here")
    if len(keys) > 12:
        print(f'… {len(keys) - 12} more: name the type too')
    return 0


def find(items, register, words):
    words = [w.lower() for w in words]
    hits = []
    for key, item in items.items():
        text = text_of(item, register.get(key))
        if all(w in key.lower() or w in text.lower() for w in words):
            hits.append((not all(w in item['Name'].lower() for w in words), key, text, item))
    for _, key, text, item in sorted(hits, key=lambda h: (h[0], h[1]))[:60]:
        print(f"{key}  [{STATES[state_of(item, register.get(key))].strip('*')}]  {item['File']}:{item['Line']}\n    {shortened(text, 200)}")
    print(f'{len(hits)} hit(s)' + (', the first 60 shown' if len(hits) > 60 else ''))
    return 0 if hits else 1


# ---- the self-test


def self_test():
    def item(key, code='c1', text='', derived='', file='RotationSolver/Engine/A.cs', kind='function'):
        return {'Key': key, 'Kind': kind, 'File': file, 'Line': 3, 'Start': 3, 'Lines': 9, 'Name': key.split('.', 1)[-1], 'Type': key.split('.')[0],
                'Code': code, 'Text': text, 'Loose': False, 'Derived': derived, 'Concepts': []}

    def tree(*items):
        return {i['Key']: i for i in items}
    up = {'RotationSolver/Engine/A.cs'}
    failed = []

    def expect(what, holds):
        if not holds:
            failed.append(what)

    items = tree(item('A.F()'))
    expect('a function without a text is a problem', any('no description' in p for p in problems(items, {}, up)))
    expect('one the code describes is none', not problems(tree(item('A.F()', derived='= 1')), {}, up))
    register = {}
    expect('a text of upstream goes to the register', answer(items, register, up, [{'k': 'A.F()', 'x': 'Does  it.'}], 'w', '1', False) == ([], []) and register['A.F()']['x'] == 'Does it.')
    expect('described, no problem', state_of(items['A.F()'], register['A.F()']) == 'described' and not problems(items, register, up))
    expect('the writer cannot confirm', answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'w', '2', True)[1])
    expect('a reader can', not answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r1', '2', True)[1] and state_of(items['A.F()'], register['A.F()']) == 'once')
    expect('but not twice', answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r1', '3', True)[1])
    answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r2', '3', True)
    expect('two readers make it reliable', state_of(items['A.F()'], register['A.F()']) == 'reliable')
    expect('a called text that is younger makes it suspect', suspects(register['A.F()'], ['B.G()', 'B.H()'], {'B.G()': {'s': '4'}, 'B.H()': {'s': '1'}}) == ['B.G()'])

    changed = tree(item('A.F()', code='c2'))
    settled = settle(changed, register, 'w2', '5')
    expect('changed code makes it stale, and settling does not hide that', state_of(changed['A.F()'], settled['A.F()']) == 'stale' and problems(changed, settled, up))
    expect('a stale text cannot be confirmed', answer(changed, settled, up, [{'k': 'A.F()', 'ok': True}], 'r3', '5', True)[1])
    answer(changed, settled, up, [{'k': 'A.F()', 'keep': True}], 'w2', '5', False)
    expect('kept, it starts again unconfirmed', state_of(changed['A.F()'], settled['A.F()']) == 'described' and settled['A.F()']['x'] == 'Does it.' and settled['A.F()']['w'] == 'w2')
    expect('nothing to keep where nothing changed', answer(changed, settled, up, [{'k': 'A.F()', 'keep': True}], 'w2', '6', False)[1])

    commented = tree(item('A.F()', text='Says it.'))
    expect('a comment without an entry counts as stale', state_of(commented['A.F()'], None) == 'stale')
    settled = settle(commented, {}, '-', '1')
    expect('settling takes it in', state_of(commented['A.F()'], settled['A.F()']) == 'described' and 'x' not in settled['A.F()'])
    answer(commented, settled, up, [{'k': 'A.F()', 'ok': True}], 'r1', '2', True)
    rewritten = tree(item('A.F()', text='Says more.'))
    expect('a rewritten comment is a new text', state_of(rewritten['A.F()'], settled['A.F()']) == 'stale' and settle(rewritten, settled, 'w', '3')['A.F()']['v'] == [])
    same = tree(item('A.F()', code='c2', text='Says it.'))
    expect('changed code under the same comment stays open', state_of(same['A.F()'], settle(same, settled, 'w', '3')['A.F()']) == 'stale')
    expect('a second text beside a comment is a problem', any('second text' in p for p in problems(commented, {'A.F()': dict(settled['A.F()'], x='Other.')}, up)))
    expect('it needs a reason', answer(commented, settled, up, [{'k': 'A.F()', 'x': 'Other.'}], 'w', '3', False)[1])
    answer(commented, settled, up, [{'k': 'A.F()', 'x': 'Other.', 'why': 'it returns false'}], 'r5', '3', True)
    expect('a correction needs one too', answer(items, {}, up, [{'k': 'A.F()', 'x': 'Other.'}], 'r6', '3', True)[1])
    expect('with one it counts', text_of(commented['A.F()'], settled['A.F()']) == 'Other.' and not problems(commented, settled, up))

    own = tree(item('A.F()', file='RotationSolver/Engine/A.Own.cs'))
    register = {}
    into, _ = answer(own, register, up, [{'k': 'A.F()', 'x': 'Does it.'}], 'w', '1', False)
    expect('a text of the fork goes into the code', len(into) == 1 and not register)
    expect('in the register it is a problem', any('belongs in the code' in p for p in problems(own, {'A.F()': written(own['A.F()'], 'w', '1', 'Does it.')}, up)))
    expect('a register entry of a removed function is a problem and goes', any('any more' in p for p in problems({}, {'A.F()': written(item('A.F()'), 'w', '1', 'x')}, up))
           and not settle({}, {'A.F()': written(item('A.F()'), 'w', '1', 'x')}, 'w', '2'))
    renamed = settle(tree(item('B.F()')), {'A.F()': dict(written(item('A.F()'), 'w', '1', 'Does it.'), v=[['r', '2']])}, 'w', '3')
    expect('a renamed type takes its texts along', renamed['B.F()']['x'] == 'Does it.' and renamed['B.F()']['k'] == 'B.F()' and renamed['B.F()']['v'])
    expect('another function does not', not settle(tree(item('B.G()')), {'A.F()': written(item('A.F()'), 'w', '1', 'Does it.')}, 'w', '3'))
    expect('a register written by hand cannot let the writer confirm', any('by its writer' in p for p in problems(items, {'A.F()': dict(written(items['A.F()'], 'w', '1', 'x'), v=[['w', '2']])}, up)))

    source = 'class A\r\n{\r\n\t// Why.\r\n\t[Obsolete]\r\n\tint F()\r\n\r\n\t/// <summary></summary>\r\n\tint G()\r\n}\r\n'
    got = insert_comments(source, [(4, 'Gives a & b <c>.'), (8, 'G.')])
    expect('comments go in above attributes, escaped, line ends kept', got == 'class A\r\n{\r\n\t// Why.\r\n\t/// <summary>Gives a &amp; b &lt;c&gt;.</summary>\r\n\t[Obsolete]\r\n\tint F()\r\n\r\n\t/// <summary>G.</summary>\r\n\tint G()\r\n}\r\n')
    long = insert_comments('\tint F()', [(1, 'word ' * 40)]).split('\n')
    expect('a long one is wrapped', long[0] == '\t/// <summary>' and long[-2] == '\t/// </summary>' and all(len(l) + 3 <= WIDTH for l in long))

    two = merge([item('P', kind='type', file='x/B.cs', text='From B.'), item('P', kind='type', file='x/P.cs')])
    expect('parts of a type are one', len(two) == 1 and two['P']['Text'] == 'From B.' and two['P']['File'] == 'x/P.cs')
    try:
        merge([item('A.F()'), item('A.F()')])
        expect('two functions of one key are refused', False)
    except SystemExit:
        pass
    made = pages(tree(item('A', kind='type', text='A | b.'), item('A.F()', derived='= a | b')), {}, {}, {})
    expect('a page escapes the table', '= a \\| b' in made['Engine.md'] and 'types.md' in made and '| 2 |' in made['README.md'])
    print('function_docs self-test ' + ('ok' if not failed else 'FAILED: ' + '; '.join(failed)))
    return 1 if failed else 0


# ---- the command line


def now():
    return datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%dT%H:%MZ')


def read_lines(path):
    return [json.loads(line) for line in Path(path).read_text(encoding='utf-8').splitlines() if line.strip()]


def main():
    if '--self-test' in sys.argv[1:]:
        return self_test()
    parser = argparse.ArgumentParser(description=__doc__.split('\n', 1)[0])
    commands = parser.add_subparsers(dest='command', required=True)
    commands.add_parser('find').add_argument('words', nargs='+')
    one = commands.add_parser('show')
    one.add_argument('name')
    one.add_argument('--no-graph', action='store_true')
    commands.add_parser('pending').add_argument('--json', action='store_true')
    apply = commands.add_parser('apply')
    apply.add_argument('file')
    apply.add_argument('--writer', required=True)
    confirm = commands.add_parser('confirm')
    confirm.add_argument('file')
    confirm.add_argument('--reader', required=True)
    commands.add_parser('pages').add_argument('--writer', default='-')
    commands.add_parser('check').add_argument('--report', action='store_true')
    given = parser.parse_args()

    items, register = scan(), load()
    if given.command == 'find':
        return find(items, register, given.words)
    if given.command == 'show':
        return show(items, register, given.name, not given.no_graph)
    if given.command == 'pending':
        waiting = open_items(items, register)
        for item, state in waiting:
            entry = register.get(item['Key'])
            if given.json:
                print(json.dumps({'k': item['Key'], 'file': item['File'], 'line': item['Line'], 'lines': item['Lines'], 'state': state, 'text': text_of(item, entry)}, ensure_ascii=False))
            else:
                print(f"{item['File']}:{item['Line']}: {item['Key']} ({STATES[state]})" + (f'\n    {text_of(item, entry)}' if state == 'stale' else ''))
        print(f'{len(waiting)} open', file=sys.stderr)
        return 0
    if given.command == 'check':
        upstream = upstream_files()
        if upstream is None:
            print('upstream/main is not fetched: whether a text belongs in the code is not checked')
        found = problems(items, register, upstream)
        found += [f'{FOLDERS}: no sentence for the page {page}' for page in sorted({page_of(i['File']) for i in items.values()} - set(folders()))]
        files = expected(items, register)
        found += [f'{path}: not what code and register give - run function_docs.py pages' for path, text in files.items()
                  if not (ROOT / path).exists() or (ROOT / path).read_text(encoding='utf-8') != text]
        found += [f'{path}: no page of the code any more - run function_docs.py pages' for path in sorted(on_disk() - set(files))]
        for line in found[:60]:
            print(line)
        tally = defaultdict(int)
        for key, item in items.items():
            tally[state_of(item, register.get(key))] += 1
        print(f'function documentation: {len(items)} functions and types, ' + ', '.join(f"{tally[s]} {STATES[s].strip('*')}" for s in STATES) + f'; {len(found)} problem(s)')
        return 1 if found and not given.report else 0

    when = now()
    if given.command == 'pages':
        write(items, settle(items, register, given.writer, when))
        return 0
    who = given.writer if given.command == 'apply' else given.reader
    register = settle(items, register, '-', when)
    into_code, refused = answer(items, register, upstream_files(), read_lines(given.file), who, when, given.command == 'confirm')
    by_file = defaultdict(list)
    for item, text in into_code:
        by_file[item['File']].append((item['Start'], text))
    for path, places in by_file.items():
        with open(ROOT / path, encoding='utf-8', newline='') as source:
            text = source.read()
        with open(ROOT / path, 'w', encoding='utf-8', newline='') as target:
            target.write(insert_comments(text, places))
    if into_code:
        items = scan()
        register = settle(items, register, who, when)
    write(items, register)
    for line in refused:
        print('refused: ' + line)
    print(f'{len(refused)} refused, {len(into_code)} written into the code')
    return 1 if refused else 0


if __name__ == '__main__':
    sys.exit(main())
