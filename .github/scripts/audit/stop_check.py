#!/usr/bin/env python3
"""Stop hook (.claude/settings.json). Two rules of CLAUDE.md stood as text only and were broken and rebuked several
times: a turn does not end on an announcement ("Bevor ich einen Zug beende"), and the chat is German ("Sprache und
Namen"; C130). This checks the final message of every turn against both, and against an empty one (a turn that ended
after a tool call without a result). A third rule, completeness ("Wenn er etwas sagt"), was broken twice (A856, A857:
a dummy session reported as evaluated after a sample): when his last own message asks for it - "vollständig",
"umfassend", "alle", "alles" -, the final message states the extent in a line "Umfang: ..." (A870). The hook cannot
check that the stated extent is true; it turns a silent narrowing into a stated one, which he can check.
Patterns and the empty case follow KerbalMissionDirector's tools/stop_guard.py;
a message that ends on a question is no announcement. Neither is a close that names what the next step waits for
from him, nor one written while background work is in flight (`background_tasks`), whose end wakes the turn again
(both from KSP-MyContracts, 27.10.2026). On a finding it hands the reason back as
additionalContext and the turn goes on; on that continuation (stop_hook_active) it lets the turn end, so a wrong
finding costs one round and never a loop. It sees the final message only, not the messages between tool calls.

  stop_check.py              the hook: reads the hook input on stdin, prints its answer
  stop_check.py --self-test  constructed messages
  stop_check.py --transcript FILE  the final messages of a session transcript (.jsonl), each with its finding
"""

import json
import re
import sys
import tempfile
from datetime import datetime, timezone
from pathlib import Path

from hook_io import read_hook_input
from cli_args import option_value  # noqa: E402

FENCE = re.compile(r"```.*?(?:```|\Z)|~~~.*?(?:~~~|\Z)", re.S)
INLINE = re.compile(r"`[^`\n]*`")
QUOTED = re.compile(r"„[^“\n]*“|\"[^\"\n]*\"|»[^«\n]*«")
LINKS = re.compile(r"https?://\S+|\]\([^)]*\)")
WORD = re.compile(r"[A-Za-zÄÖÜäöüß']+")

EN = set("the and is are to of with for this that will not be on it was were have has which from they these "
         "there would should could i'll let's don't doesn't it's".split())
DE = set("der die das und ist sind nicht mit für ich ein eine auf zu den dem im sich auch es wird werden wurde "
         "bei aus nach oder wie noch nur dass als wenn hat haben".split())

VERBS = (r"(?:prüfe|baue|schreibe|lese|starte|beginne|mache|setze|ändere|teste|gehe|hole|trage|führe|committe|"
         r"pushe|kümmere|arbeite|implementiere|untersuche|kläre|suche|messe|rechne|erhebe|ergänze|korrigiere)")
WHEN = r"(?:jetzt|nun|gleich|sofort|als\s+n[äa]chstes|anschlie(?:ß|ss)end|danach|im\s+n[äa]chsten\s+schritt)"
ANNOUNCE = [
    re.compile(r"\b(?:ich|wir)\s+werden?\b", re.I),
    re.compile(r"\bweiter\s+mit\b|\bn[äa]chste[rn]?\s+(?:punkt|schritt)\b|\bjetzt\s+(?:folgt|kommt)\b|"
               r"\bich\s+(?:beginne|fange|starte)\b|\bnext\s+(?:up|step|item)\b|\bmoving\s+on\s+to\b", re.I),
    re.compile(rf"\b{WHEN}\s+(?:\w+\s+){{0,3}}?{VERBS}\b", re.I),
    re.compile(rf"\b{VERBS}\s+ich\s+(?:\w+\s+){{0,3}}?{WHEN}\b", re.I),
    re.compile(r"\b(?:I'll|I will|let me|I'm going to|next,? I)\b", re.I),
]


