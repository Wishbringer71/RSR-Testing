# 25 · PvP

**Leitfrage:** Was tut RSR in PvP, wo PvP eigene Aktionen, eigene Zustände und andere Gegner hat, und wo holt es dort
dasselbe Optimum heraus wie in PvE?

Gilt für jeden Job, der in PvP spielbar ist (21 Jobs; Blaumagier und Beastmaster haben kein PvP). Ordnung der Konzepte:
`20-concept-order.md`. Die Regeln für alle Jobs stehen in `03-universal.md`; dieses Konzept nennt, wo PvP von ihnen
abweicht und warum.

*Seine Vorgaben (13.11.2026):* In PvP dasselbe Optimum wie in PvE, zum eigenen Vorteil, obwohl er PvP äußerst selten
spielt. Eine Einschränkung, ob von mir, von Upstream oder aus einem anderen Werkzeug, bleibt nur bei technischer
Notwendigkeit. *Sein Hinweis (13.11.2026):* In PvP nutzt man andere Fähigkeiten; sie sind nicht mit den normalen zu
verwechseln.

## PvP: Anforderungen und tragende Annahmen

Die Regeln dieses Konzepts mit ihrer Herkunft, ihrem prüfbaren Kriterium und dem Weg, auf dem eine Partie sie bestätigt
oder widerlegt. „Unbelegt“ heißt: Das Konzept nennt keinen Messweg.

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| V1 | In PvP dasselbe Optimum wie in PvE; eine Einschränkung nur bei technischer Notwendigkeit (13.11.2026) | Jede Bedingung, die in PvP anders handelt als in PvE, steht unter einem der vier Fälle; eine ohne technischen Grund steht als aufgehoben oder mit ihrem Grund aus dem Kampf | „PvP: Einschränkungen“ | A755 | Suche nach PvP-Bedingungen im Code gegen diese Liste (Abgleich mit dem Code) |
| V2 | Sein Hinweis: In PvP nutzt man andere Fähigkeiten (13.11.2026) | In einem PvP-Gebiet lädt RSR die PvP-Rotation des Jobs und lässt nur PvP-Aktionen zu | „PvP: Grundlagen“ | A755 | Zeile der geladenen Rotation im `DefenseTrace.log` mit „PvP“ |
| S1 | Sicherheit vor Schaden (CLAUDE.md, „Spielweise“) | Guard geht, wenn die vorhergesagte Gesundheit bis zur Landung einer jetzt begonnenen Aktion unter „Use Guard below this HP“ fällt, nie unter einem Zustand, unter dem er nichts bringt oder nicht geht | „PvP: Gemeinsame Aktionen“, *Guard* | A756 | ACT-Mitschnitt einer PvP-Partie (erste tragende Annahme) |
| S2 | Sicherheit vor Schaden | Recuperate und Haelan lassen das MP für ein Purify, außer in der kritischen Klasse | „PvP: Gemeinsame Aktionen“, *Recuperate* | A756 | unbelegt |
| S3 | „Nichts empfehlen, was ihn für Schaden aus einer sicheren Position holt“ (CLAUDE.md, „Spielweise“) | Ein Sprung mit Schaden und ein stürmender Limit Break gehen nur innerhalb von „Only use damaging gap closers within this distance“ | „PvP: Bewegung“ | A756, A934 | `check_movement_types.py` für den Typ je Aktion; die Grenze selbst unbelegt |
| O1 | In PvP dasselbe Optimum wie in PvE | Der Limit Break geht mit einer Bedingung je Art; einen selbst gedrückten fängt RSR nicht ab | „PvP: Limit Break“ | A756, A759 bis A761 | unbelegt |
| O2 | In PvP dasselbe Optimum wie in PvE | Ein Ziel unter Guard wählt nur eine Aktion, deren Wirktext mit Guard umgeht | „PvP: Ziele unter Guard und Unverwundbarkeit“ | A756, A757 | Gegenprobe der Aktionen mit Flag gegen ihren Wirktext (dritte tragende Annahme) |
| O3 | In PvP dasselbe Optimum wie in PvE | „Intercept your action presses“ gilt in PvP; die gemeinsamen Aktionen und jeder Limit Break gehen, wie gedrückt | „PvP: Abfangen eigener Tastendrücke“ | A629, A756 | unbelegt |

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *Die Vorhersage der Gesundheit löst Guard in PvP nicht später aus als die aktuelle Gesundheit* (Begründung und
  Falsifikation unter „PvP: Gemeinsame Aktionen“). Stimmt es nicht, kommt Guard gegen einen Einzelschlag zu spät, wie
  ohne die Vorhersage. Lauf: ein ACT-Mitschnitt einer PvP-Partie (TODO,
  „PvP: Guard-Vorhersage an einer PvP-Partie prüfen“). *Vorhersage:* bestätigt, wenn vor jedem Guard die LP über
  „Use Guard below this HP“ lagen und ohne Guard binnen 4 s darunter gefallen wären; widerlegt, wenn die LP vor einem
  Guard unter die Schwelle fielen, während der Schaden über mehrere Treffer floss.
- *In PvP ist 1 Potenz 1 LP* (consolegameswiki, „PvP“). Stimmt es nicht, rechnen Recuperate und die Hinrichtungen vor
  dem ersten gemessenen Treffer falsch; danach gilt der gemessene Schaden je Potenz („PvP: Limit Break“). Lauf: der
  erste gemessene Faktor einer Partie.
- *Der englische Text des Clients trägt die Sätze zu Guard wie der Job-Guide.* Stimmt es nicht, wählt eine Aktion, die
  Guard übergeht, kein Ziel unter Guard mehr. Lauf: die Gegenprobe der Aktionen mit Flag
  („PvP: Wechselwirkungen und Synergien“, *Falsifikation*).

## PvP: Grundlagen

*Was gilt:* Jeder Job hat in PvP einen eigenen Satz Aktionen (`Action.IsPvP`), getrennt von seinen PvE-Aktionen. RSR
lädt in einem PvP-Gebiet (`TerritoryType`, `IsPvpZone`) die PvP-Rotation des Jobs (`CombatType.PvP`) und lässt nur
PvP-Aktionen zu (`ActionBasicInfo`: Aktion und Gebiet müssen beide PvP oder beide PvE sein). Eine PvE-Regel, die eine
PvE-Aktion drückt, greift in PvP deshalb ins Leere. Das ist eine technische Grenze, keine Einschränkung; ob es dafür ein
PvP-Gegenstück gibt, steht beim jeweiligen Abschnitt.

*Gemeinsame Aktionen aller Jobs* (Job-Guide, `na.finalfantasyxiv.com/jobguide/`, abgerufen 13.11.2026):
- Guard: 99 % weniger Schaden und Immunität gegen Stun, Heavy, Bind, Silence, Deep Freeze, Rückstoß und Heranziehen,
  4 s, 30 s Abklingzeit. Endet mit jeder anderen Aktion.
- Purify: entfernt Stun, Heavy, Bind, Silence, Deep Freeze und Miracle of Nature, gewährt 2 s Resilience, 2000 MP.
- Recuperate: heilt dich mit 16.000 Potenz, 2000 MP.
- Standard-issue Elixir (Frontenelixier, Aktion 29055; im Folgenden Elixir): LP und MP voll, 4,5 s Wirkzeit, bricht bei
  Schaden ab.
- Sprint: 50 % schneller, endet mit jeder anderen Aktion.

*Rollenaktionen* (eine je Rolle wählbar): Tanks Rampage, Rampart, Full Swing; Heiler Haelan, Stoneskin II, Diabrosis;
Nahkampf Bloodbath, Swift, Smite; physischer Fernkampf Dervish, Bravery, Eagle Eye Shot; Magie Comet, Phantom Dart,
Rust.

## PvP: Einschränkungen

*Was gilt (A755):* Jede Bedingung, die in PvP etwas anders macht als in PvE, gehört zu einem von vier Fällen; hier steht
jede, die ein Konzept nennt. Die Bestandsaufnahme umfasst Fork, Upstream und alles, was aus anderen Werkzeugen
übernommen wurde.

1. *Technisch nötig, bleibt:*
   - Auswahl von Rotation und Aktionen nach PvP oder PvE (`RotationUpdater`, `ActionBasicInfo`, Befehle und Oberfläche).
   - Regeln, die PvE-Aktionen, PvE-Zustände oder PvE-Gegner lesen und in PvP nichts finden: Wiederbelebung (`CanRaise`;
     in PvP gibt es keine), Heilung gegen Schaden über Zeit (`HotAgainstDot`, PvE-Heilungen), Schlaf gegen Flächen
     (`SleepToStopAreaCasts`), Limit Break allein (PvE-Limit Break, PvP kennt eine Gruppe immer), Figuren zum Heilen
     (`HealToDefeat`) und Tötungsregeln (`KillOrder`).
   - Die Sperre unter Zuständen ohne eigene Aktionen (`PlayerHasLockActions`) entfällt: In PvP träfe sie Betäubung, Stille und Deep Freeze, unter denen das Spiel nur
     Purify annimmt und jede andere Aktion selbst abweist; mit ihr ginge auch Purify nicht (Konzept 03, „Status, die die eigenen Aktionen sperren“).
   - Regeln über Gegner, die noch nicht kämpfen, und über den Pull: In PvP sind die Gegner Spieler, und keiner wartet
     auf einen Pull. Jeder Gegner gilt deshalb als angreifbar (`ObjectHelper.IsAttackable`), eine Fläche schont keinen
     unbeteiligten (`DataCenter.EngageSparesUnengaged`), und Vorbereitung des Pulls (`CustomRotation.Invoke`),
     Pull-Schutz (`PullGuard`) und das Aufnehmen loser Gegner durch den Tank (`TankRangedPickUp`) entfallen.
   - Bewegung in die Seite oder den Rücken (`PositionalMove`): PvP-Aktionen tragen keinen Bonus nach Stellung.
   - Reinigung: In PvP reinigt RSR jeden Status, nicht nur die gefährlichen der Liste (`TargetUpdater`,
     `allowNonDangerous`); die Liste führt PvE-Status, und ohne die Ausnahme reinigte RSR in PvP nie.
   - Die Reichweite, in der Tanks und Nahkämpfer Gegner zählen (`DataCenter.JobRange`): 5 y in PvP statt 3 y, nach der
     Reichweite der Nahkampfaktionen dort [Schätzung: am Aktionsblatt hier nicht nachgelesen]; Code von Upstream.
   - Schlaf im Rudel der Tiefen Gewölbe (`DeepDungeonCrowd.Enabled`): Dort gibt es kein PvP; die Bedingung ist ohne
     Folge.
   - Der HoT trägt ein Mitglied nicht in PvP (Konzept 07, „Ohne Gefahr trägt der HoT“): Dort kündigt kein Gegner seinen
     Schaden an, also lässt sich „kein anstehendes Schadensereignis“ nicht feststellen.
   - Guard: Jede Aktion beendet ihn (Wirktext). „Don't use actions while Guard is up" (`PvpGuardControl`) hält deshalb
     alle Aktionen, solange er steht.
   - Das Elixir wirkt 4,5 s, länger als jeder GCD. Die Grenze für Fähigkeiten mit Wirkzeit (Konzept 03,
     „Weben, Animationssperre und Latenz“, *Webregel*) hielte es für immer zurück. Sie gilt deshalb nur für Wirkzeiten
     unter dem GCD, in PvE und PvP gleich, statt PvP auszunehmen.
2. *Ohne technischen Grund, aufgehoben:*
   - Verkürzung der Animationssperre und Ausgleich der Bildrate (Konzept 03, „Weben, Animationssperre und Latenz“):
     meine Ableitung aus Fairness (A753).
   - Wache gegen Strafzustände bei der Landung (`ActionPenaltyWatch`; Konzept 03,
     „Status, unter denen nicht gehandelt werden soll“): Sie gilt in PvP mit. Im Kampf ändert das nichts, solange kein
     Status ihrer Liste in PvP vorkommt (alle aus PvE-Bosskämpfen).
   - Gegner, die Angriffe zurückgeben (Konzept 03, „Gegner mit Stacheln“; A1491): In PvP nennt das Blatt den Betrag, und 1 Potenz ist
     1 LP: Nebula der Revolverklinge 4.000 je Angriff für 8 s, Chiten des Samurai 4.000 für 4 s (dazu Kuzushi, die Vorbereitung von
     Zantetsuken), Wreath of Ice des Schwarzmagiers 3.000 für 10 s. RSR schlägt sie nicht, außer
     1. die Aktion tötet das Ziel (LP, Barriere und Zustände eingerechnet, oder eine Hinrichtung mit erfüllter Bedingung) und du
        überlebst den Rückschlag, oder
     2. kein anderer Gegner, den die Aktion treffen darf, steht in ihrer Reichweite, dein Schlag nimmt ihm mehr, als er zurückgibt, und
        der Rückschlag lässt dich oberhalb der kritischen Klasse.
     Gegen Chiten gilt nur der erste Fall: Ein Treffer setzt Kuzushi auf dich, und Zantetsuken tötet damit jeden.
     *Optionen:* (0) Nullvariante, immer meiden: Im Zweikampf stehst du 8 s still, während er weiterschlägt, und eine Revolverklinge mit
     3.000 LP überlebt. (A) immer schlagen: verschenkt 4.000 LP je Schlag, obwohl ein Ziel daneben steht. (B) Gebaut: gewogen. *Abwägung
     im Kampf:* (B) stärkt: Ein Schlag mit 8.000 gegen 4.000 zurück gewinnt den Zweikampf. Schwäche: Je Schlag fehlen dir LP, die ein
     Recuperate (16.000 für 2.000 MP) ersetzt. *Falsifikation:* (1) *Kein Defekt:* widerlegt für den sicheren Kill. (2) *Option falsch:*
     wenn andere Gegner auf dich schlagen; dann sinken deine LP zur kritischen Klasse, und RSR hört auf. (3) *Ausgeliefert, und nichts
     ändert sich?* Wenn „Do not attack enemies whose spikes damage their attackers“ aus ist; dann schlägt RSR ohnehin.
   - Stopp-Markierung: Der Text der Einstellung „Never attack targets with stop markers" bindet, auch in PvP (Upstream
     nahm PvP aus, ohne Grund im Commit).
   - Notfallheilung vor dem GCD (Konzept 07, „Die Notfallheilung zwischen zwei Zaubern“): Die PvP-Rotationen von
     Astrologe, Gelehrtem und Tänzer haben Heilfähigkeiten, die dort genauso früher gehen.
   - Abfangen eigener Tastendrücke: gilt in PvP („PvP: Abfangen eigener Tastendrücke“).
   - Der Ausweg der dynamischen Rotation aus einer Selbstsperre (D2; Konzept 03,
     „Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative“): gilt in PvP, außer solange die eigene
     Einstellung RSR unter Guard anhält (A1449).
   - Heiltrank und Äther (A1488): Ob das Spiel eine Arznei in PvP zulässt, entscheidet es selbst; RSR fragt es vor jedem
     Trank und trinkt nichts, was es mit „Unable to use in PvP areas.“ (LogMessage 639) ablehnt. Eine eigene Sperre
     braucht es daneben nicht. Es gelten dieselben Optionen wie in PvE, ab Werk aus.
   - Ausgeschaltete Heilung (A1488): „Automatic healing thresholds“ und „Use healing abilities as a non-healer“ gelten in
     PvP mit; aus heißt dort wie in PvE, dass RSR nicht von selbst heilt.
   - Wiedereinschalten nach dem eigenen Tod (A1488): „Turn back on when you respawn in PvP“, ab Werk an, schaltet RSR nach
     der Rückkehr in derselben Art wieder ein, in der es beim Tod lief. Ohne sie stand RSR nach jedem Tod still, bis du
     es von Hand einschaltest, und in PvP stirbt man mehrmals je Partie. Endet die Partie oder wechselst du das Gebiet,
     bleibt es aus. Ein Ziel wählt es deshalb nicht von selbst: Das tust weiter du (Fall 4).
3. *Mit Grund aus dem Kampf, bleibt (A1488):*
   - Heilung außerhalb des Kampfes geht in PvP immer, ohne „Heal party members out of combat“ und ohne die Sperre aus
     Konzept 07, „Heilung außerhalb des Kampfes“. Die Sperre schont in PvE MP und lange Abklingzeiten für den nächsten
     Pull. Die PvP-Heilungen der Jobs kosten kein MP und laden in 12 bis 28 s nach (Cure II, Adloquium, Aspected Benefic 12 s
     mit zwei Ladungen, Pneuma 28 s; Aktionsblatt, xivapi v2, 24.12.2026); wer mit vollen LP in das nächste Gefecht geht,
     überlebt den ersten Burst. Nur Haelan kostet 2000 MP, soviel wie ein Purify.
   - „Stop healing when enemies will die within“ gilt nicht in PvP: Mit dem Tod der Gegner in Reichweite endet dort kein
     Kampf, der nächste steht hinter der Ecke, und die Gefallenen kehren zurück.
   - „Ignore time to kill in PvP“, ab Werk an: Die Grenze der Zeit bis zum Tod spart in PvE eine Aktion, deren Wirkung ein
     sterbender Gegner nicht mehr erlebt. In PvP entscheidet der Kill, und die Zeit bis zum Tod eines Spielers trägt keine
     Vorhersage, weil er sich mit Recuperate heilt oder Guard zieht. Wer sie trotzdem will, schaltet die Option aus.
