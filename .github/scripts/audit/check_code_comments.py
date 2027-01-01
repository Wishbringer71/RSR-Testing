#!/usr/bin/env python3
"""Guard against personal remarks in code comments.

A comment says what the code is meant to do and why: the game mechanic, the measured value, the condition, the price
(.claude/rules/code.md, "Kommentare"; concept 24, "Kommentare: Wirkung statt Zuschreibung"). Who wanted, said, asked,
proposed or decided something, a quote from the conversation, or a session or recording of the player cited with its
date explains no code: a default justified by the person who set it does not say why the value plays better, and the
note ages with every new instruction. Where a reason came from belongs in the concept and the archive; a reference
there (a concept, an A number) stays. What a place did before is the
code's history and belongs there too.

Scanned: every comment in the C# files under RotationSolver*/ (generated files included; their text comes from the
generator, whose own comments and docstrings are scanned with the scripts), and every comment and docstring of the
scripts and hooks under .github/ and .githooks/. Upstream's comments carry none of these patterns (0 hits on
upstream/main, 11.12.2026), so any hit is a fork line.

Limit: an attribution without a key word ("as asked on 12.10.") is found by no pattern, and the patterns read one line
at a time, so an attribution broken across two lines ("the adaptation the user / asks for") is not found either.

Usage: check_code_comments.py [--ref <git ref>]  (--ref scans that commit instead of the working tree)
"""

import ast
import bisect
import io
import re
import subprocess
import sys
import tokenize

PERSONAL = re.compile(r"""
    \b(?:the\s+owner|owner's|owners)\b
  | \b(?:his|her)\s+(?:rule|rules|proposal|proposals|note|notes|precept|precepts|words|request|requests|decision|decisions
        |report|reports|question|questions|answer|instruction|instructions|order|orders|rebuke|rebukes|call|wish|choice
        |reply|hint|hints|demand|observation|observations|objection|preference|preferences|view|idea|test|tests|testing
        |remark|remarks|point|plan|concern|complaint|correction|assignment|task|approval|consent|go-ahead|specification
        |example|examples|follow-up|reading|requirement|requirements|precision|argument|reproach|criterion|own\s+order)\b
  | \bthe\s+user's\s+(?:instruction|instructions|requirement|requirements|request|rule|rules|report|note|wish|words
        |decision|proposal|proposals|question|objection|objections|wording|hint|hints|example|examples|idea|ideas
        |observation|picture|order|orders|answer|rebuke|precision|demand|choice|reply|hybrid)\b
  | \b(?:the\s+)?user\s+(?:reported|asked|said|wrote|noted|decided|proposed|suggested|requested|wants|wanted
        |warned|objected|insisted|demanded|confirmed|noticed|observed|pointed|states|stated|names|named|calls|called
        |checked|asks|had\s+(?:named|called|asked|said|set\s+out|given))\b
  | \bthe\s+user's\s+(?:own\s+|standing\s+)(?:requirement|requirements|order|orders|rule|rules|instruction|instructions)\b
  | \bthe\s+user's\s+(?:bound|bounds|qualification|qualifications|condition|conditions|ranking)\b
  | \b(?:is|are)\s+the\s+user's(?=\s*(?:too\b|[:.,;]))
  | \bhis\s+(?:ranking|rankings|bound|bounds|qualification|qualifications)\b
  | \bhis\s+(?:log|logs|trace|traces|run|runs|upload|uploads|uploaded|recording|recordings|session|sessions|profile
        |client|evening|evenings|night|account|machine|computer|screen|config|configuration|settings|files|data|pulls
        |fights|play|playing|game|games)\b
  | \bhis\s+(?:[\w-]+\s+){0,2}?(?:log|logs|trace|traces|upload|uploads|recording|recordings|results|goal|goals|picture
        |pictures|screenshot|screenshots|model|text|test\s+case|test\s+cases)\b
  | \b(?:proposal|precision|request|question|rebuke|objection|instruction|hint|note|rule|decision|example|wish|answer
        |goal|picture)s?\s+of\s+\d{1,2}\.\s?\d{1,2}\.
  | \b(?:he|she)\s+(?:asked|asks|said|says|wrote|writes|wants|wanted|noted|notes|decided|decides|reported|reports|chose
        |played|plays|uploaded|uploads|observed|observes|named|called|rebuked|demanded|prefers|preferred|tests
        |tested|compiles|compiled|meant|means|proposed|proposes|suggested|suggests|confirmed|agreed|approved
        |configured|found\s+(?:them|it|this|that)|noticed|spotted|pointed\s+out)\b
  | \b(?:my|myself)\b
  | \b(?:of|from)\s+mine\b|\b(?:was|is)\s+mine\b
  | \b(?-i:I)\s+(?:found|find|wrote|write|built|build|changed|measured|read|missed|chose|decided|had|have|was|did|saw|took|left
        |set|added|add|removed|fixed|broke|checked|tested|thought|assumed|believe|think|got|invented|named|called
        |made|picked)\b
  | \b(?:this|it|they|that|these|those|fork|code|rule|line|lines|check|branch|branches|method|pick|duration|half|reading)
      \s+(?:\w+\s+)?used\s+to\b(?!\s+(?:determine|identify|check\s+whether))
  | \bused\s+to\s+(?:sit|live)\s+here\b
  | \bearlier\s+versions?\s+of\s+this\s+(?:remark|note|comment|method|function|rule|code|file|check|script)\b
  | \bthis\s+(?:remark|note|comment)\s+previously\b
  | [„“]
  | (?-i:"[a-zäöü][^"\n]*\b(?:der|die|das|und|nicht|ist|ich|wenn|bei|mit|auch|soll|muss|wird|sind|zu|im|auf|ein|eine
        |dass|oder|kein|nur|immer|noch|schon|dann|alle|nach)\b[^"\n]*")
  | \b(?:Vorgabe|Vorgaben|Rüge|Präzisierung|Hinweis|seine|seiner|seinen|seinem|sein\s+Vorschlag)\b
""", re.X | re.I)

