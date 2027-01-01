# 14 · Abhängigkeitsmatrix der Aktionen je Job

**Leitfrage:** Wie hängen die Aktionen eines Jobs voneinander ab, welche wirkt der Baum nie, werden ihre Fenster
genutzt, und deckt sich jede Rotation mit The Balance? Die Regeln, die daraus folgen, stehen an ihrer Ebene: Konzept 01
je Job, 02 je Gruppe, 03 für alle.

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

**Jede Kampfaktion der 21 Kampfjobs, die ein Spieler auslösen kann und die ohne Sonderlage Schaden, Heilung oder
Schutz bringt, hat in den Standardrotationen einen Aufruf.** Eine Ausnahme ist Detonator, siehe Tabelle.
Blaumagier und Beastmaster tragen ihre Einordnung nicht hier: Die Zauber des Blaumagiers, die als „nur gelesen“ erscheinen, stehen in
Listen, aus denen seine Rotation je Lage den stärksten wählt, und werden als Parameter gewirkt (Grenzen); ungenutzt sind bei ihm die
Selbstopfer (Final Sting, Self-destruct), Aetheric Mimicry, das der Spieler vor dem Kampf auf einen anderen richtet, der Schlaf
Acorn Bomb (der nächste Treffer weckt), was Gegner wegstößt (Snort, Laser Eye, Right Round: sie verlassen die Flächen der Gruppe) und Avail, das den
eigenen Schaden auf ein Mitglied lenkt. Der Beastmaster folgt Konzept 21.
Ob ein Aufruf erreicht wird — hinter welcher Einstellung, auf welcher Stufe, in welcher Lage —, sagt
die Matrix nicht (Grenzen). Was maschinell nicht als gewirkt erscheint („ungenutzt" oder „nur
gelesen"), zerfällt in fünf Klassen (die erzeugten Dateien tragen ihr Datum; `--check` hält sie in der CI aktuell):

| Klasse | Aktionen | Warum nicht gewirkt |
|---|---|---|
| Behälter | Gemshine, Precious Brilliance, Astral Flow (SMN) · Play I–III, Minor Arcana (AST) · Serpent's Tail, Twinfang, Twinblood (VPR) · Riposte, Zwerchhau, Redoublement, Moulinet, Reprise (RDM) · Motive und Musen (PCT) · Iaijutsu, Tsubame-gaeshi (SAM) · Masterful Blitz (MNK) · Ninjutsu (NIN) · Continuation (GNB) | Der Knopf wird zu einer anderen Aktion; RSR ruft die Zielaktion, und das Spiel führt die angepasste Id aus (`BaseAction.Use`, `AdjustedID`). Wo eine Regel den Behälter in einer Bedingung liest, steht er als „nur gelesen" |
| Begleiter und Automatik | Akh Morn, Revelation, Exodus, Wyrmwave, Scarlet Flame, Luxwave, Everlasting Flight (SMN) · Embrace, Seraphic Veil (SCH) · Arm Punch, Roller Dash, Pile Bunker, Crowned Collider, Rook Overload (MCH) · Hollow Nozuchi (NIN) | Wirktext: „cannot be assigned to a hotbar"; der Begleiter oder ein Auslöser führt sie aus |
| Limit Breaks | je Job drei | ohne Wirktext im Datensatz; RSR wirkt den Limit Break der vollen Leiste nur ohne anderen Spieler in der Gruppe, über die Stufe, die das Spiel nennt, nicht über die Aktion je Job („Use the Limit Break when no other player is in the party", ab Werk an; Konzept 03, „Limit Break allein“, A628) |
| Hilfsaktionen | Rescue, Leg Graze, Foot Graze, das Ablegen der Tankhaltung (Release …) | Sie bringen ohne Sonderlage weder Schaden noch Heilung noch Schutz: Rescue zieht einen Spieler, das Ablegen der Haltung gibt die Feindseligkeit ab, Leg Graze verlangsamt und Foot Graze bindet einen Gegner (nützlich nur, um sich von ihm abzusetzen). Nicht automatisiert — Schluss aus der Wirkung, kein Beleg für eine Absicht. Sleep und Repose wirkt RSR, um ein gegnerisches Wirken zu stoppen (Konzept 08, „Ein gegnerisches Wirken stoppen“). Dissolve Union gehört nicht dazu: Der Gelehrte löst damit seine Verbindung über der Schwelle seiner Einstellung und von einem Tank unter Living Dead, solange RSR dessen Heilung für den Auslöser zurückhält: Die Feenverbindung heilt fortlaufend und unterliefe die Rückhaltung (A306, A324) |
| **Knopfwechsel gesperrt** | Detonator (MCH) | Wildfire zündet von selbst; Detonator lohnt nur vor dem Tod des Ziels, siehe „Wo eine Aktion einen Status aufhebt" |

Improvised Finish (DNC) sperrt `ImprovisationPvE` ebenso: Es führt Improvisation als `StatusProvide` und verweigert
sich, solange der Knopf gewechselt hat. `DNC_Reborn` ruft Improvised Finish deshalb eigens (Konzept 01, DNC,
„Improvisation schließt sofort ab“).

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

*Regelkanten über Helfer und Ausdruckskörper* (A1806): Ruft eine Rotation einen zentralen Helfer, der genau eine Aktion
wirkt (`UseFeint`, `SustainMitigationDebuff(FeintPvE)`), gilt die Bedingung um den Aufruf als Regel dieser Aktion, wie bei einem
direkten `CanUse`. Ein Member mit Ausdruckskörper (`=>`) hat keine frühere Abfrage: „Regel sperrt vorher“ gilt nur innerhalb
derselben Methode. Bedingungen im Inneren eines Helfers liest die Matrix nicht.

*Kanäle:* Ein Kanal ist, was laut Wirktext mit einer weiteren Aktion oder einer Bewegung endet – auch in der Fassung von
Phantom Flurry (Blaumagier), die nur die eigene zweite Aktion ausnimmt. Je Kanal nennt die Matrix, was RSR tut, bevor es
ihn beendet: die Sperre mit eigener Option (`PldlockCasting`, `AstlockCasting`, `BlulockCasting`) oder die allgemeine Kanalhaltung
(Flamethrower, Apokalypsis, Chelonian Gate; Konzept 03, „Kanäle halten, solange sie nützen“), beide aus dem Code gelesen.
„Keine Aktionssperre“ steht nur, wo RSRs nächste Aktion den Kanal beendet: Improvisation und Meditate.

**Nutzung je Aktion:**
- *direkt*: gewirkt — `CanUse` mit echtem Ausgabeziel (`out act`, `out var act`) oder als die
  auszuführende Aktion zurückgegeben (`return X;`, `act = X`) — in der Standardrotation, in der
  Basisrotation außerhalb der `Modify`-Rümpfe, im zentralen Dispatch, oder über eine
  Stellvertreter-Eigenschaft (`TankStance`, `Raise`).
- *über andere Aktion*: Eine gewirkte Aktion wird laut Wirktext oder Eigenschaft zu ihr, oder eine
  gleichnamige Variante mit anderer Id wird gewirkt (die Mudras des Ninja, `JinPvE_18807`). Nicht, wenn
  die Basisaktion per `StatusProvide` genau den Status ausschließt, den die Zielaktion braucht: Dann
  verweigert sie sich, solange der Knopf gewechselt ist, und die Zielaktion ist *ungenutzt* mit diesem
  Grund. Diese Sperre endet in den letzten `StatusRefreshGcdCount` GCDs des Status und bei
  ausgeschaltetem `ShouldCheckStatus`. Hat die Zielaktion eine eigene Abklinggruppe, verweigert sich die Basisaktion auch dort: Kein Wurf
  geht ungewollt als Zielaktion hinaus (Konzept 03, „Folgeaktion auf demselben Knopf“; für jede Aktion zentral).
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

- **Keine Lernstufen in der Matrix** (die Charakterstufe, ab der eine Aktion verfügbar ist; im Spielblatt `ClassJobLevel`). Ob eine Aktion unter
  Stufensynchronisation fehlt, ist hier nicht erkennbar; im Kampf fragt es die Rotation (`EnoughLevel`), die Matrix
  braucht es für keine Aussage. Die Ausbauketten zeigen nur, dass der Griff auf der Grundaktion liegt (Konzept 05).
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

Vier Schutzaktionen sind Kanäle — „Effect ends upon using another action or moving (including facing a different direction)". Jede weitere
Aktion beendet sie, auch ein Angriff, ebenso jeder Schritt und jede Drehung. Chelonian Gate (Blaumagier) hält RSR nach der allgemeinen Regel (Konzept 03,
„Kanäle halten, solange sie nützen“); die übrigen drei stehen in der Tabelle. RSR wirkt nach jeder Aktion sofort die
nächste; ohne Sperre beendet es seinen eigenen Kanal also mit dem nächsten GCD oder der nächsten Fähigkeit.

| Aktion | Was der Kanal trägt (Wirktext) | Was nach dem Abbruch bleibt | RSR-Sperre (Voreinstellung) |
|---|---|---|---|
| Passage of Arms (Paladin) | Blockrate 100 %, Gruppe im Kegel hinter ihm nimmt 85 % Schaden, 18 s | Arms Up (Status 1176, −15 %) auf jedem Mitglied, das im Kegel stand, 5,0 s ab dem Druck und ab jeder Erneuerung alle 3 s, nach einem Schritt also noch 2 bis 5 s (529 Meldungen in 27 Mitschnitten vom Dezember 2026; das Spielblatt nennt keine Dauer) | `PldlockCasting` (an): hält GCD und Fähigkeiten, solange der angekündigte Treffer aussteht (`DataCenter.AreaHitPending`). `PosPassageOfArms` (an) sperrt Bewegung, nur mit `PoslockCasting` (aus) |
| Collective Unconscious (Astrologe) | Ring 18 s, darin Wheel of Fortune (Regen) fortlaufend | Minderung −10 % für 10 s, als Zusatzeffekt beim Wirken vergeben; sie bleibt nach dem Abbruch (The Balance, Astrologian Skills Overview, gelesen 17.12.2026: „If you use CU and cancel it instantly, you’ll have ten seconds of mitigation“). Der Wirktext trennt es nicht, und die drei Status 847 bis 849 heißen gleich; 849 ist die Minderung („Damage taken is reduced“) | `AstlockCasting` (aus), gebaut wie beim Paladin; Bewegungssperre `PosCollectiveUnconscious` (an), nur mit `PoslockCasting` (aus) |
| Improvisation (Tänzer) | Stapel Rising Rhythm alle 3 s bis 4; Regen 15 s | Regen, 15 s ab dem Druck (gemessen auf dem Tänzer: 26 von 27 früh beendeten Tänzen in 27 Mitschnitten vom Dezember 2026) | keine Aktionssperre, Beginn nur mit Platz für Improvised Finish; Bewegungssperre `PosImprovisation` (an), nur mit `PoslockCasting` (aus) |

Wie RSR die drei im Kampf behandelt, steht beim Job: Konzept 01, PLD,
„Passage of Arms hält bis zum angekündigten Treffer“; AST, „Collective Unconscious ohne Sperre ab Werk“; DNC,
„Improvisation schließt sofort ab“.

**Offensive gegen defensive Aktionen:** Sie schränken einander auf drei Arten ein.
- *Kanal:* Ein Angriff beendet einen Schutzkanal. RSR hält Passage of Arms bis zum Treffer; Collective Unconscious behält seine
  Minderung auch nach dem Abbruch und bleibt deshalb ab Werk ohne Sperre, Improvisation schließt RSR sofort ab (Tabelle oben; allgemein Konzept 03,
  „Kanäle halten, solange sie nützen“).
- *Geteiltes Mittel:* Der Angriff verbraucht, wovon die Abwehr lebt. Aetherflow des Gelehrten (Energy Drain gegen Sacred Soil, Lustrate
  und Indomitability: Energy Drain leert nur, was vor der Rückkehr sonst verfiele), MP des Dunkelritters (Edge of Shadow gegen The
  Blackest Night: eine Rücklage bleibt), die Fee unter Dissipation (30 s ohne ihre Heilung: erst, wenn ihre Heilungen abklingen), Spontaneität
  (Schaden gegen Wiederbelebung: Rücklage für die Wiederbelebung). Alle übrigen Jobs zahlen Abwehr und Angriff aus getrennten Mitteln.
- *Webplatz:* Beide sind Fähigkeiten im selben Fenster. Die Rückhaltung von Abwehr im Burst steht in Konzept 08, „Die Abwehrsperren".

### Wo eine Aktion einen Status aufhebt

| Aktion | hebt auf | Wie RSR damit umgeht |
|---|---|---|
| Shake It Off (Krieger) | Thrill of Battle, Damnation, Bloodwhetting | Vollständig laut offiziellem Job-Guide (27.09.2026): „Dispels Thrill of Battle, Damnation, and Bloodwhetting, increasing damage absorbed by 2% for each effect removed"; der Wirktext im Repository blendet die stufenabhängigen Namen aus („Dispels Thrill of Battle, and increasing damage absorbed"). Auf niedrigerer Stufe Vengeance statt Damnation — so prüft es WrathCombo; Raw Intuition vor Bloodwhetting ist ein Schluss aus den Ausbauketten. Wie RSR die Aufhebung je Weg abwägt: Konzept 09, „Krieger: die übrige Abwehr", Regel 6, und „Abschütteln hebt Glieder auf (K1)“ |
| Tempera Grassa (Pictomancer) | Tempera Coat | Zweck der Aktion; RSR wandelt nur bei angekündigtem Flächentreffer oder in den letzten zwei GCDs von Tempera Coat |
| Meisui (Ninja) | Shadow Walker | Zweck der Aktion. RSR wirkt es nur, während Trick Attack (Kunai's Bane) abkühlt, und dann, wenn (a) Ten Chi Jin bereit ist — dessen Abfolge endet mit Suiton, das Shadow Walker neu gibt (Wirktext) —, (b) Shadow Walker in zwei GCDs endet oder (c) Trick Attack nicht in 19 s bereit ist und Ten Chi Jin abkühlt. Passen seine 50 Ninki nicht mehr in die Leiste, geht zuerst ein Ninki-Angriff |
| Detonator (Machinist) | Wildfire | RSR wirkt ihn nur vor dem Tod des Ziels; sonst zündet Wildfire mit allen Stapeln von selbst. `WildfirePvE` geht nie als Detonator hinaus (Konzept 03, „Folgeaktion auf demselben Knopf“); der Wurf schnitte die übrigen Stapel ab. *Warum vor dem Tod des Ziels:* Stirbt es, solange Wildfire läuft, verfällt die Ladung – gemessen an 34 Mitschnitten vom 01. bis 30.12.2026, alle Maschinisten: 509 Wildfire, 48 Ziele starben unter ihm, keines nahm den Schaden; bei den 461 übrigen steht 422 Mal die Schadenszeile. *Regel:* Detonator geht, sobald das Ziel mindestens eine Ladung trägt und nach der Vorausschau (`GetCorrectedTTK`) vor dem nächsten freien Einschub stirbt: Rest des GCD plus die Sperre der Waffenfertigkeit danach (`DetonatorDue`). Jeder spätere Einschub käme zu spät und verlöre alles (240 Potenz je Ladung, höchstens 1.440); früher nicht, weil jede weitere Waffenfertigkeit eine Ladung bringt. Ohne Vorausschau bleibt es beim Ablauf. *Preis:* Ist sie zu kurz, fehlen die Ladungen der übrigen Waffenfertigkeiten; der Schaden der liegenden kommt dann nur früher. *Ausgeschlossen:* nur die nächste Waffenfertigkeit abzuwarten, ohne deren Sperre – stirbt das Ziel in ihr, ist Wildfire ganz verloren. Kein anderes Werkzeug behandelt den Fall (WrathCombo wirkt Detonator nicht) |

Wie WrathCombo dieselben Aktionen behandelt: Konzept 15,
„Abgleich mit Entscheidungen aus den Konzepten 01 und 09“.

**Nicht nutzbar unter einem Status** (Hammer Motif unter Hammer Time, Fire in Red unter Subtractive
Palette, Ten Chi Jin unter Kassatsu, Plentiful Harvest unter Bloodsown Circle u. a.) sind
Angriffsabfolgen innerhalb eines Jobs. Die eine Sperre, die Abwehr trifft, ist Dissipation: Unter ihr lässt sich keine Fee beschwören (oben, *Geteiltes Mittel*).

### Aufbau, Verlängerung, Erstattung: kein Perpetuum mobile

- **Jede Verlängerung hat eine Obergrenze von 60 s:** Darkside (Dunkelritter), Surging Tempest
  (Krieger), Death's Design (Schnitter). RSR frischt alle drei vor Ablauf auf, Darkside nur über der MP-Rücklage für The Blackest Night.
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
  Inner Chaos, Fell Cleave und Decimate → Infuriate −5 s (die beiden letzten durch das Merkmal Enhanced Infuriate); Enhanced Harpe → Hell's Ingress und Egress −5 s) verbraucht die
  Rotation ohnehin.

### Unvollständige Beschreibungen

Viele Wirktexte lassen einen Wert leer, den eine Eigenschaft oder die Stufe setzt: Potenzen,
Dauern (Reflexion, Addle, Feint, Sheltron, Nascent Flash), Statusnamen (Gluttony: „Grants 2 stacks of
Duration"; Shake It Off: „Dispels Thrill of Battle, and increasing damage absorbed"). Die Matrix zählt sie je Aktion.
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
- *Vom Ablauf bedingt:* Perfectio 3 von 7 im Arcane Circle. Es gibt eines je Arcane Circle: Plentiful Harvest gibt Perfectio Occulta (30 s), und
  erst Communio darunter gibt Perfectio frei. Davor liegen also Plentiful Harvest, Enshroud, vier Reapings und Communio, zusammen rund
  so lang wie die 20 s des Buffs. Bei allen Schnittern der 34 Mitschnitte vom 01. bis 30.12.2026 fiel es in 56 von 344 Fällen noch darunter, im Mittel (Median)
  23,5 s nach Arcane Circle; der Verlust sind 3 % seiner Potenz. Wind's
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

### Statusbedingung und Rückfälle

Wann ein Verbraucher mit Statusbedingung noch geht und wie ein Rückfall vor Ablauf wirkt, steht in Konzept 03,
„Die Statusbedingung: Der Status muss bis zum Losgehen liegen“ und „Rückfälle vor Ablauf“; die Rückfälle je Job in
Konzept 01 beim Job (MCH, SAM, GNB, NIN, SCH, SGE).

### Methode und Werkzeug

Je Job die Verbraucher von Stapeln, Procs und begrenzten Ressourcen im Code nachgeschlagen und gegen Ablauf und
Überschreiben geprüft — ganz gelesen: Maschinist, Krieger, Paladin, Dunkelritter, Revolverklinge; bei den übrigen die
Stellen dieser Verbraucher. Dazu die Generatorliste „Fenster, deren Verbraucher an Bedingungen hängt": Verbraucher mit
eigener Statusbedingung, einem „…Ready" oder einer `Has…`-Statuseigenschaft im `ActionCheck`, deren kein Aufruf ein
schlichtes `if (X.CanUse(out act)) { return true; }` direkt im Methodenrumpf ist, und ob ein Aufruf in seinem `if` oder
einem umschließenden `if` vor Ablauf feuert (`WillStatusEnd` mit dem eigenen Status). Ob der Rückfall-Horizont die
Wirkzeit deckt, prüft die Liste nicht; das steht je Fall bei seinem Job in Konzept 01.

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
  Titan- oder Ifrit-Block, und die nächste Demi kommt nach dem Ende des Status (Konzept 16, „Beschwörer, Weißmagier, Krieger, Maschinist: Regel für Regel“).
- *Sicherheit:* Krieger Primal Rend auf Distanz nur mit den Sprung-Optionen — seine Vorgabe zu Bewegung.
- *Niedrige Stufe:* Straight Shot, Trick Attack.

**Geprüft, ohne Befund** (26.09.2026, A165; Commits 16e60b716 und 2a07817bb):
- *Tanks:* Paladin (Atonement-Kette, Divine Might, Requiescat, Goring Blade, Blade of Honor), Krieger
  (Infuriate überschreibt Nascent Chaos nicht, Beast Gauge läuft nicht über), Dunkelritter (Delirium-Kombo,
  Disesteem vorn), Revolverklinge (Fortsetzungen vorn, Munition ohne Überlauf).
- *Heiler:* Weißmagier (Lilien-Überlauf per Option, Sacred Sight), Gelehrter (Energy Drain leert
  Aetherflow vor dessen Abklingzeit), Astrologe (Karten vor dem nächsten Ziehen).
- *Nahkampf:* Monk (Fire's/Wind's Reply mit Rückfall), Dragoon (Wyrmwind Thrust vor dem Überlauf),
  Schnitter, Viper.
- *Fernkampf und Magie:* Barde, Tänzer, Pictomancer, Rotmagier, Schwarzmagier (Polyglot vor dem Überlauf, beide
  Rotationen), Beschwörer (Konzept 12).

**Bewusst so, mit Grund:** Barde (Konzept 01, BRD, „Soul Voice wartet auf Battle Voice“) und Dunkelritter (Konzept 01,
DRK, „Blut für den Burst“). Beide sparen am letzten Boss nicht für ein Fenster, das er nicht mehr erlebt (Konzept 03,
„K2 – Kampfende: Grundlagen“, *Gesparte Leisten*).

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
  einem Modell gerechnet und so gebaut, dass sie in keinem gerechneten Fall hinter The Balance liegt; Ausnahmen sind der Monk
  und die unter *Bewusst abweichend* und *Unter der Schwelle* genannten. Je Job: Samurai spielt wie The Balance (A962; Konzept 01, SAM, „Meikyo Shisui und Higanbana“); Monk: die
  Solar-Folge liegt in keinem gerechneten Fall darunter, den späten Einschub von Riddle of Fire übernimmt RSR nicht, und
  dort liegt er in einzelnen Fällen dahinter (A963; Konzept 01, MNK, „Perfect Balance und das Burstfenster“); Maschinist
  mit Wildfire ohne Full Metal Field nie darunter (A964; Tabelle unter „Maschinist“); Rotmagier nie darunter (A966;
  Konzept 01, RDM, „Mana vor Embolden“). Ohne Abweichung ist der Unterschied durch die Bauart null; ein Modell gleicher
  Regeln rechnete nichts Neues.
- *Bewusst abweichend, seine Regeln:* Weiser, Phlegma (fremde Buffs kein tragender Grund); Gapcloser als Schaden nur
  hinter Optionen (Paladin, Krieger, A954); Swiftcast für Wiederbelebungen; die Fläche der Tanks ab zwei Gegnern („AoE-Schwellen
  aller Jobs“). Weniger Schaden daraus ist gewollt.
- *Unter der Schwelle:* Astrologe, Lord of Crowns nicht bis Divination gehalten (24 Potenz je zwei Minuten); Automaton Queen außerhalb der
  Zwei-Minuten-Fenster (kein eigener Buff des Maschinisten wirkt auf sie).
- *Im Spiel:* 19 Jobs am Puppenmitschnitt vom 20.11.2026 (A957); was dort vom Guide abwich, ist behoben – Abklinggruppen
  mit einer Ladung, Searing Light bei Abklingzeit, Wildfire nach Full Metal Field, Mana vor Embolden (A957), die Sprünge
  des Dragoon (A961). Weißmagier an 97 eigenen Kämpfen ab
  240 s ohne Tod (Mitschnitte vom 01. bis 24.12.2026, 33.463 s): 2,9 % Leerlauf der GCDs, solange die Gruppe Gegner traf;
  Presence of Mind stand 0,6 %, Assize 2,3 % der Kampfzeit bereit, Dia fehlte 2,3 %. Die vier
  längsten Lücken ohne Dia (37 bis 66 s), einzeln gelesen, sind Phasen ohne angreifbares Ziel oder eine Sonderrolle ohne
  eigene Aktionen. Im Inhalt gemessen sind außerdem 13 eigene Kämpfe ab 150 s ohne Tod (Mitschnitte vom 02. bis
  24.12.2026): Dunkelritter, Maschinist und Beschwörer setzen ihre Aktionen mit 40 bis 120 s Abklingzeit im Takt ein, der
  Schnitter Arcane Circle ebenso. Gluttony stand beim Schnitter je Kampf 31 bis 48 s bereit; es wartet im Burst auf das
  Ende des doppelten Enshroud, wie oben gewollt, oder das Ziel war außer Reichweite. *Ohne Mitschnitt:*
  Astrologe, Blaumagier (TODO „Astrologe und Blaumagier am ersten Mitschnitt gegen The Balance“). Der Beastmaster hat keinen Guide von The
  Balance; sein Maßstab steht in Konzept 21.
- *Gegenthese:* „Gleiche Regeln auf dem Papier, anders im Spiel.“ Trifft zu – genau das fand der Mitschnitt viermal.
  Darum gilt der Beleg je Job erst mit Mitschnitt; für die zwei ohne steht er aus.

### Maschinist

Die Regeln zu Auto Crossbow und Flamethrower stehen in Konzept 01, MCH,
„Auto Crossbow nur, wo es mehr bringt als Blazing Shot“ und
„Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel“.

**Gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Reassemble vor dem Pull, Air Anchor zum Pull; Variante mit dem zweiten Drill nach dem Hypercharge-Fenster | Reassemble ab 4,75 s, Air Anchor bei 0,1 s, danach dieselbe Folge | deckt sich mit der Variante (Modell, A342) |
| Auto Crossbow | „Blazing Shot on 1-5, Auto Crossbow on 6+"; „If 1 target is out of range, Auto Crossbow is a gain on 4+ targets" | Vergleich mit Blazing Shot samt Double Check und Checkmate (Konzept 01, MCH) | deckt sich (A342) |
| Trank im Opener | 2 s vor dem Pull; „much prefer a 2 minute pot if possible" (Patch 7.3, A780) | im Countdown ab 1 s, mit „Use AirAnchor at 1 second remaining on countdown" (ab Werk aus) ab 1,5 s, nur mit Burst an; im Kampf unter Wildfire; über `UseBurstMedicine` mit der Tinkturregel aller Jobs (Konzept 03, „Opener oder später“: beim Maschinisten trennt die Messung die Fenster nicht, also der Opener, der nie weniger Tränke bringt; in einem noch nicht geschafften Kampf wartet er, A780) | Ob 1 s Air Anchor verzögert, hängt an der Animationssperre des Tranks, die keine der Quellen nennt; nicht geändert. Den 2-Minuten-Trank stützt keine Messung (A781) |
| Hypercharge vor einem Werkzeug | nicht, wenn Air Anchor, Drill oder Chain Saw in unter 8 s bereit wird (fünf Überhitzungs-GCDs zu 1,5 s, 7,5 s) | `ToolChargeSoon`: dieselben 8 s; bei Drill erst, wenn beide Ladungen voll würden | deckt sich; Drill hat zwei Ladungen, verloren geht erst eine volle |
| Scattergun | ab 3 Gegnern | AoE-Zahl 3 | deckt sich |
| Scattergun mitten in der Heated-Kombination | – | Auf genau drei Gegnern geht der letzte Schritt einer begonnenen Kombination vor Scattergun, sonst Scattergun | *Regel:* Scattergun bricht die Kombination (Spielblatt: `PreservesCombo` falsch; Drill, Air Anchor, Chain Saw, Auto Crossbow und Blazing Shot halten sie); steigt die Zahl vor dem letzten Schritt auf drei, fiele er weg. Ob er vorgeht, entscheidet die Regel aller Jobs (Konzept 03, „Der letzte Schritt einer begonnenen Kombination“). *Batterie:* Jede Aktion der Automaton Queen verdoppelt sich zwischen 50 und 100 Batterie (Arm Punch 120 auf 240, Roller Dash 240 auf 480, Pile Bunker 340 auf 680, Crowned Collider 390 auf 780), 50 Batterie sind also mindestens 970 Potenz, 10 mindestens 194 (The Balance rechnet 266). *Hitze:* Scattergun bringt 10, ein Kombischritt 5. Eine Überhitzung bringt auf drei Gegnern fünf Blazing Shots zu je 260 und mit ihnen je eine halbe Ladung Double Check und Checkmate (432), zusammen 3.460, und verdrängt drei Scattergun; je Punkt Hitze bleiben rund 29 Potenz, 5 Hitze sind 143. *Ergebnis auf drei Gegnern:* Heated Clean Shot 420 + 194 = 614 gegen 390 + 143 = 533; vor Heated Slug Shot dagegen zwei Schritte mit 934 gegen 780 + 286 = 1.066, dort geht Scattergun sofort. Auf vier Gegnern 614 gegen 520 + 158 = 678. [Schätzung: Potenz der Queen gleich der des Spielers.] Daedalus hält die Flächenreihe nach dem Erreichen 3 s fest (`DamageModule`, c4a788f, gegen Schwanken seiner Zählung im 12-Yalm-Kreis): Das hielte Scattergun auf zwei Gegnern (260) statt der Einzelzielreihe; RSR zählt je Aktion die Ziele in ihrer Gestalt. Nicht übernommen (A593) |
| Gauss Round, Ricochet bei vollen Ladungen | – | Bei voller Ladung geht eine sofort, damit die Abklingzeit läuft | deckt sich; Daedalus übernahm die Regel von RSR („RSR AttackAbility", `ShouldKickstartCharge`) |
| Bioblaster | schlägt Drill ab 3, Air Anchor ab 4, nie Chain Saw/Excavator | Excavator, Chain Saw, dann bis zu seiner AoE-Zahl (3) Air Anchor vor ihm, darüber er vor Air Anchor; Drill danach | *Regel:* die Reihenfolge des Guides, sie folgt aus den Wirktexten. Bioblaster bringt 300 je Ziel (50 und fünf Ticks zu 50), Air Anchor 660 und 20 Batterie (mindestens 388, Zeile „Scattergun mitten in der Heated-Kombination“) = 1.048: Air Anchor geht bei drei Zielen vor (900), Bioblaster ab vier (1.200). Chain Saw und Excavator (660, auf jedem weiteren Ziel 25 % weniger, 20 Batterie) gewinnen bei jeder Zielzahl, Drill (660) verliert ab drei. Bioblaster hat zwei Ladungen; stünde er vor den Werkzeugen, rückten sie bei jeder Ladung einen GCD nach hinten |
| Automaton Queen | 60 im Opener, 90 nach einer Minute, danach 100 direkt nach Air Anchor in jedem Zwei-Minuten-Fenster | dieselben ersten beiden; danach ruft sie der Schutz gegen das Überlaufen der Batterie | weicht ab, ohne Schaden zu kosten: Modell über zehn Minuten (24.10.2026): keine Batterie verloren, die Automaton Queens verlassen nach der zweiten Minute die Zwei-Minuten-Fenster. Ihr Schaden zieht aus keinem eigenen Buff des Maschinisten Nutzen (Wildfire zählt nur seine Waffenfertigkeiten); der Gewinn der Ausrichtung kommt allein aus den Buffs der anderen. Nach seiner Regel ist fremdes Verhalten kein tragender Grund – derselbe Schluss wie für Reassemble (Konzept 17, „Begründung“) |
| Flamethrower | ab 2 Gegnern, wenn die Leiste nicht nutzbar ist; nie vor Hypercharge und den Werkzeugen; keine große Abklingzeit in den 11 s des Kanals | anstelle des Füllers (Konzept 01, MCH, „Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel“) | ab 3 Gegnern: Auf zweien gewinnt er nur mit einer Leiste, die nicht mehr ausgegeben wird, und dann fällt das Rudel in den Kanal hinein; die Länge des Fensters dort unter *Abweichung von The Balance* (A380) |
| Wildfire im Zwei-Minuten-Fenster | „Not drifting Air Anchor, Chainsaw, Barrel Stabilizer, and Wildfire"; bei 2,50 s „Excavator > Full Metal Field > (Hypercharge + Wildfire)", im Opener vor Full Metal Field geweaved (Basic Guide und Openers, Patch 7.3, gelesen 21.11.2026) | Wildfire nur im späten Weave unmittelbar vor Full Metal Field (`nextGCD` ist Full Metal Field) oder, wenn Full Metal Field schon gefallen ist, im Weave danach vor Hypercharge (A957) | Gemessen am 20.11.2026 (2,44 s GCD): Full Metal Field fiel um 18:26:26,9, 0,2 s nachdem Wildfire bereit war; das Spiel nennt eine Aktion in ihrer letzten halben Sekunde schon frei (`IsActionOffCooldown`: „off-cooldown or slidecastable"), Full Metal Field ging, für den Weave davor war kein Platz. Wildfire wartet dann nicht auf das nächste Full Metal Field zwei Minuten später (das ergab Wildfire alle 240 s statt 120 s), sondern geht nach Full Metal Field mit Hypercharge, wie der Guide es für 2,50 s nennt. *Ohne anstehendes Full Metal Field (A964):* Steht kein Full Metal Field an und kommt Barrel Stabilizer nicht innerhalb der Dauer von Wildfire zurück (Wirktext, 10 s), geht Wildfire im späten Weave mit der nächsten Überhitzung, sobald Hypercharge darf (`ToolChargeSoon`), und Hypercharge folgt. Das ist das Raster des Guides („Not drifting … Wildfire“); ein Warten auf das nächste Full Metal Field kostete Zeit (Fall 20.11.2026: nach dem Jobwechsel bereit um 18:23:18, gewartet bis 18:24:26, 68 s). *Rechnung (Wirktext: 240 Potenz je gelandeter Waffenfertigkeit, höchstens 6):* Ein Fenster mit Full Metal Field (es und fünf Blazing Shots) und eines ohne (fünf Blazing Shots und der nächste GCD in den 10 s) tragen beide 6 Stapel, 1.440 Potenz; die Ausrichtung auf Barrel Stabilizer bringt dem eigenen Schaden nichts. Das Warten verschiebt jeden folgenden Wildfire um die Wartezeit und kostet einen Einsatz, wo das Kampfende in diese Spanne fällt; sofort kostet keinen. *Preis:* Die Fenster liegen danach neben Barrel Stabilizer und neben den Buffs der Gruppe – nach seiner Regel kein tragender Grund (fremdes Verhalten, wie bei Automaton Queen) |

### AoE-Schwellen aller Jobs

Erhoben am 24.10.2026 (A344): die Schwellen, die The Balance je Job nennt, gegen die AoE-Zahlen der Aktionen, wo nötig
mit den Potenzen von 7.5 aus dem Job-Guide nachgerechnet. Den Potenzvergleich zur Laufzeit führt Konzept 03,
„C3 · AoE-vs-ST-Verzweigung“, Zeile „Potenzvergleich“.

- *Nach den Wirktexten der Stufe* rechnet RSR die Zahl bei Heilern, Barde, Tänzer, Maschinist, Beschwörer, Rotmagier, Ninja und
  Schnitter (Konzept 03, „C3 · AoE-vs-ST-Verzweigung“, *Die AoE-Zahl folgt den Wirktexten der Stufe*, dort die Tabelle und
  der Abgleich mit The Balance).
- *Deckt sich (3+):* Dragoon, Viper, Samurai, Pictomancer, Black Mage (AoE-Rotation).
  Monk: Konzept 01, „MNK“, „Perfect Balance in der Fläche“.
- *Tanks (2 statt 3):* RSR wirkt die AoE-Kombos von Paladin, Krieger, Dark Knight und Gunbreaker ab 2 Gegnern, The
  Balance nennt für den Schaden 3 (Dark Knight unter Stufe 94: 2). Bleibt: Der zweite Gegner hält sonst nur die
  Feindseligkeit vom Pull, und The Balance selbst rät für Dungeons „In multi-target situations, use AoE so that you can
  keep aggro on all mobs" (Dark Knight Basic Guide). Sicherheit der Gruppe vor Schaden (seine Regel).
  *Preis* je Füller-GCD auf genau zwei Gegnern, Stufe 100, Mittel der Kombination: Krieger 250 statt 360, Dunkelritter 280 statt 387,
  Revolverklinge 260 statt 380, Paladin gleich (340 gegen 337). *Woran sich die Gefahr misst:* Die Feindseligkeit des zweiten Gegners
  braucht nur, wer ihn halten soll. Greifen alle weiteren Gegner im Umkreis einen anderen lebenden Tank an, trägt der Spieler keine
  Haltung oder ist er allein, entscheidet der Schaden der Wirktexte seiner Stufe (`AreaComboPays`; Konzept 02, „Allein und ohne
  Haltung: die Flächen-Combo nach ihrem Schaden“): Dort sicherte die Fläche nichts und kostete rund 30 % der Füller.
- *Black Mage, Foul:* schlägt Xenoglossy ab 2 Gegnern (600 + 450 gegen 890; The Balance: „Foul is now a gain in
  2-target situations over Xenoglossy"). AoE-Zahl 2 (A344), und die Rotation prüft den
  Potenzvergleich dazu, der auf Stufen entscheidet, auf denen Xenoglossy noch gewinnt.
- *Reaper:* Es gilt der Potenzvergleich aus den Wirktexten wie bei jeder Fläche (Konzept 03, „C3 · AoE-vs-ST-Verzweigung“): die Fläche,
  sobald ihre Summe die Einzelaktion erreicht, die sie verdrängt. Auf drei Gegnern, in Klammern je Gegner:

  | Fläche | Summe auf 3 | Einzelaktion | Folge |
  |---|---|---|---|
  | Grim Swathe (140) | 420 | Blood Stalk 340; Unveiled Gibbet/Gallows 440, darunter auf niedriger Stufe 400 | gegen Blood Stalk ab 3; gegen Unveiled mit 440 erst ab 4 |
  | Guillotine (200) | 600 | Gibbet/Gallows 500, mit Enhanced-Buff 560, dazu von der richtigen Seite 620; auf niedriger Stufe höchstens 520 | ab 3; mit Buff und richtiger Seite ab 4 |
  | Executioner's Guillotine (260) | 780 | 700, 760, 820 | ebenso |
  | Grim Reaping (220) | 660 | Void/Cross Reaping 580, mit Buff 640 | ab 3 immer |

  Die Seite zählt nur, wenn der Schnitter dort schon steht oder True North liegt; für die Einzelaktion geht er nirgendwohin.
- *Ninja* (A345): weicht bei Hellfrog Medium, Goka Mekkyaku und Doton von der AoE-Zahl ab, gerechnet mit 7.5; Konzept
  01, NIN, „Flächenwahl nach Potenz“.

### Dragoon und Viper: Opener und Reawaken

Hier der Vorlauf (A343) und die Restzeit der Buffs vor Reawaken; Ressourcen und Buffs stehen unter
„Schadensausteiler: Ressourcen und Buffs“, die Burstfenster im dritten Durchgang unter „Werden die Fenster genutzt?“.

- *Dragoon* (The Balance, Openers, Patch 7.5): kein Vorlauf im Standard-Opener; der Trank nach dem zweiten GCD, mit
  Lance Charge, vor Battle Litany. RSR nimmt ihn, sobald Battle Litany liegt – einen GCD später; der Trank wirkt 30 s
  und deckt das Fenster weiter. In welchem Burst der erste Trank fällt, entscheidet beim Dragoon wie bei Schnitter, Viper, Barde und Tänzer die
  Regel aller Jobs („Tinktur nur in schwierigen Kämpfen“, Konzept 03): Ihr Zwei-Minuten-Burst ist stärker als der Opener.
- *Dragoon, Life Surge im Burst* (A933): nur auf die großen Finisher; Konzept 01, DRG,
  „Life Surge nur auf die großen Finisher“.
- *Viper* (Openers, Patch 7.55): Slither bei −0,5 s – RSR springt in der letzten halben Sekunde, wenn das Ziel außerhalb
  der Nahkampfreichweite steht (Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns", A347); der Trank fällt nach
  dem dritten GCD. RSR nimmt die Tinktur im Kampf mit Burst an ab 5 s vor dem Ende der Abklingzeit von Serpent's Ire
  und, solange Serpent's Ire bereit liegt, also auch im Opener (`WillHaveOneCharge`, A342); in welchen Inhalten,
  entscheidet „Tincture usage" (A500), in welchem Burst die Regel aller Jobs wie beim Dragoon.
- *Viper, Restzeit der Buffs vor Reawaken* (je 10 s, Einstellungen „How long on the status time for Swift/Hunt needs to
  be to allow reawaken use"): Die Folge bis zum Druck auf Ouroboros dauert unter Swiftscaled 8,7 s – Reawaken 2,2 s und
  vier Generationen zu je 2,0 s Wiederholzeit, je um 15 % gekürzt (Job-Guide, abgerufen am 25.10.2026). 10 s decken sie
  mit Puffer, Hunter's Instinct liegt also auf allen Treffern der Folge. Dass ein Buff danach bis zur nächsten
  Erneuerung ausläuft, ist die Abwägung, die die Einstellung dem Spieler lässt (früher Reawaken gegen kurze Lücke); The
  Balance nennt keinen Wert (Basic Guide, abgerufen am 25.10.2026). Nicht geändert.

### Beschwörer

Abgeglichen am 26.10.2026 gegen The Balance, Summoner Basic Guide („Patch Applicable: 7.55", zuletzt geändert am
31.07.2026; die Opener-Seite zeigt die Folge nur als Bild). Die Searing-Light-Regeln selbst stehen in Konzept 12.

Die Regeln zur Rücklage des Aetherflow und zur Gunst stehen in Konzept 01, SMN,
„Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster“ und
„Eine offene Gunst verfällt mit der nächsten Beschwörung“.

**Weitere Punkte, gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Titan zuerst; Ruin III vorab gewirkt | Ruin III im Countdown, Reihenfolge ab Werk Titan, Garuda, Ifrit | deckt sich |
| Searing Light | „on cooldown to align with all other two minute party buffs" | hinter der Solar-Beschwörung; als einziger Beschwörer bei schnellerem GCD bei Abklingzeit, wo andere Mitglieder in diesem Kampf Raidbuffs setzen, sonst in der nächsten Burstphase (A957, A974); Sonderfälle mehrerer Beschwörer | Konzept 12 |
| Energy Drain | früh in der Demi | in jeder großen Beschwörung, sobald der Aetherflow leer ist; unter dem eigenen Searing Light außerhalb einer Demi auf einen sterbenden Boss (Upstream 33cd2a99b, A458); zwischen zwei Demis auf Abklingzeit, wenn die nächste weiter als einen GCD entfernt ist (Konzept 01, SMN, *Energy Drain auch zwischen zwei Demis*) | deckt sich |
| Sunflare, Enkindle (die Demi wirkt Akh Morn, Revelation oder Exodus) | unter Buffs | sofort in der großen Beschwörung, nach Searing Light; kommt er erst in der laufenden Demi zurück, warten sie auf ihn | deckt sich |
| Mountain Buster | jede Gunst sofort einweben | nach Searing Light und Lux Solaris, vor dem Aetherflow | deckt sich |
| Ruin IV | eine je Zyklus, nie in einer Demi; „any time between demi-primal phases (except during the 1-2 melee combo during Ifrit phase)" (abgerufen am 29.10.2026) | außerhalb der Demi am Ende einer Phase (`UseFillers`) und in der Ifrit-Phase, wenn kein Ruby Rite geht – etwa in Bewegung –, nach Crimson Strike (Upstream 33cd2a99b, A458) | deckt sich |
| Ruin III | so selten wie möglich, Demis nicht verzögern | nur als letzter Füller | deckt sich |
| Ifrit | in Nahkampfreichweite, Crimson Cyclone schließt auf | Crimson Cyclone nur bis 3 Yalm (Einstellung), Ifrit im Rückfallblock nur am Ziel, vor der Reihenfolge, solange der Zyklon sofort folgen darf (A499) | weicht ab: Aus einer sicheren Position holt ihn RSR nicht für Schaden (seine Regel) |
| Swiftcast | Wiederbelebung zuerst, Slipstream nur situativ | Wiederbelebung (Einstellung an), alle Rotationsoptionen dafür ab Werk aus, auch Upstreams „Swiftcast for movement uptime" (444388102) | deckt sich mit seiner Regel |
| Lux Solaris | für einen Raidwide halten, vor Ablauf nutzen | eigene Entscheidung (Konzept 01, „Wann Lux Solaris zündet“) | deckt sich |
| Rekindle | immer nutzen | niedrigster Anteil, sonst er selbst; spätestens drei GCDs vor Phasenende | deckt sich |
| Trank | Opener spät eingewebt, danach im Sechs-Minuten-Fenster | in der Burst-Demi, sobald nutzbar und vorhanden, nach „Tincture usage" (ab Werk nur in High-End-Inhalten); nach 300 s Wiederverwendung (Item 44165) ist das nächste eigene Fenster das der sechsten Minute; die Stelle bleibt `GeneralAbility` (A497) | deckt sich |
| Lucid Dreaming | bei rund 70 % MP | Schwelle in MP, ab Werk 6400 von 10000 | weicht ab: Bindung an MP und Höhe sind seine Entscheidung, damit nichts über die volle Leiste läuft (Konzept 18, „Wiederbelebung, Verbrauchsgüter, MP“) |
| Physick | kein Einsatz im Endgame | nur mit „Use Physick above level 30" (ab Werk aus) | deckt sich |

### Weißmagier

Abgeglichen am 26.10.2026 gegen The Balance, White Mage Basic Guide („Patch Applicable: 7.3", zuletzt geändert am
07.08.2025, Opener-Abschnitt am 15.09.2025). Der Guide ist ein Werkzeugüberblick, keine feste Rotation; was er zur
Heilung sagt, prüft RSR an seinen Sicherheitsregeln, nicht am Schaden.

**Weitere Punkte, gegen The Balance geprüft:**

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Opener | Glare III bei −2,3 s, Trank nach dem Pull, Presence of Mind nach dem dritten, Assize nach dem vierten GCD | Glare im Countdown; mit „Use the balance Opener in High-End Duties" Presence of Mind ab dem dritten, Assize ab dem vierten GCD | deckt sich |
| Trank im Opener | nach dem Pull | bei unter 3 s im Countdown, im Kampf unter Presence of Mind, nach „Tincture usage" und der Tinkturregel aller Jobs (Konzept 03, A780, A781) | weicht um rund drei Sekunden ab: Der Trank endet so viel früher; der letzte Glare seines Fensters fällt ohne ihn, bei 2,5 s GCD in einem von fünf Fällen auch der vorletzte (3 s durch 2,5 s). Nicht geändert – die Trankwirkung auf einem, selten zwei GCDs je Trank, Promillebereich; das Fenster der Gruppe ist eine Annahme über sie |
| Dia | dauerhaft, außer das Ziel stirbt in unter 15 s | DoT-Regel nach Zeit bis zum Tod gegen den Füller (`DotEffect`) | deckt sich, genauer: rechnet die Gewinnschwelle statt fester 15 s |
| Glare IV | drei Einsätze unter Presence of Mind | sobald verfügbar | deckt sich |
| Bewegung | Lilien decken „the majority of movement requirements“; Dia vor seiner Zeit nur „for when you are truly out of options“ (Basic Guide 7.3, gelesen 19.11.2026) | ab zwei Lilien eine Lilie vor Dia vor seiner Zeit, eine bleibt (Konzept 01, „WHM“, „Eine Lilie statt einer frühen Dia im Laufen“) | deckt sich (A933) |
| Holy | in Dungeons stark (Betäubung), im Raid ab drei Gegnern | ab 3, bis Stufe 71 ab 2 (A1465), dazu Streckung und Rückhaltungen der Betäubung | deckt sich |
| Afflatus Misery | unter Buffs, wo es geht; keine Blutlilie überlaufen lassen | mit Opener-Option unter dem ersten Raidbuff eines anderen, der Tinktur oder Presence of Mind; Lilien nur bei weniger als drei Blutlilien | deckt sich |
| Angefangene Lilien-Sätze | vor Kampfende abschließen | keine eigene Regel | nicht gebaut: Schaden im Promillebereich, und am Kampfende ist eine Heilung ohne Bedarf keine Sicherheit |
| Assize, Presence of Mind | auf Abklingzeit | auf Abklingzeit, im Opener verzögert | deckt sich |
| Göttlicher Segen | Ladungen nicht überlaufen lassen | gefahrbezogen, an der Ladungsgrenze auf den Angegriffenen (Konzept 08, „Die Stufen“, Zeile „Heiler“) | deckt sich (A376) |
| Wasserschleier | für einen gewöhnlichen Tankbuster nie nötig; für ungeplanten Schaden | gefahrbezogen; nicht für einen gemessenen kleinen Tankbuster (Konzept 09, A373) | deckt sich in der Richtung; für große Treffer gibt RSR ihn weiter, Sicherheit vor Schaden |
| Tetragrammaton, Benediction | nicht für Notfälle zurückhalten | Tetragrammaton im Einzelheilpfad mit allen Ladungen; Benediction unter seiner Schwelle | Benediction weicht ab: seine Einstellung |
| Plenary Indulgence | vor GCD-Flächenheilungen | vor Afflatus Rapture, Medica und Cure III | deckt sich |
| Asylum | in Dungeon-Pulls als Regen auf den Tank | bei Flächenheilbedarf; mit „Use Asylum as soon as a single player heal …" auch für einen Einzelnen, während du läufst (unabhängig von „Use them while moving“, A1564) und keinen Heilzauber wirken kannst, und nur, wo die Gegner stehen bleiben (`DamageAreaSettled`, A1295): Zieht die Gruppe weiter, bliebe die Fläche leer zurück | weicht ab: Im Pull hält RSR Regen auf dem Tank (`TrySustainRegenOnTank`); Asylum bleibt für die Gruppe |
| Lucid Dreaming | bei rund 80 % MP | Schwelle in MP, ab Werk 6400 von 10000 | weicht ab: Bindung an MP und Höhe sind seine Entscheidung, damit nichts über die volle Leiste läuft (Konzept 18, „Wiederbelebung, Verbrauchsgüter, MP“) |
| Thin Air | für MP-teure Heilungen und Wiederbelebung | Einstellungen, ab Werk nur unter MP-Druck | deckt sich |
| Wiederbelebung | mit Swiftcast und Thin Air | Swiftcast bleibt dafür (seine Regel); Thin Air vor der Wiederbelebung | deckt sich |

### Tanks

Abgeglichen am 26.10.2026 gegen die Basic Guides von The Balance: Krieger („Patch Applicable: 7.4", 27.12.2025), Paladin
(7.4, 17.12.2025), Dunkelritter (7.5, 14.08.2026), Revolverklinge (7.4, 17.12.2025). Ihre Abwehr steht in Konzept 09;
hier der Schaden. Die Kernregeln decken sich; ab Werk weichen nur Intervene und Onslaught ab, nach seiner Vorgabe zum
Ansturm (Konzept 02, „Ansturm der Tanks im Kampf“). Die AoE-Schwelle der Tanks bleibt bei 2
(„AoE-Schwellen aller Jobs").

| Job | Punkt | The Balance | RSR | Stand |
|---|---|---|---|---|
| Krieger | Opener | Tomahawk bei −0,7 s, Infuriate eingewebt | Tomahawk bei unter 0,54 s, Infuriate in der ersten Einwebung | deckt sich |
| Krieger | Surging Tempest | bei 7 bis 15 s Rest erneuern, nie über 31 s | Storm's Eye neun GCDs vor dem Ablauf (`StatusRefreshGcdCount`) | deckt sich im Ergebnis: Bei rund 22 s Rest plus 30 s bleibt die Wirkung unter der Obergrenze von 60 s. Inner Release verlängert um weitere 10 s; fällt es in den zwei Sekunden danach, verfallen bis zu 2 s Dauer, kein Schaden |
| Krieger | Beast Gauge | Storm's Path nicht bei 90 bis 100, Infuriate nicht bei 60 bis 100 | Storm's Path bis 80, Infuriate bis 50 (`ActionCheck`) | deckt sich |
| Krieger | Upheaval, Inner Release | auf Abklingzeit | auf Abklingzeit, Inner Release mit Surging Tempest | deckt sich |
| Krieger | Onslaught | drei Ladungen in den geraden, eine in den ungeraden Fenstern | als Schaden nur mit „Use both stacks of Onslaught during burst while standing still“ oder „… when its about to overcap …“, beide ab Werk aus (seine Vorgabe, 20.11.2026, A954); sonst nur zur Bewegung | weicht ab: seine Vorgabe, die Ladungen für den Weg zum nächsten Rudel zu halten |
| Paladin | Fight or Flight | auf Abklingzeit; Imperator direkt danach, vor Confiteor | Fight or Flight mit bereiten Folgen; Imperator und Requiescat in Fight or Flight | deckt sich |
| Paladin | Circle of Scorn, Expiacion | in jedem Fight-or-Flight-Fenster | erst, wenn Fight or Flight und Imperator laufen oder abklingen | deckt sich |
| Paladin | Atonement-Folge | zwischen den Fenstern aufheben, vor dem nächsten Royal Authority ausgeben | in Fight or Flight, vor dem Ablauf oder wenn Rage of Halone bereit ist | deckt sich |
| Paladin | Intervene | zwei Ladungen in Fight or Flight | als Schaden nur mit „Use Intervene for damage in combat“ (ab Werk aus, A954), dann im Stand, mit „Use up both stacks …“ alle Ladungen in Fight or Flight; sonst nur zur Bewegung | weicht ab: seine Vorgabe |
| Dunkelritter | Edge of Shadow | gegen MP-Überlauf, gegen das Auslaufen von Darkside, im Burst | dieselben drei Lagen; im Burst und gegen das Auslaufen nur über der Rücklage für The Blackest Night | deckt sich (A197); bei knappen MP läuft Darkside aus, statt die Rücklage zu verbrauchen – der Text von „Keep at least 3000 MP" (A406) |
| Dunkelritter | Bloodspiller, Shadowbringer | Blut nur im Burst oder gegen Überlauf; beide Ladungen Shadowbringer ins Zwei-Minuten-Fenster | Blut wie The Balance (A197); Shadowbringer eine Ladung an der Grenze, die letzte im Burst | deckt sich: Im 120-s-Takt ist die zweite Ladung genau zum Fenster zurück |
| Revolverklinge | No Mercy | jede Minute, Einwebposition je GCD-Geschwindigkeit | auf Stufe 100 mit liegendem Bloodfest; beide haben 60 s Abklingzeit (Job-Guide 7.5) | deckt sich; spät im GCD, wo dadurch ein GCD mehr unter No Mercy liegt, bei 2,40 bis 2,44 s (Konzept 03, „Der eigene Verstärker spät im GCD“) |
| Revolverklinge | Kartuschen | nicht überlaufen, keine Kombo mit voller Leiste abschließen | Burst Strike vor dem Abschluss bei voller Leiste (`IsAmmoCapped`) | deckt sich |

### Astrologe, Gelehrter, Weiser

Abgeglichen am 26.10.2026 gegen die Basic Guides von The Balance: Astrologe („Patch Applicable: 7.3", 07.08.2025),
Gelehrter (7.4, 27.12.2025), Weiser (7.3, 07.08.2025). Keine Änderung außer der Ladungsregel des Astrologen (Konzept 08,
„Die Stufen“, Zeile „Heiler“, A376).

| Job | Punkt | The Balance | RSR | Stand |
|---|---|---|---|---|
| Astrologe | Divination | auf Abklingzeit, auch in Dungeon-Pulls; Oracle darunter | mit automatischem Burst, auch im Laufen; Oracle, sobald bereit | deckt sich |
| Astrologe | Karten | The Balance und Lord of Crowns aus dem Ziehen der ersten Minute bis Divination halten | The Balance und The Spear halten, solange Divination in 66 s zurückkommt; Lord of Crowns, solange in 45 s, außer das nächste Ziehen steht an | The Balance deckt sich. Lord of Crowns aus dem Ziehen der ersten Minute fällt früher (Divination ist dann noch rund 55 s entfernt): 6 % von 400, also 24 Potenz je zwei Minuten; ihn zu halten, schöbe das nächste Ziehen (55 s) hinter Divination, und jede Karte mit ihm |
| Astrologe | Earthly Star | auf Abklingzeit, bei voller Stärke zünden | auf Abklingzeit (Option „Use Earthly Star as an attack while moving"), Zündung bei Giant Dominance | deckt sich |
| Astrologe | Celestial Intersection | Barriere auf ein Ziel | Abwehr- und Heilpfad, an der Ladungsgrenze auf den Angegriffenen (A376) | deckt sich |
| Gelehrter | Aetherflow, Dissipation | nicht mit Ladungen übrig | Aetherflow nur ohne Ladung (`ActionCheck`); Energy Drain leert sie so viele GCDs vor der Rückkehr, wie Ladungen übrig sind | deckt sich |
| Gelehrter | Ruin II | nur für Bewegung, 25 % schwächer als Broil | nur nach einer Bewegungszeit ohne DoT-Ziel | deckt sich |
| Gelehrter | Heilordnung | frei vor Aetherflow vor GCD | Feenfähigkeiten und Aetherflow-Heilungen vor GCD-Heilungen; GCD-Heilungen nach „Use GCDs to heal" | deckt sich |
| Weiser | Addersgall | großzügig nutzen, nicht überlaufen | Druochole, sobald drei Stapel stehen (A1650), Rhizomata bei höchstens einer | deckt sich |
| Weiser | Kardia, Psyche | Kardia immer auf jemandem; Psyche auf Abklingzeit | beides so | deckt sich |
| Weiser | Phlegma | Ladungen in die Buffs der Gruppe nach der zweiten Minute | eine Ladung vor dem Überlauf oder in Bewegung | weicht ab: Der Weise hat keinen eigenen Gruppenbuff; das Fenster der anderen ist eine Annahme über sie, kein tragender Grund (seine Regel) |
| alle | Swiftcast | für Wiederbelebung aufheben | Swiftcast bleibt für Wiederbelebungen (seine Regel) | deckt sich |

### Alle Jobs: warten auf eine Aktion, die RSR nicht drückt

**Geltende Regel** (`CustomRotation.WaitsFor` und `CustomRotation.Presses`, A1294, A1540): Hält eine Rotation eine Aktion zurück, bis eine andere gefallen ist,
wartet sie nur, solange RSR die andere auch drücken wird. Hat der Spieler sie abgeschaltet, ist sie nicht gelernt, oder
gehört sie zum Burst und „Burst automatically“ ist aus, gilt sie als erledigt. Sonst bliebe die wartende Aktion den ganzen
Kampf ungenutzt, solange der Spieler sie nicht selbst drückt: Mit abgeschaltetem Burst drückte der Barde nie Sidewinder (400 Potenz je Minute), der Dragoon nie Jump
und Dragonfire Dive, und mit einzeln abgeschalteten Aktionen fehlten Blasting Zone, Circle of Scorn, Expiacion,
Senei oder Blast Arrow. Ebenso als erledigt gilt ein Partner, den RSR für eine angekündigte Pause länger als einen GCD zurückhält
(Konzept 03, „K1 – Pausen: Grundlagen“, *Was mitwartet*, A1673).
- *Drückt der Spieler seinen Burst selbst, wartet die andere auf ihn* (A1735): Hat er eine Aktion, die zum Burst gehört und die RSR nicht drückt, in diesem Kampf schon
  gewirkt, setzt er seinen Burst selbst. Bis zu ihrer Wiederkehr hält die abhängige Aktion wie bei eingeschaltetem Schalter, danach so lange, wie er in diesem Kampf beim
  schnellsten Mal von der Bereitschaft bis zum Druck brauchte, mindestens einen GCD. Lässt er sie länger liegen, gilt sie als erledigt, bis er sie wieder drückt. So findet
  der Paladin mit eigenem Fight or Flight Imperator und die Confiteor-Kette bereit, der Ninja Shadow Walker, Dream Within a Dream und Ten Chi Jin für seinen Kunai's Bane. Vor seinem
  ersten Druck im Kampf ist nicht zu erkennen, ob er kommt; bis dahin gilt die Aktion als erledigt.
  *Warum die kürzeste Wartezeit:* Warten lohnt nur kurz. Eine Aktion mit 30 s Wiederholzeit verliert je Sekunde 1/30 Einsatz und gewinnt im Fenster höchstens den Anteil des
  Buffs, bei 25 % also nach 7,5 s nichts mehr. Die letzte oder die mittlere Wartezeit ließe sie nach einer Pause von ihm minutenlang liegen. *Warum nicht „solange es keinen
  Einsatz kostet“ (`HoldCostsUse`):* Diese Frage rechnet bis zum Fall des letzten Gegners; ohne Schätzung antwortet sie immer „kostet nichts“, und die Aktion
  läge den Rest des Kampfs. *Nur für Partner des Bursts:* Eine Heilung wartet nie auf einen Druck von Hand. *Preis:* Drückt er einmal später als beim schnellsten Mal, findet er in diesem Fenster
  die abhängige Aktion verbraucht, wie ohne die Regel.
- *Gilt für:* Barde (Sidewinder auf Battle Voice, Radiant Finale, Raging Strikes; Blast Arrow auf Barrage), Dragoon (Jump
  auf Lance Charge, High Jump auf Geirskogul, Dragonfire Dive auf Battle Litany), Revolverklinge (Danger Zone und Blasting Zone auf No Mercy
  und Bloodfest, Bow Shock auf Sonic Break; dazu der Webplatz vor Gnashing Fang, den Abwehr, Heilung und die übrigen
  Angriffe für No Mercy frei lassen – ohne Burst oder mit abgewähltem No Mercy für nichts, A1673), Paladin (Circle of
  Scorn, Expiacion, Spirits Within auf Fight or Flight und
  Imperator), Samurai (Senei, Guren auf Ikishoten).
- *Dazu* (A1540, alle Kopplungen an die Abklingzeit einer anderen Aktion in den Rotationen des Forks und im Kern durchgesehen):
  - *Alle Jobs mit Wiederbelebung:* Ohne Spontaneität wird hart gewirkt, soweit „Hard-cast raise“ es erlaubt; sonst belebte RSR niemanden.
  - *Tanks:* Der Fernangriff holt den Gegner vom Heiler, auch wenn Herausforderung abgewählt ist.
  - *Weiser:* Druochole auf Taurochole; Kerachole und Panhaima warten nur, solange Taurochole oder Haima wirkt (Konzept 08, *Die Einzelabwehr des
    Weisen*). *Gelehrter:* Seraphism auf Summon Seraph, dieser und
    Dissipation auf Whispering Dawn und Fey Blessing, Deployment Tactics auf Recitation; Recitation geht nicht für eine abgewählte
    Excogitation oder Indomitability. *Astrologe:* die Karten für Schaden und Lord of Crowns auf Divination.
  - *Revolverklinge:* Danger Zone (unter Stufe 90) auf No Mercy: in No Mercy sofort, davor nur, wenn No Mercy noch über
    15 s entfernt ist, unabhängig von Gnashing Fang; No Mercy auf Burst Strike statt auf Gnashing Fang. *Paladin:*
    Atonement auf Fight or Flight.
  - *Ninja:* Dream Within a Dream, Ten Chi Jin und Meisui auf das Fenster von Kunai's Bane, Bhavacakra auf Bunshin. *Schnitter:*
    Enshroud auf Arcane Circle, Blood Stalk auf Gluttony. *Mönch:* Masterful Blitz auf Riddle of Fire (Konzept 01).
  - *Barde:* Barrage auf Empyreal Arrow, Apex Arrow auf Battle Voice; von Battle Voice, Radiant Finale und Raging Strikes fällt jede
    auch ohne die anderen. *Maschinist:* Hypercharge auf Wildfire und auf jedes Werkzeug, Wildfire auf Barrel Stabilizer.
    *Tänzer:* Flourish auf Technical Step.
  - *Rotmagier:* Spontaneität für Schaden auf Embolden. *Pictomancer:* Striking Muse auf Starry Muse. *Schwarzmagier:* die Feuerphase rechnet
    nicht mit einem abgewählten Manafont. *Beschwörer:* die Aetherflow-Ausgaben auf Searing Light; Slipstream beginnt nicht in Bewegung für eine Spontaneität, die nicht kommt.
  - *Blaumagier:* der Burst auf die Mondflöte, die Verstärker auf Dreizack und Matra-Magie; ein abgewählter Zauber zählt nicht ins Fenster.
    *Beastmaster:* Ein Kampfhorn gilt nicht als heilend oder schützend durch eine Dressur oder ein Entfesseln, das abgewählt ist, und eine abgewählte Dressur
    zählt weder zum Schaden eines Begleiters noch hält sie ihn als Heilung. Ein abgewähltes Kampfhorn gilt nicht als bereit: RSR wählt es nicht zum Ruf,
    schickt für seinen Begleiter keinen anderen fort und rechnet ihn nicht in die Belegung der Hörner ein; sonst stünde der Spieler ohne Begleiter da (A1860).
- *Dazu* (A1558, jede Abfrage „nicht gelernt“ in den Rotationen des Forks durchgesehen; wo sie eine Wartezeit aufhob, gilt sie jetzt auch für eine abgewählte Aktion):
  - *Paladin:* Imperator und Requiescat auf Fight or Flight. Kommt es nicht, geht Imperator auf Abklingzeit und mit ihm die Confiteor-Kette; auf ihn warteten
    wiederum Circle of Scorn, Expiacion und Spirits Within, die sonst alle den ganzen Kampf lagen. *Revolverklinge:* No Mercy im Rudel auf Double Down;
    am letzten Boss bleibt keine Kartusche für ein abgewähltes Gnashing Fang liegen. *Dunkelritter:* die Tinktur auf Living Shadow.
  - *Rotmagier:* die letzte Ladung Acceleration ab Stufe 88, Engagement und Corps-a-corps auf Embolden; unter Stufe 88 geht Acceleration auf Abklingzeit, weil sie dort in
    zwei Minuten zweimal zurückkommt und das Warten auf Embolden (120 s) einen Einsatz kostete. *Tänzer:* Devilment auf Technical Step (es geht dann nach dem
    Standard Finish wie unter Stufe 70), die Tinktur auf Devilment statt auf einen Technical Step, der nicht kommt. *Barde:* Barrage auf Raging Strikes.
    *Schnitter:* Gluttony auf Plentiful Harvest; Gluttony, Blood Stalk und Grim Swathe auf freien Platz in der Shroud-Leiste, Arcane Circle auf Enshroud ab 50 Shroud
    (A1840). Ohne Enshroud stand die Leiste nach zehn Gibbet oder Gallows voll, und beides lag den Rest des Kampfs still. Was über 100 verfällt, nutzt
    ohne Enshroud niemandem. Das zusätzliche Shadow of Death vor Arcane Circle und das Blood Stalk bei 40 Shroud davor fallen nur vor einem Arcane Circle, das RSR drückt (A1841).
  - *Gelehrter:* Recitation vor einem Raidwide auf Adloquium. *Blaumagier:* Blutsauger und Prophezeiungsrune auf Klartraum; Pfeife, Kribbeln und Borstigkeit,
    die betäubenden Zauber und der Einstieg in die Rösselsprünge auf den Zauber, den sie vorbereiten.
- *Dazu* (A1858, zweite Leserunde; hier wartete die Rotation auf eine Leiste, einen Status oder einen Stapel, den nur die abgewählte Aktion abbaut oder liefert):
  - *Viper:* Vicewinder und Vicepit lassen über 90 Serpent Offerings Platz für Hunter's Coil und Swiftskin's Coil (je 5). Ohne Reawaken, abgewählt oder mit dem Burst
    ausgeschaltet, stand die Leiste voll, und beide lagen den Rest des Kampfs, samt den Coils und Uncoiled Fury dahinter. *Ninja:* Ohne Armor Crush gab es ab Stufe 54 kein Kazematoi
    und deshalb nie Aeolian Edge, die Kombo brach vor ihrem Abschluss ab; ohne Aeolian Edge sperrten fünf Kazematoi Armor Crush.
  - *Dragoon:* Alle Angriffsfähigkeiten warten auf Power Surge. Kommt es nicht (Disembowel oder Spiral Blow abgewählt, im Rudel Sonic Thrust), gehen sie ohne.
    *Barde:* Battle Voice wartet nur auf die Bisse, die RSR setzt, und das Burstfenster für Tinktur, Radiant Encore und Herzbrecherladungen steht, wenn alle Verstärker laufen, die kommen.
  - *Samurai:* Ohne Tsubame-gaeshi begann nach Midare Setsugekka keine neue Kombo, bis dessen Bereitschaft (30 s) auslief. Ohne Zanshin hielt dessen Bereitschaft Shoha, Kenki und die
    Abwehr zurück. *Rotmagier:* Ohne Verfire oder Verstone fiel unter deren Bereitschaft (30 s) kein Jolt und damit kein Zauber aus dem Stand.
  - *Piktomant:* Ohne Comet in Black blieb Monochrome Tones stehen und sperrte Subtractive Palette den Rest des Kampfs. *Schwarzmagier:* Ohne Flare Star sammelte die Feuerphase sechs
    Astral Soul und hielt in Bewegung alles zurück; jetzt läuft sie wie unter Stufe 100.
  - *Eine volle Leiste schützt nur, was jemand ausgibt* (`CapOnlyWhileSpent`): *Samurai* ohne Shinten (jede Kombo endete über 85 bis 95 Kenki), *Krieger* ohne Fell Cleave und Inner Beast (Storm's Path fiel
    über 80 Beast Gauge aus), *Dunkelritter* ohne Bloodspiller und Quietus (Stalwart Soul), *Schnitter* ohne Enshroud (Gibbet, Gallows, Guillotine über 90 Shroud; auch nach Blood Stalk stand dann ein GCD leer)
    und ohne Blood Stalk und Gluttony (Soul Slice, Soul Scythe, Harvest Moon), *Tänzer* ohne Saber Dance (Tillana über 50 Esprit), *Ninja* ohne Bhavacakra (Dokumori über 60 Ninki; auf den Stufen 66 und 67 ohne Hellfrog Medium, das dort allein die Ninki ausgibt, A1866). Der Überschuss verfällt, die Aktion fällt.
  - *Viper:* Ohne Uncoiled Fury hielten drei Rattling Coils Vicewinder und Vicepit; sie gehen jetzt weiter. *Barde:* Ohne Refulgent Arrow hielt Hawk's Eye (30 s) Burst Shot zurück.
    *Tänzer:* Ohne Fan Dance III hielt dessen Bereitschaft (30 s) Fan Dance und Flourish. *Schnitter:* Ohne Plentiful Harvest hielt Immortal Sacrifice Blood Stalk, ohne Executioner's Gibbet und Gallows deren Bereitschaft Slice.
  - *Geprüft, nichts zu tun:* *Paladin* (Royal Authority geht auch unter Atonement Ready), *Mönch* (das zweite Perfect Balance des Openers kommt ohne Fire's Reply spätestens 20 s nach dem ersten), *Ninja* mit Raiju Ready (fällt mit
    jedem anderen GCD weg), *Maschinist* mit Excavator Ready (der Zweig darunter wirkt Full Metal Field ebenso).
  - *Der Notausgang bei leerem GCD* (Konzept 03, „Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative“) fängt einen Teil davon ab, aber erst nach einem ganzen leeren GCD, und er kennt keine Kombo.
- *Nicht gelernt zählt gleich:* Der Gelehrte wirkt Dissipation auf Stufe 60 bis 79 wieder nach Whispering Dawn und Fey Blessing; vorher
  wartete sie dort auf ein Summon Seraph, das erst mit Stufe 80 kommt. Preis: Die Fee fehlt dann 30 s, deshalb erst,
  wenn ihre Heilungen abklingen, unter Chain Stratagem auch vorher, solange die Gruppe die Fee nicht braucht (Konzept
  01, SCH, „Energy Drain vor Aetherflow und Dissipation“).
- *Warum kein Umbau an der Abklingzeit selbst:* Eine abgewählte Aktion überall als „nicht bereit“ zu melden, träfe alle Stellen auf
  einmal, kehrt aber andere um: Das Fenster des Ninjas läuft laut derselben Abfrage, solange die Aktion abklingt – es stünde dann den ganzen
  Kampf offen. Auch fremde Rotationen lesen sie. Deshalb entscheidet die wartende Stelle.
- *In PvP* gilt dasselbe für die Revolverklinge (A1839): Burst Strike und die Kombo lassen Savage Claw, Wicked Talon und Hypervelocity vor, Gnashing Fang und
  Fated Circle die Fortsetzungen. Ist die Folge abgewählt, geht es ohne sie weiter; sonst stünde die Kombo, bis die Folge verfällt.
- *Welche Buffs der Schalter hält:* jeden Schadensbuff einer Rotation, auch No Mercy, Fight or Flight, Inner Release,
  Berserk und Presence of Mind (A1294), Riddle of Fire, Trick Attack, Kunai's Bane und Raging Strikes auch unter der Stufe der ersten Ballade
  (A1557). Der Text des Schalters bindet: Aus heißt, der Spieler setzt seinen Burst selbst;
  drückt RSR ihn trotzdem, ist er in der Phase verbraucht, für die er ihn aufspart. Der Samurai und der Weise haben keinen
  Buff, der ihren ganzen Schaden in ein Fenster zieht; Ikishoten, Senei und Phlegma gehen auf Abklingzeit.
- *Gilt nicht für* Regeln, die einen Buff für sich verlangen, statt auf ihn zu warten: Dort ist ohne den Buff keine Aktion
  verloren, sie geht später auf anderem Weg (Barrage unter Raging Strikes, die Tinktur im Burst).
- *Was einen gehaltenen Buff nur vorbereitet, geht ohne ihn weiter* (A1557), bis der Spieler ihn in diesem Kampf selbst drückt: Mit ausgeschaltetem Burst oder ohne einen Weg zu Shadow Walker
  (Suiton und Huton abgewählt oder unter Stufe 45) rechnet der Ninja mit keinem Fenster: kein Suiton dafür, keine gesparten Mudra-Ladungen, kein
  wartendes Kassatsu; Assassinate, Dream Within a Dream und Ten Chi Jin gehen auf Abklingzeit. Der Mönch setzt Perfect Balance nach jeder
  Opo-opo-Waffenfertigkeit. Meisui bleibt liegen, solange Kunai's Bane bereitsteht: Es löschte Shadow Walker, das der Spieler für seinen eigenen
  Burst gelegt hat. *Preis:* Das erste Suiton des Kampfs legt er selbst; es liefe sonst alle 20 s ab und kostete jedes Mal ein stärkeres Ninjutsu. Ab seinem ersten eigenen Kunai's Bane
  legt RSR es vor der Wiederkehr.
- *Preis:* Wer den Burst selbst drückt, findet die abhängigen Aktionen in seinem ersten Fenster des Kampfs verbraucht. Das kostet den Anteil des
  Buffs an je einem Einsatz; ohne die Regel fehlt jeder Einsatz.
- *Optionen:* (0) Nullvariante: ab Werk unauffällig, weil Burst und Aktionen an sind; mit eigener Steuerung ein stiller
  Verlust. (A) Eine gemeinsame Frage. (B) Je Stelle eine Bedingung, wie Upstream bei No Mercy und Bloodfest (8153eea2c):
  dieselbe Lage bleibt an jeder anderen Stelle offen. (C) Zu (A) die Unterscheidung am eigenen Druck des Spielers: gewählt, weil (A) allein dem,
  der selbst drückt, jedes Fenster leert.
- *Falsifikation:* *Kein Defekt:* mit Voreinstellungen wahr, für jeden anderen nicht. *Option falsch:* Die Abklingzeit läuft auch an, wenn ein
  anderes Plugin drückt – dann setzt dieses den Burst, und Warten ist ebenso richtig. *Ausgeliefert, und nichts ändert sich:* wer Burst und
  Aktionen an hat, merkt nichts. Prüfgrad: Compile.

### Barde: Lieder und Burst

**Deckt sich** (26.10.2026, A382) mit The Balance, Bard Basic Guide („Patch Applicable: 7.4", zuletzt geändert
27.12.2025).

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Liedfolge | WM → MB → AP; „~43 seconds" in Wanderer's Minuet und Mage's Ballad, „~34 seconds" in Army's Paeon, Lieder bis 45 s | erstes bis drittes Lied als Einstellung, ab Werk dieselbe Folge; 43/43/34 s als Einstellung | deckt sich. Die eingestellte Zeit gilt in jeder Folge, auch von Army's Paeon zu Mage's Ballad (A1295); eine zweite Bedingung „die letzten zwei GCDs des Liedes“ hielte den Paeon dort bis rund 40 s, gegen die Einstellung. Die Dauer eines Liedes kommt aus seinem Tooltip, aus der erzeugten Tabelle, wo er keine nennt (`BardRotation.SongDuration`, A382) |
| Pitch Perfect | in Wanderer's Minuet bei drei Stapeln, früher nur gegen den Überlauf von Empyreal Arrow; Rest vor dem Liedwechsel ausgeben | bei drei; bei zwei, wenn Empyreal Arrow im nächsten GCD bereit wird und Radiant Finale abkühlt; Rest, wenn das Lied in 3 s endet | deckt sich |
| Iron Jaws | „with 4-7 seconds left" | auf dem letzten GCD ohne Tickverlust, dazu am Ende der eigenen Buffs („DoTs des Barden“) | deckt sich im Zweck; der Guide hält zwei GCDs Luft |
| Apex Arrow | „around halfway through Mage's Ballad … by about 21-19s on the timer", früher bei 100 Soul Voice | in Mage's Ballad ab 80 Soul Voice, solange noch mehr als 18 und höchstens 22 s übrig sind (`SongEndAfter(22) && !SongEndAfter(18)`, Upstream c79f584a5, 26.11.2026); bei 100, sobald Battle Voice liegt oder nicht binnen 25 s kommt (Konzept 01, BRD, „Soul Voice wartet auf Battle Voice“) | deckt sich in Mage's Ballad: das Fenster des Guides, um 1 s weiter; das Halten bei 100 geht darüber hinaus (rund 160 Potenz je Burst) |
| Barrage, Empyreal Arrow, Sidewinder, Heartbreak Shot | Barrage auf Refulgent Arrow im Burst; Empyreal Arrow alle 15 s; Sidewinder etwa in der Mitte von Mage's Ballad; Heartbreak Shot nicht bei drei Ladungen | Barrage unter Raging Strikes; Empyreal Arrow auf Abklingzeit, ohne Warten auf Raging Strikes (Konzept 01, „Empyreal Arrow auf Abklingzeit“); Ladungsregeln der Rotation | deckt sich |

**DoTs des Barden** (A1294). Stormbite (100 und 25 je Tick), Caustic Bite (150 und 20), Windbite (60 und 20) und
Venomous Bite (100 und 15) laufen 45 s; Iron Jaws trifft mit 100 und erneuert beide (xivapi, 23.12.2026). Sie fallen
nur, wenn das Ziel lange genug lebt, um mehr zu bringen als der verdrängte Burst Shot (220; Heavy Shot 160): Stormbite ab
fünf Ticks, Caustic Bite ab vier, also ab 12 bis 15 s Restleben. Der Planer rechnet das wie bei den Heilern
(„Kein DoT auf Gegner, die bald sterben“, Konzept 03). Die 35 % auf Hawk's Eye tragen beide Seiten und kürzen sich.
- *Ohne Potenz und Restzeit* an den fünf Aktionen legte der Barde beide DoTs auf einen Gegner, der in 5 s fällt: zusammen 295 statt 440 Potenz.
- *Vor dem Flächenangriff* gelten dieselben Mittel gegen die Summe der Fläche, die sie verdrängen (Ladonsbite 140 je Ziel; es geht schon
  ab zwei Gegnern). Nötiges Restleben des Ziels, Stufe 100:

  | Ziele | verdrängt | Stormbite (100 + 25 je Tick) | Caustic Bite (150 + 20) | Iron Jaws (100 + 45, wenn beide liegen) |
  |---|---|---|---|---|
  | 2 | 280 | 24 s | 21 s | 15 s |
  | 3 | 420 | 39 s | 42 s | 24 s |
  | 4 | 560 | nie | nie | 33 s |
  | 5 | 700 | nie | nie | 42 s |

  Auf einem Boss mit einem Begleiter, der über Minuten lebt, bringt Iron Jaws alle 45 s 775 statt 280 Potenz; im Rudel, dessen Gegner in 20 s
  fallen, bleibt es bei der Fläche. Der Planer rechnet alle drei mit der verdrängten Potenz als Maß, ohne eigene Zahl (`DotPlanner.BeatsArea`). Dasselbe gilt für
  Iron Jaws am Ende der eigenen Buffs: Dort zählt nur, was es über die laufenden DoTs hinaus bringt.
- *Fällt Iron Jaws einen GCD zu spät aus,* kosten Stormbite und Caustic Bite neu 70 Potenz mehr als Iron Jaws und ein Burst
  Shot; eine eigene Reserve wie im Guide trägt das nicht.

### Schnitter: Enshroud

**Deckt sich** (26.10.2026, A383; Upstreams Umbau d5fb87b69 gegen den Intermediate Guide 13.11.2026, A743; Trank
14.11.2026, A780, A781) mit The Balance, Reaper Basic und Intermediate Guide („Patch Applicable: 7.5"), außer beim
Trank: belegt abweichend.

| Punkt | The Balance | RSR (`RPR_Reborn`) | Stand |
|---|---|---|---|
| Enshroud | Basic: „at 50 or more Shroud or if you have the Ideal Host buff", „Avoid Double Enshrouds"; Intermediate: „When Arcane Circle hits 9s left on its cooldown, do two more non-Enshroud GCDs, then use Enshroud" | ab 50 Shroud oder mit Ideal Host, nicht mit Executioner; „Pool Shroud for Arcane Circle" (Upstream d5fb87b69, ab Werk „Invasive"): Shroud wird gespart, solange ein zweiter Enshroud im Burst möglich bleibt, außerhalb des Bursts nur gegen den Überlauf (`AttackAbility`, `OffBurstEnshroud`); Enshroud im Burst bis `EnshroudArcaneCircleWindow` (1 s) vor Arcane Circle; am letzten Boss sofort, wenn Arcane Circle erst nach seinem Tod zurückkommt (Konzept 03, „K2 – Kampfende: Grundlagen“) | deckt sich mit dem Intermediate Guide (A743: besser als die Basic-Regel) |
| Folge im Enshroud | Void und Cross Reaping viermal im Wechsel; Lemure's Slice nach jedem zweiten; Communio bei einem Lemure-Stapel; Sacrificium einmal | Wechsel nach Enhanced Cross/Void Reaping; Lemure's Slice außerhalb von Arcane Circle erst unter drei Lemure-Stapeln, also nach dem dritten statt dem zweiten Reaping; Communio bei einem Stapel, im Laufen Shadow of Death statt Communio; Sacrificium einmal | deckt sich: beide Lemure's Slice fallen vor Communio, der erste nur einen GCD später; bis dahin liegen höchstens drei Void Shroud |
| Death's Design | Laufzeit halten, bis 60 s stapelbar; keine Sekundenzahl | zentrale DoT-Planung (`ShadowOfDeathPvE`, 30 s, höchstens 60 s); bis 4 s vor Arcane Circle aufgefüllt, wenn es in 27 s endet, damit es den Burst deckt („Refresh Death's Design shortly before Arcane Circle", ab Werk an, Upstreams Zahlen; Intermediate Guide: „enter the first enshroud with ~30s on Death's Design"); „Refresh Death's Design with this many seconds remaining" (10 s) nur mit „Use custom timing to refresh Death's Design", ab Werk aus | deckt sich |
| Gluttony, Arcane Circle, Plentiful Harvest | Gluttony auf Abklingzeit, wenn beide Executioner ausgegeben werden können; Arcane Circle auf Abklingzeit; Plentiful Harvest, sobald verfügbar | Gluttony ohne Perfectio Parata und Immortal Sacrifice; Arcane Circle ab 3,5 s Kampfzeit mit Death's Design am Ziel; Plentiful Harvest nach zwei GCDs | deckt sich |
| Trank im Opener | „Potion (As late as possible without clipping)“ nach Shadow of Death im Opener; „Slice – Potion ends here“; keine eigene Angabe zu 2 Minuten (abgerufen 14.11.2026) | Kein eigener Schalter mehr: Upstreams „Use potion“ und „First Potion timing“ (6462f8a90) sind entfernt (A780), der Schnitter folgt der Tinkturregel aller Jobs (Konzept 03, „Tinktur nur in schwierigen Kämpfen“). In einer nicht abgeschlossenen Inhaltsstufe wartet der erste Trank, bis der letzte Versuch dort den zweiten Burst erreichte; danach wartet er beim Schnitter aufs Zwei-Minuten-Fenster, wo das über den erwarteten Kampf gleich viele Tränke gibt, denn sein Zwei-Minuten-Burst trägt mehr Schaden als der Opener: Opener zu Zwei-Minuten-Fenster 0,82 bis 0,89 (eigener Schaden je Sekunde im besten 30-s-Fenster, je vier beste Kämpfe an AAC Heavyweight 101, 103, 104, Tinktur mit 0 % und 11 % herausgerechnet; A781). The Balance trinkt im Opener; der Unterschied ist die gemessene Schadensverteilung, nicht die Gewohnheit. | Abweichung begründet (A781) |

### Ninja: das Fenster um Kunai's Bane

**Deckt sich** (26.10.2026, A384) mit The Balance, Ninja Basic Guide („Patch Applicable: 7.05", zuletzt geändert
11.08.2024; eine Reihenfolge nennt er nicht, nur den Inhalt der Fenster). Eine eigene Regel trägt nur Trick Attack und
Kunai's Bane auf einer sterbenden Gruppe (A606).

| Punkt | The Balance | RSR (`NIN_Reborn`) | Stand |
|---|---|---|---|
| Dokumori und Kunai's Bane | Dokumori eng mit Kunai's Bane | Dokumori im Burst ab 5 s Kampfzeit, Kunai's Bane ab 6 s mit Shadow Walker | deckt sich |
| Ninjutsu vor dem Fenster | eines für Suiton (Shadow Walker), die übrigen für Raiton, Katon oder Doton; drei natürliche je Minute | Suiton, solange Shadow Walker gebraucht wird; Mudra-Ladungen außerhalb des Fensters nur gegen den Überlauf, im Fenster und für Shadow Walker alle | deckt sich |
| Kassatsu, Ten Chi Jin, Tenri Jindo | ein Ninjutsu mehr je Minute (Hyosho Ranryu); Ten Chi Jin und Tenri Jindo im geraden Fenster | Kassatsu nach Suiton; liegt es ohne Shadow Walker, geht Hyosho Ranryu vor Suiton (Konzept 01, NIN, „Flächenwahl nach Potenz“); sonst wartet Hyosho Ranryu, solange Kunai's Bane bereit ist oder vor dem Ende von Kassatsu bereit wird, fällt also ins Fenster; Ten Chi Jin in Kunai's Bane ohne Shadow Walker; Tenri Jindo, sobald bereit | deckt sich |
| Bunshin | auf Abklingzeit, nicht für Kunai's Bane halten | ab 5 s Kampfzeit auf Abklingzeit | deckt sich |
| Kunai's Bane auf sterbender Gruppe | – (Daedalus' Feldnotiz: Trick Attack auf Gegnern unter 10 % am Ende des Kampfes vertat die 60 s) | Mug, Dokumori, Trick Attack und Kunai's Bane (ab Stufe 92 sein Nachfolger mit denselben 60 s und denselben +10 % für 15 s) tragen die Schwelle „Time to kill" 10 s, gemessen an der Zeit bis zum Fall der Gruppe und des Ziels (Konzept 03, „Das Ende der Gruppe“, A1292); ohne Messung zu Beginn eines Pulls gehen sie ohne sie. Hält sie Kunai's Bane zurück, fallen auch Suiton für Shadow Walker und Kassatsu nicht: Shadow Walker (20 s) verfiele vor dem nächsten Rudel, und Kassatsu (60 s) ginge ohne das Fenster | eigene Regel (A606, A1292) |
| Ninki, Kazematoi | Bhavacakra/Zesho Meppo auf einem oder zwei Zielen, Deathfrog Medium ab drei; Aeolian Edge nur mit Kazematoi | Ausgabe im Fenster, vor Bunshin oder vor dem Überlauf durch GCD oder Meisui; Wahl zwischen Hellfrog und Bhavacakra aus den Tooltips (A345); Armor Crush nur bei höchstens 3 Kazematoi, sonst Aeolian Edge (Konzept 01, NIN, „Armor Crush nur bei höchstens 3 Kazematoi“) | deckt sich |

### Pictomancer: Motive und Starry Muse

**Deckt sich** (26.10.2026, A385) mit The Balance, Pictomancer Basic Guide („Patch Applicable: 7.4", 10.08.2025; er
nennt, was vor dem Zwei-Minuten-Fenster bereitliegen soll, keine Reihenfolge darin).

Die Regel zum Opener steht in Konzept 01, PCT, „Die Opener-Prioritäten enden mit Starry Muse“.

| Punkt | The Balance | RSR (`PCT_Reborn`) | Stand |
|---|---|---|---|
| Starry Muse und Vorbereitung | Striking Muse, Starry Sky Motif und Wing- oder Maw-Muse vor dem Fenster bereit | Starry Muse im Burst nach der Opener-Zeit; Striking Muse hält eine Ladung, solange Starry Muse in 60 s zurückkommt und die Ladungen bis dahin nicht voll stünden (A604); Motive vor Starry Muse gemalt, unter ihr keines | deckt sich |
| Subtractive Palette | ab 50 Palette, Starry Muse gibt einen freien Einsatz | sobald nutzbar und nicht schon aktiv | deckt sich |
| Farbe | höchstens fünf Ladungen White Paint; Holy in White fürs Laufen, Comet in Black stärker | Überlaufschutz bei der eingestellten Grenze (ab Werk 5, die Obergrenze des Spiels) außerhalb von Starry Muse, Comet vor Holy; Holy/Comet im Laufen als Einstellung | deckt sich |
| Living Muses, Mog, Madeen | Musen und Porträts für das Fenster von Starry Muse vorbereiten; ein Porträt nicht überschreiben | das Porträt und die letzte Ladung der Musen warten in den letzten 30 s auf Starry Muse, ein Porträt geht vor der Muse, die das nächste malt (Konzept 01, PCT, „Porträt und letzte Muse warten auf Starry Muse“) | deckt sich |
| Rainbow Drip | mit Swiftcast vor Phasenwechsel oder Tod des Bosses | hart nur vor dem Pull, sonst mit Rainbow Bright aus Starry Muse; Swiftcast darauf als Einstellung – der Pictomancer hat keine Wiederbelebung (Konzept 18, „Rotationseinstellungen“) | deckt sich im Zweck |

### Schwarzmagier: Feuer und Eis, Ley Lines

**Deckt sich, seit Ley Lines (A386), das Laufen und Retrace (A602) angepasst sind**, gegen The Balance, Black Mage Basic
Guide („Patch Applicable: 7.4", 19.12.2025, abgerufen 26.10. und 06.11.2026; er nennt Regeln, keine Folge im
Zwei-Minuten-Fenster). Geprüft an `BLM_Reborn`, das seit Upstream c79f584a5 (26.11.2026) `BLM_Default` und `BLM_RP`
ersetzt (A983); `RabbsBLM` ist fremd und trägt nur die Regeln der Basis (`BlackMageRotation`).

| Punkt | The Balance | RSR | Stand |
|---|---|---|---|
| Astral Fire | sechs Fire IV für Flare Star, danach Despair und Paradox | Flare Star, sobald bereit; Despair und Paradox nach Mana; auf Stufe 100 der Opener nach Wahl („Standard 5+7" oder „Alternative Flare") | deckt sich im Ergebnis |
| Manafont | am Ende von Astral Fire | nur in Astral Fire, nicht vor einem ausstehenden Flare Star (`NeedManafont`) | deckt sich |
| High Thunder | erneuern, wenn unter 3 s übrig | unter 3 s Restdauer auf einem Ziel, das länger lebt (`NeedsThunderRefreshSoon`), sonst auf dem letzten GCD ohne Tickverlust („Blitz: welches Ziel, wann, und wann nicht mehr“) | deckt sich |
| Amplifier, Xenoglossy | Amplifier etwa auf Abklingzeit ohne Polyglot-Überlauf; keine Xenoglossy verschenken | Amplifier nur ohne vollen Polyglot; Xenoglossy am Überlauf (vor dem Ende von Enochian oder vor Amplifier) und im Burst (`TryUsePolyglot`) | deckt sich |
| Triplecast, Swiftcast | seit 7.2 „primarily used for movement/weaving“; Blizzard III beim Eintritt ins Eis „ideally in Umbral Ice I“ (nach Transpose), „made instant via Swiftcast or Triplecast“ | Swiftcast vor Transpose am Ende von Astral Fire, damit Blizzard III in Umbral Ice sofort fällt (Einstellung, ab Werk an); Triplecast dafür nur mit eigener Einstellung, ab Werk aus; im Laufen vor einem Zauber mit Wirkzeit erst Triplecast, dann Swiftcast (zwei Einstellungen, ab Werk an) | deckt sich; Triplecast bleibt ab Werk dem Laufen vorbehalten, wie The Balance ihn seit 7.2 vor allem nutzt. `BLM_Reborn` regelt es mit eigenen Einstellungen (`UseSwiftcastForB3`, `UseTriplecastForB3`, `UseTriplecastForMovement`, `UseSwiftcastForMovement`; A983) |
| Ley Lines | „roughly off cooldown at the next available weaving window", die zweite Ladung für ein Fenster, das man durchstehen kann | im Kampf im Stehen, ab Werk an; die zweite Ladung bleibt zurück, außer mit „Use all Ley Lines charges on cooldown", unter einem Raidbuff eines anderen, wenn niemand einen bringt, und in den ersten 15 s (Konzept 01, BLM); nicht, während ein Gegner einen Flächenangriff wirkt (`ModifyLeyLinesPvE`, für jede Schwarzmagier-Rotation) | deckt sich |
| Laufen | „utilizing polyglot stacks for Xenoglossy for movement/weaving/damage as needed"; Triplecast und Swiftcast vor allem fürs Laufen | im Laufen oder wenn kein Zauber startbar ist (Konzept 03, „C6 · Zaubernde, wenn kein Zauber startbar ist“): Paradox, Xenoglossy oder Foul, Thunder, Triplecast oder Swiftcast, Firestarter in Astral Fire (`TryMovementFallbackGCD`); Scathe zuletzt und nur mit „Use Scathe as last-resort movement filler" (ab Werk aus) nach anhaltender Bewegung (`SustainedMovementSeconds`); Foul nur, wo es nach den Potenzen der Wirktexte mehr trifft als Xenoglossy (A344) | deckt sich (A602, auf `BLM_Reborn` A983) |
| Retrace | „If you need to move out of your Ley Lines for a longer duration … Retrace … once per Ley Lines duration" | im Kampf, im Stand seit einem GCD außerhalb des Kreises, solange er noch einen GCD hält, nicht direkt nach Ley Lines; „Use Retrace when outside Ley Lines", ab Werk an | deckt sich (A602, auf `BLM_Reborn` A983) |

**Blitz: welches Ziel, wann, und wann nicht mehr** (A1294). Es liegt je Ziel und Spieler nur ein Blitz-DoT (Wirktext jeder
Stufe, xivapi, 23.12.2026); jeder der sechs Zauber sieht deshalb die ganze Familie als seinen Status, sonst legte sich ein
frischer Flächenblitz über einen Einzelblitz mit langer Restzeit.
- *Ziel:* wie jeder DoT („Wahl des DoT-Ziels“, Konzept 03): erst der Gegner mit den meisten LP ohne ihn, dann nach Ablauf.
  Zwei Gegner, die weit auseinander stehen, tragen ihn damit beide; nach der Zielart allein bekäme ihn immer derselbe, und
  der zweite nie.
- *Zeitpunkt:* der letzte GCD, der keinen Tick verliert (`DotPlanner`).
- *Lohnt es noch?* Der Einzelblitz verdrängt einen GCD der Feuer-und-Eis-Linie. Deren Mittel – sechs Fire IV mit dem
  Bonus von Astral Fire III (+80 %, Merkmal Aspect Mastery III), Fire III und Blizzard III mit je 30 % Abzug, Blizzard IV,
  zusammen neun GCDs – sind 438 Potenz (`SpellLineMean`, aus den Wirktexten gelesen; unter Fire IV die Potenz von Fire mit
  dem Bonus). High Thunder bringt 150 und 60 je Tick und lohnt damit ab fünf Ticks, also ab 15 s Restleben; mit Paradox,
  Despair und Flare Star liegt das Mittel auf Stufe 100 bei rund 504 Potenz und die Grenze bei 18 s. Der Fehler ist
  höchstens ein Tick, und er fällt zugunsten des Blitzes, der auch im Laufen geht.
- *Flächenblitz:* dieselbe Rechnung je Ziel gegen das, was ein GCD auf allen Zielen zusammen brächte, geteilt durch ihre Zahl. Auf Stufe 100
  ist das die Flächenlinie aus Freeze, zweimal Flare und Flare Star: im Mittel 471 auf dem ersten und 260 auf jedem weiteren Ziel. High
  Thunder II bringt 100 und 40 je Tick; nötiges Restleben:

  | Ziele | verdrängt je Ziel | ab |
  |---|---|---|
  | 2 | 366 | 7 Ticks, 21 s |
  | 3 | 330 | 6 Ticks, 18 s |
  | 5 | 302 | 6 Ticks, 18 s |
  | 6 | 295 | 5 Ticks, 15 s |

  Unter Stufe 100 spielt RSR auf zwei Zielen noch die Einzelziel-Linie; der Flächenblitz verdrängt dort 438 auf beide zusammen und lohnt ab
  drei Ticks. Auf den Stufen 58 bis 63 liegt Thunder II (60 und 30 je Tick, sechs Ticks: 240) auf drei Zielen unter der Flächenlinie aus
  Freeze und zweimal Flare (270) und bleibt dort den Lagen vorbehalten, in denen er nichts verdrängt. Davor verdrängt er Fire II (144 mit
  Bonus) und lohnt ab drei Ticks.
- *Im Laufen* und als Füller vor Transpose verdrängt er nichts oder nur einen schwächeren Zauber: dort gelten feste
  Restzeiten (6 s, 9 s) statt des Planers.
- *Optionen:* (0) Nullvariante: Der Blitz fragte den Planer nie, erneuerte nach GCD-Zahl und fiel auf Gegner mit 10 s
  Restleben (330 Potenz gegen 438). (A) Gebaut. (B) Fire IV mit Bonus (540) als Füller: Auf Stufe 90 brächte Thunder III
  mit 120 und acht gewonnenen Ticks 520 und würde nie erneuert, obwohl der verdrängte GCD im Mittel 457 bis 465 bringt.
- *Falsifikation:* *Kein Defekt:* widerlegt an der Rechnung und daran, dass `TryUseThunder` die Statusprüfung übersprang,
  womit `DotSpreadOrder` nie griff. *Option falsch:* Der Planer schiebt die Erneuerung auf den letzten GCD; fehlte dann
  Thunderhead, fiele der DoT aus. Thunderhead kommt mit jedem Wechsel zwischen Feuer und Eis und hält 30 s, länger als eine
  Feuerphase. *Ausgeliefert, und nichts ändert sich:* Auf einem einzelnen Boss ändert sich nur der Zeitpunkt um höchstens
  einen GCD; sichtbar ist es bei zwei getrennten Gegnern und am Ende eines Gegners. Prüfgrad: Compile, Rechnung.

Was die drei im Kampf bewirken, mit Schwäche und Bedrohung: Konzept 01, BLM, „Laufen, Retrace und Ley Lines im Kampf“.

### Samurai und Monk

- *Samurai, Opener:* The Balance setzt den zweiten Meikyo gleich nach dem ersten Tendo Kaeshi und Higanbana in GCD 7;
  `SAM_Reborn` hält ihn, weil noch kein Higanbana liegt, und setzt Higanbana in GCD 8 (Modell: 15,2 s). Ikishoten fällt
  einen GCD später als im Bild – nach dem dritten statt dem zweiten GCD, weil `SAM_Reborn` zwei GCDs Kampfzeit abwartet
  (`CombatElapsedLessGCD(2)`) –, der Trank danach statt nach dem ersten GCD; Senei, Ogi Namikiri und Zanshin folgen in
  derselben Reihenfolge, alles unter Fugetsu. Die Verschiebung ändert den eigenen Schaden nicht, nur die Lage zu den
  Gruppenbuffs der anderen.
- *Monk, Opener:* deckt sich mit „Solar Lunar – DK Opener (5s Buffs)" (Openers-Seite, Bild „Dawntrail Patch 7.0"):
  dieselben 14 Waffenfertigkeiten, Perfect Balance nach der ersten, Brotherhood und Riddle of Fire nach der dritten,
  Riddle of Wind nach der vierten, der zweite Perfect Balance nach der neunten; nur Wind's Reply und das Opo-opo auf
  Formless Fist tauschen die Plätze, beide unter beiden Buffs. Die Beschreibung der Rotation nennt einen
  „Lunar Solar Opener"; The Balance führt „Solar Lunar" und „Double Lunar", der Code folgt „Solar Lunar". Der Text ist
  Upstreams und widerspricht dem Code nur in der Benennung; nicht geändert.
- *Monk, The Forbidden Chakra:* RSR hält es im letzten GCD, bevor Brotherhood abgeklungen ist, und wirkt es, sobald
  Brotherhood bereit ist – im selben Einschub noch davor. The Balance nennt keine Zurückhaltung. Hielte RSR es bis unter
  Brotherhood, liefe Chakra über, solange Brotherhood auf Riddle of Fire wartet; nicht geändert.

Die Regeln von Meikyo Shisui und Perfect Balance stehen in Konzept 01, SAM, „Meikyo Shisui und Higanbana“, und MNK,
„Perfect Balance und das Burstfenster“.

### Vor dem Pull: die Countdown-Aktionen der Schadensausteiler

**Deckt sich** (26.10.2026, A390). Gelesen ist, was `CountDownAction` je Rotation wirkt, gegen die Opener und
Basic Guides von The Balance; nach dem Pull folgt jede Rotation ihren Prioritäten (je Job abgeglichen in „Vergleich mit The Balance"), einen
festen Opener führt keine.

| Job | The Balance | RSR | Stand |
|---|---|---|---|
| Schnitter | Soulsow vor dem Pull, Harpe zum Pull | Soulsow (außerhalb des Kampfs sofort), Harpe um seine Wirkzeit vor dem Pull | deckt sich |
| Ninja | Suiton: Mudras ab −6,0 s, gewirkt bei etwa −0,9 s (Openers-Seite) | Mudras ab 5 s, Suiton im letzten Vorlauf vor dem Pull, Hide, wenn Ten abkühlt | deckt sich; eine Sekunde später begonnen, die Mudras brauchen weniger |
| Tänzer | Standard Step bei −15 s, Schritte, Peloton, Trank bei −1 s, Standard Finish zum Pull (Opener-Bild) | Standard Step ab 15 s, danach die Schritte; der Trank nach der Regel aller Jobs „Opener oder später“ (Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“): Der Tänzer hat den stärkeren Zwei-Minuten-Burst, die Tinktur wartet auf ihn, wo beide Pläne bei der erwarteten Kampflänge gleich viele Tränke bringen | deckt sich bis auf den Trank: weicht ab, wo die Regel ihn warten lässt (gemessene Schadensverteilung, A781) |
| Rotmagier, Schwarzmagier | ein Zauber vorgewirkt: Veraero III bei −5 s (Opener-Bild), Fire III | derselbe Zauber um seine Wirkzeit vor dem Pull | deckt sich |
| Pictomancer | Motive vor dem Kampf, Rainbow Drip vorgewirkt, Striking Muse | Motive außerhalb des Kampfs, Striking Muse und Rainbow Drip um ihre Wirkzeit vor dem Pull | deckt sich |
| Barde | Heartbreak Shot und Stormbite zum Pull, der Trank nach dem zweiten GCD (Opener-Bild „Adjusted Standard Opener") | Trank bei −0,7 s, wenn die Burst-Medizin im Countdown erlaubt ist, außer die Regel aller Jobs „Opener oder später“ (Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“) lässt ihn auf den Zwei-Minuten-Burst warten: Der Barde hat den stärkeren, gewartet wird, wo beide Pläne bei der erwarteten Kampflänge gleich viele Tränke bringen; danach die Prioritäten | Trank rund 5 s früher. Beide Trankfenster (30 s) decken Raging Strikes, Battle Voice und Radiant Finale aus dem Opener ganz; verschoben ist nur, welche fünf Sekunden am Rand darunter liegen. Nicht geändert |

Samurai und Monk: Ihr Vorlauf steht unter „Samurai und Monk“; der Sprung zum Ziel am Ende des Countdowns in Konzept 02,
„Der Sprung zum Ziel am Ende des Countdowns“ (A347).

### Schadensausteiler: Ressourcen und Buffs

Geprüft am 26.10.2026 gegen die Basic Guides von The Balance (Stand je Guide: Dragoon 7.5, Viper 7.55, Reaper 7.5,
Samurai 7.4, Monk 7.4, Ninja 7.05, Barde 7.4, Tänzer 7.40, Schwarzmagier 7.4, Rotmagier 7.4, Pictomancer 7.4): die
Regeln gegen das Überlaufen der Ressourcen und für die eigenen Buffs, je an der Stelle im Code, die sie trägt. Geändert:
Manafication (A464), Swiftcast (A503); sonst keine. Die Folge im Burstfenster des Monk steht in Konzept 01, MNK,
„Perfect Balance und das Burstfenster“, die Meikyo-Folgen des Samurai in Konzept 01, SAM, „Meikyo Shisui und Higanbana“.
Die Motive des Pictomancer stehen unter „Pictomancer: Motive und Starry Muse", der Takt des Schwarzmagiers unter
„Schwarzmagier: Feuer und Eis, Ley Lines", die Liedfolge des Barden unter „Barde: Lieder und Burst", die Enshroud-Folge
des Reaper unter „Schnitter: Enshroud", die Mudra-Planung des Ninja unter „Ninja: das Fenster um Kunai's Bane".

| Job | The Balance | RSR | Stand |
|---|---|---|---|
| Ninja | Ninki nie überlaufen lassen; Kazematoi nie überlaufen | Ausgabe, bevor der nächste GCD oder Meisui die Leiste über 100 hebt; Armor Crush nur bei höchstens 3 Kazematoi | deckt sich |
| Reaper | Soul Slice ohne Überlauf; Gluttony mit beiden Executioner; Arcane Circle auf Abklingzeit | Soul Slice bis 50 Soul, Gluttony ab 50 (`ActionCheck`); Arcane Circle ab 3,5 s Kampfzeit | deckt sich |
| Viper | Vicewinder vor der zweiten Ladung; eine Rattling Coil zurück, vor Serpent's Ire ausgeben | Vicewinder mit allen Ladungen; Uncoiled Fury am Höchststand oder an seiner Einstellung, vor dem Tod des Ziels | deckt sich |
| Samurai | Kenki und Meditation nicht überlaufen | Shoha bei voller Meditation; Kenki-Ausgaben ab 25 bzw. 50 | deckt sich |
| Dragoon | High Jump alle 30 s, Wyrmwind Thrust sobald möglich, Battle Litany auf das Zwei-Minuten-Fenster | auf Abklingzeit; Opener-Abgleich A343 | deckt sich |
| Tänzer | drei Federn für das Zwei-Minuten-Fenster, die vierte ausgeben; Esprit ins Fenster tragen; Standard Step vor Technical Step halten | Fächertanz I mit mehr als drei Federn oder unter Devilment; Saber Dance im Burst oder ab 70 Esprit; Standard Step wartet, wenn Technical Step in 5 s kommt | deckt sich |
| Rotmagier | Embolden auf Abklingzeit; Manafication „on cooldown in unknown killtimes, but only when the boss is targetable. Align with Embolden only if you're sure you won't lose a use, or are willing to gamble on the DPS loss of doing so" (abgerufen am 30.10.2026); Prefulgence unter Buffs; Fleche, Contre Sixte, Engagement, Corps-a-corps auf Abklingzeit; Swiftcast für Verthunder, Veraero, Impact oder Verraise | Embolden auf Abklingzeit; Manafication geht (Konzept 01, RDM, „Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet“), wenn Embolden liegt oder in höchstens 5 s bereit ist (`RDM_Reborn.EmergencyAbility`), und sofort, wenn das Warten darauf vor dem Tod des Ziels einen Einsatz kostet (`CustomRotation.HoldCostsUse`, A464); Prefulgence unter Embolden oder vor dem Ablauf; je eine Ladung Engagement und Corps-a-corps für Embolden; Swiftcast auf Verthunder und Veraero nur mit „Use Swiftcast for damage" (ab Werk aus, A503) | deckt sich: ausgerichtet, außer wo das Warten einen Einsatz kostet (Konzept 03, „Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet“). Swiftcast weicht ab Werk ab: Er bleibt für Verraise bereit (seine Vorgabe, A503; Rechnung in Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit"); mit dem Schalter wie The Balance |
| Schwarzmagier | Polyglot nicht überlaufen | Xenoglossy bei vollem Polyglot, bevor Enochian endet oder Amplifier zurückkommt | deckt sich |
| Rotmagier, Mana | „Melee combo at 50|50+ mana“; „Always save enough mana for one melee combo under buffs“ | Schwellen nach der Zeit bis Embolden (Konzept 01, RDM, „Mana vor Embolden“) | weicht ab; im Modell nie unter The Balance (A966) |
| Barde | Bloodletter nicht bei drei Ladungen | geht 3 s vor der dritten Ladung, unter Mage's Ballad 7,5 s davor, weil deren Repertoire Ladungen zurückgibt; im Burst jede Ladung, wie außerhalb auf ein Rudel als Rain of Death (100 je Ziel) statt Heartbreak Shot (180 auf eines; xivapi v2, 31.12.2026, A1700) | deckt sich |
| Pictomancer | Musen nicht überlaufen | jede Muse geht, bevor ihre Ladungen vor Starry Muse voll stünden; ihr Motiv wird ab der ersten Ladung gemalt | deckt sich |