# A close that names what the next step waits for from him is a blocker, which may end a turn (KSP-MyContracts,
# WAITS_ON_HIM in tools/hooks/stop_guard.py).
WAITS_ON_HIM = re.compile(r"\bauf\s+(?:dein|deine|deinen|deiner|seine|seinen|seiner)\b|\bdeine[rn]?\s+(?:entscheidung|freigabe|"
                          r"antwort|zustimmung|auszug|upload|datei|daten)\b|\b(?:sagst|gibst|entscheidest)\s+du\b|"
                          r"\bwenn\s+du\b|\bsobald\s+du\b", re.I)


def prose(message):
    """The message without code, quotes and links: what is written in the chat's own voice."""
    for pattern in (FENCE, INLINE, QUOTED, LINKS):
        message = pattern.sub(" ", message)
    return message


# Words in the user's last message that ask for every element of a set (CLAUDE.md, "Wenn er etwas sagt"); "allerdings" is none of them.
COMPLETE = re.compile(r"\b(?:vollständig\w*|umfassend\w*|alle[nrs]?)\b", re.I)
EXTENT = re.compile(r"^\s*(?:[-*]\s*)?(?:\*\*)?Umfang(?:\*\*)?\s*:", re.M)
# Text the harness wraps around or into a message: reminders, commands, notifications - not the user's text.
# A967: a message asked for the TODO to be worked through, and the turn ended with points open. Only Defekte and
# Offene Arbeit count: technical debt carries its own condition and waiting points wait on a decision or on data.
ASKS_TODO = re.compile(r"\btodos?\b", re.I)
TODO_FILE = Path(__file__).resolve().parents[3] / "TODO.md"
WORKED_SECTIONS = ("## Defekte", "## Offene Arbeit")


def open_todo(path=TODO_FILE):
    """The titles of the entries under Defekte and Offene Arbeit in TODO.md; empty when the file cannot be read."""
    try:
        lines = Path(path).read_text(encoding="utf-8").splitlines()
    except OSError:
        return []
    titles, section = [], None
    for line in lines:
        if line.startswith("## "):
            section = line.strip()
        elif section in WORKED_SECTIONS and line.startswith("- **"):
            titles.append(line[4:].split("**")[0])
        elif section in WORKED_SECTIONS and line.startswith("### "):
            titles.append(line[4:].strip())
    return titles


TAGGED = re.compile(r"<(system-reminder|command-[\w-]+|local-command-[\w-]+|task-notification)>.*?</\1>", re.S)


# A decision put to the user (CLAUDE.md, "Vorlagen an ihn"): it counts as one only once the problem is
# described, a recommendation is given with its grounds, and both were worked in the loop to the plateau. The hook
# finds the parts by name; whether they are thorough it cannot tell.
ASKS_DECISION = re.compile(r"\bdeine\s+entscheidung\b|\bzur\s+entscheidung\b|\bentscheid(?:e|est)\s+du\b|"
                           r"\bdie\s+frage\s+an\s+dich\b|\bfrage\s+an\s+dich\b|\bvorlage\s+an\s+dich\b", re.I)
DECISION_PARTS = {"Problem": re.compile(r"\bproblem\w*", re.I), "Empfehlung": re.compile(r"\bempfehl\w*", re.I),
                  "Begründung": re.compile(r"\bbegründ\w*", re.I), "Plateau": re.compile(r"\bplateau\b", re.I)}


def his_last_words(path):
    """The text of his last own message in the session transcript, or "" - not tool results, reminders, notifications,
    summaries or messages of other sessions."""
    last = ""
    try:
        lines = open(path, encoding="utf-8").read().splitlines()
    except (OSError, TypeError):
        return last
    for line in lines:
        try:
            entry = json.loads(line)
        except ValueError:
            continue
        if entry.get("type") != "user" or entry.get("isMeta") or entry.get("isCompactSummary"):
            continue
        if "origin" in entry and (entry.get("origin") or {}).get("kind") != "human":
            continue
        content = (entry.get("message") or {}).get("content")
        if isinstance(content, list):
            if any(isinstance(c, dict) and c.get("type") == "tool_result" for c in content):
                continue
            content = " ".join(c.get("text", "") for c in content if isinstance(c, dict))
        if not isinstance(content, str):
            continue
        text = TAGGED.sub(" ", content).strip()
        if text:
            last = text
    return last


