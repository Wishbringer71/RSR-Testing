#!/usr/bin/env python3
"""What does a function do, where is it, who calls it - and does its description still fit the code? (concept 27)

Every function and type under RotationSolver*/ has a description: the code itself where it is short enough to be shown
whole (derived, never out of date); for a method that fills in a stage of the rotation, the purpose its base class names
and the actions in the order they are asked (an extract: the conditions are missing); else the comment above it, or the
register for a function of upstream without a comment - a comment in upstream's file would be a line to merge at every
sync. The register (docs/functions/register/) also holds, per description, the fingerprint of the code and of the text
and who compared the two. A change of either removes the comparisons; two readers other than the writer make a
description reliable.

Looking up:
  function_docs.py find <word> [<word> ...]     names and descriptions that hold every word, the closest names first
  function_docs.py show <name> [--no-graph]     description, state, place, callers and called; a called function whose
                                                text is younger than the last comparison is named as suspect. The calls
                                                come from the compiler (needs a build that restored; about half a minute
                                                at the first call after a change, then cached under .git)
Keeping up, after a change of the code:
  function_docs.py pending [--json]             functions whose text is missing or older than their code
  function_docs.py apply <file> --writer <id>   one JSON line per function: {"k": key, "x": text}, or {"k": key,
                                                "keep": true} where the text still fits the changed code, or {"k": key,
                                                "comment": true} where the comment in the code is right now and the
                                                register's correction of it goes. A function in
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
import signal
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
# The classes whose virtual methods are the stages of a rotation; what a stage is for stands there.
STAGES = ('CustomRotation', 'DutyRotation')
# A type with this many functions fills a page of its own.
OWN_PAGE = 40
STATES = {'derived': 'abgeleitet', 'extract': 'Auszug', 'described': 'beschrieben', 'once': '1× bestätigt', 'reliable': '**verlässlich**',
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
    part named after the type before the others, and its fingerprint covers what any part adds to the head."""
    items = {}
    heads = defaultdict(set)
    for entry in entries:
        heads[entry['Key']].update([entry['Code']] if entry['Code'] else [])
        old = items.get(entry['Key'])
        if old is None:
            items[entry['Key']] = dict(entry, Files=[entry['File']])
            continue
        if entry['Kind'] != 'type' or old['Kind'] != 'type' or entry['Part'] is None or entry['Part'] != old['Part']:
            raise SystemExit(f"two functions or types share the key {entry['Key']}: {old['File']}, {entry['File']} - Keys.Of must tell them apart")
        files = old['Files'] + [entry['File']]
        first = entry['File'].rsplit('/', 1)[-1] == entry['Name'].split('`')[0] + '.cs'
        if first or (entry['Text'] and not old['Text']):
            old = dict(entry, Text=entry['Text'] or old['Text'], Derived=entry['Derived'] or old['Derived'])
        elif entry['Derived'] and not old['Derived']:
            old['Derived'] = entry['Derived']
        old['Files'] = files
        old['Concepts'] = sorted(set(old['Concepts']) | set(entry['Concepts']))
        items[entry['Key']] = old
    for key, found in heads.items():
        items[key]['Code'] = found.copy().pop() if len(found) == 1 else digest(' '.join([key, *sorted(found)]))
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


def written_text(item, entry):
    """The text somebody wrote: a register text with a reason stands above upstream's comment, else the comment, else the
    register."""
    if entry and entry.get('x') and (entry.get('why') or not item['Text']):
        return entry['x']
    return item['Text']


def text_of(item, entry):
    """The text that counts: the written one, else what the code says of itself."""
    return written_text(item, entry) or item['Derived'] or item.get('Extract', '')


def extract(items, register):
    """Gives every method that fills in a stage its extract: what the stage is for, from the text that counts there, and
    what this one asks. Any other function that hands out an action needs a text: its name promises nothing."""
    for item in items.values():
        item['Extract'] = ''
        for above in item['Above'] if item['Order'] else ():
            text = written_text(items[above], register.get(above)) if above in items and above.split('.')[0] in STAGES else ''
            if text:
                item['Extract'] = f"As {above.split('(')[0]}: {re.match(r'.*?[.!?](?= |$)|.*', text).group()} {item['Order']}"
                break