# A concept or section title quoted in straight quotes starts with a capital and may hold German words
# ("Ein Tankbuster ist der Cast samt seiner Treffer"); it is a reference, not a remark, and is blanked before the
# patterns are asked.
TITLE = re.compile(r'"[A-ZÄÖÜ][^"\n]*"')
DOCSTRING_QUOTES = re.compile(r'"""|\'\'\'')
# The marker that continues a comment on the next line: //, ///, #, or the * of a block comment.
CONTINUATION = re.compile(r'^\s*(?:///?|#|\*+(?!/))?\s?')

# Strings first, so that a // or /* inside one does not hide what follows; then comments. Newlines are kept.
CS_TOKENS = re.compile(r'@"(?:[^"]|"")*"|\$@"(?:[^"]|"")*"|\$?"(?:\\.|[^"\\\n])*"|\'(?:\\.|[^\'\\\n])\''
                       r'|//[^\n]*|/\*.*?\*/', re.DOTALL)


def cs_comments(text):
    """Yields (line, comment text) for every comment line of a C# file."""
    for m in CS_TOKENS.finditer(text):
        token = m.group(0)
        if not token.startswith('/'):
            continue
        first = text.count('\n', 0, m.start()) + 1
        for offset, line in enumerate(token.split('\n')):
            yield first + offset, line


def py_comments(text):
    """Yields (line, text) for every comment and every docstring line of a Python file."""
    try:
        for tok in tokenize.generate_tokens(io.StringIO(text).readline):
            if tok.type == tokenize.COMMENT:
                yield tok.start[0], tok.string
    except (tokenize.TokenError, SyntaxError):
        pass
    try:
        tree = ast.parse(text)
    except SyntaxError:
        return
    for node in ast.walk(tree):
        if (isinstance(node, ast.Expr) and isinstance(node.value, ast.Constant)
                and isinstance(node.value.value, str)):
            lines = text.split('\n')[node.lineno - 1:node.end_lineno]
            for offset, line in enumerate(lines):
                yield node.lineno + offset, line


def hash_comments(text):
    """Yields (line, text) for every full-line # comment of a shell script or workflow."""
    for number, line in enumerate(text.split('\n'), start=1):
        stripped = line.lstrip()
        if stripped.startswith('#') and not stripped.startswith('#!'):
            yield number, stripped


def kind(path, text):
    """Which comment reader a file takes, or None when it is not scanned."""
    if path.startswith('RotationSolver') and path.endswith('.cs'):
        return cs_comments
    if not path.startswith(('.github/', '.githooks/')):
        return None
    if path.endswith('.py'):
        return py_comments
    if path.endswith(('.sh', '.yaml', '.yml')):
        return hash_comments
    if path.startswith('.githooks/'):
        head = text.split('\n', 1)[0]
        return py_comments if 'python' in head else hash_comments
    return None


def check(path, text):
    """Returns (line, comment) for every comment line with a personal remark."""
    reader = kind(path, text)
    if reader is None:
        return []
    found = []
    # Comment lines that follow each other are read as one text: a remark or a quoted title runs over a line break as
    # often as not ("his ACT" / "logs of 26.10.2026" stood unread that way on 19.12.2026, and a title broken over two
    # lines read as German words). A finding is named at the line it starts in.
    runs = []
    for number, line in sorted(reader(text)):
        if runs and runs[-1][-1][0] == number - 1:
            runs[-1].append((number, line))
        else:
            runs.append([(number, line)])
    for run in runs:
        parts, starts, pos = [], [], 0
        for index, (number, line) in enumerate(run):
            # The delimiters of a docstring go first: the three quotes in front of a capital would otherwise read as
            # the start of a quoted title, and a one-line docstring would be blanked whole.
            line = DOCSTRING_QUOTES.sub('   ', line)
            if index:
                line = CONTINUATION.sub('', line)
                pos += 1
            starts.append(pos)
            parts.append(line)
            pos += len(line)
        joined = TITLE.sub(lambda m: '"' + ' ' * (len(m.group(0)) - 2) + '"', ' '.join(parts))
        for m in PERSONAL.finditer(joined):
            index = bisect.bisect_right(starts, m.start()) - 1
            found.append((run[index][0], run[index][1].strip()))
    return sorted(set(found))


