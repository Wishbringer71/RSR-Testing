# 13 · Schadenspotential der Flächenaktionen

**Leitfrage:** Wie hart schlägt eine angekündigte Flächenaktion – oder ein Tankbuster –, wen erreicht sie, woher weiß
der Baum das, wer zeigt sie dem Spieler, und wie bleiben gelernte Werte über Spielversionen gültig?

## Antwort

**Eine Liste gegnerischer Flächenaktionen, die nur „drin oder nicht drin" kennt, ist zu grob.** Eine Aktion, die zwei Prozent der Gesundheit nimmt, löste dieselbe Gruppenminderung aus wie
eine, die sechzig nimmt. Verbraucht wird dabei nicht der Schild, sondern die **Abklingzeit**: Eine auf
eine Bagatelle gelegte Reflexion fehlt beim nächsten großen Einschlag.

**Warum diese Liste überhaupt geführt wird — seine Begründung, wörtlich:** „bossmod liefert nicht für
jeden boss werte, sondern nur für unterstützte module. und da ist der abdeckungsgrad in bossmod auch
unterschiedlich. sich auf bossmod zu 100% zu verlassen ist fahrlässig. […] daher die eigene liste mit
dem aoe-schadensausmaß.“

**Die eigene Messung ist damit kein Zusatz zu BossModReborn, sondern die Grundlage**, auf die zurückzufallen ist, wo das
fremde Plugin nichts weiß — und sie beantwortet eine Frage, die BMR überhaupt nicht stellt: **wie hart** der nächste
Treffer ist. BMR nennt Zeitpunkt, Art und Getroffene, nicht die Größe des Treffers. Was daraus für die proaktive Ebene
folgt, steht in Konzept 08, „Die proaktive Schicht hängt fast vollständig an BossModReborn“.

**Vorgabe des Auftraggebers:** Das Schadenspotential jeder eingehenden Flächenaktion ist zu prüfen und
**mitzuspeichern**. Was unterhalb eines geringen Schildes liegt, ist keine große Fläche, sondern eine geringe, die nur
bei Gruppenmitgliedern mit wenig Gesundheit etwas auslöst; was oberhalb eines großen Schildes liegt, ist eine große.
Weil der beobachtete Wert durch Minderung und Schild schwankt, wird über weitere Durchläufe neu bewertet. Bestehende
Einträge ohne Potential sollen nachträglich bewertet werden können, **ohne** dabei als gering zu gelten, weil sie mehr
Schaden verursachen können (sein Nachtrag). Gemessen am 17.09.2026: Der ausgelieferte Bestand führte **850 Einträge**
(A96); als gering behandelt, bekäme eine gesunde Gruppe vor keinem davon mehr eine Gruppenminderung, nur noch
Mitglieder, die der Treffer unter die Heilschwelle drückt (zweite Stufe).

**Drei Entscheidungen tragen die Umsetzung.**

1. **„Unbewertet" ist eine eigene Kategorie und verhält sich wie ohne Bewertung.** Eine Aktion tritt erst in
   die neue Rechnung ein, wenn ein Einschlag gemessen wurde. Damit ist der Umstieg verhaltensneutral,
   und es braucht keinen Stichtag. Der Auftraggeber hat dieselbe Bauform unabhängig vorgeschlagen —
   „einträge ohne potential wie bisher behandeln und nur einträge mit potential nach neuer struktur".
2. **„Gering" und „groß" werden nicht gespeichert, sondern beim Verbrauch gerechnet.** Abgelegt ist
   allein der gemessene Anteil; ob er gering oder groß ist, hängt am Puffer dessen, der getroffen
   wird. Dieselbe Aktion ist damit für den vollen Tank belanglos und für den angeschlagenen Magier
   nicht — was eine gespeicherte Kategorie nie ausdrücken könnte —, und die Einordnung kann nicht
   veralten.
3. **Gemessen und gerechnet wird im Spiel, nicht hier.** Der Anteil entsteht aus beobachteten
   Treffern, wird zur Laufzeit gegen den Puffer verrechnet und wirkt sofort. Die Ablage ist deshalb
   kein Beiwerk, sondern der Baustein: Sie allein trägt eine Messung über das Ende einer Sitzung, und
   ohne sie begänne jeder Start bei null.

**Die Rechnung, die alles ersetzt, was sonst gesetzt werden müsste:**

> **Erwarteter Anteil** (`DataCenter.AreaShareNow`, A441): der gespeicherte ungeminderte Anteil mal dem, was die
> Minderung durchlässt, die beim Einschlag noch steht – auf dem Wirker und auf dem Mitglied, das sie am wenigsten
> schützt, gleich wer sie legte –, umgerechnet auf seine maximalen LP samt Erhöhung.
>
> **Erste Stufe:** Der erwartete Anteil abzüglich der Barriere, die beim Einschlag noch steht, je Mitglied. Liegt der
> höchste Rest bei **0,25 oder darüber**, ist die Fläche groß, und es wird gemindert — ohne Blick auf die Gesundheit der
> Gruppe. Der Wert ist die Deckung von The Blackest Night aus ihrem eigenen Wirktext, also ein großer Schild
> (Herleitung: „Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“).
>
> *Barriere in der ersten Stufe* (A1376): Sie fängt denselben Treffer ab, den die Minderung verkleinern soll.
> - *Im Kampf:* Raidwide mit 30 %, Galvanize und Divine Veil liegen auf allen mit 20 %: Es bleiben 10 %, niemand fällt
>   unter die Heilschwelle, Reflexion und Heart of Light bleiben für den nächsten. Fehlt einem Mitglied der Schild,
>   zählt sein Rest von 30 %, und es wird gemindert.
> - *Wann sie zählt:* nur, wenn jeder bekannte Schildstatus des Mitglieds den letzten Treffer überdauert. Das Spiel nennt
>   nur die Summe, nicht den Teil je Status.
> - *Vortreffer:* Verbraucht ein früherer Treffer den Schild, rechnet die nächste Abfrage ohne ihn, denn sie läuft in jedem
>   Bild. Fällt der Vortreffer erst nach der letzten Druckfrist, fehlt die Minderung; die zweite Stufe rechnete mit
>   demselben Schild, das Mitglied kann also um den verlorenen Schild tiefer landen. Das ist der Preis.
> - *Optionen:* (0) nicht rechnen: Jede Gruppenminderung fällt auch auf einen Treffer, den die Schilde halten. (A) den
>   Schild des Spielers für alle: falsch, wo einer ohne steht. (B) je Mitglied der Rest: gewählt.
> - *Falsifikation:* *Kein Defekt?* Weniger Schaden ist nie falsch, aber die Abklingzeit fehlt dem nächsten Treffer.
>   *Option falsch?* Hielte sie eine Minderung zurück, die jemand braucht, läge er unter der Heilschwelle; das fragt die
>   zweite Stufe. *Ausgeliefert, und nichts ändert sich?* Ohne Schildheiler und bei unbewerteten Casts.
>
> **Zweite Stufe, darunter:** **Effektiver Puffer** des Mitglieds (Gesundheit einschließlich Barriere)
> **minus** dem erwarteten Anteil seiner Maximalgesundheit. Bleibt das über der Schwelle, ab der
> der Baum von sich aus heilen würde, ist nichts zu tun; unterschreitet es sie, wird gemindert.

**Beide Stufen zusammen sind nötig** (A108, C67): Die zweite allein knüpfte die Minderung an entstehenden Heilbedarf,
und bei gesunder Gruppe entsteht vor fast keinem Raidwide welcher; gemindert werden soll aber, **bevor** er entsteht
(„Warum die Obergrenze nicht entbehrlich ist“ in „Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“).
Unterhalb der ersten Stufe gilt die Rangregel *Heilung vor Minderung*: Gemindert wird, wo sonst geheilt werden müsste,
und zwei Prozent drücken nur den unter die Schwelle, der ohnehin fast dort steht.

**Die Barriere zählt in dieser Rechnung mit.** Aus der **Heilschwelle** ist sie ausgenommen, weil sie keine Gesundheit
herstellt — ein Tank bei 40 % steht bei 40 %, ob eine Barriere läuft oder nicht. Hier wird eine andere Frage gestellt:
ob **dieser** angekündigte Treffer durchschlägt. Genau das verhindert eine laufende Barriere, also gehört sie in den
Puffer. Dieselbe Größe, zwei Fragen, zwei Antworten — nachzulesen in `07-heal-target-priority.md`, Abschnitt
„Abgrenzung zur Schildanrechnung".

| Baustein | Stand |
|---|---|
| Aufnahme einer Flächenaktion in die Liste | vorhanden, Upstream (`Watcher.ActionFromEnemy`) |
| Messung: höchster Anteil an der Maximalgesundheit je Effektsatz, eine Serie je Mitglied summiert | umgesetzt (Serie: A349, A480) |
| Messung ungemindert zurückgerechnet, Leser unter der beim Einschlag stehenden Minderung | umgesetzt (A441) |
| Treffer über der ganzen Maximalgesundheit nicht gemessen, Ablage höchstens die ganze Maximalgesundheit | umgesetzt (A298) |
| Ablage je Aktion (`HostileCastingAreaPotential`, Parallelspeicher) | umgesetzt |
| Höchstwert-Fortschreibung, auch für bekannte Ids, mit gelockerter Bedingung | umgesetzt |
| Entscheidung beim Verbrauch (`DataCenter.AreaCastIsWorthMitigating`) | umgesetzt, hinter `SkipMitigationForSmallAreaCasts`, Standard an |
| Schutz der Werte gegen Zurücksetzen und gegen Absturz beim Schreiben | umgesetzt |
| Sonde: Bestand und härtester Einschlag in der Listenverwaltung | umgesetzt |
| Sonde: Anteil je Eintrag, und die Aktionen, deren Minderung unterblieb | umgesetzt |
| Übertragung auf die Tankbuster-Liste (dieselbe Frage, dieselbe Struktur) | umgesetzt (A259), Abschnitt „Die Tankbuster-Tabelle" |

**Die Sonde zählt Aktionen, nicht Aufrufe, und das ist keine Feinheit.** `IsHostileCastingArea` wird
je castendem Gegner je Bild gefragt; ein Zähler hätte die Bildrate gemeldet statt der Zahl
durchgelassener Einschläge — ein Surrogat des Wirkungsbereichs an der Stelle, an der der
Wirkungsbereich selbst zu messen ist. Vermerkt wird deshalb die **Aktions-Id** der unterbliebenen
Minderung; derselbe Cast sechzigmal in der Sekunde gesehen hinterlässt einen Eintrag, und die Zahl
sagt, für wie viele der bewerteten Aktionen die Regel die Flächenabwehr ausließ. Ob dabei eine bereite Abklingzeit
gespart wurde, zeigt sie nicht: Gespart ist nur, was bereit war und sonst gefallen wäre. Der Vermerk ist Diagnose und wird bewusst **nicht** gespeichert — nach einem
Neustart lautet die ehrliche Antwort „in dieser Sitzung noch nicht gesehen".

**Jedes Auslassen steht in `DefenseTrace.log`**, eine Zeile je Cast („area defence skipped: … expected at … under the
mitigation standing, which leaves everybody above the area heal line"), wie der BossModReborn-Pfad je Vorhersage eine schreibt („area defence held").
Ohne sie sahen in seinen Protokollen vom 18.–22.10.2026 ein Cast, den die Größenregel durchließ, und einer, den die
Erkennung nie sah, gleich aus: Schriller Kreischer traf zweimal mit 32 und 24 % ohne Zeile, beim dritten Mal öffnete
die Abwehr mit dem nachgelernten Anteil von 37 % (A335). Nach der ersten Stufe hätte schon der zweite Cast nach einer
Landung von 32 % öffnen müssen, außer beim Einschlag stand Minderung von mehr als 22 %; warum er es nicht tat, sagen
die Protokolle jener Tage nicht, weil sie vor dieser Zeile und vor der Rückrechnung auf den ungeminderten Anteil
(A441) entstanden. Die Regel steuert sich selbst nach – eine ungeminderte Landung hebt den Anteil, und ab dem nächsten
Cast gilt er –, die Zeile macht das Auslassen lesbar.

**Null ist mehr als eine Antwort**, und deshalb nennt die Anzeige den Schalter mit: Ist
`SkipMitigationForSmallAreaCasts` aus, *kann* die Regel nicht greifen; ist er an, war in dieser Sitzung
jede bewertete Aktion, die gewirkt wurde, ihre Minderung wert, oder es wurde keine gewirkt. Ohne diese Unterscheidung hätte die Sonde
einen abgeschalteten Baustein als unwirksamen gemeldet.

## Anforderungen und tragende Annahmen

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| F1 | Das Schadenspotential jeder eingehenden Flächenaktion prüfen und mitspeichern; gering und groß am Schild bemessen (seine Vorgabe, A96) | Je gelisteter Aktion liegt der höchste gemessene ungeminderte Anteil ab; ab einem erwarteten Anteil von 0,25 wird gemindert, darunter nur, wo der Puffer eines Mitglieds unter die Heilschwelle fiele | „Antwort“; „Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“ | A96, A108; Wirktext von The Blackest Night | `HostileCastingAreaPotential.json`; `DefenseTrace.log` „area defence skipped: …“ |
| F2 | Einträge ohne Potential nicht als gering behandeln (sein Nachtrag, A96) | Eine gelistete Aktion ohne Messung öffnet die Abwehr wie ohne Größenregel | „Antwort“, Entscheidung 1 | A96 | `DefenseTrace.log`: Flächenabwehr bei einem gelisteten Cast ohne Eintrag in der Tabelle |
| F3 | Sich nicht zu 100 % auf BossModReborn verlassen (seine Begründung der eigenen Liste) | Ein gelisteter Cast öffnet die Abwehr auch ohne Modul; die Casts von cactbot und aus BossModReborns Modulen stehen ab Werk in der Liste | „Antwort“; „Die mitgelieferten Listen: Upstream, cactbot und BossModReborn“ | A620, A1682 | `DefenseTrace.log`: Flächenabwehr mit gelistetem Cast ohne BossModReborn-Quelle |
| F4 | Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | Gruppenminderung nur, wenn der Cast ihn oder mindestens zwei lebende Mitglieder erreicht | „Wen ein gelisteter Flächencast erreicht“, Punkt „Die Flagge fragt nach der Gruppe“ | A218 | `DefenseTrace.log`: Form, Abstände und „reaches you“ in der Quellenzeile |
| F5 | Seine Meldung: Radiant Aegis bei Tankbustern auf den Tank (28. und 29.09.2026) | Eine Aktion, die nur ihn schützt, fällt im Abwehrpfad nur, wenn der öffnende Treffer ihn erreicht | „Selbstschutz in jedem Abwehrpfad, zentral“ | A233 | `DefenseTrace.log` „area hit reaches you“ und „single hit reaches you“ mit der Wahl dazu |
| F6 | Seine Meldung: Schimmerschild und Addle fallen mal, mal nicht (20.09.2026) | Ein großer gemessener Flächencast (erwarteter Anteil ab 0,25) öffnet die Minderung im letzten GCD vor dem Treffer, auch wenn er unterbrechbar ist; ein gemessener großer Treffer wird ohne Blick auf die Gesundheit gemindert | „Der Vorfilter davor: der unterbrechbare Cast“; „Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“ | A108, A120 | ACT-Mitschnitt: Minderung vor der Landung eines unterbrechbaren großen Casts; die Flächenliste markiert jede so geminderte Aktion (`DataCenter.MitigatedInterruptibleCast`), `DefenseTrace.log` nennt den Weg nicht |
| F7 | Der Gewinn zeigt sich bei Wiederholung, etwa im Training von Extreme und Savage (seine Vorgabe, A99) | Jeder Anstieg des Werts wirkt beim nächsten Cast; innerhalb einer Spielversion sinkt er nicht | „Was die Bewertung im Kampf ändert“; „Fortgeschrieben wird als Höchstwert über alle Durchläufe einer Spielversion“ | A99 | `HostileCastingAreaPotential.json` nach zwei Versuchen desselben Kampfs |
| F8 | Sein Auftrag vom 19.11.2026: Splatoons nachweislich falsche Anzeigen unterbinden, Wechselwirkung mit BossMods Anzeige klären | Für jedes Flächenwirken zeigt genau die Quelle, die seine Form kennt; ein Ring oder Kegel mit Omen, den Splatoon nachweislich falsch zeichnet, steht in Splatoons Sperrliste | „Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)“ | A921, A922, A1479, A1480 | `DefenseTrace.log` „area display:“ (Vorhersagen `area-display-module-list`, `area-display-blocked-ring-line-form`, `area-display-settings-readable`) |
| F9 | Sein Auftrag vom 04.10.2026: eine Tankbuster-Liste mit Auswertung im Spiel wie für Flächen, „beim speichern nicht die gleichen fehler“ (A258, A259) | Je Tankbuster-Cast liegen die Summe aller Treffer auf einen Tank, ungemindert und unter Verwundbarkeit getrennt, und die Dauer der Serie ab; kein Weg, auf dem die Flächentabelle Werte verlor, verliert sie hier | „Die Tankbuster-Tabelle“; „Die Werte und ihr Schutz“ | A259, A454 | `TankbusterPotential.json`; `DefenseTrace.log` „tankbuster measured: … stored“ |
| F10 | Seine Präzisierungen zur Tabelle: Das Zurücksetzen der Liste lässt die Erfahrungswerte stehen (A99); verworfen wird von Hand, ohne Knopf im Spiel (A173) | „Reset AOE List“ und „Reset all plugin settings“ lassen die Werte; kein Knopf im Spiel löscht eine gelernte Tabelle | „Die Werte und ihr Schutz“ | A99, A173 | `HostileCastingAreaPotential.json` vor und nach „Reset AOE List“ |

Meine Ableitungen aus F1: die Serie als ein Angriff (A349, A480), die Grenze bei der ganzen Gesundheit
(A298), der geschluckte Teil eines Treffers als Teil seines Werts (A1281), null ohne Verlust als Wert 0 (A366) und die Erkennung ohne Entscheidung (C72). Sie bestimmen, was als Anteil
abgelegt wird und wer ihn liest.

Meine Ableitungen aus F9: die Serie eines Tankbusters als ein Treffer (A454), der Ausschluss von Treffern auf
Nicht-Tanks aus der Tankbuster-Tabelle (A312) und ihre eigene Tabelle gezielter Treffer (A540), der Ausschluss
ungesynchronisierter Messungen in allen drei lernenden Speichern (A452, A466). Sie bestimmen, was als Tankbuster
abgelegt wird und wer es liest.

Meine Ableitungen aus F4 und F5: die Form aus den Spieldaten mit dem Fehler auf der Seite des Schutzes (A731), die
Wirkrichtung und der Ort aus dem Client (A766), die gleichnamigen Treffer mehrteiliger Angriffe (A765) und die eigene
Messung, ob ein Cast ihn erreichte (A205, A272). Sie bestimmen, wen ein Treffer erreicht.

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *Das Omen zeigt die Form des Treffers* (am Modulcode von BossModReborn belegt: Ringe A922, Kegel A1411 mit vier
  Ausnahmen, „Warum die Form so gemessen wird“).
  Stimmt es nicht, fehlt am Rand der Schutz, wo der Server weiter trifft; die Flächentabelle lernt die Größe, nicht die
  Form. *Vorhersage:* In `DefenseTrace.log` folgt auf eine Quellenzeile mit „area hit reaches you False“ keine Landung
  desselben Casts mit „reached you True“; folgt eine, ist die Annahme für diese Aktion widerlegt.
- *Ein Cast, der ihn zuletzt verfehlte, verfehlt ihn wieder* (Option „Skip area defence for casts that missed you“).
  Stimmt es nicht, fehlt beim nächsten Wirken seine Flächenabwehr, bis er getroffen ist. *Vorhersage:* Die Quellenzeile
  eines gelisteten Casts nennt „last landing reached you False“; folgt darauf die Landung desselben Casts mit „reached
  you True“, ist die Annahme für diese Aktion widerlegt. Ob die Abwehr dabei wirklich ausblieb, sagt die Zeile nicht;
  sie gilt mit der Option an (ab Werk an), und sein Stand der Option ist von hier nicht lesbar.
- *Ein großer unterbrechbarer Cast wird nicht zuverlässig unterbrochen* (A120: der Beschwörer hat keinen Interrupt, und
  ein Tank setzt Interject nicht immer ein). Stimmt es nicht, geht je unterbrochenem großem Cast eine Minderung umsonst
  aus, ihre Abklingzeit fehlt am nächsten Treffer. *Gemessen* (29 Mitschnitte bis 24.12.2026, A1575): 71 Zauber
  aus 25 Aktionen landeten nach Interject oder Head Graze nicht mehr. Von diesen 25 ist eine zugleich eine große Fläche, die je
  landete: Elektroschlag (51 % der Maximalgesundheit) fiel in 10 von 19 Wirken, 7 wurden unterbrochen, 2 brachen anders ab. Die Annahme gilt
  dort. Aktionen, die nie landeten, stehen nicht in der Tabelle und öffnen diesen Weg nicht. *Vorhersage:* Auch in
  künftigen Mitschnitten landet von den Wirken einer großen Fläche, die je unterbrochen wurde, mindestens ein Drittel;
  landet weniger, überwiegt der Preis.
- *Die Treffer eines Rudels landen, bevor eine Heilung dazwischen landet* (Serie angreifbarer Gegner, A480). Stimmt es
  nicht, bewertet die Summe das Rudel zu hoch, und die Minderung fällt öfter als nötig; die Fehlerrichtung ist sicher.
  *Gemessen* (29 Mitschnitte bis 24.12.2026, je Mitglied, A1575): 82 Serien mehrerer angreifbarer Gegner, 25 davon gleichzeitig.
  Bis 2 s Dauer landete in keiner der 21 gestaffelten eine Heilung dazwischen; zwischen 2 und 3 s in 3 von 5, darüber in 8 von
  31. Die Heilung ersetzte in diesen 11 Serien zusammen ein Drittel des Schadens. Die Annahme gilt also bis 2 s streng und
  darüber in 25 von 36 Serien. Die Summe bleibt: Die Maximalgesundheit deckelt sie, und sie um Heilung zu kürzen, hieße
  im Voraus auf eine zu zählen, die erst noch gewirkt wird. *Vorhersage:* In künftigen Mitschnitten bleibt der Anteil der
  Serien mit Heilung dazwischen unter einem Viertel (gemessen 11 von 82).
- *Die Maske von BossModReborn nennt die Getroffenen* (A220, A273). Stimmt es nicht, fehlt bei „hits you False“ der
  Selbstschutz für einen Treffer, der ihn doch erreicht. *Vorhersage:* Auf eine Abwehrzeile mit „hits you False“ folgt
  kein gegnerischer Treffer auf ihn zum vorhergesagten Zeitpunkt; folgt einer, ist sie für dieses Modul widerlegt.

**Falsifikation je Regelgruppe:**
- *Die Flagge fragt nach der Gruppe.* Nullvariante: Die Flagge fragt nur nach ihm. Kein Defekt? Widerlegt (A218):
  Radiant Aegis fiel für einen Tankbuster-Kreis auf dem Tank, und ein Heiler abseits eines Rundumschlags auf Tank und
  Nahkämpfer blieb ohne Gruppenminderung. Option falsch? „Die Hälfte der Gruppe“ ließe den Rundumschlag auf drei von
  acht ohne Minderung; zwei Nahkämpfer in einem kleinen Kreis öffnen sie dagegen, das dämpft die Größenregel, nicht
  diese. Ausgeliefert, und nichts ändert sich? Ein Raidwide erreicht ohnehin alle; die Regel wirkt bei Teilflächen,
  Tankbustern und Markern.
- *Selbstschutz zentral* (Optionen aus A233). (0) nichts: Verdammnis und Schutzwall fallen für Tankbuster auf andere
  (Punkt „Anlass“ in „Selbstschutz in jedem Abwehrpfad, zentral“). (1) Die Flagge des Tanks an „trifft mich“ binden:
  verworfen, seine Einzelabwehr trägt auch Intervention und Herz des Korunds auf das Ziel des Busters. (2) Jede
  Tankrotation fragt je Aktion selbst: verworfen, jede Selbstschutz-Aktion einzeln, und fremde Rotationen blieben offen.
  (3) Zentral in `BaseAction.CanUse`: gewählt, für alle Jobs. Option falsch? Hält für einen geteilten Tankbuster, den
  die Maske nicht nennt: Dann fehlt sein Selbstschutz; beim Tank zählt die unbekannte Maske
  deshalb nur dann nicht als Treffer, wenn die Lage auf den anderen Tank zeigt, und nach einem Fehlschlag wieder
  (Punkt „Unbekannte Maske beim Tank“).
  Ausgeliefert, und nichts ändert sich? Eine Rotation, die Selbstschutz außerhalb der Abwehrpfade wirkt, und ein Befehl
  des Spielers bleiben ungeprüft, gewollt.
- *Die Größenregel.* Nullvariante „drin oder nicht drin“: eine Reflexion auf eine Bagatelle, die beim nächsten großen
  Treffer fehlt („Antwort“). Option falsch? Eine gespeicherte Kategorie veraltete und trennte den angeschlagenen Magier
  nicht vom vollen Tank (Entscheidung 2). Ausgeliefert, und nichts ändert sich? Unbewertete Casts verhalten sich wie
  ohne Regel; sie wirkt ab der ersten Messung je Aktion.

## Die mitgelieferten Listen: Upstream, cactbot und BossModReborn

**Die eingebaute Flächen- und Tankbuster-Liste enthält neben Upstreams Einträgen (`ActionLists`) die Casts, die cactbot
als Raidwide oder Tankbuster ansagt** (`CactbotCasts.g.cs`, A620)**, und die, die BossModReborns Module so führen** (`BossModCasts.g.cs`, A1682). Alle drei zusammen sind die Vorgabe, auf der die
Abweichung des Nutzers liegt (`OtherConfiguration.SetList`: gespeichert wird nur, was er hinzufügt oder entfernt), also
erreichen neue Einträge auch bestehende Konfigurationen.
- *Warum:* Ein Cast kommt sonst erst nach seinem ersten Treffer in die Liste – ein Flächencast unter „Record enemy AoE
  actions" erst, wenn er alle Mitglieder einer Gruppe ab vier traf, ein Tankbuster ohne Marker erst über die
  Tankbuster-Tabelle nach seinem ersten Wirken auf den Tank. Bis dahin öffnet nur eine Vorhersage von BossModReborn die
  Abwehr, und die fehlt, wo kein Modul läuft oder eines die Art nicht vorhersagt (seine Begründung der eigenen Liste,
  Abschnitt „Antwort“). In Kreszentia, wo er meist ohne Gruppe spielt, kam bis zum 17.10.2026 kein Cast in die Liste
  (A299); dass es an der Gruppengröße lag, ist eine Vermutung.
- *Warum auch BossModReborn, das sie selbst vorhersagt:* Seine Vorhersage gibt es nur, wo sein Modul läuft: ein registrierter Kampf im richtigen
  Gebiet, das Plugin geladen, „Use BossModReborn's timeline for proactive mitigation“ an. Und sie sagt nur, dass etwas kommt, nicht, welcher Cast es ist. Was an der Liste hängt, bekommt der Cast
  sonst nirgends: seine gemessene Größe, das Zurückhalten von Limit Break und Kanälen bis zum Treffer, das Heilen vor einem großen Treffer und für einen Tankbuster
  die Vorhersage aus der Tankbuster-Tabelle. Ein Raidwide in Kreszentia, den keine Liste führt, wurde nie gemessen, wie oft er auch traf: Ohne Vierergruppe nimmt
  ihn auch „Record enemy AoE actions“ nicht auf.
- *Quelle:* `OverlayPlugin/cactbot`, `ui/raidboss/data`, Trigger vom Typ „StartsUsing" mit der Ansage `Responses.aoe`
  oder `bigAoe` (Fläche) und `tankBuster`, `tankBusterSwap`, `sharedTankBuster`, `tankCleave` (Tankbuster); die Id ist
  die des Casts, wie RSR sie am Wirkenden liest. Werkzeugquelle, Apache-2.0; übernommen sind Aktions-Ids, kein Code. Am
  Stand e79ea7f (08.10.2026), unverändert bis 3b179f8 (23.12.2026): 705 Flächencasts, davon 263 schon bei Upstream, und 409 Tankbuster, davon 14 bei Upstream;
  unter den fehlenden 15 Flächencasts aus Kreszentia Süd, 10 aus Windurst, 4 Flächencasts und 3 Tankbuster aus Mistwake.
  Ids, die Upstream aus seiner Liste genommen hat (`retired` in `OtherConfiguration`), bleiben draußen.
- *Quelle BossModReborn:* `FFXIV-CombatReborn/BossmodReborn`, `BossMod/Modules`: der Wirkbalken jedes Bausteins für einen Raidwide (`RaidwideCast`, `RaidwideCasts`,
  `RaidwideCastDelay`, `RaidwideCastsDelay`) und für einen Tankbuster (`SingleTargetCast` und seine Verwandten, `CastSharedTankbuster`, `BaitAwayCast` als Tankbuster).
  Werkzeugquelle, BSD-3-Clause; übernommen sind Aktions-Ids, kein Code. Stand 5fba58d03 (28.12.2026): 1.318 Raidwides, davon 594 in keiner der beiden anderen Listen,
  und 503 Tankbuster, davon 208. In Kreszentia (Süd und Nord) fehlten 25 von 39 Raidwides der Critical Encounters, 4 von 9 der FATEs und alle 7 des Magieturms, im
  Crucible alle 31.
- *Was alle drei auslassen:* ein Kreis, den BossModReborns Modul als ausweichbar anlegt, der aber die Arena deckt. Bekannt ist einer, der Tödliche
  Hieb der Schwertritter in Orbonne; RSR führt ihn selbst (`EncounterGuard.UnlistedAreaCasts`, Konzept 03 „Kloster von Orbonne, Agrias: Himmlischer
  Schild und Himmlisches Schwert“).
- *Was draußen bleibt:* ein Treffer auf ein Ziel, den der Hinweis des Moduls anders nennt als Tankbuster (Schaden auf den Heiler, auf ein zufälliges Ziel); ein Raidwide,
  der alle auf 1 LP setzt, weil keine Minderung daran etwas ändert; eine Id, die zwei Quellen verschieden einordnen (fünf); eine Id, die die Mehrheit der Module, die sie kennen,
  nicht so behandelt – Stone (970) ist in einem Modul ein Tankbuster und in sechs das Wirken von Kleinvieh, das sonst jede Tankabwehr öffnete.
- *Gemessen an 29 ACT-Mitschnitten (31.12.2026):* 80 der neuen Raidwide-Ids kommen vor, mit 495 Wirken. In einer Gruppe
  trafen ihre 232 Landungen fast immer jedes Mitglied; 24 weitere trafen genau einen,
  den Spieler allein auf dem Brett oder einen Kampf, in dem die anderen ausgewichen oder gefallen waren. Von den neuen Tankbustern kommen 40 vor: 299 Landungen, jede auf einen bis drei Spieler,
  außerhalb des Crucible fast immer ein Tank darunter. Keine der gesehenen Ids ist falsch eingeordnet.
- *Erzeugt, nicht geschrieben:* `.github/scripts/audit/cactbot_casts.py generate <cactbot>` und
  `bossmod_casts.py generate <BossmodReborn>` schreiben ihre Datei; für cactbot schreibt die Datei aus einem
  cactbot-Stand und nennt Commit und Datum im Kopf; die CI prüft mit `cactbot_casts.py --check`, dass jede Id eine Zeile
  des Action-Blatts ist und keine Spieleraktion (xivapi, übersprungen, wenn es nicht erreichbar ist), und der Selbsttest
  hält die Lesart der Trigger. Beide Prüfungen verlangen, dass die Datei aus dem Stand stammt, den `source_versions.json` als ausgewertet führt: Wer eine Quelle auswertet, erzeugt
  die Liste neu, sonst hält das Gate den Push an. `bossmod_casts.py --check` verlangt dazu, dass keine Id in einer zweiten Liste steht.
- *Im Kampf:* Der erste Raidwide eines neuen Kampfes öffnet Gruppenminderung und Heilung vorab wie jeder gelistete und
  unbewertete Cast (Abschnitt „Antwort", erste Entscheidung); sein Treffer wird gemessen, und von da an zählt der
  Anteil. Der erste Tankbuster öffnet die Einzelabwehr des Tanks und die Hilfe der Heiler wie ein gelisteter.
- *Optionen (BossModReborn):* (0) Nullvariante: Wer ohne Modul kämpft, bekommt den ersten Treffer ungemindert, und in Kreszentia jeden weiteren auch. (A) Gebaut: die Ids als dritte Quelle.
  (B) Die Aufnahme ohne Vierergruppe zulassen: Allein trifft auch ein Kegel, dem er nicht auswich, „alle“; die Liste füllte sich mit ausweichbaren Flächen, und jede davon öffnete danach die Abwehr.
  (C) Die Ids im Spiel von BossModReborn holen: Kein IPC gibt sie heraus, und ohne Plugin fehlten sie wieder. *Abwägung:* (A) schützt beim ersten Treffer und lässt messen; ihr Preis steht unten.
- *Falsifikation (BossModReborn):* (1) *Kein Defekt, die Vorhersage reicht:* Sie fehlt ohne Modul und trägt weder Größe noch Id. (2) *Option falsch, die Ids sind zu grob:* an 80 und 40 gesehenen
  Ids widerlegt. (3) *Ausgeliefert, und nichts ändert sich:* Die Vorgabe liegt unter der Abweichung des Nutzers, erreicht also bestehende Konfigurationen; wo ein Modul läuft, öffnet die Abwehr wie
  bisher, neu sind dort Messung und Zurückhalten.
- *Preis:* Wo cactbot oder BossModReborn einen Cast als Raidwide führt, der nur wenig nimmt, kostet sein erstes Auftreten eine
  Gruppenminderung; danach lässt die Größenregel ihn aus. Wer „Record enemy AoE actions" ausschaltet, um die gelieferte
  Liste zu behalten, bekommt die Einträge beider Werkzeuge als Teil dieser Lieferung.
- *Grenzen:* Neue Inhalte erst, wenn cactbot oder BossModReborn sie führt und die Datei neu erzeugt wird; Casts, deren Schaden von einer
  anderen Id kommt, misst RSR an ihrer Landung.

## Wen ein gelisteter Flächencast erreicht

**Zwei Fragen, zwei Leser (A218).** Die Flächenabwehr-Flagge öffnet Gruppenminderungen — Reflexion, Divine Veil, Sacred
Soil, Addle, Feint, Troubadour, Tactician, Shield Samba — und bei Schadensausteilern zusätzlich die ganze Einzelabwehr
sowie wenige Selbstschutz-Aktionen im Flächenpfad (Radiant Aegis, Tempera Coat, Tengentsu, Third Eye). Wonach gefragt wird,
folgt aus dem, was geöffnet wird:

- **Die Flagge fragt nach der Gruppe:** Sie steht, wenn der gelistete Cast den Spieler erreicht oder mindestens zwei
  lebende Gruppenmitglieder — mehr als ein Einzelziel. Ein Stack auf einem Mitglied trifft alle, ein Rundumschlag am
  Boss Tank und Nahkämpfer. „Die Hälfte der Gruppe" ist verworfen: Im Achterteam träfe ein Rundumschlag auf Tank und
  zwei Nahkämpfer drei von acht und bekäme keine Gruppenminderung. Ein Tankbuster-Kreis auf dem Tank trifft nur einen
  und öffnet sie für die übrigen Mitglieder nicht. Beim Getroffenen selbst öffnet der Zweig „erreicht den Spieler“ sie
  trotzdem, und das bleibt so (A1370). Der Fall, in dem eine Gruppenminderung dafür verschwendet wäre – ein gelisteter
  Cast trifft in der Gruppe nur ihn –, kam in zwölf Spuren nicht vor: 1 224 Landungen, davon fünf auf ihn allein, alle
  fünf Raidwides, die er ohne Gruppe nahm (Seiryu, Byakko). Der Grund liegt in der Aufnahme: In die Liste kommt ein Cast
  erst, wenn er jedes Mitglied einer Gruppe ab vier traf, oder weil Upstream, cactbot oder BossModReborn ihn als Raidwide führt.
  Trifft ein solcher Cast nur einen, ist es ein Spread, bei dem je Instanz ein anderer getroffen wird, oder die übrigen
  sind ausgewichen. Beim Spread ist die Gruppenminderung richtig. *Verworfen:* Gruppenminderungen erst ab zwei
  erreichten Mitgliedern zu öffnen. Das verlangt die Zählung über alle gleichzeitigen Instanzen; zählt sie eine nicht
  mit – ein Helfer ohne eigenes Wirken, ein zu eng gelesener Kreis –, fehlt der Gruppe die Minderung im Spread. Dem
  steht kein gemessener Fall gegenüber, in dem eine Minderung gespart würde. *Was es widerlegt:* eine Landung in der
  Gruppe mit „reached you True“ und „1 party members reached“, vor der eine Gruppenminderung fiel.
- **Selbstschutz fragt nach dem Spieler** (`DataCenter.AreaHitReachesPlayer`): Radiant Aegis, Tempera Coat, Tengentsu
  und Third Eye im Flächenpfad fallen nur, wenn der Treffer ihn erreicht — gefragt zentral für jede Aktion, die nur ihn
  schützt („Selbstschutz in jedem Abwehrpfad, zentral“, A233) —, ebenso der Aufruf der Einzelabwehr eines
  Schadensausteilers unter der Flächenflagge (Dispatch). Seine Meldung zu Radiant Aegis betrifft diese Prüfung; ob sein
  Fall von hier kam, ist offen (Absatz „Anlass, seine Beobachtung zu Radiant Aegis“).

**Wen die Form erreicht, aus den Spieldaten** (`DataCenter.AreaCastReaches`, je Mitglied):

- Einzelzielaktion mit Reichweite (`CastType` 1, `Range` > 0): nur das Ziel.
- Effektreichweite 0 (außer der Einzelzielaktion davor): erreicht jedes Mitglied, gleich auf wen gewirkt. Sie ist die
  gescriptete gruppenweite Art. Dazu gehört der Wind-up der Art 1 ohne Reichweite, auf den Wirkenden selbst gewirkt
  (Head-splitting Roar 43578): Er öffnet die Flächenabwehr schon beim ersten Wirken, sodass ein Folgetreffer auf die
  Gruppe vorab gemindert ist. *Grund:* Ob ein Folgetreffer kommt, zeigt erst die Landung; landet der Wind-up ohne
  Schaden und folgt keiner, lässt „Skip area defence for casts that missed you“ die Abwehr ab der zweiten Landung je
  Sitzung weg (Abschnitt „Als „trifft niemanden" gespeichert wird eine leere Landung nicht“). *Preis:* eine Abwehr je
  Sitzung und Wind-up ohne Folgetreffer.
- Ein auf das Mitglied gewirkter Cast ohne Richtung (keine Linie mit Breite, kein Kegel und kein Ring mit Winkel aus dem Omen): erreicht es.
- Kreis auf ein Ziel (`CastType` 2, `Range` > 0, nicht auf sich selbst, nicht auf den Boden): um das Ziel.
  BossModReborn beschreibt dieselben Aktionen als „Boss->players, range 6 circle, stack" (Pyric Blast 25742;
  Clawful 37693 mit „range 5“, Effektreichweite 5).
- Linie (`CastType` 4 und 12, mit Breite): Rechteck vom Wirkenden in Wirkrichtung (`Character.CastRotation`, A766);
  `XAxisModifier` ist die volle Breite (Heavy Blast Cannon 37345: Spieldaten Breite 8, BossModReborn „width 8
  rect", halbe Breite 4). Art 4 reicht um den Trefferkreis des Wirkenden weiter, Art 12 nicht („Warum die Form so gemessen wird“, A731).
- Kreis um den Wirkenden: Art 2 vom **Mittelpunkt** des Wirkenden, Art 5 um seinen Trefferkreis weiter (A731).
- Kegel (Art 3 und 13): Winkel aus dem Omen der Aktion, Reichweite wie beim Kreis – Art 3 um den Trefferkreis des
  Wirkenden weiter, Art 13 nicht –, in Wirkrichtung (`Character.CastRotation`, A766). Ohne Winkel im Omen zählt der
  Kegel wie ein Kreis.
- Kreuz (Art 11, mit Breite): zwei Rechtecke durch den Wirkenden, eines in Wirkrichtung, eines quer dazu, jedes nach
  beiden Seiten so lang wie die Effektreichweite; `XAxisModifier` ist die volle Breite. BossModReborn beschreibt die Art
  ebenso als „range … width … cross“ (`AbilityInfo.DescribeShape`, Werkzeugquelle). Gemessen (34 Mitschnitte vom Dezember
  2026, Abstand der Mitte des Getroffenen): 33 Treffer aus sieben Aktionen, 32 davon in einem der beiden Balken oder
  höchstens 0,3 Yalm daneben, einer 2,5 Yalm. *Im Kampf:* Wer in einem Viertel zwischen den Balken steht, gilt nicht als getroffen und wirkt weiter.
- Ansturm (Art 8, mit Breite): Rechteck vom Wirkenden zu dem Ort, den das Spiel für das Wirken führt, sonst zum
  genannten Ziel, fehlt beides, erreicht er jeden; in der vollen Breite `XAxisModifier` („width … rect charge“, dieselbe Quelle). Die Spieldaten nennen
  dafür fast nie eine Effektreichweite. Gemessen (dieselben Mitschnitte, 282 Wirken, alle mit Ort): 23 Treffer aus sieben Aktionen, 22 davon
  im Rechteck oder höchstens 0,2 Yalm daneben, einer 2,7 Yalm. *Im Kampf:* Ein Ansturm auf die andere Seite des Felds hält weder Limit Break
  noch Kanal auf, und einer durch den Spieler hindurch gilt als Treffer, dem ein Schritt entgeht. *Verworfen:* „erreicht
  jeden“, wie bei Effektreichweite 0 sonst: Funkenstrom (#33361, Ätherborn) allein wirkte 96-mal und traf zweimal.
- Ring (Art 10): Außenradius die Effektreichweite, Innenradius aus dem Omen; wer ganz im Innenkreis steht, mit seinem
  Trefferkreis, bleibt unberührt (A731). Ein Ring mit Kegelwinkel im Omen zählt als Kegel ohne Innenkreis, ein Ring
  ohne Innenradius im Omen als Kreis.
- Bodenkreise (`TargetArea`): um den Ort, den das Spiel für das Wirken führt (`CastInfo.TargetLocation`, A766). Fehlt
  er, gilt der Abstand zum Wirkenden mit beiden Trefferkreisen. Das ist nahe am Wirkenden zu weit und für einen Kreis,
  der weit vom Wirkenden fällt, zu eng. Der Rückfall ist eine Absicherung ohne gemessenen Fall: In 34 Mitschnitten
  vom Dezember 2026 trug jedes der 6.075 Bodenkreis-Wirken von Gegnern einen Ort.
- Ein Kegel oder eine Linie gilt nicht schon deshalb als treffend, weil das Mitglied das genannte Ziel ist. Es zählt
  allein die Form in Wirkrichtung (A766). Ein Kreis oder Ring auf ein Ziel trifft sein Ziel.
- Jede übrige Art (6 und 7, sowie Kreuz und Ansturm ohne Breite): mit Effektreichweite ein Kreis um den Wirkenden oder
  um den Ort des Wirkens, ohne sie „erreicht jeden“. BossModReborn führt Art 6 als ungeklärt; der Fehler liegt auf der
  Seite des Schutzes.

Der Trefferkreis des Mitglieds zählt überall zugunsten des Treffers.

**Mehrteilige Angriffe: die gleichnamigen Treffer zählen mit** (A765). Manche Gegner wirken eine Aktion und treffen mit
einer zweiten, gleichnamigen Aktion ohne Wirkzeit, die das Blatt direkt daneben führt. Ihre Form kann eine andere sein.
Pilgers Pfad, 12.11.2026, 20:13: Der Wallfahrt-Cama wirkt „Tritt und Schwanz“ (#43132, Art 12, Linie 8 × 3 Yalm nach
vorn, Wirkzeit 3,0 s laut Blatt). Getroffen hat #43131, gleichnamig, Art 13, Kegel 10 Yalm, ohne Omen. Der Treffer
machte 262 % der maximalen LP aus, und der Weißmagier starb. RSR las nur die Linie, schrieb „area hit reaches you False“
und ließ ihn weiterwirken; die Sperre zum Ausweichen griff nicht.
- *Regel:* Erreicht die Form der gewirkten Aktion ein Mitglied nicht, fragt `AreaCastReaches` die Formen der
  gleichnamigen Zeilen ohne Wirkzeit und mit Effektreichweite, die im Blatt lückenlos an sie anschließen. Ein Kegel ohne
  Winkel im Omen zählt dort wie überall als Kreis („Wen die Form erreicht, aus den Spieldaten“). Eine Zeile ohne
  Effektreichweite zählt nicht: Für sich gelesen hieße sie „erreicht jeden“, und jedes Wirken mit einer solchen
  Anzeige-Zeile gälte für die ganze Gruppe.
- *Im Kampf:* Wer im Bereich eines solchen zweiten Treffers steht, gilt als getroffen. Die Sperre beim Wirken hält
  einen Zauberbeginn zurück, damit er hinausgehen kann. Selbstschutz und Flächenabwehr gehen wie bei jedem Treffer, der
  ihn erreicht.
- *Preis:* Ohne Winkel im Omen zählt der Kegel als Kreis. Wer außerhalb der Linie in 10 Yalm um den Wirkenden steht,
  seitlich, vorn oder hinter ihm, gilt ebenfalls als getroffen und verliert für bis zu 3 s einen Zauberbeginn; zwei solche Mitglieder öffnen auch
  die Flächenabwehr. Das wiegt weniger als ein ungesehener Treffer, weil die Größenregel eine gemessene kleine Fläche
  auslässt.
- *Gegenthese 1 (kein Defekt, er stand einfach falsch):* RSR bewegt ihn nicht. Aber die Sperre beim Wirken soll ihm
  den Schritt freihalten. Mit „reaches you False“ hielt sie nichts frei.
- *Gegenthese 2 (falsche Option, alle Aktionen eines Gegners zusammenfassen):* Ein Gegner hat viele Aktionen mit
  verschiedenen Wirkungen. Gleicher Name in lückenloser Folge trennt den Teil eines Angriffs von einem anderen Angriff.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne gleichnamige Nachbarzeile gilt allein die Form der
  gewirkten Aktion. Ein Treffer ganz ohne Wirken, etwa „Tail Drive“ des Dahak am selben Abend (418 %), kündigt sich
  nicht an; dagegen hilft nur der Stand.

**Warum die Form so gemessen wird (A731).** Welche Form um den Trefferkreis des Wirkenden weiter reicht, sagt die Art:
BossModReborns Analysewerkzeug beschreibt Art 3, 4 und 5 als „range X+R", Art 2, 12 und 13 als „range X"
(`Replay/Analysis/AbilityInfo.DescribeShape`, 2087153c2, Werkzeugquelle), und seine Module bauen die Formen danach: Wing
Cutter (#331, Art 3, Reichweite 6, Trefferkreis 0,9) als Kegel von 6,9 y und 60° (`D260NorthernBateleur`). Kegelwinkel
und Innenradius stehen im Pfad des Omens (Blatt `Omen`): `gl_fan060_1bf` ist ein Kegel von 60°, `gl_sircle_2010bf` ein
Ring mit den Zahlen 20 und 10. Abgeglichen an allen Aktionen, deren Form BossModReborn im Kommentar nennt
(ffxiv-datamining 52a72b3, 12.11.2026): Bei 945 von 953 Kegeln stimmen Winkel und Reichweite; die acht übrigen nennen
eine Reichweite mit eingerechnetem Trefferkreis oder einen halben Winkel bei einem Omen `er_gl_fan…`. Unabhängig ist
dieser Abgleich nicht: Die Kommentare schreibt BossModReborns Analysewerkzeug aus demselben Blatt, den Winkel aus
demselben Omen (`AbilityInfo.DetermineConeAngle`, 7a157cc, 13.12.2026, Werkzeugquelle). Er zeigt, dass RSR das Blatt
liest wie dieses Werkzeug, nicht dass das Omen den Winkel des Treffers zeigt; das belegt der Modulcode
(BossModReborn e5bdd0b6d, 18.12.2026, A1411): Von 1.188 Kegelaktionen, deren Modul die Form selbst baut und die Aktion
dabei nennt, tragen 761 eine Zahl hinter „fan“; bei 756 ist sie der Winkel des Moduls. Bei vier Aktionen älterer Verliese
(#1903, #2102, #2131, #2132) baut das Modul 120° statt der 90° des Omens. *Preis:* Wer dort 45 bis 60° neben der
Mittellinie steht, gilt als nicht getroffen. Die fünfte ist die erste der zwei Schreibweisen, in denen die Zahl kein Winkel ist:
- *Laufende Nummer:* zwei Ziffern mit führender Null („x6d7_fan02de_0a1“). Das trägt etwa Concurrent Field (#42521,
  Underkeep) mit 50° im Modul; dazu sechs Zeilen Silent Torrent und drei Great Typhoon. Als Winkel gelesen, trifft
  der Kegel niemanden.
- *Länge:* eine Zahl vor einem „m“ („x6r8_b4_fan28m60_16_01k1“, Champion's Circuit, #42107 und #42109): Reichweite 28,
  Winkel 60°.

In beiden Fällen liest RSR keinen Winkel; der Kegel oder Ringsektor zählt dann als Kreis. *Im Kampf:* Vor Concurrent
Field steht der Selbstschutz bereit, und ein Zauberbeginn wartet, bis die Figur draußen ist. *Preis:* Wer neben dem Kegel
steht, gilt auch als getroffen. Beim Ring belegt der Modulcode, wie die
Zahlen gelten (BossModReborn 8d5ff8e21, 19.11.2026, A922): Von 120 Ringen mit Ziffern im Omen nennen 105 im Omen die
Reichweite selbst, dann sind beide Lesarten gleich. Fünf weitere sind nicht vergleichbar. In den zehn übrigen liegt der Außenrand auf der Reichweite, der
Innenradius achtmal als Anteil (Zahl mal Reichweite durch Pfadreichweite), zweimal als die Zahl selbst (Blazing Ring:
Omen 4008, im Modul 8–25). Keine Lesart gilt allgemein. RSR nimmt den kleineren der beiden: Er zählt mehr Mitglieder als
getroffen, der Fehler liegt auf der Seite des Schutzes. Ebenso zählt der größere Winkel bei `er_gl_fan…`.
- *Im Kampf:* Wer hinter einem Frontalkegel oder im Innenkreis eines Rings steht, gilt als nicht getroffen. Der
  Selbstschutz (Radiant Aegis, Tengentsu, Third Eye), Surecast und Abtausch (A701) und die Heilung vor dem Treffer gehen
  dort seinetwegen nicht, die Flächenabwehr nur, wenn die Form mindestens zwei andere Mitglieder erreicht; ein Zauber-
  oder Kanalbeginn wird für einen solchen Zauber gesperrt, wenn er den Spieler sicher erreicht und ein Schritt
  hinausführt (`CastCertainlyDodgeable`). Wer vor einem Kegel der Art 3, an einer Linie der Art 4 oder in einem Kreis
  der Art 5 steht, gilt auch im Saum des Trefferkreises als getroffen und bekommt dort den Schutz.
- *Gegenthese 1 – Das Omen zeigt nicht die Trefferform:* Die Anzeige und der Treffer des Servers können abweichen. Für
  Ringe und Kegel widerlegt am Modulcode von BossModReborn, dessen Module aus Mitschnitten gebaut sind (A922, A1411);
  RSR nimmt den kleineren Innenradius. *Preis:* Wo der
  Server weiter trifft als das Omen, fehlt der Schutz für den Rand; dort bleibt der gelernte Treffer (`HitSeries`, die
  Flächentabelle) unberührt.
- *Gegenthese 2 – Der Kegel dreht sich mit dem Wirkenden:* Ein Gegner kann sich während des Wirkens drehen. Gefragt wird
  jedes Bild mit der Richtung dieses Bildes, wie bei der Linie.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Viele Kegel tragen kein Omen (904 der Art 3, 1.242 der Art 13;
  gezählt am 12.11.2026, A731); sie zählen als Kreis. Ein Ring ohne Zahlen im Omen ebenso.

**Wirkrichtung und Ort aus dem Spiel** (A766; Anlass BossMod 93b0afd30).
- *Befund:* RSR richtete Kegel und Linien zum Ziel des Zaubers aus und rechnete jedes Bild neu. Ein Ziel, das während
  des Wirkens aus dem Kegel läuft, zog den Kegel mit. Das Omen und der Treffer folgen ihm nicht. Wer das Ziel war,
  galt außerdem immer als getroffen. „Wooly Inspiration“ (#12218, Kegel 60 Yalm) nennt den Spieler als Ziel, trifft aber
  in Wirkrichtung; BossMod führt die Aktion deshalb einzeln als täuschend. Bodenkreise maß RSR vom Wirkenden aus, weil
  der Ort im Blatt fehlt.
- *Quelle:* Der Client führt je Figur die Wirkrichtung (`Character.CastRotation`) und für Bodenzauber den Ort
  (`CastInfo.TargetLocation`; FFXIVClientStructs der Dalamud-Version, gemessen am 13.11.2026). BossMod baut daraus jede
  automatische Form (`WorldStateGameSync`: `Rotation = chr->CastRotation`, `Location` aus dem Paket, sonst
  `TargetLocation`; `AIHintsBuilder`: jede Form in dieser Richtung; awgil 93b0afd30, Werkzeugquelle).
- *Optionen:* (0) nichts. (1) Wie BossMod #12218 einzeln als täuschend führen. (2) Richtung immer aus `CastRotation`,
  Ort des Bodenkreises aus `TargetLocation`, und das genannte Ziel zählt bei Kegel und Linie nicht als Beweis.
- *Abwägung im Kampf:* (0) lässt den Kegel dem fliehenden Ziel folgen. Wer schon draußen steht, gilt als getroffen:
  Selbstschutz und Flächenabwehr gehen umsonst, und die Sperre beim Wirken hält einen Zauber zurück, ohne dass es nötig
  ist. Wer im wahren Kegel steht und nicht Ziel ist, kann als sicher gelten, etwa hinter dem Ziel aus Sicht des
  Wirkenden, wenn das Ziel seitlich ausweicht. (1) hilft nur bei dieser einen Aktion und veraltet mit jedem Patch. (2)
  misst, was das Spiel zeichnet, für jede Aktion. Ein Bodenkreis trifft dann, wer in ihm steht, nicht jeder nahe am
  Wirkenden: Weniger Abwehr geht ins Leere, und wer im Kreis steht, aber weit vom Wirkenden, gilt als getroffen.
  *Gewählt:* (2).
- *Gegenthese 1 (kein Defekt, ein Kegel auf ein Ziel dreht sich mit):* Die Richtung des Wirkens folgt nicht dem Ziel;
  wo sich der Wirkende dreht, liest RSR sie je Bild neu („Gegenthese 2 – Der Kegel dreht sich mit dem Wirkenden“). BossMods automatische Formen, gebaut aus Mitschnitten, rechnen genau so, und
  Module, die einem Ziel folgen, führen das eigens. Wo eine Aktion am Ende doch zum Ziel schnappt, lernt die
  Flächentabelle den Treffer weiter.
- *Gegenthese 2 (falsche Option, ein Ziel im Kegel ist immer getroffen):* Läuft das Ziel hinaus, trifft der Kegel es
  nicht mehr; so war es gemeint, als das Ziel auswich. Steht es darin, liefert die Form dasselbe Urteil wie die Richtung
  zum Ziel.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne Bewegung des Ziels und ohne Bodenkreis zeigen Richtung zum
  Ziel und Wirkrichtung dasselbe. Liefert das Spiel keinen Ort (0), gilt für den Bodenkreis der Abstand zum Wirkenden
  (Punkt „Bodenkreise“ in „Wen die Form erreicht“).
- *Preis:* Eine Aktion, deren Treffer am Ende doch zum Ziel schnappt, erreicht ein ausgewichenes Ziel nach der Form
  nicht; es verliert Selbstschutz, Sperre beim Wirken und die Flächenabwehr seinetwegen. Gelernt wird dabei nur die
  Größe, nicht ob er erreicht wird. Wie häufig solche Aktionen sind, ist unbelegt. Beim Lesen kosten Richtung und Ort
  einen Zugriff auf die Figur je Prüfung.

**Durchgerechnet an der ausgelieferten Liste** (850 Einträge, Spieldaten über xivapi, 29.09.2026): 550 Kreise
um den Wirkenden, davon 509 größer als 30 y — die erreichen im Kampf ohnehin jeden, der Trefferkreis ändert
dort nichts; 41 bis 30 y, bei denen er entschied. Kreise mit Reichweite: 70 auf Spieler gerichtet,
54 Bodenkreise, 26 um den Wirkenden, zusammen 150 (die Zählung nannte 152; welche Zahl stimmt, ist ohne
Neuzählung unbelegt); 5 Linien auf ein Ziel. Die übrigen gut 140 Einträge sind hier nicht aufgeschlüsselt.

**Marker:** Es zählen nur Marker auf ihm oder einem Mitglied seiner eigenen Gruppe, Duty-Support-Begleiter
eingeschlossen, gleich wie „Heal and raise party NPCs" steht (A220). Das gilt für die Flagge (`IsCastingAreaVfx`, eine
Upstream-Erkennung, die ohne diese Grenze jeden Marker in Reichweite liest) und für den Selbstschutz. Grund: Ein Stack
auf einem Mitglied einer anderen Allianzgruppe trifft keinen von ihnen; ohne die Grenze öffnete er ihre
Gruppenminderungen und seinen Selbstschutz. Für den Selbstschutz zählt ein Stack-Marker in der eigenen Gruppe als
„erreicht ihn" (wer stackt, wird getroffen); ein Spread-Marker zählt nur auf ihm selbst. Deshalb gehört jeder Markerpfad
genau einer Art an – Tankbuster, Stack oder Spread –, sonst gilt er als die zuerst gefragte: Upstream führte im M9 den
Spread von Aetherletting (`x6r9_loc01_t0a1`, Lockon 655) auch als Stack, und ein Spread auf einem anderen Mitglied
öffnete seinen Selbstschutz (A394). Die Arten sind am Lockon-Blatt und an den Icon-Namen in BossMod belegt;
`check_marker_lists.py` hält sie in der CI getrennt.

**BossModReborn-Raidwide (A273):** Eine Raidwide-Vorhersage öffnet Flagge und Selbstschutz nach derselben
Unterscheidung, gelesen an ihrer Maske der Getroffenen; die Regel, ihre Grenzen und der Fall der unbekannten Maske
stehen in Konzept 08, „Wann eine BossModReborn-Vorhersage ihn betrifft“.

**Tankbuster und die Einzelabwehr der Schadensausteiler (A220):** Ein angekündigter BossModReborn-Tankbuster öffnet sie,
wenn er ihn trifft. BossModReborn sagt das selbst: Jeder Eintrag seiner Trefferliste nennt die Getroffenen (Konzept 08, „Wann eine
BossModReborn-Vorhersage ihn betrifft“, Absatz „Die ganze Trefferliste“). Kommt die Ansage nur aus der Zeitleiste, die
niemanden nennt, gilt eine Näherung: Getroffen ist er, wenn in der Gruppe kein lebender Tank ist. Allein
diese Näherung öffnete Radiant Aegis für einen Tankbuster auf einem Tank, den RSR nicht als Gruppenmitglied zählte — ein
Duty-Support-Tank bei ausgeschaltetem „Heal and raise party NPCs". Die Rolle eines NPC in der
Gruppe liest RSR aus zwei Quellen (A1380): zuerst aus dem Job, den die Figur selbst trägt (`ClassJob`), und wo sie keinen
nennt, aus der Gruppenliste des Clients (`InfoProxyPartyMember`, FFXIVClientStructs 0db4247b, 08.12.2026), Zeile mit der
Id der Figur.
- *Im Kampf:* Wird der Tank im Duty Support nicht erkannt, gilt die Gruppe als ohne Tank. Dann öffnet jeder angesagte
  Tankbuster ohne genannten Getroffenen die Einzelabwehr der Schadensausteiler, und Radiant Aegis fehlt beim nächsten Raidwide.
  Ein Heiler heilt ihn außerdem nach den Schwellen eines Schadensausteilers.
- *Belegt:* In 27 Mitschnitten tragen verbündete NPCs in Soloinstanzen und Geschichtsinhalten ihren Job an der Figur
  (Jullus, Alisaie, Soldaten; das Feld der Mitschnitte). Ein Duty Support kommt darin nicht vor; ob dessen Figuren ihn
  tragen, bleibt unbelegt. Zwei andere Rotationswerkzeuge lesen für sie die Gruppenliste, ein Hinweis, keine Spielquelle.
- *Warum beide:* Trägt die Figur den Job, ändert sich nichts. Trägt sie ihn nicht, entscheidet die Liste. Findet sich dort
  keine Zeile mit ihrer Id, bleibt sie ohne Rolle, wie ohne diese Regel.
- *Messmittel:* `DefenseTrace.log` schreibt „party NPC … role read from the party list“ einmal je Figur und Gebiet.

**Das Ziel, das eine Rotation selbst setzt (A1700):** Wählt eine Rotation ihr Ziel selbst und fragt die Aktion nur nach ihrer
Bereitschaft – die Beiruta-Heiler über `BeirutaAccretion.TryUseOn`, das `CanUse` mit `TargetType.Self` ruft und danach das Ziel setzt –,
urteilt jede zentrale Regel über das Ziel, das die Aktion bekommt, nicht über den Spieler (`IBaseAction.AimedAt`). *Ohne das im Kampf:* Bei
einem Tankbuster auf den Tank hielt die Regel unten Excogitation, Protraction, Exaltation, Celestial Intersection, Divine Benison,
Aquaveil, Haima, Taurochole und Krasis für Schutz des Heilers, den der Treffer verfehlt, und wies sie ab; ebenso wies der Durchlauf für ein Mitglied in der
kritischen Klasse (`MissesTheCriticalMember`) jede Heilung auf genau dieses Mitglied ab. *Verworfen:* die Regeln für diesen Aufruf
abzuschalten – dann ginge auch, was sie zu Recht halten; und die Rotationen umzustellen, die Upstream gehören.

**Selbstschutz in jedem Abwehrpfad, zentral (A233):** Eine Aktion, die nur den Spieler schützt, fällt in der Flächen-
und in der Einzelabwehr nur, wenn der Treffer, der den Pfad geöffnet hat, ihn erreicht. „Nur den Spieler" liest
`BaseAction.CanUse` aus Spieldaten und Zielwahl: Das aufgelöste Ziel ist er selbst, und die Aktion hat keinen
Wirkradius. Darunter fallen Schutzwall, Verdammnis/Rachsucht (Damnation/Vengeance), Urimpuls/Urinstinkt
(Bloodwhetting/Raw Intuition) auf sich, Abtausch, Sentinel/Guardian, Bulwark, Shadow Wall, Nebula, Camouflage, Holmgang
und The Blackest Night oder Heart of Corundum mit Ziel „Self". Holmgang wirkt RSR immer auf ihn selbst
(`ModifyHolmgangPvE`: `TargetType.Self`), obwohl das Spiel auch einen Gegner als Ziel annimmt, der dann gefesselt wird;
die Lesart erfasst es damit in jedem Fall. Frei bleiben, was andere oder den Gegner trifft: Reflexion
(Wirkradius 5), Abschütteln, Divine Veil, Passage of Arms, Dark Missionary, Heart of Light, Intervention, Heart of
Corundum auf das Tankbuster-Ziel, Nascent Flash. Ein Befehl des Spielers (Makro „Defense") wird nicht geprüft.

- *Anlass* (sein Protokoll vom 30.09.2026, Krieger, Build ad73a6a5c): Bei angekündigten Tankbustern auf zwei andere
  Spieler, die BossModReborn mit „hits you False" meldete, fielen Verdammnis und Schutzwall (19:47:08) sowie Schutzwall
  und Abtausch (19:45:03); Verdammnis und Schutzwall auch bei „hits you unknown" vier Sekunden vor dem Buster auf den
  ersten der beiden (19:43:11). Für den Buster auf ihn selbst waren Verdammnis (120 s) und Schutzwall (90 s) damit
  verbraucht. Ursache: Der Tankzweig von `ShouldAddDefenseSingle` öffnet die Einzelabwehr für jeden angekündigten
  Tankbuster und für jeden Cast eines Gegners auf sein eigenes Ziel, gleich wen er trifft. Der Pfad bleibt so offen
  (Punkt „Warum nicht die Flagge sperren“); gesperrt wird die Selbstschutz-Aktion: bei „hits you False" über die Maske,
  bei „hits you unknown" über die Lage (Punkt „Unbekannte Maske beim Tank“).
- *Flächenpfad:* „erreicht ihn" ist `AreaHitReachesPlayer`. Die Rotationen fragen es nicht ein zweites Mal: Eine
  eigene Abfrage in `SAM_Reborn` und `SMN_Reborn` galt auch unter seinem Befehl und ließ Tengentsu, Third Eye und
  Radiant Aegis dort aus (entfernt, A271). Außerhalb des Abwehrpfads fragt `SMN_Reborn.RadiantAegisDueBeforeDemi`
  selbst, weil dort keine zentrale Prüfung läuft.
- *Einzelpfad:* „erreicht ihn" ist `SingleHitReachesPlayer`: ein Tankbuster-Marker auf ihm oder ein gelisteter
  Tankbuster auf ihn; beim Tank zusätzlich ein Cast, den ein Gegner auf den Spieler als sein Ziel wirkt, und die
  Pull-Regel (mindestens `AutoDefenseNumber` Gegner bis 3 y auf ihm, die ihn angreifen, Gesundheit unter
  `HealthForAutoDefense`); ein angekündigter BossModReborn-Tankbuster, wenn seine Maske ihn trifft. Ist die Maske
  unbekannt, entscheidet beim Tank die Lage (nächster Punkt), bei allen anderen zählt sie nur ohne lebenden Tank (A220).
  Beim Nicht-Tank zusätzlich ein gemessener Zauber, den ein Gegner gezielt auf ihn
  wirkt und der Minderung lohnt (A540, Absatz „Auf einen Nicht-Tank gezielt").
- *Unbekannte Maske beim Tank* (A1373): Wen der Tankbuster trifft, bleibt offen, wenn nur die Zeitleiste ihn ansagt, und bei einer Fassung von
  BossModReborn vor 7.5.8.40 auch, solange davor ein Raidwide steht; ab dieser Fassung nennt die Trefferliste jeden Getroffenen (Konzept 08, Absatz „Die ganze
  Trefferliste“). Zwölf Spuren mit älteren Fassungen: Im Fenster der Einzelabwehr war der Getroffene in 70 von 569 Zeilen unbekannt. Er zählt dann als nicht getroffen, wenn ein anderer
  lebender Tank in der Gruppe ist und die Lage auf diesen zeigt; sonst gilt der Treffer als seiner:
  1. Ein Tankbuster-Marker oder ein bekannter Tankbuster zielt auf ein anderes Mitglied, keiner auf ihn, und die Form
     keines solchen Wirkens erreicht ihn.
  2. Ohne solches Zeichen: Kein Gegner greift ihn an, und einer greift den anderen Tank an.
  - *Im Kampf:* Der Boss schlägt auf den anderen Tank, Raidwide in 2,6 s, Tankbuster in 2,9 s. Verdammnis und Schutzwall
    bleiben für seinen eigenen Tankbuster. Nennt BossModReborn den Getroffenen, folgt die Abwehr der Nennung.
  - *Selbstprüfung:* Trifft ihn ein Tankbuster, während die Regel ihn dem anderen Tank zuschrieb, gilt eine unbekannte
    Maske im selben Gebiet wieder als Treffer. Die Spur nennt Zuschreibung und Fehlschlag.
  - *Preis:* Ein Tankbuster auf den Zweiten der Feindesliste oder ein geteilter ohne Wirken, dicht hinter einem Raidwide,
    trifft ihn einmal je Gebiet ohne die eigenen Mittel, wenn nach dem Raidwide kein Einschub mehr bleibt.
  - *Optionen:* (0) unbekannt zählt immer: verbraucht 120 s und 90 s für einen fremden Treffer. (A) nur das angegriffene
    Ziel: übersieht den Marker auf ihm. (B) Marker, Wirken, dann Angriffsziel, mit Selbstprüfung: gewählt.
  - *Falsifikation:* *Kein Defekt?* Widerlegt durch den Anlass um 19:43:11. *Option falsch?* Für den Zweiten der
    Feindesliste ja, einmal, siehe Preis. *Ausgeliefert, und nichts ändert sich?* Allein als Tank und außerhalb des
    Fensters, gewollt.
  - *Ausgenommen:* der Schutz nach einer Wiederbelebung und die Abwehr ohne lebenden Heiler. Dort ist die vorsichtige Seite,
    den Treffer als seinen zu zählen.
- *Warum nicht die Flagge sperren:* Die Einzelabwehr eines Tanks trägt auch die Hilfe am anderen Tank — Intervention,
  Urflackern, The Blackest Night und Herz des Korunds auf das Ziel eines Tankbusters (Konzept 09,
  „Hilfe für das Ziel eines Tankbusters", A328), Reflexion auf den Gegner. Eine Sperre der Flagge nähme diese Hilfe mit;
  gesperrt wird deshalb die Selbstschutz-Aktion, nicht der Pfad.

**Anlass, seine Beobachtung zu Radiant Aegis (28.09.2026, erneut 29.09.2026):** Radiant Aegis fällt bei Tankbustern auf
den Tank, auch wenn er weit weg steht. Welche Quelle in seinem Fall die Abwehr öffnete – die Form, ein Marker (Stack-
und Spread-Marker ohne Abstand) oder BossModReborn (ein Modul, das einen Tankbuster als Raidwide meldet) –, lässt sich
nicht mehr feststellen. In den Spuren vom 09. bis 22.12.2026 kam der Fall nicht vor: Dort fiel Radiant Aegis 88-mal,
davon 14-mal über die Einzelabwehr, und in diesen 14 Fällen erreichte der Treffer ihn selbst – zwölfmal, weil kein Heiler mehr lebte
und ein Gegner ihn angriff, je einmal bei einem Tankbuster-Marker und einer Vorhersage auf ihn. Jede der drei Quellen prüft
der Selbstschutz zentral; welche öffnete, schreibt `DefenseTrace.log` („Protokoll der Abwehrentscheidungen“) samt der Angabe, ob der
Treffer ihn erreicht.

**Selbst gemessen, ob ein gelisteter Cast den Spieler erreicht (A205, Option
„Skip area defence for casts that missed you", ab Werk an):** Der Effekt-Handler hält je gelisteter Aktion fest, ob ihre
letzte Landung dem lebenden Spieler einen Treffer brachte (fällt sie, während er tot ist, bleibt der Vermerk, wie er
war, denn sie sagt nichts über ihn): Schaden jeder Höhe, auch geblockt, pariert oder von einer
Barriere geschluckt, oder einen Treffer, den Unverwundbarkeit, Ausweichen oder Widerstand abwies (Effektarten 1–3, 5–7
und teilweise Unverwundbarkeit, nicht nur Art 3; A211). Dazu hält er fest, ob
die Landung mindestens zwei andere Mitglieder traf. Mit der Option öffnet ein Cast, der ihn zuletzt verfehlte, seine
Flächenabwehr nicht — ausgewichen oder auf jemand anderen zentriert —, bis er ihn wieder trifft, außer er traf dabei
mindestens zwei andere: Dann steht die Flagge für die Gruppe (A1312). Ein auf ihn gewirkter Cast zählt immer. Nur die
Abwehr liest es (`IsHostileCastingAOEForMyDefense`); Vorab-Heilung und Gefährdungsprüfung behalten die Sicht der Gruppe.

*Warum die Landung und nicht nur die Form:* Trifft ein Frontalkegel Tank und zwei Nahkämpfer, der Gelehrte dahinter aber
nie, brauchen die drei Sacred Soil oder Expedient von ihm. In zwölf Spuren vom Dezember 2026 verfehlten 278 von 2.095
Landungen gelisteter Casts ihn; 18 davon trafen mindestens zwei andere (Schlangenpeitsche, Abyssalriss, Äthermodynamik,
Hammerschlag und weitere), und bei der nächsten Landung derselben Aktion war es in neun von zehn Fällen wieder so. Fünf trafen genau ein anderes Mitglied, 255
niemanden, 142 von 148 danach wieder niemanden: Für sie bleibt die Abwehr geschlossen, wie die Option es will.
Die Form allein sagt das nicht; sie nennt auch Wind-ups, die niemanden treffen, gruppenweit.

*Selbstschutz bleibt zu:* Steht die Flagge für andere, obwohl der Cast ihn zuletzt verfehlte, gehen nur Aktionen, die die
Gruppe schützen; Radiant Aegis, Tengentsu und die Einzelabwehr der Schadensausteiler fragen unter der Option auch, ob ein
Cast ihn zuletzt traf (`DataCenter.AreaHitReachesPlayerForDefense`). *Verworfen:* die Option streichen – sie spart bei den
255 leeren Landungen, abgesehen von der ersten je Aktion und Sitzung, eine Abklingzeit, wo eine bereit war; die Gruppenfrage allein an der Form – sie öffnete die Abwehr bei jedem Wind-up
wieder. *Preis:* Wechselt eine Aktion ihr Ziel, fällt einmal eine Gruppenminderung ohne Treffer. Der Messwert gilt je Sitzung.

**Eine Landung, die niemanden aus der Gruppe traf, trägt keinen Treffer** (A272). Zehn gelistete Aktionen landen in
seinen Protokollen vom 04.–10.10.2026 auf dem Wirkenden selbst (`CastType` 1, `EffectRange` 0;
„1 targets, 0 party members reached"; gezählt wird jeder erreichte, nicht nur jeder beschädigte, A366). Bei
Head-splitting Roar (43578) trifft eine halbe Sekunde später die gleichnamige 43579 die Gruppe mit 1–22 %; bei den
übrigen neun trifft niemanden etwas. Eine solche Landung steht deshalb zunächst als „verfehlt"; folgt vor der nächsten
Landung derselben Aktion und vor Kampfende eine gleichnamige Aktion mit Treffer auf die Gruppe, gilt sie als ihre
Landung: Erreicht sie ihn, steht „erreicht", und ihr Anteil misst die gelistete Aktion
(`Watcher.RecordFollowUpOfEmptyLanding`, Protokollzeile „follow-up of"). Im Kampf: Der Folgetreffer bekommt wieder die
Flächenabwehr, und der Cast wird bewertet; der Folgetreffer ist selbst ein Wirken mit Wirkzeit (43579: 5,5 s gegen 5,0 s
des Wind-ups), die Regel für mehrteilige Angriffe, die nur gleichnamige Zeilen ohne Wirkzeit zählt, greift deshalb
nicht; ein Wind-up ohne Folgetreffer bleibt ausgelassen. Verknüpft wird über den Namen, nicht über den Wirkenden, weil
der Folgetreffer von einer anderen Figur kommt; eine Frist gibt es nicht, die nächste Landung und das Kampfende
begrenzen die Zuordnung.

**Ein Folgetreffer unter anderem Namen zählt innerhalb eines GCDs.** Zeromus wirkt Heimweh (#35610); die Landung trifft
niemanden, und 0,8 s später beginnt eine Reihe von Treffern namens Impakt (#35612 bis #35614) auf alle acht. Über den
Namen allein stünde Heimweh ab der ersten Landung als „verfehlt“, und ab dem zweiten Wirken fehlte die Flächenabwehr vor
einem Raidwide, den sonst nichts ankündigt.
- *Regel:* Trifft nach einer leeren Landung eine Aktion der Gegnerseite ohne eigene Wirkzeit mindestens zwei
  Gruppenmitglieder, bevor ein GCD vergangen ist, gilt sie wie ein gleichnamiger Folgetreffer. Hat die leere Landung schon
  einen gleichnamigen, bleibt es bei dem. Folgen dem ersten solchen Treffer weitere seines Namens, je binnen eines GCDs,
  gehören auch sie dazu: Impakt trifft mehrmals, und die Tabelle braucht die Summe.
- *Warum so eng:* Eine Aktion mit eigener Wirkzeit kündigt sich selbst an. Ein Treffer auf ein Mitglied ist meist ein
  Autoangriff. Je länger die Frist, desto eher hängt an der leeren Landung ein fremder Treffer.
- *Gemessen* (34 Mitschnitte vom Dezember 2026): 373 leere Landungen aus 60 gelisteten Aktionen. Binnen drei Sekunden
  folgte bei 21 ein gleichnamiger Gruppentreffer, bei Heimweh einer unter anderem Namen, und keine der übrigen bekäme
  durch diese Regel einen falschen.
- *Preis:* Trifft doch einmal ein fremder Treffer ohne Wirkzeit zwei Mitglieder in diesem GCD, bleibt die Abwehr vor einem
  Wind-up offen, der nichts bringt: eine Abklingzeit je Wirken, bis eine leere Landung ohne Folgetreffer es wieder ändert.
- *Falsifikation:* *Kein Defekt?* Heimweh widerlegt das. *Option falsch?* Den Vermerk bei jedem Wind-up offen zu lassen,
  hielte die Abwehr auch vor den Wind-ups offen, denen nie etwas folgt. *Ausgeliefert, und nichts ändert sich?* Beim ersten
  Wirken je Sitzung, denn da öffnet schon die Form.

**Als „trifft niemanden" gespeichert wird eine leere Landung nicht** (A275; sein Hinweis vom 13.10.2026, die
Tabelle decke solche Flächen ab). Die Tabelle führt nur Anteile über null, weil ein Treffer ohne Schaden sagt, dass
etwas ihn aufhielt, nicht, dass er harmlos ist. Für die neun Wind-ups ohne Folgetreffer lässt „Skip area defence for
casts that missed you" seine Flächenabwehr ab der zweiten Landung je Sitzung ohnehin weg. Gespeichert gewönne das
eine Abwehr je Sitzung und Aktion; es kostete diese Abwehr dort, wo der Folgetreffer später kommt als nach einem GCD und
unverknüpft bleibt, und mit der Option aus jede.

**Casts unsichtbarer Helfer zählen wie die sichtbarer Gegner** (A277). Viele Raidwides löst ein nicht anvisierbarer
Helfer aus, oft mit einer anderen Id als der sichtbare Cast des Bosses (Akhmorning, „Raiding Fundamentals“, 02.10.2026:
die Quelle einer Wirkung, die nach dem Zauber eintritt oder weiterläuft, ist wahrscheinlich eine unsichtbare, nicht
anvisierbare Figur;
dass ein Debuff auf dem Boss deren Schaden meist nicht mindere, ist an 27 Mitschnitten widerlegt, Konzept 08,
„Gegner-Debuffs am Tankbuster und am Raidwide“). Ebenso wirkt ein Boss außerhalb des Felds seine Raidwides nicht
anvisierbar. Die Flächenerkennung liest deshalb
neben der Gegnerliste jede nicht anvisierbare Figur der Gegnerseite – Kämpfer (`BattleNpcSubKind.Combatant`), Teil eines
Gegners (`BNpcPart`), Helfer (Unterart 11, in FFXIVClientStructs ohne Namen, bei BossModReborn `Helper`) oder ohne
Unterart, und kein Gruppenmitglied (`ObjectHelper.IsEnemySideFigure`, A327, A334) –, solange sie eine Aktion der
Flächenliste wirkt (`DataCenter.AreaCasters`, gebaut in `TargetUpdater.UpdateAreaCasters`); alle Leser gehen darüber:
die Flächenflagge, „erreicht ihn", der große Cast, die unbewertete Erkennung, die eigene Flächenabwehr und das Protokoll
(„(untargetable)"). Der Effekt-Handler lässt dieselben Quellen durch und dazu jede anvisierbare Figur der Gegnerseite,
deren Aktion ein Gruppenmitglied erreicht (eine Wache ist auch ein Kämpfer, trifft aber nie die Gruppe); also wird ihre
Aktion aufgenommen, sobald sie jedes Gruppenmitglied trifft, und gemessen wie jede andere (A327). Grund (Fall A327, als
beides nur Kämpfer las): Im Protokoll vom 18.10.2026 kamen alle 47 Treffer des Dungeonbosses Hammerschädel aus Figuren,
die keine Kämpfer waren – keiner wurde gemessen, Impakt und Bebende Walze kamen nie in die Liste, und der
Tankbuster-Marker vor Hitzesublimierung (89 % seiner LP) galt als Marker ohne Treffer. Im Kampf, sein Protokoll vom
13.10.2026: Shinryus Meteoreinschlag (#50283, 5 s Wirkzeit, Kreis 60 y) wirken fünf Lichtsphären, jede trifft die ganze
Gruppe; ihn trafen je Welle bis zu 65 % zusammen, und keine Abwehr öffnete, weil die Sphären nicht anvisierbar sind und
für Shinryu Unreal kein BossModReborn-Modul lief. BossModReborn führt eines (`Un5Shinryu`, 7a157cc, 13.12.2026); es
kennt Meteoreinschlag als Kreis von 60 y mit Schaden nach Abstand. Mit dem Lesen nicht anvisierbarer Figuren kommt die
Aktion unter „Record enemy AoE actions" beim ersten Treffer auf alle in die Liste, und ab der nächsten Welle öffnet der
Cast die Abwehr, mit Modul und ohne. Als Beleg der Feindseligkeit dient die Liste selbst: Eine Id steht dort, weil sie
die ganze Gruppe beschädigt hat, weil Upstream sie führt oder weil cactbot oder BossModReborn sie als Raidwide nennt
(„Die mitgelieferten Listen: Upstream, cactbot und BossModReborn“); Reichweite und Sicht prüft die Reichweitenprüfung des Casts, weil
ein Helfer dort steht, wo seine Fläche liegt.

**Grenzen:** Ein Helfertreffer ohne eigene Wirkzeit (Schaden „no cast", etwa Hail of Hellflares bei Necrophobia) bleibt
unsichtbar für die Casterkennung; sein sichtbarer Cast bleibt unbewertet, die Zählung weist ihn aus. Treffen mehrere
Helfer zugleich oder kurz nacheinander mit derselben Id, zählt ihre Summe je Mitglied als ein Angriff
(„Eine Serie zählt als ein Angriff“); Shinryus Meteoreinschlag steht so mit dem, was eine Welle ihn traf, nicht mit dem
Anteil einer Sphäre. Treffer, die je Helfer eine andere Id tragen, summiert die Serie nicht, weil sie je Id gilt.

**Ein anvisierbarer Gegner, den die Gegnerliste ausschließt, zählt ebenso** (A566). Die Gegnerliste
(`AllHostileTargets`, Upstream) lässt einen Gegner aus, der unverwundbar ist (Konzept 03, „Unverwundbare Gegner: erkennen und
bannen“), außer Sicht oder weiter als 48 y steht oder auf der Liste „Don't target" steht: Er ist kein Ziel für
Angriffe. Seine Casts treffen die Gruppe trotzdem. `AreaCasters` nimmt deshalb neben den nicht anvisierbaren Figuren
jede anvisierbare Figur der Gegnerseite auf, die das Spiel als feindlich führt (`IsEnemy`), nicht in der Gegnerliste
steht und eine gelistete Aktion wirkt oder auf ihr eigenes Ziel wirkt – der Rückfall, der beim Tank auch ein ungelistetes Wirken
als Schlag auf ihn liest (A1846) –; sie zählt nicht als Helfer (`AreaCastHelperIds`), und angegriffen wird sie
weiterhin nicht. Ohne das öffnete ein Boss hinter einer Unverwundbarkeit, der einen gelisteten Flächenangriff oder
Tankbuster wirkt, keine Abwehr und keine Vorausheilung. Belegt ist, dass ein Gegner unter Unverwundbarkeit gelistete
Casts wirkt: sein Mitschnitt vom 26.10.2026 (Ultima-Waffe: Irdene Ewigkeit 32,7 s unter Unverwundbar, Klingenwind 27,7 s
unter Sturmwall). Beide brachen mit der Phase ab, Schaden entstand keiner; das ist der Preisfall der Gegenthese. Dass
ein solcher Cast landet, zeigt keiner seiner Mitschnitte; die Regel steht für diesen Fall, weil dort ohne sie keine
Abwehr öffnet. *Gegenthese:* Ein Phasen-Enrage, der abbricht, sobald die Adds fallen, öffnet die Abwehr in seinem
Minderungsfenster umsonst. Preis benannt: nur wenn er gelistet ist und die Phase erst in den letzten Sekunden fällt;
landet er, ist die Abwehr das Einzige, was noch zählt. *Gegenthese 2:* Ein Gegner außer Sicht wird gelesen. Widerlegt:
Reichweite und Sicht prüft die Reichweitenprüfung des Casts, wie bei Helfern.

**Tankbuster und Rückstöße von Helfern zählen ebenso** (A303). `AreaCasters` nimmt einen nicht anvisierbaren Kämpfer
auch auf, solange er eine Aktion der Tankbuster- oder der Rückstoßliste wirkt oder einen Tankbuster, den die
Tankbuster-Tabelle gemessen hat (`DataCenter.IsListedHostileCast`); auch hier ist die Liste der Beleg der
Feindseligkeit. Darüber lesen die Tankbuster-Erkennung (`IsHostileCastingToTank`, `IsHostileCastingTankBusterAtMe`), die
Vorhersage des Tankbuster-Plans (`TankbusterForecast`) und die Rückstoßerkennung (`AreHostilesCastingKnockback`). Für
einen Helfer zählt nur ein gelisteter Tankbuster: Der Rückfall „ein Gegner wirkt auf sein eigenes Ziel" liest den
Angriff eines anvisierbaren Gegners auf den, den er bekämpft, und ein Helfer hat daran keinen Teil. Den Rückstoß
beantwortet RSR damit, wie der Text von „Use anti-knockback actions" zusagt, nach der Liste; der Weg über BossModReborn
tut das für angekündigte Rückstöße von Helfern ebenso. Ein Rückstoß, den die Mechanik braucht, ist durch die Liste so
wenig geschützt wie bei einem anvisierbaren Gegner; die Liste ist von Hand bearbeitbar.

**Was nur ein Schritt vermeidet, liest jeden wirkenden Gegner, gelistet oder nicht** (A750). Neben `AreaCasters` führt
`TargetUpdater.UpdateAreaCasters` im selben Durchlauf `DataCenter.CastingEnemies`: jeden Gegner der Gegnerliste, der
wirkt, und jede andere wirkende Figur der Gegnerseite (`IsEnemySideFigure`), anvisierbar oder nicht, ohne die Liste als
Beleg. Darüber lesen die Fragen, die nur die Form und den Zeitpunkt eines Casts brauchen: der Treffer, dem ein Schritt
entgeht, vor Limit Break, Kanal und KI-Weg (`RaiseProtection.FirstDodgeableWithin`) und vor einem Zauberbeginn
(`MovementLock.CertainDodgeableWithin`), und das Fenster um einen Treffer auf ihn (`RaiseProtection.FirstWithin`,
`FirstAfter`), nicht nur über die Gegnerliste (A750). Viele Flächen eines Bosskampfs wirken aber Helfer, und
ausweichbare kommen selten in die Liste, weil ihnen meist jemand ausweicht. Ohne Modul von BossMod blieben sie über die
Gegnerliste allein allen vier Fragen unsichtbar.
- *Im Kampf:* Ein Heiler, der ohne Modul allein in der Kreisfläche eines Helfers steht, startet dort kein Limit Break.
  Mit „Lock movement while casting" hält RSR ihn dort nicht fest. Ein Zauber, den ein Schritt aus der Fläche bräche,
  beginnt nicht, solange er geht.
- *Warum ohne Listenbeleg:* Hier entscheidet die Asymmetrie anders als bei der Abwehr. Ein Helfer-Cast, den RSR
  fälschlich liest, verzögert ein Limit Break oder einen Kanal bis nach dem Treffer, oder er gibt die Bewegung frei. Ein
  übersehener lässt den Spieler in der Fläche stehen. Die Abwehrflaggen bleiben bei `AreaCasters`: Dort kostet ein
  Fehlgriff eine Minderung, die später fehlt.
- *Auch der letzte Ausweg der Heiler* liest `CastingEnemies` (Konzept 07, „Ungelistete Flächenwürfe im letzten Ausweg“,
  A1077): Ein ungelisteter Wurf, der ein Mitglied unter der Schwelle der Vollheilung erreicht, gibt sie frei. Die
  Asymmetrie ist dieselbe wie bei der Abwehr – ein Fehlgriff kostet eine Benediktion, die später fehlt –, doch der
  übersehene Wurf kostet hier ein Leben (am 13.12.2026 den Tank), und gefragt wird nur für ein Mitglied, das schon unter
  der Schwelle steht.
- *Preis:* Eine Figur der Gegnerseite ohne Gruppenzugehörigkeit, deren Cast den Spieler erreicht, aber nicht trifft,
  etwa ein Verbündeter in einer Soloinstanz, zählt mit. Das Limit Break wartet dann bis zum Ende ihres Casts. Belegt ist
  kein solcher Fall.
- *Gegenthese – ein ungelisteter Raidwide eines Helfers sperrt das Limit Break:* Das gilt bis zu seinem ersten Treffer,
  wenn er dann in die Liste kommt („Record enemy AoE actions“ an, Gruppe ab vier); danach sagt die Form „erreicht alle“,
  und er sperrt nicht mehr (Abschnitt „Raidwide oder ausweichbare Fläche“). Für einen ungelisteten Cast eines
  anvisierbaren Bosses gilt es ebenso. Bleibt er ungelistet – Option aus, Gruppe unter vier, Kreszentia allein –, gilt der
  nächste Punkt.
- *Ungelistet und unausweichlich* (A1377): Ein ungelisteter Cast hält Limit Break, Kanal und die Sperre der Bewegung nicht
  mehr auf, wenn zwei Bedingungen zusammen gelten:
  - *Er traf den Spieler in dieser Sitzung schon, ohne ihn zu töten:* Der gemeldete Betrag, der Teil hinter der Barriere, lag unter seinen LP. Das ersetzt den Beleg, den sonst die Liste gibt.
    Beim ersten Auftreten wird gewartet: Eine Fläche, vor der nur ein Sichtschutz rettet, hat dieselbe große Form.
    Verfehlt ihn danach eine Landung, während er lebt, und trifft ihn binnen eines GCDs keine zweite derselben Aktion (Helfer treffen die Mitglieder oft mit je einem eigenen Wirken), hat er einen Ausweg gefunden: Die Aktion zählt für den Rest der
    Sitzung als vermeidbar, auch nach einem weiteren Treffer.
  - *Niemand kommt mehr hinaus.* Die Form ist ein Kreis, und der Weg bis zu seinem Rand ist länger, als der Spieler in der
    Restzeit läuft (Geschwindigkeit wie in der Fallreihenfolge, von BossModReborn oder gemessen); oder das Blatt nennt
    keine Reichweite, dann trifft er alle. Kegel, Ringe und Linien haben einen nahen Rand und zählen weiter als ausweichbar.
  - *Im Kampf:* Allein in Kreszentia wirkt ein Boss alle 40 s einen Raidwide mit 60 y und 5 s Wirkzeit. Der Rand liegt
    50 y entfernt, der Spieler läuft rund 30 y. Ab dem zweiten Mal wartet das Limit Break nicht mehr.
  - *Optionen:* (0) weiter warten: bei jedem Wirken ein verspäteter Limit Break. (A) „erreicht jedes lebende Mitglied“:
    Stehen alle dicht beisammen in einem kleinen Kreis, gälte er als unausweichlich, und das Limit Break hielte den Spieler
    darin fest; allein gibt es kein Mitglied zum Vergleich. (B) Treffer und Weg zum Rand: gewählt, trägt auch allein.
  - *Preis:* Überlebt er eine Fläche, vor der nur ein Sichtschutz rettet, wartet das Limit Break beim nächsten Wirken
    nicht auf seinen Weg dahin; steht er dann hinter der Deckung, ist der Irrtum für die Sitzung beendet. Eine Fläche
    ohne Rand, deren Schaden mit dem Abstand sinkt, zählt nach dem ersten überlebten Treffer als
    unausweichlich, wie eine gelistete. Ohne bekannte Geschwindigkeit bleibt es beim Warten.
  - *Falsifikation:* *Kein Defekt?* Vier Mitspieler und die Aufzeichnung decken den Fall, allein deckt ihn nichts. *Option
    falsch?* Der kleine Kreis scheitert am Weg, der Sichtschutz am ersten Auftreten, am tödlichen Treffer und an der ersten
    Landung, die ihn verfehlt.
    *Ausgeliefert, und nichts ändert sich?* In Gruppen ab vier mit Aufzeichnung, dort greift die Liste.
- *Kosten:* Der Durchlauf über die Objekttabelle läuft ohnehin jedes Bild; hinzu kommt ein Eintrag je wirkender Figur.
  Die drei Sammlungen (`AreaCasters`, `AreaCastHelperIds`, `CastingEnemies`) werden je Bild geleert und wiederverwendet;
  der Durchlauf legt keine davon je Bild neu an (A750; Konzept 24, „Speicher“).
- *Falsifikation:* Nullvariante ist die Gegnerliste allein. *Kein Defekt:* widerlegt – ohne Modul blieben Helferflächen
  allen vier Fragen unsichtbar, und ein Heiler startete in ihnen ein Limit Break.
  *Option falsch:* die Gegenthese des ungelisteten Raidwides; sie hält nur für sein erstes Auftreten. *Ausgeliefert, und nichts ändert sich:* bei einem Wirkenden, der weder in der Gegnerliste
  steht noch eine Figur der Gegnerseite ist; er bleibt allen vier Fragen unsichtbar.

**Ein gelisteter Rückstoß zählt nur, wenn er den Spieler erreicht** (A701, alle Rollen: Surecast und Arm's Length, 120 s
Abklingzeit). Die Rückstoßflagge fragt wie die Flächenabwehr (A218), ob die Form des gelisteten Zaubers den Spieler
erreicht (`AreaCastReaches`): Kreis und Linie genau, Kegel und Ring als voller Kreis, soweit das Omen keinen Winkel und
keinen Innenradius nennt, ein auf ein Ziel gewirkter Zauber nur, wenn er auf ihn zielt. *Seine Meldung* (11.11.2026):
„es wird antirückstoß verwendet, obwohl kein rückstoß da war (whm)". *Gemessen* an seinen Mitschnitten vom
10. und 11.11.2026, zwölf Surecasts: neun galten einem Rückstoß oder Zug, der ihn erreichte – Zugstrahl (zweimal),
    Eald'narches Rückstoß #44823, Flutwelle (zweimal, BossMods Zeitleiste), Ätherknall (zweimal, Zeitleiste), Aetherial
    Pull in Babil (zweimal, Zeitleiste; ein Zug von 30 y auf einen Spieler, BossModReborn `D023Anima`, 2087153c2,
    11.11.2026: „pull 30 between centers", mit dem Hinweis auf Rückstoßschutz). Drei nicht: Ground and Pound in Babil
    (#25322, Linie 6 × 40 y, er stand nicht darin) und Tornado bei Eald'narche (#44395, traf ihn nicht), beide über die
    Liste; einer in Windurst ohne gelisteten Zauber (Winde oder Zeitleiste – welcher Weg, sagt kein Protokoll).
- *Optionen:* (a) Nullvariante: nur fragen, ob ein gelisteter Zauber im Landefenster gewirkt wird
  (`IsAnyHostileCastingKnockback`). (b) Die Reichweite wie bei der Flächenabwehr
  (`AreaCastReaches`): Kreis und Linie genau, Kegel und Ring als voller Kreis, ein auf ein Ziel gewirkter Zauber nur,
  wenn er auf ihn zielt. (c) Aus dem letzten Ausgang lernen, ob der Zauber ihn erreichte (wie
  „Skip area defence for casts that missed you"). (d) Nur BossMods Zeitleiste.
- *Abwägung im Kampf:* (a) Ground and Pound nimmt Surecast für 120 s; kommt in dieser Zeit ein Rückstoß, der ihn trifft
  – in Babil Aetherial Pull im nächsten Kampf –, fliegt er; an einem tödlichen Rand stirbt er. (b) *Stärken:* Ground and
  Pound und jede Linie oder jeder Kreis, in dem er nicht steht, lassen Surecast stehen; Aetherial Pull auf ihn zählt
  weiter, auf einen anderen nicht – ein Zug auf einen anderen bewegt ihn nicht. *Schwächen:* Kegel und Ring zählen als
  voller Kreis, soweit das Omen keinen Winkel und keinen Innenradius nennt (A731,
  „Wen die Form erreicht, aus den Spieldaten“). *Chancen:* dieselbe Prüfung, die die Flächenabwehr trägt (A218).
  *Bedrohungen:* Er tritt erst nach der Prüfung in die Form; gefragt wird jedes Bild vom vorletzten GCD vor dem
  Treffer an, solange ein Druck noch vor ihm ankommt (nächster Punkt); tritt er erst danach hinein, kommt Surecast zu spät.
  (c) gelernt aus einem Ausgang, der von seiner Position abhing – bei einer Linie, der er einmal auswich, bliebe
  Surecast beim nächsten Mal aus, auch wenn er darin steht: schlechter als (b). (d) ohne Modul nichts (Regel
  „BossModReborn", `code.md`).
- *Fenster:* Ein gelisteter Rückstoß öffnet die Flagge ab zwei GCDs vor dem Treffer, bis ein Druck nicht mehr vor ihm
  ankommt (`DataCenter.PressReachesBeforeSnapshot`), bei einem Wirken unter zwei GCDs von Beginn an; früher, wenn der nächste eigene Zauber erst nach dem letzten möglichen Druck endete (Konzept 18, Vorlaufzeiten der BossModReborn-Zeitleiste). Der Vorfilter der
  Flächen, der einen GCD vor dem Treffer schließt, ist hier zu eng: Wer einen Zauber wirkt, dessen Wirkzeit den GCD
  füllt, hat darin keinen Einschiebeplatz, und Surecast ist gerade die Aktion der Zauberer. Ein längeres Fenster kostet
  nichts: Surecast und Arm's Length wirken 6 s, jede Rolle hat nur eine davon, und gedrückt ist gedrückt.
- *Gewählt:* (b). Die Zeitleiste von BossMod bleibt daneben; sie nennt keine Getroffenen (nur die Schadensvorhersage
  führt eine Maske), und in seinen Mitschnitten traf jeder ihrer Rückstöße ihn. *Preis:* Ein Rückstoß der Zeitleiste,
  der ihn nicht erreicht, nimmt Surecast weiter.
- *Wechselwirkungen:* Die Flagge öffnet neben Surecast und Arm's Length (und den Job-Ersatzaktionen) auch die
  Sicherheitswege an einem gehaltenen Kanal (`BaseAction.SafetyMayEndAChannel`): Ein Rückstoß, der ihn nicht erreicht,
  beendet den Flammenwerfer nicht. `CastStartBlockedNow` liest den laufenden Rückstoß, nicht die Ankündigung: unberührt.
  `IsHostileCastingKnockback` (öffentlich) bleibt die Frage „wirkt dieser Gegner einen gelisteten Rückstoß".
- *Messmittel:* Jedes Öffnen der Flagge schreibt eine Zeile in `DefenseTrace.log` mit dem Weg – gelisteter Zauber (Name,
  Nummer, Wirkender), BossMods Zeitleiste (in wie vielen Sekunden) oder die Winde in Windurst –, damit jeder weitere
  Fall zuzuordnen ist.
- *Falsifikation:* *Kein Defekt:* widerlegt an Ground and Pound. *Option falsch:* Ein Rückstoß wirkt weiter als seine
  Schadensform – der Rückstoß ist ein Effekt der Aktion auf die Getroffenen (`ActionEffectType.Knockback` im
  Effekteintrag des Getroffenen, `Watcher`), wer außerhalb steht, wird nicht bewegt. *Ausgeliefert, und nichts ändert
  sich:* Der dritte Fall (Windurst) lief nicht über die Liste, sondern über die Winde: Am 14., 16., 18. und 19.12.2026 nannte die
  Messzeile fünfmal das Ende von Siegel des Ostwinds oder des Westwinds auf ihm, das ihn versetzt. Für die vier
  vom 16. bis 19.12. liegt der Mitschnitt vor: Surecast stand jedes Mal, bevor es endete, also zu Recht.

**Protokoll der Abwehrentscheidungen** (A208, A232; die Datei selbst: Konzept 03,
„Die Protokolldatei `DefenseTrace.log`“): Jede Wahl der Abwehrkette — Flächen- und Einzelabwehr im Dispatch für alle
Jobs, beim Beschwörer auch Radiant Aegis vor einem BossModReborn-Raidwide — steht darin mit allen Quellen, die in diesem
Moment stehen: Marker mit Pfad, Träger und Abstand, gelistete Casts mit Form, Abständen, „reaches you" und dem Ergebnis
ihrer letzten Landung, beim Tank auch ungelistete Casts eines Gegners auf sein Ziel, die Pull-Regel,
BossModReborn-Raidwide und -Tankbuster samt erkanntem Tank, und je Pfad, ob der Treffer ihn erreicht
(„area hit reaches you", „single hit reaches you", A233). Kam ein offener Pfad leer heraus – jede gefragte Aktion
abgelehnt oder keine da –, steht „area defence open, nothing chosen" bzw. „single defence open, nothing chosen" mit
denselben Quellen, höchstens einmal je GCD (A265): Sonst sähen ein Pfad, der nie öffnete, und einer, der offen nichts
fand, in der Datei gleich aus. Daneben jeder gegnerische Treffer auf ihn (ohne Auto-Attacken) und jede Landung eines
gelisteten Flächencasts mit „reached you": Ohne diese Zeile blieb offen, warum „Ätherschub" am 30.09.2026 sechsmal die
Flächenabwehr öffnete, obwohl er ihn nie traf – eine Landung, aus der „Skip area defence for casts that missed you"
lernt, kam nicht an. So steht in der Datei, ob der Treffer, für den die Abwehr fiel, ankam. Die Zeilen des Tankwechsels
nennt Konzept 09, „Messmittel und Nachsteuerung“. Die Zeilen zur Quelle der Einzelabwehr entfallen, sobald eine Datei
seiner Kämpfe die Quelle zu Radiant Aegis zeigt und sie behoben ist (Absatz
„Anlass, seine Beobachtung zu Radiant Aegis“).

## Blickangriffe und die Form

Die Formprüfung kollidiert mit keinem Blick (seine Frage, 13.11.2026, A769: ob die Formprüfung mit einem Blick
kollidiert, bei dem man nicht hinsehen darf). Ein Blick trifft, wer zum Wirkenden blickt, wenn er landet; wo man steht,
zählt nur über seine Reichweite. Die Formprüfung beantwortet nur, ob eine Fläche den Spieler erreicht
(„Wen ein gelisteter Flächencast erreicht“). Danach richten sich Flächenabwehr, Selbstschutz und die Sperre vor einem
Zauberbeginn. Keiner dieser Pfade dreht die Figur, und keiner drückt eine Aktion auf den Wirkenden; die Sperre hält nur
einen Zauberbeginn zurück. Ein Blick mit großem Kreis erreicht die ganze Gruppe; deshalb ist er nicht
„sicher ausweichbar“, und die Sperre greift nicht („Raidwide oder ausweichbare Fläche“ unter
„Was gemessen wird, und was nicht“). Gefährlich wird eine eigene Aktion, weil das Spiel die Figur beim Drücken zum Ziel
dreht, wenn die Aktion das verlangt (`NeedToFaceTarget`). Davor schützt die Regel für alle Jobs in Konzept 03,
„Blickangriffe: nicht in einen Blick drehen“.

### Gegen einen Blick keine Gruppenminderung

Ein gelisteter Flächencast, den die Blickwache als Blick führt (Konzept 03, „Blickangriffe: nicht in einen Blick
drehen“), öffnet keine Gruppenminderung (A1266): Wer wegsieht, nimmt nichts, und den Spieler dreht RSR selbst weg.
- *Schaden ohne die Regel:* Gegen Tachi: Gekko des Erzengels GK (#41082) gingen am 19.12.2026 zweimal Vollkommener
  Ablass und Linderung, sobald der Cast lief; der Blick traf keinen mit nennenswertem Schaden, und Linderung fehlte 120 s
  für den nächsten Raidwide. Der gelernte Wert von 1 % half nicht, weil ihn die laufende Spielversion noch nicht bestätigt
  hatte; ein unbestätigter Wert spart keine Minderung („Stufe 2“).
- *Messung* (26 Mitschnitte bis 22.12.2026, zwölf Blicke): Zehn der zwölf richteten nie Schaden an, nur
  einen Status, den keine Minderung schwächt. Tachi: Gekko nahm höchstens rund 1 %. Allein Petrifaction der
  Medusa-Schwarmsängerin (#50102) schlägt zu, im Median 66 % der maximalen LP, höchstens 92 %, und nur bei 22 von 143 Treffern der
  Meldung, denen, die hinsahen.
- *Optionen:* (0) Nullvariante. (A) Gebaut. (B) Blicke aus der gelernten Flächenliste nehmen: Dann fehlte auch die
  Heilung vor dem Treffer, die einem Mitglied unter 66 % hilft, das hinsieht. (C) Gemessenen Anteil mit der Trefferquote
  gewichten: braucht je Blick mehrere Auslösungen und kommt im Beispiel zum selben Ergebnis (15 % von 66 % sind 10 %).
- *Bilanz:* Besser: Linderung, Reprisal, Addle und Feint bleiben für Treffer, denen niemand ausweichen kann. Schlechter:
  Wer in Petrifaction blickt, nimmt im Median 66 % statt rund 60 %, höchstens 92 % statt 83 %; das entscheidet nur bei LP
  zwischen beiden Werten. Einen Blick,
  den ein Paket in dieser Sitzung widerlegt hat, mindert RSR wie jede Fläche.
- *Jeder Weg zur Gruppenminderung fragt sie:* der gelistete Cast, der große unterbrechbare
  (`DataCenter.LargeAreaToMitigate`) und BossModReborns Vorhersage, solange der Blick noch gewirkt wird
  (`BmrRaidwideIsSmallListedCast`); ebenso der Selbstschutz auf denselben Wegen. Fragte nur der erste, öffnete ein großer
  gemessener Blick wie Petrifaction die Minderung im letzten GCD doch: Der zweite Weg liest nur den gemessenen Anteil. Die
  Heilung vor dem Treffer fragt sie nicht (Option B).
- *Grenzen:* Ein Blick, zu dem hingesehen werden muss, zählt nicht dazu; ihn verstehen nicht alle. „Skip mitigation for
  small area casts“ aus heißt weiter: Jeder gelistete Cast wird gemindert.
- *Falsifikation:* Kein Defekt – die zwei Linderungen stehen in der Spur, der Treffer mit 0 %. Option falsch – ein Blick
  mit unausweichlichem Schaden unter derselben Id; unter den zwölf gemessenen keiner, und ein Treffer trotz Wegdrehens
  widerlegt ihn. Nichts ändert sich – #41082 steht in der Liste der Blickwache, und Flächenflagge und Selbstschutz lesen
  dieselbe Entscheidung.

## Wen die Unterdrückung erreicht

Erhoben am Code (16.12.2026): `AreaCastIsWorthMitigating` sitzt in `IsHostileCastingArea`, und über
`IsHostileCastingAOE` liest nur die Minderung das Urteil. Jeder andere Leser fragt die Erkennung ohne Urteil
(`AreaHitAnnounced` oder `IsHostileCastingAreaUnrated`), weil eine Erkennung keine Entscheidung enthalten darf
(„Daraus die allgemeine Form: eine Erkennung darf keine Entscheidung enthalten“).

| Leser | Was er liest | Wirkung der Unterdrückung |
|---|---|---|
| `StateUpdater` → `AutoStatus.DefenseArea` (hinter `UseAoeDefense`, über `IsHostileCastingAOEForMyDefense`) | das Urteil | die gemeinte: keine Gruppenminderung auf eine Bagatelle |
| Ley Lines, jede Schwarzmagier-Rotation (`ModifyLeyLinesPvE`, A386) | `AreaHitAnnounced` | keine: Der Kreis wartet auf jeden angekündigten Flächenangriff, weil der Spieler für ihn den Kreis verlassen kann, gleich wie hart er trifft |
| Flamethrower, Maschinist (`FlamethrowerFits`, A380) | `AreaHitAnnounced` | keine: Der Kanal von 10 s beginnt nicht, solange ein Flächenangriff angekündigt ist, gleich wie hart er trifft |
| Heilung vor dem angekündigten Treffer (Konzept 08, „Heilung vor dem angekündigten Treffer“) | `IsHostileCastingAreaUnrated` oder `IsHostileCastingLargeArea` | keine: Sie urteilt an ihrer eigenen Linie |
| Heilzielwahl, Gefährdungsklasse 3 (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“) | `AreaHitAnnounced` | keine: Sie ordnet nach Punkten, gleich wie groß der Treffer ist |
| Apokalypsis des Blaumagiers (Konzept 01) | `AreaHitAnnounced` | keine: Der Kanal beginnt nicht, wie bei Flamethrower |
| Heilung an der Obergrenze einer Ressource: Lilien, Druochole bei drei Addersgall (`HealForResourceWaitsForAreaHit`, A292) | `AreaHitAnnounced` | keine: Sie wartet auf jeden Treffer, der danach zu heilen ist |
| Abbruch einer überflüssigen Flächenheilung (`CancelCastUpdater`, A1730) | `AreaHitAnnounced` oder `AreaHitPending` | keine: Steht ein Treffer an, läuft die Heilung zu Ende |
| Kerachole aus überschüssiger Addersgall, Bedarf der Fee vor Dissipation (`AreaHitExpectedWithin`) | `AreaHitAnnounced`, eine laufende Serie oder ein vorhergesagter Raidwide | keine: Sie halten das Mittel für den Treffer zurück |
| die teuerste Einzelheilung jedes Heilers im letzten Ausweg (Benediction, Excogitation, Taurochole, letzte Ladung Essential Dignity) | ihre eigene, mitgliedsgenaue Messung (`DataCenter.LastResortDeficit`, A1040; Konzept 07, „Der letzte Ausweg“) | keine |
| Diagnosezeile der Gruppe, Feld `IsHostileCastingAOE` | das Urteil | keine, Anzeige |
| Listenverwaltung, Spalte je Aktion | das Urteil | keine, Anzeige |

*Warum Ley Lines und Flamethrower die Erkennung lesen (A1074):* Über `IsHostileCastingAOE` erbten beide das
Minderungsurteil hinter „Skip mitigation for small area casts“ (ab Werk an): Eine Fläche, die alle über der Schwelle der
Gruppenheilung lässt, gäbe den Kreis und den Kanal frei, obwohl ihre Regel nach der Bewegung fragt, nicht nach der Höhe
des Treffers. *Im Kampf:* Der Schwarzmagier legt Ley Lines nicht unter einen kleinen Raidwide, nach dem er laufen muss,
und verliert den Kreis nicht; der Maschinist beginnt Flamethrower nicht in einen solchen hinein.
*Preis:* Vor einem kleinen Flächenangriff kommen beide bis zu seiner Landung später; mit der Zeitleiste von BossMod auch
in dem Fenster davor („Area mitigation lead time“, ab Werk 5 s). *Gegenthese:* „Ein kleiner Raidwide verlangt keine
Bewegung.“ Das sagt die Höhe des Treffers nicht: Sie misst Schaden, nicht den Ort danach, und A386 begründet die Sperre
mit dem Ort. Hält die Gegenthese für einen Inhalt, kostet die Sperre dort nur die Verzögerung aus dem *Preis*.

**Die Vorausheilung liest die unbewertete Erkennung, nicht das Urteil** (Konzept 08,
„Heilung vor dem angekündigten Treffer“). Sie urteilt an ihrer eigenen Linie, der Gefährdungsklasse 1, hinter ihrem
eigenen Schalter („Heal ahead of an announced area cast“). Über das Urteil erbte sie Linie und Schalter der Minderung
(„Skip mitigation for small area casts“), also eine Entscheidung, die nicht ihre ist.

**Daraus die allgemeine Form: eine Erkennung darf keine Entscheidung enthalten.** `IsHostileCastingAOE`
trägt das Minderungsurteil in sich und ist deshalb nur für die Minderung die richtige Frage. Wer
etwas anderes entscheidet, fragt die unbewertete Erkennung und legt seine eigene Schwelle an.

**Die Heilzielwahl fragt deshalb die unbewertete Erkennung.** Gefährdungsklasse 3 ordnet nach absoluten effektiven
Punkten, solange `DataCenter.AreaHitAnnounced` steht (Konzept 07,
„Gefährdungsklassen statt einer Kette von Kurzschlüssen“, A271). Über `IsHostileCastingAOE` sähe sie weder den
unterbrechbaren großen Cast noch den nur von BossModReborn angekündigten Raidwide; vor einem großen Rundumschlag, den
niemand unterbricht, heilte der Heiler dann zuerst den Tank mit dem niedrigsten Prozentwert statt des Schadensausteilers
mit den wenigsten Punkten.

**Der letzte Ausweg fragt mitgliedsgenau, nicht über diese Flagge** (A1040; Abschnitt „Was der Baustein
eröffnet“, „Er macht die Gefahrenfrage mitgliedsgenau“): Über die Flagge hielte ein gelernter Flächencast, der zwei
Prozent nimmt, Benediction genauso frei wie einer, der sechzig nimmt, und stand der Tank knapp über der Schwelle, gälte
die Gefahr auch für den Gerezzten.

## Der Vorfilter davor: der unterbrechbare Cast

**Bevor die Messung überhaupt gefragt wird, hat der Cast einen Filter zu passieren, und der ist der
Engpass.** `IsHostileCastingBase` verlangt kumulativ: ein Gegner wirkt, der Cast ist **nicht
unterbrechbar**, seine Gesamtzeit übersteigt einen GCD, und seine Restzeit liegt zwischen einem und
zwei GCDs. Erst danach kommt die Id-Prüfung und die Größenbewertung.

**Der Unterbrechbarkeitsfilter ist richtig gedacht und trägt nur unter einer Bedingung.** Ein unterbrechbarer Cast soll
unterbrochen werden; ihn zu mindern gäbe eine Abklingzeit für etwas aus, das gar nicht einschlägt. Das gilt, **solange
jemand unterbricht**. Der Beschwörer hat keinen Interrupt; in einer Viererinstanz mit einem Tank, der Interject nicht
einsetzt, schlägt der Cast ein, und nichts hat geantwortet. Das ist eine der beiden Ursachen seiner Beobachtung
„mal wird Schimmerschild und Addle gecastet, mal nicht“ (A120); die andere steht in
„Warum die Obergrenze nicht entbehrlich ist“.

**Der Weg über BossModReborn deckt nur, was ein Modul vorhersagt.** Schimmerschild und Addle fallen proaktiv nur, wo ein
laufendes Modul Raidwides vorhersagt; ein aktives Modul sagt nicht, dass es sie führt, und bei Trash gibt es keines. Bei
ihm ist `UseBmrTimeline` eingeschaltet (seine Angabe, 20.09.2026, C70). Beide Ausfälle sind still; was ohne Modul
greift, steht in Konzept 08, „Die proaktive Schicht hängt fast vollständig an BossModReborn“.

**Die Antwort ist ein zweiter, eigener Weg** (`DataCenter.IsHostileCastingLargeArea`, hinter
`Mitigate a big area cast even when it is interruptible`, **Vorgabewert an**): Er fragt nicht nach
Unterbrechbarkeit und nicht nach Mindestlänge, sondern nach dem **gemessenen** Anteil — mindestens
das, was die größte Barriere absorbiert, die sich auf ein anderes Mitglied legen lässt — und nach dem letzten GCD vor dem Einschlag (Restzeit
bis ein GCD; der Vorfilter fragt eins bis zwei GCDs vorher). Ein Unterbrechen kann dort noch
fallen, solange der Balken läuft; dann ist die Minderung umsonst ausgegeben. *Preis:* eine Minderung je spät
unterbrochenem großem Cast. Er wiegt weniger als der ungeminderte große Treffer, wenn niemand unterbricht; auf einen
bereiten Unterbrecher in der Gruppe zu warten, hielte die Minderung für einen Druck zurück, den keiner zusagt.
Ein unterbrechbarer Cast unter diesem Maß öffnet nichts, auch wenn er ein Mitglied unter die Heilschwelle drückt, und ein
nie gemessener ebenso wenig. Der Preis ist eine Heilung nach dem Treffer: Töten kann er nur, wer schon unter einem Viertel
seiner Gesundheit steht, und den heilt der Baum ohnehin zuerst.

**Warum das kein Rückbau der Entscheidung aus A9 ist.** A9 hat auf seine Meldung hin einen Rückfall entfernt, der die
Verteidigung aus der **Gegnerzahl** heraus hob: kein Gefahrenbeleg, und er stand dauernd an. Dieser Weg verlangt das
Gegenteil — eine Zahl, die aus einem tatsächlichen Einschlag stammt. Eine Aktion, von der noch niemand getroffen wurde,
trägt keine Zahl und öffnet nichts. Aus A9 bleibt ebenso (seine Meldung: Radiant Aegis und Addle kamen ohne Gefahr):
Einen Tankbuster auf sich sieht ein Nicht-Tank nur bei einer gelisteten Tankbuster-Aktion oder einem Tankbuster-Marker
auf ihm. Dass ein Gegner ihn anvisiert und wirkt, genügt nicht; das öffnete bei jedem Trash-Gegner, der ihn angriff, die
Einzelabwehr.

**Er setzt den Anteil je Aktion voraus,** den es beim Entfernen des Rückfalls nicht gab; deshalb ist dieselbe Frage mit
der Messung anders zu beantworten als ohne sie.

**Ein kurzer Cast bekommt ein Fenster von einem GCD** (A1399, A1787, `DataCenter.IsCastInAnswerWindow`). Der Vorfilter antwortet, solange
der Balken noch einen bis zwei GCDs läuft. Ein Cast bis zu einem GCD Gesamtzeit öffnete ihn damit nie, einer von 2,7 s nur
0,2 s lang – kürzer als der Weg zum nächsten Einschiebeplatz. Ein gelisteter, nicht unterbrechbarer Flächencast und ein bekannter Tankbuster unter zwei
GCDs Gesamtzeit antwortet deshalb vom Wirkbeginn an einen GCD lang, solange ein Druck noch vor dem Einschlag ankommt
(`DataCenter.PressReachesBeforeSnapshot`). Was danach geschieht, entscheidet dieselbe Größenregel wie bei jedem anderen Cast:
unbewertet mindern, klein auslassen.
- *Warum ein GCD:* In einem GCD liegt ein Einschiebeplatz, außer hinter einem Zauber, dessen Wirkzeit den GCD füllt; dort schiebt die Minderung den nächsten GCD einmal
  auf (Konzept 03, „Weben, Animationssperre und Latenz“, *Webregel*). Mehr braucht sie nicht, und ein längeres Fenster nähme sie einem Cast, dem sie schon
  einmal angeboten war. Dasselbe gilt für das gewöhnliche Fenster von zwei GCDs bis einem vor dem Treffer: Die Flagge bleibt im letzten GCD geschlossen, weil das Aufschieben den Einschub im Fenster
  selbst schafft; offen gehalten, fiele dort eine zweite Gruppenminderung für denselben Treffer.
- *Gemessen* (27 Mitschnitte bis 22.12.2026, 1.217 Landungen gelisteter Casts auf mindestens zwei Mitglieder): 64 Landungen
  von 13 Aktionen kamen aus einem Cast bis 2,5 s, 43 von 17 Aktionen aus einem bis 3,2 s. Je 25 davon nahmen mindestens 25 %
  oder ließen ein Mitglied unter 65 %, darunter Tödliche Wiedergeburt (1,7 s, 68 bis 137 % der Gesundheit), Welt des Nichts
  (0,2 s) und Kosmospeicher (0,9 s, bis 82 %). Die gemessenen ab 25 % öffnet im letzten GCD schon der zweite Weg; ohne
  dieses Fenster blieben der erste Einschlag jeder solchen Aktion und jeder unter 25 % auf eine verletzte Gruppe
  ohne Minderung.
- *Tankbuster:* Von 56 gemessenen Tankbuster-Aktionen ab 25 % der Gesundheit in 43 Mitschnitten haben 54 unter 5 s Wirkzeit, meist 3,7 oder 4,7 s (398 von 413 Wirken); unterbrechbar
  ist nach dem Spielblatt keine der 117 in der gelernten Tabelle. Bei 3,7 s bliebe dem Vorfilter ein Fenster von 1,2 s, oft ohne Einschiebeplatz: Der andere Tank bekäme kein Urflackern, keine
  Intervention und vom Heiler keinen Schild, obwohl RSR den Treffer kennt. Das Fenster gilt nur bekannten Aktionen – der Liste und der Messung. Ein unbekanntes Wirken auf das eigene Ziel des Gegners
  behält den Vorfilter, weil so auch Trash auf den Tank eines Pulls wirkt.
- *Umfang:* Minderung, der Schutz des Spielers, die Vorausheilung und die Hilfe gegen bekannte Tankbuster lesen dasselbe Fenster; der Rückstoß behält
  den Vorfilter. Vor einem Cast, vor dem kein Druck mehr ankommt, öffnet nichts: Welt des Nichts sagt nur BossModReborn an,
  wenn überhaupt.
- *Verworfen:* Nullvariante – je neuer kurzer Aktion ein ungeminderter erster Treffer, und die mittleren nie. Den Vorfilter
  für alle Leser lockern – er verschöbe den Rückstoß und jedes unbekannte Wirken auf den Tank mit.
- *Preis:* Bricht der Gegner den kurzen Cast ab oder verfehlt er die Gruppe, ist eine Minderung umsonst ausgegeben.
- *Falsifikation:* „Kein Defekt“ widerlegen die 50 Landungen. „Falsche Option“: Eine Minderung im kurzen Cast kommt nicht zu
  spät, weil der Druck nur zählt, wenn er vor dem Einschlag ankommt. „Ausgeliefert, und nichts ändert sich“: Die gemessenen
  großen gingen schon; anders wird es nur in den genannten übrigen Lagen.

**Getrennt gehalten statt gelockert, und das ist Absicht:** Den Vorfilter `IsHostileCastingBase` teilen die Flächen-,
die Tankbuster- und die Rückstoß-Erkennung samt aller ihrer Leser; ein Lockern verschöbe sie alle.
`IsHostileCastingLargeArea` ist eine eigene Erkennung mit drei Lesern: Die Minderung liest sie hinter
„Mitigate a big area cast even when it is interruptible“ (`StateUpdater`), die Vorausheilung (Konzept 08,
„Heilung vor dem angekündigten Treffer“) und `AreaHitAnnounced` (`DataCenter.AreaDamage`) ohne diese Option – sie ist
eine Entscheidung über das Mindern und schaltet die Heilung nicht ab.

## Was die Bewertung im Kampf ändert

| Lage | ohne Bewertung | mit Bewertung |
|---|---|---|
| Gelernte Fläche, noch nie gemessen | volle Gruppenminderung | **unverändert** |
| Gemessene Bagatelle (2 %), Gruppe gesund | volle Gruppenminderung, Abklingzeit weg | keine Minderung, Abklingzeit bleibt |
| Dieselbe Bagatelle, ein Mitglied knapp über der Heilschwelle | volle Gruppenminderung | volle Gruppenminderung |
| Gemessene Fläche ab 25 %, Gruppe gesund | volle Gruppenminderung | **unverändert** — die Obergrenze entscheidet ohne Blick auf die Gesundheit |
| Gemessene Fläche unter 25 %, Gruppe gesund | volle Gruppenminderung | keine Minderung, solange der Treffer niemanden unter die Heilschwelle drückt |
| Erste Landung unter drei Minderungen gemessen (A419: 25 %) | – | zurückgerechnet, rund 34–36 %: der nächste Cast gilt als groß |
| Gemessene Fläche von 30 %, ein anderer Spieler hat schon 20 % Minderung gelegt, Gruppe gesund | volle Gruppenminderung | erwartet rund 24 %: keine weitere, solange der Treffer niemanden unter die Heilschwelle drückt |
| Savage-Training, zweiter Versuch | jede Fläche gleich behandelt | die kleinen kosten nichts mehr |
| Nach dem Kampf, Blick in die Listenverwaltung | nichts zu sehen | je Aktion der gemessene Anteil, und welche davon eine Minderung gespart hat |

**Die Zeile zum Savage-Training ist der eigentliche Gewinn**, und sie stammt aus einer Vorgabe des Auftraggebers:
„der effekt bei der umsetzung ergibt sich sofort bei regelmäßigen wiederholungen von inhalten.
beispiel training in extreme trials und savage raids." Ein solcher Kampf führt wenige Flächenaktionen,
und sie wiederholen sich in jedem Versuch — nach **einem** Durchlauf ist der Bestand für diesen Kampf
bewertet. Und es ist genau der Inhalt, in dem Minderungen geplant werden: Eine Abklingzeit, die an
eine Bagatelle geht, fehlt am nächsten harten Einschlag. Im Roulette fällt dieselbe Verschwendung
niemandem auf; in einem Savage-Kampf ist sie der Unterschied zwischen Durchkommen und Wipe.

**Addle und Radiant Aegis beim Beschwörer** (seine Beobachtung, A181:
„es scheint, als ob addle immer zusammen mit schimmerschild gecasted wird beim beschwörer"): Beide stehen im selben
Verteidigungspfad, erst Radiant Aegis, im nächsten Einschiebeplatz Addle; ausgelöst durch die Verteidigungsflagge, die
für einen gelisteten Cast nur fällt, wenn er als „lohnt Minderung" gilt. Unbewertet heißt „lohnt" — ohne Messung ist
also jeder gelistete Flächencast ein Anlass für beide. Radiant Aegis trägt ab Stufe 88 zwei Ladungen je 60 s, Addle 90 s Abklingzeit
(Job-Guide): Nach dem ersten Paar lädt Radiant Aegis nach, Addle nicht. Ein eigener Defekt der Paarung liegt nicht vor —
die beiden schützen Verschiedenes (Radiant Aegis nur den Beschwörer, 20 % seiner Maximalgesundheit; Addle die ganze
Gruppe gegen diesen Gegner, 10 % magisch, 5 % physisch), und bei einem großen Treffer sind beide richtig. Mit laufender
Messung lösen als klein bewertete Casts die Flagge nicht aus, und Addle bleibt für die großen. Grenze: Der Weg über
erkannte Flächen-VFX liest die Tabelle nicht (Abschnitt „Grenzen der Messung“, *Der VFX-Zweig umgeht die Rechnung*).

## Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)

*Seine Angaben:* Vorschlag vom 19.11.2026 – Splatoons experimentelle Flächenanzeige („Projection“) als Ersatz, wo
BossMod nichts oder nur teilweise vorliegt; sie „zeigt einige falsch bzw. versetzt an“. Auftrag vom 19.11.2026: „kann
rsr die nachweislich falschen anzeigen von splatoon unterbinden und nur die richtigen durchlassen oder das feature in
splatoon ausschalten, wenn rsr die korrekte anzeige vorgeben kann? was ist mit den 3d anzeigen von bmr? interferieren
die mit den eigenen?“ *Einordnung:* Vorschlag und Auftrag; Prüfaufgabe im Loop.

**Die Regel (A921):** Für jedes gegnerische Flächenwirken zeigt genau die Quelle, die seine Form kennt, und keine zweite
widerspricht ihr. In dieser Reihenfolge:
1. *Wirken mit Omen:* Das Spiel zeichnet es selbst, richtig. RSR zeichnet nichts. Hat Splatoons Projection für dieses
   Wirken eine Form, die dem Omen nachweislich widerspricht – einen Ring, dessen Außenradius aus dem Omen-Namen nicht
   die Reichweite der Aktion ist („Ringe – nachweislich falsch“), oder einen Kegel, dessen Winkel es aus dem Omen-Namen nicht
   liest und als 180° zeichnet („Kegel“) –, trägt RSR die Aktion in Splatoons Sperrliste der Projection ein, sobald sie
   gewirkt wird, mit Gebiet, Gegner-Id, Namens-Id und Modell wie Splatoons eigener Knopf. Das geschieht nur für Wirken
   mit Omen; die Sperre nimmt deshalb nie die einzige Anzeige weg, die Markierung des Spiels bleibt.
2. *Kreis oder Linie ohne Omen:* Es zeichnet die erste Quelle, die es zeichnet:
   - *BossMod*, wenn ein Modul läuft, das die Aktion kennt, und „Enable projecting radar into the 3D world“ an ist
     (gelesen über BossMods Schnittstelle `Configuration`, neu nur, wenn `Configuration.LastModified` sich ändert): Dann
     zeichnen weder RSR noch Splatoon dieses Wirken. Das Modul kennt die Form aus Mitschnitten, auch wo das Wirken anders
     trifft, als sein Blatt sagt. *Kennen* heißt: Die Aktion steht in der Aktionsliste des Moduls – dem Aufzählungstyp
     `AID` im Namensraum des laufenden Moduls, den RSR je Modul einmal aus BossMods geladenem Programm liest. Listet das
     Modul sie, ohne sie zu zeichnen, ist auch das sein Urteil („BossModReborns Anzeige in der Welt“), und niemand
     zeichnet. Eine Aktion, die nicht in der Liste steht, zeichnet die nächste Quelle. Ist die Liste nicht lesbar,
     überlässt RSR dem Modul jedes Wirken und sperrt bei Splatoon nichts. Ist die Anzeige in der Welt aus (BossMods
     Voreinstellung), zeichnet niemand die Form des Moduls, und die nächste Quelle zeichnet nach dem Blatt. *Preis:* Bei
     448 der 6.065 Wirken, die ein Modul kennt („BossModReborns Anzeige in der Welt“), steht dann eine Fläche, die meist
     niemanden trifft; ohne diesen Rückfall blieben die übrigen 5.617 unsichtbar.
   - *Splatoon schweigt solange:* Zeichnet die Projection hier, trägt RSR eine Aktion ohne Omen, die das Modul kennt, für
     die Dauer ihres Wirkens in Splatoons Sperrliste ein – jede Form, auch Kegel und Ringe – und nimmt sie danach wieder
     heraus. Ein Eintrag, den er selbst gesetzt hat, bleibt. Beendet sich Splatoon mitten im Wirken, speichert es den
     Eintrag; RSR nimmt ihn nach dem erneuten Verbinden heraus.
   - *Splatoons Projection*, wenn sie an ist und das Gebiet nicht gesperrt hat: Sie zeichnet Kreise und Linien wie RSR,
     bis auf Kreise auf einem Ziel: dort ohne dessen Trefferkreis, rund 0,5 Yalm kleiner („Splatoons Projection am
     Quelltext“); welches Maß das Spiel trifft, ist unbelegt. RSR zeichnet dann nur die Kreise, die Splatoon wegen ihrer Größe auslässt (Reichweite ab
     `Projection.RaidwideSize`, gelesen aus Splatoon), wenn man ihnen entkommen kann.
   - *RSR* sonst (A920): an Ort und Richtung des Wirkbeginns, endend mit der Wirkzeit.
   - Eine Aktion in Splatoons Sperrliste zeichnet RSR nie: Seine eine Liste gilt für beide.
   - Einen Kreis mit festem Mittelpunkt zeichnet RSR nur, wenn man ihm vor dem Treffer entkommen kann: Seine Tiefe am
     Platz des Spielers, Reichweite minus Abstand zum Mittelpunkt, ist kleiner als die Laufgeschwindigkeit
     (`AI.PlayerSpeed` aus BossMod) mal die Restwirkzeit. Ohne Geschwindigkeit – also ohne BossMod – zeichnet er jeden,
     auch einen Raidwide über die ganze Arena: Eine Fläche zu viel sieht der Spieler als solche, eine fehlende nicht.
     Geprüft wird einmal je Wirken, im ersten Bild, in dem RSR es sieht; ein gezeichneter Kreis bleibt bis zum Treffer
     (Splatoon-Element mit Ablauf zum Ende der Wirkzeit). Sonst verschwände er, sobald die Restzeit zu kurz wird,
     während der Spieler noch darin steht. *Preis:* Einen Kreis, dem er nur mit Sprint oder einem Sprung entkäme, zeigt
     RSR nicht, ebenso keinen, in dem er bei Wirkbeginn zu tief steht und dem er erst nach einer Bewegung aus anderem
     Grund entkommen könnte – ohne Anzeige hat er für diese Bewegung keinen Anlass. Einem Kreis, der dem Ziel folgt,
     entkommt man nicht; er zeigt
     den anderen, wo sie nicht stehen sollen, und wird immer gezeichnet.
3. *Kegel und Ringe ohne Omen:* Ihren Winkel oder Innenkreis nennt das Blatt nicht; ein Modul kennt ihn, wo es die
   Aktion verwendet, und BossMods Anzeige in der Welt zeichnet ihn dann. Sonst kennt keine Quelle die Form. RSR zeichnet
   sie nie; Splatoon zeichnet
   Kegel als 180°-Hälfte in der richtigen Richtung („Splatoons Projection am Quelltext“, *Kegel*), RSRs Trefferprüfung rechnet sie als vollen Kreis.

Ohne Splatoon zeichnet RSR nichts; was RSR nicht lesen kann (Splatoon oder BossMod in anderer Fassung), behandelt es als
„aus“ und nennt es einmal in der Spur. Die Einstellung „Draw enemy areas without a ground marker through Splatoon“ ist ab
Werk an.

**Splatoons Projection am Quelltext** (PunishXIV/Splatoon f396ef6, 13.11.2026, Fassung 3.9.2.32;
`Services/Projection.cs` unverändert seit b85045e, 01.08.2026; Werkzeugquelle). Die Zählungen in Blatt und Mitschnitten
stammen vom 19.11.2026 (A921, A922), an allen 19 Mitschnitten seiner Uploads bis dahin:
- *Richtung:* Kegel und Linien drehen sich nach dem Wirkpaket (`LogHooks.ActorCastDetour` hält
  `PacketActorCast.Rotation` je Wirkendem, `RotationOverride` übernimmt es). Den Text `faceplayer` setzt die Projection
  zwar, ausgewertet wird er aber nur bei `FaceMe`, und das bleibt aus. Sie zeichnet also in der Richtung des Spiels, wie
  RSR (`Character.CastRotation`, A766). Fehlt das Paket (Wirken begann vor dem Laden), nimmt sie die Blickrichtung.
- *Kreise:* auf dem genannten Ziel mitwandernd, ohne Ziel an `CastInfo.TargetLocation`, sonst um den Wirkenden – wie
  RSR. *Gemessen:* 1.904 Bodenkreise ohne Ziel, 2.347 um den Wirkenden, 736 auf ein anderes Ziel; kein Bodenkreis
  (`TargetArea`) nannte ein Ziel, der einzige Fall, in dem beide auseinandergingen. Unterschied: Splatoon misst einen
  Kreis auf einem Ziel ohne dessen Trefferkreis, RSR mit (bei Spielern rund ein halber Yalm).
- *Ringe – nachweislich falsch:* Splatoon liest „sircle_XXYY“ als Innen- und Außenradius in Yalm. Der Außenrand ist aber
  die Reichweite der Aktion: Von 120 Ringen, deren Form BossModReborns Modulcode festlegt (8d5ff8e21), nennen 105 im
  Omen die Reichweite selbst; in allen zehn übrigen legt das Modul den Außenrand auf die Reichweite, nicht auf die Zahl
  im Omen (fünf weitere sind nicht vergleichbar; den Innenradius trägt „Warum die Form so gemessen wird“). Beispiele:
  Bedrock Uplift (Crucible, Brett 1) 6–12, 12–18, 18–24, bei Splatoon 5–10, 20–30, 36–48; Flood 8–16 und 16–24, bei
  Splatoon 10–20 und 20–30; Aetherblight 16–60, bei Splatoon 8–30; Blazing Ring 8–25, bei Splatoon 8–40. Wer zwischen 30
  und 60 Yalm vor Aetherblight steht oder bei 12 bis 18 vor der zweiten Welle von Bedrock Uplift, sieht sich bei
  Splatoon in Sicherheit und wird getroffen. Die Kommentarzeilen der Module („range 20-18 donut“) taugen nicht als
  Gegenprobe: BossMods Analysewerkzeug schreibt sie aus demselben Blatt. *Umfang:* im Blatt 51 Ringaktionen mit
  Wirkzeit, deren Omen-Außenradius nicht die Reichweite ist (23 zu klein, 28 zu groß), 329 stimmen, 294 zeichnet
  Splatoon nicht (kein „sircle_“); in seinen Mitschnitten 46 von 380 Ringwirken.
- *Kegel:* Winkel aus „fan“ und drei Ziffern wie bei RSR (2.675 Aktionen im Blatt); ohne diese Ziffern 180° – bei 874
  Kegeln ohne Omen und 181 mit einem Omen anderer Benennung. Die Richtung stimmt; ob die Hälfte den wahren Winkel
  einschließt, ist unbelegt. RSR sperrt die 874 nicht, weil ohne Omen sonst keine Anzeige bliebe; *Preis:* Ist ein Kegel
  breiter als 180°, zeigt die Hälfte einen Teil der Fläche als sicher. Bei den 181 mit Omen zeichnet das Spiel die
  wahre Form, und Splatoons Hälfte steht darüber. RSR trägt diese Kegel deshalb wie die falschen Ringe in Splatoons
  Sperrliste ein (A1480), wenn die drei Zeichen nach „fan“ keine Zahl sind oder „fan“ fehlt – dieselbe Prüfung wie bei Splatoon.
  *Gegenthesen:* Die Hälfte könnte zufällig stimmen – dann nimmt die Sperre nur eine Doppelung weg. Splatoon könnte den Winkel
  später lesen – dann verbirgt der Eintrag eine richtige Doppelung; die Markierung des Spiels bleibt in jedem Fall.
- *Ausgelassen:* Kreise ab 30 Yalm (`RaidwideSize`) und jede Formart außer 2, 3, 4, 5 und 10 bis 13. Ein Kreuz (Art 11)
  zeichnet Splatoon als zwei Balken; ohne dessen Projektion zeichnet RSR dieselben zwei aus seiner Trefferprüfung. Einen Ansturm (Art 8)
  zeichnen beide nicht: Ob sein Zielort bis zum Treffer stehen bleibt, ist unbelegt („Wen die Form erreicht, aus den
  Spieldaten“).
- *Steuerung:* Splatoon bietet keine Schnittstelle dafür (IPC nur `IsLoaded`, `Loaded`, `Unloaded`,
  `GetActiveDrawGeometryV1`, `GetRoleOf`). Abschalten oder Sperren geht nur über seine Einstellungen: `EnableProjection`
  (ab Werk aus), `ProjectionBlacklistedActions`, `ProjectionBlacklistedDuties`, Ebenen mit eigener Zeichnung. RSR
  erreicht sie über das Plugin-Objekt, das ECommons' `SplatoonAPI` ohnehin über Reflection verbindet. Splatoon speichert
  seine Einstellungen beim Entladen; eine Sperre von RSR bleibt deshalb und steht in Splatoons Liste „Blacklisted
  actions“ mit ihrem Gebiet.

**BossModReborns Anzeige in der Welt** (e5bdd0b6d, 19.12.2026): „Enable projecting radar into the 3D world“
(`BossModuleConfig.ProjectRadarInto3DWorld`, ab Werk aus) projiziert das Radar eines laufenden Moduls in die Welt – nur
mit Modul. *Gemessen (24.12.2026, 27 Mitschnitte, A1479):* Von 6.175 Kreisen und Linien ohne Omen gehören 5.617 zu einer
Aktion, die ein Modul in einer Komponente verwendet, 448 listet ein Modul, ohne sie zu verwenden, 110 kennt kein Modul.
Die häufigsten der 448 sind zu Recht ohne Anzeige: Angriffe verbündeter Begleiter (Balanced Edge, Whirling Assault, Holy
von Alxaal), Bewegungen und Vorboten, deren Treffer eine andere Aktion trägt (Combusting Blades, Invitation), Wirken ohne
Schaden (Healing Water) und Raidwides ab 30 Yalm; zeichnete Splatoon oder RSR sie nach dem Blatt, stünde eine Fläche am
Boden, die niemanden trifft. 1.298 von 1.307 Modulen tragen ihre Aktionsliste im eigenen Namensraum. *Seine Spuren* (zwölf,
05. bis 22.12.2026): Beide Anzeigen sind bei ihm an – 116-mal überließ RSR einem Modul die Wirken, 54-mal der Projection.

**Optionen:**
- (0) Nichts: Er schaltet Splatoons Projection aus oder sperrt die falschen Ringe von Hand – er erkennt sie nur am
  Vergleich mit dem Omen, im Kampf.
- (A) RSR trägt die nachweislich falschen in Splatoons Sperrliste ein (gewählt).
- (B) RSR schaltet die Projection ab und zeichnet alles selbst, auch Wirken mit Omen. Verdoppelt die Markierung des
  Spiels, übernimmt Farben und Bewegung von Splatoon und nimmt ihm eine Einstellung, die er gewählt hat. Verworfen: Was
  Splatoon richtig zeichnet, braucht keinen Ersatz.
- (C) Fehler an der Quelle beheben (Meldung an Splatoon): hilft allen, aber außerhalb seines Repositorys und erst mit
  seiner Freigabe; ersetzt (A) nicht, bis eine behobene Fassung erscheint.
- (D) wie A, die Sperre nur für die Dauer des Wirkens, wie für die Wirken eines Moduls: Die falsche Fläche stünde in den
  Bildern, bis RSR das Wirken sieht, und wieder ganz, sobald RSR aus ist. Der dauerhafte Eintrag wirkt ab dem ersten Bild
  auch ohne RSR; sein Preis steht unter „Falsifikation“, Punkt 2.
- Für BossMod und Splatoon gleich: RSR zeichnet immer (A920) – doppelt, bei abweichendem Modul widersprüchlich – oder
  weicht der Quelle, die zeichnet (gewählt).
- Woran RSR erkennt, was ein Modul zeichnet (A1479): (a) Modul läuft, also alles – lässt die Wirken unsichtbar, die es nicht
  kennt, und Splatoon doppelt daneben; (b) die Aktionsliste des Moduls (gewählt); (c) BossMods Auskunft, ob ein Punkt in der
  Fläche sicher ist – sagt bei Stacks, Türmen und verbündeten Angriffen ebenso „sicher“, RSR zeichnete dort eine Fläche zum
  Meiden, wo man stehen soll; (d) die Komponenten des laufenden Moduls – private Felder, je Komponente anders, und eine
  Komponente ohne Aktions-Id bleibt unerkannt.

**Abwägung im Kampf:** (A) nimmt genau die Ringe weg, die einen falschen sicheren Platz zeigen; die Markierung des Spiels
bleibt, also verliert er keine Anzeige. (0) lässt sie stehen, bis er sie im Kampf erkennt. Das Weichen vor BossMod zeigt
im Modulkampf die Form aus dem Mitschnitt statt der aus dem Blatt, und nur diese; ein Wirken, das das Modul nicht kennt
(etwa Knuckle Sandwich, Tempestuous Temper, Kreise von 8 Yalm), zeigt die nächste Quelle. *Preis:* Listet ein Modul ein
treffendes Wirken und zeichnet es versehentlich nicht, zeigt es niemand. Das kann höchstens bei den 448 von 6.175 Wirken
(7 %) geschehen, die ein Modul listet, ohne sie zu verwenden; ihre häufigsten sind zu Recht ohne Anzeige. Das Weichen
vor Splatoon entfernt nur Doppelungen; die Sperrliste als gemeinsame Liste respektiert, was er
nicht sehen will.

**Falsifikation:**
1. *Kein Defekt – Splatoons Ringe stimmen:* widerlegt am Modulcode von BossMod für alle zehn Ringe, deren Omen-Zahl
   nicht die Reichweite ist, darunter sein Brett 1. Für die übrigen 41 dieser Art im Blatt gilt dieselbe Regel
   *[Schätzung]*; eine Sperre dort kostet höchstens eine Doppelung der Spielmarkierung.
2. *Option falsch – die Sperre schadet:* Sie trifft nur Wirken mit Omen; die Markierung des Spiels bleibt. Behebt
   Splatoon seine Lesart später, bleiben RSRs Einträge und verbergen dann eine richtige Doppelung; er sieht sie in
   Splatoons Liste und kann sie dort löschen. Ändert Splatoon Namen oder Typen, findet RSR die Einstellungen nicht,
   schreibt nichts und nennt es einmal in der Spur. Die Sperre für die Dauer eines Wirkens trifft auch Wirken ohne Omen;
   dort zeichnet das Modul, und nach dem Wirken steht nichts mehr in der Liste. Endet das Spiel mitten im Wirken ohne
   Entladen, hat Splatoon nichts gespeichert.
3. *Ausgeliefert, und nichts ändert sich:* Seine Projection ist aus (Splatoons Voreinstellung) – dann zeigt sie keine
   falschen Ringe, und RSR zeichnet wie bisher. Eine ältere BossMod-Fassung ohne `Configuration`: RSR nimmt die
   3D-Anzeige als aus und zeichnet, ebenso, wer sie nie einschaltet. Benennt BossMod seine Aktionslisten um, überlässt RSR
   dem laufenden Modul jedes Wirken, und die Spur nennt es. *Messweg:* die Spurzeilen „area display:“ (Quelle je Lage, Sperre je Aktion).

**Ausgeschlossen:** Kegel und Ringe ohne Omen mit geratener Form zu zeichnen (so unbelegt wie Splatoons 180°);
Wirkformen außer Kreis, Linie und Kreuz; eine eigene Zeichnung neben Splatoon (Projektion, Clipping, Kosten je Bild für eine Aufgabe, die
Splatoon kann).

## Was gemessen wird, und was nicht

**Der höchste Anteil im Effektsatz, nicht der mittlere.** Ein Effektsatz trifft acht Mitglieder mit
verschiedener Maximalgesundheit und verschiedener eigener Minderung; der höchste Anteil gehört
typischerweise dem Stoffträger und sagt, wie hart die Aktion den am stärksten Betroffenen trifft.
Genau danach fragt die Entscheidung.

**Eine Serie zählt als ein Angriff** (A349, A480, `Watcher.SeriesShare`). Landet eine gelistete Aktion mehrmals, folgt
jede Landung der vorigen also schneller als ihre Wirkzeit laut Aktionsblatt, werden die Anteile je Mitglied addiert und der
höchste Summenanteil abgelegt, höchstens die ganze Maximalgesundheit. Ersticken des Fleisches (6 s Wirkzeit) traf ihn am
19.10.2026 zweimal je viermal im Abstand von 3 s, mit bis zu 24 % je Treffer und zusammen 49 und 54 %: einzeln ein
Treffer, der ihn über der Flächenheilschwelle lässt, zusammen nicht. Der Text von „Skip mitigation for small area casts"
mindert voll, wenn nach dem Treffer Heilung fällig wird; mit dem Einzeltreffer hätte die Regel die Minderung gegen die
ganze Serie gespart.

**Gleich welcher Gegner wirkt.** Die Serie gilt dem, was die Gruppe nacheinander trifft, nicht dem Wirkenden. Die Leser
der Tabelle bewerten je angekündigtem Cast nur diesen einen (`DataCenter.AnnouncedAreaShare`); ohne die Summe sähen sie
beim zweiten und dritten Wirken jeweils einen Treffer. Zwei Arten kommen in seinen Mitschnitten vor (25.10. bis
01.11.2026, alle gemessenen Flächenaktionen nachgerechnet, `area_series_model.py`):
- *Mechanikobjekte,* nie angegriffen, je ein Wirken: Ersticken des Fleisches (vier Türme in 9 s), Chemiebombe (vier in
  9 s), Explosion (drei in 5 s), Verfluchter Blick (acht Verfluchte Augäpfel, nicht anvisierbar, gemeinsam erschienen und
  entfernt, alle 3 s ein Blick, 21 s); dazu gleichzeitige Gruppen (Großer Meteorit, Dunkler Regen, Kritzelei). Eine
  Mechanik; ihre Summe ist ihr Schaden.
- *Ein Rudel angreifbarer Gegner:* Schockwelle (drei Gegner in 2,9 s), Augen auf mich (zwei in 3,6 s), Schlangenpeitsche
  (zwei in 2,0 s). Die Treffer kommen meist, bevor eine Heilung dazwischen landet („Tragende Annahmen“). Wirkt ein Gegner allein, bewertet die Summe
  ihn zu hoch – Fehlerrichtung sicher.

Verfluchter Blick steht mit 38 % in der Tabelle: zwei Blicke zu je 18 bis 19 % auf ein Mitglied, das sich nicht
abwandte; 66 von 78 Zielen trafen die Blicke nicht. Die Verkettung der acht Augäpfel ist richtig, sie sind eine
Mechanik (C142). Hoch ist der Wert, weil ein Mitglied die Mechanik verfehlte und überlebte
(„Ein verfehlter, aber überlebbarer Treffer bewertet den Cast zu hoch“); die Fehlerrichtung ist sicher.

**Ein neues Wirken desselben angreifbaren Gegners beginnt eine neue Serie** (A480). Landet ein anvisierbarer Gegner, der
in der laufenden Serie schon traf, wieder, und liegt seine eigene vorige Landung darin mindestens eine Wirkzeit zurück, hat
er neu gewirkt: Die Runde des Rudels ist vorbei, die Landung beginnt eine neue Serie. Liegt sie kürzer zurück, ist es ein
weiterer Treffer desselben Wirkens und bleibt in der Serie.
- *Warum:* Ohne diese Grenze läuft die Serie in einem großen Pull weiter, solange irgendein Gegner die Lücke füllt, und die
  Summe wächst mit der Dauer des Pulls statt mit dem Angriff. Abgelegt wird der höchste Wert, der Fehler bliebe also.
  Nachgerechnet über 200 Pulls zu 45 s (`area_series_model.py`; Wirkzeit 3 s, jeder Gegner wirkt mit
  zufälligem Beginn alle 8 oder 12 s ±20 %, jede Landung trifft jedes Mitglied mit 8 %, Heilung zählt nicht, weil die
  Tabelle summiert, was der Angriff nimmt): Drei Gegner, die alle 8 s dieselbe Fläche zu 8 % wirken,
  stünden mit 64 % statt 24 %, vier bis sechs mit 100 %; bei 12 s ab fünf Gegnern 80 % statt 40 %. Jedes Wirken des
  Rudels zählte dann als fast tödlich: Minderung und Vorausheilung bei jedem, „Skip mitigation for small area casts" spart
  nie, und die mitgelernte Dauer der Serie lässt keine Minderung mehr zählen.
- *Mechanikobjekte bleiben ausgenommen:* Ein Helfer, der in derselben Mechanik zweimal wirkt, teilte sie sonst, und nur ein
  Teil der Türme wäre bewertet – die unsichere Richtung. Gemessen wird `IsTargetable` des Wirkenden bei der Landung; ein
  Boss, der vor ihr unanvisierbar wird, zählt als Mechanikobjekt, und die Serie läuft wie bisher.
- *In seinen Mitschnitten* (sechs Mitschnitte, 25.10. bis 01.11.2026, 160 Serien, A480) landet kein Gegner zweimal in
  derselben Serie, ebenso in 34 Mitschnitten vom Dezember 2026 (21 Serien gelisteter Aktionen, neun davon mit einem
  angreifbaren Gegner, die längste unter 4 s); die Regel ändert dort nichts. Was sie teilt, schreibt eine Zeile ins `DefenseTrace.log`.
- *Fehlerrichtung zu kurz:* Ein anvisierbarer Gegner, dessen eines Wirken dieselbe Aktions-Id in größerem Abstand als
  seiner Wirkzeit treffen lässt, während dazwischen andere landen, würde geteilt. Dann stünde nur ein Teil der Treffer in der Tabelle, bis eine Landung mit mehr Treffern ihn anhebt.
- *Bestand:* Die Serie wird nicht gespeichert, nur ihre Summe; ein schon aufgelaufener Wert lässt sich nicht
  nachträglich zerlegen. Sein Upload vom 01.11.2026 zeigte keinen (A480): Die gelernten Serienspannen (sechs Einträge)
  lagen außer bei Verfluchter Blick bei höchstens 1 s, und die längste Serie angreifbarer Gegner in den
  Mitschnitten bis dahin sind drei Landungen in 2,9 s. Einen älteren, unerkannten senkt erst die Revision über einen Spielpatch.
- *Verworfen:*
  - Je Wirkendem trennen und nur gleichzeitige Landungen zusammennehmen: zerlegte Ersticken des Fleisches, Chemiebombe
    und Verfluchter Blick in Einzeltreffer, und die Minderung fehlte gegen die ganze Mechanik.
  - Die Serie auf eine Wirkzeit ab ihrer ersten Landung begrenzen: teilte Ersticken des Fleisches (9 s bei 6,0 s Wirkzeit).
  - Eine Höchstzahl von Landungen: eine erfundene Zahl.
- *Gegenhypothesen:*
  - Kein Defekt: In seinen Mitschnitten läuft keine Serie auf. Der Höchstwert hält aber einen einzigen Lauf fest, und große
    Pulls gleicher Gegner gibt es in jedem Dungeon (Modell unter *Warum*).
  - Ausgeliefert, und nichts ändert sich – warum? Weil die Lage in seinen Inhalten bisher fehlt (null von 181 Serien), und
    weil ein schon aufgelaufener Wert bleibt (Bestand).

**Verschiedene Aktionen, die zusammen landen, zählen zusammen** (A1398, `DataCenter.AnnouncedShareOf`). Die Serie gilt je
Aktion; wirken zwei Gegner zugleich zwei verschiedene gelistete Aktionen, stehen zwei Werte in der Tabelle, und die Gruppe
nimmt beide. Der angekündigte Anteil eines Casts ist deshalb für jedes lebende Mitglied, das er erreicht, sein Wert plus der
Wert jeder anderen gelisteten, gemessenen Aktion, die dasselbe Mitglied erreicht und höchstens einen GCD davor oder danach
landet; es gilt das Mitglied mit der größten Summe. Leser: Größenregel, große Fläche, Vorausheilung, „wen er tötet“, die
Haltgründe und die Zurückhaltung bei kleinem Cast.
- *Warum ein GCD:* So lange passt kein Heil-GCD zwischen die Treffer. Landet der zweite später, fällt die Entscheidung
  über ihn erst nach dem ersten, und die Größenregel liest die Gesundheit, die dann da ist.
- *Jede Aktion einmal:* Wirken mehrere Gegner dieselbe Aktion, steht ihre Summe schon in der Tabelle („Eine Serie zählt als
  ein Angriff“). Das gilt auch für den letzten Ausweg der Heiler, der je Mitglied summiert.
- *Nicht mitgezählt:* ein Blick (er verfehlt, wer wegschaut) und ein unterbrechbarer Cast vor seinem letzten GCD.
- *Gemessen* (27 Mitschnitte bis 22.12.2026, 1.218 Landungen gelisteter Casts auf mindestens zwei Mitglieder): 14-mal trafen
  verschiedene Aktionen binnen 2,5 s dieselben Mitglieder. In drei Fällen blieb jede einzeln unter 25 %, zusammen waren es
  35 bis 47 % (Aegis der Furie, Brodelnder Kampfgeist, Wirbellichtklinge). In den übrigen verlangte meist schon die stärkere
  die Minderung, Vorausheilung und „wen er tötet“ rechneten aber mit ihr allein: Asche zu Asche 70 % und 0,36 s später
  Schreie der Verdammten 52 %, zusammen mehr als die ganze Gesundheit; Superzyklon 13 % und 2,2 s später Windschlag 51 %.
- *Verworfen:* Nullvariante – die Gruppe steht vor 47 % ohne Minderung und ohne Vorausheilung. Die Serie über verschiedene
  Aktionen lernen – jede stünde dann auch allein mit der Summe in der Tabelle. Alle Casts auf dem Bildschirm summieren, gleich
  wann sie landen – zwischen zwei weit entfernten Landungen heilt die Gruppe.
- *Preis:* Weicht das Mitglied einem von beiden aus, fällt eine Minderung oder Heilung zu früh; die Fehlerrichtung ist sicher.
- *Falsifikation:* „Kein Defekt“ widerlegen die drei Fälle. „Falsche Option“: Zu hoch wird die Summe nur, wo die Form beide
  Male trifft und das Mitglied noch ausweicht; das gilt für jeden einzelnen Cast ebenso. „Ausgeliefert, und nichts ändert
  sich“: Die Casts müssen zugleich auf dem Bildschirm stehen; in neun der 14 Fälle begannen sie im Abstand von höchstens
  0,4 s; in den fünf mit Windschlag wirkte dieser seit 7,3 s, als Superzyklon begann, und landete als zweiter.

**Gemindert ist eine Serie nur so weit, wie die Minderung bis zu ihrem letzten Treffer steht** (A460). Die Flächenserie
lernt wie die Tankbuster-Serie (A454) ihre Dauer vom ersten bis zum letzten Treffer, als höchsten Wert je Aktion
(`OtherConfiguration.AreaSeriesSpan`), und `DataCenter.AreaShareNow` zählt nur Minderung und Erhöhung der
Maximalgesundheit, die über die Restzeit des Casts und diese Dauer hinaus stehen. Für alle Leser der Tabelle zugleich:
die Größenregel, die Vorausheilung, den großen unterbrechbaren Cast und den gehaltenen BossModReborn-Raidwide.
- *Warum:* Ersticken des Fleisches – vier Türme aus je eigenem Cast eines Helfers (Bodyweight Exorcism,
  #48882, 6,0 s laut Blatt), 3 s versetzt – trifft bis
  9 s nach dem ersten Turm (seine Protokolle vom 25. und 29.10.2026). Eine Gruppenminderung von 10 s, 3 s vor dem
  Ende des ersten Balkens gelegt, endet nach dem dritten und vor dem vierten Turm; die Größenregel rechnete sie für die
  ganze Summe, konnte die eigene Minderung auslassen, und der letzte Turm kam ungemindert.
- *Preis:* Eine Minderung, die nur die ersten Treffer deckt, zählt gar nicht – gerechnet wird, als träfe die ganze
  Summe ungemindert. RSR mindert dann eher einmal zu viel; nach seiner Spielweise der sichere Fehler, weil die
  Wahrscheinlichkeit des Treffers bekannt ist (er ist angekündigt). Eine Mechanik, die länger trifft, als eine Minderung
  steht – Verfluchter Blick über 21 s –, zählt ungemindert; die Serie eines Rudels endet mit seiner Runde („Ein neues Wirken desselben angreifbaren Gegners beginnt eine neue Serie“).
- *Ausgeschlossen:* den schon gelandeten Teil einer offenen Serie von der Summe abziehen, wenn ihr nächster Cast
  angekündigt wird (sein Protokoll vom 29.10.2026: vor jedem Turm „hit 99 %"). Läuft die Serie heute länger als die
  gespeicherte, rechnete der Abzug den nächsten Cast zu klein; und die Vorausheilung nach dem ersten Turm ist meist
  ohnehin begründet – drei Türme zu 19 % stehen gegen ein Mitglied bei 80 %. Ebenso ausgeschlossen: die Minderung je
  Treffer zeitlich aufzuteilen; die Treffer einer Serie kennt die Tabelle nicht einzeln.

**Fortgeschrieben wird als Höchstwert über alle Durchläufe einer Spielversion.** Innerhalb einer Version kann der Wert
nur steigen, und jeder Anstieg wirkt beim nächsten Verbrauch sofort; senken kann ihn nur die Revision nach einem
Versionswechsel (Abschnitt „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“).

**Gemessen wird nur ein Treffer, den das Mitglied überleben kann; abgelegt wird höchstens seine ganze
Maximalgesundheit** (A298, `Watcher.NoteAreaHit`). Ein Treffer, dessen gemeldeter Betrag die ganze Gesundheit
erreicht, tötet aus voller Gesundheit und durch jede stehende Barriere, was immer Heilung und Minderung tun.
Er sagt nicht, wie hart der Cast die Gruppe trifft, sondern dass dieses Mitglied die Mechanik verfehlt hat.
Belege aus seinen Protokollen: Megatod (#6090, Forgall) traf ihn ohne Debuff mit 941 % der Maximalgesundheit und
mit Debuff 41 Sekunden später mit 10 % (DefenseTrace cf840808); Nekrotische Gefahr (#40646, Forschungsleiter
Kanilokka, Schaden fällt zum Rand hin ab) traf ihn am Rand mit 6 %, gespeichert waren 588 %. Sein Hinweis
(16.10.2026): „megatod tritt mit tot ein, wenn man nicht einen debuff auf sich hat, der durch betreten einer
schadensfläche entsteht. heilung dagegen ist unmöglich." Gespeichert hielt der eine Fehlschlag den Wert für immer,
und jeder Leser nahm den Cast für einen tödlichen Raidwide: Vorausheilung, sobald jemandem Gesundheit fehlte,
weichende Rückhaltungen, Minderung, und der Tankbuster-Plan zählte die Gruppe als tot. Ein solcher Treffer zählt
weiter für die Aufnahme in die Liste und für „hat dich erreicht", nicht für den Anteil; `DefenseTrace.log` nennt
ihn („hit beyond max HP … not measured"). Ein Treffer, den das Mitglied nur hinter seiner Barriere
überlebt, wird als ganze Maximalgesundheit abgelegt: Er nimmt ihm alles, was Heilung herstellen kann, und weil
kein abgelegter Wert darüber liegt, erkennt das Laden einen älteren.

- *Barriere:* Der gemeldete Betrag ist der Teil hinter ihr (Abschnitt „Der geschluckte Teil eines Treffers“). Die Grenze
  vergleicht ihn deshalb mit der Maximalgesundheit allein: Wer sie hinter seiner Barriere noch ganz verliert, stirbt aus
  voller Gesundheit.
- *Ein Cast, den niemand überlebt,* bleibt unbewertet, und unbewertet heißt mindern wie vor der Tabelle. Eine
  Kennzeichnung „Mechanik, nicht mindern" ist verworfen: Ein Raidwide, der alle nur mangels Minderung tötete,
  würde danach nicht mehr gemindert, tötete im nächsten Versuch wieder und würde nie gemessen.
- *Ältere Werte:* Was über der ganzen Maximalgesundheit steht, lässt das Laden aus, und das Speichern holt es
  nicht aus der Datei zurück (`OtherConfiguration.IsWithinWholeHealth`) – sonst höbe es jede neue Messung derselben
  Aktion wieder an. In seiner Datei vom 16.10.2026 betrifft das Megatod, Nekrotische Gefahr, Bestialisches
  Brüllen (#40610, 169 %) und Voller Schwinger (#7378, 109 %). Bis zu ihrer nächsten Landung sind sie unbewertet.
  War Voller Schwinger ein Raidwide, den jemand hinter seiner Barriere überlebte, steht er danach wieder bei der
  ganzen Maximalgesundheit; war es ein Fehlschlag, beim Treffer der Überlebenden.
- *Die Tankbuster-Tabelle* hat diese Grenze bewusst nicht. Dort ist ein Treffer über der Maximalgesundheit die
  Auskunft, die der Plan braucht – ungemindert tödlich, also Minderung oder Unverwundbarkeit –, und abgelegt wird
  ohnehin der ungeminderte Wert.

**Ein Schadenseintrag ohne Betrag wird nicht gemessen.** Der Lernpfad (`Watcher`) zählt einen Treffer für die
Aufnahme, wenn `FullAmount(damageEffect) > 0 || (damageEffect.param0 & 6) == 6`; die zweite Hälfte zählt einen
Treffer, bei dem kein Betrag ankam. Gemessen wird nur, wo Schaden ankam: an der Gesundheit oder an einer Barriere. *Die genaue Bedeutung dieses Flags
ist hier nicht belegbar* und wird nicht behauptet — sicher ist nur, dass `value` dann nicht der Einschlag ist. Ein
Treffer, den eine Barriere ganz auffängt, meldet null; sein Wert ist, was die Barriere beim Zufügen verliert (Abschnitt
„Der geschluckte Teil eines Treffers“). Für die
**Aufnahme** zählt ein Eintrag ohne Betrag weiter, wie Upstream es führt: mit dem Flag. Ein Mitglied unter
Unverwundbarkeit trägt gar keinen Schadenseintrag, sondern die Effektart „unverwundbar"; es zählt für die Aufnahme als
erreicht, ebenso Ausweichen und Widerstand (`Watcher.ReachedTarget`, A452). Sonst käme ein Raidwide, der landet,
während ein Tank unter Hallowed Ground oder Superbolide steht, bei dieser Landung nicht in die Liste – ein Tankbuster,
den ein Patch zur Fläche machte, bekäme beim nächsten Cast noch einmal den Tankbuster-Plan (sein zweiter Prüffall).

**Null ohne Verlust ist kein Schaden** (A366, A1281, A1772). Trägt jedes erreichte Mitglied einen Schadenseintrag von null und
verliert beim Zufügen keines einen Teil seiner Barriere, macht die Aktion keinen Schaden. Eine gelistete, noch
unbewertete Aktion bekommt dann den Wert 0 – ab zwei erreichten Mitgliedern, damit ein Einzelner nicht für die Gruppe
spricht. Unverwundbarkeit, Ausweichen und Widerstand kommen als eigene Effektarten, nicht als Schadenseintrag. Bleibt
offen, ob eine Barriere fiel, bleibt die Aktion unbewertet, also gemindert – die sichere Richtung. Anlass:
Impakt (#36794, Eliminator in Alexandria) traf am 25.10.2026 alle vier mit null und blieb unbewertet;
„unbewertet heißt mindern" gab bei jedem Cast Linderung aus. Mit 0 ist es ein kleiner Cast, den
„Skip mitigation for small area casts" auslässt. Kommt der Schaden erst als Folgetreffer, gilt die 0 nicht: Sie wird erst
abgelegt, wenn ein GCD vergangen ist, ohne dass ein gleichnamiger Treffer oder einer ohne eigene Wirkzeit mindestens zwei
Mitglieder traf („Ein Folgetreffer unter anderem Namen zählt innerhalb eines GCDs“). Endet der Kampf vor diesem GCD,
bleibt die Aktion unbewertet: Ein Folgetreffer, der die Gruppe auslöscht, beendet den Kampf selbst, und mit 0 gespeichert
fiele beim nächsten Versuch der Schutz gegen ihn aus. Trifft er später mit Schaden, hebt die Höchstwertregel den Wert wie
jeden anderen. Die Leser unterscheiden „nicht bewertet“ (kein Eintrag) von 0.

**Aufnahme und Fortschreibung haben verschiedene Bedingungen.** Aufgenommen wird nur, wenn **jedes** Gruppenmitglied im
selben Effektsatz getroffen wurde — richtig, denn „alle getroffen“ belegt einen Gruppentreffer; ob er im laufenden Kampf
ausweichbar ist, entscheidet die Anwendung
(„Raidwide oder ausweichbare Fläche: Die Aufnahme trennt nicht, die Anwendung trennt (A750)“). Für die
**Fortschreibung** einer bereits anerkannten Id ist dieselbe Bedingung falsch: Ein Raidwide, bei dem ein Mitglied tot,
unverwundbar oder außer Reichweite war, träfe sie nicht und würde die Messung verwerfen — ausgerechnet in den harten
Kämpfen. Dort genügt ein beobachteter Treffer auf ein Gruppenmitglied. Ebenso greift die Fortschreibung bei
**bekannten** Ids: `HashSet.Add` fasst eine vorhandene Id nicht mehr an, und ohne diesen Zusatz bekäme kein Alteintrag
je ein Potential — die ganze hybride Form wäre für die 850 Einträge des ausgelieferten Bestands („Antwort“) wirkungslos.

**Raidwide oder ausweichbare Fläche: Die Aufnahme trennt nicht, die Anwendung trennt (A750).** Aufgenommen wird, was
die ganze Gruppe getroffen hat. Dazu gehören neben Raidwides auch Stack, Turm, Streuung, Rückstoß über die ganze Fläche
und Schaden mit Abfall zum Rand, denn diese Treffer erreichen alle, und eine Gruppenminderung hilft dort wie beim
Raidwide. Ob eine gelistete Fläche im laufenden Kampf jemanden erreicht und ob ein Schritt hinausführt, entscheidet
jeder Leser erst im Moment des Drückens, an der Form und den Positionen:
- Die Flächenflagge und der Selbstschutz prüfen die Reichweite erst im letzten GCD vor dem Treffer (`IsHostileCastingBase`,
  `AreaCastReachesParty`, `AreaCastCanReachPlayer`). Wer bis dahin hinausgegangen ist, bekommt keine Minderung mehr.
- Die Sperre vor einem Zauberbeginn (`CertainDodgeableWithin`) und die Sperre vor Limit Break, langem Kanal und KI-Weg
  (`FirstDodgeableWithin`, Konzept 03, „Ausweichen in der Sperre (Tank, Heiler)“) lassen eine gelistete Fläche als
  ausweichbar gelten, wenn ihre gemessene Form den Spieler erreicht und ein lebendes Mitglied draußen lässt
  (`CastCertainlyDodgeable`). Ein Raidwide erreicht alle und bleibt unausweichlich.

*Gemessen an seinen 63 aufgenommenen Ids (Upload vom 13.11.2026):* BossModReborn (7550528, 13.11.2026) führt 58 davon
in einem Modul (Werkzeugquelle, aus Mitschnitten gebaut); die Einordnung steht in dessen Kommentaren und Komponenten. Danach sind es Raidwides, Schaden mit Abfall,
Rückstöße, Stacks (Reichweite 6 auf einem Spieler), Türme (4 und 8) und ein Köder-Treffer
(#49966, im Blatt Kreis 40 um das Ziel). Ausweichbar sind nach den Modulen nur der Kreis „the
Dragon's Voice" (#3344, `SimpleAOEs` 30) und zwei Blicke in einer FATE (#47148, #47152, `CastGaze`).

*Verworfen, ein Merkmal aus den Spieldaten bei der Aufnahme (`CastType`, `EffectRange`, Omen):* An diesen 63 Ids
trennt es falsch herum. 18 haben ein Omen. 15 davon sind nach ihrem Modul Gruppentreffer: Abfall-Kreise, Rückstöße
über die Fläche, Türme. Die drei ohne Modul tragen dieselben Omen (27 wie die Abfall-Kreise, 348 wie der Rückstoß
„Leaping Cleave“); dass auch sie Gruppentreffer sind, ist daraus geschlossen und nicht belegt. Die kleinen Reichweiten
(4 bis 8) sind Stacks und Türme. Ein Filter „Omen" oder „kleine Reichweite" hätte also
rund 25 richtige Aufnahmen verworfen, mit ihnen die Gruppenminderung vor diesen Treffern. Die drei ausweichbaren Ids
dagegen hat er nicht erkannt: Kreis 30 ohne Omen, Blicke Kreis 30 und 50 ohne Omen, alle der Art 2 wie die
Raidwides. Was ein Blick ist, steht in keinem Feld der Aktion; BossModReborn erkennt ihn am Modul.
- *Im Kampf:* Vor dem Kreis der Hunde in Dun Scaith geht eine Gruppenminderung nur, wenn im letzten GCD der Spieler
  oder zwei Mitglieder darin stehen. Steht der Heiler darin, startet er dort kein Limit Break mehr, solange ein anderes Mitglied
  draußen steht. Vor einem Blick geht keine Gruppenminderung („Gegen einen Blick keine Gruppenminderung“).
- *Preis:* Ein Raidwide, dessen Form ein lebendes Mitglied nicht erreicht, etwa einen Fernkämpfer jenseits von
  Reichweite 30, gilt in den Sperren als ausweichbar. Limit Break und langer Kanal warten dann bis nach dem Treffer, so
  wie bei jedem ungelisteten Cast, der den Spieler erreicht. Die Raidwides, die ein Modul ohne Komponente listet,
  reichen fast alle 30 bis 100 Yalm („BossModReborns Anzeige in der Welt“); einen Fernkämpfer verfehlen sie nur, wenn
  der Wirkende weit von ihm am Rand steht. Wie oft das vorkommt, ist unbelegt.

**Die Messung hat diese Tore**, jedes einzeln hinreichend, um sie zu verhindern: Der Effekt-Hook liefert überhaupt
Treffer; die Quelle ist ein Gegner der Gegnerliste, eine nicht anvisierbare Figur der Gegnerseite (Kämpfer, Teil eines
Gegners, Helfer, ohne Unterart; kein Gruppenmitglied) oder eine anvisierbare Figur der Gegnerseite, deren Aktion ein
Gruppenmitglied erreicht („Casts unsichtbarer Helfer zählen wie die sichtbarer Gegner“); eine Aktion mit Wirkzeit; eine
reguläre Aktion der Kategorie Zauber, Waffenfertigkeit oder Fähigkeit; ihre Id in der Flächenliste; ein Betrag über null
bei einem Gruppenmitglied, der dessen ganze Maximalgesundheit nicht erreicht
(„Gemessen wird nur ein Treffer, den das Mitglied überleben kann“); der Spieler nicht über der Synchronisationsstufe und
nicht in einer Gruppe ohne Beschränkung („Ohne Stufensynchronisation: nicht abgelegt“). Ausnahme vom Betrag: Trägt jedes
erreichte Mitglied, mindestens zwei, null und verliert keines einen Teil seiner Barriere, bekommt eine unbewertete Aktion
den Wert 0 („Null ohne Verlust ist kein Schaden“).

**`Record enemy AoE actions` und die Gruppengröße gelten nur der Aufnahme in die Liste, nicht der Messung.** Die Option
stammt von Upstream (2023) und entscheidet, ob neue Ids in die Liste kommen; wer sie ausschaltet, will die kuratierte
Liste so behalten, wie sie geliefert wurde. Die Mindestgröße von vier ist die kleinste Gruppenzusammensetzung des Spiels
(`ContentMemberType`, Zeile 2: je ein Tank, Heiler, Nahkämpfer, Fernkämpfer); darunter trifft auch ein Kegel oder ein
kleiner Kreis alle, und „alle getroffen" belegt keinen Gruppentreffer mehr. Für eine bereits gelistete Id beantwortet
die Messung nur, wie hart sie trifft — das hängt an keiner der beiden Bedingungen. Stünde die Messung dahinter, fiele
sie für jeden aus, der die Option abschaltet oder mit Duty Support ohne NPC-Gruppenoption spielt, und mit ihr alle drei
Leser: das Auslassen kleiner Casts, das Heilen vor einem großen und das Aufheben einer Zurückhaltung. Eine Messung über
der Stufe, auf die der Inhalt synchronisiert, oder in einer Gruppe ohne Beschränkung wird nicht abgelegt
(„Ohne Stufensynchronisation: nicht abgelegt“): Sie fiele zu klein aus, und im nächsten synchronisierten Lauf ließe die
Größenregel die Minderung aus. In Occult Crescent kämpft er meist ohne Vierergruppe; die Aufnahme greift dort deshalb nicht, und in keinem seiner Protokolle
bis zum 17.10.2026 stand ein Cast von dort in der Liste (A299). Die Raidwides dieses Inhalts bringt die mitgelieferte Liste („Die mitgelieferten Listen: Upstream, cactbot
und BossModReborn“).

**Woran die Messung hängenbleibt, zählt das Listenfenster** seit dem Laden des Plugins je Grund: wie oft ein
gegnerischer Cast den Spieler traf und an welchem Tor er hängenblieb („Casts this session"), und davor, was der
Effekt-Handler überhaupt erhält („Effect handler": Effektsätze, davon von Gegnern, davon mit Schaden am Spieler, dazu
Fehler und der erste Fehlertext). Null Sätze heißt: Der Hook liefert nichts. Sätze ohne Gegnertreffer heißen: Der Filter
vor der Messung verwirft sie. Fehler heißen: Der Handler bricht vor der Messung ab.

**Die Aktionsart wird als ein Byte gelesen** (A177, belegt an seinem Protokoll vom 27.09.2026). ECommons führt
`EffectHeader.ActionType` an Offset 0x1F mit dem Enum `ActionType` der ClientStructs, und dessen zugrunde liegender Typ
ist `uint` (aus der Assembly gelesen). Das Spielfeld ist ein Byte; ClientStructs legt `Flags` an 0x20 und `NumTargets`
an 0x21. Vier Bytes breit gelesen ergab sich `0x00NN0001`: im niedrigen Byte die Aktionsart, im dritten die Zahl der
Ziele — in allen 422 Protokollzeilen. Der Vergleich mit `ActionType.Action` schlug damit genau für jeden Satz fehl, der
jemanden traf: Die Tabelle blieb leer, und ebenso wenig wurden neue Ids aufgenommen, auch bei Upstream. ECommons las das
Feld bis 3.2.1.25 so; sein `ActionEffectSet` wählte damit zwischen Aktion, Gegenstand und Reittier, und mit Zielen fiel
jeder Gegenstand in den Zweig „Aktion". ECommons liest das Byte ab 3.2.1.26 selbst (`ActionTypeByte`, Commit 26d30b9,
15.10.2026), und RSR bindet eine Fassung ab 3.2.1.26 ein (A296); RSRs eigene Lesung über das niedrige Byte bleibt und
ist damit gleichwertig.

**Sofortaktionen zählen nicht mit:** Sie werden nie bewertet und erscheinen nicht in der Zählung je Grund — sonst
überschriebe jeder Auto-Attack binnen einer Sekunde den Grund eines Raidwides.

**Eine leere Flächenliste misst nichts**, gleich wie der Kampf verläuft; beide Fenster melden sie rot. Die kuratierte
Liste ist ins Plugin eingebaut (`ActionLists.HostileCastingArea`, Upstream 3c6ce9ee2), und die Datei
`ListChanges/HostileCastingArea.json` hält nur seine Ergänzungen und Entfernungen; leer wird die Liste nur, wenn er
alles entfernt oder das Laden abbricht. Ein abgebrochenes Laden wird nicht gespeichert (A196, A341): Die leere Liste
ergäbe sonst „alles entfernt“ in der Änderungsdatei, und jeder spätere Start läse die Liste leer. Eine unlesbare
Änderungsdatei wird als `.corrupt` beiseitegelegt; dann gilt ihr letzter geschriebener Stand, ohne ihn die eingebaute Liste. Liegt beim Start noch die alte Datei
mit der ganzen Liste, wird sie einmal übernommen: Seine Ergänzungen (auch aufgezeichnete Ids) bleiben, Entfernungen
nicht, und die alte Datei wird gelöscht (Upstreams Migration).

### Der geschluckte Teil eines Treffers

**Der gemeldete Betrag eines Treffers ist, was hinter der Barriere übrig bleibt; gemessen wird der ganze Treffer.**
Gegnerische Treffer auf Gruppenmitglieder in 28 Mitschnitten vom 01. bis 22.12.2026, die Meldung gegen das Zufügen
derselben Sequenz (A1281): Fing eine Barriere einen Teil auf, fiel die Gesundheit in 6.208 Treffern genau um den
gemeldeten Betrag, in 8 um den Betrag weniger der Barriere, 77 passen zu keinem von beiden. Fing sie alles auf, meldeten
5.638 null und 13 ihren vollen Betrag. Der geschluckte Teil war im Median 45 % des Treffers, in jedem zehnten 85 % und
mehr. Ohne ihn liegt ein gelernter Wert unter einer Heilergruppe mit Schilden bei der Hälfte des Treffers, und genau
diese Messung sähe sauber aus: Sie dürfte Schutz einsparen und einen richtigen älteren Wert senken.

- *Rechnung:* Barriere beim Eintreffen der Meldung, weniger dem, was früher gemeldete, noch offene Treffer davon nehmen,
  weniger der Barriere nach dem Zufügen, nie unter null. Zugefügt ist ein Treffer, sobald der Client ihn in seiner Liste
  gemeldeter Effekte bestätigt, der Eintrag nach dem ersten Sehen verschwindet oder die Gesundheit um den Betrag gefallen
  ist (dieselbe Liste wie Konzept 07, „Der gemeldete Treffer“). Die Barriere zeigt das Spiel in ganzen Prozent der
  maximalen Gesundheit; genauer ist der geschluckte Teil nicht.
- *Die Barriere fällt im Client nicht im selben Bild wie die Bestätigung* (A1551): Von sieben Tankbustern auf Tanks mit Barriere am
  24.12.2026 (Build bb01f991d) las RSR beim Zufügen fünfmal noch den alten Wert, rechnete einen geschluckten Teil von 0 % und maß
  0 bis 5 % statt 40 bis 47 %; vier dieser Werte gingen als sauber in die Tabelle. Der Mitschnitt zeigt in allen fünf, dass die Barriere
  von 24 bis 38 % auf höchstens 1 % fiel. Ein
  zugefügter Treffer, um den sich die angezeigte Barriere noch nicht bewegt hat, bleibt deshalb offen, bis sie fällt, längstens bis zur
  Wartefrist. Bleibt sie stehen, war ein ganz geschluckter Treffer kleiner als die Anzeige und zählt mit null; kam Schaden durch, ist die
  Messung unbestätigt. In 28 Mitschnitten fiel die Barriere bei 19.961 von 21.689 Treffern; bei 604 blieb sie stehen und nichts kam durch,
  bei 897 trotz Schadens, bei 227 stieg sie. Welches Paket den Wert im Client setzt, ist unbelegt; die Regel hängt nicht daran.
- *Gegenprobe:* 368 Treffer auf Mitglieder mit Barriere, je gegen die Mitglieder derselben Landung ohne Barriere
  gehalten: Der gemeldete Betrag allein ergibt im Median 0,50 des Vergleichswerts, die Rechnung 0,98.
- *Wer ihn mitzählt:* die Flächentabelle, die Tankbuster-Tabelle, die Tabelle gezielter Treffer, der Gesamtschaden einer
  Trefferserie, die Gefahr je Gegner, der größte Treffer für das Tragen durch einen Heilung-über-Zeit-Effekt, der
  Schadensstrom für The Blackest Night und der Tankwechsel („würde eine Wiederholung töten“). Die Anzahl einer Serie zählt
  ihn nicht: Die Glocke löst ein ganz geschluckter Treffer nicht aus (Konzept 08, *Die Serie, wie die Glocke sie zählt*).
  Bei seinen gemeldeten Werten bleiben der gemeldete tödliche Treffer (Konzept 09) und der größte Stoß im Crucible: Beide
  fragen, was die Gesundheit verliert.
- *Zeitpunkt:* Eine Landung, von der ein Teil noch offen ist, wird erst nach dem Zufügen abgelegt, im Median 0,62 s später,
  Landungen derselben Aktion in ihrer Reihenfolge. Ein Leser sieht den Wert also beim nächsten Cast, wie bisher.
- *Meldet ein Treffer null und verliert die Barriere dabei kein angezeigtes Prozent,* war er kleiner als die Anzeige: Er zählt
  mit null, nach Ablauf der Wartefrist. Nur ohne Barriere gilt eine gemeldete Null in einer Tankbuster-Serie als aufgehaltener Treffer.
- *Bleibt ein Teil offen* – das Spiel bestätigt nicht innerhalb der längsten gemessenen Wartezeit, mindestens eines GCDs,
  oder eine neue Barriere kam dazwischen (10 der 368) –, gilt, was die Barriere nachweislich verlor. Der Wert ist dann eine
  Untergrenze: Die Fläche nimmt ihn als unsaubere Messung, die hebt und nichts bestätigt; die Tankbuster-Serie wird nicht
  abgelegt.

*Verworfen:* (0) nur der gemeldete Betrag: halbe Werte, die als sauber gelten. (1) Eine Messung unter Barriere
auslassen: In 848 von 2.552 Flächenlandungen traf keine ein Mitglied ohne Barriere, und Tanks tragen beim Tankbuster fast
immer eine; die Tabellen blieben dort leer, und die Rolle ohne Barriere entschiede, was gelernt wird. (2) Die Barriere beim
Eintreffen ganz dazuzählen: in 740 von 7.936 Treffern zu viel, im Median 8 % der maximalen Gesundheit, und weil der
Höchstwert bleibt, setzte je Aktion der eine Fehlgriff den Wert; ganz geschluckte Treffer blieben ungemessen. (3) Der
gemeldete Betrag als unsaubere Untergrenze: spart nichts falsch ein, hält aber einen tödlichen Tankbuster unter Schilden
für überlebbar, und die Unverwundbarkeit bliebe aus.

*Bilanz:* Besser werden die Fälle, in denen heute zu wenig kommt – ein Raidwide, den die Gruppe beim Lernen hinter
Schilden nahm, gilt nicht mehr als klein, und ein Tankbuster, der ohne Barriere tötet, zieht die Unverwundbarkeit.
Schlechter: Alle bisherigen Werte der vier Schadenstabellen stammen aus dem alten Verfahren und gelten als übernommen
(Messverfahren 3, Regel 4): Sie schützen weiter, sparen aber erst nach der nächsten sauberen Messung ein, je Aktion eine
Landung mit vollem Schutz. Läuft eine Barriere in der Zeit zwischen Meldung und Zufügen von selbst ab, zählt sie als
geschluckt; der Wert liegt dann zu hoch, die schützende Richtung.

*Falsifikation.* Kein Defekt? Widerlegt an 6.208 zu 8. Option falsch? Die Rechnung hängt daran, dass der Client seine Liste
auch für andere Mitglieder führt; das belegt nur der Quelltext von BossModReborn. Stimmt es nicht, bleibt jeder ihrer
Treffer bis zur Frist offen und zählt mit dem, was die Barriere bis dahin verlor, als unsauber – zu niedrig wird nichts, was
einspart. Ausgeliefert, und nichts ändert sich? Eine Gruppe ohne Schilde misst wie bisher. *Vorhersage:* In einer Sitzung
mit Schilden steht in `DefenseTrace.log` „absorbed by a barrier“ mit einem Anteil über null, und „not confirmed“ bleibt die
Ausnahme.

## Der Maßstab: der gemessene Anteil, mit belegter Obergrenze

**Ab einem Anteil von 0,25 der Maximalgesundheit ist die Fläche groß, unabhängig vom Zustand der Gruppe.** Darunter
entscheidet der Vergleich mit dem Puffer. Damit ist die Zwei-Schwellen-Form seiner Vorgabe umgesetzt („Antwort“,
„Vorgabe des Auftraggebers“), und zwar ohne eine einzige gesetzte Zahl: Die Obergrenze ist der größte Schild, der seine
Größe im eigenen Wirktext als Anteil nennt **und auf ein anderes Gruppenmitglied gelegt werden kann** — laut Wirktext
„barrier around self or target party member" oder „… all nearby party members". Seine Vorgabe fragt, ob ein Treffer über
dem liegt, was ein großer Schild auf dem Getroffenen auffinge; ein Schild, den nur sein Wirkender trägt, beantwortet das
für niemanden sonst (A140).

| Barriere | Angabe im Wirktext | verwendbar? |
|---|---|---|
| The Blackest Night (#7393) | „absorbs damage totaling **25 % of target's maximum HP**" | **ja** — der Maßstab für „großer Schild" |
| Manaward (#157) | „nullifies damage totaling **up to 30 % of maximum HP**" | im Generator erfasst, **nicht** für die Obergrenze — nur die Schwarzmagierin selbst trägt ihn |
| Shake It Off (#7388), drei Duty-Aktionen (#12991, #20712, #23908) | 15 %, 10 %, 15 %, 10 % der Maximalgesundheit | **ja** — das untere Ende („Das untere Ende braucht keine eigene Konstante“) |
| Magic Shell (#46590), Divine Veil (#3540) | 20 % und 10 % der Maximalgesundheit **des Wirkenden** | nein — der Anteil am Getroffenen hängt an zwei Gesundheitsvorräten |
| Divine Benison (#7432) | „absorbs damage equivalent to a heal of **500 potency**" | nein — Potenz, ohne Heilattribut nicht umrechenbar |
| Adloquium, Succor, Eukrasian Diagnosis/Prognosis | „nullifies damage equaling **% of the amount of HP restored**" | nein — der Prozentsatz fehlt im Text, der geheilte Betrag hängt am Heilattribut |

**Das untere Ende braucht keine eigene Konstante.** „Was unterhalb eines geringen Schildes liegt,
löst nur bei Gruppenmitgliedern mit wenig Gesundheit etwas aus" — das ist wörtlich die Frage, die der
Puffer-Vergleich stellt, und er stellt sie mitgliedsgenau statt an einem Trennwert. Eine zweite
Konstante träfe deshalb keine Entscheidung, die nicht ohnehin fiele.

**Warum die Obergrenze nicht entbehrlich ist — der Beleg stammt aus dem Spiel.** Ohne sie fragt die Regel allein, ob
durch den Treffer **Heilbedarf** entstünde. Das ist eine andere Frage als die nach der Größe des Treffers, und bei
gesunder Gruppe lautet ihre Antwort fast immer nein: Bei einem Puffer von 1,0 gegen die Flächenheilschwelle von 0,65
wird erst oberhalb eines Anteils von 0,35 gemindert, den ein gewöhnlicher Raidwide nicht erreicht. Der Auftraggeber hat
die Folge gemeldet — beim Beschwörer fielen Addle und Schimmerschild mal, mal nicht, abhängig davon, ob die Aktion schon
bewertet war; die andere Ursache derselben Beobachtung steht in „Der Vorfilter davor: der unterbrechbare Cast“.
Minderung soll den Schadensstrom drosseln, **bevor** Heilbedarf entsteht; sie an das Entstehen von Heilbedarf zu
knüpfen, kehrt ihren Zweck um.

## Warum der Anteil und nicht die Potenz

Der Auftraggeber hat die **Potenz** als Maß vorgeschlagen, analog zu Heilzaubern und Schilden, und das
Ziel dahinter ist richtig: eine Größe, die nicht mit Stufe und Gegenstandsstufe altert. Erreicht wird
es auch vom Anteil an der Maximalgesundheit, und der ist der gewählte Maßstab (Erhebung in
`AUDIT_LOG.md` A24).

**Was für die Potenz spricht, und nicht kleinzureden ist: sie wäre minderungsfrei.** Der beobachtete Schaden trägt die
gerade wirkende Minderung mit; zurückgerechnet wird, was die Wirktexte beziffern (A441). Eine Barriere verfälscht
nichts, der Betrag enthält, was sie auffing („Grenzen der Messung“); es bleibt die unbezifferte Minderung. Die Potenz
wäre davon ganz frei. Findet sich eine auswertbare Potenz für Gegneraktionen, gehört sie **neben** den Anteil, nicht an
seine Stelle.

**Was dagegen spricht, in der Reihenfolge des Gewichts:**

1. **Verfügbarkeit für Gegneraktionen ist unbelegt.** Im gesamten Baum wird keine Potenz gelesen; die
   Vorkommen in `ActionId.resx` sind Freitext in den Beschreibungen von **Spieler**aktionen. Der
   beobachtete Schadensbetrag ist demgegenüber nachweislich vorhanden.
2. **Die Potenz altert an der anderen Achse.** Sie ist gegenüber der Ausrüstung stabil, nicht
   gegenüber dem Inhalt — dieselbe Potenz ist auf Stufe 50 tödlich und auf Stufe 100 belanglos. Der
   Anteil ist gegen beide Achsen stabil, weil er Schaden und Gesundheit gemeinsam skaliert.
3. **Die Potenz ist eine Eingangsgröße, keine Gefahrenaussage.** Sie ist der erste Faktor einer
   Formel, deren übrige Faktoren — Gegnerstufe, Inhaltssynchronisation, Verwundbarkeitsstapel,
   Maximalgesundheit der Gruppe — erst bestimmen, was den Heiler betrifft.
4. **Der Vergleichspartner liegt schon in dieser Einheit vor.** Das Spiel führt Schilde als Prozent
   der Maximalgesundheit (`ICharacter.ShieldPercentage`, gelesen in `ObjectHelper.GetObjectShield`);
   die Potenz wäre eine dritte Einheit, in die erst umzurechnen wäre.

**Der Unterschied zur Heilung ist Vorhersage gegen Messung.** Bei einem Heilzauber ist die Potenz die
Rechengröße, weil der Ausgabewert **vor** dem Wirken zu bestimmen ist. Hier ist er bereits eingetreten
und beobachtet.

## Die Werte und ihr Schutz

Die Ablage ist der Baustein, nicht sein Beiwerk. Entsprechend sind alle Wege erhoben, auf denen sie verschwinden kann.
Der Weg ist allen gelernten Speichern gemeinsam, nicht kopiert: ein Eintrag `LearnedFile` in der Liste aller Speicher
(`OtherConfiguration.Files`), Laden über `ReadFile` mit einem Bericht für das Listenfenster, Speichern über
`SaveTracked<T>` mit einer Zusammenführung je Speicher. Was hier für die Flächentabelle steht, gilt deshalb ebenso für
die Tankbuster-Tabelle und jeden anderen Speicher auf diesem Weg.

| Weg | Wirkung |
|---|---|
| „Reset AOE List" (setzt die Liste auf die eingebaute zurück) | Werte bleiben |
| „Reset all plugin settings" (globaler Knopf) | Werte bleiben — setzt nur `Service.Config` zurück |
| Speichern, während der Speicher weniger hält als die Datei (Laden gescheitert, Tabelle aus irgendeinem Grund leer begonnen) | Werte bleiben — jedes Speichern führt Speicher und Datei zusammen und nimmt je Aktion den höheren Wert |
| Datei vorhanden, aber beim Speichern nicht lesbar (gesperrt, beschädigt) | Werte bleiben — das Speichern unterbleibt, „Store:" meldet es rot, der Messwert geht mit dem nächsten Speichern hinaus |
| Laden beim Start abgebrochen oder gescheitert, danach Entladen des Plugins | Werte bleiben — ein Speicher, dessen Laden nicht zu Ende lief, wird nicht geschrieben; das gilt für alle Listen, nicht nur für diese Tabelle |
| Unlesbare Datei beim Start | Werte des letzten bestätigten Speicherns bleiben — die Datei wird als `.corrupt` beiseitegelegt und gemeldet, geladen wird ihre Sicherung `.bak` (bei den Marker- und Sperrspeichern und den Listen zuerst die Kopie des letzten geschriebenen Standes); erst ohne sie beginnt der Speicher leer (Abschnitt „Stufe 1: Speicher, Übernahme, Sicherung“, *Laden*) |
| Datei beim Start vorhanden, aber nicht zu öffnen (ein anderes Programm hält sie, unter Windows etwa Virenscanner oder Indexer; Zugriff verweigert) oder unlesbar und nicht beiseitezulegen | Werte bleiben — gelesen wird wie geschrieben mit Neuversuch, dreimal im Abstand von 1 s (`OtherConfiguration.ReadFile`); bleibt die Datei unlesbar und an ihrem Platz, wird der Speicher in dieser Sitzung nicht geschrieben, für jeden Speicher (gelernte Tabellen, Revisionsdateien, Sperr- und Markerdateien, die Änderungen an den mitgelieferten Listen). Die Leser bekommen die Sicherung, wo es eine gibt, sonst die mitgelieferte Liste oder einen leeren Speicher; „Store:" und die Spur melden „LOAD FAILED … kept as it is, not written this session“, dazu eine Systemwarnung. Was diese Sitzung lernt, geht verloren; das ist der Preis gegen den Totalverlust. Ohne das galt ein solcher Speicher als geladen und leer, und das erste Speichern legte den leeren Stand über die Datei und über ihre Sicherung: gelernte Schlafsperren, Treffer nach Tankbuster-Markern und seine Änderungen an den Listen gingen still verloren, und RSR versuchte den Schlaf erneut, wo er nicht wirkt. Eine Datei, die nur ungültigen Text hält, wird als `.corrupt` beiseitegelegt; erst wenn das scheitert, gilt diese Zeile |
| Kampfende, Zustandswechsel, Laden und Entladen (`DataCenter.ResetAllRecords`) | Werte bleiben — die Methode räumt das Laufzeitgedächtnis eines Kampfes ab und fasst keinen Speicher an |
| Speicher wird beim Start nicht geladen | Werte bleiben — Laden und Speichern durchlaufen dieselbe Liste aller Speicher (`OtherConfiguration.Files`). Stand ein Speicher außerhalb, legte das erste Speichern die leere Fassung über den Bestand: **Totalverlust**, still (A121, Absatz „Der schwerste Weg war keiner der erhobenen, sondern das Ausbleiben des Ladens“) |
| Speichern während einer neuen Messung | Werte bleiben — gespeichert wird ein Schnappschuss, und nur ein Schreiber zur Zeit (eine Sperre je Speicher, auch gegen zwei Speicherungen auf dieselbe `.tmp`); ohne das ging der Vorgang verloren, still |
| Gesamtspeichern (`OtherConfiguration.Save`, etwa nach einer neuen Knockback-Aktion im Kampf) während einer neuen Messung | Werte bleiben — jeder Speicher zieht seine Kopie oder seinen Text auf dem aufrufenden Thread, bevor das Schreiben auf den Pool-Thread geht (`ListFile.PrepareWrite`), auch im Gesamtspeichern (A224). Unter der Sperre ihrer Tabelle kopieren die Tankbuster-Tabelle (`CopyTankbusterPotential`) und die Tabelle der gezielten Treffer auf andere als Tanks (`CopyAimedHitPotential`); ohne Sperre die Flächen-Schadenstabelle und die Serienspanne, weil nur der Spielthread sie beschreibt und die Kopie dort entsteht. Zöge ein Speicher sie erst auf dem Pool-Thread und würfe die Kopie, fielen **alle** folgenden Listen dieses Durchgangs aus, still |
| Ein anderes Programm hält die eben geschriebene Datei (unter Windows etwa Virenscanner oder Indexer), das Ersetzen wird verweigert | Werte bleiben — Neuversuch wie bei einer belegten Datei, dreimal im Abstand von 1 s, für jeden Speicher (`FileReplace.Write`); scheitert der letzte, bleibt das Gelernte im Speicher, und das nächste Speichern derselben Tabelle oder das beim Entladen schreibt es ganz, weil jedes Speichern den ganzen Stand aus dem Speicher schreibt. Die Verweigerung kommt als Ergebnis, nicht als Ausnahme, und gilt für die Einstellungen ebenso (Konzept 24, „Schreiben von Dateien: verweigert ist kein Fehler“, A1233); die Spur nennt jeden Neuversuch mit dem Dateinamen und den Ausgang. Ohne Neuversuch ging die Speicherung verloren; Fall aus seinem Upload vom 16.11.2026: Eine als schlafimmun gelernte Art fehlte in `SleepResistantKinds.json`, während ihre Bestätigung in `SleepLocks.json` stand, und im nächsten Lauf hätte RSR den Schlaf dort erneut versucht |
| Halb geschriebene Datei nach einem Absturz | Werte bleiben — geschrieben wird über eine temporäre Datei (Absatz „Geschrieben wird über eine temporäre Datei“) |
| Messung zwischen letztem Speichern und Entladen | Werte bleiben — der Effekt-Handler wird vor dem letzten Speichern abgehängt, für alle Speicher; ohne das ginge diese eine Messung verloren |

**Das Listenfenster führt das unter „Store:".** Das Laden meldet, ob es eine Datei fand, keine fand oder eine unlesbare
beiseitelegte; jedes Speichern liest die Datei zurück und meldet Erfolg nur, wenn dort so viele Einträge stehen wie
geschrieben wurden. Die Zahl „Damage potential recorded" darüber ist die Tabelle im Speicher — sie sieht gleich aus, ob
die Werte die Platte erreicht haben oder nicht.

**Was eine Datei mit `{}` sagt, und was nicht.** Sie entsteht auf drei Wegen: beim ersten Start ohne Datei (das
Laden legt die leere Tabelle an) oder in der Sitzung nach einer unlesbaren Datei ohne lesbare Sicherung `.bak` (die
unlesbare liegt dann als `.corrupt` daneben), oder wenn die Datei nur Werte enthielt, die das Laden auslässt (über der ganzen
Maximalgesundheit, negativ, nicht endlich). Jedes andere Speichern schreibt mindestens einen Eintrag, weil die alte
Datei jeden gültigen Messwert behält, auch einen widerlegten (Abschnitt
„Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“). Damit heißt `{}`: **seit dem Anlegen der Datei wurde in
keiner Sitzung ein gültiger Wert gemessen.** Die Datei sagt nicht, warum — das sagt nur die Messstelle.

**Das Zurücksetzen der Liste lässt die Werte stehen** — Vorgabe des Auftraggebers: „es wäre schade,
wenn dann auch die Erfahrungswerte weg wären." Die kuratierte Liste zurückzusetzen kostet nichts, die
Messungen kosten Spielzeit; sie mit dem Listen-Reset zu verwerfen hieße, nach jedem Patch bei null
anzufangen, wegen der wenigen Aktionen, die sich tatsächlich geändert haben. Ein Wert, der zu einer
nicht mehr gelisteten Id stehenbleibt, kostet nichts: Jede Leseroute geht zuerst über die Liste.

**Verworfen wird die Tabelle von Hand, nicht im Spiel** — seine Vorgabe: „wenn ich aufgrund eines
gamepatches merke, dass die alte tabelle nicht mehr funktioniert, kann ich datei auch händisch
löschen. dazu brauch ich keinen ingame-button. unnötige funktionen erzeugen auch unnötige
fehlerursachen." Gelöscht werden beide Dateien des Speichers (Abschnitt „Stufe 1: Speicher, Übernahme, Sicherung")
**bei geschlossenem Spiel**: Solange das Plugin läuft, hält der Speicher die Werte, und das nächste Speichern führt sie
mit der dann fehlenden Datei zusammen, also schreibt es sie zurück. Kein automatischer Verfall innerhalb einer
Spielversion — er würde genau die Eigenschaft aufheben, die eine einzelne ungemilderte Beobachtung wertvoll macht.

**Selbstkorrektur nach einem Patch: gebaut** (Abschnitt „Gelernte Tabellen über Spielversionen: Revision, Absicherung, Anzeige", A447–A451). Innerhalb einer Version
ist die Höchstwert-Regel einseitig: Eine zu niedrig bewertete Aktion korrigiert sich selbst — die Minderung unterbleibt,
der nächste Treffer kommt ungemildert an und misst sich —, eine abgeschwächte behielte ihren zu hohen Wert. Nach einem
Versionswechsel widerlegt die Revision einen alten Wert erst mit so vielen sauberen Beobachtungen, wie er selbst hatte,
oder nach einem Abfall, den kein Schadenswurf erklärt (Abschnitt „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem
Abfall“). Verworfen sind die beiden einfachen Formen – die erste neue Messung ersetzt den alten Wert, oder ein
gleitendes Maximum über die letzten Messungen –: Eine kleinere erste oder letzte Messung setzte den Wert zu tief, und der
nächste Treffer käme ohne Schutz an; die zweite braucht dazu eine feste Zahl.

**Kein Speichern verliert, was die Datei hält (A172).** Die alte Datei wächst von selbst nur – sie behält jeden gültigen
Messwert, auch einen von der Revision widerlegten –; also ist jeder ihrer Stände eine Untergrenze, und ein Speichern
nimmt je Aktion das Höhere aus Speicher und Datei. Damit ist die Fehlerklasse geschlossen, nicht der Einzelfall: Gleich
aus welchem Grund der Speicher leer oder unvollständig ist — Laden gescheitert, abgebrochen, ein künftiger Defekt —, die
Datei behält ihren Stand. Dazu wird ein Speicher, dessen Laden in dieser Sitzung nicht zu Ende lief, gar nicht
geschrieben: Das Entladen schreibt alle Listen, und ein abgebrochener Start hätte sie sonst alle geleert. Ausgenommen
ist nur ein Wert, den die Messung selbst nicht ablegt – über der ganzen Maximalgesundheit (A298, Abschnitt „Was gemessen
wird, und was nicht"), nicht endlich oder negativ –; die Revisionsdatei hält ihn in Quarantäne (Abschnitt „Stufe 1:
Speicher, Übernahme, Sicherung").

**Der schwerste Weg war keiner der erhobenen, sondern das Ausbleiben des Ladens** (A121). Der Speicher
stand nur in `OtherConfiguration.Init()`, und die ruft niemand; gerufen wird `InitAsync`. Die Tabelle
begann damit jede Sitzung leer, und weil ein Speichervorgang **die ganze** Tabelle schreibt, legte die
erste Messung des Abends — spätestens das Entladen des Plugins — die leere Fassung über den
gespeicherten Stand. Im Kampf war das Bild identisch mit „noch nichts gemessen": jede Aktion
unbewertet, beide Stufen der Rechnung wirkungslos. **Laden und Speichern laufen über eine einzige Liste
aller Speicher** (`OtherConfiguration.Files`, seit upstream 7.5.7.5, A331): `InitAsync` lädt genau ihre
Einträge, `Save()` und `SaveList` schreiben genau sie, und `check_config_store_roundtrip.py` hält in der CI
fest, dass kein Speicher an ihr vorbei geschrieben wird. Die Lehre daran ist allgemeiner als der Fall: Ein
Speicher, der geschrieben, aber nicht gelesen wird, ist gefährlicher als gar keiner — er ersetzt den
Bestand durch das Nichts, das er für richtig hält.

**Geschrieben wird über eine temporäre Datei.** `File.WriteAllText` kürzt zuerst und füllt danach; ein
Absturz dazwischen hinterlässt unlesbares JSON. Das Laden legte die Datei dann als `.corrupt` beiseite und fiele auf die
Sicherung `.bak` zurück; was seit ihr gemessen wurde, wäre weg. Und geschrieben wird dieser Speicher **im
Kampf**, bei jedem neuen Höchstwert, also genau dann, wenn ein Absturz am wahrscheinlichsten ist.

## Die Tankbuster-Tabelle

**Sein Auftrag (04.10.2026):** „erstelle eine solche liste mit ingame auswertung ähnlich der liste für aoes. mach
da aber beim speichern nicht die gleichen fehler." Dazu seine Frage: „kannst du auch gesehene tankbuster auf andere
spieler auswerten?" Anlass ist sein Hinweis, dass sich ohne den erwarteten Schaden nicht sagen lässt, ob ein
Tankbuster tödlich ist. Eine öffentliche Quelle dafür gibt es nicht (A258).

**Gebaut (A259, A454):** `OtherConfiguration.TankbusterPotential`, je Aktion zwei Werte als Anteil an den maximalen LP
des Getroffenen: der ungeminderte Schaden ohne Verwundbarkeit und der unter Verwundbarkeit – jeweils, was ein Tank aus
einem Cast zusammen nimmt, alle seine Treffer summiert –, dazu die Dauer dieser Serie vom ersten bis zum letzten Treffer
in Sekunden (`TankbusterReading.Span`). Innerhalb einer Spielversion steigen alle drei nur; senken kann sie nur die
Revision (Abschnitt „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“). Messung in `TankbusterTable`,
Ablage über denselben
gesicherten Weg wie die Flächentabelle.

### Was gemessen wird

- **Welche Treffer:** jeder Treffer einer gegnerischen Aktion, die in der Tankbuster-Liste steht oder deren
  Tankbuster-Marker bestätigt wurde (`TankbusterMarkerWatch.RecordHit`), und jeder Treffer eines Casts, den der Plan als
  Tankbuster nimmt, samt dessen Folgetreffern (Absatz „Ein Tankbuster ist der Cast samt seiner Treffer"), auf **jeden
  Tank** unter den Spielern. Das schließt den Co-Tank ein und in großen Inhalten Tanks anderer Gruppen. Die LP und Status anderer Spieler liegen vor.
  Ein Treffer auf einen Nicht-Tank wird nicht abgelegt (A312): Jeder Leser rechnet für einen Tank – der Plan des
  Spielers, der Tankwechsel –, und dem Nicht-Tank fehlen die Minderung des Tank-Merkmals, die kein Status trägt, und
  die größere Maximalgesundheit; ein Fehlschlag an ihm höbe den Wert für jeden Tank, im Extremfall über die ganze
  Gesundheit hinaus. Das Protokoll schreibt ihn mit „(not a tank) … not stored". Keiner der Leser liest die Tabelle für
  einen Nicht-Tank, also fehlt dort nichts.
- **Ein Tankbuster ist der Cast samt seiner Treffer** (A454). Abgelegt wird, was ein Tank aus einem Cast zusammen nimmt,
  unter der Id, die der Plan liest: der des Casts.
  - *Warum:* Bei jedem erhobenen mehrfach einschlagenden Tankbuster mit Cast kommt ein Teil der Treffer unter anderen
    Ids als der Cast, oft von einem Helfer. Lead Hook (Criterion, 4 s): der erste Treffer unter dem Cast, der zweite und
    dritte unter zwei anderen Zeilen, je 1,1 s später. Crush Helm (P12S, 5 s): Cast des Bosses auf sich selbst, vier
    kleine Treffer eines Helfers, die eine Verwundbarkeit stapeln, dann der große 6,1 s nach dem Balken. Void Meteor
    (Golbez, Extreme): vier Kometen eines Helfers ab dem Balken im Abstand von 1 s, der Meteor 4,1 s nach dem Balken.
    Bitter Whirlwind (Zoraal Ja, Extreme): drei Treffer im Abstand von 3,3 und 3,1 s, zwischen ihnen ein Tankwechsel
    oder eine Unverwundbarkeit (BossModReborn ae64e33 vom 20.10.2026, Werkzeugquelle; Namen, Wirkzeiten und
    Angriffstypen aus den Spielblättern, xivapi v2). In seinen Mitschnitten vom 25. bis 28.10.2026: Knallregen
    (Alexander – The Arm of the Son, 2,0 s laut Blatt) drei bis sechs Treffer im Abstand von 2,14 bis 2,18 s, ab dem
    zweiten unter der Nachbarzeile; Valfodr (Pilgrim's Traverse, 5 s) drei bis vier Treffer bis 7 s nach dem Balken;
    Quadrupel-Triade (5 s) zwei Treffer im Abstand von 2,6 bis 2,8 s. Grund (Fall A454): Lag jeder Treffer einzeln als Höchstwert
    unter seiner eigenen Id, las der Plan nur den ersten Treffer (Lead Hook, Knallregen unter der Id des Casts; Crush
    Helm über den Marker den ersten kleinen) oder nichts (Void Meteor), das Bündel reichte für einen Bruchteil, und eine
    kurze Minderung, die den ersten Treffer deckte, war beim großen schon abgelaufen. In seinen Abwehrprotokollen steht
    keine Serie: Die Mehrfachtreffer dort nannte weder Liste noch Marker; seine Mitschnitte belegen Einzelfälle, nicht
    ihr Fehlen.
  - *Zuordnung:* `TankbusterTable` verfolgt jedes Wirken der Gegner, die RSR liest (`DataCenter.AreaCasters`), mit
    Wirker, Id, Name, Angriffstyp, Ziel und Ende des Balkens; jeder Cast ist eine eigene Instanz. Ein Treffer auf einen
    Tank gehört zu dem Cast mit seiner Id, sonst zu dem mit seinem Namen – Cast und Treffer heißen in allen erhobenen
    Fällen gleich, ausgenommen die Kometen von Void Meteor („Void Comet") –, dessen Balken höchstens ein Serienfenster
    vor dem Treffer endete und der auf diesen Tank oder auf kein Gruppenmitglied zielte (auf sich selbst, den Boden).
    Unter mehreren gilt der Cast des Wirkers, der trifft; der eines anderen Wirkers nur, wenn ein nicht anvisierbarer
    Helfer trifft. Bei mehreren Instanzen gilt die, deren Balken zuletzt vor dem Treffer endete. Ein Cast mit anderer
    Schadensart als der Treffer – physisch gegen magisch – zählt nicht: Die Vorhersage legt die Minderung nach der Art
    des Casts auf. Ein Cast ohne Angriffstyp (die sichtbaren Casts der Bosse) zählt, die Vorhersage nimmt dann die
    kleinere der beiden Minderungen und rechnet eher zu viel.
  - *Wann ein Treffer zählt:* wenn Liste oder Marker ihn nennen; wenn er zu einem Cast gehört, den der Plan als
    Tankbuster nimmt – gelistet, gemessen oder als Wirken auf das eigene Ziel (Absatz „Auch ohne Liste und Marker");
    oder wenn er die offene Serie seines Namens auf diesem Tank fortsetzt (die Folgezeilen, die keine Liste nennt).
    Einen Treffer, den Liste oder Marker nennen und den kein Cast seiner Id oder seines Namens erklärt, rechnet die
    Zuordnung dem Tankbuster-Cast zu, dessen Fenster auf diesem Tank offen ist – gelistet oder gemessen, auf diesen Tank
    oder auf kein Mitglied gezielt, von derselben Schadensart oder ohne eine –, sonst der offenen Serie eines solchen
    Casts: Die Kometen von Void Meteor treffen ab dem Balken, vor dem Meteor, und gehören so zu seiner Serie.
  - *Die Serie:* Ein Treffer setzt sie fort, solange er dem vorigen früher folgt – der erste dem Ende des Balkens – als
    das Serienfenster: die Wirkzeit des Casts laut Blatt, mindestens der Grund-GCD (2,5 s, gelesen
    am Aktionsblatt) und der eigene GCD, wo der länger ist (A1375).
    Die Wirkzeit, weil ein neuer Cast derselben Aktion mindestens so lange braucht; einen neuen Balken trennt die
    Zuordnung ohnehin. Der GCD als Untergrenze für Treffer ohne Cast (Bahamut's Claw, UCoB: fünf Treffer in 3,2 s) und
    für kurze Casts; Heilung zwischen den Treffern zählt ohnehin nicht (Absatz *Fehlerrichtung*). Alle erhobenen
    Abstände liegen im Fenster, Knallregen (2,14 s gegen 2,0 s Wirkzeit) nur durch die
    Untergrenze. Sie hängt nicht am Job: Der Abstand der Treffer gehört dem Gegner. Am eigenen GCD gemessen zerfiele
    Knallregen für einen Mönch ab Stufe 76 (2,0 s durch Enhanced Greased Lightning III) in sechs Einzeltreffer, und spielt
    er danach Tank, rechnete der Plan mit einem Treffer statt mit der Summe von 85 %. Preis: Zwei Einsätze ohne Balken
    binnen 2,5 s verschmelzen für ihn öfter – mehr Abwehr, die sichere Richtung.
    Mit einem Tankwechsel zwischen den Treffern hat jeder Tank seine eigene Serie; abgelegt wird dann keine der beiden,
    denn jede Summe wäre nur ein Teil dessen, was ein Tank ohne Wechsel nimmt (Bitter Whirlwind, drei Treffer in 6,4 s), und
    der Plan hielte für sie die übrige Abwehr zurück. Als Wechsel zählt, wenn dasselbe Wirken einen zweiten Tank in einem späteren Bild trifft als den ersten; trifft es beide
    zugleich, nimmt jeder seinen ganzen Treffer. Ohne Wert gibt der Plan die volle Abwehr aus.
  - *Ohne Cast:* Treffer, die kein Cast erklärt – ein Marker ohne Wirken –, bilden die Serie unter der Id ihres ersten
    Treffers, derselben, die der Marker lernt (Konzept 09, „Ein Marker ohne Wirken"); ihr Fenster ist die Wirkzeit
    dieser Zeile, mindestens ein GCD.
  - *Abgelegt* wird, wenn die Serie endet – ihr Fenster ist ohne weiteren Treffer verstrichen, oder die Ziellisten
    werden außerhalb des Kampfes geleert –, einmal je Serie; je Treffer schreibt das Protokoll den Zwischenstand. Bis
    zum Ende kann ein späterer Treffer die Serie noch unbrauchbar machen; je Treffer abgelegt, bliebe der Zwischenstand
    stehen, weil die Tabelle innerhalb einer Version nur steigt. Abgelegt werden die Summe der ungeminderten Anteile –
    jeder Treffer mit der Minderung zurückgerechnet, die bei ihm stand – und die Dauer vom ersten bis zum letzten
    Treffer, beide als Höchstwert, die Dauer auch ohne höhere Summe. Brach der Tod des Tanks, der Tod des Wirkenden oder das
    Kampfende die Serie ab, kann die Summe ein Teil sein: Sie hebt den Wert, gilt aber nicht als sauber. Ob unter Verwundbarkeit, entscheidet der erste
    Treffer: Eine Verwundbarkeit, die ein früherer Treffer derselben Serie legte (Crush Helm), gehört zum Tankbuster und
    kommt mit ihm wieder. Nicht abgelegt wird eine Serie mit einem Treffer ohne Schaden (Unverwundbarkeit, Ausweichen) –
    ihre Summe wäre nur eine Untergrenze, und der Plan hielte für sie die übrige Abwehr zurück –, eine mit einem Treffer
    eines Angreifers mit Schadensverstärkung – ihre Summe wäre zu hoch und zöge eine Unverwundbarkeit ohne Not (Absatz
    „Nach oben ausgeschlossen“) – und bei einem Wirken auf das eigene Ziel eine mit einem Treffer, der mehr als ein Ziel
    erreicht: Das ist ein Cleave oder Raidwide, kein Tankbuster. Ein Effektsatz zählt je Tank einmal. Serien und
    verfolgte Casts verfallen mit ihrem Fenster und mit den Ziellisten außerhalb des Kampfes.
  - *Wer liest:* die Leser unter „Wofür“, jeweils unter der Id, unter der die Serie liegt. Der Marker lernt als seinen
    Treffer ebendiese Id – die des Casts, wenn einer ihn erklärt (Konzept 09, „Ein Marker ohne Wirken"); steht er vor
    dem Balken, plant RSR so schon mit der Serie. Für einen Tankbuster aus einem Treffer ändert sich nichts: Summe und
    Treffer sind gleich, die Dauer ist 0.
  - *Fehlerrichtung:* Zu kurz – die Serie zerfällt in Einzeltreffer – wird sie, wenn der Abstand
    über dem Grund-GCD und über der Wirkzeit liegt; der Höchstwert behält die längere Serie, wenn eine gemessen ist.
    Sonst steht nur ein Einzeltreffer in der Tabelle, und der Plan rechnet mit ihm statt mit der Summe. Zu lang wird sie nur ohne neuen Cast:
    Zwei Einsätze ohne Balken binnen eines Fensters verschmelzen, und ein gleichnamiger Treffer, der nicht zum
    Tankbuster gehört, erhöht die Summe – beides mehr Abwehr, die sichere Richtung (Stufe 3). Heilung zwischen den
    Treffern zählt nicht: Die Summe ist, was der Tank ohne Heilung nimmt, wie der Plan rechnet (Konzept 09,
    „Ohne Risiko"); bei langen Serien kleiner Treffer (Knallregen: sechs Treffer zusammen 85 % der maximalen LP über
    11 s, gemessen unter der Minderung, die stand) gibt der Plan damit mehr Abwehr aus, als die Heiler nötig machten.
  - *Grenzen:* Einen Treffer anderen Namens, den weder Liste noch Marker nennen, führt nichts mit seinem Cast zusammen.
    Wirkt ein Helfer eine ungelistete, ungemessene Aktion, liest RSR seinen Cast nicht; sein Treffer geht an den
    sichtbaren Cast gleichen Namens, wenn der Boss einen wirkt, sonst bleibt er unter seiner eigenen Id. Endet das
    Plugin, bevor eine Serie endet, geht sie verloren.
  - *Falsifikation:* Nullvariante ist jeder Treffer einzeln unter seiner Id. *Kein Defekt:* widerlegt an Lead Hook,
    Crush Helm, Void Meteor und Knallregen (*Warum*). *Option falsch:* zu lang ohne Balken, wo zwei Einsätze binnen 2,5 s
    verschmelzen; das ist mehr Abwehr, die sichere Richtung (*Die Serie*). *Ausgeliefert, und nichts ändert sich:* bei einem Tankbuster aus einem Treffer,
    und wo Folgetreffer anderen Namens weder Liste noch Marker nennen (*Grenzen*).
- **Auch ohne Liste und Marker** (A452): der Treffer eines Casts, den RSR nur als Wirken eines Gegners auf sein eigenes
  Ziel für einen Tankbuster nimmt (`DataCenter.IsHostileCastingTank`, Rückfall) – ein anvisierbarer Gegner, kein Helfer,
  nicht unterbrechbar, länger als ein GCD, auf einen Tank. Seine Landung erkennt die Zuordnung des vorigen Absatzes; in
  seinem Mitschnitt vom 26.10.2026 landeten 84 von 85 gezielten Casts über 2,5 s unter ihrer eigenen Id, einer – Valfodr
  – unter der Nachbarzeile. Abgelegt wird unter der Id des Casts, die die Vorhersage liest, mit dem Kennzeichen
  `TankbusterReading.AimedOnly`, solange kein Treffer der Serie unter Liste oder Marker kam. Ein Treffer, der mehr als
  ein Ziel erreicht – auch in einer anderen Allianzgruppe –, ist ein Cleave oder Raidwide und wird so nicht gelernt.
  - *Wer ihn liest:* nur der Tankbuster-Plan, für einen Cast auf den Spieler, und er hält für ihn nichts weiter zurück
    (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“). Für die Leser, die die Abwehr öffnen oder Hilfe rufen (`IsLearned`: `IsKnownTankbusterCastAt`,
    `AimedTankbusterLeaves`, Helfererkennung), ist er kein bekannter Tankbuster: Im Pull ist er jeder Trash-Zauber auf
    den Tank: Mit ihm höbe jeder nicht unterbrechbare Trash-Zauber über einen GCD auf den Tank die Pull-Rückhaltung auf
    (A395), und die großen Minderungen fielen nach der Staffel, ohne dass der Verlauf sie brauchte. Der Tankwechsel
    bleibt bei Liste und Marker. Eine Landung unter Liste oder Marker hebt das Kennzeichen für immer auf.
  - *Grenzen:* Einen Treffer, den ein unsichtbarer Helfer statt des Wirkers bringt, erkennt die Zuordnung nur unter dem
    Namen des Casts; bei ausgeschaltetem RSR ohne Auto-On aktualisiert RSR die Ziele nicht und verfolgt nichts.
  - *Ob der Rückfall ihn nimmt, liest RSR, solange der Cast läuft* (A540). Der Rückfall fragt im Landefenster des Flags,
    ein bis zwei GCDs vor dem Ende des Casts (`IsHostileCastingBase`), nicht nur einmal beim ersten Sehen des Casts: Der
    Cast gilt als gezielt, sobald der Rückfall in seinem Lauf greift; Ziel und Tank-Sein bleiben beim ersten Sehen
    festgelegt. Nur beim ersten Sehen gefragt, gälte ein Cast, der dann noch länger als zwei GCDs läuft, nie als gezielt
    und würde nie gelernt, auch nicht bei jeder Wiederholung. Alle acht so gelernten Tankbuster seiner Tabelle vom
    04.11.2026 wirken 3 bis 5 s.
- **Kein Raidwide:** Eine Aktion der Flächenliste ist nicht der
  Tankbuster eines Markers, auch wenn sie das markierte Mitglied trifft, solange der Marker steht
  (`TankbusterTable.IsPartyWide`), nicht jede Aktion in diesem Fenster (A337): Sonst kamen in seinen Protokollen vom
  22. und 23.10.2026 Feldgeschrei (zwei Fassungen, bis 25 Ziele) und Wehklagen so in die Tabelle, zusammen mit dem
      echten Tankbuster, der im selben Augenblick traf, und ebenso als Tankbuster zum Tankwechsel. Den Marker bestätigt
      ein Raidwide weiter (Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“: der Fehler liegt auf der
      sicheren Seite). Was die Datei davon schon hält, bleibt dort, weil ein Speichern mit ihr zusammenführt und nie
      entfernt; jeder Leser übergeht es (`IsLearned`, `PredictedShare`). Ein Raidwide, der noch nicht in der Liste
      steht, kommt beim ersten Mal noch hinein und wird übergangen, sobald die Liste ihn aufnimmt.
  - *Was die Liste belegt:* Ein Eintrag, den RSR selbst aufgenommen hat, traf jedes Mitglied einer Gruppe ab vier; die
    gelieferten Einträge sagt cactbot als Raidwide an oder führt Upstream. Gemessen an 27 Mitschnitten (A1382): 283
    gelistete Aktionen trafen zusammen 1.294-mal mindestens vier Ziele, und keine traf je allein einen Tank. Darin
    liegen Dungeons, Allianzraids und Prüfungen bis Extreme und Unreal, kein epischer Raid. Zwei
    Aktionen stehen auf beiden gelieferten Listen, Dread Wind (#23470, 50 y um den Wirkenden) und Light of Judgment
    (#50722, 100 y); beide sind nach dem Aktionsblatt Raidwides, und die Flächenliste entscheidet dort richtig.
  - *Was bleibt:* Ein Tank-Kegel, in dem in einer Vierergruppe einmal alle vier standen, käme in die Liste („Record
    enemy AoE actions“ an). Ab dann bekäme der Tank gegen ihn die Abwehr eines unbewerteten Tankbusters statt des
    Plans, bis der Eintrag in den Listen entfernt wird. In der Liste bleibt er: Ein Einzeltreffer sagt nicht, ob der Angriff nur einen erreichen kann oder die übrigen
    auswichen, und ein falsch entfernter Eintrag nähme der Gruppe die Minderung. Die Leser für den Tank aber nehmen eine
    gelistete Aktion wieder als Tankbuster, sobald eine Landung nur Tanks traf, während ein anderes
    lebendes, nicht unverwundbares Mitglied innerhalb ihrer Reichweite stand: Ein Raidwide träfe es auch. Gemessen wird die
    Reichweite ohne Form und Richtung – vom Ziel aus, wo die Aktion eines nennt und nicht auf den Wirkenden selbst geht, sonst vom Wirkenden –, weil gerade der
    Kegel, der an der Gruppe vorbeigeht, der Fall ist; ohne Wirkradius zählt ihre Zielreichweite. Trifft dieselbe Aktion binnen eines GCDs davor oder danach in einem
    eigenen Paket einen Nicht-Tank (je Mitglied ein eigener Wirkender), war es kein Treffer nur auf den Tank. Das Kennzeichen
    liegt beim gemessenen Wert der Tankbuster-Tabelle (`TankbusterReading.TankOnly`), in seiner Schicht der Spielversion: Es überlebt den Neustart und den Patch und fällt, wenn
    die neue Version den alten Wert widerlegt. Werte ohne Kennzeichen – Feldgeschrei, Wehklagen – bleiben übergangen. Beides gilt
    dann zugleich – Gruppenminderung nach der Liste, Bündel und Unverwundbarkeit nach dem gemessenen Wert. Das deckt auch
    den Patch, der einen kleinen Raidwide zum tödlichen Schlag auf den Tank umbaut: Ohne die Regel übergingen die
    Tank-Leser jeden gemessenen Wert, und der Tank stürbe bei jedem Cast wieder. *Preis:* Traf ein Kegel nur ihn und gilt
    er deshalb als Tankbuster, bekommt er einen Plan auf einen Treffer, den auch die Gruppenminderung schwächt – Abwehr zu
    viel, nicht zu wenig.
  - *Die Tankbuster-Liste vor die Flächenliste stellen* scheidet aus: Sie machte die beiden doppelt geführten Raidwides
    zu Tankbustern.
- **Zurückgerechnet auf ungemindert:** Der gemessene Anteil wird durch die Minderung geteilt, die beim Einschlag
  stand.
  - Auf dem Getroffenen zählt sein eigener Anteil, auf dem Angreifer der Anteil nach Schadensart: physisch für
    `AttackType` 1–4, magisch für 5, sonst die kleinere der beiden Minderungen.
  - Die Werte kommen aus den Wirktexten der Aktionen, die den Status legen (`DefensiveValues.MitigationByStatusId`).
    Der Generator verknüpft die Status über den gemeinsamen Namen oder über die Statusangabe im Code.
    Sammellisten wie die von Schutzwall, die die Sperrgruppe aller großen Minderungen sind, bleiben dabei außen vor.
  - Er liest auch die Formen, die den Träger vor „damage taken" nennen („Reduces target party member's damage taken by
    10%", Intervention; „Reduces target's damage taken", Taurochole), die Form für den nächsten Treffer (Third Eye) und
    eine Minderung nur einer Schadensart („Reduces magic damage taken by …", Magick Barrier, Fey Illumination). Die
    zweite Art steht dann auf 0; bei unbekannter Schadensart zählt die kleinere, also 0. Ohne diese Werte wurde ein
    Treffer unter ihnen zu klein gelernt (A286).
  - Einen Zusatzstatus mit eigenem Namen („Stem the Flow Effect: Reduces damage taken by 10%“) trägt der Wert aus seinem
    Abschnitt des Wirktexts: Stem the Flow 10 %, Knight's Resolve 15 %, Clarity of Corundum 15 %, Nascent Glint 10 %,
    Tengentsu's Foresight 10 % (A1393). Er gilt nur für den Status, nicht für die Aktion: Der Plan rechnet ihn, sobald er
    liegt, und fragt die Aktion weiter nach ihrer eigenen Zahl.
    Ausgenommen sind die Gattungsnamen Physical und Magic Vulnerability Down: Gegner und Inhalte vergeben sie in eigener
    Höhe, und ein zu hoch gerechneter Treffer zöge eine Unverwundbarkeit.
  - Eine Bodenfläche nennt den Rest statt der Minderung („will only suffer 90% of all damage inflicted“): Sacred Soil
    10 %, Passage of Arms 15 %. Der Wert gehört dem Status auf den Mitgliedern (299, Arms Up 1176), nicht dem, der den
    Wirkenden als Träger der Fläche kennzeichnet (298, 1944, 1175); beide zusammen rechneten die Minderung am Wirkenden
    doppelt heraus. Arms Up trägt einen anderen Namen als seine Aktion und ist im Generator zugeordnet.
  - Der Limit Break eines Tanks steht nicht unter den Aktionen des Generators; seine Werte sind dort eingetragen: Shield
    Wall 20 %, Stronghold 40 %, Last Bastion 80 % (Aktionsblatt 197 bis 199, xivapi, 23.12.2026). Land Waker, Dark Force
    und Gunmetal Soul sind dieselbe dritte Stufe, ihr Text im Blatt ist leer; für sie gilt der Wert von Last Bastion.
  - *Warum es zählt:* In 27 Mitschnitten landeten 2.792 der 51.536 Treffer von Gegnern auf Mitglieder unter mindestens
    einem dieser Status. Ohne ihren Wert lernt RSR den Treffer um 10 bis 15 % zu klein, unter einem Limit Break um bis
    zu vier Fünftel, und Plan, Heilung im Voraus und „Skip mitigation for small area casts“ halten dann Schutz zurück.
  - Setzt ein Merkmal die Zahl und lässt der Wirktext sie leer („Improves Troubadour's damage reduction effect to 15%",
    Troubadour, Tactician, Shield Samba ab Stufe 98), gilt der Anteil des Merkmals — zur Laufzeit aus dem Spiel
    (`TraitDurations`), sonst aus `trait_durations.json` (`DefensiveValues.TryStatus`).
  - Einen Wert trägt nur ein Status, dessen eigener Text eine Minderung oder einen größeren Lebenspool nennt. Ein Status,
    der nur den Namen der Aktion teilt — der HoT von Temperance, die Barriere von Aquaveil, die Rückstrahlung von Nebula,
    eine ältere Form derselben Aktion —, trägt keinen; sonst würde dieselbe Minderung doppelt herausgerechnet.
  - Herausgerechnet werden auch eine Minderung je Schadensart auf dem Getroffenen (Dark Mind: physisch 10 %, magisch 20
    %; `MitigationFactor` über `SelfAgainst`) und eine Erhöhung der maximalen LP, die beim Treffer steht (Kampfrausch,
    Great Nebula; `MaxHpRaise`): Der Anteil wird an den aktuellen maximalen LP gemessen (`Watcher.DamageShareOn`) und
    auf die maximalen LP ohne Erhöhung umgerechnet.
  - Damit drückt ein gut geminderter Treffer die Aktion nicht nach unten; die Flächentabelle rechnet ebenso zurück
    (A441, Abschnitt „Grenzen der Messung").
- **Unter Verwundbarkeit getrennt:** Trägt der Getroffene eine Verwundbarkeit, geht der Wert in die zweite Zahl; sonst
  würde der zweite Treffer einer Wechselmechanik die Aktion selbst als so hart einstufen. Ausgenommen ist eine, die
  genau dieser Treffer legt (Effektsatz): Sie kam mit ihm und hat ihn nicht verstärkt. In einer Serie entscheidet ihr
  erster Treffer, und was ihre Treffer legen, gehört zum Tankbuster (A454). Ob das Spiel sie beim Eintreffen des Effekts
  schon gesetzt hat, ist nicht belegt; die Ausnahme macht die Frage gegenstandslos.
- **Null zählt nicht:** Ein Treffer ohne Schaden – Unverwundbarkeit, Ausweichen – sagt, dass etwas ihn aufhielt,
  nicht, dass er harmlos ist; eine Serie mit ihm wird nicht abgelegt (Absatz „Ein Tankbuster ist der Cast samt seiner
  Treffer"). Meldet ein Treffer null, weil eine Barriere ihn ganz auffing, zählt, was sie dabei verlor (Abschnitt „Der
  geschluckte Teil eines Treffers“).

**Fehler nur nach unten:**
- Eine Minderung, die kein Text beziffert (unverknüpfter Status, Merkmalswert unterhalb der Merkmalsstufe), wird nicht herausgerechnet.
- Ein Treffer eines unsichtbaren Helfers wird um die Debuffs des Gegners gleichen Namens zurückgerechnet (A1310). Trägt der
  Helfer keinen oder den Namen mehrerer, bleiben sie unberücksichtigt. Werte aus Fassungen davor sind bei solchen
  Treffern um bis zu 10 % je Debuff zu klein, bis der nächste Treffer sie anhebt.
- Ein Treffer, dessen Schadensart das Spiel nicht nennt, wird nur um die Minderung zurückgerechnet, die für jede Art gilt.
- Eine Messung bei gleicher Stufe ohne die Gegenstandsstufengrenze des Inhalts in einem Inhalt, der nicht über die
  Inhaltssuche kam: Der Anteil fällt kleiner aus und wird abgelegt. Erkannt werden eine Stufe über der des Inhalts und
  eine Gruppe ohne Beschränkung aus der Inhaltssuche (Abschnitt „Ohne Stufensynchronisation: nicht abgelegt“).

In allen diesen Fällen fällt der ungeminderte Wert zu klein aus, und jeder spätere Treffer derselben Spielversion kann
ihn nur anheben. Ein zu kleiner Wert heißt **nicht** „das Verhalten ohne Tabelle": Der Plan wählt ein zu kleines Bündel
und hält mit „Spend only …" den Rest zurück – der Tank nimmt den Treffer mit weniger, als die alte Abwehr gedrückt hätte
(Konzept 09, „Gemessener Tankbuster: das geringste Mittel", Grenzen). Unter derselben Option bleibt die Hilfe von
Heilern und anderen Tanks aus, wo der Wert unter einem großen Schild liegt und ihn über der Einzelheil-Schwelle lässt
(Konzept 09, „Hilfe für das Ziel eines Tankbusters", A373). Der erste Treffer einer Aktion hat keinen Wert.

**Nach oben ausgeschlossen:** ein Treffer eines gestärkten Angreifers. Trägt er `DamageUp`, `PhysicalDamageUp` oder
`MagicDamageUp` (Bezeichner aus dem Statusblatt, `StatusHelper.IsDamageUp`), wird nichts gespeichert, und das
Protokoll schreibt „not stored, the attacker carried a damage-up status". Ein solcher Wert stufte die Aktion zu hoch
ein, und auf ihm zöge die Regel aus Konzept 09, „Gemessener Tankbuster: das geringste Mittel“, eine Unverwundbarkeit. Stärkungen unter anderem Namen bleiben
unerkannt.

**Ebenso nach oben ausgeschlossen:** ein Tankbuster auf einen Nicht-Tank (A312, Punkt *Welche Treffer* unter
„Was gemessen wird“). Ein Wert, den ein Treffer auf einen Nicht-Tank vor dieser Regel in die Datei brachte, ist dort
nicht als solcher erkennbar und bleibt; in seinen Protokollen vom 13. bis 17.10.2026 ist keiner belegt (nur das vom
17.10. trug die Kennzeichnung).

### Wofür

- **Tankwechsel** (Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“)**:** „eine Wiederholung bringt dich um" rechnet mit dem Höheren aus dem härtesten
  Treffer dieses Kampfes auf dich und der Vorhersage der Tabelle: ungeminderter Wert mal der Minderung, die jetzt
  auf dir und auf dem Boss liegt. Gleiches gilt für die Prüfung, ob der Empfänger selbst in Gefahr ist. Damit
  greift der Tankwechsel schon beim ersten Tankbuster eines späteren Abends und mit Messungen vom Co-Tank.
- **Hilfe für das Ziel eines Tankbusters (Konzept 09, „Hilfe für das Ziel eines Tankbusters“):** Heiler und andere Tanks
  lesen die Summe (`DataCenter.AimedTankbusterLeaves`), um zu entscheiden, ob das Ziel Hilfe braucht.
- **Der Tankbuster-Plan (Konzept 09, „Gemessener Tankbuster: das geringste Mittel"):** Für einen gewirkten
  Tankbuster wählt er das billigste Bündel eigener Abwehr, das ihn übersteht, die Unverwundbarkeit nur, wenn keines
  reicht, und hält den Rest zurück. Hier entscheidet die Tabelle über Abklingzeiten und darüber, ob die
  Unverwundbarkeit fällt. Dafür rechnet `PredictedShare` mit einem Horizont: Eine Minderung, die vor dem Einschlag
  endet, zählt nicht. Sein Vorschlag vom 04.10.2026, bei sicher tödlichem Tankbuster nur die Unverwundbarkeit zu
  nehmen, ist dort Regel; die Gegenrechnung steht dort unter „Grenzen".

**Ablesbar:** Die Liste zeigt neben der Tankbuster-Liste je Eintrag den ungeminderten Anteil, die Zahl der
bewerteten Tankbuster und „Store:" in derselben Form wie die Flächentabelle. `DefenseTrace.log` schreibt jede
Messung („tankbuster measured: … mitigation factor …, unmitigated … - stored").

### Speichern: welche Fehler der Flächentabelle hier ausgeschlossen sind

Die Tankbuster-Tabelle geht über den gemeinsamen Weg aller gelernten Speicher; jeder Weg, auf dem die Flächentabelle
Werte verlor, ist dort für beide geschlossen (Abschnitt „Die Werte und ihr Schutz“), darunter das ausbleibende Laden
(A121), das Speichern mit weniger (A172), die halb geschriebene Datei, die Kopie auf dem Pool-Thread (A224) und der
Erfolg ohne Beleg: Jedes Speichern liest die Datei zurück und meldet „SAVE MISMATCH" bei Abweichung, „NOT SAVED", wenn
die Datei beim Speichern unlesbar war, und „LOAD FAILED", wenn sie beim Start unlesbar war. Eigen ist ihr nur: Der
Effekt-Handler und das Speichern greifen aus zwei Threads auf den Speicher zu, und jeder Zugriff geht unter
`TankbusterPotentialGate`.

Von Hand verworfen wird die Tabelle bei geschlossenem Spiel, wie die Flächentabelle (seine Vorgabe, keine
Schaltfläche); nach einem Versionswechsel senkt die Revision (Abschnitt „Stufe 3: Senken nach Regel 5, 5b und
gleichbleibendem Abfall“).

## Die Tabelle gezielter Treffer auf Nicht-Tanks

**Auf einen Nicht-Tank gezielt: eine eigene Tabelle** (A540, `OtherConfiguration.AimedHitPotential`). Gelernt wird der
Cast eines Gegners auf einen Spieler, der kein Tank ist, gelistet oder nicht, unterbrechbar oder nicht, auch von einem
unsichtbaren Helfer: Das Ziel nennt der Cast selbst, anders als beim Rückfall für Tanks, der es aus dem Ziel des Wirkers
liest. In M4 kam jede Zellexplosion von einer eigenen unsichtbaren Kopie Lindwurms, eine je Spieler. Ob er Minderung
lohnt, entscheidet seine Größe, nicht seine Art. Seine Treffer werden wie beim Tank zur Serie zusammengezählt und auf
ungemindert zurückgerechnet (Minderung auf dem Getroffenen und am Gegner, vergrößerte Maximal-LP), mit denselben
Ausschlüssen: Schadenserhöhung am Gegner, Messung über der Stufe des Inhalts, ein Treffer, der mehr als ein Ziel
erreicht, ein abgewehrter Treffer. Abgelegt wird in der eigenen Tabelle, nicht in der Tankbuster-Tabelle – deren Leser
rechnen für Tanks (A312). Form (`TankbusterReading`), Revision über Spielversionen und Anzeige
(„Aimed hits on non-tanks") wie bei der Tankbuster-Tabelle.

- *Gemessen, warum die Größe entscheidet:* In seinen Mitschnitten vom 25.10. bis 03.11.2026 wirkten Gegner 239 Zauber
  gezielt auf ihn: 166 nahmen unter 10 % seiner LP (meist Blitz, Feuer und Eis von Trash), 38 bis 25 %, 28 bis 40 %, 7
  mehr (Zellexplosion 59 und 60 %, Blitz von Angra Mainyu bis 64 %). Bei jedem gezielten Zauber zu mindern kostete in
  sieben von zehn Fällen eine Abklingzeit für einen Treffer, den die Heilung ohnehin auffängt; fehlt sie dann beim
  nächsten Raidwide, nimmt er dort mehr.
- *Wer sie liest:* `DataCenter.AimedHitLeaves` für ein Mitglied, das kein Tank ist und auf das ein Gegner einen
  gemessenen Zauber wirkt: vorhergesagter Anteil = gelernter Wert (unter Verwundbarkeit, wenn er eine trägt und sie
  gemessen ist; als solche zählt wie bei der Messung auch die Resistenzsenkung, die ein Tankbuster des Gebiets
  hinterließ) mal der jetzt stehenden Minderung, geteilt durch die Vergrößerung der Maximal-LP; was bleibt =
  vorhergesagte effektive LP minus Anteil. Mindern lohnt nach demselben Urteil wie die Hilfe für einen gemessenen
  Tankbuster (`TankbusterHelp.MeasuredHitCallsForNoHelp`): ab dem Anteil eines großen Schildes
  (`LargestStatedBarrierShare`), oder wenn er unter der Einzelheilungslinie (`HealthSingleSpell`) bliebe. Ein Wert, den
  die laufende Spielversion noch nicht bestätigt hat, zählt als lohnend, wie dort. Im Fenster eines bekannten Casts
  („Ein kurzer Cast bekommt ein Fenster von einem GCD“):
  - Trifft er den Spieler selbst, öffnet sich seine Einzelabwehr, und „single hit reaches you" ist wahr; seine
    Selbstschutz-Aktionen gehen (A233).
  - Trifft er ein anderes Mitglied, öffnet sich die Einzelabwehr eines Heilers, und seine Hilfe geht an dieses Mitglied
    (`FindBeAttackedTarget`), nicht an den Tank, den der Boss angreift.
  - *Trifft er mindestens zwei zugleich, ist es ein Gruppentreffer:* Zielen Wirken mit gemessenem Wert, die im selben GCD
    landen, auf mindestens zwei lebende Mitglieder, die keine Tanks sind, und lohnt jedes für sich eine Minderung, öffnet sich auch die
    Flächenabwehr (`TankbusterHelp.AimedHitsOnSeveral`). Ein Tankbuster neben einem gezielten Treffer zählt nicht: Ihn deckt sein eigener Plan. Zellexplosion nimmt allen acht zugleich 54 bis 71 %; eine Einzelhilfe des Heilers deckt davon einen.
    „Lohnt“ verlangt hier den gemessenen Wert selbst; ein unbestätigter zählt nicht, sonst öffneten zwei Blitze eines
    Rudels auf zwei Mitglieder die großen Abklingzeiten der Gruppe. Die Einzelhilfe geht weiter an den, dem am wenigsten
    bliebe. *Preis:* Bei zwei Getroffenen gilt eine Gruppenminderung nur zweien, wie bei jeder Teilfläche („Die Flagge
    fragt nach der Gruppe“).
- *Bilanz im Kampf:* M4 (Konzept 11, „Nach der eigenen Wiederbelebung"): Um 18:34:00 landete Zellexplosion auf jedem der
  acht Spieler, auf vier Nicht-Tanks sauber mit je einem Ziel, 54 bis 71 % ihrer LP; ihn trafen zwei zugleich, das wird
  nicht gelernt. Die Serien enden 4,7 s später und gehen in die Tabelle, sobald RSR wieder Ziele aktualisiert – nach
  seinem Tod also spätestens mit dem Wiedereinschalten nach der Wiederbelebung um 18:34:29. Als um 18:34:29,8 die
  nächste Zellexplosion auf ihn begann, stand ihr Wert damit fest: Ab einem GCD vor dem Einschlag öffnet sich seine
  Einzelabwehr, und weil der Treffer erst nach seiner Unverwundbarkeit landet, darf sie diese beenden. Ein Heiler neben
  ihm mindert ihn statt des Tanks. Kosten: Abklingzeiten nur für Treffer ab einem großen Schild oder unter die
  Einzelheilungslinie, also für die 15 % seiner gezielten Treffer ab 25 % und für kleinere nur, wenn er schon tief
  steht.
- *Verworfen:* jeden gezielten Zauber auf einen Nicht-Tank als Treffer nehmen, wie beim Tank – sieben von zehn
  Abklingzeiten auf Trash-Blitze; nur innerhalb des Kampfes messen – derselbe Bau ohne Gedächtnis, und der erste Treffer
  jedes Abends bliebe ungemindert; die Werte in die Tankbuster-Tabelle legen – A312.
- *Grenzen:* Beim ersten Mal ist die Größe unbekannt, und nichts öffnet; ab der ersten sauberen Landung gilt sie, auch
  im selben Kampf. Die Tabelle hält je Aktion den höchsten Anteil über alle Nicht-Tanks. Die Jobs haben verschieden
  große LP-Vorräte (Modifikator der Maximal-LP im Jobblatt: Dragoon und Schnitter 115, Viper 111, Mönch 110, Samurai
  109, Ninja 108, Beastmaster 110, alle übrigen Fernkämpfer, Magier und Heiler 105). Derselbe Treffer ist deshalb für den
  Dragoon ein kleinerer Anteil als für den Magier: 23 % am Dragoon sind 25,2 % am Magier. Abgelegt wird der Anteil auf
  den Vorrat des Weißmagiers umgerechnet, gelesen auf den Vorrat des Mitglieds, das der nächste Cast trifft (A1378;
  Modifikatoren aus dem Jobblatt des Clients). So mindert der Magier den Treffer, den bisher nur ein Nahkämpfer nahm, und
  der Dragoon verbraucht nichts für einen, der ihm weniger nimmt.
  *Verworfen:* den Wert nur beim Ablegen umrechnen und roh lesen – für Nahkämpfer bis 10 % zu groß, eine Abklingzeit zu
  viel. *Preis:* Ein Wert, der vor A1378 an einem Nahkämpfer gemessen wurde, gilt als am Weißmagier gemessen und liest
  sich bis zur nächsten sauberen Landung für Nahkämpfer bis 9 % zu klein; die Vitalität der Ausrüstung und die Rüstung je
  Job bleiben ungerechnet. Bei Tanks (Modifikator 140, Krieger 145) beträgt der Unterschied höchstens 3,6 % des Werts und
  bleibt ungerechnet. Zwei Zauber auf ihn zugleich (in M4 um 18:34:00, je
  zwei Ziele) werden nicht gelernt. Ein unterbrechbarer Zauber öffnet nichts, wie überall im Flag
  (`IsHostileCastingBase`); gelernt wird er trotzdem.
- *Falsifikation:* Kein Defekt – widerlegt durch M4 (60 % gezielt, keine Minderung). Option falsch – die stärkste
  Gegenposition ist die Unterschätzung für einen Job mit kleinerem LP-Vorrat; die Umrechnung über den Modifikator des
  Jobs beseitigt sie bis auf Ausrüstung und Rüstung (*Grenzen* dieses Abschnitts). Ausgeliefert, und nichts ändert sich – (1) beim ersten Treffer eines Zaubers, der in keiner
  Datei steht; (2) bei einem Job ohne Einzelabwehr für sich (dann bleibt die Hilfe des Heilers); (3) wenn RSR aus ist –
  der Effekt-Handler misst trotzdem, nur die Zuordnung zum Cast fehlt dann, und der Treffer bleibt ungelernt (wie beim
  Tank).

## Ohne Stufensynchronisation: nicht abgelegt

Steht der Spieler über der Stufe, auf die der Inhalt synchronisiert (`DataCenter.AboveContentLevel`: `PlayerSyncedLevel`
gegen `ClassJobLevelSync` der `ContentFinderCondition` des Gebiets, gelesen mit `TerritoryInfo` beim Gebietswechsel;
nennt das Gebiet keine, die, die es nennt – Konzept 03, „Inhalt eines Gebiets"), zeigt jeder Treffer weniger als im
synchronisierten Lauf – wie viel, hängt vom Abstand der Stufen ab und ist nicht gemessen. Abgelegt, bewertete er eine
noch unbewertete Aktion zu klein, und im nächsten synchronisierten Lauf sparte die Größenregel die Minderung oder der
Plan das Bündel. Deshalb legt keiner der Speicher, die eine Größe lernen, eine solche Messung ab (A452, A466;
`DataCenter.OutOfSyncReason`): Tankbuster-Tabelle („not stored, above the level the content syncs to"), Flächentabelle
samt der Bewertung mit 0 (A366), der Gesamtschaden einer Serie auf den Spieler (ihre Zahl und Pause hängen nicht an der Stufe und gelten) und der DoT-Speicher (Konzept 08, „Schaden über Zeit: HoT gegen DoT“). In der offenen
Welt nennt nichts eine Synchronisationsstufe. Dort legt keiner von ihnen einen Treffer ab, wenn die Stufe des
Spielers, wie sie gerade gilt, über der des Wirkenden liegt: In einer FATE ohne Stufenanpassung oder einem Gebiet unter
seiner Stufe nimmt er weniger, als derselbe Angriff im angepassten Zustand macht. *Preis:* Die Aktion bleibt unbewertet und wird
gemindert, bis er ihr auf ihrer Stufe begegnet. Die Tiefen Gewölbe gelten als synchron: Ihre `ContentFinderCondition` führt keine Synchronisationsstufe
(`ClassJobLevelSync` 0 für Palast der Toten, Himmelssäule, Eureka Orthos und Pilgers Pfad, xivapi 06.11.2026), also
lernt RSR dort, etwa die Tankbuster-Serie von Valfodr aus Pilgers Pfad (Absatz
„Ein Tankbuster ist der Cast samt seiner Treffer“). Die Ausrüstungsstärke, die das Gewölbe selbst führt, macht dort
gemessene Werte nicht zu klein für den nächsten Durchgang (A1400): Beim Löschen eines Speicherstands gehen Fortschritt und
Stufe verloren, die Stärke der Ausrüstung bleibt (Text des Clients, Blatt `Addon`, Zeile 10412, xivapi 23.12.2026). Sie
steigt also von Durchgang zu Durchgang, und ein früher gemessener Wert ist eher zu groß, die sichere Richtung. Kleiner wird
sie nur beim Eintausch gegen eine Waffe oder auf einem zweiten Charakter mit derselben Konfiguration. Dort steht ein Wert bis
zum ersten Einschlag zu klein; die Tabelle hält je Aktion den höchsten Anteil und stimmt danach. Um wie viel, ist nicht
gemessen. Deshalb gelten Messungen aus den Tiefen Gewölben wie alle anderen. Verworfen: sie nur schützend zu lesen – dann
kostete dort jeder gelistete Cast eine Minderung, auf jeder Ebene und auf Dauer, gegen einen einzigen zu klein bewerteten
Einschlag nach einem Eintausch; sie je Besuch neu zu bestätigen – je Aktion und zehn Ebenen eine Minderung mehr für dieselbe
seltene Lage. Eine Ausrüstung unter der Gegenstandsstufengrenze eines anderen Inhalts verschiebt die Werte in dieselbe
Richtung; auch das hebt der erste Einschlag an, und die Größe ist unbelegt. Nicht abgelegt wird eine Messung in einer Gruppe ohne Beschränkung bei
gleicher Stufe: Dort fehlt die Gegenstandsstufengrenze, und jeder Treffer fällt ebenso kleiner aus. Erkannt wird sie an
der Inhaltssuche (`DataCenter.InUnrestrictedParty`, A466): `ContentsFinderQueueInfo.PoppedContentIsUnrestrictedParty`
beschreibt den zuletzt aus der Warteschlange gekommenen Inhalt, `PoppedQueueEntry` nennt ihn (`ContentsType.Regular` mit
der Zeile der `ContentFinderCondition`); nur wenn das die `ContentFinderCondition` des laufenden Gebiets ist, gilt das
Merkmal für ihn. Ein Gebiet ohne eigene Zeile – die offene Welt – oder ein anderer Inhalt als der zuletzt gekommene
lassen das Lernen an. Die Felder sind durch Reverse Engineering gewonnen (FFXIVClientStructs, Werkzeugquelle); falsch
gelesen, schaltete ein Merkmal das Lernen nur für diesen einen Inhalt ab, und jede nicht abgelegte Messung steht mit
ihrem Grund im Protokoll.

## Grenzen der Messung

**Gemessen unter Minderung: zurückgerechnet, soweit die Wirktexte sie beziffern** (A441, `Watcher.NoteAreaHit`). Der
Anteil eines Mitglieds wird durch das geteilt, was die Minderung beim Einschlag durchließ – auf ihm und auf dem Wirker
nach Schadensart, mit den Werten der Tankbuster-Tabelle (`TankbusterTable.MitigationFactor`, `DefensiveValues`) –, auf
seine maximalen LP ohne Erhöhung umgerechnet und höchstens als ganze Maximalgesundheit abgelegt. Gelesen wird er unter
der Minderung, die beim Einschlag noch steht (`DataCenter.AreaShareNow`): auf dem Mitglied, das sie am wenigsten
schützt, und auf dem Wirker; eine, die vor dem Ende des Casts ausläuft – bei einer Serie vor ihrem letzten Treffer –,
zählt nicht. Beleg: Seelenüberfluss (#37707) traf ihn am 26.10.2026 mit 25 % unter Vollkommener Ablass, Linderung und
Taktiker; zurückgerechnet rund 34 % (Taktiker 10 %) oder 36 % (ab Stufe 98 15 %), und Glockenspiel blieb mit dem kleinen
Wert liegen (A419). Ohne Rückrechnung wäre der Messwert Schaden nach Minderung, und die Höchstwertregel federte das nur
ab. Die Rückrechnung geht auf seinen Einwand zurück (A26:
„wer den absoluten Wert hat, kann die Störfaktoren herausrechnen"). `GetCurrentMitigationPercent` trägt sie nicht, weil
es nur einzelne Status aufzählt; die Wirktextwerte der Tankbuster-Tabelle beziffern jede Minderung, deren Text eine Zahl
nennt (A441).

Was bleibt, korrigiert sich: Eine Minderung, die kein Wirktext beziffert, wird nicht herausgerechnet; der Wert fällt zu
klein aus, und der nächste Treffer unter weniger davon hebt ihn. Was eine Barriere schluckte, kommt vor der
Rückrechnung dazu (Abschnitt „Der geschluckte Teil eines Treffers“). Eine Messung über der Stufe des Inhalts
wird nicht abgelegt (Abschnitt „Ohne Stufensynchronisation: nicht abgelegt“). Ein Wert ohne Eintrag in
`OtherConfiguration.AreaPotentialUnmitigated` stammt aus dem Messverfahren ohne Rückrechnung: Er ist der Treffer, wie er
ankam, oft unter Minderung, denn RSR mindert eine unbewertete Aktion, und ihre erste Messung ist deshalb meist
gemindert. RSR liest ihn ohne Abzug der jetzt stehenden Minderung, bis die Aktion mit Rückrechnung gemessen ist; jede
solche Messung setzt den Eintrag, auch eine, die den Wert nicht hebt (A446). Sonst läse RSR Seelenüberfluss mit 25 %
unter 10 % fremder Minderung als 22,5 %, unter der Größe einer großen Barriere, und die Größenregel könnte die Minderung
auslassen. Eine Minderung anderer Spieler, die beim Einschlag steht, macht den erwarteten Treffer kleiner, und die
Größenregel spart dann die eigene, solange der Rest niemanden unter die Heilschwelle drückt und unter einem großen
Schild bleibt; eine eigene, eben gelegte Minderung ebenso. Das ist die Frage der Einstellung „Skip mitigation for small
area casts“ („a measured area cast that leaves everybody above the healing line raises no party mitigation“), am
Treffer, wie er landet.

**Eine unterschätzte Aktion wird nicht gemindert, und in einem Savage-Kampf ist das ein Wipe.** Der ernsteste Einwand,
und für synchronisierte Messungen trägt er kaum: Die bezifferte Minderung ist herausgerechnet (Absatz
„Gemessen unter Minderung: zurückgerechnet, soweit die Wirktexte sie beziffern“), eine Barriere verfälscht nichts
(„Gemessen wird nur ein Treffer, den das Mitglied überleben kann“, *Barriere*); was bleibt, ist eine unbezifferte
Minderung. Unter die Schwelle der Größenregel – den Anteil eines großen Schildes, 25 % (The Blackest Night) – fiele ein
Raidwide mit dem Anteil P erst, wenn die unbezifferte Minderung 1 − 25/P überstiege: bei 40 % mehr als 37,5 %, bei 30 %
schon mehr als 16,7 %. Knapp über der Schwelle genügt eine einzige: 10 % bei einem Raidwide bis 27,8 %, 20 % bis 31,3 %;
darüber braucht es mehrere zugleich [Schätzung: selten]. Tritt es ein, landet
der nächste Treffer ohne die eigene Gruppenminderung, sofern auch niemand unter die Heilschwelle fiele, und der erste
Treffer unter weniger Minderung hebt den Wert. Für eine Messung über der Stufe des Inhalts hielte der Einwand; sie wird
deshalb nicht abgelegt (A452), ebenso eine Messung in einer Gruppe ohne Beschränkung (A466).

**Verwundbarkeitsstapel verfälschen nach oben.** Zutreffend, und die Fehlerrichtung ist die sichere:
Überschätzung kostet eine Abklingzeit, die dem nächsten Treffer fehlen kann (Abschnitt „Maßstab: wofür ein gelernter
Wert gelesen wird“), Unterschätzung trifft ein Mitglied ohne Schutz. Der Höchstwert nimmt deshalb auch den Treffer auf
ein verwundbares Mitglied. Als saubere Messung zählt daneben, was die Übrigen nahmen (Stufe 1, „Messung: jede, nicht nur
eine Erhöhung“): In 29 Mitschnitten trafen 460 von 1224 Flächenlandungen mindestens ein verwundbares Mitglied, 457 davon
auch ein anderes; der Treffer auf den Verwundbaren war im Median um 24 % höher.

**Die Rechnung misst am falschen Mittel.** Was `DefenseArea` auslöst, ist überwiegend prozentuale
Minderung und nicht Absorption, während „Puffer minus Einschlag" Absorption beschreibt. Zutreffend und
unauflösbar — aber folgenlos: Die Rechnung sagt nicht die Wirkung der Minderung voraus, sondern
beantwortet, **ob** dieser Einschlag jemanden in Gefahr bringt. Prozentuale Minderung wirkt zudem bei
großem Schaden am stärksten, also dort, wo die Rechnung sie auslöst.

**Ein verfehlter, aber überlebbarer Treffer bewertet den Cast zu hoch.** Außen vor bleibt nur der Treffer, der die ganze
Gesundheit erreicht (A298). Wer eine Mechanik verfehlt und überlebt – zu weit innen bei Nekrotische
Gefahr, deren Schaden zum Rand hin abfällt, oder zu nah am Einschlag von Bestialisches Brüllen, das BossModReborn als
Raidwide und zugleich als Fläche von 25 Yalm um den Einschlag führt –, setzt den Anteil mit seinem Treffer; die Gruppe
bekommt dann Vorausheilung und Minderung für einen Treffer, den ein gut Stehender nicht braucht. Fehlerrichtung sicher.
Ein Abschlag ließe sich nicht ohne erfundene Zahl bilden, und welcher Treffer der richtig stehende war, sagt das Spiel
nicht.

**Treffer unter einer anderen Id als der Cast.** Viele Flächen landen in zwei Teilen: der Cast unter der gelisteten Id und
kurz danach eine gleichnamige Aktion ohne Wirkzeit. RSR rechnet ihre Treffer dem gelisteten Cast zu, in zwei Lagen
(`Watcher.RecordFollowUpOfEmptyLanding`):
- *Der Cast landet leer:* Ein gleichnamiger Treffer danach ist seiner, bis er erneut landet oder der Kampf endet, wenn er
  mindestens zwei Gruppenmitglieder trifft, allein unterwegs den Spieler. Trifft er nur eines von mehreren, hat das meist eine Mechanik
  verfehlt, wie bei Missachtung und Höherem Steinra in Windurst (je 1 von 24), und sein Schaden sagt nichts über die
  Gruppe. In 27 Mitschnitten bis zum 22.12.2026 landete in allen 64 Fällen der Cast zuerst (Henkersmahl, Neutronenring,
  Venenriss, Gewitter des Urteils).
- *Der Cast trifft selbst, und der zweite Teil trifft wieder* (A1383): Er zählt zur Serie des Casts, wenn er jedes noch
  lebende Gruppenmitglied erneut erreicht, das der Cast erreicht hat, mindestens zwei, und dem letzten Teil schneller
  folgt als die Wirkzeit des Casts („Eine Serie zählt als ein Angriff“).
  - *Im Kampf:* Knallender Impakt nimmt 14 %, 1,1 s später noch einmal 43 %; in der Tabelle stand er mit 20 %. Blitzga
    stand mit 18 % und nimmt bis 49 %, Magitek-Plasma mit 14 % statt 37 %, Super-Sanctus mit 69 % und nimmt mehr als
    die ganze Gesundheit. Unter „Skip mitigation for small area casts“ konnte ein solcher Angriff als klein gelten: ohne
    Gruppenminderung und ohne Heilung vorab, und der zweite Teil traf eine ungeschützte Gruppe. Jetzt zählt die Summe,
    und die Minderung muss bis zum letzten Teil stehen (`AreaSeriesSpan`).
  - *Warum alle erneut:* Tornado, Todesfurcht und Turmkontrolle treffen mit dem gleichnamigen zweiten Teil einzelne, die
    eine Mechanik verfehlt haben (1 von 8). Zählten sie mit, stünde der Cast für alle zu hoch, und jeder Einsatz kostete
    die großen Abklingzeiten.
  - *Preis:* Verfehlen alle Erreichten zugleich dieselbe Mechanik, steht der Cast bis zur nächsten Spielversion zu hoch;
    die sichere Richtung. Trifft der zweite Teil nur einen Teil der Gruppe, der doch zur Fläche gehört, bleibt der Cast
    zu klein bewertet, wie ohne die Regel. Allein unterwegs greift sie nicht: Ein einzelner Getroffener sagt nicht, ob
    die Fläche oder sein Fehler ihn traf.
  - *Verworfen – jeden gleichnamigen Treffer zählen:* Er höbe die Einzelfehler auf den Wert aller. *Verworfen – die
    zweite Id selbst in die Liste aufnehmen:* Sie hat keine Wirkzeit, also keinen Balken, vor dem jemand drücken könnte.
  - *Falsifikation:* Kein Defekt? Die gespeicherten Werte widerlegen das. Option falsch? Der Anteil steigt nur, wo alle
    ein zweites Mal getroffen wurden. Ausgeliefert, und nichts ändert sich? Der Wert wächst erst mit der nächsten
    Landung eines solchen Angriffs; davor steht der alte.

Steht der Cast nicht in der Liste, ist die Fläche allein über BossModReborn angekündigt. Was die Glocke des
Weißmagiers aus solchen Treffern macht, zählt `HitSeries` getrennt (Konzept 08,
„Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“).

**Der VFX-Zweig umgeht die Rechnung.** `IsHostileCastingAOE` erkennt auch Stack- und Spread-Marker
über Effektpfade statt über Aktions-Ids; für die gibt es kein Potential, also greift die Rechnung dort
nicht. Konsistent mit „unbewertet heißt mindern", aber benannt: Diese Auslöser bleiben grob.

**Ob die Rechnung im Kampf auslöst,** zeigt die Sonde in der Listenverwaltung (Antwort, Tabelle): Bestand,
härtester Einschlag, Anteil je Eintrag und die Aktionen, deren Minderung unterblieb. Eine Rechnung, die nie feuert,
fällt nach dem Bauen sonst nicht mehr auf.

## Was der gemessene Anteil im Kampf trägt

**Er schließt die Lücke vor dem ersten Treffer, wo der Treffer angekündigt und gemessen ist.** Ein angekündigter Cast
mit bekanntem Anteil **ist** die Vorausschau auf den ersten Treffer; eine Hochrechnung aus Statussätzen – eine gepflegte
Tabelle mit genau der Alterung, die dieses Projekt sonst vermeidet – braucht es dafür nicht (Konzept 08, „Antwort“,
führt sie als nicht nötig, A340). Ein unangekündigter Trash-Auftakt bleibt blind (Konzept 08, „Was ein Baustein mehrfach
trägt“, Frage
„Wie steht es vor dem ersten Treffer eines Pulls?“). Für Tankbuster trägt dasselbe die Tankbuster-Tabelle (Abschnitt
„Die Tankbuster-Tabelle“).

**Er macht die Gefahrenfrage mitgliedsgenau** – gebaut in A1040 (Konzept 07, „Der letzte Ausweg“): Die
Notfall-Vollheilung fragt je Mitglied, ob der Einschlag **dieses** Mitglied nach seinem gemessenen Anteil unter die
kritische Linie bringt, statt über `IsHostileCastingAOE` eine Antwort für die ganze Gruppe zu lesen.

**Innerhalb einer Spielversion steigt der abgelegte Anteil nur, und das bleibt so** (A1404). Der Anteil ist eine Vorhersage:
„so hart schlägt diese Aktion höchstens zu“. Über Versionen senkt ihn die Revision (Abschnitt „Gelernte Tabellen über
Spielversionen: Revision, Absicherung, Anzeige“, Regeln 5 und 5b, für Einträge der alten Datei der gleichbleibende Abfall).
- *Zu niedrig* wird er kaum noch gemessen: Die bezifferte Minderung rechnet die Messung heraus (A441, A1393), und was eine
  Barriere schluckte, zählt mit (A1281). Bleibt eine Minderung, deren Wirkung kein Text beziffert; dann hebt ihn der nächste
  Treffer unter weniger davon, und bis dahin kann die Größenregel eine Minderung auslassen, die er braucht.
- *Zu hoch* setzt ihn eine harte Variante: ein Stack mit wenigen Teilenden, eine Serie mehrerer Wirkender, ein Stand nahe an
  der Mitte. Gezählt in 27 Mitschnitten bis 22.12.2026, Anteile wie angekommen: Von 85 gelisteten Aktionen mit mindestens
  vier Landungen auf zwei oder mehr Mitglieder erreichten sieben wenigstens einmal 25 % und lagen im Mittel darunter; 161
  ihrer 190 Landungen waren kleiner, 139 davon bei Ersticken des Fleisches und Meteoreinschlag. Dort fällt eine Minderung, die der
  einzelne Treffer nicht gebraucht hätte. Die harte Variante derselben Aktion nahm bis zu 99 % (Schlangenpeitsche).
- *Verworfen:* den Fehler innerhalb der Version herauszurechnen, wie es die Restzeitschätzung tut (`ScoreTtkForecast`). Eine
  Restzeit streut um einen wahren Wert; hier sind weicher und harter Treffer beide wahr, und der Cast sagt nicht, welcher
  kommt. Ein gesenkter Wert ließe die Minderung vor dem harten aus – ein Toter gegen eine gesparte Abklingzeit.
- *Falsifikation:* „Kein Defekt“ hält: Der Preis ist beziffert und liegt auf der sicheren Seite.

**Rückstoß- und Stoppliste: kein Anteil nötig.** `HostileCastingKnockback` und `HostileCastingStop` haben dieselbe
Struktur wie die Flächenliste, aber keinen eigenen Speicher und keine Rechnung, und sie brauchen keine (A340): Die
Rückstoßliste öffnet nur den Rückstoßschutz (`AutoStatus.AntiKnockback`), die Stoppliste nur das Innehalten
(`AutoStatus.NoCasting`). Beide antworten auf die Mechanik – verschoben werden, während eines Blicks oder Stopps handeln
–, nicht auf den Schaden; ein Rückstoß verschiebt, ob er viel oder wenig Schaden macht. Keine Schadensabwehr liest die
beiden Listen. Macht ein Rückstoß auch Schaden an der Gruppe, steht er auf der Flächenliste und wird dort gemessen.

**Die Stoppliste liest jeden wirkenden Gegner, auch den nicht anwählbaren** (`AnyCasting`, A1833). Zwei ihrer vier Aktionen wirkt ein
Helfer: Break IV der Wolke der Dunkelheit zeigt der Boss 5 s lang (40527), der Blick selbst kommt von einem Helfer mit 6 s (40528); beim Auge
ebenso 3 s und 4 s (40529, 40530; Blatt Action, Urheber aus BossModReborns Modul). Läse die Regel nur anwählbare Gegner, griffe RSR in der letzten
Sekunde vor dem Blick wieder an und drehte den Spieler zum Boss. Die Schadensart des laufenden Treffers (physisch oder magisch) liest
dieselbe Menge: Wirkt ein Helfer den Treffer, zählt dessen Art.

**Die Messgröße trägt die Wahl des Mittels nach der Treffergröße.** Sein Vorschlag:
„man könnte es auch so anpassen, dass die geeignete schadensverringerung bzw. das geeignete schild bei dem eintreffenden schaden gewählt wird."
Abgelegt wird der **höchste** Anteil im Effektsatz, bei gleichem absolutem Schaden der des Spielers mit der geringsten
Maximalgesundheit — die Bezugsgröße, die seine Vorgabe zur Deckung („Antwort“) nennt. Für Flächen gibt es keine Auswahl nach Größe:
Minderungen kennen kein „zu groß", sie skalieren mit dem Treffer, und außerhalb von Bozja hält kein Job zwei
Barrieren für die Gruppe zur Wahl, die ihre Größe als Anteil nennen (A118). Welches Mittel in welcher Reihenfolge antwortet, steht in `08-mitigation-synergy.md`, Vorgabe 5 und Abschnitt
„Die Antwort auf einen eingehenden Treffer"; es gilt für Flächen wie für Tankbuster, für die der Tankbuster-Plan das
geringste Bündel wählt, das den gemessenen Treffer übersteht (Konzept 09,
„Gemessener Tankbuster: das geringste Mittel“).

## Gelernte Tabellen über Spielversionen: Revision, Absicherung, Anzeige

**Seine Aufträge vom 28.10.2026.** Revision:
„sobald ein neuer patch von ffxiv rauskommt, könnte sich der wert der listen aber ändern, weil sich mechaniken im spiel
ändern. […] nach patch werden die bestehenden listen als gegeben angesehen, aber noch nicht als verifiziert. also
solange anwendung der bisherigen erkenntnisse, bis durch neue erkenntnisse (also eine neue revision der liste) diese
bestätigt werden oder eben falsifiziert werden und in der neuen liste als ungültig markiert bzw. in der alten gelöscht
werden. das neue revisionssystem muss sicher aufgebaut sein, dass nicht irrtümlich erkenntnisse gelöscht werden, bzw.
alte daten dauerhaft unwidersprochen und ungeprüft nach einem versionssprung des spiels beibehalten werden." Anzeige:
„prüfen, ob es sinnvoll ist, die durch den fork selbst erstellten lernlisten […] auch in den settings anzeigbar und
editierbar zu machen mit den dazugehörigen werten wie name, gegner, schaden, effekt etc." Seine Anforderung vom
29.10.2026 (A443): Das Überleben zählt, die Revision ist abgesichert und gehärtet (failsafe, hardening). Seine Prüffälle
vom selben Tag: „ein vorher harmloser schlag wird zum tödlichen onehit umgebaut, der nur mit invul gegegnet werden kann.
erkenntnis erst nach tod, bzw. einschlag" und „ein tödlicher onehit, der bislang invul benötigt hat, ist nun ein
harmloser 10% aoe. auch erst bekannt nach einschlag. da ändert sich sogar die art und ein grppenschild ist fast nicht
nötig"; dazu sein Hinweis: „manchmal ist etwas nach einschlag klar erkennbar." Entschieden: asymmetrisch (seine
Entscheidung vom 29.10.2026, „asymmetrisch, wie empfohlen", Abschnitt „Seine Entscheidung: asymmetrisch"); die drei
Defekte aus seinen Prüffällen sind sein Auftrag vom selben Tag (Regel 12, Punkt 0).

**Berührte Entscheidung:** seine Vorgabe A173 – Löschen der Datei von Hand,
„dazu brauch ich keinen ingame-button. unnötige funktionen erzeugen auch unnötige fehlerursachen" (Abschnitt
„Die Werte und ihr Schutz"). Die Revision braucht keinen Knopf; eine Bearbeitung in den Einstellungen gibt es nicht
(Regel 10).

### Maßstab: wofür ein gelernter Wert gelesen wird

Jeder gelernte Wert wird in zwei Richtungen gelesen. **Schützend:** Ein hoher Wert öffnet Minderung, Vorausheilung,
die Glocke, die Unverwundbarkeit, eine Haltesperre. **Einsparend:** Ein niedriger Wert lässt Schutz aus – „Skip
mitigation for small area casts", der Tankbuster-Plan mit „Spend only the mitigation a measured tankbuster needs", die
Hilfe für den anderen Tank, die resistente Gegnerart ohne Schlafversuch, der Marker ohne Treffer. Seine Spielweise –
Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit – gewichtet die beiden Fehler ungleich:

- Ein **zu hoher** Wert kostet Abklingzeit und GCDs, also Schaden. Zweiter Ordnung kostet er Überleben: Eine
  Unverwundbarkeit oder ein großes Bündel ohne Not fehlt dem nächsten Treffer, der es braucht. Wählt der Plan wegen
  eines zu hohen Werts Living Dead statt eines Bündels, das gereicht hätte, und tötet der Treffer ungemindert noch,
  führt er in Walking Dead, und binnen seiner Dauer muss Heilung in Höhe der ganzen Maximalgesundheit eingehen – die
  Selbstheilung des Dunkelritters (1500 Potenz je Waffenfertigkeit oder Zauber) und die der Heiler zusammen (Konzept 09,
  „Living Dead hat drei Phasen“; Option „Use the invulnerability before a tankbuster nothing less survives").
- Ein **zu niedriger** Wert in einer einsparenden Entscheidung nimmt einem Treffer den Schutz, den er braucht – der
  gefährliche Fehler. Der Tankbuster-Plan mit zu kleinem Wert wählt ein zu kleines Bündel, und der Tank fällt.

Daraus der tragende Grundsatz: **Ein Wert, den die laufende Spielversion und das laufende Messverfahren nicht bestätigt
haben, darf Schutz auslösen, aber keinen einsparen.** Einsparend gelesen gilt er als unbewertet, und unbewertet heißt
für Fläche und Tankbuster: schützen; ein gezielter Treffer auf einen Nicht-Tank, dessen Wert übernommen ist, zählt als
lohnend (nur nie gemessen öffnet er nichts), je Hotfix und Aktion eine Abwehr mehr („unbewertet heißt mindern"; „Spend
only the mitigation a measured tankbuster needs" gilt laut Text nur „against a measured tankbuster“; die Hilfe für den
anderen Tank geht). Schützend gelesen gilt er
weiter – das ist „solange anwendung der bisherigen erkenntnisse" in der Richtung, in der ein Irrtum nur Schaden kostet.
In der einsparenden Richtung weicht der Grundsatz vom Wortlaut seines Auftrags ab; so hat er es entschieden (Abschnitt
„Seine Entscheidung: asymmetrisch"). Alles Übrige ist aus seinen Regeln entschieden und im Abschnitt „Die Regeln“
begründet.

### Anforderungen und tragende Annahmen

| # | Seine Vorgabe | Prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| R1 | „nicht irrtümlich erkenntnisse gelöscht" (28.10.2026) | Kein Speichern verliert einen Eintrag, eine Schicht oder eine Messung; ein widerlegter Wert bleibt auf seinem Platz | Regeln 2 und 7; „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“, „Wohin der widerlegte Wert geht“ | Invarianten bei jedem Speichern, „SAVE INVARIANT" | `learned_store_model.py`, `revision_harness/run.sh` |
| R2 | „alte daten [nicht] dauerhaft unwidersprochen und ungeprüft nach einem versionssprung" (28.10.2026) | Nach einem Versionssprung spart kein Eintrag Schutz, bis die laufende Version ihn sauber gemessen hat; ein abgeschwächter fester Treffer wird widerlegt | Regeln 4, 5, 5b und der gleichbleibende Abfall; „Stufe 2: Regel 4 für Fläche und Tankbuster“, „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“ | `check_learned_readers.py`; Spurzeilen „not confirmed in this game version" und je Widerlegung | `learned_revision_model.py`, `learned_oldfile_model.py`, `DefenseTrace.log` |
| R3 | Das Überleben zählt; die Revision abgesichert und gehärtet (29.10.2026, A443) | Jeder Fehler endet im schützenden Zustand | Regel 7 | Tabelle in Regel 7 | `learned_store_model.py` mit eingebauten Fehlern |
| R4 | seine Prüffälle (29.10.2026) | Ein härter gewordener Treffer ist ab dem zweiten Cast geschützt, soweit eine Abwehr ihn übersteht und bereit ist; ein fester, abgeschwächter nach einer, zwei oder drei sauberen Landungen widerlegt, je nachdem, was die alte Schicht weiß | „Seine Prüffälle: was vor dem Einschlag erkennbar ist und was danach“ | Beispiele 1 und 2 | `learned_revision_model.py`, zweiter Teil |
| R5 | Anzeige und Bearbeitung prüfen (28.10.2026) | Er sieht je Speicher den Wert und, wo der Speicher einen Zustand führt, auch diesen; bearbeiten kann er nichts | Regel 10; „Stufe 5: Anzeige (Regel 10)“ | Reiter im Listenfenster, je Aktion mit Wirkendem und Gebiet | Ansicht im Spiel |
| R6 | „wo Schlaf nicht wirkt, soll er nicht immer wieder versucht werden" (Konzept 08, „Gespeichertes Wissen“) | Je Sperre und Spielversion höchstens ein Schlafversuch, nur auf einem GCD, den keine Heilung braucht | „Stufe 4: Sperren nach Regel 6“, 4b | Spurzeile je Versuch, Kopfzeile je Sperrart | `revision_harness/run.sh` (`LearnedLocks.cs` gegen ein Orakel), `DefenseTrace.log` |

| Annahme | Wert | Herkunft | Wenn sie nicht stimmt |
|---|---|---|---|
| Schadenswurf | ±5 % auf jeden erlittenen Treffer, vor den Minderungen | Allagan Studies, „How to be a Math Wizard", Ausgabe Shadowbringers, Community-Quelle; für Dawntrail nicht eigens belegt | Streut der Wurf weiter, kann Regel 5b einen unveränderten festen Treffer senken; der nächste harte Treffer hebt ihn wieder, dieser eine ohne die Minderung, die die Größenregel ihm sonst gäbe. Streut er enger, senkt 5b einen geänderten Treffer später |
| Ein fester Treffer streut nur im Wurf | gilt für saubere Messungen (Regel 2: ohne Block, Parade, Tank als einzigen Gemessenen, auf einen Vorrat umgerechnet) | Wirktexte und Allagan Studies | Eine weitere Streuquelle senkte einen unveränderten Treffer nach Regel 5b; der nächste harte hebt ihn wieder, dieser eine ohne Minderung |
| Teilende eines Stacks | 8, 6 oder 4 | `learned_revision_model.py` | Die gerechneten Anteile unter Regel 5b gelten für diese Verteilung; für andere nicht gerechnet |
| Abklingzeit der Unverwundbarkeit | zurück jeden vierten Cast | Beispiel 2 | Die Zahl „3 in 12 Casts“ gilt für diesen Takt; für andere nicht gerechnet |
| Messung ohne Stufensynchronisation | bei der Hälfte der Landungen, ein Drittel kleiner | Regel 8 | Die 8,3 % falsch ausgelassener Schutz je Cast gelten für diese Lage; abgelegt wird eine solche Messung ohnehin nicht |
| Schwelle der Größenregel | 25 % | `learned_revision_model.py` | Die gerechneten Anteile gelten für diese Schwelle; für andere nicht gerechnet |
| Beobachtete Casts nach dem Versionssprung | 12 | `learned_revision_model.py` | ebenso |
| Verzug vom Marker zum Treffer | fest (bis 0,14 s) bei 119 von 145 Paaren | gemessen („Stufe 6: Senken der nur schützend gelesenen Speicher“, *Toleranz des Verzugs*) | Wo er streut, ersetzt nichts den kürzesten; nur vor der ersten gesehenen Streuung kann ein früher Treffer gegen einen Plan auf die späte Zeit kommen |
| Streuung des Markerverzugs | höchstens 0,2 s | gemessen („Stufe 6: Senken der nur schützend gelesenen Speicher“, *Toleranz des Verzugs*) | Rauschen allein ersetzt den Verzug, oder ein echter neuer Verzug ersetzt ihn nie |
| Eine Landung legt einen Status, den das Mitglied schon trägt, neu | 2.264 von 2.344 Treffern | gemessen („Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“, *Schädliche Casts*) | Zwei Casts kurz nacheinander widerlegen eine Aktion, die ihren Status legt; bis zur nächsten Landung mit ihm wird sie nicht gestoppt |
| Gegner legen einen Status selten nur mit einer Wahrscheinlichkeit | selten | [Schätzung] („Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“, Falsifikation) | Zwei Landungen ohne ihn widerlegen einen Eintrag aus der Zeit vor den Sichtungen beim ersten Kontakt |

### Bestand

| Speicher (Datei) | Leser | schützend gelesen | einsparend gelesen | Fehler, der Leben kostet |
|---|---|---|---|---|
| `HostileCastingAreaPotential` (+ `AreaPotentialUnmitigated`, A446) | `DataCenter.AreaShareNow` | Minderung ab großer Barriere, Vorausheilung, Glocke, Weichen der Rückhaltungen | Größenregel, „angekündigter Treffer klein", BossModReborn-Raidwide gehalten | zu niedrig: Minderung ausgelassen |
| `AimedHitPotential` (A540) | `TankbusterTable.PredictedAimedShare`, gelesen von `DataCenter.AimedHitLeaves` (über `TankbusterHelp.AimedHitCallsForDefence`), `DataCenter.LastResortDeficitNow` und `EnemyDanger.AnnouncedRate` | Abwehr gegen einen gezielten Treffer auf einen Nicht-Tank; der letzte Ausweg rechnet ihn in das Defizit; der Beastmaster und der Blaumagier ohne Tank und Heiler greifen den Gegner zuerst an, dessen angekündigter Treffer am schwersten wiegt | Abwehr bleibt aus, wo der Wert klein ist | zu niedrig: Abwehr fehlt dem Nicht-Tank |
| `TankbusterPotential` | `TankbusterTable.PredictedShare` | Bündel, Unverwundbarkeit, Tankwechsel | „nur so viel, wie nötig", Hilfe für den anderen Tank ausgelassen | zu niedrig: zu kleines Bündel; zu hoch: Unverwundbarkeit fehlt dem nächsten tödlichen Treffer |
| `HitSeriesOnPlayer` (Revision, Stufe 6) | `HitSeries` | Glocke auf eine Serie | – | zu niedrig: Glocke fehlt einer Serie |
| `HitSeriesGapOnPlayer` (A732, Revision, Stufe 6) | `HitSeries` | eine Serie gilt erst nach ihrer längsten Pause als vorbei | – | zu niedrig: eine laufende Serie gilt als vorbei, die Glocke fehlt ihrem Rest |
| `HitSeriesShareOnPlayer` (Revision, nur bestätigt gelesen) | `HitSeries.CallsForPartyHeal` | – | Glockenspiel, Makrokosmos, Panhaima und Seraphenlehre bleiben aus einer Serie, deren Rest die Gruppe über der Schwelle lässt (Konzept 08, *Die Menge der Serie*) | zu niedrig: das große Werkzeug fehlt einer schweren Serie; die Selbstprüfung beendet die Rückhaltung für die Aktion nach dem ersten Fall |
| `AreaSeriesSpan` (A460, Revision, Stufe 6) | `DataCenter.AreaShareNow` | nur Minderung, die bis zum letzten Treffer der Serie steht, zählt | – | zu kurz: eine Minderung, die vor dem letzten Treffer endet, zählt für die ganze Summe |
| `DotOnParty` | `DotOnParty.Learned` | HoT gegen DoT, Fortschreibung eines DoT ohne Ende | – | zu niedrig: HoT zu spät |
| `SleepOutcomes` | `SleepInterruptWatch` | „ein Schlaf hat es schon gestoppt" öffnet den Versuch | „Schlaf stoppt es nicht" (`IsUnstoppable`) | zu niedrig/als unstoppbar: Wirken landet |
| `SleepResistantKinds` | `SleepInterruptWatch.LocksOn` | – | kein Versuch auf die Art | Wirken landet; je Version einmal geprüft (Stufe 4) |
| `SleepDiminishing` | ebenda | – | Versuche über der Grenze unterbleiben | Wirken landet |
| `ActionPenaltyCasts` (A439) | `ActionPenaltyWatch` | kein Zauber in die Landung | – | fehlender oder falsch widerlegter Eintrag: Ein Zauber, den RSR kurz vor der Landung des Wirkens beginnt, endet unter Pyretisch und kann töten (Regel 6, „Pyretisch-Wirken“) |
| `RefutedGazes` | `GazeWatch` | – | RSR dreht und hält bei diesem Blick nicht | Blick trifft, wer hinsieht; je Spielversion neu geprüft |
| `TankbusterMarkerWithoutHit` | Tankbuster-Erkennung | – | Marker gilt nicht | Tankbuster ohne Abwehr (prüft sich je Auftreten nach, A340) |
| `TankbusterMarkerHits` (Spielversion je Eintrag, Stufe 6) | Tankbuster-Plan ohne Cast | frühester Zeitpunkt | – | zu spät: Abwehr nach dem Treffer; zu früh: Plan und Erkennung enden vor dem Treffer |

Die Spalte „Leser“ nennt den Zugriff; alle lesenden Stellen der Flächen-, Tankbuster- und Zieltreffertabelle stehen im
Abschnitt „Stufe 2: Regel 4 für Fläche und Tankbuster“, die gelernten Listen außerhalb der Schadenstabellen im Abschnitt
„Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“.

Zwei Speicher sind reine Sperren (resistente Art, Schlafgrenze): Sie verhindern die Beobachtung, die sie widerlegen
könnte – der Fall „dauerhaft unwidersprochen und ungeprüft" seines Auftrags. Deshalb bekommt eine gesperrte Art wie der
Mimik (schlafimmun: sein Schlaf kam als „Status voll widerstanden“ zurück, Upload vom 27.10.2026, A427) in jeder neuen
Spielversion einen Versuch (Abschnitt „Stufe 4: Sperren nach Regel 6“, 4b); sonst bliebe sie nach einem Patch, der sie
schlafbar macht, für immer gesperrt.

### Was einen gelernten Wert entwertet

1. *Eine neue Spielversion* (Patch, Hotfix): Mechanik, Schaden, Immunität, Art des Treffers können sich ändern.
2. *Ein neues Messverfahren von RSR:* A298 (Treffer über die ganze Gesundheit), A312 (Tankbuster nur an Tanks), A337
   (Raidwides aus der Tankbuster-Tabelle), A441 (Fläche ungemindert) änderten die Bedeutung gespeicherter Werte. A446
   zeigt den Preis, wenn das nicht geführt wird: Alte Flächenwerte wurden ein zweites Mal gemindert gelesen.
   A454 (die Treffer eines Casts als Summe statt jedes Treffers einzeln) ändert die Bedeutung ohne Entwertung: Ein
   alter Wert unter der Id eines Casts ist einer seiner Treffer, also eine Untergrenze, und die erste Serie hebt ihn.
   A1281 (der geschluckte Teil zählt mit) entwertet als Bestätigung: Ein alter Wert kann unter einer Barriere gemessen
   und halb so groß sein, ohne dass man es ihm ansieht. A1551 (die Barriere wird erst nach ihrem Fallen gelesen) ebenso: Ein Wert des
   Verfahrens 2 kann ein Zehntel des Treffers sein.
3. *Eine Änderung am Server ohne neue Clientversion:* von hier nicht erkennbar. Gedeckt nur in der Richtung, in der der
   Höchstwert sich selbst hebt.
4. *Messfehler in einer Version, nach unten:* ein Stack mit mehr Teilenden als sonst, eine Minderung, die kein
   Wirktext beziffert. Eine Messung über der Stufe des Inhalts oder in einer Gruppe ohne Beschränkung wird nicht
   abgelegt (A452, A466). Was eine Barriere auffing, zählt mit; bleibt es offen, ist die Messung unsauber oder entfällt
   (Abschnitt „Der geschluckte Teil eines Treffers“).
5. *Messfehler in einer Version, nach oben:* Schadensplus des Gegners (in der Tankbuster-Tabelle nicht abgelegt),
   Verwundbarkeit (dort getrennt geführt), eine verfehlte, aber überlebte Mechanik. Ein Treffer über der ganzen
   Gesundheit ist in der Flächentabelle ein Fehlschlag (A298), in der Tankbuster-Tabelle die gesuchte Auskunft.

### Seine Prüffälle: was vor dem Einschlag erkennbar ist und was danach

**Vor dem ersten Einschlag** zeigt eine umgebaute Aktion nur, was ihr Cast zeigt: Id, Ziel, Wirkzeit, einen Marker,
eine Vorhersage von BossModReborn. Ihren Schaden rechnet der Server; er steht in keinem Blatt (A258). Kein Verfahren
der Revision ordnet den ersten Treffer nach einem Patch richtig ein. Entscheiden kann es nur, ob ein alter Wert ihn
ungeprüft einsparen darf (Regel 4), und wie schnell der Einschlag den alten Wert ersetzt (Regeln 5 und 5b).

**Sein Beispiel 1: ein harmloser Schlag (15 %) wird ein One-Shot, den nur die Unverwundbarkeit übersteht (gerechnet
mit 1000 %).**
- *Welcher Treffer nur die Unverwundbarkeit lässt:* Sie kommt nur, wenn kein Bündel den Tank über der Linie der
  Unverwundbarkeit (ab Werk 15 %) lässt (Konzept 09, „Überlebt heißt: über der Linie“). Schutzwall (−20 %), eine
  Minderung von 40 % (Verdammnis, Heilige Wacht und ihre Gegenstücke) und Reflexion (−10 %) tragen bei voller Gesundheit
  einen Treffer bis rund 197 % der Maximalgesundheit (85 % ÷ (0,8 × 0,6 × 0,9)), mit weiteren Gliedern mehr. Ein Treffer
  von 150 % ist also kein solcher Fall; für ihn wählt der Plan ein Bündel.
- *Erster Cast:* Der alte Wert nennt den Treffer überlebbar, und gegen eine Aktion, die nicht als tödlich gemessen ist,
  gibt RSR keine Unverwundbarkeit („An unmeasured cast or a first-seen marker gets nothing.“). Eine Vorhersage von
  BossModReborn allein bekommt ebenso keine: Die Regel liest nur gemessene Tankbuster. Der Tank stirbt – unter jeder Regel, auch unter dem Grundsatz: Er verbietet dem alten Wert
  das Einsparen, und die Abwehr ohne ihn sind Minderungen, die einen One-Shot nicht abfangen. Gerechnet ein Tod je
  Regel (`learned_revision_model.py`, zweiter Teil). Verhindern ließe ihn nur eine Unverwundbarkeit auf Verdacht
  (Abschnitt „Verworfen").
- *Der Einschlag lehrt:* `TankbusterTable.Record` legt den Treffer ab, auch über der ganzen Gesundheit und auch, wenn
  der Tank an ihm stirbt – es prüft weder das eine noch das andere, und die Grenze aus A298 gilt nur der
  Flächentabelle; dass das Spiel den vollen Betrag eines tödlichen Treffers meldet, zeigt Megatod mit 941 % in seinem
  Protokoll (A298). Der Wert steigt sofort. Ab dem nächsten Cast nimmt die Vorhersage die Aktion als gelernt
  (`TankbusterForecast`), kein Bündel reicht für 1000 %, also geht die Unverwundbarkeit; mit zwei Tanks rechnet der
  Tankwechsel mit dem Wert („eine Wiederholung bringt dich um"), wo Liste oder Marker die Aktion nennen. Danach
  stirbt der Tank nur noch, wenn die Unverwundbarkeit abklingt (240 bis 420 s), unter ihrer Stufe (42 oder 50) oder ohne zweiten Tank. In der Revision
  steht der Wert in der laufenden Schicht und schützt; sparen darf er erst nach einer sauberen Landung, denn ein Treffer, an dem
  der Tank stirbt, gilt als abgeschnitten und damit als unsauber (`TankbusterTable.Store`).
- *Ohne Liste und Marker:* Einen umgebauten Schlag ohne beides erkennt RSR nur als Wirken eines Gegners auf sein
  eigenes Ziel. Die Tabelle lernt ihn (A452; ungelernt tötete er bei jeder Wiederholung), mit dem
  Kennzeichen „nur als Wirken auf das Ziel", und der Plan nimmt ihn ab dem zweiten Cast – mit der Unverwundbarkeit, aber
  ohne den Rest zurückzuhalten (Abschnitt „Die Tankbuster-Tabelle", „Auch ohne Liste und Marker"). Bringt ein
  unsichtbarer Helfer den Treffer, lernt sie ihn, wenn er den Namen des Casts trägt (A454).
- *Quarantäne:* Ein Tankbuster-Wert über der ganzen Gesundheit ist gültig (Regel 7, Zeile „Ungültiger Wert“); sonst
  bliebe Beispiel 1 auf Dauer tödlich.

**Sein Beispiel 2: ein One-Shot (1000 %) wird eine harmlose Fläche von 10 %.**
- *Erster Cast:* Zielt er auf den Tank oder steht ein Tankbuster-Marker auf ihm, nimmt RSR ihn für den alten
  Tankbuster – gelistet oder gelernt (`TankbusterForecast`) – und plant mit 1000 %: Die Unverwundbarkeit geht ohne Not. War der alte Treffer einer, den ein Bündel übersteht (etwa
  150 %), geht statt ihrer dieses Bündel ohne Not, und die Rechnungen dieses Beispiels gelten für das Bündel.
  Vermeidbar wäre das nur, wenn der alte Wert vor dem Einschlag nicht mehr schützen dürfte – dann stürbe jeder Tank,
  dessen One-Shot ein Patch nicht entschärft hat (Abschnitt „Verworfen"). Zielt der Cast nicht auf ihn und steht kein
  Marker, plant RSR nicht für ihn.
- *Die neue Art ist am Einschlag klar erkennbar:* Der Treffer erreicht jedes Mitglied. Die Aktion kommt in die
  Flächenliste („Record enemy AoE actions", ab Werk an, ab vier Mitgliedern), und von da an übergeht jeder
  Tankbuster-Leser ihren alten Wert (`TankbusterTable.IsPartyWide`) – unter jeder Regel, auch ohne Revision. Dieselbe
  Landung misst die 10 % für die Flächentabelle; ab dem zweiten Cast lässt „Skip mitigation for small area casts" die
  Gruppenminderung aus, bei gesunder Gruppe. Das ist sein „ein grppenschild ist fast nicht nötig". In der Revision ist
  die Messung eine der laufenden Version und spart sofort (Regel 4).
- *Unter Unverwundbarkeit:* Steht der Tank beim Einschlag unter Hallowed Ground oder Superbolide, trägt sein Eintrag
  keinen Schaden, sondern die Effektart „unverwundbar". Er zählt für die Aufnahme als erreicht (A452), und die erste
  Landung genügt auch dann; sonst plante RSR beim zweiten Cast noch einmal das größte Bündel. Unter Holmgang und Living
  Dead nimmt der Tank Schaden.
- *Ohne Aufnahme* – weniger als vier Mitglieder, die Option aus, oder der Treffer bleibt auf dem Tank – senkt den alten
  Wert nur die Revision. Ohne sie ginge jede bereite Unverwundbarkeit auf einen Treffer von 10 %, gerechnet 3 in 12
  Casts (Unverwundbarkeit jeden vierten Cast zurück, Annahme), dazwischen das größte Bündel. Mit der Zählregel (Regel 5)
  allein erst, wenn die neue Version so viele saubere Messungen hat wie die alte: bei 3 alten Messungen 1, bei 10 alten
  weiter 3. Mit dem klaren Abfall (Regel 5b), gebaut wie Regel 5, nach einer Messung: 1 – die erste, unvermeidbare.
- *Die Falle der Unverwundbarkeit:* Unter Hallowed Ground und Superbolide liest RSR keinen Betrag; ein Wert, der die
  Unverwundbarkeit zieht, verhindert so seine eigene Widerlegung. Gebrochen wird die Falle von ihrer Abklingzeit: Der
  nächste Cast trifft gemindert und wird gemessen.

**Was nach dem Einschlag klar erkennbar ist, und was daraus folgt:**

| Am Einschlag erkennbar | woran | Folge | Regel |
|---|---|---|---|
| härter als bekannt | ein Treffer über dem Wert | sofort übernommen, auch über der ganzen Gesundheit | Höchstwert (mit und ohne Revision, Regel 5) |
| eine neue Art: trifft alle | jedes Mitglied erreicht, auch unter Unverwundbarkeit | Flächenliste, der alte Tankbuster-Wert wird übergangen | Aufnahme (A452) |
| eine gelistete Fläche trifft nur noch den Tank | ein anderes lebendes Mitglied stand in ihrer Reichweite und blieb unberührt | die Tank-Leser nehmen den gemessenen Wert, die Gruppenminderung nach der Liste bleibt | „Die Tankbuster-Tabelle“, *Was bleibt* |
| viel schwächer als ein fester Wert | eine saubere Messung mehr als einen Schadenswurf unter alten, die selbst nicht mehr als einen Wurf streuen | alter Wert widerlegt | 5b |
| schwächer als ein streuender Wert: *nicht* an einem Einschlag | ein Stack, den einmal nur vier teilten, sieht von acht geteilt klein aus | gesenkt erst nach so vielen sauberen Messungen wie die alten | 5 |

### Die Regeln

**1. Revisionsmerkmale.** Die Spielversion des Clients samt den Versionen der Erweiterungen (`Framework.GameVersionString`
und `Framework.ExVersions`, FFXIVClientStructs b72bc1f7 vom 25.10.2026, Werkzeugquelle; Dalamud gibt sie Plugins nicht,
1e51469 vom 25.10.2026; Lumina liest die Version der Spieldateien, `Repository.ParseVersion`, öffentlich nicht
dokumentiert) und je Speicher eine Nummer des Messverfahrens im Code, erhöht mit jeder Änderung, die die Bedeutung seiner
Werte ändert. Eine Revision ist das Paar aus beiden. Jeder Hotfix beginnt eine; sie widerlegt nichts, die Werte werden
mit der nächsten sauberen Messung bestätigt. Die Erweiterungen gehören dazu, weil ein Patch auch nur ihre Dateien
bearbeiten kann: Eine Revision zu viel kostet je Eintrag eine Bestätigung, eine zu wenig ließe ab Stufe 2 einen alten
Wert Schutz einsparen.

**2. Eintrag.** Je Eintrag zwei Schichten, die laufende und die übernommene, je mit: Revision, höchster Messung, Zahl
der Messungen, Zahl der sauberen Messungen, niedrigster und höchster sauberer Messung. *Sauber* heißt: ohne Schadensplus
am Gegner, ohne Verwundbarkeit auf dem Gemessenen – beides verfälscht nach oben und weitet sonst die Streuung, an der
Regel 5 die Varianten einer Aktion erkennt –, ohne einen geschluckten Teil, der offen blieb, und weder geblockt noch
pariert: Ein Paladin blockt nur einen Teil seiner Treffer, und derselbe Treffer fiele an ihm einmal um die Blockstärke
kleiner aus als sonst (mindestens 10 %, Allagan Studies, Ausgabe Shadowbringers), also um mehr als einen Wurf. Bei einer Fläche ist der
Gemessene das am härtesten getroffene Mitglied ohne Verwundbarkeit, nicht die ganze Gruppe. Sauber ist die Landung nur,
wenn unter den Gemessenen ein Nicht-Tank war – ein Tank nimmt denselben Treffer als kleineren Anteil –, und der Anteil
wird auf den Vorrat des Weißmagiers umgerechnet wie in der Tabelle gezielter Treffer: Sonst sähe derselbe Treffer in einer
Gruppe aus Nahkämpfern um bis zu 9 % kleiner aus als in einer mit Magier. Was nicht sauber ist, hebt den Wert, senkt ihn
aber nie. Eine Messung ohne
Stufensynchronisation wird gar nicht abgelegt (Regel 8). Dazu ein dritter Platz für einen widerlegten Wert (gelöscht
wird er nicht, nur nicht mehr gelesen) und der Name des Wirkenden (Blattzeile, für die Anzeige; für die Aktionsspeicher
in einer eigenen Datei, Abschnitt „Stufe 5: Anzeige (Regel 10)“, *Wirkender und Gebiet*). Mehr Schichten entstehen nicht: Ein
zweiter Versionssprung ohne neue Messung lässt die übernommene Schicht, wie sie ist. Mit neuen Messungen gilt beim Sprung:
Der höhere Wert bleibt. Die Zahl und die Spanne der sauberen Messungen, an denen die nächste Version gemessen wird, sind
der *Beleg* des Werts, nicht die Summe aller; sonst wüchse die Hürde der Regel 5 mit jedem Hotfix, und ein abgeschwächter
Stack fiele nie.
- *Die endende Version bestätigt den Wert* (eine saubere Messung liegt höchstens einen Wurf darunter oder darüber): Hat sie
  mindestens so viele saubere Messungen wie der Beleg und mindestens zwei, wird sie selbst der Beleg. Weiß sie weniger,
  bleibt die Zahl des Belegs – aus zwei einzelnen Messungen werden zwei –, und seine Spanne wird um ihre Messungen weiter. Eine einzige Messung von 50 % machte sonst aus
  einem Stack, der früher zwischen 25 und 50 % streute, einen festen Treffer, den zwei Landungen auf acht Spieler senkten.
- *Alle ihre sauberen Messungen lagen mehr als einen Wurf darunter,* ohne den Wert zu widerlegen: Sie bleiben als
  angefangener Beleg stehen, und die nächste Version zählt sie in den Regeln 5, 5b und dem gleichbleibenden Abfall mit ihren
  eigenen zusammen; für sich allein prüft sie diese Regeln ebenso. Bestätigt eine spätere Version den Wert, entfällt der
  angefangene Beleg. In die Spanne des Belegs geht er nicht ein; dort machte er einen festen Treffer zu einem streuenden,
  den danach keine Regel mehr senkt. Nach einer Senkung gilt der höhere aus laufender Schicht und angefangenem Beleg, der
  mit dem nächsten Sprung die übernommene Schicht wird.
- *Gerechnet* (`learned_revision_model.py`, Abschnitt über mehrere Versionen; zwölf Hotfixe, je eine bis vier Landungen;
  Stack: 70 % auf acht, 20 % auf sechs, 10 % auf vier): Die Summe aller Versionen hält einen Stack, den ein Patch von 60 auf
  20 % senkte, in 97 % der Landungen auf dem alten Wert, der Beleg in 52 %. Bei einem unveränderten Stack unterbleibt Schutz
  falsch in 1,79 % der Landungen mit der Summe, in 1,85 % mit dem Beleg und in 2,18 %, wenn immer die jüngste bestätigende
  Version allein zählte; deren Gewinn beim gesenkten Stack wären zwei Punkte. Preis: Ein Treffer, den ein Patch erst hob und
  ein späterer senkte, hält seinen alten Wert, bis eine Version so viel weiß wie der Beleg (57 statt 41 % der Landungen), die
  sichere Richtung.

Jeder Platz kommt mit der Stufe,
die ihn liest (Regel 12): die beiden Schichten und die Quarantäne mit Stufe 1, der widerlegte Wert und der angefangene Beleg mit Stufe 3 – jeweils
als zusätzliches Feld, das eine ältere Datei leer liest (Abschnitt „Stufe 1: Speicher, Übernahme, Sicherung").

**3. Zustände.** *Übernommen:* Messungen nur aus einer früheren Revision. *Bestätigt:* mindestens eine saubere Messung in
der laufenden Revision. *Gesenkt:* die übernommene Schicht widerlegt (Regeln 5 und 5b). *Quarantäne:* ein ungültiger
Wert (Regel 7).

**4. Anwendung.** Schützend gilt immer das Höhere aus beiden Schichten. Einsparend gilt ein Eintrag nur bestätigt, dann
mit dem Höheren aus beiden Schichten, nach einer Senkung mit der laufenden. Ein übernommener Eintrag gilt einsparend als
unbewertet: Er schützt wie vor der Tabelle, bis eine saubere Messung ihn bestätigt.

**5. Senken nach Zahl: erst wenn die neue Revision mindestens so viel weiß wie die alte.** Die übernommene Schicht ist
widerlegt, wenn die laufende
- mindestens so viele saubere Messungen hat wie die übernommene und mindestens zwei (die wenigsten, die eine Streuung
  zeigen),
- ihre sauberen Messungen mindestens so stark streuen wie die übernommenen, bis auf einen Schadenswurf, und
- ihr Höchstwert um mehr als einen Schadenswurf unter dem übernommenen liegt.

Der Schadenswurf ist ±5 % auf jeden erlittenen Treffer, vor den Minderungen (Quelle und was ein anderer Wurf änderte:
Tabelle der Annahmen oben in diesem Abschnitt). Was die Regel ausschließt: eine Senkung
nur um den Wurf; eine Senkung durch neue Messungen, die die Varianten der alten noch nicht getroffen haben (ein Stack,
den einmal nur vier teilten); eine Senkung auf eine einzelne Messung einer streuenden Aktion. Ein Eintrag der alten Datei steht
als eine Messung ohne Streuung in der übernommenen Schicht (Absatz „Übernahme der alten Datei“), wird aber nicht nach
dieser Regel gesenkt, sondern nach dem gleichbleibenden Abfall (Absatz „Für die Einträge aus der alten Datei gilt nur
der gleichbleibende Abfall“).

**Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall** (A475, A482). Ihr Wert ist der Höchstwert
aller Messungen vor Stufe 1, deren Zahl und Streuung unbekannt sind; als eine Messung ohne Streuung übernommen, senkten
ihn die Regeln 5 und 5b schon nach zwei neuen Messungen, die die harte Variante nur noch nicht getroffen haben. Im Upload
vom 01.11.2026 (Prätorium, Nebeltrift) hätten sie vier von 16 neu gemessenen Einträgen gesenkt, ohne dass sich an diesen
Aktionen etwas geändert haben muss: Donnerfunke (#45291) von 56 auf 44 %, Erdbeben (#43327) von 50 auf 41 %, Verstärkte
Sprengung (#28477) von 46 auf 36 %, den Tankbuster Goldene Klauen (#45305) von 44 auf 6 %. Wie weit eine Aktion streut,
zeigen dieselben Kämpfe: Einzelne Landungen von Donnerfunke trafen das am härtesten getroffene Mitglied mit 4 und mit 40 % seiner
Maximalgesundheit, solche von Erdbeben mit 16 und mit 37 %.
- *Was gilt:* Eine übernommene Schicht aus der alten Datei (Verfahren 0) ist widerlegt, wenn die laufende Version
  mindestens drei saubere Messungen hat, alle innerhalb eines Schadenswurfs voneinander und alle um mehr als einen Wurf
  unter dem alten Wert; dann gilt ihr Höchstwert. Eine einzige saubere Messung außerhalb des Wurfs zeigt eine streuende
  Aktion und hält den alten Wert für diese Version. Die Regeln 5 und 5b gelten für solche Schichten nicht.
- *Gerechnet* (`learned_oldfile_model.py`, Annahmen dort benannt, alte Datei aus 3, 10 oder 30 Messungen): Bei einer
  unveränderten, streuenden Aktion lässt die Regel Schutz höchstens einen halben Punkt öfter falsch aus als nie zu senken;
  Regel 5 wie für gezählte Einträge bis 4,4 Punkte öfter, zwei Messungen statt drei bis 1,2 Punkte. Einen abgeschwächten
  festen Treffer gibt sie nach drei Landungen frei; nie zu senken bände seinen Schutz für immer.
- *Warum drei:* Zwei lassen Schutz bis 1,2 Punkte öfter falsch aus, drei einen halben; jede Messung mehr kostet dafür nur
  eine weitere Landung mit einer Abklingzeit zu viel. Dass ein halber Punkt genügt – eine falsch ausgelassene Minderung je
  zweihundert Casts –, ist gesetzt.
- *Seine beiden Anforderungen* (28.10.2026): „nicht irrtümlich erkenntnisse gelöscht" – gesenkt wird nur bei
  gleichbleibendem Abfall, und gelöscht wird nichts (der widerlegte Wert bleibt auf seinem Platz, Regel 2); „alte daten
  [nicht] dauerhaft unwidersprochen" – ein fester Treffer wird nach drei Landungen widerlegt. Ein streuender bleibt, solange
  er streut: Das ist der Teil, der sich ohne falsches Senken nicht prüfen lässt.
- *Preis:* Ein streuender Treffer, den ein Patch abschwächte, behält in dieser Version seinen alten Wert (gerechnet in 91
  bis 96 % der Casts Schutz, den er nicht mehr braucht). Ein falsch gesenkter Wert steigt mit dem ersten härteren Treffer
  wieder (Höchstwert); dieser eine kommt ohne die Minderung, die die Größenregel ihm sonst gäbe.
- *Verworfen:* Regel 5 wie für gezählte Einträge; der klare Abfall aus Regel 5b (gerechnet bis 2,5
  Punkte öfter als nie senken); nie senken (gegen „dauerhaft unwidersprochen").

**5b. Senken nach klarem Abfall: sein „manchmal ist etwas nach einschlag klar erkennbar".** Die übernommene Schicht ist
auch widerlegt, wenn ihre sauberen Messungen – mindestens zwei – nicht mehr als einen Schadenswurf auseinanderliegen und
jede saubere Messung der laufenden Revision, also auch ihre höchste, um mehr als einen Wurf unter der niedrigsten von
ihnen liegt. Liegt eine neue Messung nahe am alten Wert, ist der Treffer nicht erkennbar geändert, und eine spätere
tiefere senkt nicht. Ein fester
Treffer, der um mehr fällt, als der Wurf erklärt, ist geändert; mehr Messungen sagen darüber nichts Neues. Bei einer
einzigen alten Messung ist nicht erkennbar, ob die Aktion streut: Dann braucht es zwei neue, die nicht mehr als einen
Wurf auseinanderliegen und um mehr als einen Wurf unter ihr liegen. Hat die alte Schicht keine saubere Messung, liegen
die zwei neuen ebenso weit unter ihrem Wert.

Gerechnet für einen Versionssprung (`learned_revision_model.py`, 20 000 Läufe je Fall, Schwelle 25 %, 12 Casts nach dem Wechsel; Annahmen dort
benannt): falsch ausgelassener Schutz je Cast

| Lage | ohne Revision | erste Messung ersetzt | gleiche Zahl ersetzt | Regel 5 | Regeln 5 und 5b |
|---|---|---|---|---|---|
| unverändert, 22 %, nur Wurf | 0 % | 0 % | 0 % | 0 % (senkt nie) | 0 % |
| unverändert, Stack 24 % (8, 6 oder 4 Teilende) | 2,2 % | 6,1 % | 3,8 % | 1,4 % | 1,5 % |
| unverändert, 30 %, halb ohne Synchronisation gemessen, ein Drittel kleiner | 2,0 % | 9,1 % | 2,0 % | 0 % | 0 % |
| Patch hebt 18 → 30 % | 8,3 % | 8,3 % | 8,3 % | 0 % | 0 % |
| Patch senkt 30 → 18 % | 0 % (spart nie) | 0 %, spart ab Cast 1 | 0 %, ab Cast 3 | 0 %, ab Cast 3 | 0 %, ab Cast 1 |
| Patch senkt, Stack | 0 % (spart nie) | 5,5 % | 3,8 % | 2,4 % | 3,0 % |

Maßstab der Senkregeln, für Einträge mit gezählten alten Messungen (die übernommenen der alten Datei: „Für die Einträge
aus der alten Datei“, A475): Wo der Treffer nicht schwächer wurde, lassen sie nie öfter Schutz falsch aus als ohne
Revision; wo ein Patch ihn schwächte, nie öfter als ohne Revision bei jeder neuen Aktion (gerechnet 5,5 % im Stack-Fall) – ein geschwächter
Treffer ist für die Tabelle eine neue Aktion. Regel 5b bleibt in beiden Grenzen. Ihr Preis ist der Stack, dessen alte
Messungen zufällig alle von gleich vielen geteilt wurden: Er sieht fest aus, und nach einer Abschwächung senkt eine
Messung ihn, bevor die seltene Variante wieder getroffen ist – 3,0 % statt 2,4 %. Ihr Gewinn ist die Abklingzeit, die
ein entschärfter Treffer nicht mehr bindet: In Beispiel 2 ohne Aufnahme bei zehn alten Messungen eine Unverwundbarkeit
ohne Not statt drei, und jede gesparte fehlt nicht dem nächsten Treffer, der sie braucht. Der Gewinn aus Regel 4: Nach
einer Erhöhung schützt der erste Cast.

**6. Sperren.** Eine übernommene Sperre gilt als Hypothese und wird gelöst, wo das Lösen Schutz hinzufügt:
- *Marker ohne Treffer:* gilt bis zur nächsten Beobachtung in der laufenden Revision wieder als Tankbuster. Preis: eine
  Abwehr je Marker und Version.
- *Resistente Gegnerart, Schlafgrenze:* ein Versuch je Art und Version, aber nur, wo kein Heilen fällig ist und niemand
  in Gefährdungsklasse 1 steht – der Schlaf steht in der GCD-Folge vor der Heilung (`CustomRotation_GCD`, nach Notfall
  und Unterbrechung), und ein Versuch auf eine wahrscheinlich noch immune Art darf keinen Heil-GCD kosten. Widerstand
  bestätigt, ein gelandeter Schlaf widerlegt.
- *Schlaf stoppt es nicht* (`IsUnstoppable`): übernommen gilt die Aktion als stoppbar, unter denselben Bedingungen.
- *Pyretisch-Wirken:* hält weiter Zauber zurück, bis die laufende Revision es widerlegt (Abschnitt
  „Stufe 4: Sperren nach Regel 6“, 4c). Ein falsch gelöschter Eintrag kostet ein Leben: Am 26.10.2026 traf ihn Heißes
  Herz (#43322) und legte Pyretisch; RSR hatte 0,8 s vor der Landung einen Zauber begonnen, und der Zauber unter
  Pyretisch tötete ihn mit rund 1,03 Mio. Schaden (A427).

**7. Absicherung: jeder Fehler endet im schützenden Zustand.**

| Fehler | Zustand danach |
|---|---|
| Spielversion nicht lesbar (Feld verschoben, Client nicht bereit) | Kein Eintrag gilt einsparend als bestätigt; keine laufende Schicht wird verschoben, Messungen gehen in die übernommene – sie schützen und bestätigen nichts; Zeile im Protokoll und im Speicherstand; Versuch bei jeder Messung |
| Spielversion nicht lesbar, Schlafsperre (Stufe 4, 4b) | Die übernommene Sperre hält, kein Versuch – die eine Ausnahme vom schützenden Zustand: Der Versuch je Spielversion, mit dem seine Vorgabe „wo Schlaf nicht wirkt, soll er nicht immer wieder versucht werden" gewahrt bleibt (Stufe 4b), lässt sich ohne Version nicht zählen; ein Versuch bei jeder Messung wäre ein Versuch je Kampf. Vor dem Login (A475) fällt kein Schlaf; hat ein Patch das Feld verschoben, bleibt der Versuch aus, bis RSR gegen die neuen Strukturen gebaut ist |
| Inhalt ohne Synchronisationsstufe im Blatt (offene Welt) | abgelegt wird nur, wenn der Spieler nicht über der Stufe des Wirkenden steht; Stufe des Spielers und Blatt sind sonst immer lesbar |
| Datei unlesbar | letzte rückgelesene Sicherung (`.bak`, geschrieben nach jedem bestätigten Speichern); erst wenn auch sie fehlt, leer – „nichts gelernt": bei Fläche und Tankbuster schützend, bei Pyretisch-Wirken, Serien, DoT und Markertreffern ohne den gelernten Schutz, den dann allein die Sicherung hält; die unlesbare bleibt als `.corrupt`. Fehlt die Datei, gilt das: Er hat sie gelöscht, und die Sicherung bringt sie nicht zurück. Ist die Datei nicht zu öffnen oder nicht beiseitezulegen, bleibt sie, wie sie ist, und der Speicher wird in dieser Sitzung nicht geschrieben (Abschnitt „Die Werte und ihr Schutz“, Zeile „Datei beim Start vorhanden, aber nicht zu öffnen“) |
| Erster Start mit dem neuen Format | neues Format in neuer Datei; die alte schreibt RSR auf dem bisherigen Weg weiter, als Höchstwert aller gültigen Messungen; das neue Format wird beim ersten Speichern zurückgelesen; misslingt es, bleibt die alte vollständig |
| Ältere RSR-Fassung nach der neuen | liest die alte Datei mit allem Gelernten; was sie dazulernt, übernimmt die neue beim nächsten Start nur als übernommene Schicht, also nur schützend |
| Ungültiger Wert | Quarantäne: bleibt in der Datei, wird nicht gelesen, wird gezählt. Ungültig ist je Speicher, was er nicht ablegen kann: NaN, unendlich, negativ; in der Flächentabelle dazu über der ganzen Gesundheit (A298). Die Tankbuster-Tabelle behält Werte über der ganzen Gesundheit – dort sind sie die gesuchte Auskunft, und Beispiel 1 lebt von ihnen |
| Speichern verlöre einen Eintrag, eine Schicht, eine Messung oder senkte einen Wert ohne Senkung nach Regel 5 oder 5b | nicht gespeichert, „SAVE INVARIANT" im Speicherstand und im Protokoll, der Speicher bleibt im Gedächtnis |
| Absturz beim Schreiben, zwei Schreiber | temporäre Datei, Sperre je Speicher, Rücklesen |

**8. Härtung innerhalb einer Version: keine Messung über der Stufe des Inhalts – gebaut (A452).** Eine solche Messung
zeigt weniger als der Treffer, um den es geht, und bewertete eine noch unbewertete Aktion: Im nächsten synchronisierten
Lauf spart die Größenregel die Minderung oder der Plan das Bündel. Gerechnet bei der Hälfte der Landungen ohne
Synchronisation, ein Drittel kleiner (Annahme): 8,3 % falsch ausgelassener Schutz je Cast nach der ersten Messung einer
neuen Aktion, ohne Ablage 0 %. Entschieden nach seiner Spielweise: Nicht abgelegt wird sie, nicht nur einsparend
übergangen – ihr einziger Nutzen wäre ein Wert, den der erste synchronisierte Treffer ohnehin liefert, und eine
Kennzeichnung je Messung kostete Format. Gebaut unabhängig von der Revision, in jedem Speicher, der eine Größe
lernt – Fläche, Tankbuster, gezielte Treffer, Gesamtschaden der Serie, DoT – (Abschnitte „Die Tankbuster-Tabelle" und „Ohne Stufensynchronisation: nicht abgelegt“); ebenso eine Gruppe ohne
Beschränkung bei gleicher Stufe, erkannt an der Inhaltssuche (A466).

**9. Messmittel im Code.** Jeder Übergang – übernommen, bestätigt, gesenkt, Quarantäne, Versuch auf eine Sperre – eine
Zeile im `DefenseTrace.log`; die Kopfzeile zählt je Speicher die Zustände. Die Regel steuert sich selbst; sie wartet auf
keine Ablesung.

**10. Anzeige: ja; Bearbeiten: nein.** Im Listenfenster neben Upstreams Listen je Speicher eine Tabelle: Aktion im
Client-Namen, Wirkender, Gebiet (Abschnitt „Stufe 5: Anzeige (Regel 10)“, *Wirkender und Gebiet*), Wert
(Anteil der Maximalgesundheit, Treffer je Serie, Status, Schlafergebnis), Zustand mit Revision und Zahl der sauberen
Messungen, bei einem Tankbuster-Eintrag, den die Flächenliste übergeht, „jetzt Fläche". Suche und Kopieren wie Upstreams
Listen; gezeichnet nur die sichtbaren Zeilen (ImGui-Clipper), Blattnamen zwischengespeichert, kein Schreiben aus der
Oberfläche. Ergebnis seiner Prüffrage, ob Anzeige und Bearbeitung sinnvoll sind: Die Anzeige ja – er testet, und ohne
sie sieht er nicht, warum RSR eine Aktion mindert oder auslässt. Die Bearbeitung nein, seine Vorgabe A173 bleibt: Den
Anlass, für den er die Datei von Hand löscht – ein Patch –, deckt die Revision selbst. Entfernen nähme bei Pyretisch,
Serie und DoT Schutz weg, ein zu niedrig eingetippter Flächen- oder Tankbusterwert ebenso, ohne dass eine Beobachtung
ihn widerlegt hätte; ein Knopf „erneut prüfen" fügte nur Schutz hinzu, hat aber keinen Fall, den die Revision nicht
schon abdeckt, und wäre eine Funktion ohne Bedarf.

**11. Prüfmittel.** Die Modelle (`learned_revision_model.py`, `learned_store_model.py`, `learned_oldfile_model.py`)
laufen in der CI, wenn sie sich ändern. Welche Stellen die Tabellen lesen und dass jeder sparende Leser „bestätigt"
fragt, hält `check_learned_readers.py` (Abschnitt „Stufe 2: Regel 4 für Fläche und Tankbuster“, „Prüfmittel“). Die
Invarianten aus Regel 7 prüft der Code bei jedem Speichern.

**12. Bauabfolge, jede Stufe rückbaubar.** (0) Die drei Defekte aus seinen Prüffällen – ungelisteter Tankbuster,
Aufnahme unter Unverwundbarkeit, Messung ohne Synchronisation –: unabhängig von der Revision, gebaut (A452). (1) Format,
Übernahme der alten Dateien, Sicherung, Quarantäne, Invarianten – ohne Verhaltensänderung, die alte Datei bleibt; gebaut
(A456, Abschnitt „Stufe 1: Speicher, Übernahme, Sicherung“). (2) Regel 4 für Fläche und Tankbuster – gebaut (A481,
Abschnitt „Stufe 2: Regel 4 für Fläche und Tankbuster“). (3) Regeln 5 und 5b – gebaut (A492, Abschnitt
„Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“). (4) Sperren nach Regel 6 – gebaut (A493, A494,
Abschnitt „Stufe 4: Sperren nach Regel 6“). (5) Anzeige – gebaut (A496, Wirkender und Gebiet je Aktion A1350, Abschnitt
„Stufe 5: Anzeige (Regel 10)“). (6) Senken der nur schützend gelesenen Speicher – gebaut (A1047, Abschnitt
„Stufe 6: Senken der nur schützend gelesenen Speicher“). (7) Gelernte Listen außerhalb der Schadenstabellen – gebaut
(A1050, Abschnitt „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“). Rückbau einer Stufe: ihr Messverfahren
zurück; die Werte bleiben in beiden Dateien.

### Stufe 1: Speicher, Übernahme, Sicherung

**Im Kampf ändert Stufe 1 an den gelesenen Werten nichts:** Jeder Leser bekommt den Höchstwert aller gültigen Messungen,
wie ohne Schichten. Sie legt jede Messung unter ihrer Spielversion ab, sodass nach dem nächsten Patch feststeht, was die
neue Version schon bestätigt hat – die Grundlage von Stufe 2 –, und sie prüft den Speicherweg, bevor eine Abwehr von ihm
abhängt. Die Sicherung wirkt im Kampf: Ohne sie startete eine unlesbare Datei leer, und jede Aktion gälte in dieser
Sitzung als unbewertet – Minderung auf jede Fläche, kein Tankbuster gemessen, Schlafwissen weg; mit ihr gilt der letzte
gespeicherte Stand.

**Umfang.** Schichten bekommen die Speicher, deren Werte die Stufen 2 und 3 einsparend lesen: die Flächentabelle
(`HostileCastingAreaPotential`), die Tankbuster-Tabelle (`TankbusterPotential`) und die Tabelle der gezielten Treffer
auf Nicht-Tanks (`AimedHitPotential`, A540). Die Sperrspeicher (Schlaf, Pyretisch, Marker ohne Treffer) bekommen statt
Schichten mit Stufe 4 einen Nebenspeicher mit der Spielversion je Sperre, weil erst Regel 6 festlegt, was dort eine
Beobachtung ist (Abschnitt „Stufe 4: Sperren nach Regel 6“); die nur schützend gelesenen mit der Regel, die sie senkt:
Serie, Pause der Serie und Dauer der Flächenserie mit Stufe 6 (A1047), der Markertreffer den gleichbleibenden Abfall am
Eintrag (A1048), der DoT eine neue laufende Messreihe mit der ersten Messung einer neuen Version (A1043; Konzept 08,
„Aufbau von H1 mit Lernen“, Punkt „Spielversion“), weil dort ein zu niedriger Wert nur den Vorlauf vor dem ersten Tick
kostet. Dass ein Speicher seine Schichten mit einer späteren Stufe bekommt, kostet kein Leben: Er übernimmt seine Werte
dann als übernommen, und übernommen ist der schützende Zustand; der Preis ist eine Bestätigung je Eintrag mehr. Die
Sicherung bekommen alle gelernten Speicher mit dem Speicherweg `LearnedFile`; die Marker- und Sperrspeicher
(`LocalFile`) mit Stufe 4. `AreaPotentialUnmitigated` bleibt ohne Schichten: Es sagt, wie ein Wert gemessen wurde,
nicht, was das Spiel tut, und ein Patch ändert daran nichts.

**Dateien.** Je Speicher mit Schichten eine neue Datei `<Name>.rev.json`. Die alte `<Name>.json` schreibt RSR auf ihrem
eigenen Weg weiter: als Höchstwert aller gültigen Messungen, zusammengeführt mit ihrem Inhalt, zurückgelesen. Eine
ältere RSR-Fassung findet darin alles Gelernte; fallen die neue Datei und ihre Sicherung aus, ist die alte der zweite
Bestand. Ihr Schreibweg nimmt nur Höheres auf, ein Fehler im neuen Weg kann sie also heben, nicht senken. Zurücksetzen
von Hand heißt deshalb: beide Dateien des Speichers löschen; eine allein stellt die andere wieder her.

**Format.** Je Eintrag unter seiner Id die Plätze laufende Schicht (`Current`), übernommene Schicht (`Inherited`),
widerlegter Wert und Quarantäne (`Quarantined`); ein fehlender Platz ist leer. Die Datei trägt Format 2, das den
widerlegten Platz einschließt (Abschnitt „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“, Punkt *Format
2*). Jede Schicht: `Game` (Spielversion), `Method` (Messverfahren), `Value` (der Wert in der Form der alten Datei),
`Count` (Messungen), `Clean` (saubere Messungen), `Low` und `High` (niedrigste und höchste saubere, bedeutsam erst ab
einer sauberen), `OldFile` (der Wert stammt aus der alten Datei und sinkt nur nach dem gleichbleibenden Abfall, Absatz
„Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“; jede Vereinigung von Schichten trägt es
weiter). Die Plätze späterer Stufen kommen als zusätzliche Felder (Regel 2); `Format` steigt nur, wenn eine Datei mit
dem neuen Feld von einer älteren Fassung falsch gelesen würde.

**Revision.** Spielversion: der Text aus `GameVersionString` und den Erweiterungen aus `ExVersions` (Heavensward bis
Dawntrail und folgende), verbunden; lesbar nur, wenn der Hauptteil aus Ziffern und Punkten besteht. Das schließt ein
Feld aus, das nach einer Verschiebung Fremdes liest – es hielte sonst jeden Patch für keinen. Ein Platz der
Erweiterungen, der keine Version hält, bleibt außen vor: Der Hauptteil zeigt einen Patch auch allein, und ein
ungenutzter Platz darf die Version nicht auf Dauer unlesbar machen. Lädt RSR mit dem Spiel, ist sie noch nicht lesbar; jede Messung, jede
Abfrage und die Kopfzeile der Spur lesen sie dann nach (A1552).
Messverfahren je Speicher: 1 ab Stufe 1; für die vier Schadenstabellen (Fläche, Tankbuster, gezielte Treffer,
Gesamtschaden der Trefferserie) 2, seit der geschluckte Teil mitzählt (A1281), und 3, seit die Barriere erst nach ihrem Fallen gelesen
wird (A1551). Werte der alten Datei tragen die Revision „unbekannt" (leere Spielversion,
Verfahren 0).

**Messung: jede, nicht nur eine Erhöhung.** Jeder Schreiber meldet
jede Messung, die er ablegen würde, mit ihrem Wert und ob sie sauber ist; Höchstwert und Zählung führt der Speicher.
Ohne das bliebe nach einem Patch jede unveränderte Aktion übernommen, bis ein Treffer ihren alten Höchstwert überböte.
- *Fläche:* jede Landung, die einen Anteil über 0 misst, und die Bewertung 0 einer Aktion ohne Wert (A366) – dieselben
  Bedingungen wie für die alte Datei, ohne „nur höher". Sauber: der Wirkende ohne Schadensplus und der Wert eines
  Mitglieds ohne Verwundbarkeit; die Minderung, die `MitigationFactor` herausrechnet, kennt beide nicht. Trägt ein
  getroffenes Mitglied eine Verwundbarkeit, hebt der höchste Wert die Zahl unsauber, und der höchste Wert der Übrigen
  geht als eigene saubere Messung ein, wenn unter ihnen ein Nicht-Tank ist (ein Tank nimmt vom selben Treffer einen
  kleineren Anteil). *Im Kampf:* Ein einziges Mitglied, das eine Mechanik verfehlt hat, machte sonst jede Landung der
  nächsten Minute unsauber: „Explosion“ (#42286) hatte nach drei, „Ersticken des Fleisches“ (#48882) nach sieben Messungen
  keine saubere. Ohne saubere Messung – am 24.12.2026 bei 15 der 44 gemessenen Aktionen, aus diesem und den anderen
  Gründen – gilt ein Wert als unbestätigt: RSR gibt dem Angriff die Minderung, auch wo er klein ist, und ein zu hoher
  Altwert sinkt nicht. *Verworfen:* den Treffer auf den
  Verwundbaren gar nicht aufzunehmen – der Höchstwert schützt auch ihn, und er fällt oft in Mechaniken, die alle
  verwundbar machen; durch die Verwundbarkeit zu teilen – ihre Höhe kennt RSR nicht. Eine
  Verwundbarkeit, die erst der Treffer legt, macht die Messung unsauber, wo sie beim Eintreffen schon steht – das zählt
  eine saubere zu wenig: In der laufenden Schicht hemmt das Regel 5, nach dem nächsten Versionssprung in der
  übernommenen lockert es sie (eine Widerlegung braucht dann eine saubere Messung weniger); tritt es bei einer Aktion in
  jeder Version gleich auf, heben sich beide auf. Die Bewertung 0 einer schadenlosen Aktion ist eine saubere Messung von
  0 – anders als ein Tankbuster-Treffer, den eine Unverwundbarkeit aufhielt („Null zählt nicht") –, und sie kommt nur
  als erste: Folgt ihr doch Schaden, weitet sie die Streuung und hemmt die Senkung. Einheit ist die Landung; bei einer
  Serie (A349) heben ihre laufenden Summen den Wert sofort, unsauber, und ihr Endstand geht als eine saubere Messung ein,
  wenn sie endet (A1401, „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“, Lagen, *Flächenserien*).
- *Tankbuster:* jede abgelegte Serie (A454) mit ihrer Summe, ihrer Dauer und „nur als Wirken auf das Ziel". Sauber, wenn
  sie nicht unter einer Verwundbarkeit lag, kein Treffer geblockt oder pariert war und weder Tod noch Kampfende sie abschnitt; eine unter Schadensplus wird gar nicht abgelegt. `Low` und `High` aus der
  Summe.

**Übergang.** Trägt die laufende Schicht eines Eintrags eine andere Revision als die laufende, wird sie in die
übernommene eingerechnet: der höhere Wert nach der Höchstwertregel des Speichers, die Zahl aller Messungen addiert (an ihr
erkennt das Speichern einen Verlust); die Zahl der sauberen, `Low` und `High` nach Regel 2, dazu der angefangene
Beleg in `Begun`, dessen Messungen die übernommene Schicht schon zählt. Die übernommene trägt danach die jüngere Revision. Beim Laden für jeden Eintrag, sonst bei
jeder Berührung und vor jedem Speichern. Ein Versionssprung ohne Messung dazwischen ändert die übernommene Schicht nicht.

**Spielversion nicht lesbar.** Was dann gilt, legt Regel 7 fest (Zeile „Spielversion nicht lesbar"): kein Übergang, jede
Messung in die übernommene Schicht, erneut gelesen bei jeder Messung; wird die Version lesbar, gilt von da an der
Übergang. Die übernommene Schicht, weil sie sofort schützt, nichts bestätigt und keine laufende Schicht beiseiteschiebt,
die vielleicht doch zur laufenden Version gehört.

**Übernahme der alten Datei.** Beim Laden geht jeder Eintrag der alten Datei, der dem Bestand etwas hinzufügt – kein
Platz kennt ihn, oder sein Wert hebt das Höhere aus allen Plätzen –, in die übernommene Schicht, als eine saubere
Messung ohne Streuung (`Low` = `High` = Wert, Regel 5). Beim ersten Start sind das alle; danach nur, was eine ältere
Fassung dazwischen gelernt hat. Der eigene Schreibweg fügt der alten Datei nichts hinzu, was der Bestand nicht kennt –
die Übernahme wiederholt sich also nicht und zählt nichts doppelt.

**Quarantäne.** Was ungültig ist, legt Regel 7 fest (Zeile „Ungültiger Wert"); in der Tankbuster-Tabelle gilt die Grenze
für jede Zahl des Werts. Ein ungültiger Wert – aus einer Datei oder einer Messung – geht auf den Platz `Quarantined`
(letzter Wert, Zählung), wird nicht gelesen und in der Kopfzeile gezählt. Die alte Datei lässt ihn aus (A298).

**Was die Leser sehen.** Die Tabellen der Leser sind die einzige Leseschnittstelle; ihr Wert je Eintrag ist das Höhere
aus laufender und übernommener Schicht, nach einer Senkung aus der laufenden und dem angefangenen Beleg (Regeln 2 und 4), also der Höchstwert aller gültigen,
nicht widerlegten Messungen. Kein Schreiber schreibt sie selbst: Jeder meldet seine Messung dem Speicher, und der setzt
den Wert. Zwei Quellen, die auseinanderlaufen können, gibt es damit nicht; ein Prüfskript hält in der CI fest, dass
keine Stelle außerhalb des Speichers in die beiden Tabellen schreibt, und ein Tankbuster-Wert lässt sich nach seinem
Anlegen nicht mehr ändern – die Schichten, ihre Sicherung und die Tabelle teilen ihn.

**Speichern.** Nur nach vollendetem Laden, zusammengeführt mit der Datei, über eine temporäre Datei, zurückgelesen,
einer zur Zeit. Zusammengeführt wird nach dem Übergang beider Seiten, je Platz: gleiche Revision – der höhere Wert, je
Zählung die höhere, denn beide Seiten stammen aus derselben Geschichte, und eine Summe zählte doppelt; verschiedene
Revision in der übernommenen Schicht – Werte nach der Höchstwertregel, Zählungen addiert, denn eine Zählung zu viel in
der übernommenen hemmt Regel 5 nur, eine zu wenig lockerte sie. Danach die Invarianten gegen die Datei vor dem
Schreiben: Kein Eintrag fehlt, kein belegter Platz ist leer, das Höhere aus allen Plätzen sinkt nicht, die Summe der
Zählungen sinkt nicht. Verletzt eine davon, wird nicht geschrieben (Regel 7). Nach einem Schreiben, dessen Rücklesen
dieselbe Zahl Einträge ergab, eine Kopie als `<Datei>.bak`.

**Laden.** Welche Datei gilt – die lesbare, sonst nach `.corrupt` die Sicherung `.bak`, bei fehlender Datei keine –,
legt Regel 7 fest (Zeile „Datei unlesbar"). Danach die Übernahme der alten Datei, der Übergang, die Quarantäne, zuletzt
die Tabellen für die Leser. Für die alten Dateien aller `LearnedFile`-Speicher gilt dieselbe Regel für `.corrupt` und
`.bak`.

**Protokoll.** Die Kopfzeile des `DefenseTrace.log` nennt je Speicher mit Schichten – Fläche, Tankbuster, gezielte Treffer, Serien, Crucible – die Spielversion, die Einträge mit
laufender Schicht, die nur übernommenen, die in Quarantäne und den Ausgang des Ladens samt Übergängen. Eine Zeile je
Eintrag, wenn er bestätigt wird (die erste saubere Messung der laufenden Revision bei vorhandener übernommener Schicht)
und wenn ein Wert in Quarantäne geht; der Übergang beim Laden als Anzahl in der Kopfzeile, nicht je Eintrag – nach einem
Patch wären es Hunderte Zeilen.

**Rückbau.** Die neue Datei wird nicht mehr gelesen und nicht mehr geschrieben; die alte ist vollständig, weil sie
durchgehend geschrieben wurde.

**Prüfmittel.** `learned_store_model.py` spielt zufällige Folgen von Messungen, Speichern, Laden, Versionssprüngen,
unlesbaren Versionen und Dateien, beim Laden von einem anderen Programm gehaltenen Dateien, gelöschten Dateien und
Läufen einer älteren Fassung und hält: Der gelesene Wert ist der Höchstwert aller gültigen Messungen (keine
Verhaltensänderung); keine Messung geht verloren oder zählt doppelt; die laufende Schicht enthält genau die Messungen
der laufenden Revision; ein gelöschter Speicher bleibt gelöscht; ein ungültiger Wert wird nie gelesen. Sein Selbsttest
baut die Fehler ein, gegen die die Regeln gebaut sind, und jeder wird erkannt. Nicht gedeckt ist eine alte Datei, die
zuletzt eine ältere Fassung schrieb: Sie legt keine Sicherung an, und was nur sie hielt, geht mit ihr verloren. Den Code
selbst spielt `revision_harness/run.sh` außerhalb des Spiels durch dieselben Läufe, samt einem JSON-Rundlauf des
Tankbuster-Formats, einer beim Laden gehaltenen Revisionsdatei (gelesen aus der Sicherung, in dieser Sitzung nicht
überschrieben; Dateileser und Prüfung nimmt es aus dem Code des Plugins, nicht als Kopie) und eingebauten Fehlern als
Selbsttest; die Sperr- und Markerdateien und die mitgelieferten Listen laufen dort nicht, für sie ist derselbe Weg nur
am Quelltext belegt; nicht in der CI, deren Prüfrechner weder .NET noch Dalamud hat.

**Im Spiel belegt** (sein Upload vom 01.11.2026, Builds d8451be59 und 124fdcb17, A475): Die Spielversion ist lesbar,
sobald er eingeloggt ist; in den Kopfzeilen von Sitzungen, die vor dem Login laden, steht „NOT READABLE", und Messungen
danach tragen die Version doch (zwölf Flächen- und vier Tankbuster-Einträge mit laufender Schicht). Die alte Datei
gleicht in jedem Eintrag dem Höheren aus beiden Schichten, die Sicherungen gleichen ihren Dateien, keine Invariante
schlug an, nichts ging in Quarantäne.

**Was dagegen spricht.**
- *„Eine Stufe ohne Wirkung im Kampf ist Vorratsarbeit."* Nein: Ohne sie hätte Stufe 2 beim ersten Patch nach ihrem
  Einbau keine bestätigten Einträge, und jeder Eintrag zöge noch einmal Schutz, den die Version schon bestätigt hatte;
  die Sicherung wirkt sofort; und der Speicherweg läuft in seinem Spiel, bevor eine Abwehr von ihm abhängt. Bleibt: mehr
  Schreiben – jede gemessene Landung und jede abgelegte Serie speichert beide Dateien, nicht nur eine Erhöhung; bei
  seinen 220 Flächeneinträgen (Stand 25.10.2026) ist die neue Datei mit beiden Schichten je Eintrag rund 124 KB groß,
  geschrieben auf einem Hilfsthread. Seltener zu speichern wäre billiger, verlöre aber bei einem Absturz die Zählungen
  des Kampfes, und Abstürze hatte er allein am 29.10.2026 fünf (A455).
- *„Zwei Dateien je Speicher verdoppeln die Fehlerstellen."* Die alte läuft über den unveränderten Weg und kann nur
  steigen. Die neue prüfen Invarianten bei jedem Speichern und das Modell. Bleibt: Er setzt einen Speicher nur zurück,
  wenn er beide Dateien löscht.
- *„Eine Serie misst Teilsummen."* Sie heben nur; sauber zählt ihr Endstand (Stufe 3, Lagen, *Flächenserien*).
- *„Zwei Spielclients mit demselben Konfigurationsordner zählen gegeneinander."* Die Zusammenführung nimmt je Zählung
  die höhere, eine Zählung des anderen Clients kann so fehlen: in der laufenden Schicht hemmt das die Senkung, in der
  übernommenen lockert es sie um wenige Messungen. Von hier nicht zu unterscheiden; selten.

**Verworfen.**
- *Das alte Format an Ort und Stelle erweitern:* Eine ältere Fassung läse es nicht, legte die Datei als `.corrupt` ab
  und begänne leer.
- *Die alte Datei nach der Übernahme nicht mehr schreiben:* Eine ältere Fassung verlöre alles seither Gelernte, und ohne
  die neue Datei bliebe nur der Stand vor Stufe 1.
- *Je Eintrag nur eine Versionsmarke statt zweier Schichten:* Der laufende Wert ließe sich nicht vom übernommenen
  trennen; Regel 5 hätte nichts zu vergleichen.
- *Alle Speicher in Stufe 1:* Für Zähler (Schlafausgänge, DoT-Ticks) und Speicher, deren letzte Beobachtung gilt
  (Marker), legt erst die Regel, die ihre Schichten liest, fest, was eine Messung ist; vorher gebaut, legte sie eine
  Bedeutung fest, die Regel 6 noch nicht entschieden hat.
- *Bei unlesbarer Version eine eigene Revision „unbekannt":* Sie schöbe jede laufende Schicht in die übernommene, auch
  wo nur das Feld beim Laden noch leer war, und kein späteres Lesen holte das zurück.
- *Die Sicherung auch bei fehlender Datei laden:* Sie höbe sein Löschen von Hand auf.

**Gegenhypothesen.** *Kein Defekt:* Ohne Revision gilt nach einem Patch jeder alte Wert in beide Richtungen, die
Lage, die er mit „alte daten dauerhaft unwidersprochen" ausschließt. *Option falsch:* geprüft an den Verworfenen;
keine liefert dieselben Daten mit weniger Risiko für den Bestand. *Ausgeliefert, und nichts ändert sich – warum?* So
gewollt im Kampf. Was nicht wirken könnte: Bleibt die Spielversion unlesbar, landet jede Messung in der übernommenen
Schicht, und Stufe 2 bestätigte nie etwas – schützend, und in der Kopfzeile sichtbar.

### Stufe 2: Regel 4 für Fläche und Tankbuster

**Im Kampf.** Ein Wert, den die laufende Spielversion noch nicht sauber gemessen hat, spart keinen Schutz mehr: Eine
kleine Fläche wird gemindert wie eine unbewertete, ein kleiner Tankbuster hält die übrige Abwehr nicht zurück, und
Mitspieler helfen dem Tank wie bei einem ungemessenen. Schützend gilt jeder Wert weiter: ein großer gelernter Raidwide,
ein tödlicher Tankbuster, eine lange Serie. Mit der ersten sauberen Messung der laufenden Version spart er wieder. Seine
Entscheidung (A451, „asymmetrisch, wie empfohlen"); die Rechnung dazu: „Patch hebt 18 → 30 %" sinkt von 8,3 % falsch
ausgelassenem Schutz je Cast auf 0 % (`learned_revision_model.py`, Tabelle unter Regel 5b).

**Bestätigt** heißt: Die laufende Schicht des Eintrags trägt die laufende Spielversion und das laufende Messverfahren und
hat mindestens eine saubere Messung. Ist die Spielversion nicht lesbar, ist nichts bestätigt; gelesen wird sie beim Fragen
erneut, solange sie fehlt. Ein Eintrag ohne laufende Schicht – nur aus der alten Datei oder aus einer früheren Version –
ist übernommen.

**Die Leser, je nach Richtung** (alle Stellen, die eine der Tabellen lesen, A481; die Tabelle gezielter Treffer auf
Nicht-Tanks: A540):

| Leser | Richtung | übernommen, unbestätigt |
|---|---|---|
| `DataCenter.AreaCastIsWorthMitigating` (Größenregel, „Skip mitigation for small area casts") | spart | wie unbewertet: gemindert |
| `DataCenter.BmrRaidwideIsSmallListedCast` (gehaltener BossModReborn-Raidwide: Flächenabwehr und proaktive Erneuerung) | spart | nicht klein: nicht gehalten |
| Rückhalt beim Tankbuster-Plan (`HoldDefenceForTankbuster`, „Spend only the mitigation a measured tankbuster needs") | spart | nichts neben dem Plan gehalten |
| `TankbusterHelp.MeasuredHitCallsForNoHelp` (Hilfe für den Tank bleibt aus) | spart | Hilfe wie bei einem ungemessenen |
| großer unterbrechbarer Cast, große Fläche (`AnnouncedShareOf` gegen die Größe einer großen Barriere) | schützt | gilt |
| angekündigter Anteil: Vorausheilung, Halt für den Treffer, wen er tötet (`AnnouncedAreaShare`) | schützt | gilt |
| Tankbuster-Plan: Bündel, Unverwundbarkeit, „alles" (`TankbusterTable.PredictedShare`) | schützt | gilt |
| Tankwechsel (`TankSwapWatch`), bekannter Tankbuster (`IsLearned`), Seriendauern | schützt | gilt |
| letzter Ausweg (`DataCenter.LastResortDeficitNow`, A1778): Benediktion und ihre Gegenstücke bleiben aus, wo der gemessene Treffer das Mitglied über der Linie lässt | spart | wie ungemessen: die Vollheilung ist frei |
| gezielte Hilfe: wem von mehreren Zielen zuerst (`DataCenter.TankbusterReserve`, A1778) | spart bei dem, der nach hinten rückt | zählt mindestens wie ungemessen, als ganze Gesundheit |
| gedeckter Treffer, mehrere gezielte Treffer (`TankbusterHelp.TakesTankbusterCovered`, `AimedHitsOnSeveral`), Treffer nach Schadensart (`DataCenter.TryMeasuredHitOn`) und Rest einer Serie (`HitSeries.DamageLeft`) | spart | wie ungemessen |
| Abwehr gegen einen gezielten Treffer auf einen Nicht-Tank (`TankbusterHelp.AimedHitCallsForDefence`, A540) | spart, wo der Wert klein ist | lohnend: die Abwehr öffnet |
| Gefahr eines Gegners für die Zielwahl allein (`DataCenter.LearnedAreaShare`, `EnemyDanger`, A541) | ordnet: ein höherer Wert stellt den Wirker vor andere Gegner | gilt; Preis nach einem abschwächenden Patch: ein gefährlicherer Gegner fällt später, bis die Revision den Wert senkt |
| Anzeige im Listenfenster (`MainWindow_Learned`, Stufe 5) | zeigt nur | als übernommen benannt |

Ob ein Leser schützt oder spart, entscheidet, was er ohne Wert tut. Reagiert er ohne Wert gar nicht, ist er mit einem
kleinen übernommenen Wert nie weniger schützend als ohne ihn und darf ihn lesen. Reagiert er ohne Wert voll, wie der letzte
Ausweg, spart ihm jeder kleine Wert Schutz, auch wenn seine Aufgabe die Rettung ist; er fragt „bestätigt“. Nach einem Patch,
der den Treffer verstärkt, bliebe sonst einem tief stehenden Mitglied beim ersten Cast die Vollheilung aus, die es bei einem
ungemessenen Treffer bekäme. Preis: Steht ein Mitglied tief, geht Benediktion bis zur ersten sauberen Landung je Aktion und
Spielversion auch vor einem Treffer hinaus, den es überlebt hätte.

**Messmittel.** Lässt ein sparender Leser einen Wert aus, weil er unbestätigt ist, schreibt er eine Zeile ins
`DefenseTrace.log`, einmal je Cast: Aktion, übernommener Wert, „not confirmed in this game version". Die Kopfzeile zählt
je Speicher die bestätigten Einträge neben den laufenden und den übernommenen.

**Prüfmittel** (Regel 11). `check_learned_readers.py` hält in der CI fest: Die Tabellen werden nur in den Dateien gelesen,
deren Leser im Abschnitt „Stufe 2: Regel 4 für Fläche und Tankbuster“ eingeordnet sind; jeder sparende Leser fragt „bestätigt". Ein neuer Leser in einer anderen Datei ist ein
Befund, bis er eingeordnet ist. Selbsttest gegen einen sparenden Leser ohne die Frage und einen Leser in einer neuen Datei.
Den Speicher spielt `revision_harness/run.sh` durch: Nach dem Laden in lesbarer Version ist ein Eintrag genau dann
bestätigt, wenn diese Version eine saubere Messung von ihm hat, und eine saubere Messung bestätigt sofort; ein Speicher,
der schon eine unsaubere Messung als Bestätigung nimmt, fällt im Selbsttest auf.

**Lagen.**
- *Nach dem Wechsel auf eine Fassung mit Stufe 2:* Bestätigt ist, was seit Stufe 1 in der laufenden Version sauber
  gemessen wurde; alles aus der alten Datei ist übernommen, bis es wieder landet. Das ist der Preis aus Stufe 1,
  „eine Bestätigung je Eintrag mehr".
- *Patch oder Hotfix:* Jeder Eintrag ist übernommen, bis er wieder landet; das Beispiel „Hotfix ohne Änderung"
  (Abschnitt „Seine Entscheidung: asymmetrisch“) kostet je kleinem Raidwide einmal eine Gruppenminderung.
- *Ohne Stufensynchronisation* wird nichts abgelegt (Regel 8), also auch nichts bestätigt: In übersynchronisiertem Inhalt
  bleibt ein übernommener Wert unbestätigt und spart nicht.
- *Unsaubere Landungen* (Schadensplus am Gegner, Verwundbarkeit) bestätigen nicht; ein Gegner, der stets mit Schadensplus
  wirkt, bleibt unbestätigt – schützend.
- *Spielversion nicht lesbar:* nichts bestätigt, alles schützt; die Kopfzeile sagt es.

**Preis.** Je Version und kleiner Aktion beim ersten Auftreten eine Abklingzeit mehr; beim Tank die alte Abwehr neben dem
Plan, und Hilfe eines Mitspielers, die sonst ausbliebe. Bewertet in seiner Entscheidung (A451): Der Preis ist sicher, aber
klein; der Schaden des wörtlichen Wegs selten, aber im Tankbuster-Fall tödlich.

**Verworfen.**
- *Bestätigt erst ab zwei sauberen Messungen:* verdoppelte den Preis und schützt nur gegen eine erste Messung, die zu klein
  ausfällt – das deckt Regel 5 mit Zahl und Streuung, nicht Regel 4.
- *Die schützenden Leser ebenfalls auf „bestätigt" stellen:* nähme einem übernommenen tödlichen Tankbuster die
  Unverwundbarkeit – gegen „schützend gilt immer das Höhere".

**Gegenhypothesen.** *Kein Defekt:* Ohne Stufe 2 spart nach einem Patch jeder alte Wert weiter, auch der eines verstärkten
Treffers; das schließt sein Auftrag aus. *Option falsch:* die Verworfenen. *Ausgeliefert, und nichts ändert sich –
warum?* Bleibt die Spielversion unlesbar, ist nichts bestätigt und nichts spart (schützend, sichtbar in der Kopfzeile);
landet eine Aktion nie sauber, spart sie nie – ebenfalls schützend.

### Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall

**Im Kampf.** Die laufende Version widerlegt die übernommene Schicht, sobald eine der Senkregeln hält (Abschnitt „Die
Regeln“, 5 und 5b). Ohne Senkung behielte ein Eintrag nach einem Patch, der seinen Treffer abschwächte, den alten Wert:
Er schützte weiter und spart, sobald bestätigt, mit dem Höheren aus beiden Schichten (Regel 4). Ein kleiner gewordener
Raidwide zöge jedes Mal eine Gruppenminderung, ein entschärfter Tankbuster weiter das große Bündel oder die
Unverwundbarkeit. Nach der Widerlegung gilt der neue Wert, schützend und sparend. Ein Treffer, der wieder härter landet, hebt ihn sofort
(Höchstwert).

**Die Regeln, wie gerechnet** (`learned_revision_model.py`, `learned_oldfile_model.py`). Die Regeln selbst – 5, 5b und
der gleichbleibende Abfall für Schichten aus der alten Datei – stehen im Abschnitt „Die Regeln“ („Für die Einträge aus
der alten Datei“). Gerechnet werden sie so: „Ein Schadenswurf" zwischen zwei Messungen ist das Verhältnis 1,05 / 0,95.
Die Streuung einer Schicht ist ihre höchste saubere Messung durch ihre niedrigste; bei weniger als zwei sauberen ist sie
1. „Um mehr als einen Wurf unter“ heißt: Der kleinere Wert, mit diesem Verhältnis malgenommen, liegt
noch unter dem größeren. Verglichen werden die Anteile der
Maximalgesundheit, beim Tankbuster der ungeminderte.
- Als Schicht aus der alten Datei gilt jede übernommene Schicht, die einen Wert der alten Datei enthält. Das Kennzeichen
  geht bei jedem Zusammenlegen mit. Beim ersten Laden mit Stufe 3 trägt es jede übernommene Schicht des Verfahrens 0
  oder ohne Spielversion; die zweite Art kann Messungen bei unlesbarer Version enthalten, die gezählt wären. Die
  strengere Regel ist die sichere Richtung.
- Geprüft wird nach jeder sauberen Messung der laufenden Version und beim Laden. Was vorher schon gemessen war, kann so
  beim ersten Start mit Stufe 3 senken.

**Wohin der widerlegte Wert geht** (Regel 2, der dritte Platz). Die übernommene Schicht geht als Ganzes auf den Platz
„widerlegt": nicht gelöscht, nicht mehr gelesen. Eine spätere Widerlegung kommt dazu.
- *Die alte Datei* hält weiter den Höchstwert aller gültigen Messungen. Geschrieben wird sie aus der Tabelle der Leser,
  angehoben auf alles, was der Eintrag kennt, den widerlegten Platz eingeschlossen. Ohne das schriebe RSR nach dem Verlust
  der alten Datei den gesenkten Wert, und fiele danach auch die Revisionsdatei samt Sicherung aus, wäre der alte Wert
  ganz verloren.
- *Beim Laden* übernimmt RSR den Wert der alten Datei nur, wenn er über allem liegt, was der Eintrag kennt, den
  widerlegten Platz eingeschlossen. Sonst brächte jeder Start den widerlegten Wert zurück.
- *Beim Speichern* geht eine übernommene Schicht der Datei, die dieselbe Geschichte trägt wie die widerlegte, in den
  widerlegten Platz, nicht zurück unter die gelesenen. Der widerlegte Platz der Datei und der des Speichers sind
  derselbe Platz, zweimal gesehen; er wächst nur, also zählt beim Zusammenlegen die höhere Zahl, nicht die Summe.
- *Invarianten* (Regel 7): Der angezeigte Wert darf nur fallen, wenn der widerlegte Platz den alten hält. Keine Messung
  geht verloren; der widerlegte Platz zählt mit.
- *Format 2:* Eine ältere RSR-Fassung ließe den widerlegten Platz beim Schreiben fallen; das Format hält sie davon ab. Sie
  lässt die Revisionsdatei, wie sie ist, und liest die alte Datei (Regel 7, „Ältere RSR-Fassung nach der neuen").

**Messmittel.** Jede Widerlegung schreibt eine Zeile ins `DefenseTrace.log`: Eintrag, Regel, alter Wert, saubere
Messungen der laufenden Version mit ihrer Spanne, der Wert danach. Die Kopfzeile zählt je Speicher die gesenkten
Einträge.

**Prüfmittel.** `revision_harness/run.sh` spielt das gegen den Code:
- Der angezeigte Wert ist der Höchstwert der nicht widerlegten Messungen.
- Keine Messung geht verloren, die widerlegten mitgezählt.
- Ein widerlegter Wert kommt nie aus der alten Datei zurück.
- Vier Mutanten zum widerlegten Platz muss der Selbsttest fangen: ein Laden, das den widerlegten Platz übersieht; eine
  Invariante, die ihn übersieht; ein Zusammenlegen, das ihn zurückholt; eine alte Datei, die nur schreibt, was die Leser
  sehen.
- Ein Eintrag wird in den Läufen von einem Patch abgeschwächt, damit Widerlegungen überhaupt vorkommen.

**Lagen.**
- *Kein Patch:* Ein unveränderter fester Treffer streut nur im Wurf und wird nie gesenkt. Ein unveränderter streuender
  (Stack) kann nach Regel 5 sinken. Gerechnet sind das 1,5 % falsch ausgelassener Schutz je Cast statt 2,2 % ohne die
  Revision (Tabelle unter Regel 5b); der nächste harte Treffer hebt ihn wieder.
- *Patch schwächt:* fester Treffer nach einer Landung (5b; zwei, wenn die alte Schicht nur eine
  saubere Messung hat) oder drei (alte Datei); streuender nach so vielen sauberen
  Messungen wie die alten (5); einer aus der alten Datei, der streut, nie in dieser Version („Preis“).
- *Unlesbare Spielversion:* Keine Messung kommt in die laufende Schicht, also senkt nichts.
- *Ohne Stufensynchronisation* wird nichts abgelegt (Regel 8), also senkt nichts.
- *Flächenserien* (A349, A1401): Eine Aktion, die schon als Serie bekannt ist (`AreaSeriesSpan`), legt jede laufende Summe
  als unsaubere Messung ab: Sie hebt den Wert sofort, zählt aber weder zur Streuung noch für eine Widerlegung. Endet die
  Serie, geht ihr Endstand als eine saubere Messung ein, wenn jede ihrer Landungen sauber war: die höchste Summe eines
  Mitglieds, das bei keiner ihrer Landungen verwundbar war. Sie endet, wenn seit ihrer
  letzten Landung mehr als ihre Wirkzeit vergangen ist oder derselbe anvisierbare Gegner sie neu wirkt; mit ihr endet die
  Messung ihrer Dauer (Stufe 6). So senken die Regeln 5, 5b und der gleichbleibende Abfall eine Serie wie
  einen einzelnen Treffer, auch eine aus der alten Datei.
  *Bedarf:* In seinen Tabellen vom 16.12.2026 stehen 522 Flächenaktionen, 46 davon als Serie; zehn der 46 tragen einen
  Wert aus der alten Datei. Mit Teilsummen als sauberen Messungen lag die Streuung solcher Einträge bei einem Vielfachen
  eines Wurfs (Beispiel: 4 % bis 84 %), und keine Senkregel griff je.
  *Verworfen:* ein neues Messverfahren mit der Serie als Einheit – jede Flächenzahl gälte bis zu ihrer nächsten Landung als
  unbestätigt, je kleinem Raidwide eine Gruppenminderung mehr; die Nullvariante – ein abgeschwächter Angriff behielte seinen
  alten Wert für immer.
  *Preis:* Eine bekannte Serie gilt in einer neuen Spielversion erst nach ihrem Ende als bestätigt, nicht schon nach ihrem
  ersten Treffer; bis dahin wird sie gemindert. Der erste Treffer einer noch unbekannten Serie ist eine saubere Messung und
  weitet die Streuung ihrer ersten Schicht. Bricht der Tod des Gegners eine Serie ab, ist ihr kleinerer Endstand unsauber: Er hebt, senkt aber
  nicht. Als saubere Messung widerlegte er nach Regel 5b allein einen festen Wert, und die nächste volle Serie träfe eine
  Gruppe ohne Minderung.
  *Falsifikation:* „Kein Defekt“ widerlegen die zehn Einträge. „Option falsch“: Ein zu früh beendeter Endstand senkte falsch;
  stirbt der Wirkende oder endet der Kampf in der Serie, zählt er deshalb nicht als sauber. Unerkannt bleibt eine Serie,
  die der Gegner lebend abbricht (Phasenwechsel ohne Tod): Sie kostet eine Serie mit zu wenig Minderung, ihre erste volle
  hebt den Wert wieder. „Ausgeliefert, und nichts ändert sich“: So ist es, bis ein Patch eine Serie abschwächt; vorher
  zeigt sich nur, dass eine saubere Messung je Serie dazukommt.

**Preis.** Der Preis der Senkregeln steht im Abschnitt „Die Regeln“: für Einträge der alten Datei unter
„Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“, Punkt *Preis*; für den Stack, dessen alte
Messungen zufällig fest aussahen, unter Regel 5b nach der Tabelle.

**Gegenhypothesen.**
- *Kein Defekt:* Ohne Stufe 3 bliebe ein abgeschwächter Treffer für immer beim alten Wert. Das schließt sein „alte daten
  [nicht] dauerhaft unwidersprochen" aus.
- *Option falsch:* Ein falsch gesenkter Wert steigt mit dem ersten härteren Treffer wieder (Preis:
  „Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“, Punkt *Preis*).
- *Ausgeliefert, und nichts ändert sich – warum?* Hat kein Patch einen Treffer abgeschwächt, gibt es nichts zu senken.
  Die streuenden Einträge der alten Datei senkt der gleichbleibende Abfall nie. Beides ist gewollt; die Kopfzeile zählt,
  was gesenkt wurde.

### Stufe 4: Sperren nach Regel 6

Regel 6 stellt die Sperren unter die Spielversion, in drei Teilstufen: 4a der Marker ohne Treffer (Lebensgefahr für den
Tank, wenn ein Patch den Marker zum Tankbuster macht), 4b die Schlafsperren (resistente Art, Schlafgrenze,
„Schlaf stoppt es nicht"), 4c das Pyretisch-Wirken. Ihre Speicher sind verschieden gebaut; gemeinsam ist ihnen ein
Nebenspeicher, der je Sperre die Spielversion der letzten entscheidenden Beobachtung hält. Die Schlaf- und
Pyretisch-Dateien werden beim Speichern mit dem Höchst- oder Mindestwert der Datei zusammengelegt, eine Sperre aus ihnen
lässt sich in ihnen also nicht lösen; „widerlegt" steht deshalb im Nebenspeicher. Eine Sperre ohne Eintrag dort stammt
aus der Zeit vor Stufe 4 und gilt als übernommen.

**4a – Marker ohne Treffer** (A493).
- *Im Kampf:* Ein Marker, dem in einer früheren Spielversion kein Treffer folgte, zählt nach einem Patch wieder als
  Tankbuster. Das gilt, bis er in der laufenden Version erneut ohne Treffer bleibt; erst dann ist er wieder gesperrt.
  Folgt ihm ein Treffer, verschwindet die Sperre. Gezählt wird ein Ausbleiben nur, wenn jeder Gegner, der beim Erscheinen
  lebte, am Ende noch steht, auch einer, den RSR gerade nicht angreifen darf: Stirbt er vor dem Hieb, sagt das Ausbleiben
  nichts über den Marker (A1870).
- *Woran:* Ein Nebenspeicher hält je gesperrtem Marker die Spielversion der letzten Beobachtung ohne Treffer
  (`TankbusterMarkerWithoutHitGame`). Ist die Spielversion nicht lesbar, gilt keine Sperre als laufend (Regel 7), und
  jeder Marker zählt.
- *Preis:* je Marker und Version einmal die Abwehr, die ein Tankbuster bekommt. Beim ersten Start mit 4a gilt das auch
  ohne Patch: Alle bisherigen Sperren sind übernommen.
- *Messmittel:* je Marker und Sitzung eine Zeile, wenn eine übernommene Sperre nicht greift; die Kopfzeile zählt
  laufende und übernommene Sperren.
- *Nullvariante* (die Sperre gilt für immer): Ein Marker, den ein Patch zum Tankbuster macht, bliebe ohne die Abwehr
  eines Tankbusters, bis die Datei gelöscht wird – Lebensgefahr für den Tank und der Fall „dauerhaft unwidersprochen“
  seines Auftrags.
- *Gegenhypothese – ausgeliefert, und nichts ändert sich:* Kommt kein Patch und hat er keine Sperren, ändert sich
  nichts. Das ist gewollt.

**4b – Schlafsperren** (A494).
- *Im Kampf:* Eine Gegnerart, die einen Schlaf in einer früheren Spielversion oder vor Stufe 4 abwies, bekommt in der
  laufenden einen Versuch: Ein Heiler oder Magier legt einmal einen Schlaf auf ein Wirken dieser Art, das zu stoppen
  lohnt (Konzept 08, „Ein gegnerisches Wirken stoppen"). Weist sie ihn ab, gilt die Sperre bis zum nächsten
  Versionssprung; landet er, ist sie widerlegt, und ihr Wirken wird von da an eingeschläfert wie das jeder Art ohne
  Sperre. Ebenso die Schlafgrenze (ein Schlaf über die gelernte Zahl hinaus) und eine Aktion, deren Wirken ein Schlaf
  nicht stoppte (ein Schlaf auf ihr Wirken).
- *Nur auf einem GCD, den keine Heilung braucht:* Kein Heilzauber ist fällig (Einzel- oder Flächenheilung), und niemand
  steht in Gefährdungsklasse 1. Für Heiler, Rotmagier (Vercure), Beschwörer (Physick) und Blaumagier, weil sie mit dem GCD heilen
  und der Schlaf in der GCD-Folge vor der Heilung steht; Schwarzmagier und Piktomant heilen nicht, für sie gilt dieselbe
  Bedingung, und ihr Versuch kommt dann später, die sichere Richtung. Sonst hält die übernommene Sperre, und das Protokoll nennt den Grund.
- *Seine Vorgabe* „wo Schlaf nicht wirkt, soll er nicht immer wieder versucht werden" (Konzept 08, „Gespeichertes
  Wissen") bleibt gewahrt: ein Versuch je Spielversion, nicht je Kampf oder Sitzung.
- *Ein Versuch je Sperre und Version*, verbraucht mit dem Druck des Schlafs, denn dann ist der GCD ausgegeben: Ein
  Schlaf, der ohne Antwort bleibt (der Gegner fällt, ist gerade unverwundbar, das Wirken endet vorher), verbraucht ihn
  auch. Ein Schlaf auf mehrere übernommene Sperren zugleich (Art und Aktion) verbraucht den Versuch jeder.
- *Was bestätigt, was widerlegt* – jede Beobachtung, nicht nur der Versuch:
  - Art: Abweisung beim ersten Schlaf im Kampf bestätigt. Ein gelandeter Schlaf, gleich von wem, widerlegt, auch in der
    laufenden Version.
  - Grenze: Abweisung nach Schlafen in diesem Kampf bestätigt; in einer Version gilt die kleinste Zahl. Ein Schlaf, der
    auf einem Gegner landet, der in diesem Kampf schon so oft eingeschläfert wurde, wie die Grenze sagt, widerlegt sie:
    Sie liegt höher. Bis zur nächsten Abweisung hat die Art dann keine eigene Grenze; die niedrigste der anderen Arten
    gilt für sie nur, wo sie über der widerlegten liegt, und ihr Zustand ist der ihrer Quelle.
  - Aktion: Ein Wirken, das trotz eines rechtzeitigen Schlafs ausgeht, bestätigt; eines, das ein Schlaf stoppt,
    widerlegt (gestoppt heißt stoppbar).
- *Woran:* Nebenspeicher `SleepLocks` mit je einer Liste für Arten, Grenzen und Aktionen: Spielversion und Ergebnis der
  letzten entscheidenden Beobachtung, bei der Art die Zahl der Abweisungen in der Datei zu diesem Zeitpunkt, bei der
  Grenze ihr Wert (widerlegt: die Zahl der Schlafe, nach denen einer landete), und die Spielversion des Versuchs. Zählt
  die Datei für eine widerlegte Art mehr Abweisungen als bei der Widerlegung – geschrieben von einem zweiten Client oder
  einer älteren RSR-Fassung –, gilt sie wieder als übernommen.
- *Spielversion nicht lesbar:* Eine übernommene Sperre hält; „ein Versuch je Version" ließe sich nicht halten. Das ist
  die Ausnahme von Regel 7, dort mit Grund; im Kampf ist die Version gelesen (A475).
- *Preis:* je Sperre und Version ein GCD auf einen Gegner, der wahrscheinlich noch abweist – Schaden, keine Heilung.
  Beim ersten Start mit 4b gilt das für alle bisherigen Sperren: in seinem Upload vom 02.11.2026 16 Arten, keine Grenze,
  keine Aktion. Eine Art, die nur in manchen Phasen abweist, wechselt zwischen widerlegt und bestätigt; jeder Wechsel
  kostet höchstens einen GCD.
- *Messmittel:* eine Zeile je Versuch (welche Sperren er prüft), je Bestätigung und je Widerlegung; der Grund, wenn eine
  übernommene Sperre hält; die Kopfzeile zählt je Sperrart, wie viele in dieser Version gelten und wie viele widerlegt
  sind.
- *Prüfmittel:* `revision_harness/run.sh` spielt die Zustandslogik (`LearnedLocks.cs`) gegen ein Orakel, das nur die
  Geschichte der Beobachtungen kennt: zufällige Folgen aus Abweisungen, Landungen, Versuchen, Versionssprüngen,
  unlesbaren Versionen und Speichern; mit Mutanten im Selbsttest.
- *Gegenhypothese – ausgeliefert, und nichts ändert sich:* Er trifft die gesperrten Arten selten wieder, und in vollen
  Pulls ist oft Heilung fällig; dann hält die Sperre. Das ist der sichere Zustand, und die Kopfzeile zeigt, wie viele
  Sperren laufen.
- *Verworfen:*
  - Alle Schlafsperren bei einem Versionssprung löschen: Jede Art bekäme ihren Versuch ohne die Bedingungen, also auch
    dann, wenn Heilung fällig ist.
  - Ein Versuch je Sitzung statt je Version: ein GCD je Art und Sitzung ohne neue Erkenntnis.
  - Die Datei selbst senken: Das Zusammenlegen mit der Datei holte den alten Wert beim nächsten Speichern zurück.

**4c – Pyretisch-Wirken** (A494).
- *Im Kampf:* Ein gelerntes Wirken hält weiter Zauber zurück, auch nach einem Patch. Landet es seit
  der letzten Version, die es mit dem Status sah, mindestens zweimal auf seinem Ziel, ohne ihn zu legen, und öfter, als es
  ihn in jener legte, hält es keine Zauber mehr zurück. Legt es ihn danach wieder, gilt es sofort wieder.
- *Was zählt:*
  - Mit dem Status: Die Landung legt einem Mitglied der Gruppe einen Status, der jede Aktion bestraft (der Lernweg,
    A439).
  - Ohne: Das Ziel des Wirkens, wie der Wirkbalken es zeigte, ist ein Mitglied, und die Landung desselben Wirkenden
    trifft es mit Schaden. Kein Mitglied bekommt einen solchen Status, das Ziel trug den gelernten nicht schon, und kein
    Eintrag der Landung auf dem Ziel zeigt Widerstand, Unverwundbarkeit oder einen Status ohne Wirkung. Nur das Ziel
    zählt, weil ein Wirken den Status auch nur seinem Ziel legen kann: Eine Landung ohne ihn auf einem anderen Mitglied
    sagt dann nichts.
  - Bei einem Wirken auf den Wirkenden selbst – einer Fläche um ihn, wie Absolutes Feuga (Blattradius 70 Yalm) – steht
    jedes Mitglied, das die Landung mit Schaden trifft, für das Ziel: Bekommt es keiner von ihnen, zählt sie als Landung
    ohne. Sonst hielte eines der beiden gelernten Wirken nach jedem Patch für immer Zauber zurück. Zielt ein Wirken auf
    jemanden außerhalb der Gruppe, zählt es nicht.
  - Bekommt irgendein Getroffener den Status, auch einer außerhalb der Gruppe (Allianz, Kreszentia, offene Welt), ist die
    Landung keine ohne: Die Aktion legt ihn noch.
  - Früher gesehen: die Landungen mit Status in der jüngsten Version, die es mit ihm sah. Die Landungen ohne zählen über
    die Versionen danach weiter; die aus einer Version, die es auch mit ihm sah, zählen nicht, weil sie dort zum
    unveränderten Wirken gehören. Beides je Version neu zu beginnen und das Frühere zu summieren ließe die
    nötige Zahl mit jedem Hotfix wachsen, und bei einer oder zwei Landungen zwischen zwei Hotfixes fiele ein Eintrag nie. Für ein Wirken von vor Stufe 4, dessen Zahl nicht
    geführt wurde, eine.
- *Woran:* Nebenspeicher `ActionPenaltySightings` je Aktion: Spielversion, Landungen mit Status in ihr, Landungen ohne
  seit der jüngsten Version mit ihm, die mit Status in jener, widerlegt. Ohne lesbare Spielversion zählt nichts, also widerlegt nichts; eine Landung mit Status
  hebt eine Widerlegung auch dann auf.
- *Restrisiko:* Legt ein Wirken den Status nur unter einer Bedingung, die seine Landung nicht zeigt (etwa nur, wer in
  etwas steht), sehen zwei Landungen ohne ihn wie eine Änderung aus, und die nächste mit ihm trifft einen laufenden
  Zauber: Pyretisch bestraft ihn, wie am 26.10.2026, als Heißes Herz ihn so tötete (A427, Regel 6); die Landung lernt
  das Wirken sofort wieder. Begrenzt dadurch, dass die laufende Version es nie mit dem Status sah, dass mehr Landungen
  ohne ihn nötig sind, als in der jüngsten Version mit ihm gezählt wurden, und dass die Ankündigung von BossModReborn (Sondermodus
  Pyretic) unabhängig davon hält. Wie oft ein Status so gelegt wird, ist unbelegt. Gelernt sind in seinen Uploads Heißes
  Herz (43322) und Absolutes Feuga (20239), beide mit Pyretisch (960; Stand 25.11.2026, A973).
- *Preis:* Ein entschärftes Wirken hält bis zur Widerlegung Zauber zurück, mindestens zwei Landungen lang und eine länger,
  als es zuletzt in einer Version mit dem Status gesehen wurde.
- *Nullvariante* (ein gelerntes Wirken hält für immer): Jeder entschärfte Eintrag hielte vor jeder seiner Landungen
  Zauber zurück, über jede Version – der Fall „dauerhaft unwidersprochen“ seines Auftrags. *Verworfen:* alle Einträge
  bei einem Versionssprung löschen – der erste Treffer nach dem Patch fände wieder einen laufenden Zauber (Regel 6, der
  Fall Heißes Herz).
- *Messmittel:* eine Zeile je gezählter Landung ohne Status mit dem Stand, je Widerlegung und je Aufhebung; die
  Kopfzeile zählt die widerlegten Wirken.
- *Gegenhypothese – ausgeliefert, und nichts ändert sich:* Solange keines der gelernten Wirken in einer neuen
  Spielversion mindestens zweimal ohne den Status landet, ändert 4c nichts – gewollt, denn bis dahin spricht nichts
  gegen den Eintrag. Die Kopfzeile zählt die widerlegten Wirken.

**Sicherung der Sperrspeicher** (A494). Die Markerspeicher und die Nebenspeicher der Sperren (`LocalFile`) legen bei
jedem Speichern den neuen und den vorigen Stand daneben ab (Konzept 24, „Schreiben von Dateien: verweigert ist kein
Fehler“) und fallen beim Laden einer unlesbaren Datei auf den neueren lesbaren zurück; eine fehlende Datei holen sie
nicht zurück (Regel 7). Ohne sie ginge mit einer unlesbaren
`TankbusterMarkerHits.json` der gemessene Treffer nach einem Marker verloren, und der Plan begegnete einem tödlichen
Marker wie einem ungemessenen. Die übrigen enden auch ohne Sicherung im schützenden Zustand: Jeder Marker zählt, jede
Schlafsperre ist übernommen, jedes Pyretisch-Wirken hält.

**Gegenhypothesen für Stufe 4.**
- *Kein Defekt:* Ohne Stufe 4 bliebe jede Sperre für immer: Die Schlafdateien wachsen nur, und eine gesperrte Art wird
  nie wieder versucht, also nie widerlegt. Das schließt sein „alte daten [nicht] dauerhaft unwidersprochen" aus.
- *Option falsch:* geprüft an den Verworfenen unter 4b; für 4c ist die strenge Widerlegung die Regel 6, wie entschieden,
  und ihr Preis steht bei 4c.
- *Ausgeliefert, und nichts ändert sich – warum?* Ohne Patch und ohne Begegnung mit einer gesperrten Art oder einem
  gelernten Wirken ändert sich nichts. Die Kopfzeile zählt, was läuft, was übernommen und was widerlegt ist.

### Stufe 5: Anzeige (Regel 10)

**Im Kampf** ändert die Anzeige nichts. Sie zeigt ihm, warum RSR eine Aktion mindert oder auslässt, einen Gegner nicht
einschläfert, einen Marker übergeht oder einen Zauber vor einer Landung zurückhält: je Eintrag den Wert, den die Leser
sehen, und seinen Zustand unter der Spielversion. Bearbeiten kann er nichts (Regel 10, seine Vorgabe A173).

**Wo:** im Listenfenster ein eigener Abschnitt „Learned tables" neben Upstreams Listen, immer sichtbar, auch wenn die
Abwehr aus ist – Schlaf, Pyretisch und DoT hängen nicht an ihr. Eine Reiterleiste, ein Reiter je Speicher; oben ein
Suchfeld (Name oder Id; in den Aktionsreitern auch Gegner und Gebiet) und „Copy", das die Zeilen des offenen Reiters als Text mit Tabulatoren in die Zwischenablage
legt, Kopfzeile zuerst.

*Wirkender und Gebiet* (A1350): Jeder Reiter, dessen Schlüssel die Aktion eines Gegners ist, zeigt nach ihr den Gegner,
der sie zuletzt wirkte, und das Gebiet dazu, beide im Client-Namen; „-“, solange sie seit der Aufzeichnung nicht wieder
kam. Das Suchfeld findet auch über beide: Wer den Namen eines Bosses oder eines Dungeons eingibt, sieht, was RSR über
dessen Aktionen gelernt hat.

- *Wo es liegt:* eine Datei für alle Aktionsspeicher (`LearnedActionSources.json`), je Aktion die Blattzeile des
  Gegnernamens und das Gebiet. Verworfen: zwei Felder je Eintrag in jedem Speicher – neun Speicher, mehrere davon mit
  einer bloßen Zahl als Wert, deren Dateiformat und Revision sich dafür ändern müsste, für eine Angabe, die keine Regel
  liest; und den Namen aus der offenen Welt nachschlagen (wie bei der Gegnerart) – das nennt nur, wer gerade dasteht.
- *Wann es entsteht:* Jede Landung einer gegnerischen Aktion merkt sich Wirkenden und Gebiet für die Sitzung; ein Wirken,
  das ein Schlaf stoppte, landet nie, deshalb merkt es dort die Schlafbeobachtung. Geschrieben wird am Kampfende, einmal, und nur für Aktionen, die in einem
  der Speicher stehen und deren Angabe neu ist. Im Kampf schreibt es nichts.
- *Preis:* Eine Aktion mehrerer Wirkender zeigt den letzten. Ein Helfer ohne Namen lässt den Namen stehen, den dasselbe
  Gebiet schon ergab. Alte Einträge füllen sich erst, wenn ihre Aktion wieder kommt; ein Absturz im Kampf verliert die
  Angaben dieses Kampfes, nicht die gelernten Werte.
- *Falsifikation:* „Kein Defekt“ – hält nicht: Aktionsnamen wiederholen sich über Bosse, ohne Gegner und Gebiet sagt eine
  Zeile nicht, wovon sie handelt. „Option falsch“ – ein Name statt der Blattzeile wäre nach einem Wechsel der
  Clientsprache falsch; abgelegt wird deshalb die Zeile. „Ausgeliefert, und nichts ändert sich“ – die Spalten bleiben leer,
  wenn die Landung nicht als gegnerisch gilt; dieselbe Prüfung öffnet aber schon die Messung der Treffer.

**Was je Reiter** – gezeigt wird, was der Speicher führt, in den Aktionsreitern dazu Wirkender und Gebiet:

| Reiter | Speicher | Spalten |
|---|---|---|
| Area hits | `HostileCastingAreaPotential` mit Revision | Aktion (Client-Name, Id), Anteil, Zustand, Messungen dieser Version |
| Tankbusters | `TankbusterPotential` mit Revision | Aktion, ungemindert, unter Verwundbarkeit, Seriendauer, „aimed only", Zustand, Messungen; „in the AoE list", wenn die Flächenliste ihn führt (A337) |
| Area series | `AreaSeriesSpan` mit Revision | Aktion, Dauer der Serie (gezeigt der Wert nach Regel 4; den Zustand je Eintrag zeigt der Reiter nicht, die Zählung je Speicher die Kopfzeile des `DefenseTrace.log`) |
| Hit series | `HitSeriesOnPlayer` und `HitSeriesShareOnPlayer` mit Revision | Aktion, Treffer in Folge, Gesamtschaden einer Serie an ihm als Anteil seiner maximalen Gesundheit, ungemindert, „-“ ohne Messung (wie „Area series“) |
| Hit series gap | `HitSeriesGapOnPlayer` mit Revision | Aktion, längste Pause zwischen zwei Treffern in Sekunden (wie „Area series“) |
| Sleep outcomes | `SleepOutcomes` mit `SleepLocks` | Aktion, gestoppt (längste Zeit bis zum Abbruch), ausgegangen (größter Rest), Sperre „Schlaf stoppt es nicht" mit Zustand |
| Sleep kinds | `SleepResistantKinds` mit `SleepLocks` | Gegnerart (Id, Name eines Gegners dieser Art im Umkreis, falls einer da ist), Abweisungen, Zustand |
| Sleep limits | `SleepDiminishing` mit `SleepLocks` | Gegnerart, Grenze, Zustand |
| Damage over time | `DotOnParty` | Gebiet (Client-Name), Status (Client-Name), Ticks, Betrag je Tick, Enden, Laufzeit |
| Penalty casts | `ActionPenaltyCasts` mit `ActionPenaltySightings` | Aktion, Status, Zustand, Landungen mit und ohne in dieser Version, mit vorher |
| Harmful casts | `HarmfulEnemyCasts` mit `HarmfulCastSightings` (Stufe 7) | Aktion, schädlicher Status auf einem Mitglied, Gegner gestärkt oder geheilt, Zustand, Landungen mit und ohne in dieser Version, mit vorher |
| Gazes left to you | `RefutedGazes` mit Spielversion (Konzept 03, „Blickangriffe: nicht in einen Blick drehen“) | Aktion, Zustand: widerlegt und dir überlassen, oder aus einer früheren Spielversion und wieder geprüft |
| Tankbuster markers | `TankbusterMarkerWithoutHit` mit Spielversion, `TankbusterMarkerHits` | Gebiet, Pfad, Sperre „kein Tankbuster" mit Zustand, Treffer nach dem Marker (Aktion, Verzug) |

Weitere Reiter stehen in den Konzepten ihrer Speicher: „Aimed hits on non-tanks“ (`AimedHitPotential`, Abschnitt „Die
Tankbuster-Tabelle“), „Dangerous areas“ (`DangerousAreas`, Konzept 01, „BST“), „Crucible fights“, „Crucible campsites“ und
„Crucible familiars“ (Konzept 21).

**Zustand** heißt in den Reitern mit Revision: „confirmed in this game version" (eine saubere Messung der laufenden
Version, Regel 4), „measured in this version, not cleanly yet", „taken over from game version …" oder „taken over from
the file before the revisions", dazu „refuted: was …", wenn eine Widerlegung (Stufe 3) den Wert senkte, und
„quarantined", wenn ein ungültiger Wert ruht (Regel 7). In den Sperren: „holds in this game version", „taken over from an earlier version, one
try left", „taken over, its try in this version spent", „refuted"; beim Pyretisch-Wirken „holds spells" oder „refuted"; bei den schädlichen Casts „stopped" oder „refuted: not
stopped". Spielversion nicht
lesbar: Der Kopf des Abschnitts sagt es, und jeder Zustand folgt Regel 7.

**Wie, ohne den Kampf zu bremsen:** Die Zeilen entstehen aus einer Kopie jedes Speichers unter seinem Schloss, höchstens
einmal je Sekunde und nur, solange der Abschnitt offen ist; Aktions-, Status- und Gebietsnamen aus den Blättern werden
zwischengespeichert. Gezeichnet werden nur die sichtbaren Zeilen (ImGui-Clipper). Geschrieben wird nichts.

**Prüfmittel:** `check_learned_display.py` (in der CI): Jeder gelernte Speicher in `OtherConfiguration.Files` hat
einen Reiter – außer `AreaPotentialUnmitigated` (Maß der Flächenwerte), der Klickzählung und den Elementarschwächen aus Kreszentia, die das
Debug-Fenster als Tabelle zeigt –, und jede Zeile, die mit einer Aktion beginnt, trägt Wirkenden und Gebiet; ein neuer Speicher ohne Reiter
und ein Aktionsreiter ohne die beiden Spalten sind Befunde. Selbsttest gegen beide.

**Verworfen:**
- *Die Werte in Upstreams Aktionslisten anhängen* (wie heute die Anteile der Fläche): Dort stehen nur gelistete
  Aktionen; gelernte ohne Listeneintrag (Tankbuster aus A452, Serien, Schlaf) fehlten, und Upstreams Listencode bekäme
  mehr Fork-Zeilen.
- *Eine Zeile je Messung:* Die Schichten halten Zählungen und Spannen, keine Einzelmessungen; die Einzelnen stehen im
  `DefenseTrace.log`.
- *Bearbeiten, Entfernen, „erneut prüfen":* Regel 10.

**Gegenhypothesen.** *Kein Defekt:* Ohne die Anzeige sieht er die Speicher nur in den Dateien, ohne Namen und ohne
Zustand – seine Frage, warum RSR etwas tut, bliebe auf den Upload angewiesen. *Option falsch:* die Verworfenen.
*Ausgeliefert, und nichts ändert sich – warum?* Im Kampf ändert sich gewollt nichts; nutzt er das Fenster nicht, bleibt
das Protokoll die Quelle.

### Stufe 6: Senken der nur schützend gelesenen Speicher

**Anforderung.** Sein Auftrag vom 28.10.2026 verlangt, dass alte Erkenntnisse nach einem Versionssprung
„bestätigt … oder eben falsifiziert“ werden, nicht „dauerhaft unwidersprochen und ungeprüft“ bleiben. Seine Entscheidung
„asymmetrisch“ regelt nur die einsparende Richtung; schützend gilt ein übernommener Wert „wie bisher“, also bis zu
seiner Widerlegung. Ohne Stufe 6 stiegen die nur schützend gelesenen Speicher der Klasse unten nur und fielen nie.

**Klasse** (alle gelernten Speicher in `OtherConfiguration.Files`, ob als `LearnedFile` mit Zusammenführung oder als
`LocalFile` ohne; nicht dazu gehört `RotationSolverRecord`, das nichts aus dem Kampf lernt): Fläche, Tankbuster,
Zieltreffer mit Revision (Stufen 1 bis 3) und der Gesamtschaden einer Serie an ihm
(`HitSeriesShareOnPlayer`), den die Rückhaltung der großen Gruppenheilungen nur einsparend und nur bestätigt liest wie die
Größenregel den Flächenanteil (Konzept 08, *Die Menge der Serie*); DoT mit eigener
Schicht je Version (Konzept 08, „Aufbau von H1 mit Lernen“, Punkt *Spielversion*); die Sperren mit Spielversion je
Sperre (Stufe 4: Schlaf, Pyretisch, Marker ohne Treffer); `AreaPotentialUnmitigated` ohne Bedeutung im Spiel (Stufe 1,
Umfang). Stufe 6 trägt:
- `HitSeriesOnPlayer` (Treffer in Folge) und `HitSeriesGapOnPlayer` (längste Pause in einer Serie, A732), beide gelesen von
  der Glocke (`HitSeries.TriggersLeft`): zu hoch erwartet die Glocke Auslöser, die nicht kommen, und geht zur falschen
  Zeit; zu niedrig fehlt sie einer Serie oder gilt eine laufende Serie als vorbei.
- `AreaSeriesSpan` (A460), gelesen von `DataCenter.AreaShareNow`: zu lang zählt eine Minderung, die bis zum Ende der echten
  Serie steht, nicht mit, und es wird mehr gemindert; zu kurz zählt eine, die vor dem letzten Treffer endet, und der
  Anteil sinkt. Einsparend wirkt das über die Größenregel erst, wenn der Flächenanteil in der laufenden Version
  bestätigt ist; die Serie, deren Landung ihn bestätigt, hebt eine zu kurze Dauer schon mit ihrem Anstieg (*Steigen
  sofort*).
- `TankbusterMarkerHits` (Treffer nach einem Marker, kürzester und längster Verzug), gelesen vom Tankplan ohne Cast: Ist
  der kürzeste zu kurz, steht die Abwehr zu früh und kann vor dem Treffer enden; ist er zu lang, kommt sie nach ihm. Ist
  der längste zu kurz, schließt der Plan vor dem ersten Treffer, den ein Patch dahinter legt.
- Die gelernten Listen außerhalb der Schadenstabellen (`HarmfulEnemyCasts`, `InterruptibleCasterKinds`,
  `DangerousAreas`, die Crucible-Speicher) trägt „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“.

**Gilt** (A1047, A1048). Serie, Pause und Dauer der Flächenserie laufen über die Revision der Stufen 1 bis 3
(`RevisedStore`; Regeln 4 und 5 und der gleichbleibende Abfall, nicht 5b; ebenso der Gesamtschaden der Serie, der wie ihre Trefferzahl kleiner ausfällt, wenn er aus ihr herausläuft): Eine saubere Messung ist
eine ganze Serie mit ihrem Endstand – nicht eine, die der Tod des Spielers (bei der Flächenserie der Tod der ganzen Gruppe), der Tod des
Wirkenden oder das Kampfende abbrach (A1548) –; ein Teilstand, der den gezeigten Wert übersteigt, hebt ihn sofort als unsaubere
Messung. Der Markertreffer trägt die Spielversion am Eintrag und wird nur nach dem gleichbleibenden Abfall ersetzt:
Kommen in einer anderen Version drei Messungen derselben Aktion in Folge um mehr als 0,2 s später als der Verzug und liegen
sie untereinander innerhalb von 0,2 s, ersetzt ihr kürzester den Verzug. Herleitung, Preis und Prüfung unter
„Entscheidung“.

**Ohne Senkung (Nullvariante (0)).** Ein veralteter Wert dieser Speicher läge stets auf der hohen (beim Verzug der
kurzen) Seite, weil nur der Höchstwert bliebe. Bei Serie, Pause und Dauer kostete er Abklingzeit – eine Glocke zur
falschen Zeit, eine Minderung mehr –; gefährlich würde erst ein Senken auf zu wenig. Beim
Markertreffer kostete auch der kurze Verzug Schutz: Die Abwehr stünde um den verlegten Abstand zu früh und könnte vor dem
Treffer enden („Markertreffer“ unter „Entscheidung“). Erster Ordnung kostet keiner der übrigen Leben; die falsch
ausgegebene Glocke fehlt aber 180 s lang der nächsten Serie.

**Optionen.** (0) Nullvariante: nur steigend. (a) Wie beim DoT: Die erste Messung einer neuen Version beginnt den
laufenden Wert. (b) Die Revision der Stufen 1 bis 3 (`RevisedStore`) mit ihren Regeln 5, 5b und dem gleichbleibenden
Abfall, je Serie eine saubere Messung am Ende. (c) Abklingen mit der Zeit. (d) Nur die laufende Sitzung.

**Abwägung.**
- (0) hält den Auftrag nicht.
- (a): Eine Messung kann zu niedrig sein, ohne dass sich etwas geändert hat – eine Serie, aus der er zwei Treffer
  herauslief, eine, die der Tod des Gegners abbrach, ein Verzug mit Netzverzögerung. Gilt sie allein, fehlt die Glocke
  der vollen Serie, zählt eine zu kurze Minderung, kommt die Abwehr spät. Beim DoT kostet ein zu niedriger Wert nur den
  Vorlauf bis zum ersten Tick (A1043); hier kostet er Schutz.
- (b): Gesenkt wird erst, wenn die neue Version so viele saubere Messungen hat wie die alte und so stark streut (Regel 5),
  oder wenn drei neue Messungen zusammenpassen und um mehr als die Toleranz unter dem alten Wert liegen (gleichbleibender
  Abfall). Regel 5b gilt hier nicht: Sie senkt nach einer Messung, weil ein fester Treffer ohne Änderung nicht tiefer
  landet; eine Trefferzahl, eine Pause und eine Dauer fallen aber schon kleiner aus, wenn er aus der Serie herausläuft
  – der Grund, aus dem (a) ausscheidet. Dieselbe Bauart wie Fläche und Tankbuster, mit Modell und
  Prüfrahmen geprüft; neu ist nur die Messung je Speicher.
- (c) senkt auch ohne Patch, also auch einen richtigen Wert; (d) vergisst jede Serie mit jedem Start und lernt sie im
  ersten Kampf neu – eine Glocke weniger je Sitzung.

**Entscheidung:** (b) für die drei Speicher mit Zahlenschlüssel (Serie, Pause, Dauer der Flächenserie), sein
gleichbleibender Abfall für die Markertreffer.
- *Was eine saubere Messung ist:* eine ganze Serie. Endet sie (die Glocke: ihr Fenster ist abgelaufen; die Fläche: seit der
  letzten Landung ist mehr als ihre Wirkzeit vergangen), geht ihr Endstand ein – die Zahl der Treffer, die längste Pause, die Dauer.
  Teilstände als saubere Messungen senkten nie: Sie weiten die Streuung so, dass der gleichbleibende Abfall nie
  greift, und die Werte aus der alten Datei blieben für immer.
- *Steigen sofort:* Übersteigt ein Teilstand mitten in der Serie den gezeigten Wert, hebt er ihn sofort, als unsaubere
  Messung – sie zählt nicht zur Streuung und nicht für eine Widerlegung, hebt aber den Wert.
- *Toleranz:* das Verhältnis eines Schadenswurfs (1,05 / 0,95, rund 10,5 %) wie in Stufe 3, damit alle Speicher dieselbe
  Klasse nutzen. Für Zahlen der Treffer heißt
  das: Bis zu einem alten Wert von 10 liegt jede kleinere ganze Zahl darunter; darüber widerlegt erst ein Abfall um mehr
  als 2/21, rund 9,5 % des alten Werts (12 auf 10, nicht 12 auf 11; 31 auf 28 schon). Preis: Kürzt ein Patch eine Serie
  von 12 auf 11 Treffer, erwartet die Glocke einen Auslöser mehr; sie trägt höchstens fünf, und ab elf erwarteten
  entscheidet einer mehr nichts.
  Für Dauern muss die Toleranz über dem Rauschen liegen: Wiederholte Serien mit gleicher Trefferzahl streuten in seinem
  Mitschnitt vom 09.12.2026 im Median um 2,8 % (69 Arten; grobe Trennung der Serien an Lücken über 5 s, [Schätzung:
  Netzverzögerung und Takt]); größere Unterschiede (90. Perzentil 40 %) sind verschiedene oder abgebrochene Serien [Schätzung], und
  die zählen über die Streuung, nicht über die Toleranz.
- *Markertreffer:* der gleichbleibende Abfall aus (b), am Eintrag selbst statt über `RevisedStore`. Ihr Schlüssel ist
  Gebiet, Pfad und Boss (Text), ein Eintrag hält einen Wert, und ein Treffer einer anderen Aktion ersetzt ihn (Konzept 09,
  „Ein Marker ohne Wirken“, Punkt „Gelernt“); die Zusammenführung der Revision nimmt je Eintrag das Höhere zweier Werte
  ohne Reihenfolge, und eine Ersetzung ist keine Höhe. Ein Schlüssel, der auch die Aktion führte, trüge mehrere Aktionen
  je Marker, und der Leser müsste je Bild unter ihnen wählen – mehr Bau, ohne dass die Widerlegung besser würde.
  - *Gefahr in beiden Richtungen* (Konzept 09, „Ein Marker ohne Wirken“, Punkt „Genutzt“): Zu kurz – die Abwehr steht ab
    der gelernten Zeit und kann vor einem späteren Treffer ablaufen. Zu lang – der Plan hält die Staffelung unter einer Unverwundbarkeit zurück, die zu spät kommt.
  - *Regel:* Der Eintrag trägt die Spielversion, in der sein Verzug zuletzt bestätigt wurde. Eine Messung derselben
    Aktion, die nicht um mehr als 0,2 s später kommt (*Toleranz des Verzugs*), bestätigt ihn: Die laufende Version wird seine, der kürzere
    Verzug bleibt, und gesammelte spätere Messungen verfallen. Kommen in einer anderen Version drei Messungen in Folge
    um mehr als 0,2 s später als der Verzug und untereinander innerhalb von 0,2 s (der gleichbleibende Abfall der Stufe 3
    im Kehrwert: kürzer ist höher), ersetzt ihr kürzester den Verzug, mit der Zeile „tankbuster marker …: … refuted …“.
    Lagen zwei Messungen einer Spielversion je um mehr als 0,2 s auseinander, streut der Eintrag, und nichts ersetzt den
    kürzesten: Der Marker steht vor mehreren Treffern, und drei späte in Folge sind dort Zufall. Gemessen in einer
    Version, weil der längste Verzug schon mit der ersten späten Messung einer neuen steigt; der Abstand zu ihm allein
    sperrte jede Ersetzung. Ein Eintrag von vor dieser Kennzeichnung streut, wenn sein längster Verzug um mehr als 0,2 s über dem
    kürzesten liegt und keine spätere Messung einer neuen Version wartet.
    Ein späterer Treffer in der bestätigten Version ändert den kürzesten Verzug nicht. Die gesammelten Messungen stehen in der Datei, weil
    drei Kämpfe mit dem Marker selten in eine Sitzung fallen.
  - *Nicht eine Messung allein* (wie (a)): Zu lang kostet Schutz (*Gefahr in beiden Richtungen*), und eine einzelne Messung kann zufällig spät
    sein [Schätzung: Netzverzögerung, die auf Seite des Clients gemessen wird]. Ohne lesbare Spielversion widerlegt
    nichts; ein Eintrag einer alten Datei ohne Version gilt als aus einer früheren.
  - *Preis:* Legt ein Patch einen Treffer später, braucht die neue Version drei Kämpfe mit dem Marker; bis dahin gilt
    der Treffer ab dem alten Verzug als jeden Augenblick fällig, und die Abwehr fällt so viel früher, wie er später liegt. Streuen neue Messungen um mehr als 0,2 s, bleibt der alte
    Verzug, bis dem Marker eine andere Aktion folgt. Der kürzere Verzug wäre allein die
    gefährliche Seite der Erkennung: Er schlösse Plan und Erkennung vor einem später kommenden Treffer (*Gefahr in beiden
    Richtungen*). Deshalb trägt der Eintrag zwei Zeiten (A1321): Der kürzeste Verzug sagt, wann die Abwehr stehen muss, der
    längste gemessene derselben Aktion, wie lange der Plan offen bleibt. Ein späterer Treffer hebt den längsten sofort, in
    jeder Version; gesenkt wird er nur mit dem Wechsel der Aktion. *Preis:* Folgt dem Marker diesmal kein Treffer, bleibt
    der Plan um den Unterschied der beiden Zeiten länger offen – bei 119 von 145 gemessenen Paaren höchstens 0,14 s.
    Bei den übrigen 26 liegen kürzester und längster Verzug 0,3 bis 11 s auseinander: Die Abwehr steht ab dem kürzesten.
    Eine Unverwundbarkeit (10 s) deckt davon alles bis 10 s; ein kürzeres Mittel kann vor einem späten Treffer enden,
    deshalb zählt der Plan dort nur Mittel, die bis zum längsten Verzug stehen, und nimmt ohne ein solches die
    Unverwundbarkeit; die übrigen gehen daneben in Folge aus der gewöhnlichen Abwehr, die neben einem gelernten Treffer
    nichts zurückhält. Dasselbe gilt, solange spätere Messungen einer neuen Version warten. Sonst zählt nur der kürzeste:
    Der längste sinkt nicht, und nach einem Patch, der den Treffer früher legt, verlangte er für immer zu lange Mittel.
  - *Toleranz des Verzugs* (A1262): 0,2 s, nicht ein Anteil. Gemessen an 26 Mitschnitten bis zum 22.12.2026 (je Marker
    auf einem Mitglied der erste Treffer eines Gegners, 145 Paare aus Marker und Aktion mit mindestens drei Messungen und
    einem mittleren Verzug über 1 s): Bei 119 Paaren streut der Verzug um höchstens 0,14 s, im Median um 0,02 s, bei 5 s
    wie bei 13 s; das nächste Paar streut um 0,31 s, die übrigen bis 11 s. 0,2 s trennt beide Gruppen. Die Streuung hängt am Netz und am Takt des Clients, nicht an der
    Länge. Ein Anteil von 10,5 % ließe bei 13 s einen Treffer 1,4 s später als Bestätigung gelten. Wo der Verzug
    weiter streut, steht der Marker vor mehreren Treffern (Verteilen, Reihenfolge der Ziele).
    *Zahl drei:* Bei festem Verzug genügte eine Messung; drei schützen den Marker vor mehreren Treffern, dessen späte
    zufällig in Folge kommen, denn sie müssen dann auch untereinander auf 0,2 s passen. *Optionen:* (0) der Anteil des
    Schadenswurfs. (A) gebaut. (B) die Toleranz je Eintrag aus seinen eigenen Messungen: Wo er fest ist, kommt dieselbe
    Zahl heraus, wo er streut, eine zu weite. *Falsifikation:* (1) *Kein Defekt:* widerlegt, ein um 0,4 s verlegter
    Treffer galt bei 5 s als bestätigt. (2) *Option falsch* bei schlechter Verbindung: Streut sie über 0,2 s, zählen
    späte Messungen, aber drei in Folge müssen zusammenpassen, und der nächste frühe Treffer bestätigt sofort wieder.
    (3) *Ausgeliefert, und nichts ändert sich?* Bis ein Patch einen Treffer verlegt.
  - *Toleranz der Crucible-Last* (Konzept 21, „Gelernte Werte und der Rang der Begleiter“, Punkt *Über
    Spielversionen*): Der Schadenswurf bleibt. Gemessen in seinem Stand vom 22.12.2026: 184 Werte je Rangstufe mit
    mindestens drei Läufen (Last, Nettoverlust, Senke), der höchste Lauf im Median rund das 2- bis 2,5-Fache des
    niedrigsten, keiner innerhalb des Wurfs. Der gleichbleibende Abfall senkt hier also nichts fälschlich; Werte mit
    gezählten Läufen senkt Regel 5, die gleiche Streuung verlangt und keine enge. *Preis:* Ein Wert der alten Datei
    fällt nach einem entschärfenden Patch praktisch nie; diese Werte stehen auf Rangstufen, über die seine Begleiter
    hinausgewachsen sind (Rangstufen bis 21, gemessen wird inzwischen bis 32).
- *Im Kampf:* Schwächt ein Patch eine Serie von sechs auf vier Treffer, erwartet die Glocke nach der Senkung nicht mehr
  sechs; gesenkt wird nach drei zusammenpassenden sauberen Serien (gleichbleibender Abfall, Absatz
  „Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“) oder nach so vielen, wie Regel 5 verlangt. Bis dahin gilt der höhere.
- *Die letzte Serie:* Die Glockenserie schließt mit dem Ablauf ihres Fensters und geht dann als saubere Messung ein, auch
  die letzte einer Sitzung, wenn ihr Fenster vor dem Ende der Sitzung abläuft. Die Flächenserie schließt ebenso nach der
  Uhr: sobald seit ihrer letzten Landung mehr als ihre Wirkzeit vergangen ist, geprüft im Kampf und beim Kampfende. Wartete
  sie auf die nächste Landung derselben Aktion, hätte eine Serie, die in einem Dungeon einmal je Besuch kommt, nie eine
  saubere Messung: Sie bliebe in jeder Version unbestätigt und bekäme jedes Mal eine Gruppenminderung.

**Falsifikation.** *Kein Defekt:* Ein zu hoher Wert kostet nur Abklingzeit – aber ohne Ende, über jede Version, und sein
Auftrag schließt genau das aus. *Option falsch:* Eine Serie, die er in der neuen Version stets zum Teil ausweicht, senkt
nach drei gleich langen Serien; dann nimmt er sie in dieser Version wirklich kürzer, und die Glocke rechnet mit dem, was
sie auslöst. *Ausgeliefert, und nichts ändert sich – warum?* Ohne lesbare Spielversion geht jede Messung in die
übernommene Schicht, und nichts senkt; ohne Patch senkt nichts, weil die neue Version nie unter der alten liegt. Die
Kopfzeile des `DefenseTrace.log` zählt je Speicher die Widerlegungen. Beim Markertreffer: *Option falsch,* wenn derselbe Marker in einer neuen
Version (oder in der Version einer alten Datei ohne Versionsangabe) vor Treffern derselben Aktion zu verschiedenen Zeiten
steht. Jeder frühe bestätigt den alten Verzug und verwirft die gesammelten späten; kommen aber drei späte in Folge,
ersetzten sie ihn, und der nächste frühe Treffer käme gegen einen Plan auf die späte Zeit, eine Unverwundbarkeit
womöglich zu spät. Bei 119 von 145 Paaren ist der Verzug fest; bei den streuenden sperrt die in einer
Version gemessene Streuung die Ersetzung. Übrig bleibt ein Marker, dessen Streuung noch nie gesehen wurde: ein Treffer gegen
den späten Plan, danach steht der Abstand fest. *Option falsch, zweite Lage:*
Zwei Bosse eines Gebiets zeigen denselben Marker-Pfad. Dagegen gehört der Gegner zum Schlüssel (Konzept 09, „Ein Marker
ohne Wirken“, *Der Boss gehört zum Schlüssel*, A1388): Jeder Boss behält Aktion, Verzug und Zählung für sich. Eine Widerlegung zeigt die Zeile
„tankbuster marker …: … refuted …“.

**Prüfmittel.** Die Klasse `RevisedStore` prüft der Prüfrahmen (`revision_harness/run.sh`) unabhängig vom Speicher;
`check_learned_writes.py` verlangt für jeden der drei Speicher die Revision und das Laden der Datei über sie, für jede
Messung den Endstand als saubere, den Teilstand als unsaubere, das Schließen der Glockenserie mit Ablauf ihres Fensters,
und dass kein Code außerhalb des Speichers die Tabellen schreibt, die Markertreffer eingeschlossen; am Stand vor Stufe 6
meldet es die fehlenden Teile. Die Markertreffer prüft der Prüfrahmen gegen ein Orakel, das nur die Folge der Messungen
kennt (`revision_harness/Markers.cs`: feste Fälle, dazu Zufallsläufe mit Versionen vor, unlesbar, anderer Aktion, späten
Treffern, Speichern und Laden), mit eingesetzten Defekten im Selbsttest.

### Stufe 7: Gelernte Listen außerhalb der Schadenstabellen

**Anforderung.** Dieselbe wie in Stufe 6: Sein Auftrag vom 28.10.2026 nennt „die listen“ allgemein, nicht nur die dieses
Konzepts – jede gelernte Liste des Forks wird nach einem Versionssprung bestätigt oder widerlegt, nicht „dauerhaft
unwidersprochen“ behalten. Ausgenommen sind, als meine Ableitung, Speicher, deren Beobachtung nichts widerlegen kann und
deren veralteter Wert keinen Schutz kostet; je Speicher steht der Grund unter „Entscheidung je Bauart“.

**Klasse** (alle gelernten Speicher in `OtherConfiguration.Files`, die keine der Stufen 1 bis 6 trägt, je eine Zeile der
Tabelle; ohne Zeile sind `RefutedGazes`, je Spielversion neu geprüft nach Konzept 03, und `LearnedActionSources`, das nur die Anzeige der Stufe 5 liest; die festen Listen von Upstream mit eingebautem Inhalt und die Einstellungen sind keine gelernten Listen):

| Speicher | Leser, Richtung | Bauart | Ein veralteter Wert im Kampf |
|---|---|---|---|
| `HarmfulEnemyCasts` (Konzept 08, „Andere schädliche Wirkungen“; A995) | Stoppen eines Wirkens, schützend | Merkmale je Aktion, nur steigend | Ein Wirken, dessen Status ein Patch entfernte, wird bei jedem Cast gestoppt (Schlaf, Unterbrechen); gelingt das, sperrt `SleepOutcomes` nichts – der Preis kehrt bei jedem Cast wieder. |
| `InterruptibleCasterKinds` (Konzept 21, K4) | Kader, Hörner und Unterbrechen im Crucible, schützend | Zählung je Gegnerart, gelesen als „vorhanden“ | Ein Unterbrecher auf einem Platz des Kaders, den sonst ein anderer Begleiter hätte. Ohne Widerlegung (Konzept 21, „K4 – Unterbrechen“). |
| `CrucibleFightLoads`, `CrucibleFightNet`, `CrucibleFamiliarLoss` und je `…ByRank` (Konzept 21, „K10 – Zwischen den Kämpfen (Campsite, Laden, Weg, Rauchbombe)“; A661, A706, A710, A729) | Laden, Laden im Lager, Kadergröße, schützend | Höchstwert je Kampf; die Rangdateien halten Höchstwert und Zahl der Läufe im selben Wörterbuch | Mehr Heilung und mehr Begleiter als nötig – Zeit und Taler, kein Schutz weniger. |
| `CrucibleFamiliarHits`, `…ByRank`, `CrucibleSpoilsYield` (Konzept 21, „Gelernte Werte und der Rang der Begleiter“, „Plätze über das Brett“; A711, A1009) | Kaderwahl, Plätze über das Brett | Summen und Häufigkeiten über alle Läufe | Nach einem Patch verwässert: Die neue Version gewinnt mit jeder Messung Gewicht. |
| `CrucibleHpPoints`, `CrucibleCampPools` | Punkte, Lager | letzte Messung überschreibt | Die erste Messung der neuen Version ersetzt den Wert. |
| `CrucibleFamiliarRuns` (Konzept 21, „K7 – Kader vor dem Brett“; Z29, A1062) | Kadergröße unter Score (Chance je Lauf) und Safe win (gemessene Größe); Score nimmt Risiko, Safe win schützend | Ring der letzten fünf Läufe je Brett, der neue ersetzt den ältesten; die Datei behält beim Zusammenführen den Stand im Speicher | Nach einem Patch zählen Läufe der alten Version mit, bis fünf neue sie verdrängt haben; ein verlorener Lauf in kleiner Größe schaltet die Wiedergaben dieser Größe sofort ab, ein Sturz senkt ihre Punkte. Keine Schicht nötig: Der Ring altert selbst. |
| `CrucibleFamiliarRank` | Rangstufe des Laufs | Fortschritt seiner Begleiter | Keine Spieldaten: Ränge ändert kein Patch. |
| `DangerousAreas` (Konzept 01, „BST“; A638) | ein heilender Begleiter mehr ab dem ersten Pull, schützend | höchste Stufe der Gefahr je Gebiet | Ein Begleiter, der heilt oder schützt, wo keiner nötig wäre, bis du das Gebiet überstufst; auf Stufe 50 und unter Stufensynchronisation auf Dauer. |
| `NorthHornWeaknessRecords`, `SouthHornWeaknessRecords` (Konzept 03, „Gelernte Elementarschwächen“) | Reihenfolge der Elementaraktionen der Phantomjobs, Schaden | gesehene Schwächen je Gegner, nur steigend | Eine Elementaraktion geht vor der anderen, obwohl der Gegner jetzt eine andere Schwäche hat: höchstens 45 bis 90 Potenz je Einsatz; hat er keine mehr, kostet die Reihenfolge nichts. |

**Gilt** (A1049, A1050): je Bauart wie unter „Entscheidung je Bauart“; gelöscht wird nichts.

**Entscheidung je Bauart.**
- *Merkmale, die jede Landung zeigt* (`HarmfulEnemyCasts`): die Sichtungsregel aus 4c (`SightingRules`) – Zählung,
  Widerlegung und Aufhebung wie dort; widerlegt liest ihn der Leser nicht, gelöscht wird nichts. Sie trägt hier, weil
  der Status einer Aktion mit jeder Landung kommt, die ihr Ziel mit Schaden trifft: zwei solche ohne ihn, nie eine mit,
  sind ein Befund, kein Zufall. Ein Fehlurteil kostet einen Status, den ein Stopp verhindert hätte, bis zur nächsten
  Landung mit ihm, die die Widerlegung aufhebt. Anders als bei 4c ist nur, was als Beobachtung zählt:
  - *Schädliche Casts:* Beobachtung ist eine Landung der gelernten Aktion, die ein Mitglied, eines deiner Objekte oder
    einen Gegner erreichte. Zielte ihr Wirkbalken auf einen Spieler, zählt sie für einen Status auf Mitgliedern nur, wenn
    dieses Ziel ein Mitglied war und selbst Schaden nahm, wie bei 4c: Ein Wirken kann den Status allein seinem Ziel legen,
    und in Kreszentia oder der offenen Welt ist das Ziel oft jemand außerhalb der Gruppe, neben dem er nur Schaden
    nimmt. Mit: Sie legte einem Mitglied einen schädlichen Status oder stärkte oder heilte einen Gegner
    (die gelernten Merkmale). Ohne: Sie erreichte jeden Ort, an dem sich ein gelerntes Merkmal zeigt, und tat nichts
    davon – für einen schädlichen Status ein Mitglied oder eines deiner Objekte, für Stärken oder Heilen des Wirkenden
    irgendein Ziel, weil ein Status auf ihm mit dem Eintrag jedes Ziels kommt; für Stärken oder Heilen eines anderen
    Gegners einen anderen Gegner. Ob es den Wirkenden oder einen anderen stärkte, hält deshalb ein eigenes Merkmal fest;
    ein Eintrag von vor diesem Merkmal gilt wie der auf den Wirkenden, bis die nächste solche Landung es setzt. Ein
    schädlicher Status auf einem Spieler außerhalb der Gruppe macht die Landung zu keiner ohne, wie bei 4c. Eine Landung, die nur einen
    Gegner erreicht, widerlegt also keinen Status auf Mitgliedern; ein Wirken, das nur einen Gegner stärkt, lässt sich
    widerlegen. Ein Mitglied, das den gelernten Status beim Eintreffen schon trug, zählt als erreicht, anders als bei 4c
    („das Ziel trug den gelernten nicht schon“): Das Spiel meldet einen schon liegenden Status bei der nächsten Landung
    erneut. In 27 Mitschnitten bis 22.12.2026 stand er in 2.264 von 2.344 Treffern von Gegnern, deren Ziel ihn schon trug,
    wieder in der Wirkung (A1403); 62 der 80 ohne ihn kamen von zwei Aktionen. Zwei Casts kurz nacheinander zeigen den
    Status also beide. Verworfen: ein solches Mitglied nicht als erreicht zu zählen – eine Aktion, die nur Mitglieder mit
    dem Status trifft, ließe sich dann nicht widerlegen, gegen einen seltenen Fall (80 von 2.344). Ein Mitglied gilt
    nur als erreicht, wo der Treffer Schaden
    machte: Hielt eine Unverwundbarkeit, ein Ausweichen oder ein Widerstand ihn ab, kann das auch den Status abgehalten
    haben. Preis: Eine Aktion ohne Schaden, die nur einen Status auf Mitglieder legt, lässt sich so nicht widerlegen.
    Ein gestopptes Wirken landet nicht und zählt nicht.
- *Unterbrechbare Arten im Crucible* (`InterruptibleCasterKinds`): ohne Widerlegung, weil ein Fehlurteil den
  Unterbrecher fehlen ließe und das Behalten nur einen Platz im Kader kostet; Grund und Preis in Konzept 21,
  „K4 – Unterbrechen“, Punkt „Welche Kämpfe“.
- *Höchstwerte im Crucible* (Last, Nettoverlust und Senke, Verlust der Begleiter): die Revision der Stufen 1 bis 3 für
  die Werte je Rangstufe (`…ByRank`); der Höchstwert über alle Läufe bleibt als Rückfall nur steigend. Messung,
  Optionen, Preis, Falsifikation und Prüfmittel: Konzept 21, „Gelernte Werte und der Rang der Begleiter“, Punkt *Über
  Spielversionen*.
- *Summen, Häufigkeiten und Überschriebenes:* ohne Spielversion. Eine Summe widerspricht sich selbst: Jede Messung der
  neuen Version verschiebt sie, nach so vielen Messungen wie vorher zählt die neue Version zur Hälfte. Preis: Nach einem
  Patch, der den Schaden eines Begleiters oder die Beute ändert, liegt der Wert eine Weile zwischen alt und neu, und die
  Kaderwahl stellt so lange einen nun schwächeren Begleiter auf – Punkte, kein Schutz. Eine Summe je Version begänne
  nach jedem Hotfix ohne Daten.
  Überschriebenes folgt der ersten Messung.
- *Schwächen je Gegner* (`NorthHornWeaknessRecords`, `SouthHornWeaknessRecords`): ohne Widerlegung. Das Fehlen des Status
  sagt nichts – er liegt nur nach dem passenden Treffer –, und der Preis ist höchstens die Potenz einer Aktion, kein
  Schutz. Ein Gegner kann zwei Schwächen zugleich tragen (mehrere der in Nordhorn eingetragenen). Zeigt er eine, die nicht
  vermerkt ist, gilt für die Reihenfolge, was er in diesem Augenblick trägt: Die neue kommt dazu, und eine vermerkte, die
  er dabei nicht trägt, fällt weg. Eine vermerkte, die nur fehlt, bleibt stehen, weil die Status nacheinander auslaufen
  können. Eingetragene Schwächen ändert das nicht.
- *Gefahrgebiete des Beastmasters* (`DangerousAreas`): ohne Widerlegung, weil der zusätzliche Begleiter die ruhigen
  Kämpfe selbst macht, die eine Widerlegung bräuchte; Grund und Preis in Konzept 01,
  „Die Gefahr eines Gebiets über die Sitzung hinaus“.

**Prüfmittel:** `check_learned_writes.py` (in der CI) hält die Verdrahtung der Sichtungen: Der Leser überspringt eine
widerlegte Aktion, jede Landung mit Merkmal ist eine Sichtung mit, eine ohne zählt nur, wo sie den Ort jedes gelernten
Merkmals erreichte (ein Mitglied nur mit Schaden), und die Sichtungen laden ganz und mit Sicherung; Selbsttest gegen
jeden dieser Teile, am Stand vor A1049 fehlen sie alle. Die Regel selbst (`SightingRules`) prüft das Testprogramm der
Revisionen (Fall „PENALTY“). `check_learned_display.py`: Reiter „Harmful casts“ mit Zustand und Sichtungen. Die
Prüfmittel der Crucible-Werte je Rangstufe: Konzept 21, „Gelernte Werte und der Rang der Begleiter“, Punkt
*Über Spielversionen*.

**Falsifikation.** *Kein Defekt:* Ein veralteter schädlicher Cast kostet nicht nur einen Versuch: Stoppt der Schlaf das
Wirken, sperrt `SleepOutcomes` nichts, und der Versuch kehrt bei jedem Cast wieder.
*Option falsch:* Eine Aktion, die ihren Status nur auf bestimmte Rollen legt, träfe zweimal ein Mitglied ohne ihn und
wäre widerlegt – aber nur, wenn sie in der Version nie mit ihm gesehen wurde und früher seltener mit ihm als jetzt ohne;
eine Landung mit hebt es auf, und bis dahin kostet es einen Stopp. Ebenso ein Status, den das Spiel nur mit einer
Wahrscheinlichkeit legt [Schätzung: bei Gegnern selten]: Zwei Landungen ohne ihn widerlegen ihn nur beim ersten Kontakt
eines Eintrags aus der Zeit vor den Sichtungen (früher mit: eins); jede Version, die ihn zeigt, erhöht die Zahl
„früher mit“ und damit die Landungen ohne, die es braucht. *Ausgeliefert, und nichts ändert sich – warum?* Ohne lesbare
Spielversion zählt keine Beobachtung ohne; ohne Patch widerlegt nichts, weil jede Version, die das Merkmal zeigt, es
bestätigt. Und wo der Stopp jedes Mal gelingt, landet nichts, das den Eintrag widerlegen könnte: Das hält. *Preis:* je
Cast eines entschärften Wirkens ein Schlaf oder eine Unterbrechung, bis einer ausfällt – Abklingzeit, ein Job ohne
Stopper, zu kurze Zeit. Verworfen, je Version einen Stopp auszulassen: Er kostete bei jedem unveränderten Wirken einmal
den Status, gegen einen GCD bei den wenigen geänderten.

### Seine Entscheidung: asymmetrisch

**Entschieden am 29.10.2026** (seine Antwort: „asymmetrisch, wie empfohlen"), eine Präzisierung seines Auftrags vom
28.10.2026 für die einsparende Richtung: Ein übernommener Wert gilt schützend wie bisher; einsparend gilt er bis zur
ersten sauberen Messung der neuen Version als unbewertet, also schützend. Die Grundlage der Entscheidung:

**Kontext.** Sein Auftrag sagt: nach einem Patch „solange anwendung der bisherigen erkenntnisse, bis […] diese
bestätigt werden oder eben falsifiziert". Seine Spielweise sagt: Sicherheit vor Schaden, gewichtet mit der
Wahrscheinlichkeit. In der einsparenden Richtung widersprechen sich beide, wenn ein Patch eine Aktion verstärkt.
*Betroffene Stellen:* `DataCenter.AreaCastIsWorthMitigating` (Größenregel),
`BmrRaidwideIsSmallListedCast`, der Tankbuster-Plan unter „Spend only the mitigation a measured tankbuster needs",
`TankbusterHelp.MeasuredHitCallsForNoHelp`, `SleepInterruptWatch.IsUnstoppable`, dazu jeder Leser der Spalte
„einsparend gelesen“ unter „Bestand“.

**Mechanismus.** *Wörtlich:* Ein übernommener Wert gilt bis zur Bestätigung in beiden Richtungen. *Asymmetrisch
(Empfehlung):* Er gilt schützend; einsparend gilt er bis zur ersten sauberen Messung der neuen Version als unbewertet,
also schützend. Keiner der beiden Wege weiß vor dem Einschlag, was der Patch geändert hat; sie unterscheiden sich nur
darin, ob der alte Wert in dieser Zeit Schutz auslassen darf.

**Kampfbeispiele, ohne Vorwissen.**
- *Sein Beispiel 1, wie er es stellt (15 % → One-Shot, den nur die Unverwundbarkeit übersteht, gerechnet mit 1000 %):* In beiden Wegen gleich. Der erste Cast tötet den Tank,
  weil keine Abwehr außer der Unverwundbarkeit ihn abfängt und RSR sie gegen einen als harmlos bekannten Treffer nicht
  zieht; ab dem zweiten geht sie. Die Frage entscheidet diesen Fall nicht.
- *Beispiel 1 mit einem Treffer, den Minderung abfängt (15 % → 80 % ungemindert, der Tank bei 75 %):* Wörtlich liest der
  Plan die alten 15 %: überlebbar, kein Mittel, und „Spend only …" hält die Einzelabwehr zurück. Der Treffer nimmt 80 %
  der Maximalgesundheit, der Tank steht bei 75 %; er fällt, sofern ihn kein Heiler vorher hochgeheilt hat. Asymmetrisch gilt der alte Wert einsparend
  nicht, und die Einzelabwehr läuft wie bei jedem ungemessenen Tankbuster; ein Mittel von 20 % lässt ihn mit rund 11 %
  stehen, wenn eines bereitsteht. Die Landung misst 80 %; ab dann plant RSR mit ihnen, in beiden Wegen.
- *Raidwide, ein Patch hebt ihn von 18 % auf 30 %:* Wörtlich lässt die Größenregel bei gesunder Gruppe die
  Gruppenminderung aus, alle nehmen 30 %. Asymmetrisch mindert RSR den ersten Cast; gerechnet sinkt das falsche
  Auslassen von 8,3 % je Cast auf 0 %.
- *Sein Beispiel 2 (One-Shot → Fläche von 10 %):* In beiden Wegen gleich: Der alte Wert schützt, die erste
  Unverwundbarkeit geht ohne Not, und die Landung beendet es mit der Aufnahme; ohne sie beendet es Regel 5b (Abschnitt
  „Die Regeln“), bei einem Eintrag aus der alten Datei der gleichbleibende Abfall (Absatz
  „Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“).
- *Hotfix ohne Änderung, ein Raidwide von 15 %:* Wörtlich spart RSR wie vorher. Asymmetrisch geht beim ersten Cast nach
  dem Hotfix einmal eine Gruppenminderung, danach spart RSR wieder.

**Konsequenzen.** Besser asymmetrisch: Kein Patch, der eine Aktion verstärkt, nimmt ihrem ersten Treffer den Schutz,
den RSR einem unbekannten Treffer gibt. Schlechter asymmetrisch: je Version und kleiner Aktion eine Abklingzeit mehr bis zur ersten sauberen Landung – meist eine, bei Schadensplus oder ohne
Stufensynchronisation jedes Mal –, bei einer Schlafsperre ein GCD. Mit „Spend only …“ und „Skip mitigation for small area
casts“ aus sind beide Wege gleich. Es überwiegt nach seiner Spielweise das Überleben: Der Preis ist sicher, aber klein; der Schaden
des wörtlichen Wegs ist selten [Schätzung: Patches verstärken alte Aktionen selten], aber im Tankbuster-Fall
tödlich, und dort, wo eine Minderung ihn abgefangen hätte.

**Drei Antithesen gegen die Empfehlung, und was von ihnen bleibt.**
1. *„Sein Auftrag sagt es anders."* Hält – der Wortlaut sagt es anders; seine Entscheidung „asymmetrisch“ legt es fest.
   Der Zweck des Wortlauts, gelernte Werte über einen Patch hinweg nicht zu verlieren, bleibt gewahrt: Gelöscht wird
   nichts, schützend gilt alles weiter, und einsparend gilt der Wert nach einer sauberen Messung wieder.
2. *„Mitigationspläne verteilen die starken Mittel auf die schweren Treffer zuerst: ‚Do not start at the top of the
   fight and spend chronologically; you will run out of good tools before the hard part.' (Guild Order, ‚writing a mit
   plan')."*
   Trifft den Preis: Eine Abklingzeit auf einem kleinen Treffer kann einem großen danach fehlen. Bleibt begrenzt: nur
   beim ersten Auftreten je Version, nur für Treffer, die die Größenregel klein nennt; die Streckung (Konzept 08,
   „Die Stufen“, Zeile „Streckungsbaustein“: Nach einer Auslöseraktion ruht die übrige eigene Abwehr, bis ihre Wirkung
   laut Wirktext ausläuft) und die Reprisal-Rückhaltung für einen angekündigten Raidwide gelten weiter.
3. *„Unbewertet heißt beim Tank die alte Abwehr – die kann Unverwundbarkeit oder Living Dead ziehen."* Widerlegt am
   Optionstext: Die Unverwundbarkeit gegen einen gemessenen Tankbuster gibt einer ungemessenen Aktion nichts („An
   unmeasured cast or a first-seen marker gets nothing“); die alte Abwehr nimmt Minderungen.

### Verworfen

- *Die erste neue Messung ersetzt den alten Wert:* gerechnet 6–9 % falsch ausgelassener Schutz bei Stacks und Messungen
  ohne Synchronisation.
- *Gleiche Zahl neuer Messungen ersetzt:* bei Stacks schlechter als ohne Revision (3,8 % gegen 2,2 %).
- *Nur Regel 5, ohne klaren Abfall:* lässt einen entschärften festen Treffer so lange Abklingzeiten binden, wie die alte
  Version Messungen hatte – in Beispiel 2 ohne Aufnahme bei zehn alten drei Unverwundbarkeiten ohne Not statt einer.
- *Nie senken, nur bestätigen:* sicher, aber gegen seine Bedingung, dass alte Daten nicht dauerhaft unwidersprochen
  bleiben; ein abgeschwächter Treffer spart dann nie wieder eine Abklingzeit.
- *Gleitendes Maximum, Verfall nach Zeit:* feste Zahlen, und ein selten gespielter Inhalt verlöre seine Werte ohne
  Gegenbeobachtung.
- *Nach einem Patch alles unbewertet, auch schützend:* In Beispiel 2 spräche das alte 1000 % nicht mehr für die
  Unverwundbarkeit – richtig für die entschärfte Aktion, tödlich für jede, die der Patch nicht änderte; kostet bei jedem
  Hotfix jede Minderung neu, und das „Anwenden der bisherigen Erkenntnisse" seines Auftrags fiele ganz weg.
- *Unverwundbarkeit auf Verdacht für einen unbekannten oder geänderten Cast, damit Beispiel 1 keinen Tod kostet:* Sie
  ginge auf jeden neuen Cast und fehlte dem echten One-Shot danach; der Optionstext nimmt ungemessene Aktionen deshalb
  aus.
- *Ein Abdruck der Blattzeile (Wirkzeit, Form, Reichweite), der eine Änderung vor dem Einschlag zeigt:* Er zeigt eine
  Bearbeitung, nicht ihre Richtung. Einsparend ist nach einem Versionssprung ohnehin alles übernommen (Regel 4);
  schützend darf er nichts wegnehmen (Beispiel 2, die erste Unverwundbarkeit); hinzufügen könnte er nur eine
  Unverwundbarkeit auf Verdacht.
- *Sauber heißt ohne Barriere:* nicht nötig, weil der geschluckte Teil gemessen wird; in einer Gruppe mit Schilden
  bestätigte sonst kaum eine Landung einen Wert (Abschnitt „Der geschluckte Teil eines Treffers“).
- *Messung ohne Synchronisation ablegen und nur einsparend übergehen:* Begründung in Regel 8.
- *Revision je Gebiet:* Das Spiel sagt nicht, welchen Inhalt ein Patch berührt.
- *Ein Knopf „nach Patch neu prüfen":* Die Revision erkennt den Patch selbst (A173).
- *Entfernen und Eintippen in der Anzeige:* Begründung in Regel 10.

### Was gegen die Regeln spricht

- *„Regel 4 kostet nach jedem Hotfix Abklingzeiten."* Je kleiner Aktion einmal, bis zur ersten sauberen Messung –
  dasselbe, was RSR vor der Tabelle bei jeder Aktion tat. Dagegen steht der erste Cast nach einem Patch, der eine Aktion
  stärker macht: gerechnet 8,3 % falsch ausgelassener Schutz ohne Regel 4, 0 % mit ihr. Die Antithese hält für den
  Schaden, nicht für das Überleben.
- *„Kein Verfahren rettet den Tank in Beispiel 1."* Zutreffend für den ersten Cast; die Regeln sagen nichts anderes. Er
  sorgt dafür, dass es bei einem Tod bleibt, auch ohne Liste und Marker, solange der Wirkende selbst trifft oder sein Helfer den Namen des Casts trägt (A452, A454).
- *„Regel 5b senkt einen Stack, der nur zufällig fest aussah."* Zutreffend; gerechnet 3,0 % statt 2,4 % falsch
  ausgelassener Schutz je Cast nach einer Abschwächung, unter den 5,5 %, die RSR jeder neuen Aktion zumutet.
- *„Ein übernommener hoher Tankbusterwert zieht die Unverwundbarkeit ohne Not."* Beim ersten Cast, unvermeidbar
  (Beispiel 2); danach beenden es die Aufnahme oder, ohne sie, Regel 5b mit Landungen, die nicht unter Hallowed Ground
  oder Superbolide liegen (Abschnitt „Die Regeln“; bei einem Eintrag aus der alten Datei der gleichbleibende Abfall).
- *„Die Spielversion ist eine Werkzeugquelle; verschiebt ein Patch das Feld, liest RSR Unsinn."* Eine leere oder nicht
  wohlgeformte Zeichenkette gilt als nicht lesbar (Regel 7: schützend); eine wohlgeformte, die sich über einen Patch nicht
  ändert, wäre nicht erkennbar, und alte Werte sparten weiter [Schätzung: unwahrscheinlich, weil das Feld die Version der
  Spieldateien trägt]; eine zufällig wechselnde wäre ein
  Sprung je Start und hält alles im Zustand übernommen – schützend, und im Protokoll sichtbar. Im Spiel belegt (A475):
  Vor dem Login ist das Feld nicht lesbar, und die Tabellen laden ohne Version; jede Messung liest sie neu, nach dem
  Login ist sie lesbar, und Messungen gibt es erst im Spiel.
- *„Der geschluckte Teil hängt an einer Liste des Clients, die für andere Mitglieder nur ein fremdes Werkzeug belegt."*
  Zutreffend; führt der Client sie nicht, wird aus jeder solchen Messung eine unsaubere Untergrenze (Abschnitt „Der
  geschluckte Teil eines Treffers“, *Falsifikation*), und nichts Falsches spart Schutz ein.
- *„Ein Schlafversuch auf eine immune Art kostet einen Heil-GCD."* Nur wo kein Heilen fällig ist und niemand in
  Gefährdungsklasse 1 steht; sonst kostet er Schaden, nicht Leben.
- *„Ein eigenes Format je Speicher ist viel Code; jeder Fehler darin gefährdet alle gelernten Werte."* Zutreffend; daher
  die Stufe (1) ohne Verhaltensänderung, die unberührte alte Datei, die Invarianten beim Speichern und das Prüfskript.

**Gegenhypothesen.** *Kein Defekt:* widerlegt. Die Sperren verhindern ihre eigene Prüfung (Abschnitt „Bestand“). Ein
Messverfahren, das die Werte nicht führen, schadet: Werte, die vor A441 unter Minderung gemessen waren, las RSR ein
zweites Mal gemindert – Seelenüberfluss, gespeichert mit 25 %, unter 10 % fremder Minderung als 22,5 %; gerechnet ließe
die Größenregel bei gesunder Gruppe die eigene Minderung aus, und der Treffer käme mit rund 32 % an (A446). Seine Prüffälle legten
drei Defekte des damaligen Codes frei: Ein ungelisteter Tankbuster ohne Marker wurde nie gemessen, eine Fläche unter
Unverwundbarkeit nicht aufgenommen, und eine Messung ohne Stufensynchronisation wurde abgelegt (A452). *Option falsch:*
geprüft an den Alternativen unter „Verworfen“, gerechnet am Modell. In einer Lage sind zwei verworfene Regeln für das
Überleben besser: Nach der Abschwächung eines Stacks lässt „nie senken“ nichts und Regel 5 allein 2,4 % statt 3,0 % Schutz
falsch aus. Dagegen steht, was sie binden: in Beispiel 2 drei Unverwundbarkeiten ohne Not statt einer, die dem nächsten
tödlichen Treffer fehlen, und „nie senken“ hält den alten Wert für immer. *Ausgeliefert, und nichts ändert sich:* hält für den ersten Treffer jeder umgebauten Aktion (Beispiel 1),
für Änderungen am Server ohne neue Clientversion und für Einträge, die nie wieder gespielt werden; alle drei wirken nur,
wo gespielt wird, und dort misst RSR. Für einen ungelisteten Tankbuster ohne Marker hält sie noch, wo ein unsichtbarer
Helfer den Treffer unter anderem Namen als dem des Casts bringt.

### Am Code geprüft

Aussage für Aussage, statisch (Selbstprüfung, kein unabhängiges Audit):
- Lade- und Speicherweg je Speicher über `OtherConfiguration.Files` (`LearnedFile`; die Marker- und Sperrspeicher als
  `LocalFile` ohne Zusammenführung, mit Sicherung).
- Leser je Speicher wie in der Tabelle: Fläche über `AreaShareNow` (A441, A446), Tankbuster über `PredictedShare`, Schlaf
  über `SleepInterruptWatch`, DoT über `DotOnParty.Learned`, Serie über `HitSeries`, Pyretisch über `ActionPenaltyWatch`.
- „Unbewertet schützt" je einsparendem Leser: Größenregel (`AreaCastIsWorthMitigating`: ohne Wert `true`),
  BossModReborn-Raidwide (`BmrRaidwideIsSmallListedCast`: ohne Wert nicht gehalten), angekündigter Treffer klein (ohne
  Wert `false`), Tankbuster-Plan (Text von „Spend only …“: „against a measured tankbuster“; die Unverwundbarkeit ebenso:
  „An unmeasured cast or a first-seen marker gets nothing“), Hilfe für den anderen Tank
  (`MeasuredHitCallsForNoHelp` nur über `AimedTankbusterLeaves` mit Messwert).
- Beispiel 1: `TankbusterTable.Record` legt auch einen Treffer über der ganzen Gesundheit und einen tödlichen ab; der tödliche zählt als
  unsauber und bestätigt nichts. Der Wert fällt nur über eine Widerlegung (Stufe 3). `TankbusterForecast` nimmt einen Cast, der gelistet oder gelernt ist (`IsLearned`), auch einen, der
  nur als Wirken auf das Ziel gelernt ist (`TankbusterReading.AimedOnly`, A452), dann ohne Zurückhalten (`Announced`).
- Beispiel 2: Aufnahme bei `RecordCastingArea` und mindestens vier Mitgliedern, wenn jedes erreicht ist
  (`reachedMembers == partyMemberCount`, auch unter Unverwundbarkeit über `ReachedTarget`, A452). Gemessen wird in
  derselben Landung (`Contains` nach `Add`). `PredictedShare` und `IsLearned` geben für eine Aktion der Flächenliste 0
  und `false` zurück, außer sie traf zuletzt nur Tanks (`TankbusterReading.TankOnly`).
- Stufensynchronisation: `DataCenter.OutOfSyncReason` (über der Stufe des Inhalts, in der offenen Welt über der des Wirkenden, oder Gruppe ohne Beschränkung) an
  allen Messstellen, die eine Größe ablegen (A452, A466).
- Sauberkeit: Schadensplus am Gegner (`CarriesDamageUp`) und Verwundbarkeit (`CarriesVulnerabilityUp`) an beiden
  Messstellen lesbar; die Barriere (`GetObjectShield`) braucht weder sie noch die Grenze aus A298, die den Treffer gegen die
  Maximalgesundheit hält (`Watcher.NoteAreaHit`).
- Schlaf vor Heilung in der GCD-Folge (`CustomRotation_GCD`: Notfall, Unterbrechung, `StopEnemyCast`, dann Heilung).
- Stufe 1 (A456): `OtherConfiguration.RevisedStore` – Laden mit `.bak`, Übernahme, Übergang, Messung,
  Zusammenführung, Invarianten, Schreiben mit Rücklesen; `LearnedFile` mit Revision und `.bak` für alle gelernten
  Speicher; die Schreiber über `MeasureAreaShare` (in `Watcher`) und `MeasureTankbuster`
  (`TankbusterTable.Store`); `check_learned_writes.py` hält fest, dass niemand sonst die beiden Tabellen schreibt.
  Zählungen gibt es bei Fläche und Tankbuster ab Stufe 1, bei Serie und Pyretisch mit ihren Stufen; alte Einträge
  zählen als eine Messung.
- Im Spiel beobachtet (A475, Upload vom 01.11.2026): Das Feld der Spielversion ist lesbar, sobald er eingeloggt ist;
  vor dem Login steht „NOT READABLE“ in der Kopfzeile, und die Messungen danach tragen die Version (Abschnitt „Stufe 1“,
  „Im Spiel belegt“).

Prüfgrad: statisch am Code und an den Quellen, Modell gerechnet, die Barriere an seinen ACT-Mitschnitten gemessen;
Stufen (0) bis (7) gebaut und kompiliert (A452, A456, A481, A492, A493, A494, A496, A1047, A1048, A1049, A1050); der
Code der Stufen 1 bis 4 außerhalb des Spiels gegen die Läufe des Modells geprüft, der Stufen 6 und 7 gegen ihre Orakel
(`revision_harness/run.sh`: `Markers.cs`, Fälle „PENALTY“ und „passthrough“) und ihre Verdrahtung durch
`check_learned_writes.py`; im Spiel beobachtet ist Stufe 1 (A475); ob Senkung, Sperrversuche und Anzeige im Spiel gegriffen haben, hält kein Archiveintrag fest (unbelegt).

## Betroffene

**Endnutzer.** Flächen, Tankbuster und gezielte Treffer auf Nicht-Tanks werden nach ihrem gemessenen Anteil abgewehrt:
Bagatellflächen verbrauchen keine Abklingzeiten, die beim nächsten großen Einschlag fehlten, eine Aktion ohne Messung
gilt als lohnend, und in wiederholten Inhalten ist der Weg dorthin einen Durchlauf lang (Abschnitte
„Die Werte und ihr Schutz“, „Die Tankbuster-Tabelle“, „Die Tabelle gezielter Treffer auf Nicht-Tanks“). Je gegnerisches
Flächenwirken zeigt eine Quelle seine Form, und eine Projection von Splatoon, die einem Omen widerspricht, sperrt RSR
(Abschnitt „Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)“). Nach einem Patch gelten
gelernte Werte schützend weiter, bis die laufende Version sie bestätigt oder widerlegt; je Sperre und Version kostet ein
Schlafversuch einen GCD, und ein gelerntes Pyretisch-Wirken hält Zauber zurück, bis es widerlegt ist (Abschnitt
„Stufe 4: Sperren nach Regel 6“). Das Listenfenster zeigt die gelernten Tabellen mit Wert und Zustand (Abschnitt
„Stufe 5: Anzeige (Regel 10)“).

**Autoren abgeleiteter Rotationen.** `HostileCastingArea` bleibt unverändert — Typ, Format und
Signatur. Die Ergänzung ist additiv; wer sie nicht liest, merkt nichts.

**Upstream-Pflege.** Die Eingriffe in Upstream-Code nennen die Abschnitte, die sie tragen – darunter
`Watcher.ActionFromEnemy`, `DataCenter.IsHostileCastingArea` und Upstreams Listenfenster (Abschnitt
„Stufe 5: Anzeige (Regel 10)“).

## Offene Punkte

Offene Punkte stehen in `TODO.md`; jeder Eintrag zu diesem Konzept endet mit der Zeile „Konzept 13, „<Abschnitt>““, und
die Stelle im Abschnitt nennt ihn mit seinem Vermerk und Titel.