4. *Nicht aufgehoben, meine Grenze:* Upstream sperrt in PvP die Steuerung von RSR durch andere Plugins über IPC,
   schaltet RSR in PvP ab, solange „Auto PVP Series Grind" geladen ist, und wählt in PvP kein Ziel von selbst, wenn
   keines gewählt ist (Upstream 26.07.2025: „Enhanced target logic for botters"). Diese drei Sperren verhindern, dass
   RSR ohne anwesenden Spieler PvP-Partien spielt. Das ginge zulasten der anderen Spieler einer Partie, die gegen oder
   mit einem unbesetzten Platz spielen. Sie sind keine technische Notwendigkeit; ich hebe sie trotzdem nicht auf. Das
   Spiel eines anwesenden Spielers berührt die ersten beiden nicht. Die dritte trifft auch ihn: Ohne gewähltes Ziel
   greift RSR in PvP nicht an, er muss eines wählen; danach wählt RSR für jede Aktion ihr Ziel wie in PvE.

*Im Kampf:* In PvP kommt nach jeder Sofortaktion die nächste Aktion um den gekürzten Netzrest früher. Gegen eine
Revolverklinge unter Nebula greift RSR für deren 8 s ein anderes Ziel an, statt je Treffer 4.000 LP zu verlieren; steht keines da,
schlägt es weiter, solange der Tausch sich lohnt.
Astrologe, Gelehrter und Tänzer drücken ihre Heilfähigkeit vor dem GCD, wenn ein Mitglied zu fallen droht.

## PvP: Gemeinsame Aktionen

*Was gilt (A756):* Die gemeinsamen Aktionen gehen für jeden Job über einen Pfad (`CustomRotation.TryPvPEmergency`):
Purify, dann Guard, dann Recuperate oder Elixir. Guard, Recuperate und Elixir gehen erst, wenn du seit mehr als 5 s
lebst (`TimeAlive`, von Upstream); einen Grund nennt der Code nicht (unbelegt). Preis: Wer in den ersten 5 s nach dem
Erscheinen fällig wäre, bekommt keinen von ihnen. Weißmagier und Barde lösen Bannzustände mit eigener Aktion (Aquaveil,
The Warden's Paean) und eigener Purify-Zeile.
- *Guard* geht, wenn deine vorhergesagte Gesundheit bis zur Landung einer Aktion, die du jetzt beginnst, unter
  „Use Guard below this HP" fällt (`GetForecastPlayerHealthRatio`, dieselbe selbst nachgesteuerte Vorhersage wie für die
  Heilziele in `07-heal-target-priority.md`). Die aktuelle Gesundheit allein käme zu spät: Wer unter Beschuss von drei
  Gegnern bei 30 % steht, bekäme Guard erst bei 15 % und oft nicht mehr rechtzeitig. Kein Guard, solange er nichts
  bringt oder nicht geht: unter Hallowed Ground (1302), Undead Redemption (3039), Sky High (3180, nicht anvisierbar),
  Inner Release (1303, „Cannot execute Guard"), Unguarded (3021) und auf einer Maschine
  (Mounted, 1420). Unter Hallowed Ground etwa hielte Guard sonst 4 s lang jede Aktion zurück („PvP: Einschränkungen“),
  ohne Schaden zu verhindern.
  Unter Hardened Scales geht Guard (A1343): Hardened Scales mindert den Schaden um 50 % (Snake Scales, Aktionsblatt
  39185), Guard um 99 %, und kein Text verbietet Guard darunter, anders als bei Inner Release und Unguarded. Eine Viper,
  deren Vorhersage trotz der halbierten Treffer unter die Schwelle fällt, steht vor dem Tod. *Preis:* Ob das Spiel Guard dort
  annimmt und ob der Gegenschlag nach 4 s Guard beendet, sagt kein Text; nimmt es ihn nicht an, bleibt es beim Verhalten
  ohne Guard.
- *Recuperate* heilt 16.000 LP (Job-Guide, seit 7.5; 1 Potenz ist in PvP 1 LP) für 2000 MP. Es geht, wenn dir mindestens
  seine Heilung fehlt; die Menge liest RSR aus dem Wirktext des Clients („Cure Potency"), nicht aus einer Zahl im Code.
  Es lässt das MP für ein Purify übrig (beide Kosten fragt RSR beim Spiel ab), außer du stehst in der kritischen Klasse.
  Ohne die Reserve ließe sich ein Stun danach nicht mehr lösen, und ein Spieler ohne Purify stirbt im Stun.
  *Optionen, Reserve für Purify:* (0) Nullvariante: keine Reserve, Recuperate geht bei jedem MP – danach löst kein
  Purify einen Stun. (A) Reserve für zwei Purify: Recuperate ginge erst, wenn danach MP für zwei bliebe, und fiele bei
  jedem Stand darunter aus. (B) Gebaut: Reserve für ein Purify, außer in der kritischen Klasse. *Abwägung im Kampf:* (B)
  stärkt: Nach einer Heilung bleibt ein Stun lösbar, und in der kritischen Klasse geht die Heilung trotzdem. Schwäche:
  Zwischen den Kosten von Recuperate und denen samt Reserve fällt außerhalb der kritischen Klasse keine Heilung. Chance:
  Beide Kosten fragt RSR beim Spiel ab; eine Änderung wirkt ohne Codeänderung. Bedrohung: Ein Purify gegen Bind
  verbraucht die Reserve; es geht nur auf deinen Befehl (*Purify*). (0) lässt dich im Stun sterben, (A) verschiebt die Heilung weiter, als ein
  Stun es verlangt. Es überwiegt (B). *Falsifikation:* (1) *Kein Defekt ohne Reserve:* widerlegt – ein Spieler ohne
  Purify stirbt im Stun. (2) *Option falsch:* Eine Reserve ohne Ausnahme ließe dich sterben, um ein Purify zu sparen;
  darum die kritische Klasse. (3) *Ausgeliefert, und nichts ändert sich?* Wenn dir nie mindestens die Heilung fehlt,
  oder in der kritischen Klasse, wo die Reserve nicht gilt.
- *„Hold GCDs for heals below 50% HP (Experimental)"* hält die GCDs nur, solange Recuperate auch gehen kann. Mit der
  Reserve hielte RSR sonst bei 2000 bis 4000 MP jeden GCD, ohne dass eine Heilung kommt.
- *Purify* löst Stun, Silence, Deep Freeze und Miracle of Nature ab Werk, Heavy und Bind nicht (Upstreams
  Voreinstellung). Heavy verlangsamt nur. Bind dagegen sperrt jede Bewegungsaktion: 30 PvP-Aktionen tragen
  „Cannot be executed while bound“ oder „Unable to cast if bound“, darunter jede Flucht (Displacement, En Avant, Smudge,
  Hell's Ingress, Epicycle, Shukuchi, Regress, Retrograde), Guardian und die stürmenden Limit Breaks (Aktionsblatt,
  17.12.2026). Bind hält 2 bis 3 s (Salt and Darkness, Phlegma, Hyosetsu
  2 s; Repelling Shot, Air Anchor, Lemure's Slice, Primal Wrath 3 s).
  *Was gilt (A1345):* Mit „Use Purify on Bind“ aus löst Purify Bind genau dann, wenn du selbst eine Bewegung verlangst, die
  Bind sperrt: ein Vorwärts- oder Rückzugsbefehl, oder eine von dir gedrückte und abgefangene Aktion, deren Wirktext sie unter
  Bind verbietet. Die Bewegung folgt darauf, solange der Befehl gilt. Endet Bind, bevor Purify wieder eine Aktion zulässt,
  wartet RSR die Bewegung ohne Purify ab. Eine Flucht, die Bind selbst löst (Elusive Jump), braucht kein Purify.
  *Optionen:* (0) Nullvariante: Dein Befehl verfällt; RSR drückt die Aktion, das Spiel lehnt sie ab, und du stehst bis zu
  3 s, wo du weg wolltest. (A) Immer lösen: Jedes Bind kostet 2000 MP, und der Stun danach bleibt ungelöst; wer das will,
  schaltet die Option ein. (B) Gebaut: auf deinen Befehl. (C) Auch ohne Befehl, wenn du in einer gegnerischen Fläche stehst:
  verworfen. Salted Earth trifft mit 5.000 je Takt, Salt and Darkness einmal mit 6.000; in 2 bis 3 s Bind bleibt das unter den
  16.000 LP, die dasselbe MP als Recuperate zurückgibt, und Recuperate geht unter Bind. (D) Auch vor einem Ansturm der
  Rotation für Schaden: verworfen, der Ansturm geht nach 2 bis 3 s ohne MP.
  *Preis von (B):* 2000 MP, die gegen einen folgenden Stun fehlen können (Reserve unter *Recuperate*); du bestimmst den
  Zeitpunkt. *Falsifikation:* (1) *Kein Defekt:* widerlegt, das Spiel lehnt jede dieser Aktionen unter Bind ab. (2) *Option
  falsch:* wenn das MP als Heilung mehr brächte als der Sprung; das entscheidest du mit dem Befehl. (3) *Ausgeliefert, und
  nichts ändert sich?* Wo die PvP-Rotation deines Jobs auf den Befehl keine Bewegung hat (Konzept 05, „Bewegungsfähigkeiten“,
  „In PvP“), wirkt nur die abgefangene Aktion. Im Spiel nicht beobachtet.
- *Elixir* (4,5 s, bricht bei Schaden ab): unter einem Drittel LP oder MP, ohne Gegner binnen 25 y oder unter dem Schutz
  eines Paladins (Covered, 1301, der den Schaden auf ihn lenkt), und nicht zweimal hintereinander. 25 y gelten für jeden Job,
  auch für Nahkämpfer: Es ist die Weite, aus der Magier, Heiler und Fernkämpfer dich im selben Moment treffen.

*Optionen, Elixir:* (0) Nullvariante: RSR setzt kein Elixir. (A) Unter einem Drittel, ohne Blick auf die Gegner: Schaden
bricht es ab, und die 4,5 s sind verloren. (B) Gebaut: ohne Gegner in Reichweite, unter einem Drittel LP oder MP. (C)
Auch ohne Gegner, der dich in 4,5 s erreichen könnte: Er liefe 27 y und träfe aus 25 y, also bliebe das Elixir bis 52 y
aus, fast das ganze Gefecht. *Abwägung im Kampf:* (B) stärkt: LP und MP voll, wo dich niemand sofort trifft. Schwäche: Ein
Gegner springt heran, und die begonnene Wirkzeit ist verloren; das Elixir ist nach 5 s wieder bereit. Chance: Zwischen
zwei Gefechten füllt es beides. Bedrohung: Schaden über Zeit an dir bricht es ab. (0) lässt die volle Heilung liegen, (A)
verliert sie im Gefecht, (C) wartet auf eine Lage, die selten kommt. Es überwiegt (B). *Falsifikation:* (1) *Kein Defekt
ohne Regel:* widerlegt durch V1, dasselbe Optimum wie in PvE: Ohne Regel füllt das Elixir LP und MP nur auf deinen
Tastendruck. (2) *Option
falsch:* wenn der Abbruch mehr kostete als einige Sekunden; er kostet weder MP noch Abklingzeit über 5 s. (3) *Ausgeliefert, und nichts ändert sich?* Wenn stets ein
Gegner in Reichweite steht oder LP und MP über einem Drittel bleiben.

*Optionen, Guard:* (a) Nullvariante, aktuelle Gesundheit; (b) Zahl der Gegner, die dich anvisieren, wie BossModReborn
(„Auto": zwei Gegner unter 75 %, sonst 33 %); (c) Vorhersage. (b) zählt Absichten, keinen Schaden: Ein Heiler, der dich
anvisiert, zählt mit. (c) misst den Schaden selbst und steuert ihre Vorhersage gegen den Verlauf nach. Gewählt: (c),
weil sie die Lage aus (b) mit erfasst, sobald der Schaden fließt. *Preis:* Ein Burst aus voller Gesundheit, der keinen
Verlauf hat, bleibt unvorhergesagt; dort greift Guard erst an der Schwelle.

*Falsifikation:* „Ausgeliefert, und nichts ändert sich": wenn die Vorhersage in PvP schlechter wäre als in PvE. Sie
rechnet ihren Fehler je Figur heraus (`ScoreTtkForecast`); ob sie in PvP trägt, ist damit nicht gezeigt, weil
PvP-Schaden oft in Einzelschlägen kommt, die kein Verlauf ankündigt (Marksman's Spite 40.000, Zantetsuken mit Kuzushi
100 % der maximalen LP). Die tragende Annahme daraus, ihr Lauf und ihre Vorhersage stehen unter
„PvP: Anforderungen und tragende Annahmen“; ein Mitschnitt einer PvP-Partie liegt nicht vor. „Option falsch": Guard hält
4 s jede Aktion; geht es früher als nach der aktuellen Gesundheit, verliert der Spieler diese 4 s öfter. Gewichtet: Es
geht nur, wo die Vorhersage ihn unter die Schwelle bringt; die Schwelle ist seine Einstellung, nicht der Tod, also nimmt
er den Preis dort, wo er ihn selbst gesetzt hat.

## PvP: Ziele unter Guard und Unverwundbarkeit

*Was gilt (A756, A757):* Ein Gegner unter Guard nimmt 99 % weniger Schaden. Eine Aktion darf ihn nur wählen, wenn ihr
Wirktext mit Guard umgeht: „Ignores the effects of Guard" (Smite, Eagle Eye Shot, Drill, Seiton Tenchu, Zantetsuken …),
„Removes … Guard" (Full Swing, Meteodrive) oder „defensive bonus of Guard" (Shield Smite, Chain Stratagem halbieren
ihn), und nur, solange Guard die Aktion überdauert. RSR liest das aus dem englischen Text des Clients (A757); das Flag
`IgnoreGuard` je Aktion gilt daneben. Das Flag fehlt bei Seiton Tenchu, Zantetsuken, Meteodrive und Shield Smite: Ohne
den Wirktext ließe RSR für sie gerade die Ziele aus, gegen die sie am meisten bringen.
„Cancel casts when the target gains Guard" bricht ein Wirken auf ihn ab. Guard hat zwei Zeilen im Statusblatt, 3054 und
3673, beide „Guard" mit demselben Text; RSR prüft beide.

*Halbierter Guard (A1490):* Chain Stratagem und Shield Smite halbieren den Guard ihres Ziels: Es nimmt 50,5 % des Schadens statt 1 %. Ein
solches Ziel darf jede Aktion wählen; es zählt mit diesem Faktor („PvP: Wechselwirkungen und Synergien“, *Effektive Gesundheit*), geht also
nur vor, wo es trotzdem früher fällt. Erkannt wird die Halbierung an zwei Stellen: an deinem eigenen Treffer mit einer der beiden Aktionen
auf ein Ziel unter Guard, und an einem Zustand dieser Aktionen, der jünger ist als der Guard des Ziels – auch von einem Mitspieler. Ein
Zustand, der vor dem Guard da war, halbiert ihn nicht.
*Unbelegt:* ob das Spiel bei der Halbierung überhaupt einen Zustand auf das Ziel setzt. Setzt es keinen, erkennt RSR nur die eigene.

*Verwundbarkeit auf das Ziel der Gruppe (A1490):* Chain Stratagem (+10 % für 10 s, alle 20 s) und Phantom Dart (+25 % für 5 s) wirken auf
den Schaden aller. Beide gehen auf den Gegner, bei dem am meisten davon ankommt: Zahl der Gruppenmitglieder, die ihn als Ziel haben, du
eingerechnet, mal Anteil mal verbleibende Sekunden; bei Gleichstand auf den, der zuerst fällt. Für Chain Stratagem auf ein Ziel unter
Guard ist der Anteil 49,5 % für den Rest des Guards: Bei gleich vielen Angreifern lohnt das ab gut 2 s Rest. Trägt ein Ziel dieselbe
Verwundbarkeit schon, zählt nur, was der neue Einsatz verlängert; bringt keiner etwas, wartet die Aktion.
*Optionen:* (0) Nullvariante, Chain Stratagem nur auf Guard: Es ruht, bis ein Gegner Guard zieht, und nützt dann nur, wer in den Guard
hineinschlägt. (A) auf das Ziel deiner Zielart, sobald bereit: verfehlt oft den Gegner, den die anderen schlagen. (B) Gebaut: nach den
Zielen der Mitglieder. *Abwägung im Kampf:* (B) stärkt: fünf Angreifer auf einem Ziel machen aus 10 % für 10 s eine volle Sekunde
Schaden der ganzen Gruppe, alle 20 s. Schwäche: Zieht ein Gegner kurz danach Guard, fehlt Chain Stratagem bis zu 20 s. Chance: Ein
Gegner, der unter Fokus Guard zieht, behält seine Angreifer als Ziel und verliert die Hälfte des Schutzes. Bedrohung: Wer einen Gegner als
Ziel hat, schlägt nicht immer auf ihn; gemessen ist das Ziel, nicht der Schlag.
*Falsifikation:* (1) *Kein Defekt:* widerlegt, die Nullvariante lässt die 10 % ungenutzt, solange niemand Guard zieht. (2) *Option falsch:*
wenn die Gruppe unter halbiertem Guard mehr Kills holt als aus 10 % auf offene Ziele; dafür müssten die Mitspieler die Halbierung sehen
und weiterschlagen. (3) *Ausgeliefert, und nichts ändert sich?* Wenn du allein kämpfst: Dann entscheidet nur, wer zuerst fällt.

*Optionen:* (0) Nullvariante: Ziele unter Guard wie alle anderen – 99 % des Schadens gehen verloren. (A) Nur das Flag
`IgnoreGuard`: Seiton Tenchu, Zantetsuken, Meteodrive und Shield Smite ließen gerade die Ziele aus, gegen die sie am
meisten bringen. (B) Gebaut: Wirktext und Flag. (C) Ein Ziel unter Guard nie: Aktionen, die Guard entfernen oder
halbieren, verlören ihr bestes Ziel. *Abwägung im Kampf:* (B) stärkt: Jede Aktion trifft, wo sie wirkt, und Full Swing
nimmt Guard. Schwäche: Die Halbierung durch einen Mitspieler bleibt unerkannt, wenn das Spiel keinen Zustand setzt (*Halbierter Guard*).
Chance: Der Text des Clients folgt dem Patch ohne Codeänderung. Bedrohung: Der englische Text des Clients trägt die
Sätze zu Guard anders als der Job-Guide (dritte tragende Annahme unter „PvP: Anforderungen und tragende Annahmen“). (0)
verschwendet den Schaden, (A) verfehlt vier Aktionen, (C) nimmt Guard-Brechern ihren Zweck. Es überwiegt (B).
*Falsifikation:* (1) *Kein Defekt ohne Regel:* widerlegt – 99 % weniger Schaden für 4 s. (2) *Option falsch:* der Text
des Clients und die Zeile 3673, beide unbelegt. (3) *Ausgeliefert, und nichts ändert sich?* Wenn kein Gegner Guard
zieht.

*Flächen um dich (A1429):* Eine Fläche ohne Ziel, deren Wirktext Gegnern um dich einen Angriff zufügt („Delivers an attack … to all nearby
enemies“), ist ein Angriff und zählt nur Gegner, die sie nach diesen Regeln treffen darf; „AoE usage: Off“ sperrt sie. RSR stuft sonst jede
Aktion ohne Gegnerziel mit mehr als 5 y als freundlich ein und fragt dann nach Mitgliedern statt nach Gegnern. Die meisten solchen Flächen
trägt die Einstellung ihrer Aktion schon von Hand als Angriff; Orogeny des Kriegers (6 y), Rampage der Tanks (10 y) und Backlash der Viper
fehlten. Orogeny kostet 10 % der eigenen LP, Rampage gibt 25 % mehr genommenen Schaden für 10 s: Beide gingen, sobald irgendein Gegner in 5 y
stand, auch wenn jeder dort unter Guard oder unverwundbar war. *Preis:* keiner gefunden; ein Gegner in Reichweite, der Schaden nimmt,
löst sie weiter aus. *Falsifikation:* (1) *Kein Defekt?* widerlegt, der freundliche Pfad liest Guard nicht. (2) *Option falsch?* Eine Fläche, die
auch heilt, verlöre ihre Heilung; keine der Aktionen mit diesem Satz heilt die Gruppe. (3) *Es ändert sich nichts?* Solange ein anderer
Gegner daneben steht.

*Unbelegt:* wann das Spiel 3673 statt 3054 vergibt. *Preis, wenn 3673 schwächer schützt:* RSR hielte einen Angriff auf
ein Ziel zurück, das ihn größtenteils nähme. Der Text beider Zeilen ist gleich; ohne Beleg für einen Unterschied gelten
beide als Guard.

*Unverwundbare Ziele:* Unter Hallowed Ground („Impervious to most attacks.“) geht Schaden ins Leere. Solange
„Ignore invincibility in PvP" aus ist (ab Werk), lässt RSR solche Ziele aus.
*Keine Unverwundbarkeit (A1344):* Zwei Zustände der mitgelieferten Liste verhindern den Schaden nicht und stehen deshalb nicht
mehr darin; wer sie selbst einträgt, behält sie.
- *Relentless Rush* (3052) der Revolverklinge mindert den Schaden um 25 % für 4 s (Aktionsblatt 29130). Sie ist ein Ziel wie
  jedes andere – gerade dann steht sie mitten unter ihren Gegnern.
- *Undead Redemption* (3039) des Dunkelritters: „Most attacks cannot reduce your HP to less than 1“, und seine
  Waffenfertigkeiten heilen ihn 10 s lang um ihren vollen Schaden (Eventide, Aktionsblatt 29097). Schaden senkt seine LP
  und nimmt die Heilung wieder weg; am Ende tötet ihn ein Treffer, wenn er niedrig gehalten wurde. RSR greift ihn an, wo
  kein anderer Gegner in Reichweite der Aktion steht, sonst zuerst die anderen, die sterben können. Endet der Zustand, bevor
  die Aktion trifft, zählt er wie jeder. Eine Hinrichtung (Marksman's Spite, Meteodrive, Seiton Tenchu, Zantetsuken) geht nie
  auf ihn, solange er hält: Bei 1 LP sähe jede wie ein sicherer Kill aus, und die Leiste wäre verloren.

*Optionen, Undead Redemption:* (0) auslassen: Er heilt sich mit jeder Waffenfertigkeit voll, und der Kill nach Ablauf geht
verloren. (A) wie jedes Ziel: Bei 1 LP zieht er als Ziel mit den wenigsten LP jeden Angriff auf sich, 10 s lang ohne Kill,
während ein anderer stürbe. (B) gebaut: hinter die übrigen. *Preis:* Stehen andere in Reichweite, heilt er sich
ungestört. *Falsifikation:* (1) *Kein Defekt:* widerlegt, der Text sagt Schaden zu. (2) *Option falsch:* wenn das Halten auf
1 LP mehr Kills bringt als Schaden auf andere; ohne Mitschnitt unbelegt. (3) *Ausgeliefert, und nichts ändert sich?* Wenn
„Ignore invincibility in PvP" an ist, ändert sich nur die Rangfolge und die Hinrichtung.

## PvP: Bewegung

*Was gilt (A756):* Jede PvP-Aktion, die dich bewegt, trägt ihre Bewegungsart wie in PvE (`03-universal.md`,
„Welche Aktion bewegt, sagen die Blätter"). Erkannt wird sie am Merkmal `AffectsPosition` im Aktionsblatt; PvP-Elusive
Jump (29494, „Executes a jump to a location 15 yalms behind you“) trägt es nicht und gehört dennoch dazu. Damit gilt
„Only use damaging gap closers within this distance" (ab Werk 3 Yalm, die Grenze eingeschlossen) auch in PvP, und mit
„Check where movement actions land" (ab Werk an, A934) wird der Landepunkt geprüft.
- *Sprung auf das Ziel mit Schaden* (`HostileMovingAttack`): Onslaught, Primal Rend, Plunge, Rough Divide, High Jump,
  Forked Raiju, Fleeting Raiju, Hissatsu: Soten, Intervene, Seraph Strike, Crimson Cyclone und Corps-a-corps (Rotmagier,
  3.000 Potenz, bis 25 y).
- *Sprung zu einem Gruppenmitglied* (`FriendlyMovingForward`): Guardian.
- *Zu Freund oder Feind* (`HostileFriendlyMovingForward`): Thunderclap, Slither, Icarus und Aetherial Manipulation
  (Schwarzmagier; „Rush to a target's side“, Freund oder Feind). Kandidaten sind Mitglieder und Gegner (Konzept 03, „Sprung zu einem Ziel auf den Befehl“).
- *Fester Sprung nach vorn* (`FixedDistanceMoveForward`, Weite aus dem Wirktext): En Avant 10 y, Smudge, Hell's Ingress
  und Epicycle je 15 y.
- *Fester Sprung zurück:* Elusive Jump 15 y.
- *Rückwärtsschritt mit Angriff* (`HostileAttackBackstep`): Displacement 15 y, Repelling Shot 10 y. Als
  `HostileMovingAttack` prüfte RSR bei Repelling Shot den Punkt am Ziel statt 10 y hinter dir (A756).
- *Ort am Boden* (`GroundTargetMove`): Shukuchi.
- *Zu einem gelegten Objekt* (`ObjectBasedMovement`): Regress und Retrograde, die Rückkehr zum Hellsgate oder Pole Star,
  die Hell's Ingress und Epicycle am Ausgangspunkt hinterlassen; RSR misst den Weg zum Objekt dieser Art
  (`ObjectBasedMovementObjectOID`).

*Wie die Grenze greift:* Der Typ allein begrenzt nicht; die Zielwahl für `HostileMovingAttack` filtert nur Lebende
(A358). Die Grenze sitzt deshalb wie bei Intervene in PvE in der Basis jeder dieser Aktionen
(`setting.CanTarget = GapCloserAllowed(…)`), für jede PvP-Rotation und jeden Pfad. Ausnahme Hissatsu: Soten: Die
Samurai-Rotation hat den Schalter „Allow Hissatsu Soten to be used on any target regardless of distance", und der Text
der Grenze nimmt solche Schalter aus; dort prüft die Rotation die Grenze an ihrer übrigen Aufrufstelle. Mit dem Typ
allein spränge der Weißmagier mit Seraph Strike aus 20 y in die gegnerische Gruppe. Limit Breaks, die dich auf ihr Ziel
tragen (Meteodrive, Seiton Tenchu, Zantetsuken, World-swallower; erkannt am Wirktext: „Rushes target",
„charges forward", „jumping … attack"), gehen ebenso nur innerhalb der Grenze. Die Messung: „PvP: Prüfmittel“.

*Im Kampf:* Paladin, Krieger, Dunkelritter, Revolverklinge, Weißmagier, Dragoon, Ninja, Samurai, Beschwörer und
Rotmagier springen mit dem Schaden ihres Sprungs nur aus der Nähe (ab Werk bis einschließlich 3 y), auf „Move Forward"
oder auf deinen Tastendruck – nicht aus bis zu 25 y, sobald die Aktion bereit ist, mitten in die gegnerische Gruppe;
ebenso Mönch, Ninja, Samurai und Viper mit ihrem stürmenden Limit Break.
*Preis:* Ein Nahkämpfer, der weiter weg steht, verliert den Schaden des Sprungs, bis er herangeht; Forked Raiju und
Fleeting Raiju bringen ihren Stun erst aus der Nähe. Die stürmenden Hinrichtungen gehen nur aus der Nähe: Ein Ziel mit
erfüllter Bedingung außerhalb der Grenze – Kuzushi (4 s, mit Mineuchi bis 6 s), unter 50 % LP für Seiton Tenchu, tödlich
für Meteodrive – bleibt am Leben, bis du herangehst oder die Grenze hebst. Kuzushi trägt auch ein Fernkämpfer, der dich
aus 25 y unter Hissatsu: Chiten trifft; ihn erreicht Zantetsuken in dieser Zeit meist nicht. Er wählt die Grenze selbst.
*Grund:* seine Spielweise (CLAUDE.md, „Spielweise“:
„Nichts empfehlen, was ihn für Schaden aus einer sicheren Position holt“); sie gilt in PvP wie in PvE.
*Optionen:* (0) Nullvariante: der Typ allein – der Weißmagier spränge mit Seraph Strike aus 20 y in die gegnerische
Gruppe. (A) Sprünge mit Schaden nur auf Befehl: Auch aus 0 y fiele ihr Schaden aus. (B) Gebaut: die Grenze in der Basis
jeder Aktion, ab Werk 3 y, Schalter einer Rotation ausgenommen. *Abwägung im Kampf:* (B) stärkt: Kein Sprung holt dich
für Schaden aus der Stellung, und aus der Nähe geht er. Schwäche: der *Preis* – Schaden und Stun aus der Ferne,
Hinrichtungen außerhalb der Grenze. Chance: Er wählt die Grenze selbst. Bedrohung: Kuzushi an einem Fernkämpfer in 25 y,
den Zantetsuken in dieser Zeit meist nicht erreicht. (0) springt in die Gruppe, (A) verliert den Sprungschaden auch am
Ziel. Es überwiegt (B). *Falsifikation:* (1) *Kein Defekt ohne Grenze:* widerlegt durch S3 und Seraph Strike aus 20 y.
(2) *Option falsch:* der *Preis*, benannt. (3) *Ausgeliefert, und nichts ändert sich?* Mit hochgesetzter Grenze, dem
Schalter für Hissatsu: Soten, auf „Move Forward“ oder auf deinen Tastendruck.

*Bewegungsbefehle (A1349):* „Move Forward“ und „Move Back“ bewegen dich in PvP mit jedem Job, der eine Aktion dafür hat; eine
Stelle in der Basis aller Rotationen liest dazu die Bewegungsart jeder PvP-Aktion.

| Befehl | Aktion |
|---|---|
| Vor, Fähigkeit | PLD Intervene · WAR Onslaught · DRK Plunge · GNB Rough Divide · MNK Thunderclap · DRG High Jump · NIN Shukuchi · SAM Hissatsu: Soten · RPR Hell's Ingress · VPR Slither · DNC En Avant · BLM Aetherial Manipulation · SMN Crimson Cyclone · RDM Corps-a-corps · PCT Smudge · WHM Seraph Strike · AST Epicycle · SGE Icarus |
| Vor, GCD (Ziel weiter als 5 y) | WAR Primal Rend · NIN Forked Raiju und Fleeting Raiju, wo ihre Bedingung steht |
| Zurück | DRG Elusive Jump · BRD Repelling Shot · RDM Displacement · RPR Regress und AST Retrograde, zurück zum Ausgangspunkt der eigenen Bewegung nach vorn |
| Keine Aktion | Vor: BRD, MCH, SCH. Zurück: alle übrigen |

- *Ziel nach vorn:* zuerst dein angewähltes Ziel (bei Aktionen zu Freund oder Feind zuvor ein Mitglied als Fokusziel), sonst
  das fernste im Kegel vor dir, den „Movement target angle“ einstellt – sein Text verspricht das. Ohne beides bleibst
  du stehen: Ein Sprung nach hinten oder zur Seite wäre kein „Vor“.
- *Ladungen und stehende Wirkungen* halten einen Befehl nicht auf: Er nimmt die letzte Ladung, und En Avant geht unter En
  Avant. „Only use damaging gap closers within this distance“ gilt für Befehle nicht, wie sein Text sagt.
- *Knopf trägt eine andere Aktion:* Wird Shukuchi unter Three Mudra zu Doton, Elusive Jump zu Wyrmwind Thrust oder Crimson
  Cyclone zu Crimson Strike, geht nichts – die Folgeaktion bewegt nicht.
- *Slither* geht nicht unter Hardened Scales: Der Wirktext sperrt dort jede Bewegung.
- *Guardian* gehört nicht dazu: Er zieht dich zu einem Mitglied, um dessen Schaden zu nehmen, und bleibt Schutz.
- *Displacement* braucht einen Gegner in 5 y, Repelling Shot in 10 y; ohne ihn hat der Job keinen Rückzug.
*Optionen:* (0) Nullvariante: Der Befehl bewegt nur Dragoon, Samurai und Beschwörer; wer flüchten oder nachsetzen will, sieht
nichts. (A) Je Rotation ein eigener Eintrag: achtzehn Kopien derselben Regel, und jede neue Rotation vergisst sie. (B) Gebaut:
eine Stelle in der Basis über die Bewegungsart. *Abwägung im Kampf:* (B) stärkt Flucht und Nachsetzen bei jedem Job. Schwäche:
Der Befehl verbraucht Ladung und Schaden der Aktion, bei Onslaught auch 10 % der LP; er kommt von dir. Bedrohung: ein Sprung in
die gegnerische Gruppe; den Weg wählst du, und „Check where movement actions land“ prüft den Ort. Es überwiegt (B).
*Falsifikation:* (1) *Kein Defekt:* widerlegt, vierzehn dieser Aktionen rief keine PvP-Rotation auf. (2) *Option falsch, weil die
Rotation das Ziel besser wählt:* Sie wählt nach LP, nicht nach Richtung, und sprang auch nach hinten. (3) *Ausgeliefert, und
nichts ändert sich:* ohne Ziel vor dir, ohne Ladung, unter Bind bis Purify („PvP: Gemeinsame Aktionen“, *Purify*).

## PvP: Limit Break

*Was gilt (A756):* In PvP ist der Limit Break persönlich: jeder Job hat einen eigenen, die Leiste füllt sich je Spieler
(Job-Guide: „Gauge Charge Time" 60 bis 135 s). Die Basisklasse jedes Jobs führt ihn (`LimitBreakPvP`); der
Fähigkeitspfad fragt in PvP den Limit Break des Jobs, sobald die Leiste voll ist (das Spiel lässt ihn vorher nicht zu),
mit einer Bedingung je Art:
- *Hinrichtung eines Ziels:* Marksman's Spite (40.000), Meteodrive (12.000 und 12.000 nach 3 s): nur, wenn die Potenz
  das Ziel tötet, gemessen an seinen LP samt Barriere; die Potenz aus dem Wirktext des Clients. Meteodrive, Seiton
  Tenchu und Zantetsuken tragen dich auf ihr Ziel und gehen nur innerhalb der Grenze für Sprünge („PvP: Bewegung“).
  Seiton Tenchu: auf ein Ziel unter 50 % LP („incapacitating foes whose HP is below 50%"). Zantetsuken: auf ein Ziel mit
  Kuzushi („deals damage equal to 100% of their maximum HP"), sonst nicht. Kuzushi trägt der Gegner, der dich unter
  Hissatsu: Chiten trifft; Mineuchi verlängert es auf bis zu 6 s und betäubt. Zantetsuken wählt sein Ziel unter den
  Gegnern mit Kuzushi (`TargetStatusNeed`, A761), nicht das Ziel der Zielart, das Kuzushi oft nicht trägt: Prüfte RSR
  Kuzushi erst an diesem Ziel, ließe es den sicheren Kill an einem anderen aus.
  *Zantetsuken und Barrieren (A1492):* Der Schaden beträgt die maximalen LP des Ziels, keine Minderung senkt ihn, eine
  Barriere fängt ihn ab (consolegameswiki, „Guard (PvP)“, 24.12.2026 wörtlich gelesen; Community-Quelle). Ein Ziel, dessen
  LP und Barriere zusammen über seinen maximalen LP liegen, überlebt. Es scheidet deshalb als Ziel aus, und ein anderer
  Gegner mit Kuzushi bekommt den Schlag. Preis: Fällt die Barriere erst nach Ablauf von Kuzushi, bleibt die Leiste voll.
  *Meteodrive tötet mit 24.000 (A1492):* Beide Teile zählen, denn das Ziel kann den zweiten nicht abwenden: Es handelt
  unter dem Zustand 3 s lang gar nicht (Statusblatt 3174: „Unable to move or execute actions.“). Nichts entfernt ihn, und der
  volle Schaden trifft auch ein Ziel unter Guard (beides consolegameswiki, „Meteodrive (PvP)“, 24.12.2026 wörtlich gelesen;
  Community-Quelle). Recuperate und Guard des Ziels scheiden damit aus. *Optionen:* (0) 24.000, geltend. (A) nur 12.000: ließe jedes
  Ziel zwischen 12.000 und 24.000 LP leben. (B) 12.000, sobald ein gegnerischer Heiler nahe steht: Der steht in fast jedem
  Mannschaftskampf nahe, also käme es (A) gleich. *Preis von (0):* Heilt ein Mitspieler das Ziel in den 3 s über den Rest, überlebt
  es; es war dann 3 s ausgeschaltet, und deine Gruppe konnte es derweil treffen. *Falsifikation:* (1) *Kein Defekt:* trifft zu, die
  Regel stimmt. (2) *Option falsch:* wenn das Ziel doch handeln kann; dann hält Recuperate (16.000) es am Leben, und es
  gälte 12.000. Das Statusblatt schließt es aus. (3) *Ausgeliefert, und nichts ändert
  sich:* gewollt.
- *Angriff oder Hilfe (A1496):* RSR stuft eine Aktion nach dem Blatt ein: Was ein Mitglied als Ziel erlaubt oder kein Ziel
  braucht und weiter als 5 y wirkt, gilt als Hilfe und sucht Mitglieder statt Gegner. Der Wirktext geht vor: Was Gegnern um
  dich oder in einer Linie schadet oder sie lähmt (Relentless Rush, Honing Dance, Tenebrae Lemurum, Contradance, Eventide),
  dazu Southern Cross und Summon Bahamut, ist ein Angriff. Als Hilfe eingestuft, ging Southern Cross auf ein
  beliebiges Mitglied, auch bei voller Gesundheit und ohne Gegner in Reichweite, Summon Bahamut an den Platz der Gruppe, und
  Eventide zählte Mitglieder in der Linie. Salted Earth bleibt Hilfe: Es ist eine Zone zu deinen Füßen, und die Rotation
  verlangt selbst einen Gegner.
- *Auf ein Ziel gerichtet* (das Blatt erlaubt ein feindliches Ziel mit Reichweite): World-swallower, Afflatus Purgation,
  Primal Scream: auf ein Ziel, das sie in jedem Fall trifft.
- *Southern Cross (A1496):* ein Kreuz (Arme 15 y lang, 6 y breit) unter einem Gegner oder Mitglied; Schaden an Gegnern und Heilung
  der Mitglieder je 12.000, in der Mitte je 24.000 (Aktionsblatt 41498). Beides ist in PvP dasselbe Maß, eine Potenz ist ein LP. Es geht zuerst
  auf ein Mitglied in der kritischen Klasse. Sonst entscheidet, was in der Mitte ankommt: je Gegner 24.000 mal dem
  Anteil, den seine Zustände durchlassen, je Mitglied, was ihm fehlt, höchstens 24.000. Ohne Gegner in Reichweite geht es nur, wenn
  dieser Betrag 24.000 erreicht. Gezählt wird nur die Mitte (3 y um das Ziel): Wohin die Arme zeigen, sagt keine
  Quelle (unbelegt). Die Heilung kommt nach der Aktion an ([Wiki](https://ffxiv.consolegameswiki.com/wiki/Southern_Cross_(PvP))); wer bis dahin fällt oder wegläuft, bekommt sie nicht.
- *Summon Bahamut und Summon Phoenix (A1496):* Bahamut trifft beim Erscheinen Gegner in 15 y mit 20.000 und geht dorthin,
  wo die meisten Gegner stehen, ab Werk bei einem. Phoenix heilt beim Erscheinen Mitglieder in 15 y (4.000 über Zeit, dazu 16.000 unter 25 % LP
  oder am Ende); sein Schaden sucht sich Gegner in 30 y selbst. Er geht deshalb dorthin, wo er die meisten Mitglieder
  erfasst, sobald ein Gegner in Reichweite steht.
- *Kreis um dich:* Relentless Rush (6 y), Tenebrae Lemurum (10 y), Contradance (15 y), Celestial River (15 y), Seraphism
  (30 y): wenn im Radius des Blatts so viele Gegner stehen, wie die Einstellung „AoE Count“ der Aktion verlangt, ab Werk
  einer (A1348). Einer genügt, weil jeder dieser Limit Breaks auch gegen einen Gegner seinen vollen Teil für dich hat –
  Schaden je Ziel, eigene Verstärkung, Kontrolle – und eine volle Leiste, die auf einen dritten Gegner wartet, nicht weiter
  lädt; wer Gruppen abwarten will, stellt die Zahl höher.
- *Sky High (A1497):* 4 s nicht anvisierbar, dann Sky Shatter mit 16.000 in 10 y (32.000 in 5 y) und eine Barriere von
  24.000 für 10 s. Schaden und Schutz kommen immer zusammen; ganz genutzt sind sie, wenn dich jemand angreift. Es geht
  deshalb bei einem Gegner im Radius von Sky Shatter, wenn ein Gegner dich zum Ziel hat oder ein zweiter im Radius steht,
  dessen Schaden die ungenutzte Barriere aufwiegt. Auf niedrige LP zu warten bringt nichts: Ausweichen und Barriere sparen
  bei jedem LP-Stand gleich viel. Als Schutz geht es wie Phalanx (*Schutz*).
- *Zone zu deinen Füßen:* Advent of Chocobastion (8 y; stößt Gegner in 15 y zurück, die Zone mindert den Schaden der
  Mitglieder darin um 25 % und stärkt ihre Heilung um 25 %, 15 s). Danach ist Star Prism frei: 16.000 Schaden aus 25 y, 16.000
  Heilung und 10 % mehr Schaden für die Mitglieder. Es geht deshalb (A1496), wenn in der Reichweite von Star Prism so viele Gegner stehen, wie
  „AoE Count“ verlangt, ab Werk einer – nicht erst bei einem Gegner in 8 y, denn dort steht ein Magier ungern. Eine eigene
  Bedingung als Schutz braucht es nicht: Die volle Leiste geht mit Beginn des Gefechts, und die Zone liegt dann um dich. Preis: Stehst du
  allein weit hinten, schützt sie nur dich.
- *Eventide (A1497):* eine Linie von 30 y vor und hinter dir (6 y breit) mit 8.000 bis 24.000, je voller deine LP; danach
  stehst du bei 1 LP, Undead Redemption hält dich 10 s am Leben, und jede Waffenfertigkeit heilt dich um ihren Schaden.
  Volle LP bringen also 16.000 mehr je Gegner und kosten alle LP. Ertrag und Preis wachsen mit deinen LP gleich
  [Schätzung: gleichmäßiger Anstieg; der Wirktext nennt nur die Enden], deshalb hängt die Antwort nicht am LP-Stand: Für
  Schaden geht es nur, wenn die Gegner in der Linie zusammen 16.000 mal ihrem Anteil am Schaden mindestens auf deine
  maximalen LP bringen – bei 60.000 LP vier Gegner –, und mindestens die Zahl aus „AoE Count“ (ab Werk 3) dort steht.
  Darunter bleibt es Schutz: Bei wenig LP kostet es fast nichts, und die Heilung bleibt. Als Schutz geht es nur mit einem
  Gegner in Reichweite deiner Waffenfertigkeiten, sonst stündest du nach 10 s noch bei 1 LP.
- *Verstärkung nur für dich* (kein Radius im Blatt): Final Fantasia, Soul Resonance: im Kampf mit einem Gegner in
  Reichweite der Rotation.
- *Schutz:* Phalanx, Mesotes, Sky High, Eventide: wo die Schwelle von Guard erreicht ist und Guard nicht reicht („PvP:
  Wechselwirkungen und Synergien“, *Schutz-Limit-Break und Guard*); Phalanx und Mesotes außerdem, wenn du in der kritischen Klasse stehst (effektive Gesundheit höchstens
  „HealthForDyingTanks“, Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“). Sky High und Eventide
  gehen, wenn eine von beiden Bedingungen gilt, ihre eigene oder die des Schutzes.

Die Aktionen, die ein Limit Break freischaltet (Blade of Faith, Disesteem, Star Prism, Flare Star …), führen die
Rotationen schon. Der Limit-Break-Pfad greift deshalb nur, solange der Knopf einen Limit Break der Leiste trägt: den
eigenen oder einen, dessen Wirktext die volle Leiste verlangt (Summon Phoenix nach Summon Bahamut), nicht eine
Folgeaktion (A760). Sonst drückte er Terminal Trigger sofort nach Relentless Rush (Ende der Schadensminderung und des
Schadens über Zeit nach weniger als 4 s) oder Sky Shatter mitten in Sky High (Ende der Unerreichbarkeit, gerade wenn sie
als Flucht diente); beide lösen sich am Ende von selbst aus.

*Optionen, Sky High und Eventide:* (0) beide für Schaden, sobald Gegner im Bereich stehen: Eventide nimmt dir bei drei
Gegnern bis zu 60.000 LP für 48.000 Schaden mehr, und die Leiste fehlt, wenn Guard nicht geht. (A) beide nur als Schutz: Die
volle Leiste liegt, solange dich niemand bedrängt, und Sky High verliert Einsätze, die denselben Schutz gebracht hätten. (B)
Gewählt: je Limit Break, wann sein ganzer Wert ankommt. *Preis von (B):* Wer nie an die Schwelle von Guard kommt, drückt
Eventide in kleinen Gefechten nicht. *Falsifikation:* (1) *Kein Defekt:* widerlegt, die Rechnung zu Eventide. (2) *Option
falsch:* wenn du nach Eventide deine Waffenfertigkeiten nicht triffst (Stun, Gegner läuft weg); dann bleibt Recuperate. (3)
*Ausgeliefert, und nichts ändert sich?* Bei Sky High nur, wenn dich niemand anvisiert und nur einer im Radius steht.

*Optionen, Southern Cross:* (0) nur auf Gegner: ein Mitglied in der kritischen Klasse fällt, während 24.000 Heilung bereitliegen. (A) nur auf
Mitglieder: Die Leiste wartet auf Not und lädt derweil nicht. (B) Gewählt: Not zuerst, sonst der größere Betrag in der Mitte.
*Falsifikation:* (1) *Kein Defekt:* widerlegt, siehe *Angriff oder Hilfe*. (2) *Option falsch:* wenn die Heilung zu spät kommt; dann
bleibt der Schaden an Gegnern, die in der Mitte neben dem Mitglied stehen. (3) *Ausgeliefert, und nichts ändert sich?* Nur
wenn die Leiste nie voll wird.

*Optionen:* (a) Nullvariante, der Spieler drückt ihn selbst; (b) sobald bereit, ohne Bedingung; (c) Bedingung je Art.
(b) verschwendet die Hinrichtungen auf volle Ziele und die Flächen ins Leere. (a) ist für ihn, der PvP selten spielt,
der Verlust des stärksten Knopfs. Gewählt: (c). Drückt er ihn selbst, fängt RSR ihn nicht ab
(„PvP: Abfangen eigener Tastendrücke“).
*Abwägung im Kampf:* (c) stärkt: Eine Hinrichtung geht nur, wo sie tötet, eine Fläche nur, wo ein Gegner steht.
Schwäche: Ein Ziel, das nach dem Tastendruck Schutz zieht, überlebt. Chance: Der gemessene
Schaden je Potenz folgt den Minderungen und Verstärkungen des Gebiets. Bedrohung: Southern Cross auf ein
Mitglied ist für den Schaden verloren, und umgekehrt. (a) verliert den stärksten Knopf, (b) verschwendet ihn. Es überwiegt
(c). *Falsifikation:* (1) *Kein Defekt, weil er ihn selbst drückt:* widerlegt durch O1, dasselbe Optimum wie in PvE, und
den Verlust des stärksten Knopfs (*Optionen*). (2) *Option falsch:* Eine Hinrichtung träfe ein Ziel
unter Rampart, das überlebt; seine Zustände zählen mit (*Schaden je Potenz (A759)*). (3) *Ausgeliefert, und nichts
ändert sich?* Solange die Leiste nicht voll ist, der Knopf eine Folgeaktion trägt oder kein Ziel die Bedingung seiner
Art erfüllt.

*Schaden je Potenz (A759):* Die Potenz einer Hinrichtung wird mit dem Schaden je Potenz verrechnet, den deine eigenen
schlichten Treffer im Gebiet gezeigt haben (`OwnHitWatch.DamagePerPotency`, für jeden Job gemessen, A507). Darin stecken
deine Verstärkungen; die Minderung jedes getroffenen Ziels ist herausgerechnet. Treffer auf ein Ziel unter Guard zählen in PvP nicht mit: 99 %
weniger für 4 s sind kein Maß für die übrigen Ziele. Vor dem ersten gemessenen Treffer gilt 1 Potenz = 1 LP.
Der Faktor des einzelnen Ziels kommt aus seinen Zuständen („PvP: Wechselwirkungen und Synergien“, *Effektive Gesundheit*): Ein Ziel unter
Rampart (−50 %) zählt doppelt, und eine Hinrichtung, die es überlebte, geht nicht.
*Preis:* Eine Minderung, die das Ziel erst nach dem Tastendruck zieht, kennt niemand.

## PvP: Abfangen eigener Tastendrücke

*Was gilt (A756):* „Intercept your action presses" gilt in PvP wie in PvE: Ein gedrückter Jobknopf geht in die
Warteschlange, und RSR setzt ihn an der nächsten passenden Stelle ein. Ausgenommen sind die gemeinsamen Aktionen Guard,
Purify, Recuperate, Elixir und Sprint, dazu jeder Limit Break (Upstreams Sperre für Limit Breaks im Abfangen, A629): Sie
gehen, wie du sie drückst. In der Warteschlange warteten sie auf das nächste Webfenster, ein Guard gegen einen
angekündigten Burst um bis zu einen GCD. Upstream nahm PvP als Ganzes aus (Zusatz „(PvE only)“ vom 11.08.2025, ohne
Grund im Commit; A756).

*Optionen:* (0) Nullvariante: Upstreams Ausschluss – in PvP wirkt die Einstellung nicht; einen Grund nennt der Commit
nicht (A756). (A) Gebaut: Sie gilt, die gemeinsamen Aktionen und jeder Limit Break gehen, wie gedrückt. (B) Alles
abfangen, auch Guard: Guard wartete gegen einen angekündigten Burst bis zu einen GCD. *Abwägung im Kampf:* (A) stärkt:
Eine gedrückte Jobaktion geht an der nächsten passenden Stelle wie in PvE, ohne die Rotation zu brechen. Schwäche: Was
das Abfangen in PvP bringt, zeigt keine Partie. Chance: dasselbe Verhalten in beiden Modi (O3). Bedrohung: Eine
Jobaktion, die du gegen einen Burst drückst, wartet auf die nächste passende Stelle; nur die gemeinsamen Aktionen und
der Limit Break gehen sofort. (0) schließt PvP ohne technischen Grund aus, (B) verspätet Guard. Es überwiegt (A).
*Falsifikation:* (1) *Kein Defekt mit Upstreams Ausschluss:* widerlegt durch V1 – eine Einschränkung nur aus technischer
Notwendigkeit, und Upstream nennt keine. (2) *Option falsch:* die Bedrohung, benannt. (3) *Ausgeliefert, und nichts
ändert sich?* Mit „Intercept your action presses“ aus.

## PvP: Jobs

Befunde je Job (Rotationen `<JOB>_Default.PVP.cs` in den Jobordnern, gegen den Job-Guide vom 13.11.2026). Die Rotationen
sind Prioritätslisten von Upstream; was hier nicht steht, ist geprüft und ohne Befund.
- *Gelehrter:* Deployment Tactics prüft Biolysis (3089) am Ziel, nicht als Zustand des Spielers, der ihn nie trägt.
- *Rotmagier:* Enchanted Zwerchhau und Enchanted Redoublement führen die Schadenszustände auf dem Ziel (3238, 3239)
  weder als Zustand des Spielers (`StatusProvide`), den er nie trägt, noch auf der Seite des Ziels: Dort hielte die
  Prüfung die Kombo an, solange der Schaden des vorigen Durchgangs noch läuft.
- *Paladin:* Holy Sheltron ist eine Barriere (8.000) für 4 s; bleibt sie stehen, schlägt sie mit 150 % ihres Rests auf
  Gegner in der Nähe und gibt 15 % Schaden. Jede Seite des Ausgangs nützt. Sie geht deshalb im Kampf, nicht erst, wenn RSR
  Abwehr verlangt, sobald (A1495) ein Gegner dich zum Ziel hat – seine Treffer verbrauchen die Barriere, 8.000 LP alle 16 s –
  oder einer im Radius des Ausbruchs steht. Der Radius, 6 y, steht in der zweiten Zeile „Holy Sheltron“ des Aktionsblatts
  (29068); die Nahkampfreichweite von 5 y ließ einen Gegner zwischen 5 und 6 y aus und jeden Fernkämpfer, der dich beschießt.
  Preis: Der Ausbruch folgt 4 s später; wer bis dahin wegläuft, wird nicht getroffen. Smite, eine Rollenaktion der
  Nahkämpfer, setzt die Paladin-Rotation nicht ein; ihr Shield Smite ist eine eigene Aktion.
- *Viper, Snake Scales und Backlash (A1499):* Snake Scales (30 s Abklingzeit) halbiert 4 s lang den Schaden, gibt eine Barriere
  von 4.000 und hält Bannzustände ab; danach oder auf Knopfdruck trifft Backlash alle in 6 y mit 12.000 und heilt die
  Hälfte des Schadens. Ist die Barriere verbraucht, sind es 18.000 in 6 y und 12.000 bis 15 y. Der Preis: 4 s kannst du dich nicht bewegen.
  - *Befund:* RSR setzte beides nie ein, und unter Hardened Scales griff es bis zu 4 s gar nicht an, auch wenn du die Aktion
    selbst gedrückt hattest. Der Wirktext sperrt nur die Bewegung, und das Statusblatt (4096) sperrt keine Aktionen.
  - *Snake Scales* geht, wenn ein Gegner dich zum Ziel hat und einer in 6 y steht: Minderung und Gegenschlag zählen beide. Steht
    keiner so nah, geht es nur, wenn Guard auf Abklingzeit ist und dein LP-Verlauf dich innerhalb der 4 s in die kritische Klasse
    bringt; sonst hielte es dich vor Fernkämpfern fest, ohne zu treffen.
  - *Backlash* geht vor dem Ablauf nur, wenn ein Gegner in 6 y steht und das Warten nichts mehr bringt: Die Barriere ist verbraucht
    (höchster Schaden), niemand greift dich mehr an, oder der Schlag tötet. Sonst kommt er nach 4 s von selbst, mit derselben Wirkung.
  - *Rattling Coil* (45 s) setzt Uncoiled Fury und Snake Scales zurück. Es geht, wenn Snake Scales lädt und keine Ladung Uncoiled
    Fury mehr da ist; vorher genügte eine verbrauchte von zweien, und die zweite verfiel. Solange Rattling Coil bereit ist, hält
    RSR die letzte Ladung nicht zurück: Uncoiled Fury bringt mit seinen beiden Folgeaktionen 16.000 je GCD, die Kombo 5.000 bis 11.000.
  - *Optionen:* (0) nichts: Alle 30 s bleiben 12.000 Schaden, 6.000 Heilung und die halbe Wucht von 4 s Beschuss liegen. (A) sobald
    bereit: hält dich auch auf dem Anmarsch fest. (B) nur unter einer LP-Schwelle: Der Gegenschlag fällt dann selten an. (C)
    gebaut. WrathCombo überlässt Snake Scales dem Spieler [Schätzung: wegen der Bewegungssperre; ein Grund steht dort nicht].
  - *Preis:* Läuft der einzige Gegner weg, stehst du bis zu 4 s, und der Schlag geht ins Leere.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt, keine Stelle rief Snake Scales auf. (2) *Option falsch:* wenn das Festhalten
    öfter tötet, als die Minderung rettet; unter ihr trifft dich die Hälfte, und Guard bleibt möglich (A1343). (3) *Ausgeliefert,
    und nichts ändert sich?* Wenn dich niemand anwählt oder du nur aus der Ferne kämpfst.
- *Samurai, Hissatsu: Chiten und Mineuchi (A1500):* Chiten (24 s Abklingzeit) senkt 4 s lang den Schaden um 33 %, gibt je
  erlittenem Treffer 4.000 zurück und setzt Kuzushi auf den Angreifer (+25 % deines Schadens, 4 s; die Bedingung für Zantetsuken);
  dazu kommt in jedem Fall Zanshin (6.000 auf alle in 8 y, heilt den vollen Schaden). Mineuchi (16 s) trifft mit 2.000, betäubt 2 s und setzt Debana (+15 %, 4 s) oder
  verlängert Kuzushi.
  - *Befund:* Chiten ging, sobald ein Gegner in Nahkampfreichweite stand, auch wenn dich niemand angriff; Kuzushi blieb dann aus, und mit
    ihm der sichere Kill einer vollen Leiste. Mineuchi ging ab Werk nur auf ein Ziel mit Kuzushi; ohne eines blieb es den ganzen Kampf liegen.
  - *Chiten* geht, wenn ein Gegner dich zum Ziel hat. Ohne Angreifer geht es bei einem Gegner in Nahkampfreichweite nur, solange die
    Limit-Break-Leiste nicht voll ist: Dann zählt Zanshin allein (12.000 aus Schaden und Heilung), und auf den nächsten Angreifer
    zu warten bringt nur den Rückschlag. Mit voller Leiste ist Kuzushi ein Kill, und Chiten wartet auf den, der dich angreift.
  - *Mineuchi* geht zuerst auf ein Ziel mit Kuzushi. Ohne eines geht es, wenn Chiten vorbei ist und noch mindestens so lange lädt wie
    Mineuchi selbst: Dann ist es zum nächsten Kuzushi zurück und kostet nichts. Die Option für jedes Ziel lässt es sofort gehen.
  - *Optionen, Mineuchi:* (0) nur mit Kuzushi: Betäubung, 2.000 Schaden und 15 % für zwei GCDs verfallen alle 24 s, wenn dich niemand trifft.
    (A) immer sofort: fehlt dann oft, wenn Kuzushi steht. (B) auf die letzten 2 s von Kuzushi warten, weil es höchstens 6 s hält: bringt
    bis zu 2 s mehr, verliert alles, wenn das Ziel in dieser Zeit aus den 5 y läuft. (C) gebaut.
  - *Geprüft, ohne Änderung:* Hissatsu: Soten erst vor Yukikaze, wie WrathCombo es anbietet: Kaiten hält 10 s, vier GCDs; vor Gekko
    begonnen fallen drei der stärkeren Schläge hinein, vor Yukikaze zwei. Ogi Namikiri vor Meikyo Shisui: beide haben eine eigene Abklingzeit, die Reihenfolge verschiebt nichts.
  - *Preis:* Mit voller Leiste und ohne Angreifer bleiben Zanshins 6.000 liegen, bis dich jemand angreift.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt für Mineuchi am Code (`TargetStatusNeed`), für Chiten am Wirktext: Kuzushi entsteht nur
    am Treffer. (2) *Option falsch:* wenn dich fast nie jemand angreift, während die Leiste voll ist; dann verliert Chiten einen
    Einsatz je 24 s. (3) *Ausgeliefert, und nichts ändert sich?* Wenn du die Option für jedes Ziel eingeschaltet hast und immer angegriffen wirst.
- *Schnitter (A1501):* fünf Stellen, je mit eigener Regel.
  - *Perfectio* (12.000 auf alle in 5 y um das Ziel, tötet unter 25 % LP, 15 s lang verfügbar) ging nur auf ein Ziel unter der eingestellten
    Schwelle; fand sich in den 15 s keines, verfielen 12.000. Es geht jetzt auch, bevor Perfectio Parata endet, und wenn sein Schaden tötet.
  - *Letzter Stapel Enshrouded:* Communio (16.000, 1,5 s Wirkzeit) schaltet Perfectio frei, zusammen 28.000. Läufst du beim letzten
    Stapel, verbrauchte Void Reaping oder Cross Reaping ihn für 12.000. Jetzt geht zuerst Harvest Moon, solange es Ladungen hat und Enshrouded
    noch einen GCD hält: Du verlierst nichts und hast ein bis zwei GCDs Zeit, stehen zu bleiben. Danach geht der Reaping-Schlag wie bisher; länger leer zu
    warten (WrathCombo hält bis 2 s vor Ablauf an) kostet nach zwei leeren GCDs mehr, als Communio bringt.
  - *Harvest Moon* (8.000, ab 50 % LP des Ziels 12.000; heilt die Hälfte; zwei Ladungen zu 16 s) verbrauchte beide Ladungen sofort. Die letzte
    wartet jetzt auf ein Ziel, an dem es seinen Höchstwert erreicht oder das daran stirbt, oder auf den Moment, in dem niemand in Nahkampfreichweite steht. Die
    Ladungen kommen gleich schnell nach, solange nicht beide voll sind; verloren geht nichts.
  - *Plentiful Harvest* (8.000 bis 24.000 mit acht Stapeln Immortal Sacrifice, alle 60 s) ging erst ab vier Stapeln. Jeder Stapel bringt seine
    2.000 [Schätzung: gleichmäßig; der Wirktext nennt nur die Enden], wann immer er verbraucht wird; Warten kostet nur Einsätze zu 8.000. Die Schwelle entfällt. Dafür trifft es, wo
    möglich, das Ziel mit deinem Death Warrant, das 50 % des Schadens aus 8 s noch einmal austeilt. Auf Death Warrant (24 s) wartet es, solange die Wartezeit
    unter der Hälfte seiner eigenen Abklingzeit bleibt, geteilt durch die Zahl der Getroffenen: Ein Einsatz mehr je 60 s wiegt bei zwei Getroffenen doppelt.
  - *Tenebrae Lemurum* (Limit Break) gibt rund 11 s lang den höchsten Schaden des Jobs: vier Schläge zu 12.000, Communio, Perfectio, zusammen 76.000. Es wartet auf Death Warrant,
    wenn dieser innerhalb seiner Dauer von 8 s zurück ist: Jede Sekunde Warten kostet 1.300 (76.000 in 60 s Ladezeit), jede Sekunde mehr Überdeckung bringt
    rund 3.500. Drückst du es selbst, geht es sofort.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: Stapelschwelle als Option, Plentiful Harvest nur mit Death Warrant am Ziel, Communio mit Stillstand
    bis 2 s vor Ablauf. (B) gebaut: dieselbe Kopplung, aber die Grenze aus Abklingzeit und Zahl der Getroffenen, keine leeren GCDs.
  - *Preis:* Plentiful Harvest kommt im Einzelkampf bis zu 24 s später; stirbst du vorher, fehlt es. Tenebrae Lemurum kommt bis zu 8 s später.
  - *Falsifikation:* (1) *Kein Defekt:* für Perfectio und den letzten Stapel am Code widerlegt; die übrigen sind Reihenfolge. (2) *Option falsch:* wenn das Ziel mit
    Death Warrant meist entkommt, bevor Plentiful Harvest trifft; dessen Reichweite von 15 y und der eine GCD Abstand sprechen dagegen. (3) *Ausgeliefert, und
    nichts ändert sich?* Bei ausgeschaltetem Death Warrant entfällt jedes Warten.
- *Dragoon (A1502):*
  - *Nastrond* (5.000, ab 50 % LP des Ziels 10.000) beendet Life of the Dragon, das 10 s lang deinen Schaden um 25 % und den
    erlittenen um 15 % erhöht. RSR löste es gleich nach Geirskogul aus und warf damit alle 20 s ein Viertel auf Starcross, Heavens' Thrust, Chaotic
    Spring, High Jump und einen Schlag der Kombo weg, zusammen rund 11.000. Es geht jetzt im letzten GCD von Life of the Dragon, früher, wenn es das Ziel tötet
    oder du in der kritischen Klasse stehst und die 15 % loswerden musst.
  - *Horrid Roar* (3.000 auf alle in 10 y; sie treffen dich 10 s lang halb so hart; 20 s Abklingzeit) ging bei Bereitschaft. Sein Wert ist die Minderung: Es
    geht, wenn ein Gegner in 10 y dich zum Ziel hat, auf deinen Abwehrbefehl sofort.
  - *Chaotic Spring* (9.000, übergeht Guard, heilt das Doppelte; eigene Abklingzeit 16 s) heilt mit 18.000 mehr als Recuperate und kostet keine MP. Bei
    vollen LP verfällt das; der Schlag, den es ersetzt, trifft mit 5.000 bis 8.000. Es geht, wenn dir seine Heilung fehlt, wenn es tötet oder das Ziel unter Guard steht.
  - *Preis:* Verlässt das Ziel in den 10 s die Linie von 15 y, fehlt Nastrond. Stehst du bei vollen LP und niemand greift dich an, bleiben Horrid Roar
    und Chaotic Spring liegen, zusammen rund 300 LP Schaden je Sekunde.
  - *Optionen:* (0) alles bei Bereitschaft. (A) wie WrathCombo: Schwellen je Aktion als Einstellung. (B) gebaut: Dauer, Heilmenge und Radius aus
    Status und Wirktext. High Jump wartet nicht auf Life of the Dragon: Seine 10 s Abklingzeit gegen 20 s von Geirskogul legt jeden zweiten Sprung von selbst hinein.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt am Wirktext („Life of the Dragon effect fades upon execution“). (2) *Option falsch:* wenn das Ziel in über
    der Hälfte der Fälle vor dem Ende aus der Linie ist; dann wiegt Nastronds Verlust den Gewinn auf. (3) *Ausgeliefert, und nichts ändert
    sich?* Wenn Life of the Dragon früher endet, als seine Restzeit sagt.
- *Mönch (A1504):*
  - *Riddle of Earth und Earth's Reply:* Riddle of Earth (24 s Abklingzeit) sammelt 8 s lang den Schaden, den du nimmst; Earth's Reply trifft danach alle in
    6 y mit 4.000 und einem Viertel davon und heilt dich um 8.000 und die Hälfte. RSR zündete es erst unter 80 % LP, also nach dem Schaden,
    und löste es im nächsten freien Moment wieder aus, sobald ein Gegner in Nahkampfreichweite stand: gesammelt war nichts. Jetzt
    beginnt es, wenn dich ein Gegner zum Ziel hat, und endet, wenn dich keiner mehr angreift, kurz vor Ablauf oder unter deiner LP-Schwelle. Bei 30.000 LP Schaden in
    den 8 s sind das 23.000 Heilung statt 8.000 und 11.500 Schaden statt 4.000.
  - *Rising Phoenix* (4.000 auf alle in 6 y, die nächste Waffenfertigkeit +50 %; zwei Ladungen zu 12 s) verbrauchte beide Ladungen sofort. Die letzte wartet
    jetzt auf Phantom Rush (12.000, der stärkste Schlag der Kombo); solange beide voll sind, geht eine auf den nächsten Schlag.
  - *Wind's Reply und Fire's Reply:* Wind's Reply (8.000) stößt das erste Ziel 15 y weg und legt Pressure Point darauf: Deine nächste Waffenfertigkeit
    an ihm trifft in 4 s mit 12.000 mehr. Das gestoßene Ziel erreicht nur noch Fire's Reply (8.000, 20 y, zwei Ladungen). RSR verbrauchte beide
    Ladungen vorher, und Pressure Point verfiel. Jetzt bleibt eine Ladung für Wind's Reply, Wind's Reply geht nur mit ihr oder wenn es tötet, und Fire's Reply
    geht sofort auf das Ziel mit Pressure Point. Auf ein Ziel, das kein Rückstoß bewegt, geht Wind's Reply nicht: Pressure Point entsteht dort nicht.
  - *Thunderclap* (20 y, zwei Ladungen zu 8 s) gibt dir eine Barriere von 8.000, wenn du zu einem Gegner springst, sonst dem Mitglied. RSR nutzte es nur auf Befehl.
    Es geht jetzt, wenn dich jemand angreift und ein Gegner innerhalb deiner Grenze für Sprünge steht („PvP: Bewegung“); ebenso zu einem angegriffenen Mitglied in dieser Grenze. Die letzte
    Ladung bleibt für deinen Sprungbefehl, außer du stehst in der kritischen Klasse.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: letzte Ladung für Phantom Rush, Thunderclap nach Abstand als Sprung. (B) gebaut; der Sprung über deine
    Grenze hinaus bleibt dein Befehl.
  - *Preis:* Greift dich niemand an, geht Riddle of Earth nicht (12.000 aus Schaden und Heilung je 24 s). Wind's Reply trägt das Ziel wie bisher aus deiner Reichweite.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt: Die Bedingung für Earth's Reply war im Nahkampf immer erfüllt. (2) *Option falsch:* wenn die 8 s
    selten Schaden bringen; dann verliert Earth's Reply bis zu 8 s, nicht seinen Grundwert. (3) *Ausgeliefert, und nichts ändert sich?* Bei
    Thunderclap, wenn du die Grenze für Sprünge auf 0 stellst und der Gegner nicht an dir steht.
- *Ninja (A1505):*
  - *Ein Ninjutsu je Three Mudra* (zwei Ladungen zu 15 s), dasselbe nie zweimal nacheinander. Goka Mekkyaku trifft das Ziel und alle in 8 y mit 5.000 und
    12 s lang mit 5.000 je Tick, zusammen 25.000 [Schätzung: der Wirktext nennt die Potenz wie in PvE je Tick von 3 s]; Hyosho Ranryu mit 18.000 sofort; Forked Raiju
    mit 6.000, betäubt 2 s und schaltet Fleeting Raiju (6.000, 2 s) frei. RSR nahm Forked Raiju zuerst, sobald ein Gegner innerhalb der Grenze für Sprünge stand, und
    verlor damit rund 12.000 bis 19.000 je Ladung. Jetzt: Hyosho Ranryu, wenn es tötet, dann Goka Mekkyaku, Hyosho Ranryu, Forked Raiju.
  - *Huton* (Barriere 16.000 für 10 s, Waffenfertigkeiten 20 % schneller) ging nur in der letzten Sekunde von Three Mudra, wenn nichts anderes ging. Es geht jetzt vor allem anderen,
    wenn deine LP nach ihrem Verlauf innerhalb seiner Dauer in die kritische Klasse fallen.
  - *Meisui* (8.000 und 12 s lang 5.000 je Tick) wurde von deinen LP ausgelöst, ging aber an das Mitglied, das die Zielreihenfolge nennt, ab Werk das mit den
    meisten LP. Es geht jetzt an dich.
  - *Fuma Shuriken* (8.000 aus 20 y, drei Ladungen zu 10 s) verbrauchte jede Ladung sofort, auch im Nahkampf, wo die Kombo 5.000 bis 7.000 trifft. Im Nahkampf geht es jetzt nur, wenn sonst
    eine Ladung verfiele oder es tötet; die übrigen bleiben für die Momente ohne Gegner in Nahkampfreichweite, in denen sonst nichts trifft.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: Huton immer zuerst, Three Mudra für Bunshin gesammelt, Rangfolge der Ninjutsu als Einstellung. (B) gebaut. Für Bunshin zu sammeln bringt nichts: Es
    zählt Waffenfertigkeiten, und die Ninjutsu mit dem höchsten Schaden sind Zauber.
  - *Preis:* Forked Raiju betäubt kaum noch von selbst. Huton kostet rund 25.000 Schaden, wenn der Treffer ausbleibt, den der LP-Verlauf ankündigt.
  - *Falsifikation:* (1) *Kein Defekt:* für Meisui am Code widerlegt. (2) *Option falsch:* wäre die Potenz von Goka Mekkyaku die Summe, läge es an einem Ziel mit 10.000 hinter Hyosho
    Ranryu; da dasselbe Ninjutsu nie zweimal nacheinander geht, wechseln sich beide trotzdem ab. (3) *Ausgeliefert, und
    nichts ändert sich?* Ohne Gegner innerhalb der Sprunggrenze war die Rangfolge schon so.
- *Tanks (A1506):*
  - *Paladin.* Shield Smite (8.000 im Kegel, das Ziel nimmt 10 s lang 10 % mehr Schaden, unter Guard halbiert es dessen Schutz) geht vor Confiteor und den drei Klingen
    des Limit Breaks; vorher kamen sie zuerst und trafen ohne den Zuschlag. Ihre 15 s reichen für den einen GCD. Intervene (2.000, 2 s Betäubung, 15 s, keine Ladungen) setzte die Rotation
    nie ein; es geht jetzt innerhalb deiner Grenze für Sprünge. Die letzte Ladung Holy Spirit (8.000, heilt 6.000) geht in der kritischen Klasse auch im Nahkampf, sonst bleibt sie für die Ferne.
  - *Krieger.* Onslaught und Orogeny kosten 10 % deiner aktuellen LP und treffen umso schwächer, je weniger LP du hast (500 bis 5.000, 1.000 bis 10.000). In der kritischen Klasse
    warten sie; auf Befehl springt Onslaught weiter.
  - *Dunkelritter.* Salted Earth zieht Gegner aus 10 y heran, wartete aber auf einen in Nahkampfreichweite, also darauf,
    dass das Heranziehen nichts mehr bringt; jetzt genügt einer im Radius aus dem Aktionsblatt.
    Shadowbringer kostet 12.000 LP: Es bleibt auch über seiner LP-Schwelle liegen, solange dich der gemessene Verlauf
    binnen 10 s (Dauer von Blackblood) in die kritische Klasse führt, außer unter Dark Arts, das die Mindest-LP aufhebt
    (A1513).
    Impalement (6.000 bis 12.000, heilt den ganzen Schaden) ging erst unter festen 60 % LP; jetzt, wenn seine Heilung fehlt, es tötet oder das Ziel unter Guard steht. Unter Blackblood
    (10 s, Scarlet Delirium, Comeuppance, Torcleaver mit bis zu 42.000 zusammen) geht es nur in der kritischen Klasse, weil jeder GCD dazwischen Torcleaver an den Ablauf rückt.
  - *Revolverklinge.* Rough Divide (drei Ladungen zu 14 s) gibt No Mercy: 10 % mehr Schaden für 7 s, also drei GCDs. RSR
    gab jede Ladung sofort aus, die letzte eingeschlossen; dem Bewegungsbefehl fehlte sie. Jetzt geht es
    vor Gnashing Fang und Fated Circle, deren Folge mit 36.000 und 12.000 am meisten vom Zuschlag hat, oder wenn eine
    Ladung verfiele; die letzte bleibt für den Befehl. Blasting Zone liest die Schwelle seines Höchstwerts
    aus dem Wirktext und geht auch, wenn es tötet. Heart of Corundum (10 % weniger Schaden, 12.000 Heilung unter 50 % LP
    oder nach 10 s) geht außerhalb der Abwehr nach deinem LP-Verlauf statt unter festen 30 %.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: Holy Spirit nach fehlenden LP, Blota nur vor oder nach Primal Rend und
    nicht auf Betäubte, Fated Circle nur unter No Mercy. (B) gebaut. Aus (A) verworfen: Holy Spirit
    nach fehlenden LP lässt volle Ladungen verfallen; Blota zurückzuhalten kostet Inner Chaos (12.000 je 16 s); Fated Circle zurückzuhalten kostet Nebula (4.000 je Angriff auf dich).
  - *Preis:* Shield Smite schiebt eine bereite Folge um einen GCD auf; verlässt das Ziel in dem Moment die Reichweite,
    fehlt nichts, die Folge reicht 25 y. Salted Earth holt Gegner zu dir, die sonst fern geblieben wären.
  - *Falsifikation:* (1) *Kein Defekt:* am Code widerlegt; Intervene stand in keiner Rotation. (2) *Option falsch:* für
    die letzte Ladung Rough Divide wäre sie es, wenn sie Schaden kostete; Ladungen kommen gleich schnell nach,
    solange nicht alle voll sind. (3) *Ausgeliefert, und nichts ändert sich?* Beim Paladin ohne Gegner innerhalb der 8 y von Shield Smite.
- *Barde, Maschinist, Tänzer (A1507):*
  - *Barde, Harmonic Arrow* verbraucht alle Ladungen (vier, je 12 s; jeder Powerful Shot und Pitch Perfect kürzt um 4 s) und trifft mit 9.000, 12.000, 15.000 oder 18.000. RSR schoss ab
    zwei Ladungen. Abzüglich des Powerful Shot, den der GCD verdrängt, bringt eine Ladung bei zwei 2.500, bei vier 2.750 Potenz; dazu kommt der Treffer auf einmal, bevor Guard
    oder eine Heilung antwortet. Jetzt geht es, wenn die Ladungen voll sind oder es im nächsten GCD wären, und vorher, sobald es mit den vorhandenen tötet.
  - *Barde, The Warden's Paean* entfernt einen Bannzustand oder fängt 10 s lang den nächsten ab und gibt dann 5 s lang
    25 % weniger Schaden und mehr Heilung. RSR wirkte es nur, wenn der Zustand schon saß. Greift
    dich ein Gegner an, geht es jetzt vorher. Preis: Es lädt 24 s; trifft in den 10 s kein Bannzustand, bleibt für den nächsten nur Purify.
  - *Maschinist, Analysis* (zwei Ladungen zu 20 s) stärkt das nächste Werkzeug. Bei Drill sind es 10.000 mehr, bei Air
    Anchor 4.000 und Betäubung statt Bind, bei Bioblaster 50 % und bei Chain Saw 20 % mehr
    Schaden am Ziel für 6 s. Die vier Werkzeuge wechseln sich ab, eines je 10 s; RSR gab Analysis dem jeweils nächsten,
    und wer im falschen Takt begann, stärkte Drill nie. Die letzte Ladung wartet jetzt auf Drill.
  - *Maschinist, Scattergun* trifft einen einzelnen Gegner zweimal, zusammen 20.000 in 12 y, und stößt ihn weg. Es kam
    nach allen Werkzeugen; jetzt vor Air Anchor und Chain Saw, die den Weggestoßenen aus 25 y noch
    erreichen, aber nach Bioblaster, das es nicht könnte.
  - *Tänzer, En Avant* (vier Ladungen zu 10 s) macht 10 s lang aus Cascade 7.000 statt 5.000 und aus Fountain 9.000
    statt 7.000, und nur diese beiden öffnen Saber Dance (12.000, 10 % mehr Schaden für dich und
    deinen Partner). Ohne En Avant kommt Saber Dance nie. RSR stürmt nicht von selbst 10 y vor; die Option „Dash with En
    Avant for damage“ erlaubt es, ab Werk aus, weil der Sprung aus der sicheren Entfernung unter die Gegner führt. Eine
    Ladung bleibt für den Bewegungsbefehl. Honing Dance ging unter En Avant nicht; es geht jetzt auch dann: 4.500 und bis zu 12.000 in 3 s, dazu eine Barriere, sind mehr als die verdrängte Kombo.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: Harmonic Arrow ab einstellbarer Ladungszahl oder zum Töten, Full Metal
    Field nur mit Wildfire, Analysis für Drill und ein zweites Werkzeug, En Avant als Einstellung. (B) gebaut. Full
    Metal Field
    für Wildfire (24 s gegen 30 s) zurückzuhalten kostet Schüsse; es öffnet Overheated selbst, und Wildfire folgt im nächsten freien Moment.
  - *Falsifikation:* (1) *Kein Defekt:* für Analysis hängt es am Takt, für The Warden's Paean und En Avant am Wirktext
    widerlegt. (2) *Option falsch:* stirbt der Barde vor der vierten Ladung, fehlen bis zu 15.000; der Vorteil beim
    Töten gleicht das nur teils aus. (3) *Ausgeliefert, und nichts ändert sich?* Beim Tänzer ab Werk nur Honing Dance.
- *Schwarzmagier, Beschwörer, Rotmagier, Pictomancer (A1508):*
  - *Schwarzmagier, im Stand:* RSR wirkte Fire (6.750), Paradox (9.000), High Fire II (13.500) und sprang dann zurück zu
    Blizzard (4.500), Paradox (9.000), High Blizzard II (9.000): im Mittel 8.625 je GCD.
    Fire III und Fire IV standen in keiner Regel. Wer im Feuer bleibt, wechselt zwischen Fire III (9.000), Fire IV
    (11.250) und High Fire II (13.500), im Mittel 11.250, rund 30 % mehr. So geht es jetzt; Eis geht in Bewegung,
    weil Feuerzauber 1,5 s Wirkzeit haben und Eiszauber keine. Preis: drei Wirkzeiten statt dreier Sofortzauber; das lohnt, solange weniger als ein Drittel davon unterbrochen wird.
  - *Schwarzmagier, Wreath of Ice und Wreath of Fire* teilen eine Abklingzeit (20 s); welches geht, bestimmt das
    Element. Im Feuer gäbe es Wreath of Ice (20 % weniger Schaden, 3.000 zurück je Treffer) nicht. Führt der gemessene
    Verlauf dich innerhalb seiner 10 s in die kritische Klasse, hält RSR Wreath of Fire zurück und wechselt mit Blizzard ins Eis; die Abwehr setzt danach Wreath of Ice.
  - *Schwarzmagier, Burst* gibt neben dem Schaden eine Barriere von 15.000. RSR verlangte dafür einen Gegner in 6 y; im
    selben Verlauf in die kritische Klasse geht es jetzt auch ohne ihn und vor allen Angriffen.
    Xenoglossy geht zusätzlich in jeder Lage deiner LP, wenn es tötet, und zwischen den beiden Schwellen, sobald beide Ladungen voll sind: Dort verfielen sonst
    alle 15 s 12.000 Schaden und 6.000 Heilung (A1513). Eine Ladung bleibt für den Fall unter 50 % (16.000 Heilung).
  - *Beschwörer, Necrotize* (zwei Ladungen zu 10 s, 5.000 und danach ein sofortiges Ruin IV) war während Bahamut und
    Phoenix gesperrt; in den 20 s verfielen bis zu zwei Ladungen. Jetzt geht es auch dort, sobald beide voll sind, und
    die
    letzte Ladung, wenn sie tötet. Unbelegt, ob Ruin IV unter Dreadwyrm Trance wirkbar ist; ist es das nicht, bleiben die 5.000.
  - *Rotmagier, Corps-a-corps* (zwei Ladungen zu 16 s, 3.000; 8 s lang 15 % mehr Schaden an diesem Gegner und 15 %
    weniger von ihm) setzte RSR nie ein. Es geht jetzt vor der Nahkampfkombo, innerhalb der Sprunggrenze der
    Einstellungen
    (ab Werk 3 y), also nur, wo du schon stehst; die letzte Ladung bleibt für den Bewegungsbefehl. Bei der Kombo (26.000 ohne den Schaden über Zeit) sind das bis zu 3.900 mehr und die 3.000.
  - *Pictomancer, Holy in White* (9.000 und 12.000 Heilung für dich) teilt seine Ladungen mit Comet in Black (12.000)
    und stand in keiner Regel. Fehlt dir die volle Heilung, gehen die Ladungen jetzt dorthin: 12.000 LP gegen 3.000
    Schaden.
  - *Pictomancer, Subtractive Palette:* In Bewegung legte RSR die Palette sofort ab und verlor damit Comet in Black, das
    keine Wirkzeit hat. Jetzt bleibt sie, solange eine Ladung bereit ist, und kommt in Bewegung dafür auch zurück.
  - *Pictomancer, Tempera Grassa* verlangte den Zustand des gleichnamigen PvE-Schilds und stand in keiner Regel. Es löst
    Tempera Coat (12.000 für dich) ab und gibt dir und jedem Mitglied in 30 y 8.000 für neue 10 s. Es geht, sobald ein
    Gegner
    ein anderes Mitglied dort zum Ziel hat (zwei Barrieren sind 16.000), sonst im letzten GCD von Tempera Coat, das
    sonst verfiele. Preis: Bricht Tempera Coat ganz, lädt es 5 s schneller; Tempera Grassa nimmt ihm das.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: Flare Star und Frost Star nach Restzeit, Lethargy und Resolution ab
    einer LP-Schwelle des Ziels, Crimson Cyclone ohne Entfernungsgrenze, Displacement nach der Kombo, Portraits und
    Musen erst unter
    einer LP-Schwelle, Tempera Grassa kurz vor Ablauf. (B) gebaut; übernommen ist daraus nur der letzte Punkt. Schwellen
    halten Aktionen mit 10 bis 20 s Abklingzeit zurück und verlieren Einsätze. Crimson Cyclone stürmt aus 25 y unter die
    Gegner. Displacement brächte je
    16 s rund 5.400, springt aber 15 y rückwärts, wo RSR den Boden nicht prüft; es bleibt beim Bewegungsbefehl.
  - *Falsifikation:* (1) *Kein Defekt:* Fire III, Fire IV, Holy in White, Tempera Grassa und Corps-a-corps standen in
    keiner Regel der Rotationen. (2) *Option falsch:* Das Feuer verliert, wenn mindestens jeder dritte Zauber
    unterbrochen
    wird; dann bewegst du dich meist, und dort gilt weiter Eis. (3) *Ausgeliefert, und nichts ändert sich?* Beim Schwarzmagier nur, wenn er nie länger als drei GCDs steht.
- *Weißmagier, Gelehrter, Astrologe, Weiser (A1509):*
  - *Weißmagier, Cure II* (12.000, zwei Ladungen zu 12 s) ging nur bei vollen Ladungen; die letzte blieb für immer
    liegen, und nach einer Heilung war 12 s lang keine zweite möglich. Jetzt gehen beide, wie beim
    Gelehrten und Astrologen.
  - *Weißmagier, Aquaveil* nimmt einen Bannzustand und gibt eine Barriere von 10.000, mit genommenem Zustand 20.000. RSR
    wirkte es nur bei einem Bannzustand, und ab Werk nur auf dich. Die Option „Use Aquaveil on other players“ steht
    jetzt
    ab Werk an: Du hast für dich Purify, die anderen nur ihres, und in einer Gruppe trägt fast immer jemand einen
    Bannzustand. Führt der gemessene Verlauf dich (mit der Option auch ein Mitglied) innerhalb der 10 s in die kritische
    Klasse, geht es auch ohne
    Bannzustand. Preis: Es lädt 18 s; dein eigener Bannzustand braucht in dieser Zeit Purify.
  - *Weißmagier, Miracle of Nature und Seraph Strike* sind Fähigkeiten, standen aber unter den Zaubern und verschoben
    den nächsten um ihre Ausführungssperre. Sie gehen jetzt zwischen den GCDs. Miracle of Nature lässt Gegner aus,
    bei denen es laut Wirktext nichts bewirkt: gefeite und solche, die keine Spieler sind.
  - *Gelehrter, Biolysis* (vier Ticks zu 3.000, mit Recitation 4.500; 16 s Abklingzeit) wartete immer auf Recitation,
    das Expedient alle 30 s gibt; jeder zweite Einsatz fiel aus. Jetzt wartet es nur, wenn Expedient innerhalb der Lücke
    zurück ist, die sein
    eigener Schaden ohnehin lässt (16 s Abklingzeit weniger 12 s Dauer). Rechnung: Der verlorene Einsatz bringt 12.000;
    jede Sekunde, die der nächste später kommt, kostet im Mittel 1.000. Früher zu wirken lohnt also, wenn Expedient mehr
    als 4 s fehlt.
  - *Gelehrter, Deployment Tactics* (zwei Ladungen zu 12 s) ging auf ein Ziel mit Biolysis, auch wenn kein zweiter
    Gegner in 15 y stand oder alle es schon trugen. Jetzt geht es nur, wenn dort einer ohne dein Biolysis steht.
    Eine volle Ladung verteilt außerdem Galvanize und Catalyze (4.000 Barriere, 10 % weniger Schaden) von einem Mitglied auf die anderen in 15 y.
  - *Gelehrter, Adloquium* geht auch als Schutz auf das Mitglied mit den meisten Angreifern, solange beide Ladungen
    bereit sind; eine bleibt für die Heilung. Preis: ein Broil IV (6.000) gegen 4.000 Barriere, 10 % weniger Schaden und
    bis zu
    4.000 Heilung.
  - *Gelehrter, Summon Seraph* (20 s lang heilt der Seraph mit je 6.000 und 6.000 Barriere) ging nur, wenn mehrere
    zugleich Heilung brauchten, also in kleinen Gefechten nicht. Jetzt auch, wenn einer sie braucht. Preis: Es lädt 60
    s.
  - *Astrologe, Double Cast* (zwei Ladungen zu 12 s) gab beide Ladungen an Fall Malefic und Gravity II. Auf Aspected
    Benefic bringt es bis zu 9.000 Heilung, 6.000 Barriere und 3.000 über Zeit statt 6.000 Schaden. Die letzte Ladung
    bleibt jetzt dafür, außer der
    Schlag tötet. Das kostet einmal eine Ladung, danach laden beide weiter wie zuvor.
  - *Weiser, Kardia* ist kostenlos und nach 1 s wieder bereit; Dosis III heilt seinen Träger um 4.000, Eukrasian Dosis
    III gibt ihm 8.000 Barriere. RSR setzte Kardion einmal und nie um. Jetzt wechselt es auf das Mitglied, das
    mehr Gegner zum Ziel haben als den Träger, und auf eines in der kritischen Klasse, das angegriffen wird; bei Gleichstand bleibt es.
  - *Weiser, Psyche* (12.000) ist die Folge auf Phlegma III und stand hinter Pneuma. Es geht jetzt zuerst: Phlegma III
    zieht die Gegner zusammen und hält sie 2 s, und außerhalb von 3 y trifft Psyche nur mit 8.000.
  - *Weiser, Toxikon* erhöht den erlittenen Schaden 7 s lang um 10 %. Beide Ladungen gingen nacheinander, die zweite
    Erhöhung verfiel; die zweite wartet jetzt, bis die erste endet. Toxikon II (8.000) hat eine eigene Regel und geht
    sofort.
  - *Optionen:* (0) wie bisher. (A) WrathCombo: LP-Schwellen für Aquaveil, Cure II, Adloquium und Diabrosis, Macrocosmos
    nur nach dem doppelten Gravity II, eine Ladung Double Cast für Gravity II, Kardia unter einer LP-Schwelle umsetzen.
    (B) gebaut. Die Ladung des Astrologen
    dient der Heilung statt Gravity II, weil Sicherheit vor Schaden geht; Macrocosmos (30 s) wartet auf nichts, weil es die Gruppe auch heilt.
  - *Falsifikation:* (1) *Kein Defekt:* An Wirktext, Abklingzeiten und Reihenfolge widerlegt. (2) *Option falsch:* Ohne
    Angriff auf ein Mitglied ändern Adloquium, Aquaveil und Kardia nichts. Bekommt der Gegner sein Ziel oft neu, folgt
    Kardion ihm höchstens
    einmal je Fähigkeitsplatz. (3) *Ausgeliefert, und nichts ändert sich?* Beim Astrologen nur, wenn niemand Heilung braucht.
- *Alle Nahkämpfer, Smite (A1495):* bei höchstens dem Anteil der Einstellung „Enemy health threshold needed for Smite use“ an
  den LP des Ziels, je Rotation, ab Werk 50 %. Smite (6.000 bis 18.000, 10 y, 15 s Abklingzeit, neu bei Kill oder Assist)
  erreicht seinen Höchstwert bei 25 % LP. Bei 50 % trifft es mit 14.000 [Schätzung: gleichmäßiger Anstieg; der Wirktext nennt nur
  die Enden]. Wer auf 25 % wartet, gewinnt 4.000 und verliert 14.000, wenn das Ziel vorher entkommt. Das Warten lohnt also nur, wenn weniger als
  22 % der Ziele zwischen 50 % und 25 % entkommen; ein Gegner hat dort Recuperate (16.000, rund ein Viertel seiner LP), Guard
  und seine Heiler [Schätzung: mehr als 22 %]. Bei 75 % (10.000) müssten 44 % entkommen; das trägt keine Schätzung mehr. Fällt das Ziel danach durch
  die Gruppe, ist Smite durch den Assist wieder bereit. Guard des Ziels spielt für die Grenze keine Rolle: Smite trifft
  hindurch gleich hart, und ein Ziel unter Guard steht meist unter 50 %.
  *Optionen, Smite:* (0) 25 %, der Höchstwert; (A) sobald bereit: 6.000 an einem vollen Ziel, und beim nächsten angeschlagenen
  fehlt es bis zu 15 s; (B) 50 %. Gewählt: (B); ein selbst gesetzter Wert bleibt.
- *Alle Nahkämpfer, Swift (A1495):* 4 s Tempo und Immunität gegen Stun, Heavy, Bind, Silence, Deep Freeze und Rückstoß, alle 30 s.
  Es löst keinen bestehenden Zustand; nur wer angegriffen wird, bekommt einen. Swift geht deshalb, wenn ein Gegner dich zum
  Ziel hat und kein anderer Zustand dich schon schützt (Resilience, Inner Release, Meikyo Shisui …). *Optionen:* (0) bei
  Bereitschaft: verbraucht sich auf dem Anmarsch und fehlt danach bis zu 26 s. (A) vor einem angekündigten Bannzustand: Fast
  jeder kommt sofort, ohne Wirkzeit; anzukündigen ist nichts. (B) in der kritischen Klasse: hilft der Flucht, nicht gegen den
  Stun, der dich dorthin bringt. (C) Gebaut: wenn dich jemand angreift. Preis: Ein Bannzustand nach den 4 s trifft dich; dagegen
  bleibt Purify. Drückst du es selbst, geht es sofort.
  *Falsifikation (Smite, Swift, Holy Sheltron, Elixir):* (1) *Kein Defekt:* gilt für das Elixir, seine Regel stand schon so; für die übrigen widerlegt. (2)
  *Option falsch:* wenn Ziele zwischen 50 % und 25 % kaum entkommen oder Gegner dich anwählen, ohne zu schlagen; der Verlust ist
  dann ein Teil eines Einsatzes. (3) *Ausgeliefert, und nichts ändert sich?* Bei Smite, wenn du den alten Wert von 25 % gespeichert
  hast; bei Smite und Swift, wenn du eine andere Rollenaktion gewählt hast.

## PvP: Wechselwirkungen und Synergien

*Was gilt (A757):* Die Wechselwirkungen sind je Ebene erhoben (`CLAUDE.md`, „Universell zuerst"): alle Jobs, Rolle,
Untergruppe, Job, dazu zwischen den Spielern einer Gruppe. Je Paar: dieselbe Ressource, derselbe Zeitpunkt, dasselbe
Ziel. Erhoben an den Wirktexten aller 21 Jobs (Job-Guide) und den PvP-Rotationen; die Spalte „Stand" sagt, was RSR tut.

*Alle Jobs*
| Wechselwirkung | Wirkung im Kampf | Stand |
|---|---|---|
| MP: Recuperate, Purify, Haelan (je 2000) | Ein Heilen bis zum letzten MP lässt einen Stun ohne Purify | Recuperate und Haelan lassen das MP für ein Purify, außer in der kritischen Klasse (Haelan: des Ziels) |
| Guard endet mit jeder Aktion | Jede Aktion, auch Recuperate, ein Limit Break oder ein abgefangener Tastendruck, beendet ihn | „Don't use actions while Guard is up" hält alles („PvP: Einschränkungen“); Guard steht vor Recuperate |
| Guard und Schutz-Limit-Break | Phalanx (10 s unverwundbar, Gruppe −33 %), Mesotes (Mitglieder in der Zone nehmen keinen Schaden von Gegnern ohne Lype, also von außerhalb), Sky High (4 s unerreichbar, dann 24.000 Barriere) und Eventide (10 s Undead Redemption: „Most attacks cannot reduce your HP to less than 1", jede Waffenfertigkeit heilt ihren Schaden; meine Ableitung, keine Quelle nutzt es so, A761) schützen länger oder mehr als Guard (4 s, nur du) | An der Schwelle von Guard geht zuerst Guard; ein bereiter Schutz-Limit-Break geht vor ihm in der kritischen Klasse und an seiner Stelle, wo Guard nicht geht und die Vorhersage dich in seiner Dauer dorthin bringt (*Schutz-Limit-Break und Guard*); Phalanx und Mesotes gehen außerdem in der kritischen Klasse; danach lässt Guard die Zustände aus, unter denen er nichts bringt oder nicht geht („PvP: Gemeinsame Aktionen“, *Guard*) |
| Guard am Ziel und Aktionen, die ihn übergehen, entfernen oder halbieren | Seiton Tenchu, Zantetsuken, Smite, Eagle Eye Shot, Drill übergehen ihn; Full Swing und Meteodrive entfernen ihn; Shield Smite und Chain Stratagem halbieren ihn | Ob eine Aktion ein Ziel unter Guard wählen darf, liest RSR aus ihrem Wirktext („Ignores the effects of Guard", „Removes … Guard", „defensive bonus of Guard"), daneben über das Flag je Aktion („PvP: Ziele unter Guard und Unverwundbarkeit") |
| Primal Scream nimmt Gegnern im Kegel 15 s den Guard (Unguarded, 3021: „Unable to execute Guard.“) | Wer unter Unguarded steht, nimmt 15 s lang den vollen Schaden statt des einen Prozents, das Guard durchlässt | Keine eigene Regel |
| Resilience, Guard und andere Immunität am Ziel gegen Bannzustände | Ein Stun verpufft, der Schaden der Aktion nicht | Eine Aktion, deren Wirktext einen Bannzustand setzt („Additional Effect: Stun/Bind/Heavy/Silence/Deep Freeze", Miracle of Nature), wählt unter ihren Kandidaten zuerst einen ohne Immunität; nur ohne ihn trifft sie ein immunes Ziel für ihren Schaden (A757). Immun ist ein Ziel unter einem Zustand, dessen Text die Bannzustände aufhebt („nullified", „immunity" zu Stun oder zu den Zuständen von Purify): Resilience, Guard, Inner Release, Hardened Scales, Swift und weitere, ohne Liste |
| Unverwundbarkeit am Ziel (Hallowed Ground: „Impervious to most attacks.“) | Schaden geht ins Leere | RSR lässt solche Ziele aus („PvP: Ziele unter Guard und Unverwundbarkeit“, *Unverwundbare Ziele*) |
| Undead Redemption am Ziel (3039: „Most attacks cannot reduce your HP to less than 1. HP is restored with each weaponskill successfully delivered.“) | Keine Unverwundbarkeit: Schaden senkt die LP bis 1 und nimmt die Heilung seiner Waffenfertigkeiten wieder weg; nach 10 s tötet ihn ein Treffer, wenn er niedrig gehalten wurde | Ziel hinter allen anderen, nie einer Hinrichtung („PvP: Ziele unter Guard und Unverwundbarkeit“, *Keine Unverwundbarkeit*) |
| Rückgabe am Ziel (Nebula, Chiten, Wreath of Ice) | 3.000 bis 4.000 je Angriff zurück | Gemieden, außer der Schlag tötet oder ist der bessere Tausch; Betrag und Abwägung: „PvP: Einschränkungen“ |
| Hinrichtung und Tötung | Smite lädt nach Kill oder Assist neu, Seiton Tenchu darf erneut, Sole Survivor gibt 15 % LP und MP | Das Spiel lässt die Aktion wieder zu; RSR prüft sie jeden Frame und drückt sie, sobald sie geht |
| Sprint und Hidden enden mit jeder Aktion | Der Spieler verliert Tempo oder Tarnung | Sprint geht außerhalb des Kampfes oder ohne Ziel („Sprint with no target, even near enemies", ab Werk an); die Ninja-Rotation drückt unter Hidden als Angriff nur Assassinate; die gemeinsamen Notaktionen und der Limit Break („PvP: Gemeinsame Aktionen“, „PvP: Limit Break“) gehen auch unter Hidden und beenden es, weil Überleben vor der Tarnung geht |

*Rolle*
- *Tanks:* Rampage (+25 % Schaden genommen, 10 s, um dich) bereitet den Schaden der Gruppe vor und steht früh in der
  Fähigkeitsreihe jeder Tank-Rotation.
  *Full Swing (A1346)* trifft mit 8.000, stößt das Ziel 30 Yalm weg und entfernt Guard (Aktionsblatt 43245, Reichweite 5 y,
  30 s Abklingzeit). Der Stoß trägt das Ziel aus der Reichweite jedes Nahkämpfers, auch aus deiner; ein eigener Schlag, der
  danach ausfällt, wiegt so viel wie Full Swing selbst (Shield Smite 8.000). Es geht deshalb nur gegen ein Ziel, bei dem der
  Stoß nützt oder nicht schadet:
  1. Das Ziel stirbt an dem Treffer (Schaden je Potenz wie bei den Hinrichtungen, „PvP: Limit Break“), ohne Guard.
  2. Es greift dich oder ein Mitglied in der kritischen Klasse an, abgelesen an seinem Ziel: Der Stoß nimmt dem Nahkämpfer
     die Reichweite und dem Fernkämpfer (25 y) meist auch.
  3. Es steht unter Guard (A1493): Guard hebt den Stoß auf (Statusblatt 3054: Rückstöße „are nullified“), Full Swing nimmt nur
     den Guard, und das Ziel steht ungeschützt in deiner Reichweite (consolegameswiki, Seite zu Full Swing, 24.12.2026 wörtlich
     gelesen: kein Stoß gegen ein Ziel unter Guard; Community-Quelle).
  4. Ein Zustand hebt Rückstöße auf (Resilience, Swift, Inner Release, Hardened Scales, Meikyo Shisui): Es bleibt stehen, und
     der Schaden kostet nichts.

  Drückst du Full Swing selbst, geht es auf jedes Ziel.
  *Optionen:* (0) Nullvariante, sobald bereit: Alle 30 s verliert die Gruppe ihr Ziel an den Rückstoß, oft das angeschlagene.
  (A) nie: Guard des Gegners und der Angreifer auf ein sterbendes Mitglied bleiben stehen. (B) gebaut: nach den vier Fällen.
  *Preis:* Der Schaden von Full Swing fehlt in den übrigen Lagen. Verlangte Fall 3 einen Fernkämpfer, der das
  gestoßene Ziel noch erreicht, bliebe der Guard ohne einen stehen, obwohl das Ziel sich nicht bewegt. Entfernte das Spiel den
  Guard doch vor dem Stoß, stünde das Ziel 30 y weit weg, ungeschützt nur für Fernkämpfer. Den Stoß von
  einem Ziel des Modus herunter (Kristall) oder über eine Kante erkennt RSR nicht; das bleibt dein Tastendruck.
  *Falsifikation:* (1) *Kein Defekt:* widerlegt, der Text nennt 30 Yalm, die Reichweite eines Nahkämpfers ist 5. (2) *Option
  falsch:* wenn 8.000 Schaden mehr wert sind als das Ziel in Reichweite; ein ausgelassener eigener Schlag gleicht sie aus,
  jeder Schlag eines anderen kommt dazu. (3) *Ausgeliefert, und nichts ändert sich?* Wenn du eine andere Rollenaktion
  gewählt hast. Im Spiel nicht beobachtet.
- *Heiler:* Haelan teilt das MP mit Purify und Recuperate (Tabelle *Alle Jobs*). Diabrosis (−33 % Heilung am Ziel) und
  Stoneskin II (Barriere für die Gruppe) ohne Wechselwirkung mit einer anderen Regel.
- *Nahkampf:* Smite übergeht Guard und lädt nach Kill oder Assist neu. Die Sprünge stehen unter der Grenze für Sprünge
  („PvP: Bewegung").
- *Physischer Fernkampf:* Eagle Eye Shot übergeht Guard.
  *Bravery (A1494)* gibt einem Mitglied oder dir 15 s lang 25 % mehr Schaden und 25 % weniger genommenen Schaden (Aktionsblatt
  43250, 30 y, 30 s Abklingzeit). Beide Teile zählen in derselben Einheit: Der Träger teilt ein Viertel mehr aus, und jeder
  Gegner, der ihn schlägt, richtet ein Viertel weniger an. Wer von zwei Gegnern angegriffen wird, bringt damit das Dreifache
  dessen, den niemand angreift. Bravery geht deshalb auf den von euch, den die meisten Gegner zum Ziel haben, bei gleicher
  Zahl auf den, der zuerst fällt (LP und Barriere über seinem Schadensfaktor); greift niemand einen von euch an, auf dich. Ein
  Mitglied unter Guard scheidet aus: Es nimmt ohnehin 1 %.
  *Optionen:* (0) Nullvariante, immer auf dich: verschenkt den Schutz, solange dich niemand angreift. (A) auf ein Mitglied in der
  kritischen Klasse, das angegriffen wird, sonst auf dich: greift erst bei den letzten LP, wo 25 % weniger Schaden kaum einen
  Treffer ausmacht, und stirbt es doch, ist auch der Schaden verloren. (B) auf den mit dem höchsten Schaden: Den Schaden anderer
  Spieler misst RSR nicht. (C) Gebaut: nach Angreifern. *Abwägung im Kampf:* (C) stärkt: Das Mitglied im Fokus hält länger und
  schlägt härter zurück. Schwäche: Der Zuschlag fehlt dir, sobald ein anderer mehr Gegner auf sich zieht. Chance: Die
  Angreifer treffen in eine verlängerte Lebenszeit, in der Heiler nachkommen. Bedrohung: Ein Gegner hat ein Mitglied nur
  angewählt und schlägt es nicht; das Ziel ist die einzige Größe, die der Client vor dem Treffer kennt.
  *Falsifikation:* (1) *Kein Defekt:* widerlegt; bei einem Angreifer auf dem Mitglied und keinem auf dir wiegt Bravery dort das
  Doppelte. (2) *Option falsch:* wenn das Mitglied binnen weniger Sekunden doch stirbt; das Risiko steigt mit den Angreifern, der
  verhinderte Schaden ebenso. (3) *Ausgeliefert, und nichts ändert sich?* Wenn du eine andere Rollenaktion gewählt hast oder
  selbst im Fokus stehst.
- *Magie:* Phantom Dart (+25 % Schaden genommen, 5 s) geht als zweite Fähigkeit nach Rust, vor den übrigen; Rust (−33 %
  Schaden und Heilung des Ziels) ohne Wechselwirkung.

*Untergruppen:* Keine Regel gilt für genau eine Untergruppe. Was Nahkämpfer teilen (Sprünge), steht bei der Rolle.

*Zwischen den Spielern einer Gruppe:* Schutz und Heilung, die auch auf ein Mitglied gehen (Heart of Corundum, The
Blackest Night, Radiant Aegis, Aquaveil, Haelan, Adloquium, Aspected Benefic, Cure II), wählen ihr Ziel über die allgemeine
Zielwahl: Heilungen wie in PvE das Mitglied mit dem größten Bedarf (`07-heal-target-priority.md`), Aquaveil das Mitglied mit
einem Bannzustand, Schutz das Mitglied, das die meisten Gegner zum Ziel haben, bei Gleichstand den, der zuerst fällt; wer
unter Guard steht oder an keinem Treffer stirbt, zählt nicht (A1498). Die Frage aus PvE – wer steht mit einem Gegner in gegenseitigem Zielen –
findet hier den Falschen: Ein Mitglied, das einen anderen Gegner schlägt als den, der es verfolgt, bekäme nichts.

*Abwehr auf Einzelne: wann sie öffnet (A1498).* In PvP kündigt nichts einen Treffer an; der Hinweis ist, dass ein Gegner dich
zum Ziel hat. Der Abwehrpfad öffnet deshalb, solange ein Gegner dich oder ein Mitglied deiner Gruppe zum Ziel hat, mit „Use
defensive actions“ und „Use single-target defensive actions“ an. Was nur dich schützt, geht nur, wenn du selbst das Ziel bist.
- *Befund:* Die Bedingungen aus PvE (Tankbuster, Pull, BossModReborn, kein lebender Heiler) treffen in PvP fast nie zu. Lebte ein
  Heiler in der Gruppe, blieben Radiant Aegis, Arcane Crest, Forte, Tempera Coat, Wreath of Ice und Stoneskin II liegen, bei
  Tanks bis auf zwei Gegner in 3 y auch Rampart, Bloodwhetting und Heart of Corundum. Eine Barriere von 12.000 alle 20 s ist je Minute so
  viel wie gut zwei Recuperate, ohne MP.
- *Barrieren und kurze Minderungen (Abklingzeit rund 20 bis 30 s)* gehen sofort, wenn du Ziel bist. Eine Barriere fängt bei
  jedem LP-Stand gleich viel ab; Warten auf niedrige LP spart nur den Einsatz, der verfällt, und lässt andere aus. Die eigene
  Schwelle des Piktomanten für Tempera Coat steht deshalb ab Werk auf 100 % (vorher 80 %).
- *Rampart* (50 %, 15 s, alle 60 s) wirkt nach dem Schaden in seinem Fenster: Es geht, wenn dein gemessener LP-Verlauf dich innerhalb
  seiner Dauer in die kritische Klasse bringt, wie der Schutz-Limit-Break (*Schutz-Limit-Break und Guard*), oder du schon in ihr
  stehst. Auf deinen Befehl geht es sofort.
- *Stoneskin II* (12.000 für alle in 15 y, 30 s, ein GCD): wenn dort jemand Ziel ist.
- *Bloodwhetting* gibt neben Barriere (20 % der maximalen LP) und Heilung auch Chaotic Cyclone (8.000 auf alle in 6 y). Es geht deshalb auch, wenn ein
  Gegner in Reichweite deiner Waffenfertigkeiten steht; dort bist du fast immer Ziel, und Barriere, Heilung und Schaden kommen zusammen.
- *Bannzustände:* Offene Abwehr hält in PvE die Reinigung ungefährlicher Zustände zurück. In PvP nicht: Sie stünde sonst dauernd still.
*Optionen:* (0) wie PvE, der Befund. (A) nach LP-Schwelle je Aktion, wie WrathCombo (Forte 50 %, Chiten 70 %, Rampart nach
Regler): der erste Teil des Schadens trifft ungeschützt, und wer in einer Sekunde von 70 % auf 0 fällt, hat nichts genutzt. (B) sobald ein
Gegner in Reichweite steht: verfällt oft. (C) Gebaut: sobald du Ziel bist; Rampart nach dem Verlauf. *Preis von (C):* Wählt dich ein
Gegner an, ohne zu schlagen, verfällt die Barriere, und sie fehlt bis zu 10 s. *Falsifikation:* (1) *Kein Defekt:* widerlegt am
Code, mit lebendem Heiler lieferte keine Bedingung außer den Tank-Fällen ja. (2) *Option falsch:* wenn Gegner dich meist nur
anwählen; dieselbe Annahme tragen Swift und Holy Sheltron (A1495). (3) *Ausgeliefert, und nichts ändert sich?* Mit
ausgeschalteter Abwehr, unter Guard, oder wenn der Client das Ziel eines Gegners nicht meldet; `TargetObjectId` liefert es
für jede Figur.

Die feindliche Zielwahl folgt in PvP der Zielart des Spielers („Targeting Type", ab Werk zuerst die wenigsten LP); die
Einstellung bindet. Ein Ziel unter Guard wählen Aktionen, die ihn nicht übergehen, ohnehin nicht.

*Effektive Gesundheit (A1489):* „Low HP“ heißt in PvP: wer am schnellsten fällt. Verglichen werden die LP samt Barriere, geteilt durch den
Faktor, mit dem das Ziel Schaden nimmt. Ein Ziel mit 30.000 LP unter Rampart (−50 %) braucht 60.000 Schaden, eines mit 40.000 LP unter
Rampage (+25 %) nur 32.000; nach den LP allein ginge jeder Schlag auf das erste. Dieselbe Rechnung prüft jede Hinrichtung und den Kill
durch Full Swing.
- *Woher der Faktor kommt:* Das Statusblatt nennt nur die Richtung („Damage taken is increased“), der Wirktext der Aktion, die den Zustand
  setzt, die Zahl. RSR ordnet beide über den Namen des Zustands zu und liest sie einmal je Sitzung aus den Blättern des Clients: 45 Zeilen
  des Statusblatts tragen so ihre Zahl (24.12.2026, xivapi v2). Zwei davon sind Rampart aus PvE; dort liest sie niemand. Ein PvP-Patch, der eine Zahl ändert, wirkt ohne Codeänderung.
- *Nur für den, der ihn gesetzt hat:* Kuzushi und Noxious Gnash (+25 %), Debana und Monomachy (+15 %) zählen nur, wenn sie von dir sind;
  der Text des Zustands sagt es („from the samurai who applied this effect“). Relentless Shrapnel zählt je Stapel (5 %, höchstens fünf).
- *Guard zählt nicht als Minderung:* Ein Ziel unter Guard erreicht die Wahl nur bei Aktionen, die ihn übergehen, entfernen oder halbieren
  (*Ziele unter Guard*); für sie steht der Faktor 0,01 falsch.
- *Schaden je Potenz:* Jeder gemessene eigene Treffer wird durch den Faktor seines Ziels geteilt. Der Mittelwert enthält damit nur noch
  deine eigenen Verstärkungen, und eine Hinrichtung rechnet die Minderung ihres Ziels genau einmal.
- *Andere Zielarten* (nach dem LP-Anteil, nach den höchsten LP …) bleiben, was ihr Name sagt.

*Optionen:* (0) Nullvariante, LP allein: schlägt in ein halbiertes Ziel und lässt das verwundbare stehen, das die Gruppe gerade
vorbereitet. (A) Eine feste Liste der Zustände mit Zahlen: veraltet mit dem nächsten Patch, ohne dass es jemand merkt. (B) Gebaut: aus den
Blättern. (C) Ein eigener Eintrag in der Liste der Zielarten: Niemand, der „Low HP“ gewählt hat, will das Ziel, das langsamer fällt; die
Wahl hätte nur eine sinnvolle Seite. *Abwägung im Kampf:* (B) stärkt: Rampage, Shield Smite, Chain Stratagem und Phantom Dart der Gruppe
ziehen deine Schläge an, Rampart und Forte weisen sie ab. Schwäche: Ein Schutz, der gleich endet (Hissatsu: Chiten, 4 s), zählt voll; der
nächste Schlag trifft aber noch in ihn, und danach ändert sich die Wahl. Bedrohung: Ein Zustand, dessen Name in keinem Wirktext steht,
zählt mit Faktor 1, also wie in (0).
*Falsifikation:* (1) *Kein Defekt:* widerlegt, die Faktoren reichen von 0,5 bis 1,25. (2) *Option falsch:* wenn das Wechseln der Ziele
mehr kostet als die Minderung; Kandidat ist nur, wer in Reichweite der Aktion steht, der Wechsel kostet keinen GCD. (3) *Ausgeliefert, und
nichts ändert sich?* Bei nur einem Ziel in Reichweite, ohne Zustände, oder wenn der englische Text des Clients anders lautet als im
Blatt; die Spur nennt die Zahl der gelesenen Zustände.

*Falsifikation:* „Ausgeliefert, und nichts ändert sich": für Guard-Aktionen, wenn der Text im Client anders lautet als
im Job-Guide. RSR liest den englischen Text des Clients, wie für die Potenz; die Gegenprobe ist die Liste der Aktionen
mit Flag, die alle den Satz tragen. „Option falsch" für den Schutz-Limit-Break: *Schutz-Limit-Break und Guard*.

*Schutz-Limit-Break und Guard (A1343):* Guard fängt 4 s lang 99 % ab, kostet nichts und ist nach 30 s wieder da; die Leiste
braucht 90 bis 135 s (Phalanx 135 s, Mesotes 120 s, Sky High 90 s, Eventide 105 s).
- *Was gilt:* An der Schwelle „Use Guard below this HP“ geht Guard. Der Schutz-Limit-Break geht vor ihm, wenn du in der
  kritischen Klasse stehst, und an seiner Stelle, wenn Guard nicht geht – Abklingzeit, Unguarded, Inner Release – und dein
  Verlauf dich innerhalb der Dauer eines Guards in die kritische Klasse bringt. Unter einem Schutz, der schon hält (Hallowed
  Ground, Undead Redemption, Sky High, auch Guard selbst), und auf einer Maschine geht er nicht.
- *Im Kampf:* Mit einer Schwelle von 40 % fängt Guard den Burst von zwei Gegnern ab, und die Phalanx bleibt für den nächsten.
  Dauert der Burst länger als Guard, ist Guard danach auf Abklingzeit, und die Phalanx folgt, sobald der Verlauf auf den Tod
  zeigt: 14 s Schutz statt 10. Unter Primal Scream (15 s kein Guard) geht sie sofort, wenn du fällst.
- *Optionen:* (0) Schutz-Limit-Break immer vor Guard: verbraucht an einer hohen Schwelle die Leiste für einen Treffer, den
  Guard abfinge, und geht unter Unguarded gar nicht. (A) Guard immer zuerst: In der kritischen Klasse töten Seiton Tenchu und
  Zantetsuken durch Guard hindurch, und Phalanx schützt die Gruppe mit. (B) Gebaut: Guard zuerst, außer in der kritischen
  Klasse. Ab Werk liegen beide Schwellen bei 15 %; dort bleibt die Reihenfolge wie bei (0), neu ist nur der Weg ohne Guard.
- *Falsifikation:* (1) *Kein Defekt:* mit der Schwelle ab Werk nur für den Fall ohne Guard, darüber für beide. (2) *Option
  falsch:* Guard hält jede deiner Aktionen 4 s an, ein Limit Break nicht; wer mitten im eigenen Burst steht, verliert diese
  4 s. Das ist der Preis von Guard, den du mit deiner Schwelle wählst. (3) *Ausgeliefert, und nichts ändert sich?* Bei jedem
  Job ohne Schutz-Limit-Break und solange die Leiste nicht voll ist.

## PvP: Prüfmittel

Was die Prüfskripte in PvP erfassen (A756):
- `check_movement_types.py` misst auch die PvP-Aktionen mit `AffectsPosition`. PvP-Elusive Jump (29494) trägt das
  Merkmal nicht und liegt damit außerhalb der Messung.
- `check_setting_tooltips.py` prüft auch die Einstellungen der PvP-Rotationen. `check_channel_locks.py`
  und `generate_action_matrix.py` bleiben bei PvE: Kanäle gibt es in PvP nicht (alle
  PvP-Wirkzeiten liegen bei höchstens 2,5 s – Comet und 3000-tonze Missile der Maschine je 2,5 s – oder sind das Elixir
  mit 4,5 s; Aktionsblatt, 17.12.2026), und die Matrix vergleicht PvE-Rotationen mit The Balance.

*Heilschwellen der PvP-Rotationen (A1347):* Der Text von „Heal ahead of incoming damage“ bindet jede Heilschwelle an die
Gesundheit beim Eintreffen der Heilung, auch in PvP. Lady of Crowns und Microcosmos (Astrologe) gehen unter deiner Schwelle
für Einzelheilung durch Fähigkeiten, Meisui (Ninja) unter der für Zauber, Earth's Reply (Mönch) unter seiner eigenen
Einstellung – jede gegen die vorhergesagte Gesundheit. Die Heilflaggen gelten in PvP für jeden Job; eine zweite, fest
eingetragene Schwelle daneben überging eine niedriger eingestellte. Meisui kommt damit ab Werk bei 65 statt 50 %: Seine
8.000 sofort passen dort ganz hinein, die 5.000 je Tick über 12 s decken, was währenddessen trifft.
*Preis:* Three Mudra (zwei Ladungen, 15 s) trägt ein Ninjutsu; das des Schadens fällt früher aus. Die Schwelle ist deine.
Zwei Aktionen lesen mit Absicht die Gesundheit von jetzt, weil das Spiel bei der Ausführung danach rechnet: Xenoglossy
(Schwarzmagier) heilt erst unter 50 % um 200 % des Schadens, darüber um 50 % – nach der Vorhersage gewirkt, träfe es noch
darüber und verschenkte die Heilung –, und Impalement (Dunkelritter) wird stärker, je weniger LP du hast.
Keine Heilschwellen sind die übrigen Vergleiche: Smite, Perfectio und der Burst des Pictomancers lesen das Ziel, Guardian,
Riddle of Earth, Heart of Corundum und Tempera Coat sind Minderung oder Schild, Bloodbath zählt wie in PvE nicht als Heilung.
`check_heal_threshold_forecast.py` hält das in jeder mitgelieferten PvP-Rotation: Ein Vergleich deiner angezeigten Gesundheit
mit einer Heilschwelle oder einer festen Zahl schlägt an, außer an den genannten Aktionen.

## PvP: Quellen

Job-Guide (`na.finalfantasyxiv.com/jobguide/<job>/`, PvP-Abschnitte, abgerufen 13.11.2026, Stand 7.55); xivapi v2
(Aktionen mit `IsPvP`, Status); consolegameswiki „PvP" (1 Potenz = 1 LP). Werkzeugquellen, je Commit: WrathCombo e34e8b8
(02.12.2026; seine PvP-Regeln aller 21 Kampfjobs mit PvP-Aktionen gegen die Rotationen hier gehalten, Ergebnis je Job unter
„PvP: Jobs“, gemeinsame Aktionen unter „PvP: Gemeinsame Aktionen“; rechnet noch mit Recuperate 15.000 und 2500 MP),
BossModReborn 8ad17f97f (`RolePvPUtility`: Guard nach Zahl der Angreifer, Guard früh beenden;
vier PvP-Rotationen). Gefunden, ohne Regel für RSR: priestkos/FrontlineAdvisor 301a95e (12.11.2026; seit Dezember 2026
als App in priestkos/KosHome, 36070ad, gleiche Anzeige, A1005; „Fokus" ist dort die Staatliche Gesellschaft (Addon 337),
die in Frontline zuerst aufzuhalten ist, eine Strategieanzeige, keine Zielwahl je Aktion); nur nach ihrer Beschreibung
erfasst: wrath16/PvpStats (Statistik), Petra105/PvPTopPlates (Anzeige), exatrines/AutoFrontline (Automatisierung ohne
Spieler; nicht übernommen).
*Unbelegt:* XeldarAlz/FFXIV-AutoPVPLimitBreak – eine Websuche beschrieb Zielwahl nach niedrigster effektiver Gesundheit;
das Repository war am 13.11.2026 nicht erreichbar (Klon abgewiesen, Seite 404).
