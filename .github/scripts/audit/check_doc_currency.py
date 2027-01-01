#!/usr/bin/env python3
"""Do the documents still describe the tree they stand in? (concept 20, "Aktualität der Dokumente", D2, D3, D5, D6)

A document copies facts of the code: a path, an English text the window or the trace shows, a heading of its own
history. When the code changes, the copy stays and reads well. Four checks, each answerable from the files:

  D2  every repository path a document names exists - `RotationSolver/Basic` outlived the folder by a month;
  D3  a text of the plugin a document quotes, English and of three words or more, reads as it does in the code (a string
      literal or a .resx value, comments left out) - where it does not, the document is what gets corrected; a quote
      from elsewhere stands in doc_quotes_foreign.json with its source. Option labels were renamed by a localisation sync, and
      eight of them stood under their old names in the text he reads; an entry no document quotes any more fails too;
  D5  no concept carries the phrases of its own version history ("bis A123" for an earlier state, "Prüfrunde",
      "erste Fassung", "Ergänzt (A…)", "(in Arbeit, A…)", "stand hier") - a reader of the section alone gets the
      old state; quoted text (German quotation marks, backticks) is exempt, because a rule naming the phrase quotes it;
  D6  the archive: every process heading `### A<n> · title (date)`, numbers without gap and ascending, the
      revocation rows `| C<n> |` likewise - archive.py finds only that form.

Scope: every tracked .md except the archive itself for D2, D3 and D5 (it is history by design), CHANGELOG.md (each
section describes its release), the generated action matrix and 06-fork-audit.md (the closed archive of the first
audit). What none of this checks: whether a sentence describes the behaviour correctly - that stays reading against
the code (concept 20, Gegenthese 3).

Usage: check_doc_currency.py [--strict] [--self-test] [--show FILE]
Exit code 1 with --strict when a check finds something; the report names file and line.
"""

import bisect
import os
import json
import re
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
FOREIGN = Path(__file__).resolve().parent / "doc_quotes_foreign.json"
EXEMPT = ("AUDIT_LOG.md", "CHANGELOG.md", "docs/action-matrix/", "docs/functions/", "docs/rotation-flow/06-fork-audit.md")
CONCEPTS = "docs/rotation-flow/"
CONCEPT_EXEMPT = ("docs/rotation-flow/README.md", "docs/rotation-flow/06-fork-audit.md")

# D2: a path into the repository - a top-level folder of it, then at least one more part. A line reference
# (`File.cs:120`) and a trailing punctuation mark are cut off.
PATH = re.compile(r"(?<![\w./-])((?:RotationSolver(?:\.[A-Za-z]+)?|\.github|\.claude|\.githooks|docs)"
                  r"/[\w.*{},/-]*[\w*}/])")

# D3: an English text in quotes or backticks; outside a German opening quote it starts with a capital letter. A German
# opening quote closed by a straight one counts: 2102 quotes of that form stood unread in the documents of 16.12.2026.
# A quote that stands only in a code comment is foreign here, because the code is read without its comments.
QUOTE = re.compile(r"„([^„“\"\n]{6,200}?)[“\"]|\"([A-Z][^\"\n]{6,200}?)\"|`([A-Z][^`\n]{6,200}?)`")
ENGLISH = re.compile(r"[A-Za-z0-9 ,.'’%()/:;>&+\-?!–…]+")
# A German quote of plain words has no umlaut to give it away. Its words, though, are words of the documents'
# German prose and not of the code's texts; a quote whose words are half or more of that kind is German and skipped.
# A stop-word list let about 40 German quotes through on the tree of 15.12.2026; a test against the code's words alone
# would skip an old option label whose words the code no longer uses.
GERMAN_SHARE = 0.5
# A quote of a German sentence keeps its words out of the prose set, so
# the share above misses it. One German function word that is no English word marks it as German; homographs such as
# "was", "die", "in", "an", "also", "will", "den" and "mit" are left out, so an English text never holds one of these.
GERMAN_WORDS = frozenset("""ich du er wir ihr und oder nicht ist sind der dem des das ein eine einem einen einer eines
    zu zum zur auf dass wenn auch noch nur tu tue mach kein keine keinen sich bei nach aus wie wird werden kann muss
    soll aber schon mal jetzt hier dort dann denn doch oft immer diese dieser dieses von durch statt als""".split())
