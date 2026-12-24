# 26 · Charakterwerte: Formeln, Stufen und Materia

**Leitfrage:** Welcher Charakterwert bringt wann welchen Bonus, ab welchem Wert tritt erst wieder eine Verbesserung ein,
und welche Materia gehört für den meisten Schaden in ein angelegtes Ausrüstungsset?

**Sein Auftrag (17.11.2026), als Nebenprojekt:** „genaue formeln ermitteln, welche characterwerte wann welche bonis
bringen. anscheinend gibt es auch eine quantifizierung bei den werten mit sprüngen, ab welchem wert erst wieder eine
verbesserung eintritt. das könnte grundlage sein für empfehlungen, welche materia man für optimalen schaden in angelegte
ausrüstungssets zu stehen wäre. hierzu recherche im netz, bei plugins und daraus ein konzept erstellen.“ Dazu seine
Hinweise derselben Folge: Jede Klasse kann eigene Ausrüstung und Materia tragen, also eigenes Tempo; die Ausrüstung
ändert sich im Kampf nicht; Essen ist ein Buff mit Bestand, Effekt und Dauer (Konzept 03, „Die eigene Geschwindigkeit:
Ausrüstung, Materia, Essen“). Der Auftrag ist ein Konzept; gebaut wird erst auf seinen neuen Auftrag (seine Angabe,
17.11.2026: „nebenthema zuende. wird irgendwann von mir neu angesprochen“; TODO, „Nebenprojekt: Charakterwerte, Stufen
und Materia-Empfehlung“).

## Quellen

Je Quelle ihr Status; keine ist Spieldokumentation des Herstellers.

- *Spielblätter* (xivapi v2, 17.11.2026, Spielstand a72e645591e5bf8b): `BaseParam` (Namen und Beschreibung je Wert, je
  Ausrüstungsplatz der Anteil an der Grenze, `MeldParam`), `ParamGrow` (Stufe 100: `BaseSpeed` 420, `LevelModifier`
  2780), `Materia` (Wert je Grad), `ItemFood`, `ItemLevel`, `Item`.
- *akhmorning, Allagan Studies* (Stand 7.0, Seiten „Stats“, „Critical Hit“, „Direct Hit“, „Determination“,
  „Skill & Spell Speed“, „Tenacity“, „Piety“, „Defense“, gelesen 17.11.2026; „Skill & Spell Speed“, „Piety“, „Tenacity“,
  „Determination“, „Direct Hit“, „Critical Hit“ und „Damage & Healing“ erneut am 17.12.2026): die Formeln auf Stufe 100
  und die Stufentabellen. Community-Forschung; für den Hauptwert steht dort keine Formel
  („notorious for being the most difficult stat to resolve accurately“).
- *Character Panel Refined* (Kouzukii/ffxiv-characterstatus-refined, 0e4b68c vom 02.05.2026, MIT): Dalamud-Plugin, zeigt
  im Charakterfenster je Wert den vorigen und nächsten Stufenwert; Stufenwerte je Stufe 1 bis 100 als Tabelle (Main,
  Sub, Div), Formeln wie akhmorning, Grenzen je Ausrüstungsplatz aus den Blättern erzeugt. Werkzeugquelle, nur gelesen;
  README gelesen 17.12.2026, der Stand ist am 18.12.2026 derselbe.
- *xivgear.app, Gear Planner* (xiv-gear-planner/gear-planner, 0f457ce vom 14.11.2026; keine Lizenzdatei gefunden, also
  nur gelesen): Formelbibliothek `xivmath.ts` (dieselben Formeln, dazu Hauptwert, Waffenschaden, Hast, Grenze je
  Gegenstand), ein Materia-Löser (`meldsolver.ts`), der Meld-Kombinationen aufzählt, nach Tempo bündelt und je Bündel
  mit einer Rotationssimulation des Jobs bewertet; `Item-Level-Syncing.md` beschreibt die Kappe bei Synchronisation.
  Werkzeugquelle. Am 18.12.2026 gegen 23ad511 vom 13.12.2026 abgeglichen: Stufenwerte, `xivmath.ts` und
  `Item-Level-Syncing.md` unverändert, die übrigen Änderungen ohne Wirkung auf die hier genutzten Teile.
- *consolegameswiki* („Materia“, gelesen 17.11.2026, 17.12.2026 und 18.12.2026; „Pilgrim's Traverse“,
  „Palace of the Dead“, „PvP“, „PvP Gear“, gelesen 17.12.2026): Werte je Grad, Regeln der Plätze, Erfolgs- und
  Rückgewinnungsraten; „This maximum is handled separately for each substat“.

## Die Werte und ihre Formeln

Stufe 100; ⌊x⌋ abrunden. `Sub` = 420, `Div` = 2780 (beide `ParamGrow`), `Main` = 440 (nur Werkzeugquellen und die
Formeln von akhmorning; in keinem Blatt gefunden – unbelegt am Spiel, über die MP je Tick der Frömmigkeit prüfbar, siehe
„Prüfweg“). Auf anderen Stufen dieselben Formeln mit den Stufenwerten der jeweiligen Stufe – wichtig bei
Stufensynchronisation.

