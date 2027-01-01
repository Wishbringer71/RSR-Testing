# 22 · Masked Carnivale

**Leitfrage:** Mit welchem Set und welcher Wahl der Zauber geht der Blaumagier eine Stufe des Masked Carnivale an?

Nur der Blaumagier spielt das Masked Carnivale. Wertregel, Mondflöte, Synergien und der Verbesserer des Sets, auf denen
dieses Konzept aufbaut, stehen in `01-jobs.md`, Abschnitt „BLU". Ordnung der Konzepte: `20-concept-order.md`.

## Anforderungen und tragende Annahmen

Die Regeln dieses Konzepts, die ins Spielgeschehen eingreifen, mit ihrer Herkunft, ihrem prüfbaren Kriterium und dem
Weg, auf dem ein Lauf sie bestätigt oder widerlegt. „Unbelegt“ heißt: Das Konzept nennt keinen Messweg.

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| M1 | Seine Frage (03.11.2026), ob ein Set vor dem Betreten so aus bekannten Zaubern optimiert werden kann, dass es die besten Gewinnchancen hat | Das Fenster nennt für die gewählte Stufe jeden Punkt der Führer und jeden Mechanik-, Schwäche- und Abdeckungspunkt mit dem gelernten Zauber, der ihn deckt, oder als fehlend; „Apply“ schreibt die Punkte nur auf seinen Klick und ersetzt keinen Zauber des Grundsets | „Satz je Stufe aus den Stufenführern“, „Zauber für die Mechanik aus dem Fließtext der Führer“, „Jeder Gegner braucht einen Zauber, der ihn trifft“, „Schwäche und Immunität der Stufe“, *Vor dem Kampf, der Satz der Stufe* | A627, A647, A762, A1354, A1355 | unbelegt |
| M2 | Sein Set bleibt seins (meine Ableitung, A510) | Ohne seinen Klick ändert RSR das Set im Masked Carnivale nicht | „Masked Carnivale: die Stufe und ihre Gegner“ | A510 | unbelegt |
| M3 | „nutze alle gelernten spells optimal aus, suche synergieeffekte“ (03.11.2026; Konzept 01, „Anforderungen und tragende Annahmen“) | Gegen ein Ziel mit Schwäche geht der gelernte Füllzauber seiner Schwäche, wo er mehr Schaden je GCD bringt als Schallwelle; gegen ein immunes Ziel geht kein Zauber dieses Elements oder dieser Angriffsart | „Schwäche und Immunität der Stufe“, *Im Kampf* | A647 | Schwächefaktor über `OwnHitWatch` (*Messung*) |
| M4 | keine eigene; der Text der Einstellung ist der Maßstab (`.claude/rules/archiv-todo.md`: Defekt ist, was vom Einstellungstext abweicht) | Eine Kontrollsperre greift nur gegen einen Gegner, den das Blatt als immun führt; die Immunitätssperre sperrt keine Unterbrechung gegen einen dafür anfälligen Gegner | „Die Kontrollfelder bedeuten Immunität“, „Schwäche und Immunität der Stufe“, *Im Kampf* | A762, A1127 | erste Hälfte unbelegt; zweite: „interrupt on an immune enemy“ im `DefenseTrace.log` (A1353) |

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *Index + 1 ist die Stufe* (`AozContentData.SelectedContentIndex`, ein Schluss; „Satz je Stufe aus den Stufenführern“,
  *Die Stufe*). Stimmt es nicht, steht der Name der falschen Stufe im Fenster neben dem der Einweisung, und „Apply“
  schreibt nur auf seinen Klick. Lauf: der Name im Fenster gegen den der Einweisung; die Spurzeile „carnivale briefing“
  nennt die Gegner aus den Blättern neben den Ids der Einweisung.
- *Eine Schwäche verdoppelt den Schaden* (Blue Academy, Community-Quelle; „Schwäche und Immunität der Stufe“, *Die
  Tatsache*). Stimmt es nicht, wiegt RSR einen Zauber der Schwäche falsch, bis `OwnHitWatch` den Faktor nach dem ersten
  schwachen Treffer neben einem einfachen misst (*Messung*).
- *Die Kontrollfelder bedeuten Immunität* (37 von 38 Aussagen zweier Quellen; „Die Kontrollfelder bedeuten Immunität“).
  Stimmt es nicht, sperren die eingeschalteten Kontrollsperren die anfälligen Gegner. Lauf: unbelegt.
- *Das Spiel unterbricht einen stichimmunen Gegner mit Spucksardine* (die Führer der Stufen 2 und 9 setzen es voraus;
  „Schwäche und Immunität der Stufe“, *Im Kampf*). Stimmt es nicht, kostet es einen GCD je Gegnerart und
  Sitzung („Was die Immunitätssperre nicht sperrt“, *Selbstprüfung*). Lauf: die Zeilen „interrupt on an immune enemy“ im
  `DefenseTrace.log`.
- *Was das Spiel für Burst des Forefather meldet,* ist unbelegt („Die Kontrollfelder bedeuten Immunität“, *Grund, am
  Fall*); davon hängt ab, ob die Unterbrechungssperre dort etwas bewirkt. Lauf: der Unterbrechbarkeitswert des laufenden
  Zaubers je Ziel in der Spur.

## Masked Carnivale: die Stufe und ihre Gegner

Seine Frage (03.11.2026): ob ein Set vor dem Betreten so aus bekannten Zaubern optimiert werden kann, dass es die besten
Gewinnchancen hat. RSR stellt den Satz aus Daten zusammen, die der Client schon liefert, und schreibt ihn nur auf seinen
Klick ins Set (Abschnitt „Satz je Stufe aus den Stufenführern“). Der Verbesserer des Sets schreibt im Masked Carnivale
nie (diese Regel und die Sitzungsregel nach einer eigenen Änderung des Spielers: Konzept 01, BLU,
„Alle gelernten Zauber nutzen: das Set“). Grund für das Masked Carnivale (meine Ableitung, A510): Ein für die Stufe nach
dem Element gewählter Zauber, etwa Wasserkanone gegen Zipacna (Stufe 3, schwach gegen Wasser), wäre für den Verbesserer
ein ersetzbarer Füllzauber, und Schallwelle träfe dort womöglich einen immunen Gegner.

- *Die Stufe:* Die Einweisung (`AgentAozContentBriefing`, FFXIVClientStructs b69073a) führt die gewählte Stufe
  (`SelectedContentIndex`), ihre Gegner je Akt (`AozArrangementData`) und die Wochenaufgaben mit Bedingungen. Das Blatt
  `AOZContent` nennt je Stufe die drei Akte, ihren Kampftyp sowie Ideal- und Standardzeit.
- *Die Gegner:* RSR liest das Blatt `AOZContentBriefingBNpc` (`MaskedCarnivaleHelper`, aus Upstreams Umbau a09dc9257).
  Es führt je Gegner Schwäche und Immunität gegen Element und Angriffsart (Abschnitt „Schwäche und Immunität der Stufe“)
  und zehn Kontrollfelder, die trotz ihres Namens „…Vuln“ Immunität bedeuten (Abschnitt
  „Die Kontrollfelder bedeuten Immunität“, A762). Die Einweisung im Spiel zeigt dieselben Daten.
- *Die Gegner einer Stufe stehen in den Blättern* (A627, A647): `AOZContent` (die Zeile, deren Order die Stufe ist)
  nennt je Akt Kampftyp und Zeile – Kampftyp 1 eine Gruppe in `AOZArrangement` (Unterzeilen mit
  `AOZContentBriefingBNpc`), 2 und 3 einen Boss in `AOZBoss` (Werkzeugquelle BlueMageSetBuilder 213d3d9, dort gegen die
  Stufennamen geprüft). Die Wahl nach Widerständen hängt damit nicht an den Ids der Einweisung
  (`AozArrangementData.Enemies`), deren Bedeutung FFXIVClientStructs nicht nennt; die Messzeile „carnivale briefing"
  (A511) bleibt als Gegenprobe und nennt neben den Ids der Einweisung die Gegner, die RSR aus den Blättern liest.
