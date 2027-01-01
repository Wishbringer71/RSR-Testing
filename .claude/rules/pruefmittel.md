---
paths:
  - ".github/**"
  - ".githooks/**"
---

# Prüfmittel

Lädt mit dem ersten Zugriff auf eine Datei unter `.github/` oder `.githooks/`. Gilt für Prüfskripte, Modelle und die CI.

- Prüfskripte liegen versioniert im Repository, laufen beim nächsten Mal wieder und tragen einen Selbsttest gegen konstruierte Defekte — sonst ist ein stiller Nullbefund nicht von einem sauberen Baum zu unterscheiden. Der Selbsttest deckt beide Seiten, den Defekt und die richtige Form; jede Lockerung gegen Fehlalarme bringt ihren gefährlichen Zwilling mit, der weiter anschlagen muss. Ein Modell, das keinen Code des Plugins liest, läuft in der CI nur, wenn sich sein Code oder ein lokal importiertes Modul ändert, Kommentare und Docstrings ausgenommen (Konzept 24, „Kosten der CI“, Option 8); jeder andere Lauf sagt nichts Neues und kostet Minuten.
- Ein Prüfskript, das eine Klasse prüft, liest sie samt Teildateien (`classfile.read`), nicht die eine Datei. Grund: Wandert ein Member in `Name.Thema.cs`, prüft es sonst still weniger und bleibt grün.
- Keine Umgehung einer Prüfung: kein `--no-verify` (beim Push sperrt es die Deny-Regel in `.claude/settings.json`, nicht in einem Skript oder über `bash -c`), kein Abschalten, Überspringen oder Lockern, um grün zu werden; ein Selbsttest wird nie geschwächt, ein falscher Fall ist ein Befund mit Grund im Archiv. Einen Test, der fehlerhaft ist oder das Falsche misst, berichtige ich selbst, ohne ihn vorzulegen – im laufenden Auftrag sofort, nach einer bloßen Frage oder Aussage von ihm als Defekt im TODO (REGEL „Input“): Er misst danach das Richtige, mindestens so streng, und schlägt am Defekt an, gegen den er schützt; ein Regressionsfall belegt das (seine Präzisierung). Verboten bleibt, einen Test zu vereinfachen oder zu verfälschen, um ein Ergebnis zu erreichen – daraus entstand das Verbot unter „Flawed tests“ der REGEL. Eine Prüfung, die zu Unrecht sperrt, ist ein Befund, keine Hürde: berichtigen mit Regressionsfall. Meine Hilfsmittel stehen nicht zur Abstimmung (CLAUDE.md, „Vorlagen an ihn“).
- Vor einer Änderung lasse ich die Prüfung einmal am Ausgangsstand laufen, sonst wird ein vorbestehender Fehlschlag der Änderung zugeschrieben; ein Regressionsfall schlägt am Stand vor der Behebung fehl, sonst prüft er sie nicht.
- Kommentare und Docstrings der Skripte, Hooks und Workflows folgen `code.md`, „Kommentare“: was der Code bewirkt und warum, keine Zuschreibung an eine Person; `check_code_comments.py` prüft sie hier wie im C#-Code.