| Wert (BaseParam) | Wirkung | Formel | Punkte je Stufe |
|---|---|---|---|
| Kritischer Treffer (27) | Chance | (⌊200 · (W − Sub) / Div⌋ + 50) / 1000 | Div/200 = 13,9 |
| Kritischer Treffer (27) | Schaden eines kritischen Treffers | (⌊200 · (W − Sub) / Div⌋ + 1400) / 1000 | 13,9 (dieselbe Stufe) |
| Direkter Treffer (22) | Chance, +25 % Schaden | ⌊550 · (W − Sub) / Div⌋ / 1000 | Div/550 = 5,05 |
| Entschlossenheit (44) | Schaden und Heilung | (1000 + ⌊140 · (W − Main) / Div⌋) / 1000 | Div/140 = 19,9 |
| Unbeugsamkeit (19) | Schaden und Heilung (Tanks) | (1000 + ⌊112 · (W − Sub) / Div⌋) / 1000 | Div/112 = 24,8 |
| Unbeugsamkeit (19) | erlittener Schaden (Tanks) | (1000 − ⌊200 · (W − Sub) / Div⌋) / 1000 | 13,9 |
| Schnelligkeit (45), Zaubertempo (46) | GCD, Wirkzeit | ⌊GCD₀ · (1000 + ⌈130 · (Sub − W) / Div⌉) / 10000⌋ / 100; GCD₀ in Millisekunden (2,5 s = 2500), ohne Hast (akhmorning: „No Haste Buffs“) | 21,4 je Tempostufe |
| Schnelligkeit, Zaubertempo | Stärke von DoT, HoT, Autoangriff | (1000 + ⌊130 · (W − Sub) / Div⌋) / 1000 | 21,4 |
| Hast (47) | GCD, Wirkzeit | Wert in Prozent: 100 ohne Hast, 80 unter 20 % Hast (Messung: Konzept 03, „Feststellen statt annehmen“). Wo und mit welcher Rundung die Hast in die Formel des GCD eingeht, nennt keine gelesene Quelle (akhmorning: ein eigener verborgener Wert neben dem Tempo, die Tabelle dazu steht aus); die Schwellen der GCD-Stufen gehasteter Jobs sind deshalb unbelegt – betroffen Mönch, Ninja, Viper und Samurai (GCD an der Puppe 1,96 bis 2,14 s, Konzept 03, „Wie stark das Tempo sich ändern müsste“) | aus Buffs und Merkmalen, nicht aus Materia |
| Frömmigkeit (6) | MP je Tick (Heiler) | Grundwert + ⌊150 · (W − Main) / Div⌋; den Grundwert nennt keine gelesene Quelle (unbelegt, für die Stufen ohne Belang) | Div/150 = 18,5 |
| Verteidigung (21), Magieabwehr (24) | erlittener Schaden | (100 − ⌊15 · W / Div⌋) / 100 | Div/15 = 185 |
| Konstitution (3) | LP | Faktor je Stufe und Rolle (Werkzeugtabelle) | unbelegt (Formel nicht gelesen) |
| Hauptwert (1, 2, 4, 5) | Schaden | (⌊Faktor · (W − Main) / Main⌋ + 100) / 100, Faktor je Stufe und Tank/Nicht-Tank | Main/Faktor (bei einem Faktor um 200 rund 2 Punkte), Faktor unbelegt am Spiel; Materia bewegt ihn nicht |

**Die Sprünge.** Jede Formel rundet ab; ein Wert zwischen zwei Stufen bringt nichts, bis er die nächste erreicht. Die
nächste Stufe eines Werts W mit Faktor k und Bezug B (Sub oder Main) liegt bei ⌈(⌊k · (W − B) / Div⌋ + 1) · Div / k +
B⌉; Punkte darüber bis dahin sind ohne Wirkung. Der GCD springt gröber als seine Tempostufe: Bei 2,5 s ändert sich die
angezeigte Länge um 0,01 s etwa alle vier Tempostufen (akhmorning). Kleine Stufen (Direkter Treffer, 5 Punkte)
verschwenden fast nichts, große (Entschlossenheit 20, Unbeugsamkeit 25, Tempo 21 und GCD rund 86) viel.

**Keine feste Reihenfolge der Schadenswerte** (seine Frage, 17.11.2026:
„also ist bei schaden wahrscheinlich crit vor direkt vor entschlossenheit?“). Gerechnet mit den Formeln der Tabelle,
Gewinn an Schaden durch +108 Punkte (zwei Materia XII) an drei Beispielen [Schätzung: die Werte sind gewählt, nicht
seine]: Kritisch 2500, Direkt 1500, Entschlossenheit 2000 – Kritisch 0,55 %, Direkt 0,52 %, Entschlossenheit 0,56 %;
3000/1800/2300 – 0,58 / 0,49 / 0,55 %; 3300/1200/2600 – 0,53 / 0,51 / 0,54 %. Die drei liegen auf wenige Hundertstel
Prozent beieinander, und die Sprünge der Stufen entscheiden, welcher vorn liegt; Kritisch gewinnt mit eigener Höhe
(Chance und Stärke wachsen zusammen), Entschlossenheit verliert mit eigener Höhe. Dazu kommen je Job sichere kritische
oder direkte Treffer (Werkzeugquelle Gear Planner, `autoDhitBonusDmg`), die das Verhältnis verschieben, und Gruppenbuffs
auf die Trefferchancen: Bei höherer Chance p wiegt die Stärke kritischer Treffer mehr, und der Gewinn je Punkt Direkt
sinkt (relativer Grenznutzen 0,25 · dp / (1 + 0,25 · p)). Eine feste Reihenfolge gibt es deshalb nicht; die Empfehlung
rechnet jede Belegung mit den exakten Formeln (*Bewertung* unter „Was eine Empfehlung braucht“).

**Wo mehr nichts mehr bringt** (seine Frage, 17.11.2026:
„gibt es im spiel caps, an denen ein mehr an statshöhe keinen vorteil mehr bringt?“):
- *Grenze je Gegenstand und Wert:* Materia über die Grenze wirkt nicht (consolegameswiki, „Materia“; die Grenze liefert
  das Spiel, `GetParameterMaxValue`).
- *Obergrenze des Essens:* Ab Wert · Anteil ≥ Obergrenze bringt mehr Wert keinen weiteren Bonus vom Essen (Formel unter
  „Essen“).
