#!/usr/bin/env python3
"""Does every code comment and every document that names a concept section point at a section that is there?

The code names its concept as `concept 01, "Satz je Stufe aus den Stufenführern"`: the number of the file under
docs/rotation-flow/ and the title of the section. When a section moves to another concept (concept 20, "Ordnung der
Konzepte": the Crucible from 01 to 21) or is renamed, the comment keeps the old pair, reads well, and sends the next
reader to a file where the section is not. Nothing fails from that - which is why this check exists (A648).

A title counts as found in file NN when a heading (`## Title`), a bold paragraph or list-item title (`**Title**`,
`- **Title**`) or an italic paragraph or list-item title (`*Title*`, `- *Title*`) there starts with it, quotation marks
and backticks left out; a comment may shorten a long title. `concept 01` alone names no section. A section named by its
identifier - `concept 21, K12`, `Konzept 09, D3` - is held against the file as well: the identifier must be defined
there, as the start of a heading (`### C3 · ...`), of a bold or italic title (`*B2b, ...*`, `*Entscheidung D3 (...)*`),
of a table row (`| D10 |`), of a list item (`- P6, ...`), or on a line that lists the identifiers of a section
(`Die Kennungen dieses Abschnitts: K1 ...`). A mere mention - `*K10: an assumption*`, `(K1)` in a sentence - defines
nothing. An archive number (`A520`) is no section. Before 18.12.2026 only the quoted form was checked, and three code
comments and nine reasons in fixed_values.json pointed at concept 01, K12 after K12 had moved to concept 21 (A1161).
Comments whose number names no concept file are reported too. "Concept" at the start
of a sentence counts as well, and a title that a comment wraps onto its next line is read across the break (A1149:
`Concept 14, "Das Ende der Gruppe"` in five places and a title over two lines were never checked). The Python scripts
under .github/scripts are read like the C# code; this file is left out, because its self-test strings are wrong
references on purpose.

The documents name a section as Konzept NN, then the title in German low-high quotation marks (U+201E, U+201C), and
inside the job concept a job code between the two; every such reference in docs/ and TODO.md is held the same way,
across line breaks (concept 20, "Wie die Ordnung gehalten wird"). A title in angle brackets is a placeholder, no
reference. A document may also name the file itself - `NN-name.md`, then the title in those quotation marks, after a
comma or in parentheses; that form is held against the document of that name under docs/, wherever it lies, so a
method document numbered like a concept is not mistaken for it. CLAUDE.md and the rule files under .claude/ are read
too, because they point the work at concept sections (A1169: two references in concept 03 named a section of concept 25
that never existed, in the file-name form nothing checked).

A reference to an entry of TODO.md is held the same way (concept 20, "Wie die Ordnung gehalten wird", A1532): in a
document TODO, TODO-Punkt or `TODO.md`, then the title in German quotation marks, and every further title a semicolon
joins to it; in code the word TODO or TODO.md, then the title in straight quotation marks. The title has to be the
start of an entry of TODO.md - a heading (`### Title · N`) or a bold list-item title. An entry that a loop closed leaves
the file, and a document that still names it calls open what is built. A C# comment that names TODO.md without a title
is reported as well: nobody finds it again when the entry closes. The archive is not read, it names closed entries
rightly.

Usage:
  check_concept_refs.py              report every reference whose section is not in its file; exit 1 if any
  check_concept_refs.py --self-test  constructed files and comments, right and wrong ones
"""
import re
import sys
import tempfile
from pathlib import Path

