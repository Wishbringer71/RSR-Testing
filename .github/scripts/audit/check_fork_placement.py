#!/usr/bin/env python3
"""A new member the fork adds to a class of upstream stands in a partial file of its own, not in upstream's file.

Rule: `.claude/rules/code.md`, "Struktur und Kosten"; concept 24, "Fork-Code in eigenen Teildateien" (A740, A742).
Every fork line inside a file of upstream is merge logistics: an upstream change beside it can conflict at the next
sync, and whoever looks for a rule of the fork looks through upstream's file. So a member upstream does not know -
method, property, field, nested type - goes into `Name.Topic.cs`, the topic being the concept that carries it.

What stays in upstream's file, and is accepted here:
- changes inside upstream's own members (their declaration line is upstream's);
- static fields and properties with an initializer, and static constructors: the order of static initializers
  across partial parts is unspecified (C# specification, "Static field initialization"), so they need not move; one
  that moves follows the boundary in concept 24, "Grenze der Startwerte" (an initializer that reads no other static
  member and that none reads stands in the partial file that reads it; two that read each other stand in one file);
  instance fields and properties with an initializer stay in the file of their declaration for the same reason;
- settings (`[RotationConfig]`, `[UI]`): the settings window shows them in the order they are declared, so a moved
  setting would leave its group and its parent (concept 24, second round, A746; A891);
- the members listed in `fork_placement.json`, which stood there before this check (A742); a listed member that is
  no longer there is reported, so the list only shrinks.

A member is the fork's when its declaration line stands in neither the merge base with upstream/main nor
upstream/main's version of the file - no diff alignment involved. Third-party rotations (layout.is_third_party) and
the `Configs` files (every setting in one class, upstream's pattern, read by the source generator) are left out.

It also holds the line endings of upstream's files (concept 24, *Zeilenenden*, A1845): a line of upstream's kept with
another ending counts as changed, and upstream's next change beside it conflicts.

    python3 .github/scripts/audit/check_fork_placement.py                    # check
    python3 .github/scripts/audit/check_fork_placement.py --write-baseline   # list what stands there now
"""
import difflib
import json
import re
import subprocess
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import layout  # noqa: E402

ROOT = Path(__file__).resolve().parents[3]
LIST = Path(__file__).with_name('fork_placement.json')
SKIPPED_PARTS = ('bin', 'obj')
# Upstream's Configs, split in three since c170c9cd5 (A878): one file before, exempt as a whole.
SKIPPED_FILES = {'RotationSolver/Configuration/Configs.cs', 'RotationSolver/Configuration/Configs.CombatAndTarget.cs',
                 'RotationSolver/Configuration/Configs.DutiesAndPvP.cs'}
TYPE_DECL = re.compile(r'\b(class|struct|record|interface)\s+\w+')
SETTING = re.compile(r'^\s*\[(?:RotationConfig|UI)\s*\(', re.M)
STRING = re.compile(r'\$?@"(?:""|[^"])*"|\$?"(?:\\.|[^"\\])*"' + r"|'(?:\\.|[^'\\])'")


def run(*args):
    try:
        out = subprocess.run(args, cwd=ROOT, capture_output=True, text=True, check=True)
        return out.stdout
    except (subprocess.CalledProcessError, OSError):
        return None


def code_of(line):
    """The line without strings, chars and a trailing comment, for counting braces."""
    return STRING.sub('""', line).split('//', 1)[0]