- *Synchronisation der Gegenstandsstufe:* In einem Inhalt mit niedrigerer Stufe verliert jeder Gegenstand über dessen
  Stufe seine Materia, und seine Werte werden auf die Grenze der Inhaltsstufe gekappt; ein Gegenstand auf oder unter ihr
  behält sie („any gear that exceeds the duty's maximum Item Level will deactivate all materia melded to it“,
  consolegameswiki, „Materia“, gelesen 17.12.2026; die Kappe ist in Gear Planner, `Item-Level-Syncing.md`, dieselbe
  Formel wie die Grenze je Gegenstand unter „Materia“, mit `ItemLevel` der Inhaltsstufe statt der Gegenstandsstufe,
  angewandt auf jeden Wert des Gegenstands einschließlich Hauptwert, Verteidigung und Waffenschaden; Werkzeugquelle,
  „derived from testing, so may not be the actual formula“). Die Empfehlung rechnet für die Stufe, auf der das Set
  getragen wird: ab Werk die des Sets; für ein Set, das für einen synchronisierten Inhalt gebaut ist (alte
  Ultimate-Raids), mit dessen Stufenwerten und Grenzen.
- *Ohne Wirkung der Ausrüstung:* In Pilgers Pfad zählt die eigene Ausrüstung nicht
  („Normal gear has no effect on your character's attributes inside Pilgrim's Traverse“), im Palast der Toten ebenso
  (die Stärke dort ist „not tied to any class, weapon, or gear“), in PvP auch nicht („equipment has no effect on PvP“;
  alle consolegameswiki, gelesen 17.12.2026). Dort bewirkt keine Empfehlung etwas; für die übrigen Tiefen Gewölbe
  [Schätzung: dieselbe Bauart].
- *Stufen:* zwischen zwei Stufen ohne Wirkung (*Die Sprünge*); kein Kappen, aber dieselbe Folge für die Punkte
  dazwischen.
- *In den Formeln selbst* keine Obergrenze für Kritisch, Direkt, Entschlossenheit, Unbeugsamkeit, Frömmigkeit oder Tempo
  bis zu Werten, die Ausrüstung erreicht; Verteidigung und GCD sind nach unten bei 0 begrenzt (`Math.max(0, …)` in
  `xivmath.ts`). Was ein Job praktisch braucht – eine Tempostufe für seine Buff-Fenster, MP beim Heiler –, ist keine
  Grenze des Spiels.

**Materia** (Blatt `Materia`; consolegameswiki): je Grad +1, +2, +3, +4, +6, +16, +8, +24, +12, +36, +18, +54 (I bis
XII) für jeden Kampfwert. Grade VI, VIII, X und XII nur in die festen Plätze und den ersten zusätzlichen Platz; in die
weiteren zusätzlichen Plätze nur die Grade I bis V, VII, IX und XI, also höchstens +18. Je Gegenstand und Wert gilt eine
Grenze; was darüber hinausgeht, wirkt nicht. Die Grenze rechnet `xivgear` aus den Blättern: ⌊⌊`ItemLevel`[Wert] ·
`BaseParam.MeldParam`[`Item.BaseParamModifier`] / 100⌋ · Anteil des Platzes (`BaseParam`, etwa Kopf 85, Brust 135, Ring
67, Zweihandwaffe 140) / 100⌋ / 10, gerundet. Der größte Wert eines Gegenstands steht schon an dieser Grenze (Character
Panel Refined erzeugt die Grenze je Platz und Gegenstandsstufe aus eben diesem größten Wert); Materia darin wirkt nicht.

**Essen** erhöht einen Wert um min(Obergrenze, ⌊Wert · Anteil⌋) (`ItemFood`; Konzept 03,
„Die eigene Geschwindigkeit: Ausrüstung, Materia, Essen“; Character Panel Refined rechnet den Wert ohne Essen genau so
zurück). Solange Wert · Anteil unter der Obergrenze bleibt, bringt jeder Materiapunkt in diesem Wert den Anteil des
Essens obendrauf; darüber bringt das Essen nichts mehr dazu. Sein Hinweis (17.11.2026):
„essen kann wechseln oder ausbleiben“; seine Präzisierung:
„es kann dann höchsten ein hinweis sein, welches essen am sinnvollsten für mehr dmg wäre“. Die Materia bleibt, das Essen
nicht: Die Materia-Empfehlung rechnet ohne Essen. Getrennt davon ein Hinweis, welches Essen mit diesem Set und den
empfohlenen Melds den meisten Schaden brächte – aus den Mahlzeiten mit Kampfwerten (`ItemFood`, NQ und HQ), zuerst die,
die er im Inventar hat, dazu die beste insgesamt; je Essen der Gewinn in Prozent. Das Essen ändert die Empfehlung der
Materia nicht.

## Erst was einsetzbar ist, dann das Optimum

Seine Präzisierung (17.11.2026): „man müsste für das set das optimum herausfinden und dann schauen, was wo einsetzbar
ist. bzw. umgekehrt. welche felder erlauben, wo welche materia einzusetzen, ob overmelding überhaupt bei dem gegenstand
geht, so dass man erst einmal sieht, was man überhaupt einsetzen könnte, und daraus halt die optimale kombination zu
ermitteln“.

**Schritt 1 – je angelegtem Gegenstand, was einsetzbar ist** (alles aus Spiel und Blättern, nichts angenommen):
- *Plätze:* `Item.MateriaSlotCount` feste Plätze; `Item.IsAdvancedMeldingPermitted`, ob zusätzliche Plätze gehen;
  höchstens fünf Materia je Gegenstand (`InventoryItem` führt fünf Felder `Materia` und `MateriaGrades`). Beispiel vom
  17.11.2026 (Blatt `Item`; Stufe 790, ohne 790er Beute 780): „Augmented Bygone Brass Cap of Fending“ (Zeile 49603,
  Stufe 790) und „Bygone Brass Cap of Fending“ (49526, Stufe 780) haben je 2 feste Plätze, kein Overmelding. Sein
  Hinweis (17.11.2026): Overmelding geht meist nur bei selbst gefertigter Ausrüstung, auf 780/790 ist es eher
  unwahrscheinlich; das Feld entscheidet je Gegenstand, die Empfehlung rechnet zusätzliche Plätze nur, wo es sie
  erlaubt.