CONCEPT_DIR = Path('docs/rotation-flow')
CODE_DIRS = (Path('RotationSolver'), Path('RotationSolver.SourceGenerators'), Path('.github/scripts'))
SELF = Path(__file__).resolve()
REF = re.compile(r'concept (\d{2}), "([^"]+)"', re.IGNORECASE)
COMMENT_LEAD = re.compile(r'^\s*(?:[\'"](?=///|//|#))?(?:///|//|#|\*)?\s*')
OPEN_REF = re.compile(r'concept(?: \d{2}(?:, ?(?:"[^"]*)?)?)?\s*$', re.IGNORECASE)
LITERAL_END = re.compile(r'[\'"]\s*,?\s*$')
# A line break written as an escape inside a script's string, as a self-test models a comment of two lines.
ESCAPED_BREAK = re.compile(r'\\n\s*(?:///|//|#|\*)?\s*')
DOC_DIRS = (Path('docs'), Path('.claude'))
DOC_FILES = (Path('TODO.md'), Path('CLAUDE.md'), Path('.github/scripts/audit/README.md'))
NAMED_DIR = Path('docs')
ID_REF = re.compile(r'(?i:concept|Konzept)\s+(\d{2}),\s+(?!A\d)([A-Z][A-Za-z]?\d+[a-z]?)(?![\w\-–]|\.\d)')
DOC_REF = re.compile(r'Konzept\s+(\d{2}),\s+(?:[A-Z]{3},\s+)?„([^“"]+)[“"]')
DOC_FILE_REF = re.compile(r'`?(\d{2}-[a-z0-9-]+\.md)`?(?:,\s+|\s*\(\s*)„([^“"]+)[“"]')
TODO_FILE = Path('TODO.md')
TODO_DOC_REF = re.compile(r'`?TODO(?:\.md|-Punkte?)?`?[,:]?\s+(?=„)((?:„[^“"]+[“"](?:\s*\([^()]*\))?(?:;\s*(?:und\s+)?(?=„))?)+)')
TODO_TITLE = re.compile(r'„([^“"]+)[“"]')
TODO_CODE_REF = re.compile(r'\bTODO(?:\.md)?`?,?\s+"([^"]+)"')
TODO_BARE = re.compile(r'\bTODO\.md\b(?!,?\s+")')
TODO_ENTRY = re.compile(r'^(?:### +(?P<h>.+?)(?: · [A-Z, ]+)?\s*$|- \*\*(?P<b>[^*]+)\*\*)', re.M)
TITLE = re.compile(r'^(?:#{1,6} +(?P<h>.+?)\s*$|\s*(?:> )?(?:- )?\*\*(?P<b>[^*]+)\*\*|\s*(?:- )?\*(?P<i>[^*]+)\*)')
BOLD_OPEN = re.compile(r'^\s*(?:> )?(?:- )?\*\*[^*]+$')
QUOTES = str.maketrans('', '', '„“”"‚‘’`')


def norm(text):
    """A title as compared: quotation marks and backticks dropped - a heading may quote a phrase or mark a name as
    code that the comment writes plain."""
    return ' '.join(text.translate(QUOTES).split())


def titles(path):
    """Every heading, bold paragraph title and italic paragraph or list-item title of a concept, as written."""
    out = []
    lines = path.read_text(encoding='utf-8').splitlines()
    for number, line in enumerate(lines):
        m = TITLE.match(line)
        if m:
            out.append(norm(m.group('h') or m.group('b') or m.group('i')))
        elif BOLD_OPEN.match(line):
            # a bold title the wrap carried onto the next line: read it up to its closing marks
            m = TITLE.match(' '.join([line] + lines[number + 1:number + 3]))
            if m and m.group('b'):
                out.append(norm(m.group('b')))
    return out


def concept_files(directory):
    """Concept number -> its titles."""
    files = {}
    for path in sorted(directory.glob('[0-9][0-9]-*.md')):
        files[path.name[:2]] = titles(path)
    return files