def self_test():
    """Constructed cases on both sides, because a silent pass is otherwise indistinguishable from a clean tree."""
    personal = [
        # A remark over a line break, and one that follows a title closed on the line before.
        "// carry their full figure while the member's HP stays (his ACT\n// logs of 26.10.2026, A449)",
        "/// measured since RSR loaded, else from his\n/// log of 15.11.2026.",
        '// see concept 24, "Ein Ergebnis gilt, bis sich seine Grundlage ändert"\n// his log of 26.10.2026',
        "// On by default - the owner's rule for defaults (29.09.2026).",
        "// The regression the user warned about: no widening may lower the burst.",
        "// books nothing - the user's objection: the others cannot cast earlier",
        "// that was an addition of mine rather than the rule",
        "/// It was mine rather than his, and in play it did nothing",
        "// 28 % blocked in his 19 Crucible logs of 11.11.-05.12.2026",
        "// the steps come evenly (proposal of 06.11.2026 as spacing)",
        '// The owner\'s note, 25.10.2026: the pull ends early.',
        '/// his decision A451',
        '// measured in his log of 30.11.2026',
        '// his logs of 04 and 05.11.2026 - 18 pairs',
        '// his trace of 23.11.2026',
        '// He asked on 02.11.2026 for the tank first.',
        '// his proposal of 27.10.2026, as the loop left it',
        '// his own order of who is healed first',
        '// The rule (16.10.2026): "bei der dot-verteilung …" - see below',
        '// „bei der dot-verteilung“',
        '// seine Vorgabe vom 03.11.2026',
        '// I found the second Holy in the code.',
        '// my reading of the sheet',
        "// The user's instruction is the text: those modes wait for healers.",
        '// The user reported Benediction going out on a raised player.',
        '// his examples: the Alexander raids',
        '/* first line\n   the owner\'s request of 02.11.2026 */',
        '// The user states it as the condition on every hold.',
        '// two figures the user had called manageable and hopeless',
        '/// the user checked the Lodestone entry after this code had priced it',
        '// That is the case the user names - a damage dealer at 10%.',
        '/// That is the adaptation the user asks for in the other concepts.',
        "// On by default: a malfunction against the user's own requirement.",
        "/// The user's bound on every rule that yields a GCD.",
        "// Group pulls only, by the user's qualification.",
        "// and the user's standing order puts survival ahead of output.",
        "/// The one condition above every hold is the user's too: once nothing can be stunned.",
        "/// both halves of it are the user's: more than half carry the slow",
        '// His ranking of healer before tank applies at equal danger.',
        '// Its old default was a figure I invented.',
    ]
    # The history of the code: what a place did before says nothing about what it does.
    personal += [
        '/// This used to ask CanBeRaised, which is the wrong question for an item.',
        '// It used to be TargetType.LowHP.',
        '// The pick used to come first and the threshold after it.',
        '/// The branches used\n/// to build two sets of healers.',
        '// StatusProvide = [Conked] used to sit here.',
        '/// An earlier version of this method split it by level.',
        '/// This remark previously said the enum was out of reach.',
    ]
    for comment in personal:
        if not check('RotationSolver/X.cs', 'int x;\n' + comment + '\nint y;'):
            raise AssertionError('a personal remark went unnoticed: %r' % comment)

    neutral = [
        '/// Gets the row ID, used to check quest requirements.',
        '/// An enumerator that can be used to iterate through the collection.',
        '// Sleep can potentially be used to interrupt casting.',
        '// A lock from an earlier version does not count; the earlier versions of this game patch its sheets.',
        # A title broken over two lines, and a word that ends one comment and a word that begins the next one apart.
        '// once per frame (concept 24, "Ein Ergebnis gilt, bis sich seine\n// Grundlage ändert"); a ttlMs throttles',
        '// the tank keeps his\nint q;\n// logs are rotated daily',
        '/* the tank keeps his */\nint q;\n// logs are rotated daily',
        "// Heals the tank when his maximum HP is below the hit; he keeps the aggro.",
        "// The user's own setting wins over the default.",
        '// Concept 13, "Stufe 7" (A1050): layers per game version.',
        '// Concept 24, "Ein Ergebnis gilt, bis sich seine Grundlage ändert" (A739).',
        '// Status durations from xivapi v2, read 05.11.2026.',
        '// Measured in 19 runs: 28 % of the pulls end before the second tick.',
        '// On by default: a refresh that loses no tick plays better than one that waits.',
        '// The player sees the setting text in the window.',
        '// The member accepts the raise when he chooses; the tank waits for his area attack.',
        '/// At the HP the user set for a tank in danger, unless he rides an invulnerability.',
        "/// The share of the user's enmity an action moves to its target.",
        "/// the user's WithholdHealingForLivingDead setting decides",
        '/// True once the user has defeated the AI.',
        "/// BMR predicts a tankbuster inside the user's single-target mitigation window.",
        '/// Always false when the user has UseBmrTimeline disabled.',
    ]
    for comment in neutral:
        hit = check('RotationSolver/X.cs', comment)
        if hit:
            raise AssertionError('a neutral comment was reported: %r' % (hit,))

    # Code and strings are not comments; a // inside a string opens none.
    code = 'var s = "the owner\'s rule"; var u = "https://x"; int z; // the heal lands first\nvar t = "„x“";'
    if check('RotationSolver/X.cs', code):
        raise AssertionError('a string literal was read as a comment: %r' % (check('RotationSolver/X.cs', code),))
    if check('RotationSolver/X.cs', 'int a;\n\n// his trace of 23.11.2026') != [(3, '// his trace of 23.11.2026')]:
        raise AssertionError('the line number of a finding is wrong')

    # Python: comments and docstrings are read, string data is not.
    script = ('"""Model of the heal.\n\nThe owner\'s rule (25.10.2026) is quoted here."""\n'
              'SAMPLE = "seine Vorgabe vom 03.11.2026"\n'
              'def f():\n    """his proposal of 06.11.2026"""\n    return 1  # his log of 26.10.2026\n'
              'def g():\n    """The highest of the owner\'s levels."""\n'
              'def h():\n    """Reads the "Gelernte Tabellen über Spielversionen" section."""\n'
              'def k():\n    """Model "Heal" by the owner\'s rule."""\n')
    lines = [n for n, _ in check('.github/scripts/audit/x.py', script)]
    if lines != [3, 6, 7, 9, 13]:
        raise AssertionError('Python comments and docstrings were not read exactly: %s' % lines)
    if check('.github/workflows/build.yaml', 'steps:\n  # his session of 06.12.2026\n') != [(2, '# his session of 06.12.2026')]:
        raise AssertionError('a workflow comment went unnoticed')
    if not check('.githooks/pre-push', '#!/bin/sh\n# the owner\'s rule\nexit 0\n'):
        raise AssertionError('a hook comment went unnoticed')
    if check('docs/rotation-flow/24-code-structure-and-cost.md', '// the owner\'s rule'):
        raise AssertionError('a file outside the code was scanned')

    print('self-test ok: %d personal remarks are caught (owner, his rule/note/log/trace, he asked, the user states or\n'
          '  named, the user\'s bound, I, my, German quotes\n'
          '  and words, inside a block comment); %d neutral comments, string literals and Python data are not;\n'
          '  Python docstrings, workflow and hook comments are read' % (len(personal), len(neutral)))