def members(text):
    """The members of the top-level types of a file: (first line, last line, declaration line), 1-based. A member
    begins at its first comment, attribute or code line and ends at the line that brings the depth back to its type's
    body and ends with '}' or ';'. Preprocessor lines (#region) belong to no member."""
    lines = text.split('\n')
    found = []
    stack = []            # per open brace: 'type' or 'block'
    pending_type = False
    start = None
    for number, raw in enumerate(lines, 1):
        code = code_of(raw)
        stripped = raw.strip()
        if member_level(stack) and start is None and stripped and not stripped.startswith('#'):
            start = number
        if TYPE_DECL.search(code) and not code.rstrip().endswith(';'):
            pending_type = True
        for ch in code:
            if ch == '{':
                stack.append('type' if pending_type else 'block')
                pending_type = False
            elif ch == '}' and stack:
                stack.pop()
        tail = code.rstrip()
        if start is not None and member_level(stack) and (tail.endswith('}') or tail.endswith(';')):
            found.append((start, number, declaration(lines, start, number)))
            start = None
    return found


def member_level(stack):
    """Directly inside the body of a top-level type."""
    return bool(stack) and stack[-1] == 'type' and stack.count('type') == 1


def declaration(lines, first, last):
    """The member's own first line: past comments and attributes, an attribute's continuation lines included - a
    setting's tooltip spans several lines, and its text is no declaration (A891: nine upstream settings whose tooltip
    the fork rewrote counted as the fork's members)."""
    depth = 0
    for number in range(first, last + 1):
        stripped = lines[number - 1].strip()
        if depth == 0 and stripped and not stripped.startswith('//') and not stripped.startswith('['):
            return ' '.join(stripped.split())
        if depth > 0 or stripped.startswith('['):
            code = code_of(stripped)
            depth += code.count('[') - code.count(']')
    return ''


def signature(line):
    """A member's name and type without its body or initializer: a change there is a change inside the member."""
    return re.split(r'=>|\{|(?<![=!<>])=(?![=>])', ' '.join(line.split()), maxsplit=1)[0].strip()


def without_type_arguments(text):
    """The text without generic arguments and tuple types: their parentheses are no parameter list (A1305)."""
    previous = None
    while previous != text:
        previous = text
        text = re.sub(r'(?<![\w=])\([^()]*\)(?=[\[\]?,>]|\s+\w)', 'Tuple', text)
        text = re.sub(r'(?<=\w)<[^<>=()]*>', '', text)
    return text


def name_of(decl):
    """The member's identifier: the word before '(' for a method, else the last word of its signature."""
    sig = without_type_arguments(signature(decl)).rstrip(';').strip()
    head = sig.split('(', 1)[0].split()
    return head[-1] if head else ''


def must_stay(lines, first, last, decl):
    """Settings, fields and properties with an initializer, and static constructors, stay where they are."""
    body = '\n'.join(lines[first - 1:last])
    if SETTING.search(body):
        return True                       # the window's order
    head = without_type_arguments(decl.split('=>', 1)[0])
    if not re.search(r'\bstatic\b', decl):
        # An instance field or property with an initializer (not a method, not an expression body).
        sig = head.split('=', 1)[0]
        return '(' not in sig and (bool(re.search(r'(?<![=!<>])=(?![=>])', head)) or bool(re.search(r'\}\s*=(?!>)', body)))
    if re.match(r'(?:(?:private|internal|public|protected)\s+)*static\s+\w+\s*\(\s*\)', decl):
        return True                       # static constructor
    if '(' in head.split('=', 1)[0] and not re.search(r'\{\s*get', body):
        return False                      # a method
    if '=>' in decl and not re.search(r'(?<![=!<>])=(?![=>])', head):
        return False                      # expression-bodied: no initializer
    return bool(re.search(r'(?<![=!<>])=(?![=>])', body.split('=>', 1)[0])) or bool(re.search(r'\}\s*=(?!>)', body))


def fork_members(path, text, upstream_texts):
    """The members of `text` whose declaration line no upstream version of the file holds, and that may move."""
    known = set()
    names = set()
    for upstream in upstream_texts:
        known |= {signature(l) for l in upstream.split('\n')}
        names |= {name_of(d) for _, _, d in members(upstream)}
    lines = text.split('\n')
    result = []
    for first, last, decl in members(text):
        # A member upstream has under this name, its signature changed by the fork, is upstream's member changed: it
        # stays. Price: a new overload of an upstream method passes unseen.
        if decl and signature(decl) not in known and name_of(decl) not in names and not must_stay(lines, first, last, decl):
            result.append(decl)
    return result