def findings(message, waiting=False, asked="", todo=()):
    """The reasons to go on. waiting: background work is in flight and its end wakes the turn, so naming what comes
    after it is no announcement. asked: his last own message. todo: the open entries under Defekte and Offene Arbeit."""
    if not message.strip():
        return ["Der Zug endet ohne Ergebnis: Die letzte Nachricht ist leer, der Zug endete nach einem Tool-Aufruf. "
                "CLAUDE.md, „Bevor ich einen Zug beende“: Ergebnis, Blocker oder eine Frage, die nur er beantworten kann."]
    out = []
    text = prose(message)
    words = [w.lower() for w in WORD.findall(text)]
    en, de = sum(w in EN for w in words), sum(w in DE for w in words)
    if en + de >= 8 and en > 1.5 * de:
        out.append(f"Die letzte Nachricht ist überwiegend Englisch ({en} englische gegen {de} deutsche Funktionswörter). "
                   f"CLAUDE.md, „Sprache und Namen“: Der Chat ist Deutsch, auch jede Zwischenmeldung.")
    blocks = [b.strip() for b in re.split(r"\n\s*\n", text) if b.strip()]
    last = blocks[-1] if blocks else ""
    hit = next((m.group(0) for p in ANNOUNCE for m in [p.search(last)] if m), None)
    if message.rstrip().endswith("?") or waiting or WAITS_ON_HIM.search(last):
        hit = None
    elif hit or message.rstrip().endswith(":"):
        what = f"„{hit}“" if hit else "einem Doppelpunkt, dem nichts folgt"
        out.append(f"Die letzte Nachricht endet mit einer Ankündigung ({what}). CLAUDE.md, „Bevor ich einen Zug "
                   f"beende“: Ein Zug endet mit einem Ergebnis, einem Blocker oder einer Frage, die nur er beantworten "
                   f"kann; angekündigte Arbeit beginnt im selben Zug.")
    if ASKS_DECISION.search(text):
        missing = [name for name, pattern in DECISION_PARTS.items() if not pattern.search(text)]
        if missing:
            out.append(f"Die letzte Nachricht legt ihm eine Entscheidung vor, ohne {', '.join(missing)}. CLAUDE.md, "
                       f"„Vorlagen an ihn“: seine Entscheidung erst mit umfassender Problembeschreibung, Empfehlung und "
                       f"Begründung, beides im Loop bis zum Plateau; bis dahin offene Arbeit im TODO.")
    if todo and ASKS_TODO.search(asked or "") and not message.rstrip().endswith("?") and not WAITS_ON_HIM.search(last):
        out.append(f"Seine Nachricht verlangt die TODO-Arbeit, und unter Defekte oder Offene Arbeit steht noch "
                   f"{len(todo)} Punkt(e): {'; '.join(todo[:3])}. CLAUDE.md, „Bevor ich einen Zug beende“: Ein Ergebnis "
                   f"mit dem nächsten offenen Punkt beendet keinen Zug, solange der Punkt zum Auftrag gehört.")
    word = COMPLETE.search(asked or "")
    if word and not EXTENT.search(message):
        out.append(f"Seine Nachricht verlangt jedes Element („{word.group(0)}“), die letzte Nachricht nennt keinen Umfang. "
                   f"CLAUDE.md, „Wenn er etwas sagt“: eine Zeile „Umfang: …“ je Menge – erfasst von gesamt –, jede "
                   f"Verengung mit Umfang und Grund.")
    return out


def log_path(data):
    session = re.sub(r"[^\w-]", "_", data.get("session_id") or "")
    return Path(data.get("scratchpad_dir") or tempfile.gettempdir()) / f"stop_check_{session}.log" if session else None


