#!/usr/bin/env python3
"""Does every fixed text a window, a chat line or a toast shows go through the translations?

A text written into the call that draws it has no key, so no language file can translate it: a German settings list
stands under an English tour (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache"). `Loc.Text("...")`
gives it one, and the generator then demands its translation in every language. This check finds the texts that go
around it - after an upstream sync above all, where new windows come with new English texts and the build says nothing.

Two rules, over every source file outside the exempt files and folders:

1. A text with a word in it is an argument of a call that shows it (`SHOWS`): it stands inside `Loc.Text(...)`.
2. In a file under `RotationSolver/UI`, a text of three words or more counts as shown wherever it stands - lists of
   steps, constants, records - unless the call is one that shows nothing (`SILENT`).

A name, an id behind `##` and a command are no words of the interface. What stays English on purpose is listed in
`ui_texts.json` with its reason, by file and text or by file and member; an entry nothing matches any more is reported.
A second check reads the quoted names inside the window texts: "press "Reset AOE List"" must name a text the player finds.

Usage: python3 .github/scripts/audit/check_ui_texts.py
Exit code 1 on a finding.
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path('RotationSolver')
BASELINE = Path('.github/scripts/audit/ui_texts.json')
SHOWS = re.compile(r'(?:^|\.)(?:ImGui\.(?:Text\w*|SetTooltip|Button|SmallButton|Checkbox|RadioButton|Selectable|MenuItem|BulletText|'
                   r'LabelText|CollapsingHeader|BeginMenu|BeginTabItem|TableSetupColumn|InputTextWithHint|SeparatorText)|'
                   r'ImRaii\.TabItem|M3Text\.\w+|M3Widgets\.\w+|M3Card\.\w+|M3SettingRow\.\w+|M3ExpandableCard\.\w+|HoveredTooltip|'
                   r'ShowTooltip|DrawPageIntro|Notify\.\w+|Svc\.Toasts\.\w+|Svc\.Chat\.Print\w*|M3WindowAction|M3Segment|'
                   r'DrawHotKeys|DrawPopupItem|RowTooltip)$')
# Helpers of the windows whose short names mean something else elsewhere.
SHOWS_IN_UI = re.compile(r'^(?:Section|Note|Line|Title|Action)$')
SILENT = re.compile(r'(?:PluginLog|Svc\.Log|LogOnce|LogError|LogIpcError|DefenseTrace|TraceCancel|diagInfo|Exception|PushID|GetProperty|'
                    r'ImRaii\.(?:Child|Table|TabBar|Popup)|BeginChild|BeginPopup\w*|OpenPopup|M3Brand\.For|base|Contains|Equals|StartsWith|'
                    r'EndsWith|Obsolete|SuppressMessage|UiUpdateCost|HookFault|Loc\.Get)')
WORD = re.compile(r'[A-Za-z]{2}')
PROSE = re.compile(r"[A-Za-z][a-z',]+(?: +[A-Za-z][A-Za-z',/-]*){2,}")
MEMBER = re.compile(r'^\t(?:\t(?=static|void|unsafe))?(?!\s)[\w\[\]<>?,. ()]*?\b(\w+)\s*\(', re.M)


def plain(literal):
    """The words of a literal: without its quotes, placeholders, id part and line breaks."""
    body = re.sub(r'^[$@]*"|"$', '', literal)
    body = re.sub(r'\{[^{}]*\}', ' ', body)
    return re.sub(r'\\[rnt]', ' ', re.sub(r'##.*', '', body)).strip()


def literals(text):
    """(offset, literal, calls around it, innermost last) for every string outside comments.

    The holes of an interpolated string are code: a string inside one is a literal of its own, and the hole stands
    in the outer literal as `{}`."""
    found = []

    def string(at, calls):
        """Reads the literal that starts at `at`; returns the offset behind it."""
        i = at
        while text[i] in '$@':
            i += 1
        prefix = text[at:i]
        if text.startswith('"""', i):
            end = text.index('"""', i + 3) + 3
            found.append((at, '"' + text[i + 3:end - 3] + '"', calls))
            return end
        body, i = [], i + 1
        while i < len(text):
            c = text[i]
            if c == '\\' and '@' not in prefix:
                body.append(text[i:i + 2])
                i += 2
            elif c == '"':
                if '@' in prefix and text.startswith('""', i):
                    body.append('""')
                    i += 2
                    continue
                break
            elif '$' in prefix and c in '{}' and text.startswith(c * 2, i):
                body.append(' ')
                i += 2
            elif '$' in prefix and c == '{':
                i = code(i + 1, calls, '}')
                body.append('{}')
            else:
                body.append(c)
                i += 1
        found.append((at, prefix + '"' + ''.join(body) + '"', calls))
        return i + 1

    def code(i, outer, until):
        """Reads code up to the bracket that closes it; `until` is empty for the whole file."""
        stack = []
        while i < len(text):
            c = text[i]
            if text.startswith('//', i):
                i = text.find('\n', i)
                if i < 0:
                    return len(text)
            elif text.startswith('/*', i):
                i = text.index('*/', i) + 2
            elif c == "'":
                i = text.index("'", i + (3 if text[i + 1] == '\\' else 2)) + 1
            elif re.match(r'[$@]*"', text[i:i + 4]):
                i = string(i, outer + [call for call in stack if call])
            elif c in '([{':
                head = re.search(r'([\w.]+)(?:<[^<>;]*>)?\s*$', text[max(0, i - 90):i]) if c == '(' else None
                stack.append(head[1] if head else '')
                i += 1
            elif c in ')]}':
                if not stack and until:
                    return i + 1
                if stack:
                    stack.pop()
                i += 1
            else:
                i += 1
        return i

    code(0, [], '')
    return sorted(found)