def files_of(ref):
    """(path, text) for every scanned file in the working tree or in a commit."""
    command = ['git', 'ls-tree', '-r', '--name-only', ref] if ref else ['git', 'ls-files']
    paths = subprocess.run(command, capture_output=True, text=True, check=True).stdout.split('\n')
    for path in paths:
        if not path.startswith(('RotationSolver', '.github/', '.githooks/')):
            continue
        if ref:
            text = subprocess.run(['git', 'show', '%s:%s' % (ref, path)], capture_output=True, check=True).stdout
            text = text.decode('utf-8-sig', errors='replace')
        else:
            try:
                with open(path, encoding='utf-8-sig') as handle:
                    text = handle.read()
            except (OSError, UnicodeDecodeError):
                continue
        yield path, text


def main():
    self_test()
    ref = None
    if '--ref' in sys.argv:
        ref = sys.argv[sys.argv.index('--ref') + 1]
    found = []
    scanned = 0
    for path, text in files_of(ref):
        if kind(path, text) is None:
            continue
        scanned += 1
        for number, line in check(path, text):
            found.append('%s:%d: %s' % (path, number, line))
    if found:
        print('personal remarks in code comments - a comment says what the code does and why '
              '(.claude/rules/code.md, "Kommentare"):')
        print('\n'.join(found))
        print('%d lines in %d of %d files' % (len(found), len({f.split(':')[0] for f in found}), scanned))
        return 1
    print('no personal remark in the comments of %d files' % scanned)
    return 0


if __name__ == '__main__':
    sys.exit(main())