def state_of(item, entry):
    if not item['Text'] and not (entry and entry.get('x')):
        return 'derived' if item['Derived'] else 'extract' if item.get('Extract') else 'missing'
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


def unnamed(items, register):
    """The comments nobody has signed yet: new, or changed since they were taken in."""
    return [item for item in items.values() if item['Text'] and (entry := register.get(item['Key']) or {}).get('t') != digest(item['Text']) and not entry.get('why')]


def settle(items, register, writer, now):
    """What follows from the code alone: an entry of a removed function goes, one of a renamed type moves along, a new or
    rewritten comment is a new text of the writer - without one it stays open -, and what is derived is stamped with the
    time since when the code is what it is. A function whose code changed under the same text stays open, and so does one whose
    comment changed under a correction in the register."""
    extract(items, register)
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
            if (entry is None or entry.get('t') != digest(item['Text'])) and not (entry and entry.get('why')):
                if writer is None:
                    if entry is None:
                        continue
                else:
                    entry = written(item, writer, now)
        elif not (entry and entry.get('x')):
            if state_of(item, None) == 'missing':
                continue
            entry = entry if entry and entry['c'] == item['Code'] and 'w' not in entry else {'k': key, 'c': item['Code'], 's': now}
        result[key] = entry
    return result


def open_items(items, register):
    return [(item, state) for item in items.values() if (state := state_of(item, register.get(item['Key']))) in ('stale', 'missing')]


def problems(items, register, upstream):
    found = [f"{item['File']}:{item['Line']}: {item['Key']}: "
             + ('no description' if state == 'missing' else 'the code or its comment changed since the description was written')
             for item, state in open_items(items, register)]
    found += [f"{item['File']}:{item['Line']}: {key}: the register does not hold the code it shows - run function_docs.py pages"
              for key, item in items.items() if state_of(item, register.get(key)) in ('derived', 'extract') and (register.get(key) or {}).get('c') != item['Code']]
    for key, entry in register.items():
        item = items.get(key)
        if item is None:
            found.append(f'register: {key} is not in the code any more')
        elif 'w' not in entry:
            continue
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
            if state in ('derived', 'extract', 'missing', 'stale'):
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
        elif not reading and line.get('comment') is True and not text:
            if not (item['Text'] and entry and entry.get('why')):
                refused.append(f'{key}: no correction of a comment to take back')
            else:
                register[key] = written(item, who, now)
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
    comment that stands there already is replaced when it is a documentation comment - what it says of parameters and
    exceptions stays - and kept when it is a // block."""
    newline = '\r\n' if '\r\n' in source else '\n'
    lines = source.split(newline)
    for start, text in sorted(places, reverse=True):
        top = start - 1
        indent = re.match(r'\s*', lines[top]).group()
        above = top
        while above and lines[above - 1].lstrip().startswith('///'):
            above -= 1
        block = '\n'.join(re.sub(r'^\s*/// ?', '', line) for line in lines[above:top])
        rest = re.sub(r'<(summary|value|returns|remarks)\b[^>]*?(?:/>|>.*?</\1>)', '', block, flags=re.DOTALL)
        lines[above:top] = comment(text, indent) + [f'{indent}/// {line}' for line in rest.split('\n') if line.strip()]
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


def owner(item):
    """The key of the type an item belongs to, itself for a type."""
    return item['Key'] if item['Kind'] == 'type' else item['Key'][:len(item['Key']) - len(item['Name'])].rstrip('.')


def places(items):
    """The page of every item: that of its folder, or that of its type where the type has many functions there."""
    size = defaultdict(int)
    for item in items.values():
        size[page_of(item['File']), owner(item)] += item['Kind'] == 'function'
    return {key: page_of(item['File']) + ('.' + owner(item).split(':')[-1].replace('`', '-') if size[page_of(item['File']), owner(item)] >= OWN_PAGE else '')
            for key, item in items.items()}


def dead_links(files):
    """The links between the pages that lead nowhere."""
    targets = {name: {anchor(line.lstrip('# ')) for line in text.splitlines() if line.startswith('#')} for name, text in files.items()}
    return [f'{name}: the link {page}#{place} leads nowhere' for name, text in files.items() for page, place in re.findall(r'\]\(([\w.-]+\.md)(?:#([^)]*))?\)', text)
            if page not in targets or (place and place not in targets[page])]