- *Grade je Platz:* nach der Regel unter „Materia“. Ein zusätzlicher Platz kann misslingen; die Chance hängt an Platz,
  Grad und Qualität (consolegameswiki, bei HQ je zusätzlichem Platz: Grad I 90, 48, 28, 16 %, ab Grad V 17, 10, 7, 5 %)
  – für das Optimum ohne Belang, für den Preis nicht: Die Empfehlung nennt sie.
- *Raum je Wert:* Grenze des Gegenstands für den Wert aus dem Spiel
  (`InventoryItem.GetParameterMaxValue(BaseParam, Item)`, FFXIVClientStructs) minus sein Wert ohne Materia
  (`GetParameterValue(…, includeMateria: false, …)`). Die Formel aus Gear Planner bleibt Gegenprobe. Im Beispiel (790):
  Unbeugsamkeit 269 als größter Wert an der Grenze, kein Raum; Entschlossenheit 188, Raum 81 – eine Materia XII (+54)
  passt, eine zweite verlöre 27 Punkte; jeder andere Kampfwert, den die Kappe nicht trägt, Raum 269, Frömmigkeit 188
  (`MeldParam`[1] 70 statt 100: ⌊⌊3164 · 70 / 100⌋ · 85 / 100⌋ / 10). Bei 780: 263 und 184, Raum 79. Die Grenze gleich
  dem größten Wert ist hier abgelesen, nicht vom Spiel bestätigt; `GetParameterMaxValue` entscheidet.
- *Belegung:* welche Materia schon in welchem Platz sitzt (`Materia`, `MateriaGrades`), damit die Empfehlung den Umbau
  nennt und was er kostet: Herauslösen gibt eine Materia nur mit einer Chance zurück, sonst ist sie verloren – älter als
  die laufende Erweiterung 100 %, niedriger Grad der laufenden 80 %, hoher Grad 40 % (consolegameswiki, „Materia“,
  „Removal and retrieval“, gelesen 17.12.2026). Die Empfehlung nennt je Umbau den Gewinn und die erwartete Zahl
  verlorener Steine.
- *Bestand an Materia:* wie viele Steine jeder Art und jedes Grades er im Inventar hat; die Empfehlung rechnet wahlweise
  nur mit vorhandenen oder nennt, was fehlt.

Daraus die Menge der möglichen Belegungen je Gegenstand: für jeden Platz ein Wert (oder leer) mit dem höchsten erlaubten
Grad, was über den Raum geht, verfällt. Für die Summe ist der höchste erlaubte Grad nie schlechter: min(Raum, 54) ≥
min(Raum, 36) für jeden Raum, und kein anderer Platz gewinnt dadurch Raum. Ein niedrigerer Grad zählt nur, wenn der
höhere nicht im Bestand ist oder seine Chance im zusätzlichen Platz den Preis treibt (Chancen unter *Grade je Platz*);
nur dafür prüft die Aufzählung ihn.

**Geteilte Gegenstände** (sein Hinweis, 17.11.2026: „bedenke, dass accessoires über mehrere jobs gleich sind. die werte
eher allgemeiner für die möglichen jobs. spezialierung dann bei dem anderen equip auf den konkreten job“). Wer einen
Gegenstand tragen kann, sagt `Item.ClassJobCategory`; Stand Stufe 780/790 (Blatt, 17.11.2026):
- Schmuck je Rollengruppe: „of Slaying“ MNK DRG SAM RPR BST, „of Aiming“ BRD NIN MCH DNC VPR, „of Casting“ BLM SMN RDM
  BLU PCT, „of Healing“ alle Heiler, „of Fending“ alle Tanks.
- Rüstung enger: „of Maiming“ DRG RPR, „of Striking“ MNK SAM BST, „of Scouting“ NIN VPR, „of Aiming“ BRD MCH DNC (Zeilen
  49618 bis 49622); bei Tanks, Heilern und Magiern die Rüstung je ganzer Rolle („of Fending“, Kopf 790: alle sechs
  Tank-Klassen und -Jobs).
- Die Waffe gehört einem Job.

Je mehr Jobs einen Gegenstand tragen, desto allgemeiner seine Materia; die Spezialisierung auf den Job trägt das enger
geteilte. Die Sets kommen aus seinen Gearsets (`RaptureGearsetModule`: bis zu 100, je Job, je 14 Felder mit Materia und
Graden; FFXIVClientStructs 80cb4a7). Werte tragen davon höchstens 12: Waffe, Schild (nur Paladin), Kopf, Körper, Hände,
Beine, Füße, Ohrringe, Halskette, Armreif, zwei Ringe – sonst 11; das Feld Gürtel ist seit dem Wegfall der Gürtel leer,
der Seelenkristall trägt keine Werte (seine Frage, 17.11.2026). Ein Stück ist ein Gegenstand im Bestand (angelegt,
Inventar, Rüstungsschrank), nicht ein Eintrag im Gearset: Ein Gearset verweist auf ein Stück über Zeile, Qualität und
Materia, und gleiche Gegenstände im Bestand sind so viele Stücke, wie dort liegen. Zwei gleiche Ringe, die das Blatt
`Item` nicht als einzigartig führt (etwa Zeile 49322 der Stufe 770; die Ringe der Stufe 790 sind einzigartig), sind zwei
Stücke mit je eigener Belegung. Weicht die Materia eines Gearsets vom Stück ab, gilt die des Stücks, und die Empfehlung
nennt das Set als veraltet.

