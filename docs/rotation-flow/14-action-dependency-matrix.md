# 14 · Abhängigkeitsmatrix der Aktionen je Job

**Leitfrage:** Wie hängen die Aktionen eines Jobs voneinander ab, und welche wirkt der Baum nie?

Die Prüfhistorie steht im Archiv (A160, A162 bis A167 und die Einträge, die dieses Konzept nennt).

## Antwort

**Auftrag (seine Vorgabe):** „erstelle eine abhängigkeitsmatrix aller spells, abilitys und skills eines
jobs zueinander. mache das für jeden job einzeln. finde heraus, ob irgendwelche fähigkeiten nicht
genutzt werden. prüfe das konzept und die matrix danach kritisch auf fehler bei der erstellung und den
wechselwirkungen."

**Die Matrix wird erzeugt, nicht von Hand geführt:** `.github/scripts/audit/generate_action_matrix.py`
schreibt je Job `docs/action-matrix/<JOB>.md` (Aktionen, Stufe im Baum „Universell zuerst“, Nutzung, Beziehungen) und
`<JOB>.csv` (die Matrix selbst: Zeile = Aktion, Spalte = worauf sie sich bezieht, Zelle = Art der
Beziehung). `docs/action-matrix/README.md` fasst die Nutzung je Job zusammen. Das Skript trägt einen
Selbsttest gegen konstruierte Texte und konstruierten Code; `--check` meldet veraltete Dateien und
läuft in der CI.