# Code, not text: an expression, a call, a comparison.
CODE_LIKE = re.compile(r"&&|\|\||->|==|[<>]=?\s*\d|\w\(|\b[A-Za-z]+\.[A-Za-z]+\b|\w\s*[+*/]\s*\w")
# A placeholder of a trace or window text written out in the document: "sold X", "take X - drop Y", "Name +N %", and a
# number the trace printed ("1629 tokens and 0 to come").
PLACEHOLDER = re.compile(r"\b(?:X|Y|N|Name|True|False)\b|\d+(?:[.,]\d+)?")

# D5: the phrases of a document's own history.
CHRONICLE = re.compile(r"\b[Bb]is A\d+\b|\berste[nr]? Fassung\b|Prüfrunde|Ergänzt \(A\d|\(in Arbeit, A\d|"
                       r"\bstand hier\b|\bhieß hier\b|\b[Vv]orher (?:stand|galt|hieß|las|nahm|zählte|prüfte|rechnete)\b")
RANGE_BEFORE = re.compile(r"[AC]\d+\s*$")
QUOTED_SPAN = re.compile(r"„[^„“\"\n]*[“\"]|`[^`\n]*`")

# D3 reads a quote with its paragraph: the documents break their lines at 120 characters, and a quote read line by
# line was never checked when it ran over a break (106 such quotes stood unread on 18.12.2026). A line break inside a
# block joins; a blank line, a heading, a table row, a list item, a block quote and a code fence start a new block, and
# the lines of a fenced block stay apart.
BLOCK_START = re.compile(r"\s*(?:$|#|\||[-*+] |\d+\. |>|```)")

# D6
HEADING = re.compile(r"^### A(\d+) · (.+)$")
DATED = re.compile(r"\([^()]*\d{2}\.\d{2}\.\d{4}[^()]*\)\s*$")
REVOKED = re.compile(r"^\| C(\d+) \|")
CITED = re.compile(r"\bA(\d{3,4})\b")


def tracked(root):
    out = subprocess.run(["git", "-C", str(root), "ls-files"], capture_output=True, text=True, check=True)
    return [f for f in out.stdout.split("\n") if f]


def documents(files):
    return [f for f in files if f.endswith(".md") and not f.startswith(EXEMPT) and f not in EXEMPT]


def wrapped(text):
    """The document with each line break inside a block made a space, and the offset at which each line starts."""
    lines = text.split("\n")
    out, starts, pos, fence = [], [], 0, False
    for i, line in enumerate(lines):
        opens = line.lstrip().startswith("```")
        if i:
            before = lines[i - 1]
            join = not fence and not opens and before.strip() and not BLOCK_START.match(line) \
                and not before.lstrip().startswith(("#", "|", "```"))
            out.append(" " if join else "\n")
            pos += 1
        if opens:
            fence = not fence
        starts.append(pos)
        out.append(line)
        pos += len(line)
    return "".join(out), starts


def norm(text):
    return re.sub(r"\s+", " ", text).strip()


def string_literals(text, holes=None):
    """The string literals of C# source, comments skipped: a comment quoting a concept's German heading is no text of
    the code, and reading it as one made German words look like the code's own (measured 15.12.2026). Literals joined
    by a bare "+" are one text of the program and are read as one: a tooltip split over two source lines stood as "not
    in the code" when quoted across the join (18.12.2026). A "+" with anything else between keeps them apart."""
    out, i, n = [], 0, len(text)
    last, last_end = -1, -1
    while i < n:
        c = text[i]
        if text.startswith("//", i):
            i = text.find("\n", i)
            i = n if i < 0 else i
        elif text.startswith("/*", i):
            i = text.find("*/", i + 2)
            i = n if i < 0 else i + 2
        elif c == "'":
            j = i + 1
            while j < n and text[j] != "'":
                j += 2 if text[j] == "\\" else 1
            i = j + 1
        elif c == '"' or (c in "@$" and text[i + 1:i + 3] in ('"', '@"', '$"') or text[i + 1:i + 2] == '"'):
            joined = last >= 0 and re.fullmatch(r"\s*\+\s*", text[last_end:i]) is not None
            i = literal(text, i, out, holes)
            if joined:
                out[last] += out.pop()
            else:
                last = len(out) - 1
            last_end = i
        else:
            i += 1
    return out