def record(data, found):
    """One line per run. A Stop hook that lets the turn end leaves nothing in the transcript, so without this a hook
    that never runs looks the same as one that finds nothing (A426)."""
    path = log_path(data)
    if path is None:
        return
    try:
        with open(path, "a", encoding="utf-8") as log:
            log.write(f"{datetime.now(timezone.utc):%Y-%m-%dT%H:%M:%SZ} continuation={bool(data.get('stop_hook_active'))} "
                      f"background={len(data.get('background_tasks') or [])} findings={len(found)}\n")
    except OSError:
        pass


def hook(data):
    found = [] if data.get("stop_hook_active") else findings(data.get("last_assistant_message") or "",
                                                             waiting=bool(data.get("background_tasks")),
                                                             asked=his_last_words(data.get("transcript_path")),
                                                             todo=open_todo())
    record(data, found)
    if not found:
        return None
    return {"hookSpecificOutput": {"hookEventName": "Stop", "additionalContext": "\n".join(found)}}


def transcript(path):
    """The last text of every assistant turn that ends before a message of the user, each with its findings."""
    entries = [json.loads(line) for line in open(path, encoding="utf-8") if line.strip()]
    last_text, answered, out = None, False, []
    for e in entries:
        msg = e.get("message") or {}
        content = msg.get("content")
        if e.get("type") == "assistant" and isinstance(content, list):
            answered = True
            texts = [c.get("text", "") for c in content if c.get("type") == "text"]
            if texts:
                last_text = texts[-1]
            if any(c.get("type") == "tool_use" for c in content):
                last_text = None
        elif e.get("type") == "user" and isinstance(content, (str, list)):
            is_tool_result = isinstance(content, list) and any(c.get("type") == "tool_result" for c in content)
            if not is_tool_result and answered:
                out.append((last_text or "", findings(last_text or "")))
                last_text, answered = None, False
    if answered:
        out.append((last_text or "", findings(last_text or "")))
    return out