Bewertet wird gemeinsam: Für jede Kombination der Belegungen aller geteilten Stücke löst jeder Job, der eines davon
trägt, seine übrigen Gegenstände (Schritt 2); gewählt wird die Kombination mit der größten gewichteten Summe, je Ziel
der Rangfolge getrennt – erst das erste Ziel, unter Gleichstand das zweite. Nur gemeinsam aufgezählt ist das exakt und
nicht „erst Schmuck, dann der Rest“ der Reihe nach – die Reihe nach würde den Schmuck für einen Job festlegen, dem ein
anderer die bessere Verteilung abnähme; die Kombinationen kürzt dieselbe Schranke wie in Schritt 2. Gewicht je Job ab
Werk gleich, mehrere Sets eines Jobs teilen sich sein Gewicht; wer einen Job häufiger spielt, kann ihn höher gewichten
(seine Wahl, er spielt alle Kampfjobs, den Maschinisten öfter – CLAUDE.md, „Nutzungsprofil“). Tempostufe und Rolle
(Unbeugsamkeit, Frömmigkeit) gelten je Job, nicht je Gegenstand.

**Schritt 2 – das Optimum darin:** über alle Gegenstände die erreichbaren Summen je Wert, bewertet wie unter
„Was eine Empfehlung braucht“, ohne Essen (siehe „Essen“); danach der Hinweis zum Essen für das gefundene Set.
**Umgekehrt** dient das freie Optimum – die beste Verteilung derselben Zahl Punkte ohne Plätze und Grenzen – als obere
Schranke: Es zeigt, was die Grenzen des Sets kosten, und kürzt die Suche (eine Teilbelegung, die selbst mit dem freien
Rest die beste gefundene nicht mehr erreicht, fällt weg). Ergebnis je Platz: Wert und Grad, ob vorhanden, ob
zusätzlicher Platz mit Chance; je Wert die Punkte bis zur nächsten Stufe; der Gewinn gegenüber den angelegten Melds.

## Was zuerst zählt, je Rolle

Seine Vorgabe (17.11.2026): „bei tanks ist schaden erst an zweiter stelle, an erster stelle steht durchhaltevermögen.
also schaden einstecken oder mitigieren. bei heilern zählt heilvermögen an erster stelle, schaden auch an zweiter. bei
allen anderen ist schaden an erster stelle und durchhaltevermögen bzw. dass man besser geheilt werden kann an zweiter.“

Was die Materia-Werte je Rolle bewirken (akhmorning 7.0: Unbeugsamkeit
„a Tank only linear multiplier that affects all of your outgoing and incoming damage, as well as outgoing healing. It does not affect the heals you receive. It does nothing for non-tanks“;
Entschlossenheit „affects all of your outgoing damage and healing“; Direkter Treffer „does not affect heals“;
Frömmigkeit „a Healer only function“):

| Rolle | an erster Stelle | Materia dafür | an zweiter Stelle | Materia dafür |
|---|---|---|---|---|
| Tank | Durchhalten: Schaden einstecken und mindern | Unbeugsamkeit (erlittener Schaden, Koeffizient 200) | Schaden | Kritisch, Entschlossenheit, Direkt, Unbeugsamkeit (ausgeteilt, 112) |
| Heiler | Heilvermögen: Heilung je Einsatz | Entschlossenheit, Kritisch, Zaubertempo (nur HoT-Stärke) | Schaden, an dritter Stelle MP | Direkt, dazu dieselben; Frömmigkeit (nur MP) zuletzt |
| alle anderen | Schaden | Kritisch, Entschlossenheit, Direkt, Tempo | Durchhalten, besser geheilt werden | keine nach akhmorning: kein Materia-Wert wirkt für sie auf erlittenen Schaden oder empfangene Heilung (der Text der Entschlossenheit lässt es offen, siehe „Offen“); Konstitution (LP) nur über Ausrüstung und Essen |

**Bewertung als Rangfolge:** Zuerst das Optimum des ersten Ziels; unter den Belegungen, die es erreichen, das beste des
zweiten. Wegen der Sprünge erreichen oft viele Belegungen dieselbe Stufe des ersten Ziels – dort entscheidet das zweite.
- *Tank:* Faktor des erlittenen Schadens aus Unbeugsamkeit zuerst; LP und Verteidigung bewegt Materia nicht. Dann
  Schaden wie bei allen. Die eigene Heilung des Tanks gehört nach seinem Wortlaut („schaden einstecken oder mitigieren“)
  nicht zum ersten Ziel; sie wächst mit Unbeugsamkeit (112), Entschlossenheit und Kritisch, nicht mit Direkt
  (akhmorning: Direkt „does not affect heals“). Bei gleichem Schaden zieht die Rangfolge deshalb den Wert vor, der auch
  heilt.
- *Heiler:* Heilung je Einsatz zuerst: f(Entschlossenheit) · (1 + Chance_krit · (Schaden_krit − 1)), für den Anteil der
  HoT-Heilung zusätzlich · f(Tempo) (Tabelle, „Stärke von DoT, HoT, Autoangriff“); der Anteil je Job ist eine Eingabe,
  ohne Quelle unbelegt, und ohne ihn zählt Tempo im ersten Ziel nicht. Die Wirkzeit gehört zur GCD-Stufe (*Tempo* unter
  „Was eine Empfehlung braucht“), nicht zur Heilung je Einsatz. Dann Schaden (Direkt), dann MP je Tick aus Frömmigkeit.
  Seine Präzisierung (17.11.2026): Frömmigkeit ist nur MP-Regeneration (Blatt `BaseParam` 6:
  „Affects MP regeneration … Only applicable when in battle and role is Healer“; akhmorning:
  „a Healer only function that linearly increases the passive MP recovered“ – ein weiterer Vorteil steht in keiner der
  Quellen), und dass ein Heiler kaum noch MP hat, ist selten, außer wenn viele zu beleben waren;
  „daher ist manaregeneration sogar drittrangig“. Seine Mitschnitte stützen das (11. bis 16.11.2026, alle
  Heiler-Aktionen): 21 von 17 509 unter 20 % MP, alle in zwei Episoden mit drei Wiederbelebungen kurz davor (Pilgers
  Pfad 15.11.2026, Welt der Dunkelheit 13.11.2026). In Pilgers Pfad wirkt die Ausrüstung nicht (*Ohne Wirkung der
  Ausrüstung*): Die Episode dort zeigt MP-Mangel ohne Frömmigkeit aus der Ausrüstung und sagt über sie nichts; für die
  Rangfolge der Materia steht die Episode in der Welt der Dunkelheit allein.