def literal(text, i, out, holes=None):
    """Reads the literal that opens at i into out and returns the index after it. An interpolation hole is kept as
    "{}" and the literals inside it are read as literals of their own: a trace text chosen in a hole
    (`$"at you{(x ? " (known only as a cast)" : "")}"`) is text of the code, and the operators between such literals
    are not (18.12.2026: four trace texts of this form stood as "not in the code"). With holes given, a hole is kept as
a numbered mark instead, and holes records what may stand in it (Composer)."""
    n = len(text)
    start = text.index('"', i)
    verbatim = "@" in text[i:start]
    interpolated = "$" in text[i:start]
    j, buf = start + 1, []
    while j < n:
        if verbatim and text.startswith('""', j):
            buf.append('"')
            j += 2
        elif not verbatim and text[j] == "\\":
            buf.append(text[j:j + 2])
            j += 2
        elif interpolated and text[j:j + 2] in ("{{", "}}"):
            buf.append(text[j])
            j += 2
        elif interpolated and text[j] == "{":
            depth, j, opened, first = 1, j + 1, j, len(out)
            while j < n and depth:
                if text[j] == '"' or text[j:j + 2] in ('@"', '$"') or text[j:j + 3] in ('$@"', '@$"'):
                    j = literal(text, j, out, holes)
                elif text[j] == "'":
                    k = j + 1
                    while k < n and text[k] != "'":
                        k += 2 if text[k] == "\\" else 1
                    j = k + 1
                else:
                    depth += {"{": 1, "}": -1}.get(text[j], 0)
                    j += 1
            if holes is None:
                buf.append("{}")
            else:
                source = text[opened:j]
                holes.append((out[first:], "string.Empty" in source or '""' in source, ":P" in source))
                buf.append(f"\x01{len(holes) - 1}\x02")
        elif text[j] == '"' or (not verbatim and text[j] == "\n"):
            break
        else:
            buf.append(text[j])
            j += 1
    out.append("".join(buf))
    return j + 1


def code_text(root, files):
    """Every string literal of the C# code and every .resx value, one per line; an interpolation hole is a NUL."""
    pieces = []
    for f in files:
        if f.endswith(".cs") and f.startswith("RotationSolver"):
            text = (root / f).read_text(encoding="utf-8", errors="replace")
            for literal in string_literals(text):
                pieces.append(re.sub(r"\{[^{}]*\}", "\x00", literal.replace('\\"', '"').replace("\\n", " ")))
        elif f.startswith((".github/", ".githooks/")) and f.endswith((".py", ".yaml", ".yml")) or \
                f.startswith(".githooks/") and "." not in Path(f).name:
            # The checks' own messages and the workflow steps a document quotes; read whole, not as literals.
            pieces += (root / f).read_text(encoding="utf-8", errors="replace").split("\n")
        elif f.endswith(".resx"):
            text = (root / f).read_text(encoding="utf-8", errors="replace")
            # A value of the generated tables holds the effect text as XML doc lines ("/// &lt;para&gt;…&lt;/para&gt;");
            # its sentences are read as one text, so a quote of two of them stands as the game writes it.
            for value in re.findall(r"<value>(.*?)</value>", text, re.S):
                value = re.sub(r"&lt;/?para&gt;|^\s*///", " ", value, flags=re.M)
                pieces.append(value.replace("&lt;", "<").replace("&gt;", ">").replace("&amp;", "&"))
    return "\n".join(norm(p) for p in pieces)


HOLE = re.compile(r"\x01(\d+)\x02")


