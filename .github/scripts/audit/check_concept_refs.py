#!/usr/bin/env python3
"""Does every code comment and every document that names a concept section point at a section that is there?

The code names its concept as `concept 01, "Satz je Stufe aus den Stufenführern"`: the number of the file under
docs/rotation-flow/ and the title of the section. When a section moves to another concept (concept 20, "Ordnung der
Konzepte": the Crucible from 01 to 21) or is renamed, the comment keeps the old pair, reads well, and sends the next
reader to a file where the section is not. Nothing fails from that - which is why this check exists (A648).

A title counts as found in file NN when a heading (`## Title`), a bold paragraph or list-item title (`**Title**`,
`- **Title**`) or an italic paragraph or list-item title (`*Title*`, `- *Title*`) there starts with it, quotation marks
and backticks left out; a comment may shorten a long title. Only the quoted form is checked: `concept 01` alone or
`concept 01, K6` names no title. Comments whose number names no concept file are reported too. "Concept" at the start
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
DOC_DIRS = (Path('docs'), Path('.claude'))
DOC_FILES = (Path('TODO.md'), Path('CLAUDE.md'))
NAMED_DIR = Path('docs')
DOC_REF = re.compile(r'Konzept\s+(\d{2}),\s+(?:[A-Z]{3},\s+)?„([^“"]+)[“"]')
DOC_FILE_REF = re.compile(r'`?(\d{2}-[a-z0-9-]+\.md)`?(?:,\s+|\s*\(\s*)„([^“"]+)[“"]')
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


def named_documents(directory):
    """File name -> the titles of every document of that name under the directory; a name used twice keeps the
    titles of both, so a reference to either passes."""
    names = {}
    for path in sorted(directory.rglob('*.md')) if directory.is_dir() else ():
        names.setdefault(path.name, []).extend(titles(path))
    return names


def code_files(code_dirs):
    """Every C# and Python file under the code directories; build output and this script left out."""
    for directory in code_dirs:
        if not directory.is_dir():
            continue
        for path in sorted(p for pattern in ('*.cs', '*.py') for p in directory.rglob(pattern)):
            if '/obj/' in path.as_posix() or '/bin/' in path.as_posix() or path.resolve() == SELF:
                continue
            yield path


def references(path):
    """(line number, match) for every reference that starts on a line. A title left open at the end of a line runs on
    into the next one: the comment marker there is dropped, and so are the quote that closes a string literal and the
    one that opens the next - a generator script writes a C# comment as one literal per line."""
    lines = path.read_text(encoding='utf-8', errors='replace').splitlines()
    for number, line in enumerate(lines, 1):
        yield from ((number, m) for m in REF.finditer(line))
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
    matches = sorted([*DOC_REF.finditer(text), *DOC_FILE_REF.finditer(text)], key=lambda m: m.start())
    for m in matches:
        if not m.group(2).lstrip().startswith('<'):
            yield text.count('\n', 0, m.start()) + 1, m


def all_references(code_dirs, doc_dirs=(), doc_files_=()):
    """(file, line number, match) for every reference in code and documents."""
    for path in code_files(code_dirs):
        yield from ((path, number, m) for number, m in references(path))
    for path in doc_files(doc_dirs, doc_files_):
        yield from ((path, number, m) for number, m in doc_references(path))


def findings(code_dirs, files, doc_dirs=(), doc_files_=(), names=None):
    """[(file, line number, number or file name, title, reason)] for every reference whose section is not where it
    says."""
    out = []
    names = names or {}
    for path, number, m in all_references(code_dirs, doc_dirs, doc_files_):
        concept, title = m.group(1), norm(m.group(2))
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


def self_test():
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        docs = root / 'docs'
        docs.mkdir()
        (docs / '01-jobs.md').write_text('# 01\n\n## BST\n\n**Hörner nach Lage** (A1)\n\n'
                                         '**Das Ziel stammt aus `CanUse`.** Text\n\n'
                                         '*Welche Puppe dein Kampf ist (A3):* Text\n\n'
                                         '**Phlegma vor dem Flächenschaden, nach\nPneuma (A4).** Text\n',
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
                                             '`02-groups.md`, „Fehlerklassen“ und `99-x.md`, „Irgendwo“.\n',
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
                                   '/// "Hörner nach Lage" and wrong\n', encoding='utf-8')
        (code / 'b.py').write_text('# concept 01, "K10 – Zwischen den Kämpfen" in a script\n'
                                   'LINES = [\n'
                                   "    '/// generated: concept 01, \"Hörner nach',\n"
                                   "    '/// Lage\", right across two literals',\n"
                                   ']\n'
                                   '"""A docstring (concept 21,\n'
                                   '"Hörner nach Lage") that breaks before the title, and wrong."""\n',
                                   encoding='utf-8')
        got = findings((code,), concept_files(docs), (docs,), names=named_documents(docs))
        reasons = [f[4] for f in got]
        where = [(f[0].name, f[1]) for f in got]
        ok = (len(got) == 12 and 'it is in concept 21' in reasons[0] and 'no concept file' in reasons[1]
              and 'starts with it' in reasons[2] and 'it is in concept 01' in reasons[3]
              and where[3] == ('A.cs', 8) and 'it is in concept 01' in reasons[4] and where[4] == ('A.cs', 11)
              and where[5] == ('A.cs', 13) and 'it is in concept 01' in reasons[5]
              and 'it is in concept 21' in reasons[6] and where[6] == ('b.py', 1)
              and 'it is in concept 01' in reasons[7] and where[7] == ('b.py', 6)
              and 'it is in concept 01' in reasons[8] and where[8] == ('21-crucible.md', 9)
              and 'it is in 21-crucible.md' in reasons[9] and where[9] == ('21-crucible.md', 11)
              and got[9][2] == '01-jobs.md'
              and 'it is in 02-audit.md' in reasons[10] and got[10][2] == '02-groups.md'
              and 'no document under docs/' in reasons[11] and got[11][2] == '99-x.md')
        if not ok:
            print(f'self-test FAILED: {got}')
            return False
    print('self-test ok: a moved section, an unknown concept, a missing title, "Concept" with a capital, a title'
          ' wrapped onto the next line (inside the title or after the comma), a script comment and a docstring broken'
          ' before the title are reported; right references pass - to a title with code marks, an italic paragraph'
          ' title or a bold title wrapped onto its next line, and wrapped in a comment or across two string literals'
          ' of a generator; in a document, a wrong „Konzept NN, „Titel““ is reported and right ones pass, a job'
          ' named before the title, over a line break, to a bold title in a quote block, and a placeholder;'
          ' by file name, a wrong title, a method document taken for the concept of its number and an unknown file'
          ' are reported, and right ones pass, after a comma over a line break and in parentheses')
    return True


def main():
    if not self_test():
        return 1
    if '--self-test' in sys.argv:
        return 0
    files = concept_files(CONCEPT_DIR)
    if not files:
        print('no concept files found - run from the repository root')
        return 1
    found = findings(CODE_DIRS, files, DOC_DIRS, DOC_FILES, named_documents(NAMED_DIR))
    for path, number, concept, title, reason in found:
        what = concept if concept.endswith('.md') else f'concept {concept}'
        print(f'{path}:{number}: {what}, "{title}" - {reason}')
    total = sum(1 for _ in all_references(CODE_DIRS, DOC_DIRS, DOC_FILES))
    print(f'{total} reference(s) to a concept section in code and documents, {len(found)} not where they say.')
    return 1 if found else 0


if __name__ == '__main__':
    sys.exit(main())