- *Alle anderen:* Schaden; das zweite Ziel greift bei der Materia nicht, nur im Hinweis zum Essen (Konstitution bei
  gleichem Schaden).
- *Geteilte Gegenstände:* Jeder Job bewertet nach seiner Rolle; ein Stück, das nur eine Rolle trägt, folgt ihr ganz.
- *Gegenposition:* Seine allgemeine Regel gewichtet Sicherheit mit der Wahrscheinlichkeit, dass der Schaden eintritt
  (CLAUDE.md, „Spielweise“). Eine strenge Rangfolge setzt beim Tank alle Materia auf Unbeugsamkeit, auch wo ein Inhalt
  kaum trifft. Ab Werk gilt seine Rangfolge; als Option eine Gewichtung zwischen erstem und zweitem Ziel, mit der
  Rangfolge als Voreinstellung (CLAUDE.md, „Spielweise“: seine Regel ist die Voreinstellung, kein Grund, die Option zu
  verwerfen). Die Nullvariante ist die strenge Rangfolge: Ein Tank verliert Schaden, wo der Inhalt kaum trifft. Die
  Gewichtung holt diesen Schaden zurück, braucht aber ein Maß, wie wahrscheinlich ein Treffer kommt; ein festes Gewicht
  ohne dieses Maß wäre eine Zahl ohne Herleitung. Welches Maß trägt, ist offen („Offen“).

## Was eine Empfehlung braucht

- *Bestand:* die Gearsets mit Schritt 1 (siehe „Geteilte Gegenstände“), die angelegte Ausrüstung
  (`InventoryType.EquippedItems`) als laufendes Set; die Werte des Charakters (`PlayerState.Attributes`, Konzept 03,
  „Die eigene Geschwindigkeit: Ausrüstung, Materia, Essen“) als Gegenprobe der Summe; Job und Stufe (Stufenwerte, Rolle
  für Unbeugsamkeit).
- *Bewertung:* je Rolle in der Rangfolge aus „Was zuerst zählt, je Rolle“; der Schadensfaktor aus den Werten, die
  Materia bewegt: f(Entschlossenheit) · f(Unbeugsamkeit, nur Tanks) · [Anteil ohne sichere Treffer · (1 + Chance_krit ·
  (Schaden_krit − 1)) · (1 + 0,25 · Chance_direkt) + Anteile sicherer kritischer oder direkter Treffer mit ihrem eigenen
  Faktor], dazu das Tempo (*Tempo*). Die Anteile je Job sind Eingaben, ohne Quelle je Job unbelegt. Gerechnet wird ohne
  Gruppenbuffs; mit ihnen wiegt Kritisch etwas mehr und Direkt etwas weniger (*Keine feste Reihenfolge der
  Schadenswerte*). Hauptwert und Waffenschaden bewegt Materia auf Stufe 100 nicht; sie sind für den Vergleich zweier
  Melds ein gemeinsamer Faktor und fallen heraus – der unbelegte Faktor des Hauptwerts trägt die Empfehlung also nicht.
- *Tempo:* Mehr Tempo bringt GCDs je Zeit und stärkere DoTs, HoTs und Autoangriffe; ob eine schnellere GCD-Stufe einem
  Job nützt, hängt an seiner Rotation (Buff-Fenster, die eine feste Zahl GCDs fassen). Für das Weben zählt das
  Webfenster, nicht das Tempo; nur beim Mönch hinge der zweite Weave am Tempo, und erst rund 600 Punkte Schnelligkeit
  über seinem heutigen Wert [Schätzung aus Konzept 03]. Schwellen je Weave und Messung: Konzept 03,
  „Wie stark das Tempo sich ändern müsste“. Gear Planner beantwortet den Wert einer Stufe mit einer Simulation je Job.
  Ohne Simulation ist eine GCD-Stufe ein Intervall der Tempowerte – von ihrer Untergrenze bis vor die nächste Schwelle
  –, das die Lösung nicht verlässt: Die Empfehlung rechnet die Lösung je erreichbarer Stufe und nennt je Stufe den
  Schadensfaktor ohne Tempo und den Abstand zur heutigen; Voreinstellung ist die heutige. Innerhalb einer Stufe zählt
  Tempo mit seiner DoT-, HoT- und Autoangriffsstärke, und überschüssiges Tempo legt die Empfehlung in andere Werte um,
  solange die Untergrenze hält. Welche Stufe einem Job mehr bringt als ihr Verlust an Kritisch, Direkt und
  Entschlossenheit, entscheidet ohne Simulation keine Formel; das steht bei jeder Stufe als unbelegt. Bei gehasteten
  Jobs sind die Schwellen selbst unbelegt (Tabelle, Zeile Hast); dort gilt der gemessene GCD (siehe „Prüfweg“).