def defines(text, ident):
    """Whether a concept defines the section identifier: at the start of a heading, a bold or italic title (a word may
    stand before it, as in "Entscheidung D3"), a table row or a list item, or on a line listing a section's
    identifiers. An identifier followed by a colon in a title is a mention of it, not its definition."""
    i = re.escape(ident)
    patterns = (rf'^#{{1,6}} +(?:\w+ )?{i}(?=[\s–·:,(-]|$)',
                rf'^\s*(?:> )?(?:- )?\*{{1,2}}(?:\w+ )?{i}(?=[\s–·,(])',
                rf'^\|\s*{i}(?=[\s|])',
                rf'^\s*- {i},',
                rf'^.*Kennungen[^:\n]*:.*(?<![\w-]){i}(?![\w-])')
    return any(re.search(pattern, text, re.M) for pattern in patterns)


def concept_texts(directory):
    """Concept number -> its text."""
    return {path.name[:2]: path.read_text(encoding='utf-8') for path in sorted(directory.glob('[0-9][0-9]-*.md'))}


def named_documents(directory):
    """File name -> the titles of every document of that name under the directory; a name used twice keeps the
    titles of both, so a reference to either passes."""
    names = {}
    for path in sorted(directory.rglob('*.md')) if directory.is_dir() else ():
        names.setdefault(path.name, []).extend(titles(path))
    return names


def code_files(code_dirs):
    """Every C# and Python file under the code directories and the JSON lists of the checks (the reasons of
    fixed_values.json name concept sections, A1161); build output and this script left out."""
    for directory in code_dirs:
        if not directory.is_dir():
            continue
        for path in sorted(p for pattern in ('*.cs', '*.py', '*.json') for p in directory.rglob(pattern)):
            if '/obj/' in path.as_posix() or '/bin/' in path.as_posix() or path.resolve() == SELF:
                continue
            yield path


def references(path):
    """(line number, match) for every reference that starts on a line. A title left open at the end of a line runs on
    into the next one: the comment marker there is dropped, and so are the quote that closes a string literal and the
    one that opens the next - a generator script writes a C# comment as one literal per line."""
    lines = path.read_text(encoding='utf-8', errors='replace').splitlines()
    if path.suffix == '.json':
        lines = [line.replace('\\"', '"') for line in lines]
    if path.suffix == '.py':
        lines = [ESCAPED_BREAK.sub(' ', line) for line in lines]
    for number, line in enumerate(lines, 1):
        yield from ((number, m) for m in REF.finditer(line))
        yield from ((number, m) for m in ID_REF.finditer(line))
        if OPEN_REF.search(line) and number < len(lines):
            head = LITERAL_END.sub('', line) if path.suffix == '.py' else line.rstrip()
            joined = f'{head.rstrip()} {COMMENT_LEAD.sub("", lines[number])}'
            m = OPEN_REF.search(head.rstrip())
            run_on = REF.match(joined, m.start()) if m else None
            if run_on:
                yield number, run_on


def doc_files(doc_dirs, doc_files_):
    """Every Markdown document under the document directories, and the single files named."""
    for directory in doc_dirs:
        if directory.is_dir():
            yield from sorted(directory.rglob('*.md'))
    yield from (path for path in doc_files_ if path.is_file())


def doc_references(path):
    """(line number, match) for every document reference to a concept section; the title may run over line breaks."""
    text = path.read_text(encoding='utf-8')
    matches = sorted([*DOC_REF.finditer(text), *DOC_FILE_REF.finditer(text), *ID_REF.finditer(text)],
                     key=lambda m: m.start())
    for m in matches:
        if not m.group(2).lstrip().startswith('<'):
            yield text.count('\n', 0, m.start()) + 1, m


def all_references(code_dirs, doc_dirs=(), doc_files_=()):
    """(file, line number, match) for every reference in code and documents."""
    for path in code_files(code_dirs):
        yield from ((path, number, m) for number, m in references(path))
    for path in doc_files(doc_dirs, doc_files_):
        yield from ((path, number, m) for number, m in doc_references(path))