def code_segments(root, files):
    """The C# texts that have holes, as the program can fill them, one variant per choice: a hole that holds literals
    (`{(joined ? "at least " : "")}`) is one of them, or empty where an alternative is empty; any other hole is a
    value, kept as a NUL. A trace line is built that way, and a quote of it as the plugin writes it stood in no single
    literal (24 quotes of that kind on 19.12.2026). A format P0 or P1 adds "%" to its value."""
    out = []
    for f in files:
        if not (f.endswith(".cs") and f.startswith("RotationSolver") and not f.endswith(".g.cs")):
            continue
        holes = []
        for text in string_literals((root / f).read_text(encoding="utf-8", errors="replace"), holes):
            if HOLE.search(text):
                out += expand(text.replace('\\"', '"').replace("\\n", " "), holes, 0)
    return out


def expand(text, holes, depth):
    """The variants of a text with marked holes; past 64 variants or a nesting of three the rest stay values."""
    m = HOLE.search(text)
    if not m:
        return [re.sub(r"\{[^{}]*\}", "\x00", text)]
    inner, empty, percent = holes[int(m.group(1))]
    fills = list(inner) + ([""] if empty else []) if inner and depth < 3 else ["\x00%" if percent else "\x00"]
    out = []
    for fill in fills:
        for variant in expand(text[:m.start()] + fill + text[m.end():], holes, depth + 1):
            out.append(variant)
            if len(out) >= 64:
                return out
    return out


class Composer:
    """Whether a quote part stands in a text the code composes in one literal (code_segments): its holes filled as the
    code fills them, and a value hole by one value: a word or number without a space or a colon, the "%" of P0. A word changed
    beside a hole, a text glued where the code has no hole, a hole of literals filled by another word, and two literals
    stitched together stay not found."""
    VALUE = re.compile(r"[A-Za-z0-9][\w.'’/+-]*%?|%")

    def __init__(self, variants):
        self.variants = [(v, [re.sub(r"\s+", " ", c) for c in v.split("\x00")]) for v in variants]

    def found(self, part):
        lead = part.split()[:2]
        for text, chunks in self.variants:
            if any(w in text for w in lead) and self.fits(part, chunks):
                return True
        return False

    def fits(self, part, chunks):
        if any(part in chunk for chunk in chunks):
            return True
        n = len(part)
        for k, chunk in enumerate(chunks):
            # The part begins in chunk k, or in the value before it.
            for i in range(1, min(len(chunk), n) + 1):
                if chunk.endswith(part[:i]) and self.follows(part, i, chunks, k + 1, bool(re.search(r"[A-Za-z]", part[:i]))):
                    return True
            if k and self.follows(part, 0, chunks, k, False, value_first=True):
                return True
        return False

    def follows(self, part, i, chunks, k, has_text, value_first=False):
        """Whether part[i:] is a value, then chunk k, a value, chunk k + 1 ... - ending anywhere."""
        n = len(part)
        if i == n:
            return has_text
        if k >= len(chunks):
            return False
        for j in range(i + 1, n + 1):
            value = part[i:j]
            if " " in value:
                break
            if not self.VALUE.fullmatch(value):
                continue
            if j == n:
                return has_text
            rest, chunk = part[j:], chunks[k]
            text = has_text or bool(re.search(r"[A-Za-z]", chunk[:len(rest)]))
            if len(rest) <= len(chunk):
                if chunk.startswith(rest) and text:
                    return True
            elif rest.startswith(chunk) and self.follows(part, j + len(chunk), chunks, k + 1, text):
                return True
        return False


def path_exists(root, path, files):
    path = path.rstrip("/.,;:")
    path = re.sub(r":\d+(?:[-–]\d+)?$", "", path)
    if any(c in path for c in "*{"):
        pattern = re.compile("^" + re.escape(path).replace(r"\*\*", ".*").replace(r"\*", "[^/]*")
                             .replace(r"\{", "(?:").replace(r"\}", ")").replace(",", "|") + "(/|$)")
        return any(pattern.match(f) for f in files)
    return (root / path).exists()


def words(text):
    return re.findall(r"[a-z]+", text.lower())