- *Lösung (Schritt 2):* Melds hängen voneinander ab (Grenzen je Gegenstand, Sprünge über das ganze Set); einzeln die
  beste Materia je Platz zu wählen verfehlt das Optimum, wo ein Punkt eine Stufe verfehlt. Die Belegungen aus Schritt 1
  sind je Gegenstand wenige, über 11 oder 12 Gegenstände viele: Über die Gegenstände hinweg werden die erreichbaren
  Summen fortgeschrieben, dominierte verworfen (für Tempo nur innerhalb der Stufe), mit dem freien Optimum als Schranke;
  am Ende jede Summe ohne Essen exakt bewertet. Für das beste Set dann jedes Essen einzeln, mit der Formel unter
  „Essen“, bewertet wie unter *Bewertung*.

## Wege zur Empfehlung

- *0 – nichts:* Er nutzt Character Panel Refined (Stufen) und xivgear.app (Melds). Stärke: keine Arbeit, xivgear
  simuliert jeden Job. Schwäche: zwei fremde Werkzeuge, xivgear außerhalb des Spiels, das angelegte Set muss er
  übertragen.
- *1 – Stufen anzeigen:* je Wert der nächste und vorige Stufenwert und die Punkte ohne Wirkung, aus dem angelegten Set.
  Stärke: klein, exakt, ohne Annahme über Rotationen. Schwäche: keine Empfehlung; deckt sich mit Character Panel
  Refined.
- *2 – Melds empfehlen ohne Simulation (empfohlen):* Bewertung wie unter „Was eine Empfehlung braucht“ je erreichbarer
  GCD-Stufe, Lösung über die Summen. Stärke: im Spiel, aus dem angelegten Set, unabhängig vom Essen, dazu der Hinweis
  auf das beste Essen, für jeden Job dieselbe Formel (Ebene „alle“) mit seinen Anteilen sicherer Treffer, Sprünge und
  Grenzen exakt. Schwäche: Den Wert einer GCD-Stufe selbst beantwortet sie nicht; sie zeigt jede erreichbare statt
  einer.
- *3 – Melds mit Simulation:* wie Gear Planner, je Job eine Rotationssimulation. Stärke: beantwortet auch das Tempo.
  Schwäche: eine Simulation je Job ist ein eigenes Werk und veraltet mit jedem Patch; RSR hat Rotationen, aber kein
  Zeitmodell, das Schaden über einen Kampf rechnet.
- *Antithese gegen 2:* Ein Optimierer ohne Simulation empfiehlt bei Jobs mit Tempostufe falsch. Entkräftet für die
  Verteilung: Die Empfehlung verlässt keine GCD-Stufe und rechnet jede erreichbare; sie verteilt Kritisch, Direkt,
  Entschlossenheit, Unbeugsamkeit und das Tempo innerhalb der Stufe. Hält für den Wert der Stufe selbst: Welche einem
  Job mehr bringt, beantwortet nur eine Simulation (Weg 3, nicht gewählt); ohne sie nennt die Empfehlung je Stufe den
  Schadensfaktor ohne Tempo. Preis: Ein Spieler, der eine Stufe ohne diesen Vergleich wählt, kann Schaden verschenken,
  den die Empfehlung nicht beziffert.
- *Antithese gegen „Schaden zuerst“:* durch seine Vorgabe entschieden – je Rolle ein erstes und ein zweites Ziel (siehe
  „Was zuerst zählt, je Rolle“).
- *Antithese gegen 1 und 2:* Character Panel Refined zeigt die Stufen schon. Für 2 hält das nicht: Es empfiehlt keine
  Melds.
- *Falsifikation von Weg 2:* „Kein Defekt“: Seine Melds sind schon optimal; dann nennt die Empfehlung den Gewinn 0, und
  der Preis ist nur der Bau. „Option falsch“: Ohne Simulation wählt sie bei Jobs mit Tempostufe falsch; das hält nur für
  den Wert der Stufe selbst (*Antithese gegen 2*). „Ausgeliefert, und nichts ändert sich“: Er meldet nicht um, weil das
  Herauslösen Steine kostet (hoher Grad der laufenden Erweiterung zu 40 % zurück) und der Gewinn klein sein kann – die
  Schadenswerte liegen auf Hundertstel Prozent beieinander (*Keine feste Reihenfolge der Schadenswerte*). Deshalb nennt
  die Empfehlung je Umbau Gewinn und erwartete verlorene Steine (*Belegung* unter
  „Erst was einsetzbar ist, dann das Optimum“), und die Wahl bleibt seine. In Pilgers Pfad, im Palast der Toten und in
  PvP wirkt sie nicht (*Ohne Wirkung der Ausrüstung*).

## Anforderungen und tragende Annahmen