def findings(code_dirs, files, doc_dirs=(), doc_files_=(), names=None, texts=None):
    """[(file, line number, number or file name, title, reason)] for every reference whose section is not where it
    says."""
    out = []
    names = names or {}
    texts = texts or {}
    for path, number, m in all_references(code_dirs, doc_dirs, doc_files_):
        concept, title = m.group(1), norm(m.group(2))
        if m.re is ID_REF:
            if concept not in texts:
                out.append((path, number, concept, title, 'no concept file has this number'))
            elif not defines(texts[concept], title):
                elsewhere = [c for c, t in texts.items() if defines(t, title)]
                where = f'; it is in concept {", ".join(elsewhere)}' if elsewhere else ''
                out.append((path, number, concept, title, f'concept {concept} defines no section {title}{where}'))
            continue
        if concept.endswith('.md'):
            if concept not in names:
                out.append((path, number, concept, title, 'no document under docs/ has this name'))
            elif not any(t.startswith(title) for t in names[concept]):
                elsewhere = [n for n, ts in names.items() if any(t.startswith(title) for t in ts)]
                where = f'; it is in {", ".join(elsewhere)}' if elsewhere else ''
                out.append((path, number, concept, title, f'no section of {concept} starts with it{where}'))
            continue
        if concept not in files:
            out.append((path, number, concept, title, 'no concept file has this number'))
        elif not any(t.startswith(title) for t in files[concept]):
            elsewhere = [c for c, ts in files.items() if any(t.startswith(title) for t in ts)]
            where = f'; it is in concept {", ".join(elsewhere)}' if elsewhere else ''
            out.append((path, number, concept, title, f'no section of concept {concept} starts with it{where}'))
    return out


def todo_titles(path):
    """The titles of the entries of TODO.md, in both forms it uses."""
    if not path.is_file():
        return []
    return [norm(m.group('h') or m.group('b')) for m in TODO_ENTRY.finditer(path.read_text(encoding='utf-8'))]


def comment_text(path):
    """A code file with its comments run together over line breaks, and the offset of every line in it: a title a
    comment wraps onto its next line reads as one."""
    starts, parts, length = [], [], 0
    for line in path.read_text(encoding='utf-8', errors='replace').splitlines():
        text = COMMENT_LEAD.sub('', line).rstrip() + ' '
        starts.append(length)
        parts.append(text)
        length += len(text)
    return ''.join(parts), starts


def todo_findings(code_dirs, entries, doc_dirs=(), doc_files_=()):
    """[(file, line number, title or '', reason)] for every reference to a TODO entry that is not in TODO.md."""
    out = []
    gone = 'no entry of TODO.md starts with it - closed? then say what holds now'
    for path in doc_files(doc_dirs, doc_files_):
        text = path.read_text(encoding='utf-8')
        for m in TODO_DOC_REF.finditer(text):
            for t in TODO_TITLE.finditer(text, m.start(1), m.end(1)):
                if not t.group(1).startswith('<') and not any(e.startswith(norm(t.group(1))) for e in entries):
                    out.append((path, text.count('\n', 0, t.start()) + 1, norm(t.group(1)), gone))
        for m in TODO_CODE_REF.finditer(text):
            if not any(e.startswith(norm(m.group(1))) for e in entries):
                out.append((path, text.count('\n', 0, m.start()) + 1, norm(m.group(1)), gone))
    for path in code_files(code_dirs):
        if path.suffix == '.json':
            continue
        text, starts = comment_text(path)
        hits = [(m.start(), norm(m.group(1)), gone) for m in TODO_CODE_REF.finditer(text)
                if not any(e.startswith(norm(m.group(1))) for e in entries)]
        if path.suffix == '.cs':
            hits += [(m.start(), '', 'names TODO.md without the title of an entry') for m in TODO_BARE.finditer(text)]
        out.extend((path, sum(1 for s in starts if s <= at), title, reason) for at, title, reason in sorted(hits))
    return out