def is_no_text(words):
    """A command, an address, a texture path, or an id written as words joined by underscores."""
    return words.startswith(('/', 'ui/')) or '://' in words or all('_' in w for w in words.split() if WORD.search(w))


def findings(name, text, in_ui):
    """The texts of one file that are shown without a translation: (line, member, literal)."""
    result = []
    for at, literal, calls in literals(text):
        words = plain(literal)
        if not WORD.search(words) or is_no_text(words) or any(call.endswith('Loc.Text') for call in calls):
            continue
        attribute = text.rfind('\n', 0, at)
        if re.match(r'\s*\[(?:Description|UI|RotationConfig|Obsolete|SuppressMessage)\b', text[attribute + 1:at]):
            continue
        shown = bool(calls) and bool(SHOWS.search(calls[-1]) or in_ui and SHOWS_IN_UI.match(calls[-1]))
        # The first argument of a widget is its id.
        if shown and re.match(r'\$?"##', literal):
            continue
        prose = in_ui and PROSE.search(words) and not any(SILENT.search(call) for call in calls)
        if shown or prose:
            member = [m for m in MEMBER.finditer(text, 0, at)]
            result.append((text.count('\n', 0, at) + 1, member[-1][1] if member else '', literal))
    return result


def quoted_names(texts, known):
    """The names a window text gives in quotation marks that no text of the interface has."""
    out = []
    for text in texts:
        for name in re.findall(r'"([A-Z][^"{}]{3,})"', text):
            if name not in known:
                out.append((text, name))
    return out


def unescape(literal):
    return literal.replace('\\"', '"').replace('\\r', '\r').replace('\\n', '\n').replace('\\\\', '\\')


def window_texts(text):
    """The constants inside Loc.Text, joined where they are written in parts."""
    return [unescape(''.join(re.findall(r'"((?:\\.|[^"\\])*)"', m[1])))
            for m in re.finditer(r'Loc\.Text\(\s*("(?:\\.|[^"\\])*"(?:\s*\+\s*"(?:\\.|[^"\\])*")*)', text)]


def exempt(entry, name, member, literal):
    return entry['file'] == name and (entry.get('member') == member if 'member' in entry else entry['text'] == plain(literal))