Das Konzept handelt nicht im Kampf; es führt die Rückführung trotzdem, weil vor jedem Code die Falsifikation gegen das
ganze Konzept steht (CLAUDE.md, „Definition of Ready: erst das vollständige Konzept, dann Code“).

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| A1 | Sein Auftrag (17.11.2026): welche Werte wann welchen Bonus bringen und ab welchem Wert die nächste Verbesserung kommt | Jede Formel mit Quelle und Status; je Wert die Punkte je Stufe und die nächste Stufe | „Die Werte und ihre Formeln“, *Die Sprünge* | akhmorning, `ParamGrow`, `BaseParam` | „Prüfweg“: Frömmigkeit für `Main`, Puppe für den GCD unter Hast |
| A2 | Seine Präzisierung (17.11.2026): erst was einsetzbar ist, dann das Optimum | Schritt 1 liest Plätze, Grade, Raum, Belegung und Bestand aus Spiel und Blättern; Schritt 2 verlässt diese Menge nicht | „Erst was einsetzbar ist, dann das Optimum“ | `Item`, `InventoryItem`, consolegameswiki „Materia“ | „Prüfweg“: `GetParameterMaxValue` gegen die Formel; vollständige Aufzählung an einem kleinen Set |
| A3 | Seine Vorgabe (17.11.2026): Rangfolge der Ziele je Rolle | Das zweite Ziel entscheidet nur unter Belegungen, die das erste gleich gut erreichen | „Was zuerst zählt, je Rolle“ | akhmorning (Wirkung je Wert) | „Prüfweg“: vollständige Aufzählung an einem kleinen Set |
| A4 | Seine Präzisierung (17.11.2026): Essen höchstens als Hinweis | Die Materia-Empfehlung rechnet ohne Essen; der Hinweis zum Essen ändert sie nicht | „Essen“ | sein Wortlaut | Konstruktion, kein eigener Messweg |
| A5 | Sein Hinweis (17.11.2026): Schmuck ist über mehrere Jobs gleich | Ein geteiltes Stück wird für alle Jobs bewertet, die es tragen | „Geteilte Gegenstände“ | `Item.ClassJobCategory` | „Prüfweg“: vollständige Aufzählung an einem kleinen Set mit zwei Jobs |

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *`Main` = 440 auf Stufe 100* (Werkzeugquellen, akhmorning). Stimmt es nicht, liegen die Stufen von Entschlossenheit
  und Frömmigkeit anders, und eine Empfehlung, die eine Stufe genau erreichen soll, verfehlt sie. Lauf: „Prüfweg“,
  Frömmigkeit.
- *Die Grenze je Gegenstand ist sein größter Wert* (im Beispiel abgelesen). Stimmt es nicht, rechnet der Raum falsch;
  die Empfehlung nimmt die Grenze deshalb aus `GetParameterMaxValue`, und die Annahme trägt nur das Beispiel. Lauf:
  „Prüfweg“, Grenzen.
- *Die Anteile sicherer Treffer und der HoT-Heilung je Job* sind Eingaben ohne Quelle. Stimmen sie nicht, verschiebt
  sich das Gewicht zwischen Kritisch, Direkt und Tempo, und weil die Schadenswerte auf Hundertstel Prozent beieinander
  liegen, wechselt dann die Wahl [Schätzung: um Hundertstel Prozent Schaden]. Lauf: unbelegt.
- *Keine Materia hebt die empfangene Heilung* (akhmorning). Stimmt es nicht, hätten die Rollen außer Tank und Heiler ein
  zweites Ziel für die Materia. Lauf: „Offen“.

## Prüfweg

- Die Formeln gegen das Spiel: Das Charakterfenster des Spiels zeigt nur die Werte, nicht ihre Wirkung; Prozente und GCD
  zeigt erst Character Panel Refined („adding useful stats like critical hit and direct hit percentages“, README,
  gelesen 17.12.2026), und das rechnet dieselben Formeln – keine Gegenprobe. `Main` prüft die Frömmigkeit: Ein Heiler
  mit zwei Frömmigkeitswerten beiderseits einer mit `Main` = 440 berechneten Stufe muss im Kampf je Tick genau 1 MP mehr
  erhalten (ACT-Mitschnitt) [Schätzung: Der Tick hat keine Zufallskomponente; akhmorning nennt für Frömmigkeit keine].
  Schaden eignet sich dafür nicht: Eine Stufe der Entschlossenheit hebt ihn um 0,1 %, die Streuung ist ±5 % (akhmorning,
  „Damage & Healing“).
- Der GCD unter dauernder Hast: an der Puppe an zwei Tempowerten beiderseits einer berechneten Schwelle gemessen, wie in
  Konzept 03, „Wie stark das Tempo sich ändern müsste“.
- Die Grenzen: `GetParameterMaxValue` des Spiels gegen die Formel aus Gear Planner je angelegtem Gegenstand; dazu die
  rote Färbung im Meld-Fenster (consolegameswiki).
- Die Lösung gegen eine vollständige Aufzählung an einem kleinen Set (zwei, drei Gegenstände, für geteilte Stücke mit
  zwei Jobs), wo das Durchprobieren aller Melds geht.

## Offen

Die Punkte bleiben offen, bis er das Nebenprojekt neu aufnimmt (TODO,
„Nebenprojekt: Charakterwerte, Stufen und Materia-Empfehlung“); jeder nennt seinen Prüfweg.

- `Main` auf Stufe 100 (440): in keinem Blatt gefunden; Werkzeugquellen und akhmorning stimmen überein. Bis zur Prüfung
  über die Frömmigkeit (siehe „Prüfweg“) unbelegt am Spiel.
- Der Faktor des Hauptwerts je Stufe (Werkzeugtabelle „after some testing“): für die Empfehlung ohne Belang (fällt
  heraus), für jede Aussage über absoluten Schaden unbelegt.
- Ob Entschlossenheit (und Unbeugsamkeit) auch empfangene Heilung hebt (seine Frage, 17.11.2026). Der Text des Spiels
  lässt es offen (`BaseParam` 44, deutsch: „desto höher … die Höhe der durch Magie geheilten LP“; englisch:
  „the amount of HP restored by healing spells“; 19: „regenerierte LP“); akhmorning sagt für beide
  „It does not affect the heals you receive“ – Community-Forschung, nicht von mir gemessen. Prüfweg: dieselbe Heilaktion
  desselben Heilers auf ihn, ohne kritische Treffer, unter zwei seiner Sets mit verschiedener Entschlossenheit; die
  Streuung einer Heilung (±3 %, akhmorning, „Damage & Healing“) verlangt viele Treffer je Set. Bis dahin gilt die
  Aussage der Quelle, und für die Rollen außer Tank und Heiler wirkt keine Materia auf ihr zweites Ziel.
- Das Maß für die Gewichtung zwischen erstem und zweitem Ziel (*Gegenposition* unter „Was zuerst zählt, je Rolle“): wie
  wahrscheinlich ein Inhalt trifft. Ohne dieses Maß bleibt die Rangfolge die einzige Bewertung.