def self_test_todo():
    """Constructed documents and comments that name entries of a constructed TODO.md, open and closed ones."""
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        todo = root / 'TODO.md'
        todo.write_text('# TODO\n\n## Defekte\n\n### Status mit `LockActions`: gesperrt · N\n\nText\n\n'
                        '### Ein Titel ohne Betroffene\n\n- **Blaumagier: Apokalypsis** (A944). Text\n', encoding='utf-8')
        docs = root / 'docs'
        docs.mkdir()
        (docs / 'a.md').write_text('Offen (TODO, „Status mit `LockActions`:\ngesperrt“).\n'
                                   'Zu (TODO, „Pausen: Abgrenzung“).\n'
                                   'In `TODO.md`: „Blaumagier: Apokalypsis“;\n„Längst gebaut“ (A1); „Ein Titel“.\n'
                                   'Im TODO-Punkt „Auch zu“ und TODO „Blaumagier“.\n'
                                   'Die TODO-Arbeit unter „Defekte“ und das TODO (REGEL „Input“) sind keine Verweise,\n'
                                   'die Vorlage TODO, „<Titel>“ auch nicht.\n',
                                   encoding='utf-8')
        (root / 'README.md').write_text('open: `TODO.md`, "Blaumagier: Apokalypsis"\n'
                                        'open: `TODO.md`, "Statuslisten"\n', encoding='utf-8')
        code = root / 'code'
        code.mkdir()
        (code / 'A.cs').write_text('// right (TODO, "Blaumagier: Apokalypsis")\n'
                                   '// closed (TODO, "Zustandsabfragen, die\n'
                                   '// neu laufen")\n'
                                   '/// right, wrapped (TODO.md, "Ein Titel\n'
                                   '/// ohne Betroffene")\n'
                                   '// recorded in TODO.md.\n'
                                   '// TODO: a note of its own, no reference\n', encoding='utf-8')
        (code / 'b.py').write_text("DOC_FILES = ('TODO.md',)  # a script may read the file\n"
                                   '# closed (TODO "Tempo")\n', encoding='utf-8')
        got = [(f[0].name, f[1], f[2]) for f in todo_findings((code,), todo_titles(todo), (docs,), (root / 'README.md',))]
        expected = [('a.md', 3, 'Pausen: Abgrenzung'), ('a.md', 5, 'Längst gebaut'), ('a.md', 6, 'Auch zu'),
                    ('README.md', 2, 'Statuslisten'),
                    ('A.cs', 2, 'Zustandsabfragen, die neu laufen'), ('A.cs', 6, ''), ('b.py', 2, 'Tempo')]
        if got != expected:
            print(f'self-test FAILED (TODO entries): {got}')
            return False
    print('self-test ok: a document or comment that names a closed TODO entry is reported - in a list of titles, over a'
          ' line break, as TODO-Punkt - and so is a C# comment naming TODO.md without a title; open entries in both'
          ' forms, a shortened title, a plain "TODO:" note and a script that reads the file pass')
    return True