- *Die Wahl:* je Akt die gelernten Zauber nach Wert gegen diese Gegner. Schwäche zählt hoch, Immunität fällt weg, jeder
  Gegner braucht einen Zauber, der ihn trifft. Dazu, was die Führer für die Mechanik der Stufe nennen: Unterbrechung mit
  Spucksardine, Stimme des Widders mit Ultravibration („Vibe Check“), Heilung, Abwehr. Ketten aus der Synergietabelle
  behandelt der Abschnitt „Kontrollketten im Satz“.
- *Wann:* Das Set wird geschrieben, solange die Einweisung offen und eine Stufe gewählt ist, vor dem Betreten, außerhalb
  des Kampfes. Ob das Spiel das Set in der Stufe selbst ändern lässt, ist unbelegt; RSR braucht es nicht.
- *Grenze:* Die Blätter beschreiben Widerstände, nicht die Mechaniken einer Stufe (etwa Reflexion oder ein Gegner, der
  zur Mitte zieht). Diese tragen die Stufenführer von Blue Academy (Abschnitt „Satz je Stufe aus den Stufenführern“).

## Satz je Stufe aus den Stufenführern

Solange die Einweisung des Masked Carnivale offen ist und ein Blaumagier spielt, zeigt das Fenster
„RSR - Masked Carnivale set" für die gewählte Stufe die Zauber, die der Stufenführer von Blue Academy (mage.blue) nötig
oder empfohlen nennt, und schreibt sie auf „Apply" ins aktive Set (A627).