def english_quotes(text, german):
    """Each English quote of the text with the offset it starts at."""
    for m in QUOTE.finditer(text):
        q = norm(m.group(1) or m.group(2) or m.group(3))
        if len(q.split()) < 3 or not ENGLISH.fullmatch(q) or CODE_LIKE.search(q):
            continue
        ws = words(q)
        if not ws or sum(w in german for w in ws) >= GERMAN_SHARE * len(ws) or GERMAN_WORDS.intersection(ws):
            continue
        yield m.start(), q


def quote_found(quote, blob, composer=None):
    """A quote may leave out parts with an ellipsis, and write a placeholder of the text as X, Y, N or Name; each part
    must stand in the code, a placeholder standing for any text, or in a text the code composes (Composer)."""
    parts = [p.strip(" .") for p in re.split(r"\s*(?:…|\.\.\.)\s*", quote)]
    for part in (p for p in parts if p):
        if PLACEHOLDER.search(part):
            pattern = r"[^\n]{0,40}?".join(re.escape(x.strip()) for x in PLACEHOLDER.split(part))
            if not re.search(pattern, blob):
                return False
        elif part not in blob and not (composer and composer.found(part)):
            return False
    return True


def check(root):
    files = tracked(root)
    docs = documents(files)
    blob = code_text(root, files)
    composer = Composer(code_segments(root, files))
    # The words of the hand-written C# texts only: generated tables carry game names, the scripts German messages.
    english = set(words(code_text(root, [f for f in files if f.endswith(".cs") and not f.endswith(".g.cs")])))
    texts = {doc: (root / doc).read_text(encoding="utf-8") for doc in docs}
    prose = set()
    for text in texts.values():
        # The quotes are cut from the joined paragraphs, so the words of a quote over a line break stay out of the prose.
        prose |= set(re.findall(r"[a-zäöüß]+", re.sub(r"„[^„“\"\n]*[“\"]|`[^`\n]*`|\"[^\"\n]*\"", " ",
                                                      wrapped(text)[0]).lower()))
    german = prose - english
    # A quote that is a heading or a bold paragraph title of a document refers to that section ("Score mit Risiko");
    # it is no text of the code.
    # A TODO heading ends in its marker (" · N", " · N, U"); a reference names the title without it.
    titles = set()
    for text in texts.values():
        titles |= {re.sub(r"\s+·\s+[A-Z](?:,\s*[A-Z])*$", "", norm(t))
                   for t in re.findall(r"^#+\s+(.+?)\s*$", text, re.M)}
        titles |= {norm(t).rstrip(".:") for t in re.findall(r"\*\*([^*\n]+)\*\*", text)}
    try:
        foreign = json.loads(FOREIGN.read_text(encoding="utf-8")) if root == ROOT else {}
    except (OSError, ValueError):
        foreign = {}
    if root != ROOT:
        foreign = json.loads((root / "foreign.json").read_text(encoding="utf-8"))
    found = {"D2": [], "D3": [], "D5": [], "D6": []}
    quoted_foreign = set()
    for doc in docs:
        joined, starts = wrapped(texts[doc])
        # A listed text counts as quoted however its words are classed: a game name in the prose makes its words German.
        quoted_foreign |= {q for m in QUOTE.finditer(joined)
                           if (q := norm(m.group(1) or m.group(2) or m.group(3))) in foreign}
        for start, q in english_quotes(joined, german):
            if q in titles or q.rstrip(".:") in titles:
                continue
            if q not in foreign and not quote_found(q, blob, composer):
                found["D3"].append(f"{doc}:{bisect.bisect_right(starts, start)}: quote not in the code: {q}")
        concept = doc.startswith(CONCEPTS) and doc not in CONCEPT_EXEMPT
        for number, line in enumerate(texts[doc].split("\n"), 1):
            for m in PATH.finditer(line):
                if not path_exists(root, m.group(1), files):
                    found["D2"].append(f"{doc}:{number}: path `{m.group(1)}` does not exist")
            if concept:
                bare = QUOTED_SPAN.sub("", line)
                for m in CHRONICLE.finditer(bare):
                    if m.group(0).lower().startswith("bis a") and RANGE_BEFORE.search(bare[:m.start()]):
                        continue
                    found["D5"].append(f"{doc}:{number}: version history: {m.group(0)}")
    for q in sorted(set(foreign) - quoted_foreign):
        found["D3"].append(f"doc_quotes_foreign.json: no document quotes \"{q}\" any more - remove the entry")
    archive = root / "AUDIT_LOG.md"
    if archive.is_file():
        last_a = last_c = 0
        for number, line in enumerate(archive.read_text(encoding="utf-8").split("\n"), 1):
            m = HEADING.match(line)
            if m:
                n = int(m.group(1))
                if n != last_a + 1:
                    found["D6"].append(f"AUDIT_LOG.md:{number}: A{n} follows A{last_a}")
                if not DATED.search(m.group(2)):
                    found["D6"].append(f"AUDIT_LOG.md:{number}: A{n} has no date in parentheses at the end")
                last_a = n
            m = REVOKED.match(line)
            if m:
                n = int(m.group(1))
                if n != last_c + 1:
                    found["D6"].append(f"AUDIT_LOG.md:{number}: C{n} follows C{last_c}")
                last_c = n
        # An entry written without its heading leaves no gap between headings, but the documents cite its number; one
        # finding per document, at the first such line.
        for doc in docs:
            for number, line in enumerate(texts[doc].split("\n"), 1):
                beyond = [int(n) for n in CITED.findall(line) if int(n) > last_a]
                if beyond:
                    found["D6"].append(f"{doc}:{number}: A{beyond[0]} is cited, the archive's last heading is A{last_a}")
                    break
    return found