def self_test():
    def shown(body, in_ui=True):
        return [f[2] for f in findings('A.cs', 'class A\n{\n\tvoid Draw()\n\t{\n\t\t' + body + '\n\t}\n}\n', in_ui)]
    assert shown('ImGui.Text("Nothing here");') == ['"Nothing here"'], 'a text in a drawing call'
    assert shown('ImGui.Text(Loc.Text("Nothing here"));') == [], 'the same text through the translations'
    assert shown('ImGui.Text($"{Loc.Text("Copy")}##row");') == [], 'an id behind a translated label'
    assert shown('ImGui.Text($"{count} of {all}");') == ['$"{} of {}"'], 'a sentence built from values'
    assert shown('ImGui.Text($"{count} / {all}");') == [], 'values without a word'
    assert shown('_ = M3Widgets.Button("##apply", "Apply");') == ['"Apply"'], 'the label, not the id'
    assert shown('new Step("Reads the fight", 1);') == ['"Reads the fight"'], 'prose in a list of a window'
    assert shown('new Step("Reads the fight", 1);', False) == [], 'the same outside the windows: not shown there'
    assert shown('Svc.Chat.Print("Failed to set it");', False) == ['"Failed to set it"'], 'a chat line, wherever it is written'
    assert shown('PluginLog.Error("Failed to set it now");') == [], 'a log line'
    assert shown('DefenseTrace.Line("held for it");', False) == [], 'the trace, whose method shares a window helper\'s name'
    assert shown('// ImGui.Text("Nothing here");') == [], 'a comment'
    assert shown('ImGui.Text("/rotation Auto");') == [], 'a command'
    assert shown('M3Card.Begin("shop_card", "Buy");') == ['"Buy"'], 'the id of a card beside its title'
    assert shown('ImGui.Text(on ? "Runs now" : Loc.Text("Off"));') == ['"Runs now"'], 'one branch without a translation'
    assert window_texts('Loc.Text("One "\n + "two \\"Reset\\"", x)') == ['One two "Reset"']
    assert quoted_names(['press "Reset List" now'], {'Reset List'}) == []
    assert quoted_names(['press "Reset Lists" now'], {'Reset List'}) == [('press "Reset Lists" now', 'Reset Lists')]
    entry = {'file': 'A.cs', 'member': 'Draw', 'reason': 'x'}
    assert exempt(entry, 'A.cs', 'Draw', '"Any"') and not exempt(entry, 'A.cs', 'Other', '"Any"')
    print('self-test ok: a text drawn, printed or listed without a translation is found, also in one branch of a condition; '
          'translated texts, ids, commands, logs, comments and bare values are left alone; a quoted name no text has is found')


def main():
    self_test()
    data = json.loads(BASELINE.read_text(encoding='utf-8'))
    skipped, entries = data['files'], data['texts']
    used, bad, window, known = set(), 0, [], set()
    seen_files = set()
    for path in sorted(ROOT.rglob('*.cs')):
        posix = path.as_posix()
        if '/obj/' in posix or '/bin/' in posix:
            continue
        text = path.read_text(encoding='utf-8-sig').replace('\r\n', '\n')
        own = window_texts(text)
        window += own
        known |= set(own) | {unescape(m) for m in re.findall(r'(?:\bUI\(\s*|\bName\s*=\s*|\[Description\(\s*)"((?:\\.|[^"\\])+)"', text)}
        exempted = [key for key in skipped if key == path.name or key.endswith('/') and posix.startswith(key)]
        if exempted:
            seen_files.update(exempted)
            continue
        for line, member, literal in findings(path.name, text, '/UI/' in posix):
            hit = [i for i, entry in enumerate(entries) if exempt(entry, path.name, member, literal)]
            if hit:
                used.update(hit)
                continue
            bad += 1
            print(f'{posix}:{line} ({member}): shown without a translation - write it as Loc.Text("..."), or list it with its reason in '
                  f'{BASELINE.name}: {literal[:100]}')
    for text, name in quoted_names(window, known):
        bad += 1
        print(f'a window text names "{name}", and no text of the interface reads so: {text[:100]!r}')
    for i, entry in enumerate(entries):
        if i not in used:
            bad += 1
            print(f'{BASELINE.name}: nothing matches this entry any more, remove it: {entry}')
    for name in set(skipped) - seen_files:
        bad += 1
        print(f'{BASELINE.name}: no such file or folder any more: {name}')
    if bad:
        print(f'{bad} finding(s).')
        return 1
    print(f'Every shown text goes through the translations: {len(set(window))} window texts, {len(entries)} listed exception(s).')
    return 0


if __name__ == '__main__':
    sys.exit(main())