- *Die Daten:* `carnivale_sets.py` liest die Führer (RoarkGit/Blue-Academy, Abschnitte „Required Spells" und
  „Recommended Spells") und die Zaubernummern (RoarkGit/Limited-Job-Data) in `CarnivaleSets.g.cs`: je Stufe die Punkte
  der Listen, je Punkt die genannten Zauber als Nummern in der Reihenfolge des Texts, ob er nötig oder empfohlen ist, ob
  er nur Beispiele nennt („such as") und ob er einen Füllzauber meint („filler"). Nur diese Tatsachen, kein Text: Blue
  Academy nennt keine Lizenz. Die CI hält das Lesen mit einem Selbsttest und jede Nummer gegen das Blatt
  `AozActionTransient`.
- *Die Zauber im Spiel:* Nummer → `AozActionTransient` (Spalte Number) → `AozAction.Action`; gelernt heißt, wie beim
  Verbesserer, freigeschaltet (`IsQuestUnlocked`) und auf der Stufe des Spielers verfügbar (`EnoughLevel`). Je Punkt
  gilt der erste gelernte der genannten Zauber. Ist keiner gelernt und nennt der Punkt eine Art, deckt ihn ein gelernter Zauber derselben Art
  (*Ersatz derselben Art*). Was keiner deckt, zeigt das Fenster als fehlend mit den Namen.
- *Ersatz derselben Art* (`BlueMageCarnivaleSet.StandIn`, A1354): Der Generator liest die Art des Punkts und den Zauber, der sie
  zeigt – den ersten nach „such as“, sonst den ersten des Punkts. Ein Zauber, der ihn selbst außer Gefecht setzt
  (Selbstzerstörung, Schlussstich), ist nie Ersatz.
  - *Füllzauber* („filler“): Schaden im Wirktext, dieselbe Abklinggruppe, höchstens dieselbe Abklingzeit, dasselbe Element; ohne
    Element auch dieselbe Schadensart (physisch oder magisch). Zeigt der Punkt einen Sofortzauber, muss der Ersatz einer
    sein. Gewählt wird die meiste Potenz je Zeit, zuerst unter denen im Set.
  - *Betäubung* („Stun spell“): der Betäubungszauber mit der längsten Betäubung.
  - *Heilung* („healing spell“): ein Heilzauber ohne eigene Abklingzeit und ohne Schaden, mit der meisten Heilpotenz je Zeit unter
    Äther-Mimikry: Heiler.
  - *Physische Fähigkeiten* („physical OGCD“): jede gelernte, denn der Führer der Stufe 32 will so viele wie möglich.
  - Eine Art, die der Generator nicht kennt, deckt nur ein genannter Zauber; er meldet sie beim Erzeugen. Am Stand 0f5aaf1 ist das
    keine; „death spells“ (Stufe 5) steht ohne „such as“ und nennt 1000 Nadeln und Verhängnis selbst.
  - *Im Kampf:* Stufe 32 verlangt „Filler physical spell, such as Goblin Punch“, weil man beim Kreisen um Goldor nur Sofortzauber
    wirkt und er sich gegen Magie immun macht. Blutsauger (Magie, 2,0 s Wirkzeit) hat dieselbe Abklinggruppe und
    dasselbe leere Element; als Ersatz fiele beim Kreisen kein Schaden. Jetzt meldet das Fenster Goblingruß als fehlend: Der
    einzige andere physische Sofortzauber ist Spucksardine mit Potenz 10, und sie steht als eigener Punkt da. Stufe 12
    verlangt eine Betäubung, etwa Verwirrung; ein gelernter Bombenwurf deckt sie. Stufe 28 nennt Heiligenstrahl oder
    einen Feuer-Füllzauber; ohne beide Beispiele kommt jetzt ein Feuerzauber statt irgendeines Zaubers ohne Element.
  - *Optionen:* (0) Nullvariante: nur Element und Abklinggruppe, mit den drei Fehlgriffen oben. (a) Nur genannte Zauber: Wer
    Wasserkanone nicht hat, bekäme trotz gelernter Proteische Welle keinen Wasserzauber. (b) Je Stufe eine Handliste:
    veraltet mit dem nächsten Zauber. (c) Gewählt: die Art aus dem Führer, der Ersatz aus Wirktext und Blatt.
  - *Falsifikation:* *Kein Defekt, er hat alle Zauber:* Dann ändert sich nur bei den physischen Fähigkeiten etwas; das
    Fenster ist für den da, dem welche fehlen. *Option falsch, der Ersatz ist schlechter als keiner:* Er steht mit dem Namen
    des Vorbilds im Fenster und kommt nur auf seinen Klick ins Set. *Nichts ändert sich:* wenn der genannte Zauber gelernt
    ist.
- *Die Stufe:* der Eintrag, den die Einweisung gewählt hat (`AozContentData.SelectedContentIndex`, als Stufe Index + 1
  gelesen – ein Schluss), mit dem Namen der Stufe aus `ContentFinderCondition` (Inhaltstyp Masked Carnivale, nach Inhalt
  geordnet) in der Sprache des Clients, damit ein Fehlgriff neben dem Namen der Einweisung sichtbar ist; zwei Knöpfe
  wechseln die Stufe.
- *Schreiben:* auf „Apply", außerhalb des Kampfes, nicht zwischen Gebieten, ein Platz je Bild über
  `AssignBlueMageActionToSlot` mit Rücklesen, wie der Verbesserer. Nötige Zauber zuerst, dann empfohlene; was schon im
  Set steht, bleibt, wo es steht. Erst freie Plätze, dann vom letzten Platz an rückwärts jeder Platz, dessen Zauber
  weder ein Punkt der Stufe nennt noch der Vorschlag enthält (`FreeSlot`, A627). Lehnt das Spiel einen Platz ab, hält das
  Schreiben mit einer Meldung im Fenster an. „Apply“ gilt dem Verbesserer als Änderung des Spielers (A510; Abschnitt „Masked
  Carnivale: die Stufe und ihre Gegner“), und das Set für die Stufe bleibt stehen.
- *Ein Auswahlmaß* (`BestOf`, A1812): Ersatz und Grundset wählen unter den gelernten Zaubern gleich – einer, der schon im Set steht,
  geht jedem anderen vor, sonst der mit dem größten Wert; was einen Zauber geeignet macht, bringt die Frage mit.
- *Das Grundset* (`AddBasics`, A1355): Die Führer setzen das Set der Grundlagenseite voraus und nennen es nicht – Äther-Mimikry,
  ein Heilzauber, ein magischer und ein physischer Füllzauber, Spucksardine (Blue Academy, „Basics“: „At minimum you should
  have these on your bar“; „If a stage requires specific spells it will be mentioned on its guide page“). Jede dieser fünf Arten, die
  noch kein Punkt der Stufe deckt, ist deshalb ein eigener, empfohlener Punkt des Vorschlags: mit dem besten Zauber der
  Art, der schon im Set steht, sonst mit dem besten gelernten. Damit ersetzt „Apply“ ihn nie, und fehlt er, kommt er
  hinein. Der beste ist der mit der meisten Potenz oder Heilpotenz je Zeit; die Heilpotenz gilt unter Äther-Mimikry: Heiler,
  die das Grundset vorsieht: Vitakupo 500 vor Exuviation 300. Weißer Wind nennt keine Potenz und kostet laut Grundlagenseite 1500 MP
  je Wurf; er ist der letzte.
- *Was weicht:* Bei jedem Punkt, den „Apply“ hinzufügt, nennt das Fenster vorher den Zauber, den er ersetzt, mit dem Platz;
  gerechnet mit derselben Platzsuche, die dann schreibt. Platz bleibt immer: Die Führer nennen je Stufe höchstens zehn
  verschiedene Zauber (Stufe 32), dazu kommen höchstens sechs Elemente und fünf Arten des Grundsets, bei 24 Plätzen.
  Abdeckungs- und Kettenpunkte (höchstens zwei Zauber je Kette) stehen nur auf Stufen, deren Führer
  höchstens einen Punkt nennt („Kontrollketten im Satz“).
- *Abdeckung am Vorschlag gemessen* (`AddCoverageFillers`): Ein Gegner gilt nur als getroffen, wenn ein Zauber des Vorschlags ihn verletzt,
  nicht irgendeiner im Set, denn den kann „Apply“ ersetzen. Verletzt ihn einer, der schon im Set steht, wird er der Punkt und
  bleibt; sonst der beste gelernte.
- *Optionen zum Schreiben:* (0) Nullvariante: Das Fenster zeigt nur, er setzt jeden Zauber von Hand. (A) Der Satz
  ersetzt das Set ganz: Heilung und Grundset fielen heraus, wo die Führer sie voraussetzen. (B) Was kein Punkt nennt, weicht
  vom letzten Platz an: Steht auf Stufe 30 bei vollem Set Vitakupo hinten, ersetzt „Apply“ ihn, und gegen Siegfried fehlt die
  Heilung. (C) Wie (B), das Grundset nur gesperrt: Fehlt eine seiner Arten, sagt es niemand. (D) Gebaut: das Grundset als
  Punkte. *Abwägung im Kampf:* (D) stärkt: Ein Klick setzt die Stufe, Heilung und Unterbrechung bleiben oder kommen dazu.
  Schwäche: bis zu fünf Zeilen mehr im Fenster. Chance: Das Rücklesen fängt einen abgelehnten Platz. Bedrohung: Ein Zauber, den weder
  Grundset noch Punkt nennt, den er aber braucht, weicht bei vollem Set; das Fenster nennt ihn vor „Apply“. Es überwiegt (D).
- *Falsifikation des Grundsets:* *Kein Defekt, 24 Plätze reichen:* Der Satz einer Stufe hat weit weniger Punkte als Plätze; ein Set, das er
  für Raids gefüllt hat, ist trotzdem voll, und dann weicht der letzte Platz. *Option falsch, er will den Zauber nicht:*
  Nichts geschieht ohne seinen Klick, und danach kann er den Platz selbst ändern. *Nichts ändert sich:* wenn das Grundset vorn
  im Set steht oder Plätze frei sind; dann zeigt das Fenster nur, dass es da ist.
- *Im Kampf:* Er öffnet die Einweisung für Stufe 26, das Fenster nennt Exuviation und Eerie Soundwave als nötig,
  Plaincracker als empfohlen; zwei stehen im Set, Eerie Soundwave fehlt, „Apply" setzt ihn auf den letzten Platz mit
  einem Füllzauber, den die Stufe nicht nennt. Ohne ihn bleibt der Mirrorknight in Akt 1 unter Alternate Plumage
  „functionally invulnerable to damage" (Führer zu Stufe 26), und die Stufe ist nicht zu gewinnen.
- *Optionen:* (0) Nullvariante: RSR schlägt nichts vor, er baut das Set nach dem Führer von Hand. (A) Nur aus den
  Blättern wählen: Sie tragen Widerstände, keine Mechanik (*Grenze* unter „Masked Carnivale: die Stufe und ihre Gegner“)
  – Eerie Soundwave gegen Alternate Plumage stünde nicht darin. (B) Gebaut: die Listen der Führer, ergänzt um Schwäche-,
  Mechanik- und Abdeckungspunkte, geschrieben nur auf seinen Klick. (C) Ohne Klick schreiben: verworfen, sein Set bleibt
  seins (M2).
- *Abwägung im Kampf:* (B) stärkt: Jede Stufe beginnt mit den Zaubern, die der Führer nötig nennt, und das Fenster
  nennt, was fehlt. Schwäche: Er liest den Führer nicht mehr selbst und sieht nur dessen Zauber, nicht den Ablauf der Stufe. Chance: Ein neuer
  Führer kommt mit dem nächsten Lauf des Generators. Bedrohung: Der Führer veraltet (*Gegenthese 1*). (0) hängt an
  seinem Nachschlagen – übersieht er Eerie Soundwave, ist Stufe 26 nicht zu gewinnen (*Im Kampf*); (A) verfehlt die
  Mechanik; (C) nimmt ihm sein Set. Es überwiegt (B).
- *Falsifikation (1), kein Defekt:* widerlegt durch Stufe 26 (*Im Kampf*). Hypothese (2) tragen *Gegenthese 1* und
  *Gegenthese 2*, Hypothese (3) *Gegenthese 3*.
- *Gegenthese 1 – Der Führer veraltet:* Blue Academy datiert jeden Führer mit Patch; der Generator liest den Stand
  seines Laufs, und die CI prüft nur die Nummern. Preis benannt: Ein neuer Führer kommt mit dem nächsten Lauf.
- *Gegenthese 2 – Die falsche Stufe:* Liest RSR den Index falsch, steht der Name der falschen Stufe im Fenster neben dem
  der Einweisung; „Apply" schreibt nur auf seinen Klick.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Er öffnet die Einweisung nicht als Blaumagier oder klickt nie.
  Dann bleibt sein Set, wie er es gebaut hat.

## Schwäche und Immunität der Stufe

Im Masked Carnivale zählt RSR, wogegen ein Gegner schwach oder immun ist – im Kampf bei der Wahl des Füllzaubers, vor
dem Kampf im Satz der Stufe (A647).

- *Die Tatsache:* Das Blatt `AOZContentBriefingBNpc` führt je Gegner Schwäche (20) oder Immunität (21) gegen die sechs
  Elemente und die Angriffsarten Hieb, Stich, Schlag und Magie. Eine Schwäche verdoppelt den Schaden dieses Elements
  (Blue Academy, „Basics", Community-Quelle; die Blätter nennen keine Zahl). RSR misst den Faktor selbst (*Messung*) und
  rechnet mit 2, bis er gemessen ist.
- *Im Kampf:* Ein Füllzauber zählt mit seiner Potenz mal dem Faktor des Ziels für ihn – 0 bei Immunität gegen sein
  Element oder seine Angriffsart, der gemessene Schwächefaktor bei Schwäche, sonst 1 –, Schallwelle ebenso. Steht das
  Ziel einem Zauber schwächer gegenüber als Schallwelle (Schwäche gegen ihn, nicht gegen Wind), entfällt die Bedingung
  der gleichen Wirkzeit: Ein doppelter Treffer wiegt den kleineren Webraum auf; der Preis ist eine Fähigkeit, die einen
  GCD später gewoben wird. Gegen Zipacna geht Wasserkanone, gegen den Marshmallow ein gelernter Eiszauber im Set
  (Rechnung unter *Grund, am Fall*). Die Immunitätssperre liest Element und Angriffsart; ihr Text („immune to that
  aspect") meint den Zweck, keinen Schaden an einen immunen Gegner zu verschwenden.
- *Was die Immunitätssperre nicht sperrt* (A1353): Schwäche und Immunität gegen Element und Angriffsart sagen etwas über
  Schaden; für Wirkungen führt das Blatt eigene Felder (Abschnitt „Die Kontrollfelder bedeuten Immunität“). Frei sind deshalb
  - Spucksardine auf einen Gegner, dessen laufenden Zauber das Spiel als unterbrechbar meldet;
  - jeder Zauber, dessen Wirktext keinen Schaden nennt, etwa Verwirrung oder Eichelbombe.
  - *Im Kampf:* Die Schleime der Stufe 2 und Guimauve (Stufe 9) sind gegen Stich immun und für Unterbrechung
    anfällig, und ihre Führer lassen Golden Tongue mit Spucksardine unterbrechen (Führer 02 und 09, 0f5aaf1). Mit der Sperre
    (ab Werk an) ging Golden Tongue durch, und ihr Schaden stieg. Als Schadenszauber bleibt Spucksardine gegen sie
    gesperrt: Sie träfe mit nichts.
  - *Stütze:* Der Magus (Stufe 24) ist gegen Magie immun und laut Blatt anfällig für Verlangsamung und Blindheit. Beides setzt
    ein Blaumagier nur mit magischen Zaubern (Wirktexte aller 124, 23.12.2026); wären Wirkungen mit gesperrt, sagte das Blatt
    dort nichts.
  - *Selbstprüfung:* Das Spiel meldet eine geglückte Unterbrechung als Effektart 76 (27 Mitschnitte, Zwischenruf und
    Haarscharfer Schuss auf wirkende Gegner: 68-mal gemeldet, danach kam ein Zauber durch; 28-mal nicht gemeldet, danach
    kamen fünf durch). Trifft Spucksardine einen immunen Gegner während eines unterbrechbaren Zaubers ohne diese Meldung, gilt
    die Sperre für seine Art bis zum Ende der Sitzung wieder. Beides steht im `DefenseTrace.log`. Preis bei falscher
    Annahme: ein GCD je Gegnerart und Sitzung.
  - *Optionen:* (0) Nullvariante: Golden Tongue geht durch. (a) Unterbrecher immer freigeben: verworfen, Spucksardine ginge als
    letzter Füllzauber gegen die Schleime. (b) Die Sperre ab Werk aus: verworfen, Schadenszauber gingen gegen immune
    Gegner. (c) Gewählt: nach dem Zweck, mit Selbstprüfung.
  - *Falsifikation:* *Kein Defekt, ein anderer Zauber unterbricht:* Betäubungszauber unterbrechen die Schleime, Guimauve ist
    gegen sie immun. *Option falsch, die Immunität hebt auch die Unterbrechung auf:* dagegen die Führer und der Magus; sonst
    greift die Selbstprüfung. *Nichts ändert sich:* wenn Spucksardine nicht im Set steht; der Satz der Stufe nennt sie, und das
    Fenster nennt bei ihr keine Immunität mehr.
- *Grund, am Fall:* Ohne den Faktor vergleicht die Füllreihenfolge (Konzept 01, BLU, „Wert statt Reihenfolge“,
  *Füllreihenfolge (D5)*) jeden Füllzauber mit Schallwelle nach Potenz je Zeit, ohne das Ziel. Stufe 3, Zipacna (schwach
  gegen Wasser, immun gegen Erde): Wasserkanone (200, Wasser) verliert gegen Schallwelle (210, Wind), und die Regel
  verlangt auf einem Ziel dazu gleiche Wirkzeit (2,0 gegen 1,0 s, `Action.Cast100ms`) – RSR wirkt Schallwelle für 210 je
  GCD, wo Wasserkanone 400 trifft. Stufe 2, Akt 1, Arena-Marshmallow (schwach gegen Eis, immun gegen Wind): Schallwelle
  geht nicht (die Immunitätssperre), jeder Füllzauber verliert trotzdem den Vergleich gegen ihre 210, und als Rückfall
  käme Wasserkanone mit einfachem Schaden statt eines Eiszaubers mit doppeltem. Eine Immunitätssperre
  („Don't use aspected actions on enemies immune to that aspect", ab Werk an) nur nach Element ließe gegen die Schleime
  der Stufe 2 (immun gegen Hieb, Stich und Schlag) und Guimauve (Stufe 9, ebenso) Goblingruß (Goblin Punch, Schlag) als
  letzten Rückfall zu.
- *Messung:* `OwnHitWatch` trennt im Masked Carnivale die Treffer auf ein Ziel, das gegen den Zauber schwach ist, vom
  Schaden je Potenz und führt sie gesondert; der Schwächefaktor ist ihr Schaden je Potenz geteilt durch den der übrigen,
  je Stufe und Gebiet wie dieser. Der Schaden je Potenz selbst bleibt so der einfache, den 1000 Nadeln und der
  Raketenwerfer gegen den Füllzauber halten; gegen ein schwaches Ziel zählt der Füllschaden mit dem Faktor von
  Schallwelle auf ihm.
- *Vor dem Kampf, der Satz der Stufe:* Die Gegner je Akt liest RSR aus den Blättern (Abschnitt
  „Masked Carnivale: die Stufe und ihre Gegner“). Ein Element, gegen das ein Gegner der Stufe schwach ist und das kein
  Füllpunkt des Führers nennt, bekommt einen empfohlenen Punkt: der gelernte Füllzauber dieses Elements (ohne eigene
  Abklingzeit, mit Potenz im Wirktext) mit der meisten Potenz je Zeit, mit dem Gegner und dem Akt als Grund. Ist ein
  Gegner der Stufe gegen den Zauber eines Punkts immun, nennt das Fenster ihn dabei, außer der Zauber unterbricht oder
  macht keinen Schaden; der Punkt bleibt, weil der Führer
  Gründe kennt, die das Blatt nicht trägt (Stufe 28: der Feuerzauber gilt den Zombies, die erst im Kampf erscheinen,
  Durinn ist laut Blatt immun gegen Feuer). Erhebung am Blatt (07.11.2026): neue Punkte bekommen Stufe 7 (Wind, Feuer,
  Blitz), 8 (Wind, Feuer), 11 (Wind), 12 (Feuer neben dem Wasser des Führers), 17 (Blitz) und 21 (Feuer); Stufe 2, 3, 4,
  6, 20, 26 und 29 nennen alle Schwächen ihrer Gegner schon. Wind ist Schallwelle und steht meist schon im Set.
- *Optionen:* (0) Nullvariante: kein Faktor, die Füllreihenfolge nach Potenz je Zeit ohne das Ziel (*Grund, am Fall*).
  (A) „Only use actions of an aspect the enemy is weak to“ als einzige Regel (*Gegenthese 2*). (B) Der feste Faktor 2
  aus Blue Academy, ohne Messung. (C) Gebaut: Faktor 2, bis `OwnHitWatch` ihn misst, Immunität 0.
- *Abwägung im Kampf:* (C) stärkt: Gegen Zipacna trifft Wasserkanone 400 je GCD statt Schallwelle 210, gegen den
  Marshmallow ein Eiszauber doppelt. Schwäche: Bis zur Messung gilt die Annahme 2 (*Tragende Annahmen*). Chance: Die
  Messung je Stufe und Gebiet berichtigt einen falschen Faktor nach dem ersten schwachen Treffer. Bedrohung: Ohne die
  Bedingung gleicher Wirkzeit wird eine Fähigkeit einen GCD später gewoben. (0) verliert gegen schwache Gegner die
  Hälfte, (A) wirkt ohne Zauber der Schwäche im Set nichts Elementares, (B) bleibt falsch, wenn das Spiel anders
  rechnet. Es überwiegt (C).
- *Gegenthese 1 (kein Defekt, Schallwelle ist der Füllzauber):* Bei gleichem Faktor bleibt sie es. Widerlegt: Gegen
  einen schwachen Gegner trifft ein Zauber seiner Schwäche doppelt (*Grund, am Fall*, Zipacna); die Führer, die Zauber
  nennen, nennen den seiner Schwäche (Stufe 2: „use a spell that corresponds to each slime's weakness"). Die Führer der
  Stufen 7, 8, 11, 12, 17 und 21 lassen Schwächen aus; dafür setzt der Satz eigene Punkte.
- *Gegenthese 2 (Option falsch, „Only use actions of an aspect the enemy is weak to" reicht):* Die Einstellung (ab Werk
  aus) sperrt gegen einen Gegner mit Widerständen jeden Zauber, der nicht seine Schwäche trifft – ohne Zauber dieser
  Schwäche im Set wirkt RSR dann gar nichts Elementares. Der Faktor wählt den besten vorhandenen und bleibt, wo nichts
  trifft, bei Schallwelle. Die Einstellung bleibt für den, der es so will.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne einen Zauber der Schwäche im Set ändert sich im Kampf
  nichts; dafür schlägt der Satz der Stufe ihn vor, auf seinen Klick. Ohne Einweisung und ohne Klick bleibt sein Set.
  Ist der Faktor im Spiel nicht 2, misst RSR ihn nach dem ersten schwachen Treffer neben einem einfachen.

## Die Kontrollfelder bedeuten Immunität

Die zehn Felder `SlowVuln` bis `FlatOrDeathVuln` des Blatts `AOZContentBriefingBNpc` – Slow, Petrifikation, Lähmung,
Unterbrechung, Blind, Stun, Schlaf, Bind, Heavy sowie fester oder tödlicher Schaden – sind gesetzt, wo der Gegner gegen
die Wirkung **immun** ist (A762). Die Namen stammen aus EXDSchema (Werkzeugquelle, a1e24a0 vom 17.10.2026) und sagen das
Gegenteil; Upstream (a09dc9257) und BlueMageSetBuilder (213d3d9) lesen sie wörtlich.

- *Belege:* Die Stufenführer von Blue Academy (0f5aaf1) nennen 18 Gegner, deren Zauber Spucksardine unterbricht (die
  Schleime der Stufe 2 als einer). Bei 17 ist das Feld Unterbrechung leer; bei Carmilla (Stufe 13) ist es gesetzt, und
  der Führer unterbricht Beguiling Mist – die einzige Ausnahme. Beim Forefather (Stufe 22) ist das Feld gesetzt, und der
  Führer schreibt „Burst cannot be interrupted with Flying Sardine“. Auric's Guide (astralflamesblog, Community-Quelle,
  ausgewertet mit A762 am 13.11.2026) nennt für 19 Gegner, ob Todeszauber, Heavy oder Schlaf wirken; alle 19 passen zur
  Deutung als Immunität, keiner zur wörtlichen. Beispiele: Die Schildkröten der Stufe 5 sind
  „invulnerable to everything … except Death spells“ (alle Kontrollfelder gesetzt außer Petrifikation und Tod; ob Auric
  die leere Petrifikation meint, ist unbelegt; die Aussage trägt für das Feld Tod). Die Zyklopen der Stufe 16 sind
  „immune to Death/Flat Damage“, aber nicht gegen Heavy oder Schlaf (Tod gesetzt, Heavy und Schlaf leer). Azulmagia,
  Typhon und Siegfried haben alle zehn Felder gesetzt; wörtlich gelesen wären sie gegen Schlaf, Stun und Tod verwundbar.
- *Im Kampf:* Eine Sperre greift nur bei einem Gegner, den das Blatt als immun führt. `IsVulnerableTo…` meldet einen
  bekannten Gegner ohne gesetztes Feld. Die Unterbrechungssperre greift nicht, solange das Spiel den laufenden Zauber
  des Ziels als unterbrechbar meldet: Das Spiel liefert die Tatsache für genau diesen Zauber und hat Vorrang (Carmilla).
- *Grund, am Fall:* Wörtlich gelesen sperren die zehn Sperren „Don't use … actions on immune enemies“ (ab Werk aus),
  eingeschaltet, genau die anfälligen Gegner und lassen die immunen frei. Mit der Unterbrechungssperre unterbräche RSR
  Goldors Blizzard III (Stufe 32), Silence des Scribe (Stufe 24) und Fluid Swing des Shikigami (Stufe 29) nicht, die die
  Führer nötig nennen. Beim Forefather bewirkt die Sperre nur etwas, wenn das Spiel Burst nicht als unterbrechbar
  meldet, und dann wirft eine Unterbrechung, die nur unterbrechbare Zauber angeht, die Sardine ohnehin nicht; meldet es
  ihn als unterbrechbar, hebt der Vorrang des Spiels die Sperre auf. Was das Spiel für Burst meldet, ist unbelegt
  (Messweg: der Unterbrechbarkeitswert des laufenden Zaubers je Ziel in der Spur). Gälte jedes Feld eines Gegners, den
  das Blatt nicht führt, als gesetzt, sperrte jede Sperre auch ihn, etwa den Shabti der Stufe 15, den der Führer mit
  Schlaf ausschaltet.
- *Optionen:* (0) Nullvariante: die Namen wörtlich lesen wie Upstream und BlueMageSetBuilder. (A) Die Sperren entfernen
  (*Gegenthese 2*). (B) Gebaut: die Felder als Immunität, der Vorrang des Spiels bei einem als unterbrechbar gemeldeten
  Zauber. (C) Ein Gegner, den das Blatt nicht führt, gilt in jedem Feld als immun: verworfen, jede Sperre träfe den
  Shabti der Stufe 15, den der Führer mit Schlaf ausschaltet (*Grund, am Fall*).
- *Abwägung im Kampf:* (B) stärkt: Eine eingeschaltete Sperre trifft nur immune Gegner; Goldors Blizzard III, Silence
  des Scribe und Fluid Swing des Shikigami bleiben unterbrechbar. Schwäche: Carmilla widerspricht ihrem Feld; dort trägt
  der Vorrang des Spiels. Chance: Das Spiel meldet die Unterbrechbarkeit je Zauber. Bedrohung: Die Deutung ist an keinem
  Lauf gemessen (*Tragende Annahmen*), und was das Spiel für Burst meldet, ist unbelegt. (0) sperrt genau die
  anfälligen, (A) verschwendet gegen immune Gegner je einen GCD, (C) sperrt unbekannte. Es überwiegt (B).
- *Gegenthese 1 (kein Defekt, die Namen stimmen):* Dann wären Typhon, Siegfried und Azulmagia gegen alles anfällig, die
  Schildkröten gegen alles außer Petrifikation und Tod, und der Führer könnte the Forefather unterbrechen. Widerlegt an
  37 von 38 Aussagen zweier unabhängiger Quellen (18 Unterbrechungen und die Verneinung beim Forefather aus den Führern,
  19 aus Auric's Guide; Ausnahme Carmilla).
- *Gegenthese 2 (Option falsch, die Sperren entfernen):* Gegen einen immunen Gegner verschwendet ein Kontrollzauber
  einen GCD. Die Sperren tun, was ihr Text sagt; sie bleiben, ab Werk aus.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Mit allen Sperren aus wie ab Werk ändert sich im Kampf nichts;
  die Deutung wirkt bei ihm, sobald er eine einschaltet, und im Satz der Stufe (Abschnitt
  „Satz je Stufe aus den Stufenführern“).

## Zauber für die Mechanik aus dem Fließtext der Führer

Neben den Listen „Required Spells“ und „Recommended Spells“ liest der Generator den Text der Akte (A762). Am Stand
0f5aaf1 haben die Führer der Stufen 1, 8, 10, 13, 15, 17, 18 und 21 keine Liste; was sie nennen, steht dort im Text.

- *Gelesen werden* zwei Tatsachen, je als empfohlener Punkt, wenn keine Liste des Führers den Zauber schon nennt:
  - Ein Satz in einem Akt, der einen Zauber mit Spucksardine unterbrechen lässt, ohne „cannot be interrupted“ (Stufe 22
    verneint es), ergibt den Punkt Spucksardine.
  - Ein Satz, nach dem Gegner der Stufe „Vibe Checked“ werden können, ergibt die Punkte Stimme des Widders und
    Ultravibration. Die Grundlagenseite von Blue Academy nennt den Vibe Check als genau diese zwei Zauber. Stufe 6 zählt
    mit („cannot be Vibe Checked, but the other enemies can“).
  - Nicht gelesen werden Abschnitte zu Errungenschaften (etwa Schlussstich, den RSR nicht wirkt; Konzept 01, BLU,
    „Ziel-Rotation nach Rolle“, *Bewusst nicht*) und alle übrigen Nennungen im Text: Wahlmöglichkeiten
    („can be helpful“), Verneinungen („if you … have Mighty Guard on“) oder Aktionen außerhalb des Sets (Schlaf,
    Sprint); erhoben am Stand 0f5aaf1, die übrigen Nennungen der Stufen 16, 29, 31 und 32 sind von dieser Art. Nennt
    eine Liste des Führers einen solchen Zauber (Stufe 20 empfiehlt Schlussstich), bleibt der Punkt: Der Führer tötet
    Typhon mit einer Kombination, die der Spieler von Hand wirkt.
- *Im Kampf:* Stufe 1, zwei Schleime und ein Dullahan, ohne Liste im Führer: Das Fenster schlägt Stimme des Widders und
  Ultravibration vor. BLU_Reborn wirkt Ultravibration nach dem Widder auf gefrorene Gegner, und der Akt endet nach zwei
  GCDs statt nach dem Abtragen dreier Gegner. Stufe 10, Crom Dubh: Spucksardine kommt ins Set. BLU_Reborn unterbricht
  damit King's Will (`TargetType.Interrupt`); unbrochen wird der Gegner größer, teilt mehr aus und nimmt weniger.
- *Optionen:* (0) Nullvariante: nur die Listen – die Stufen 1, 8, 10, 13, 15, 17, 18 und 21 ohne Liste bekommen keinen
  Punkt. (A) Den ganzen Text lesen (*Gegenthese 2*). (B) Gebaut: zwei Satzarten mit klarer Bedeutung.
- *Abwägung im Kampf:* (B) stärkt: Auf Stufe 1 endet der Akt nach zwei GCDs, Crom Dubh wird unterbrochen (*Im Kampf*).
  Schwäche: Eine neue Satzart bleibt ungelesen, bis der Generator sie kennt. Chance: Ein neuer Führer mit einer der zwei
  Satzarten bekommt seine Punkte ohne Änderung. Bedrohung: Ein Vibe Check gegen einen Gegner, der nicht gefriert, kostet
  zwei GCDs (*Gegenthese 3*). (0) lässt acht Stufen ohne Mechanikpunkt, (A) machte Verneinungen und Wahlmöglichkeiten zu
  Punkten. Es überwiegt (B).
- *Gegenthese 1 (kein Defekt, sein Set hat die Zauber ohnehin):* Die Grundlagenseite nennt Spucksardine im Minimum jeder
  Stufe; Widder und Ultravibration nennt sie nur als Vibe Check, der einige Stufen ganz löst, nicht im Minimum. Ob sein
  Set sie hat, weiß RSR erst im Spiel; der Punkt zeigt es als „im Set“, statt etwas zu schreiben.
- *Gegenthese 2 (Option falsch, den ganzen Text lesen):* Die Erhebung unter *Gelesen werden* zeigt Verneinungen und
  Wahlmöglichkeiten, die als Punkt falsch wären. Zwei Satzarten mit klarer Bedeutung tragen; eine neue Satzart in einem
  neuen Führer bleibt ungelesen, bis der Generator sie kennt.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne Klick auf „Apply“ bleibt das Set. Wirkt der Vibe Check
  gegen einen Gegner nicht, etwa Kreios ohne Gefrieren, kostet er zwei GCDs. Die Führer nennen ihn nur, wo er wirkt.

## Jeder Gegner braucht einen Zauber, der ihn trifft

Ist ein Gegner der Stufe gegen jeden schädigenden Zauber im Vorschlag immun, bekommt er einen empfohlenen
Punkt (A762, am Vorschlag allein gemessen seit A1355). Das ist, zuerst unter denen im Set, der gelernte Füllzauber mit der meisten Potenz je Zeit gegen ihn: Faktor 0 bei Immunität gegen
Element oder Angriffsart, sonst der Schwächefaktor. Es ist dieselbe Regel wie die Schwächepunkte (Abschnitt
„Schwäche und Immunität der Stufe“), für Immunität statt Schwäche.

- *Im Kampf:* Stufe 24, Akt 1: Der Magus ist gegen Magie immun, der Viking gegen Hieb, Stich und Schlag. Der Führer
  nennt keinen Füllzauber. Ein Set nur mit Magie kann den Magus nicht verwunden, und der Akt endet erst mit der
  Zeitgrenze, verloren. Das Fenster schlägt den besten gelernten physischen Zauber vor. Die Grundlagenseite empfiehlt
  dafür für jede Stufe einen magischen und einen physischen Füllzauber; beide sind als Grundset Punkte des Vorschlags
  („Satz je Stufe aus den Stufenführern“, *Das Grundset*). Die Abdeckung greift danach nur noch, wo ein Gegner auch gegen diese
  beiden immun ist, etwa gegen die Angriffsart des physischen.
- *Optionen:* (0) Nullvariante: keine Abdeckung – gegen den Magus wirkt ein Set nur mit Magie nichts, der Akt endet mit
  der Zeitgrenze. (A) Nur das Grundset vorschlagen, einen magischen und einen physischen Füllzauber: Ein
  Gegner, der gegen beide immun ist, bliebe unverwundbar. (B) Gebaut: das Grundset und dazu ein Punkt, wenn ein Gegner gegen
  jeden schädigenden Zauber im Vorschlag immun ist.
- *Abwägung im Kampf:* (B) stärkt: Stufe 24 bekommt den physischen Zauber gegen den Magus. Schwäche: Sie wiegt nur
  Immunität, nicht die Zeit bis zum Fall. Chance: Dieselbe Regel wie die Schwächepunkte, ohne eigene Rechnung.
  Bedrohung: Ein Gegner, den das Blatt nicht führt, bleibt ungedeckt. (0) verliert Stufe 24, (A) jeden Akt mit
  einem Gegner, der gegen beide Füllzauber immun ist. Es überwiegt (B).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt durch Stufe 24. (2) *Option falsch:* die *Gegenthese*. (3)
  *Ausgeliefert, und nichts ändert sich?* Ohne Klick auf „Apply“, und wenn kein gelernter Zauber ihn trifft – dann nennt
  das Fenster den Punkt als fehlend.
- *Gegenthese:* Trägt sein Set beides, wie die Grundlagenseite empfiehlt, zeigt das Fenster nichts Neues, und es kostet
  nichts.

## Kontrollketten im Satz

Drei Ketten nutzen eine Anfälligkeit: Stimme des Widders mit Ultravibration (tötet), Rakete (halbiert die LP) und die
beiden Rösselsprünge (Bind und Slow im Wechsel). Gegen die Bosse stehen sie nicht im Satz: Kein Boss ist zugleich für
Bind und Slow anfällig, keiner für Tod oder festen Schaden („Übersicht der Stufen“). Gegen die übrigen Gegner (A1514):

- *Der Führer löst sie selbst.* Mit Stimme des Widders und Ultravibration, die als Punkte aus dem Fließtext im Satz
  stehen: Stufen 1, 2, 4, 5, 6 (außer den Katoblepas), 8, 13, 17, 18 und 21. Mit einem nötigen Punkt: Spitze Zunge zieht auf
  Stufe 7 den lava slime heran, der die ice sprites mit seiner Explosion tötet (xivapi v2 `Action` 11412); Eisstachel
  tötet auf Stufe 12 die Roselets. Quelle: Blue Academy 0f5aaf1. Dort kommt nichts dazu.
- *Stimme des Widders mit Ultravibration nach dem Blatt, Stufe 24:* Ob die Kette einen Gegner tötet, sagt das Feld Petrifikation, nicht das Feld Tod: Bei jedem Gegner, den die Führer so
  töten lassen (zehn Stufen, darunter Kreios, Progenitrix und die Mantikore mit gesetztem Feld Tod; ohne die Fässer der
  Stufe 18), ist Petrifikation leer; bei den Katoblepas, für die der Führer sie ausschließt, ist es
  gesetzt. Der Viking (Stufe 24, Akt 1) hat beide Felder leer, und der Führer nennt ihn „only vulnerable to magical spells“, ohne die Kette zu erwähnen. Beide Zauber bekommen deshalb einen
  empfohlenen Punkt, wo ein Gegner im Feld Petrifikation leer ist und die Stufe weder Ultravibration noch einen nötigen Punkt nennt; er fiele nach zwei GCDs. *Gegenargument:* Die
  Grundlagenseite sagt, wo die Kette geht, stehe es im Führer. Gefriert er nicht, hat Stimme des Widders mit 220 Potenz so viel getroffen wie ein Füllzauber, und Ultravibration geht nur auf
  Gefrorene: Der Irrtum kostet zwei Plätze, keinen GCD. Rakete bekommt für denselben Gegner keinen Punkt mehr.
  Im Kampf liest Ultravibration deshalb überall das Feld Petrifikation, auch die Sperre gegen Immune: Mit dem Feld Tod gesperrt,
  blieben Kreios, Progenitrix und die Mantikore am Leben, die der Führer so tötet.
- *Rakete, Stufe 22:* Die Granaten sind für Tod oder festen Schaden
  anfällig, für Petrifikation nicht, und kein Punkt des Führers nutzt es. Rakete bekommt einen empfohlenen Punkt, wo ein Gegner so anfällig und
  gegen ihre Angriffsart nicht immun ist und die Stufe weder Ultravibration noch einen nötigen Punkt nennt. Sie trifft
  in 67 % der Fälle (Konzept 01, BLU, „Zauber mit geringer Chance“) und nimmt dann die Hälfte der LP; gegen einen
  Gegner mit den LP von zehn Füllzaubern spart der erste Zauber im Mittel mehr als zwei GCDs.
- *Rösselsprünge, Stufe 6:* Die Katoblepas sind für Bind und Slow anfällig und für Tod nicht. Beide Sprünge bekommen
  einen empfohlenen Punkt, wo ein Gegner genau so anfällig ist und beide gelernt sind. Der erste Sprung macht 200, jeder
  weitere 400 statt der 210 der Schallwelle: Ein Gegner mit den LP von vier Füllzaubern fällt einen GCD früher, einer
  mit zehn vier GCDs früher (6 statt 10). Stehen beide in der Linie, bekommt der zweite je Sprung die Hälfte dazu. Die
  Stufe hat zwei Katoblepas im ersten Akt und einen im zweiten.
- *Im Kampf:* Der Kreislauf beginnt, wenn seine Potenz je Zeit über der des besten Füllzaubers liegt und das Ziel lange
  genug lebt, dass die 400er den schwächeren ersten Sprung einholen (Konzept 01, BLU, *D10*). Gegen einen Gegner, den
  das Blatt als immun gegen Bind oder Slow führt, beginnt RSR ihn nicht, und Rakete und die übrigen Zauber mit geringer
  Chance gehen nicht gegen einen, den es als immun gegen Tod oder festen Schaden führt – auch ohne die Sperren aus „Die
  Kontrollfelder bedeuten Immunität“, denn der Zauber wäre ein verlorener GCD.
- *Preis:* ein oder zwei Plätze im Set, nur auf diesen drei Stufen und nur nach „Apply“.
- *Optionen:* (0) nichts vorschlagen: Die Akte dauern länger, die Katoblepas wirken öfter. (A) Ketten auf jeder Stufe
  mit einem anfälligen Gegner: Der Führer tötet sie dort schneller, der Platz ginge verloren. (B) Gebaut: nur, wo der
  Führer die Anfälligkeit nicht nutzt, aus dem Blatt bestimmt, ohne Stufennummern.
- *Falsifikation:* (1) *Kein Defekt:* Mit dem empfohlenen Flächenzauber gewinnt man Stufe 6 auch; die Kette verkürzt
  sie nur. (2) *Option falsch:* Die LP der Gegner stehen in keinem Blatt; die Rechnung trägt ab vier Füllzaubern je
  Gegner, und wo der erste Sprung nicht eingeholt wird, beginnt der Kreislauf nicht. (3) *Ausgeliefert, und nichts
  ändert sich?* Vor den Sprüngen ging jeder Füllzauber, der Schallwelle übertraf; der Vergleich der Raten behebt das.

## Übersicht der Stufen

Erhoben am 13.11.2026 (A762) aus den Blättern des Clients über xivapi v2 und Blue Academy 0f5aaf1: Gegner je Akt;
Schwäche (+) und Immunität (−) gegen Element und Angriffsart; „anfällig für“ heißt, das Kontrollfeld ist leer. „Führer“
zählt die Punkte der Listen. „Fließtext“ nennt die Punkte aus dem Text der Akte. Schwäche- und Abdeckungspunkte hängen
am gelernten Repertoire und am Set und entstehen erst im Spiel.

| Stufe | Akt: Gegner | schwach · immun | anfällig für | Führer | Fließtext |
|---|---|---|---|---|---|
| 1 | 1: arena slime ×2<br>1: arena dullahan |  −Schlag<br> −Hieb | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Stun, Slow, Petr., Lähmung, Blind, Tod/fest | 0 nötig, 0 empf. | Stimme des Widders, Ultravibration |
| 2 | 1: arena pudding<br>1: arena marshmallow<br>1: arena bavarois<br>2: arena gelato<br>2: arena flan<br>2: arena licorice | +Wind −Feuer/Hieb/Stich/Schlag<br>+Eis −Wind/Hieb/Stich/Schlag<br>+Erde −Blitz/Hieb/Stich/Schlag<br>+Feuer −Eis/Hieb/Stich/Schlag<br>+Blitz −Wasser/Hieb/Stich/Schlag<br>+Wasser −Erde/Hieb/Stich/Schlag | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest | 0 nötig, 6 empf. | Spucksardine, Stimme des Widders, Ultravibration |
| 3 | 1: Zipacna | +Wasser −Erde | Slow, Lähmung, Unterbr., Blind | 0 nötig, 1 empf. | Spucksardine |
| 4 | 1: arena bat ×2<br>1: arena wolf<br>2: Kreios | +Blitz<br>+Feuer<br>+Blitz | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Slow, Petr., Lähmung, Unterbr., Blind | 0 nötig, 2 empf. | Stimme des Widders, Ultravibration |
| 5 | 1: brotherly gil turtle ×3 | – | Petr., Tod/fest | 1 nötig, 0 empf. | Stimme des Widders, Ultravibration |
| 6 | 1: arena catoblepas ×2<br>1: arena mandragora ×2<br>2: arena catoblepas<br>2: arena mandragora<br>2: arena eye ×2 | –<br>–<br>–<br>–<br>+Blitz | Bind, Heavy, Slow<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Bind, Heavy, Slow<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest | 0 nötig, 1 empf. | Stimme des Widders, Ultravibration |
| 7 | 1: lava slime<br>1: ice sprite ×2<br>2: ice sprite ×4<br>2: lava slime ×4<br>3: gladiatorial node ×2<br>3: lava slime ×6 | +Wind −Feuer/Schlag<br>+Feuer −Eis<br>+Feuer −Eis<br>+Wind −Feuer/Schlag<br>+Blitz<br>+Wind −Feuer/Schlag | nichts<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>nichts<br>nichts<br>nichts | 1 nötig, 0 empf. | – |
| 8 | 1: arena cherry bomb<br>1: arena snoll ×4<br>1: arena bomb ×2<br>2: arena Progenitrix<br>2: arena snoll ×3<br>2: arena cherry bomb ×3 | +Wind −Feuer<br>+Feuer −Eis<br>+Wind −Feuer<br>+Wind −Feuer<br>+Feuer −Eis<br>+Wind −Feuer | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Bind, Heavy, Slow, Blind, Tod/fest<br>Bind, Heavy, Slow, Blind, Tod/fest<br>Stun, Schlaf, Slow, Petr., Lähmung, Unterbr., Blind<br>Bind, Heavy, Slow, Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest | 0 nötig, 0 empf. | Spucksardine, Stimme des Widders, Ultravibration |
| 9 | 1: Guimauve |  −Hieb/Stich/Schlag | Slow, Unterbr., Blind | 0 nötig, 6 empf. | Spucksardine |
| 10 | 1: Crom Dubh |  −Hieb | Slow, Unterbr., Blind | 0 nötig, 0 empf. | Spucksardine |
| 11 | 1: arena gas bomb ×2<br>2: arena gas bomb ×4 | +Wind −Feuer<br>+Wind −Feuer | nichts<br>nichts | 0 nötig, 1 empf. | – |
| 12 | 1: arena roselet ×4<br>2: Hydnora | +Feuer<br>+Wasser −Erde | Slow, Blind, Tod/fest<br>Stun, Blind | 2 nötig, 1 empf. | – |
| 13 | 1: arena haagenti<br>1: arena vodoriga ×2<br>2: Carmilla | –<br>–<br>– | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Slow, Blind | 0 nötig, 0 empf. | Spucksardine, Stimme des Widders, Ultravibration |
| 14 | 1: arena jam ×2<br>2: arena jam ×4 |  −Schlag<br> −Schlag | nichts<br>nichts | 1 nötig, 0 empf. | – |
| 15 | 1: bestial node | – | Slow, Unterbr., Blind | 0 nötig, 0 empf. | Spucksardine |
| 16 | 1: arena cyclops ×2<br>2: Tikbalang | –<br>– | Schlaf, Heavy, Lähmung, Blind<br>Slow, Blind | 0 nötig, 1 empf. | – |
| 17 | 1: right claw<br>1: left claw<br>2: Kreios | +Blitz<br>+Blitz<br>+Blitz | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Slow, Petr., Lähmung, Unterbr., Blind | 0 nötig, 0 empf. | Spucksardine, Stimme des Widders, Ultravibration |
| 18 | 1: arena manticore<br>1: firesand keg ×12<br>2: arena manticore ×2<br>2: firesand keg ×12 | –<br>–<br>–<br>– | Slow, Petr., Lähmung, Blind<br>nichts<br>Slow, Petr., Lähmung, Blind<br>nichts | 0 nötig, 0 empf. | Stimme des Widders, Ultravibration |
| 19 | 1: Reflective Rebekkah<br>2: Reflective Rebekkah | –<br>– | Unterbr., Blind<br>Unterbr., Blind | 0 nötig, 1 empf. | Spucksardine |
| 20 | 1: Typhon<br>2: Ultros<br>3: Typhon | –<br>+Feuer<br>– | nichts<br>Unterbr.<br>nichts | 1 nötig, 5 empf. | Spucksardine |
| 21 | 1: arena imp ×2<br>2: Apademak | +Feuer −Eis<br>– | Stun, Schlaf, Slow, Petr., Lähmung, Unterbr., Blind, Tod/fest<br>Unterbr., Blind | 0 nötig, 0 empf. | Spucksardine, Stimme des Widders, Ultravibration |
| 22 | 1: arena grenade ×4<br>2: the Forefather | –<br>– | Tod/fest<br>Slow, Blind | 0 nötig, 1 empf. | – |
| 23 | 1: kronprinz behemoth | – | Slow, Blind | 1 nötig, 0 empf. | – |
| 24 | 1: arena viking<br>1: arena magus<br>2: arena scribe<br>3: Epilogi |  −Hieb/Stich/Schlag<br> −Magie<br>–<br>– | Stun, Schlaf, Bind, Heavy, Slow, Petr., Lähmung, Blind, Tod/fest<br>Slow, Unterbr., Blind, Tod/fest<br>Slow, Unterbr., Blind<br>Slow, Blind | 0 nötig, 1 empf. | Spucksardine |
| 25 | 1: Azulmagia<br>2: Azulmagia<br>3: Azulmagia | –<br>–<br>– | nichts<br>nichts<br>nichts | 1 nötig, 0 empf. | – |
| 26 | 1: arena mirrorknight<br>2: Papa Humbaba | –<br>+Erde −Blitz | Unterbr.<br>nichts | 2 nötig, 1 empf. | Spucksardine |
| 27 | 1: Typhon | – | nichts | 2 nötig, 1 empf. | – |
| 28 | 1: Durinn |  −Feuer | Unterbr. | 1 nötig, 1 empf. | Spucksardine |
| 29 | 1: shikigami of the pyre<br>2: shikigami of the undertow | +Wind −Feuer<br>+Blitz −Wasser | Unterbr.<br>Unterbr. | 2 nötig, 3 empf. | Spucksardine |
| 30 | 1: Siegfried<br>2: Siegfried<br>3: Siegfried | –<br>–<br>– | nichts<br>nichts<br>nichts | 1 nötig, 3 empf. | – |
| 31 | 1: Gogo, Master of Mimicry<br>2: Gogo, Master of Mimicry | –<br>– | Unterbr.<br>Unterbr. | 3 nötig, 0 empf. | Spucksardine |
| 32 | 1: Goldor<br>2: Goldor | –<br>– | Unterbr.<br>Unterbr. | 7 nötig, 2 empf. | – |
