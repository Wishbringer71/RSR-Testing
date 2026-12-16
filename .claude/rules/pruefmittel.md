---
paths:
  - ".github/**"
  - ".githooks/**"
---

# Prüfmittel

Lädt mit dem ersten Zugriff auf eine Datei unter `.github/` oder `.githooks/`. Gilt für Prüfskripte, Modelle und die CI.

- Prüfskripte liegen versioniert im Repository, laufen beim nächsten Mal wieder und tragen einen Selbsttest gegen konstruierte Defekte — sonst ist ein stiller Nullbefund nicht von einem sauberen Baum zu unterscheiden. Der Selbsttest deckt beide Seiten, den Defekt und die richtige Form; jede Lockerung gegen Fehlalarme bringt ihren gefährlichen Zwilling mit, der weiter anschlagen muss (Fall: `check_status_list.py` lässt Upstreams Zeilen gezählt zu; sein Selbsttest prüft, dass eine zweite Stelle in derselben Datei und eine gleichnamige Nachbardatei nicht mit durchgehen, A854, A864). Ein Modell, das keinen Code liest, läuft in der CI nur, wenn sich sein Skript ändert; jeder andere Lauf sagt nichts Neues und kostete Minuten (A323).
- Ein Prüfskript, das eine Klasse prüft, liest sie samt Teildateien (`classfile.read`), nicht die eine Datei. Grund: Wandert ein Member in `Name.Thema.cs`, prüft es sonst still weniger und bleibt grün – der Matrix-Generator hätte Addle beim Beschwörer als ungenutzt geführt (A746).
- Keine Umgehung einer Prüfung: kein `--no-verify`, kein Abschalten, Überspringen oder Lockern, um grün zu werden; ein Selbsttest wird nie geschwächt, ein falscher Fall ist ein Befund mit Grund im Archiv. Einen Test, der fehlerhaft ist oder das Falsche misst, berichtige ich selbst im selben Zug, ohne ihn vorzulegen: Er misst danach das Richtige, mindestens so streng, und schlägt am Defekt an, gegen den er schützt; ein Regressionsfall belegt das (seine Präzisierung, 16.12.2026: „wenn ein test aber fehlerhaft ist, oder nicht das richtige misst und somit nicht zu gebrauchen ist, dann muss er doch wohl änderbar sein“). Verboten bleibt, einen Test zu vereinfachen oder zu verfälschen, um ein Ergebnis zu erreichen – daraus entstand das Verbot unter „Flawed tests“ der REGEL. Fall: Der Selbsttest von `lsp_query.py` verlangte nach der Zusammenlegung der Projekte Verweise in zwei Projekten, und ich gab ihn ihm als seine Sache (A1082). Eine Prüfung, die zu Unrecht sperrt, ist ein Befund, keine Hürde (Fall: der Pre-Push-Hook sperrte Upstream-Autoren; behoben mit Regressionsfall statt mit `--no-verify`, A853). Meine Hilfsmittel stehen nicht zur Abstimmung (CLAUDE.md, „Vorlagen an ihn“).
- Vor einer Änderung lasse ich die Prüfung einmal am Ausgangsstand laufen, sonst wird ein vorbestehender Fehlschlag der Änderung zugeschrieben; ein Regressionsfall schlägt am Stand vor der Behebung fehl, sonst prüft er sie nicht (Fall: `check_status_list.py` meldet am Stand 00938dcd3 die Stellen und am behobenen keine, A854).
- Kommentare und Docstrings der Skripte, Hooks und Workflows folgen `code.md`, „Kommentare“: was der Code bewirkt und warum, keine Zuschreibung an eine Person; `check_code_comments.py` prüft sie hier wie im C#-Code.