def self_test():
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        docs = root / 'docs'
        docs.mkdir()
        (docs / '01-jobs.md').write_text('# 01\n\n## BST\n\n**Hörner nach Lage** (A1)\n\n'
                                         '**Das Ziel stammt aus `CanUse`.** Text\n\n'
                                         '*Welche Puppe dein Kampf ist (A3):* Text\n\n'
                                         '**Phlegma vor dem Flächenschaden, nach\nPneuma (A4).** Text\n'
                                         'Die Kennungen dieses Abschnitts: K1 Abschütteln; K2 dieselbe Aktion\n'
                                         '- *Entscheidung D3 (12.10.2026):* Text\n'
                                         '### C3 · Verzweigung\n'
                                         'Ohne Liste: K9 steht nur im Satz.\n',
                                         encoding='utf-8')
        (docs / '21-crucible.md').write_text('# 21\n\n- *K10 – Zwischen den Kämpfen* (A2)\n\n'
                                             '> **Erwarteter Anteil** (A5): Text\n\n'
                                             'Siehe Konzept 01, BST, „Hörner nach\nLage“ und '
                                             'Konzept 21, „Erwarteter Anteil“;\n'
                                             'falsch: Konzept 21, „Hörner nach Lage“; '
                                             'Vorlage: Konzept 21, „<Abschnitt>“.\n'
                                             'Datei: `01-jobs.md`,\n„Hörner nach Lage“ und '
                                             '`02-audit.md` („Fehlerklassen“); '
                                             'falsch: `01-jobs.md` („Erwarteter Anteil“), '
                                             '`02-groups.md`, „Fehlerklassen“ und `99-x.md`, „Irgendwo“.\n'
                                             '### K12 – Bretter\n'
                                             '- *K14: eine Annahme*\n'
                                             '| D10 | Zeile |\n'
                                             '- P6, *Alt:* K10\n'
                                             '- *B2b, eine Option:* Text\n'
                                             'Kennung: Konzept 21, K12 und Konzept 21, K14.\n',
                                             encoding='utf-8')
        (docs / '02-groups.md').write_text('# 02\n\n## Gruppen\n', encoding='utf-8')
        (docs / 'method').mkdir()
        (docs / 'method' / '02-audit.md').write_text('# Audit\n\n## Fehlerklassen für den Durchgang\n',
                                                     encoding='utf-8')
        code = root / 'code'
        code.mkdir()
        (code / 'A.cs').write_text('// concept 01, "Hörner nach Lage"\n'
                                   '// concept 01, "Das Ziel stammt aus CanUse"\n'
                                   '// and concept 01, "Welche Puppe dein Kampf ist"\n'
                                   '// concept 01, "Phlegma vor dem Flächenschaden, nach Pneuma"\n'
                                   '// concept 01, "K10 – Zwischen den Kämpfen"\n'
                                   '// concept 99, "Nirgends"\n'
                                   '// concept 21, "K11"\n'
                                   '// Concept 21, "Hörner nach Lage" at the start of a sentence\n'
                                   '/// see concept 01, "Hörner\n'
                                   '/// nach Lage" wrapped and right\n'
                                   '/// see concept 21, "Hörner\n'
                                   '/// nach Lage" wrapped and wrong\n'
                                   '/// broken after the number, concept 21,\n'
                                   '/// "Hörner nach Lage" and wrong\n'
                                   '// concept 21, K12 a heading\n'
                                   '// concept 01, K12 moved\n'
                                   '// concept 21, K14 only mentioned in an assumption\n'
                                   '// concept 21, D10 a table row, concept 21, P6 a list item, concept 21, B2b, a title\n'
                                   '// concept 01, K1 on the identifier line, concept 01, D3 a decision, concept 01, C3\n'
                                   '// concept 01, K9 only in a sentence\n'
                                   '// concept 03, A520 an archive number, concept 01, K2-K4 a range\n', encoding='utf-8')
        (code / 'c.json').write_text('{\n'
                                     '  "a": "concept 01, K12 moved",\n'
                                     '  "b": "concept 01, \\"Hörner nach Lage\\" right",\n'
                                     '  "c": "concept 21, \\"Hörner nach Lage\\" wrong"\n'
                                     '}\n', encoding='utf-8')
        (code / 'b.py').write_text('# concept 01, "K10 – Zwischen den Kämpfen" in a script\n'
                                   'LINES = [\n'
                                   "    '/// generated: concept 01, \"Hörner nach',\n"
                                   "    '/// Lage\", right across two literals',\n"
                                   ']\n'
                                   '"""A docstring (concept 21,\n'
                                   '"Hörner nach Lage") that breaks before the title, and wrong."""\n'
                                   "S = '// x (concept 01, \"Hörner nach\\n// Lage\") right over an escaped break'\n"
                                   "W = '// x (concept 21, \"Hörner nach\\n// Lage\") wrong over an escaped break'\n",
                                   encoding='utf-8')
        got = findings((code,), concept_files(docs), (docs,), names=named_documents(docs), texts=concept_texts(docs))
        expected = [('A.cs', 5, 'it is in concept 21'), ('A.cs', 6, 'no concept file'), ('A.cs', 7, 'starts with it'),
                    ('A.cs', 8, 'it is in concept 01'), ('A.cs', 11, 'it is in concept 01'),
                    ('A.cs', 13, 'it is in concept 01'),
                    ('A.cs', 16, 'concept 01 defines no section K12; it is in concept 21'),
                    ('A.cs', 17, 'concept 21 defines no section K14'), ('A.cs', 20, 'concept 01 defines no section K9'),
                    ('b.py', 1, 'it is in concept 21'), ('b.py', 6, 'it is in concept 01'),
                    ('b.py', 9, 'it is in concept 01'),
                    ('c.json', 2, 'concept 01 defines no section K12; it is in concept 21'),
                    ('c.json', 4, 'it is in concept 01'),
                    ('21-crucible.md', 9, 'it is in concept 01'), ('21-crucible.md', 11, 'it is in 21-crucible.md'),
                    ('21-crucible.md', 11, 'it is in 02-audit.md'), ('21-crucible.md', 11, 'no document under docs/'),
                    ('21-crucible.md', 17, 'concept 21 defines no section K14')]
        ok = (len(got) == len(expected)
              and all((f[0].name, f[1]) == (name, line) and part in f[4] for f, (name, line, part) in zip(got, expected))
              and got[15][2] == '01-jobs.md' and got[16][2] == '02-groups.md' and got[17][2] == '99-x.md')
        if not ok:
            print(f'self-test FAILED: {got}')
            return False
    print('self-test ok: a moved section, an unknown concept, a missing title, "Concept" with a capital, a title'
          ' wrapped onto the next line (inside the title or after the comma), a script comment and a docstring broken'
          ' before the title and a wrong title over an escaped line break in a script string are reported; right'
          ' references pass - to a title with code marks, an italic paragraph title or a bold title wrapped onto'
          ' its next line, and wrapped in a comment, across two string literals of a generator or over an escaped'
          ' line break in a script string; in a document, a wrong „Konzept NN, „Titel““ is reported and right ones'
          ' pass, a job named before the title, over a line break, to a bold title in a quote block, and a placeholder;'
          ' by file name, a wrong title, a method document taken for the concept of its number and an unknown file'
          ' are reported, and right ones pass, after a comma over a line break and in parentheses; a section named by'
          ' its identifier is reported when its concept only mentions it or defines it elsewhere, and passes when a'
          ' heading, title, table row, list item or identifier line defines it; JSON lists are read, escaped quotes'
          ' and all')
    return True