def check(current, baseline):
    """current: {path: [declarations]}; baseline: {(path, declaration)}. Returns the findings."""
    found = []
    seen = set()
    for path, decls in sorted(current.items()):
        for decl in decls:
            seen.add((path, decl))
            if (path, decl) not in baseline:
                stem = Path(path).stem
                found.append(f'{path}: new fork member in a file of upstream - move it to {stem}.<Topic>.cs: {decl}')
    for path, decl in sorted(baseline - seen):
        found.append(f'{path}: listed in fork_placement.json but no longer there - remove the entry: {decl}')
    return found


def turned(upstream, ours):
    """How many lines of upstream's file ours keeps with another line ending. Bytes in; the last line, which may end without
    a break, is no line ending."""
    before, now = upstream.split(b'\n'), ours.split(b'\n')
    blocks = difflib.SequenceMatcher(None, [l.rstrip(b'\r') for l in before], [l.rstrip(b'\r') for l in now], autojunk=False)
    return sum(before[a + k] != now[b + k] for a, b, size in blocks.get_matching_blocks() for k in range(size)
               if a + k < len(before) - 1 and b + k < len(now) - 1)


def line_endings(base):
    """A finding per text file of the merge base that keeps lines with another line ending than upstream gave them. Only the
    files whose diff changes when line endings are ignored are read."""
    def numstat(*options):
        return set((run('git', 'diff', '--numstat', '--no-renames', '--diff-filter=M', *options, base) or '').splitlines())
    found = []
    for line in sorted(numstat() - numstat('--ignore-cr-at-eol')):
        path = line.split('\t')[2]
        upstream = subprocess.run(['git', 'show', f'{base}:{path}'], cwd=ROOT, capture_output=True, check=True).stdout
        count = turned(upstream, (ROOT / path).read_bytes())
        if count:
            found.append(f'{path}: {count} line(s) with another line ending than upstream - give them upstream\'s back')
    return found