**Jede Kampfaktion, die ein Spieler auslösen kann und die ohne Sonderlage Schaden, Heilung oder
Schutz bringt, hat in den Standardrotationen einen Aufruf.**
Ob ein Aufruf erreicht wird — hinter welcher Einstellung, auf welcher Stufe, in welcher Lage —, sagt
die Matrix nicht (Grenzen). Was maschinell nicht als gewirkt erscheint („ungenutzt" oder „nur
gelesen"), zerfällt in fünf Klassen (die erzeugten Dateien tragen ihr Datum; `--check` hält sie in der CI aktuell):

| Klasse | Aktionen | Warum nicht gewirkt |
|---|---|---|
| Behälter | Gemshine, Precious Brilliance, Astral Flow (SMN) · Play I–III, Minor Arcana (AST) · Serpent's Tail, Twinfang, Twinblood (VPR) · Riposte, Zwerchhau, Redoublement, Moulinet, Reprise (RDM) · Motive und Musen (PCT) · Iaijutsu, Tsubame-gaeshi (SAM) · Masterful Blitz (MNK) · Ninjutsu (NIN) · Continuation (GNB) | Der Knopf wird zu einer anderen Aktion; RSR ruft die Zielaktion, und das Spiel führt die angepasste Id aus (`BaseAction.Use`, `AdjustedID`). Wo eine Regel den Behälter in einer Bedingung liest, steht er als „nur gelesen" |
| Begleiter und Automatik | Akh Morn, Revelation, Exodus, Wyrmwave, Scarlet Flame, Luxwave, Everlasting Flight (SMN) · Embrace, Seraphic Veil (SCH) · Arm Punch, Roller Dash, Pile Bunker, Crowned Collider, Rook Overload (MCH) · Hollow Nozuchi (NIN) | Wirktext: „cannot be assigned to a hotbar"; der Begleiter oder ein Auslöser führt sie aus |
| Limit Breaks | je Job drei | ohne Wirktext im Datensatz; RSR wirkt den Limit Break der vollen Leiste nur ohne anderen Spieler in der Gruppe, über die Stufe, die das Spiel nennt, nicht über die Aktion je Job („Use the Limit Break when no other player is in the party", ab Werk an; Konzept 03, „Limit Break allein“, A628) |
| Hilfsaktionen | Rescue, Leg Graze, Foot Graze, das Ablegen der Tankhaltung (Release …) | Sie bringen ohne Sonderlage weder Schaden noch Heilung noch Schutz: Rescue zieht einen Spieler, das Ablegen der Haltung gibt die Feindseligkeit ab, Leg Graze verlangsamt und Foot Graze bindet einen Gegner (nützlich nur, um sich von ihm abzusetzen). Nicht automatisiert — Schluss aus der Wirkung, kein Beleg für eine Absicht. Sleep und Repose wirkt RSR, um ein gegnerisches Wirken zu stoppen (Konzept 08, „Ein gegnerisches Wirken stoppen“). Dissolve Union gehört nicht dazu: Der Gelehrte löst damit seine Verbindung über der Schwelle seiner Einstellung und von einem Tank unter Living Dead, solange RSR dessen Heilung für den Auslöser zurückhält: Die Feenverbindung heilt fortlaufend und unterliefe die Rückhaltung (A306, A324) |
| **Knopfwechsel gesperrt** | Detonator (MCH) | `WildfirePvE` führt Wildfire als `StatusProvide` und schließt den gewechselten Knopf aus (`ModifyWildfirePvE`: `!DetonatorPvEReady`); Wildfire zündet mit allen Stapeln von selbst. Siehe „Wo eine Aktion einen Status aufhebt" |

Improvised Finish (DNC) sperrt `ImprovisationPvE` ebenso: Es führt Improvisation als `StatusProvide` und verweigert
sich, solange der Knopf gewechselt hat. `DNC_Reborn` ruft Improvised Finish deshalb eigens (siehe „Wechselwirkungen und
Zeit").

Eine Aktion, die eine Rotation in einer lokalen Variable wählt und über sie wirkt, zählt als gewirkt: deklariert mit
der Aktion (`var sleep = … SleepPvE;`) oder später in einem Zweig belegt (`thunderAction = HighThunderPvE;` beim
Schwarzmagier, A1076). Eine Variable, die nur mit `CanUse(out _)` fragt, wirkt nichts.

## Die Stufen (seine Vorgabe „universell zuerst")

Das Skript ordnet jede Aktion der höchsten Stufe zu, auf der jeder Job der Stufe sie hat. Die Stufen
sind seine: alle → Heiler · Tanks · Damage Dealer → Fernkämpfer · Magier · Nahkämpfer →
Monk und Samurai · Dragoon und Schnitter · Ninja und Viper → Job.

| Stufe | Gemeinsame Aktionen |
|---|---|
| alle | Sprint |
| Tanks | Rampart, Reflexion (Reprisal), Provoke, Shirk, Interject, Low Blow, Arm's Length |
| Heiler | Esuna, Lucid Dreaming, Swiftcast, Surecast, Repose, Rescue |
| Damage Dealer | — |
| Nahkämpfer | Second Wind, Bloodbath, Feint, Leg Sweep, True North, Arm's Length |
| Fernkämpfer | Second Wind, Head Graze, Leg Graze, Foot Graze, Peloton, Arm's Length |
| Magier | Addle, Lucid Dreaming, Swiftcast, Surecast, Sleep |
| Nahkampf-Paare | — |

**Die gemeinsamen Aktionen des Spiels folgen dem Baum nicht überall** (Gegenposition zur
Stufenordnung, zur Kenntnis):
- Arm's Length haben Tanks, Nahkämpfer und Fernkämpfer, Second Wind haben Nahkämpfer und
  Fernkämpfer. Auf der Stufe „Damage Dealer" steht deshalb nichts, weil die Magier sie nicht haben.
- Lucid Dreaming, Swiftcast und Surecast teilen Heiler und Magier, über die Grenze zwischen Heilern und
  Damage Dealern hinweg.
- Die Nahkampf-Paare teilen keine Aktion; sie sind im Spiel Ausrüstungsgruppen, keine
  Aktionsgruppen (Schluss).

Für Regeln heißt das: Eine Regel über Arm's Length oder Swiftcast sitzt nicht in einem Ast des
Baums, sondern quer dazu. Die Matrix zeigt es; eine Entscheidung verlangt es nicht.

## Was die Matrix enthält

**Zwei Ebenen, getrennt geführt**, weil eine Abweichung zwischen ihnen selbst ein Befund ist:

| Ebene | Quelle | Beziehungen |
|---|---|---|
| Spiel | Wirktexte in `ActionId.resx`, Eigenschaften in `Rotation.resx` | Combo nach · Knopf wird zu · gemeinsame Abklingzeit · braucht Status · darf Status nicht haben · Bedingung ohne Status · kostet Ressource · Ausbau durch Eigenschaft |
| RSR | Basisrotation (`Modify…`: `StatusNeed`, `StatusProvide`, `ComboIds`, `ActionCheck`) und Standardrotation | StatusNeed · ComboIds · ActionCheck liest · Regel prüft (Bedingung derselben oder einer umschließenden Abfrage) · Regel sperrt vorher (frühere Abfrage derselben Methode, die ohne Wirken zurückkehrt) |
| Zeit und Wechselwirkung | Wirktexte; die Aktionssperren am Anfang der GCD- und Fähigkeitswahl und die Bewegungssperren (`Configs`) | Art (Abwehr, Heilung, Angriff, sonstige) · Kanal und die RSR-Sperre, die ihn hält · hebt Status auf · nicht nutzbar unter Status · Verlängerung mit Obergrenze · Stapel · Umschalten · Ressource erzeugt und verbraucht · Kreisläufe · leere Werte im Wirktext |

*Abweichung der erzeugten Matrix:* Für die Kanäle, die RSR nach der allgemeinen Regel hält (Flamethrower, Apokalypsis,
Chelonian Gate; Abschnitt „Wo Angriff die Abwehr beendet: die Kanäle“), schreibt die Matrix „keine Aktionssperre: RSRs
nächste Aktion beendet ihn“; sie kennt nur die Sperren je Job (`PldlockCasting`, `AstlockCasting`). Phantom Flurry
(Blaumagier) fehlt in ihrer Kanalliste: Sein Wirktext lautet „Effect ends upon using an action other than Phantom Flurry
or moving“ und fällt nicht unter die Formel, an der die Matrix Kanäle erkennt. Wer die Matrix liest, erhält für vier
Kanäle eine falsche Sperre (TODO, „Aktionsmatrix: gehaltene Kanäle ohne Sperre, Phantom Flurry fehlt“).

**Nutzung je Aktion:**
- *direkt*: gewirkt — `CanUse` mit echtem Ausgabeziel (`out act`, `out var act`) oder als die
  auszuführende Aktion zurückgegeben (`return X;`, `act = X`) — in der Standardrotation, in der
  Basisrotation außerhalb der `Modify`-Rümpfe, im zentralen Dispatch, oder über eine
  Stellvertreter-Eigenschaft (`TankStance`, `Raise`).
- *über andere Aktion*: Eine gewirkte Aktion wird laut Wirktext oder Eigenschaft zu ihr, oder eine
  gleichnamige Variante mit anderer Id wird gewirkt (die Mudras des Ninja, `JinPvE_18807`). Nicht, wenn
  die Basisaktion per `StatusProvide` genau den Status ausschließt, den die Zielaktion braucht: Dann
  verweigert sie sich, solange der Knopf gewechselt ist, und die Zielaktion ist *ungenutzt* mit diesem
  Grund. Die Sperre gilt nicht in den letzten `StatusRefreshGcdCount` GCDs des Status und nicht bei
  ausgeschaltetem `ShouldCheckStatus`; dort geht der Wurf der Basisaktion als Zielaktion hinaus.
- *nur geprüft*: nur als `CanUse(out _)` gefragt, eine Bedingung, kein Wirken.
- *nur gelesen*: kommt in anderen Bedingungen vor, wird aber nie gewirkt.
- *ungenutzt*: keines davon.

**Abgleich Wirktext ↔ Code:** Nennt der Wirktext eine Statusbedingung und führt die Basisrotation
dafür weder `StatusNeed` noch `ActionCheck`, steht die Aktion in der Liste. Unter den bewerteten Jobs
stehen dort Manafont (BLM), Improvised Finish (DNC) und die Eukrasia-Aktionen (SGE). Keiner ist ein
Befund, aus demselben Grund: Die Bedingung steht in einer Eigenschaft oder einem umschließenden `if`, das
der Abgleich nicht verfolgt. Beim Blaumagier stehen Chelonian Gate (Auspicious Trance) und Cold Fog (Touch
of Frost) dort, ebenfalls ohne Befund: Der Status ist die Bedingung des Folgezaubers, dessen Text im selben
Wirktext steht (Divine Cataract, White Death), und `BlueMageRotation` verlangt ihn dort über `StatusNeed`
(Blatt `ActionTransient` 23273 und 23267, xivapi v2, 16.11.2026).
- Manafont wird in `BLM_Reborn` nur in Astral Fire gewirkt (`NeedManafont`).
- Improvised Finish wirkt `DNC_Reborn` nur unter `ImprovisedFinishPvEReady` — der Knopf von
  Improvisation ist dann Improvised Finish, Improvisation liegt also.
- Die Eukrasia-Aktionen wirkt `SGE_Reborn` nur unter Eukrasia: hinter `if (!HasEukrasia) { … return … }`
  oder mit `HasEukrasia &&` in der Bedingung. Sie sind der Knopf, zu dem Dosis, Diagnosis und
  Prognosis unter Eukrasia werden.

## Grenzen, bewusst hingenommen

- **Keine Lernstufen im Datensatz** (die Charakterstufe, ab der eine Aktion verfügbar ist). Ob eine Aktion unter
  Stufensynchronisation fehlt, ist hier nicht erkennbar. Die Ausbauketten zeigen nur, dass der Griff auf der Grundaktion liegt (Konzept 05).
- **Ein Parameter wird nicht verfolgt.** Wirkt eine Hilfsmethode eine Aktion, die sie als Parameter bekommt
  (`action.CanUse(out act)`), zählt der Aufruf mit dieser Aktion nicht als Wirken; eine lokale Variable gilt je Methode.
- **Bedingungen über Eigenschaften oder Hilfsmethoden werden nicht verfolgt.** `InTwoMIsBurst`,
  `HoldAreaDefense(…)` und ähnliche erscheinen nicht als Kante zu den Aktionen, die sie lesen.
- **„direkt" heißt: Es gibt einen Aufruf.** Ob er erreichbar ist (Optionen, Stufe, Lage), sagt die
  Matrix nicht.
- **Begleiter und Behälter** werden am Wirktext erkannt („cannot be assigned to a hotbar", „changes
  to"), nicht an Spieldaten.
- **Ressourcenerzeuger** stehen in den Wirktexten selten; die Kante „kostet" zeigt den Verbraucher,
  selten den Erzeuger. Ressourcennamen aus zwei Wörtern kennt das Skript als Liste (Soul Voice, Lemure
  Shroud, …), weil die Texte das vorige Feld in den Namen laufen lassen.
- **Vom Spiel ausgeblendete Namen:** Hängt ein Combo-Vorgänger von einer Eigenschaft ab, lässt der
  Wirktext ihn leer (wie eine Potenz); dann fehlt die Combo-Kante.
- **Nicht erfasst:** fremde Rotationen (`layout.is_third_party`), PvP (die PvP-Rotationen prüft Konzept 25 je Job gegen den
  Job-Guide). Blaumagier und Beastmaster werden erzeugt, der Index kennzeichnet sie als begrenzte Jobs; ihre
  Kandidaten im Abgleich Wirktext ↔ Code sind bewertet („Was die Matrix enthält"; der Beastmaster hat keinen).
- **Die Zahlen altern** mit jeder Rotationsänderung; die erzeugten Dateien tragen ihr Datum,
  `--check` zeigt, ob sie noch stimmen.

## Wechselwirkungen und Zeit

**Auftrag (seine Vorgabe):** „prüfe alle erfassten fähigkeiten der einzelen jobs auf vollständigkeit und
vollständiger beschreibung der fähigkeiten. prüfe wechselwirkungen mit anderen fähigkeiten.
nebenprüfung: schränkt die nutzung von defensive skills die offensiven skills ein oder hebt diese auf?
oder werden sie defensive skills durch die nutzung von offensive skills aufgehoben. […] evtl. ist bei
einigen ein quasi-perpetum-mobile möglich zu erschaffen oder positive effekte extrem auszureizen."
Dazu seine Präzisierung: Eine Sicherheitsbewertung braucht eine Wahrscheinlichkeit (CLAUDE.md).

**Sachstand:** Der Generator liest aus den Wirktexten, was eine Aktion zeitlich und im Zusammenspiel
tut, und schreibt es je Job in den Abschnitt „Wechselwirkungen und Zeit" der Matrix. Die Befunde dieses Abschnitts
sind daraus und aus dem Code erhoben; wo eine Spielmechanik nicht im Text steht, ist sie als Schluss
markiert.

### Wo Angriff die Abwehr beendet: die Kanäle

Vier Schutzaktionen sind Kanäle — „Effect ends upon using another action or moving". Jede weitere
Aktion beendet sie, auch ein Angriff. Chelonian Gate (Blaumagier) hält RSR nach der allgemeinen Regel („Ein Kanal, den
eine weitere Aktion beendet, hält RSR, solange er nützt“); die übrigen drei stehen in der Tabelle. RSR wirkt nach jeder Aktion sofort die nächste; ohne Sperre
beendet es seinen eigenen Kanal also mit dem nächsten GCD oder der nächsten Fähigkeit.

| Aktion | Was der Kanal trägt (Wirktext) | Was nach dem Abbruch bleibt | RSR-Sperre (Voreinstellung) |
|---|---|---|---|
| Passage of Arms (Paladin) | Blockrate 100 %, Gruppe im Kegel hinter ihm nimmt 85 % Schaden, 18 s | Arms Up (Status 1176, −15 %) auf jedem Mitglied, das im Kegel stand, rund 5 s (The Balance, Paladin Basic Guide, wörtlich gelesen 17.12.2026; Wiki 3 bis 5 s; das Spielblatt nennt keine Dauer) | `PldlockCasting` (an): hält GCD und Fähigkeiten, solange der angekündigte Treffer aussteht (`DataCenter.AreaHitPending`). `PosPassageOfArms` (an) sperrt Bewegung, nur mit `PoslockCasting` (aus) |
| Collective Unconscious (Astrologe) | Ring 18 s, darin Wheel of Fortune (Regen) fortlaufend | Minderung −10 % für 10 s, als Zusatzeffekt beim Wirken vergeben; sie bleibt nach dem Abbruch (The Balance, Astrologian Skills Overview, gelesen 17.12.2026: „If you use CU and cancel it instantly, you’ll have ten seconds of mitigation“). Der Wirktext trennt es nicht, und die drei Status 847 bis 849 heißen gleich; 849 ist die Minderung („Damage taken is reduced“) | `AstlockCasting` (aus), gebaut wie beim Paladin; Bewegungssperre `PosCollectiveUnconscious` (an), nur mit `PoslockCasting` (aus) |
| Improvisation (Tänzer) | Stapel Rising Rhythm alle 3 s bis 4; Regen 15 s | Regen (Schluss aus dem Textaufbau) | keine Aktionssperre; Bewegungssperre `PosImprovisation` (an), nur mit `PoslockCasting` (aus) |

**Im Kampf:**
- **Paladin:** RSR wirkt Passage of Arms nur, wenn ein Flächentreffer angekündigt ist (Zauberleiste oder
  BossMod-Raidwide im Fenster). Die Sperre hält GCD und Fähigkeiten, solange der Treffer aussteht
  (`DataCenter.AreaHitPending`: das Flächensignal oder ein BossMod-Raidwide im Fenster, auch in den letzten 0,6 s, in
  denen das Signal schon losgelassen hat); danach beendet die nächste Aktion den Kanal. So verlangt es der
  Einstellungstext von „Don't break Passage of Arms" („is up for AoE mitigation"). Der Treffer ist angekündigt, die
  Wahrscheinlichkeit also hoch; die Sperre kostet GCDs bis zum Treffer — das trägt seine Präzisierung, und ab Werk an
  steht sie als der im Kampf sinnvollere Wert (seine Vorgabe, 29.09.2026; A250). Ohne Sperre schützt die Aktion nur
  einen Treffer, der in den rund 5 s Arms Up nach RSRs nächster Aktion landet — die kommt spätestens nach einem GCD —,
  und ihre Abklingzeit ist verbraucht. Ohne die Frage nach dem Treffer hielte der GCD-Pfad, bis eine Fähigkeit den Kanal
  beendet — bis zu 18 s ohne GCD, der Fall seines Extrembeispiels (A164).
- **Astrologe:** Die Minderung bleibt nach dem Abbruch; der Kanal verlängert nur das Regen. Die Sperre
  hielte dafür bis zum Treffer auch die GCD-Heilungen des Astrologen zurück. Ohne Sperre verliert er
  wenig; deshalb steht sie ab Werk aus.
- **Tänzer:** `DNC_Reborn` schließt den Tanz sofort mit Improvised Finish ab: 5 % Barriere für 30 s für
  die Gruppe in 8 y (0 Stapel, Job-Guide); verloren geht höchstens der Rest eines GCDs Regen, den die
  nächste Aktion ohnehin beendet hätte.
  *Stapel vor einem angekündigten Treffer aufbauen entfällt (A320).* Die Barriere wächst je Stapel um einen Prozentpunkt
  der maximalen LP, der vierte um zwei (6, 7, 8, 10 %); ein Stapel kostet drei Sekunden ohne jede Aktion und ohne
  Bewegung („Effect ends upon using another action or moving", `ActionId.resx`). Ob der Zuwachs einen Tod verhindert,
  ist nur rechenbar, wo die Größe des Treffers bekannt ist – beim laufenden, gemessenen Wirken
  (`AnnouncedAreaShare`). Dort bleiben bis zum Snapshot drei bis fünf Sekunden, also höchstens ein Stapel: ein
  Prozentpunkt mehr, gegen drei Sekunden ohne Aktion, und nur, wenn Improvisation gerade läuft – RSR beginnt sie für
  die Heilung nach einem Treffer, nicht vor ihm. Eine Ansage von BossModReborn nennt keine Größe, dort wäre jeder
  Stapel eine Wette. Die Wahrscheinlichkeit, dass die Regel einen Tod verhindert, ist nicht messbar und nach der
  Rechnung klein; die Kosten fallen sicher an.

**Ein Kanal, den eine weitere Aktion beendet, hält RSR, solange er nützt (A380, für alle Kanäle A733).** Gilt für
jeden Kanal, der mit einer weiteren Aktion endet und dessen Nutzen bis zu seinem Ende anhält, gleich wer ihn gedrückt hat:
- *Flamethrower (Maschinist)* und *Apokalypsis (Blaumagier)*, Kanäle für Schaden: solange ihr Status liegt, der Spieler steht
  und ein Gegner in ihrer Reichweite im Kegel vor ihm steht (`ActionTargetInfo.HostileInFacingCone`). Für Apokalypsis, eine
  Linie, ist der Kegel weiter als der Strahl (Schluss: der Wirktext nennt keine Breite); ein Gegner schräg neben dem
  Strahl hält dann länger als nötig, nie kürzer.
- *Chelonian Gate (Blaumagier)*, ein Schutzkanal (−20 % erlittener Schaden, 10 s): solange sein Status liegt und der
  Spieler steht. Seine Folgeaktion Divine Cataract (nach Auspicious Trance) geht durch: Sie ist der Ertrag des Tors.
Solange einer läuft (`DataCenter.KeptChannelRunning`), verweigert `BaseAction.CanUse` jede andere Aktion
(„KeepsTheChannel"), einen Trank ebenso (`MedicineItem`). Durch geht, was ein Sicherheitsweg verlangt – Heilung,
Flächen- und Einzelabwehr, Unterbrechung, Reinigung, Wiederbelebung, Provokation, Schutz gegen Rückstoß –, die
Folgeaktion des Kanals und was der Spieler drückt. Sicherheit vor dem Kanal: Ein Treffer wiegt mehr als die restlichen
Ticks oder Sekunden Minderung.
- *Im Kampf:* Drückt der Blaumagier Apokalypsis, trifft der Strahl die vollen 10 s, statt mit RSRs nächster Aktion nach
  höchstens einem GCD zu enden. Drückt er Chelonian Gate, bleibt die Minderung 10 s und kann zu Auspicious Trance werden.
  Ohne die Regel beendete RSRs nächste Aktion beide.
- *Nicht hier:* Kanäle mit eigener Regel. Passage of Arms und Collective Unconscious hält RSR bis zum angekündigten
  Treffer (`PldlockCasting`, `AstlockCasting`, Tabelle der Kanäle), Phantom Flurry mit „Don't break Phantom Flurry" (`BlulockCasting`,
  ab Werk an) – wer sie ausschaltet, will, dass RSR weiter handelt. Improvisation schließt `DNC_Reborn` sofort ab, und
  Meditate wirkt RSR nur in der Pause, wo die nächste Aktion ihn absichtlich beendet.
- *Gegenthese 1 – Er wollte den Kanal abbrechen:* Er bricht ihn mit einer Bewegung oder einer eigenen Aktion ab; was er
  drückt, geht durch.
- *Gegenthese 2 – RSR steht 10 s still:* Für Chelonian Gate ohne Gegner im Strahl hält RSR nichts zurück, was die
  Gruppe schützt; liegen bleiben nur Schaden und Unterstützung ohne Sicherheitsweg. Das wählte er mit dem Druck.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* RSR wirkt beide nicht selbst; wer sie nie drückt, merkt nichts.
- *Messung:* `DefenseTrace.log` schreibt bei jedem Ende eines solchen Kanals, wie lange er lief, die letzte Aktion und ob
  der Spieler sich bewegte.

Bewegt sich der Spieler, endet der Kanal ohnehin; RSR sperrt seine Bewegung nur mit „Lock movement while casting" (ab
Werk aus) und dem Haken beim jeweiligen Kanal (ab Werk an; wann sie nachgibt: Konzept 03, „Bewegungssperre beim Wirken und
die KI von BossMod"). Meditate (Samurai) wirkt RSR nur in der Pause. Dort beendet ihn jede Abwehr oder Heilung, die
ohne Gegner in Reichweite fällt: die eigene Heilung (Second Wind), Tengentsu und Third Eye
bei angekündigtem Treffer auf ihn oder eigener niedriger Gesundheit. Sicherheit vor Kenki — so gewollt. Bloodbath
wandelt nur ausgeteilten körperlichen Schaden in LP („Converts a portion of physical damage dealt into HP“, 20 s) und
bringt ohne Gegner in Reichweite nichts; fällt es dort, beendet es Meditate ohne Nutzen und fehlt danach 90 s. Das gilt
für jeden Nahkämpfer: Bloodbath lohnt nur, wo in seinen 20 s getroffen wird (TODO, „Blutbad ohne Gegner in Reichweite“).
Die Rückhaltung von Abwehr im Burst steht in Konzept 08, „Die Abwehrsperren".

### Wo eine Aktion einen Status aufhebt

| Aktion | hebt auf | Wie RSR damit umgeht |
|---|---|---|
| Shake It Off (Krieger) | Thrill of Battle, Damnation, Bloodwhetting | Vollständig laut offiziellem Job-Guide (27.09.2026): „Dispels Thrill of Battle, Damnation, and Bloodwhetting, increasing damage absorbed by 2% for each effect removed"; der Wirktext im Repository blendet die stufenabhängigen Namen aus („Dispels Thrill of Battle and increasing…"). Auf niedrigerer Stufe Vengeance statt Damnation — so prüft es WrathCombo; Raw Intuition vor Bloodwhetting ist ein Schluss aus den Ausbauketten. RSR wägt die Aufhebung je Weg ab: Die Einzelheilung wartet, solange Damnation, Vengeance oder Bloodwhetting liegt – Raw Intuition fehlt darin, auf Stufe 68 bis 81 nimmt sie dem Krieger dessen Rest (Konzept 09, „Abschütteln hebt Glieder auf (K1)“, offen mit Preis); die Flächenabwehr wartet nur, solange Damnation (Vengeance) für einen Tankbuster auf ihn liegt, der vor ihrem Ende landet; beide warten, solange der Tankbuster-Plan einen dieser Status braucht. Thrill of Battle hält keinen Weg auf — die Barriere bemisst sich an der erhöhten Maximalgesundheit (The Balance). Regeln und Gründe: Konzept 09, „Krieger: die übrige Abwehr", Regel 6 |
| Tempera Grassa (Pictomancer) | Tempera Coat | Zweck der Aktion; RSR wandelt nur bei angekündigtem Flächentreffer oder in den letzten zwei GCDs von Tempera Coat |
| Meisui (Ninja) | Shadow Walker | Zweck der Aktion. RSR wirkt es nur, während Trick Attack (Kunai's Bane) abkühlt, und dann, wenn (a) Ten Chi Jin bereit ist — dessen Abfolge endet mit Suiton, das Shadow Walker neu gibt (Wirktext) —, (b) Shadow Walker in zwei GCDs endet oder (c) Trick Attack nicht in 19 s bereit ist und Ten Chi Jin abkühlt |
| Detonator (Machinist) | Wildfire | RSR wirkt ihn nie; Wildfire zündet mit allen Stapeln von selbst. `ModifyWildfirePvE` schließt den gewechselten Knopf aus, weil `WildfirePvE` sonst in den letzten zwei GCDs von Wildfire (Sperrlücke von `StatusProvide`, siehe „Was die Matrix enthält") als Detonator hinausginge und die übrigen Stapel abschnitte. Nicht gebaut: Detonator vor dem Tod des Ziels — ob die Ladung dann verfällt, nennt keine Quelle (geprüft 02.10.2026: Job-Guide, consolegameswiki „Wildfire“, The Balance); WrathCombo wirkt Detonator ebenfalls nicht |

**Vergleich mit WrathCombo** (Community-Plugin, Stand 10.10.2026; keine Spielquelle — es zeigt, wie ein
anderes Werkzeug entscheidet):
- *Shake It Off:* Im Selbstheilungspfad nur, wenn weder Thrill of Battle noch Damnation, Vengeance oder
  Bloodwhetting liegt (`safeToShakeItOff`); im Pfad für angekündigten Gruppenschaden ohne diese Prüfung.
  Bestätigt die Aufhebung auch von Vengeance auf niedriger Stufe. The Balance (Basic Guide, 01.10.2026)
  wertet die Aufhebung von Thrill of Battle dagegen als Gewinn; RSR folgt darin The Balance.
- *Passage of Arms:* Die Option „Block Combos for Passage of Arms" (`PLD_BlockForWings`) hält alle
  Kombos, solange der Kanal liegt — ohne Frage nach dem Treffer; beenden muss der Spieler.
- *Improvisation:* als Füller außerhalb von Technical Finish, wenn mehr als zwei Verbündete in 8 Yalm
  stehen; Improvised Finish nutzt WrathCombo nirgends. Es behandelt Improvisation also als kurzes Regen.
- *Addersgall (Weiser):* „Addersgall Protect" wirkt Druochole auf das Mitglied mit der niedrigsten
  Gesundheit (sonst auf sich), sobald die Stapel eine Schwelle erreichen (ab Werk 3).

**Nicht nutzbar unter einem Status** (Hammer Motif unter Hammer Time, Fire in Red unter Subtractive
Palette, Ten Chi Jin unter Kassatsu, Plentiful Harvest unter Bloodsown Circle u. a.) sind
Angriffsabfolgen innerhalb eines Jobs; keine berührt Abwehr.

### Aufbau, Verlängerung, Erstattung: kein Perpetuum mobile

- **Jede Verlängerung hat eine Obergrenze von 60 s:** Darkside (Dunkelritter), Surging Tempest
  (Krieger), Death's Design (Schnitter). RSR frischt alle drei vor Ablauf auf.
- **Kein Kreislauf aus den Texten trägt sich selbst.** Die einzigen Status-Kreisläufe (Schnitter):
  Gallows braucht Soul Reaver und gibt Enhanced Gibbet; Unveiled Gibbet braucht Enhanced Gibbet und gibt
  Soul Reaver — für 50 Soul Gauge (Wirktext). Ebenso Gibbet und Unveiled Gallows. Jede Runde kostet also
  Soul Gauge. Ressourcenkreisläufe (A kostet, was B erzeugt, und umgekehrt) findet der Generator keine.
- **Dieser Nullbefund ist schwach:** Die meisten Gauge-Gewinne stehen nicht in den Texten — die
  Combo-Aktionen blenden sie mit der Potenz aus (Slice, Hakaze, Gibbet), MP-Kosten fehlen ganz. Ein
  Kreislauf über eine solche Aktion ist hier nicht erkennbar. Der Kreislauf-Finder ist gegen
  konstruierte Kreisläufe selbstgetestet; er findet, was die Texte hergeben, nicht mehr.
- **Erstattungen, die an Wahrscheinlichkeit hängen:** Tempera Coat (−60 s eigene Abklingzeit) und
  Tempera Grassa (−30 s) erstatten, wenn die Barriere ganz aufgezehrt wird; The Blackest Night gibt
  dann Dark Arts; Haima und Panhaima legen eine neue Barriere. Der Ertrag fällt nur, wenn Schaden
  kommt. RSR wirkt sie auf ein Signal hin — angekündigter Treffer, Tankbuster, Heilbedarf; The
  Blackest Night auch in den letzten 3 s des Countdowns, vor dem Pull. Das ist die Wahrscheinlichkeit,
  die seine Präzisierung verlangt.
- **Erstattungen im Angriffsablauf** (Heat Blast → Gauss Round und Ricochet −15 s; Chaotic Cyclone
  und Inner Chaos → Infuriate −5 s; Enhanced Harpe → Hell's Ingress und Egress −5 s) verbraucht die
  Rotation ohnehin.

### Unvollständige Beschreibungen

Viele Wirktexte lassen einen Wert leer, den eine Eigenschaft oder die Stufe setzt: Potenzen,
Dauern (Reflexion, Addle, Feint, Sheltron, Nascent Flash), Statusnamen (Gluttony: „Grants 2 stacks of
Duration"; Shake It Off: „Dispels Thrill of Battle and increasing"). Die Matrix zählt sie je Aktion.
Eine Lücke in einer Aufzählung aufgehobener Status verfälscht die Wechselwirkungen: Der Generator sieht
dort nur den ersten Namen. Wirkung auf RSR: Eine leere Dauer ergibt in
`DefensiveValues` 0 s. Keine dieser Aktionen ist Auslöser einer Streckung; wäre sie es, würde
sie nie strecken — der Generator erfindet keinen Wert.

## Werden die Fenster genutzt?

**Auftrag (seine Vorgabe, 26.09.2026):** prüfen, ob die optimalen Kombinationen in den Rotationen
tatsächlich genutzt werden — „für alle im Loop".

**Sachstand:** Geprüft ist, ob ein gewährtes Fenster — ein Status, der eine Aktion für eine Zeit
freigibt (Proc, „Ready", Stapel), oder eine Ressource mit Obergrenze — verbraucht wird, bevor es
verfällt oder überläuft. Ob eine Abfolge die beste ist, prüft dieser Abschnitt nicht; das prüft „Vergleich mit
The Balance", für jeden Kampfjob (A375 bis A414). Die Dauern der
Fenster, die `ActionId.resx` ausblendet, belegt der offizielle Job-Guide: Ready to Break, Ready to
Reign, Ogi Namikiri Ready, Hypercharged, Full Metal Machinist je 30 s, Phantom Kamaitachi Ready 45 s,
Silken Symmetry und Silken Flow 30 s. Der Code braucht sie nicht: Er liest die Restzeit zur Laufzeit.

**Gemessen an seinen Mitschnitten (19.11.2026, A931; sein Auftrag vom 19.11.: Synergien und Kaskaden jedes Jobs).**
Jeder eigene Status, den der Wirktext einer Aktion als Bedingung nennt („while under the effect of …“, „while … is
active“), gegen das Statusblatt der Englischfassung; gezählt, wie oft er ablief, ohne dass in den letzten 0,6 s eine
eigene Aktion kam, in allen ACT-Mitschnitten vom 10. bis 19.11.2026.
- *Umfang:* 20 von 23 Jobs gemessen; Weiser und Blaumagier kommen in den Mitschnitten nicht vor, der Beastmaster (Crucible) ist nicht ausgewertet.
- *Beschwörer:* Refulgent Lux 11 von 39, Further Ruin 7 von 66, Ruby's Glimmer 4 von 37 verfallen. Am Mitschnitt fiel
  jeder Verfall von Further Ruin und Ruby's Glimmer in eine Strecke ohne angreifbares Ziel (12 bis 38 s ohne eigenen
  Treffer auf einen Gegner: Phasenwechsel im Final Coil, Shinryu); Refulgent Lux verfiel sonst, wenn im Radius niemand
  verletzt war – nach seiner Regel (Konzept 01, „Wann Lux Solaris zündet“) richtig.
- *Weißmagier:* Sacred Sight 4 von 1074. *Astrologe:* Earthly Dominance geht von selbst in Giant Dominance über, kein
  Verlust. Ley Lines und Starry Muse sind Buffs, die gewollt auslaufen.
- *Übrige Jobs:* höchstens ein Verfall, jeweils am Kampfende.
- *Schluss:* Proc-Kaskaden gehen in seinen Mitschnitten nicht verloren; ein Mangel läge, wenn, in der Ordnung innerhalb
  der Fenster (zweiter Durchgang je Job).

**Zweiter Durchgang: Burst-Procs im eigenen Burst (19.11.2026, A932).** Je Job die Aktion, die ein Merkmal mit dem
Burst freischaltet („… Ready upon executing …“), gegen die eigenen Burst-Status beim Drücken, in denselben Mitschnitten:
- *Im Fenster (100 %):* Goring Blade, Double Down, Lion Heart, Starcross, Rise of the Dragon, Dance of the Dawn,
  Starfall Dance, Prefulgence, Vice of Thorns, Star Prism, Searing Flash (23 von 23), Fire's Reply, Plentiful Harvest,
  Primal Ruination, Radiant Encore, Resonant Arrow, Oracle.
- *Messung trägt nicht:* Kunai's Bane und Wildfire liegen auf dem Gegner, Darkside ist eine Leiste, Ley Lines
  beschleunigt nur; Primal Rend folgt den drei Fell Cleaves, die Inner Release verbrauchen, und trifft ohnehin kritisch
  und direkt.
- *Vom Ablauf bedingt:* Perfectio 3 von 7 im Arcane Circle – jedes Enshroud bringt eines, auch das ungerade; Wind's
  Reply hängt an Riddle of Wind; Comet in Black außerhalb von Starry Muse nur im Laufen oder gegen den Überlauf der
  Farbe, wie The Balance es nennt („Pictomancer: Motive und Starry Muse").
- *Schluss:* Keine Kaskade läuft am Burst vorbei. Wo eine Rotation The Balance übertreffen kann, liegt es nicht in der
  festen Folge (sie deckt sich, „Vergleich mit The Balance“), sondern in dem, was ein Guide nicht kennt: Pausen, Kampfende,
  die Fenster der Gruppe, Bewegung, Rudel (Konzept 03, „F · Über den Augenblick hinaus“, K1 bis K6).

**Dritter Durchgang: Inhalt der Burstfenster und Regeln von xivanalysis (19.11.2026, A933).** Je Job die Aktionen
und GCDs zwischen Beginn und Ende des eigenen Burst-Status (beim Debuff auf dem Gegner: des eigenen auf diesem Ziel),
dazu die Regeln des xivanalysis-Katalogs (Stand deb2253, 08.11.2026), die ein Mitschnitt messen kann: DoT-Erneuerung
vor der Zeit, Life Surge, Infuriate auf Nascent Chaos, Formless Fist.
- *Umfang:* 20 von 23 Jobs mit Burstfenster gemessen (Weiser hat keinen Burst-Status; Blaumagier kommt nicht vor; der
  Beastmaster ist nicht ausgewertet); DoT-Erneuerung bei allen 13 DoTs in den Mitschnitten.
- *Voll:* Fight or Flight (3 × 8 GCDs mit allen Pflichtaktionen), No Mercy (3 × 8), Delirium (5 × 3), Lance Charge,
  Technical Finish, Starry Muse, Reawakened, Divination, Chain Stratagem.
- *Nur scheinbar unvollständig:* Primal Wrath fällt einen GCD nach dem Ende von Inner Release, Bloodfest eine
  Sekunde vor No Mercy (beide 60 s), Battle Voice und Radiant Finale zwei Sekunden vor Raging Strikes, wie The Balance
  sie ordnet; Tenri Jindo, Zesho Meppo und Brotherhood folgen 120-s-Abklingzeiten und fallen in jedes zweite
  60-s-Fenster; Phantom Kamaitachi folgt Bunshin (90 s) und erreicht mit seinen 45 s Bereitschaft zwei von drei
  Fenstern (Einsätze bei 0, 90, 180 s treffen die Fenster bei 0, 120 und 180 s, das bei 60 s nicht); Gluttony geht nach dem doppelten Enshroud, nicht im Enshroud.
- *Rotmagier:* Manafication 43 bis 63 s vor Embolden an der Puppe – die Puppe fiel nach 24 bis 44 s, und
  `HoldCostsUse` gab sie frei, weil das Warten einen Einsatz gekostet hätte. Richtig nach The Balance („Align with
  Embolden only if you're sure you won't lose a use“).
- *DoT vor der Zeit:* Weißmagier 1526 Dia-Erneuerungen mit über 0,5 s Rest, davon 1324 im Laufen – das ist der Befund
  unter „Weißmagier“. Barde zwölf Sekunden im Median: Iron Jaws am Ende des Bursts, gewollt. Übrige unter 5 s.
- *Life Surge* (Dragoon) zweimal auf Wheeling Thrust, einmal auf Lance Barrage von fünf: an der Puppe beim Kampfbeginn,
  wo Heavens' Thrust und Drakesbane noch nicht erreichbar waren. *Infuriate* nie auf Nascent Chaos (0 von 7).
- *Nicht messbar aus dem Mitschnitt:* Kazematoi, Beast Gauge, Blood Gauge, Lilien und andere Leisten stehen in keiner
  Zeile; sie prüft der Code-Abgleich je Job („Vergleich mit The Balance“).

### Die Statusbedingung: Der Status muss bis zum Losgehen liegen

**Stufe „alle":** Eine Aktion mit Statusbedingung (`StatusNeed`, auf der Zielseite `TargetStatusNeed`)
ist nutzbar, solange der benötigte Status liegt, bis die Aktion losgeht und ihr Wirken endet
(`ActionBasicInfo.NeededStatusMargin`: Wirkzeit, bei einem GCD dazu die Restzeit des laufenden GCD).
Ein GCD wird vor dem Ablauf des GCD gewählt (`CalculatedActionAhead`) und geht los, wenn er abläuft;
deshalb zählt die Restzeit mit. Die Wirkzeit ist die angepasste des Spiels — unter Swiftcast oder
Dualcast null (belegt an WrathCombo, das „Wiederbelebung nur mit Swiftcast" über
`GetAdjustedCastTime == 0` prüft). Auf der Zielseite gilt die Bedingung, solange `ActionConfig.ShouldCheckTargetStatus`
an ist: ab Werk an und ohne Schalter in der Oberfläche, eine abgeleitete Rotation kann sie je Aktion abschalten. Der
Schalter gehört zur öffentlichen Schnittstelle des Pakets und steht wie bei Upstream (A434).

**Warum so:** Eine solche Aktion ist nicht gesperrt, sobald ihr Status in `StatusRefreshGcdCount`
GCDs (ab Werk 2, rund 5 s) endet (A166). Die Einstellung heißt in der Oberfläche „Number of GCDs before the
DOT/Status effect is reapplied" und erscheint nur bei Aktionen, die einen Status vergeben; ihr Text
bindet, und er spricht vom Erneuern, nicht vom Verbrauchen. Eingeführt hatte die Verwendung auf der
Bedarfsseite Upstream-Commit `dc067e0d3` (April 2025, „for better status determination"); vorher lag
die Grenze bei 0. Im Kampf war damit jeder Proc-Verbraucher aller Jobs in den letzten ~5 s seines
Fensters gesperrt, und jede Regel „vor Ablauf nutzen" mit kleinerem Horizont war wirkungslos
(Rotmagier Prefulgence, Weißmagier Divine Caress, Gelehrter Baneful Impaction, Ninja Meisui,
Pictomancer Tempera Grassa).

**Wo eine Grenze bleibt:** Einige Statusbedingungen sind keine Proc-Verbraucher, sondern „nur unter dem
Buff". Retrace (Schwarzmagier) versetzt Ley Lines und lohnt nur, wenn der Kreis den nächsten GCD
überdauert; diese Grenze steht in seinem `ActionCheck`. Upheaval (Krieger; die Basisrotation verlangt Surging Tempest, der Wirktext nicht)
geht sofort los und trifft unter dem Buff, solange er liegt; keine Grenze nötig.

**Betroffen:** alle Jobs (Endnutzer), jede abgeleitete Rotation mit `StatusNeed` (Paketnutzer),
Upstream-Pflege.

### Rückfälle vor Ablauf, je Job

Wartet ein Verbraucher auf eine Ausrichtung (Burst, Debuff), verfällt sein Fenster, wenn die Ausrichtung
nicht kommt. Ein Rückfall wirkt ihn in der letzten Gelegenheit; vorher bleibt jede Ausrichtung
unberührt.
- **Stufe „alle":** `CustomRotation.IsLastChanceBeforeStatusEnds(action, status)` — wahr, wenn die nächste
  Gelegenheit einen GCD nach dieser käme und das Fenster dann vor Losgehen und Wirken der Aktion endete
  (GCD-Restzeit + GCD-Länge + Wirkzeit, alle aus dem Spiel). Worauf ein Verbraucher wartet, bleibt die
  Regel des Jobs. Leser: Maschinist, Samurai, Revolverklinge, Ninja, Gelehrter (Recitation) und Beschwörer (Searing Flash).
- **Rückfälle mit eigenem Horizont** (Paladin Atonement-Kette, Rotmagier Prefulgence, Weißmagier
  Divine Caress, Gelehrter Baneful Impaction, Ninja Meisui, Pictomancer Tempera Grassa, Monk Fire's/Wind's
  Reply): Fähigkeiten ohne Wirkzeit oder mit großzügigem Horizont; sie greifen, weil die
  Statusbedingung das Ende des Fensters nicht sperrt („Die Statusbedingung: Der Status muss bis zum Losgehen liegen"). Nicht auf den gemeinsamen Baustein
  umgestellt, weil es sie nicht ändert.
- **Maschinist:** Hypercharged (Barrel Stabilizer, eine Überhitzung ohne Heat) wartet in den übrigen
  Pfaden auf Wildfire. Wird Wildfire zurückgehalten — „Only use Wildfire on Boss targets" gegen Trash,
  oder vor einer Pause —, fällt Hypercharge in der letzten Gelegenheit. Gegen Trash wartet er so auf ein Wildfire, das
  dort nie fällt: Die fünf freien Überhitzungs-Schüsse kommen bis zu ihrem Ablauf später, und stirbt das Rudel vorher,
  gehen sie an das nächste oder verfallen. *Offen, mit Preis* (TODO, „Maschinist: Hypercharged wartet gegen Trash auf
  Wildfire“): Konstruktion: Hält „Only use Wildfire on Boss targets“ Wildfire gegen einen Nicht-Boss zurück, fällt
  Hypercharged wie Hypercharge über Heat, ohne auf Wildfire zu warten; Preis: Folgt ein Boss innerhalb der Wirkdauer von
  Hypercharged, fehlt die freie Überhitzung seinem ersten Wildfire-Fenster. Liegt Reassemble für ein Werkzeug
  bereit, wartet der Rückfall bis nach dessen GCD, sofern Hypercharged bis zum Einschub danach hält; sonst
  geht Hypercharge vor, und Reassemble landet auf einem Blazing Shot — fünf freie Überhitzungs-Schüsse
  wiegen mehr. Gesperrt bleibt er während einer laufenden Überhitzung (die Basisrotation lässt
  Hypercharge dort nicht zu, `!IsOverheated`).
- **Samurai:** Ogi Namikiri wartet auf einem Boss auf Higanbana. Kommt Higanbana nicht — abgeschaltet,
  oder „Prevent Higanbana use if theres more than one target" (ab Werk an) sperrt es über
  `NumberOfAllHostilesInRange`, während der Flächenpfad von Ogi `NumberOfHostilesInRange` unter zwei
  sieht —, fällt Ogi in der letzten Gelegenheit; sonst verfiele es samt Kaeshi. Der Rückfall rechnet die
  Wirkzeit von Ogi mit ein.
- **Revolverklinge:** Sonic Break und Reign of Beasts fallen nur unter No Mercy. Vergeht No Mercy ohne
  Platz dafür (Pause), fallen sie in der letzten Gelegenheit vor dem Ende von Ready to Break und Ready to
  Reign. Der Rückfall steht vor allen anderen GCDs, weil jeder andere einen GCD später noch kommen kann —
  Reign of Beasts aber nicht mitten in einer Gnashing-Fang- oder Reign-Kombo: Es übernähme den
  Kombo-Schritt und kostete Savage Claw und Wicked Talon samt Fortsetzungen.
- **Ninja:** Phantom Kamaitachi wartet auf das Trick-Attack- oder Mug-Fenster; Bunshin läuft auf eigener
  Abklingzeit. Öffnet sich kein Fenster vor Ablauf, fällt es im letzten GCD, nicht während einer
  Mudra-Ausführung.
- **Gelehrter:** Recitation wird für einen Verbraucher gedrückt (Excogitation, Indomitability, Adloquium,
  Succor/Concitation). Fällt der Anlass weg, bevor er greift – ein anderer heilt den Tank, die Flagge fällt –, oder
  findet Excogitation ihr Heilziel woanders, nimmt kein Verbraucher Recitation, und sie verfiele nach 15 s (A314). In
  der letzten Gelegenheit geht dann Excogitation auf den Tank: Sie heilt, wenn er unter die Hälfte fällt oder wenn sie
  ausläuft, ist also nie verschenkt. Liegt sie auf Abklingzeit, ein kritisches Adloquium auf ihn, dessen Barriere die
  nächsten Treffer aufbrauchen. Indomitability nicht: Auf voller Gruppe verfiele die Heilung, und die Fähigkeit fehlte
  dann 30 s lang.

**Weiser, Addersgall (A203):** Bei drei Stapeln und dem nächsten innerhalb eines GCD fällt Druochole (7 % MP
und eine Heilung, Wirktext) — kein Zielkonflikt, weil der Stapel sonst verloren ginge und nach dem Nachwachsen
wieder drei für Notfälle stehen. Die Uhr des Weisen zählt die verstrichene Zeit (Dalamud); `AddersgallTime`
rechnet sie in die Restzeit um. Prämisse: Die Uhr läuft bei drei Stapeln weiter. Der Job-Guide sagt
dazu nichts („alle zwanzig Sekunden, höchstens 3, lädt auch außerhalb des Kampfes"); belegt ist sie nur
mittelbar durch The Balance („be sure to not let it overcap" — ein Überlaufen setzt die laufende Uhr
voraus). Stimmt sie nicht, steht die Uhr bei vollem Vorrat, `AddersgallEndAfterGCD(1)` wird nie wahr, und
Druochole fällt nur nach Heilbedarf — kein Schaden, nur kein Gewinn. Gleiche Klasse: Die Lilien
des Weißmagiers haben ihren eigenen Überlaufschutz (`LilyAfterGCD`); die übrigen Heiler haben keine
selbst nachwachsenden Stapel.

### Methode und Werkzeug

Je Job die Verbraucher von Stapeln, Procs und begrenzten Ressourcen im Code nachgeschlagen und gegen
Ablauf und Überschreiben geprüft — ganz gelesen: Maschinist, Krieger, Paladin, Dunkelritter,
Revolverklinge; bei den übrigen die Stellen dieser Verbraucher. Dazu die Generatorliste „Fenster, deren
Verbraucher an Bedingungen hängt": Verbraucher mit eigener Statusbedingung, einem „…Ready" oder einer
`Has…`-Statuseigenschaft im `ActionCheck`, deren kein Aufruf ein schlichtes
`if (X.CanUse(out act)) { return true; }` direkt im Methodenrumpf ist, und ob ein Aufruf in seinem `if`
oder einem umschließenden `if` vor Ablauf feuert (`WillStatusEnd` mit dem eigenen Status). Ob der
Rückfall-Horizont die Wirkzeit deckt, prüft die Liste nicht; das steht je Fall in „Rückfälle vor Ablauf, je Job".

### Die übrigen Kandidaten, bewertet

- *Die Bedingung ist das Fenster selbst oder Struktur:* Schnitter (Gallows, Gibbet und Executioner's
  unter Soul Reaver bzw. Executioner, Communio unter Enshroud, Perfectio), Viper (Legacies unter
  Reawakened, die Twinfang-/Twinblood-Folgen), Monk (Stufenprüfungen), Ninja (Mudra-Ausführung, Ninjutsu-
  Ziel), Rotmagier (Verfire/Verstone nach Manabalance, Grand Impact, Enchanted Riposte nach Mana), Pictomancer
  (Comet in Black, Star Prism, Subtractive Palette).
- *Die Bedingung ist der Zweck:* Heilbedarf (Horoscope, Pepsis), Option (Retrace), Burst (Radiant Encore, Reawaken,
  Starfall Dance, Technical Step, Flourish), Tanzschritte vor den Procs (Tänzer: Reverse Cascade, Fountainfall, Rising
  Windmill, Bloodshower warten, solange ein Schritt bereit ist; die Procs gelten 30 s laut Job-Guide, ein Tanz ist
  kürzer), Lux Solaris (Konzept 01, „Wann Lux Solaris zündet“), Ruin IV (Konzept 16,
  „Beschwörer, Weißmagier, Krieger, Maschinist: Regel für Regel“), Slipstream (wartet, bis die Gegner um sein Ziel
  bleiben, und fällt spätestens, sobald die Emerald Rites verbraucht sind; Garuda's Favor endet nicht mit der Zeit, nur
  mit bestimmten Beschwörer-Aktionen, Job-Guide – Konzept 03, „Schadensflächen erst, wo die Gegner bleiben"). Searing
  Flash fällt vor dem Ende von Ruby's Glimmer im Rückfall: Mit weiteren Beschwörern fällt Searing Light auch in einen
  Titan- oder Ifrit-Block, und die nächste Demi kommt nach dem Ende des Status (Konzept 16).
- *Sicherheit:* Krieger Primal Rend auf Distanz nur mit den Sprung-Optionen — seine Vorgabe zu Bewegung.
- *Niedrige Stufe:* Straight Shot, Trick Attack.

**Geprüft, ohne Befund:**
- *Tanks:* Paladin (Atonement-Kette, Divine Might, Requiescat, Goring Blade, Blade of Honor), Krieger
  (Infuriate überschreibt Nascent Chaos nicht, Beast Gauge läuft nicht über), Dunkelritter (Delirium-Kombo,
  Disesteem vorn), Revolverklinge (Fortsetzungen vorn, Munition ohne Überlauf).
- *Heiler:* Weißmagier (Lilien-Überlauf per Option, Sacred Sight), Gelehrter (Energy Drain leert
  Aetherflow vor dessen Abklingzeit), Astrologe (Karten vor dem nächsten Ziehen).
- *Nahkampf:* Monk (Fire's/Wind's Reply mit Rückfall), Dragoon (Wyrmwind Thrust vor dem Überlauf),
  Schnitter, Viper.
- *Fernkampf und Magie:* Barde, Tänzer, Pictomancer, Rotmagier, Schwarzmagier (Polyglot vor dem Überlauf, beide
  Rotationen), Beschwörer (Konzept 12).

**Bewusst so, mit Grund:** *Barde:* Soul Voice bleibt bis zu 25 s bei der Schwelle „Soul Voice Threshold
for Apex Arrow" (ab Werk 100), wenn Battle Voice kommt — Apex Arrow im Burst ist mehr wert als der
Überlauf. Rechnung: Soul Voice wächst je Repertoire um 5, Repertoire kommt zu 80 % [Schätzung: alle 3 s]; in 25 s
verfallen so rund 33 Punkte, bei 7 Potenz je Punkt (Apex Arrow 140 bei 20 bis 700 bei 100) rund 230 Potenz. Dagegen
treffen Apex Arrow (700) und Blast Arrow (700) unter Raging Strikes (+15 %), Radiant Finale (bis +6 %) und Battle Voice
(+20 % direkter Treffer [Schätzung: rund +5 % Schaden]) – rund 28 % auf 1400, rund 390 Potenz. Halten gewinnt rund 160
Potenz je Burst [Schätzung: die Ticks und der Wert des direkten Treffers sind nicht aus Wirktexten].

**Dunkelritter, Blut für den Burst:** Bloodspiller und Quietus fallen unter Delirium, im
Zwei-Minuten-Fenster (`InTwoMIsBurst`) oder über 70 Blut; sonst wird Blut aufgespart (`UseBlood`).
Unterhalb der Stufe von Delirium und mit Delirium-Stapeln fallen sie frei. Grund: The Balance (7.5,
Leitfaden, keine Spielquelle): Bloodspiller unter Gruppenbuffs oder gegen Überlauf, mit möglichst viel
Blut bis 70 in Delirium — Delirium gibt drei Stapel Blood Weapon zu je +10 (Job-Guide). Im Kampf: Mehr
Bloodspiller fallen in die Gruppenbuffs statt davor (A197).

## Pausen und Phasenenden

**Sachstand:** Seine Angabe zum Profil — Machinist zwischendurch, alle anderen Kampfjobs
seltener — holt diese Jobs in die Bearbeitung (A162).

**Die Pause selbst ist eine Regel für alle, was darin fällt, eine Regel des Jobs.**
- **Stufe „alle":** `CustomRotation.InCombatPause` — im Kampf, kein Gegner in 25 Yalm; nichts zu
  schlagen. Ohne BossModReborn lesbar. Die vorhergesagte Pause ist `BMRDowntimeWithin` (nur mit Modul).
- **Samurai:** Meditate in der Pause („Gradually increases your Kenki Gauge", nur im Kampf). Die
  Basiseinstellung verweigert es in Bewegung; es endet bei Bewegung.
- **Schnitter:** Soulsow in der Pause (`ReaperRotation.SoulsowFitsThePause`, A271). Im Kampf 5 s Wirkzeit („Cast time is
  instant when used outside of battle"); The Balance, Reaper Basic Guide (12.10.2026): „Make sure to get one Harvest Moon
  between each pull and downtime!" Harvest Moon trifft mit 800 Potenz und gibt 10 Soul (Job-Guide); RSR wirkt es, wenn
  der Schnitter nicht im Nahkampf zuschlagen kann. Mit Modul fällt Soulsow nur, wenn die Wirkzeit vor dem vorhergesagten
  Ende der Pause fertig ist (`BMRDowntimeEndIn`); ohne Modul ist die Länge der Pause unbekannt, und es fällt.
  Upstreams Schalter „Prepare Harvest Moon (Soulsow) when out of combat or with no target" (5c51295bf, 13.11.2026) liegt
  darüber: Er schaltet die Pause ab, die Prüfung auf die Wirkzeit bleibt (beide müssen zustimmen). Upstreams Schalter
  „Only use Harvest Moon on a target with Death's Design" (ab Werk an) gilt nur, solange das Ziel in Nahkampfreichweite
  ist (A743): Harvest Moon steht im Pfad hinter der Nahkampf-Kombo, er kommt also fast nur dran, wenn der Schnitter vom
  Ziel weg muss – und genau dort hielt die Bedingung ihn zurück, wenn Death's Design ausgelaufen oder das Ziel neu war.
  The Balance, Intermediate Guide (13.11.2026): „using it at any point in the fight will always be a gain"; Basic Guide:
  „whenever you have to disengage from an enemy for longer than global cooldown". Im Nahkampf bleibt die Bedingung: Dort
  hält der Schnitter Death's Design ohnehin, und die 10 % bekommt Harvest Moon dann mit.
- **Machinist:** Rook/Queen Overdrive im letzten GCD vor einer vorhergesagten Pause, wenn die Königin
  sonst erst in der Pause endet. Ihr Wirktext: Ungewirkt fällt der Abschluss „automatically immediately
  before shutting down" — in der Pause trifft er nichts. Nur mit Modul; ohne Vorhersage ist die Pause
  erst bekannt, wenn sie begonnen hat.
- **Monk:** Six-sided Star als letzte Waffenfertigkeit auf dem Ziel (A413; Option „Use Six-sided Star as the last
  weaponskill before the target dies or goes untargetable", ab Werk an). Job-Guide 7.5: 780 Potenz, +80 je offenem
  Chakra, schließt alle Chakren, Wiederholzeit 4 s – zwei GCDs lang; das Aktionsblatt (Zeile 16476) führt kein Chakra
  als Kosten, The Forbidden Chakra fünf. The Balance, Monk Basic Guide: „two GCDs is always more potency than doing one
  SSS", nützlich „before running out of a big aoe, before a boss dies, or before a boss goes untargetable". Die
  Erkennung steht für alle Jobs bereit (`CustomRotation.LastWeaponskillOnTarget`): Die gewählte Waffenfertigkeit ist
  die letzte, die trifft, wenn die nächste danach erst beginnen könnte, nachdem das Ziel tot ist – nach seiner
  korrigierten Zeit bis zum Tod (`GetCorrectedTTK`) und nur, solange es der letzte Gegner in Reichweite ist, weil sonst
  ein anderer den nächsten Schlag nimmt – oder nachdem die Pause begonnen hat, die die Zeitleiste von BossModReborn
  vorhersagt. Ein bereiter Fire's Reply oder Wind's Reply geht vor. Ohne Zeitleiste ist eine Pause erst bekannt, wenn
  sie begonnen hat; den Rückzug aus einer großen Fläche sagt nichts voraus.

**Das Ende der Gruppe (A591).** Was eine Aktion über ihre Laufzeit einbringt – eine Beschwörung, ein Buff, eine
Unverwundbarkeit, ein Kanal –, lohnt nur, solange es etwas zu treffen gibt.
- **Stufe „alle":** die *Restzeit der Gruppe* (`DataCenter.PackTimeToKill`): die LP aller Gegner in der Gegnerliste (im Kampf, in Reichweite und Sicht wie für die Zielwahl) geteilt durch
  ihren gemeinsamen LP-Verlust je Sekunde (Anteil je Sekunde mal maximale LP aus der LP-Historie, `TimeToKillTracker`).
  Das ist die Zeit, bis der letzte fällt, wenn der eigene Schaden und der der Gruppe nach jedem Fall auf die übrigen geht.
  Unbekannt, solange kein Gegner einen gemessenen Verlust hat; dann lässt jeder Leser die Aktion ohne diese Prüfung durch.
- **Leser:** die Restzeit-Sperre jeder Aktion („Time to kill needed to use this action",
  `BaseAction`), `IsLongerThan` (Ninja, die Heilsperre am Kampfende), Doton, Flamethrower, die Bereitschaft der
  Unverwundbarkeit. Sie lesen nicht den Mittelwert der Restzeiten aller Gegner (`AverageTTK`, Upstream; A591). Der
  Mittelwert beantwortet „wann fällt der durchschnittliche Gegner", nicht „wann fällt der letzte":
  - Ein Gegner ohne gemessenen Verlust fehlt im Mittel. Schlägt der Maschinist einen Gegner aus einer Gruppe an, gilt
    dessen Restzeit als die des Kampfes: Fällt er in 3 s, sperrt die Sperre (16 s) die Königin, obwohl drei weitere
    stehen.
  - Boss und Adds mitteln sich: 300 s Boss und vier Adds zu je 5 s ergeben 64 s.
  `AverageTTK` bleibt als öffentliche Größe für abgeleitete Rotationen bestehen.
- **Maschinist, die Königin auf einer fallenden Gruppe:** `MCH_Reborn` ruft sie ohne Restzeit-Sperre (Upstream seit
  6d77e5089, 20.06.2025). Die Königin wirkt 12 s (Wirktext 16501) und braucht einen Anlauf bis zum ersten Schlag (Daedalus
  74659a6: „ramps ~5s"). Fällt die Gruppe vorher, verpufft die Batterie – wenn sie bis zum nächsten Kampf ohnehin bliebe,
  wäre Zurückhalten besser; verfällt sie, ist ein Teil des Schadens besser als keiner. Ob sie bleibt, nennt kein Text
  (Job-Guide, consolegameswiki, The Balance; Daedalus behauptet es: „Battery carries to the next pull"). *Gebaut:* RSR
  misst es selbst (`MachinistRotation.BatteryKeptBetweenFights`): die Batterie am Ende eines Kampfes gegen die am Beginn des
  nächsten im selben Gebiet, eine Spurzeile beim ersten Befund. Steht fest, dass sie bleibt, gilt die Restzeit-Sperre der
  Königin (16 s, Upstreams Wert in der Aktion: 12 s Wirkzeit und Anlauf) gegen die Restzeit der Gruppe und gegen eine
  vorhergesagte Pause (BossModReborn); sonst ruft RSR sie ohne diese Sperre.
- **Maschinist, Queen Overdrive vor dem Fall der Gruppe:** Ungewirkt fällt ihr Abschluss „automatically immediately before
  shutting down" – stirbt die Gruppe vorher, trifft er nichts. RSR drückt Queen Overdrive (darunter Rook Overdrive) im
  letzten GCD vor dem Fall der Gruppe, wenn die Königin länger liefe als die Gruppe lebt, wie schon vor einer
  vorhergesagten Pause. Die Restzeit-Sperre der Aktion (16 s, Upstream) gilt dafür nicht: Sie verweigerte den Abschluss
  genau dann, wenn er nötig ist.
- *Gegenthese 1:* Die Restzeit der Gruppe zählt Gegner, die noch niemand schlägt, und überschätzt so die Restzeit eines
  Bosses, der allein fällt, während Adds stehen bleiben. Hingenommen: Solange Adds stehen, gibt es etwas zu treffen – die
  Frage der Sperre. *Gegenthese 2:* Gegner im Kampf außer Reichweite zählen mit. Gezählt wird nur, wer in der Gegnerliste
  steht (Reichweite und Sicht wie für die Zielwahl). *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne
  gemessenen Verlust wirkt jede Aktion wie ohne die Regel; bei einer Gruppe aus gleichen Gegnern unter einer Fläche liegen Mittel und
  Restzeit der Gruppe beieinander.

**Bestehendes Pausenverhalten bleibt, wie es ist,** weil es eine andere Frage beantwortet: Der Monk lädt
schon Chakra, wenn kein Gegner in **seiner** Reichweite steht (3 Yalm, auch wenn er nur für eine Mechanik
herausläuft); der Machinist verschießt Heat vor einer vorhergesagten Pause (`BmrDumpBeforeDowntime`, ab
Werk an).

**Folgen, bewusst hingenommen:**
- Läuft der Samurai im Kampf aus 25 Yalm heraus, ohne dass eine Pause ist, fällt Meditate, sobald er
  steht. Es bricht bei der ersten Bewegung und kostet dann einen GCD-Takt.
- Liegt die vorhergesagte Pause später als gemeldet, verliert die Königin ihre letzten Angriffe
  zugunsten des Abschlusses.
- Kehrt das Ziel ohne Modul während der 5 s von Soulsow zurück, kommt der erste GCD danach bis zu einer Wirkzeit
  später. Läuft der Schnitter nur aus 25 Yalm heraus, fällt Soulsow wie Meditate, sobald er steht, und bricht bei
  der ersten Bewegung ab; dafür steht danach Harvest Moon für den nächsten Rückzug bereit.
- Lebt das Ziel länger, als seine Zeit bis zum Tod sagte, nimmt Six-sided Star den Platz zweier Waffenfertigkeiten ein.
  Gerechnet mit den Potenzen des Job-Guides (Positionale getroffen, kritische Treffer außer Acht): Die
  Formfertigkeiten liegen bei 320 bis 540, im Wechsel bei rund 450. Ein falscher letzter Schlag kostet rund 120
  (780 gegen zwei Formfertigkeiten), das Chakra wäre sonst zum selben Satz in The Forbidden Chakra gegangen. Ein
  richtiger gewinnt rund 330, dazu 80 je Chakra, das sonst ungenutzt bliebe. Der Gewinn überwiegt, sobald etwa jede
  vierte Vorhersage stimmt; die Zeit bis zum Tod rechnet ihren eigenen Fehler heraus.

## Vergleich mit The Balance

**Sachstand:** Abgeglichen ist der Maschinist (24.10.2026) gegen The Balance, Machinist Basic Guide und Openers
(beide „Patch Applicable: 7.3", zuletzt geändert am 05.08.2025); die Potenzen nennt der offizielle Job-Guide (Patch
7.5). Der Beschwörer, die vier Tanks und die vier Heiler sind abgeglichen (26.10.2026, A375 bis A378), von den übrigen
Schadensausteilern Ressourcen und Buffs (A379), ihre Burstfenster (A381 bis A386, der Monk A412) und die Vor-Pull-Aktionen
(A390) – damit jeder Kampfjob. Abweichungen, die nur Schaden
betreffen, werden behoben, wo sich die bessere Wahl aus dem Spiel ableiten lässt und keine seiner Regeln dagegen steht;
die übrigen nennt der Abgleich mit Grund. Weniger Schaden aus einer Sicherheitsregel bleibt (seine Präzisierung).

**Seine These vom 20.11.2026** („alle von dir optimierten rotas schlechter als die von the balance … beweise das
gegenteil“; A950, abgeschlossen A967). Ein Unterschied in Potenz über den Kampf entsteht nur dort, wo eine Regel von
RSR von der des Guides abweicht oder der Code anders spielt, als seine Regel sagt. Beides ist je Job geprüft:
- *Regeln:* jede Regel jedes Kampfjobs gegen The Balance (Tabellen dieses Abschnitts). Wo sie abweicht, ist sie mit
  einem Modell gerechnet und so gebaut, dass sie in keinem gerechneten Fall hinter The Balance liegt, mit einer Ausnahme beim Monk: Samurai (A962,
  spielt wie The Balance), Monk (A963: die Solar-Folge von The
  Balance ist übernommen und liegt in keinem der 156 gerechneten Fälle darunter, +0,02 bis +0,08 %; den späten Einschub von
  Riddle of Fire und Perfect Balance vor Riddle of Fire übernimmt RSR nicht – im Mittel −0,003 %, in 12 Fällen bis 0,28 %
  Abstand mit wechselndem Vorzeichen über die Kampflänge, nur bei GCD 1,97 s; dort liegt RSR in einzelnen Fällen hinter
  The Balance), Maschinist (A964, Wildfire ohne
  Full Metal Field nie darunter), Rotmagier (A966, nie unter The Balance, +0,13 % im Mittel). Ohne Abweichung ist der
  Unterschied durch die Bauart null; ein Modell gleicher Regeln rechnete nichts Neues.
- *Bewusst abweichend, seine Regeln:* Weiser, Phlegma (fremde Buffs kein tragender Grund); Gapcloser als Schaden nur
  hinter Optionen (Paladin, Krieger, A954); Swiftcast für Wiederbelebungen. Weniger Schaden daraus ist gewollt.
- *Im Spiel:* 19 Jobs am Puppenmitschnitt vom 20.11.2026 (A957); was dort vom Guide abwich, ist behoben – Abklinggruppen
  mit einer Ladung, Searing Light bei Abklingzeit, Wildfire nach Full Metal Field, Mana vor Embolden (A957), die Sprünge
  des Dragoon (A961). *Ohne Mitschnitt:* Weißmagier, Astrologe, Blaumagier (TODO „Weißmagier, Astrologe und Blaumagier
  am ersten Puppenmitschnitt gegen The Balance“).
- *Gegenthese:* „Gleiche Regeln auf dem Papier, anders im Spiel.“ Trifft zu – genau das fand der Mitschnitt viermal.
  Darum gilt der Beleg je Job erst mit Mitschnitt; für die drei ohne steht er aus.

### Maschinist

**Auto Crossbow fällt nur, wo es mehr bringt als Blazing Shot samt dem, was Blazing Shot nach sich zieht**
(`MachinistRotation.AutoCrossbowOutdamagesBlazingShot`, gelesen von `MCH_Reborn`, A342). Blazing Shot nimmt Double
Check und Checkmate je 15 s Wiederholzeit ab, und beide treffen jeden Gegner im Umkreis von 5 Yalm um ihr Ziel; Auto
Crossbow nimmt ihnen nichts ab. Verglichen wird Auto Crossbow auf den Gegnern im Kegel mit Blazing Shot samt
Überhitzungsbonus und dem Anteil an Double Check und Checkmate, den die gekürzte Wiederholzeit kauft – auf so vielen
Gegnern, wie diese beiden von ihrem Ziel aus erreichen. Unter Stufe 92 treten Gauss Round und Ricochet an ihre Stelle,
unter Stufe 68 Heat Blast an die von Blazing Shot.

- *Woher die Zahlen kommen:* Potenzen, Abschlag je weiterem Gegner, die 15 s und der Überhitzungsbonus aus den
  Tooltips zur Laufzeit (`ActionTooltip`, englisches Blatt `ActionTransient` über Dalamuds SeString-Auswertung),
  die Wiederholzeit aus dem Spiel, die Zahl der erreichten Gegner aus der Zielwahl der beiden Aktionen. Damit folgt die
  Schwelle dem laufenden Patch und dem Stand der Gegner.
- *Was es im Kampf ergibt* (Job-Guide 7.5, `machinist_balance_model.py`): Stehen alle Gegner im Umkreis von Double Check
  und Checkmate, fällt Auto Crossbow ab 6 Gegnern; bei 3 Gegnern bringt Blazing Shot 692 gegen 540. Steht einer außerhalb,
  ab 4, stehen zwei außerhalb, ab 3. The Balance nennt dieselben Schwellen („Blazing Shot on 1-5, Auto Crossbow on 6+";
  „If 1 target is out of range, Auto Crossbow is a gain on 4+ targets"). Nach der AoE-Zahl allein fiele Auto Crossbow ab
  3 Gegnern im Kegel – im gesammelten Rudel bis zu 22 % weniger je Hypercharge-GCD (A342).
- *Seine Einstellung bleibt die Untergrenze:* Die AoE-Zahl der Aktion (ab Werk 3) muss erfüllt sein, bevor verglichen
  wird. Unter 3 Gegnern gewinnt Auto Crossbow nie.
- *Rückfall:* Lässt sich eine Zahl nicht lesen, geht Auto Crossbow nach seiner AoE-Zahl allein. `DefenseTrace.log`
  schreibt je Stufe einmal, was gelesen wurde oder was fehlte.
- *Grenzen, bewusst hingenommen:* Ob die SeString-Auswertung einer Stufensynchronisierung folgt, ist nicht belegt;
  folgt sie nicht, rechnet die Regel mit den Potenzen der vollen Stufe. Der Vergleich nimmt an, dass Double Check und
  Checkmate ihre gewonnene Zeit auch nutzen – am Ende eines Rudels, wenn Ladungen verfallen oder Gegner sterben,
  überschätzt er Blazing Shot.

**Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel** (`MachinistRotation.FlamethrowerFits`, gelesen von
`MCH_Reborn` hinter „Use Flamethrower on a pack that stands still", ab Werk an, A380). Er trifft jeden Gegner im Kegel vor
dem Maschinisten 10 s lang jede Sekunde mit 120 Potenz (Job-Guide; die Sekunde nennt nur der deutsche Text, „im
Sekundentakt") und löst die GCD-Abklingzeit aus; jede andere Aktion, Bewegung und Drehung beendet ihn.

- *Wann:* im Kampf, nicht überhitzt; auf so vielen Gegnern im Kegel, wie seine AoE-Zahl verlangt (ab Werk 2); kein
  Excavator und kein Full Metal Field bereit; Hypercharge weder nutzbar noch – bei genug Heat oder Hypercharged –
  innerhalb des Kanals wieder bereit; Air Anchor (darunter Hot Shot) und Chain Saw nicht innerhalb des Kanals bereit,
  Barrel Stabilizer und Wildfire ebenso nicht, solange Burst an ist (Wildfire nicht, wo die Rotation es ohnehin
  zurückhält: „Only use Wildfire on Boss targets" gegen ein Ziel ohne Boss-Symbol); Drill füllt seine Ladungen nicht
  innerhalb des Kanals auf. Der Kanal zählt ab dem Druck so lange, wie der Tooltip als Dauer nennt.
- *Wo:* Das Rudel steht (`DamageAreaSettled` mit dem Radius der Aktion – dieselbe Bewegungserkennung wie für
  Schadensflächen, aber nicht an deren Einstellung gebunden; die Option der Rotation trägt die Entscheidung), kein
  Flächenangriff ist angekündigt, gleich wie hart er trifft (`AreaHitAnnounced`, Konzept 13, „Wen die Unterdrückung
  erreicht“), und die Gegner überleben den Kanal, wo ihre Zeit bis zum Tod bekannt
  ist. Grund: Der Kanal bindet ihn an Ort und Blickrichtung; eine angesagte Fläche zwingt ihn zur Bewegung und kostet den
  Rest.
- *Warum ab 2:* Modell (`machinist_balance_model.py`, Job-Guide 7.5): je GCD-Zeit 300 Potenz je Gegner. Auf einem
  Gegner verliert er gegen die Heated-Kombination (320), auf zwei bringt er 600 gegen 320 – mit dem Wert von Heat und
  Batterie, die der Füller einbringt, 596: gleichauf. Die Werte: Batterie 266 Potenz je 10 (The Balance); Heat das, was
  Hypercharge daraus macht – 50 Heat kaufen fünf Blazing Shots (oder Auto Crossbow, wo er gewinnt) in der Zeit dreier
  Füller-GCDs, also rund 25 Potenz je Punkt auf einem Gegner, 37 auf zwei, 46 auf drei, 51 auf vier. Ab drei liegt er auch dann vorn (900 gegen 848, gegen Scattergun).
  The Balance: „If gauge is not usable, beats filler on 2+". Beide Lesarten von „gauge is not usable" – die Leiste ist
  gerade nicht ausgebbar, oder was der Füller einbringt, wird nicht mehr ausgegeben – ergeben dieselbe Zahl. Mit der AoE-Zahl 6
  („Beats Air Anchor (incl. battery) on 6+") käme er bei RSR nie zum Zug (A380).
- *Zielwahl, ein Defekt der Klasse:* Das Spielblatt führt Flamethrower als auf den Wirkenden gezielt (`CastType` 1,
  Reichweite 0, Wirkradius 12). Als solche hielte die Zielwahl ihn für eine Einzelzielaktion, suchte ein Ziel in 0 Yalm,
  fände keins und überginge die AoE-Zahl (A380). Unter allen Spieleraktionen haben nur
  Flamethrower und Apokalypsis (Blaumagier) diese Form (xivapi, 26.10.2026). `ActionTargetInfo` liest für diese
  Form die Gestalt aus dem Wirktext („in a cone before you", „in a straight line before you",
  `ActionTooltip.StatedShapeBeforeYou`) und zählt die Gegner im Kegel vor dem Spieler wie bei jedem anderen Kegel, den
  er selbst wirft.
- *Abweichung von The Balance:* Der Guide nennt 11 s als Fenster ohne Herleitung; RSR rechnet ab dem Druck mit der
  angegebenen Dauer (10 s). Wird eine der großen Abklingzeiten genau in dieser letzten Sekunde bereit, kommt sie bis zu
  einer Sekunde später. Reassemble, Double Check und Checkmate wartet die Regel nicht ab; der Guide nennt sie nicht.
  Liegen Double Check und Checkmate mit voller Ladung, verfällt in den 10 s je Aktion ein Drittel einer Ladung. Beide
  treffen das Ziel mit 180 und jeden weiteren Gegner im Umkreis mit 30 % weniger: Auf drei Gegnern verfallen je Aktion
  144 Potenz, zusammen 288 – mehr als die 208, die der Kanal dort in vier GCD-Zeiten gewinnt (900 gegen 848). Ab vier
  Gegnern gewinnt der Kanal (1200 gegen 1026, 696 gegen 372). *Offen, mit Preis* (TODO, „Maschinist: volle Ladungen von
  Doppelschach und Schachmatt verfallen im Flammenwerfer“): Konstruktion: Liegt eine der beiden mit voller Ladung, geht
  sie im Weave vor dem Druck des Kanals; Preis: eine Ladung fällt früher, gegebenenfalls außerhalb eines Buffs, statt zu
  verfallen. Auf zwei Gegnern mit nutzbarer Leiste wöge es mehr; dort liegen die Ladungen aber selten voll,
  weil `MCH_Reborn` beide bei eingeschaltetem Burst bis zur letzten Ladung verschießt. Während des Kanals wartet auch die Automatenkönigin; Batterie verfällt dabei nicht, weil der
  Kanal keine einbringt.
- *Grenzen, bewusst hingenommen:* Der Halbwinkel des Kegels ist der, den die Zielwahl für alle Kegel nimmt (60°); das
  Spiel nennt ihn nicht. Auf zwei Gegnern mit nutzbarer Leiste ist der Gewinn null – die Regel tauscht dort Gleiches
  gegen Gleiches und gewinnt erst, wo die Leiste verfiele oder mehr Gegner stehen.

**Weitere Punkte, gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Reassemble vor dem Pull, Air Anchor zum Pull; Variante mit dem zweiten Drill nach dem Hypercharge-Fenster | Reassemble ab 4,75 s, Air Anchor bei 0,1 s, danach dieselbe Folge | deckt sich mit der Variante (Modell, A342) |
| Trank im Opener | 2 s vor dem Pull; „much prefer a 2 minute pot if possible" (Patch 7.3, A780) | im Countdown ab 1 s, mit „Use AirAnchor at 1 second remaining on countdown" (ab Werk aus) ab 1,5 s, nur mit Burst an; im Kampf unter Wildfire; über `UseBurstMedicine` mit der Tinkturregel aller Jobs (Konzept 03, „Opener oder später“: beim Maschinisten trennt die Messung die Fenster nicht, also der Opener, der nie weniger Tränke bringt; in einem noch nicht geschafften Kampf wartet er, A780) | Ob 1 s Air Anchor verzögert, hängt an der Animationssperre des Tranks, die keine der Quellen nennt; nicht geändert. Den 2-Minuten-Trank stützt keine Messung (A781) |
| Hypercharge vor einem Werkzeug | nicht, wenn Air Anchor, Drill oder Chain Saw in unter 8 s bereit wird (fünf Überhitzungs-GCDs zu 1,5 s, 7,5 s) | `ToolChargeSoon`: dieselben 8 s; bei Drill erst, wenn beide Ladungen voll würden | deckt sich; Drill hat zwei Ladungen, verloren geht erst eine volle |
| Scattergun | ab 3 Gegnern | AoE-Zahl 3 | deckt sich |
| Scattergun mitten in der Heated-Kombination | – | Scattergun steht vor den Kombischritten und bricht die Kombination (Spielblatt: `PreservesCombo` falsch; Drill, Air Anchor, Chain Saw, Auto Crossbow und Blazing Shot halten sie). Steigt die Zahl mitten in der Kombination auf drei, fällt der Abschluss weg | Ob der Abschluss bei genau drei Gegnern mehr bringt (Heated Clean Shot 420 und 10 Batterie gegen 3 × 130 und 5 Heat mehr), hängt am Wert von Batterie und Heat, den kein Tooltip nennt – mit dem Batteriewert von The Balance gewinnt der Abschluss, ohne ihn und mit einem Wert für Heat Scattergun; dieselbe Lage wie bei Bioblaster. Nicht gebaut. Daedalus hält die Flächenreihe nach dem Erreichen 3 s fest (`DamageModule`, c4a788f, gegen Schwanken seiner Zählung im 12-Yalm-Kreis): Das hielte Scattergun auf zwei Gegnern (260) statt der Einzelzielreihe; RSR zählt je Aktion die Ziele in ihrer Gestalt. Nicht übernommen (A593) |
| Gauss Round, Ricochet bei vollen Ladungen | – | Bei voller Ladung geht eine sofort, damit die Abklingzeit läuft | deckt sich; Daedalus übernahm die Regel von RSR („RSR AttackAbility", `ShouldKickstartCharge`) |
| Bioblaster | schlägt Drill ab 3, Air Anchor ab 4, nie Chain Saw/Excavator | vor Air Anchor, Drill, Excavator und Chain Saw, ab 3 Gegnern | Bei genau drei Gegnern und gleichzeitig bereitem Air Anchor kommt Bioblaster einen GCD früher. Beide fallen innerhalb zweier GCDs; gleich ist die Potenz, nur Air Anchor oder Chain Saw rückt einen GCD nach hinten. Die Grenze 4 hängt am Wert der Batterie, den kein Tooltip nennt (The Balance: 266 Potenz je 10 Batterie, Stand 7.3). Nicht gebaut |
| Automatenkönigin | 60 im Opener, 90 nach einer Minute, danach 100 direkt nach Air Anchor in jedem Zwei-Minuten-Fenster | dieselben ersten beiden; danach ruft sie der Schutz gegen das Überlaufen der Batterie | Modell über zehn Minuten (24.10.2026): keine Batterie verloren, die Königinnen verlassen nach der zweiten Minute die Zwei-Minuten-Fenster. Ihr Schaden zieht aus keinem eigenen Buff des Maschinisten Nutzen (Wildfire zählt nur seine Waffenfertigkeiten); der Gewinn der Ausrichtung kommt allein aus den Buffs der anderen. Nach seiner Regel ist fremdes Verhalten kein tragender Grund – derselbe Schluss wie für Reassemble (Konzept 17). Nicht gebaut |
| Flamethrower | ab 2 Gegnern, wenn die Leiste nicht nutzbar ist; nie vor Hypercharge und den Werkzeugen; keine große Abklingzeit in den 11 s des Kanals | anstelle des Füllers, Einsatzregel „Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel" | deckt sich bis auf die Länge des Fensters (A380) |
| Wildfire im Zwei-Minuten-Fenster | „Not drifting Air Anchor, Chainsaw, Barrel Stabilizer, and Wildfire"; bei 2,50 s „Excavator > Full Metal Field > (Hypercharge + Wildfire)", im Opener vor Full Metal Field geweaved (Basic Guide und Openers, Patch 7.3, gelesen 21.11.2026) | Wildfire nur im späten Weave unmittelbar vor Full Metal Field (`nextGCD` ist Full Metal Field) oder, wenn Full Metal Field schon gefallen ist, im Weave danach vor Hypercharge (A957) | Gemessen am 20.11.2026 (2,44 s GCD): Full Metal Field fiel um 18:26:26,9, 0,2 s nachdem Wildfire bereit war; das Spiel nennt eine Aktion in ihrer letzten halben Sekunde schon frei (`IsActionOffCooldown`: „off-cooldown or slidecastable"), Full Metal Field ging, für den Weave davor war kein Platz. Wildfire wartet dann nicht auf das nächste Full Metal Field zwei Minuten später (das ergab Wildfire alle 240 s statt 120 s), sondern geht nach Full Metal Field mit Hypercharge, wie der Guide es für 2,50 s nennt. *Ohne anstehendes Full Metal Field (A964):* Steht kein Full Metal Field an und kommt Barrel Stabilizer nicht innerhalb der Dauer von Wildfire zurück (Wirktext, 10 s), geht Wildfire im späten Weave mit der nächsten Überhitzung, sobald Hypercharge darf (`ToolChargeSoon`), und Hypercharge folgt. Das ist das Raster des Guides („Not drifting … Wildfire“); ein Warten auf das nächste Full Metal Field kostete Zeit (Fall 20.11.2026: nach dem Jobwechsel bereit um 18:23:18, gewartet bis 18:24:26, 68 s). *Rechnung (Wirktext: 240 Potenz je gelandeter Waffenfertigkeit, höchstens 6):* Ein Fenster mit Full Metal Field (es und fünf Blazing Shots) und eines ohne (fünf Blazing Shots und der nächste GCD in den 10 s) tragen beide 6 Stapel, 1.440 Potenz; die Ausrichtung auf Barrel Stabilizer bringt dem eigenen Schaden nichts. Das Warten verschiebt jeden folgenden Wildfire um die Wartezeit und kostet einen Einsatz, wo das Kampfende in diese Spanne fällt; sofort kostet keinen. *Preis:* Die Fenster liegen danach neben Barrel Stabilizer und neben den Buffs der Gruppe – nach seiner Regel kein tragender Grund (fremdes Verhalten, wie bei der Automatenkönigin) |

### AoE-Schwellen aller Jobs

Erhoben am 24.10.2026 (A344): die Schwellen, die The Balance je Job nennt, gegen die AoE-Zahlen der Aktionen, wo nötig
mit den Potenzen von 7.5 aus dem Job-Guide nachgerechnet. Den Potenzvergleich führt `ActionTooltip.TryPotencyOn` und
`AreaOutdamagesSingle` für alle Jobs an einer Stelle; er liest die Tooltips zur Laufzeit und fällt auf die AoE-Zahl
zurück, wo eine Zahl fehlt. `DefenseTrace.log` nennt einmal je Aktion und Stufe einen Tooltip, der keine Potenz nennt.

- *Deckt sich (3+):* Dragoon, Viper, Samurai, Red Mage, Summoner, Bard, Black Mage (AoE-Rotation), Reaper bis auf die
  Fälle unter *Reaper*. Ohne ausdrückliche Zahl im Guide: Monk, Pictomancer, Dancer und die Heiler; nicht nachgerechnet.
- *Tanks (2 statt 3):* RSR wirkt die AoE-Kombos von Paladin, Krieger, Dark Knight und Gunbreaker ab 2 Gegnern, The
  Balance nennt für den Schaden 3 (Dark Knight unter Stufe 94: 2). Bleibt: Der zweite Gegner hält sonst nur die
  Feindseligkeit vom Pull, und The Balance selbst rät für Dungeons „In multi-target situations, use AoE so that you can
  keep aggro on all mobs" (Dark Knight Basic Guide). Sicherheit der Gruppe vor Schaden (seine Regel).
- *Black Mage, Foul:* schlägt Xenoglossy ab 2 Gegnern (600 + 450 gegen 890; The Balance: „Foul is now a gain in
  2-target situations over Xenoglossy"). AoE-Zahl 2 (A344), und die Rotation prüft den
  Potenzvergleich dazu, der auf Stufen entscheidet, auf denen Xenoglossy noch gewinnt.
- *Reaper:* Grim Swathe (140 je Gegner) gegen Unveiled Gibbet/Gallows (440) erst ab 4, gegen Blood Stalk (340) ab 3;
  Guillotine und Grim Reaping mit liegendem Enhanced-Buff ebenso knapp. Die Abweichung liegt bei höchstens 20 Potenz
  je Einsatz. Nicht geändert.
- *Ninja* (A345): The Balance steht dort auf 7.05; seither sind die Potenzen geändert, gerechnet ist mit 7.5.
  `NIN_Reborn` schaltet seine AoE-Wahl an der AoE-Zahl von Death Blossom um (3 Gegner um den Spieler). Das bleibt für
  die Paare, deren Schwelle 3 ist, und weicht dem Vergleich, wo sie anders liegt:
  - *Hellfrog Medium statt Bhavacakra* (unter Higi Deathfrog Medium statt Zesho Meppo): 250 (400) je Gegner gegen 400
    (700) – ab 2 Gegnern, außer Meisui hebt den Einzeltreffer auf 550 (850). AoE-Zahl 2; darüber entscheidet
    `HellfrogOutdamagesBhavacakra` mit den Tooltip-Potenzen samt Meisui-Bonus. Bei zwei Gegnern außerhalb von Meisui
    100 Potenz mehr je 50 Ninki.
  - *Goka Mekkyaku statt Hyosho Ranryu* unter Kassatsu: 850 je Gegner gegen 1300, Kassatsu hebt beide gleich – ab 2
    Gegnern. `GokaOutdamagesHyosho` zählt, wen Goka von seinem Ziel aus erreicht; ohne volle AoE-Einstellung oder
    lesbare Zahl gilt Upstreams Weiche, seit 7.5.8.16 Katons Zielauswahl (`HasMudraTargets`, A1012). Bei zwei Gegnern
    400 Potenz mehr je Kassatsu. Upstreams Vorrang von Suiton oder Huton unter Kassatsu, wenn Trick Attack binnen 10 s
    bereit ist und kein Shadow Walker steht, geht der Weiche voraus (A1012).
  - *Doton nur, wenn die Gegner seine Dauer überleben* – die Bedingung von The Balance („if targets remain in it for
    the full duration"). `DotonOutlived` hält die Restzeit der Gruppe (`DataCenter.PackTimeToKill`, „Das Ende der
    Gruppe") gegen die Dauer aus dem Tooltip (18 s); sonst Katon. Ist die Restzeit unbekannt oder nennt der Tooltip
    keine Dauer, geht Doton nach der AoE-Zahl. WrathCombo nimmt dafür eine
    Gesundheitsschwelle des Ziels (40 %, Einstellung).
  - *Unverändert, gerechnet:* Katon statt Raiton ab 3 (350 je Gegner gegen 740 plus den Raiju, den Raiton gewährt, 700
    statt eines Kombo-GCDs); Huton statt Suiton ab 3; Doton statt Raiton ab 3. *Unverändert, nicht gebaut:* Death
    Blossom und Hakke Mujinsatsu lohnen ohne liegendes Doton erst ab 4 (110 je Gegner gegen rund 410 der
    Einzelkombo); RSR legt Doton ab 3 Gegnern selbst, sobald der Ninja steht und das Rudel bleibt (Konzept 03,
    „Schadensflächen erst, wo die Gegner bleiben"); im Anlauf eines Rudels kommt Katon.

### Dragoon und Viper: Opener

Hier der Vorlauf (A343); Ressourcen und Buffs stehen unter „Schadensausteiler: Ressourcen und Buffs“ (A379), die Burstfenster in A381 bis A386.

- *Dragoon* (The Balance, Openers, Patch 7.5): kein Vorlauf im Standard-Opener; der Trank nach dem zweiten GCD, mit
  Lance Charge, vor Battle Litany. RSR nimmt ihn, sobald Battle Litany liegt – einen GCD später; der Trank wirkt 30 s
  und deckt das Fenster weiter. Nicht geändert.
- *Dragoon, Life Surge im Burst* (A933): Life Surge macht den nächsten Waffenskill kritisch; den größten Ertrag bringt
  er auf den beiden größten, Heavens' Thrust und Drakesbane (je 460 gegen 340 für Lance Barrage, für Chaotic Spring
  und Wheeling Thrust von hinten und für Fang and Claw von der Flanke; Job-Guide, Patch 7.5, gelesen 19.11.2026). Upstreams Bedingung (e7d18b6fd) ließ unter Battle Litany und
  Life of the Dragon jeden Nebenfinisher zu. Im Mitschnitt vom 15.11.2026 gingen so im ersten Burst beide Ladungen auf
  Wheeling Thrust und Lance Barrage; Heavens' Thrust und zweimal Drakesbane fielen ohne sie ins selbe Fenster. Der große
  Finisher steht nach jedem Nebenfinisher höchstens zwei GCDs später (Lance Barrage → Heavens' Thrust, Wheeling Thrust
  und Fang and Claw → Drakesbane, Chaotic Spring → Wheeling Thrust → Drakesbane), und zwei Ladungen finden in 20 s
  Battle Litany drei große Treffer. Ein Nebenfinisher bekommt Life Surge deshalb nur noch, wenn Battle Litany vor dem
  nächsten GCD endet; dann fiele der große Treffer heraus. Im Kampf: 120 Potenz je Fehlgriff, mal dem Aufschlag des
  kritischen Treffers, unter beiden Buffs.
- *Viper* (Openers, Patch 7.55): Slither bei −0,5 s – RSR springt in der letzten halben Sekunde, wenn das Ziel außerhalb
  der Nahkampfreichweite steht (Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns", A347); der Trank fällt nach
  dem dritten GCD. RSR nimmt die Tinktur im Kampf mit Burst an ab 5 s vor dem Ende der Abklingzeit von Serpent's Ire
  und, solange Serpent's Ire bereit liegt, also auch im Opener (`WillHaveOneCharge`, A342); in welchen Inhalten,
  entscheidet „Tincture usage" (A500).
- *Viper, Restzeit der Buffs vor Reawaken* (je 10 s, Einstellungen „How long on the status time for Swift/Hunt needs to
  be to allow reawaken use"): Die Folge bis zum Druck auf Ouroboros dauert unter Swiftscaled 8,7 s – Reawaken 2,2 s und
  vier Generationen zu je 2,0 s Wiederholzeit, je um 15 % gekürzt (Job-Guide, abgerufen am 25.10.2026). 10 s decken sie
  mit Puffer, Hunter's Instinct liegt also auf allen Treffern der Folge. Dass ein Buff danach bis zur nächsten
  Erneuerung ausläuft, ist die Abwägung, die die Einstellung dem Spieler lässt (früher Reawaken gegen kurze Lücke); The
  Balance nennt keinen Wert (Basic Guide, abgerufen am 25.10.2026). Nicht geändert.

### Beschwörer

Abgeglichen am 26.10.2026 gegen The Balance, Summoner Basic Guide („Patch Applicable: 7.55", zuletzt geändert am
31.07.2026; die Opener-Seite zeigt die Folge nur als Bild). Die Searing-Light-Regeln selbst stehen in Konzept 12.

**Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster** (`SMN_Reborn.AttackAbility`, A375). The
Balance: „Necrotize from your odd minute Energy Drain … should be saved for 2-minute buff windows as long as they are
used before the next Energy Drain." Energy Drain kehrt zur selben Zeit zurück wie Solar Bahamut: in der ungeraden
Minute gewirkt, nach 60 s wieder bereit, während der Demi-Takt 60 s beträgt. Gäbe RSR den Aetherflow allein nach dem
Schutz gegen das Überlaufen aus (Konzept 16), fielen die beiden Necrotize jedes Mal wenige Sekunden vor Searing Light und
dem Fenster der Gruppe.
- *Die Regel:* Sind die Burst-Beschwörung (Solar Bahamut, darunter Bahamut) und Searing Light spätestens mit Energy Drain
  wieder bereit und ist die nächste große Beschwörung die des Bursts, wartet der Aetherflow; im Fenster gibt ihn der
  bestehende Zweig aus, und Energy Drain, das einen leeren Aetherflow verlangt (`ActionCheck`), folgt nach den
  beiden Necrotize, zwei Einwebungen später (rund ein GCD). Der Takt verschiebt sich dadurch einmal um diese zwei
  Einwebungen und bleibt dann, weil Energy Drain und der
  Demi-Takt dieselben 60 s haben; das Fenster der Demi (15 s) fasst Energy Drain weiter.
- *Der Überlaufschutz* rechnet eine Einwebung je Ladung (`WillHaveOneChargeGCD(AetherflowStacks)`): Jede Ladung braucht
  einen Platz.
- *Im Kampf:* je zwei Minuten zwei Necrotize unter Searing Light (5 %) und den übrigen Buffs der Gruppe statt davor. Der
  eigene Teil: 2 × 500 Potenz × 5 % = 50 Potenz alle zwei Minuten – Promillebereich; der Teil aus den Buffs der anderen
  ist eine Annahme über sie, kein tragender Grund. Gebaut, weil es aus Spieldaten folgt. Preis: die einmalige Verschiebung von Energy Drain und höchstens ein GCD Warten,
  wo das Fenster ausbleibt (*Das Warten endet*).
- *Nicht gewartet* wird, wenn der Burst automatisch aus ist, die nächste große Beschwörung nicht die des Bursts ist
  (ein anderer Beschwörer hält sie, Konzept 12) oder eine der beiden später zurückkommt als Energy Drain. Stirbt das
  Ziel, gehen die Ladungen ohne Warten.
- *Das Warten endet* (seine Meldung 20.11.2026: „beschwörer nutzt miasma-nova bzw. schmerzensflare nicht“, A952): Ist
  die Burst-Beschwörung seit einem GCD bereit und das Fenster trotzdem nicht offen, hält sie etwas anderes zurück
  (Bewegung, ein Gegner außer Reichweite, eine andere Regel), und die Ladungen gehen. Ohne dieses Ende wartete die Leiste
  unbegrenzt: Energy Drain verlangt sie leer, also stünden Miasma-Nova (Necrotize), Schwäre (Fester) und Energy Drain
  zugleich still.
  *Im Kampf:* höchstens ein GCD Warten über die Bereitschaft der Beschwörung hinaus, danach zwei Miasma-Nova und Energy
  Drain wie ohne Rücklage.
- *Schmerzensflare (Painflare)*, die Flächenausgabe derselben Leiste, geht auf denselben drei Wegen wie Miasma-Nova:
  Fenster, sterbendes Ziel, vor der Rückkehr von Energy Drain/Energy Siphon (gemeinsame Abklingzeit), ohne Rücklage für
  das Fenster. Mit Fenster und sterbendem Boss allein bliebe die Leiste vor einem Rudel ohne Fenster voll, Energy Siphon
  und Energy Drain aus. Ob eine dieser Klemmen seine Beobachtung erklärt, ist unbelegt; ein Mitschnitt dazu liegt nicht
  vor (A952).

**Eine offene Gunst verfällt mit der nächsten Beschwörung; RSR hält dafür keine Beschwörung zurück** (A462). Der
Wirktext sagt nur „Effect of Garuda's Favor ends upon execution of certain summoner actions" (Job-Guide, abgerufen am
30.10.2026). Welche, zeigen seine ACT-Mitschnitte vom 26. und 28.10.2026 an allen Beschwörern der Gruppen: Endet Garudas
Gunst ohne Wirbelströmung (Slipstream) oder Ifrits Gunst ohne Zinnober-Zyklon (Crimson Cyclone), dann mit der nächsten
Primal- oder Demi-Beschwörung. Bei ihm (26.10.2026, Dungeons) verfiel Slipstream 18-mal bei 69 Gunsten, Crimson Cyclone
22-mal bei 33.
- *Crimson Cyclone:* Das Ziel stand jedes Mal weiter als 3 Yalm, die Voreinstellung der Zyklon-Reichweite. Seine
  Einstellung ist nicht messbar; genutzte Zyklone bis 10,9 Yalm zeigen, dass sie größer sein kann (*Vorbehalt* unter
  „Ifrit vor, solange der Zyklon sofort folgen darf“). Ob jeder Verfall außerhalb seiner Einstellung lag und damit
  seiner Regel folgte, ist unbelegt; ein Verfall innerhalb kostete 1120 Potenz (Crimson Cyclone und Crimson Strike).
- *Slipstream:* 11-mal mit der Demi, die vorgeht – The Balance: „Will I lose a use of a demi-primal by delaying? …
  Unsure: Do not delay demi-primal." 6-mal mit Ifrit, jedes Mal nach Bewegung, die das Wirken von Slipstream abbrach,
  oft zwischen zwei Gruppen; einmal ohne Folgeaktion.
- *Nicht gebaut: Ruin IV in der Garuda-Phase vor der nächsten Beschwörung.* The Balance zeigt das für eine Bewegung,
  die der Spieler kommen sieht: „You can use your one charge of Ruin IV to do this, then hardcast Slipstream for your
  next GCD." RSR kennt die Dauer der Bewegung nicht. Geht sie weiter, fällt Ifrit einen GCD später und die Gunst
  trotzdem; bewegt er sich später in der Ifrit-Phase noch einmal, fehlt dort Ruin IV, die einzige Sofortaktion, und
  der GCD bleibt leer. Steht er nach einem GCD, gewinnt sie Slipstream gegen den Füller am Ende des Zyklus. In seinem
  Mitschnitt hätte sie einen der 18 Fälle getroffen (19:46 Uhr: Rand des Ruins bereit, Ifrit folgte); dort brach er
  auch den nächsten Ruby Rite durch Bewegung ab, Slipstream wäre erst mit der Demi fertig geworden, und die Demi hätte
  dann die Ifrit-Beschwörung gekostet (geschlossen aus den Zeitstempeln).
- *Ist Garuda die letzte Primal-Beschwörung des Zyklus,* geht Ruin IV in Bewegung (`UseFillers`), und
  Slipstream folgt, sobald er steht: Die Einstimmung endet mit dem letzten Ritus (geschlossen aus seinem Mitschnitt –
  Ruin IV fiel 8 s nach der Ifrit-Beschwörung, also lange vor dem Ende der 30 s, die der Wirktext nennt).
- *Upstreams Schalter „Do not summon a new primal while attuned or holding Ifrit's/Garuda's Favor"* (444388102) *ist im
  Fork entfernt* (A500, nach seinem Maßstab, Konzept 18: die Entscheidung im Spiel ohne ihn hat keinen Nachteil). Die
  Folgeaktionen stehen in der GCD-Folge vor der nächsten Beschwörung (`UsePrimalFollowUps` vor `SummonPrimals`); der
  Schalter wirkte nur, wo Bewegung oder die Reichweite eine Folgeaktion zurückhält, und ließ den Beschwörer dann warten.
  Gerechnet in `smn_phase_potency.py` (Frage 3): mit Ifrits Gunst und dem Ziel jenseits der Zyklon-Reichweite 1560 Potenz
  weniger je Runde, mit Garudas Gunst in Bewegung 280 bis 1080 weniger, mit Ifrits Einstimmung in Bewegung nur bei genau
  einem GCD 40 mehr.
- *Titan in Bewegung zuerst* (`PreferTitanWhileMoving`, ab Werk an: der im Kampf sinnvollere Wert, seine Vorgabe vom
  29.09.2026). `SummonPrimals` zieht Titan bei Bewegung vor, unabhängig von der eingestellten Reihenfolge: Seine Riten
  sind sofort wirksam, Ruby Rite (2,8 s) und Slipstream (3,0 s Gießzeit) brächen in Bewegung ab.
- *`AddCrimsonCyclone`* (ab Werk aus) überspringt laut seinem Optionstext und der Bedingung vor Crimson Cyclone in
  `SMN_Reborn` – `AddCrimsonCyclone || GapCloserAllowed(Ziel, CrimsonCycloneDistance)` – die Distanzprüfung: Mit ihm
  springt RSR aus beliebiger Entfernung heran. Aus gilt die kleinere der beiden Grenzen `CrimsonCycloneDistance` (ab
  Werk 3 Yalm) und „Only use damaging gap closers within this distance" (`DistanceForMoving2`), außer bei gesetztem
  Vorwärts-Befehl und im Countdown (`GapCloserAllowed`; Konzept 18, „Abstand für Sprungangriffe“).
- *Ifrit vor, solange der Zyklon sofort folgen darf* (Fork-Regel „Summon Ifrit first while Crimson Cyclone can
  follow", ab Werk an, A499). Steht er still und ist das Ziel innerhalb seiner Zyklon-Reichweite, kommt Ifrit vor der
  eingestellten Reihenfolge, nach „Prefer Titan while moving". Grund: Die Gunst endet mit der nächsten Beschwörung,
  und als letzte Primal verlor Ifrit den Zyklon mit Crimson Strike (1120 Potenz) meist an die Demi.
  - *Gemessen* (sein ACT-Mitschnitt vom 26.10.2026, Beschwörer, Dungeons; Spielabstand Trefferkreis zu Trefferkreis aus
    dem Radius der Zeile 261, wie RSR ihn prüft): Der Zyklon verfiel in 22 von 33 Ifrit-Phasen, in 21 von 32 mit der
    Demi danach. In 7 der 22 stand er bei einer früheren Beschwörung derselben Runde höchstens 3 Yalm vom Ziel (gezählt mit der
    Voreinstellung; mit seiner größeren Einstellung mehr), sechsmal
    bei Garuda. Slipstream verfiel, wenn die Demi folgte, in 11 von 36 Garuda-Phasen, sonst in 7 von 33.
  - *Gerechnet* (`smn_phase_potency.py`, Frage 4) je Runde, in der die Regel greift: +735 Potenz durch den Zyklon, −49
    durch Slipstream, weil Garuda dann zuletzt kommt; Bilanz +686. An jenem Abend hätte sie in 7 von 33 Runden
    gegriffen.
  - *Nicht unter Searing Light:* Im Rest des Buffs nach der Demi hält Titan mit seinen Sofortzaubern die Webfenster
    frei; Ifrit wirkt dort zweimal Ruby Rite (2,8 s). Der Vorteil Ifrits in diesem Rest wäre 60 Potenz unter 5 %
    (Frage 2), also nichts.
  - *Nicht mit „Use Crimson Cyclone at any range":* Dann darf der Zyklon immer, und die Reihenfolge verliert ihn nie.
  - *Sicherheit:* unverändert. Der Zyklon springt nur innerhalb der Reichweite, die er selbst einstellt; die Regel
    ordnet nur die Beschwörungen. Kein Swiftcast.
  - *Vorbehalt:* Bei einigen genutzten Zyklonen jenes Abends zeigte der Mitschnitt bis 10,9 Yalm Spielabstand; seine
    Einstellung ist also vermutlich größer als die Voreinstellung 3 (nicht messbar). Mit einer größeren Reichweite
    greift die Regel öfter.
- *Upstreams „Dynamic primal order"* (444388102) *ist entfernt* (A500). Titan in Bewegung und Ifrit am Ziel leisten die
  beiden Fork-Regeln; ihr eigener Rest war „sonst Garuda" und kostete Titan im Rest von Searing Light 1300 gegen 800
  Potenz unter dem Buff (Frage 2).
- *Upstreams „Swiftcast for movement uptime"* bleibt ab Werk aus: Es verbraucht Swiftcast in der Rotation, und seine
  Regel hält Swiftcast für Wiederbelebungen. Eingeschaltet setzt es die übrigen Swiftcast-Optionen der Rotation außer
  Kraft.
- *Die Tinktur* steht im Fork in `GeneralAbility`, wie in jeder anderen Rotation, nach den Heil- und Abwehrdurchläufen
  und nach Radiant Aegis vor einem Raidwide (A497), unter dem eigenen Searing Light, sobald sie nutzbar und vorhanden
  ist (seine Vorgabe, A500, Konzept 03). Upstreams „Use potion", „Potion timing" und
  „Only use potion during a big summon" (444388102) sind entfernt: In welchen Inhalten, entscheidet „Tincture usage";
  warum die übrigen fielen, steht in Konzept 18, „Beschwörer: Upstreams Optionen (444388102) nach dem Nachteil“.

**Weitere Punkte, gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Titan zuerst; Ruin III vorab gewirkt | Ruin III im Countdown, Reihenfolge ab Werk Titan, Garuda, Ifrit | deckt sich |
| Searing Light | „on cooldown to align with all other two minute party buffs" | im Solar-Fenster; als einziger Beschwörer bei schnellerem GCD bei Abklingzeit, wo andere Mitglieder in diesem Kampf Raidbuffs setzen, sonst in der nächsten Burstphase (A957, A974); Sonderfälle mehrerer Beschwörer | Konzept 12 |
| Energy Drain | früh in der Demi | in jeder großen Beschwörung, sobald der Aetherflow leer ist; unter dem eigenen Searing Light außerhalb einer Demi nur auf einen sterbenden Boss (Upstream 33cd2a99b, A458) | deckt sich |
| Sunflare, Exodus, Akh Morn, Revelation | unter Buffs | sofort in der großen Beschwörung, nach Searing Light | deckt sich |
| Mountain Buster | jede Gunst sofort einweben | nach Searing Light und Lux Solaris, vor dem Aetherflow | deckt sich |
| Ruin IV | eine je Zyklus, nie in einer Demi; „any time between demi-primal phases (except during the 1-2 melee combo during Ifrit phase)" (abgerufen am 29.10.2026) | außerhalb der Demi am Ende einer Phase (`UseFillers`) und in der Ifrit-Phase, wenn kein Ruby Rite geht – etwa in Bewegung –, nach Crimson Strike (Upstream 33cd2a99b, A458) | deckt sich |
| Ruin III | so selten wie möglich, Demis nicht verzögern | nur als letzter Füller | deckt sich |
| Ifrit | in Nahkampfreichweite, Crimson Cyclone schließt auf | Crimson Cyclone nur bis 3 Yalm (Einstellung), Ifrit im Rückfallblock nur am Ziel, vor der Reihenfolge, solange der Zyklon sofort folgen darf (A499) | weicht ab: Aus einer sicheren Position holt ihn RSR nicht für Schaden (seine Regel) |
| Swiftcast | Wiederbelebung zuerst, Slipstream nur situativ | Wiederbelebung (Einstellung an), alle Rotationsoptionen dafür ab Werk aus, auch Upstreams „Swiftcast for movement uptime" (444388102) | deckt sich mit seiner Regel |
| Lux Solaris | für einen Raidwide halten, vor Ablauf nutzen | eigene Entscheidung (Konzept 08) | deckt sich |
| Rekindle | immer nutzen | niedrigster Anteil, sonst er selbst; spätestens drei GCDs vor Phasenende | deckt sich |
| Trank | Opener spät eingewebt, danach im Sechs-Minuten-Fenster | unter dem eigenen Searing Light, sobald nutzbar und vorhanden, nach „Tincture usage" (ab Werk nur in High-End-Inhalten); nach 300 s Wiederverwendung (Item 44165) ist das nächste eigene Fenster das der sechsten Minute; die Stelle bleibt `GeneralAbility` (A497) | deckt sich |
| Lucid Dreaming | bei rund 70 % MP | Schwelle in MP, ab Werk 6000 von 10000 | seine Einstellung (Konzept 18) |
| Physick | kein Einsatz im Endgame | nur mit „Use Physick above level 30" (ab Werk aus) | deckt sich |

### Rotmagier: Mana vor Embolden

(Seine Frage, 20.11.2026, A953; Ursache A957.) Die Nahkampf-Kombo beginnt, sobald
beide Mana-Leisten die Schwelle erreichen; die Entfernung entscheidet nur darüber, ob Enchanted Riposte das Ziel
erreicht (3 Yalm). Nah am Boss beginnt sie deshalb an der Schwelle, auf Abstand erst beim Herangehen – darum füllen sich
die Leisten nur auf Abstand bis 100. Schwellen ohne „Attempt to pool …“ (ab Werk aus): 50 unter Embolden; sonst nach der
Zeit bis zu seiner Rückkehr 60 (mehr als 80 s), 50 (40 bis 80 s), 70 (15 bis 40 s), 90 (die letzten 15 s). *Ursache des
Befunds:* Upstreams Fassung (5dd3dac18) las die verstrichene Zeit statt der verbleibenden, mit denselben Grenzen: In
den letzten 40 s vor Embolden galt 60, und der Fall „bis 15 s“ griff nie, weil Embolden in seinen ersten 20 s noch
läuft. Der Pooling-Pfad daneben liest die verbleibende Zeit. Gemessen am 20.11.2026 mit Upstreams Fassung: Kombo um 19:04:57 bei 67|60, 24 s
vor Embolden, und um 19:07:11 bei 68|62, 10 s davor; der Rotmagier kam beide Male mit 36|40 und 26|31 ins Fenster und
hatte darunter keine Kombo ohne Manafication. RSR liest die verbleibende Zeit (A957): An denselben Stellen wartet die
Kombo bis 70 beziehungsweise 90 und fällt unter Embolden. *Gemessen (A966); hergeleitet sind nur die Kosten:* Die Kosten der Kombo liest RSR aus
dem Aktionsblatt (Enchanted Riposte 20, Zwerchhau und Redoublement je 15, je nach Stufe 20, 35 oder 50); dieselben Kosten
gelten unter Embolden und zwischen 40 und 80 s davor. Die Leiter davor (60, 70, 90) und ihre Grenzen (80, 40, 15 s) bleiben; sie sind Upstreams feste Werte, nicht
hergeleitet. Im Modell
(`redmage_balance_model.py`, Wirktexte 21.11.2026, 39 Fälle aus GCD 2,40 bis 2,50 s und 3 bis 15 min) bringt sie mehr
Kombos unter Embolden als die Regel von The Balance (50, in den letzten 15 s 73) – bei zehn Minuten 5 statt 3 – und liegt
in 32 Fällen vor ihr (The Balance bis 0,19 % dahinter); ein Halten, das nur das Überlaufen bis Embolden prüft, bringt nichts darüber. Ihr einziger Verlust
war das Kampfende: Sie hielt Mana für ein Embolden, das erst nach dem Tod des Ziels zurückkam, und es fehlte eine Kombo
(4, 8 und 14 min, bis 2,41 %). *Kampfende:* Kommt Embolden erst nach dem Tod des Ziels zurück (`BuffReturnsAfterDeath`,
die korrigierte Zeit bis zum Tod wie `HoldCostsUse`, nur wenn das Ziel der letzte Gegner in Reichweite ist), beginnt die
Kombo an ihren Kosten. Im Modell nie unter der Leiter allein (+0,24 % im Mittel) und nie unter The Balance (+0,13 %
im Mittel, bis +1,43 %). Ohne Messung der Zeit bis zum Tod gilt die Leiter. *Offen, mit Preis* (TODO, „Rotmagier: Manaleiter vor Embolden ohne
Herleitung“): Konstruktion: die Schwellen aus der Zeit bis Embolden, dem Manazuwachs je GCD und den Kosten der Kombo
herleiten – so viel Mana, dass bis Embolden keine Kombo verloren geht und darunter eine mehr fällt; Preis: keiner im
Kampf, solange die Herleitung das Modellergebnis der Leiter mindestens hält. Leser: `RDM_Reborn` und `BeirutaRDM` (zentral,
keine Richtungsentscheidung). The Balance (Red Mage Basic Guide, Patch 7.4, vom Abrufwerkzeug gelesen,
wörtliche Ausschnitte, 20.11.2026): „Melee combo at 50|50+ mana“; „Always save enough mana for one melee combo under
buffs“; Dreifach-Kombo zu zwei Minuten „with 73|73 or above mana (starting 15 seconds before Embolden …)“; „Double combo
during these buff windows if you can (92|81 mana without Manafication)“; „In general, avoid overcapping mana“. 100|100
ist kein Ziel. Der Pooling-Pfad (92|81 ab 30 s vorher) bleibt ab Werk aus und als „Experimental“ geführt.

### Weißmagier

Abgeglichen am 26.10.2026 gegen The Balance, White Mage Basic Guide („Patch Applicable: 7.3", zuletzt geändert am
07.08.2025, Opener-Abschnitt am 15.09.2025). Der Guide ist ein Werkzeugüberblick, keine feste Rotation; was er zur
Heilung sagt, prüft RSR an seinen Sicherheitsregeln, nicht am Schaden.

**Göttlicher Segen an der Ladungsgrenze** (`TryChargedBarrierAtCap`, Konzept 08, A376). The Balance: „Try to not let
this overcap on charges - you're almost always guaranteed to get value out of this just slapping it on the tank for
autos." An der Ladungsgrenze geht eine Ladung auf den Angegriffenen, wo keine Barriere liegt; im Abwehr- und Heilpfad
allein ruhten beide Ladungen, solange niemand in Gefahr steht, und die Wiederaufladung stünde still. Im
Kampf: eine Barriere von 500 Potenz mehr je 30 s, solange der Tank angegriffen wird; die zweite Ladung bleibt für die
Gefahr – die Einzelabwehr fragt den Segen mit `usedUp` und nimmt sie (A419) –, und weil ein Auslöser mit einer Ladung zurück nicht streckt, hält die Barriere den Wasserschleier für einen
Tankbuster danach nicht zurück. Dieselbe Regel gilt für Celestial Intersection des Astrologen.

**Weitere Punkte, gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Glare III bei −2,3 s, Trank nach dem Pull, Presence of Mind nach dem dritten, Assize nach dem vierten GCD | Glare im Countdown; mit „Use the balance Opener in High-End Duties" Presence of Mind ab dem dritten, Assize ab dem vierten GCD | deckt sich |
| Trank im Opener | nach dem Pull | bei unter 3 s im Countdown, im Kampf, sobald Presence of Mind bereit ist, nach „Tincture usage" und der Tinkturregel aller Jobs (Konzept 03, A780, A781) | weicht um rund drei Sekunden ab: Der Trank endet so viel früher; der letzte Glare seines Fensters fällt ohne ihn, bei 2,5 s GCD in einem von fünf Fällen auch der vorletzte (3 s durch 2,5 s). Nicht geändert – die Trankwirkung auf einem, selten zwei GCDs je Trank, Promillebereich; das Fenster der Gruppe ist eine Annahme über sie |
| Dia | dauerhaft, außer das Ziel stirbt in unter 15 s | DoT-Regel nach Zeit bis zum Tod gegen den Füller (`DotEffect`) | deckt sich, genauer: rechnet die Gewinnschwelle statt fester 15 s |
| Glare IV | drei Einsätze unter Presence of Mind | sobald verfügbar | deckt sich |
| Bewegung | Lilien decken „the majority of movement requirements“; Dia vor seiner Zeit nur „for when you are truly out of options“ (Basic Guide 7.3, gelesen 19.11.2026) | ab zwei Lilien eine Lilie vor Dia vor seiner Zeit, eine bleibt (Konzept 01, „WHM“, „Eine Lilie statt einer frühen Dia im Laufen“) | deckt sich (A933) |
| Holy | in Dungeons stark (Betäubung), im Raid ab drei Gegnern | AoE-Zahl 3 (A344), dazu Streckung und Rückhaltungen der Betäubung | deckt sich |
| Afflatus Misery | unter Buffs, wo es geht; keine Blutlilie überlaufen lassen | mit Opener-Option unter Buffs oder Presence of Mind; Lilien nur bei weniger als drei Blutlilien | deckt sich |
| Angefangene Lilien-Sätze | vor Kampfende abschließen | keine eigene Regel | nicht gebaut: Schaden im Promillebereich, und am Kampfende ist eine Heilung ohne Bedarf keine Sicherheit |
| Assize, Presence of Mind | auf Abklingzeit | auf Abklingzeit, im Opener verzögert | deckt sich |
| Göttlicher Segen | Ladungen nicht überlaufen lassen | gefahrbezogen, an der Ladungsgrenze auf den Angegriffenen („Göttlicher Segen an der Ladungsgrenze") | deckt sich (A376) |
| Wasserschleier | für einen gewöhnlichen Tankbuster nie nötig; für ungeplanten Schaden | gefahrbezogen; nicht für einen gemessenen kleinen Tankbuster (Konzept 09, A373) | deckt sich in der Richtung; für große Treffer gibt RSR ihn weiter, Sicherheit vor Schaden |
| Tetragrammaton, Benediction | nicht für Notfälle zurückhalten | Tetragrammaton im Einzelheilpfad mit allen Ladungen; Benediction unter seiner Schwelle | Benediction weicht ab: seine Einstellung |
| Plenary Indulgence | vor GCD-Flächenheilungen | vor Afflatus Rapture, Medica und Cure III | deckt sich |
| Asylum | in Dungeon-Pulls als Regen auf den Tank | bei Flächenheilbedarf; mit „Use Asylum as soon as a single player heal …" auch für einen Einzelnen | weicht ab: Im Pull hält RSR Regen auf dem Tank (`TrySustainRegenOnTank`); Asylum bleibt für die Gruppe |
| Lucid Dreaming | bei rund 80 % MP | Schwelle in MP, ab Werk 6000 von 10000 | seine Einstellung (Konzept 18) |
| Thin Air | für MP-teure Heilungen und Wiederbelebung | Einstellungen, ab Werk nur unter MP-Druck | deckt sich |
| Wiederbelebung | mit Swiftcast und Thin Air | Swiftcast bleibt dafür (seine Regel); Thin Air vor der Wiederbelebung | deckt sich |

### Tanks

Abgeglichen am 26.10.2026 gegen die Basic Guides von The Balance: Krieger („Patch Applicable: 7.4", 27.12.2025),
Paladin (7.4, 17.12.2025), Dunkelritter (7.5, 14.08.2026), Revolverklinge (7.4, 17.12.2025). Ihre Abwehr steht in
Konzept 09; hier der Schaden. Keine Änderung: Alle Kernregeln decken sich. Die AoE-Schwelle der Tanks bleibt bei 2
(„AoE-Schwellen aller Jobs").

*Ansturm der Tanks im Kampf (seine Vorgabe, 20.11.2026, A954):* „warum werden bei tanks auch die anstürmeffekte im
nahkampf als angriff genutzt? … gerade bei wall to wall pulls rennt doch der tank zur nächsten gruppe und nutzt dafür
das heranspringen. das ist durch den verbrauch im kampf weg … wenn überhaupt, dann solche nutzungen im kampf als option,
aber eben nicht per default an.“ Gilt für alle Tanks: Ein Ansturm mit Ladungen geht im Kampf als Schaden nur hinter
einer Option, ab Werk aus; ohne sie bleibt er der Bewegung (`MoveForwardAbility`). Betroffen sind Intervene (Paladin)
und Onslaught (Krieger); Trajectory (Revolverklinge) und Shadowstride (Dunkelritter) nutzen die Rotationen nur zur
Bewegung. Seine Präzisierung desselben Tages: „bei kämpfen direkt beim endboss mag das manchmal klappen, da keine großen
wege, aber nicht bei dungeon instanzen, ally-raid“ – auch eingeschaltet geht der Ansturm deshalb nur gegen einen Boss
(`IsBossFromIcon`, `IsBossFromTTK`): Bis zu seinem Tod folgt kein Rudel, für das die Ladung fehlen könnte. *Im Kampf:* Im
Burst fehlen dem Paladin bis zu zwei Intervene, dem Krieger bis zu drei Onslaught an Schaden (The Balance gibt sie dort
aus); dafür springt der Tank nach dem Rudel mit voller Ladung zum nächsten. Wer den Schaden am Boss will, schaltet die
Option ein (CLAUDE.md, „Spielweise“).

| Job | Punkt | The Balance | RSR | Stand |
|---|---|---|---|---|
| Krieger | Opener | Tomahawk bei −0,7 s, Infuriate eingewebt | Tomahawk bei unter 0,54 s, Infuriate in der ersten Einwebung | deckt sich |
| Krieger | Surging Tempest | bei 7 bis 15 s Rest erneuern, nie über 31 s | Storm's Eye neun GCDs vor dem Ablauf (`StatusRefreshGcdCount`) | deckt sich: Bei rund 22 s Rest plus 30 s bleibt die Wirkung unter der Obergrenze von 60 s, es geht nichts verloren |
| Krieger | Beast Gauge | Storm's Path nicht bei 90 bis 100, Infuriate nicht bei 60 bis 100 | Storm's Path bis 80, Infuriate bis 50 (`ActionCheck`) | deckt sich |
| Krieger | Upheaval, Inner Release | auf Abklingzeit | auf Abklingzeit, Inner Release mit Surging Tempest | deckt sich |
| Krieger | Onslaught | drei Ladungen in den geraden, eine in den ungeraden Fenstern | als Schaden nur mit „Use both stacks of Onslaught during burst while standing still“ oder „… when its about to overcap …“, beide ab Werk aus (seine Vorgabe, 20.11.2026, A954); sonst nur zur Bewegung | weicht ab: seine Vorgabe, die Ladungen für den Weg zum nächsten Rudel zu halten |
| Paladin | Fight or Flight | auf Abklingzeit; Imperator direkt danach, vor Confiteor | Fight or Flight mit bereiten Folgen; Imperator und Requiescat in Fight or Flight | deckt sich |
| Paladin | Circle of Scorn, Expiacion | in jedem Fight-or-Flight-Fenster | erst, wenn Fight or Flight und Imperator laufen oder abklingen | deckt sich |
| Paladin | Atonement-Folge | zwischen den Fenstern aufheben, vor dem nächsten Royal Authority ausgeben | in Fight or Flight, vor dem Ablauf oder wenn Rage of Halone bereit ist | deckt sich |
| Paladin | Intervene | zwei Ladungen in Fight or Flight | als Schaden nur mit „Use Intervene for damage in combat“ (ab Werk aus, A954), dann im Stand, mit „Use up both stacks …“ alle Ladungen in Fight or Flight; sonst nur zur Bewegung | weicht ab: seine Vorgabe |
| Dunkelritter | Edge of Shadow | gegen MP-Überlauf, gegen das Auslaufen von Darkside, im Burst | dieselben drei Lagen; im Burst und gegen das Auslaufen nur über der Rücklage für The Blackest Night | deckt sich (A197); bei knappen MP läuft Darkside aus, statt die Rücklage zu verbrauchen – der Text von „Keep at least 3000 MP" (A406) |
| Dunkelritter | Bloodspiller, Shadowbringer | Blut nur im Burst oder gegen Überlauf; beide Ladungen Shadowbringer ins Zwei-Minuten-Fenster | Blut wie The Balance (A197); Shadowbringer eine Ladung an der Grenze, die letzte im Burst | deckt sich: Im 120-s-Takt ist die zweite Ladung genau zum Fenster zurück |
| Revolverklinge | No Mercy | jede Minute, Einwebposition je GCD-Geschwindigkeit | auf Stufe 100 mit liegendem Bloodfest; beide haben 60 s Abklingzeit (Job-Guide 7.5) | deckt sich im Takt; die Einwebposition (früh oder spät je Geschwindigkeit) ist nicht geprüft |
| Revolverklinge | Kartuschen | nicht überlaufen, keine Kombo mit voller Leiste abschließen | Burst Strike vor dem Abschluss bei voller Leiste (`IsAmmoCapped`) | deckt sich |

### Astrologe, Gelehrter, Weiser

Abgeglichen am 26.10.2026 gegen die Basic Guides von The Balance: Astrologe („Patch Applicable: 7.3", 07.08.2025),
Gelehrter (7.4, 27.12.2025), Weiser (7.3, 07.08.2025). Keine Änderung außer der Ladungsregel des Astrologen
(„Weißmagier", A376).

| Job | Punkt | The Balance | RSR | Stand |
|---|---|---|---|---|
| Astrologe | Divination | auf Abklingzeit, auch in Dungeon-Pulls; Oracle darunter | mit automatischem Burst im Stand; Oracle, sobald bereit | deckt sich |
| Astrologe | Karten | The Balance und Lord of Crowns aus dem Ziehen der ersten Minute bis Divination halten | The Balance und The Spear halten, solange Divination in 66 s zurückkommt; Lord of Crowns, solange in 45 s, außer das nächste Ziehen steht an | deckt sich |
| Astrologe | Earthly Star | auf Abklingzeit, bei voller Stärke zünden | auf Abklingzeit (Option „Use Earthly Star as an attack while moving"), Zündung bei Giant Dominance | deckt sich |
| Astrologe | Celestial Intersection | Barriere auf ein Ziel | Abwehr- und Heilpfad, an der Ladungsgrenze auf den Angegriffenen (A376) | deckt sich |
| Gelehrter | Aetherflow, Dissipation | nicht mit Ladungen übrig | Aetherflow nur ohne Ladung (`ActionCheck`); Energy Drain leert sie zwei GCDs vor der Rückkehr | deckt sich |
| Gelehrter | Ruin II | nur für Bewegung, 25 % schwächer als Broil | nur nach einer Bewegungszeit ohne DoT-Ziel | deckt sich |
| Gelehrter | Heilordnung | frei vor Aetherflow vor GCD | Feenfähigkeiten und Aetherflow-Heilungen vor GCD-Heilungen; GCD-Heilungen nach „Use GCDs to heal" | deckt sich |
| Weiser | Addersgall | großzügig nutzen, nicht überlaufen | Druochole kurz vor der vierten Ladung (A203), Rhizomata bei höchstens einer | deckt sich |
| Weiser | Kardia, Psyche | Kardia immer auf jemandem; Psyche auf Abklingzeit | beides so | deckt sich |
| Weiser | Phlegma | Ladungen in die Buffs der Gruppe nach der zweiten Minute | eine Ladung vor dem Überlauf oder in Bewegung | weicht ab: Der Weise hat keinen eigenen Gruppenbuff; das Fenster der anderen ist eine Annahme über sie, kein tragender Grund (seine Regel) |
| alle | Swiftcast | für Wiederbelebung aufheben | Swiftcast bleibt für Wiederbelebungen (seine Regel) | deckt sich |

### Samurai: Meikyo Shisui und Higanbana

**Gilt (A962): die Nutzung von The Balance.** The Balance (Samurai Basic Guide, „Patch Applicable: 7.4"; Opener-Bild
„Dawntrail Patch 7.05") nutzt Meikyo Shisui im Fenster jeder Minute, um Higanbana „right on time" zu setzen – Iaijutsu
verbraucht keinen Meikyo-Stapel –, und drückt Meikyo nach seiner „15 second rule", wenn Higanbana ausläuft, während die
Sen noch aufgebaut werden. `SAM_Reborn` tut dasselbe: Higanbana geht auch unter Meikyo; Meikyo verlangt nur, dass Higanbana auf dem Ziel liegt (unter mehreren Zielen und auf einem neuen Ziel offen, *Grenzen des Modells*);
und ein dritter Auslöser – Higanbana im Erneuerungsfenster, nicht genau ein Sen, keine Kombo begonnen – nimmt auch die
letzte Ladung. Die Modellrechnung vergleicht mit der Warteregel: Meikyo wartet, solange Higanbana in sein Erneuerungsfenster
fällt. Das Erneuerungsfenster bleibt seine Einstellung (ab Werk 6 GCDs).

- *Was es im Kampf ergibt* (`samurai_balance_model.py`, ein Boss, Potenzen Job-Guide 7.5): Über 60 Kombinationen aus
  GCD-Länge (2,10, 2,14, 2,17, 2,20 s), Erneuerungsfenster (2, 4, 6 GCDs) und Kampflänge (3, 5, 7, 10, 15 min) bringt die Nutzung von
  The Balance gegenüber der Warteregel im Mittel +0,29 % Potenz, zwischen −0,59 % und +1,60 %, in 4 Fällen weniger.
  Bei zehn Minuten und GCD 2,17 s liegt Higanbana 97,3 % statt 93,7 % der Zeit, 79,2 statt 15,8 s werden überschrieben,
  gleich viele Tendo und Midare, keine Ladung verfällt.
- *Warum keine Mischung:* Kein Teil allein trägt den Gewinn – nur Higanbana unter Meikyo +0,11 % im Mittel, aber bis
  −1,60 %; nur Meikyo nach The Balance −0,02 %. Und keine feste Regel erreicht in jedem Fall das Beste aus beiden: Über
  30 Fälle (GCD 2,10 bis 2,20 s, 3 bis 15 min; das Raster nennt A962 nicht, und das Modell legt diese Rechnung nicht ab,
  sie ist nicht nachrechenbar) und je fünf Erneuerungsfenster liegt die Nutzung von The Balance mit 6
  GCDs im Mittel 0,13 % unter dem Besten je Fall, die Warteregel 0,45 %. Die Fälle, in denen die Warteregel
  vorn lag, wechseln mit der GCD-Länge um Hundertstelsekunden (2,14 s: −0,43 % bei 15 min, 2,17 s: +0,77 %); das ist die
  Lage der Fenster zueinander, keine Lage im Kampf, an der eine Regel ansetzen könnte. *Preis:* in diesen Lagen bis
  −0,59 % gegen die Warteregel; nicht gegen The Balance, mit der die Rotation gleich spielt.
- *Kein fester Wert:* „15 second rule" ist der Name bei The Balance; RSR liest keine 15 s, sondern das Erneuerungsfenster
  von Higanbana – seine Einstellung in GCDs, mit der laufenden GCD-Länge. *Geprüft, seine Frage vom 21.11.2026 („wert
  nicht ingame erkennbar?"):* ein Auslöser ganz aus dem Spiel, die Restzeit von Higanbana gegen die kürzeste Kombo bis
  zu genau einem Sen ohne Meikyo (2 GCDs ohne Sen, 3 mit drei, 5 mit zwei), über 90 Fälle (Raster ebenso weder genannt noch im Modell abgelegt) gegen das Erneuerungsfenster:
  im Mittel −0,004 %, in 7 Fällen bis +0,07 %, in 3 bis −0,59 %. Er trägt nichts; es bleibt das Erneuerungsfenster, das
  auch Higanbana selbst liest.
- *Lage ohne Higanbana:* Unter mehreren Zielen sperrt `HiganbanaTargets` Higanbana, und auf einem neuen Ziel liegt es
  erst nach dem ersten Higanbana. Wörtlich gelesen geht Meikyo dann nie: Beide Ladungen (55 s) stehen voll, und die
  Abklingzeit läuft ins Leere; im Rudel fehlen die Meikyo-Folgen mit Flächen-Sen. *Offen, mit Preis* (TODO, „Samurai:
  Meikyo Shisui ohne Higanbana auf dem Ziel“): Konstruktion: Meikyo verlangt Higanbana auf dem Ziel nur, wo Higanbana
  gehen darf; sonst geht er, sobald seine Ladungen bis zum nächsten Auslöser voll stünden, wie jede Aktion mit Ladungen
  (`HoldCapsCharges`, „Ladungen, die voll stehen“). Preis: Auf einem neuen Boss kann eine Ladung vor dem ersten Higanbana
  fallen und fehlt dem Fenster der ersten Minute, wo sie sonst verfiele.
- *Grenzen des Modells:* Positionale stets getroffen, keine Kritischen, keine Bewegung und keine Pause, Kenki ausgelassen,
  ein Ziel. Unter mehreren Zielen sperrt `HiganbanaTargets` Higanbana unverändert.
- *Opener:* The Balance setzt den zweiten Meikyo gleich nach dem ersten Tendo Kaeshi und Higanbana in GCD 7;
  `SAM_Reborn` hält ihn, weil noch kein Higanbana liegt, und setzt Higanbana in GCD 8 (Modell: 15,2 s). Ikishoten fällt
  einen GCD später als im Bild – nach dem dritten statt dem zweiten GCD, weil `SAM_Reborn` zwei GCDs Kampfzeit abwartet
  (`CombatElapsedLessGCD(2)`) –, der Trank danach statt nach dem ersten GCD; Senei, Ogi Namikiri und Zanshin folgen in
  derselben Reihenfolge, alles unter Fugetsu. Die Verschiebung ändert den eigenen Schaden nicht, nur die Lage zu den
  Gruppenbuffs der anderen.

### Samurai: Kenki-Verklemmung, wenn Zanshin bereit ist und nicht gehen kann

*Gilt (A925):* Mit „Zanshin Ready“ geht der Kenki-Verbrauch weiter, solange danach noch die Kosten von Zanshin bleiben –
Kenki ab Zanshins Kosten plus denen des Verbrauchers (aus dem Aktionsblatt: 50 und 25; `SAM_Reborn.AttackAbility`). Zanshin
bleibt so immer bezahlbar, und die Leiste läuft nie in die Sperre der Kombo. *Im Kampf:* Statt Auto-Attacke kommen
Shinten und die Kombo; ist Zanshin dann möglich, geht es mit den verbliebenen 50 Kenki.
*Grund (seine Meldung vom 19.11.2026: „bei der trainingspuppe macht der samurai nur autoattacke über einen längeren
zeitraum“):* Die Kombo-Schläge sperren sich gegen Überlauf (`SamuraiRotation`, Upstream bd9c156b0): Hakaze, Gyofu, Jinpu,
Shifu, Fuga bis 95 Kenki, Gekko, Kasha, Mangetsu, Oka, Fuko bis 90, Yukikaze bis 85. Spart die Rotation für Zanshin jedes
Kenki, solange „Zanshin Ready“ liegt, und kann Zanshin nicht gehen – kein Ziel, außer Reichweite (8 y) –, steigt Kenki mit
jedem Kombo-Schlag bis 100; dann ist kein GCD mehr zulässig, und ausgegeben wird nichts, bis „Zanshin Ready“ abläuft
(30 s). Gemessen in seinem Mitschnitt vom 19.11.2026 (Living Memory, Build c93ec988b): 28,3 s und 15,9 s ohne GCD, beide
nach Ikishoten; die Leiste (Mitschnittzeile 31) stand ab Jinpu um 20:12:54,9 auf 100 Kenki, bis Senei um 20:13:22,5 sie
auf 75 senkte; „Zanshin Ready“ lag in beiden Strecken ungenutzt (Zanshin ohne Ziel, A923).
*Klasse (alle Basisrotationen, 19.11.2026):* Leistensperren auf GCDs tragen außer dem Samurai der Krieger (Storm's Path bis
80 Beast Gauge), der Dunkelritter (Stalwart Soul bis 80 Blood), der Ninja (Armor Crush nur bei höchstens 3 Kazematoi (er gibt 2, die Leiste fasst 5; sonst verfällt ein Stapel und mit ihm +100 Potenz eines Aeolian Edge)) und der Monk
(Meditation unter 5 Chakra). Bei allen gibt es neben dem gesperrten GCD einen ohne Sperre (Storm's Eye, Unleash, Aeolian
Edge, die Formen); nur beim Samurai trägt jeder Kombo-Schlag eine. Den Rest der Klasse – ein GCD, der nicht gehen kann,
ohne dass eine Alternative kommt – deckt seine Vorgabe zur dynamischen Rotation (TODO).
*Falsifikation:* (1) kein Defekt – widerlegt an Leiste und Spur. (2) Option falsch, Zanshin fehlt dann Kenki – nein: es
bleiben immer seine Kosten. (3) ausgeliefert, nichts ändert sich – Shinten selbst kann nicht gehen (außer Nahkampfreichweite);
dann geht auch die Kombo nicht, die Lage ist eine andere.
*Audit und Code-Review (19.11.2026, sein Auftrag „ebenso für samurai: audit, codereview“, A926):*
- *Kenki-Wege am Code:* Jeder Stand, in dem die Kombo sich sperrt (über 85, 90 oder 95 Kenki), hat einen
  Verbraucher (A925): Zanshin ab 50 (bereit), Shinten oder Kyuten ab 50, Senei oder Guren ab 25 bei laufendem Ikishoten. Keiner
  dieser Wege hängt an einer Sperre, die die Kombo zugleich hält.
- *Pull ohne Countdown (A924):* Der Countdown-Pfad liefert Meikyo Shisui (bis 14 s vor dem Pull) und True North (bis 5 s);
  beide nennen keine Potenz und gehen vor dem ersten GCD. Ein Trank geht dort nicht: `UseBurstMedicine` lehnt außerhalb
  des Kampfes ohne Countdown für jede Rotation ab (A433).
- *Puppenreihe (A923):* Zanshin, Kyuten, Guren und die Flächen-Iaijutsu zählen die Nachbarpuppen als Ziele.
- *Pull-Vorbereitung:* Sie läuft nach dem Zurücksetzen von Zielvorgabe, Sonderende und Heilprüfung, die die Wahl des GCD
  gesetzt haben kann (A926).
- *Geprüft, nicht geändert (Upstream-Zeilen ohne Wirkung im Kampf):* `MeleeMeditationcheck` nennt Tendo Goken doppelt;
  der Meikyo-Zweig prüft `!HasFugetsuAndFuka` ein zweites Mal, nachdem der erste Zweig dafür schon zurückkehrt.
- *Positionals:* Gekko und Kasha wählt die Rotation nach Stellung; die Stellung selbst macht BossMods Bewegungsmodul
  (Konzept 02, „Bewegung in die Seite über BossMods Bewegungsmodul“).


### Barde: Lieder und Burst

**Deckt sich** (26.10.2026, A382) mit The Balance, Bard Basic Guide („Patch Applicable: 7.4", zuletzt geändert
27.12.2025).

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Liedfolge | WM → MB → AP; „~43 seconds" in Wanderer's Minuet und Mage's Ballad, „~34 seconds" in Army's Paeon, Lieder bis 45 s | erstes bis drittes Lied als Einstellung, ab Werk dieselbe Folge; 43/43/34 s als Einstellung | deckt sich. Die Dauer eines Liedes kommt aus seinem Tooltip, aus der erzeugten Tabelle, wo er keine nennt (`BardRotation.SongDuration`, A382) |
| Pitch Perfect | in Wanderer's Minuet bei drei Stapeln, früher nur gegen den Überlauf von Empyreal Arrow; Rest vor dem Liedwechsel ausgeben | bei drei; bei zwei, wenn Empyreal Arrow im nächsten GCD bereit wird und Radiant Finale abkühlt; Rest, wenn das Lied in 3 s endet | deckt sich |
| Iron Jaws | „with 4-7 seconds left" | in den letzten zwei GCDs der DoTs (Erneuerungsfenster ab Werk), dazu am Ende der eigenen Buffs | deckt sich |
| Apex Arrow | „around halfway through Mage's Ballad … by about 21-19s on the timer", früher bei 100 Soul Voice | in Mage's Ballad ab 80 Soul Voice, sobald höchstens 18 s übrig sind; bei 100 sofort außerhalb von Raging Strikes | 1 bis 3 s später als der Guide; die Bedingung `SongEndAfter(22) && SongEndAfter(18)` enthält die 22 nur scheinbar – ein Fenster 22–18 war wohl gemeint. Im Kampf ohne Belang: Der Pfeil fällt im selben Lied und vor demselben Burst; nicht geändert |
| Barrage, Empyreal Arrow, Sidewinder, Heartbreak Shot | Barrage auf Refulgent Arrow im Burst; Empyreal Arrow alle 15 s; Sidewinder etwa in der Mitte von Mage's Ballad; Heartbreak Shot nicht bei drei Ladungen | Barrage unter Raging Strikes; Empyreal Arrow auf Abklingzeit, kurz vor Raging Strikes zurückgehalten; Ladungsregeln der Rotation | deckt sich |

### Schnitter: Enshroud

**Deckt sich** (26.10.2026, A383; Upstreams Umbau d5fb87b69 gegen den Intermediate Guide 13.11.2026, A743; Trank 14.11.2026, A780, A781) mit The Balance, Reaper Basic und Intermediate Guide („Patch Applicable: 7.5"), außer beim Trank: belegt abweichend.

| Punkt | The Balance | RSR (`RPR_Reborn`) | Stand |
|---|---|---|---|
| Enshroud | Basic: „at 50 or more Shroud or if you have the Ideal Host buff", „Avoid Double Enshrouds"; Intermediate: „When Arcane Circle hits 9s left on its cooldown, do two more non-Enshroud GCDs, then use Enshroud" | ab 50 Shroud oder mit Ideal Host, nicht mit Executioner; „Pool Shroud for Arcane Circle" (Upstream d5fb87b69, ab Werk „Invasive"): Shroud wird gespart, solange ein zweiter Enshroud im Burst möglich bleibt, außerhalb des Bursts nur gegen den Überlauf (`AttackAbility`, `OffBurstEnshroud`); Enshroud im Burst bis `EnshroudArcaneCircleWindow` (1 s) vor Arcane Circle | deckt sich mit dem Intermediate Guide (A743: besser als die Basic-Regel) |
| Folge im Enshroud | Void und Cross Reaping viermal im Wechsel; Lemure's Slice nach jedem zweiten; Communio bei einem Lemure-Stapel; Sacrificium einmal | Wechsel nach Enhanced Cross/Void Reaping; Lemure's Slice außerhalb von Arcane Circle erst unter drei Lemure-Stapeln, also nach dem dritten statt dem zweiten Reaping; Communio bei einem Stapel, im Laufen Shadow of Death statt Communio; Sacrificium einmal | deckt sich: beide Lemure's Slice fallen vor Communio, der erste nur einen GCD später; bis dahin liegen höchstens drei Void Shroud |
| Death's Design | Laufzeit halten, bis 60 s stapelbar; keine Sekundenzahl | zentrale DoT-Planung (`ShadowOfDeathPvE`, 30 s, höchstens 60 s); bis 4 s vor Arcane Circle aufgefüllt, wenn es in 27 s endet, damit es den Burst deckt („Refresh Death's Design shortly before Arcane Circle", ab Werk an, Upstreams Zahlen; Intermediate Guide: „enter the first enshroud with ~30s on Death's Design"); „Refresh Death's Design with this many seconds remaining" (10 s) nur mit „Use custom timing to refresh Death's Design", ab Werk aus | deckt sich |
| Gluttony, Arcane Circle, Plentiful Harvest | Gluttony auf Abklingzeit, wenn beide Executioner ausgegeben werden können; Arcane Circle auf Abklingzeit; Plentiful Harvest, sobald verfügbar | Gluttony ohne Perfectio Parata und Immortal Sacrifice; Arcane Circle ab 3,5 s Kampfzeit mit Death's Design am Ziel; Plentiful Harvest nach zwei GCDs | deckt sich |
| Trank im Opener | „Potion (As late as possible without clipping)“ nach Shadow of Death im Opener; „Slice – Potion ends here“; keine eigene Angabe zu 2 Minuten (abgerufen 14.11.2026) | Kein eigener Schalter mehr: Upstreams „Use potion“ und „First Potion timing“ (6462f8a90) sind entfernt (A780), der Schnitter folgt der Tinkturregel aller Jobs (Konzept 03, „Tinktur nur in schwierigen Kämpfen“). In einer nicht abgeschlossenen Inhaltsstufe wartet der erste Trank, bis der letzte Versuch dort den zweiten Burst erreichte; danach wartet er beim Schnitter aufs Zwei-Minuten-Fenster, wo das über den erwarteten Kampf gleich viele Tränke gibt, denn sein Zwei-Minuten-Burst trägt mehr Schaden als der Opener: Opener zu Zwei-Minuten-Fenster 0,82 bis 0,89 (eigener Schaden je Sekunde im besten 30-s-Fenster, je vier beste Kämpfe an AAC Heavyweight 101, 103, 104, Tinktur mit 0 % und 11 % herausgerechnet; A781). The Balance trinkt im Opener; der Unterschied ist die gemessene Schadensverteilung, nicht die Gewohnheit. | Abweichung begründet (A781) |

### Ninja: das Fenster um Kunai's Bane

**Deckt sich, keine Änderung** (26.10.2026, A384) mit The Balance, Ninja Basic Guide („Patch Applicable: 7.05", zuletzt
geändert 11.08.2024; eine Reihenfolge nennt er nicht, nur den Inhalt der Fenster).

| Punkt | The Balance | RSR (`NIN_Reborn`) | Stand |
|---|---|---|---|
| Dokumori und Kunai's Bane | Dokumori eng mit Kunai's Bane | Dokumori im Burst ab 5 s Kampfzeit, Kunai's Bane ab 6 s mit Shadow Walker | deckt sich |
| Ninjutsu vor dem Fenster | eines für Suiton (Shadow Walker), die übrigen für Raiton, Katon oder Doton; drei natürliche je Minute | Suiton, solange Shadow Walker gebraucht wird; Mudra-Ladungen außerhalb des Fensters nur gegen den Überlauf, im Fenster und für Shadow Walker alle | deckt sich |
| Kassatsu, Ten Chi Jin, Tenri Jindo | ein Ninjutsu mehr je Minute (Hyosho Ranryu); Ten Chi Jin und Tenri Jindo im geraden Fenster | Kassatsu nach Suiton; Hyosho Ranryu wartet, solange Kunai's Bane bereit ist oder vor dem Ende von Kassatsu bereit wird, fällt also ins Fenster; Ten Chi Jin in Kunai's Bane ohne Shadow Walker; Tenri Jindo, sobald bereit | deckt sich |
| Bunshin | auf Abklingzeit, nicht für Kunai's Bane halten | ab 5 s Kampfzeit auf Abklingzeit | deckt sich |
| Kunai's Bane auf sterbender Gruppe | – (Daedalus' Feldnotiz: Trick Attack auf Gegnern unter 10 % am Ende des Kampfes vertat die 60 s) | Trick Attack und Kunai's Bane (ab Stufe 92 sein Nachfolger mit denselben 60 s und denselben +10 % für 15 s) tragen Upstreams Schwelle „Time to kill" 10 s, gemessen an der Zeit bis zum Fall der Gruppe (A591, A606); ohne Messung zu Beginn eines Pulls gehen sie ohne sie | eigene Regel (A606) |
| Ninki, Kazematoi | Bhavacakra/Zesho Meppo auf einem oder zwei Zielen, Deathfrog Medium ab drei; Aeolian Edge nur mit Kazematoi | Ausgabe im Fenster, vor Bunshin oder bei vollem Ninki; Wahl zwischen Hellfrog und Bhavacakra aus den Tooltips (A345); Armor Crush nur bei höchstens 3 Kazematoi (er gibt 2, die Leiste fasst 5; sonst verfällt ein Stapel und mit ihm +100 Potenz eines Aeolian Edge), sonst Aeolian Edge | deckt sich |

### Pictomancer: Motive und Starry Muse

**Deckt sich** (26.10.2026, A385) mit The Balance, Pictomancer Basic Guide („Patch Applicable: 7.4", 10.08.2025; er
nennt, was vor dem Zwei-Minuten-Fenster bereitliegen soll, keine Reihenfolge darin).

**Die Opener-Prioritäten enden mit Starry Muse** (`PCT_Reborn.UseOpenerAndPriority`, A462). In den ersten 5 s des
Kampfes gehen Holy in White und die Motive allem anderen vor. Ab Stufe 92 kommt Starry Muse erst danach; darunter
schon nach 2 s (`AttackAbility`), also mitten in diesen 5 s. Die Opener-Prioritäten gelten deshalb nur ohne Starry Muse;
sonst malte RSR dort bei leerer Leinwand ein Motiv – einen GCD ohne Schaden mitten im Burst –, obwohl dieselbe Rotation
unter Starry Muse kein Motiv malt (`DrawMotifs`). *Im Kampf:* in stufensynchronen Inhalten unter Stufe 92 fällt der
erste GCD unter Starry Muse auf Rainbow Drip, Comet in Black, die Hämmer oder die Farbausgabe statt auf ein Motiv; ab
Stufe 92 ändert sich nichts. Upstream hat dieselbe Bedingung in `BeirutaPCT` gesetzt (33cd2a99b), wo die Variante
„0 GCD" Starry Muse auf jeder Stufe in diese 5 s legt; im Fork gab es den Block nur in dieser einen Rotation.

| Punkt | The Balance | RSR (`PCT_Reborn`) | Stand |
|---|---|---|---|
| Starry Muse und Vorbereitung | Striking Muse, Starry Sky Motif und Wing- oder Maw-Muse vor dem Fenster bereit | Starry Muse im Burst nach der Opener-Zeit; Striking Muse hält eine Ladung, solange Starry Muse in 60 s zurückkommt und die Ladungen bis dahin nicht voll stünden (A604); Motive vor Starry Muse gemalt, unter ihr keines | deckt sich |
| Subtractive Palette | ab 50 Palette, Starry Muse gibt einen freien Einsatz | sobald nutzbar und nicht schon aktiv | deckt sich |
| Farbe | höchstens fünf Ladungen White Paint; Holy in White fürs Laufen, Comet in Black stärker | Überlaufschutz bei der eingestellten Grenze (ab Werk 5, die Obergrenze des Spiels) außerhalb von Starry Muse, Comet vor Holy; Holy/Comet im Laufen als Einstellung | deckt sich |
| Living Muses, Mog, Madeen | 1000 Potenz je Muse, drei Ladungen zu 40 s; keine Haltevorgabe | Fanged Muse und Madeen in Starry Muse, sonst auf Ladung | deckt sich |
| Rainbow Drip | mit Swiftcast vor Phasenwechsel oder Tod des Bosses | hart nur vor dem Pull, sonst mit Rainbow Bright aus Starry Muse; Swiftcast darauf als Einstellung – der Pictomancer hat keine Wiederbelebung (Konzept 18) | deckt sich im Zweck |

### Schwarzmagier: Feuer und Eis, Ley Lines

**Deckt sich bis auf Ley Lines (A386), das Laufen und Retrace (A602)**, gegen The Balance, Black Mage Basic Guide
(„Patch Applicable: 7.4", 19.12.2025, abgerufen 26.10. und 06.11.2026; er nennt Regeln, keine Folge im
Zwei-Minuten-Fenster). Geprüft an `BLM_Reborn`, das seit Upstream c79f584a5 (26.11.2026) `BLM_Default` und `BLM_RP`
ersetzt (A983); `RabbsBLM` ist fremd und trägt nur die Regeln der Basis (`BlackMageRotation`).

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Astral Fire | sechs Fire IV für Flare Star, danach Despair und Paradox | Flare Star, sobald bereit; Despair und Paradox nach Mana; auf Stufe 100 der Opener nach Wahl („Standard 5+7" oder „Alternative Flare") | deckt sich im Ergebnis |
| Manafont | am Ende von Astral Fire | nur in Astral Fire, nicht vor einem ausstehenden Flare Star (`NeedManafont`) | deckt sich |
| High Thunder | erneuern, wenn unter 3 s übrig | unter 3 s Restdauer auf einem Ziel, das länger lebt (`NeedsThunderRefreshSoon`), sonst nach der Einstellung der Aktion; die Statusliste führt `HighThunder_3872` | deckt sich |
| Amplifier, Xenoglossy | Amplifier etwa auf Abklingzeit ohne Polyglot-Überlauf; keine Xenoglossy verschenken | Amplifier nur ohne vollen Polyglot; Xenoglossy am Überlauf (vor dem Ende von Enochian oder vor Amplifier) und im Burst (`TryUsePolyglot`) | deckt sich |
| Triplecast, Swiftcast | seit 7.2 „primarily used for movement/weaving“; Blizzard III beim Eintritt ins Eis „ideally in Umbral Ice I“ (nach Transpose), „made instant via Swiftcast or Triplecast“ | Swiftcast vor Transpose am Ende von Astral Fire, damit Blizzard III in Umbral Ice sofort fällt (Einstellung, ab Werk an); Triplecast dafür nur mit eigener Einstellung, ab Werk aus; im Laufen vor einem Zauber mit Wirkzeit erst Triplecast, dann Swiftcast (zwei Einstellungen, ab Werk an) | deckt sich; Triplecast bleibt ab Werk dem Laufen vorbehalten, wie The Balance ihn seit 7.2 vor allem nutzt. `BLM_Reborn` regelt es mit eigenen Einstellungen (`UseSwiftcastForB3`, `UseTriplecastForB3`, `UseTriplecastForMovement`, `UseSwiftcastForMovement`; A983) |
| Ley Lines | „roughly off cooldown at the next available weaving window", die zweite Ladung für ein Fenster, das man durchstehen kann | im Kampf im Stehen, ab Werk an; die zweite Ladung bleibt zurück, außer mit „Use all Ley Lines charges on cooldown", unter Gruppenbuffs, im Burst und in den ersten 15 s; nicht, während ein Gegner einen Flächenangriff wirkt (`ModifyLeyLinesPvE`, für jede Schwarzmagier-Rotation) | deckt sich |
| Laufen | „utilizing polyglot stacks for Xenoglossy for movement/weaving/damage as needed"; Triplecast und Swiftcast vor allem fürs Laufen | im Laufen oder wenn kein Zauber startbar ist (Konzept 03 „C6"): Paradox, Xenoglossy oder Foul, Thunder, Triplecast oder Swiftcast, Firestarter in Astral Fire (`TryMovementFallbackGCD`); Scathe zuletzt und nur mit „Use Scathe as last-resort movement filler" (ab Werk aus) nach anhaltender Bewegung (`SustainedMovementSeconds`); Foul nur, wo es nach den Potenzen der Wirktexte mehr trifft als Xenoglossy (A344) | deckt sich (A602, auf `BLM_Reborn` A983) |
| Retrace | „If you need to move out of your Ley Lines for a longer duration … Retrace … once per Ley Lines duration" | im Kampf, im Stand außerhalb des Kreises, solange er noch einen GCD hält, nicht direkt nach Ley Lines; „Use Retrace when outside Ley Lines", ab Werk an | deckt sich (A602, auf `BLM_Reborn` A983) |

*Laufen im Kampf:* Läuft er ohne Bewegungssperre oder führt ihn BossMods KI, und sind Triplecast und Paradox verbraucht,
fällt Xenoglossy mit 890 Potenz, in einer Gruppe Foul, wo es nach den Potenzen mehr trifft (A344), statt Scathe – 100
Potenz für 800 MP, in Astral Fire die halbe MP eines Fire IV – und statt bis zu drei Polyglot für den Überlauf zu halten
(A602). *Schwäche:* Ein Stapel, der im Laufen fällt, fehlt später im Wechsel ins Eis, wo RSR ihn zum Einweben von
Manafont oder Transpose nutzt; Manafont fällt bei 0 MP ohnehin, der Wechsel kommt mit einem gewirkten Blizzard III.
*Bedrohung:* keine für die Sicherheit – es ändert nur, welcher Schaden fällt. *Überwiegt:* der Gewinn; derselbe Stapel
hätte später nur einen GCD ersetzt, im Laufen ersetzt er einen leeren oder einen Scathe.

*Retrace im Kampf:* Muss er den Kreis verlassen, ist ohne Retrace die Ladung vertan, solange er nicht zurückgeht. Retrace setzt ihn
unter ihn, sobald er außerhalb steht, ohne die Dauer zurückzusetzen; seine Abklingzeit (40 s) ist kürzer als die von Ley
Lines und dient nichts anderem. *Schwäche:* Geht er danach an die alte Stelle zurück, steht er wieder außerhalb; der Kreis
ist dann so verloren wie ohne Retrace. *Überwiegt:* der Gewinn, ein Einsatz kostet nur einen Webplatz.

*Ley Lines im Kampf:* *Stärke:* der Haste-Kreis fällt, wo The Balance ihn setzt, statt nie. *Schwäche:* muss er den Kreis
verlassen, ist die Ladung vertan; das kostet Schaden, keine Sicherheit – RSR hält ihn nicht im Kreis. *Bedrohung:*
Ein Spieler, der Ley Lines selbst setzt, findet die Ladung verbraucht; dann schaltet er die Einstellung ab.
*Überwiegt:* der Gewinn; die Sperre bei einem gewirkten Flächenangriff nimmt den häufigsten Fall weg, in dem der Kreis
sofort verlassen werden muss.

### Monk: Perfect Balance und das Burstfenster

**Das gerade Fenster beginnt nach der Regel von The Balance** (26.10.2026, A412). The Balance (Monk Basic Guide
und Openers, „Patch Applicable: 7.4") baut jedes Burstfenster aus fünf Regeln: Riddle of Fire und Brotherhood auf
Abklingzeit und zusammen, Riddle of Fire spät eingeschoben, Perfect Balance nur nach einer Opo-opo-Waffenfertigkeit,
Formless Fist auf Opo-opo, im ungeraden Fenster ein, im geraden zwei Perfect Balance. Das gerade Fenster beginnt mit
Perfect Balance „after an opo gcd in the 3 to 1 gcd range before RoF". `MNK_Reborn` drückt ihn dort, wenn Riddle of
Fire nach dem laufenden Einschubfenster und spätestens im Einschub vor dem Masterful Blitz abklingt
(`MonkRotation.RiddleOfFireDueWithinPerfectBalance`: Stapel von Perfect Balance aus dem Statusblatt, GCD-Länge,
Einschubgrenze von RSR) und Brotherhood mit diesem Riddle of Fire kommt – schon gedrückt oder bis dahin bereit.
Unterhalb der Stufe von Riddle of Fire geht Perfect Balance nach jeder Opo-opo-Waffenfertigkeit.

- *Ohne die Regel* (Perfect Balance nur, solange Brotherhood binnen 3 s zurückkommt; Brotherhood selbst geht bis zu 3 s
  vor Riddle of Fire hinaus): Fällt die Opo-opo-Waffenfertigkeit danach, bekommt das gerade Fenster seinen ersten
  Perfect Balance erst unter Riddle of Fire, der zweite kommt nach dem Ende von Brotherhood, und eine Ladung läuft über –
  bei 1,97 s GCD in zehn Minuten ein Masterful Blitz weniger.
- *Was es im Kampf ergibt* (`monk_balance_model.py`, ein Boss, 3 bis 15 Minuten, GCD 1,94/1,97/2,00 s, zwei Annahmen
  zum späten Einschub, Leaping Opo mit und ohne Faktor für seinen sicheren kritischen Treffer; Potenzen Job-Guide 7.5):
  Ohne die Regel lief in 44 von 156 Kombinationen mindestens eine halbe Ladung Perfect Balance über, mit ihr
  in keiner; ohne sie lag der Schaden in 100 Kombinationen darunter, bis −0,58 %, höchstens +0,03 % darüber.
- *Opener:* deckt sich mit „Solar Lunar – DK Opener (5s Buffs)" (Openers-Seite, Bild „Dawntrail Patch 7.0"): dieselben
  14 Waffenfertigkeiten, Perfect Balance nach der ersten, Brotherhood und Riddle of Fire nach der dritten, Riddle of Wind
  nach der vierten, der zweite Perfect Balance nach der neunten; nur Wind's Reply und das Opo-opo auf Formless Fist
  tauschen die Plätze, beide unter beiden Buffs. Die Beschreibung der Rotation nennt einen „Lunar Solar Opener"; The
  Balance führt „Solar Lunar" und „Double Lunar", der Code folgt „Solar Lunar". Der Text ist Upstreams und widerspricht
  dem Code nur in der Benennung; nicht geändert.
- *Die Solar-Folge von schwach nach stark (A963).* The Balance ordnet die drei Waffenfertigkeiten einer
  Solar-Folge „from weakest to strongest"; RSR fragt alle drei Formen und nimmt die mit der geringsten Potenz zuerst,
  statt fest Raptor, Coeurl, Opo-opo. Die Potenz liest RSR aus dem Wirktext der Fertigkeit, die die
  Form wählt (`ActionTooltip.TryHitPotency`): mit Fury der Form die „Fury Potency", sonst die Grundpotenz oder die mit
  getroffenem Positional. Der sichere kritische Treffer von Leaping Opo zählt nicht mit, er hängt an Werten des Spielers.
  *Im Modell* (156 Kombinationen): +0,034 % im Mittel, +0,015 % bis +0,083 %, in keinem Fall darunter; mit dem
  kritischen Faktor von Leaping Opo +0,036 %; nach der Grundpotenz allein ohne Fury −0,020 %, 78 darunter – die Fury
  trägt den Gewinn. Grund im Kampf: Die stärkste Fertigkeit fällt zuletzt, tiefer in Riddle of Fire und Brotherhood.
- *Nicht übernommen, mit Grund* (dasselbe Modell, gegen `MNK_Reborn` mit der Solar-Folge): Riddle of Fire spät
  eingeschoben und Perfect Balance vor Riddle of Fire im ungeraden Solar-Fenster (Basic Guide; die Grafik der
  Openers-Seite nimmt im ungeraden Fenster „the first opo within RoF") liegen je und zusammen im Mittel bei −0,003 %,
  12 Kombinationen darunter (bis −0,28 %), keine Mischung über der Solar-Folge allein. Ihr Unterschied zeigt sich nur
  bei GCD 1,97 s und wechselt mit der Kampflänge das Vorzeichen (10 min −0,28 %, 11 min +0,05 %, 13 min +0,12 %): die
  Lage der Fenster zum Kampfende, kein Merkmal im Kampf, an dem eine Regel ansetzen könnte. Unschärfe des Modells:
  kritische Treffer nur als Faktor auf Leaping Opo, der Zeitpunkt des späten Einschubs angenommen, The Forbidden Chakra
  und Auto-Angriffe nicht gerechnet.
- *The Forbidden Chakra:* RSR hält es im letzten GCD, bevor Brotherhood abgeklungen ist, und wirkt es, sobald
  Brotherhood bereit ist – im selben Einschub noch davor. The Balance nennt keine Zurückhaltung. Hielte RSR es bis unter
  Brotherhood, liefe Chakra über, solange Brotherhood auf Riddle of Fire wartet; nicht geändert.

### Vor dem Pull: die Countdown-Aktionen der Schadensausteiler

**Deckt sich** (26.10.2026, A390). Gelesen ist, was `CountDownAction` je Rotation wirkt, gegen die Opener und
Basic Guides von The Balance; nach dem Pull folgt jede Rotation ihren Prioritäten (je Job abgeglichen in „Vergleich mit The Balance"), einen
festen Opener führt keine.

| Job | The Balance | RSR | Stand |
|---|---|---|---|
| Schnitter | Soulsow vor dem Pull, Harpe zum Pull | Soulsow (außerhalb des Kampfs sofort), Harpe um seine Wirkzeit vor dem Pull | deckt sich |
| Ninja | Suiton: Mudras ab −6,0 s, gewirkt bei etwa −0,9 s (Openers-Seite) | Mudras ab 5 s, Suiton im letzten Vorlauf vor dem Pull, Hide, wenn Ten abkühlt | deckt sich; eine Sekunde später begonnen, die Mudras brauchen weniger |
| Tänzer | Standard Step bei −15 s, Schritte, Peloton, Trank bei −1 s, Standard Finish zum Pull (Opener-Bild) | Standard Step ab 15 s, danach die Schritte; der Trank nach der Regel aller Jobs „Opener oder später“ (Konzept 03): Der Tänzer hat den stärkeren Zwei-Minuten-Burst, die Tinktur wartet auf ihn, wo beide Pläne bei der erwarteten Kampflänge gleich viele Tränke bringen | deckt sich bis auf den Trank: weicht ab, wo die Regel ihn warten lässt (gemessene Schadensverteilung, A781) |
| Rotmagier, Schwarzmagier | ein Zauber vorgewirkt: Veraero III bei −5 s (Opener-Bild), Fire III | derselbe Zauber um seine Wirkzeit vor dem Pull | deckt sich |
| Pictomancer | Motive vor dem Kampf, Rainbow Drip vorgewirkt, Striking Muse | Motive außerhalb des Kampfs, Striking Muse und Rainbow Drip um ihre Wirkzeit vor dem Pull | deckt sich |
| Barde | Heartbreak Shot und Stormbite zum Pull, der Trank nach dem zweiten GCD (Opener-Bild „Adjusted Standard Opener") | Trank bei −0,7 s, wenn die Burst-Medizin im Countdown erlaubt ist, außer die Regel aller Jobs „Opener oder später“ (Konzept 03) lässt ihn auf den Zwei-Minuten-Burst warten: Der Barde hat den stärkeren, gewartet wird, wo beide Pläne bei der erwarteten Kampflänge gleich viele Tränke bringen; danach die Prioritäten | Trank rund 5 s früher. Beide Trankfenster (30 s) decken Raging Strikes, Battle Voice und Radiant Finale aus dem Opener ganz; verschoben ist nur, welche fünf Sekunden am Rand darunter liegen. Nicht geändert |
| Samurai, Monk | siehe „Samurai: Meikyo Shisui und Higanbana" und „Monk: Perfect Balance und das Burstfenster"; der Sprung zum Ziel steht in Konzept 03 (A347) | | |

### Schadensausteiler: Ressourcen und Buffs

Geprüft am 26.10.2026 gegen die Basic Guides von The Balance (Stand je Guide: Dragoon 7.5, Viper 7.55, Reaper 7.5,
Samurai 7.4, Monk 7.4, Ninja 7.05, Barde 7.4, Tänzer 7.40, Schwarzmagier 7.4, Rotmagier 7.4, Pictomancer 7.4):
die Regeln gegen das Überlaufen der Ressourcen und für die eigenen Buffs, je an der Stelle im Code, die sie trägt.
Keine Änderung. Die Folge im Burstfenster des Monk steht unter „Monk: Perfect Balance und das Burstfenster". Die
Motive des Pictomancer stehen unter „Pictomancer: Motive und Starry Muse", der Takt des Schwarzmagiers
unter „Schwarzmagier: Feuer und Eis, Ley Lines". Die Meikyo-Folgen des Samurai stehen unter „Samurai:
Meikyo Shisui und Higanbana", die Liedfolge des Barden unter „Barde: Lieder und Burst", die Enshroud-Folge des Reaper
unter „Schnitter: Enshroud", die Mudra-Planung des Ninja unter „Ninja: das Fenster um Kunai's Bane".

| Job | The Balance | RSR | Stand |
|---|---|---|---|
| Ninja | Ninki nie überlaufen lassen; Kazematoi nie überlaufen | Ausgabe bei 100 Ninki; Armor Crush nur bei höchstens 3 Kazematoi | deckt sich |
| Reaper | Soul Slice ohne Überlauf; Gluttony mit beiden Executioner; Arcane Circle auf Abklingzeit | Soul Slice bis 50 Soul, Gluttony ab 50 (`ActionCheck`); Arcane Circle ab 3,5 s Kampfzeit | deckt sich |
| Viper | Vicewinder vor der zweiten Ladung; eine Rattling Coil zurück, vor Serpent's Ire ausgeben | Vicewinder mit allen Ladungen; Uncoiled Fury am Höchststand oder an seiner Einstellung, vor dem Tod des Ziels | deckt sich |
| Samurai | Kenki und Meditation nicht überlaufen | Shoha bei voller Meditation; Kenki-Ausgaben ab 25 bzw. 50 | deckt sich |
| Dragoon | High Jump alle 30 s, Wyrmwind Thrust sobald möglich, Battle Litany auf das Zwei-Minuten-Fenster | auf Abklingzeit; Opener-Abgleich A343 | deckt sich |
| Tänzer | drei Federn für das Zwei-Minuten-Fenster, die vierte ausgeben; Esprit ins Fenster tragen; Standard Step vor Technical Step halten | Fächertanz mit mehr als drei Federn oder unter Devilment; Saber Dance im Burst oder ab 70 Esprit; Standard Step wartet, wenn Technical Step in 5 s kommt | deckt sich |
| Rotmagier | Embolden auf Abklingzeit; Manafication „on cooldown in unknown killtimes, but only when the boss is targetable. Align with Embolden only if you're sure you won't lose a use, or are willing to gamble on the DPS loss of doing so" (abgerufen am 30.10.2026); Prefulgence unter Buffs; Fleche, Contre Sixte, Engagement, Corps-a-corps auf Abklingzeit; Swiftcast für Verthunder, Veraero, Impact oder Verraise | Embolden auf Abklingzeit; Manafication geht, wenn Embolden liegt oder in höchstens 5 s bereit ist (`RDM_Reborn.EmergencyAbility`), und sofort, wenn das Warten darauf vor dem Tod des Ziels einen Einsatz kostet (`CustomRotation.HoldCostsUse`, A464); Prefulgence unter Embolden oder vor dem Ablauf; je eine Ladung Engagement und Corps-a-corps für Embolden; Swiftcast auf Verthunder und Veraero nur mit „Use Swiftcast for damage" (ab Werk aus, A503) | deckt sich: ausgerichtet, außer wo das Warten einen Einsatz kostet („Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet"). Swiftcast weicht ab Werk ab: Er bleibt für Verraise bereit (seine Vorgabe, A503; Rechnung in Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit"); mit dem Schalter wie The Balance |
| Schwarzmagier | Polyglot nicht überlaufen | Xenoglossy bei vollem Polyglot, bevor Enochian endet oder Amplifier zurückkommt | deckt sich |
| Barde, Pictomancer | Bloodletter nicht bei drei Ladungen; Musen nicht überlaufen | Ladungsregeln der Rotationen | deckt sich, nicht vertieft |

**Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet** (`CustomRotation.HoldCostsUse`, A464).
The Balance stellt die Frage beim Rotmagier („Align with Embolden only if you're sure you won't lose a use") und beim
Beschwörer („Will I lose a use of a demi-primal by delaying?"). Die Prüfung gilt für jeden Job: Passen nach dem Warten
weniger Einsätze der Abklingzeit in die Zeit bis zum Tod des Ziels als ohne, kostet das Warten einen. Gelesen wird die
korrigierte Zeit bis zum Tod (Konzept 08) und nur, solange das Ziel der letzte Gegner in Reichweite ist – sonst geht
der Kampf nach ihm weiter. Ohne Messung – ein Boss vor dem ersten Schaden, eine Phase, in der er nicht fällt – wartet
die Abklingzeit auf den Buff.
- *Wo gehalten wird* (Reborn-Rotationen, erhoben am 30.10.2026): Fast alle Halteregeln warten nur, solange der Buff
  bereit, aber noch nicht gedrückt ist (Empyreal Arrow vor Raging Strikes, Flourish vor Technical Step), oder ihre
  Abklingzeit teilt die des Buffs (Lance Charge 60 s zu Battle Litany 120 s, Gnashing Fang 30 s zu No Mercy 60 s);
  dann verschiebt das Warten nichts auf Dauer. Andere halten eine Ressource statt einer Abklingzeit (Ninki, Heat,
  Soul, Shroud, Karten); für sie zählt das Überlaufen, nicht der Einsatz. Eine Abklingzeit, die bei jedem Warten weiter
  wandert, hat nur der Rotmagier: Manafication mit 110 s auf Embolden mit 120 s.
- *Ladungen, die voll stehen* (`CustomRotation.HoldCapsCharges`, A604): Wartet eine Aktion mit mehreren Ladungen, lädt
  sie nicht weiter, sobald alle voll sind; jede Sekunde dort ist verlorene Abklingzeit und schiebt jeden späteren Einsatz
  nach hinten. Sie wartet deshalb nur, solange ihre Ladungen bis zum Ende des Wartens nicht voll stünden; sonst geht
  eine jetzt, und die nächste ist zum Buff wieder da. Lange hält so nur der Pictomancer: Striking Muse (zwei Ladungen zu
  60 s, Merkmal 540, Spielblätter über xivapi, 06.11.2026) bis zu 60 s auf Starry Muse (Scenic Muse 120 s). In langen
  Kämpfen steht die zweite Ladung genau zu Starry Muse voll; kommt Starry Muse später – eine Phase ohne Ziel, der Burst
  aus –, verlor sie bis dahin Abklingzeit. Mit dem Burst aus wirkt RSR Starry Muse nie; Scenic Muse steht dann bereit,
  und das Warten auf sie gilt als endlos: Striking Muse geht, sobald die Ladungen voll
  stünden, statt unbegrenzt zu warten. Der Preis der Regel: Ein Hammer-Kombo fällt dann außerhalb von Starry Muse
  (+5 % der Gruppe); eine Sekunde mit voller Ladung kostet 1/60 eines Kombos, die Ausrichtung bringt 5 % davon – ab drei
  Sekunden überwiegt der Verlust (Rechnung aus diesen Werten). Die übrigen Halteregeln mit Frist betreffen Aktionen mit einer Ladung
  (Lance Charge, Swiftcast) oder eine Ressource (Bhavacakra, Lord of Crowns), erhoben am 06.11.2026. Nicht darin: Meikyo
  Shisui (Samurai, zwei Ladungen zu 55 s), der seit A962 auf Higanbana auf dem Ziel wartet; seine Lage ohne Higanbana
  steht unter „Samurai: Meikyo Shisui und Higanbana“, offen.
- *Im Kampf, Rotmagier:* Ausgerichtet bleibt jede Manafication, bis die letzte vor dem Tod des Bosses ausfiele; die
  geht dann sofort. Modell (A464; Potenzen des Job-Guides, eigenes Embolden +10 %, Kampfdauer 5 bis 15 min gleich
  verteilt): gegenüber dem bloßen Warten +310 Potenz je Kampf bei genauer Zeit bis zum Tod, +135 bis +176 bei 10 bis
  30 % Fehler – bei rund 150 000 Potenz in zehn Minuten 0,1 bis 0,2 %. Stets auf Abklingzeit wären −99: Ohne die
  Buffs der anderen, die nach seiner Spielweise kein tragender Grund sind, gewinnt die Ausrichtung knapp. Eine
  Fehlvorhersage kostet höchstens den Embolden-Anteil eines Einsatzes; die Sicherheit berührt die Regel nicht.

### Churin- und Beiruta-Rotationen: Einstellungstexte gegen ihren Code

Sein Auftrag vom 20.11.2026 („die 104 restlichen texte auch prüfen“), Stand 20.11.2026 (A936). Je Einstellung der 13
fremden Rotationen ihr Text gegen jede Stelle, die sie liest, auch über eine abgeleitete Eigenschaft.
- *Umfang:* 157 von 157 Einstellungen – 53 mit Zahl im Text, 104 ohne (BeirutaAST 17, BeirutaSGE 18, BeirutaSCH 27,
  BeirutaWHM 14, BeirutaPCT 9, BeirutaRDM 8, BeirutaNIN 3, ChurinSMN 9; ChurinMNK, ChurinBRD, ChurinDNC, ChurinMCH
  und ChurinDRK haben keine). Die Einzelwerte ergeben 105, nicht 104; eine der Zahlen ist falsch gezählt.
- *Deckungsgleich:* jede. Beispiele, die genau hinzusehen verlangten: Die Bewegungs-Prognosis des Weisen geht nur, wenn
  noch niemand einen Schild trägt (doppelte Verneinung in `CountMissing`); der Gelehrte wirft übrige Aetherflow-Stapel
  vor dem nächsten Aetherflow ab (`FreshAetherflowSoon`); der Weißmagier heilt im Burst nicht nur fürs Laufen
  (`CanUseMovementHeal`).
- *Befund ohne Vorlage (Richtung des Autors):* Die Kampfvorgabe „AAC Cruiserweight M4 (Savage)“ des ChurinSMN schreibt
  während des Kampfes die gespeicherten Einstellungen `AddCrimsonCyclone` und `SummonOrder` um und setzt sie danach nicht
  zurück; nach dem Kampf gelten die Werte der Vorgabe weiter. Ob das gewollt ist, entscheidet sein Autor.
- *Nach der Änderung des Forks:* „Uses Swiftcast or Acceleration“ (BeirutaRDM) gilt weiter – Acceleration immer, Swiftcast
  ohne Rücklage für die Wiederbelebung (Konzept 11, A936).