def self_test():
    # A986: a self-test that builds repositories finds them from its paths, never through a hook's GIT_DIR.
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import gitenv
    gitenv.scrub()
    failed = []
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        subprocess.run(["git", "init", "-q", str(root)], check=True)
        (root / "RotationSolver" / "Engine").mkdir(parents=True)
        (root / "RotationSolver" / "Engine" / "Opt.cs").write_text(
            '// concept 01, "Was gilt beim Anfreunden"\n'
            'class C { string a = "Check where movement actions land"; string b = $"not now - {x} turns with you"; string c = $"take {i} - drop {j} when asked"; }\n'
            'class D { string d = $"tankbuster coming at you{(x ? " (known only as a cast at you, nothing else held)" : string.Empty)}:"; }\n'
            'class E { string e = "Before a measured hit your shield goes. A first " +\n  "seen marker gets nothing at all."; '
            'string f = "The left half of a text " + x + "and its right half after a value"; }\n'
            'class F { string g = $"fight ended after {(joined ? "at least " : string.Empty)}{secs:F0} s"; '
            'string h = $"heal held: {Name} waits for the fight"; '
            'string k = $"help held: takes {share:P0} of max HP" + $" and leaves {left:P0}, above the line"; '
            'string m = "crew note: " + Why; string n = "Level is not offered here"; '
            'string o = $"fight {b} {(p ? "is" : "is not")} a planned fight"; }\n',
            encoding="utf-8")
        (root / "docs" / "rotation-flow").mkdir(parents=True)
        (root / "docs" / "rotation-flow" / "01-x.md").write_text(
            "# 01\n\n"
            "Die Datei `RotationSolver/Engine/Opt.cs:12` liest „Check where movement actions land“.\n"   # 3 clean
            "Der Ordner `RotationSolver/Basic` trägt sie.\n"                                              # 4 D2
            "Die Option „Use BMR integration to verify safety“ prüft das.\n"                             # 5 D3
            "Die Spur schreibt „not now - … turns with you“ und BossMod „Remove extra animation lock delay“.\n"  # 6 clean
            "Bis A592 galt der alte Weg. A85 bis A104 tragen ein Datum.\n"                                # 7 D5 once
            "Die Regel nennt „Bis A123“ als Beispiel; Die erste Fassung war kürzer.\n"                    # 8 D5 once
            "Eine deutsche Wendung „Die Regel gilt für alle Fälle“ und „Vorlagen an ihn“ sind kein Code.\n"  # 9 clean
            "Vorlagen gehen an ihn, gebündelt; der Abschnitt „Score with the risk“ gilt.\n"  # 10 clean: a title
            "## Score with the risk\n"
            "Der Ausdruck `X.EnoughLevel && X.CanUse` und die Spur „take X - drop Y when asked“ passen.\n"  # 12 clean
            "Die Spur „take X - drop Y when the game asks“ steht nicht im Code.\n"                        # 13 D3
            "Die Spur „take 1629 - drop 0,5 when asked“ hat Zahlen.\n"                                     # 14 clean
            "Seine Worte „mach das jetzt wie immer“ und „ein Co-Tank in Gefahr“ sind deutsch.\n"           # 15 clean
            "Die Option „It was never ready for use“ fehlt im Code.\n"                                     # 16 D3
            "Die Option „Check where movement actions land\" und „Use the old pull timer\" mit geradem Ende.\n"  # 17 D3 once
            "Seine Worte „keine Rast nötig\" bleiben deutsch.\n"                                           # 18 clean
            "Die Notiz „Augenblickswert statt Verlauf“ und „diese Phase aufgeben“ sind deutsch.\n"         # 19 clean
            "Die Option „Stop the station timer by distance“ fehlt im Code.\n"                            # 20 D3
            "Offen: TODO, „Take movement actions when asked“.\n"                                                  # 21 clean: TODO title
            "Die Spur „Take movement actions when not asked“ fehlt.\n"                               # 22 D3
            "Die Option „Use the old\npull timer“ steht über einem Umbruch.\n"                            # 23 D3, 24
            "Die Option „Check where movement\n  actions land“ steht im Code.\n"                           # 25 clean, 26
            "```\nx = „Alpha beta gamma\ndelta epsilon“\n```\n"                                          # 27-30 clean: fence
            "- Punkt „Kappa lambda omicron\n- sigma upsilon“\n"                                          # 31-32 clean: items
            "\nDie Spur „(known only as a cast at you, nothing else held)“ steht in einer Lücke.\n"        # 34 clean: hole
            "Die Spur „tankbuster coming for you (known only as a cast at you, nothing else held)“ klebt.\n"  # 35 D3
            "Der Wirktext „Enters the trance and summons the wyrm. The wyrm will strike on its own“ hält.\n"  # 36 clean
            "Der Wirktext „Enters the trance and summons a wyrm“ steht so nicht da.\n"                     # 37 D3
            "Seine Vorgabe „als experimentelles feature einbauen“ ist deutsch.\n"              # 38 clean
            "Der Tooltip „A first seen marker gets nothing at all“ läuft über ein Plus.\n"          # 39 clean: joined
            "Die Spur „The left half of a text and its right half“ hat einen Wert dazwischen.\n"   # 40 D3
            "Die Spur „tankbuster coming at you (known only as a cast at you, nothing else held):“ steht so.\n"  # 41 clean
            "Die Spur „fight ended after at least … s“ und „heal held: Refugium waits for the fight“ stehen so.\n"  # 42 clean
            "Die Spur „fight ended after at most … s“ steht so nicht da.\n"                            # 43 D3
            "Die Spur „heal held: Big Refugium waits for the fight“ hat zwei Wörter in der Lücke.\n"     # 44 D3
            "Die Spur „help held: takes …% of max HP and leaves …%“ steht so.\n"                      # 45 clean
            "Die Spur „help held: takes …% of max HP and keeps …%“ steht so nicht da.\n"              # 46 D3
            "Die Spur „crew note: Level is not offered here“ fügt zwei Literale zusammen.\n"           # 47 D3
            "Die Spur „fight … is not a planned fight“ steht so, „fight … was a planned fight“ nicht.\n"  # 48 D3
            "Die Option „Check where … actions fly“ hat ein Auslassungszeichen und ist veraltet.\n",      # 49 D3
            encoding="utf-8")
        (root / "docs" / "rotation-flow" / "06-fork-audit.md").write_text("Bis A12 galt.\n`docs/gone/x.md`\n",
                                                                         encoding="utf-8")
        (root / "foreign.json").write_text(json.dumps({"Remove extra animation lock delay": "BossModReborn",
                                                       "mach das jetzt wie immer": "listed, its words stand in the prose",
                                                       "An entry nobody quotes any more": "BossModReborn"}),
                                           encoding="utf-8")
        (root / "RotationSolver" / "Engine" / "Ids.resx").write_text(
            "<root><data name=\"A\"><value>/// &lt;para&gt;Enters the trance and summons the wyrm.&lt;/para&gt;\n"
            "/// &lt;para&gt;The wyrm will strike on its own.&lt;/para&gt;</value></data></root>\n", encoding="utf-8")
        (root / "TODO.md").write_text("# TODO\n\n### Take movement actions when asked · N, U\n\nBuilt (A101).\n", encoding="utf-8")
        (root / "AUDIT_LOG.md").write_text("### A1 · Erster (01.01.2026)\n### A3 · Dritter\n| C1 | x |\n| C3 | y |\n",
                                           encoding="utf-8")
        subprocess.run(["git", "-C", str(root), "add", "-A"], check=True)
        found = check(root)
        lines = {k: sorted(int(x.split(":")[1]) for x in v if x.startswith("docs/")) for k, v in found.items()}
        cases = {
            "an existing path with a line reference passes, a gone folder is found": lines["D2"] == [4],
            "an old option label is found; a literal, a quote with an ellipsis over an interpolation, a listed "
            "foreign text, German quotes (also word for word, with a function word), a section title, a code expression and a "
            "placeholder text pass; an English text with the homograph 'was' is still found; a German opening quote closed "
            "by a straight one is read like the typographic pair; 'statt' and 'diese' mark German, an English word "
            "that contains them does not; a TODO title without its marker passes, a longer text is still found; a quote over a "
            "line break is read with its paragraph and named at its first line, the lines of a code fence and two list "
            "items are not joined; a literal inside an interpolation hole passes, glued to the text around the hole it is "
            "found where a word beside it changed, and passes glued as the code writes it; two paragraphs of an effect text read "
            "as one, a changed one is found; 'als' marks German; literals joined by a bare '+' read as one text, a value "
            "between two literals keeps them apart; a text composed in one literal passes with a hole of literals filled "
            "by one of them, a value hole by one word and a P0 hole by '%', while a changed word beside a hole, two words "
            "in a value hole, another word in a hole of literals and two literals glued through a variable are found; an "
            "old text with an ellipsis is found":
                lines["D3"] == [5, 13, 16, 17, 20, 22, 23, 35, 37, 40, 43, 44, 46, 47, 48, 49],
            "an entry no document quotes any more is found":
                any("An entry nobody quotes" in x for x in found["D3"]),
            "a listed text whose words the prose uses counts as quoted":
                not any("mach das jetzt" in x for x in found["D3"]),
            "'Bis A592' and 'erste Fassung' are found; a range 'A85 bis A104' and a quoted example are not":
                lines["D5"] == [7, 8],
            "the closed archive document 06 is exempt": not any("06-fork-audit" in x for v in found.values() for x in v),
            "an archive gap, an undated heading, a revocation gap and a cited number without a heading are found":
                len(found["D6"]) == 5 and any(x.startswith("TODO.md:5: A101 is cited") for x in found["D6"]) and any("A3 follows A1" in x for x in found["D6"])
                and any("no date" in x for x in found["D6"]) and any("C3 follows C1" in x for x in found["D6"]),
        }
        failed = [name for name, ok in cases.items() if not ok]
        if failed:
            print(json.dumps(found, indent=1))
    if failed:
        print("self-test FAILED: " + "; ".join(failed))
        return 1
    print(f"self-test ok: {len(cases)} cases - gone paths, renamed quotes, unused list entries, version history "
          "and archive form found; line references, ellipses, foreign texts, German quotes and ranges pass")
    return 0


def main(argv):
    if "--self-test" in argv:
        return self_test()
    found = check(ROOT)
    show = argv[argv.index("--show") + 1] if "--show" in argv else None
    total = 0
    for key, items in found.items():
        total += len(items)
        print(f"{key}: {len(items)}")
        for item in items:
            if show is None or item.startswith(show):
                print("  " + item)
    if total and "--strict" in argv:
        return 1
    print("documents agree with the tree" if not total else f"{total} finding(s)")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