def self_test():
    upstream = 'namespace A;\n\ninternal static class Foo\n{\n\tpublic static int Old() => 1;\n\n\tprivate static int _x;\n}\n'
    added_method = upstream.replace('\tprivate static int _x;\n',
                                    '\tprivate static int _x;\n\n\t/// <summary>New.</summary>\n\tinternal static bool New(int a)\n\t{\n\t\treturn a > 1;\n\t}\n')
    assert fork_members('Foo.cs', added_method, [upstream]) == ['internal static bool New(int a)'], \
        fork_members('Foo.cs', added_method, [upstream])
    changed_inside = upstream.replace('=> 1;', '=> 2;')
    assert fork_members('Foo.cs', changed_inside, [upstream]) == [], 'a change inside upstream\'s member is upstream\'s'
    initializer = upstream.replace('\tprivate static int _x;\n', '\tprivate static int _x;\n\tprivate static readonly int[] Y = [1, 2];\n')
    assert fork_members('Foo.cs', initializer, [upstream]) == [], 'a static field with initializer stays'
    plain_field = upstream.replace('\tprivate static int _x;\n', '\tprivate static int _x;\n\tprivate static int _y;\n')
    assert fork_members('Foo.cs', plain_field, [upstream]) == ['private static int _y;'], 'a field without initializer moves'
    expression = upstream.replace('\tprivate static int _x;\n', '\tprivate static int _x;\n\tinternal static bool Z => _x > 0;\n')
    assert fork_members('Foo.cs', expression, [upstream]) == ['internal static bool Z => _x > 0;'], 'an expression body moves'
    block = 'namespace A\n{\n\tinternal class Bar\n\t{\n\t\tpublic void Old() { }\n\t\tpublic void New() { }\n\t}\n}\n'
    assert fork_members('Bar.cs', block, ['namespace A\n{\n\tinternal class Bar\n\t{\n\t\tpublic void Old() { }\n\t}\n}\n']) \
        == ['public void New() { }'], 'a block namespace is read too'
    nested = upstream.replace('\tprivate static int _x;\n', '\tprivate static int _x;\n\tprivate sealed class Inner\n\t{\n\t\tpublic int A;\n\t}\n')
    assert fork_members('Foo.cs', nested, [upstream]) == ['private sealed class Inner'], 'a nested type is one member'
    widened = upstream.replace('public static int Old() => 1;', 'public static int Old(bool fork = false) => 1;')
    assert fork_members('Foo.cs', widened, [upstream]) == [], 'a changed signature of upstream\'s member stays'
    tuples = upstream.replace('\tprivate static int _x;\n', '\tprivate static readonly Dictionary<int, (string Name, int Id)> _map = new()\n\t{\n\t};\n')
    retyped = tuples.replace('Dictionary<int, (string Name, int Id)> _map = new()', 'Held<Dictionary<int, (string Name, int Id)>> _map = new(static () => new()')
    assert name_of('private static readonly Dictionary<int, (string Name, int Id)> _map = new()') == '_map', 'a tuple is no parameter list'
    assert name_of('private static (int A, int B) Pair(int a)') == 'Pair', 'a tuple returned is no parameter list'
    assert fork_members('Foo.cs', retyped, [tuples]) == [], 'an upstream field with a tuple in its type, its type changed, stays'
    paired = tuples.replace('_map = new()\n\t{\n\t};\n', '_map = new()\n\t{\n\t};\n\tprivate static List<(int A, int B)> Pairs(List<(int A, int B)> from)\n\t{\n\t}\n')
    assert fork_members('Foo.cs', paired, [tuples]) == ['private static List<(int A, int B)> Pairs(List<(int A, int B)> from)'], \
        'a new method with tuples is still found'
    region = upstream.replace('\tprivate static int _x;\n', '\t#region Fork\n\tprivate static int _x;\n\t#endregion\n')
    assert fork_members('Foo.cs', region, [upstream]) == [], 'a region line belongs to no member'
    setting = ('namespace A;\n\ninternal class Rot\n{\n\t[RotationConfig(Name = "Old",\n\t\tTooltip = "Old text, "\n'
               '\t\t\t+ "on two lines.")]\n\tpublic bool Old { get; set; } = true;\n}\n')
    retold = setting.replace('Old text, ', 'New text [in brackets], ')
    assert fork_members('Rot.cs', retold, [setting]) == [], 'a new tooltip on upstream\'s setting is upstream\'s member changed'
    bare = 'namespace A;\n\ninternal class Rot\n{\n\t[RotationConfig(Name = "Old")]\n\tpublic bool Old { get; set; } = true;\n}\n'
    tipped = bare.replace('(Name = "Old")]', '(Name = "Old",\n\t\tTooltip = "A tooltip the fork wrote.")]')
    assert fork_members('Rot.cs', tipped, [bare]) == [], 'a tooltip added to upstream\'s setting, upstream without any (A891)'
    added = setting.replace('\n}\n', '\n\n\t[RotationConfig(Name = "New",\n\t\tTooltip = "Its text.")]\n'
                            '\tpublic bool New { get; set; } = true;\n}\n')
    assert fork_members('Rot.cs', added, [setting]) == [], 'a new setting stays in the window\'s order'
    unset = setting.replace('\n}\n', '\n\n\t[UI("New", Filter = X)]\n\tpublic bool New { get; set; }\n}\n')
    assert fork_members('Rot.cs', unset, [setting]) == [], 'a setting without initializer stays too'
    plain = setting.replace('\n}\n', '\n\n\t// A comment [in brackets].\n\tprivate bool _seen;\n\n'
                            '\tprivate readonly List<int> _list = [];\n\n\tprivate int Count { get; set; } = 2;\n\n'
                            '\tprivate bool Ready => _seen;\n\n\tprivate void Note(int a = 1)\n\t{\n\t}\n}\n')
    assert fork_members('Rot.cs', plain, [setting]) == ['private bool _seen;', 'private bool Ready => _seen;',
                                                       'private void Note(int a = 1)'], fork_members('Rot.cs', plain, [setting])
    findings = check({'Foo.cs': ['internal static bool New(int a)']}, set())
    assert findings and 'move it to Foo.<Topic>.cs' in findings[0], findings
    assert check({'Foo.cs': ['internal static bool New(int a)']}, {('Foo.cs', 'internal static bool New(int a)')}) == []
    stale = check({}, {('Foo.cs', 'gone()')})
    assert stale and 'no longer there' in stale[0], stale
    assert turned(b'a\nb\nc\n', b'a\r\nb\r\nc\r\n') == 3, 'a file turned over is found'
    assert turned(b'a\nb\nc\n', b'a\nb\r\nc\n') == 1, 'one stray line ending alone is found'
    assert turned(b'a\r\nb\r\n', b'a\nx\r\nb\r\n') == 1, 'upstream\'s CRLF lost beside a new line is found'
    assert turned(b'a\nb\n', b'a\nx\nb\n') == 0 and turned(b'a\nb', b'a\nb\n') == 0, 'a new line and a break at the end are none'
    print('self-test ok: a new member in upstream\'s file is found, in a block namespace and as a nested type too; a '
          'change inside upstream\'s member, its signature or its attribute, a setting, an initializer and a region line are left alone; a listed member '
          'passes, a stale entry is reported')