def main():
    if not self_test() or not self_test_todo():
        return 1
    if '--self-test' in sys.argv:
        return 0
    files = concept_files(CONCEPT_DIR)
    if not files:
        print('no concept files found - run from the repository root')
        return 1
    found = findings(CODE_DIRS, files, DOC_DIRS, DOC_FILES, named_documents(NAMED_DIR), concept_texts(CONCEPT_DIR))
    for path, number, concept, title, reason in found:
        what = concept if concept.endswith('.md') else f'concept {concept}'
        print(f'{path}:{number}: {what}, "{title}" - {reason}')
    entries = todo_titles(TODO_FILE)
    if not entries:
        print('no entries found in TODO.md - run from the repository root')
        return 1
    stale = todo_findings(CODE_DIRS, entries, DOC_DIRS, DOC_FILES)
    for path, number, title, reason in stale:
        print(f'{path}:{number}: TODO.md{f', "{title}"' if title else ''} - {reason}')
    total = sum(1 for _ in all_references(CODE_DIRS, DOC_DIRS, DOC_FILES))
    print(f'{total} reference(s) to a concept section in code and documents, {len(found)} not where they say.')
    print(f'{len(stale)} reference(s) to a TODO entry that is not there.')
    return 1 if found or stale else 0


if __name__ == '__main__':
    sys.exit(main())