def pages(items, register, folders, concept_titles):
    """Every page under docs/functions as {name: text}."""
    place = places(items)
    by_page = defaultdict(list)
    for item in items.values():
        by_page[place[item['Key']]].append(item)
    states = {key: state_of(item, register.get(key)) for key, item in items.items()}
    result = {}
    for page, members in by_page.items():
        types = defaultdict(list)
        for item in members:
            types[owner(item)].append(item)
        folder = page_of(members[0]['File'])
        out = [f'# {page}', '', '<!-- Written by function_docs.py; changes here are overwritten. -->', '',
               folders.get(page, {}).get('de', '') if page == folder else f'Ein Typ aus {folder}.', '', '[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)']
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
    out += [f"| {cell(i['Key'])} | {cell(shortened(text_of(i, register.get(i['Key'])), 160))} | [{place[i['Key']]}]({place[i['Key']]}.md#{anchor(i['Key'])}) |" for i in names]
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
        out += [f"- [{cell(i['Key'])}]({place[i['Key']]}.md#{anchor(owner(i) or 'Ohne Typ')})" for i in sorted(by_concept[concept], key=lambda i: i['Key'].lower())]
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
           '## Seiten', '', '| Seite | Was dort steht | Einträge | verlässlich | 1× bestätigt | beschrieben | Auszug | abgeleitet |', '|---|---|---|---|---|---|---|---|']
    columns = ('reliable', 'once', 'described', 'extract', 'derived')
    for page in sorted(by_page, key=str.lower):
        tally = counted(by_page[page])
        out.append(f"| [{page}]({page}.md) | {folders.get(page, {}).get('de', '') or 'Typ aus ' + page_of(by_page[page][0]['File'])} | {len(by_page[page])} | " + ' | '.join(str(tally[c]) for c in columns) + ' |')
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


def drift(files, disk):
    """Where the pages and the register on disk ({path: text}) are not what code and register give."""
    return ([f'{path}: not what code and register give - run function_docs.py pages' for path, text in files.items() if disk.get(path) != text]
            + [f'{path}: no page of the code any more - run function_docs.py pages' for path in sorted(set(disk) - set(files))])


def findings(items, register, upstream, folders, files, disk):
    """Everything check refuses."""
    return (problems(items, register, upstream)
            + [f'{FOLDERS}: no sentence for the page {page}' for page in sorted({page_of(i['File']) for i in items.values()} - set(folders))]
            + drift(files, disk) + dead_links({path.name: text for path, text in files.items() if path.suffix == '.md'}))


def write(items, register):
    extract(items, register)
    files = expected(items, register)
    (ROOT / REGISTER).mkdir(parents=True, exist_ok=True)
    for path, text in files.items():
        if not (ROOT / path).exists() or (ROOT / path).read_text(encoding='utf-8') != text:
            (ROOT / path).write_text(text, encoding='utf-8', newline='\n')
    for path in on_disk() - set(files):
        (ROOT / path).unlink()


# ---- looking up


def fingerprint(items):
    """Changes with the code and with the tool that reads the calls in it."""
    return digest(''.join(f"{key} {item['Code']}\n" for key, item in sorted(items.items())) + digest((ROOT / TOOL).read_text(encoding='utf-8')))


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
    """The called functions whose text, or whose derived code, is younger than the last comparison here: the text may rest on
    what they did before."""
    if not entry or not entry.get('v'):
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
        print(f"  {STATES[state]}" + (f"; written {entry['s']}" + ''.join(f', confirmed {when} by {who}' for who, when in entry['v']) if entry and 'w' in entry else ''))
        text = text_of(item, entry)
        print(textwrap.fill(text or '-', 116, initial_indent='  ', subsequent_indent='  '))
        for more in (item['Derived'], '' if state == 'extract' else item['Order']):
            if more and more != text:
                print(textwrap.fill('In the code: ' + more, 116, initial_indent='  ', subsequent_indent='  '))
        if item['Concepts']:
            print('  concepts ' + ', '.join(f'{c:02d}' for c in item['Concepts']))
        if with_graph and ':' in key:
            print('  callers and called not known: the calls are read from the project of the plugin only')
        elif with_graph and item['Kind'] == 'function':
            for title, others in (('called by', callers[key]), ('calls', called[key])):
                print(f'  {title} ({len(others)}): ' + ', '.join(others[:40]) + (' …' if len(others) > 40 else ''))
            for other in suspects(entry, called[key], register):
                print(f"  SUSPECT: {other} is younger ({register[other]['s']}) than the last comparison here")
    if len(keys) > 12:
        print(f'… {len(keys) - 12} more: name the type too')
    return 0