def self_test():
    cases = {
        "a German result passes": ("Die Prüfung ist grün, der PR hat keine offenen Kommentare und wartet auf dich.", 0),
        "an announcement at the end is found": ("Der Regel-Hook steht.\n\nAls Nächstes prüfe ich die Tabellen.", 1),
        "'ich werde' is found": ("Das ist noch offen.\n\nIch werde das gleich erledigen.", 1),
        "a trailing colon is found": ("Ich prüfe die Dateien und sehe nach, was sich geändert hat:", 1),
        "an English message is found": ("The check is green and the pull request has no open comments. It will wait "
                                        "for the review, and there is nothing to do for this branch.", 1),
        "English in code and quotes is not counted": ("Hier ist der Text für den Release:\n\n```text\nThe check is "
                                                      "green and the pull request has no open comments. It will wait "
                                                      "for the review, and there is nothing for this.\n```", 0),
        "an announcement before the result is not the end": ("Ich prüfe jetzt die Tabellen.\n\nErgebnis: keine "
                                                             "Tabelle ohne Kopf, die Prüfung ist grün.", 0),
        "a waiting status passes": ("Der Build läuft noch. Das Ergebnis kommt als Ereignis über das PR-Abonnement.", 0),
        "an empty message is found": ("  \n", 1),
        "a perfect tense is no announcement (Retainer-Repricer)": ("Ich habe jetzt alle Tests grün.", 0),
        "a close waiting on his decision is a blocker (KSP-MyContracts)": ("Problem, Empfehlung V2 und Begründung "
                                                                            "stehen oben, der Loop am Plateau.\n\n"
                                                                            "Für den nächsten Schritt braucht es deine "
                                                                            "Entscheidung zu V2.", 0),
        "the same close without the parts is found (A957)": ("Die Prüfung ist offen.\n\nFür den nächsten Schritt "
                                                             "braucht es deine Entscheidung zu V2.", 1),
        "a close conditional on his answer is a blocker": ("Sagst du ja zu beiden Empfehlungen, entferne ich die "
                                                           "Einstellungen im nächsten Schritt.", 0),
        "'gleich' as a comparison is no announcement (Retainer-Repricer)": ("Der Preis liegt gleich dem günstigsten "
                                                                           "Angebot, und die Liste ist geprüft.", 0),
        "'weiter mit' is found": ("Gepusht.\n\nWeiter mit D18.", 1),
        "a question at the end is no announcement": ("Erledigt.\n\nSoll ich als Nächstes die Tabellen prüfen?", 0),
        "a decision without its parts is found (A957)": ("Dragoon – deine Entscheidung: Sternensturz kam selten. "
                                                         "Gilt die Grenze weiter?", 1),
        "a decision with problem, recommendation, grounds and plateau passes": (
            "Vorlage an dich. Problem: die Grenze sperrt Sternensturz. Empfehlung: B. Begründung: kein Weg ohne "
            "Bewegung. Der Loop lief bis zum Plateau. Gilt B?", 0),
        "a decision missing only the plateau is found": ("Zur Entscheidung: Problem X, Empfehlung B, Begründung Y.", 1),
        "no decision put to him needs no parts": ("Das Problem ist behoben, die Prüfung ist grün.", 0),
    }
    failed = [name for name, (msg, n) in cases.items() if len(findings(msg)) != n]
    if hook({"stop_hook_active": True, "last_assistant_message": "Als Nächstes prüfe ich das."}) is not None:
        failed.append("a continuation is let through")
    if hook({"last_assistant_message": "Als Nächstes prüfe ich das."}) is None:
        failed.append("the hook answers on a finding")
    if hook({"last_assistant_message": "Recherchen laufen; danach arbeite ich sie ein.",
             "background_tasks": [{"id": "t1", "type": "subagent", "status": "running"}]}) is not None:
        failed.append("waiting on background work is no announcement")
    if hook({"last_assistant_message": "Recherchen laufen; danach arbeite ich sie ein.", "background_tasks": []}) is None:
        failed.append("without background work the same close is an announcement")
    complete = {
        "'alle' without an extent is found": ("Die Auswertung ist fertig.", "werte alle jobs aus", 1),
        "'vollständig' with an extent passes": ("Fertig.\n\nUmfang: 20 von 20 Jobs, jeder Kampf ganz.",
                                                "vollständig auswerten", 0),
        "an extent in a list item passes": ("Fertig.\n\n- **Umfang:** 5 von 5 Kämpfen", "ALLE ausgewertet?", 0),
        "'allerdings' asks for nothing": ("Fertig.", "allerdings nur der Maschinist", 0),
        "no such word asks for nothing": ("Fertig.", "prüf den Maschinisten", 0),
        "the word in the answer only does not count": ("Alle Jobs sind fertig.", "prüf den Maschinisten", 0),
    }
    failed += [name for name, (msg, asked, n) in complete.items() if len(findings(msg, asked=asked)) != n]
    todo = {
        "TODO asked, a point open, the turn ends: found (A967)": ("Gepusht, alles grün.", "weiter mit der todo", ["X"], 1),
        "TODO asked, nothing open: passes": ("Gepusht, alles grün.", "weiter mit der todo", [], 0),
        "a point open, TODO not asked: passes": ("Gepusht, alles grün.", "prüf den Maschinisten", ["X"], 0),
        "TODO asked, a point open, a question only he can answer: passes": ("Problem, Empfehlung und Begründung oben."
                                                                             "\n\nWelche Seite gilt?", "todo weiter",
                                                                             ["X"], 0),
        "'todoliste' is no request": ("Gepusht.", "die todoliste ist lang", ["X"], 0),
    }
    failed += [name for name, (msg, asked, items, n) in todo.items()
               if len(findings(msg, asked=asked, todo=items)) != n]
    with tempfile.TemporaryDirectory() as tmp:
        sample = Path(tmp) / "TODO.md"
        sample.write_text("## Defekte\n\n- **A** x\n\n## Offene Arbeit\n\n- **B** y\n\n### E\ntext\n\n## Technische Schuld\n\n"
                          "### C\n\n## Warten auf Daten oder Fremde\n\n- **D** z\n", encoding="utf-8")
        if open_todo(sample) != ["A", "B", "E"]:
            failed.append(f"open_todo reads both forms of an entry, a bold point and a heading, under Defekte and Offene Arbeit only: {open_todo(sample)}")
        if open_todo(Path(tmp) / "missing.md") != []:
            failed.append("a missing TODO.md holds nothing open")
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp) / "t.jsonl"
        rows = [
            {"type": "user", "origin": {"kind": "human"}, "message": {"content": "werte alle Jobs aus"}},
            {"type": "user", "message": {"content": [{"type": "tool_result", "content": "alle"}]}},
            {"type": "user", "origin": {"kind": "task-notification"}, "message": {"content": "alle fertig"}},
            {"type": "user", "isMeta": True, "message": {"content": "alle Regeln"}},
            {"type": "user", "isCompactSummary": True, "message": {"content": "alle Jobs"}},
            {"type": "user", "origin": {"kind": "human"}, "message": {"content": [
                {"type": "text", "text": "<system-reminder>alle Regeln</system-reminder>prüf den Maschinisten"}]}},
        ]
        path.write_text("\n".join(json.dumps(r) for r in rows) + "\n", encoding="utf-8")
        if his_last_words(str(path)) != "prüf den Maschinisten":
            failed.append(f"his last words are his own message without reminders: {his_last_words(str(path))!r}")
        path.write_text("\n".join(json.dumps(r) for r in rows[:5]) + "\n", encoding="utf-8")
        if his_last_words(str(path)) != "werte alle Jobs aus":
            failed.append("notifications, tool results, meta and summaries are not his words")
        if hook({"last_assistant_message": "Die Auswertung ist fertig.", "transcript_path": str(path)}) is None:
            failed.append("the hook reads his words from the transcript")
        if his_last_words(None) != "" or his_last_words(str(Path(tmp) / "missing.jsonl")) != "":
            failed.append("no transcript asks for nothing")
    with tempfile.TemporaryDirectory() as tmp:
        base = {"session_id": "t", "scratchpad_dir": tmp}
        hook({**base, "last_assistant_message": "Die Prüfung ist grün."})
        hook({**base, "last_assistant_message": "Als Nächstes prüfe ich das."})
        lines = log_path(base).read_text(encoding="utf-8").splitlines()
        if len(lines) != 2 or not lines[0].endswith("findings=0") or not lines[1].endswith("findings=1"):
            failed.append(f"every run leaves a line in the session's log: {lines}")
    if failed:
        print("self-test FAILED: " + "; ".join(failed))
        return 1
    print(f"self-test ok: {len(cases) + len(complete) + len(todo) + 11} cases - announcement at the end, trailing colon, English, "
          f"code left out, continuation let through, extent when he asks for every element, the parts of a decision, "
          f"no end with an open TODO point he asked to work through")
    return 0


def main(argv):
    if "--self-test" in argv:
        return self_test()
    if "--transcript" in argv:
        for text, found in transcript(option_value(argv, "--transcript")):
            if found:
                print("---\n" + text[-300:].replace("\n", " ") + "\n  => " + " | ".join(f[:90] for f in found))
        return 0
    try:
        data = read_hook_input()
        if data is None:  # run by hand without a hook call
            print(__doc__)
            return 0
        out = hook(data)
    except Exception as ex:  # a broken hook must not hold the turn; exit 1 shows the error without blocking
        print(f"stop_check.py: {type(ex).__name__}: {ex}", file=sys.stderr)
        return 1
    if out:
        print(json.dumps(out, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