def current_members(base):
    current = {}
    for name in (run('git', 'ls-files', 'RotationSolver*') or '').splitlines():   # a path may hold a space (A878)
        if (not name.endswith('.cs') or name in SKIPPED_FILES or any(p in SKIPPED_PARTS for p in Path(name).parts)
                or (name.startswith('RotationSolver/Rotations/') and layout.is_third_party(ROOT / name))):
            continue
        upstream_texts = [t for t in (run('git', 'show', f'{ref}:{name}') for ref in (base, 'upstream/main')) if t is not None]
        if not upstream_texts:
            continue                      # the fork's own file
        path = ROOT / name
        if not path.exists():
            continue
        decls = fork_members(name, path.read_text(encoding='utf-8-sig', errors='replace'), upstream_texts)
        if decls:
            current[name] = decls
    return current


def main(argv):
    self_test()
    base = (run('git', 'merge-base', 'upstream/main', 'HEAD') or '').strip()
    if not base:
        print('No merge base with upstream/main - fetch upstream main before this check (git fetch upstream main). '
              'Nothing was checked, and saying so is the result.')
        return 1
    current = current_members(base)
    if '--write-baseline' in argv:
        entries = [{'file': p, 'member': d} for p, ds in sorted(current.items()) for d in ds]
        LIST.write_text(json.dumps({'comment': 'Fork members that stood in files of upstream when check_fork_placement.py '
                                               'came in (A742). The list only shrinks: a new member goes into a partial '
                                               'file Name.Topic.cs.', 'entries': entries},
                                   ensure_ascii=False, indent=1) + '\n', encoding='utf-8')
        print(f'{len(entries)} member(s) listed in {LIST.name}')
        return 0
    baseline = {(e['file'], e['member']) for e in json.loads(LIST.read_text(encoding='utf-8'))['entries']}
    found = check(current, baseline)
    for line in found:
        print(line)
    if found:
        print(f'{len(found)} finding(s): a fork member goes into a partial file of its class (code.md, "Struktur und Kosten").')
    endings = line_endings(base)
    for line in endings:
        print(line)
    if found or endings:
        return 1
    print(f'{len(baseline)} listed fork member(s) in files of upstream, no new one.')
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