def hits(items, register, words):
    """(key, text) of what holds every word, closest first: a word that is one in the name (raise in RaiseSpell) before one inside
    another word, both before one only in the text; then the name with the least beside it."""
    words = [w.lower() for w in words]
    result = []
    for key, item in items.items():
        text = text_of(item, register.get(key))
        if all(w in key.lower() or w in text.lower() for w in words):
            name = item['Name'].split('(')[0].split('.')[-1]
            parts = [p.lower() for p in re.findall(r'[A-Z]+(?![a-z])|[A-Z]?[a-z]+|\d+', name)]
            far = sum(0 if w in parts else 1 if w in name.lower() else 2 for w in words)
            result.append((far, len(parts), key, text))
    return [(key, text) for _, _, key, text in sorted(result)]


def find(items, register, words):
    found = hits(items, register, words)
    for key, text in found[:60]:
        item = items[key]
        print(f"{key}  [{STATES[state_of(item, register.get(key))].strip('*')}]  {item['File']}:{item['Line']}\n    {shortened(text, 200)}")
    print(f'{len(found)} hit(s)' + (', the closest 60 shown: add a word' if len(found) > 60 else ''))
    return 0 if found else 1


def verdict(found, report):
    return 1 if found and not report else 0


# ---- the self-test


def self_test():
    def item(key, code='c1', text='', derived='', file='RotationSolver/Engine/A.cs', kind='function', order='', above=(), part=None):
        return {'Key': key, 'Kind': kind, 'File': file, 'Line': 3, 'Start': 3, 'Lines': 9, 'Name': key.split('.', 1)[-1], 'Type': key.split('.')[0],
                'Code': code, 'Text': text, 'Loose': False, 'Derived': derived, 'Order': order, 'Above': list(above), 'Part': part, 'Concepts': []}

    def tree(*items):
        return {i['Key']: i for i in items}
    up = {'RotationSolver/Engine/A.cs'}
    failed = []

    def expect(what, holds):
        if not holds:
            failed.append(what)

    items = tree(item('A.F()'))
    expect('a function without a text is a problem', any('no description' in p for p in problems(items, {}, up)))
    shown = tree(item('A.F()', derived='= 1'))
    stamped = settle(shown, {}, None, '1')
    expect('one the code describes is none once its code is stamped', any('does not hold' in p for p in problems(shown, {}, up)) and not problems(shown, stamped, up)
           and state_of(shown['A.F()'], stamped['A.F()']) == 'derived')
    later = tree(item('A.F()', code='c2', derived='= 2'))
    expect('the stamp keeps its time until the code changes', settle(shown, stamped, None, '9') == stamped and problems(later, stamped, up) and settle(later, stamped, None, '9')['A.F()']['s'] == '9')
    expect('code that is no longer shown whole needs a text', state_of(items['A.F()'], stamped['A.F()']) == 'missing' and not settle(items, stamped, None, '9'))

    # The extract: only where the stage a method fills in says what it is for.
    stages = tree(item('CustomRotation.GeneralGCD(out IAction?)', text='wrong'), item('X.GeneralGCD(out IAction?)', order='Asks A.', above=['CustomRotation.GeneralGCD(out IAction?)']),
                  item('X.Help(out IAction?)', order='Asks B.'), item('Y.M(out IAction?)', order='Asks C.', above=['X.Told(out IAction?)']), item('X.Told(out IAction?)', text='Told.'), item('X.Short()', order='', above=['CustomRotation.GeneralGCD(out IAction?)']))
    register = {'CustomRotation.GeneralGCD(out IAction?)': written(stages['CustomRotation.GeneralGCD(out IAction?)'], 'w', '1', 'The next GCD. Null without.', 'why')}
    extract(stages, register)
    expect('a stage shows its purpose as corrected, and what it asks', text_of(stages['X.GeneralGCD(out IAction?)'], None) == 'As CustomRotation.GeneralGCD: The next GCD. Asks A.')
    expect('it is an extract, not derived, and cannot be confirmed', state_of(stages['X.GeneralGCD(out IAction?)'], None) == 'extract'
           and answer(stages, dict(register), up, [{'k': 'X.GeneralGCD(out IAction?)', 'ok': True}], 'r', '2', True)[1])
    expect('a helper, a base that is no stage and a function without actions need a text', all(state_of(stages[k], None) == 'missing' for k in ('X.Help(out IAction?)', 'Y.M(out IAction?)', 'X.Short()')))
    extract(stages, {})
    expect('a stage whose purpose nobody wrote gives none', state_of(dict(stages['X.GeneralGCD(out IAction?)'], Extract=''), None) == 'missing')

    register = {}
    expect('a text of upstream goes to the register', answer(items, register, up, [{'k': 'A.F()', 'x': 'Does  it.'}], 'w', '1', False) == ([], []) and register['A.F()']['x'] == 'Does it.')
    expect('described, no problem', state_of(items['A.F()'], register['A.F()']) == 'described' and not problems(items, register, up))
    expect('the writer cannot confirm', answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'w', '2', True)[1])
    expect('a reader can', not answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r1', '2', True)[1] and state_of(items['A.F()'], register['A.F()']) == 'once')
    expect('but not twice', answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r1', '3', True)[1])
    answer(items, register, up, [{'k': 'A.F()', 'ok': True}], 'r2', '3', True)
    expect('two readers make it reliable', state_of(items['A.F()'], register['A.F()']) == 'reliable')
    staged = tree(item('CustomRotation.G()', 'c1', text='Heals.'), item('X_Reborn.G()', 'c2', order='Asks for A.', above=['CustomRotation.G()']))
    extract(staged, {})
    held = settle(staged, {}, 'w', '1')
    staged['X_Reborn.G()'].pop('Extract')
    expect('a stage read anew from the code keeps its stamp', 'X_Reborn.G()' in held and settle(staged, held, 'w', '9') == held)
    expect('a called text or stamped code that is younger makes it suspect', suspects(register['A.F()'], ['B.G()', 'B.H()', 'B.I()'], {'B.G()': {'s': '4'}, 'B.H()': {'s': '1'}, 'B.I()': {'k': 'B.I()', 'c': 'x', 's': '5'}}) == ['B.G()', 'B.I()'])
    expect('a register written by hand cannot hold one reader twice', any('twice' in p for p in problems(items, {'A.F()': dict(register['A.F()'], v=[['r1', '2'], ['r1', '3']])}, up)))
    corrected = {'A.F()': dict(register['A.F()'], v=[*register['A.F()']['v']])}
    answer(items, corrected, up, [{'k': 'A.F()', 'x': 'Better.', 'why': 'wrong'}], 'r3', '4', True)
    expect('a correction starts without a confirmation, its reader is its writer', state_of(items['A.F()'], corrected['A.F()']) == 'described' and corrected['A.F()']['w'] == 'r3')

    changed = tree(item('A.F()', code='c2'))
    settled = settle(changed, register, 'w2', '5')
    expect('changed code makes it stale, and settling does not hide that', state_of(changed['A.F()'], settled['A.F()']) == 'stale' and problems(changed, settled, up))
    expect('a stale text cannot be confirmed', answer(changed, settled, up, [{'k': 'A.F()', 'ok': True}], 'r3', '5', True)[1])
    answer(changed, settled, up, [{'k': 'A.F()', 'keep': True}], 'w2', '5', False)
    expect('kept, it starts again unconfirmed', state_of(changed['A.F()'], settled['A.F()']) == 'described' and settled['A.F()']['x'] == 'Does it.' and settled['A.F()']['w'] == 'w2')
    expect('nothing to keep where nothing changed', answer(changed, settled, up, [{'k': 'A.F()', 'keep': True}], 'w2', '6', False)[1])

    commented = tree(item('A.F()', text='Says it.'))
    expect('a comment without an entry counts as stale', state_of(commented['A.F()'], None) == 'stale')
    expect('nobody named takes no comment in', not settle(commented, {}, None, '1') and unnamed(commented, {}) == [commented['A.F()']])
    settled = settle(commented, {}, 'w', '1')
    expect('its writer cannot confirm it', answer(commented, settled, up, [{'k': 'A.F()', 'ok': True}], 'w', '2', True)[1] and not unnamed(commented, settled))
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
    changed_too = tree(item('A.F()', text='Says it now.'))
    kept = settle(changed_too, settled, 'upstream', '4')
    expect("a comment changed under a correction leaves the correction and stays open", kept['A.F()'].get('x') == 'Other.' and state_of(changed_too['A.F()'], kept['A.F()']) == 'stale' and not unnamed(changed_too, kept))
    again = dict(kept)
    answer(changed_too, again, up, [{'k': 'A.F()', 'keep': True}], 'w', '5', False)
    expect('the correction can be kept with its reason', again['A.F()']['why'] == 'it returns false' and text_of(changed_too['A.F()'], again['A.F()']) == 'Other.' and not problems(changed_too, again, up))
    answer(changed_too, kept, up, [{'k': 'A.F()', 'comment': True}], 'w', '5', False)
    expect('or the comment taken instead', text_of(changed_too['A.F()'], kept['A.F()']) == 'Says it now.' and not problems(changed_too, kept, up))
    expect('nothing to take back without a correction', answer(changed_too, kept, up, [{'k': 'A.F()', 'comment': True}], 'w', '6', False)[1])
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

    tagged = insert_comments('\t/// <summary>\n\t/// Old.\n\t/// </summary>\n\t/// <param name="a">The a.</param>\n\t/// <returns>Old\n\t/// too.</returns>\n\t/// <exception cref="E">Ever.</exception>\n\tint F()', [(7, 'New.')])
    expect('what a comment says of parameters and exceptions stays', tagged == '\t/// <summary>New.</summary>\n\t/// <param name="a">The a.</param>\n\t/// <exception cref="E">Ever.</exception>\n\tint F()')

    def part(code, file='x/B.cs', space='N', **more):
        return item('P', kind='type', file=file, code=code, part=space, **more)
    two = merge([part('', text='From B.'), part('h', file='x/P.cs')])
    expect('parts of a type are one', len(two) == 1 and two['P']['Text'] == 'From B.' and two['P']['File'] == 'x/P.cs')
    expect('a part that adds nothing to the head keeps the fingerprint, a new base changes it', two['P']['Code'] == 'h' == merge([part('h')])['P']['Code'] and merge([part('h'), part('i')])['P']['Code'] not in ('h', 'i')
           and merge([part('')])['P']['Code'] == merge([part(''), part('', file='x/C.cs')])['P']['Code'] != '')
    for what, twice in (('two functions of one key', [item('A.F()'), item('A.F()')]), ('two types of one name', [item('P', kind='type'), item('P', kind='type')]),
                        ('parts in two namespaces', [part('h'), part('h', space='M')])):
        try:
            merge(twice)
            expect(what + ' are refused', False)
        except SystemExit:
            pass
    with tempfile.TemporaryDirectory() as temporary:
        (Path(temporary) / 'a.jsonl').write_text('{"k": "A.F()"}\n', encoding='utf-8')
        expect('the register is read', list(load(Path(temporary))) == ['A.F()'])
        (Path(temporary) / 'b.jsonl').write_text('{"k": "A.F()"}\n', encoding='utf-8')
        try:
            load(Path(temporary))
            expect('a key that stands twice in the register is refused', False)
        except SystemExit:
            pass

    found = [key for key, _ in hits(tree(item('A.Praise()'), item('A.GeneralGCD()', derived='raise'), item('A.RaiseTheDeadNow()'), item('A.RaiseSpell()')), {}, ['raise'])]
    expect('the closest name comes first', found == ['A.RaiseSpell()', 'A.RaiseTheDeadNow()', 'A.Praise()', 'A.GeneralGCD()'])
    made = pages(tree(item('A', kind='type', text='A | b.'), item('A.F()', derived='= a | b')), {}, {}, {})
    expect('a page escapes the table', '= a \\| b' in made['Engine.md'] and 'types.md' in made and '| 2 |' in made['README.md'])
    many = tree(item('A', kind='type', text='A.'), *(item(f'A.F{n}()', derived='= 1') for n in range(OWN_PAGE)), item('Gen:B', kind='type', file='RotationSolver.Gen/B.cs'),
                dict(item('Gen:B.G()', derived='= 1', file='RotationSolver.Gen/B.cs'), Name='G()', Type='B', Concepts=[7]), item('C.F()', derived='= 2'))
    many['Gen:B']['Name'] = 'Gen:B'
    signed = settle(many, {}, 'w', '1')
    signed['A.F0()'] = dict(written(many['A.F0()'], 'w', '1', 'Once.'), v=[['r', '2']])
    made = pages(many, signed, {}, {})
    expect('a type with many functions fills a page of its own', '| F1() |' in made['Engine.A.md'] and 'C.F' not in made['Engine.A.md'] and '## C' in made['Engine.md'] and '| F1() |' not in made['Engine.md'])
    expect('a page names the state of each function', re.search(r'F0\(\) \| Once\. \| 1× bestätigt', made['Engine.A.md']) and re.search(r'F1\(\) \| = 1 \| abgeleitet', made['Engine.A.md']))
    expect('every link between the pages leads somewhere', not dead_links(made) and '](Gen.md#genb)' in made['concepts.md'] and dead_links({'a.md': '# A\n[x](a.md#b) [y](c.md)'}) == ['a.md: the link a.md#b leads nowhere', 'a.md: the link c.md# leads nowhere'])

    files = {Path('p.md'): 'new'}
    expect('a page that is not what code and register give is named', len(drift(files, {Path('p.md'): 'old'})) == len(drift(files, {})) == 1 and not drift(files, {Path('p.md'): 'new'}))
    expect('a page of nothing is named', len(drift(files, {Path('p.md'): 'new', Path('q.md'): 'x'})) == 1)
    sound = findings(shown, stamped, up, {'Engine': {}}, files, dict(files))
    expect('check gathers all of it', not sound and all(findings(*given) for given in (
        (items, {}, up, {'Engine': {}}, files, dict(files)), (shown, stamped, up, {}, files, dict(files)), (shown, stamped, up, {'Engine': {}}, files, {}),
        (shown, stamped, up, {'Engine': {}}, {Path('p.md'): '[x](q.md)'}, {Path('p.md'): '[x](q.md)'}))))
    expect('and refuses, unless it only reports', (verdict(['x'], False), verdict(['x'], True), verdict([], False)) == (1, 0, 0))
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
    commands.add_parser('pages').add_argument('--writer')
    commands.add_parser('check').add_argument('--report', action='store_true')
    given = parser.parse_args()
    if hasattr(signal, 'SIGPIPE'):
        signal.signal(signal.SIGPIPE, signal.SIG_DFL)

    items, register = scan(), load()
    extract(items, register)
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
        found = findings(items, register, upstream, folders(), expected(items, register), {path: (ROOT / path).read_text(encoding='utf-8') for path in on_disk()})
        for line in found[:60]:
            print(line)
        tally = defaultdict(int)
        for key, item in items.items():
            tally[state_of(item, register.get(key))] += 1
        print(f'function documentation: {len(items)} functions and types, ' + ', '.join(f"{tally[s]} {STATES[s].strip('*')}" for s in STATES) + f'; {len(found)} problem(s)')
        return verdict(found, given.report)

    when = now()
    if given.command == 'confirm' or (given.command == 'pages' and not given.writer):
        if new := unnamed(items, register):
            sys.exit('\n'.join(f"{i['File']}:{i['Line']}: {i['Key']}" for i in new[:20])
                     + f'\n{len(new)} comment(s) new or changed: name who wrote them - pages --writer <id>, upstream for a sync')
    if given.command == 'pages':
        write(items, settle(items, register, given.writer, when))
        return 0
    who = given.writer if given.command == 'apply' else given.reader
    register = settle(items, register, who, when)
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
