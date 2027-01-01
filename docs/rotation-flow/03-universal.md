# 03 · Was bei allen Jobs identisch oder ähnlich ist

**Leitfrage:** Was gibt die zentrale Maschinerie allen Jobs vor — und in welcher Reihenfolge?

Diese Ebene beschreibt das, was *kein* Job selbst besitzt, sondern was ihm die
zentrale Maschinerie vorgibt — plus die Muster, die zwar in jedem Job einzeln
stehen, aber überall gleich aussehen.

**Die Reihenfolge der Zweige ist die umgesetzte Antwortordnung.** Was `08-mitigation-synergy.md` als Vorgabe führt —
Heilung vor Minderung —, steht hier als Dispatch-Reihenfolge: Die Heilslots werden vor den allgemeinen Abwehrslots
gefragt, und beide vor dem Angriff. Davor stehen drei Arten von Schritten: Sperren und Befohlenes; die Schritte gegen
einen bestimmten, gemessenen oder gemeldeten Treffer (die Unverwundbarkeit gegen einen gemeldeten Treffer,
`EmergencyAbility`, der Tankbuster-Plan, der Tankwechsel, der Rückstoßschutz); und die Schritte am Gegner oder an einem
Mitglied, die vor einer Heilung entscheiden (Unterbrechen, Betäuben, Schlaf, Reinigung, Haltung, Provozieren, im GCD-Pfad auch die
Wiederbelebung unter „RaisePlayerFirst“ und die Vorwärtsbewegung). Die ganze Reihenfolge und
ihre Gründe: „B · Die Slot-Kette (identisch für jeden Job)“. Wer eine Regel dieser Familie ändert, ändert die Bedingung
in einem Zweig oder die Reihenfolge der Zweige. Beides verschiebt, was die späteren Zweige sehen: Ein Zweig, der
häufiger eine Aktion meldet, beendet die GCD-Kette vor allen folgenden und setzt `nextGCD` für den ganzen
Fähigkeitenpfad. So ist es am Wiederbelebungspfad gescheitert: Eine Änderung meldete den Wiederbelebungszauber fast
immer statt fast nie, solange ein Toter in Reichweite lag; die GCD-Kette endete dann vor Heilung und Schaden, und beim
Beschwörer fiel Schimmerschild aus, weil der Fähigkeitenpfad die Wiederbelebung statt des normalen Zaubers als nächsten
GCD las. Die Änderung ist zurückgenommen (C37). Vor einer solchen Änderung sind alle Leser von `nextGCD` zu erheben.

---

## A · Der Rahmen: eine Entscheidung pro Frame

```mermaid
flowchart TD
    F[MajorUpdater · jeder Frame] --> T[TargetUpdater<br/>Party · Hostiles · Provoke · Interrupt]
    T --> S[StateUpdater<br/>setzt AutoStatus-Flags]
    S --> U[ActionUpdater.UpdateNextAction]
    U --> I[CustomRotation.TryInvoke]
    I --> V[Invoke]
    V --> W{Countdown läuft<br/>und nicht im Kampf?}
    W -- ja --> X[CountDownAction]
    W -- nein --> L{LimitBreakWhenAlone?}
    L -- ja --> L1[Limit Break<br/>Heiler: vorher Notheilung]
    L -- nein --> Y[GCD<br/>sonst DynamicFallback]
    Y --> P{PullPreparation?}
    P -- ja --> P1[Vorbereitung des Countdowns]
    P -- nein --> Z{GCD-Aktion gefunden?}
    Z -- ja --> Z1{GCD noch nicht fällig<br/>oder Fähigkeit passt noch?}
    Z1 -- ja --> Z3[Ability als Weave<br/>sonst GCD-Aktion]
    Z1 -- nein --> Z2[Notheilung als Ability<br/>sonst GCD-Aktion]
    Z -- nein --> Z4[Ability]
    X --> D[CanDoAction → DoAction]
    L1 --> D
    P1 --> D
    Z2 --> D
    Z3 --> D
    Z4 --> D
```

**Universelle Invariante:** Pro Frame entsteht genau *eine* Aktion. Kein Job
kann zwei Aktionen ausgeben, keiner kann die Reihenfolge des Rahmens ändern.
Jobs füllen ausschließlich Slots, sie steuern den Ablauf nicht.

**Zweite Invariante:** `StateUpdater` entscheidet *ob* ein Slot überhaupt angefragt wird, der Job entscheidet nur
*womit* er ihn füllt. Ohne gesetztes Flag (etwa `AutoStatus.HealSingleSpell`) wird der Heilslot nicht gefragt; eine
Heilung kommt dann nur aus einem anderen Slot des Jobs – Notfall (`EmergencyGCD`, `EmergencyAbility`), `GeneralGCD` (der
Sustain-Zweig, C2) oder die Heilung ohne Anlass. Feuert ein Heilzweig nicht, ist deshalb zuerst zu prüfen, ob sein Flag
gesetzt war.

**Dritte Invariante: Ein Objekt aus den Listen gilt für den Frame, in dem die Liste gebaut wurde (A309).** Gruppe,
Gegner, Flächenwirker und Ziele baut `TargetUpdater` in jedem Durchlauf neu; der Durchlauf läuft auf dem Spielthread
in einem Zug, dazwischen verschwindet kein Objekt. Über einen Frame hinaus taugt die Referenz nicht:
- Dalamud hält je Tabellenplatz und Objektart **ein** Objekt und setzt seine Adresse, sobald irgendein Plugin die
  Tabelle durchläuft (`ObjectTable.CachedEntry.Update`). Eine gehaltene Referenz zeigt danach auf den neuen Inhaber des
  Platzes; ist der Platz leer, behält sie die alte Adresse.
- `IsValid()` prüft nur, dass der Spieler geladen ist (`GameObject.IsValid`, Dalamud master, 15.10.2026), nicht das
  Objekt. Es schützt keine gehaltene Referenz; die Prüfungen im Plugin sind Nullprüfungen mit dieser
  Zusatzbedingung.
- Spieler und Kampf-NPCs liegen in einem festen Speicherblock des Spiels (`CharacterManager.BattleCharaMemory`,
  FFXIVClientStructs). Innerhalb einer Sitzung bleibt der Speicher einer veralteten Adresse lesbar, ihre
  Funktionstabelle nicht; beim Ausloggen gibt das Spiel auch den Speicher frei (A845). Fast jede
  Eigenschaft einer Figur – `GameObjectId`, `Name`, `IsDead`, `StatusList`, jede Wirk-Eigenschaft über `GetCastInfo` –
  ruft über sie. Beobachtet am 15.11.2026 (A827): Die Blickwache fragte eine gehaltene Figur zwei Sekunden nach ihrem
  Blick nach `IsCasting`, und das Spiel endete mit einer Zugriffsverletzung, die .NET nicht abfängt. Upstreams
  Kommentare zu harten Abstürzen an sterbenden Zielen (`6baba6a94`) beschreiben denselben Weg.

Was über Frames hinweg lebt, hält deshalb die Id – beim Anlegen aus der frischen Figur gelesen – und löst das Objekt im
lesenden Frame aus der Tabelle auf (`SearchById`). So halten es die Marker-Beobachtung und die Blickwache (A827).
Ausnahme mit Absicherung: Der Tankwechsel (`TankSwapWatch`) und der Tankbuster-Plan (für den Wirkenden des geplanten
Casts, A309) halten die Figur und daneben ihre Id; sie werden zu Beginn jedes Durchlaufs bereinigt, erst über die
Adresse, danach über die Id. Eine gehaltene Figur wird vor dem bestandenen Adressvergleich nach nichts gefragt, auch
nicht nach ihrer Id. Was eine Figur über das Bild hinaus hält, fängt diese Prüfung ab, die nichts aus der Figur liest
(A827, A845): `ObjectHelper.IsCurrent` vergleicht die Adresse der
Figur mit der, die ihr Tabellenplatz jetzt trägt. Den Platz kennt RSR ohne Lesen: Dalamud legt je Platz und Objektart
einen festen Wrapper an und gibt ihn bei jedem Lesen des Platzes heraus (`ObjectTable.CachedEntry`, Dalamud 43b3411,
10.11.2026); ein leerer Platz lässt ihm die alte Adresse. RSR merkt sich je Wrapper seinen Platz, gelesen an der Tabelle,
solange die Figur darin steht, und liest danach nur noch den Platz der Tabelle (`GetObjectAddress`), nie die Figur.
- *Ausloggen (A845):* `IsCurrent` holt den Platz nie aus der Figur selbst (`ObjectIndex`, ein Feld in ihrem Speicher).
  Grund: Beim Ausloggen gibt das Spiel den Speicherblock der Kampffiguren frei; eine Bereinigung, die danach ein Feld
  einer gehaltenen Figur liest, endet mit einer Zugriffsverletzung. Nach dem Ausloggen zeigt die Tabelle leere Plätze,
  und jede gehaltene Figur fällt, ohne gelesen zu werden.
- *Ein Wrapper ohne bekannten Platz:* RSR durchläuft die Tabelle höchstens einmal je Bild (`IFramework.LastUpdate`) und
  merkt sich die Plätze aller Wrapper, die sie dann herausgibt. Steht der Wrapper danach nicht darin – sein Platz ist
  leer oder trägt eine Figur anderer Art, oder er stammt nicht aus der Tabelle (`CreateObjectReference`) –, gilt er als
  nicht aktuell. Grund: Ohne Platz bliebe nur das Lesen der Figur, und das ist genau der Fehler.
- *Zu Beginn jedes Durchlaufs* (`StaleFigures.Prune`, vor allem anderen): Die Listen von `DataCenter` und die
  Einzelziele (Unterbrechen, Provozieren, Tote, Reinigung), die Casts des Tankbuster-Plans samt Plan und die Ziele des
  Tankwechsels verlieren jede Figur, die nicht mehr aktuell ist. Wer die Listen in diesem Durchlauf neu baut, baut sie
  ohnehin; wer sie liest, ohne dass sie neu gebaut werden – RSR aus, ein übersprungener Durchlauf –, liest keine
  verschwundene Figur. Gültige bleiben, die Dienste zwischen den Kämpfen arbeiten weiter. Ebenso fällt die nächste
  Aktion samt ihrem GCD, wenn ihr Ziel in keinem Platz der Tabelle mehr steht (`ActionUpdater.DropGoneTargets`): Die
  Entscheidung über True North liest das Ziel des vorigen Durchlaufs, bevor die Rotation neu wählt. Ohne das endet das
  Spiel womöglich, wenn sich der Boss zwischen zwei Durchläufen auflöst (Upstream behob denselben Zugriff in 49085b93a mit
  einer Neuauflösung über die Id und nahm sie in c79f584a5 wieder heraus). Verglichen wird hier die Adresse mit allen
  Plätzen, nicht der Wrapper: Ein Ziel, das aus dem Spielziel stammt, ist ein eigener Wrapper ohne Platz
  (`CreateObjectReference`) und fiele sonst in jedem Durchlauf. *Preis:* True North kommt nach dem Verschwinden eines
  Ziels höchstens einen Durchlauf später.
- *Zwischen den Durchläufen* (Effekt-Hooks): Jede Schleife über eine Liste des letzten Durchlaufs überspringt eine
  Figur, die nicht mehr aktuell ist, bevor sie sie fragt.
- *Neuer Inhaber desselben Platzes (A832):* Der feste Speicherblock gibt einer Figur, die
  einen frei gewordenen Platz übernimmt, dieselbe Adresse; der Adressvergleich hält sie für die alte. Abstürzen kann das
  nicht (die Funktionstabelle ist gültig), aber ein Halter liest dann eine andere Figur – einen Tankbuster, der nicht
  gewirkt wird, ein Tankwechselziel, das ein anderer Gegner ist. Wo die Id beim Anlegen gelesen wurde (Tankbuster:
  `Cast.SourceId`; Tankwechsel: beim Setzen von Ziel und Rückholquelle), vergleicht die Bereinigung nach dem
  Adressvergleich auch die Id (`IsCurrent(id)`); erst der bestandene Adressvergleich erlaubt die Frage nach ihr.
- *Kosten:* ein Wörterbuchzugriff und ein Lesen der Tabelle je gehaltener Figur und Bild, wo eine Id gehalten wird dazu
  ein Lesen der Figur nach bestandenem Vergleich; höchstens ein Lauf über die Tabelle je Bild, wenn ein Wrapper unbekannt
  ist. Angelegt wird nur ein Eintrag je neuem Wrapper, höchstens fünf je Platz (die Arten, für die Dalamud Wrapper führt).
- *Vorbild (BossModReborn 35a908a, `WorldStateGameSync.UpdateActors`):* BMR hält keine Figur des Spiels über ein Bild
  hinaus. Es liest jedes Bild die Objekttabelle direkt, vergleicht je Platz die `EntityId`, führt eigene Kopien
  (`Actor`, die Wirkinformation als `ActorCastInfo`) und entfernt eine Kopie, sobald ihre Figur den Platz verlässt;
  `GetCastInfo` ruft es nur an einer Figur, die im selben Bild in der Tabelle steht. Darum stürzt es an derselben
  Stelle nicht ab (A827).
- *Preis:* Eine Figur, die ihren Platz an eine neue derselben Art abgegeben hat, besteht die Prüfung (gleiche Adresse,
  gültige Tabelle) – kein Absturz, aber eine fremde Figur für den Rest des Bildes; die Listen sind im nächsten Durchlauf
  wieder richtig. Die Blickwache hält dafür nur die Id.

**Vierte Invariante: Dienste außerhalb des Kampfes hängen nicht am Zustand von RSR (A576).** Der Rahmen („Der Rahmen:
eine Entscheidung pro Frame“) läuft nur, solange RSR an ist (`DataCenter.IsActivated`: Auto, Manuell oder Lernmodus).
RSR schaltet sich ab Werk 30 s nach jedem Kampf ab („Turn off after combat ends"), ebenso beim Gebietswechsel und in
Zwischensequenzen. Was eine Rotation zwischen den Kämpfen tut, unter einer eigenen Einstellung und über die Fenster des
Spiels, hängt deshalb nicht an ihm:
- *Regel:* Jede Rotation hat neben `UpdateInfo` (je Frame, nur bei eingeschaltetem RSR, vor der Entscheidung) einen
  zweiten Einstieg, `UpdateServices`, den `MajorUpdater` in jedem Frame ruft, in dem die Spielfigur geladen ist – an
  oder aus, auch beim Gebietswechsel und in Zwischensequenzen, nach dem Bau der Listen. Dort stehen die Dienste, die
  keine Kampfaktion wählen: Fenster des Spiels lesen und bedienen, Empfehlungen vorbereiten, Belegungen außerhalb des
  Kampfes. Was eine Kampfaktion wählt, bleibt in `UpdateInfo`; jeder Dienst steht an genau einer der beiden Stellen.
- *Grund:* Im Crucible öffnet das Spiel vor jedem Kampf das Hornfenster, nach dem Gang über das Brett und einer
  Ladezeit; RSR ist dann längst aus. Hinge der Dienst am Rahmen, blieben die Hörner, wie sie stehen, das Teamfenster
  zeigte keine Empfehlung, Rast und Laden keinen Vorschlag (seine Meldung, 05.11.2026). Der Blaumagier bekäme sein Set
  nur in den ersten 30 s nach einem Kampf verbessert, der Beastmaster im Dungeon keine Boss-Belegung, wenn der Weg zum
  Boss länger dauert.
- *Warum auch beim Gebietswechsel:* Am zweiten Kampf des ersten Bretts ließ sich RSR im Hornfenster nicht einschalten
  (seine Meldung, 05.11.2026): Ein Zustand des Spiels schaltet es in jedem Frame wieder ab – „Turn off during cutscenes"
  oder „Turn off during area transitions" –, und beim Gebietswechsel läuft der ganze Rahmen nicht. Welcher Zustand es
  ist, ist nicht belegt; die Sondenzeile beim Öffnen des Hornfensters nennt den Zustand von RSR und die
  gesetzten Zustände des Spiels. Daedalus bedient das Hornfenster in jedem Frame, nur an „eingeloggt, Spielfigur da"
  gebunden (74659a6, `Plugin.OnFrameworkUpdate`, Werkzeugquelle aus dem Spielbetrieb); dieselbe Bindung gilt hier.
- *Gegnerliste:* `TargetUpdater` baut die Listen nur bei eingeschaltetem RSR oder eingeschaltetem automatischen Start,
  und nie beim Gebietswechsel; bei ausgeschaltetem RSR mit nur automatischem Start außerhalb des Kampfs alle 200 ms
  statt in jedem Frame (Upstream 5c0ae7580, Kosten). Ein Dienst, der Gegner liest, fragt `DataCenter.HostileListLive`
  (in diesem Frame gebaut, `TargetUpdater.UpdatedThisFrame`, auch leer gebaut, wenn es kein Objekt gibt) und wartet
  sonst; zwischen zwei Aufbauten sähe er die Gegner des vorigen. Mit automatischem Start läuft ein solcher Dienst bei
  ausgeschaltetem RSR deshalb seltener, nicht später als 200 ms. Ist beides aus, baut niemand die Listen von selbst; ein
  Dienst, der Gegner braucht, bittet darum (`DataCenter.AskForHostileList`, A1444), solange er etwas zu tun hat, und
  `MajorUpdater` baut sie im nächsten Frame im selben Takt wie mit automatischem Start. Die Bitte schaltet nichts ein:
  RSR wählt weiter keine Aktion. *Wer bittet:* der Beastmaster außerhalb des Kampfes für die Belegung der Hörner
  (Konzept 01, „B5 – Belegung vor dem nächsten Kampf“); er ginge sonst nach einem Weg von mehr als 30 s – so spät
  schaltet sich RSR ab Werk ab – mit der Belegung des letzten Kampfes in den Bosskampf. Die Dienste ohne Gegnerliste
  (Hornfenster, Teamfenster, Rast, Laden, Set des Blaumagiers) brauchen keine. *Optionen:* (0) ohne Bitte: die Flächen-Begleiter
  des Rudels stehen im Bosskampf; (a) die Listen immer bauen: jeder Job trüge die Kosten, die Upstream 5c0ae7580 abgeschafft hat; (b) gebaut: Kosten nur beim
  Beastmaster, ein Aufbau je 200 ms.
- *Gebietswechsel:* Ein Dienst, der etwas schreibt, das das Spiel beim Laden ersetzt (das Set des Blaumagiers), prüft
  den Gebietswechsel selbst.
- *Was „aus" weiter heißt:* Aus wählt RSR keine Kampfaktion. Ein Dienst handelt nur unter seiner eigenen Einstellung,
  deren Text sagt, was er tut, und hat dort sein „Off"; ist die Rotation in der Rotationsliste abgeschaltet (nicht: RSR
  aus), läuft keiner ihrer Dienste.
- *Gegenthese 1 (wer RSR ausschaltet, will keine Eingriffe):* Nicht widerlegt für den Einzelfall, widerlegt als Regel:
  Der Zustand gilt der Rotation, und RSR schaltet ihn selbst ab, ohne dass der Spieler das wollte. Wer die Hörner oder
  das Set selbst führen will, schaltet den Dienst ab; eine Handänderung hält ohnehin: Setzt er die Belegung, die Hörner
  oder das Set selbst, übernimmt RSR sie und überschreibt sie nicht (Konzept 01, „B5 – Belegung vor dem nächsten Kampf“;
  Konzept 21, „K6 – Hörner vor dem Kampf belegen“; Konzept 01, „BLU“, „Alle gelernten Zauber nutzen: das Set“).
- *Gegenthese 2 (doppelte Ausführung):* Liefe ein Dienst an beiden Stellen, klickte er zweimal je Frame. Deshalb steht
  er nur in `UpdateServices`.
- *Gegenthese 3 (ein Frame Versatz):* Im Kampf liest eine Regel in `UpdateInfo`, was ein Dienst im vorigen Frame
  festgestellt hat (etwa den Kampf im Brett). Ein Frame liegt unter jeder Wirkzeit und Animationssperre; am Beginn eines
  Kampfes ist der Kampf im Brett einen Frame später bekannt.

### Was ein Frame kostet

Jeder Frame rechnet die ganze Entscheidung neu: Ziele, Flags, die GCD-Kette und im Einschiebefenster die
Fähigkeitenkette, je `CanUse` die Zielsuche über alle Kandidaten. Was ein Durchlauf kostet und welcher Schritt davon
trägt, misst die Kostenzeile je Schritt nach jedem Kampf (A310); Messstand und Maßstab stehen in Konzept 24,
„Ausgangsstand der Codebasis“. Die Kostenzeile nennt auch die Zeit, die die Übersetzung neuer Methoden (JIT) im
Spielthread kostete; RSR übersetzt den Kern beim Laden und jede Rotation bei ihrem Wechsel vorab auf einem
Hintergrundthread (Konzept 24, „Der erste Pull: Übersetzung beim ersten Aufruf“ und
„Der erste Aufbau der Rotationen eines Jobs“).

Drei Regeln halten die Kosten eines Frames unabhängig davon, wie oft eine Frage gestellt wird (A325):
- **Keine Suche in der Objekttabelle pro Eintrag oder pro Lesen.** `SearchById` und `Status.SourceObject` laufen
  linear über jeden Platz der Tabelle (Dalamud, `ObjectTable.SearchById`); ein fehlendes Objekt kostet die ganze
  Tabelle. Was eine Schleife oder eine oft gelesene Abfrage von Objekten wissen muss, wird einmal je Frame erhoben
  (`StatusHelper.IsFromPlayer`: die Objekte des Spielers für die Prüfung „vom Spieler") oder nach dem billigen Test
  gefragt (`IsOwnPartyMarker` erst nach dem Pfad des Markers; „vom Spieler" erst für einen Status mit gesuchter Id, wie
  Upstream seit 7.5.7.10 fragt, A434).
- **Erkennen, wo die Tatsache entsteht.** Ein Effekt ist ein Marker oder keiner, wenn er entsteht; die Warteschlange
  nimmt nur auf, was ein Leser abfragen kann (`DataCenter.IsTrackedVfxPath`, seit 7.5.7.10 von Upstream: die vier
  Markerlisten und jeder Lock-on-Effekt; das Spiel legt jeden Marker des Blatts `Lockon` unter `vfx/lockon/eff/` ab,
  A434). Ohne diesen Filter stünden dort alle Effekte aller Figuren fünf Sekunden lang, und jeder Leser liefe bei jedem
  Lesen über alle – im Critical Engagement die Skill-Effekte von 48 Spielern.
- **Eine Antwort aus der Historie einmal je Frame und Mitglied.** Für ein Gruppenmitglied läuft `GetTTK` über die
  ganze Gesundheitshistorie der Gruppe (240 Proben); die Heilzielwahl fragt es mehrmals je Mitglied. Es merkt sich die
  Antwort für den Frame, eine neue Probe verwirft sie (`ObjectHelper.ForgetTimeToKill`). Für Gegner liest es seit
  Upstream 3c6ce9ee2 die Rate aus `TimeToKillTracker`, einen Wörterbuchzugriff ohne Lauf über eine Historie (A341).

Woher die Kosten kommen: Upstream prüft die Herkunft eines Status über die Objekttabelle; jede Regel des Forks mit
Statusabfragen vervielfacht die Lesungen. Teuer ist, was bei jedem Lesen neu sucht, nicht die Zahl der Regeln (A325).
Status liest jede Fork-Stelle über `StatusHelper.GetStatuses`, nicht über Dalamuds `StatusList`, die bei jedem Zugriff
eine Liste und je Status ein Objekt anlegt – Speicherbereinigung im Spielthread, je Frame und Figur. Ausnahmen und
Prüfmittel: Konzept 24, „Eine Suche, austauschbare Bedingungen“; was die Bereinigung kostet: Konzept 24,
„Ausgangsstand der Codebasis“.

**Nicht umgestellt, mit Grund:**
- *Die Erkennungsabfragen von `DataCenter` je Frame merken* (`IsHostileCastingAOE`, `AreaHitAnnounced` und
  Verwandte): Nach dem Filter laufen sie über wenige Marker und die Wirkenden; A310 hat das Merken öffentlicher
  Eigenschaften ohne Beleg verworfen, und ein Beleg liegt nicht vor.
- *`HostileTarget` je Frame merken:* Jedes Lesen sucht bis zu den Gegnerplätzen. Ein Merken je Bild (Schlüssel: das
  Bild, wie bei `GetTTK`) griffe nicht über die Frame-Grenze und wäre baubar; nicht umgestellt, weil die Kostenzeile die
  Suche nicht als eigenen Posten ausweist (die Rotationsentscheidung kostet im Mittel 0,25 ms je Durchlauf, Konzept 24,
  „Ausgangsstand der Codebasis“). Weist eine Messung sie als Posten aus, folgt das Merken je Bild. Ausgeschlossen bleibt
  nur eine zeitbasierte Merkhilfe: Sie griffe über die Frame-Grenze, wovor die dritte Invariante warnt.
- *Die Zielsuche je `CanUse`* (Upstreams Aufbau): ein Umbau des Kerns ohne Messung, welcher Teil trägt.

**Der größte Posten war die Rotfärbung gesperrter Aktionen auf der Hotbar** (A334): 0,78 ms je Durchlauf, weil sie in
jedem Bild die Aktionsliste der Rotation neu baute (`CustomRotation.AllActions` legt bei jedem Lesen eine neue Liste
an). Seit Upstream 7.5.7.5 liest sie die einmal gebaute Liste (`RotationUpdater.CurrentRotationActions`) und kostet 0,04
ms; der größte Posten ist seitdem die Rotationsentscheidung mit allen Sonderregeln (Konzept 24,
„Ausgangsstand der Codebasis“). Im Critical Engagement lagen die Spitzen vor diesem Umbau bei bis zu 70 ms (Protokolle
16. und 17.10.2026, A286, A299); eine Messung dort danach liegt nicht vor.

**Prüfgrad:** statisch am Code und an Dalamuds Quelltext (master, 17.10.2026); Compile im CI-Lauf; Kosten aus den
Kostenzeilen seiner Protokolle (Konzept 24, „Ausgangsstand der Codebasis“). Die Annahme über die Zahl der Effekte im
Critical Engagement ist ein Schluss, nicht gemessen.

### „Vom Spieler" heißt auch: von einem Objekt, das ihm gehörte

**Sachstand:** `StatusHelper.IsFromPlayer` zählt einen Status als vom Spieler, wenn seine Quelle der Spieler ist oder
ein Objekt, das ihm in diesem Gebiet gehört hat, auch wenn es nicht mehr da ist. Die Ids erhebt
`StatusHelper.NoteOwnedObjects` einmal je Frame aus dem Update, direkt nach den Zielen (`MajorUpdater`), und behält sie
bis zum Gebietswechsel; eine Statusabfrage außerhalb des Updates erhebt selbst, wenn die letzte Erhebung älter als ein
Frame ist. Je Frame statt nur bei Bedarf, damit auch ein Begleiter gesehen wird, der nur zwischen zwei Statusabfragen
lebt. Eine Id, unter der die Tabelle ein Objekt eines anderen Besitzers zeigt, fällt heraus.
Bei ausgeschaltetem RSR (und ausgeschaltetem automatischem Start) erhebt `StatusHelper.NoteOwnedObjectsWhileOff` alle
200 ms, im Takt der Gegnerliste ohne eingeschaltetes RSR (`TargetUpdater.AutoOnTargetIntervalMs`, A1442): RSR schaltet sich ab Werk 30 s
nach jedem Kampf selbst ab; beschwört er dann ein neues Karfunkel, kennte RSR das alte sonst nicht und legte nach dem
Einschalten eine zweite Ladung Schimmerschild auf den stehenden Schild. Ein Begleiter, der einen Status legt, steht länger als
200 ms; je Frame zu erheben, brächte dort nichts und kostete ein Vielfaches. Nicht erhoben wird beim
Gebietswechsel, der die Ids ohnehin vergisst, und in Zwischensequenzen.

**Anlass, seine Meldung (03.11.2026):** „ich caste am anfang als smn schimmerschild und dann obwohl es noch da ist, vor
schadenseingang nochmal" – die Doppelzündung, die A9 als einen der ersten Fehler des Forks behoben hatte.

**Ursache, an seinem Mitschnitt belegt** (ACT und `DefenseTrace.log` vom 03.11.2026, Build a885b43bf): Den Schild legt
Karfunkel, nicht der Beschwörer; Quelle des Status Schimmerschild (2702) ist das Objekt Karfunkel. Jede Beschwörung
ersetzt Karfunkel durch ein neues Objekt mit neuer Id, die Demi (Sol-Bahamut) ebenso wie die Primae (Topas-Titan). Danach
gehört die Quelle des stehenden Schilds keinem Objekt des Spielers mehr: Die Prüfung `SourceObject?.OwnerId == playerId`
(Upstream; im Fork über die Ids je Frame, A325) findet das alte Karfunkel nicht und zählt den Schild als fremd.
Jede Frage „vom Spieler" sieht dann keinen Schild: die Sperre über `StatusProvide` in `CanUse`,
`RadiantAegisDueBeforeDemi` und `BMRShouldRefreshBefore`. Am 03.11.2026 dreimal:

| Kampf | Erster Schild | Karfunkel ersetzt | Zweiter Schild | Rest des ersten |
|---|---|---|---|---|
| Thordan (Extrem) | 18:09:16, BossModReborn-Raidwide | Topas-Titan 18:09:25, neues Karfunkel 18:09:30,9 | 18:09:31, Einzelabwehr | 15,2 s |
| Shinryu (Unreal), Lauf 1 | 19:00:41, vor der Demi | Sol-Bahamut 19:00:44, neues Karfunkel 19:00:59,6 | 19:01:00, Flächenabwehr, 0,8 s vor Gaias Zorn | 11,8 s |
| Shinryu (Unreal), Lauf 2 | 19:13:29, vor der Demi | Sol-Bahamut, neues Karfunkel vor dem zweiten Schild | 19:13:45, Flächenabwehr, 1,6 s vor Gaias Zorn | 14,3 s |

Im Kampf: Die zweite Ladung geht auf einen Schild, der noch steht, und fehlt bei der nächsten Gefahr – die Folge, die
A9 benennt („bei echter Gefahr war keine mehr da"). In beiden Shinryu-Läufen gemessen: 24 und 25 s nach dem zweiten
Schild kam Flutwelle, bewertet mit 68 und 79 % ungemindert, traf ihn mit 75 und 63 %, und die Flächenabwehr fand
keinen Schild („refused before: Schimmerschild (Cooldown)").

**Warum A9 das nicht traf:** A9 entfernte einen Zweig ohne Gefahrenbedingung. Hier ist die Gefahr echt, aber der Blick
auf den eigenen Schild blind. Die Lage entsteht durch den Wechsel des Begleiters, und der Schild vor der Demi (Konzept 12,
„Der Schimmerschild geht vor") macht sie zur Regel: Er geht genau vor dem Wechsel hinaus.

**Die Klasse:** jeder Status, den ein Begleiter, eine Beschwörung oder ein anderes Objekt des Spielers legt und der das
Objekt überdauert. Gemessen ist Schimmerschild. Gleich gebaut, nicht gemessen: die Status der Fee des Gelehrten, wenn
sie abgelöst wird, und die Begleiter des Beastmasters beim Wechsel. Die Korrektur sitzt deshalb an der einen Stelle, die
„vom Spieler" beantwortet, nicht beim Beschwörer.

**Wiederverwendung einer Id:** In beiden Mitschnitten stiegen die Ids der Begleiter innerhalb einer Instanz streng an;
dass das Spiel eine Id nie wiederverwendet, ist damit nicht belegt. Deshalb gilt die Erinnerung nur bis zum
Gebietswechsel, und eine Id, unter der die Tabelle das Objekt eines anderen Besitzers zeigt, wird gestrichen. Ein
fremder Status zählte nur dann als eigener, wenn seine Quelle eine wiederverwendete Id trägt und schon wieder
verschwunden ist, bevor eine Erhebung sie sah.

**Ausgeschlossen:**
- *Nur Schimmerschild umstellen* (`StatusFromSelf = false`): Auf dem Beschwörer kann nur sein eigenes Karfunkel den
  Schild legen, für diese eine Aktion wäre es richtig. Die Klasse bliebe offen.
- *Jeden Status ohne auffindbare Quelle als eigenen zählen:* Auch fremde Begleiter verschwinden; ein Debuff am Gegner
  von einem fremden, schon fortgerufenen Begleiter würde zum eigenen.

**Was im Kampf gilt:** Nach einer Beschwörung sieht RSR den stehenden Schild weiter. Eine zweite Ladung geht erst,
wenn der Schild innerhalb der Auffrischungsspanne endet (`StatusRefreshGcdCount`) oder fehlt; die Ladung bleibt für die
nächste Gefahr. Schlechter wird nichts, was RSR ohne die Erinnerung richtig sähe: Sie erweitert „vom Spieler" nur um
Objekte, die nachweislich seine waren. Kosten: ein Lauf über die Objekttabelle je Frame mit einem Mengenzugriff je
Objekt; ohne die Erhebung je Frame liefe dieselbe Suche, sobald eine Abfrage einen Status fremder Quelle trifft, in
einem Kampf also ebenfalls fast jeden Frame (Schluss).

**Optionen und Falsifikation:** (0) Nullvariante, Upstreams Prüfung: Quelle oder Besitzer der Quelle ist der Spieler –
nach jeder Beschwörung zählt Karfunkels Schild als fremd, und die zweite Ladung geht auf den stehenden Schild (dreimal
am 03.11.2026). (A) Gebaut: die Ids aller Objekte, die ihm im Gebiet gehörten, je Frame erhoben, bis zum Gebietswechsel.
(B) Nur bei Bedarf erheben: Ein Begleiter, der nur zwischen zwei Abfragen lebt, fehlte. Dazu die beiden unter
„Ausgeschlossen“. *Abwägung im Kampf:* (A) stärkt: Die zweite Ladung bleibt für die nächste Gefahr; in beiden
Shinryu-Läufen kam Flutwelle 24 und 25 s danach. Schwäche: ein Lauf über die Objekttabelle je Frame. Chance: Dieselbe
Stelle trägt die Fee des Gelehrten und die Begleiter des Beastmasters. Bedrohung: ein Begleiterwechsel bei
ausgeschaltetem RSR (gedeckt, unter *Sachstand*). (0) wiederholt die Doppelzündung, (B) übersieht kurzlebige Objekte bei
fast gleichen Kosten. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt an den drei Doppelzündungen. (2)
*Option falsch:* eine wiederverwendete Id; begrenzt durch die Streichung und den Gebietswechsel, unter „Wiederverwendung
einer Id“. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Objekt, das einen Status legt.

**Messmittel:** Der nächste Mitschnitt zeigt es ohne neue Zeile. Steht im ACT-Mitschnitt ein zweiter Schimmerschild,
während der erste noch läuft, nennt die `DefenseTrace.log` den Pfad, der ihn gewählt hat.

**Prüfgrad:** Ursache am Mitschnitt (ACT: Quelle des Status, Wechsel der Objekte; `DefenseTrace.log`: Pfad der zweiten
Zündung) und am Code; die Korrektur statisch und im Compile, im Spiel noch nicht beobachtet.

---

## B · Die Slot-Kette (identisch für jeden Job)

```
GCD()                                    Ability()
─────────────────────────────────        ─────────────────────────────────
 1  CommandNextAction (GCD)               1  NoCasting-Sperre
 2  Rotation wartet, NoCasting-Sperre     2  Einschiebesperre (gemessenes Fenster,
 3  Kanal-/Wirksperren (Orbonne, PLD,        vor der ersten Messung 0,5 s; nicht
    AST, BLU, NIN-Mudra, PvP-Schutz,         im Notheilzweig)
    PvP-GCD-Sperre)                       3  Kanal-/Wirksperren (Orbonne, PLD,
 4  EmergencyGCD                             AST, BLU)
 5  MyInterruptGCD                        4  CommandNextAction (oGCD)
 6  StopEnemyCast (Betäuben, Schlaf)      5  Rotation hält, NIN-Mudra-, PvP-Sperre
 7  SleepFurtherAttacker (Gewölbe)        6  Befohlener Gegenstand
 8  DispelGCD                             7  UseAbility aus / Wirken läuft / Fesselung
 9  ProvokeGCD                            8  Notheilzweig: nur EmergencyHealAheadOfGcd
10  RaiseSpell   (wenn RaisePlayerFirst)  9  InvulnerabilityAgainstReportedDeath ·
11  MoveForwardGCD                           KeepPlacedAreaOffIdleEnemies
12  CriticalHealGcd                      10  EmergencyAbility
13  HealAreaGCD                          11  Tankbuster-Plan (nur Tanks, Option):
14  HealSingleGCD                            Minderung nach Bedarf oder Unverwundbarkeit
15  DefenseAreaGCD                       12  Tankwechsel (nur Tanks, Option):
16  DefenseSingleGCD                         Shirk auf den Co-Tank, dann Zurückprovozieren
17  RaiseSpell   (sonst)                 13  InterruptAbility
18  HotAgainstDot                        14  Betäuben (Tank: Low Blow, Nahkampf: Leg Sweep)
19  GeneralGCD                           15  DispelAbility
20  Heilung ohne Anlass                  16  Shirk (befohlen)
    (HealWhenNothingTodo)                17  TankStance
                                         18  AntiKnockback
                                         19  TrueNorth (nur befohlen) · befohlene
                                             HealAreaAbility · Heilung für die
                                             kritische Klasse
                                         20  ProvokeAbility
                                         21  HealAreaAbility
                                         22  HealSingleAbility
                                         23  SpeedAbility (nur befohlen)
                                         24  DefenseAreaAbility
                                         25  DefenseSingleAbility
                                         26  MoveForward / MoveBack
                                         27  HP-Potion
                                         28  Phönixfeder
                                         29  ProtectiveAbility
                                         30  TrueNorth
                                         31  Tinktur im Burst (BurstMedicineWindow)
                                         32  AttackAbility
                                         33  GeneralAbility
                                         34  MP-Potion · GeneralUsing · Speed
```

**Warum True North und Provozieren dort stehen** (A1731):
- *True North hinter Heilung, Abwehr und Schutz* (30), außer du befiehlst es. Es ist reiner Schaden, der Positionsbonus eines GCDs, und fällt im letzten
  Webplatz vor diesem GCD. Will ein Nahkämpfer dort Feint gegen einen angekündigten Raidwide, Second Wind oder Bloodbath, käme der Schutz hinter ihm
  einen GCD später und träfe, fiele der Treffer dazwischen, auf eine ungeschützte Gruppe. *Preis:* Selten entfällt der Bonus eines GCDs (rund 60
  Potenz); die Ladung bleibt.
- *Provozieren vor der gewöhnlichen Heilung* (20). Greift ein Gegner ein Mitglied an, das kein Tank ist, kostet jeder Schlag dort ein Mehrfaches
  dessen, was er am Tank kostet, und bei einem Boss das Leben. Die Eigenheilung des Tanks kommt dafür einen Webplatz später, rund 0,7 s. Steht jemand in der
  kritischen Klasse, geht seine Heilung weiter vor: Sie fällt im Notheilzweig (8), in `EmergencyAbility` (10) und als Erstes unter den Heilungen (19).
- *Haltung vor der Heilung* bleibt: Ohne sie verliert der Tank die Gegner an die Gruppe, und sie fällt höchstens einmal je Kampf.
- *Gegenthese:* „Der Unterschied ist ein Webplatz.“ Richtig, und er fällt nur ins Gewicht, wenn beides zugleich ansteht; dann aber steht auf der einen Seite ein
  Treffer auf die Gruppe, auf der anderen ein Positionsbonus oder eine Heilung, die niemanden rettet.

**Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden** (`ProtectiveAbility`, alle Jobs). Heil- und
Abwehrflagge öffnen die Plätze 21, 22, 24 und 25. Eine Rotation hat daneben Schutz, der an einer eigenen Bedingung hängt, ohne eine
dieser Flaggen: die Gesundheit des Spielers unter der Schwelle seiner Aktion, ein angekündigter Raidwide auf ihn, eine laufende
Trefferserie auf die Gruppe. Er hat einen eigenen Platz, vor Tinktur und Angriffsfähigkeiten.
- *Was dort steht:* Krieger – Raw Intuition und Bloodwhetting, Thrill of Battle, Equilibrium unter ihrer Schwelle; Samurai –
  Tengentsu und Third Eye unter seiner; Beschwörer – Radiant Aegis vor einem angekündigten Raidwide; Weißmagier, Gelehrter, Weiser –
  Glocke, Seraphism, Panhaima in eine Trefferserie, die die Gruppe unter die Heilschwelle brächte; Monster-Hunter-Prüfungen – der
  Mega-Trank unter seiner Schwelle (`DutyRotation.ProtectiveAbility`).
- *Was in `GeneralAbility` bleibt,* weil kein Treffer darauf wartet: Pflege und Verbrauch vor dem Verfall. Bloodwhetting bei jeder
  Abklingzeit ohne lebenden Heiler (Schaden, der den Krieger unter die Schwelle bringt, öffnet den Schutzplatz), Sheltron an der
  vollen Leiste, Druochole vor dem vierten Stapel, Tempera Grassa und Earth's Reply vor dem Ablauf ihres Status (zwei GCDs
  Vorlauf), die Karten des Astrologen vor der nächsten Ziehung, Kardia und Rhizomata. Soteria bleibt dort, weil der Weise nur
  eine Angriffsfähigkeit hat, Psyche alle 60 s.
- *Grund:* Hinter den Angriffsfähigkeiten kommt der Schutz erst, wenn keine mehr bereit ist. Im Burst des Kriegers (Inner Release,
  Infuriate, Upheaval, zwei bis drei Onslaught, Primal Wrath) sind das mehrere GCDs, in denen er unter 60 % weiter fällt, während
  seine eigene Heilung bereit liegt.
- *Optionen:* (0) Alles hinter dem Schaden. (A) Je Rotation dieselbe Prüfung an den Anfang der Angriffsfähigkeiten: Sie läuft nur mit
  Gegnern in Reichweite, und jede Rotation wählt den Platz neu. (B) `GeneralAbility` als Ganzes vor den Schaden: Dann nehmen
  Pflegeaktionen, das nächste Lied und die Ziehung der Karten dem Burst die Plätze. (C) Gebaut: ein eigener Platz, der nur Schutz fragt.
- *Abwägung im Kampf:* Stärke – Heilung und Barriere kommen im nächsten Webplatz statt nach dem Burst. Schwäche – eine
  Angriffsfähigkeit geht je Schutz einen Platz später, und der Schutz fällt gelegentlich einmal, wo ihn hinter dem Burst eine Heilung
  erübrigt hätte; seine Abklingzeit (Thrill of Battle 90 s) fehlt dann dem nächsten Einbruch. Chance – ein Tank ohne Heiler und der Pull. Bedrohung – eine hoch gestellte Schwelle macht aus Schutz
  Pflege und schiebt den Burst; das wählt der Spieler. Es überwiegt (C), Sicherheit vor Schaden.
- *Falsifikation:* (1) *Kein Defekt, die Heilflagge deckt das:* Der Heilpfad des Kriegers kennt Shake It Off und Nascent Flash,
  keine der drei Aktionen; der Samurai drückt Tengentsu sonst nur unter der Flagge der Einzelabwehr. (2) *Option falsch, der
  Schutz sollte auch vor den Heiltrank:* Der Heiltrank hat eine eigene, tiefere Schwelle und wirkt sofort; wer dort steht, braucht beides,
  und der Trank darf nicht auf drei Fähigkeiten warten. (3) *Ausgeliefert, und nichts ändert sich:* außerhalb des Bursts, wo der
  Webplatz ohnehin frei ist; der Gewinn liegt im Burst.

**Rotation wartet, Rotation hält (Upstream 207d2414c, A1052):** Eine Rotation kann melden, dass sie auf einen gesendeten
Schritt wartet, bis das Spiel ihn zeigt (`WaitingForActionUpdate`), und dass sie ihre Fähigkeiten hält
(`HoldAutomaticAbilities`, ab Werk dasselbe). Dann kommt aus `GCD()` nach dem befohlenen GCD nichts und aus dem
Fähigkeitenpfad nach dem befohlenen oGCD nichts, auch keine Notfallheilung; ein Befehl des Spielers
(`CommandNextAction`) geht dem Warten vor. gesendet wird über `TryUseAction` der Rotation, die einen Schritt verweigern
kann, den sie schon gesendet hat. Der Ninja nutzt es: bis zu einer Sekunde nach einem Mudra, bis das Spiel die nächste
Ninjutsu-Stufe zeigt, und während eine Ninjutsu-Stufe ansteht, die noch nicht gewirkt ist. Grund: Der Mudra-Status
erscheint erst mit der Antwort des Servers; ein zweiter Druck oder eine Fähigkeit davor zerstört die Folge. Dazu hält
jeder Ninja seine Fähigkeiten, solange Mudra auf ihm liegt (`CustomRotation_Ability`), auch in einer fremden Rotation,
die das Warten nicht meldet.

**Notheilzweig und Schritte vor dem Notfall:** Ist der GCD fällig, fragt `Invoke` den Fähigkeitenpfad nur nach einer
Heilfähigkeit für ein Mitglied der kritischen Klasse (`EmergencyHealAheadOfGcd`, Konzept 07,
„Die Notfallheilung zwischen zwei Zaubern“); die Einschiebesperre gilt dafür nicht. Vor `EmergencyAbility` jedes Jobs
stehen Holmgang oder Totenerweckung gegen einen gemeldeten tödlichen Treffer (Konzept 09, „Ein gemeldeter Treffer, der tötet“)
und das Auslösen einer gelegten Fläche, bevor ein ruhender Gegner hineingeht
(„Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“). Im GCD-Pfad geht `CriticalHealGcd` den Heilslots
voraus (Konzept 07, „Der Heil-GCD für ein Mitglied der kritischen Klasse“), und `HotAgainstDot` steht hinter allen
Heil-, Abwehr- und Wiederbelebungsslots vor dem Schaden (Konzept 08, „Schaden über Zeit: HoT gegen DoT“).

**GCD-Slot 8 beim Heiler (A565, A574):** Die Reinigung steht vor den Heilungen, nimmt den Platz aber nur für Zustände, die mehr
schaden als eine Heilung später: was am Ende tötet, was in einen schlimmeren umschlägt, was an Ort und Stelle hält und der Kontrollverlust am
angegriffenen Tank. Einem Mitglied der kritischen Klasse weicht jede davon, die tödliche nur, solange für alle tödlichen noch Zeit bleibt. Alles
andere wartet, bis weder Heilung noch Abwehr ansteht. Der Rang je Art: Konzept 07, „Reinigung oder Heilung".

**Befohlene Aktionen mit Ziel (Upstream 7.5.6.22, A264):** Ein DoActions-Befehl oder ein abgefangenes Makro kann ein
Ziel tragen – einen Platzhalter wie `<t>`, `<2>`, `<mo>` oder eine Zielart wie `<LowHP>`. Solange der Befehl in der
Warteschlange steht, gilt ein Objektziel für jede Zielsuche dieser Aktion, auch für einen Druck derselben Aktion aus
einem anderen Pfad und vor jeder Zielüberschreibung (`ActionTargetInfo.FindCommandObjectTarget`); ausgenommen sind
Aktionen ohne Reichweite und Wirkradius, die immer auf dich gehen. Eine Zielart ersetzt die Zielart der Aktion und eine
Zielüberschreibung, nicht aber „du selbst". Ist das Objektziel nicht erreichbar, sucht RSR wie ohne Befehlsziel.

**Eine geplante Aktion von BossMod verfällt mit ihrem Plan** (Upstream 2b29ec003, erweitert, A1692). Mit „Let BossModReborn Cooldown Planner
actions through“ (ab Werk aus) stellt RSR jede Aktion, deren Fenster im Plan offen ist, in die Warteschlange der befohlenen Aktionen.
- *Der Plan wechselt* (anderer Plan, anderer Boss, Aussetzung, BossMod entladen, Einstellung aus): RSR nimmt alle geplanten Aktionen heraus.
  BossMod meldet das als Ereignis.
- *Derselbe Plan, aber das Fenster ist weg:* Ein Phasenwechsel verschiebt die Zeiten, und BossMod meldet kein Ereignis (`PlanManager.Update`
  feuert nur bei anderem Plan oder anderer Zuständigkeit, 4be471545). Nennt der nächste Abruf die Aktion nicht mehr als offen, nimmt RSR sie
  heraus. Im Kampf: Der Plan hält das Fenster für Reflexion noch 20 s offen, der Boss wechselt vorher die Phase, und der große Treffer der
  neuen Phase hat sein eigenes Fenster. Ohne die Regel drückte RSR Reflexion noch im alten Fenster, und sie fehlte beim Treffer.
- *Ein gescheiterter Abruf ist kein leerer Plan.* BossMod antwortet ohne Plan mit einer leeren Liste; keine Antwort heißt, dass der Aufruf
  scheiterte. Dann gilt der letzte Plan mit fortlaufender Zeit weiter; sonst reihte der nächste Abruf eine schon gedrückte Aktion noch einmal ein.
- *Dein eigener Druck bleibt:* Hattest du dieselbe Aktion selbst eingereiht, tritt dein Druck wieder an die Stelle des geplanten, solange er
  nicht abgelaufen ist.
- *Gegenthese:* Der Abruf läuft alle 5 s, so lange kann eine Aktion ihr Fenster nach einem Phasenwechsel überdauern. Ein Abruf je Bild
  kostete jedes Mal einen fremden Aufruf samt Text; die Bereitschaft der Aktion grenzt den Rest ein.

**Was mit einem abgefangenen Tastendruck geschieht** (A1694), in dieser Reihenfolge:
1. Kann RSR die Aktion nicht übernehmen – die Stufe fehlt, oder sie klingt länger ab, als RSR es versucht, und „Intercept actions that
   are on cooldown“ ist aus –, gehört der Druck dem Spiel, gleich wie „Also pass your press to the game“ steht. Er ginge sonst verloren.
2. Ist „Check intercepted movement actions with BossModReborn“ an und der Landepunkt unsicher, geht die Bewegung nirgends hin, weder über
   RSR noch über das Spiel. Das gilt für jede Bewegungsart („Sicherheit des Landepunkts“), nicht nur für die zu einem abgelegten Objekt, und
   unabhängig von „Check where movement actions land“, die nur RSRs eigene Bewegungen betrifft. Beim Druck misst RSR gegen das Ziel, zu dem die Bewegung
   geht: das mitgegebene oder angewählte. Eine Bewegung, die nur zu Verbündeten geht (Aetherial Manipulation, in PvP Guardian), misst es
   nur gegen ein Mitglied – dieses, sonst das fokussierte –, nie gegen den Boss: Der Schwarzmagier hat den Boss angewählt und flieht aus dessen
   Fläche; am Boss gemessen wäre die Flucht selbst unsicher und fiele aus. Geht sie zu Gegnern wie Verbündeten (Icarus, Thunderclap, Slither) und bekommt nur RSR
   den Druck, zählt das fokussierte Mitglied zuerst, wie bei RSRs Zielwahl. Ohne Ziel lässt sich nichts messen, und der Druck läuft weiter. Bevor RSR die Bewegung später ausführt, misst
   es erneut, gegen das Ziel, das es dann wählt. Der Schalter je Aktion, der die Prüfung auslässt, gilt auch hier.
3. Sonst übernimmt RSR den Druck, und „Also pass your press to the game“ entscheidet, ob das Spiel ihn zusätzlich bekommt – für eine
   geprüfte Bewegung ebenso wie für jede andere Aktion.

**Ein abgefangener Tastendruck auf einen Verbündeten behält sein Ziel.** Drückt der Spieler eine freundliche Aktion und
gibt das Spiel dabei ein Gruppenmitglied oder ihn selbst als Ziel mit, geht der Befehl auf dieses Ziel, wie bei einem
Makro (`ActionQueueManager.PressedFriendlyTarget`).
- *Im Kampf:* Der Dunkelritter wählt den zweiten Tank an und drückt The Blackest Night, während noch 3 s Abklingzeit
  laufen. Das Spiel lehnt ab, RSR führt den Druck 3 s später aus. Ohne die Regel geht der Schild auf den, den RSRs
  Zielregel wählt, etwa auf ihn selbst; mit ihr auf den Angewählten. Ist die Aktion sofort bereit, geht der Druck ohnehin
  durch („Also pass your press to the game“, ab Werk an).
- *Welches Ziel gilt:* Das Spiel übergibt den Angewählten, ohne Ziel eine leere Id; ein Mouseover-Plugin übergibt den
  Überfahrenen (BossModReborn, `ActionManagerEx.UseActionDetour`, e5bdd0b6d; Werkzeugquelle). Ein Gegner als Ziel einer
  Heilung zählt nicht, dann sucht RSR wie bisher.
- *Ausnahme:* Mit „Hard target for all actions“ wählt RSR selbst Verbündete an; dann ist das angewählte Ziel womöglich
  RSRs letztes Heilziel und zählt nur, wenn das übergebene ein anderes ist.
- *Gegnerische Aktionen* behalten RSRs Zielwahl: Im Automatikbetrieb setzt RSR das Angriffsziel selbst, im manuellen
  greift es ohnehin das Ziel des Spielers an.
- *Optionen:* (0) nur Makros tragen ein Ziel (Upstream 2c581ee3e): Der Druck landet auf dem Falschen. (A) gebaut. (B)
  jedes übergebene Ziel, auch das von RSR gesetzte: Der Schild ginge auf ein altes Heilziel.
- *Gegenthese:* Ein nur nebenbei angewähltes Mitglied bekommt die Aktion. Genau das täte das Spiel ohne RSR, und wer eine
  Aktion von Hand drückt, erwartet es.

Der Tankbuster-Plan (11) und der Tankwechsel (12) sitzen hinter `EmergencyAbility`, damit eine Unverwundbarkeit, die an
ihrer Schwelle zündet, vorgeht, und vor allem anderen, weil beide an einem Tankbuster hängen (Konzept 09,
„Gemessener Tankbuster: das geringste Mittel" und „Tankwechsel nach einem Tankbuster"). Der Plan drückt die Minderungen,
die ein gemessener Tankbuster braucht, oder die Unverwundbarkeit, und steht vor dem Wechsel, der hält, solange sie
bereit ist. Der Rückstoßschutz (18) steht vor den Heilslots, weil er nur vor dem Treffer wirkt und ein Rückstoß über
eine Kante oder in eine Fläche ohne Rücksicht auf die LP tötet; eine Heilung danach holt das nicht zurück (meine
Ableitung). Plan und Wechsel haben keinen befohlenen Eingang; Shirk (16) läuft nur auf Befehl. Solange der Plan
zurückhält (Konzept 09, „Wann zurückgehalten wird") oder Heiliger Boden oder Meteoritenfall den Treffer abhalten, lehnt
`BaseAction.CanUse` für Tanks in jedem Slot bewertete Abwehr auf den Spieler ab, die der Plan nicht freigibt; frei
bleiben die Heilslots, Hilfe für andere, in der Flächenabwehr (24), was über ihn hinaus wirkt, und das Befohlene.

In jedem Slot, den die Duty-Rotation führt, fragt der Dispatcher zuerst sie (`DataCenter.CurrentDutyRotation`, nur mit
`UseDutyActions` oder in einem Quest-Kampf), dann den Job. Die Heilslots, GCD wie Fähigkeit, haben je zwei Eingänge:
zuerst den befohlenen (`CommandStatus`), dann den automatischen (`AutoStatus`). Abwehr-, Bewegungs-, Rückzugs- und die
übrigen Slots haben einen Eingang über `MergedStatus`, befohlen oder automatisch; ist der Slot befohlen, endet der
Befehl, sobald eine Aktion daraus ausgeführt ist (`ShouldEndSpecial`, `ResetSpecial`), und in der Abwehr gilt ein Befehl
als Treffer auf den Spieler, sodass auch der Schutz nur für ihn fällt (`SelfProtectionHitsMe`,
`CommandedDefenceRunning`).

Beide Ketten sind **fest verdrahtet** und für alle Jobs gleich. Daraus folgt:

- Alles oberhalb von `GeneralGCD` kann `GeneralGCD` **aushungern**: Solange ein
  Heilslot eine Aktion meldet, kommt kein Zweig in `GeneralGCD` dran,
  unabhängig davon, wie wichtig er ist. Findet der Heilslot keine (kein Mana, kein Ziel in Reichweite), läuft die Kette weiter.
- Wer proaktive Logik in `GeneralGCD` platziert, muss sie in `HealAreaGCD` und `HealSingleGCD` **wiederholen**, sonst
  greift sie im Heilfall nicht. Für einen HoT gegen einen gemessenen DoT trägt das der eigene Slot `HotAgainstDot` vor
  `GeneralGCD` (Konzept 08, „Schaden über Zeit: HoT gegen DoT“); ein HoT, den eine Rotation nur in `GeneralGCD` hält,
  fällt aus, solange ein Heilslot den GCD nimmt.

### Restzeit 0 eines Status: endlos oder gerade abgelaufen

**Geltende Regel** (`StatusHelper.LeftOrLasting`, A1542): Zeigt ein Status 0 s, gilt er als endlos, außer RSR hat ihn auf demselben Träger
und aus derselben Quelle eben auf sein Ende zulaufen sehen; dann ist er abgelaufen und hat 0 s.
- *Spiel:* Der Client führt für einen Status ohne Ende die Restzeit 0. Einen befristeten zählt er selbst bis 0 herunter, und erst die
  Nachricht des Servers nimmt ihn weg: bei Temporäre Unverwundbarkeit (Transcendent) 0,66 bis 0,95 s später (10. bis 13.12.2026, A1058).
- *Im Kampf:* Als endlos gelesen, galt ein Tank in dieser letzten Sekunde unter Heiliger Boden als für die ganze Vorausschau geschützt,
  und die Heilung für den Treffer danach wartete; ein Dunkelritter unter Walking Dead (dem Status, in den Totenerweckung am Todespunkt umschlägt) hatte am Ende seiner Frist scheinbar
  unbegrenzt Zeit; eine Heilung über Zeit lief ohne Ende, und die Schwelle des Mitglieds blieb gesenkt; eine ausgelaufene Verwundbarkeit auf dem Co-Tank
  löste Herausforderung aus.
- *Woran RSR es erkennt:* Liest es eine Restzeit von höchstens einem GCD, merkt es sich den Zeitpunkt des Endes je Träger, Status und Quelle.
  0 s heißt abgelaufen von diesem Zeitpunkt an, ein Bild Abstand zwischen der Uhr des Spiels und der des Rechners
  eingerechnet, und höchstens einen GCD lang; danach ist die Nachricht des Servers da oder der Status neu und endlos.
- *Verworfen:* (1) Das Blattfeld `IsPermanent`: In 27 Mitschnitten liefen 46 Status nur endlos, die es nicht nennt, und 34 nur befristet, die
  es nennt. (2) Je Status-Id merken, ob er je befristet war: 14 Status kamen in beiden Arten vor, darunter Betäubung und
  Schwäche. (3) 0 s überall als abgelaufen: Jeder endlose Status, etwa eine Tankhaltung, gälte als fehlend.
- *Preis:* Ein Leser, der einen Status zum ersten Mal bei 0 s liest, sieht ihn weiter als endlos.
- *Gilt nicht für* Sperren der eigenen Aktionen (`LocksActions`): Bis zur Nachricht des Servers steht die Sperre auch im Spiel.

### Status, unter denen nicht gehandelt werden soll („No-casting debuffs")

Die Liste `OtherConfiguration.NoCastingStatus` heißt in der Oberfläche „No-casting debuffs“ mit dem Text „Don't act
while you have any of these debuffs“. Ihr Leser ist nicht die NoCasting-Sperre der Slot-Kette (die hängt an der
Stopp-Liste gegnerischer Casts), sondern der Druck selbst, der Abbruch eines laufenden Zaubers und der Auto-Angriff
(`RSCommands_Actions`, `CancelCastUpdater`, `AutoAttackUpdater`); dazu wählt die Rotation keinen Zauber, den die Sperre
träfe (`ActionBasicInfo`). Alle fragen dieselbe Stelle (`ActionPenaltyWatch.WouldMeetLanding`), in PvE und PvP.

RSR ordnet jeden getragenen Status nach seinem Wirktext im englischen Blatt des Clients ein, gleich welche Sprache er
zeigt (`NoCastingStatusHelper`; alle 5.850 Zeilen des Statusblatts durchsucht, xivapi v2, 22.12.2026):
- *Schaden bei jeder Aktion* („with every action“, „each time an action“): Pyretic sechsmal (639, 960, 1049, 1133, 1599,
  3522) und Causality (514). Kein Druck, kein Auto-Angriff, solange der Status liegt; ein laufender Zauber wird
  abgebrochen.
- *Ein Augenblick, in dem Handeln schadet:* „Any movement when effect wears off will result in detonation“ (Acceleration
  Bomb siebenmal, Authority's Hold 4130), „if moving when the effect wears off“ (Churning 1270), „Will become Pyretic
  when this effect expires“ (Boiling 2898 und 4140, Heatstroke 4141, Arcane Fever 3387) und „A penalty will be assessed
  for any action, auto-attack, or movement taken after status ends“ (Extreme Caution 1132, 1269). RSR handelt bis zu
  diesem Augenblick und hält, was dann noch liefe: jede Aktion mit ihrer Animationssperre, einen Zauber dazu mit seiner
  Wirkzeit, je mit der Laufzeit bis zum Server – dieselbe Rechnung wie unter „BossModReborns „Stop everything!“ zu
  seinem Zeitpunkt“.
- *Übrige gelistete Status* (Buyer's Remorse 4342 und was der Spieler selbst einträgt): gehalten wird in den letzten 3 s
  (`ResolveWindow`, Upstreams Zahl). Glossomorph, Flesh Forward und Back und Directed Grotesquerie stehen auf der
  eingebauten Liste, wirken aber in Blickrichtung; für sie gilt „Blickrichtung halten vor einem Zwangsmarsch“, und nur
  mit „Keep your facing before a forced march“ aus gelten auch dort die 3 s für jeden Druck. Ein Zauber, der
  nicht vor diesem Fenster endet, beginnt nicht; einer, der vorher endet, läuft zu Ende.

Die ersten beiden Arten gelten auch für einen Status, der nicht auf der Liste steht: Sieben Zeilen der zweiten Art
stehen nicht in der eingebauten Liste (die Acceleration Bomb 4144, Authority's Hold, Churning und die vier Vorstatus von
Pyretic; Stand 22.12.2026), und ohne BossModReborn-Modul liefe RSR dort in die Strafe. Entfernt der Spieler eine
eingebaute Zeile, gilt sie für ihn nicht. Die Liste setzt sich aus der eingebauten und seinen Änderungen zusammen
(`ListChanges`); ein neuer Eintrag von Upstream erreicht deshalb jeden, der ihn nicht entfernt hat.

Ein Status ohne Restzeit zählt als endlos und hält in der zweiten und dritten Art nie. Hat RSR seine Restzeit vorher
ablaufen sehen, bedeutet null dagegen „jetzt fällig“, und die Sperre hält, bis das Spiel ihn entfernt. Motion Tracker
(5191) sperrt für seine ganze Dauer (Upstream).

*Beschleunigte Frist* (A1352). Setzt das Spiel einen laufenden Status auf dem Spieler mit anderem Zusatzwert neu, ohne
seine Restzeit zu verlängern, läuft er fünfmal so schnell ab, wie seine Anzeige sagt. RSR legt in diesem Augenblick sein Ende fest – jetzt
und ein Fünftel der gezeigten Restzeit – und zählt mit der Uhr dorthin. Liegt ein Fünftel einer späteren Anzeige früher, weil der Server die Restzeit neu schickte, gilt dieser Endpunkt (A1733). Ein
Fünftel der Anzeige in jedem späteren Bild wäre falsch, weil die Anzeige im gewöhnlichen Tempo weiterzählt: 1,4 s nach dem Wechsel von 7,98 s bleiben
wirklich 0,2 s, ein Fünftel der Anzeige sagt 1,3 s, und RSR begänne noch eine Aktion, die in Pyretisch endet. Verglichen
wird je Status und Quelle, damit derselbe Status zweier Gegner nicht als neu gesetzt gilt (die Quelle blieb bei
24 von 24 Trägern dieselbe). Das gilt für jede Regel, die nach dem Ablauf eines Status auf dem Spieler fragt:
Stillhalten, Blick („Umkehrung und Auge zur Laufzeit“), Zwangsmarsch und die Freigabe der Bewegungssperre.
- *Messung* (Mitschnitt vom 22.12.2026, Euphrosyne, Althyk und Nymeia): Spinnrad legt „Arcane Fever“ mit 20 s und
  Zusatzwert 0. Knapp 12 s später endet Zeit und Gezeiten, und der Status kommt mit 7,98 s und Zusatzwert 0x28 neu; bei
  allen 24 Trägern lief er 1,61 s danach ab. Bei sechs Trägern schickte der Server dazwischen die Restzeit noch einmal: 4,86,
  4,19, 3,97, 3,52, 3,52 und 2,19 s, abgelaufen nach 0,98, 0,85, 0,80, 0,71, 0,71 und 0,45 s. Seine Uhr läuft also fünfmal so schnell.
- *Umfang:* 18 von 18 Mitschnitten nach laufenden Status durchsucht, die ein Gegner mit anderem Zusatzwert und ohne
  neue Dauer neu setzte. Bei allen übrigen Funden ist der Zusatzwert eine Stapelzahl oder, einmal bei „Six Fulms Under“,
  eine Verlangsamung; das Blatt nennt dann Höchststapel oder eine Wirkung des Werts. Nur ohne beides gilt die Regel.
- *Im Kampf:* Nach Zeit und Gezeiten zeigt das Spiel 7,98 s. Zählt der Client sie im gewöhnlichen Tempo herunter
  (unbelegt, *Falsifikation*), begann RSR ohne BossModReborn noch kurz vor Pyretisch einen Zauber, der dann Schaden an ihm
  auslöst. Unter „Arcane Attraction“ drehte es ihn zu spät von Nymeia weg, mit BossModReborn ebenso, weil die Blickwache die
  Frist vom Status liest. Jetzt gilt für beides die wirkliche Zeit, und davor handelt er weiter.
- *Selbstprüfung:* Liegt der Status einen GCD nach dem errechneten Ablauf noch, war die Annahme für ihn falsch; bis zum Ende
  der Sitzung gilt für ihn wieder die Anzeige. Beides steht als Zeile im `DefenseTrace.log`.
- *Optionen:* (0) Nullvariante: Die Frist kennt nur ein BossModReborn-Modul, die Blickwache gar nicht. (a) Ab dem Wechsel
  sofort halten, ohne Rechnung: keine Zahl, bricht aber einen Zauber mit Restzeit ab, der noch fertig würde, etwa eine
  Wiederbelebung, und dreht zu früh. (b) BossModReborns Zeitpunkt lesen: Er nennt fest 1,7 s, nur mit Modul, und nur
  für das Stillhalten. (c) Das Tempo im Kampf lernen: Je Kampf kommt der Wechsel ein- bis zweimal, der erste bliebe
  ungeschützt. (d) Gewählt: ein Fünftel, gemessen, mit Selbstprüfung.
- *Falsifikation:* *Kein Defekt, der Client zählt selbst schneller:* Dann ist die Anzeige von selbst richtig, und RSR nimmt
  den kleineren der beiden Werte; ob er das tut, ist unbelegt. *Option falsch, ein anderer Kampf beschleunigt anders:*
  möglich, gemessen ist nur dieser; hält der Status länger, greift die Selbstprüfung, läuft er schneller ab, steht RSR
  wie bisher. *Ausgeliefert, und nichts ändert sich:* wenn das Spiel den Wechsel dem Client nicht als Zusatzwert zeigt;
  BossModReborn liest ihn dort (`Extra` 0x28, Quelltext e5bdd0b vom 18.12.2026).
- *Prüfgrad:* Mitschnitt, Blatt, Quelltext, Compile; im Spiel nicht beobachtet.

*Grund für die Rechnung statt fester 3 s.* Gemessen an der Beschleunigungsbombe bei Zeromus (22.12.2026, acht Träger, 18
s): Ein Mitglied, dessen sofort wirkende Aktion 0,89 s vor dem Ablauf ankam, blieb unversehrt, ebenso vier mit der
letzten Aktion 2,2 bis 3,0 s davor und eines ohne; getroffen wurde eines, dessen Aktion 0,09 s vor dem Ablauf ankam. Der
achte Träger wurde ohne jede Aktion getroffen, während er sich um 0,009 rad drehte. Der Ablauf kommt auf 0,05 s genau
zur angegebenen Dauer (16 Bomben und 89 Zellen, alle Mitschnitte vom 01. bis 22.12.2026). Ein Zauber, der die 3 s überragt, wurde
bisher begonnen und abgebrochen (Wiederbeleben, 06.12.2026), einer, der vorher fertig wäre, ebenfalls (Glare III, 02.
und 06.12.2026): je Fall ein GCD. Auto-Angriffe ruhten über die ganze Dauer jedes gelisteten Status, bei einer Bombe von
18 s also 18 s.

*Selbstprüfung im Kampf.* Trifft ihn im Augenblick des Ablaufs ein Schaden aus ihm selbst und lag seine letzte eigene
Aktion weniger als 3 s davor, war die Rechnung zu knapp: Für diesen Status hält RSR bis zum Ende der Sitzung wieder die
3 s. Lag keine Aktion darin, war es Bewegung, und nichts ändert sich. Trifft ihn der Schaden nach dem Ablauf, höchstens einen GCD später, und nach einer
Aktion, die erst dann ankam, straft dieser Status auch danach: Bis zum Ende der Sitzung hält RSR für ihn einen GCD über das Ende hinaus (A1733). Jeder Ablauf schreibt eine Zeile ins
`DefenseTrace.log` mit dem Abstand der letzten Aktion.

*Gegenthesen.* (1) „Eine Beobachtung bei 0,89 s belegt den Bereich darunter nicht.“ Richtig: Zwischen 0,09 und 0,89 s
ist nichts gemessen; gehalten wird ab Animationssperre und Laufzeit [Schätzung: 0,65 bis 0,8 s]. Dafür steht die
Selbstprüfung. (2) „Extreme Caution straft *nach* dem Ende.“ So sagt es sein Text; wie lange, ist unbelegt. BossModReborn gibt mit dem Ende
frei, RSR ebenso. Stimmt der Text wörtlich, trifft die erste Aktion danach in die Strafe; die Selbstprüfung hält ab dann einen GCD
länger, sodass es bei einem Treffer bleibt. Von vornherein länger zu halten, kostete jedes Mal einen GCD für eine
Strafe, die kein Werkzeug kennt. (3) „Churning straft nur Bewegung.“ Die Bombe sagt dasselbe
und straft auch die Aktion; der Preis der Vorsicht ist höchstens ein GCD.

*Bilanz:* Unter Bomben fehlen am Ende rund ein statt zwei GCDs und Auto-Angriffe nur für diese Zeit; unter den Vorstatus
von Pyretic und Authority's Hold hält RSR jetzt auch ohne Modul. Preis: der ungemessene Bereich unter 0,89 s, begrenzt
auf einen Treffer je Status und Sitzung.

*Verworfen:* feste 3 s für alles (Nullvariante); die fehlenden Zeilen in die eingebaute Liste eintragen, weil die
nächste neue Fassung wieder fehlte; BossModReborns feste Sekunde, weil sie die Wirkzeit nicht kennt.

**Vor der Landung** (A439). Ein Status, der jede Aktion bestraft, kommt mit dem Treffer, und eine Aktion, die in diesem
Augenblick noch läuft, nimmt den Schaden sofort; die Sperren über den liegenden Status kommen dafür zu spät.
`ActionPenaltyWatch` beantwortet die Zeit davor, für alle Jobs, in PvE und PvP (A755): Kein Status der Liste kommt in
PvP vor (alle aus PvE-Bosskämpfen, xivapi v2 am 13.11.2026), eine Ausnahme schränkte nichts ein und hätte keinen
technischen Grund.
- *Lernen:* Legt die Landung eines Wirkens einem Gruppenmitglied oder ihm einen solchen Status an (Effektart
  „Status auf Ziel“ mit der Status-Id, erkannt über `DamagesEveryAction`), ist das Wirken gelernt, gleich auf
  wen es fiel. `ActionPenaltyCasts.json` hält je Aktion den gelegten Status, über alle Sitzungen, gespeichert wie die
  übrigen gelernten Tabellen (Zusammenführung mit der Datei, wobei die zuletzt gesehene Status-Id gilt: Sie benennt den Status, eine höhere ist nicht mehr; nie ungeladen geschrieben, unlesbar als `.corrupt` beiseite).
  Die erste Sichtung schreibt „learned: …“ ins `DefenseTrace.log`, die Kopfzeile zählt die Einträge.
- *Widerlegen:* nach Konzept 13, „Stufe 4: Sperren nach Regel 6“, „4c – Pyretisch-Wirken“; die Zählungen hält
  `ActionPenaltySightings.json`.
- *Erkennen:* Jede gegnerische Figur, Helfer eingeschlossen, die ein gelerntes Wirken castet, dessen Status der Spieler
  nicht aus der Liste entfernt hat – auf ihn oder in einer Gestalt, die ihn erreicht (`DataCenter.CastReachesPlayer`).
  Verschwindet der Balken mindestens eine Aktualisierung vor seinem Ende, war das Wirken gestoppt (unterbrochen, Wirker
  tot) und landet nicht. Endet er an seinem Ende, gilt die Landung als sofort, bis sie gesehen ist oder einen GCD danach
  ausbleibt; ein dort abgebrochenes Wirken ist von einer späten Landung nicht zu unterscheiden. Dazu BossModReborns
  Sondermodus Pyretic (`Hints.SpecialModeIn`; „BossModReborns „Stop everything!“ zu seinem Zeitpunkt“).
- *Entscheiden:* Gemessen wird mit der Laufzeit eines Drucks bis zum Server (`TankbusterForecast.RoundTrip`). Kein Zauber
  wird gewählt, der bei der Landung noch liefe (`ActionBasicInfo.NeedsCasting`, Wirkzeit nach Zaubertempo und
  Spontaneität). Kein Druck, dessen Aktion samt Wirkzeit dann noch liefe (ein GCD wird vor seinem Druck gewählt, und die
  Landung ist seitdem näher), und kein Auto-Angriff innerhalb der Laufzeit. Ein laufender eigener Zauber, der dann noch
  liefe, wird abgebrochen (`CancelCastUpdater`). Was vorher fertig wird, läuft; sofort wirkende Aktionen gehen bis zur
  Laufzeit vor der Landung.

Im Kampf, am Fall vom 26.10.2026 (A427, ACT-Mitschnitt): „Heißes Herz“ (#43322, 4,7 s, Pilgers Pfad) landete um 21:09
auf einem Mitglied – die Landung trägt #960 als Effektart 0x0E – und tötete es; RSR hätte das Wirken dort gelernt. Um
21:15:51 begann es auf ihn, und RSR begann 0,8 s vor der Landung Wirbelströmung (3 s); Pyretisch traf mit rund 1,03 Mio.
Mit der Regel beginnt ab drei Sekunden und Laufzeit vor der Landung kein Wirbelströmung mehr, an seiner Stelle eine
sofort wirkende Aktion oder keine; nach der Landung hält die Sperre über den liegenden Status
(„Status, unter denen nicht gehandelt werden soll“). Preis: je Landung höchstens die Wirkzeit eines Zaubers ohne Zauber,
und ein Wirken auf ihn, das erst am Balkenende abbricht, hält bis einen GCD danach alles an. Am Abend galt das Wirken
dreimal ihm: einmal gelandet, einmal am Balkenende abgebrochen, einmal nach 1,8 s unterbrochen – das gibt sofort frei.

Grenzen: Die erste Landung eines unbekannten Wirkens trifft ungehindert, wenn kein BossModReborn-Modul den Sondermodus
meldet; gelernt wird aus ihr, auch auf einem Mitglied. Den Sondermodus melden nur Module, deren Kampf ihn kennt; die
Module von Pilgers Pfad kennen „Heißes Herz“ nicht. Die Liste „No-casting debuffs“ ist der Schalter: Ein eingebauter
Status, den der Spieler aus ihr entfernt, wird weder gelernt noch erwartet; eine eigene Option gibt es nicht, weil die
Regel einen belegten Tod behebt.

Ausgeschlossen: die Stoppliste gegnerischer Casts (`DataCenter.IsHostileStop`, ab Werk aus, von Hand gepflegt; sie
hielte jede Aktion für die ganze Wirkdauer, auch sofort wirkende und solche, die vorher fertig sind); ein festes Fenster vor
der Landung wie `PyreticThreshold` in BossMod (ffxiv_bossmod, ab Werk 1,0 s, Stand 4707e49c2 vom 28.10.2026): Es kennt
die eigene Wirkzeit nicht, ein Zauber, der davor beginnt, wird im Fenster abgebrochen, und sein GCD ist verloren.

**BossModReborns „Stop everything!“ zu seinem Zeitpunkt.** Gilt für alle Jobs, solange BossModReborn läuft und ein Modul
den Kampf kennt. BossModReborn meldet zu „Stop everything!“ (Komponente `StayMove`) den Modus Pyretic und den Zeitpunkt,
ab dem Handeln schadet. RSR handelt bis dahin weiter und hält erst, was dann noch liefe:
- *Zauber:* Er beginnt nicht, wenn Wirkzeit, eine Animationssperre und die Laufzeit bis zum Server an den Zeitpunkt
  reichen; an seine Stelle tritt eine sofort wirkende Aktion, wo der Job eine hat. Ein laufender wird abgebrochen, wenn
  er selbst noch liefe; die Sperre zählt dabei nicht, damit eine schwankende Laufzeit keinen Zauber abbricht, der eben
  noch passte.
- *Sofort wirkende Aktion und Auto-Angriff:* ihre Animationssperre, gemessen je Aktion
  (`ActionHelper.AbilityWindowFor`), und die Laufzeit reichen bis an den Zeitpunkt. Die Sperre zählt mit, weil unter
  einer Beschleunigungsbombe der Zustand im Augenblick des Ablaufs entscheidet: Eine Aktion, die 0,09 s vorher ankam,
  löste sie aus („Status, unter denen nicht gehandelt werden soll“).
- *Ab dem Zeitpunkt,* und wenn BossModReborn keinen lesbaren nennt, ruht alles, bis der Modus endet.

*Grund.* Der Modus kommt mit dem Status, nicht mit der Gefahr. Fast alle Stellen in BossModReborns Modulen, die ihn setzen
(alle gelesen, Quelltext e5bdd0b vom 18.12.2026), nennen den Ablauf eines Vorstatus oder das Ende eines Wirkens:
Acceleration Bomb, Boiling, Heatstroke und Arcane Fever (alle drei „become Pyretic when this effect expires“), Extreme
Caution, Authority's Hold, Churning. Schadet dagegen schon der liegende Status, setzt das Modul den Zeitpunkt auf jetzt
(Warrior of Light, Fünfköpfiger Drache), oder RSR sperrt über den Status selbst: Pyretic in O4N Exdeath über die Liste,
Motion Tracker im Clyteum über die eigene Sperre. Bei Scathach (Shadow Links) nennt das Modul den Ablauf, der Wirktext
keine Strafe für Handeln; ob dort schon der liegende Status straft, ist unbelegt.

*Im Kampf* (Mitschnitt vom 22.12.2026, er als Weißmagier): Unter der Beschleunigungsbombe bei Zeromus (18 s) stand er 16,2 s
ohne Zauber, Fähigkeit und Auto-Angriff, unter Schicksal des Eifers bei Althyk und Nymeia (10 und 20 s) 10,7 und 14,0 s, und
ein Mitglied fiel dabei auf 26 %. Mit der Regel ruht er nur noch das Ende [Schätzung: ein bis drei Sekunden je Fall, dazu
die 2 s Pyretisch bei Althyk und Nymeia]; die übrige Zeit heilt und schadet er wie sonst.

*Verworfen:* über die ganze Dauer halten (Nullvariante, der gemessene Verlust); eine feste Sekunde vor dem Zeitpunkt wie
BossModReborns `PyreticThreshold`, weil sie die eigene Wirkzeit nicht kennt; den Modus nicht lesen, weil Wirken, Marker und Zonen, die Handeln bestrafen, keinen Status mit Wirktext tragen.

*Gegenthesen.* (1) „Der Zeitpunkt kann falsch sein.“ BossModReborns eigener Halt steht auf derselben Zahl
(`ActionManagerEx`). Wird er kürzer gesetzt (Althyk und Nymeia, „Beschleunigte Frist“), kommt der neue
Zeitpunkt mit der nächsten Aktualisierung, und ein laufender Zauber, der dann noch liefe, wird abgebrochen. (2) „Wer länger stillsteht, bewegt
sich beim Ablauf nicht.“ Bewegung hält RSR ohnehin nicht; am 22.12.2026 traf die Bombe ihn trotz 16 s ohne Aktion. Seine
Blickrichtung änderte sich in den letzten zwei Sekunden um 0,009 rad; ob das der Auslöser war, ist unbelegt. (3) „Der
Wirktext sagt es ohnehin.“ Nicht für ein Wirken, das Pyretic erst legt, einen Marker (Shinryu Paradox) oder eine Zone
(Clyteum); dort kennt nur das Modul den Augenblick.

*Bilanz:* Heilung, Schutz und Schaden laufen in der Vorwarnzeit weiter. Preis: Liegt BossModReborns Zeitpunkt um mehr als
Sperre und Laufzeit zu spät, fällt eine Aktion in die Strafe.
*Messweg:* `DefenseTrace.log` nennt je Fall, wie lange vor dem Zeitpunkt der Halt begann (Vorhersage `stop-mode-held-near`).

**Status, die die eigenen Aktionen sperren** (Upstream, `StatusHelper.LocksActions`, ausgewertet A971). Trägt der
Spieler einen Status, dessen Zeile im Statusblatt `LockActions` setzt oder dessen eigener Wirktext im englischen Blatt
„unable to execute actions“ sagt, und reicht er über den laufenden GCD und eine Sekunde hinaus, wählt RSR nichts.
Upstream 7.5.8.11 (38afb1730) nahm dafür drei „Out of the Action“ ohne das Flag von Hand auf (1113, 1284, 1462). Der
Text trifft im Blatt 17 Zeilen ohne das Flag (xivapi v2, 26.11.2026): diese drei, Fetters 3755, Bonds of Loathing 4185
und zwölf Verwandlungen („Transformed into a toad and unable to execute actions“: Toad dreimal, Occult Toad, Imp, Piggy,
Chicken, Odder, Owlet, Away with the Fae, Beyond Beleafed, Miracle of Nature). Im Kampf: Unter ihnen nimmt das Spiel
keine Aktion an; RSR wartet, statt ins Leere zu drücken, und mit dem Ende des Status geht die Rotation weiter. *In PvP gilt die Sperre nicht:* Dort
löst Purify (29056: „Can be used even when under the effect of certain status afflictions“) Betäubung, Stille, Deep Freeze und Miracle of Nature, und mit der
Sperre stürbe der Spieler im Stun mit bereitem Purify (Konzept 25); jede andere Aktion weist das Spiel selbst ab. Die
Erkennung über den Text ist die allgemeine Regel, die Upstreams Liste einschließt, und gilt auch für einen künftigen
Status mit demselben Text. *Gegenthese:* Unter einer Verwandlung handelt der Spieler mit ihren eigenen Aktionen (Tiefe
Gewölbe, Daedalus v0.1.130, 21.11.2026). Widerlegt für diese: Transfiguration (565, 4708) sagt
„inhibiting use of actions“ oder nur „Corporeal form has been altered“ und trägt das Flag nicht (xivapi v2, 26.11.2026);
sie sperrt nicht, und die Verwandlungsaktionen der Gewölbe (Konzept 23) gehen weiter. Ein Status ohne Restzeit zählt als
endlos und sperrt damit (Upstream 7.5.8.11). Dieselbe Erkennung liest die Sperre der eigenen Abwehr im Tankbuster-Plan
(Konzept 09, „Spielerweite Sperre und Frist“, `PlayerAbilitiesLocked`); dort gilt ein Status ohne Restzeit als jetzt
endend, damit der Plan bereitliegt, wenn er fällt; gedrückt wird unter ihm nichts, weil diese Sperre auch den Plan hält. Das Statusblatt führt 23
dauerhafte nützliche Status mit `LockActions` (xivapi v2, 26.11.2026), darunter Mounted, Passenger, In Event,
Preoccupied, Affixed, Restricted Access – unter ihnen nimmt das Spiel ohnehin keine Aktion an. *Gegenthese:* Ein solcher
Status, unter dem das Spiel doch Aktionen annimmt, hielte RSR an. Widerlegt für „Unlimited“ (2781), „Earthen Accord“ (778) und
„Resonant“ (1438), deren Texte keine Sperre nennen: Das Blatt sperrt unter ihnen auch die Bewegung (`LockMovement`), wie bei Betäubung (2) und
„Down for the Count“ (774, 783), unter Earthen Accord dazu die Steuerung (`LockControl`; xivapi v2, 31.12.2026). Dass die Spalte absichtlich gesetzt ist, zeigt der
textgleiche Zwilling „Resonant“ 780: Unter ihm kämpft der Gegner im Auftrag „The Resonant“ (BossModReborn 078172423), und er trägt keine der drei Sperren. Unter den
dreien steht der Spieler still wie in einer Szene, und RSR wartet zu Recht. Unter den 23 steht auch Fey
Union (1222, „Allowing regeneration of HP over time.“) aus dem Aetherpact des Gelehrten
(„Orders faerie to execute Fey Union with target party member“, Job-Guide Scholar, 16.12.2026). Ihn trägt
die Fee, nicht der Gelehrte (28 von 28 Verbindungen in 26 Mitschnitten, 22.12.2026); er hält RSR also nicht an.
*Messweg (Status ohne Restzeit):* Sperrt ein Status ohne Restzeit, schreibt RSR einmal je Status und Gebiet
„actions held by a status without an end: …“ ins `DefenseTrace.log`; in einem Inhalt, in dem er dabei handeln konnte,
zeigt die Zeile den Status, der aus der Regel fällt.

### Folgeaktion auf demselben Knopf

Eine Aktion, deren Status gerade steht, setzt RSR nicht erneut, wenn das Spiel auf ihrem Knopf eine Folgeaktion zeigt:
`BasicCheck` lehnt sie ab („BasicCheck:FollowUpShown“), solange ihre ersetzte Id (`AdjustedID`) eine andere Aktion mit
eigener Abklinggruppe ist und sie einen Status gibt (`StatusProvide` oder `TargetStatusProvide`). Das gilt für jeden Job,
unabhängig vom Fenster der Auffrischung und von `ShouldCheckStatus` der Aktion, und unabhängig davon, ob ein Aufrufer
die Statusprüfung überspringt.
- *Warum:* Solange der Status steht, ersetzt das Spiel den Knopf: Glockenspiel (#25862) wird zum zweiten Teil (#28509),
  Irdischer Stern zur Stellaren Detonation, Makrokosmos zu Mikrokosmos, Horoskop zu seiner Auslösung, Wildfire zum
  Detonator. Der Wirktext des Detonators nennt den Wechsel selbst: Wildfire wird zu ihm, sobald er ausführbar ist; der
  von
  Glockenspiel löst die übrigen Stapel beim Ablauf oder beim zweiten Ausführen derselben Aktion aus (xivapi v2, Action
  16766 und 28509, gelesen 19.12.2026).
  RSR liest Abklingzeit, Ladungen und Status des Spiels über die ersetzte Id; die Folgeaktion ist bereit, also besteht
  die Aktion `CanUse`, und der Druck löst die Folgeaktion aus, nicht die gewählte. Mit `ShouldCheckStatus` sperrt
  `StatusProvide` zwar, gibt die Aktion aber in den letzten zwei GCDs des Status zur Auffrischung frei
  (`StatusRefreshGcdCount`); auffrischen kann der Druck dort nicht, er löst die Folgeaktion zu früh aus.
- *Woran die Folgeaktion zu erkennen ist:* an der Abklinggruppe (Spalte `CooldownGroup` des Blatts Action, xivapi v2,
  gelesen 19.12.2026). Eine Folgeaktion hat eine eigene: Glockenspiel 23 gegen 1, Irdischer Stern 13 gegen 9, Makrokosmos 23
  gegen 1, Horoskop 15 gegen 6, Wildfire 20 gegen Detonator 1. Eine Aufwertung durch ein Merkmal teilt die Gruppe
  der Aktion, die sie ersetzt, und frischt ihren Status auf wie diese: Raw Intuition und Bloodwhetting 7, Sheltron und
  Holy Sheltron 3, Sentinel und Guardian 20, Shadow Wall und Shadowed Vigil 21, Vengeance und Damnation 22, Nebula und
  Great Nebula 22, Jump und High Jump 8, Aspected Helios und Helios Conjunction 58, Succor und Concitation 58. Die
  Gruppe liest RSR zur Laufzeit beim Spiel (`ActionManager.GetRecastGroup`), keine Liste.
- *Warum nur Aktionen, die einen Status geben:* Andere Knöpfe zeigen ihre Folge gewollt, und Rotationen drücken sie dafür
  (Ninjutsu, Tsubame-gaeshi, Continuation, Astral Flow); ihr Status ist kein Grund zur Ablehnung. Eine Aktion mit Status
  wird dagegen für ihren Status gewählt; ihre Folgeaktion nennt jede Rotation, die sie will, unter eigenem Namen
  (`LiturgyOfTheBellPvE_28509`, `StellarDetonationPvE`, `MicrocosmosPvE`, `HoroscopePvE_16558`, `NastrondPvE`,
  `HarvestMoonPvE`; Stand 19.12.2026, Textsuche über die Rotationen). Den Detonator braucht der Maschinist nur vor dem Tod des Ziels (Konzept 14,
  „Maschinist“); sonst löst er beim Ablauf von Wildfire von selbst aus.
- *Befund* (alle Spuren 05. bis 16.12.2026, Weißmagier): 39 zweite Drücke des Glockenspiels, jeder 1,0 bis 9,9 s nach
  dem Setzen und jeder aus einer erneuten Wahl von #25862 durch die Serienregel (25) oder die Flächenabwehr (14), keiner
  aus dem Pfad des zweiten Drucks (Konzept 08, „Der zweite Druck“). In 34 davon traf danach noch ein Treffer mit Schaden
  innerhalb der Glockendauer: Die Stapel heilten mit 200 statt mit 400 je Treffer, vor dem Schaden, für den die Glocke
  lag. Andere Aktionen zeigen in den Spuren keine Abweichung zwischen gewählter und ausgeführter Id.
- *Gegenthese 1 – Eine Rotation will die Folgeaktion über die Aktion selbst:* Dann bliebe sie aus. Die Textsuche über die
  Rotationen findet jede Folgeaktion unter eigenem Namen; eine Rotation, die sich auf die Ersetzung verlässt, fände
  sie nicht. Hält nicht für die gefundenen; für eine abgeleitete Rotation außerhalb des Repositorys unbelegt.
  *Gegenthese 2 – Eine Aufwertung mit eigener Gruppe:* Sie fiele unter die Ablehnung, solange ihr Status steht, und
  frischte ihn erst nach seinem Ende auf. Zwei gibt es, Physis II und Inner Release (je Gruppe 12 gegen 11 der Grundaktion), beide ohne Folge: 60 s
  Abklingzeit liegen weit über 15 s Status. Umgekehrt teilt Harvest Moon die Gruppe 58 mit Soulsow und wird nicht als Folgeaktion erkannt; dort sperrt der
  Status ohne Ende, den Soulsow gibt. *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Liest `AdjustedID` die Ersetzung nicht, greift die
  Regel nie. Die Spur belegt sie: gewählt #25862, ausgeführt #28509.
- *Messweg:* Führt das Spiel eine andere Id aus als die gewählte, schreibt die Spur „used Name #Ausgeführt, chosen as
  #Gewählt“ (`DefenseTrace.Executed`). Für eine Aktion mit Status steht diese Zeile nicht mehr; beim Glockenspiel fehlt
  „used Glockenspiel #28509, chosen as #25862“ (Vorhersage `bell-follow-up-not-chosen`).

---

## C · Muster, die in jedem Job wiederkehren

### C1 · Level-Kette

Immer dieselbe Form:

```
if (  HöchsteStufe.EnoughLevel &&  HöchsteStufe.CanUse(out act)) return true;
if ( !HöchsteStufe.EnoughLevel &&  MittlereStufe.CanUse(out act)) return true;
if ( !MittlereStufe.EnoughLevel && Basisstufe.CanUse(out act))   return true;
```

Zwei eingebaute Fehlerquellen:

1. Der linke Teil `X.EnoughLevel && X.CanUse` ist **redundant** —
   `ActionBasicInfo.BasicCheck` prüft `EnoughLevel` bereits selbst und bricht
   ab.
2. Der Ausschluss der höheren Stufe wird **von Hand** geschrieben, als `!X.EnoughLevel` oder als
   `!X.Info.EnoughLevelAndQuest()`; beide Schreibweisen kommen nebeneinander vor. Aus dieser Handarbeit entstand der
   RDM-Fehler `!EnoughLevel && EnoughLevel`, eine Bedingung, die nie zutrifft (behoben). Einen Zweig,
   den keine Stufe erreicht, fängt der Wächter A2′ vor jedem Build (Konzept 04, „A2′ · Wächter gegen widersprüchliche Level-Prädikate“). Die Ketten selbst
   bleiben.

### C2 · Sustain-Zweig (proaktives Aufrechterhalten)

Überall identisch aufgebaut:

```
Auslöser (BMR-Vorhersage ODER Gegneranzahl)  →  Dauer-Prüfung  →  CanUse
```

Jede Stufe steht einmal (A1805). Für die Debuffs auf dem Gegner: `SustainMitigationDebuff(Aktion)` legt den Debuff
vorausschauend, mit den Status, die die Aktion selbst angibt (`TargetStatusProvide`) – die Frage dazu stellt
`ShouldSustainMitigationDebuff` –, und `UseAddle`, `UseFeint` und `UseReprisal` fragen danach die Aktion ohne Vorausschau.
Für die Minderung auf der eigenen Gruppe (Troubadour, Tactician, Shield Samba) legt `RefreshBeforeHit(Aktion, Zeit)` sie
vor dem angekündigten Treffer neu. Bei den Heilern bleibt es job-eigen als `TrySustain…OnTank(...)`. Eine Rotation mit eigener
Sperre stellt sie davor; gelten für die Vorausschau und die einfache Aktion verschiedene Sperren, fragt sie beide
einzeln. *Warum zentral:* Dieselbe Bedingung stand bei Feint, Reprisal und den Fernkämpfern je Zweig noch einmal, mit
den Status als zweiter Angabe neben der Aktion; eine Berichtigung an einer Stelle hätte die anderen nicht erreicht. Im
Kampf ändert sich nichts.

### C3 · AoE-vs-ST-Verzweigung

**Die Schwelle steht an der AoE-Aktion selbst** (26.10.2026, A391): Die Jobs entscheiden über `AoeCount` im Zielsystem;
wo eine Rotation selbst zählt, liest sie Reichweite und AoE-Zahl der Aktion, deren Treffer die Frage beantwortet, oder
vergleicht die Potenzen aus den Tooltips. Für einen Angriff zählt dabei nur ein Gegner, der den Treffer erlebt
(„K5 – Mehrere Ziele: wer noch lebt, wenn der Treffer ankommt“).

**Die AoE-Zahl folgt den Wirktexten der Stufe** (A1465; `AreaCount`). Eine Fläche, die nur den Füller ersetzt, geht ab der
kleinsten Zahl von Gegnern, auf der sie mehr Potenz je GCD bringt als er – auf der Stufe, auf der gespielt wird, auch
stufensynchron. Beide Seiten sind der Schnitt ihrer Kombination, jeder Schritt mit seiner Kombinationspotenz, dazu der
Abschlag auf weitere Ziele. Bei Gleichstand bleibt das Einzelziel: Es fällt früher und schlägt nicht mehr zu. Eine feste Zahl trifft es
nicht, weil Füller und Fläche auf verschiedenen Stufen steigen:

*Woher der Text der Stufe kommt:* Die Blätter tragen je Wirktext Bedingungen auf zwei Textparameter des Clients, den
68. (dein Job) und den 72. (deine synchronisierte Stufe; Bezeichnung der Parameter nach FFXIVClientStructs,
`MacroDecoder.cs`; gezählt am 01.01.2027 in den Blättern der chinesischen und koreanischen Fassung: 1.315 und 1.317
Bedingungen auf den 72.; den 69., deine eigene Stufe, liest kein Kampftext, nur 21 Texte der Sammler). Dalamud wertet sie mit
den Werten aus, die der Client in diesem Augenblick führt. Jeder behaltene Text und jede daraus gelesene Zahl gilt
deshalb für genau dieses Paar aus Job und Stufe (`ActionTooltip.TextState`), nicht für die Stufe allein: Den Wert von
Reflexion, Zermürben und Stumpfsinn hebt ein Merkmal der Rolle, und wer auf gleicher Stufe den Job wechselt, läse sonst
bis zum Ende der Sitzung den Text des vorigen Jobs.

| Fläche | gegen | ab so vielen Gegnern |
|---|---|---|
| Weißmagier, Holy | Steinzauber, Glare | 2 bis Stufe 71, danach 3 |
| Astrologe, Gravity | Malefic | 2 |
| Gelehrter, Art of War | Ruin, Broil | 2 |
| Weiser, Dyskrasia | Dosis | 2; 3 von Stufe 72 bis 81 und ab 94 |
| Tänzer, Windmill und Bladeshower | Cascade und Fountain | 2 |
| Tänzer, Rising Windmill · Bloodshower · Fan Dance II | Reverse Cascade · Fountainfall · Fan Dance | 2 |
| Barde, Quick Nock und Ladonsbite | Heavy Shot, Burst Shot | 2 |
| Barde, Wide Volley und Shadowbite | Straight Shot, Refulgent Arrow | 2; unter Barrage 3, auf Stufe 70 und 71 4 |
| Barde, Rain of Death | Bloodletter, Heartbreak Shot | 2 |
| Maschinist, Spread Shot und Scattergun | Split, Slug und Clean Shot | 2 bis Stufe 25, danach 3 |
| Beschwörer, Outburst und Tri-disaster | Ruin | 3; 4 von Stufe 54 bis 73 und ab 94 |
| Beschwörer, Astral Flare · Brand of Purgatory · Umbral Flare | Astral Impulse · Fountain of Fire · Umbral Impulse | 3 |
| Beschwörer, Flächen der Primae | Rubin-, Topas- und Smaragdzauber | 3; Rubin und Smaragd auf Stufe 72 und 73 4 |
| Rotmagier, Scatter und Impact | Verthunder | 3; 4 von Stufe 62 bis 65, 2 von 66 bis 93; unter Acceleration 2, von 62 bis 65 3 |
| Rotmagier, Verthunder II und Veraero II | Jolt, ab Stufe 26 Verfire | 2 bis Stufe 25, danach 3; 4 von 62 bis 73 |
| Ninja, Death Blossom und Hakke Mujinsatsu | Spinning Edge, Gust Slash, Aeolian Edge | 3; ab Stufe 94 4, im eigenen Doton 3 |
| Ninja, Katon | Raiton | 2 bis Stufe 89, danach 3 |
| Ninja, Huton | Suiton | 3 |
| Ninja, Doton über seine ganze Dauer | Raiton | 2 |
| Schnitter, Spinning und Nightmare Scythe | Slice, Waxing und Infernal Slice | 3; ab Stufe 94 4 |

Gerechnet aus den Fassungen, die ein Wirktext je Stufe hat (garlandtools.org, mit den Stufen der Merkmale aus dem Blatt `Trait`, xivapi v2, 31.12.2026); RSR liest
die Fassung der gespielten Stufe beim Spiel. Wer statt dessen die Zahlen der Stufe 100 einsetzt, bleibt stufensynchron zu lange beim Einzelziel: Auf Stufe 80 brächte der
Schnitter gegen drei Gegner 380 statt 480 Potenz je GCD, der Beschwörer 300 statt 360.

- *Im Kampf:* Auf einem Boss mit einem Begleiter wirkt der Astrologe Gravity II (280) statt Fall Malefic (270), der Barde
  Ladonsbite (280) statt Burst Shot (220) und Shadowbite (400) statt Refulgent Arrow (280), der Tänzer Bloodshower (400) statt Fountainfall (340).
  Stufensynchron unter 72 bringt Holy auf zwei Gegnern 20 bis 90 Potenz mehr als der Steinzauber und betäubt beide.
  Umgekehrt bleibt der Ninja auf drei Gegnern bei seiner Kombination (367 gegen 330 je GCD).
- *Quelle:* The Balance (Skills Overview und Basic Guides, 7.05 bis 7.55, wörtlich gelesen 24.12.2026) nennt zwei Gegner für
  Gravity II und Ladonsbite, drei für Holy III, Dyskrasia II und Impact, vier für die Fläche des Ninja und drei im Doton,
  zwei für Impact unter Acceleration. Beim Schnitter nennt es drei; ab Stufe 94 bringt die Fläche dort 480
  gegen 507 je GCD, RSR folgt dem Wirktext.
- *Leisten:* Füllt das Einzelziel seine Leiste schneller, hebt der Vergleich die Zahl nur an und senkt sie nicht. Das trifft den
  Maschinisten ab Clean Shot (Batterie; ihr Wert aus den Texten der Automaton Queen: Konzept 14, „Maschinist“) und den Ninja, für dessen
  Ninki kein Wirktext einen Wert nennt.
- *Lagen aus Wirktexten:* Barrage lässt Refulgent Arrow dreimal treffen und hebt Shadowbite auf den genannten Wert;
  Acceleration hebt Impact; Hollow Nozuchi trifft mit Hakke Mujinsatsu jeden Gegner im Doton. Raiton gewährt ab Stufe 90 einen Raiju;
  der zählt mit dem, was er mehr bringt als ein Kombo-GCD (700 gegen 400 auf Stufe 100: 300, 400 und 500 mit dem stärkeren Finisher von seiner Seite). Doton zählt mit
  allen sieben Treffern seiner 18 s.
- *Eigene Zahl des Spielers:* Wer „Targets needed to use this action“ ändert, bekommt seine Zahl. Das Feld zeigt sonst die geltende; auf den Wert ab
  Werk gestellt, folgt sie wieder den Wirktexten.
- *Nicht erfasst, mit Grund:* Dragoon und Piktomant (gerechnet, auf jeder Stufe 3); Samurai (Sen) und Viper (Venom-Boni, die der
  Schnitt der Texte nicht enthält; The Balance: 3); Schwarzmagier, Mönch und Blaumagier (eigene Rechnung oder eigenes
  Set); Tanks (2 der Feindseligkeit wegen, Konzept 14, „AoE-Schwellen aller Jobs“); die Kombination Enchanted Moulinet (1260 gegen 1280 auf drei Gegnern, The Balance: 3).
- *Falsifikation:* (1) *Kein Defekt, die 3 ist üblich:* widerlegt an den Wirktexten und The Balance. (2) *Option falsch –
  auf zwei Gegnern hält die Fläche beide länger am Leben:* Der Schaden ist derselbe oder größer, aber der erste fällt
  später und schlägt so lange weiter zu. Das ist der *Preis*, und er gilt für jede Fläche auf jeder Zahl; bei Gleichstand geht deshalb das
  Einzelziel vor. (3) *Ausgeliefert, und nichts ändert sich:* Wo die Rotation selbst zählt (Gelehrter), gilt ihre
  Zählung; `DefenseTrace.log` nennt je Fläche, Stufe und Lage einmal die geltende Zahl mit beiden Potenzen.
- *Preis der wechselnden Zahl:* Tritt ein Gegner vor dem zweiten von drei Schritten dazu, bricht die Kombination ab; fällt einer nach dem
  ersten Flächenschritt, ebenso. Beides kostet höchstens den Unterschied eines GCD: Auf drei Gegnern verlöre der Schnitter ab Stufe 94 mit Nightmare
  Scythe (540) statt des Schnitts seiner Einzelziel-Kombination (507) 33 Potenz. Den letzten Schritt deckt die folgende Regel.

**Der letzte Schritt einer begonnenen Kombination** (`FinishesComboFirst`; Maschinist, Ninja, Schnitter)

*Was gilt:* Erreicht die Fläche ihre Zahl, wenn nur noch der letzte Schritt der Einzelziel-Kombination fehlt, geht er zuerst, sobald er
- auf einem Ziel mehr Potenz bringt als ein GCD der Fläche auf allen Getroffenen, oder
- die Leiste stärker füllt als die Fläche und diese genau ihre Zahl trifft.

Danach kommt die Fläche. Wer der Fläche eine eigene Zahl gegeben hat, bekommt sie ohne diese Ausnahme.
*Warum:* Die Zahl vergleicht ganze Kombinationen; der letzte Schritt ist ihr stärkster und trägt den größten Teil der Leiste, und die Fläche bricht die
Kombination. Bezahlt sind die beiden Schritte davor schon.

| Job | Stufe | letzter Schritt | Fläche auf ihrer Zahl | Ergebnis |
|---|---|---|---|---|
| Schnitter, Infernal Slice | 30 bis 44 · 60 bis 83 · 84 bis 93 | 420 · 460 · 500 | 360 · 420 · 420 auf 3 | zuerst |
| Schnitter | 45 bis 59 · ab 94 | 420 · 600 | 420 auf 3 · 640 auf 4 | Fläche |
| Maschinist, Clean Shot und Heated Clean Shot | 26 bis 63 · 64 bis 81 · 82 bis 93 · ab 94 | 270 · 360 · 360 bis 380 · 420, dazu 10 Batterie | 330 · 330 · 390 · 390 auf 3 | zuerst; Rechnung samt Hitze: Konzept 14, „Maschinist“ |
| Ninja, Aeolian Edge und Armor Crush | 62 bis 83 · 84 bis 93 · ab 94 | 280 · 320 · 400, dazu 10 Ninki mehr | 330 auf 3 · 330 auf 3 · 440 auf 4 | zuerst |

Potenzen und Merkmalsstufen: garlandtools.org und Blatt `Trait` (xivapi v2), gelesen 01.01.2027.

10 Ninki sind ein Fünftel von Hellfrog, auf drei Gegnern rund 96 Potenz; dazu kommen von hinten 60 und unter Kazematoi 100, die der Vergleich nicht zählt.
Beim Tänzer bringt Fountain so viel wie die Fläche auf zwei Gegnern (280), keine Seite gewinnt.
*Optionen:* (0) Nullvariante: Der letzte Schritt verfällt jedes Mal, wenn der dritte Gegner dazukommt. (A) Jede begonnene Kombination zu Ende: Auf drei Gegnern
bringt der Maschinist vor dem zweiten Schritt 934 statt 1.066. (B) Jede Leiste in Potenz rechnen und für jeden Schritt eine eigene Zahl führen: derselbe Ausgang
auf jeder Stufe der Tabelle, dafür eine Rechnung über die Ausgaben jeder Leiste. (C) Gebaut.
*Gegenthesen:* (1) *Zwei Gegner leben dadurch länger:* um einen GCD, und der dritte ebenso; der Angegriffene fällt dafür früher. (2) *Ausgeliefert, und nichts ändert sich:* Die Lage
tritt nur ein, wenn die Zahl genau vor dem letzten Schritt steigt – beim Heranziehen eines Gegners, nicht im stehenden Rudel; der Gewinn ist 40 bis
150 Potenz je Fall und kostet keinen Eingriff in eine andere Regel.

| Ort | Jobs | Mechanik |
|---|---|---|
| implizit über `AoeCount` in `CanUse` | alle | Zielsystem entscheidet |
| Weiche über die AoE-Kombo | Samurai: AoE-Iaijutsu, wenn so viele Gegner im Radius von Fuko (darunter Fuga) stehen, wie dessen AoE-Zahl verlangt (`AoeComboReaches`); Ogi Namikiri im AoE-Zweig, wenn er selbst mehr als einen trifft | dieselbe Menge und Schwelle wie das Zielsystem der Kombo |
| Potenzvergleich | Für alle Jobs an einer Stelle (`ActionTooltip.TryPotencyOn`, `AreaOutdamagesSingle`): Er liest die Tooltips zur Laufzeit und fällt auf die AoE-Zahl zurück, wo eine Zahl fehlt; `DefenseTrace.log` nennt einmal je Aktion und Stufe einen Tooltip ohne Potenz. Leser: Dunkelritter, Abyssal Drain statt Carve and Spit, wo er auf den Getroffenen mehr bringt (ab Werk ab 3); dazu Auto Crossbow, Hellfrog, Foul (A342–A345; Abgleich mit The Balance: Konzept 14, „AoE-Schwellen aller Jobs“); Monk je Form gegen den Schnitt des Fury-Kreislaufs (A1439) | Tooltips zur Laufzeit, AoE-Zahl als Untergrenze |
| eigene Zählung | Monk: ob Perfect Balance im Rudel geht, ohne auf das Burstfenster zu warten (ab zwei Gegnern in 3 Yalm) | die Zahl sagt nur, wann; welche GCDs darunter fallen, entscheidet der Potenzvergleich je Form (Konzept 01, „MNK“) |

Wie Samurai, Dunkelritter und Monk zählen und wo die Zählung des Monk von der Regel abweicht, steht bei ihnen in Konzept
01 („SAM“, „DRK“, „MNK“). Viper und Blaumagier zählen nicht selbst (nur „ein Gegner in Reichweite").

**Die Gestalt der Zählung im Zielsystem:** Ein Kreis zählt um das Ziel, ein Kegel vom Spieler zum Ziel hin (Winkel
je Aktion, unten), eine Linie mit Ziel vom Spieler zum Ziel hin, so breit wie ihr `XAxisModifier` – der
Einsatz dreht den Spieler zum Ziel, und BossMods Autorotation misst sie ebenso (A399). Eine Gestalt ohne Ziel, die der
Spieler vor sich wirft (Reichweite 0: Flamethrower, Surpanakha, Apokalypsis), zählt in seiner Blickrichtung. Betroffen
von der Linie ist jede Aktion mit `CastType` 4 und einer Reichweite über 0, bei allen Jobs; Beispiele (Aktionsblatt,
xivapi v2, 16.12.2026): Doom Spike, Sonic Thrust und Coerthan Torment (Dragoon), Chain Saw (Maschinist), Apex Arrow
(Barde), Shadowbringer und Disesteem (Dunkelritter), Enlightenment (Monk), Pneuma (Weiser). Mit gleicher AoE-Zahl nimmt
die Zielwahl das Ziel, dessen Linie die meisten trifft.

**Der Winkel eines Kegels** (A1412) ist die Breite, in der die Aktion trifft: 90° bei Quick Nock, Ladonsbite und
Flamethrower, 180° bei Grim Swathe, Guillotine, Executioner's Guillotine, Grim Reaping und Lemure's Scythe, 120° bei
allen übrigen. Der Trefferkreis des Gegners zählt mit: Steht sein Mittelpunkt daneben, trifft der Kegel ihn, sobald er
in ihn hineinragt.

*Beleg:* Kein Blatt führt den Winkel (die Spalte Omen ist bei eigenen Aktionen leer), und der Job-Guide nennt ihn nicht.
Gemessen ist er an 27 ACT-Mitschnitten (23.12.2026): der Winkel zwischen Hauptziel und jedem weiteren Getroffenen, abzüglich
des Trefferkreises (Radius des Modells mal Größe des Gegners), nur Einsätze, bei denen die Figur zum Hauptziel sah.

| Aktionen | Getroffene | davon weiter als 45° | weiter als 60° | BossMod, Halbwinkel |
|---|---|---|---|---|
| Quick Nock, Ladonsbite | 265 | 1 (51°; der nächste bei 44°) | 0 | 45° (zwei Rotationen) |
| Spread Shot, Scattergun, Auto Crossbow, Bioblaster | 778 | 15 | 5 | 60° (in einer Rotation auch 45°) |
| fünf Kegel des Schnitters | 87 | 16 | 9 | 90° (zwei Rotationen) |

Ein Forenbeitrag aus dem Dezember 2021 nennt für Grim Swathe und Guillotine ebenfalls 180°. BossMod (e1da3f58,
06.12.2026) rechnet Tänzer, Samurai, Rotmagier, Blaumagier und Beastmaster mit 60° Halbwinkel; die Mitschnitte
widersprechen dort nicht, tragen aber nur 72 Getroffene. *Grenze:* Flamethrower ist nur durch zwei Rotationen von BossMod
belegt, Dokumori und die PvP-Fassungen durch nichts; sie bleiben bei 120°.

*Im Kampf:* Der Barde nimmt die Fläche nicht mehr auf zwei Gegner, von denen sie nur einen trifft. Der Schnitter nimmt sie
auch, wenn Gegner links und rechts von ihm stehen, und lässt sie, wo sie seitlich einen Gegner träfe, der noch nicht
kämpft oder nicht getroffen werden darf. *Bilanz:* Quick Nock auf einen statt zwei Gegner kostet den Barden den
Unterschied zum Einzelzauber; der Schnitter weckte seitlich stehende Gegner, die RSR nicht sah.

*Optionen:* (0) 120° für alle – falsch bei Barde und Schnitter. (A) Eine Zahl für alle, 90° oder 180° – verschiebt den
Fehler nur. (B) Der Winkel im Spiel aus den Treffern gelernt – die Breite ändert sich nicht, und ein Rudel, das am
Kegelrand steht, ist selten; zu viel Mechanik. (C) Gebaut: eine Tabelle an einer Stelle, 120° für jede Aktion, die sie nicht
nennt.
*Gegenthesen:* (1) „Die Messung zeigt nur, wo Gegner standen“ – widerlegt durch den Vergleich: Beim Maschinisten stehen
Getroffene zwischen 45 und 60°, beim Barden bei ähnlicher Reichweite und Lage bis auf einen keiner. (2) „Der Schnitter
trifft nur scheinbar seitlich, weil die Gegner sich bewegen“ – der Anteil über 60° ist 10 % gegen 0,6 % beim Maschinisten,
in derselben Auswertung. (3) „Ausgeliefert, und nichts ändert sich“ – stimmt, wo alle Gegner auf einem Haufen stehen; es
ändert sich im verstreuten Rudel.

### C4 · Ranged-Fallback am Ende von `GeneralGCD`

Tanks und Nahkämpfer: letzter Zweig vor `base.GeneralGCD`; der Mönch hat keinen. Bei den vier Tanks gilt nur das eigene
`CanUse`. Beim Schnitter gilt neben dem eigenen `CanUse` nur die Warteregel der Nahkämpfer
(„Beim Herankommen wartet der Nahkämpfer“); sie greift bei ihm nur mit Enhanced Harpe, weil Harpe sonst 1,3 s Wirkzeit
hat und im Laufen nicht beginnt (Job-Guide Reaper, 16.12.2026: Harpe 300, Slice 420, die Grenze nach der Formel 1 −
300/420 = 0,29 GCD, mit der Leiste 0,25). Eigene Bedingungen haben der Samurai (in High-End-Inhalten nicht vor
Kampfbeginn), der Ninja (nicht während Mudra), der Dragoon (nicht direkt nach `WingedGlidePvE`) und die
Viper (Option `UFGhosting`); zum Samurai: Konzept 01, „SAM“, „Fernangriff“.

**Beim Herankommen wartet der Nahkämpfer** (A605; Anlass Daedalus' Feldnotiz vom 24.09.2026, Shinryu: der Samurai warf
Enpi, während er schon auf sein Ziel zulief). Ist der Rückfall bereit und läuft der Spieler gerade auf sein Ziel zu,
nimmt der Fernangriff einen GCD, den der Nahkampf einen Augenblick später besser genutzt hätte; der nächste Nahkampf-GCD
wartet dann die volle Wiederaufladung ab. Wartet der GCD stattdessen t Sekunden bis zur Reichweite, verschiebt sich die
ganze Folge um t, und am Kampfende fehlt im Mittel t/GCD eines Nahkampf-GCD; gewonnen ist der Unterschied zwischen
Nahkampf und Fernangriff. Warten lohnt also, solange t < GCD · (1 − P_Fern / P_Nah) (meine Ableitung). P_Nah ist die
Potenz des Kombo-Starters laut Wirktext – der schwächste Nahkampf-GCD, die Rechnung wartet so eher zu kurz als zu lang –,
P_Fern die des Fernangriffs. Was beide auf die Leiste legen, zählt mit der Potenz ihres Verbrauchers je Punkt (A1440), aus
den Wirktexten: Samurai über Shinten (10 gegen 5 Kenki, Grenze 0,31 statt 0,58 GCD), Ninja über Bhavacakra (je 5 Ninki, 0,29
statt 0,33), Schnitter über Blood Stalk (je 10 Soul, 0,25 statt 0,29). Auch eine gleiche Gabe verschiebt die Grenze, weil sie
den Abstand lässt und beide Seiten hebt. Dragoon und Viper haben keine solche Leiste. Liegt die verstärkte Form des Fernangriffs an (Enhanced Enpi, Enhanced Piercing Talon), geht er. t
ist der Abstand bis zur Reichweite des Starters geteilt durch die Geschwindigkeit, mit der der Abstand zum aktuellen
Ziel schrumpft (`DataCenter.ClosingSpeed`, aus zwei Lesungen; nach mehr als einem GCD ohne Lesung neu). Steht er, weicht
er seitlich aus oder läuft er weg, ist die Geschwindigkeit null oder negativ, und der Fernangriff geht. Die Regel sitzt
auf der Stufe der Nahkämpfer (`CustomRotation.MeleeWorthWaitingFor`); die Tanks bleiben außen: Ihr Fernangriff im Anlauf
bindet die Gegner, bevor die Schadensausteiler treffen (Konzept 01, „GNB“,
„Feindseligkeit im Pull: Patronen in der Fläche“).

- *Optionen:* (0) Nullvariante: Der Fernangriff geht, sobald er bereit ist und das Ziel außer Reichweite steht – der
  Samurai warf Enpi im Anlauf, und der nächste Nahkampf-GCD wartete die volle Wiederaufladung ab. (A) Gebaut: warten,
  solange t < GCD · (1 − P_Fern / P_Nah), die verstärkte Form geht immer. (B) Im Anlauf immer warten: Bei einem weit
  entfernten Ziel bliebe der GCD so lange leer, wie er läuft. (C) Im Anlauf nie werfen, auch nicht die verstärkte Form:
  Enhanced Enpi und Enhanced Piercing Talon verfielen ungenutzt.
- *Abwägung im Kampf:* (A) stärkt: Wo das Warten kürzer ist als die Grenze, trifft der Nahkampf-GCD statt des
  schwächeren Fernangriffs. Schwäche: Der Wert einer Leiste ist der ihres Verbrauchers auf ein Ziel; was sie darüber hinaus freischaltet (Soul Reaver), zählt nicht. Chance: Die Ankunft kommt
  aus dem gemessenen Schrumpfen des Abstands, nicht aus einer festen Zeit. Bedrohung: Ändert das Ziel den Weg, liegt die
  Vorhersage falsch, und der GCD wartet länger als die Grenze. (0) wirft im Anlauf auch dort, wo Warten mehr bringt, (B)
  lässt GCDs leer, (C) verschenkt die verstärkte Form. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt nach den Wirktexten – der Fernangriff bringt weniger als der Starter
  (Schnitter: Harpe 300, Slice 420), und ein Wurf kurz vor der Ankunft schiebt den Nahkampf-GCD um die volle
  Wiederaufladung. (2) *Option falsch:* die Bedrohung; die Vorhersage der Ankunft ist eine tragende Annahme
  (`DataCenter.ClosingSpeed`, „Anforderungen und tragende Annahmen (A bis D)“). (3) *Ausgeliefert, und nichts ändert
  sich?* Steht er, weicht er aus oder läuft er weg, geht der Fernangriff wie vorher; Tanks und Mönch sind außen.

### C5 · Kurzschluss ganz oben

Heiler: Swiftcast+Raise. Melee: Combo-Rettung. Struktur identisch — *verlasse
die Methode, bevor Rotationslogik läuft* —, Formulierung jedes Mal neu.

### C6 · Zaubernde, wenn kein Zauber startbar ist

**Lage.** RSR beginnt keinen Zauber mit Wirkzeit, solange der Spieler läuft und die Bewegungssperre nicht gilt („Lock
movement while casting" aus – ab Werk aus – oder von ihm gelöst), BossMods KI ihn bewegt oder einen Zauber abbricht,
ein Rückstoß läuft oder „No casting" befohlen ist; ausgenommen ist ein Status, der den nächsten Zauber sofort wirken
lässt (Swiftcast, Triplecast, Dualcast). Diese Bedingung steht einmal, `CustomRotation.CastStartBlocked`; dieselbe
prüft `ActionBasicInfo.NeedsCasting` für jede Aktion. „Zauber abbrechen“ meldet BossMod auf zwei Wegen, aus dem
Kampfmodul und aus seiner KI; RSR beginnt bei keinem der beiden einen Zauber, weil es und BossMods KI ihn sofort wieder
abbrechen (`CancelCastUpdater`; `AIController`, e5bdd0b6d). Je Aktion gilt zusätzlich ein Status, der vor dem Ende der Wirkzeit landet
und jede Aktion schädigt (A439), und BossMods Wurfzeitgrenze, wenn der Zauber länger wirkt (A649). Diese beiden hängen
an der Wirkzeit; passt der kürzeste Zauber, den der Job jetzt hat, unter keine von ihnen, kann ebenso kein Zauber
starten, und `CastStartBlocked` sagt das auch (`ActionBasicInfo.NoCastFitsNow`, A650). Beispiel: BossMod meldet einen
anstehenden Rückstoß (Grenze null); ohne diesen Zusatz bliebe dem Schwarzmagier der Weg über Polyglot verschlossen, weil nur
Feuka (Fire IV) einzeln gesperrt wäre, und der GCD könnte leer bleiben. Dann bleibt ein Sofort-GCD oder keiner. Mit Bewegungssperre wirkt RSR im Laufen weiter
und hält den Spieler an, außer er geht in Gefahr („Bewegungssperre beim Wirken und die KI von BossMod").

**Regel, für alle Zaubernden (Heiler, Magier, Blaumagier).** Ein GCD, der dann leer bleibt, ist ganz verloren. Ein
vorgezogener Sofort-GCD verliert höchstens seine spätere Lage: Polyglot, Farbe, Addersting oder eine Ladung fehlen
später, wären dort aber auch nur ein GCD gewesen. Deshalb geht der stärkste Sofort-GCD, dessen Ressource keinen anderen
Zweck hat, vor einem schwächeren und vor keinem. Swiftcast zählt hier nicht, wo der Job damit wiederbelebt (Konzept 11,
„Zustand von Spontaneität“).
- *Optionen:* (0) Nullvariante: Der GCD bleibt leer, wenn kein Zauber starten kann und der Job keinen eigenen Zweig für
  das Laufen hat – ein ganzer GCD verloren. (A) Gebaut: der stärkste Sofort-GCD ohne anderen Zweck, Swiftcast
  ausgenommen, wo der Job damit wiederbelebt; dazu die nachwachsende Ressource und der DoT vor seiner Zeit. (B) Jeder
  Sofort-GCD, auch mit anderem Zweck: Swiftcast fehlte der nächsten Wiederbelebung. (C) Ressourcen mit späterer Lage nie
  im Laufen: Der GCD bliebe leer, um eine Lage zu halten, die nur einen GCD wert ist.
- *Abwägung im Kampf:* (A) stärkt: kein leerer GCD, solange ein zweckfreier Sofort-GCD bereit ist. Schwäche: Ein
  vorgezogener Sofort-GCD fehlt später, etwa im Burstfenster. Chance: Die Bedingung, dass kein Zauber passt, erkennt
  auch die Grenzen aus der Wurfzeit (`ActionBasicInfo.NoCastFitsNow`). Bedrohung: eine Ressource, deren anderen Zweck
  RSR nicht kennt. (0) verliert den ganzen GCD, (B) die Wiederbelebung mit Swiftcast, (C) ebenfalls den GCD. Es
  überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt – ein leerer GCD bringt nichts, jeder Sofort-GCD mehr. (2) *Option
  falsch:* der Sofort-GCD, der im Burstfenster fehlt. Jetzt bringt er seine Potenz P_s; dort tritt ein Füller P_f an
  seine Stelle, und mit dem Bonus b fehlen dort (P_s − P_f) · (1 + b) (meine Ableitung). Widerlegt, solange P_s größer
  ist als dieser Verlust; sonst kostet die Vorziehung, und das gilt nur für einen Sofort-GCD, der bis zum Fenster nicht
  nachwächst. *[Schätzung: bei den Bonusgrößen der Gruppenfenster selten]*. (3) *Ausgeliefert, und nichts ändert sich?*
  Mit Bewegungssperre wirkt RSR weiter, und ohne bereiten Sofort-GCD bleibt der GCD leer wie vorher.

**Eine Ressource, die mit der Zeit nachwächst und an ihrer Obergrenze verfällt**, hat einen anderen Zweck und geht
trotzdem vor einer Erneuerung des DoT vor seiner Zeit, solange danach ein Vorrat bleibt. Grund: Ihre Zahl über den Kampf
ist fest, weil der Zähler unterhalb der Grenze stetig weiterläuft; was im Laufen gezogen wird, fehlt nicht dem anderen
Zweck, sondern wird später nicht an der Grenze abgeworfen. Angewandt beim Weißmagier auf die Lilien (Konzept 01,
„WHM“, „Eine Lilie statt einer frühen Dia im Laufen“).

**Ein DoT vor seiner Zeit** (meine Ableitung, keine Quelle nennt es; The Balance schweigt dazu, Astrologian und Sage
Basic Guide, 06.11.2026). Bei voller Laufzeit des DoT ist es gleich, wann er erneuert wird; es zählt nur, wie viele
Erneuerungen im Stand einen Füller kosten. Mit Restzeit R erneut gesetzt, verschiebt er die nächste um D − R nach hinten
(D seine Dauer) und erspart im Mittel (D − R)/D eines späteren Füllers. Der GCD bliebe ohne ihn leer; über den Kampf
fällt damit ein GCD mehr. Seine MP-Bilanz gegen den leeren GCD hat drei Posten: die MP des DoT jetzt, abzüglich (D −
R)/D der ersparten Erneuerung, zuzüglich (D − R)/D der MP des Füllers, der im Stand an ihre Stelle tritt. Bei gleichen
MP kostet der frühe DoT also immer die vollen MP eines GCD und bringt (D − R)/D eines Füllers. Je MP ist er damit für
jedes R über 0 schlechter als der Füller im Stand, um den Faktor (D − R)/D; er lohnt, soweit die MP nicht gebraucht
werden. Maß ist deshalb der MP-Stand (A1450): Der frühe DoT geht, wenn sein Ertrag (D − R)/D mindestens so groß ist wie
der Teil der Spanne zwischen voller Leiste und dem Stand, von dem aus ein Lucid Dreaming sie wieder füllt (6150, höchstens
„Use Lucid Dreaming below this MP“; Konzept 18), den der Heiler schon verbraucht hat. Trifft der DoT auch direkt, kommt dieser Treffer
zum Ertrag: der Anteil h seines Treffers am Füller, und die ersparte Erneuerung nur zu 1 − h, weil auch sie getroffen hätte. Bei voller Leiste geht
jeder, denn die nächste Erholung liefe sonst über; bei
8000 MP geht er in der zweiten Hälfte seiner Laufzeit, unter der Linie keiner. Beispiel Astrologe bei 9000 MP mit
R = 20 s: 10/30 × 270 = 90 Potenz statt eines leeren GCD; bei 6500 MP und demselben R bleiben die 400 MP für Heilung und
Wiederbelebung (2400 MP). Astrologe: Combust III 70 je 3 s über 30 s, 400 MP, Fall Malefic
270, 400 MP; Weiser: Eukrasian Dosis III 90 je 3 s über 30 s, 400 MP, Dosis III 400 MP (Spielblätter über xivapi,
06.11.2026; Job-Guide Astrologian und Sage, 16.12.2026). *Messung* (30 Mitschnitte, 24.12.2026, MP der Heiler im Kampf):
unter 6000 MP standen die Heiler anderer Spieler in 7 bis 16 % der Meldungen, sein Weißmagier in 1,7 %; die MP sind also
meist da, und eine feste Grenze der Restzeit (R ≤ D/2) ließe GCDs leer, während sie bei knappen MP trotzdem ausgäbe.
*Verworfen:* die Schwelle allein (über der Linie jeder, darunter keiner) – sie gäbe kurz über der Linie 400 MP für einen
eben gesetzten DoT aus. *Preis:* Zwischen Linie und voller Leiste bleibt ein GCD leer, wenn der DoT noch frisch ist. Gilt nur auf einem Ziel, das die
Restzeit überlebt; stirbt es vorher, ist keine Erneuerung zu sparen. Die Füllheilung („Use GCD heals when there's
nothing else to do", Konzept 07, „Die Füllheilung: heilen, wenn nichts anderes zu tun ist“) läuft erst, wenn kein
Angriffs-GCD geht; heilen würde sie, solange das Minimum der Gruppe unter ihrer Linie liegt – dann tritt der DoT zurück,
Sicherheit vor Schaden. Die Bedingung steht einmal, `CustomRotation.DotWorthWhileCastBlocked`, das Zurücktreten hinter
die Füllheilung als `CustomRotation.FillerHealDue`, das auch die frühe Dia des Weißmagiers liest; der DoT-Planer
(`DotPlanner`, wann im Stand erneuert wird) bleibt unberührt.

Übersicht der Anwendung je Job; die Regel des Jobs selbst steht bei ihm in Konzept 01.

| Job | Sofort-GCDs, wenn kein Zauber startbar ist | Abweichung von der Regel |
|---|---|---|
| Weißmagier | Glare IV, Afflatus Misery, Lilien in Pausen; ab zwei Lilien eine Lilie (Rapture vor Solace); danach Dia jeden GCD („Use DOT while moving even if it does not need refresh", ab Werk an; Dia trifft auch direkt) | ohne Grenze der Restzeit, weil Dia auch direkt trifft; ihr Ertrag ist (85 + (D − R)/D × 265) von 350 eines Glare III, also nie unter einem Viertel, und gegen ihn steht dieselbe MP-Waage wie bei jedem frühen DoT: Unter der Linie geht keine, damit die 400 MP für Heilung und Wiederbelebung bleiben (Konzept 01, „Eine Lilie statt einer frühen Dia im Laufen“); hinter die Füllheilung tritt sie wie jeder frühe DoT zurück; die Lilie geht vor der frühen Dia (A933) |
| Gelehrter | Biolysis vor ihrer Zeit, wo sie mehr bringt als Ruin II (unten); sonst Ruin II nach „Seconds you must be moving before Ruin II will be used" (ab Werk 0 s) | keine (A1450) |
| Weiser | Phlegma, im Laufen auch die letzte Ladung; Toxikon; Eukrasia mit Eukrasian Dosis vor ihrer Zeit nach „Ein DoT vor seiner Zeit“ | keine (A603) |
| Astrologe | Lightspeed („Use the last charge of Lightspeed while moving, when it is back for your burst", ab Werk an), die letzte Ladung nur, wenn die nächste da ist, sobald Divination wieder bereitsteht (Abklingzeiten der beiden Aktionen), oder wenn gerade eine Heilung ansteht, die im Laufen nicht starten könnte: Im Burst macht sie die Webplätze für Divination, Karten und Oracle frei (The Balance, Skills Overview, 31.12.2026: „Always try to keep one charge for your 2 minute burst“); Combust vor seiner Zeit nach „Ein DoT vor seiner Zeit“ | keine (A603) |
| Schwarzmagier | Triplecast im Laufen; Paradox, Firestarter, High Thunder zur Erneuerung; Xenoglossy oder Foul vor Scathe | keine (A602) |
| Beschwörer | Ruin IV, Titans und Garudas Edelsteine (Topaz Rite, Emerald Rite) und die GCDs der Demi-Phasen; im Laufen stehen nur Slipstream und Ruby Rite. Swiftcast gehört nicht dazu, weil der Beschwörer damit wiederbelebt; Slipstream oder Ruby Rite mit Swiftcast nur hinter Upstreams Option „Swiftcast for movement uptime“, ab Werk aus, die ausdrückliche Wahl eines Spielers, der Schaden vor Wiederbelebung stellt (Konzept 14, „Beschwörer“) | keine; die Option weicht ab, ab Werk aus |
| Rotmagier | Dualcast-Folge; ohne Dualcast Acceleration, Grand Impact, Enchanted Reprise | keine |
| Piktomant | Hämmer, Holy in White, Comet in Black (`PaintWhileMoving`) | keine |
| Blaumagier | die Wertregel wählt unter den Zaubern, die gerade wirkbar sind (Konzept 01, „BLU“) | keine; die Struktur deckt sie ab |

Die Regel steht je Job, weil die Sofort-GCDs und ihre Ressourcen je Job verschieden sind; zentral ist nur die Bedingung.
Auf der Stufe der Heiler steht eine Regel: Alle vier haben ihren DoT als Sofort-GCD (Dia, Biolysis, Combust, Eukrasian
Dosis), und er geht vor seiner Zeit nach „Ein DoT vor seiner Zeit“, wo kein stärkerer Sofort-GCD da ist. Angewandt wird
sie bei allen vieren, beim Weißmagier nach den Lilien. Beim Gelehrten steht Ruin II (220) als Sofort-GCD daneben; die
frühe Biolysis geht dort nur, wo (30 − R)/30 × 320 (Broil IV 320) mehr bringt, also in ihren letzten rund 9 s
(Job-Guide Scholar, 16.12.2026; die Potenzen liest RSR aus dem Wirktext). Beide kosten 400 MP, der MP-Stand entscheidet
dort nichts. Gewinn: höchstens rund 70 Potenz je Lauf-GCD. Die Stufe der
Magier bleibt leer: Sie teilen keinen Sofort-GCD.

---

## D · Was tatsächlich zentral gelöst ist (Positivliste)

Damit der Umbauvorschlag in `04-concept.md` nicht Dinge „zentralisiert", die
es schon sind:

| Bereich | zentraler Ort |
|---|---|
| Zielauswahl inkl. AoE-Zählung | `ActionTargetInfo.FindTarget` |
| Nutzbarkeitsprüfung (Level, MP, Combo, Status, Cooldown, TTK) | `BaseAction.CanUse` → `ActionBasicInfo.BasicCheck` |
| Flag-Erzeugung (wann wird geheilt/mitigiert) | `StateUpdater` |
| Statusdauer-Rechnung | `StatusHelper.WillStatusEnd*` |
| BMR-Vorhersage-Zugriff | `CustomRotation_OtherInfo.BMR*` |
| Rollen-Standards (Interrupt, Anti-Knockback, True North) | `CustomRotation_Ability` |
| Mitigations-Sustain | `ShouldSustainMitigationDebuff` |
| Pause im Kampf | `CustomRotation.InCombatPause` |
| Zuschlagen können (Reichweite, kein Ausweichen) | `CustomRotation.CanStrikeNow` |
| Arzneien (Tinktur, Heiltrank, Äther) | `CustomRotation_Items`, „Arzneien: Tinktur, Heiltrank, Äther“ |

**Das Ziel einer Aktion stammt aus ihrem `CanUse`.** `CanUse` sucht das Ziel und legt es in `X.Target` ab; eine
Lesung von `X.Target` ohne `X.CanUse` in derselben Entscheidung bekäme das Ziel des letzten Erfolgs, anfangs keines.
Gemessen am 26.10.2026 (A415), jede Lesung in den eigenen Rotationen und im Kern: Jede Stelle liest das Ziel eines
`CanUse` derselben Entscheidung, meist im Zweig gleich danach; einzige Ausnahme ist die
Anzeige des Gelehrten (`ScholarRotation.DisplayBaseStatus`), ohne Wirkung im Kampf. Der Tänzer überschreibt das Ziel
von Closed Position nach `CanUse` bewusst mit dem benannten Partner. Eine seiteneffektfreie Zielabfrage braucht der
eigene Code deshalb nicht.

*Die fremden Rotationen, gemessen am 20.11.2026 an allen Churin- und Beiruta-Dateien (A936):* Die Beiruta-Heiler lesen
nach `CanUse` (Upstreams Überarbeitung 996f28183); BeirutaAST liest das Ziel von Benefic II, nachdem es als nächster GCD
gewählt ist. Vor `CanUse` lasen zwei Rotationen:
- *ChurinSMN:* der Abstand zum Ziel von Crimson Cyclone an drei Stellen (Ruby-Zweig in Bewegung, „Ziel zu weit“, die
  Planung der Ifrit-Phase). Ohne vorherige Wahl ist das Ziel leer und der Abstand unendlich: „zu weit“ galt, bevor
  Crimson Cyclone je gefragt war.
- *ChurinDRK:* der Abstand zum Ziel von Disesteem im Burst. Leer galt „weiter als 3 Yalm“, und Disesteem ging beim
  ersten Anlass an den Kombo-Bedingungen vorbei.

Beide meinen das Ziel, das die Aktion träfe; behoben ohne Richtungsentscheidung (A936). ChurinDRK fragt
`DisesteemPvE.CanUse` zuerst und liest danach den Abstand zum Ziel der Aktion – genau das Ziel, das Disesteem träfe.
ChurinSMN liest an den drei Stellen, an denen Crimson Cyclone nicht gefragt ist, als Näherung den Abstand zum aktuellen
Ziel (`CurrentTarget`); bei mehreren Gegnern kann die Zielwahl ein anderes nehmen – bei Crimson Cyclone (Kreis von 5
Yalm um das Ziel) das mit den meisten Gegnern im Kreis –, dann gilt der Abstand zum aktuellen Ziel, nicht zu dem der
Aktion. Wo der Zweig Crimson Cyclone selbst wählt, liest er nach ihrem `CanUse`. Disesteem ist eine Linie von 10 Yalm
(Job-Guide Dark Knight, 16.12.2026).

**Der Gegner, den du angreifst** (`CustomRotation.AttackTarget`, A1334): dein Ziel im Spiel, wenn es ein Gegner ist, sonst
der lebende Gegner, den RSR zuletzt angegriffen hat (`HostileTarget`). Jede Frage einer Rotation nach „dem Boss“, „stirbt
er bald“, „liegt mein Debuff“, „stehe ich an seiner Seite“ meint ihn.
- *Lage:* Bei automatischer Zielwahl zieht RSR dein Ziel im Spiel mit, außer du hast selbst ein Gruppenmitglied, einen NPC
  oder dich angewählt; dann greift es weiter an und lässt deine Auswahl stehen. Zieht RSR dein Ziel auch für Heilung und
  Schutz mit, steht dort nach jeder solchen Aktion das Mitglied. Sonst sind beide ab der nächsten Aktion derselbe Gegner.
- *Folge des Spielziels* (`CurrentTarget`) in diesen Lagen, solange das Mitglied angewählt ist: Der Schnitter wirkt Arcane
  Circle nicht, weil Death's Design auf dem Mitglied nicht liegt (außer mit dem Auftakt ohne GCD davor), und Enshroud am
  Kampfende nicht; der Barde wartet mit Battle Voice auf DoTs, die auf dem Mitglied nie liegen; der Samurai hält
  Higanbana für fällig und legt Meikyo Shisui dafür, und Ogi Namikiri behandelt jeden Boss als keinen; der Maschinist mit
  Wildfire nur auf Bosse gibt Heat aus, das Wildfire brauchte; Viper und Schnitter sparen Ressourcen, die mit dem Boss
  verfallen; ein Schadensfenster, das nur als Debuff auf dem Gegner liegt (Chain Stratagem, Dokumori), sieht kein Job;
  der Beastmaster prüft die Reichweite seiner Begleiter am Mitglied; der Gelehrte wirkt Baneful Impaction
  erst kurz vor Ablauf statt unter den Gruppenbuffs, gibt Dissipation nicht im eigenen Burst und verliert für Sacred Soil
  im Laufen die Ausnahme am Boss. In PvP rechnet die Revolverklinge die
  Gesundheit des Mitglieds statt der des Gegners, Crimson Cyclone (Beschwörer) misst den Abstand zum Mitglied, bevor er zum
  Gegner springt, und Chain Stratagem (Gelehrter) sieht dessen Guard nicht. Dasselbe gilt für `Target`, das ohne Ziel dich
  selbst meint.
- *Leser:* alle Reborn-Rotationen, das Schadensfenster, das Warten der Nahkämpfer beim Herankommen, der Piktomant in PvP.
  `check_attack_target.py` weist in den ausgelieferten Rotationen jeden neuen Leser des Spielziels zurück, weil ein
  Upstream-Merge sie sonst zurückbringt. Beim Spielziel bleiben: der Schwarzmagier in manueller Zielwahl und Capture vor dem Kampf (Beastmaster), die deine
  eigene Auswahl meinen; Blickwarnung und Gegenwehr, die der Blickrichtung des Spiels folgen; fremde Rotationen.
- *Optionen:* (0) Nullvariante: Folge oben. (1) Überall `HostileTarget`: verworfen, weil er vor der ersten Aktion leer
  ist; die Vorbereitung vor dem Kampf läse nichts. (2) Den Inhalt von `CurrentTarget` ändern: verworfen, weil fremde
  Rotationen damit auch das angewählte Mitglied meinen (öffentliche Schnittstelle). (3) Das Ziel der Aktion an jeder
  Stelle: verworfen, weil die Fragen vor der Wahl der Aktion stehen. (4) Gewählt: Spielziel, wenn Gegner, sonst
  `HostileTarget`.
- *Bilanz:* Mit angewähltem Gegner ändert sich nichts; mit angewähltem Mitglied laufen Burst und Kampfende wie sonst.
  Schwäche: Wählst du ein Mitglied an, bevor RSR einen Gegner angegriffen hat, ist die Antwort leer wie bisher.
- *Falsifikation:* *Kein Defekt, wer ein Mitglied anwählt, will nicht angreifen:* RSR greift dann ohnehin weiter an, nur
  ohne seinen Burst. *Option falsch, der zuletzt angegriffene Gegner ist nicht der nächste:* Der Wert folgt jeder
  gewählten Aktion auf einen Gegner, im selben Takt, in dem sonst dein Ziel wechselt. *Nichts ändert sich:* Für wen nie
  ein Mitglied anwählt, stimmt das; der Eingriff greift nur in dieser Lage.

**Zuschlagen können** (`CustomRotation.CanStrikeNow`, A1232): im Kampf steht ein Gegner in der Reichweite des Jobs (3 Yalm
für Tanks und Nahkämpfer, sonst 25), BossMod bewegt dich nicht und verbietet deinen Platz nicht, und kein Treffer, dem du
ausweichst, landet binnen eines GCD auf dir (dieselbe Gefahrfrage wie vor einem Zauber, `MovementLock.PreCastYields`). Ohne BossModReborn
bleiben Reichweite und die Treffer, die RSR selbst sieht. Die Frage beantwortet nur den Augenblick; was in der Laufzeit
eines Verstärkers noch kommt, sagt sie nicht. Leser: die Stärkungsmittel des Crucible (Konzept 21, K8, *Stärkung nur, wo
sie wirkt*) und Biesthaut (Konzept 01, „Bestienkönnen nach Borgen“). Die eigenen Verstärker der übrigen Jobs lesen nur
ihren ersten Teil, die Reichweite, und wägen das Warten gegen die Raidbuffs der anderen („K1 – Pausen:
Grundlagen“, *Außer Reichweite*).

**Pause im Kampf** (`CustomRotation.InCombatPause`, A162): im Kampf, kein Gegner in 25 Yalm; nichts zu schlagen. Ohne
BossModReborn lesbar. Die vorhergesagte Pause liest `BMRDowntimeWithin`, nur mit Modul. Die Pause selbst ist eine Regel
für alle, was darin fällt, eine Regel des Jobs (Konzept 01 beim Job: SAM „Meditate in der Pause“, RPR
„Soulsow in der Pause“, MCH „Queen Overdrive vor einer Pause und vor dem Fall der Gruppe“, MNK
„Six-sided Star als letzte Waffenfertigkeit“; Tänzer, Mönch und Weiser: „K6 – Aufbauende Abläufe je Job“, *In der Pause auf die
Rückkehr vorbereiten*).
- *Optionen:* (0) nichts tun; (a) eine Pausenregel je Job; (b) eine allgemeine Erkennung und die Aktion beim Job –
  gebaut, weil die Erkennung für jeden Job dieselbe ist und nur die Aktion wechselt.
- *Falsifikation:* Kein Nutzen? Widerlegt für Meditate (Kenki statt nichts) und Queen Overdrive (Abschluss statt
  Leerlauf). Option falsch? Der Samurai, der weit hinausläuft, ohne dass eine Pause ist: Meditate fällt, sobald er
  steht, und kostet einen GCD-Takt – der Preis steht beim Job. Ausgeliefert, und nichts ändert sich? Queen Overdrive und
  die vorhergesagte Pause greifen nur mit Modul; ohne Modul wirkt nur die erkannte Pause.

### Anforderungen und tragende Annahmen (A bis D)

Die Regeln der Abschnitte A bis D, die ins Spielgeschehen eingreifen, mit Herkunft, prüfbarem Kriterium und dem Weg, auf
dem ein Lauf sie bestätigt oder widerlegt. „Unbelegt“ heißt: Das Konzept nennt keinen Messweg.

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | Unter einem gelisteten Status, der bei jeder Aktion schadet, drückt RSR nichts, über seine ganze Dauer | „Status, unter denen nicht gehandelt werden soll („No-casting debuffs")“ | A338; Wirktexte (xivapi v2, 16.12.2026) | ACT: keine Zeile 21/22 des Spielers, solange Zeile 26 einen solchen Status auf ihm zeigt |
| Sicherheit der Gruppe vor Schaden | Kein eigener Zauber läuft über die Landung eines gelernten Strafwirkens | „Vor der Landung“ | A427 (Tod am 26.10.2026) | `DefenseTrace.log` „learned: …“; ACT: kein Wirkbeginn des Spielers (Zeile 20), dessen Ende hinter der Landung liegt |
| sein Prüfauftrag vom 19.12.2026 (Glockenspiel: der zweite Teil vor dem Schadensereignis) und Sicherheit der Gruppe vor Schaden | Eine Aktion mit Status wird nicht gedrückt, während ihr Knopf eine Folgeaktion mit eigener Abklinggruppe zeigt | „Folgeaktion auf demselben Knopf“ | Spuren 05. bis 16.12.2026 (39 zweite Drücke aus der Wahl von #25862) | `DefenseTrace.log`: keine Zeile „used Glockenspiel #28509, chosen as #25862“ |
| keine eigene; Upstream (`StatusHelper.LocksActions`) | Unter einem Status, der die eigenen Aktionen sperrt, wählt RSR nichts | „Status, die die eigenen Aktionen sperren“ | A971 | `DefenseTrace.log` „actions held by a status without an end: …“ |
| seine Meldung vom 03.11.2026 (zweiter Schimmerschild) | Kein Schild des Spielers wird auf einen eigenen stehenden gelegt | „„Vom Spieler" heißt auch: von einem Objekt, das ihm gehörte“ | A514 | ACT: Zeile 26 Schimmerschild vom Spieler auf ein Ziel, das ihn von ihm schon trägt |
| Swiftcast bleibt für Wiederbelebungen (03.11.2026) | Swiftcast zählt nicht als Sofort-GCD, wo der Job damit wiederbelebt | „C6 · Zaubernde, wenn kein Zauber startbar ist“ | Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit“ | ACT: Swiftcast des Spielers nur vor einer Wiederbelebung, außer mit „Swiftcast for movement uptime“ |
| keine eigene; meine Ableitung | Im Laufen bleibt kein GCD leer, solange ein Sofort-GCD ohne anderen Zweck bereitsteht | „C6 · Zaubernde, wenn kein Zauber startbar ist“ | A602, A603 | Mitschnitt mit Zauberndem: im Laufen (wechselnde Positionsfelder der Zeilen 21) kein Abstand zweier GCD-Zeilen 21 über der GCD-Länge, solange ein Sofort-GCD ohne anderen Zweck nach seinen früheren Zeilen 21 bereit war |
| keine eigene; Anlass Daedalus' Feldnotiz vom 24.09.2026 | Läuft der Nahkämpfer auf sein Ziel zu, geht der Fernangriff nur, wenn das Warten länger dauerte als die Grenze der Formel | „Beim Herankommen wartet der Nahkämpfer“ | A605 | Mitschnitt mit Nahkämpfer: je Zeile 21 des Fernangriffs im Anlauf die Zeit bis zur nächsten Nahkampf-Zeile 21 gegen die Grenze der Formel; ein Wurf, nach dem der Nahkampf früher als die Grenze traf, ist ein Befund |

**Tragende Annahmen**
- Der Wirktext im englischen Blatt trennt die Art „Schaden bei jeder Aktion“ („with every action“,
  „each time an action“); kein Feld der Blätter tut es. Prüft: ein Status dieser Art ohne den Text im Mitschnitt; nicht
  gesucht.
- Ein Wirken, dessen Balken an seinem Ende verschwindet, landet; eines, das vorher verschwindet, nicht. Gemessen (27
  Mitschnitte bis 22.12.2026, Zeilen 20 bis 23): Von rund 34.000 vollendeten Wirken der Gegner schlugen 115 (0,3 %) nicht
  ein, viele davon Heilungen ohne Ziel; 499 trugen am Balkenende eine Abbruchmeldung, meist traf die Aktion trotzdem,
  sofort oder über einen Helfer.
- Die Geschwindigkeit, mit der der Abstand zum Ziel schrumpft, aus zwei Lesungen, sagt die Ankunft voraus
  (`DataCenter.ClosingSpeed`). Gemessen an Nahkämpfern in 27 Mitschnitten, die Regel aus C4 Schritt für Schritt nachgespielt:
  Die Ankunft lag im Median 0,05 s neben der Vorhersage. In gut der Hälfte der Fälle kam er an, sonst drehte er nach rund
  0,4 s ab, und der Fernangriff ging dann. Je Fall bringt das Warten 0,09 bis 0,18 Nahkampf-GCDs, je nach Potenz des
  Fernangriffs.

## Arzneien: Tinktur, Heiltrank, Äther

**Burst-Arznei nur im Kampf oder im Countdown** (`CustomRotation.UseBurstMedicine`, A433): Außerhalb des Kampfes
verweigert die Methode jede Tinktur, solange kein Countdown läuft. Im Kampf: Wartet die Gruppe ohne Countdown am Boss
oder zwischen zwei Rudeln, trinkt keine Rotation die Tinktur. Grund: Ein Auslöser, der nur fragt, ob eine
Burst-Fähigkeit bereit ist – Presence of Mind, Divination, Serpent's Ire, Technical Step –, fände sie außerhalb des
Kampfes ebenso bereit; die Tinktur hielte dann nicht bis in den Burst und sperrte jede Arznei für ihre Wiederverwendung.
Die Tinktur im Countdown (Restzeit unter der Schwelle der Rotation) geht, weil der Countdown dieselbe Uhr liest
(`Service.CountDownTime`). Upstream hat die Lücke in drei Rotationen
geschlossen (Weißmagier, Viper, Tänzer, f1ef35ea1); die Methode trägt die Regel für jeden Aufrufer, auch für Astrologe,
Weiser, Gelehrter, Schwarzmagier und die fremden Rotationen, die ohne Kampfprüfung riefen.

- *Optionen:* (0) Nullvariante: ohne Kampfprüfung, wie vorher in den meisten Rotationen – eine Tinktur außerhalb des
  Kampfes, sobald eine Burst-Fähigkeit bereit ist; sie hält nicht bis in den Burst und sperrt jede Arznei für ihre
  Wiederverwendung. (A) Gebaut: Die Methode verweigert außerhalb des Kampfes ohne Countdown, für jeden Aufrufer. (B) Je
  Rotation wie Upstream in drei Rotationen: Die übrigen Aufrufer behielten die Lücke. (C) Auch im Countdown nie: Die
  Tinktur zum Pull fehlte. *Abwägung im Kampf:* (A) stärkt: Die Tinktur trifft den Burst, für den sie gerufen wird.
  Schwäche: Ohne Countdown kommt sie erst mit dem Kampf. Chance: Der Countdown liest dieselbe Uhr. Bedrohung: ein Pull
  ohne Countdown, dessen Burst in den ersten Sekunden liegt *[Schätzung: die Tinktur einen Webplatz später]*. (0)
  verliert die Tinktur ganz, (B) in den übrigen Rotationen, (C) im Pull. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt – Upstream schloss dieselbe Lücke in drei Rotationen (f1ef35ea1). (2)
  *Option falsch:* die Bedrohung, benannt. (3) *Ausgeliefert, und nichts ändert sich?* Wo eine Rotation die Tinktur nur
  im Kampf verlangt und wo „Tincture usage“ sie nicht erlaubt.

**Tinktur nur in schwierigen Kämpfen, dort in jeder Burstphase, in der sie nutzbar und vorhanden ist** (seine Vorgabe
und Präzisierung, 03.11.2026, A500, A501). *Wozu:* Eine Tinktur soll helfen, einen schwierigen Kampf zu überstehen und
merklich schneller zu beenden; sie kostet Geld, und sie für einen gewöhnlichen Kampf zu verschwenden, ist nicht klug
(seine Worte). Daraus folgen zwei Fragen mit getrennten Antworten:
- *Wo:* „Tincture usage" je Job – nie, in schwierigen Kämpfen (ab Werk), überall. Schwierig ist (`IsHardForNow`, A1455):
  - was das Spiel als High-End markiert (`ContentFinderCondition.HighEndDuty`): die sieben Ultimates, der Chaotic-Raid, die
    vier Savage-Kämpfe der laufenden Stufe und die laufende Unreal-Prüfung (xivapi v2, 24.12.2026: 13 Inhalte);
  - was dieselbe Gegenstandsstufe verlangt wie die laufende Savage-Stufe und zu einer schweren Gattung gehört: Die Schwelle
    ist die niedrigste Mindeststufe über null unter den markierten Kämpfen, die nicht angleichen (zurzeit 760, AAC Heavyweight M1
    Savage; Dancing Mad (Ultimate) nennt weder Mindeststufe noch Angleichung und zählt deshalb nicht mit); schwer ist die Gruppe der Inhaltssuche, in der ein markierter Kampf steht (Savage-Raids und
    High-End-Prüfungen der laufenden Erweiterung), dazu die Dungeons der V&C-Suche (Gattung 30). Das trifft heute die Extreme-Prüfungen
    Hell on Rails (760) und the Unmaking (770), Another Merchant's Tale (770) und The Merchant's Tale (Advanced) (760);
  - die Dungeons der V&C-Suche, die eine feste Rollenverteilung verlangen (`ContentMemberType` mit Tank und Heiler): die drei älteren „Another“-Dungeons und ihre
    Savage-Fassungen. Sie gleichen die Gegenstandsstufe an (635 und 665) und bleiben deshalb so schwer, wie sie gedacht waren; die Variant-Dungeons
    daneben lassen ein bis vier Spieler ohne Rollen zu und sind leicht;
  - die beiden schweren Fork-Türme in Kreszentia, der Turm des Blutes und der Turm der Magie (extrem) (A1734). Sie liegen im Gebiet ihres Horns; die Zeile
    der Inhaltssuche nennt deshalb das Horn, nicht den Turm. Zwei Angaben des Spiels zusammen trennen sie: Das laufende Gefecht trägt im Blatt `DynamicEvent` die
    Art 4, die außer den Türmen nur die Raids der Bozja-Front tragen (Castrum Lacus Litore, the Dalriada), und der Spieler trägt „Duties as Assigned“ (4228), sobald er den ersten
    Raum verlässt. Der normale Turm der Magie hat dieselbe Art, gibt diesen Status aber nicht (consolegameswiki, wörtlich gelesen 01.01.2027: Jobwechsel jederzeit
    außerhalb des Kampfs); er ist leicht. Ein gewöhnliches Gefecht hat eine andere Art; ob es den Status gibt, ist deshalb gleich. Liefert der Client kein Gefecht,
    entscheidet der Status allein;
  - *Warum die Mindeststufe:* Keine Extreme-Prüfung trägt das Kennzeichen, auch die laufende nicht. Savage- und
    Extreme-Kämpfe von 7.x gleichen die Gegenstandsstufe nicht an (`ItemLevelSync` 0, auch bei der laufenden Stufe). In den
    älteren kämpft man deshalb mit der heutigen Ausrüstung, und der Kampf ist leichter, als er gedacht war; ein Kampf mit der
    Mindeststufe der laufenden Savage-Stufe hat diesen Vorsprung nicht. Ultimates (bis auf Dancing Mad) und Unreal gleichen an und bleiben
    schwer; sie sind markiert. Die Schwelle steigt mit jeder neuen Savage-Stufe von selbst.
  - *Verworfen:* Angleichung allein als Kriterium (kein Savage- oder Extreme-Kampf von 7.x hat sie, wohl aber jeder Dungeon der
    ersten Stufe); allein die Mindeststufe (die gewöhnlichen Prüfungen der nächsten Stufe lägen darüber); „alle Extreme“
    (ältere sind leicht).
  - *Nicht erfasst:* the Final Verse (Quantum). Er nennt keine Mindeststufe, und keine Angabe des Spiels zeigt dort die Schwierigkeit. Wer dort trinken will, stellt „überall“ ein.
  - Dungeons, Prüfungen und Raids der normalen Stufe, die offene Welt und die Trainingspuppe sind gewöhnliche Kämpfe: keine
    Tinktur. Upstreams Ausnahme für die Trainingspuppe unter „nur High-End" ist entfernt (A501) – auf ihr wird nichts
    überstanden und nichts beendet; wer einen Burst mit Tinktur an der Puppe üben will, stellt „überall" ein.
  - *Preis:* In den genannten Extreme-Prüfungen kostet jeder geschaffte Kampf eine bis zwei Tinkturen, auch beim Farmen; wer
    das nicht will, stellt „nie“ ein. *Falsifikation:* Kein Defekt? Seine Regel heißt „schwieriger Kampf“, nicht
    „Kennzeichen“. Option falsch? Nur, wenn eine neue Savage-Stufe erscheint und die alten Extreme weiter schwer wären; dann
    trägt man aber deren Ausrüstung. Nichts ändert sich? In beiden Extreme-Prüfungen fällt die Tinktur ab Werk.
- *Wann:* in jeder Burstphase des Jobs, in der sie nutzbar und vorhanden ist. Im Kampf: In einem Savage-Kampf von acht
  bis zehn Minuten sind das zwei Tinkturen: Pull und sechste Minute, oder zweite und achte Minute, wo die Tinktur auf
  den zweiten Burst wartet („Opener oder später“, „In der Lernphase“); Wiederverwendung 300 s
  („Eine Wiederverwendung für alle Arzneien“).
- *Opener oder später, alle Jobs* (seine Präzisierung vom 14.11.2026: „Generalisierung vor Spezialisierung solange keine
  Nachteile. Der trinkzeitpunkt richtet sich nach Schaden, da prozentuale Erhöhung“; A780, A781).
  - *Wirkung:* Eine Tinktur hebt den Hauptwert für 30 s um 10 % (HQ; NQ 8 %), gedeckelt je Grad: Grade 4 Gemdraught
    (seit Patch 7.4) höchstens 541 (HQ), 432 (NQ) (Item 49234, `ItemFood` 709, xivapi v2; Eorzea-Datenbank, wörtlich,
    16.12.2026). RSR liest Wert und Deckel aus dem Gegenstand samt Qualität (`ItemAction.Data`).
    Nach der Schadensformel der Community ist das bei Ausrüstung dieser Stufe höchstens etwa 11 % mehr eigener Schaden.
    *Werkzeugquelle, nicht aus dem Spiel.* Die Tinktur gehört also in die 30-s-Fenster mit dem meisten eigenen Schaden.
  - *Gemessen (FFLogs, 14.11.2026, `tincture_windows.py`):*
    - Grundlage: je 4 beste Kämpfe aller 21 Jobs an drei Savage-Bossen (AAC Heavyweight 101, 103, 104; 6:08 bis 11:00).
    - Gemessen ist der eigene Schaden je Sekunde, Begleiter eingeschlossen, im besten 30-s-Fenster um jeden Burst.
    - Die Tinktur ist einmal mit 0 % und einmal mit 11 % Wirkung herausgerechnet. Nur ein Ergebnis, das bei beiden gilt,
      ist belegt.
  - *Ergebnis:*
    - Bei Schnitter, Viper, Barde, Dragoon und Tänzer ist der 2-Minuten-Burst stärker als der Opener: Opener durch
      2 min 0,82 bis 0,96, mit zwei Tränken (0 + 6) durch (2 + 8) 0,89 bis 1,00.
    - Bei Krieger, Mönch und Ninja ist der Opener stärker (1,02 bis 1,16).
    - Bei den übrigen 13 Jobs schließen die Grenzen beide Seiten ein; dort entscheidet nur die Zahl der Tränke.
  - *Zahl der Tränke:* Mit der Wiederverwendung der Tinktur (300 s, HQ 270 s; „Eine Wiederverwendung für alle Arzneien“)
    ändern sich die Pläne mit HQ nicht, weil der nächste Burst erst bei der sechsten Minute kommt. Aus dem Opener folgen
    Tränke bei 0, 6, 12 min, aus dem 2-Minuten-Burst bei 2, 8, 14 min. Je nach Kampflänge bringt der Opener einen Trank
    mehr. Ein ganzer Trank wiegt mehr als jeder gemessene Unterschied zwischen zwei Fenstern.
  - *Regel* (`UseBurstMedicine`, für alle Jobs; nur die Liste der Jobs ist je Job):
    - Bei einem Job mit stärkerem 2-Minuten-Burst wartet die Tinktur des ersten Bursts, wenn beide Pläne bei jeder zu
      erwartenden Kampflänge gleich viele Tränke bringen.
    - Die Kampflänge kommt aus den Siegen dieser Sitzung im Gebiet (A1456): Erwartet wird jede Länge vom kürzesten Sieg,
      noch um die Streuung aller Siege gekürzt, bis zum längsten. Ein Wipe sagt nichts über die Länge des nächsten Siegs.
      Der Burst-Takt kommt aus der Burst-Uhr („Der Burst des Jobs als Uhr“, „Die Uhr“), Wiederverwendung und Wirkdauer aus
      dem Gegenstand.
    - Mit weniger als zwei Siegen trinkt der Job im Opener, denn der Opener bringt nie weniger Tränke, und aus einem Sieg
      ist keine Streuung zu lesen.
    - *Warum so vorsichtig:* Ein falsch vorhergesagter Kampf kostet einen Trank von zweien; das Warten bringt höchstens den
      gemessenen Unterschied der Fenster (0,89 bis 1,00), also höchstens rund ein Zehntel eines Tranks je Trank. Letzter
      Sieg 8:40 und dieser 7:55: Der Trank bei 8:00 käme nie. *Verworfen:* der letzte Zug als Kampflänge – nach einem Wipe
      bei 3:00 wartete der Job, und ein Sieg nach 7:00 bekäme einen Trank statt zwei. *Verworfen:* die Siege über Sitzungen
      zu speichern; der Gewinn trägt keine weitere Datei. *Preis:* In den ersten zwei Siegen eines Abends trinkt der Job im
      etwas schwächeren Fenster.
    - Ein Job mit einem Burst je Minute (Krieger, Paladin, Revolverklinge, Ninja) trinkt die zweite Tinktur im Burst bei
      fünf Minuten statt in dem der Gruppe bei sechs. Halten brächte denselben kleinen Gewinn gegen dasselbe Risiko und ist
      nicht gebaut.
  - *Im Kampf:*
    - Schnitter, Kampf von 11 min: Tränke bei 2 und 8 statt 0 und 6 min, beide im stärkeren Fenster.
    - Schnitter, Kampf von 7 min: Trank im Opener. Er trinkt dann bei 0 und 6, statt nur einmal bei 2 min.
  - *Grenzen:*
    - Gemessen sind Spitzenkämpfe dieser drei Bosse. Kämpfe mit Pausen verschieben Fenster.
    - Dunkelritter und Beschwörer liegen je in einem der beiden Fälle unter 1, im anderen nicht. Sie bleiben im
      Opener, bis eine Messung beide Fälle trennt.
- *In der Lernphase* (A780, aus A779 verallgemeinert):
  - Jeder Wipe vor dem zweiten Burst kostet die Opener-Tinktur ohne Nutzen (seine Regel A501). Ein Zug, der den
    zweiten Burst erreicht, verbraucht bei beiden Plänen mindestens eine; der spätere Plan nie mehr als der Opener.
  - *Regel* (`UseBurstMedicine`, für alle Jobs): In einem Kampf, den der Spieler noch nicht geschafft hat
    (`InClearedDuty`, aus dem Spiel), wartet die Tinktur im ersten Burst des Zugs. Das ist der Countdown und die
    Kampfzeit, solange ein Opener-Trank noch wirken würde (seine Dauer aus `ItemAction.Data`).
  - *Ausnahme:* Der letzte Zug im selben Gebiet (`LastPullTime`) reichte bis zur zweiten Gelegenheit. Ihren Zeitpunkt
    liefert die Burst-Uhr („Der Burst des Jobs als Uhr“, „Die Uhr“). Dann kommen Wipes spät, die Tinktur kostet im
    Opener nichts mehr, und der Schadenscheck zählt.
  - *Im Kampf:* Erster Zug eines neuen Savage: keine Tinktur im Opener, die erste im 2-Minuten-Burst. Hat ein Zug den
    2-Minuten-Burst erreicht, trinkt der nächste im Opener. Im geschafften Kampf trinkt jeder Zug im Opener.
- *Warum keine kam* (A881): Hält die allgemeine Regel eine Tinktur im Kampf zurück, schreibt die Spur je Zug und Grund
  eine Zeile „tincture held“: „Tincture usage“ erlaubt hier keine (mit dem Kennzeichen des Inhalts für High-End), keine
  Tinktur des Typs im Inventar, die vorhandene ist in der Gegenstandsliste abgeschaltet, oder sie wartet auf einen
  späteren Burst. Abklingzeit und Weben sind kein Grund dafür; sie halten jeden Gegenstand. *Anlass:* Shinryu (Unreal),
  17.11.2026, Schnitter 621 s ohne Tinktur, der Beschwörer trank im selben Inhalt (A877). *Sein Hinweis (18.11.2026):*
  „es kann sein, dass keine richtige tinktur vorlag, oder diese in der ui bei items durch mich nicht freigegeben war“ –
  zwei der vier Gründe; welcher es war, sagt die nächste Zeile. RSR schreibt nur die Zeile: Jeder Grund folgt seiner
  Einstellung oder seinem Bestand, keiner ist ein Defekt.
- *Entfernt* sind die Schalter der Rotationen, die dieselbe Frage ein zweites Mal stellten: beim Beschwörer
  „Use potion", „Potion timing" und „Only use potion during a big summon" (Upstream 444388102), beim Weißmagier
  „Use Tincture/Gemdraught when about to use Presence of Mind", bei der Viper „Experimental Pot Usage", beim
  Maschinisten „Use burst medicine in countdown", beim Schnitter „Use potion“ und „First Potion timing“ (Upstream
  6462f8a90), beim Schwarzmagier „Use Intelligence potions“ (ab Werk an, A1454). Beim Beschwörer im Einzelnen: Konzept 18, „Beschwörer: Upstreams Optionen (444388102) nach dem Nachteil“.
- *Im Kampf trinken* neben dem Countdown (alle Rotationen des Forks erhoben, A1454): Jede ruft in jedem eigenen Burst,
  nicht nur im Opener.
  - *Eigener Verstärker oder eigenes Burstfenster:* Dragoon unter Battle Litany, Mönch unter Brotherhood, Ninja unter Trick
    Attack oder Kunai's Bane, Samurai mit Ogi Namikiri oder Zanshin bereit, Schnitter unter Arcane Circle (oder 3 s davor),
    Viper ab 5 s vor Serpent's Ire, Revolverklinge unter No Mercy, Paladin unter Fight or Flight, Krieger unter Inner
    Release oder Berserk und mit Primal Rend bereit, Dunkelritter im Zwei-Minuten-Fenster (`InTwoMIsBurst`, unter Stufe 80
    unter Delirium oder Blood Weapon), Barde unter seinen Buffs (`InBurstStatus`), Maschinist unter Wildfire, Tänzer ab 5 s
    vor der Komplexen Choreographie, solange sie bereitsteht und unter Devilment, Beschwörer in der Burst-Demi, Rotmagier
    unter Embolden, Piktomant unter Starry Muse, Schwarzmagier unter Ley Lines, Weißmagier unter Presence of Mind,
    Astrologe unter Divination, Gelehrter unter seinem Chain Stratagem. Wo die Tinktur vor dem Verstärker geht
    (Viper, Tänzer), verlangt sie erlaubten Burst („Burst automatically“); sonst ginge sie ohne ihn.
  - *Kein eigenes Fenster:* Weiser immer, auf synchronisierter Stufe Samurai unter 90, Viper unter 86 und Schnitter unter 72
    (Ultimates der Stufen 70 und 80). Sie rufen im Fenster der Gruppe (`GroupBurstWindow`): Ein Verstärker eines anderen
    liegt auf dem Spieler oder am Gegner; bringt niemand in der Gruppe einen mit, ist jeder Zeitpunkt gleich gut, und sie
    rufen immer. Schwarzmagier und Gelehrter rufen dort zusätzlich.
  - *Warum nicht „alle Verstärker zugleich“ (`HasBuffs`):* Je Buffart 20 s lang liegen sie oft nicht übereinander: in 27
    Mitschnitten lagen in 179 von 489 Burstphasen mit mindestens zwei Buffarten alle zugleich (37 %; bei vier Arten 19 von
    86). Ein toter Träger schließt das Fenster ganz. Die Tinktur wirkt 30 s und deckt ab dem ersten Verstärker die
    meisten der folgenden.
  - *Preis:* Beginnt der erste Verstärker sehr früh, deckt die Tinktur das Ende des letzten nicht. Ohne eigenes Fenster und
    ohne Verstärker in der Gruppe hat die Burst-Uhr keinen Takt; dann bleibt die Tinktur beim Lernen eines Kampfs aus
    („In der Lernphase“), weil es keinen zweiten Burst gibt.
  - *Platz in der Kette* (`BurstMedicineWindow`, alle Jobs): Die Rotation sagt nur, *wann* ihr Fenster offen ist; *wo* in der
    Reihenfolge der Fähigkeiten die Tinktur geht, steht einmal in der Kette (`CustomRotation.Ability`): nach Notfall, Abwehr,
    Heilung, Heiltrank und Phönixfeder, vor jeder Angriffsfähigkeit.
    - *Grund:* Die Tinktur wirkt 30 s, die Verstärker 15 bis 20 s, und im Burst liegen die meisten Angriffsfähigkeiten bereit.
      Geht sie hinter ihnen, wartet sie, bis keine mehr bereit ist, und deckt die stärksten GCDs nicht; ihr Rest liegt
      hinter dem Burst. Eine Angriffsfähigkeit, die ihr einen Webplatz abgibt, geht einen Platz später unter denselben
      Verstärkern und dann mit Tinktur. Vor Abwehr und Heilung geht sie nicht: Ein Schutz, der einen Webplatz später
      kommt, kann einen Toten kosten, die Tinktur einen Platz später kostet einen GCD ihrer Wirkung.
    - *Erst der eigene Verstärker, dann die Tinktur:* Ist ein eigener Verstärker im selben Webfenster fällig, geht er vor;
      jede Verspätung schöbe ihn über den ganzen Kampf, und die Tinktur deckt ihn mit 30 s auch einen Platz später.
      Deshalb wartet sie beim Mönch auf Riddle of Fire hinter Brotherhood, beim Gelehrten auf ein bereites Chain
      Stratagem, beim Schwarzmagier auf Ley Lines, die jetzt gehen (auch die letzte Ladung, wo die Rotation sie ausgibt, A1672), und Weißmagier und Astrologe trinken unter Presence of Mind und
      Divination, nicht davor. Ausgenommen sind Viper und Tänzer: Serpent's Ire hebt den Schaden nicht, und im Tanz
      der Komplexen Choreographie gibt es keinen Platz zum Trinken; beide trinken bis 5 s davor.
    - *Nur mit einem Gegner in Reichweite* (`HasHostilesInMaxRange`, A1672): Ist der Boss mitten im Burst nicht angreifbar, liefen die
      30 s in der Pause ab. Gefragt ist die größte Reichweite des Jobs, nicht die Nahkampfreichweite: Ein Nahkämpfer, der kurz ausweicht,
      trinkt gerade dann, ohne einen Angriff zu verschieben. Beim Ninja geht sie nicht unter Ten Chi Jin; der Wirktext lässt dort nur Ninjutsu zu.
    - *Optionen:* (0) Je Rotation ein eigener Aufruf: Acht Jobs riefen erst nach allen Angriffsfähigkeiten (Schnitter, Samurai,
      Paladin, Krieger, Rotmagier, Piktomant, Beschwörer, Weiser), der Gelehrte am Ende seiner eigenen, sieben schon vor Abwehr und Heilung (Dragoon,
      Mönch, Ninja, Viper, Tänzer, Weißmagier, Astrologe); richtig standen nur die übrigen. (A) Jeden Aufruf an den Anfang
      der Angriffsfähigkeiten seiner Rotation setzen: dieselbe Wirkung, aber die nächste neue Rotation wählt den Platz
      wieder frei. (B) Die Kette fragt den allgemeinen Zweig der Rotation vorab und nimmt nur eine Arznei an: Jede
      Frage dort wählt Ziele und schreibt in die Spur, und der Zweig antwortet mit seiner ersten Fähigkeit, nicht mit
      der Tinktur dahinter. (C) Gebaut: Fenster je Job, Platz einmal.
    - *Abwägung im Kampf:* Stärke – die Tinktur steht ab dem Webfenster nach dem Verstärker. Beim Beschwörer lag sie sonst rund
      10 s dahinter *[Schätzung: 500 bis 600 Potenz je Tinktur]*. Schwäche – eine Angriffsfähigkeit geht einen Platz später;
      sie bleibt im Burst. Der Trank sperrt 1,1 s, das Webfenster fasst neben ihm meist nichts Zweites. Chance – eine neue
      Rotation gibt nur ihr Fenster an. Bedrohung – bei Dragoon, Mönch, Ninja, Viper, Tänzer, Weißmagier und Astrologe rückt die Tinktur hinter
      Abwehr und Heilung: Fällt beides in ein Webfenster, kommt sie einen Platz später. Es überwiegt (C).
    - *Falsifikation:* (1) *Kein Defekt, 30 s decken das Fenster auch später:* Sie decken seinen Rest; die GCDs und
      Fähigkeiten davor sind ohne Tinktur, und die gewonnene Zeit am Ende liegt außerhalb der Verstärker. (2) *Option
      falsch, die Abwehr außerhalb der Abwehrdurchläufe rückt nach hinten:* Schutz nach eigener Schwelle hat seinen
      Platz vor ihr („Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden“, `ProtectiveAbility`); was im allgemeinen Zweig bleibt, ist Pflege, und die Tinktur nimmt ihr
      einmal je 270 s einen Platz. (3) *Ausgeliefert, und nichts ändert
      sich:* ab Werk außerhalb schwieriger Kämpfe („Tincture usage“), in den fremden Rotationen, die selbst rufen, und bei
      Jobs, die nach ihrem Verstärker keine Angriffsfähigkeit bereit haben.
  - Die Tinktur im Countdown steht, wo die Rotation sie hat, bei allen nur unter „Burst automatically“: Wer seinen Burst
    selbst setzt, verlöre sie sonst am Pull. Blaumagier und Beastmaster rufen keine, auch nicht unter „überall“.
- *Begriffe* (sein Hinweis, 03.11.2026): Im Spiel heißen Heiltränke „Potion" (Kategorie „Medicine"), die Schadensbuffs
  „Gemdraught" oder „Tincture"; „pot" im englischen Spielerjargon meint die Tinktur. Upstreams „Use potion" meinte die
  Tinktur und las sich wie ein Heiltrank – auch deshalb entfernt.
- *Die Menge der Fassung, die er trinkt* (A1694): HQ geht vor NQ, und beide geben verschieden viel, ein Super-Ether 1.800 gegen 1.400 MP, ein
  Max-Ether 1.500 gegen 1.200 (xivapi v2, 31.12.2026), ein Heiltrank ebenso. „Fehlt so viel, wie er gibt“ liest die Menge der Fassung, die
  im Beutel liegt; mit der Menge der HQ-Fassung wartete ein NQ-Trank länger, als er muss.
- *Eine Wiederverwendung für alle Arzneien* (Spielblätter, xivapi 03.11.2026: `ItemAction.Action.CooldownGroup` 59 bei
  Tinkturen, Super- und Hyper-Potion, Super-Ether, Elixier und Phönixfeder; `Item.Cooldowns`: Tinktur 300 s, Super- und
  Hyper-Potion je 75 s, Super-Ether 300 s, Elixier 300 s, Phönixfeder 360 s, die Werte der NQ; Zuordnung an Item 44165,
  23167, 38956, 23168, 4559, 4570 bestätigt, xivapi v2, 18.12.2026). HQ kehrt rund 10 % früher zurück: Tinktur und Äther
  nach 4 min 30 s (Eorzea-Datenbank, 16.12.2026), Hyper-Potion und Ultratrank nach 1 min 7 s (consolegameswiki,
  Gemeinschaftsquelle, 16.12.2026). Die Arznei, die zuerst geht, sperrt die anderen für ihre eigene Zeit: eine Tinktur
  Heiltrank und Äther für 300 s (HQ 270 s), ein Heiltrank die Tinktur für 75 s (HQ 67 s). Ab Werk trinkt RSR Heil- und
  Manatränke nie („Use HP potions", „Use MP potions", ab Werk aus; Schwelle darunter je 50 %) und Tinkturen nur in
  schwierigen Kämpfen. Die drei Einstellungstexte nennen die gemeinsame Wiederverwendung. Ein Tank, der in einem Dungeon
  mit „überall" eine Tinktur trinkt, hat bis zu fünf Minuten keinen Heiltrank.
- *Wann ein Heiltrank geht, nach Upstream 78b43e656 (A894):* Die Arznei-Einstellungen stehen in einer eigenen Gruppe
  („Auto > Item Usage"). Upstream ergänzt eigene Bedingungen des Tranks. Er geht nur im Kampf, außer „Use HP potions
  out of combat" ist an; ab Werk aus: Außerhalb des Kampfs kehren die LP von selbst zurück. „Stop using HP potions when
  enemies will die within" ist ab Werk 0, also aus. „Only when no healer is present
  or alive" ist ab Werk aus: Die Sicherheit der Gruppe geht vor, und ein lebender Heiler heißt nicht, dass er rechtzeitig
  heilt. In PvP entscheidet das Spiel, ob es den Trank zulässt (Konzept 25, „PvP: Einschränkungen“). Kein Trank geht, solange in AAC Heavyweight M3 (Savage) ein Gegner Charybdistopia wirkt
  (Aktion 46117, 5 s, xivapi v2, 16.12.2026): Der Zauber setzt die LP der Gruppe auf 1 (BossModReborn e124067, Modul
  M11S, „Drop to 1hp“, Werkzeugquelle), ein Trank davor wäre verloren; für Äther gilt „Use MP potions out
  of combat". Die Wahl selbst bleibt die des Forks:
  - die meiste Heilung, bei Gleichstand die niedrigere Stufe;
  - der Notfall vor einem Tankbuster;
  - Feder und Tinktur zuerst;
  - die Regenerationstränke der Sonderinhalte, von denen Upstream nur einen Teil kennt und jeden an seinen Inhalt
    bindet, den das Spiel selbst prüft.

  Upstream entfernt das Setzen von `ShouldEndSpecial` um den Trank; das gehörte zum Heilbefehl, und der Trank ist keine
  seiner Aktionen (A530).
- *Schalter je Gegenstand* (A635): Heil- und Manatränke und die Phönixfeder schaltet die Aktionsliste für alle Jobs
  zugleich, und ab Werk ist keiner aus; ausschalten nimmt den Gegenstand für jeden Job heraus. Wann sie gehen, sagt die
  eine Einstellung („Use HP potions", „Use MP potions", „Use Phoenix Down (Experimental)"). Die Aktionsliste sagt es unter dem Schalter
  („This switch holds for every job"), damit niemand ihn für den Job allein umlegt; die Spurzeile „critical class"
  nennt einen ausgeschalteten Trank „switched off in the action list (for every job)".
  - *Anlass:* Als Beastmaster allein in Sägerschrei fiel er am 06.11.2026 bis 18:12:45 auf 34 % LP; RSR
    meldete „critical class" und für jeden Trank „Schalter aus", bei eingeschaltetem „Use HP potions" (seine Angabe,
    05.11.2026; die Spur prüft die Einstellung vor dem Schalter). Am 04.11.2026 fiel er dort in 75 s von 93 auf 6 % LP,
    RSR trank nie, seinen Ultratrank drückte er bei 6 % selbst und starb (A530, A531). *Im Kampf:* Unter seiner Schwelle
    trinkt jeder Job, auch einer, auf dem er nie einen Trank eingeschaltet hat; ebenso Äther und Feder, wo ihre
    Einstellung an ist.
  - *Ursache:* Upstream führte den Schalter je Job (`[JobConfig]`) und ab Werk aus (`ItemConfig.IsEnabled`, Commit
    3e9b5b164, 31.01.2024). Ein Trank ist für jeden Job derselbe Gegenstand, seine Einstellung gilt für alle Jobs; so
    blieb sie auf jedem Job ohne Wirkung, auf dem der Trank nicht von Hand eingeschaltet war – bei ihm mit allen
    Kampfjobs auf den meisten. Der Lesezugriff legte die Voreinstellung „aus" selbst an und speicherte sie; von einer
    bewussten Wahl ist sie nicht zu unterscheiden.
  - *Optionen:* A nichts – er schaltet je Job und je Trank ein; B ab Werk an, weiter je Job, gespeichertes „aus"
    einmalig auf „an"; C ein Schalter für alle Jobs als Ausschluss, ab Werk nichts ausgeschlossen; D kein Schalter für
    diese drei, nur die Einstellung; E an, wenn er auf irgendeinem Job an ist.
  - *Abwägung im Kampf:* A lässt jeden selten gespielten Job ohne Trank (zwei Tode in Sägerschrei) und jeden neuen
    Trank eines Patches aus, bis er ihn findet. B wirkt für ihn wie C, verliert aber dieselben gespeicherten Stellungen
    und lässt Aussparen nur Job für Job zu – einen teuren Trank auf allen 21 Kampfjobs einzeln. D nimmt das Aussparen
    ganz (Preis, Vorrat, ein Trank für einen Sonderinhalt), und der Schalter in der Liste wäre tot, gegen seinen Text.
    E heilt den Fehler nur, wo irgendwo schon einmal eingeschaltet wurde. C: Stärke – jeder Job trinkt unter der
    Schwelle, ein neuer Trank geht ohne Handgriff; Schwäche – eine Wahl je Job geht einmal verloren und ist danach
    nicht mehr möglich; Chance – die Regel steht einmal für alle Jobs; Bedrohung – eine Änderung Upstreams an
    `BaseItem.IsEnabled` trifft auf die Abzweigung (eine Eigenschaft, kleiner Konflikt). *Ergebnis:* C.
  - *Folgen zweiter Ordnung:* Wo ein Trank ohne C nie ginge, sperrt er die Tinktur 75 s („Eine Wiederverwendung für
    alle Arzneien“); in einem High-End-Inhalt kostet ein Trank unter der Schwelle so ein Tinkturfenster – seine
    Regel, Sicherheit zuerst; wer es anders will, hat „Hold HP and MP potions for the tincture". Die Feder geht nur mit
    „Use Phoenix Down (Experimental)" (ab Werk aus) und den Prüfungen der Feder (Wirkzeit, Wiederbelebung durch andere).
  - *Gegenthese 1 (kein Defekt, er wollte sie aus):* Widerlegt – „ich habe tränke aktiviert", und seine Frage, ob die
    Tränke beim Beastmaster überhaupt verankert sind (06.11.2026).
  - *Gegenthese 2 (seine Wahl je Job):* Wer einen Trank nur für einen Job aussparte, verliert das. Bleibt als Preis; der
    Grund zum Aussparen – Preis, Vorrat – hängt am Gegenstand, nicht am Job.
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Am 06.11.2026 hätte C den Tod nicht verhindert: Er trank um
    18:12:33 selbst einen Ultratrank (HQ, +696 LP bei 50 %), danach war rund 67 s keiner frei (HQ-Wiederverwendung); gestorben ist er am
    Schadensstrom ohne heilenden Begleiter (seither hält ihn B2, Konzept 01, A636). Am
    04.11.2026 hätte RSR unter seiner Schwelle getrunken (sie steht nicht im Upload; ab Werk 50 %, seine Spuren zeigen
    Tränke bei höchstens 40 %, A531); der Fehl-LP-Wächter hält dort nicht (bei 2.785 LP heilt der Ultratrank HQ 696,
    bei 40 % fehlen 1.671). Für den gemeldeten Fehler – als Beastmaster nie ein Trank – widerlegt.
  - *Universell:* Stufe „alle Jobs"; keine Sonderregel je Rolle oder Job. Die Tinkturen folgen derselben Regel
    („Schalter der Tinkturen“).
- *Schalter der Tinkturen* (A645): Auch jede Tinktur schaltet die Aktionsliste für alle Jobs zugleich, ab Werk ist
  keine aus; ob ein Job Tinkturen trinkt und wo, sagt „Tincture usage" je Job (nie, in schwierigen Kämpfen, überall). Unter dem
  Schalter steht derselbe Hinweis wie bei den Tränken. Gespeicherte Stellungen je Job liest RSR für Tinkturen nicht.
  - *Anlass:* Upstream führte den Schalter je Job und ab Werk aus (3e9b5b164, 31.01.2024; davor eine Liste
    ausgeschlossener Gegenstände für alle Jobs, ab Werk leer – der Umbau machte aus „nicht ausgeschlossen"
    stillschweigend „nicht eingeschaltet", während Aktionen ab Werk an blieben). Auf jedem Job, auf dem die Tinktur
    nicht von Hand eingeschaltet war, kam sie nie, gegen den Text von „Tincture usage"
    („the tincture goes in each burst window where it is ready and in your inventory") und gegen seine Vorgabe, sie in
    jeder Burstphase zu trinken, in der sie nutzbar und vorhanden ist (A500). In einem Savage-Kampf von acht bis zehn
    Minuten fehlten so beide Tinkturen eines Jobs; in der laufenden Unreal-Prüfung, die er spielt (Shinryu, A515),
    ebenso. *Im Kampf:* Jeder Kampfjob trinkt sie, wo „Tincture usage" es erlaubt – ab Werk in schwierigen Kämpfen –,
    sobald seine Rotation im Burst `UseBurstMedicine` ruft und eine seines Hauptwerts im Inventar liegt; ob jede
    Rotation in jeder Burstphase ruft, ist unbelegt („Im Kampf trinken“).
  - *Optionen:* A nichts; B ab Werk an, weiter je Job, gespeichertes „aus" einmalig auf „an"; C Ausschluss für alle
    Jobs wie bei den Tränken, ab Werk leer; D kein Schalter, nur „Tincture usage"; E an, wenn auf irgendeinem Job an;
    F Ausschluss je Job, ab Werk leer.
  - *Abwägung im Kampf:* A lässt jeden Job ohne Tinktur, auf dem er sie nicht gefunden und eingeschaltet hat, und jeden
    neuen Grad eines Patches, bis er ihn einschaltet. E heilt nur, wo irgendwo schon eingeschaltet ist. D nimmt das
    Aussparen eines Grades (ein alter mit kleinem Nutzen, ein teurer), der Schalter wäre tot gegen seinen Text. B und F
    behalten eine Wahl je Job und Grad. Ob ein Job Tinkturen trinkt, beantwortet aber schon „Tincture usage" je Job
    (nie); welcher Grad, hängt an Preis, Vorrat und Stärke – am Gegenstand, der für jeden Job desselben Hauptwerts derselbe
    ist. Einen Grund im Kampf, einen Grad auf einem Job zu trinken und auf einem anderen desselben Hauptwerts nicht, gibt es
    nicht; B verlangt dafür das Aussparen auf jedem Job einzeln (bis zu acht beim Hauptwert Stärke), F eine zweite Liste je
    Job neben „Tincture usage". C: Stärke – jeder Job trinkt, wo seine Einstellung es erlaubt, ein neuer Grad ohne Handgriff (der neueste im
    Inventar zuerst, `Medicines` absteigend nach Zeile); Schwäche – eine Wahl je Job geht einmal verloren, je Job bleibt
    „nie"; Chance – eine Regel für Tränke und Tinkturen; Bedrohung – dieselbe Abzweigung an `BaseItem.IsEnabled` wie bei
    den Tränken. *Ergebnis:* C.
  - *Folgen zweiter Ordnung:* Jede Tinktur sperrt Heiltrank und Äther 300 s („Eine Wiederverwendung für alle Arzneien“);
    in schwierigen Kämpfen auf jedem Job fünf Minuten nach jeder Tinktur (HQ viereinhalb), nach einer Tinktur des Pulls
    also bis zur fünften Minute, nach einer bei 2:00 bis zur siebten. Das ist seine Abwägung (A500, „Tincture usage"
    nennt die Sperre), die Gegenrichtung ist verworfen („Vorrang: Tränke warten auf die Tinktur“). Liegt nur ein alter
    Grad im Inventar, geht dieser, mit kleinerem Zugewinn und derselben Sperre (die Spielblätter deckeln den Bonus je
    Grad: Grade 6 Tincture of Strength höchstens +189, Grade 2 Gemdraught of Intelligence +392, beide HQ, `ItemFood` 557
    und 665, xivapi 07.11.2026); wer das nicht will, schließt ihn in der Aktionsliste für alle Jobs aus.
    „Hold HP and MP potions for the tincture" (ab Werk aus) hält auf jedem Job, auf dem eine Tinktur käme – wie sein
    Text sagt. Fremde Rotationen, die `UseBurstMedicine` rufen, trinken ebenso unter „Tincture usage".
  - *Gegenthese 1 (kein Defekt, er wollte sie je Job aus):* Seine gespeicherten Stellungen sind nicht messbar (kein
    Upload enthält die Konfiguration), und ein gespeichertes „aus" ist von der Voreinstellung nicht zu unterscheiden, weil
    der Lesezugriff sie selbst anlegte. Der Text von „Tincture usage" bindet und nennt keinen zweiten Schalter; seine
    Vorgabe A500 ebenso. Widerlegt; wer auf einem Job keine Tinktur will, stellt dort „nie" ein.
  - *Gegenthese 2 (F ist richtig, die Wahl gehört je Job):* Ohne Grund im Kampf („Abwägung im Kampf“) und mit einer zweiten Liste je Job
    neben „Tincture usage" – zwei Stellen für dieselbe Frage. Widerlegt.
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Wo er die Tinktur schon eingeschaltet hat, ändert sich
    nichts; ebenso ohne Tinktur im Inventar, außerhalb schwieriger Kämpfe (ab Werk) und mit „nie". Ändern muss sich etwas genau
    auf den übrigen Jobs in schwierigen Kämpfen, etwa in der Unreal-Prüfung: Dort ruft die Rotation die Tinktur im Burst,
    und nur der Schalter hielt sie (`BaseItem.CanUse`). Für den Defekt widerlegt.
- *Die Schwelle nach der Vorhersage, wo kein Heiler lebt* (A641). „Use HP potions below this HP" liest deine LP jetzt – und lebt kein Heiler in der Gruppe
  (`DataCenter.AnyLivingHealer`), zusätzlich, ob du nach dem Verlauf deiner LP vor dem nächsten Webfenster stirbst (`GetForecastPlayerHealthRatio`, einen GCD voraus,
  null oder darunter; A1732). Trifft eines zu, geht der Trank; der Wächter gegen Überheilung
  (fehlende LP mindestens so viel, wie der Trank heilt) bleibt. Dieselbe Lesart gilt für den Heilgegenstand des Bretts (Konzept 21, K8) und die
  Regenerationstränke („Regenerationstränke der Sonderinhalte“); es ist dieselbe Bedingung, unter der ein Trank trotz „Hold HP and MP potions for the tincture“ geht.
  - *Im Kampf:* Allein mit 55 % LP gegen einen Wurm, der 60 % je GCD nimmt: Die Schwelle (50 %) ist nicht erreicht, und beim nächsten Webfenster wäre es zu spät. Der Trank geht jetzt.
  - *Warum nicht schon, wenn die Vorhersage unter die Schwelle fällt:* Sie sagt den Fall zu oft. Gemessen (27 Mitschnitte bis 22.12.2026, ohne Heiler in der Nähe,
    vereinfachte Vorhersage aus den letzten 10 s) traten von 25 vorhergesagten Unterschreitungen von 50 % sechs binnen 2,5 s ein, zehn binnen 10 s; in
    15 Fällen ginge der Trank also ohne Bedarf und sperrte jeden weiteren und die Tinktur für 75 s. Wo die Vorhersage stimmt, bringt der Trank einen GCD früher nichts: Er heilt
    gleich viel. Nur der Tod zwischen zwei Webfenstern macht den Unterschied, und genau danach fragt die Regel.
  - *Warum einen GCD voraus:* Ein Trank geht im Webfenster; verpasst er dieses, kommt das nächste erst einen GCD später.
  - *Mit lebendem Heiler* gilt die Vorhersage nicht: Dessen nächste große Heilung steht in keinem Verlauf (die vorhergesagte Unterschreitung trat in 6 % der Fälle ein).
  - *Text der Schwelle:* Über ihr trinkt RSR sonst nur gegen einen Tankbuster (Konzept 08, „HP-Trank im Notfall“, A284). Die kritische Klasse allein öffnet
    keinen Trank: Liegt deine Schwelle unter ihrer Linie, tränke RSR sonst über deiner Schwelle ohne Todesgefahr.
  - *Optionen:* (0) Nullvariante: nur die LP jetzt – ein Absturz über mehr als die LP über der Schwelle tötet mit bereitem Trank. (A) Die Vorhersage gegen die
    Schwelle: 60 % der Tränke ohne Bedarf. (B) Auch mit Heiler. (C) Die kritische Klasse öffnet den Trank. (D) Gewählt: die Vorhersage gegen null.
  - *Preis:* Ein falsch vorhergesagter Tod kostet einen Trank und 75 s Sperre; er setzt einen gemessenen Verlust von mehr als der ganzen verbliebenen Gesundheit je GCD voraus und
    ist damit selten [Schätzung].
  - *Gegenthese 1 (kein Defekt):* Unter der Schwelle trank RSR schon. Für jeden Verlust, der kleiner ist als die Schwelle je GCD, hält sie; dort ändert die Regel nichts. *Gegenthese 2 –
    ein einzelner großer Treffer steht in keinem Verlauf:* Richtig; ihn fängt ein angekündigter Treffer auf den Spieler (Notfallzweig, Konzept 08), kein Verlauf. *Gegenthese 3
    (ausgeliefert, und nichts ändert sich):* Mit „Heal ahead of incoming damage" aus oder ohne gemessenen Fall gilt die Schwelle auf die LP jetzt.
  - *Universell:* Stufe „alle Jobs“; die Bedingung ist kein lebender Heiler, kein Job.
- *Vorrang: Tränke warten auf die Tinktur* (Einstellung je Job „Hold HP and MP potions for the tincture", ab Werk aus;
  A502). Schaden gegen Heilung und Mana entscheidet jeder Spieler selbst (sein Hinweis und seine Präzisierung,
  03.11.2026: „die Entscheidung Sicherheit vor Schaden ist meine. andere Spieler können anders entscheiden").
  - *Aus (seine Regel):* Es geht die Arznei, deren Auslöser zuerst greift – im Burst die Tinktur, unter der Schwelle der
    Trank, auch wenn die Tinktur dann ihren Burst verpasst.
  - *An:* Ein Trank wartet, wenn seine Wiederverwendung über den Beginn des Bursts reichte, in dem die Tinktur käme (A1453). Sie
    käme, wenn die Rotation in diesem Kampf schon eine verlangt hat (`UseBurstMedicine` im Kampf gerufen), „Tincture usage“
    sie hier erlaubt (`CustomRotation.TinctureAllowedHere`) und eine vom Typ des Jobs eingeschaltet und im Inventar ist. Sind
    Trank und Tinktur frei, geht die Tinktur im laufenden Burst sofort, sonst im nächsten; dessen Beginn sagt die Burst-Uhr
    (`BurstClock`), im Lernen eines Kampfs vor dem ersten Takt der gemessene zweite Burst dieses Gebiets.
  - *Kein bekannter Burst:* Ein Heiltrank geht (75 s Wiederverwendung, meist vor dem nächsten Burst zurück), ein Äther
    wartet (300 s, länger als jeder Burstzyklus). Wer einen Kampf lernt und nie den zweiten Burst erreicht, hat also seine
    Heiltränke, und die Tinktur käme dort ohnehin nicht. Unbekannt ist auch der erste Burst, sobald er länger ausbleibt, als eine
    Tinktur wirkt (30 s, aus dem Gegenstand): Er kommt dann nicht mehr mit dem Kampfbeginn.
  - *Burst ausgeschaltet* (A1546): Läuft kein Burst mehr, wartet nichts, weder Heiltrank noch Äther – die eigenen Verstärker, an denen fast
    jede Rotation ihre Tinktur festmacht, kommen nicht. Hielte die Option weiter, hätte ein Spieler ohne Burst den ganzen Kampf über
    keinen Trank für eine Tinktur, die nie käme. *Preis:* Gelehrter und Weiser trinken in den Verstärkern der Gruppe, auch mit
    ausgeschaltetem Burst; nehmen sie vorher einen Trank, kommt ihre Tinktur ein Fenster später.
  - *Trotz der Option geht ein Heiltrank* gegen einen Tankbuster auf den Spieler und, wenn kein Heiler lebt, sobald die
    vorhergesagten LP vor dem nächsten Webfenster null erreichen: Ein Tod kostet mehr Schaden, als die Tinktur bringt, also
    spricht auch die Schadensabwägung für ihn.
  - *Der Trank wartet schon auf die Phönixfeder* (A1554): Dann ist keiner mehr gewählt, und die Option hat nichts zu prüfen. Fragt sie
    trotzdem nach seiner Wiederverwendung, bricht die Wahl der Fähigkeiten ab, und im Kampf gehen nur noch GCDs, bis der Tote steht.
  - *Optionen:* (0) Halten, solange die Tinktur bereit ist: Im Zwei-Minuten-Zyklus kommt der nächste Burst dann meist
    spätestens 60 s später (Tinktur bei 0, frei ab 5:00, Burst 6:00), und jeder Trank schöbe sie hinaus. Falsch wird das, wo
    die bereite Tinktur auf den Burst bei 2:00 wartet („Opener oder später“, „In der Lernphase“): Dann hielte die Option
    bis zu 120 s, obwohl ein Heiltrank in den ersten 45 s nichts kostet, und das gerade im ungeschafften Savage. (A, gebaut)
    Wiederverwendung gegen den erwarteten Burst. (B) Nie im Voraus halten: Die Option verlöre ihren Zweck. *Preis von (A):*
    Kommt der Burst früher als gemessen, verpasst ihn die Tinktur. Die Wiederverwendung rechnet RSR ohne die 10 % der
    hohen Qualität; ein Trank wartet dadurch bis zu 7,5 s länger als nötig. *Falsifikation:* Kein Defekt? Ab Werk ist die
    Option aus; eingeschaltet hält sie in der Lernphase nachweislich am Code. Option falsch? Nur, wenn die Uhr falsch geht;
    ein Burst, der länger als einen GCD ausbleibt, gilt nicht mehr als erwartet. Ausgeliefert, und nichts ändert sich? Ohne
    die Option gewollt.
  - *Nicht gehalten:* Phönixfeder (Wiederbelebung, Konzept 11) und die Regenerationstränke aus Eureka und den Tiefen
    Gewölben („Regenerationstränke der Sonderinhalte“, eigene Abklinggruppe 60, Spielblätter 03.11. und 06.11.2026; sie sperren die Tinktur nicht).
  - *Verworfen: die Gegenrichtung* – die Tinktur zurückhalten, weil ein Trank nötig werden könnte: Sie nähme eine Gefahr
    ohne Messung an. Wer keine Tinktur will, stellt „Tincture usage" auf „nie".
- *Regenerationstränke der Sonderinhalte* (A613): Sustaining Potion (Palast der Toten), Empyrean Potion (Himmelssäule),
  Orthos Potion (Eureka Orthos), Pilgrim's Potion (Pilgers Pfad) und Eurekan Potion (Eureka) – genau die Gegenstände mit
  der Aktion 8667 in Abklinggruppe 60 (Spielblätter, xivapi 06.11.2026). Sie legen Rehabilitation (Regeneration, 30 s,
  beim Eurekan Potion 40 s) und sind nur in ihrem Inhalt nutzbar. Außerhalb lehnt das Spiel sie mit einem Ortsgrund ab,
  und den liest RSR („Was das Spiel hier ablehnt", A683).
  - *Was gilt:* Ein solcher Trank ist eine eigene Entscheidung neben dem gewöhnlichen, keine Wahl zwischen beiden – er
    teilt dessen Wiederverwendung nicht. Er geht unter derselben Schwelle („Use HP potions below this HP"), solange keine
    Rehabilitation auf dir liegt (erkannt am englischen Statusnamen, gleich welche Zeile des Blatts – elf, xivapi 06.11.2026); unter derselben
    Schwelle geht ein gewöhnlicher zuerst, der Regenerationstrank im nächsten Fenster. Gegen einen Tankbuster zählt er
    nicht: Eine Regeneration fängt keinen Treffer ab.
  - *Im Kampf:* Allein in der Himmelssäule bei 45 % LP trinkt RSR den Empyrean Potion. In Pilgers Pfad bei 45 % mit
    einem Ultratrank im Inventar trinkt es erst den Ultratrank; liegen die LP im nächsten Fenster weiter unter der
    Schwelle, dann den Pilgrim's Potion. Meist liegen sie darüber: Der Ultratrank heilt 20 % (HQ 25 %, höchstens 31.600
    und 39.500 LP, Item 47701, xivapi v2, 16.12.2026), aus 45 % also auf 65 bis 70 %.
  - *Begründung:* Der Vergleich nach geheilter Menge (`HpPotionItem.MaxHp`) liest Prozent und Obergrenze aus den
    ItemAction-Daten; bei diesen Tränken stehen dort andere Werte (Pilgrim's Potion 11854, 0), die Menge ergäbe 0, und
    jeder gewöhnliche Trank gewönne. Eine eigene Entscheidung braucht weder diesen Vergleich noch eine Liste der Gebiete:
    Wo der Trank nicht geht, lehnt das Spiel ihn ab.
  - *Verworfen:* (a) Die Menge aus dem Regenerationsstatus schätzen und weiter vergleichen: Eine Regeneration gegen einen
    Sofortheiltrank zu wiegen ist keine Wahl, wenn beide zugleich gehen. (b) Eine eigene, höhere Schwelle wie BossMod
    (60 %, Tanks 40 %): eine Zahl ohne Herleitung; die Schwelle stellt der Spieler.
  - *Gegenthese 1 – Die Regeneration kommt zu spät:* Sie verteilt die Heilung über 30 s. Gegen einen Absturz hilft der
    gewöhnliche Trank, der zuerst geht; die Regeneration trägt die Zeit danach.
  - *Gegenthese 2 (ausgeliefert, und nichts ändert sich):* „Use HP potions" ist ab Werk aus; ab Werk ändert sich deshalb
    nichts. Bei ihm ist es an (seine Angabe, 05.11.2026), und der Schalter des Tranks gilt für alle Jobs und ist ab Werk
    an (A635): Mit eingeschaltetem „Use HP potions“ trinkt jeder Job den Regenerationstrank. Für den Defekt widerlegt.

### Anforderungen und tragende Annahmen (Arzneien)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Tinktur nur in schwierigen Kämpfen, dort in jeder Burstphase (03.11.2026) | Ab Werk keine Tinktur außerhalb eines schwierigen Kampfs (`IsHardForNow`); dort eine in jedem Burst, in dem sie bereit und vorhanden ist | „Tinktur nur in schwierigen Kämpfen, dort in jeder Burstphase, in der sie nutzbar und vorhanden ist“ | A500, A501, A645, A1455 | `DefenseTrace.log` „tincture held“; ACT: Tinktur des Spielers je Burst |
| Trinkzeitpunkt nach Schaden, Generalisierung vor Spezialisierung (14.11.2026) | Bei gleicher Zahl der Tränke trinkt ein Job mit stärkerem 2-Minuten-Burst dort, sonst im Opener | „Opener oder später, alle Jobs“ | A780, A781; FFLogs, 14.11.2026 | Mitschnitt eines High-End-Kampfs: Zeile 21 der Tinktur je Job im Opener oder im 2-Minuten-Burst gegen das Ergebnis unter „Opener oder später, alle Jobs“ |
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | Unter der Schwelle trinkt jeder Job; ohne lebenden Heiler auch darüber, wenn er vor dem nächsten Webfenster stürbe | „Schalter je Gegenstand“; „Die Schwelle nach der Vorhersage, wo kein Heiler lebt“ | A635, A641 | `DefenseTrace.log` „critical class“ |
| Die Abwägung Sicherheit gegen Schaden ist seine, andere entscheiden anders (03.11.2026) | „Hold HP and MP potions for the tincture“ ist ab Werk aus und hält eingeschaltet nur, solange die Tinktur käme | „Vorrang: Tränke warten auf die Tinktur“ | A502 | Mitschnitt mit der Option an: Zeile 21 eines Heil- oder Manatranks nur nach der Tinktur des Zyklus oder vor einem Tankbuster auf den Spieler (Zeile 20 des Wirkers) |
| keine eigene; Upstream f1ef35ea1, verallgemeinert | Außerhalb des Kampfes ohne Countdown keine Tinktur | „Burst-Arznei nur im Kampf oder im Countdown“ | A433 | ACT: keine Zeile 21 einer Tinktur des Spielers außerhalb des Kampfes (Zeile 260), solange kein Countdown läuft (Zeile 268, nicht durch Zeile 269 abgebrochen) |

**Tragende Annahmen**
- Jede Rotation ruft `UseBurstMedicine` in jedem eigenen Burst: am Code erhoben („Im Kampf trinken“). Prüft im Spiel:
  Tinktur je Burst im Mitschnitt eines langen High-End-Kampfs; nicht beobachtet.
- Der nächste Sieg ist nicht kürzer als der kürzeste dieser Sitzung, um ihre Streuung gekürzt. Prüft: Längen
  aufeinanderfolgender Siege im Mitschnitt. In den Mitschnitten bis 22.12.2026 liegt in keinem High-End-Inhalt ein dritter
  Sieg am selben Tag; die Paare lagen höchstens 13 % auseinander (Shinryu, Unreal: 680 und 770 s, 639 und 645 s, 659 und
  653 s, 632 und 621 s).
- Die Gesundheitshistorie sagt den eigenen Tod einen GCD voraus. Als Vorhersage einer Schwelle trägt sie nicht: Von 28 vorhergesagten Unterschreitungen von
  60 % traten 11 binnen 2,5 s ein, bei 50 % 6 von 25 (27 Mitschnitte bis 22.12.2026, vor allem Crucible); für den Fall unter null ist kein Fall gemessen.
  Prüft: `DefenseTrace.log`, jeder Trank mit dem Zweig, der ihn freigab, und den LP danach.

## Der Burst des Jobs als Uhr

Der Burst eines Jobs ist der Takt, dem Tinktur und Verstärker folgen. Dieser Abschnitt trägt die Uhr für alle Jobs und
die Verstärker, die ihr folgen, und den Zeitpunkt der Phantom-Angriffe; die Tinktur liest sie unter
„Arzneien: Tinktur, Heiltrank, Äther“.

**Die Uhr** (`BurstClock`, alle Jobs; A885): Die Rotationen der Jobs rufen im eigenen Burst nach der Tinktur
(`UseBurstMedicine`; welche wann, steht unter „Im Kampf trinken“). Diese Rufe sind das jobunabhängige Signal,
das die Tinktur schon liest (A780). Ein Burst beginnt für einen Verstärker der Dauer d, wenn ein Ruf nach einer Lücke
länger als d kommt: Was d lang wirkt, deckt die Rufe davor nicht mehr. Der Takt ist der Median der Abstände zwischen
zwei Burstbeginnen im selben Kampf, je Job über die Sitzung. Die Tinktur liest dieselbe Uhr mit ihrer eigenen Dauer,
statt die Rufe ein zweites Mal zu zählen.

**Ein Verstärker, der ihm folgt: Phantom Aim** (A885; Anlass Daedalus dd3690d, v0.1.125, 17.11.2026,
„Phantom Aim waits for your burst“ – Werkzeugquelle, am Spiel geprüft):
- *Mechanik* (Action 41599, deutsch „Phantom-Zielen“, xivapi v2, 18.11. und 18.12.2026): Phantom Aim des Phantom-Jägers
  (Phantom Ranger, `MKDSupportJob` 4) hebt die kritische Trefferrate und die Direkttrefferrate um 50 % und lässt jeden
  Angriff treffen, 30 s, Wiederverwendung 120 s; Heilungen nicht. Nach der Schadensformel der Community etwa ein Drittel
  bis zwei Fünftel mehr Schaden für 30 s *[Schätzung, aus 25 % Grund-Krit, 1,6-fachem Krit und 30 %
  Grund-Direkttreffer]*. Der Gewinn ist ein Anteil des Schadens im Fenster; er ist im Burst des Jobs am größten. Ohne
  die Regel drückt RSR ihn, sobald er bereit ist (`PhantomDefault`, im Kampf).
- *Wann es auseinanderläuft:* Burst und Aim haben in der Regel denselben Takt (120 s) und beginnen beide am Pull. Ist
  Aim aus dem vorigen Kampf noch im Recast – in Kreszentia folgen FATEs und Gefechte dicht aufeinander –, wird er mitten
  im Kampf bereit, der Burst zum Pull oder später. Dann liegen alle weiteren Aims ebenso weit neben dem Burst, bis der
  Kampf endet; ein Halten richtet sie einmal aus, und jeder folgende liegt wieder darauf.
- *Regel* (Option „Hold Phantom Aim for your burst while that costs no use in the fight", ab Werk an): Bereit, nicht im
  Burst (kein Ruf seit einem GCD), mit gemessenem Takt und einem Burstbeginn in diesem Kampf wartet Aim auf den
  erwarteten nächsten Burst w s später, wenn das im Kampf keinen Einsatz kostet: Die Zählung ist die allgemeine (`HoldCostsUse`, „Eine Abklingzeit wartet auf einen Buff
nur, wo das keinen Einsatz kostet“): Bei R s bis zum Fall des Gegners und Wiederverwendung r bringt Drücken jetzt
⌊R/r⌋ + 1 Einsätze, Warten ⌊(R − w)/r⌋ + 1. Sind beide gleich, liegt jeder Einsatz im Burst, und es fallen nicht
weniger. Kostet es einen, geht Aim jetzt. R ist die Zeit bis zum Fall des letzten kämpfenden Gegners („Das Ende der Gruppe“), weil der
Kampf so lange weitergeht; ohne Messung wartet Aim, bis die LP sie nach einigen Sekunden hergeben. Im Kampf: In einem FATE, in dem der angegriffene Gegner gleich fällt und ein zweiter noch zwei Minuten steht,
wartet Aim auf den Burst; fällt das ganze Rudel vorher, geht Aim. *Die Wirkdauer
  zählt mit* (A1293): Gezählt werden nur Einsätze, die ihre d = 30 s vor dem Fall ausschöpfen – Drücken jetzt
  ⌊(R − d)/r⌋ + 1, Warten ⌊(R − w − d)/r⌋ + 1, unter null keiner –, und bleibt nach dem Warten keiner, geht Aim jetzt.
  Ohne das fiele bei R = 300 s und w = 60 s der dritte gehaltene Aim auf den Fall des Ziels: zwei volle Fenster im Burst
  statt drei daneben, was nur lohnte, wenn ein Burst mehr als das 1,5-Fache eines gewöhnlichen Fensters brächte.
- *Grenze: Raten über 100 %* (Synergieprüfung A888; Wirktexte 16011, 3557, 7436, 118, xivapi v2, 18.11.2026). Im Burst
  der Gruppe heben Devilment (+20 % Krit und Direkttreffer, auch für den Tanzpartner), Battle Litany (+10 % Krit), Chain
  Stratagem (+10 % Krit am Ziel) und Battle Voice (+20 % Direkttreffer) die Raten. Mit Aims +50 % kommen sie über 100 %,
  wenn du Tänzer oder Tanzpartner bist und ein Barde oder Dragoon und Gelehrter mitspielt: bei 25 % Grund-Krit 25 + 20 +
  10 + 10 + 50 = 115 %, bei 30 % Grund-Direkttreffer 30 + 20 + 20 + 50 = 120 %. Ob ein Überschuss bei gewöhnlichen
  Treffern noch wirkt, nennt kein Wirktext (unbelegt); garantierte Treffer wie Inner Release setzen ihn in Schaden um
  (Action 7389). Gekappt bei 100 % hebt Aim den Schaden in dieser Lage um rund 22 % (1,6 × 1,25 gegen 1,39 × 1,175),
  außerhalb des Bursts um rund 41 % (1,45 × 1,2 gegen 1,15 × 1,075) und in einem Burst ohne Kappung um rund 35 %
  *[Schätzung, Schadensformel der Community, mit 25 % Grund-Krit, 30 % Grund-Direkttreffer und 1,6-fachem Krit]*.
  Verloren geht also rund ein Drittel des Zuschlags gegen einen Burst ohne Kappung und fast die Hälfte gegen ein Fenster
  außerhalb des Bursts. Die Schadensbuffs desselben Fensters (Divination 6 %, Radiant Finale bis 6 %, Embolden,
  Brotherhood, Searing Light je 5 %; Action 16552, 25785, 7520, 7396, 25801) heben jeden Treffer. Das Warten lohnt,
  wenn das Burstfenster mehr bringt als ein gewöhnliches, geteilt durch dieses Verhältnis der Zuschläge. Die Schwelle
  steigt mit den eigenen Raten, gemessen ist das Verhältnis der Schadenssummen (30 s ab dem ersten Raidbuff gegen die
  gewöhnlichen 30 s danach, 27 Mitschnitte, nur Spieler mit Devilment, DoT-Ticks ausgenommen, Fenster je Spieler):

  | Auf dem Spieler | Schwelle bei 25 % Krit und 30 % Direkttreffer | höchste Schwelle (35 % und 40 %) | gemessen | Fenster |
  |---|---|---|---|---|
  | Devilment | 1,09 | 1,28 | 1,55 | 398 |
  | dazu Battle Voice | 1,29 | 1,53 | 1,79 | 62 |
  | dazu Battle Litany | 1,21 | 1,58 | 1,62 | 51 |
  | dazu Battle Litany und Chain Stratagem | 1,46 | 2,02 | 1,58 | 22 |
  | alle vier | 1,81 | 2,65 | 1,90 | 6 |

  RSR wartet deshalb auch hier nach derselben Zählung. Schlechter ist das nur mit hohen eigenen Raten in den beiden
  letzten Zeilen, 28 von 5.768 Fenstern: Dort kostet jeder gehaltene Aim höchstens den Schaden von rund 4 s
  *[Schätzung]*. Eine eigene Rechnung über Raten und erwartete Gruppenbuffs ist dafür nicht gebaut; sie brächte über alle
  Kämpfe weniger als ein Zehntausendstel Schaden. Tragende Annahme: Eine Trefferchance über 100 % wirkt bei gewöhnlichen
  Treffern wie 100 %; wirkte der Überschuss, lohnte das Warten noch mehr. Ebenso angenommen: Das Verhältnis gilt in
  Kreszentia wie in den Mitschnitten, die keinen Kampf von dort enthalten. Kommt der Burst nicht binnen
  eines GCD nach seiner Zeit, endet das Warten.
- *Im Kampf:* Gefecht mit 330 s Restzeit, Aim bereit 60 s vor dem nächsten Burst. Ohne Halten: Aim bei 0, 120, 240 s,
  jeweils 60 s neben dem Burst. Mit Halten: bei 60, 180, 300 s, jeder im Burst, ebenfalls drei volle Fenster (das letzte
  endet mit dem Fall bei 330 s). Rudel, das in 20 s fällt: Ein Warten von 60 s kostet den Einsatz, Aim geht sofort.
- *Verworfen:* Daedalus' Liste von sechs Jobs mit je einer Burstaktion (Ikishoten, Inner Release, Kunai's Bane, Raging
  Strikes, Starry Muse, Searing Light) und ein Warten von höchstens 30 s. Die Liste gilt nur für sechs Jobs und muss je
  Patch gepflegt werden; die 30 s kappen gerade die Fälle, in denen ein längeres Warten keinen Einsatz kostet.
  Garantierte Treffer verlieren durch Aim nichts: Inner Release etwa
  „increases damage dealt when under an effect that raises critical hit rate or direct hit rate" (Action 7389).
  Ebenfalls verworfen: Aim unter Upstreams „Save Phantom Attacks for class specific damage bonus?" (`IsBursting`) zu
  stellen. Der Text nennt Angriffe, und `IsBursting` hält bei den meisten Jobs nie
  („Die Uhr für die Phantom-Angriffe der Jobs ohne eigenes Burstfenster“).
- *SWOT:* Stärke: jeder Aim im Burst des eigenen Jobs, ohne Einsatz zu verlieren. Schwäche: Die Kampfzeit ist eine
  Vorhersage; fällt das Ziel früher, geht ein gehaltener Aim höchstens w s zu spät oder gar nicht. Chance: In langen
  Gefechten und im Fork-Turm, wo Gruppen-Buffs im Burst liegen, wächst der Zuschlag. Bedrohung: Eine Rotation, die nie
  nach der Tinktur ruft (fremde Rotationen), lässt die Uhr leer; dann geht Aim, sobald er bereit ist.
- *Falsifikation:* (1) Kein Defekt, weil beide am Pull beginnen? Nur, solange Aim nie aus dem vorigen Kampf nachläuft;
  in Kreszentia tut er das zwischen dicht folgenden Kämpfen. (2) Option falsch, weil der Burst-Zuschlag unbekannt ist?
  Die Regel verlangt keinen: Sie wartet nur, wo die Zahl der Einsätze gleich bleibt; die Grenze der Raten über 100 %
  („Grenze: Raten über 100 %“) kostet höchstens einen Teil des Krit- und Direkttrefferzuschlags, nicht den Einsatz. (3)
  Ausgeliefert, und nichts ändert sich? Ohne Takt (erste Sitzung ohne zwei Bursts in einem Kampf) und am letzten Gegner, der
vor dem Burst fällt – dort ist das richtig. Fällt der letzte Gegner, bevor seine Zeit bis zum Fall gemessen ist,
während Aim wartet, endet das Halten mit dem Kampf: Das Fenster dieses Kampfes fehlt, Aim ist zum nächsten Pull
bereit; ein Einsatz geht nicht verloren, nur der Schaden des Fensters. Die Spur schreibt je Halten
„phantom aim: held for the burst …" mit der Restzeit des Kampfes oder „fight end not measured" und, wenn der Kampf
vor dem Burst endet, „phantom aim: hold ended with the fight …"; die Vorhersagen dazu stehen in
`predictions/2026-11-18.json`.

**Ein Schadensfenster hält keine Phantom-Hilfe zurück** (A1827). Die Phantom-Aktionen schweigen in zwei Lagen, damit sie die
Rotation des Jobs nicht stören: unter einem ihrer wichtigen Status oder in der Nahkampfkombo des Rotmagiers
(`DutyRotation.HasLockoutStatus`, Upstream), und bei der Viper, solange Hunter's Instinct oder Swiftscaled fehlt oder in 5 s endet
(Option „Prioritize Viper buff application and refresh over Phantom GCDs", ab Werk an).
- *Regel:* Beides gilt für Angriff, Beweglichkeit und Nutzen ohne Not. Wiederbelebung, Heilung, Schutz, Reinigung und Unterbrechung warten nur
  unter `DutyRotation.HasSequenceStatus`: Mudra, Ten Chi Jin und Eukrasia. Dort lässt das Spiel nur die Folgeaktion sinnvoll zu
  (Ten Chi Jin: nur Ninjutsu, Wirktext 7403), und die Folge dauert Sekunden. Reawakened (30 s für fünf GCDs), Inner Release (15 s für
  drei), Overheated (10 s für fünf kurze) und das Full Metal Field (30 s für einen) lassen dagegen Platz für einen Hilfs-GCD; eine Fähigkeit
  kostet dort gar nichts.
- *Viper:* Die Verstärker fehlen vor jedem Kampf und nach jeder Pause, und auffrischen kann sie nur ein Treffer. Die
  Option hält deshalb nur die Phantom-GCDs des allgemeinen Zweigs, und nur im Kampf mit einem Gegner in Reichweite.
- *Im Kampf:* Eine Viper als Phantom-Chemiker sieht zwischen zwei Gefechten einen Toten liegen. Sie belebt ihn sofort; mit der
  Sperre stünde sie ohne Verstärker daneben, und weil sie als bereite Wiederbelebende zählt (`PlayerRaisesByDuty`), hielte sie auch
  die Phönixfeder zurück.
- *Gegenthese:* Der Rotmagier verliert mit einem Hilfszauber mitten in der Nahkampfkombo im schlimmsten Fall deren Abschluss. Seine eigene
  Wiederbelebung und Vercure gehen dort auch vor; ein Lebender bringt mehr Schaden als ein Abschluss.
- *Preis:* ein GCD Schaden je Hilfe, den die Heil- oder Schutzregel ohnehin für nötig hält.

**Die Uhr für die Phantom-Angriffe der Jobs ohne eigenes Burstfenster** (A890, A1293). Upstreams Option „Save Phantom
Attacks for class specific damage bonus?" (ab Werk an) hält die schadenden Phantom-Fähigkeiten und -GCDs, solange die
Rotation des Jobs nicht im Burst ist (`IsBursting`). Als Burst gilt dort sehr Verschiedenes: Die Grundfassung in
`CustomRotation` sagt immer ja; Dunkelritter (Darkside), Krieger (Surging Tempest), Samurai (Fugetsu und
Fuka), Tänzer (Standard Finish) und Viper (Hunter's Instinct und Swiftscaled) sagen ja, solange ein Verstärker läuft, den
sie dauernd halten; Paladin, Revolverklinge, Weißmagier und Schwarzmagier sagen ja, bis ihr Verstärker in 15 s
wiederkommt; nur beim Ninja ist es ein kurzes Fenster. Bei allen außer dem Ninja hielte die Option damit nie oder nur die
letzten 15 s, obwohl ihr Text es verspricht.

*Regel.* Ein Burstfenster ist kurz: Steht es länger offen, als eine Tinktur wirkt, ist es keines
(`PhantomDefault.OwnWindowIsShort`). Dann entscheidet die Burst-Uhr, die auch die Tinktur führt: Ein bereiter Angriff
wartet auf den nächsten Burst, wenn er selbst dadurch keinen Einsatz verliert, solange noch ein Gegner steht: dieselbe Zählung wie bei
Phantom Aim (`HoldCostsUse`), ohne gemessene Zeit geht er sofort. Jeder Angriff urteilt für sich. Ein GCD-Angriff wartet nie: Er
belegt einen GCD, und im Burst stehen dort die stärksten des Jobs. Mit 210 bis 600 Potenz (Cannons, Iainuki, Occult Comet,
Bladeblitz) verdrängte er dort mehr, als er außerhalb kostet; nur Zeninage (1.500 Potenz, 120 s) gewänne, rund den Zuschlag des
Bursts auf den Überschuss über den verdrängten GCD, also 100 bis 150 Potenz je Einsatz *[Schätzung]*, gegen das Risiko, dass
das Ziel vorher fällt. Läuft das eigene Fenster kürzer, gehen die Angriffe wie bei
Upstream sofort darin.

*Was wartet und was nicht* (Wirktexte und Wiederverwendung: Aktionsblatt, xivapi v2, 23.12.2026). Warten dürfen nur
reine Treffer: Fuma Shuriken, Lightning Scroll und Flame Scroll (je 60 s). Nicht warten,
auch nicht unter Upstreams Fenster des Ninja, sechs Fähigkeiten, deren Wert mit dem Warten schwindet:
- Drain Touch (40 s, wirkt 6 s): Es hebt Deep Freeze, Hell Wind und Chaos Drive von 300 auf 400 Potenz, Doomsday von 350 auf 500,
  lässt die LP nicht unter 1 fallen, heilt um einen Teil seines Schadens und gibt Deep Freeze die Zeitstarre (Wirktexte 49097 bis 49101,
  xivapi v2, 01.01.2027). Es gehört zu diesen Zaubern, nicht in den Burst („Die Zauber des Phantom-Nekromanten“).
- Lance (30 s): heilt um einen Teil des Schadens und legt, was über die vollen LP hinausgeht, 60 s als Barriere (Wirktext 49079).
  Sie geht bereit sofort: Auf vollen LP bleibt die Barriere, die jeden Einsatz überdauert.
- Occult Libra (5 s, wirkt 120 s): schadet selbst nicht, sie hebt jeden Elementarangriff danach von 150 auf 195 oder von
  300 auf 390 Potenz.
- Mesmerize (90 s, wirkt 100 s): Der Gegner teilt 10 % weniger aus und erleidet 5 % mehr; jede Sekunde ohne kostet beides.
- Pilfer Weapon (30 s, wirkt 60 s): Der Gegner schlägt 10 % schwächer; mit dem Burst hat das nichts zu tun.
- Occult Counter (30 s): Er geht nur unmittelbar nach einer Parade; wer dann wartet, verliert ihn.
Phantom Kick (30 s) gibt für 40 s einen Stapel mit 9 % mehr Schaden, höchstens drei. Er wartet nicht auf die Uhr, denn
nach 40 s ohne Tritt fallen die Stapel; unter dem kurzen Fenster des Ninja bleibt er bei Upstreams Regel, weil dort seine
Position (Sprung an das Ziel) mit dem Burst zusammenfällt.
- *Drei GCDs ohne Schaden* (A1857): Occult Dispel öffnet einen unverwundbaren Gegner oder nimmt ihm eine Verstärkung, Counterstance hebt die Paraderate um 100 % (41597, 60 s),
  Hasty Mirage macht die Gruppe außerhalb des Kampfs schneller. Sie gehen auch, während die Option die Angriffe hält (`UseWhileAttacksWait`); im Burst verdrängten sie gerade dort einen
  GCD des Jobs. *Im Kampf:* Ein Ninja als Phantom-Zeitmagier steht vor dem unverwundbaren Guardian Knight, sein Fenster kommt in 40 s: Er bannt jetzt, und die Gruppe schlägt 40 s früher zu.

*Die Zauber des Phantom-Nekromanten* (`PhantomDefault.Necromancer`, A1745). Deep Freeze, Hell Wind, Chaos Drive (gemeinsam 40 s) und Doomsday (120 s) kosten je 10 % der
LP und belegen den Wirkenden 10 s mit Verhängnis, das nur volle LP lösen; sonst stirbt er.
- *Anforderung:* RSR wirkt keinen Zauber, an dem der Spieler ohne fremdes Zutun sicher stirbt. Ohne sie stürbe ein Nahkämpfer allein an einem FATE bei jedem Einsatz, alle 40 s, für 300 Potenz
  statt eines eigenen GCDs von ähnlicher Stärke.
- *Regel:* Der Zauber geht nur bei vollen LP, ohne stehendes Verhängnis und mit einem lebenden Heiler in der Gruppe, den Spieler eingeschlossen. Stirbt er trotzdem daran, geht
  in diesem Gebiet keiner mehr. Die Heilkette füllt ein Mitglied mit solchem Verhängnis vor jedem anderen Bedarf.
- *Drain Touch dahinter* (Einstellung „How to handle Necromancer spells“, ab Werk „Do not use while Drain Touch is active“): Der Zauber wartet, bis Drain Touch spätestens einen GCD nach ihm bereit
  ist, und Drain Touch fällt gleich dahinter: Es heilt am Verhängnis mit und spart dem Heiler Heilung. Davor brächte es 100 bis 150 Potenz mehr, und die Rettung hinge allein am Heiler. Mit den
  beiden anderen Werten geht es davor, und der Zauber wartet höchstens einen GCD darauf. Kommt kein Zauber in Frage, geht Drain Touch sofort als Angriff.
- *Optionen:* (0) Ungeprüft wirken wie Upstream: der Tod allein. (A) Ganz abschalten wie Daedalus ab Werk (23acafaf, 13.12.2026; Werkzeugquelle, dort „suicide“ ohne Heiler): verliert den Treffer auf ein
  ganzes Rudel, wo ein Heiler da ist. (B) Gewählt. (C) Allein, wenn Drain Touch bereit ist: verworfen, kein Wirktext nennt, wie viel es heilt (unbelegt), und ein Irrtum tötet.
- *Gegenthesen:* Der Heiler ist ein anderer Spieler, sein Verhalten eine Annahme – deshalb fallen volle LP, Drain Touch dahinter und das Aufgeben nach dem ersten Tod zusammen. Volle LP sind im Gefecht
  selten, der Zauber fällt dann seltener – am einzelnen Ziel kostet das nichts, denn er ersetzt einen GCD gleicher Stärke. *Preis:* Doomsday und einer der drei anderen teilen sich
  ein Drain Touch; einer von beiden wartet bis zum nächsten.

*Im Kampf:* Dunkelritter als Phantom-Ninja im Gefecht von 3 min, nächster Burst in 35 s, Ziel fällt in 110 s: Fuma
Shuriken (60 s) ist jetzt bereit, geht mit und ohne Warten zweimal und fällt deshalb in den Burst. Fiele das Ziel in 80 s,
ginge es jetzt zweimal, mit Warten einmal, und fällt sofort.

*Optionen.* (0) Upstream: hält nur beim Ninja wirklich. (A) Ein gemeinsames Urteil über alle bereiten Angriffe: Der eine
mit kurzer Wiederverwendung hebt das Warten der anderen auf. (B) Jeder Angriff urteilt für sich, Jobs mit eigenem Fenster
ausgenommen: Fünf Jobs bleiben ohne Halten, weil ihr Fenster fast immer offen steht. (C) Gebaut: wie (B), und die Länge
des Fensters entscheidet, ob es eines ist. (D) Eine Liste der Jobs mit echtem Fenster: veraltet mit der nächsten
geänderten Rotation. *Bilanz:* Der Gewinn je gehaltenem Angriff ist der Zuschlag des Bursts auf einige hundert Potenz, also
klein; der Preis ist eine Vorhersage, die irren kann – fällt das Ziel früher, geht der Angriff verloren. Größer ist der
Gewinn daraus, dass Libra, Mesmerize, Pilfer Weapon und Occult Counter nicht mehr zurückstehen.

*Falsifikation.* (1) Kein Defekt, weil Upstream die übrigen Jobs bewusst ausließ? Der Text der Option nennt keine
Ausnahme. (2) Option falsch, weil ein Fenster, das zufällig 30 s offen steht, als Dauerzustand gilt? Dann gilt nur die
Uhr, die ohnehin keinen Einsatz verliert. (3) Ausgeliefert, und nichts ändert sich? Ohne gemessenen Takt oder ohne Zeit
bis zum Fall; die Spur schreibt „phantom attacks: held for the burst …“ mit der gehaltenen Aktion.

**Gelernte Elementarschwächen** (A1293). Welche Schwäche ein Gegner in Kreszentia hat, steht für einen Teil fest im Code
(`StatusHelper`, von Hand gepflegt); für die übrigen merkt sich RSR, welche Schwäche Occult Libra an ihm gezeigt hat. Beide
gelten gleich: Die Elementaraktion, deren Schwäche bekannt ist, geht vor der anderen, ohne dass Occult Libra gerade wirkt.
Eine gelernte Schwäche ist so sicher wie eine eingetragene, denn der Status erscheint nur, wo der Gegner sie hat.
Zeigt er später eine andere, gilt diese (Konzept 13, „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“). Ob die
Schwäche ohne sichtbaren Status die höhere Potenz bringt, ist für beide Quellen unbelegt; gilt es nicht, bleibt allein
die Reihenfolge der Elemente, und die kostet nichts. „Occult Crescent - Track elemental weaknesses“ ist deshalb ab Werk an.

**Occult Ether geht an den, dem die MP fehlen** (A1293). Mit „Only use Occult Ether on self“ aus sucht der Phantom-Alchemist unter
den Mitgliedern, deren MP unter der eingestellten Schwelle liegen. Wer zuerst ein Ziel wählt und dann dessen MP prüft,
trifft auf den Tank mit vollen MP, und der leergelaufene Heiler bekommt nichts.

**Phantom-Debuffs, die ein anderer schon hält** (A1293). Silver Sickness (Silver Cannon) und Mesmerized (Mesmerize) wirken
gleich – der Gegner teilt 10 % weniger aus und erleidet 5 % mehr – und sind nach beiden Wirktexten nicht stapelbar.
*Regel:* Beide Aktionen gelten als unnötig, solange einer der beiden Status auf dem Ziel liegt, gleich von wem. Der
Cannoneer nimmt dann Holy Cannon mit derselben Potenz (210, gegen Untote 500), der Tänzer behält Mesmerize, bis der
liegende Debuff ausläuft. *Preis:* Enamored aus Mesmerize (der Gegner teilt 4 s lang 40 % weniger aus) kommt so lange
nicht. RSR setzt Mesmerize nicht auf einen angekündigten Treffer, die 4 s fielen also zufällig; der Preis wiegt weniger
als ein Debuff ohne Lücke.

Blazing Spellblade (200 Potenz, 300 mit Honed Spellblade) legt Blazing Bane auf das Ziel (5 % mehr erlittener Schaden)
und gibt dem Wirkenden den Status Blazing Spellblade (5 % mehr ausgeteilter Schaden), beide 70 s; Holy Spellblade trifft
mit 100 Potenz mehr und teilt die Wiederverwendung von 30 s. *Regel:* Blazing geht, wenn einer der beiden Status fehlt oder
ausläuft, nicht erst, wenn der am Ziel fehlt. *Im Kampf:* Mit zwei Mystic Knights am selben Ziel hielt nur der erste
beide; der zweite wirkte immer Holy und verlor 5 % seines ganzen Schadens. Je 70 s sind das bei 100 Potenz je Sekunde 350
Potenz für 100. Allein ändert sich nichts, weil beide Status zugleich ablaufen.

**Sternenregen vor einer laufenden Phantom-Genesung** (A885). *Mechanik* (Action 41640 und 41643, xivapi v2,
18.11.2026): Sternenregen (Starfall) des Phantom-Sehers (Phantom Oracle) trifft den Wirkenden selbst mit bis zu 90 %
seiner maximalen LP und die Gegner mit 1.000 Potenz; wann RSR ihn setzt, steht unter „Sternenregen nur, wo er dich nicht
umbringt“. Phantom-Genesung (Phantom Rejuvenation) heilt ihn und die Gruppe in 30 Yalm mit 90.000 Potenz, wenn
sie nach 20 s abläuft; RSR setzt sie vor einer angekündigten Fläche (Abwehr der Gruppe). Die Prophezeiung hält 30 s,
ihre Karten wechseln darin (Prophezeien, Action 41636; deutsche Namen xivapi v2, `language=de`, 17.12.2026). *Regel:*
Läuft eine Genesung auf ihm, die später als in einem GCD abläuft, und hält die Sternenregen-Karte länger als sie, wartet
Sternenregen bis zum letzten GCD vor ihrer Heilung. Ohne Unverwundbarkeit steht er nach Sternenregen bei höchstens einem
Zehntel seiner LP, ab 90 % gewirkt bei bis zu 1 %; die Heilung kommt dann binnen eines GCD statt irgendwann. Unter
Unverwundbarkeit, ohne Genesung oder wenn die Karte vorher endet, gilt das Verhalten ohne die Regel. *Verworfen:*
Daedalus drückt die Genesung etwa 12 s vor Predict, damit ihre Heilung einige Sekunden in die Prophezeiung fällt. An
welcher Stelle der 30 s Sternenregen kommt, sagt kein Wirktext; die Heilung träfe ihn nur, wenn er früh kommt, und RSR
nähme der Genesung dafür ihren Platz vor der Fläche. *Gegenthese:* Das Warten kostet Sternenregen, wenn die Karte doch
früher endet. Ausgeschlossen: Gewartet wird nur, solange die Karte die Heilung überdauert. *Ausgeliefert, und nichts
ändert sich?* Wenn nie eine Genesung läuft, sobald die Sternenregen-Karte kommt – dann ändert sich nichts; die Spur
schreibt „starfall: waits for phantom rejuvenation …“. *Herkunft:* Anlass Daedalus 3189316, v0.1.124,
„Rejuvenation is timed for Starfall“ (Werkzeugquelle).

**Sternenregen nur, wo er dich nicht umbringt.** *Mechanik:* Die Prophezeiung zeigt nacheinander vier Karten, jede einmal und einige
Sekunden lang; eine davon wird gespielt. Geht keine, folgt ein Schaden über Zeit mit 50.000 Potenz auf den Seher, 30 s (Action
41636, xivapi v2, 31.12.2026). Das Jüngste Gericht trifft mit 400 Potenz und heilt 40.000, Kosmischer Kollaps trifft mit 500 und friert ein Wirken
4 s ein, Segen heilt 70.000 (41637 bis 41639, englisch Phantom Judgment, Cleansing und Blessing). Sternenregen trifft mit 1.000 und
tötet den Seher, wenn er unter 90 % LP steht (consolegameswiki, „Starfall“, 31.12.2026); den Schaden mindert nur Unverwundbarkeit.
Die des Sehers selbst (41644, Stufe 6, 180 s, 8 s Wirkung) gehört nicht dazu: Sie geht nur auf ein anderes Gruppenmitglied (Spielblatt: eigene Figur nicht wählbar; Wirktext „target
party member's“, xivapi v2, 01.01.2027) und wird unter „Unverwundbarkeit des Sehers“ geregelt.
- *Regel:* Sternenregen geht, wenn der Seher ihn überlebt und danach nicht am nächsten Treffer fällt. Das gilt
  1. unter der eigenen Unverwundbarkeit eines Tanks, oder unter der eines anderen Sehers, wenn sie bis zur nächsten Heilung hält (Fälle 2 und 3 nennen sie): Sie lässt 1 LP übrig, oder
  2. über 90 % LP, wenn eine Phantom-Genesung binnen eines GCD heilt, oder
  3. über 90 % LP, wenn ein lebender Heiler in der Gruppe ist (er selbst eingeschlossen), der ihn binnen zweier GCDs auffüllt.
  In den Fällen 2 und 3 greift ihn bis zu dieser Heilung kein Gegner an, liegt kein Schaden über Zeit auf ihm und ist kein Treffer auf die
  Gruppe angekündigt: Mit höchstens 10 % LP tötet schon ein Autoangriff.
- *Welche Karte:* Die dritte Karte verfällt nur dann für Sternenregen, wenn die Einstellung „Use Starfall“ an ist und einer der drei Fälle
  gilt. Sonst geht spätestens sie, und Sternenregen wird nie zur letzten Karte.
- *Ist er doch die letzte* (Fälle 1 bis 3 gelten nicht mehr, oder er kam als vierte, weil vorher kein GCD frei war): Steht er über 90 % LP, geht er, weil danach ein lebender Seher
  mit wenigen LP bleibt statt des Schadens über Zeit. Darunter verfällt die Karte: Sternenregen tötet sofort und sicher, der Schaden über Zeit
  läuft 30 s und lässt sich gegenheilen. Wie viele LP 50.000 Potenz dort sind, nennt kein Blatt *[unbelegt]*; Segen heilt 70.000,
  die Genesung 90.000 Potenz.
- *Im Kampf:* Der Seher steht bei 100 %, hat Sternenregen als letzte Karte behalten, und ein Flächenangriff trifft ihn auf 60 %. Mit
  „die letzte Karte geht immer“ stirbt er an der eigenen Karte.
- *Bilanz:* Gegen Kosmischen Kollaps bringt Sternenregen 500 Potenz je Gegner mehr, einmal je 60 s. Dafür steht der Seher danach bei 1 bis 10 % LP, und
  jeder unangekündigte Treffer tötet ihn; ein Tod kostet mit Schwäche weit mehr als 500 Potenz. Die drei Fälle behalten den Schaden dort, wo die
  Lücke höchstens zwei GCDs lang und niemand auf ihm ist. *Verworfen:* (0) ihn über 90 % LP immer spielen – der Preis oben; (B) ihn nur
  unter Unverwundbarkeit spielen – sich selbst kann der Seher sie nicht geben, also fast nie; (C) die
  Einstellung ab Werk aus – unnötig, wenn die Regel selbst den sicheren Augenblick wählt.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt am Wirktext und am Wiki. (2) *Option falsch:* wenn die 90 % aus der Schadensmischung doch kleiner
  ausfallen; dann bleibt Schaden liegen, niemand stirbt. (3) *Ausgeliefert, und nichts ändert sich:* ohne Phantom-Seher.
- *„Use Starfall“ aus* (A1700): Liegen noch die laufende Karte und Sternenregen im Stapel, geht die laufende; wer ihn abwählt, spielt nie
  Sternenregen, außer als letzte Karte über 90 % LP oder unter Unverwundbarkeit, um dem Schaden über Zeit zu entgehen.

**Unverwundbarkeit des Sehers** (A1856). *Mechanik:* 8 s lang senken die meisten Angriffe die LP eines anderen Gruppenmitglieds nicht unter 1 (Aktion 41644, Status 4275, xivapi v2,
01.01.2027); Abklingzeit 180 s. *Regel:* Sie geht auf das Mitglied, auf das ein Tankbuster zielt (Einzelabwehr), und im Heilpfad auf eines in der kritischen Klasse (Konzept 07). Wer
schon unter einer steht, gleich von wem, bekommt keine zweite. *Im Kampf:* Der Tank steht bei 20 %, der Boss setzt den Tankbuster an, der Heiler ist gefallen: Der Tank überlebt mit 1 LP
und wird in den 8 s aufgefüllt. *Optionen:* (0) sie für Sternenregen aufheben – sie ginge nie, und Sternenregen wartete auf sie vergeblich; (A) nur vor Tankbustern –
ein Sterbender im Flächenschaden bliebe ohne; (B) gewählt; (C) nur, wenn der Treffer nach der gelernten Größe tötet – den kennt RSR für Inhalte ohne Messung nicht. *Preis:* Ein Tank,
der den Tankbuster ohnehin überlebt, verbraucht 180 s Abklingzeit. *Eine Einstellung dafür gibt es nicht:* „sie für sich selbst nutzen“ erlaubt das Spiel nicht, und abschalten lässt sich die Aktion in der Aktionsliste.

## Einstellungen je Job und je Rotation

- *Jeder Job seine eigene Liste* (A646): Was RSR je Job speichert – die Schalter und Werte der Aktionsliste, die der
  Gegenstände, die Einstellungen der gewählten Rotation –, legt es für einen Job ohne Eintrag als eigene Kopie der
  Voreinstellung an. Eine Änderung auf einem Job gilt nur dort.
  - *Anlass:* Der erzeugte Lesezugriff (`JobConfigGenerator`, `JobChoiceConfigGenerator`; Upstream 40c987beb,
    05.02.2024) legte für einen Job ohne Eintrag nicht eine Kopie, sondern die Voreinstellung selbst ab. Bei Zahlen und
    Schaltern ist das eine Kopie, bei Listen dasselbe Objekt: Jeder Job, der in einer Sitzung zum ersten Mal gelesen
    wurde, teilte eine Liste mit jedem anderen solchen Job, und die Voreinstellung selbst trug danach die Änderungen.
    Drei Speicher sind Listen: die Aktionen (`_rotationActionConfig`), die Gegenstände (`_rotationItemConfig`) und die
    Rotationseinstellungen (`_rotationConfigurations`, je Job und Rotation, nach dem Namen der Eigenschaft). Eine
    Aktion legt ihren Eintrag schon beim Lesen an (`BaseAction.Config`), eine Rotationseinstellung erst, wenn er sie ändert
    (`RotationConfigBase.Value`). Beispiel: Er spielt zum ersten Mal einen Astrologen und schaltet „Use GCDs to heal …"
    (`GCDHeal`, ab Werk an, A433) aus. Wechselt er in derselben Sitzung zu einem Gelehrten ohne Eintrag, steht dessen
    gleichnamige Einstellung ebenfalls aus, ohne dass er sie berührt hat. Ebenso `UseArmsLengthOnPull` unter den vier
    Tanks, `SwiftLogic` unter den vier Heilern, `BurstDefense` bei Barde, Tänzer und Piktomant, und `MultiHitRestrict`,
    das beim Weisen Panhaima und beim Astrologen Macrocosmos auf Serien beschränkt – ein Schlüssel für zwei verschiedene
    Aktionen: Wer es beim Weisen einschaltet, beschränkt in derselben Sitzung auch Macrocosmos eines neuen Astrologen. Dazu
    kommt jede Rollenaktion der Aktionsliste (Swiftcast, Arm's Length, Head Graze …) über alle Jobs ihrer Rolle, die in
    derselben Sitzung neu sind.
    Gespeichert wurde die geteilte Liste für jeden dieser Jobs als eigene Abschrift; nach einem Neustart sind sie getrennt,
    tragen aber die Werte des anderen Jobs. *Im Kampf:* Ein neu gespielter Job und eine neu gewählte Rotation beginnen mit
    der Voreinstellung ihrer Rotation; was er auf einem Job ändert, bleibt dort.
  - *Optionen:* A nichts; B je Job eine Kopie der Voreinstellung (für Referenztypen, außer Zeichenketten); C je Job ein
    neues leeres Objekt (`new()`); D die Felder als Fabrik statt als Instanz.
  - *Abwägung:* A lässt den Fehler in jeder ersten Sitzung eines Jobs oder einer Rotation stehen – bei jedem neuen
    Nutzer, nach jedem Zurücksetzen der Konfiguration, bei jeder neu gewählten Rotation (etwa einer zweiten Rotation
    desselben Jobs mit gleichnamigen Einstellungen). D ändert die Form der Felder in `Configs` und jeden künftigen Merge
    Upstreams daran. B und C trennen die Jobs heute gleich, weil alle drei Voreinstellungen leer sind (`new()` in
    `Configs`). B hielte auch eine Voreinstellung mit Inhalt, kostet aber je Generator eine Fork-Zeile gegen Upstream. C
    baut Upstream selbst (c79f584a5, 26.11.2026): Der Generator legt für einen Typ mit öffentlichem oder internem
    Konstruktor ohne Parameter je Job `new T()` an (`CanInstantiateWithParameterlessCtor`), sonst die Voreinstellung
    selbst – bei Zahlen, Schaltern und Zeichenketten eine Kopie. *Ergebnis:* C, wie Upstream es baut; der Fork hatte B
    gebaut (d41208d33, A646), der Merge von c79f584a5 ersetzte es, und die Hilfsfunktion von B blieb ohne Aufrufer und
    ist entfernt. Gleich gut im Kampf, ohne Merge-Logistik. *Preis:* Bekäme eine der drei Voreinstellungen Inhalt,
    begänne jeder Job ohne ihn, und ein Referenztyp ohne solchen Konstruktor teilte die Voreinstellung wieder; beides
    zeigt erst eine Änderung an `Configs`.
  - *Was bleibt:* Abschriften aus früheren Sitzungen sind von einer eigenen Wahl nicht zu unterscheiden; RSR lässt sie
    stehen.
  - *Gegenthese 1 (kein Defekt, ein neuer Job soll die Werte des letzten übernehmen):* Die Felder heißen „je Job"
    (`[JobConfig]`, `[JobChoiceConfig]`), und die Voreinstellungen einer Rotation unterscheiden sich gewollt (der
    Astrologe heilt ab Werk mit GCDs, der Weise nicht); übernähme ein Job die Werte eines anderen, gälte keine davon.
    Zudem übernimmt er sie nur in der ersten Sitzung, danach nicht mehr. Widerlegt.
  - *Gegenthese 2 (B wäre sicherer):* B hält auch eine Voreinstellung mit Inhalt. Keine der drei hat Inhalt, und eine
    bekäme ihn nur mit einer Änderung an `Configs`, die den Generator ohnehin berührt; bis dahin bringt B im Kampf
    nichts und kostet je Generator eine Merge-Zeile. Widerlegt für heute, mit dem genannten Preis.
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Für jeden Job, den er schon gespielt hat, ändert sich nichts;
    seine Abschriften bleiben. Ändern muss sich etwas bei jedem Job und jeder Rotation ohne Eintrag: Dort liest die
    Rotation ihre eigene Voreinstellung. Für den Defekt widerlegt; für seine heutigen Jobs ist die Wirkung keine,
    das ist der Preis.
- *Jede Rotation ihre eigenen Werte* (A1057). Die Einstellungen einer Rotation liegen je Job unter einem Schlüssel
  (`RotationChoice`, `[JobChoiceConfig]`). Jede Rotation liest und schreibt unter dem Schlüssel, der sie selbst nennt
  (`RotationConfigBase`): unter der Wahl, wenn sie diese Rotation nennt, sonst unter ihrem vollen Typnamen, den auch das
  Fenster beim Wählen schreibt. Wer nie gewählt hat, hat ältere Werte unter dem leeren Schlüssel; sie gehören genau einer
  Rotation je Job und Kampfart, der ersten eingetragenen ohne `[ExtraRotation]`, auch wenn sie gerade nicht läuft
  (`RotationUpdater.OwnsUnchosenValues`, A1459). Sie liest ihn, solange unter ihrem Namen nichts steht; geschrieben wird er
  nicht mehr. Die Wahl bleibt stehen; kommt die gewählte zurück, liest sie
  wieder ihre Werte. Grund: Fallen gewählte und laufende Rotation auseinander, trüge die laufende sonst die Werte der
  gewählten.
  - *Wann sie auseinanderfallen:* `RotationUpdater.UpdateCustomRotation` nimmt die gewählte, wenn sie unter den ladbaren
    Rotationen des Jobs ist, sonst die erste ohne `[ExtraRotation]`. Die gewählte fehlt, wenn ihr Konstruktor scheitert
    (bis zum nächsten Versuch), sie abgeschaltet ist, ihr Rotationstyp für den Job nicht zugelassen ist oder es sie
    nicht mehr gibt. Upstream 7.5.8.22 wendet die gespeicherten Werte beim Wechsel an (`ApplyStoredValue`); ohne eigenen
    Schlüssel griffen sie in diesem Fall auf die Ersatzrotation durch.
  - *Anlass (seine Meldung, 13.12.2026, 16:43:16):* „Invalid enum value 'Use all charges' for type
    'ThinAirUsageStrategy'“ beim Wechsel auf WHM_Reborn. „Use all charges“ steht nur in BeirutaWHM (`git log -S`); RSR
    wandte BeirutaWHMs Werte auf WHM_Reborn an. Die Aufzählung fiel auf die Voreinstellung zurück, weil die Typen
    verschieden sind. Gleichnamige Zahlen und Schalter gingen dagegen still durch, soweit er sie bei BeirutaWHM geändert
    hatte (gespeichert wird ein Wert erst beim Ändern): `ThinAirNeed`, ab welchem MP-Preis Thin Air geht, und
    `BenedictionHeal`, die LP-Schwelle für Benediktion – ab Werk bei BeirutaWHM 15 %, bei WHM_Reborn 30 %. WHM_Reborn
    heilte dann mit BeirutaWHMs Schwelle. Erhebung am 13.12.2026: 27 von 494 Optionsnamen teilen sich zwei Rotationen desselben Jobs (Beschwörer 8,
    Astrologe 7, Rotmagier 6, Weißmagier 3, Weiser 2, Piktomant 1), alle mit gleichem Typnamen. Warum BeirutaWHM
    fehlte, zeigt die eine Zeile nicht [Schätzung: ein gescheiterter Konstruktor beim Laden; dann steht „Failed to create the rotation: Name“ mit Name BeirutaWHM im Protokoll].
  - *Optionen:* (0) Nullvariante. (a) Die Ersatzrotation liest Voreinstellungen, solange sie nicht gewählt ist; was er
    in der Zeit an ihr ändert, ginge weiter unter den Schlüssel der gewählten. (b) Die Wahl auf die Ersatzrotation
    umschreiben: Die gewählte, die nur kurz fehlt, wäre danach verloren. (c) die geltende Regel dieses Punkts.
    *Gewählt:* (c), an einer Stelle (`RotationConfigBase`), für jeden Job und jede Rotation.
  - *Abwägung im Kampf:* Mit (c) heilt WHM_Reborn als Ersatz mit seinen eigenen Werten oder, nie eingestellt, mit
    seinen Voreinstellungen. Eine Schwelle, die er für BeirutaWHM gesetzt hat, gilt dort nicht mehr. Das ist gewollt:
    Gleiche Namen bedeuten in zwei Rotationen nicht dasselbe.
  - *Frühere Schlüssel (A1296):* Fehlt ein Wert unter dem eigenen Schlüssel, liest die Rotation ihn unter jedem Schlüssel
    des Jobs, der sie früher nannte (`RotationUpdater.FormerlyNamed`): derselbe Klassenname in einem anderen Namensraum,
    ein eingetragener früherer Name und, für die Standardrotation, der leere Schlüssel. Geschrieben wird nur unter dem
    eigenen. Dienstrotationen lesen ebenso. *Ohne das* begänne eine Rotation bei Werkswerten, obwohl sie eingestellt ist,
    in drei Lagen: Wer nie gewählt hat und seine laufende Rotation in der Liste anklickt, wechselte vom leeren Schlüssel
    auf den Typnamen; wer nach dem Umzug der Namensräume (Upstream a1013370d, 17.11.2026) neu wählt, vom alten auf den
    neuen; und die Einstellungen der Dienstrotationen – Kreszentia, Bozja, Varianten –, die immer unter dem Typnamen
    liegen, fielen mit dem Umzug ohne eine Wahl weg.
    - *Eingetragen* sind zwei Namen, die der Klassenname nicht trägt: `RotationSolver.ExtraRotations.Healer.WHM_Reborn`
      hieß bis zum Umzug die Rotation, die jetzt `BeirutaWHM` heißt, und trifft nach dem Klassennamen die mitgelieferte
      WHM_Reborn; `BozjaDefault` heißt jetzt `BozjaReborn`.
    - *Verworfen:* die Werte beim Laden umziehen. Ein falsch zugeordneter Schlüssel überschriebe dabei Werte, und der
      Umzug liefe für Rotationen, die erst später geladen werden, ins Leere. *Preis der Lesung:* Stellt jemand einen Wert
      auf Werk zurück, steht der Werkswert unter dem eigenen Schlüssel; der alte bleibt liegen und wirkt nicht mehr.
  - *Falsifikation:* (1) Kein Defekt: Seine Zeile zeigt den Wechsel mit fremden Werten. Hält nicht. (2) Option falsch:
    Die Werte eines Spielers, der nie gewählt hat, liegen unter dem leeren Schlüssel; (c) liest ihn für die
    mitgelieferte Standardrotation weiter. Hält nicht. Auch dieser Schlüssel darf nicht wandern: Dieselben Gründe, aus denen
    eine gewählte fehlt (Konstruktor scheitert, Upstream ändert die Reihenfolge der ladbaren), treffen die
    Standardrotation, und eine Rotation, die nur für sie einspringt, läse sonst etwa eine fremde Benediktion-Schwelle.
    Deshalb entscheidet die Eintragung, nicht, was gerade geladen ist: Je Job und Kampfart steht genau eine Rotation ohne
    `[ExtraRotation]` im Baum (23 Jobs, 24.12.2026). PvE- und PvP-Rotation teilten sich den leeren Schlüssel; neue Werte
    trennt ihr Typname. *Preis:* Wer zu einem Build vor A1459 zurückkehrt, sieht dort seine Werte von davor. (3) Ausgeliefert, und nichts ändert sich: wenn die gewählte gar nicht fehlte,
    sondern er im Fenster wechselte. Dann wäre sie gewählt und nennte sich selbst; die Zeile käme nicht.
  - *Grenze (A1071):* (c) trennt nur, was ab ihrer Einführung (13.12.2026, A1057) geschrieben wird; was vorher unter
    einem Schlüssel landete, bleibt dort. Belegt am 15.12.2026: Im Build 1e910399c, der (c) enthält, kam dieselbe Zeile
    beim ersten Laden des Weißmagiers erneut (Spur 18:27:59, vor der Zeile „rotation … WHM_Reborn“). Der fremde Text
    liegt also unter dem Schlüssel, den WHM_Reborn liest: seiner Wahl oder dem leeren. Wie er dorthin kam, ist unbelegt;
    seine `RotationSolver.json` lag nicht bei. Was RSR mit einem solchen Wert tut:
    „Ein gespeicherter Wert, den die Rotation nicht nehmen kann“.
- *Ein gespeicherter Wert, den die Rotation nicht nehmen kann* (A1071). Eine Auswahl (Aufzählung) speichert den Namen
  des Elements; gelesen werden Name und angezeigter Text (`[Description]`). Steht unter dem Schlüssel der Rotation ein
  Wert, den ihre Aufzählung nicht kennt, gilt die Voreinstellung ohne Ausnahme, das Fenster zeigt, was gilt, und die Spur
  schreibt einmal je Sitzung „rotation option … names no choice“. Der Wert bleibt stehen.
  - *Wann das geschieht:* (1) Ein fremder Wert von vor dem 13.12.2026 („Jede Rotation ihre eigenen Werte“). (2) Upstream
    ändert einen angezeigten Text: Die gespeicherte Wahl verfällt still für jeden, der sie getroffen hat. Belegt ist das
    an BeirutaWHM: Upstream 5307993f4 (19.11.2026) schrieb die Texte aller Beiruta-Auswahlen neu, darunter
    „Use all charges“. (3) Ein übersetzter Text, sobald die Auswahl übersetzt angezeigt wird. Die Lokalisierung
    (Upstream 02d0ee4b2) erfasst die `[Description]`-Texte bereits als Schlüssel.
  - *Ohne diese Behandlung:* Die Rotation wirft beim Laden eine abgefangene Ausnahme und setzt die Voreinstellung; beim
    Weißmagier hält Thin Air seine letzte Ladung für die Wiederbelebung (`ReserveLastChargeForRaise`). Das Fenster
    zeigt dagegen den ersten Eintrag der Liste, „Use all thin air charges on expensive spells“. `SelectedComboIndex`
    fällt auf 0 zurück, wenn der gespeicherte Text keinem Eintrag gleicht. Er sieht also „alle Ladungen“, während RSR
    eine zurückhält. Wählt er den angezeigten Eintrag, ändert sich nichts, weil der Index gleich bleibt. Jeder
    Rotationswechsel wirft die Ausnahme erneut.
  - *Optionen:* (0) Nullvariante. (a) Den unbrauchbaren Wert löschen. Ein Wert, den ein Lesefehler falsch einstuft,
    wäre dann verloren, und Löschen ist nicht umkehrbar. (b) Den Wert stehen lassen, die Voreinstellung ohne Ausnahme
    anwenden, im Fenster zeigen, was gilt, und einmal je Sitzung eine Zeile in die Spur schreiben. (c) Wie (b) und
    künftig den Namen des Elements speichern statt des Texts. Gelesen werden beide Formen (`ChangeType`).
    *Gewählt:* (c). Nur (c) beseitigt (2) und (3); (b) allein beseitigt die Folgen von (1). Der Name eines Elements ist
    Vertrag (`code.md`, „Verträge“), sein angezeigter Text nicht.
  - *Abwägung im Kampf:* Mit (c) zeigt das Fenster, was im Kampf gilt. Eine Wahl übersteht eine neue Beschriftung
    durch Upstream. Ein Wert, den keine Rotation mehr nehmen kann, steht einmal in der Spur, statt eine Ausnahme je
    Wechsel zu werfen. *Preis:* Wer zu einem Build von Upstream zurückkehrt, behält die Wahl; dessen `ChangeType` liest
    Namen zuerst. Die Chatmeldung eines Befehls nennt den Namen statt des Texts. Ein fremder Wert unter dem leeren
    Schlüssel, dessen Name auch in der Aufzählung der Ersatzrotation steht, ginge still durch. Für Zahlen und Schalter
    gilt das ebenso, und unter dem eigenen Schlüssel schreibt nur die Rotation selbst (A1057).
  - *Falsifikation:* (1) Kein Defekt: Die Spur vom 15.12.2026 zeigt die Ausnahme; das Fenster zeigt nachweislich Index
    0. Hält nicht. (2) Option falsch: Liest ein anderer Leser den gespeicherten Text als Text? Gelesen wird er über
    `ChangeType` (Rotation), `MatchesValue` (Elternoption), `ResolveIndex` (Befehl) und `SelectedComboIndex` (Fenster),
    alle mit Name und Text. Hält nicht. (3) Ausgeliefert, und nichts ändert sich: wenn der fremde Wert eine Zahl oder
    ein Schalter ist. Das ist die Grenze aus „Jede Rotation ihre eigenen Werte“. Vorhersage
    (`predictions/2026-12-15.json`, „rotation-option-no-format-exception“): Ab dem Kopf einer Sitzung keine Zeile
    „exception: FormatException in …“ mit dem Ort
    `RotationSolver.Configuration.RotationConfig.RotationConfigBase.ChangeType`. Kommt ein unbrauchbarer Wert, steht
    dafür „rotation option … names no choice“.
- *Welche Rotation läuft* (A490, für jeden Job): Bei jedem Wechsel der Rotation schreibt RSR eine Zeile „rotation“ ins
  `DefenseTrace.log`: Name, Bibliothek, Job und PvE oder PvP. Daran zeigt die Spur, ob eine Rotation aus einer geladenen
  Bibliothek statt der Standardrotation lief.

### Chatbefehle: was RSR nicht versteht, ändert nichts

*Was gilt (A1696), für jeden Befehl hinter `/rotation`:*

- *Ein Schalter ohne Wert schaltet um, mit Wert nimmt er ihn.* Verstanden werden `true`, `false`, `on` und `off`, für
  Einstellungen (`Settings`), Optionen der Rotation (`Rotations`, `DutyRotations`) und Aktionen (`ToggleActions`) gleich
  (`SwitchText`).
- *Ein Wert, den RSR nicht versteht, ändert nichts* und wird im Chat gemeldet, ebenso ein unbekannter Name. Eine Auswahl
  ohne Wert geht zur nächsten Wahl, mit einer unbekannten bleibt sie stehen.
- *Ein unbekannter Befehl öffnet das Einstellungsfenster,* er schließt es nie. Nur `/rotation` ohne Zusatz schaltet es um.
- *`Settings`, `Rotations` und `DutyRotations` ohne Zusatz öffnen ihre Seite,* wie ihr Text es sagt.
- *`TargetOnly` mit einer Nummer* wählt diese Zielart auch, wenn RSR schon läuft, wie `Auto`.
- *Versteht RSR hinter `Auto` oder `TargetOnly` nur die Zielart nicht, oder steht sie nicht in der Liste,* gilt der Zustand mit der bisherigen
  Zielart, und der Chat meldet das Wort. Als fehlendes Wort gelesen, wechselte es im Kampf zur nächsten Zielart oder schaltete RSR ab
  („Make /rotation Auto a toggle“); als Ablehnung ließe es RSR aus, wenn der Kampf beginnt.
- *Der Klick auf den Zustand in der Serverleiste geht reihum* durch die Zustände der gewählten Klickart (`DTRType`). „Make /rotation Auto a toggle“
  verkürzt den Weg nicht: Es schaltet nur ab, wenn RSR schon automatisch läuft und der Befehl keine Zielart nennt, und ein Klick, der von Zielart
  zu Zielart führt, nennt immer eine.
- *Eine Nummer zählt ab 0 und reihum,* bei Zielarten wie bei einer Auswahl: Hinter der letzten kommt die erste.

*Grund im Kampf:* Ein Makro mit `off` soll den Burst vor einer Phase sicher ausschalten. Las RSR das Wort nicht und
schaltete um, hing die Wirkung vom Stand des Schalters ab: Beim zweiten Druck lief der Burst in die Phase, für die er
gespart werden sollte. *Gegenthese:* Jemand verlässt sich auf das Umschalten mit einem beliebigen Wort. Der Text dafür
steht nirgends, und ohne Wort schaltet der Befehl weiter um. *Preis:* Ein solches Makro meldet einen Fehler, statt still
umzuschalten.

## Wahl des DoT-Ziels

**Vorgabe des Auftraggebers (16.10.2026), wörtlich:** „bei der dot-verteilung sollte immer geschaut werden, welcher
gegner die aktuell höchsten hp hat, so dass der maximale effekt beim schaden erzielt werden kann. danach immer der
reihe nach wie die dots auslaufen." Seine Präzisierung (16.10.2026): „dots werden bei mehrern gegnern nicht nur auf
einen gelegt, sondern auf alle anwesenden. es geht hier um die initiale reihenfolge. deswegen ist die standardzielart
hier uninteressant. das gilt eher bei einzelzielangriffen, bei aoe angriffen ist es eh egal, weil mehrere gegner in der
auswahlfläche stehen. bei direkten einzelzielangriffen (ohne dot) gilt die gewählte vorgabe (High HP, Low HP etc.)
weiterhin."

**Geltende Regel** (`ActionTargetInfo.DotSpreadOrder`, Einstellung „Spread damage over time by HP, then by
expiry", ab Werk an, A295): Kann ein Schadens-DoT auf mehrere Gegner, geht er auf den, dessen eigener DoT zuerst
ausläuft, und bei gleicher Restzeit auf den mit der höchsten aktuellen Gesundheit (absolut, nicht in Prozent). Ein
Gegner ohne den DoT zählt als ausgelaufen, ein gerade gesendeter als nie auslaufend. In einem frischen Pull erhalten
die Gegner den DoT damit in der Reihenfolge ihrer HP, der mit den meisten zuerst (seine Formulierung, 16.10.2026);
tragen ihn alle, wird er in der Reihenfolge erneuert, in der er abläuft. Die Regel sitzt auf der Stufe „alle" in der zentralen Gegnerwahl und gilt für jeden Job
mit DoT; keine Stufe darunter braucht eine eigene, weil die Frage für jeden DoT dieselbe ist.

**Mit der Einstellung aus:** Den DoT erhalten ohnehin alle anwesenden Gegner; die Reihenfolge folgt der allgemeinen
Zielart (`DataCenter.TargetingType`). Mit „Low HP" gilt: Der schwächste
Gegner erhält den ersten DoT, der stärkste den letzten; auf ihm fehlt der DoT damit am längsten. Für direkte
Einzelzielangriffe ohne DoT bleibt die Zielart, wie er sie wählt (eine, die der Größe des Rudels folgt: „Einzelangriffe nach
der Größe des Rudels“), außer die Aktion bringt eine eigene Sortierung mit
(Upstream f1ef35ea1): Corps-a-corps des Rotmagiers springt auf den nächsten Gegner im Bewegungsradius statt auf den nach
seiner Zielart, also den kürzesten Weg; die Sortierung der Aktion gilt nicht nur für Ziele in der Gruppe. Die
DoT-Verteilung und ein Befehl gehen ihr vor. Bei Flächenangriffen spielt die Reihenfolge keine Rolle,
weil mehrere Gegner in der Fläche stehen, und auch ein Flächen-DoT wie High Thunder II wird unter den Zielen mit der
größten Abdeckung nur zusätzlich geordnet.

**Wer Kandidat ist, entscheidet die Statusprüfung** (`CheckStatus`, `CheckTimeToKill`): Gegner, denen der eigene DoT
fehlt oder bald ausläuft, mit einer Zeit bis zum Tod über der Schwelle der Aktion, nicht unverwundbar, nicht auf der
Liste eingeschränkter DoTs. „Bald" heißt bei einem DoT mit Potenzangaben (`ActionSetting.Dot`, Upstream 3c6ce9ee2 für
Weißmagier, Astrologe, Gelehrter, Weiser, Schwarzmagier und Schnitter; beim Schnitter ist der Status Death's Design ohne
Ticks, er erhöht nur dessen Schaden auf dem Ziel, Action 24378, xivapi v2, 16.12.2026) und an „Time DoT refreshes from DoT ticks and
time to kill (Experimental)": auf dem letzten GCD, der keinen Tick des Ziels verliert, und gar nicht, wenn das Ziel
stirbt, bevor der DoT mehr bringt als der Füller (`DotPlanner`, Tickuhr des Ziels aus `ActorControl` 0x605). Die Uhr liest nur
die Ticks der Status, nicht die einer Bodenfläche, die einer eigenen folgen, und die Zeit von der Aktion bis zu ihrem Status misst RSR je Aktion (Dia 1,29 s; mit
fest 0,6 s fehlte dem DoT im Modell bei jeder fünften Erneuerung ein Tick; Messung und Bilanz: Konzept 07, „Ein Einzel-HoT wird nach seinem letzten Tick erneuert“). Ab Werk
an, anders als bei Upstream: Voreinstellung ist der Wert, der im Kampf sinnvoller ist, nicht das bisherige Verhalten,
und neue Regeln werden getestet (seine Vorgabe vom 29.09.2026); einen Kampfgrund gegen „an“ gibt es nicht (A341). Sonst und bei den übrigen DoTs: in `Number of
GCDs before the DOT/Status effect is reapplied` GCDs. Die Rangfolge davor bleibt ebenfalls: ein Befehl, die
Stopmarker, die Gegner mit Vorrang (Angriffsmarker, Gegnerteile, Schatzkarten-Symbole). Erst unter dem, was danach
übrig ist, ordnet die Regel.

**Wann sie nicht ordnet:**

- Eine Rotation wirkt die Aktion ohne Statusprüfung — dann ist es keine Verteilung: Chaotic Spring und Chaos Thrust als
  Kombo-Schritt des Dragoons (der dritte von fünf), Iron Jaws des Barden, Dia/Aero im Upkeep-Modus des Weißmagiers. Ebenso, wenn die
  Statusprüfung der Aktion abgeschaltet ist.
- Eine Rotation oder ein Befehl gibt das Ziel vor (Zielüberschreibung, Befehlsziel). Die Zielüberschreibung eines
  Pfads gilt nur in ihrem Lauf: Der Fähigkeitenlauf setzt sie zu Beginn zurück (A305), sodass Befehl,
  Notfallfähigkeiten, Tankbuster-Plan und Tankwechsel nach ihrer eigenen Zielart suchen, nicht nach der der Heil-,
  Reinigungs-, Provoke-, Wiederbelebungs- oder Abwehr-GCD davor.
- Der Status macht keinen Schaden. Death's Design des Schnitters erhöht nur dessen eigenen Schaden auf diesem Ziel und
  gehört auf den Gegner, den er angreift.
- Im manuellen Modus ist ohnehin nur das eigene Ziel Kandidat.

**Erkannt wird der DoT am eigenen Text des Status** in der englischen Statustabelle des Clients („Sustaining damage
over time.", „Toxins are causing damage over time.", „Sustaining lightning damage over time."; `StatusHelper.IsDamageOverTime`).
Die vorhandene Kennzeichnung `IsRestrictedDOT` tragen nur Aktionen der Heiler, des Barden und des Schnitters; Thunder
und High Thunder des Schwarzmagiers, Higanbana, Chaotic Spring, Sonic Break und Bow Shock fehlen darin. Ist die Tabelle
nicht lesbar, ordnet die Regel nicht, und die Zielart entscheidet.

**Meine Ableitung, nicht sein Wortlaut:** Ein Gegner ohne DoT kommt vor einer fälligen Erneuerung, weil er als
ausgelaufen zählt. Seine Worte stellen die höchsten HP an den Anfang und die Ablaufreihenfolge danach; beides fällt in
dieser einen Ordnung zusammen. Folge: Ein neues Add ohne DoT erhält ihn vor der Erneuerung auf dem Boss. Liegt dessen
Restzeit unter einem GCD, fehlt der DoT dort je neuem Gegner ohne DoT höchstens einen GCD länger, bei zwei neuen
Gegnern außerhalb einer Fläche zwei. Kandidat für die Erneuerung ist er bei einem DoT ohne Planer erst, wenn er in
höchstens zwei GCDs ausläuft (Voreinstellung), mit Planer auf dem letzten GCD ohne Tickverlust.

**Fälliger DoT vor dem Flächenzauber** (Weißmagier, Astrologe, Weiser, Barde; `DotPlanner.BeatsArea`). Ab der AoE-Zahl nimmt
die Fläche jeden GCD, und der DoT läuft auch auf einem Boss mit Begleitern aus. Ist er auf seinem Ziel
fällig, geht er vor, wenn Direkttreffer und Ticks bis zum geschätzten Tod mehr bringen als der Flächenzauber auf alle,
die er träfe: volle 30 s Dia (935) gegen Sanctga (150 je Ziel) bis sechs Ziele, volle 30 s Combust III (700)
gegen Gravity II (140 je Ziel) bis vier. Die Potenz des Flächenzaubers steht im Spielblatt, die Zahl der
Getroffenen in seiner Zielwahl. Beim Weißmagier nur, solange im Wirkradius keine Betäubung mehr landen kann (Konzept 08,
„Aktionen mit doppelter Wirkung“).
- *Wo die Zeit bis zum Tod nicht geschätzt ist,* gilt das nur für einen Boss: Zu Beginn eines Rudels gibt es keine
  Schätzung, und der Planer rechnete dort mit der vollen Laufzeit.
- *Höchstgewinn, gemessen* an allen Weißmagiern und Astrologen in 28 Mitschnitten (22.12.2026), mit dem wirklichen Tod
  statt der Schätzung: 94 von 1.338 Sanctus nach der Betäubungskette und 10 von 204 Gravity wären ein DoT, das
  sind 0,9 und 0,75 % ihres Flächenschadens. Im gewöhnlichen Rudel ändert sich also fast nichts; bei Boss und zwei
  Begleitern bringt jede Erneuerung bis zu 485 Potenz.
- *Preis:* Ist die Restzeit überschätzt, bringt der eine GCD weniger als der Flächenzauber; bei einem Ziel, das sofort
  stirbt, fehlt der ganze.
- *Weiser:* Eukrasia und Eukrasian Dosis kosten zusammen einen GCD (1,0 s und 1,5 s). Bis Stufe 71 bringt der DoT
  höchstens 400 Potenz und verliert ab drei Zielen gegen Dyskrasia (160 je Ziel); von 72 bis 81 bringt er 600 und
  gewinnt bei genau drei; ab 82 trägt Eukrasian Dyskrasia den DoT auf alle. Die Rechnung ist dieselbe, die Stufen folgen
  aus ihr.
- *Barde* (A1465): Stormbite (475 über 45 s) und Caustic Bite (450) schlagen Ladonsbite (140 je Ziel) bis drei Gegner; die
  Rotation setzte neue DoTs erst nach der Fläche, also auf keinem Boss mit Begleitern. Iron Jaws steht weiter vor allem und erneuert
  beide. Verglichen wird mit Ladonsbite, nicht mit Shadowbite: Hawk's Eye hält 30 s und verfällt durch den einen GCD
  nicht. Unter Barrage geht die Fläche vor.
- *Gelehrter:* vergleicht schon selbst nach der Zahl der Ziele, mit eigener Einstellung (`GetAoWBreakevenTargets`).
- *Verworfen:* der DoT-Block vor dem Flächenblock (setzte den DoT auch bei acht Gegnern), eine feste Zielzahl (hinge an
  Stufe und Restzeit).

**DoT im letzten GCD fremder Raidbuffs auffrischen: gemessen, nicht gebaut (A1473).** Ein DoT hält die Raidbuffs seines
Anwendens bis zu seinem Ablauf fest. *Gemessen* (27 Mitschnitte, DoTs der vier Heiler, Tick gegen den Median ohne
Raidbuff): unter einem Raidbuff von im Mittel 6,8 % angewendet, tickt er nach dessen Ende 4,4 % stärker (Median, 203 Ticks);
ohne Raidbuff angewendet, während jetzt einer von 6 % liegt, 0,6 % (220); ohne beides 0 % (4.185). Die Heiler von BossMod
frischen deshalb im letzten GCD unter Raidbuffs auf.
- *Rechnung:* D die Ticks über die volle Laufzeit T, C der Füller minus Direkttreffer, M der Zuschlag. Früh aufzufrischen bringt
  (M − 1) · (D − C) und kostet C · Rest/T für den abgeschnittenen Rest; es lohnt nur, solange der Rest unter T · (M − 1) · (D − C)/C liegt:
  beim Weißmagier (Dia 850 Ticks, 85 Treffer, Glare III 350) 3,3 s bei 5 %, 6,6 s bei 10 %, 14,6 s bei 22 %.
- *Gewinn im Mittel je Raidbuff-Fenster* (Rest gleichverteilt), bei 5 / 10 / 22 %: Weißmagier 2, 7 und 32 Potenz, Gelehrter
  1, 5 und 22, Weiser 1, 4 und 18, Astrologe 1, 4 und 17 – auf rund 16.800 Potenz in zwei Minuten höchstens zwei Promille und nur, wenn
  vier Raidbuffs zusammenfallen; in Zufallsgruppen liegen sie auseinander („Gemessen: Warten auf die Uhr verworfen“).
- *Entscheidung:* nicht gebaut. Die Regel brauchte an der zentralen Restzeitprüfung jedes DoTs eine zweite, vom Buffende abhängige
  Grenze, für einen Gewinn, den kein Lauf zeigt. *Gegenthese (feste Gruppe, vier Raidbuffs zugleich):* bleibt unter zwei
  Promille. *Barde:* Iron Jaws erneuert beide DoTs für 120 Potenz Einsatz; dort lohnt es deutlich, und seine Rotation
  frischt sie schon im eigenen Verstärker vor (Konzept 01, „BRD“).

**Kein DoT auf Gegner, die bald sterben – gemessen** (seine Frage, 17.11.2026: „gerade bei mehreren gegnern ist doch die
nutzung dot schneller, oder?“, und sein Einwand: „wenn alle denken, dass der gegner bald stirbt und ihre aktionen
einstellen, wird er nie sterben“). `DotPlanner` setzt den DoT nur, wenn Direkttreffer und Ticks bis zum geschätzten Tod
mehr bringen als der Füller im selben GCD; beim Weißmagier (Dia 85 und 85 je 3 s, Glare III 350) liegt die Grenze beim
vierten Tick (425 gegen 350; drei Ticks bringen 340), je nach Tickuhr des Ziels 9 bis 12 s nach dem Zauber. Der Einwand
trifft die Rotation nicht in der Form, in der er gestellt ist: Der GCD wird nicht
eingestellt, sondern geht in den Füller, der auf den sterbenden Gegner mehr bringt; der Gegner fällt damit nicht später.
Er trifft aber die Schätzung: Sie rechnet den LP-Verlauf der letzten Sekunden fort, und der enthält den Burst der
Gruppe. Endet der Burst, lebt der Gegner länger als geschätzt. *Gemessen* in seinen Läufen durch Pilgers Pfad (ACT,
15. und 16.11.2026, Weißmagier): 1.048 Glare III auf Gegner mit Dia, 34 ohne; davon starben 24 binnen 6 s und 7 binnen
    10 s (Verzicht richtig), 3 lebten 10 bis 16 s (Verzicht falsch, je etwa 75 bis 160 Potenz verloren; der deutlichste
    Fall: Afflatus Misery und der Burst eines Beschwörers ergaben neun Sekunden geschätzt, der Gegner lebte 16). Die
    nachsteuernde Restzeit (`GetCorrectedTTK`) hilft hier nicht: Sie lernt je Gegner, und im Burst lag die Schätzung
    zuerst zu lang, ihr Ausgleich hätte sie weiter verkürzt. *Verworfen:* die Restzeit für DoTs vorsichtiger, über ein
    längeres Fenster, schätzen – das kippt auch die sieben richtigen Fälle unter zehn Sekunden (je etwa 95 Potenz
    Verlust); gegen 3 Fehler in rund drei Stunden steht kein messbarer Gewinn. Abschalten lässt es sich mit
    „Time DoT refreshes from DoT ticks and time to kill (Experimental)“.

**Wann DoTs überhaupt auf mehreren Gegnern fallen** (sein Hinweis, 16.10.2026): im Wall-to-Wall, solange der Tank zieht;
in der Stun-Streckung des Weißmagiers zwischendurch; unter der AoE-Zahl der Fläche, dann auf alle. Ab ihr geht die
Fläche vor, außer ein fälliger DoT bringt mehr („Fälliger DoT vor dem Flächenzauber“; Reihenfolge je Job: Konzept 02,
„Heiler (WHM · AST · SGE · SCH)“). The
Balance deckt sich damit:
„When doing trash pulls, Aero the mobs as your tank moves to gather everything up and use Stone when they stop", und auf
Stufe 94 gilt „holy is still only a gain on 3+ targets" (White Mage Leveling Guide, abgerufen 16.10.2026).

**Gegenposition, geprüft — sie trägt nicht.** Erwogen war, die Zeit bis zum Tod statt der Gesundheit als Reihenfolge zu
nehmen, weil ein DoT tickt, solange das Ziel lebt. In den Lagen, in denen DoTs verteilt werden, haben die Gegner eines
Pulls ihre volle Gesundheit und nehmen denselben Flächenschaden; die Reihenfolge ihrer HP ist dann die ihrer Lebensdauer
(Schluss). Die Zeit bis zum Tod fehlt zudem zu Beginn eines Pulls, weil sie erst aus dem Verlauf entsteht. Die Schwelle
von The Balance (Astrologe, Leveling-Leitfaden: Combust vor Malefic, wenn der Gegner mindestens 15 s lebt) ist eine
andere Frage: ob der DoT einen Füllzauber ersetzen soll. Beim Laufen ersetzt er keinen, weil der Füllzauber eine
Wirkzeit hat. Im Stand rechnet sich Dia erst ab dem vierten Tick („Kein DoT auf Gegner, die bald sterben – gemessen“).
Darunter liegt nur ein Gegner, der gleich stirbt; dafür gibt es die Schwelle „Time to kill" je Aktion, ab Werk 0. Für
Einzelzielangriffe ohne DoT gilt die gewählte Zielart; „Low HP" verkleinert den Pulk von unten, und der DoT tickt am
längsten auf dem, der am längsten lebt. Beides ergänzt sich.

**Wann der DoT statt der Fläche fallen sollte** (gemessen, 26 Mitschnitte, 1.481 Sanctus und Sanctga auf drei oder mehr
Gegner): Der Gegner mit der höchsten Gesundheit ist in 1.345 Fällen (91 %) der, der am längsten lebt (± 3 s) – die
Reihenfolge trägt. Ein DoT an der Stelle des Sanctus hätte selbst bei bekanntem Todeszeitpunkt nur in 149 Fällen mehr
gebracht, zusammen 27.000 Potenz gegen 1,13 Millionen aus dem Sanctus (2,4 %), und nur 18 davon lagen hinter der
Betäubungskette; vorher kostete er Betäubung. Im Rudel fällt der DoT deshalb fast nur in den GCDs, in denen keine Fläche fällt –
beim Laufen, im Einschub, in einer Rückhaltung –, und statt der Fläche nur, wo er nach „Fälliger DoT vor dem Flächenzauber“ mehr
bringt. Der Boss mit Gegnern um ihn ist der andere Fall (Konzept 08, „Aktionen mit
doppelter Wirkung“).

**Prüfgrad:** statisch (Code, Statustexte über xivapi v2); Compile. Im Kampf: Bei mehreren Gegnern zeigt sich die Regel
daran, wer zuerst und wer zuletzt einen DoT trägt.

## Einzelangriffe nach der Größe des Rudels

**Sein Vorschlag (22.12.2026), geprüft:** Solange genug Gegner für Flächenangriffe stehen, sollen möglichst viele möglichst
lange leben; stehen weniger, fällt zuerst der mit der geringsten Gesundheit. *Ergebnis:* kein Gedankenfehler. Beide Hälften
tragen, jede mit einem anderen Grund.
- *Genug Gegner:* Die Fläche nimmt allen gleich viel; wann der Kampf endet, bestimmt der Gegner mit der höchsten Gesundheit.
  Ein Einzelangriff auf ihn verkürzt das Rudel, einer auf den schwächsten nur dessen Leben und die Flächenphase. Gerechnet
  (Modell: 3 bis 10 Gegner, Gesundheit gleich bis ± 60 % gestreut, Einzelschaden der Gruppe so groß wie der Flächenschaden
  je Gegner): Richtet die ganze Gruppe ihren Einzelschaden auf den stärksten statt auf den schwächsten, liegt das Rudel 9
  bis 21 % früher. Nur einer von vieren: 2 bis 6 % früher. *Preis:* Alle Gegner stehen fast bis zuletzt, der Tank nimmt über
  das Rudel mehr Schaden (ganze Gruppe 1 bis 19 %, einer allein 2 bis 4 %, am meisten bei drei Gegnern). Je Sekunde nimmt er
  nie mehr als zu Beginn, wenn ohnehin alle stehen.
- *Zu wenige:* Es gibt keine Flächenphase zu verlängern, und jede Reihenfolge braucht dieselbe Zeit. Der schwächste zuerst
  spart Treffer: bei zwei Gegnern 25 % weniger Schaden am Tank als mit dem stärksten zuerst, bei ungleicher Gesundheit
  (1.000 und 300) 38 %.

**Geltende Regel** (Zielart „High HP in packs, else Low HP", in der Liste unter „Target“ als `HighHPInPacks`,
`TargetingType.HighHPInPacks`): Einzelangriffe gehen auf die höchste
Gesundheit in Punkten, solange genug Gegner für einen eigenen Flächenangriff beieinanderstehen, sonst auf die niedrigste.
„Genug" ist nicht gesetzt, sondern abgelesen (`DataCenter.PackForAreaAttacks`): Es gibt einen eigenen, erlernten und
eingeschalteten Flächen-GCD, und in seinem Radius um einen kämpfenden Gegner in Reichweite stehen so viele, wie er nach
seiner Einstellung verlangt. Gegner, die noch nicht kämpfen, zählen nicht. Sind Flächenangriffe abgeschaltet oder auf Cleave
gestellt, gilt immer die niedrigste.
- *Boss mit Begleitern:* Steht im Rudel ein Boss neben gewöhnlichen Gegnern, gilt die höchste Gesundheit unter den Begleitern; der Boss
  ist erst dran, wenn sie gefallen sind. *Warum:* Ginge jeder Einzelangriff auf ihn, fiele er nach demselben Modell bei Gesundheit
  20 : 1 : 1 um 4 % früher, die Begleiter lebten aber zusammen 2,0 statt 1,25 Einheiten und teilten so lange aus – 60 % mehr –, und eine
  Verstärkung, die bis zu einem Zeitpunkt fallen muss, bliebe stehen. *Preis:* 4 % spätere Entlastung vom Boss; schlägt er mehr
  als doppelt so hart wie ein Begleiter, nimmt der Tank bis dahin mehr Schaden. Zwei Bosse ohne Begleiter bleiben ein Rudel. Boss ist,
  wen das Spielblatt so einstuft; die Schätzung über die Restzeit wechselte mitten im Kampf und mit ihr das Ziel.
- *Ort:* die Zielart, in der zentralen Gegnerwahl, für alle Jobs. DoTs ordnet weiter „Wahl des DoT-Ziels“, Beastmaster und
  Blaumagier ohne Tank und Heiler weiter „Zielart ohne Tank und Heiler“, in PvP gilt weiter „Low HP".
- *Zielart statt Schalter:* Für Einzelangriffe gilt die gewählte Zielart (seine Präzisierung vom 16.10.2026). Eine Regel, die
  sie überstimmt, höbe das auf; eine Zielart, die er wählt, führt es aus. In einer neuen Konfiguration steht sie als erste
  der Liste, vor „Low HP"; eine bestehende Liste bleibt unverändert.

**Optionen:** (0) Nullvariante, die gewählte feste Zielart: „Low HP" räumt größere Rudel langsamer, „High HP" und „High HP%"
kosten bei zwei Gegnern Schaden am Tank. (A) Gebaut. (B) Ein Schalter, der jede Zielart unter der Schwelle auf „Low HP"
stellt: nützt ohne sein Zutun, hebt aber seine Präzisierung auf. (C) „Genug" fest bei drei: falsch für Jobs, deren
Flächenangriff ab zwei lohnt, und für jede geänderte Einstellung. *Stärke von (A):* beide Hälften ohne festen Wert.
*Schwäche:* der Preis am Tank bei drei Gegnern. *Chance:* weniger Zauber auf Gegner, die mitten im Wirken fallen, solange das
Rudel groß ist. *Bedrohung:* zwei Bosse, die gemeinsam fallen müssen – dort ist „Low HP" falsch, wie bisher, und „High HP"
bleibt wählbar. Es überwiegt (A).

**Falsifikation:** *Kein Defekt:* Die Zielarten trennen die beiden Lagen nicht; widerlegt an beiden Rechnungen. *Option
falsch:* Bei drei Gegnern steht 2 % Zeit gegen 4 % Schaden am Tank, wenn nur einer sie nutzt. Das kippt sie nicht: Der
Schaden je Sekunde bleibt unter dem Beginn des Rudels, den der Tank ohnehin übersteht, und ist er in Not, entscheidet die
Heilung, nicht die Reihenfolge der Ziele. *Ausgeliefert, und nichts ändert sich:* wenn die Zielart nicht gewählt ist oder
der Job im Rudel nur Flächen wirkt; der Heiler etwa merkt sie fast nur unter der Schwelle.

**Ein Ziel, das vor dem Einschlag fällt,** wird nicht nach hinten gestellt (A1416). Das Spiel bricht den Zauber dann ab, und die
schon gewirkte Zeit ist verloren. Gemessen an 13.252 eigenen Zaubern auf Gegner (27 Mitschnitte; gefallen heißt null LP, denn die
Todesmeldung kommt erst 2 s danach): In 187 Fällen fiel das Ziel mehr als 0,5 s vor dem Ende, zusammen 86 s. Nur in 47 davon
stand ein anderer kämpfender Gegner in Reichweite, zusammen 23 s. Eine Regel, die ein Ziel mit geschätzter Restzeit unter der
Wirkzeit nach hinten stellt, hätte 8 dieser 47 erkannt und 3 s gespart; in 19 weiteren Fällen hätte sie ein Ziel gewechselt, das
noch stand. Mit der doppelten Wirkzeit als Schranke wären es 15 erkannte, 7 s und 36 unnötige Wechsel. *Grund:* Die Schätzung
folgt dem Verlauf der LP, und ein Gegner fällt am Ende meist durch einen großen Treffer anderer. *Preis der Nullvariante:* diese
23 s über alle Mitschnitte.

**Prüfgrad:** Modell, Compile; im Kampf nicht beobachtet.

## Zielart ohne Tank und Heiler

**Vorgabe des Auftraggebers (04.11.2026), wörtlich:**
„da beim beastmaster kein tank bereitsteht und kein healer, ist das zielverhalten auf gegner mit niedrigen hp zu
priorisieren, egal wie die einstellungen der ui sind." Sein Grund, im selben Zug: „weniger gegener machen weniger
schaden, besser als möglichst viele gegner gleichmäßig runterzubringen, wie es damagedealer in gruppen machen, um
möglichst effizient zu sein." Seine Präzisierung (04.11.2026): „ich habe über beastmaster gesprochen, nicht über andere
jobs. der einzige job, bei dem das ebenfalls passen könnte, wäre der bluemage" – den Blaumagier als sein Vorschlag,
geprüft unter „Blaumagier (sein Vorschlag, geprüft; A526)“.

**Geltende Regel** (`DataCenter.DangerFirstAlone`, `EnemyDanger`, A525, A526, A541): Spielt er den Beastmaster oder den
Blaumagier und lebt neben ihm in der Gruppe kein Tank und kein Heiler (`DataCenter.NoTankNoHealerBeside`), greift RSR
unter den Gegnern, die eine Aktion erreichen kann, zuerst den an, dessen Gefahr je Sekunde im Verhältnis zu seinen LP am
größten ist (Regel von Smith, „Erfüllt eine andere Regel seinen Grund besser?“). Seine Treffer zählen über die Zeit, die
er kämpft, dazu ein GCD lang ein Vorwissen („Vorwissen und Kampfzeit“): die gemessene Gefahr seiner Art in diesem
Gebiet, sonst das Mittel der gemessenen Gegner des Kampfs; hat noch kein Gegner getroffen und hat keine Art einen Wert,
ordnet im Crucible das Blatt, sonst die LP in Punkten, wenigste zuerst. Seine eingestellte Zielart gilt dann nicht, auch ohne Option.
- *Gefahr je Sekunde eines Gegners* (`EnemyDanger.Rate`): der Schaden, den er der Gruppe – ihm, den Mitgliedern und
  seinem Begleiter – in diesem Kampf zugefügt hat, samt dem, was Barrieren davon schluckten (Konzept 13, „Der
  geschluckte Teil eines Treffers“), Auto-Attacken eingeschlossen, geteilt durch eine Zeit: für die Reihenfolge der Ziele
  die Zeit, die er kämpft („Vorwissen und Kampfzeit“), für die Leser, die den ankommenden Schadensstrom brauchen, die Zeit
  seit seinem ersten Treffer (*Zwei Zeiten*), je mindestens ein GCD; dazu ein angekündigter Treffer, sofort: ein Zauber auf ihn oder einer, der ihn
  erreicht, mit seiner gelernten Größe (Tabelle gezielter Treffer, Flächentabelle), verteilt auf die Restzeit des
  Zaubers; bei einem Gegner, der andere Gegner heilt, dazu der Schaden, den die Geheilten in der gewonnenen Zeit machen:
  geheilte LP je Sekunde mal ihrer Restzeit je LP (`GetCorrectedTTK`) mal ihrer Gefahr je Sekunde.
  - *Ein angekündigter Treffer zählt nur, wenn der Wirker vor dem Zauberende fallen kann* (A1391): Seine LP geteilt durch
    den ganzen Schaden je Sekunde, den die Gegner zusammen gerade verlieren, liegen unter der Restzeit des Zaubers. Sonst
    landet der Treffer trotz des Wechsels.
    - *Im Kampf:* Wirker mit 2.424 LP, eigener Schaden rund 91 LP/s, Zauber von 300 LP mit 3 s Rest: Er fällt erst nach
      27 s. Zählte der Treffer, sprängen die Einzelzielangriffe in den letzten Sekunden auf ihn und danach zurück, und der
      Gegner mit dem größten Vorrang fiele um diese GCDs später.
    - *Nach der Landung* zählt der Treffer als gemessener Schaden: Ein Gegner, der hart zaubert, steigt dann von selbst.
    - *Woran der eigene Schaden gemessen ist:* an der Restzeit jedes Gegners aus seinem Verlauf (`GetTTK`). Flächenangriffe
      zählen auf jedem Getroffenen, der Wert ist also eher zu groß; dann zählt der Treffer einmal zu oft, wie ohne
      diese Bedingung. Hat noch kein Gegner messbar verloren, zählt der Treffer ebenfalls.
    - *Umfang:* nur die Reihenfolge der Ziele. Schutz, Heilung und Gegenstände lesen den angekündigten Treffer weiter
      ganz, denn er kommt.
  - *Schaden über Zeit zählt mit* (A723): Das Spiel meldet die Ticks getrennt von den Treffern, je Träger als einen
    Wert für alle seine Schäden über Zeit. Trägt ein Mitglied genau einen gegnerischen Schaden über Zeit, gehört der
    Tick dem Gegner, der ihn gelegt hat; bei mehreren ist er keinem zuzuordnen und bleibt weg (A723). Grund: Im
    Elitekampf von Brett 1 am 11.11.2026 nahm er in Lauf 3 57 LP aus Treffern und 145 aus Gift – der Gegner, der
    vergiftet, stand mit einem Bruchteil seiner Gefahr in der Reihenfolge.
  - *Der Begleiter zählt mit* (A582): Treffer auf deinen Begleiter zählen wie Treffer auf dich. Gegner greifen auch ihn
    an, und lenkt eine Deckung die Treffer auf ihn, sähe RSR ohne ihn die Gefahr der Gegner kaum. Ein Gewicht nach
    seinem Bedarf ist geprüft und verworfen: Die Gefahr eines Gegners ist, was er austeilt, gleich wen es trifft
    (Konzept 21, K3, A660). Im Crucible lenkt Zähnefletschen alles, was dir galt, auf ihn; Messung und Beispiel: Konzept
    21, K3.
- *Vorwissen und Kampfzeit* (A582, A674, A1531): Die Gefahr eines Gegners für die Reihenfolge ist (Schaden bisher +
  Vorwissen × ein GCD) ÷ (Zeit im Kampf + ein GCD). Das Vorwissen ist eine Gefahr je Sekunde; es trägt allein, bevor er
  trifft, wiegt nach einem GCD noch die Hälfte und nach zehn Sekunden ein Fünftel.
  - *Zeit im Kampf:* seit er in der Gegnerliste steht und kämpft (Kampfkennzeichen), spätestens seit seinem ersten
    Treffer. Grund: Ab dem ersten Treffer gerechnet, zählt gerade der Gegner zu hoch, der eben zum ersten Mal traf – ein
    Treffer von 90 LP nach 10 s Kampf gälte als 36 LP je Sekunde, obwohl er bisher 9 brachte –, und die Einzelzielangriffe liefen jedem
    neuen Erstschlag nach. Verlässt er mit dir den Kampf, ohne zu fallen, endet seine Messung;
    kämpft keiner mehr oder wechselst du das Gebiet, enden alle (A1536).
  - *Vorwissen:* zuerst die Art – das Mittel der gemessenen Gegner desselben Namens in diesem Gebiet, in diesem Kampf und
    in früheren, je bis zu ihrem Fall –, sonst das Mittel der übrigen gemessenen Gegner des Kampfs, im Crucible je mit dem
    Verhältnis ihrer Blattwerte umgerechnet (größerer Wert aus Stärke und Intelligenz), wo das Blatt beide führt. Hat
    noch kein Gegner getroffen, gilt im Crucible das Blatt allein, außerhalb wenigste LP. Zählte ein Gegner ohne Treffer
    null, verlöre er gegen jeden gemessenen, auch einer, der die anderen stärkt und selbst erst spät trifft (Beispiel:
    Konzept 21, K3).
  - *Was zur Art zählt:* nur Gegner, die in der Gegnerliste standen; unsichtbare Helfer, die den Namen ihres Bosses tragen
    und je einmal treffen, blähten die Art sonst auf. Das Gebiet grenzt sie ein, weil derselbe Name in einem Inhalt
    anderer Stufe anders schadet. Die Messung eines Gefallenen endet mit seinem Fall und verdünnt sich danach nicht.
  - *Gewicht ein GCD:* derselbe kürzeste Zeitraum, über den eine Rate hier überhaupt gilt. Kleinere und größere Gewichte
    (1 und 5 s) liegen im Modell bei −5,0 und −2,7 % Schaden gegen −3,8 %; auf zehn Mitschnitte abgestimmt wird es nicht.
  - *Gemessen* (24.12.2026; 147 Crucible-Kämpfe mit mehreren Gegnern aus zehn Mitschnitten, je Kampf mit den Treffern jedes
    Gegners nachgespielt, Einzelzielschaden aus dem Kampf, Zielwahl je GCD): Schaden an dir und deinen Begleitern bis zum
    letzten Fall gegen die Rechnung ab dem ersten Treffer mit Schätzung nur für Ungemessene −3,8 % (90 %: −4,4 bis −2,7),
    in 74 Kämpfen weniger, in 3 mehr; bei 60 % deines Schadens −6,7 %, bei 160 % −3,3 %. „Wenigste LP zuerst“ +1,7 %, mit
    Kenntnis der künftigen Treffer −7,6 %. Annahmen: Ein Gegner, der länger lebt als im Mitschnitt, wiederholt sein
    Muster; Flächenschaden, Laufwege und Blattwerte bleiben außen vor.
  - *Zwei Zeiten:* Der heilende Begleiter (Konzept 01, *Der heilende Begleiter bleibt*), die Rate beim Halten (Konzept 21,
    K9) und der Wurf für den Begleiter (Konzept 21, K8) fragen, wie bald jemand fällt. Für sie zählt weiter die Zeit seit dem ersten
    Treffer: In der Summe überschätzt sie den Strom der nächsten 10 s um 34 %, die Kampfzeit um 13 % (9.143 Zeitpunkte) –
    zu früh gehalten kostet einen Einsatz, zu spät das Leben. Gegen den Riesen-Tunnelwurm (06.11.2026) gab sie nach zwei
    Treffern 89 LP je Sekunde, die Kampfzeit 44; gemessen waren 65 bis 80. Kardion folgt den maximalen LP der Angreifer
    (Konzept 01, Weiser) und liest diese Zahl nur bei Gleichstand.
- *Vorrang* = Gefahr je Sekunde ÷ Zeit bis zum Fall. Dein Schaden je Sekunde ist für alle Gegner derselbe und fällt aus
  dem Vergleich; es bleiben die LP, im Crucible geteilt durch den Zuschlag der Schwäche (`CrucibleBoard.FallSpeedup`,
  Konzept 21, K3, *Zeit bis zum Fall*). Bei gleicher Gefahr ist das „wenigste LP zuerst", mit der Schwäche der schneller fallende.
- *Wer einen anderen zurückholt* (A1443): Wirkt ein Gegner auf einen gefallenen Gegner, zählt zu seiner Gefahr der
  Schaden, den dessen zweites Leben brächte: dessen Gefahr je Sekunde (gemessen, sonst die seiner Art) mal der Zeit, die
  ihn zu fällen dauerte (volle LP durch den Schaden je Sekunde, den die Gegner zusammen verlieren), verteilt auf die
  Restzeit des Wirkens – nur, solange der Wirker noch vor dem Zauberende fallen kann, wie bei einem angekündigten Treffer.
  - *Im Kampf:* Zwei Lamien mit je 30 LP/s und 4.000 LP, dein Schaden 200 LP/s, eine ist gefallen: Raise (49287, 10 s
    Wirkzeit) brächte 20 s mal 30 LP/s = 600 LP Schaden zurück. Die wirkende Lamia mit 1.500 LP fällt in 7,5 s; ihre
    Gefahr zählt 30 + 60 = 90 LP/s, und sie geht vor einem Zyklopen mit 40 LP/s und gleich vielen LP. Mit 2.500 LP fiele
    sie zu spät und bleibt in ihrer Reihe.
  - *Woran erkannt:* Das Ziel des Wirkens ist eine tote Figur der Gegnerseite. Raise 49287 geht laut BossModReborn
    (e12406745, `MedusaPiece`) von der Lamia auf eine Lamia; ein Wirken auf einen gefallenen Spieler zählt nicht.
  - *Annahme:* Der Zurückgeholte steht mit vollen LP auf; kein Blatt nennt sie, kein Mitschnitt enthält ein beendetes
    Raise. Steht er mit weniger auf, ist der Zuschlag zu groß, und die Einzelzielangriffe gehen bis zu 10 s auf die Lamia statt auf
    einen gefährlicheren Gegner; das Raise entfällt in jedem Fall.
  - *Verhältnis zur Unterbrechung:* Soul Crush stoppt das Raise sofort (Konzept 21, K4) und geht vor; danach wirkt
    niemand mehr, und der Zuschlag endet mit dem Wirken.
  - *Optionen:* (0) kein Zuschlag – die Lamia steht in der Reihe ihres eigenen Schadens, und ohne Seelen-Begleiter schlägt
    die Zurückgeholte ein zweites Leben lang zu; (a) die LP des Zurückgeholten als geheilte LP, erst wenn er steht –
    dann ist nichts mehr zu verhindern; (b) gebaut. Preis von (b): ein Zielwechsel, sobald ein Raise beginnt, das zu verhindern ist.
- *Wechsel nur über der Messunsicherheit:* Der Gegner, den er gerade angreift, bleibt, bis ein anderer sicher dringender
  ist: dessen Vorrang abzüglich seiner Unsicherheit über dem eigenen zuzüglich dessen. Die Unsicherheit ist 1/√n bei n
  Treffern (relative Streuung einer Zählung), seine eigenen und die seines Vorwissens zusammen; die eines angekündigten
  Treffers ist null. Im Nachspiel („Vorwissen und Kampfzeit“) kostet die Schwelle keinen Schaden und spart jeden
  sechzehnten Wechsel (4,30 statt 4,58 je Kampf).
- *Ablesbar:* `DefenseTrace.log` schreibt jeden Wechsel der Führung, höchstens einmal je GCD:
  „targeting by danger: … first, … per second over … HP".
- *Wann sie nicht gilt:* Lebt ein Tank oder ein Heiler neben ihm, gilt wieder seine Zielart; ein Blaumagier neben ihm
  zählt in der Rolle seiner Mimikry („Die Rolle eines Gruppenmitglieds: Blaumagier nach Mimikry“). Für alle anderen Jobs
  ordnet die Zielart, die er in der Oberfläche wählt, die Einzelzielangriffe ohne DoT (seine Präzisierung vom
  16.10.2026, „Wahl des DoT-Ziels“).
- *Was vorgeht:* eine Zielart, die ein anderes Plugin über IPC setzt (AutoDuty, PvP-Modus), ein Befehl mit Zielart, die
  eigene Sortierung einer Aktion (etwa Bewegung), die DoT-Verteilung („Wahl des DoT-Ziels“), die Stopmarker und die
  Gegner mit Vorrang. Flächenangriffe wählen weiter das Ziel mit den meisten Treffern. Bei Gleichstand ordnet die
  Zielart, und solange diese Regel gilt, ihre Reihenfolge: Von zwei Zielen mit gleich vielen Treffern wird das mit dem
  größeren Vorrang gewählt (`FindTargetByType` über `EnemyDanger.Compare`, auch am Boden).
- *Warum Punkte, nicht Prozent:* Weniger Gegner heißt: den zuerst, der am wenigsten Schaden bis zum Tod braucht. Das
  sind seine LP in Punkten; ein Boss bei 10 % hat meist mehr als ein voller Gegner aus dem Rudel.
- *Warum „neben ihm":* Sein Grund ist, dass niemand die Gegner hält und niemand heilt. Ein toter Tank oder Heiler hält
  und heilt nicht; einer, der lebt, tut es, und dann trägt sein Grund nicht.
- *Lage, die er spielt* (sein Mitschnitt vom 04.11.2026): keine Gruppe (keine Zeile 11), Kupferglocken-Mine und offene
  Welt allein; das Protokoll meldet „no healer alive, an enemy attacks you". Ein Beastmaster kann zwar mit einer Gruppe
  ohne Stufenbeschränkung in Inhalte (eorzeantavern, Gemeinschaftsquelle); dann gilt mit Tank oder Heiler seine Zielart.

**Erfüllt eine andere Regel seinen Grund besser?** (seine Frage vom 05.11.2026: „die entscheidung wenigste hp zuerst
hatte einen grund. wenn der grund bei anderer entscheidung besser erfüllt wird, wäre das möglich. ist dem so?") Ja.
- *Sein Grund:* weniger Schaden. „Wenigste LP zuerst" erreicht ihn über die Zahl der Gegner: Es lässt die meisten
  Gegner am schnellsten fallen. Das ist der kleinste Schaden nur, wenn alle Gegner gleich hart treffen.
- *Die bessere Regel:* zuerst der Gegner mit dem größten Schaden je Sekunde im Verhältnis zur Zeit bis zu seinem Fall
  (Regel von Smith, Ablaufplanung: Sie macht die Summe aus Schaden je Sekunde mal Lebensdauer über alle Gegner am
  kleinsten). Bei gleichem Schaden aller Gegner ist sie „wenigste LP zuerst"; treffen sie verschieden hart, ist sie
  bei bekannter, gleichbleibender Gefahr besser, nie schlechter. Gemessen wird der Mittelwert der Vergangenheit; ein
  Gegner mit einem einzelnen frühen großen Treffer oder ein geschätzter Wert kann die Reihenfolge schlechter machen als
  „wenigste LP“. Das Vorwissen dämpft einen einzelnen Treffer, die Wechselschwelle begrenzt den Rest, beide heben es nicht auf.
- *Im Kampf, sein Tod in Sägerschrei (04.11.2026, gemessen):* Myrmidonen-Wache etwa 23 bis 39 LP/s bei 606 LP, sechs
  Soldaten je 3 bis 7 LP/s bei 227 LP, Myrmidonen-Marschall 39 LP/s bei 2.424 LP, die Prinzessin 30 LP/s bei 25.452 LP.
  „Wenigste LP" schlägt erst die sechs Soldaten (je etwa 2,5 s), die Wache trifft so rund 15 s länger; die bessere Regel
  schlägt erst die Wache (etwa 7 s). Gerechnet, nicht gemessen: etwa 250 LP weniger Schaden, ein Zehntel seiner LP; er
  starb bei 135 LP.
- *Gegenthese 1 – zu Beginn ist der Schaden je Gegner unbekannt:* Ohne Messung gilt das Vorwissen unter
  „Vorwissen und Kampfzeit“; ein angekündigter Treffer, den sein Fall noch verhindert, zählt sofort. Teilweise
  widerlegt: Außerhalb des Crucible und ohne gemessene Art ordnet die Regel ohne Messung wie „wenigste LP“, also nie
  schlechter. Mit gemessener Art oder nach dem Blatt ordnet eine Schätzung; sie kann die Reihenfolge schlechter machen
  als „wenigste LP“ (*Die bessere Regel*), und die Wechselschwelle begrenzt das nur im Rahmen ihrer Unsicherheit.
- *Gegenthese 2 – Messrauschen lässt das Ziel springen:* Gewechselt wird nur, wenn der Unterschied über der
  Messunsicherheit liegt. Widerlegt.
- *Gegenthese 3 – ein Gegner, der lädt und spät hart trifft, wirkt harmlos:* Teilweise: Seine Ankündigung zählt, solange
  sein Fall den Treffer noch verhindert; sonst zählt der Treffer erst, wenn er gelandet ist.
- *Gegenthese 4 – Wechsel kosten Laufwege:* Kandidaten sind nur Gegner in Reichweite der Aktion.
- *Seine Präzisierung des Grundes* (05.11.2026):
  „wenigste hp zuerst hatte hintergrund, dass besiegte gegner keinen schaden mehr machen, spieler sicherer ist. wenn ein
  heilergegner andere gegner heilt und so diese länger leben, machen sie mehr schaden, damit größeres risiko für
  spieler. wenn ein gegner besonders viel schaden macht, gefährdet er auch. das ist ein abwägen, was aktuell am
  sinnvollsten ist, was optimal den spieler schützt." Maß ist also der Schutz des Spielers, im Augenblick neu abgewogen.
  Die Regel rechnet deshalb als Gefahr eines Gegners: seinen eigenen Schaden je Sekunde, angekündigte Treffer sofort;
  bei einem Heiler dazu den Schaden, den die Geheilten durch die längere Lebenszeit machen (geheilte LP durch deinen
  Schaden auf ihnen, mal ihr Schaden je Sekunde), gemessen an seinen Heilungen. Ein Wiederbeleber zählt dazu den
  Schaden, den der Zurückgeholte in seinem zweiten Leben machte („Wer einen anderen zurückholt“). Treffer auf deine
  Begleiter zählen mit („Der Begleiter zählt mit“).
- *Gilt* nach seiner Bedingung für Beastmaster und Blaumagier ohne lebenden Tank und Heiler (A541).
- *Ausgeliefert, und nichts ändert sich?* Wenn nur ein Gegner in Reichweite der Aktion steht: Dann wählt die Regel, was
  seine Zielart wählte, und die Spurzeile zeigt keinen Wechsel der Führung. Und wenn Flächenangriffe den Kampf tragen:
  Sie wählen nach der Zahl der Treffer, die Regel ordnet dort nur bei Gleichstand.
- *Grenzen:* Ein Wiederbeleber zählt erst mit Zuschlag, wenn er wirkt; vorher weiß RSR nicht, dass er es kann. Eine
  Wiederbelebung ohne Wirkbalken oder ohne den Gefallenen als Ziel erkennt die Regel nicht.

**Was im Kampf anders wird:** In einem Rudel aus fünf Gegnern fällt zuerst der, dessen Gefahr je Sekunde im Verhältnis
zu seinen LP am größten ist; ohne Messung nach dem Vorwissen („Vorwissen und Kampfzeit“), außerhalb des Crucible ohne
gemessene Art der schwächste. Mit jedem toten Gegner schlägt einer weniger auf ihn ein; ohne die Regel gingen
Einzelzielangriffe nach seiner Zielart, bei „High HP" auf den stärksten. Flächenangriffe treffen weiter alle. Gegen
einen Boss allein ändert sich nichts.
- *Preis:* Wechselt das Ziel mit jedem Tod, verliert ein Nahkämpfer Weg zum nächsten, wenn der nicht schon in seiner
  Reichweite steht (Gegenthese 4). Sonst kostet die Reihenfolge keinen Schaden, solange ein Einzelzielangriff auf jedem
  Ziel denselben macht (Schluss; DoTs ordnet „Wahl des DoT-Ziels“); eine Schwäche im Crucible ändert das (Konzept 21,
  K1).
- *Anfreunden:* Es sucht sein Ziel selbst (A1); die Zielart ordnet nur, wenn mehrere Bestien zugleich fällig sind.

**Optionen und Abwägung im Kampf:** (0) Nullvariante: seine eingestellte Zielart – bei „High HP“ fällt zuerst der
stärkste, und im Rudel schlagen alle Gegner länger auf ihn. (A) „Wenigste LP in Punkten zuerst“ (seine Vorgabe vom
04.11.2026): in Sägerschrei erst die sechs Soldaten, die Wache trifft rund 15 s länger. (B) Gebaut: Vorrang nach Gefahr
je Sekunde durch LP, gewechselt nur über der Messunsicherheit. (C) Wie (B), aber ohne Wechselschwelle: Das Ziel spränge
mit dem Messrauschen. (D) Für alle Jobs: von ihm verworfen (*Gegenposition, geprüft*). Stärke von (B): Sie erfüllt
seinen Grund – Schutz des Spielers – besser; gegen das Rudel in Sägerschrei gerechnet rund 250 LP weniger Schaden.
Schwäche: Eine Schätzung kann schlechter ordnen als (A). Chance: Angekündigte Treffer zählen sofort. Bedrohung: ein
Gegner, der spät und ohne Ankündigung hart trifft. Bei bekannter, gleichbleibender Gefahr ist (B) nie schlechter als (A), ohne Messung außerhalb
des Crucible gleich; (0) hält niemanden, (C) verliert Schläge an Wechsel. Es überwiegt (B).

**Blaumagier (sein Vorschlag, geprüft; A526):**
- *Wo dieselbe Lage:* Allein in der offenen Welt oder beim Lernen von Zaubern in einem Inhalt: kein Tank, kein
  Heiler, das Rudel schlägt auf ihn. Mit „Aetheric Mimicry: Tank" und
  Mighty Guard ist er selbst der Tank; auch dann nimmt jeder tote Gegner Schaden von ihm.
- *Wo nicht:* In einer Gruppe mit Tank oder Heiler, auch mit Blaumagiern in deren Mimikry (eine Gruppe nur aus
  Blaumagiern), gilt seine Zielart: Ein Tank hält die Gegner. Ohne die Mimikry zählte der Blaumagier-Tank der Gruppe
  nicht, und die Regel griffe, wo sein Grund nicht trägt.
- *Masked Carnivale:* Die Stufen geben die Gegner vor. Manche reagieren auf den Tod eines anderen; welche, kennt RSR
  nicht, und das gilt für jede Zielart gleich. Gegen einen Gegner allein ändert sich nichts.
- *DoTs und Flächen:* Song of Torment, Bad Breath und die übrigen DoTs ordnet „Wahl des DoT-Ziels“; Flächen treffen
  weiter das größte Rudel.
- *Kein Defekt?* Sein Grund trägt beim Blaumagier allein ebenso. *Option falsch?* Nur, wo ein Blaumagier-Tank neben
  ihm hält; das fängt die Mimikry. *Ausgeliefert, und nichts ändert sich?* Wenn er den Blaumagier nur in Gruppen oder in
  Stufen mit einem Gegner spielt; dann bleibt seine Zielart, und die Spurzeile sagt es.

**Gegenposition, geprüft:** *Für alle Jobs:* von ihm verworfen (seine Präzisierung vom 04.11.2026); für
Einzelzielangriffe gilt seine Zielart.

**Spur:** Wechselt die Regel zwischen „gilt" und „gilt nicht", schreibt RSR eine Zeile ins `DefenseTrace.log`; die
Zustandszeile des Beastmasters nennt es ebenfalls.

**Prüfgrad:** statisch am Code; Compile über die CI. Im Kampf: Im Rudel greift er den Gegner mit dem größten Vorrang an,
ohne Messung und ohne gemessene Art außerhalb des Crucible den mit den wenigsten LP; die Spurzeilen nennen, ob die Regel
gilt, und jeden Wechsel der Führung.

## Die Rolle eines Gruppenmitglieds: Blaumagier nach Mimikry

*Was gilt (A559):* Jede Frage nach der Rolle eines Gruppenmitglieds – lebt ein Heiler, wer ist Tank, wem gilt ein
Tankbuster, wen heilt RSR zuerst, wem gibt ein Heiler seine Karte – geht über `IsJobCategory`, und dort zählt ein
Blaumagier in der Rolle seiner Mimikry (Status „Aetheric Mimicry: Tank" oder „: Healer"), ohne Tank- oder Heiler-Mimikry
als magischer Fernkämpfer. Für den Spieler selbst gilt dasselbe über `DataCenter.Role`. Gilt für jeden Job und jede
Regel, die nach einer Rolle fragt, auch wenn sie eine ganze Liste nach Rollen trennt (`GetJobCategory`) oder nach dem
Spieler fragt (`PlayerJobCategory`, A1694).

*Begründung:* Nach der Job-Rolle allein wäre ein Blaumagier immer Damage Dealer. Läse nur eine Regel die Mimikry, gälte
ein Mitspieler unter „Aetheric Mimicry: Healer" als Damage Dealer: Ein Tank oder Damage Dealer unter RSR öffnete seine
Abwehr bei jedem Angriff („Without a living healer …"), Heilungen warteten nicht auf ihn, und ein Blaumagier-Tank gälte
weder für die Heilreihenfolge noch für Tankbuster als Tank.

## Gegner mit Stacheln

*Was gilt (A571, A588):* Ein Gegner mit einem Zustand, dessen englischer Wirktext seine Angreifer treffen lässt, ist kein
Ziel eines Angriffs, den der Zustand trifft, solange er steht. Der Text nennt beides:
- *Dass er trifft:* „damage to attackers" (auch „damage to and slowing down attackers", Stacheln), „countering … attacks"
  und „counter damage" (Gegenangriff), „sustained damage back to its source" (Rückgabe), „reflected back" oder
  „Reflecting …" mit „attacks", „magic", „caster" oder „dealer" (Rückwurf). „Doom … counter reaches zero" ist kein
  Gegenangriff und zählt nicht.
- *Von welcher Seite:* „Attacks from the sides and rear are turned back on the attacker." (Status 2538 „Strong of Shield“ und 2539
  „Stronger Together“, Hänsel und Gretel in „Der Turm, Paradigmenbrecher“; xivapi v2, 31.12.2026) wirft nur Angriffe von Seite und
  Rücken zurück, „for high damage“ (consolegameswiki, „The Tower at Paradigm's Breach“, wörtlich gelesen 31.12.2026). Von vorn bleibt
  der Gegner Ziel. Stehst du neben oder hinter ihm, geht kein Angriff auf ihn, auch keiner ohne Abklingzeit – anders als bei
  „Gegner, die deine Seite pariert“, wo der Schlag nur verpufft. *Preis:* Ein Nahkämpfer an seinem Rücken macht nichts, bis er
  vor ihm steht; er behält dafür seine LP. Die Seite folgt den Diagonalen seiner Blickrichtung wie bei „Gegner, die deine Seite
  pariert“, und eine Fläche, die ihn träfe, fällt ebenso aus. Upstreams Einstellung für Hänsel und Gretel sperrt ihn in dieser
  Instanz nur unter 2538; unter 2539 und in jedem anderen Inhalt trägt ihn der Wirktext.
- *Welche Angriffe:* Nennt der Satz „physical", trifft er physische Angriffe; „magic" oder „-aspected" magische;
  „ranged" Angriffe aus der Ferne; sonst jeden.
- *Welche Art ein Angriff ist*, entscheidet jede Aktion für sich (A1335), nach dem Wert `AttackType` des Aktionsblatts:
  5 ist magisch; 1 bis 4 und −1 (die Art der Waffe) sind physisch; 0, 6 und 8 sagen es nicht, dann gilt die Art des
  Jobs. Der Blaumagier ebenso, nach der Art jedes Zaubers. Eine Aktion, deren Wirktext keinen Schaden nennt
  (Herausforderung, Reflexion, Stumpfsinn, Zermürben, Unterbrechung, Betäubung), ist kein Angriff.
- *Die Art des Jobs* (`ClassJob`): Kriegerdisziplinen (`ClassJobCategory` 30, auch der Beastmaster) greifen physisch an,
  Magierdisziplinen (31) magisch. *Aus der Ferne* ist jeder physische Angriff von Barde, Maschinist und Tänzer, dazu die
  physischen Aktionen von Rotmagier und Blaumagier mit mehr als Nahkampfreichweite; Engagement (Nahkampfreichweite, Aktionsblatt
  16527) ist keiner. Bei Tanks und Nahkämpfern ist es ihr
  physischer Fernangriff (A1424, das Kennzeichen `MeleeRangedAttack` der Aktion): Shield Lob, Tomahawk, Lightning Shot,
  Piercing Talon, Throwing Dagger, Enpi, Writhing Snap; Harpe und Unmend sind magisch. Magier und Heiler greifen mit Zaubern
  nicht „aus der Ferne“ an.

*Was daraus im Kampf folgt (A1335):*
- *Kein Ziel seiner Hauptangriffe:* Wirft ein Gegner die Art deines Jobs zurück, fehlt er in der Gegnerliste. Eine Aktion
  anderer Art, die er nicht zurückwirft, trifft ihn trotzdem, wenn er schon dein Ziel ist und kein anderer Gegner in
  Reichweite steht: Ein Ninja unter Needles Out behält Raiton, ein Paladin Holy Spirit. Ein Wechsel auf ihn für einen
  solchen Angriff bleibt aus, weil der Auto-Angriff deinem Ziel folgt und den Rückwurf auslöste.
- *Ziel, aber nicht für jede Aktion:* Wirft er nur die andere Art zurück, greift dein Job ihn an, und nur die Aktionen
  dieser Art lassen ihn aus, auch als Fläche: Ein Paladin schlägt einen Gegner mit magischem Rückwurf und hält Holy
  Spirit zurück.
- *Ohne Schaden immer:* Spott, Unterbrechung, Betäubung und Schwächung erreichen ihn. Ein Tank holt einen Gegner mit
  Stacheln vom Heiler zurück, und Reflexion mindert seinen Raidwide.

*Belege:* 27 Mitschnitte, jeder Treffer einer Spieleraktion mit seiner Schadensart (drittes Byte der Wirkung): Alle
Aktionen mit `AttackType` 5 trafen magisch (rund 211.000 Treffer, ein einziger bei der Beschwörung Ifrits physisch),
alle mit −1 physisch – Hieb, Stich oder Schlag nach der Waffe –, auch Fleche, Contre Sixte, Corps-a-corps und Engagement
des Rotmagiers; keine Aktion mit dem Wert 0 traf mit Schaden. Treffer von Fahrzeug- und Umgebungsaktionen tragen keine Art. Der Rückwurf „ranged attacks“ (Veil
of the Whorl 478) trifft physische Fernangriffe: Bei Leviathan trägt der Kopf 478 und der Schwanz Mantle of the Whorl
477 („Reflecting damage dealt by magic attacks."), und Magier und Heiler schlagen den Kopf, Fernkämpfer den Schwanz
(consolegameswiki, „The Whorleater (Hard)", wörtlich gelesen 16.12.2026); Upstreams Kampfregel für Leviathan sperrt 478
nur für physische Fernkämpfer und 477 nur für Magier und Heiler. Ice Spikes 1307 und 1720 nennen den Rückwurf als
„deal ice damage to the attacking opponent" nach „physical damage"; das Muster erfasst sie seit A1335, physisch, und
trifft am ganzen Statusblatt (5850 Zeilen, xivapi v2) sonst nichts Neues.

*Rückwurf, gemessen* (The Whorleater, schwer, 09.12.2026, alle Spieler): Der Zustand 477 warf jeden der elf Zauber zurück, die
trafen (Beschwörer, Weißmagier), und keinen von 196 physischen Treffern. Der Zustand 478 warf 22 von 22 Treffern des Tänzers
zurück, auch den Auto-Angriff, und keinen von 64 Zaubern (Schwarzmagier, Beschwörer, Gelehrter) und 95 Nahkampftreffern
(Samurai, Revolverklinge). Ein Rückwurf kostete Tänzer, Beschwörer und Weißmagier 8 bis 9 % ihrer maximalen LP, den Tank bei
seinem einzigen 4 %. Dieser eine traf Lightning Shot der Revolverklinge: Es zählt der Angriff, nicht der Job. Bei den anderen
sechs Fernangriffen der Nahkämpfer ist es daraus geschlossen [Schätzung]. Uncoiled Fury und Fire's Reply, die 20 Yalm weit
reichen, aber auch im Nahkampf fallen, bleiben ausgenommen, weil unbelegt ist, ob sie zurückkommen.
*Preis (A1424):* Steht der Tank oder Nahkämpfer außer Reichweite vor einem solchen Gegner, fällt der Fernangriff aus, bis er
herangekommen ist oder ein anderer Gegner in Reichweite steht.

*Unbelegt:* ob eine Aktion ohne Schaden den Rückwurf auslöst. Die Texte nennen Schaden („damage dealt by …“, „upon taking
damage“) oder nur Angreifer („to attackers“). Preis, wenn ja: ein Rückwurf je Spott, Unterbrechung oder Schwächung, gegen
einen Gegner am Heiler, einen durchgehenden Zauber oder zehn Prozent mehr Schaden an der Gruppe.

*Optionen (A1335):* (0) Die Art nach dem Job, wie A588: Magier und Heiler greifen bei Leviathan weder Kopf noch Schwanz
an; Holy Spirit läuft in den magischen Rückwurf; kein Tank verspottet einen Gegner mit Stacheln. (A) Gebaut: je Aktion.
(B) Nur die Zuordnung „aus der Ferne“ berichtigen: behebt Leviathan, lässt die beiden anderen Lagen offen. (C) Die Art
nur aus dem Wirktext („unaspected“, „physical“): Waffenfertigkeiten nennen sie nicht. Stärke von (A): richtig für jeden
Job ohne Jobliste. Schwäche: Der Auto-Angriff bleibt außerhalb der Regel. Bedrohung: ein Wechsel auf den Gegner nur für
eine Aktion anderer Art; beseitigt durch die Bedingung „schon dein Ziel“.
*Falsifikation:* (1) „Kein Defekt, die Leviathan-Regel deckt es“: Sie sperrt nur, was gesperrt gehört; die Stachelregel
sperrte dazu den Kopf für Magier. (2) „Option falsch, der Wert im Blatt ist unzuverlässig“: am Mitschnitt widerlegt
(oben); die Äxte des Beastmaster tragen −1, nicht 0. (3) „Ausgeliefert, und nichts ändert sich“: Ohne eigene Liste der
Gegner, die irgendeine Art zurückwerfen, sähe Holy Spirit den Gegner weiter nur in der Gegnerliste; die Zielprüfung jeder
Aktion und die Flächenprüfung lesen diese Liste, der Spott nimmt seine Kandidaten auch aus den Gegnern mit Stacheln.

*Bannen:* Eine Aktion, die genau diesen Zustand entfernt (Quelling Wave des Beastmaster auf Blaze Spikes und
Ice Spikes; „Vorteile bannen: welche das Spiel entfernen lässt“), darf ihn wählen; Bannen geht vor Meiden, weil es die Stacheln für alle beendet. Sie erreicht ihn, obwohl
er nicht in der Gegnerliste steht: Die Prüfung, ob eine Aktion ein Ziel erreicht, lässt einen Gegner mit Stacheln zu,
wenn die Aktion jeden seiner Zustände entfernt, die ihre eigene Art zurückwerfen (`ActionTargetInfo.TurnedBackBy`);
trägt er einen weiteren, den sie nicht nennt, träfe dessen Rückwurf sie, und sie wählt ihn nicht. Das
gilt auch für ein Ziel, das die Rotation oder der Spieler vorgibt, und für den Einsatz als Schaden ohne Prüfung des
Zustands. *Unbelegt:* ob der Treffer, der die Stacheln entfernt, selbst noch ihren Rückwurf auslöst; Preis, wenn ja: ein
Rückwurf statt einem je Schlag, bis sie ablaufen. Seine Zauber zählen weiter für Flächen und Tankbuster (A566). RSR
schreibt je gemiedenem Gegner eine Zeile ins `DefenseTrace.log` („target: X left alone“), mit Namen und Id des ersten
seiner Zustände, der deine Angriffsart zurückwirft, den Arten, die er trifft, deinen und seiner Restzeit; derselbe
Gegner bekommt eine weitere erst, nachdem kein Gegner mehr gemieden wurde. Einstellung „Do not attack enemies whose
spikes damage their attackers", ab Werk an; aus greift RSR ihn an wie jeden Gegner. Die Regel gilt in PvE und PvP gleich
(A755).

*Stacheln sind keine Unverwundbarkeit:* Upstreams eingebaute Liste unverwundbarer Zustände
(`StatusLists.InvincibleStatus`, gemessen 19.12.2026) führt Needles Out 5145, Paralyzing Spikes 5434 und Blaze Spikes
5465. Zählten sie als unverwundbar, fiele ein Gegner darunter vor der Stachelprüfung aus jeder Liste: Quelling Wave
fände ihn nie, und mit der Einstellung aus griffe RSR ihn nicht an, obwohl ihr Text sagt „Off: RSR attacks it and takes
the damage it returns". Ein Zustand, dessen Wirktext Angreifer trifft (Muster unter *Dass er trifft*), zählt deshalb
nicht als unverwundbar, solange er nur aus der eingebauten Liste kommt (`StatusHelper.IsListedInvincible`); einen, den
der Spieler selbst einträgt, zählt RSR wie eingetragen. Der Gegner nimmt Schaden – sonst bräuchte er keinen Rückwurf –,
und wer ihn schlägt, bekommt ihn zurück: Das beantwortet die Stachelregel mit ihrer Einstellung. Die Liste bleibt
editierbar. Der Sahagin piece mit Paralyzing Spikes bleibt unabhängig davon gesperrt, solange Ymir lebt und die
Einstellung „Crucible of the Unbroken - Ymir logic" an ist (`EncounterImmunity`). Dieselbe Klasse sperrt in the Ghimlyt
Dark den Schola colossus rubricatus (BNpcName 7887, xivapi v2, 23.12.2026; A1295), während er Self-detonate (14574, 35 s)
wirkt: Ein Verbündeter vernichtet ihn dann mit einem Limit Break, jeder Angriff der Gruppe auf ihn ist verloren (zwei
Guides, nur als Zusammenfassung der Suche gelesen). *Verworfen* für die Stachelregel: die drei Ids aus der
eingebauten Liste streichen – Upstream kann den nächsten Stachelzustand dort eintragen, und jede Streichung ist eine
Fork-Zeile in Upstreams Datei; die Unverwundbarkeit vor der Stachelprüfung belassen und nur die Reihenfolge tauschen –
ein wirklich unverwundbarer Gegner mit Stacheln käme in die Stachelliste, und das Bannen träfe ein Ziel ohne Schaden.

*Rückgabe (A755):* „Inflicting a portion of sustained damage back to its source" trägt als Zustand eines Gegners nur
Nebula in PvP (3051; Wirkung und Betrag: Konzept 25, „PvP: Einschränkungen“). Dieselbe Formulierung führen
Spielerzustände in PvE (Vengeance 89, Damnation 3832), Wuk Lamats Rollenspiel-Zustände Br'aax Pulse (3784) und Blood of
the Br'aax (4170, BossModReborn `TakingAStand.cs`) und Schiltron (3631, Herkunft unbelegt). Das Textmuster trifft sie
(A755); ohne es schlüge RSR in PvP gegen Nebula weiter und nähme mit jedem Angriff den Rückwurf. Welche Angriffe sie
trifft, nennt der Text nicht; sie zählt deshalb für jeden. Statusblatt, xivapi v2, 13.11.2026.

*Im Kampf (A588):* Im Drachen-Kampf von Brett 5 legt sich der barbmole piece „Needles Out" an („Damage taken is reduced
while countering physical attacks"; BossModReborn 27be42256: „reflect with a stacking bleed when attacked"). Das Textmuster
trifft nicht nur „damage to attackers"; träfe es nur dies, schlüge der Beastmaster ihn weiter und sammelte Blutungen. Er meidet
ihn. Bannen lässt sich Needles Out nicht (A1679, „Vorteile bannen: welche das Spiel entfernen lässt“). Quelling Wave ist ein Zauber (`AttackType` 5,
magisch), den der physische Gegenangriff nicht trifft; als Schaden geht sie auf ihn nur, wenn er schon dein Ziel ist und kein anderer Gegner in
Reichweite steht, wie jeder Angriff fremder Art. Grund für die Enge: Dein Begleiter folgt deinem
Ziel (Brett 1, 05.11.2026: 202 von 221 seiner Treffer auf deinem aktuellen Ziel, nach einem Wechsel binnen 0 bis 1,7 s,
zweimal 4 bis 6 s) und nimmt in dieser Zeit den Gegenangriff auf seine Schläge.

*Belege:* Statusblatt (xivapi v2, 05.11.2026): Blaze Spikes 197, 4579, 5465; Ice Spikes 198 („sometimes slowing"),
2528; Shock Spikes 199, 2406 („sometimes stunning"), 2263; Paralyzing Spikes 5434; Veil of the Whorl 1724. Im Crucible
legen sie sich drei Gegner mit eigener Aktion an (`XBMBattleDetailAction`, Ziel „Self"): snoll piece (Ice Spikes 2528),
drake piece (Blaze Spikes 5465), Sahagin piece (Paralyzing Spikes 5434). Upstream führt 5465 und 5434 in der Liste unverwundbarer
Zustände (5465 seit 30.09.2026, A229; 5434 dazu in der Ymir-Regel, `EncounterImmunity`). Daedalus 74659a6 im Feld (v0.1.112): ein
Beastmaster schlug den drake piece durch Blaze Spikes und starb am Rückwurf. Gegenangriff und Rückwurf (A588, xivapi
v2, 05.11.2026): jeden Angriff Freezing, Burning, Cutting, Burying, Drowning, Shocking und Unrelenting Counter (948 bis
954), Chiten 1240, Wreath of Ice 4316, Perfect Defense 5376 und 5377, Retaliation 2184; physische Needles Out 5145,
Repelling Spray 555 und 557, Push Back 870, Counter 519; magische Repelling Spray 342, 556 und 558, Reflect 518, 1649
und 2337, Mantle of the Whorl 477, Magitek Field 2166, Fire-, Ice- und Lightning Convergence 1275 bis 1277 („-aspected");
aus der Ferne Veil of the Whorl 478. Quelling Wave: `ActionCategory` 2 („Spell"), `AttackType` 5 (Aktionsblatt 44900).

*Begründung:* Der Rückwurf trifft mit jedem Schlag sicher; in PvE nennt kein Blatt, wie viel. Warten, bis die Stacheln
ablaufen oder gebannt sind, kostet Schaden und damit Kampfzeit, in der der Gegner weiter angreift; der Rückwurf kostet
LP mit jedem eigenen Schlag, sicher – Sicherheit vor Schaden, solange Stacheln nicht den ganzen Kampf stehen (Gegenthese
1). Die Erkennung am Wirktext statt an einer Liste deckt jeden Zustand, dessen Text eines der Muster trägt, auch einen
künftigen; einen Zustand mit anderer Formulierung erst, wenn das Muster ihn kennt.

*Verworfen:* (a) Upstreams Liste um 2528 und die übrigen ergänzen: ein neuer Stachelzustand fehlte wieder, und das
Bannen bliebe blockiert. (b) Den Gegner nur nach hinten reihen: Der einzige Gegner mit Stacheln würde weiter geschlagen
– genau Daedalus' Feldfall. (c) In PvE den Rückwurf messen und gegen eine Schwelle wägen: eine Zahl ohne Herleitung, den
Betrag je Schlag nennt dort kein Blatt. In PvP nennt ihn das Blatt, und dort wägt RSR (Konzept 25, „PvP: Einschränkungen“). (d) „Radiant Shield" 313
(„Increasing physical damage taken by attackers") und Arm's Length 2172 („Weakening enemies when attacked") mitnehmen:
Sie schwächen den Angreifer, sie fügen ihm keinen Schaden zu; die Einstellung nennt Schaden, und ihr Text bindet. (e)
Elementbezogene Rückwürfe („-aspected") nach dem Element jedes Zaubers trennen: Sie zählen für jeden magischen Angriff.
Preis: Ein Zauber anderen Elements bleibt dort aus, obwohl er nicht zurückgeworfen würde.

*Gegenthese 1:* Dauerhafte Stacheln halten den Kampf an. Teilweise widerlegt: Die bekannten legt sich der Gegner mit
einer eigenen Aktion an, und eine Aktion, die sie entfernt, bleibt erlaubt; die Spurzeile sagt, warum RSR wartet, und mit
der Einstellung oder einem eigenen Schlag greift der Spieler an. Es bleibt: Gegen Stacheln ohne Ablauf und ohne Bannen
steht RSR, bis er eingreift.
*Gegenthese 2:* Ein Tank, der nicht schlägt, verliert die Feindseligkeit. Teilweise widerlegt: Fähigkeiten ohne Schaden
bleiben ihm, und RSR verspottet auch einen Gegner mit Stacheln, der einen anderen angreift. Es bleibt: Wer weiter schlägt – ein Spieler, der Stacheln nicht meidet, oder der Begleiter
eines Beschwörers –, kann sie ziehen; Preis: die Angriffe des Gegners auf ihn, solange die Stacheln stehen, nicht nur
ein Treffer. Für ein ganzes Rudel um den Tank gilt die Lage unter „Gegner, die keine Fläche treffen darf“.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Das Bannen fände den Gegner weiterhin nicht, weil die Gegnerliste
ihn ausschließt. Sie hielte ohne zwei Konstruktionen: Die Prüfung, ob eine Aktion ein Ziel erreicht, ließe nur Gegner
der Gegnerliste zu (`CanUseTo`), und Upstreams Unverwundbarkeitsliste nähme Blaze Spikes und Needles Out vor der
Stachelprüfung aus. Widerlegt mit beiden: Gegner mit Stacheln stehen in einer eigenen Liste, aus der nur Aktionen
wählen, die jeden ihrer Stachelzustände entfernen, und dieselbe Bedingung lässt sie in der Prüfung des Ziels zu; ein
Stachelzustand aus der eingebauten Liste macht nicht unverwundbar („Stacheln sind keine Unverwundbarkeit“). Ob das Spiel
den Zustand bannt, wenn der Gegner mehrere positive Zustände trägt, bleibt unbelegt (*Im Kampf*).

## Gegner hinter einem Energiefeld

*Was gilt:* Trägt ein Gegner Energy Field (584, „Invulnerable to ranged attacks.“), geht keine Aktion mit Schaden und einer Reichweite ab 20 Yalm auf ihn, auch kein Zauber –
außer du trägst Energy Field Down (585, „Energy field is no longer deflecting ranged attacks.“; xivapi v2, 31.12.2026). Den Status bekommt, wer in Nahkampfreichweite steht; dann trifft
alles. Aktionen ohne Schaden (Herausforderung, Stopper, Schwächungen) und Sprünge hält RSR nie zurück: Die Herausforderung ist kein Angriff, und der Sprung bringt dich
dorthin, wo das Feld fällt.
*Wo:* die Knoten (Electric, Weapons und Gravity Node) und Kaliya ab 59 % im Final Coil of Bahamut, Turn 2. Andere Träger sind nicht bekannt; BossModReborn (5fba58d03) nennt keinen.
*Warum auch Zauber:* consolegameswiki („take 0 damage from players unless they are in melee range“) und ffxivinfo („prevents all damage to it unless you are in melee range“, der Status 585
„allows you to attack it“), beide wörtlich gelesen am 31.12.2026. Der gleiche Wirktext an Ranged Resistance 941 meint nur Fernkämpfer: Dort steht Magic Resistance 942
daneben am zweiten Gegner, und kein Status am Spieler hebt sie auf.
*Im Kampf:* Ohne den Blick auf 585 steht ein Magier, Heiler oder Fernkämpfer richtig am Gegner und wirkt trotzdem nichts, von 59 % bis zum Ende; ein Tank kann Kaliya aus der Ferne nicht
herausfordern. Das Feld ganz zu ignorieren kostete jeden GCD, den er außerhalb wirkt, und lenkte ihn von Gegnern ab, die er treffen kann.
*Bilanz:* Es gewinnt, wer am Gegner steht; für alle anderen bleibt es, wie es ist. *Preis:* Eine Aktion mit 6 bis 15 Yalm Reichweite kann von knapp außerhalb verpuffen, höchstens so lange,
wie jemand dort steht.
*Verworfen:* nur physische Fernangriffe sperren – ein Magier außerhalb verlöre jeden Zauber; nach dem Abstand
entscheiden statt nach dem Status – die Grenze des Felds nennt kein Blatt, der Status misst sie.
*Falsifikation:* (1) *Kein Defekt, 585 kommt nie an:* an fünf FFLogs-Berichten des Kampfs widerlegt (gemessen
31.12.2026, Knoten unter 584): Von Angreifern mit 585 trafen 2.116 Wirkungen und 4 blieben ohne Schaden; ohne 585
blieben 140 ohne Schaden, darunter Zauber von Weißmagier, Gelehrtem, Weisem, Astrologe, Rotmagier und Piktomant, und nur
9 eines Begleiters trafen. (2) *Option falsch, das Feld hält trotz 585:* widerspricht dem Text von 585. (3)
*Ausgeliefert, und nichts ändert sich:*
nur für Nahkämpfer, deren Angriffe das Feld nie sperrte.

## Gegner, die deine Seite pariert

*Was gilt (A734, A1422):* Trägt ein Gegner „Gerichtete Parade" (Status 680, Directional Parry) und stehst du auf einer
Seite, die er schützt, verpufft jede deiner Aktionen an ihm ganz. Darum gilt für jede Aktion mit Schaden, bei jedem Job:
- *Ein anderer Gegner in Reichweite der Aktion* bekommt sie. Flächen zählen den Parierenden nicht als Getroffenen.
- *Ein anderer Gegner nur in Reichweite des Fernangriffs* (Nahkämpfer und Tanks): Nahkampfaktionen warten, damit der
  Fernangriff auf ihn geht. Der Mönch hat keinen Fernangriff; bei ihm gilt der nächste Punkt.
- *Kein anderer Gegner erreichbar:* Er bekommt nur, was nichts kostet: GCDs ohne eigene Abklingzeit und ohne Verbrauch der
  Jobleiste. Fähigkeiten, GCDs mit Abklingzeit und Leistenverbraucher warten, bis du auf einer freien Seite stehst oder der
  Status endet. Der Beastmaster ist davon ausgenommen: Seine Befehle führt der Begleiter aus, und dessen Angriffe pariert der
  Gegner nicht.
- *Ob er dich im Visier hat, ist gleich.* Es zählt nur die Seite, auf der du stehst.
- *Er bleibt in der Gegnerliste.* Aktionen ohne Schaden (Herausforderung, Zwischenruf, Reflexion) erreichen ihn weiter, und
  jede Abwehr zählt ihn und seine Angriffe mit.

*Die Seite:* der Viertelkreis um seine Blickrichtung, in dem du stehst, getrennt an den Diagonalen. Welche Seiten er schützt,
steht in den unteren Bits des Zusatzwerts: 1 vorn, 2 hinten, 4 links, 8 rechts (BossModReborn e5bdd0b6d,
`DirectionalParry`, Werkzeugquelle). Am Spiel belegt sind vorn (Knochen-Ritter, Zusatzwert 01, 11.11.2026) und „alles außer
vorn“ (Hänsel, Gretel und Calcobrina, Zusatzwert 0E, 21.12.2026); welches Flankenbit links ist, belegt nur das Werkzeug.

*Gemessen* an 27 Mitschnitten, drei Gegner, alle Spieler der Gruppe:
- *Die Diagonale trennt:* 375 von 393 Treffern sagt sie richtig voraus. Von den 18 übrigen fielen sieben mitten im Gegner, wo es
  keine Richtung gibt, und sechs liegen höchstens 5° neben der Grenze.
- *Pariert heißt wirkungslos:* 88 von 88 parierten Treffern machten null Schaden. Dia, Dokumori, Sturmbiss, Kaustischer Biss
  und Eiserne Kiefer legten in neun von neun parierten Fällen keinen Status; unpariert taten sie es in mindestens 95 %.
  Auch eine Herausforderung wurde pariert, statt zu wirken (ein Fall).
- *Laufender Schaden über Zeit* geht durch: 68 Ticks unter dem Status, keiner mit null.
- *Die Kombo läuft weiter:* Parierte Kombo-Schritte trugen denselben Kombo-Eintrag wie unparierte.

*Warum:* Im zweiten Lauf vom 11.11.2026 gingen zwölf Angriffe in 11 s ins Leere, weil RSR auf dem Ritter blieb; der Status lag
gut 20 s. Schützt der Gegner vorn und hat er dich im Visier, stehst du immer vorn, und jeder Schlag verpufft. Eine Fähigkeit mit
langer Abklingzeit geht dabei ganz verloren, samt ihrem Debuff: Dokumori fehlt danach zwei Minuten.

*Selbstprüfung:* Treffen zwei deiner Angriffe einen Gegner voll, während er seit mindestens einem GCD als parierend gilt, hält RSR
seine Annahme für diesen Gegner für widerlegt und behandelt ihn bis zum Ende des Status wie jeden anderen. Ein parierter Treffer
setzt das zurück. Beides steht in der Protokolldatei. Der Vorlauf von einem GCD nimmt Treffer aus, die noch von der freien Seite
kamen.

*Optionen und Abwägung im Kampf:*
- (0) Auf ihm bleiben: verschenkt bis rund 20 s Schaden je Status und dazu jede Fähigkeit in dieser Zeit.
- (A) Ihn aus der Gegnerliste nehmen: Der Schaden geht auf den anderen, aber Abwehr, Zwischenruf und Herausforderung übersehen
  ihn. Steht der andere außer Reichweite, wirkt ein Nahkämpfer gar nichts.
- (B) Gebaut: Jede Aktion mit Schaden fragt selbst. *Stärke:* kein Schlag und keine Abklingzeit ins Leere, die Abwehr bleibt
  vollständig. *Schwäche:* Auf dem neuen Ziel beginnt Schaden über Zeit neu. *Chance:* BossMods KI geht mit Modul selbst auf die
  freie Seite, dann gehen die gehaltenen Fähigkeiten sofort. *Bedrohung:* ein vertauschtes Flankenbit; dann verpuffen Schläge wie
  unter (0), und die Selbstprüfung gibt die andere Flanke frei.
- (C) Dich auf die freie Seite bewegen: holte dich für Schaden aus einer sicheren Position (seine Vorgabe).

*Gegenthese 1 – Der Tank verliert den Gegner, wenn er einen anderen angreift.* Ein Schlag mit null Schaden wirkt auch sonst nicht,
und eine Herausforderung wurde ebenso pariert; dass er Feindseligkeit hielte, ist nicht zu erwarten [Schätzung: Sie folgt dem
Schaden]. Der Vorsprung aus der Zeit davor bleibt. Verliert der Tank den Gegner doch, dreht der sich weg, der Tank steht nicht
mehr vorn, und „Herausforderung“ holt ihn zurück. *Preis:* diese eine Herausforderung.
*Gegenthese 2 – Eine Tötungsregel will ihn zuerst.* Ein parierter Schlag bringt seinen Fall nicht näher; mit einem anderen Ziel
fällt der Rest der Gruppe früher.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* In Kämpfen mit einem einzigen Gegner (Ravana, Varis, Arbuda) wechselt RSR
kein Ziel. Dort wirkt nur das Halten der Fähigkeiten, und nur für den, der auf der geschützten Seite steht. Mehrere Gegner neben
einem mit Schutz vorn gibt es im Ersten Brett (Knochen-Ritter), bei Sophias Demiurgen und bei der Garde der Königin.
*Preis:* Steht der einzige Gegner bis zum Ende seines Status mit der geschützten Seite zu dir, fallen deine Fähigkeiten bis zu
20 s später. Sie hätten in dieser Zeit nichts bewirkt.

## Vorteile bannen: welche das Spiel entfernen lässt

*Was gilt (A1679):* Drei Aktionen, die RSR benutzt, nehmen einem Gegner einen Vorteil: Occult Dispel (41622, Zeitmagier in Kreszentia), Quelling Wave
(44900, Beastmaster) und Eerie Soundwave (18302, Blaumagier). Welche Vorteile sie nehmen, liest RSR je Status aus dem Statusblatt des Clients
(`StatusHelper.IsRemovableBenefit`), nicht aus einer Liste von Hand. Die Spalte heißt in den Quellen noch `Unknown8`; sie steht bei 591 Zuständen, alle
der Art „Vorteil“ (`StatusCategory` 1; xivapi v2, 31.12.2026).
Eine Bannaktion wählt nur einen Gegner, der einen solchen Vorteil trägt, und der muss sie überdauern:
1. *Macht sie Schaden* (Quelling Wave, dazu 50 TP), genügt es, dass der Vorteil beim Eintreffen noch steht.
2. *Macht sie keinen* (Occult Dispel, Eerie Soundwave), kostet sie einen GCD Schaden. Dann müssen der Vorteil und der Gegner auch diesen GCD überdauern:
   Was vorher endet, hat dem Gegner nichts mehr gebracht.

*Im Kampf:* Der Beastmaster nimmt auf den Brettern jeden bannbaren Vorteil statt nur der fünf, die in der Liste standen: Physical Vulnerability Down 4963 und
Magic Vulnerability Down 4964 (48 s), Fire Resistance Up 4997, Life Siphon 4123 (der Gegner heilt sich mit seinen Treffern) und Ice Spikes 2528 (der Angreifer
nimmt Schaden und wird langsam). In den 29 eigenen Mitschnitten trugen die Gegner der Bretter die ersten vier zusammen 62-mal. Dazu kommen je Welle 50 TP. Needles Out
5145 lässt das Spiel nicht entfernen; dort bleibt die Welle, was sie als Schaden ist („Gegner mit Stacheln“).

*Belege für die Spalte:* (1) BossModReborn (078172423, Werkzeugquelle) nennt elf Vorteile als zu bannen; zehn trägt die Spalte, darunter Popoto Skin, Blaze
Spikes und Ice Spikes der Bretter. Beim Drachen von Brett 5 nennt es Blaze Spikes 5465 zum Bannen und Needles Out im selben Modul nicht, wie die Spalte. (2) Für
Damage Up 2550 vermerkt Upstreams Kommentar an Quelling Wave, in einem Kampf lasse es sich nicht bannen; die Spalte sagt nein. (3) Occult Dispel
nahm in öffentlichen FFLogs-Berichten aus beiden Hörnern Invincibility 4539, Magic Damage Up 2556, Evasion Up 1706, Dark Defenses 4355 und Damage Up 61; alle
fünf trägt die Spalte. Gegen sie spricht nur BossModReborns Hinweis am Eisgolem (Vulnerability Down 2198, Forked Tower: Blood); in sieben Berichten mit dem Golem wirkte niemand
Occult Dispel auf ihn. Welche der beiden Angaben dort stimmt, ist unbelegt; RSR folgt der Spalte und bannt ihn nicht. Preis, wenn sie dort irrt: Der Golem behält
den Schutz, wie bisher.

*Nicht nach der Wirkung gewichtet:* RSR fragt nicht, wie viel ein Vorteil dem Gegner bringt, weil kein Blatt den Anteil nennt. Unter den bannbaren schadet genau einer
seinem Träger, Electrocution 4585 in einem Tiefen Gewölbe; keine der drei Aktionen ist dort zu haben.
*Verworfen:* die Listen von Hand ergänzen – sie waren in beiden Richtungen falsch (Needles Out zu viel, die fünf oben zu wenig) und altern mit jedem
Inhalt; die Spalte `CanDispel` lesen – sie sagt, was Esuna einem Verbündeten nimmt, und steht bei 590 der 591 auf nein; Occult Dispel und Eerie Soundwave bei
jedem Vorteil sofort wirken – ein Gegner, der vor dem nächsten GCD fällt, hätte den GCD umsonst gekostet.
*Falsifikation:* (1) *Kein Defekt:* widerlegt durch Needles Out und Ice Spikes. (2) *Option falsch, die Spalte meint etwas anderes:* Sie müsste dann an jedem gemessenen
Vorteil zufällig richtig liegen. (3) *Ausgeliefert, und nichts ändert sich:* Quelling Wave verlangt einen Wellen-Begleiter am Horn; ohne ihn bleibt alles, wie es ist.
*Preis:* Legt ein Gegner den Vorteil sofort wieder an, bannt RSR ihn wieder. Beim Beastmaster ist das ein Gewinn (350 Potenz und 60 TP gegen 420 Potenz und 9 TP im Mittel der
Axtkombo), beim Zeitmagier und Blaumagier kostet es den GCD erneut.

## Unverwundbare Gegner: erkennen und bannen

*Was gilt (A1677):* Ein Gegner, der keinen Schaden nehmen kann, ist kein Ziel für Angriffe; die Gruppe schlägt solange einen anderen. RSR
erkennt es an drei Zeichen, von denen eines genügt:
1. *Das Symbol:* Der Zustand trägt dasselbe Symbol wie Invincibility 325, gelesen aus dem Statusblatt des Clients. 23 Zustände tragen es
   (xivapi v2, 31.12.2026, 5850 Zeilen).
2. *Der Wirktext* im englischen Blatt endet eine Aussage mit „vulnerable to all damage.“, „mpervious to all damage.“ oder „mpervious to all
   attacks.“. Das ergänzt Zustände mit eigenem Symbol: Magitek Field 1444, Sapling's Crown 4723.
3. *Die Liste* unverwundbarer Zustände, eingebaut und vom Spieler editierbar, ohne Stacheln („Stacheln sind keine Unverwundbarkeit“).
Führt die eingebaute Liste einen Zustand, entscheidet sie allein: Streicht ein Spieler ihn, greift RSR den Träger an, und Symbol und Wirktext bringen
ihn nicht zurück.

*Warum das Symbol aus dem Blatt kommt und nicht als Zahl:* Upstreams Code nennt seit 2023 die Zahl 15024. Heute trägt sie kein Zustand, und im ganzen
Bereich 15000 bis 15999 liegt keiner; die Zustände der Unverwundbarkeit tragen 215024 [Schätzung: Das Spiel hat die Statussymbole um 200000 verschoben].
Ein Vergleich mit der alten Zahl trifft nie, ohne dass etwas auffällt, solange die Liste den Zustand führt. Der Vergleich mit dem Symbol eines bekannten
Zustands überlebt den nächsten Umzug; das Verhängnis erkennt RSR am Wirktext (Konzept 07, „Reinigung oder Heilung“).
*Im Kampf:* Ohne Zeichen 1 und 2 galt als angreifbar, wer Invincibility 4539 trägt: der Guardian Knight im Forked Tower: Blood und der King Ahriman piece auf Brett 5
des Crucible, solange seine Helfer leben (BossModReborn 078172423, `KingAhrimanPiece`). Jeder Angriff auf ihn ist verloren, während die Helfer, die
ihn schützen, weiterleben.

*Nicht erfasst, mit Grund:* Perfect Defense 5376 und 5377 („Impervious to all damage while countering attacks.“) beantwortet die Kampfregel für
Windurst mit ihrer eigenen Einstellung; Directional Invincibility 1125 gilt nur für eine Richtung; Magic Resistance und Ranged Resistance nur für eine
Angriffsart.

*Unterbrechen und Herausfordern warten, bis der Zustand weg ist* (A1834). Eine Unterbrechung bewirkt an einem Unverwundbaren nichts: Der Erzengel HM
wirkte Mijin Gakure über 29,7 s unter Invincibility 4410; zwei Einsätze von Interject blieben ohne Wirkung, und 0,9 s nach dem Ende des
Zustands brach Head Graze dasselbe Wirken ab (eigener Mitschnitt, gemessen 01.01.2027). RSR unterbricht deshalb erst dann, und die 30 s Abklingzeit sind
noch da. Für Herausforderung fehlt der Beleg: keiner von 647 Einsätzen in 43 Mitschnitten ging auf einen Unverwundbaren. Sie bleibt ebenso zurück
[Schätzung: Das Spiel weist auch sie ab]; schlägt ein Unverwundbarer ein Mitglied, sehen Heilung und Schutz ihn trotzdem (Konzept 07, *Die Aggro*).

*Bannen:* Steht ein unverwundbarer Gegner in Reichweite und nimmt eine Aktion ihm jeden Zustand, der ihn unverwundbar macht, darf genau diese
Aktion ihn wählen (`ActionSetting.LiftsInvulnerability`). Angetragen ist es für Occult Dispel (41622); unter den
Zuständen, die unverwundbar machen, lässt das Spiel nur Invincibility 4539 entfernen (31.12.2026). Trägt er einen
zweiten solchen Zustand, den sie nicht nimmt, bleibt er außen vor: Das Bannen öffnete ihn nicht. Im manuellen Modus
wählst du das Ziel: Hier wie beim
Bannen von Stacheln ist nur dein Ziel Kandidat.
*Messung* (öffentliche FFLogs-Berichte aus dem Südhorn, 31.12.2026): Von 38 Einsätzen auf den Guardian Knight fielen 10, während er unverwundbar war; alle 10
nahmen es ihm binnen 1,5 s. Die übrigen 28 trafen ihn ohne den Zustand und bewirkten nichts. RSR wirkt nur im ersten Fall.
Weiter entfernt Occult Dispel dort Magic Damage Up 2556, Evasion Up 1706, Dark Defenses 4355 und Damage Up 61.
*Bilanz:* Occult Dispel ist ein GCD ohne Schaden, ohne Wirkzeit und ohne Kosten. Er öffnet den Ritter für die ganze Gruppe. *Preis:* Wirken zwei
Zeitmagier zugleich, ist einer der beiden GCDs verloren, einer je Ritter. Nimmt das Spiel den Zustand in einem anderen Kampf nicht, wirkt RSR ihn dort bei
jedem GCD, solange der Gegner in Reichweite ist; beobachtet ist kein solcher Gegner.
*Verworfen:* 4539 nur als bannbar führen – der Ritter fällt vor jeder Zielwahl aus der Gegnerliste, die Aktion fände ihn nie; unverwundbare
Gegner allgemein für jede Bannaktion öffnen – beim King Ahriman piece legen seine Helfer die Unverwundbarkeit an, solange sie leben
[Schätzung: sie kommt nach dem Bannen wieder], und jede Quelling Wave auf ihn fehlt gegen die Helfer, die zuerst fallen müssen.
*Falsifikation:* (1) *Kein Defekt, die Liste reicht:* In 29 eigenen Mitschnitten stand jeder unverwundbare Gegner in der Liste; 4539 und 2207 fehlen
ihr. (2) *Option falsch, ein Gegner mit dem Symbol ist doch verwundbar:* Alle 23 Texte nennen Schutz vor allem Schaden oder, bei vier Zuständen aus dem
Spiel der Begleiter, vor einer Art Begleiter; dort greift RSR nicht an. (3) *Ausgeliefert, und nichts ändert sich:* Occult Dispel verlangt Kampf, Stufe 4
des Zeitmagiers und Reichweite 30 Yalm; die Prüfung „erreicht die Aktion das Ziel“ lässt den Ritter eigens zu.

## Gegner, die keine Fläche treffen darf

*Was gilt (A572):* Ein Gegner, den RSR nicht angreifen darf, trifft auch keine Flächenaktion: Eine Fläche, deren
Wirkgebiet ihn einschließt, sucht sich einen anderen Mittelpunkt oder wartet – für jeden Job, Kreis, Kegel, Linie und
Ring nach der Form der Aktion (`GetCanTarget`), Flächen um dich ebenso wie um ein Ziel oder einen Bodenpunkt. Die Form
ist die, in der die Aktion wirkt: Flammenwerfer und Apokalypsis führt das Spielblatt als Einzelziel, sie treffen einen
Kegel vor dir (A1694); eine Linie, deren Text „before and behind you“ sagt, reicht auch hinter dich. Solche
Gegner sind:
- Gegner mit Stacheln („Gegner mit Stacheln“, A571), je Aktion nach ihrer Art: Eine Fläche löst den Rückwurf so sicher
  aus wie ein Einzelschlag; eine Fläche, deren Art er nicht zurückwirft oder die keinen Schaden macht, darf ihn treffen.
- Gegner mit Stopp-Markierung, solange „Never attack targets with stop markers" an ist: Der Text der Einstellung bindet,
  und eine Fläche, die einen markierten Gegner trifft, greift ihn an (Upstream schloss ihn nur als Ziel aus; die Fläche
  weckte etwa einen Schlafenden). Das gilt auch in PvP; Upstream nahm PvP ohne technischen Grund aus (A755).
- Im Crucible die Eier des Zu, solange der Zu lebt (Konzept 21, K12).
- Gegner, die eine Tötungsregel zurückhält („Tötungsregeln: zuerst, gemeinsam, erst danach“), wo die Regel es sagt: Eine Fläche ließe sie zu
  früh oder am falschen Ort fallen.

*Flächen, die eine Figur auf deinen Befehl wirkt (A1708):* Manche Taste führt das Spielblatt als Einzelziel ohne Radius, und
eine Figur auf deiner Seite wirkt darauf eine Fläche. Für diese Regel und für „Don't pull new enemies with AoE“ zählt die
Fläche, die im Kampf wirkt, nicht die Taste. Vollständig geprüft an jedem Wirktext, der Gegner in der Mehrzahl oder alle
Ziele nennt (xivapi v2, 31.12.2026); es sind diese:

| Taste | was wirkt, und wo |
|---|---|
| Enkindle Bahamut, Enkindle Phoenix, Enkindle Solar Bahamut | Akh Morn, Revelation, Exodus – 5 Yalm um das Ziel |
| Summon Ifrit II, Summon Titan II, Summon Garuda II | Inferno, Earthen Fury, Aerial Blast – 5 Yalm um das Ziel |
| Phantom Kamaitachi | der Schatten, 5 Yalm um das Ziel |
| Parting Blow | Aetheric Burst des Begleiters, 8 Yalm um das Ziel |
| Trick, Tempered Release | die Aktion des Begleiters auf dem Horn: Kreis um das Ziel, Kreis um den Begleiter, Kegel oder Linie von ihm zum Ziel |

Form, Radius, Reichweite und Breite nennt das Blatt der gewirkten Aktion. Ein Kegel oder eine Linie beginnt, wo die Figur
steht; steht sie weiter vom Ziel als die Reichweite, beginnt er am Rand der Reichweite, denn so weit läuft sie vorher. Eine
Fläche, deren Text keine Gegner nennt (Schutz für die Gruppe), ist keine. Fängt sie an einem Ziel einen solchen Gegner, nimmt
die Taste ein anderes Ziel in Reichweite oder wartet. „AoE usage: Off" sperrt diese Tasten nicht: Ohne sie ruft der
Beschwörer keine Primae und der Beastmaster wechselt kein Horn. Gegner mit Stacheln zählen hier nicht: Der Rückwurf trifft
den Angreifer, und das ist die Figur, nicht du.
*Ausnahme:* Steht der Beastmaster in der kritischen Klasse, gehen Trick und Tempered Release, die heilen, schützen oder das Rudel
aufhalten, und Parting Blow, der dem nächsten Begleiter Platz macht. Was es kostet, kommt später; der Tod kommt jetzt.
*Selbstkontrolle:* Trifft eine freigegebene Fläche doch einen solchen Gegner, schreibt die Protokolldatei „order missed“, und die Aktion
zählt für den Rest der Sitzung als voller Kreis um die Figur und um das Ziel. Den Winkel eines Kegels nennt das Blatt bei Begleitern nicht; es
zählt alles, was nicht hinter der Figur steht. Gemessen an 33 Einsätzen mit mindestens zwei Getroffenen, die mehr als 2,5 Yalm entfernt standen (34 Mitschnitte
vom 01. bis 30.12.2026): In 9 stand, welches Ziel man auch als Mitte nimmt, einer mehr als 60 Grad daneben, in 3 mehr als 90 Grad; die 120 Grad der
eigenen Kegel wären zu schmal. Der Preis ist ein Trick, der öfter wartet. Wartet eine Taste oder wechselt sie das Ziel, steht dort „order held“.
*Preis:* Der Beschwörer ruft an einem Gegner, neben dem ein noch nicht kämpfender steht, keine Primae und kein Enkindle, solange „Don't
pull new enemies with AoE“ an ist – wie jede Fläche.
*Selbstständige Figuren* (Automaton Queen, Living Shadow, die automatischen Angriffe eines Begleiters) lenkt keine Taste; ihre
Flächen bleiben.

*Beleg:* In allen acht Kämpfen gegen den Zu (05. bis 07.12.2026) traf keine Aktion des Spielers ein Ei, und in jedem
zerschlugen Aktionen des Begleiters welche, zusammen 30 (Konzept 21, K12).

Gegner, die nur unverwundbar sind, gehören nicht dazu: Sie zu treffen kostet nichts. Trägt ein unverwundbarer Gegner zugleich eine
Stopp-Markierung, ist er ein Ei des Zu, hält ihn eine Tötungsregel zurück oder wirft er Angriffe zurück, gilt die Regel auch für ihn (A1550);
ob das im Kampf zusammen vorkommt, ist unbelegt.

*Begründung:* Die Gefahr liegt im Treffer, nicht in der Zielwahl; eine Regel, die nur das Ziel ausschließt, lässt jede
Fläche durch. Eine Fläche mit anderem Mittelpunkt kostet Schaden; eine Fläche, die wartet, dazu die Kampfzeit, in der
die übrigen Gegner weiter angreifen.

*Ausnahme: der Tank holt ein loses Rudel zurück (A1423).* Für einen Tank ist die Fläche das Mittel, die Feindseligkeit mehrerer
Gegner zu halten, und um ihn gibt es keinen anderen Mittelpunkt. Seine Fläche um sich darf darum einen Gegner mit Stacheln mittreffen,
wenn alles davon gilt:
- Seine Haltung ist an.
- Im Wirkgebiet steht ein Gegner, der gerade ein Mitglied angreift, das kein Tank ist.
- Der Tank ist nicht in der kritischen Klasse; der Rückwurf fällte ihn sonst.
- Der Eingriff wirkt: Greift derselbe Gegner nach zwei solchen Flächen immer noch das Mitglied an, gilt für ihn wieder die
  Sperre. Beides steht in der Protokolldatei.
Hält der Tank alle Gegner, bleibt die Fläche gesperrt, und er greift die übrigen einzeln an.

*Abwägung:* Die Fläche kostet den Tank einen Rückwurf, gemessen 4 % seiner maximalen LP (ein Fall). Ohne sie schlagen die losen Gegner auf Heiler und Schadensklassen,
bis der Tank jeden einzeln geholt hat; „Herausforderung“ holt nur einen.
*Wo es vorkommt:* Be Gu (Pharos Sirius, schwer) trug am 06.12.2026 für 9,3 s „Shocking Counter“; in dieser Zeit trafen seine
Zusatzgegner Heiler und Rotmagier. In drei Tiefen Gewölben tragen gewöhnliche Gegner Blaze Spikes (Zustandslisten in
BossModReborn e5bdd0b6d, Werkzeugquelle).
*Nicht ausgenommen* sind die anderen Gegner der Liste: Bei der Stopp-Markierung bindet der Text der Einstellung. Tötungsregeln und
Eier gelten im Crucible, wo kein Tank spielt. Ein gehaltener Schläfer in den Tiefen Gewölben bleibt liegen: Ihn zu wecken gäbe dem
Rudel einen Gegner dazu, statt einen zurückzuholen.

*Verworfen:* (a) Nur das Ziel ausschließen (A571): Jede Fläche trifft weiter. (b) Flächen ganz sperren, solange
ein solcher Gegner lebt: Auch eine Fläche weit weg von ihm entfiele.

*Optionen und Abwägung im Kampf:* (0) Nullvariante: Nur das Ziel ausschließen, wie (a) – jede Fläche trifft weiter, ein
Rückwurf der Stacheln trifft dich, eine markierte Puppe oder ein Schläfer wacht auf. (A) Gebaut: Die Fläche sucht einen
anderen Mittelpunkt oder wartet. (B) Flächen sperren, solange ein solcher Gegner lebt, wie (b). (C) Für den Tank die
Fläche, wenn ein Gegner des Rudels lose ist (gebaut, *Ausnahme* oben). Stärke von (A): kein Treffer auf
einen Gegner, den RSR nicht angreifen darf, bei jeder Form. Schwäche: Ein anderer Mittelpunkt kostet Schaden, Warten
Kampfzeit. Chance: Dieselbe Liste dient Stacheln, Stopp-Markierung, Eiern und Tötungsregeln. Bedrohung: der Tank im
Rudel, dessen Fläche um ihn keinen anderen Mittelpunkt hat. (0) löst den Rückwurf oder den Bruch der Einstellung aus,
(B) verliert auch die Flächen weit weg. Für Schadensklassen und Heiler überwiegt (A); für den Tank überwiegt (A) mit
der Ausnahme (C).

*Optionen für Flächen einer Figur auf Befehl:* (0) Nullvariante: Die Taste gilt als Einzelziel – der Begleiter zerschlägt Eier, ein
Enkindle weckt den gehaltenen Schläfer neben dem Ziel. (A) Gebaut: Die gewirkte Fläche wird geprüft wie eine eigene. (B) Diese Tasten
sperren, solange ein solcher Gegner lebt: Auch Flächen weit weg von ihm entfallen, und der Beastmaster wechselt im ganzen Kampf kein
Horn. (C) Nur in der Rotation des Beastmasters prüfen: Beschwörer, Ninja und jede fremde Rotation behielten den Fehler. (D) Den Boss von
den Eiern wegführen: eine Bewegung für Schaden, ausgeschlossen. Stärke von (A): dieselbe Liste, dieselbe Folge bei jedem Job. Schwäche: Ein
Entfesseln, das am Ziel nie frei wird, bleibt liegen. Chance: Steht ein zweites Ziel frei, geht nichts verloren. Bedrohung: ein Horn, das auf
sein Entfesseln wartet, blockierte den Wechsel; das löst Konzept 01, B0. Es überwiegt (A).

*Gegenthese 1:* Ein Gegner wandert in die Fläche, nachdem sie ausgelöst ist. Nicht abwendbar: RSR prüft beim Auslösen;
eine Fläche mit Wirkzeit trifft, wer bei ihrem Ende darin steht. Preis: ein Treffer, so selten wie ein Gegner, der in der
Wirkzeit in den Kreis läuft. Bei einer Figur auf Befehl ist die Zeit länger (Bottomless Desert 3 bis 4 s, sonst meist 0,1 s), und die Figur
bewegt sich mit ihrem Ziel; Eier und Schläfer stehen.
*Gegenthese 2:* Die Kegelprüfung um dich nimmt die Blickrichtung erst nach der Entfernung; ein Gegner hinter dir sperrt
dann einen Kegel, den er nicht träfe. Widerlegt: Wie bei den Zielen der Fläche zählt `FilterAffectsByFacing` nur, wer im
Kegel steht.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Der Gegner steht in keiner Liste, die die Fläche liest.
Widerlegt: Die Liste `DataCenter.UntouchableHostiles` baut der Zielabgleich jeden Takt aus denselben Gegnern, aus denen
er die Gegnerliste baut – bis 48 Yalm, in Sichtlinie von deiner Augenhöhe –, auch aus denen, die die
Gegnerliste danach ausschließt, unverwundbare eingeschlossen (A1550). Ein Gegner hinter einer Wand fehlt in
beiden Listen; ob eine Fläche ihn dort trifft, ist unbelegt. Preis, wenn ja: ein Rückwurf, so selten wie ein solcher Gegner im Radius.

## Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen

*Was gilt (A826, A1425):* Eine Aktion, die Gegner um dich trifft, ist ein Angriff, auch wenn sie dazu heilt. „AoE usage: Off"
sperrt jede solche Fläche, außer sie heilt auch die Gruppe (Assise, Makrokosmos, Pneuma): Die geht weiter, solange ihr Wirkgebiet
keinen Gegner einschließt, der noch nicht kämpft, gleich wie „Don't pull new enemies with AoE" steht (in den Tiefen Gewölben nicht, solange ein Mitglied in der kritischen Klasse
steht). „Don't pull new enemies
with AoE" lässt jede Fläche nicht los, solange ihr Wirkgebiet einen Gegner einschließt,
der noch nicht kämpft: der weder ein Ziel hält noch im Kampf steht (das Kampfkennzeichen seiner Figur,
`ObjectHelper.InCombat`; `DataCenter.NotFightingYet`, für die Flächen, die Zielwahl und die Schlafregel gleich). Eine
Trainingspuppe kämpft nie „noch nicht“ („Trainingspuppen kämpfen nie und ziehen nichts“). Beides gilt für jede Fläche –
um dich, um ein Ziel, auf einem Bodenpunkt –, für jeden Job, auch wenn die Rotation die Mindestzahl der Fläche
überspringt (`skipAoeCheck`).

*Seine Meldung (15.11.2026):* „assise zählt anscheinend nicht zu den aoes, die man ausschalten kann, damit keine neuen
mobs gepullt werden". Assise (Assize, 3571) richtet laut Wirktext Schaden an „all nearby enemies" an (20 y) und heilt
dazu die Gruppe.

*Ursache (A826):*
- RSR stufte eine Aktion als freundlich ein, wenn sie Verbündete oder die Gruppe anvisiert oder, ohne Gegnerziel, mehr
  als 5 y um dich wirkt (`CustomRotation.LoadActionSetting`); für freundliche Aktionen gilt „AoE usage" nicht, und
  unberührbare Gegner (Stopp-Markierung) schützt die Fläche nicht. Assise und Makrokosmos (Macrocosmos, 25874) fielen
  darunter; Holy, Holy III und Flammenwerfer hatte Upstream von Hand auf feindlich gestellt. Erhoben am Spielblatt
  (ffxiv-datamining, 15.11.2026): Von den 195 Job-Aktionen dieser Einstufung richten laut Wirktext 26 selbst Schaden an
  Gegnern um dich an; außerhalb des Blaumagiers und des PvP Assise, Makrokosmos, Holy, Holy III und König der Kronen
  (Lord of Crowns, 7444, Karte des Astrologen), dazu Flammenwerfer im Kegel. Die Stellare Detonation (Stellar
  Detonation, 8324) lässt ihn an anderem Ort anrichten (A832). Ohne den Filter „Spieleraktion" gezählt: Stellare
  Detonation und König der Kronen führt das Blatt nicht als solche, RSR stuft sie trotzdem ein. *Unbelegt:* ob die
  Zählung jede Aktion dieser Einstufung erfasst. Weitere Waffenfertigkeiten ohne Gegnerziel treffen Gegner um dich, und
  ihr Satz beginnt mit „Delivers an attack … to all nearby enemies" (Action und ActionTransient, xivapi v2, 23.12.2026, alle 3.406
  Aktionen mit Wirktext): im PvE Tenka Goken (7488) des Samurai mit seinen Folgeaktionen, die ihre Einstellung schon als Angriff führt,
  und die Tanzabschlüsse des Tänzers, für die „Tanzabschlüsse“ in diesem Abschnitt gilt.
- „Don't pull new enemies with AoE" las nur die Zählung des allgemeinen Pfads; die Flächen um dich prüften den Schalter
  nicht (Kahlrodung, Eklipse, Sanctus und jede andere), und mit `skipAoeCheck` ging ein Mittelpunkt mit 0 durch.

*Tanzabschlüsse (A1428):* Einfaches Finale (Standard Finish, 16003), Komplexes Finale (Technical Finish, 16004), Tillana (25790) und
Finalschritt (Finishing Move, 36984) treffen jeden Gegner in 15 y und geben der Gruppe oder dem Tanzpartner einen Verstärker. Sie
bleiben als freundlich eingestuft, weil ein Finale auch ohne Gegner in Reichweite den Verstärker gibt und „AoE usage: Off“ den Tanz sonst
begänne und nie abschlösse. Was eine Fläche verschonen muss, verschonen sie wie jeder Angriff: Solange in ihrer Reichweite ein Gegner
steht, der noch nicht kämpft und den „Don't pull new enemies with AoE“, „AoE usage: Off“ oder die Angriffseinstellung schützt, oder ein
unberührbarer Gegner, gehen sie nicht. Der Gegner, den RSR gerade angreift, zählt nicht als ruhend: Ein Einzelziel-GCD zöge ihn ebenso, und
in der Tanzhaltung geht nur das Finale. Gegner mit Stacheln halten kein Finale auf, weil der Rückwurf weniger kostet als der verlorene Tanz.
In den Tiefen Gewölben entscheidet deren eigene Option für Schaden. Einfache und Komplexe Choreographie (Standard Step, Technical Step) beginnen
dann auch nicht, außer im Countdown.
Tillana und Finalschritt halten den Tänzer nicht in der Tanzhaltung fest und warten deshalb, bis ein Gegner in ihren 15 y steht; ist ihr
Status mit dem nächsten GCD zu Ende, gehen sie auch ohne ihn, weil sie dann noch Esprit oder den Verstärker geben. Gemessen in den
Mitschnitten (30 Dateien, fremde Tänzer): 33 von 519 Finalschritten (850 Potenz) und 11 von 332 Tillana (600 Potenz) trafen keinen Gegner;
der Finalschritt gab seinen Verstärker trotzdem. RSR drückte beide sofort, auch mit dem Boss in 25 y. *Preis:* Wartet der Finalschritt, wartet
die nächste Einfache Choreographie mit, denn sie teilen die Abklingzeit.
*Im Kampf:* Das Finale am Rand eines Rudels zieht nicht mehr das nächste. *Preis:* Kommt ein ruhender Gegner erst während des Tanzes in
Reichweite, steht der Tänzer in der Tanzhaltung, bis der Tank ihn zieht oder der Tanz nach 15 s verfällt.
*Optionen:* (0) Nullvariante: Ein Finale zieht jeden ruhenden Gegner in 15 y, auch mit eingeschaltetem Schutz. (A) Als Angriff einstufen:
sperrt mit „Off“ jeden Abschluss und verlangt einen Gegner in Reichweite, also auch das letzte Finale vor dem Verfall. (B) Gebaut. (C) Am
Ende des Tanzes trotz des Schutzes abschließen: zieht das Rudel, das der Schutz verschonen soll; ein verfallenes Finale kostet einmal
850 Potenz und den Verstärker bis zum nächsten Tanz.
*Falsifikation:* (1) *Kein Defekt?* Der allgemeine Pfad fragt für freundliche Aktionen weder den Schutz noch unberührbare Gegner. (2)
*Option falsch?* Hielte ein dauernd markierter Gegner den Tanz den ganzen Kampf auf, verlöre der Tänzer mehr, als das Finale an ihm
anrichtet; dieselbe Markierung sperrt aber jede andere Fläche, und sie ist die Ansage, ihn nicht zu treffen. (3) *Es ändert sich
nichts?* Mit „All targets“ als Angriffseinstellung und ausgeschaltetem Schutz zieht ein Finale weiter; dort ist es gewollt. Das Warten
auf einen Gegner in 15 y gilt unabhängig davon.

*Gebaut:*
- Die Einstufung liest den Wirktext: Wer laut Text selbst Schaden an Gegnern um dich anrichtet – ein Satz, der mit
  „Deals … damage … to all nearby enemies" beginnt –, ist nicht freundlich. Gelesen wird der Text des Blatts ohne
  Auswertung (`ActionTooltip.DamagesEnemiesAround`), denn die Einstufung fällt, wenn die Aktion angelegt wird, und die
  Formulierung hängt nicht an der Stufe. Die Handkorrekturen von Upstream bleiben; sie sagen dasselbe.
- *Nicht:* eine Aktion, die etwas an anderem Ort auslöst, das dort Schaden macht. Stellare Detonation (Stellar Detonation,
  8324): „detonates the currently deployed Earthly Star, creating a Stellar Burst that deals … to all nearby enemies"
  – der Schaden fällt um den gelegten Stern, und die Gruppe wird dort geheilt. RSR rechnet eine Fläche ohne Reichweite
  um dich; als Angriff eingestuft, hätte sie einen Gegner in 20 y um dich verlangt und mit „AoE usage: Off" gar nicht
  mehr geheilt (A832).
- Der Schalter gilt für die Flächen um dich mit derselben Prüfung wie im allgemeinen Pfad (Gegner im Wirkgebiet, der
  noch nicht kämpft), und ein Mittelpunkt, der einen solchen Gegner träfe, scheidet aus, statt mit 0 zu zählen – für
  Angriffe, nicht für freundliche Flächen (ein Gruppenmitglied ohne Ziel zieht nichts), und nicht wegen des gewählten
  Ziels selbst: Wen die Rotation anvisiert, will sie treffen (A832). Die Prüfung „kämpft noch nicht" ist eine einzige
  (`DataCenter.NotFightingYet`), für die Flächen, die Zielwahl und die Schlafregel; ob sie gilt, sagt
  `DataCenter.GuardsAgainstPull` – außerhalb der Tiefen Gewölbe dieser Schalter, in ihnen deren Optionen (Konzept 23).
  Auch eine Rotation mit eigener Flächenzählung fragt sie, über `DataCenter.PullsIfHit`, so `BLM_Reborn` (A983); wie im
  allgemeinen Pfad zählt das Ziel selbst dabei nicht. Grund: Eine eigene Kopie des Schalters („ohne Ziel“) warf eine
  Gruppe aus der Zählung, sobald ein Gegner darin kurz ohne Ziel auf den Boden wirkte, und jede Reihe Trainingspuppen –
  der Schwarzmagier wirkte dort Einzelzauber statt Flare und Foul –, und sie las in den Tiefen Gewölben den allgemeinen
  Schalter statt deren Optionen.

*Die Einstellung „Engage settings" gilt auch für Flächen (A884):* Ein Gegner, der noch nicht kämpft und den RSR nach
seiner Einstellung nicht selbst angriffe (`ObjectHelper.IsAttackable` lehnt ihn ab), wird auch von keiner Fläche
getroffen – mit und ohne „Don't pull new enemies with AoE", außerhalb der Tiefen Gewölbe (dort entscheiden deren
Optionen). Grund: Der Text der Einstellung sagt „Which enemies RSR attacks", und eine Fläche, die einen unbeteiligten
Gegner trifft, greift ihn an; mit „Previously engaged targets (non-tanks)", seiner Einstellung (sein Hinweis,
18.11.2026), und mit der Voreinstellung in einer Gruppe wählt RSR einen solchen Gegner nie als Ziel; ohne diese Regel
zöge es ihn als Nebenziel einer Fläche. Ein Gegner, den RSR trotzdem angriffe – eine Vorrangregel, ein Objekt wie die
Wurzel in Dohn Meg –, bleibt treffbar; mit „All targets in range of any action (tanks, AutoDuty)“ gilt nur der Schalter.
*Quelle:* Daedalus v0.1.126 (ofnature/Daedalus fdb0811, 17.11.2026, Werkzeugquelle) zielt und zählt Flächen über
dieselbe Regel wie die Einzelzielwahl, nachdem ein Astrologe und ein Piktomant in Eureka Pagos so neue Packs zogen.
*Preis:* Eine Fläche wartet, solange ein unbeteiligter Gegner in ihrem Wirkgebiet steht – in einer Gruppe nur, bis er
jemanden anvisiert. *Gegenthese (Bossobjekte ohne Ziel werden nicht mehr getroffen):* widerlegt – die Grenze ist
`IsAttackable`, das Vorrang und besondere Ziele vor der Einstellung annimmt.

*Trainingspuppen kämpfen nie und ziehen nichts (A923):* Eine Puppe (`IsDummy`) kämpft nie „noch nicht“
(`DataCenter.NotFightingYet`) – für die Flächen, „Don't pull new enemies with AoE", die Einstellung zum Angriff und die
Schlafregel gleich. Grund: Eine Puppe greift nicht an; eine Fläche, die sie streift, zieht nichts in den Kampf. Sie hält
kein Ziel und trägt das Kampfkennzeichen nicht verlässlich; als „kämpft noch nicht" eingestuft, sperrte sie jede Fläche,
die sie streift (A884). *Gemessen (sein Mitschnitt 19.11.2026, Lebende Erinnerung, Build c93ec988b):* Dort stehen vier
Puppen in einer Reihe, je 8 Yalm auseinander. Seine Samurai-Sitzung an der dritten: Zanshin 3.156-mal mit „NoTarget“
abgelehnt, Ogi Namikiri nach dem zweiten und dritten Ikishoten nie gewirkt, beide Bereitschaften ungenutzt abgelaufen;
nach dem ersten Ikishoten, kurz nach dem Pull, gingen beide. Am 15.11., ohne diese Einstufung der Puppen (Build 9036b6874), gingen alle drei. Die
Kegel reichen von der Flanke aus, längs der Reihe, bis zur Nachbarpuppe. *Im Kampf:* An einer Puppenreihe kommen
Flächen- und Kegelangriffe wie an einer einzelnen Puppe. *Folge:* Ohne Zanshin stieg Kenki auf 100, und jeder
Kombo-Schlag sperrte sich gegen den Überlauf – 28 s und 16 s ohne GCD (Konzept 01, SAM,
„Kenki-Verklemmung, wenn Zanshin bereit ist und nicht gehen kann“, A925).

*Im Kampf:* Mit „AoE usage: Off" gehen Assise, Makrokosmos und Pneuma am Boss wie sonst; steht ein ruhender Gegner in ihrem
Wirkgebiet, bleiben sie aus. Der Irdische Stern hält es ebenso. Mit „Don't pull new enemies"
wartet jede Fläche um dich, bis die Gegner in ihrem Wirkgebiet kämpfen; ein Tank, der mit einer Fläche ansammeln will,
lässt den Schalter aus (ab Werk aus). Einen schlafenden Gegner schützt die Fläche nur, wenn er eine Stopp-Markierung
trägt oder in den Tiefen Gewölben schläft, solange dort die Schlafoption an ist – gleich, wer ihn schlafen legte
(Konzept 23, A834, A835). Ohne Markierung weckt Assise auch einen Schlafenden (C209).

*Gegenthese 1 (Assise ist eine Heilung):* Ihr Heilanteil ginge mit der Sperre verloren. Für „Don't pull new enemies"
widerlegt: Eine Heilung, die einen neuen Pack zieht, kostet mehr LP, als sie bringt. Für „AoE usage: Off" hält sie, wo kein
ruhender Gegner getroffen würde (A1425): Dort zieht nichts, und die Sperre kostete Assise (Heilpotenz 400, MP) und Makrokosmos
(heilt 50 % des in 15 s erlittenen Schadens und Potenz 200; Wirktexte 3571, 25874, xivapi v2, 16.12.2026) vor einem Raidwide. Der
Text der Einstellung nimmt Heilungen der Gruppe aus, und seine Meldung nennt als Zweck, keine neuen Gegner zu ziehen; die
Regel oben erfüllt beides.
*Optionen (A1425):* (0) Sperre wie bei jeder Fläche: Preis wie eben. (a) Heilungen mit Schaden ganz freigeben: Sie zögen neue
Gegner, der Anlass der Meldung. (b) Gebaut. *Preis:* Wer mit „Off" bewusst jeden Schaden an Nebenzielen vermeidet, etwa damit ein
kämpfender Gegner nicht fällt, bekommt ihn von diesen drei; Stopp-Markierung, Tötungsregeln und gehaltene Schläfer schützen weiter.
*Gegenthese 2 (ein Gegner ohne Ziel kämpft doch):* Ein Gegner kann im Kampf kurz kein Ziel halten (Wirken auf den Boden,
Phasenwechsel), und die Fläche wartete dann. *Widerlegt (A833):* Als „kämpft noch nicht" gilt ein Gegner nur, wenn er
weder ein Ziel hält noch im Kampf steht (das Kampfkennzeichen seiner Figur, `ObjectHelper.InCombat`) – für die Flächen,
die Zielwahl und die Schlafregel gleich (`DataCenter.NotFightingYet`).
*Sein Ziel (15.11.2026, A833):*
„dass bei schwierigen Kämpfen in Deep Dungeons nicht unnötig weitere Gegner durch assiese gepullt werden … Gerade in
Deep Dungeons ist aggrokontrolle und gegnermanagement überlebenswichtig. … Vielleicht die jetzt gewählte Lösung
übervorsichtig." *Geprüft:*
- *Was zieht:* der Schadensteil – Assise trifft jeden Gegner in 20 y um dich (`EffectRange` 20), und ein getroffener
  Gegner kämpft. Heilhass verteilt das Spiel auf die Gegner, die schon mit euch kämpfen (Akhmorning, Feindschaft,
  Shadowbringers: Heilhass geteilt durch die Zahl der Gegner im Kampf); einen ruhenden Gegner zieht die Heilung nicht.
  In den Tiefen Gewölben nicht eigens gemessen.
- *Was RSR prüft:* genau diesen Fall – „Don't pull new enemies with AoE" lässt Assise warten, solange ein Gegner in
  ihren 20 y nicht kämpft; sonst geht sie (Weißmagier: als Angriffsfähigkeit im Kampf). Kein Gegner im Radius: Assise
  geht nicht, weil sie als Angriff mindestens einen Gegner verlangt. Ihre Heilung (400) entgeht der Gruppe dann. *Warum das
  überwiegt:* Ohne Gegner kostet ein Heilzauber keinen Schaden, die GCDs dieser Pause heilen also; Assise bleibt für den Augenblick,
  in dem der Gegner zurückkommt und sie Heilung, Schaden (400) und MP zugleich bringt.
- *Übervorsichtig wäre:* einen kämpfenden Gegner ohne Ziel als „kämpft noch nicht“ zu zählen (Gegenthese 2, A833).
- *„AoE usage: Off":* sperrt Assise, sobald sie einen ruhenden Gegner träfe – das fragte seine Meldung
  („zählt nicht zu den aoes, die man ausschalten kann"). Gegner, die das Spiel aneinander bindet (sie greifen gemeinsam
  an), zieht ein Treffer auf einen von ihnen mit, auch außerhalb der 20 y – das erkennt RSR nicht.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Der Wirktext einer betroffenen Aktion lautet anders. Für die
genannten mit „Deals …“ widerlegt am Blatt. Einfaches Finale, Komplexes Finale, Tillana, Finalschritt und Tenka Goken
beginnen mit „Delivers an attack“: Für die ersten vier gilt „Tanzabschlüsse“ in diesem Abschnitt, Tenka Goken ist als Angriff
eingestellt. Ein weiterer Wortlaut bliebe bei der Einstufung nach Ziel und Reichweite; am 23.12.2026 gab es keinen.
*Gegenthese 4 (eine Heilung wird zum Angriff, A832):* Eine Aktion, deren Schaden an einem gelegten Objekt entsteht,
enthält ebenfalls „deals" – so die Stellare Detonation. Widerlegt mit der Regel „der Satz beginnt mit Deals"; geprüft an
allen Job-Aktionen dieser Einstufung (A832): Sie trifft dieselben wie jedes „deals", nur die Stellare Detonation nicht.

*Eine Fläche, die an anderem Ort Schaden macht (A1035):* Der Irdische Stern (Earthly Star, 7439; Spielblatt über xivapi v2,
09.12.2026, wörtlich gelesen: Wirkradius 20 y, Bodenziel, „dealing unaspected damage with a potency of … to all nearby
enemies. Also restores own HP and the HP of all nearby party members“) bleibt freundlich, weil er die Gruppe heilt und
sein Schaden nicht mit „Deals“ beginnt; die Einstufung als Angriff („Gebaut“, erster Punkt) trifft ihn deshalb nicht. Er explodiert spätestens nach 20 s von
selbst, auch ohne Stellare Detonation. *Anlass:* Daedalus a6d3148 (08.12.2026, Werkzeugquelle, eine Notiz, kein Beleg am
Spiel): Der Irdische Stern zog in Eureka Pyros neue Gegner auf die Heiler. Am Code bestätigt: `PullsAround` nahm jede freundliche
Aktion aus, und das Legen einer freundlichen Bodenfläche (`FindTargetAreaFriend`) fragte keine Sperre.
*Was gilt:* Jede freundliche Fläche, deren Wirktext eine Potenz nennt (`ActionTooltip.TryStatedPotency`) und Gegner
(„enemies“) – eine reine Heilung mit Heilpotenz zählt so nicht –, geht
nicht los, solange ihr Wirkgebiet um den gewählten Punkt einen Gegner einschließt, der noch nicht kämpft und den die
Sperre schützt (`DataCenter.PullsIfHit`, als Heilung mit Schaden: in den Tiefen Gewölben deren Option für Heilungen).
Zieht der übliche Punkt (`PlaceGroundAreaFriend`), nimmt RSR unter den Punkten an Gruppenmitgliedern
(`GroundAreaCoveringMost`) den, der die meisten deckt und keinen zieht; gibt es keinen, wartet die Fläche. Zuletzt prüft
`BaseAction.CanUse` den gewählten Punkt für jeden Pfad (auch „nur auf dich“ und den Punkt am Tank) – für jeden Job und
jede Rotation.
*Optionen:* (0) Nullvariante: Der Stern zieht weiter. (a) Die Einstufung als Angriff („Gebaut“): Dann gälte „AoE usage:
Off" für eine Heilung, und der Stern läge auf einem Gegner statt bei der Gruppe – verworfen wie die Stellare Detonation in A832.
(b) Dieselbe Sperre am gewählten Punkt: Der Stern wartet, auch wo ein anderer Punkt die Gruppe ebenso deckte. (c) Gewählt:
(b), und vorher unter den Punkten, die RSR ohnehin prüft, einer, der deckt und nicht zieht – kein zweites Verfahren, nur
eine Bedingung mehr in der bestehenden Suche.
*Abwägung im Kampf:* Mit (c) liegt der Stern im Rudelzug dort, wo die Gruppe steht und kein ungezogener Gegner in 20 y
ist, etwa beim Heiler statt am Tank vor dem nächsten Rudel; nur wo jeder Punkt zieht, wartet er, und die Heilung trägt
dann der Rest des Heilers. Ein gezogenes Rudel,
das auf dem Heiler landet, kostet mehr als ein späterer Stern (Sicherheit vor Schaden). Mit dem Schalter aus gilt die Sperre
nicht, wie für jede Fläche, außer unter „AoE usage: Off" (A1425).
*Gegenthesen:* (1) „Ein Gegner wandert nach dem Legen in den Kreis.“ Abwendbar (A1055): Die Stellare Detonation löst den
Stern aus, bevor der Gegner im Kreis ist („Ein Gegner, der in den liegenden Stern läuft“). (2) „Die Stellare Detonation
zieht.“ Sie löst nur früher aus, was ohnehin explodiert; steht ein ungezogener Gegner schon im Kreis, zieht sie ihn nur
früher, darum wartet sie dann. (3) Ausgeliefert, und nichts ändert sich: wenn der Wirktext keine Potenz nennt; der
Irdische Stern nennt zwei (205, 310).

*Ein Gegner, der in den liegenden Stern läuft (A1055):* *Anlass:* Daedalus ac7d09c1 (12.12.2026, Werkzeugquelle, eine
Notiz, kein Beleg am Spiel): In Eureka Hydatos platzten an einem Nachmittag 3 von 65 Sternen nach 20 s von selbst auf
einem Gegner, den niemand bekämpfte, einmal auf einem Rudel aus drei, das auf den Astrologen ging. Die Prüfung beim Legen
sieht nicht, was in den 20 s danach herankommt.
*Grundlagen:* (i) Der Stern ist eine eigene Figur. Im Mitschnitt vom 09.12.2026 (12:28:09,54) erscheint „Irdischer Stern“
(BNpcName 6565, englisch „Earthly Star“, xivapi v2 gelesen 13.12.2026; BNpcID 0x1C4D) mit dem Astrologen als Besitzer
0,4 s vor dessen Aktionszeile; die Stellare Explosion (Stellar Explosion, 7441) um 12:28:30,08 geht von dieser Figur und ihrer Position aus. RSR
findet den Stern also auch, wenn der Spieler ihn von Hand legt. (ii) Wirkradius 20 y für den Irdischen Stern (7439) und
die Stellare Detonation (8324), Spielblatt. (iii) Wirktext der Stellaren Detonation: „While under the effect of Earthly Dominance,
detonates …“ – sie ist schon in den ersten 10 s erlaubt; RSR verlangt dafür sonst Giant Dominance (`StatusNeed`), die
Regel überspringt das. (iv) Das Spiel gibt keine Bewegung eines Gegners an; RSR misst sie wie bei den
Schadensflächen („Schadensflächen erst, wo die Gegner bleiben“, A350) an der Spur der Positionen über den letzten GCD. Die Spur der Schadensflächen führt nur die
Gegner der Zielliste, und die lässt je nach Einstellung „Engage“ ungezogene Gegner aus; die Regel braucht eine eigene
Spur über alle Figuren, die noch nicht kämpfen.
*Anforderung:* Schützt die Gruppe des Astrologen davor, dass sein eigener Stern ein Rudel zieht, das noch nicht kämpft,
unter derselben Sperre wie das Legen (`PullsIfHit` als Heilung mit Schaden: „Don't pull new enemies with AoE“, in den
Tiefen Gewölben deren Option für Heilungen). Ohne sie trifft die Explosion jeden ungezogenen Gegner, der in den 20 s in
den Kreis läuft, und das Rudel greift den an, der oben auf seiner Feindliste steht, meist den Heiler.
*Optionen:* (0) Nullvariante. (a) Wie Daedalus: ein fester Saum von 8 y um den Rand löst aus, und gelegt wird nur ohne
ungezogenen Gegner in 28 y. Eine feste Zahl ohne Quelle; ein Gegner, der 25 y entfernt steht und stehen bleibt, kostet
den Stern, und das Legen wartet öfter. (b) Annäherung: Ein geschützter Gegner außerhalb des Kreises, der über den
letzten GCD auf den Rand zugegangen ist, erreicht ihn bei dieser Geschwindigkeit innerhalb eines GCD – dann löst RSR
aus. Ein GCD ist die längste Wartezeit bis zum nächsten Fenster für eine Fähigkeit. (c) Später legen: verschiebt nur
die Lage. *Gewählt:* (b). Steht schon ein geschützter Gegner im Kreis, löst RSR nicht aus: Das zöge ihn sofort, und er
kann wieder hinausgehen, bevor der Stern von selbst platzt.
*Ort:* Erkennung allgemein in der Gegnerbewegung (`HostileMovement`, eigene Spur der ungezogenen Figuren, geführt nur,
solange jemand fragt), Auslösung als eigener Schritt vor den Notfallfähigkeiten jedes Jobs
(`CustomRotation.KeepPlacedAreaOffIdleEnemies`), gefüllt nur beim Astrologen (`AstrologianRotation`), damit jede
Astrologen-Rotation ihn hat, auch eine fremde. Die Stufen darüber bleiben leer: Kein anderer Job legt eine freundliche
Fläche, die erst später Schaden macht und sich vorher auslösen lässt.
*Abwägung im Kampf:* Ein Rudel auf Patrouille kommt auf den Stern zu; einen GCD bevor es den Rand erreicht, platzt der
Stern, nur auf dem, was schon kämpft, und das Rudel zieht weiter. In den ersten 10 s (Earthly Dominance) platzt er mit
540 statt 720 Heilung (ein Viertel weniger) und 205 statt 310 Schaden (ein Drittel weniger), danach voll (Wirktext 7439,
8324). Lag er für einen späteren Treffer, entgeht dessen Heilung ganz, wenn beim Auslösen niemand verletzt ist. Ein
Gegner, der steht, kostet nichts. Preis: Ein Gegner, der eine Kurve läuft, löst den Stern aus, obwohl er am Rand
vorbeigegangen wäre – das kostet Heilung, nicht die Gruppe. Nicht abgedeckt: ein Gegner, der aus dem
Stand direkt am Rand losläuft und vor dem nächsten Fenster drin ist, und einer, der im Kreis erscheint. Sicherheit vor
Schaden: ein gezogenes Rudel auf dem Heiler wiegt mehr als die Heilung eines Sterns. Mit der Sperre aus gilt nichts davon.
*Falsifikation:* (1) Kein Defekt: Der Stern platzt nach 20 s sicher (Wirktext), ungezogene Gegner auf Patrouille gibt es
in offener Welt, Eureka und Dungeons; dass sie in den Kreis laufen, belegt für RSR nur die Notiz von Daedalus, den
Mechanismus belegen Wirktext und Figur. Hält nicht. (2) Option falsch: Die Geschwindigkeit über einen GCD unterschätzt
einen Gegner, der gerade erst losläuft – dann kommt die Auslösung zu spät, nie zu früh; der Fall steht unter „Abwägung im
Kampf“ als nicht abgedeckt. (3) Ausgeliefert, und nichts ändert sich: wenn die Fähigkeit nie drankommt (ein feindlicher Stopp
`NoCasting`, das halbe Sekunde vor dem GCD freigehaltene Fenster – beide nur kurz), wenn die Stellare Detonation an
`StatusNeed` scheitert (übersprungen) oder wenn die Figur nicht gefunden wird (Besitzer und BNpcName aus dem Mitschnitt).
*Messmittel:* `DefenseTrace.log` schreibt je Stern einmal „earthly star set off early: …“ mit Abstand und Zeit bis zum
Rand, und „earthly star went off with an enemy not fighting yet in reach“, wenn ein Stern verschwindet, während ein
geschützter Gegner drinstand. Diese Zeile sagt dazu, wie der erste von ihnen hineinkam (`HostileMovement.IdleWalkedIn`,
gemessen in dem Bild, in dem er zum ersten Mal drin ist): „it had walked in for a GCD“ mit dem Weg, wenn er vor einem GCD
draußen stand und in beiden Hälften dieses GCD näher kam – den Fall soll die Regel abwenden –, sonst „no approach to see“:
aus dem Stand am Rand losgegangen, im Kreis erschienen oder beim Legen schon drin. *Vorhersage*
(predictions/2026-12-13.json, `earthly-star-no-pull-after-rule`): Hat die Regel in einer Sitzung ausgelöst, platzt kein
Stern mit einem ungezogenen Gegner, der zuvor einen GCD lang auf den Rand zugegangen ist; eine Zeile mit „it had walked in
for a GCD“ widerlegt sie, die andere nicht.

## Wen RSR angreift: schon im Kampf, Trainingspuppen

Dieser Abschnitt trägt, welcher Gegner für die Einzelzielwahl als angreifbar gilt, wenn die Einstellung
„Engage settings“ einen Gegner verlangt, der schon kämpft, und an Trainingspuppen. Für Flächen gilt dieselbe Grenze
(„Die Einstellung „Engage settings“ gilt auch für Flächen“).

*„Previously engaged" heißt: schon im Kampf mit dir oder der Gruppe (A976).* Der Text der Einstellung bindet: „Previously
engaged targets (non-tanks)“ und in der Gruppe ebenso „All targets when solo …, or previously engaged“. RSR las ihn als „hat
gerade ein Ziel“ (`TargetObject`). Ein Gegner, der auf sich selbst wirkt, hat keines, auch wenn die Gruppe ihn längst
angreift. *Anlass (24.11.2026, Singularitäts-Reaktor, Rotmagier):* Zephirin wirkte „Heiliges Kreuz“ (20 s; BossModReborn:
Raidwide, Schaden nach seinen Rest-LP). RSR griff ihn bis 18:22:24 an und dann 17 s nicht mehr, nur die Auto-Angriffe trafen
weiter. *Optionen:* (a) Nullvariante. (b) Die Feindliste des Spiels (`UIState.Hater`): jeder Gegner, auf dessen
Feindschaftsliste du stehst – angegriffen, getroffen oder, als Heiler, über deine Heilung gebunden. (c) Die bestehende
Prüfung `IsEngaged` (A612: Kampfmerker, Ziel, ein Wirken auf einen anderen): auch Gegner im Kampf mit fremden Spielern, in
der offenen Welt also deren Ziele.
(d) Treffer der Gruppe selbst mitschreiben: dieselbe Antwort wie (b) und (c), mit eigener Buchführung. *Gewählt:*
Ein Ziel, (b) und (c) zusammen, (c) nur in einer Instanz (`BoundByDuty`), wo jeder Gegner im Kampf mit deiner Gruppe kämpft.
*Feldoperationen* (Eureka, Bozja, Kreszentia) zählen als Instanz (A1421): Upstreams Text derselben Einstellung nennt
Kreszentia ausdrücklich, und der Code dahinter fragt nur `BoundByDuty`. Dort kämpfen Gegner auch mit Fremden. (c) ändert daran
fast nichts: Ein Gegner, der einen Fremden im Ziel hat, zählt schon über sein Ziel, hier wie in der offenen Welt. Allein über
(c) kommt nur dazu, wer kämpft und gerade kein Ziel hat, etwa weil er auf sich selbst wirkt. In Kreszentia ist das meist der Boss
eines kritischen Gefechts, gegen den alle kämpfen. *Ausgeschlossen:* (c) nur in einer Instanz, die keine Feldoperation ist. Kommst
du während eines solchen Wirkens hinzu, stündest du bis zu dessen Ende still, und gewonnen wäre nur, dass RSR den Gegner
eines Fremden in denselben Sekunden nicht angreift. *Preis:* Diesen greift RSR an, wenn er in deiner Reichweite steht.
*Abwägung im Kampf:* (b) deckt jeden Gegner, den du schon angegriffen hast – Zephirin nach dem ersten Treffer um 18:22:22.
(c) deckt in der Instanz auch ein Add, das wirkend erscheint und noch keiner traf. Keines zieht einen neuen Gegner: Ein
Rudel, das noch nicht kämpft, steht in keiner Feindliste und trägt keinen Kampfmerker. *Gegenthese 1 (offene Welt):*
Ein Gegner im Kampf mit Fremden zählte mit (c) als gebunden, und RSR griffe ihn an. Darum (c) nur in Instanzen; draußen
zählen nur Ziel und deine Feindliste. *Gegenthese 2 (Heiler):* Über die Heilung stehen Heiler auf der Liste jedes Gegners,
der mit der Gruppe kämpft; das ist „gebunden“ im Sinn des Textes. *Gegenthese 3 (ausgeliefert, und nichts ändert sich):*
Stünde Zephirin auf keiner Liste und trüge keinen Merker, bliebe es beim Stillstand; RSR traf ihn dreimal, er stand auf
der Liste. *Ort:* eine Prüfung `ObjectHelper.IsEngagedWithParty` für jede Einstellung, die „schon im Kampf“ fragt
(`TargetsHaveTarget`, `AllTargetsWhenSolo`, `AllTargetsWhenSoloInDuty`, `SoloDeepDungeonSmart` im Kampf). Kosten je
Gegner und Frame: bis zu 32 Vergleiche gegen die Feindliste.

*Welche Puppe dein Kampf ist (A948):* Eine Puppe ist für RSRs Zielwahl nur angreifbar, wenn sie dein aktuelles Ziel ist
(`ObjectHelper.IsAttackable`, vor Countdown, dem Halten als Ziel und der Einstellung). Grund: Eine Puppe kämpft nicht;
welche du übst, sagt nur dein Ziel. Flächen treffen Nachbarpuppen weiter (A923); sie zählen nur nicht als eigenes Ziel.
*Anlass (seine Meldungen 20.11.2026):* „warum werden andere trainingspuppen für angriffe anvisiert?“; „da er immer wieder
auf eine weiter entfernte puppe switcht, die ich beim letzten mal benutzt habe“; sein Hinweis: „puppen halten einen nach
ausloggen und einloggen nicht im target“. Hart verdrahtet ist keine Puppe: Erkannt werden alle gleich (`IsDummy`,
NameId 541), und RSR speichert kein früheres Ziel. Im Auto-Modus wählt RSR für jede Aktion selbst unter allen
angreifbaren Gegnern (`FindHostileRaw`: Sortierung der Einstellung, Verteilen von Schaden über Zeit, bestes
Flächenziel). *Warum gerade die Puppe vom letzten Mal:* weiß ich nicht; dazu fehlt eine Spur der Zielwahl. Am Code
möglich: (a) Bei gleichen Puppen entscheidet die Reihenfolge der Objektliste, die zwischen Sitzungen gleich bleiben kann
[Schätzung]; (b) die Puppe hält ein Ziel, etwa einen anderen Spieler – mit „Previously engaged targets“ reicht
irgendein Ziel; (c) eine Vorrangregel nimmt sie an. Die Regel gilt unabhängig von der Ursache. *Im Kampf:* An einer Puppenreihe bleibt jeder Angriff und jeder Schaden
über Zeit auf der Puppe, die du anvisierst. *Gegenthese:* „Das Verteilen von Schaden über Zeit an mehreren Puppen ist
nicht mehr testbar.“ Trifft zu; Puppen bilden kein Rudel nach (sie kämpfen nicht, sterben nicht). Ohne Ziel greift RSR
keine Puppe an.

*Die Puppe lässt dich fallen (Upload 20.11.2026, Lebende Erinnerung, A956):* Mitten im Angriff setzt die Puppe ihr Ziel auf
keines und ihre LP auf voll; das Spiel beendet den Kampf. Gemessen beim Ninja dreimal nach 90 bis 94 s, beim Rotmagier
fünfmal, beim Beschwörer einmal. Warum die Puppe das tut, weiß ich nicht; ein Zustand des Spielers erklärt es nicht: Beim
Ninja war in diesem Augenblick kein Status aktiv, „Verstecken“ kam erst danach (es geht im Kampf nicht). Beim Rotmagier und
Beschwörer lief der Kampf weiter, weil ein Zauber schon unterwegs war und mit seinem Treffer die Puppe wieder auf ihn zog.
Beim Ninja war keiner unterwegs. Sein Ziel blieb auf der Puppe (ACT-Zeile 261, `PCTargetID`), RSR griff 21 s, 50 s und 77 s
nicht an, bis er selbst wieder anschlug. Im Build 4f9790fd4 galt eine Puppe ohne Ziel nicht als angreifbar, wenn deine
Einstellung zum Angreifen ein Ziel des Gegners verlangt und die Gruppe mehr als dich zählt (dein Chocobo zählt mit)
[Schätzung, aus zwei Fällen derselben Sitzung: RSR eröffnete beim Dragoon und beim Schnitter nur an Puppen, die deinen
Chocobo hielten; die Einstellung selbst steht in keiner Datei]. An einer Puppe entscheidet allein dein Ziel („Welche Puppe
dein Kampf ist“, A948). Der Kampf geht dann mit dem nächsten GCD weiter, und mit dem Treffer nimmt die Puppe dich wieder.
*Im Kampf:* An der Puppe kein Stillstand, wenn sie dich fallen lässt. Im Spiel unbestätigt (TODO,
„Ninja: Stillstand, wenn die Puppe ihn fallen lässt“): Ein Puppen-Upload ab Build a45c8cc8e zeigt es, wenn nach dem
Fallenlassen die nächste Aktion binnen eines GCD auf der Puppe liegt. „Verstecken“ nach dem Kampfende ist dabei ohne
Wirkung auf den Angriff: RSR hebt es nach 0,14 s wieder auf („Use Unhide“), und der nächste Angriff hebt es ohnehin auf.

### Anforderungen und tragende Annahmen (Zielwahl und Flächen)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Beastmaster ohne Tank und Heiler: weniger Gegner, weniger Schaden (04.11.2026); Maß ist der Schutz des Spielers (05.11.2026) | Im Rudel fällt zuerst der Gegner mit dem größten Vorrang; gewechselt wird nur über der Messunsicherheit | „Zielart ohne Tank und Heiler“ | A525, A526, A541; Sägerschrei 04.11.2026, gerechnet rund 250 LP weniger Schaden | `DefenseTrace.log` „targeting by danger“ |
| Blaumagier (sein Vorschlag, 04.11.2026) | Allein dieselbe Regel; neben einem Tank oder Heiler, auch in Mimikry, seine Zielart | „Blaumagier (sein Vorschlag, geprüft; A526)“; „Die Rolle eines Gruppenmitglieds: Blaumagier nach Mimikry“ | A526, A559 | `DefenseTrace.log`, Zeile beim Wechsel zwischen „gilt“ und „gilt nicht“ |
| Sicherheit vor Schaden (CLAUDE.md, „Spielweise“) | Kein Angriff, den ein Rückwurf trifft, solange der Gegner steht; Bannen geht vor Meiden | „Gegner mit Stacheln“ | A571, A588; Daedalus 74659a6 | `DefenseTrace.log`, je gemiedenem Gegner eine Zeile „target: … left alone“ |
| Nichts, was dich für Schaden aus einer sicheren Position holt (CLAUDE.md, „Spielweise“) | Kein Schlag in eine geschützte Seite, solange ein anderer Gegner erreichbar ist, und nichts mit Abklingzeit oder Leistenkosten; keine Bewegung | „Gegner, die deine Seite pariert“ | A734, A1422; 27 Mitschnitte, 393 Treffer | ACT: Effektart 06 auf Angriffen des Spielers gegen einen Gegner mit Status 680 |
| Der Text einer Einstellung bindet (`code.md`); Sicherheit vor Schaden | Keine Fläche trifft einen Gegner mit Stacheln, Stopp-Markierung, ein Ei des Zu oder einen, den eine Tötungsregel zurückhält | „Gegner, die keine Fläche treffen darf“ | A572 | ACT: keine Zeile 22 einer Fläche des Spielers trifft einen Gegner mit dem Status der Stacheln (Zeile 26 ohne Zeile 30), mit einem Zielmarker (Zeile 29), ein Ei des Zu oder einen, den eine Tötungsregel zurückhält |
| Keine neuen Gegner durch Assise (seine Meldung und sein Ziel, 15.11.2026) | „AoE usage: Off“ sperrt jede Fläche, die Gegner trifft, eine mit Gruppenheilung dort, wo sie einen ruhenden Gegner träfe; „Don't pull new enemies with AoE“ lässt keine los, die einen Gegner trifft, der noch nicht kämpft | „Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“ | A826, A832, A833, A1425 | ACT: keine Zeile 22 einer Fläche des Spielers trifft einen Gegner, der vorher weder ein Mitglied traf noch getroffen wurde (Zeilen 21 und 22); ob „AoE usage“ aus war, zeigt der Mitschnitt nicht |
| keine eigene; Daedalus a6d3148 und ac7d09c1 | Kein Irdischer Stern zieht ein Rudel, das noch nicht kämpft | „Eine Fläche, die an anderem Ort Schaden macht“; „Ein Gegner, der in den liegenden Stern läuft“ | A1035, A1055 | `DefenseTrace.log` „earthly star set off early“ und „earthly star went off with an enemy not fighting yet in reach“; Vorhersage `earthly-star-no-pull-after-rule` |
| Der Text einer Einstellung bindet; seine Einstellung „Previously engaged targets (non-tanks)“ (18.11.2026) | Ein Gegner im Kampf mit dir oder der Gruppe bleibt Ziel, auch ohne eigenes Ziel; keine Fläche trifft einen, den RSR nicht angriffe | „„Previously engaged“ heißt: schon im Kampf mit dir oder der Gruppe“; „Die Einstellung „Engage settings“ gilt auch für Flächen“ | A976, A884 | `DefenseTrace.log` „gcd idle“ mit `NoTarget` (Vorhersage in A976) |
| Seine Meldungen an der Puppenreihe (19. und 20.11.2026) | Flächen an der Puppenreihe wie an einer Puppe; Einzelzielangriffe nur auf die anvisierte Puppe; kein Stillstand nach dem Fallenlassen | „Trainingspuppen kämpfen nie und ziehen nichts“; „Welche Puppe dein Kampf ist“; „Die Puppe lässt dich fallen“ | A923, A948, A956 | ACT: GCD-Lücken an der Puppe; nächste Aktion binnen eines GCD nach dem Fallenlassen |

**Tragende Annahmen**
- Die Gefahr eines Gegners in der Vergangenheit sagt seine Gefahr bis zu seinem Fall voraus. Gemessen, soweit die
  Reihenfolge sie braucht („Vorwissen und Kampfzeit“): Die Reihenfolge danach bringt die Hälfte dessen, was die Kenntnis
  der künftigen Treffer brächte.
- Dein Begleiter folgt deinem Ziel. Prüft: Brett 1, 05.11.2026, 202 von 221 seiner Treffer auf deinem aktuellen Ziel
  („Gegner mit Stacheln“, *Im Kampf*).
- Jeder Zustand, der Angreifer trifft, trägt eines der Textmuster. Geprüft am ganzen Statusblatt (23.12.2026, A1335):
  Kein Zustand dieser Art fehlt.
- Ein ruhender Gegner hält kein Ziel und trägt das Kampfkennzeichen nicht. Was es kostet, wenn das nicht stimmt, steht unter
  „Anforderungen und tragende Annahmen (Kampferöffnung, Tötungsregeln, Unterbrechen, Sichtlinie, Gebiet)“.

## Schadensflächen erst, wo die Gegner bleiben

**Eine Schadensfläche fällt erst, wenn mindestens ein Gegner seit einem GCD in ihrem Radius ist und jetzt nicht weniger
Gegner darin sind, als von den noch lebenden zu Beginn dieses GCD darin waren – und der Tank das Rudel eingesammelt hat:
kein Gegner außerhalb des Kampfes in der Fläche oder, in einem Inhalt, in dem gezogen wird, in Reichweite eines Tanks,
und keiner dort in diesem GCD in den Kampf gekommen** (`CustomRotation.DamageAreaSettled`, `HostileMovement.AreaHolds`,
A350–A354). Wer sich in der Fläche bewegt, wer am Rand einen anderen hinausdrängt und dessen Platz einnimmt, wer
dazukommt und wer stirbt, hält sie nicht auf; ein Rudel, das weiterzieht oder hindurchläuft, senkt die Zahl und schließt
sie, ebenso ein Halt des Tanks, um das nächste Rudel zu binden. Betroffen ist jede Aktion, deren Wirktext eine Fläche
legt, die „any enemies who enter" trifft (`ActionTooltip.LeavesDamageArea`, auch als Zusatzwirkung eines Treffers;
danach bewertet sich die Fläche selbst, *Selbstbewertung*); geprüft wird sie, wo „Wo entschieden wird“ es nennt; in den
Standardrotationen Salted Earth (Dunkelritter, um die eigenen Füße), Doton (Ninja, um die eigenen Füße) und Slipstream
(Beschwörer, Sturm um das Ziel). Radius ist der Wirkbereich aus dem Aktionsblatt (je 5 y), gemessen wie die
Flächenprüfung des Spiels: Trefferkreis im Radius. Einstellung „Lay damage areas only where the enemies stay", ab Werk
an: Die Bedingung ist seine, das Maß „ein GCD in der Fläche" meine Ableitung, im Kampf bestätigt (*Selbstbewertung*,
*Gemessen im Kampf*); ausgeschaltet fällt die Fläche, sobald er selbst steht.

- *Seine Angaben (25.10.2026):* „Wichtig bei allen Klassen mit Schadensflächen: erst dann, wenn Bewegung nach
  walltowall stoppt. Prüfen im Loop" – Hinweis (eine Fläche bleibt liegen, ein Rudel, das seinem Tank folgt, läuft
  hinaus) und Vorschlag für die Bedingung. Dazu zwei Hinweise: „gegner [können sich] innerhalb der schadensfläche
  bewegen …, ohne diese zu verlassen"; und „gerade bei großen pulls kann es sein, dass am ende nicht alle gegner in eine
  begrenzte schadensfläche passen. dass ein nachdrängender gegner einen vorhandenen rausdrängt und seinen platz
  einnimmt. aber es sterben auch gegner mit der zeit, also kann es nicht einfach nur ein zähler der gegner innerhalb der
  schadensfläche sein." Was eine Fläche verschwendet, ist das Rudel, das weiterzieht – nicht ein Gegner, der in ihr den
  Platz wechselt, ein Tausch am Rand oder ein Toter. Und als Hinweis: „ein tank hält zwischendurch mal an, um einen
  flächenschaden MIT AGGRO zu generieren und die neue gruppe zu aggroen. da die rotation aber da gerade an anderer
  stelle sein kann, muss er einen augenblick warten, bis der aoe-flächenschaden MIT aggro gewirkt ist, bevor er
  weiterziehen kann."
- *Warum der Kampfzustand der Gegner zählt:* Beim Aggro-Halt steht das neue Rudel bis zum Flächenangriff des Tanks
  still, wo es stand – nach seiner Spur ist es geblieben –, und das mitgebrachte Rudel sammelt sich um den Tank, während
  er wartet; danach zieht er sofort weiter. Ein Gegner außerhalb des Kampfes in der Fläche oder in Reichweite des Tanks
  ist einer, den er gleich bindet; ein eben gebundenes Rudel ist eines, mit dem er weiterzieht. Darum wartet die Fläche,
  bis dort kein ungebundener Gegner mehr steht und keiner dort seit weniger als einem GCD im Kampf ist. Gezählt wird
  nur, wer in der Fläche oder am Tank steht: Eine Welle von Adds am anderen Ende des Raums hält nichts auf. Wer schon im
  Kampf in Sicht kommt, gilt als eben gebunden – so zeigt sich ein Rudel, das der Tank hinter einer Ecke gezogen hat.
  Ein ungebundener Gegner am Tank zählt nur in einem Inhalt, in dem gezogen wird (gebunden an eine Instanz, keine
  Feldoperation): Dort zieht der Tank jeden, an dem er steht; im Freien kann ein passiver Gegner dauerhaft neben ihm
  stehen. In der Fläche selbst zählt er überall, denn sie würde ihn ziehen – nebenbei legt sie sich so nie auf ein
  Rudel, das niemand gezogen hat. Außerhalb des Kampfes heißt: Kampf-Flag des Gegners aus und kein Ziel; WrathCombo
  (keine Spielquelle) liest dasselbe Flag für „Only Attack Targets Already In Combat" und für die Wahl des nächsten
  Gegners im Kampf. Reichweite des Tanks ist der Wirkbereich der ersten Flächenangriffe der vier Tanks aus dem
  Aktionsblatt (Total Eclipse, Overpower, Unleash, Demon Slice, je 5 y um den Tank), für jeden lebenden Tank der
  Gruppe. Ein Übungsziel bewegt sich nie und zählt nicht.
- *Bilanz im Kampf (SWOT):*
  - *Stärken:* keine Fläche am Aggro-Halt (Modell: an keinem der 22 Halte – 16 mit dem Rudel am Tank, 6 mit dem Rudel 5 y jenseits
    des Tanks – statt an jedem, 44–45 statt 0–9 von 45
    Treffern) – Salted Earth mit 90 s Abklingzeit und Doton liegen dort, wo das Rudel bleibt; keine Fläche auf einem
    ungezogenen Rudel in ihrem Radius, also kein zusätzlicher Pull durch den Spieler.
  - *Schwächen:* Bleibt der Tank, wo er gebunden hat, kommt die Fläche nach seinem Flächenangriff und einem GCD (Modell:
    3,6 s später, dieselben Treffer, solange keiner stirbt); der Ninja wirft so lange Katon statt Doton. Das Kampf-Flag
    ist durch WrathCombo belegt, nicht durch eine Spielquelle.
  - *Chancen:* Die Zeile in `DefenseTrace.log` zeigt in seinen Kämpfen, ob Flächen noch verlassen werden. Für den
    Tank selbst, der ein neues Rudel schneller binden soll, ist der Kampfzustand nicht der Engpass: Mit der
    Voreinstellung von „Engage settings" (je Job) zählt er ungebundene Gegner in der Gruppe nicht für seine
    Flächenschwelle (A357). Das bleibt die Entscheidung des Spielers: Mitzählen hieße, mit der Fläche zu ziehen, was er
    nicht gezogen hat (Konzept 18, „Ziele").
  - *Bedrohungen, beseitigt:* Add-Wellen im Bosskampf und ein passiver Gegner am Tank im Freien halten keine Fläche
    zurück: Es zählen nur Gegner in der Fläche oder am Tank, der Ungebundene am Tank nur in Instanzen. Ein außer Sicht
    gezogenes Rudel erkennt die Regel am ersten Sehen im Kampf. *Verbleibend:* ein passiver
    Gegner in der Fläche selbst hält sie zurück, solange er dort steht (sie würde ihn ziehen; ihr Text verspricht das);
    ein Gegner im Kampf ohne Flag und ohne Ziel hielte sie zurück – nicht beobachtet.
  - *Überwiegt:* der Nutzen – eine verschwendete Salted Earth kostet 90 s, die Verzögerung an einem echten Halt einen
    GCD bei voller Wirkdauer danach.
- *Optionen:* (0) Nullvariante, die Einstellung aus: Die Fläche fällt, sobald er selbst steht – im Modell an der Pause
  des Tanks, 0 von 25 Treffern. (A) Gebaut: ein GCD in der Fläche, nicht weniger Gegner als zu Beginn des GCD, das Rudel
  vom Tank eingesammelt. (B) „Keiner bewegt sich“ (C126): legte bei einem Rudel, das sich am Tank verschiebt, nie. (C)
  „Keiner, der drin war, ist draußen“ (A351, C127): im großen Pull nur 14 bis 40 % der Zeit frei. (D) „Die meisten oder
  der Schwerpunkt bleiben“: im GCD nach dem Abzug 51 bis 67 % frei, also öfter auf einem abziehenden Rudel. Die Bilanz
  von (A) steht unter *Bilanz im Kampf (SWOT)*; es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt nach seinem Hinweis vom 25.10.2026 und dem Modell – ohne die Regel liegt
  die Fläche an der Pause und am Aggro-Halt, 0 bis 9 von 45 Treffern. (2) *Option falsch:* die kleine Marge zum GCD
  (tragende Annahme, „Anforderungen und tragende Annahmen (Kampferöffnung, Tötungsregeln, Unterbrechen, Sichtlinie,
  Gebiet)“) und die lange Pause ohne neues Rudel (*Grenzen*); in beiden liegt die Fläche wie ohne die Regel, nicht
  schlechter. (3) *Ausgeliefert, und nichts ändert sich?* Mit der Einstellung aus, bei einem Job ohne Fläche dieser Art
  und wo das Rudel ohnehin bleibt; die *Selbstbewertung* zeigt es.
- *Warum ein Vergleich derselben Gegner und kein Zähler:* Gezählt werden zu Beginn des GCD nur die, die jetzt noch
  leben. Ein Tausch am Rand lässt die Zahl gleich (einer hinaus, einer hinein), ein Toter fällt auf beiden Seiten heraus,
  ein Nachzügler erhöht sie; ein abziehendes Rudel senkt sie, weil die, die drin waren, draußen sind und niemand
  nachrückt. Ein bloßer Zähler der Gegner in der Fläche hielte jeden Tod für einen Abgang.
- *Im Kampf:* Beim Wall-to-wall zieht der Tank Rudel hinter sich her; hält er kurz, laufen sie noch auf ihn zu, und
  zieht er weiter, folgen sie. Ohne die Regel fällt die Fläche, sobald der Spieler selbst steht – eine Pause des Tanks
  genügt, und Salted Earth (90 s Abklingzeit) oder Doton liegen dort, wo das Rudel nicht bleibt. Mit ihr fällt sie, wenn
  das Rudel angekommen ist und bleibt, auch wenn es sich am Tank zurechtschiebt, am Rand tauscht oder ausdünnt – und
  nicht beim Halt, an dem der Tank das nächste Rudel bindet.
- *Modell* (`damage_area_model.py`, Annahmen im Kopf des Skripts: 6 y/s, Gegner wechseln alle 1–2 s ihren Platz am Tank,
  im großen Pull 16 Gegner auf 1–7 y, Fläche 5 y für 15 s):
  - Tank hält 1,5 s und zieht weiter: ohne die Regel an der Pause gelegt, 0 von 25 Treffern; mit ihr nach der Ankunft an der Wand,
    25 von 25. Die Bedingung „keiner bewegt sich" (C126) legte bei einem Rudel, das sich verschiebt, nie.
  - Großer Pull, solange er an der Wand bleibt – Anteil der Zeit, in der die Regel die Fläche freigibt:
    „keiner, der drin war, ist draußen" (A351, C127) 14–40 %, mit Toten 39–51 %; die gewählte 61–62 %, mit Toten 68–75
    %. Im Modell wechseln Gegner ihren Platz auch nach außen ohne Nachrücker; im Spiel drängen sie zum Tank, die
    Freigabe liegt dort eher höher.
  - Tank zieht das große Rudel weiter, der Spieler steht: im GCD danach gibt die gewählte Regel noch 0–39 % der Zeit
    frei; Regeln, die nur verlangen, dass die meisten oder der Schwerpunkt bleiben, wären zwar immer frei, solange das
    Rudel bleibt, aber im GCD nach dem Abzug 51–67 % – sie legten die Fläche öfter auf ein abziehendes Rudel. Eine
    Verzögerung kostet wenig (die Fläche wirkt danach ihre volle Dauer), eine Fläche auf einem abziehenden Rudel ganz.
  - Aggro-Halt (Tank bringt 5 Gegner, hält bei einem ungebundenen Rudel von 4, wartet 0,8–3,2 s auf seinen
    Flächenangriff, zieht 0,3 s danach zur Wand; der Spieler ist der Tank oder ein Nahkämpfer 0,6 s und 2 y hinter ihm):
    ohne den Kampfzustand an jedem dieser 16 Halte gelegt, 0 bis 9 von 45 Treffern; mit ihm an der Wand, 45 von 45. Steht
    das neue Rudel 5 y jenseits des Tanks, außerhalb der Fläche eines Nahkämpfers 3 y hinter ihm, legt auch die Prüfung nur
    der eigenen Fläche am Halt (0 bis 3 von 45); erst die Reichweite des Tanks hält sie bis zur Wand (44–45 von 45).
    Bleibt der Tank, wo er gebunden hat, fällt die Fläche 3,6 s später als ohne die Prüfung, mit denselben Treffern.
    Annahme, keine Quelle: Wartezeit aus dem Rest seines GCD und einem eingeschobenen Angriff.
- *Gemessen:* Das Spiel gibt nur für den Spieler an, ob er sich bewegt. Für Gegner führt RSR eine Spur der Positionen
  über den letzten GCD, einen Punkt bei jeder Änderung. Ein GCD in der Fläche unterscheidet den Halt von der Pause: Ein
  Rudel, das seinem Tank mit Laufgeschwindigkeit folgt, durchquert die Fläche – bis 10 y und zweimal seinen
  Trefferkreis – bei 6 y/s in 1,7 s (ohne Trefferkreis) bis 2,3 s (2 y Trefferkreis); vom Mittelpunkt zum Rand braucht es
  unter einer Sekunde. Die Marge zum GCD (2,5 s, kürzer unter Tempozuschlägen) ist damit klein: Bei großem Trefferkreis
  oder kurzem GCD zählt ein durchlaufender Gegner als „seit einem GCD darin“. Ein Gegner, der eben erst
  erscheint, ist noch nirgends geblieben. Tote und Gegner, die aus der Feindliste fallen, zählen nicht. Eben in den
  Kampf gekommen heißt: bei einer Zielaktualisierung außerhalb des Kampfes gesehen und bei einer späteren im Kampf, oder
  zum ersten Mal gesehen und schon im Kampf – einen GCD lang.
- *Selbstbewertung:* Jede Fläche, die der Spieler legt (Wirktext „enemies who enter", auch als Zusatzwirkung), bewertet
  sich über ihre Dauer und schreibt eine Zeile in `DefenseTrace.log`: wie lange Gegner in ihr standen, und wie lange die
  Gegner, auf die sie gelegt wurde, außerhalb von ihr noch lebten – ein Rudel, das weiterzog. Eine Fläche, die RSR nicht
  verfolgt hat (RSR aus), bleibt ohne Zeile: Ein einzelner Blick kann die Zeit dazwischen nicht bewerten. Die Regel steuert die
  Wartezeit daraus nicht selbst nach: Ein Lernen der Pausenlänge müsste festlegen, ab welcher Verweildauer ein
  Weiterziehen noch als Pause gilt. Im Modell verließ das Rudel die Fläche meist erst mehr als einen GCD nach dem
  Legen; ein so langer Zeitraum hielte auch ein Rudel, das nach 10 s Kampf weitergezogen wird, für eine Pause und ließe
  danach jede Fläche so lange warten. Diese Grenze ist eine Abwägung ohne Beleg.
- *Gemessen im Kampf* (Zeilen der Selbstbewertung aus 16 Spuren vom 06. bis 31.12.2026, 102 Flächen zu 15 s): In Slipstream (62)
  standen Gegner im Mittel 13,7 s, in Salted Earth (40) 13,2 s; der Rest ist fast nur Zeit nach dem Tod des Rudels. Von den 42 Flächen
  auf zwei und mehr Gegnern verließ ein Rudel eine (3,8 s lang), Salted Earth keines. Von den 60 auf einem einzelnen Gegner verließ er vier,
  5 bis 8 s lang; einen Boss, der sich nach dem Legen bewegt, sagt keine Spur voraus. Ein ungezogenes Rudel oder ein Aggro-Halt ist darin
  nicht eigens ausgezählt.
- *Wo entschieden wird:* Jede Aktion auf einer Leiste, deren eigener Wirktext die Fläche legt
  (`ActionTooltip.LaysDamageArea`, so Salted Earth und Doton: der Text enthält „enemies who enter“, aber nicht als
  „Additional Effect: Creates …“ eines Treffers), in `BaseAction.CanUse` für jede Rotation, die sie drückt. Doton beim
  Beginn der Mudras (`NIN_Reborn`): Bleibt das Rudel noch nicht, kommt Katon, Doton mit der nächsten Ladung. Slipstream
  (`SMN_Reborn`): Der Sturm ist nur Zusatzwirkung eines Treffers (520 Potenz auf das Ziel); es wartet, bis die Gegner um
  sein Ziel bleiben, solange Emerald Rites übrig sind, und fällt spätestens, wenn sie verbraucht sind. Eine Aktion, die
  nicht auf einer Leiste liegen kann (Aktionsblatt `IsPlayerAction` – ein Ninjutsu, ein Schritt von Ten Chi Jin), prüft
  `CanUse` nicht: Sie ist dort entschieden, wo ihre Folge beginnt. Flamethrower (Maschinist) liest dieselbe Prüfung
  (`DamageAreaSettled`) unabhängig von der Einstellung: Der Kanal bindet den Spieler an Ort und Blickrichtung und lohnt
  nur auf einem stehenden Rudel (Konzept 01, MCH, „Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel“,
  A380).
- *Nicht einbezogen:* Earthly Star (Astrologe) – vor allem eine Heilung; sie wartet nicht auf die Gegner, das hielte eine
  Heilung für Schaden zurück. Ley Lines (Schwarzmagier) ist keine Schadensfläche; ob sie fällt, hängt an der Bewegung des
  Spielers selbst. Ten Chi Jin: Die Folge steht mit ihrem ersten Schritt fest und dauert Sekunden; Doton darin bleibt,
  wie es ist.
- *Grenzen:* Eine Pause des Tanks, die länger als ein GCD dauert und kein neues Rudel bindet, sieht aus wie ein Halt;
  zieht er danach weiter, liegt die Fläche, wo er war (Modell: 4 bis 5 von 25 Treffern, wie ohne die Regel). Bindet der Tank
  aus der Entfernung (ein Fernangriff, dann laufen sie zu ihm), zählen die Gebundenen erst, wenn sie bei ihm oder in der
  Fläche ankommen – dort halten sie die Fläche noch den Rest ihres ersten GCD im Kampf auf. Die Reichweite des Tanks kennt
  die vier Tanks von heute; ein neuer Tank-Job käme in die Liste. Steht der Spieler, während der Tank das Rudel
  weiterzieht, kann die Fläche im ersten Teil des GCD danach noch fallen (Modell: bis 39 % der Zeit); der Dunkelritter
  als Tank bewegt sich dann selbst, und das sperrt. Fremde Rotationen, die Salted Earth drücken, folgen der Prüfung mit;
  Doton und Slipstream nur in den Standardrotationen.

## Den Kampf eröffnen: Bereitschaftsanfrage und Countdown

*Was gilt (A879, A1036):* Solange eine Bereitschaftsanfrage offen ist und kein Countdown läuft, greift RSR außerhalb des Kampfes keinen Gegner an, der noch nicht kämpft (`DataCenter.NotFightingYet`:
kein Ziel, nicht im Kampf). Das gilt für jeden Job, jede Einstellung „Engage settings“ und jede Vorrangregel; ein Gegner,
der schon kämpft, bleibt angreifbar, und mit dem Countdown kommt das Signal zum Pull (`CountDownAction`). Eröffnet RSR
selbst einen Kampf – eine eigene Aktion außerhalb des Kampfes, deren Ziel oder Wirkgebiet einen Gegner erreicht, der noch
nicht kämpft (eine Fläche um dich hat dich als Ziel, A883) –, schreibt die Spur
je Annäherung eine Zeile „pull: RSR opened …“ mit Aktion, Gegner, Einstellung, Countdown, offener Anfrage und dem, was den Gegner
neben der Einstellung zulässt: eine Vorrangregel, ein über IPC gesetzter Name oder der Modus Henched (A1762); die gehaltene
Anfrage schreibt „pull: held …“ einmal je Anfrage.

*Wann eine Anfrage offen ist (A1036):* Offen ist sie ab der Meldung, dass jemand sie gestellt hat (Spielblatt LogMessage,
Zeile 3790 „You have commenced a ready check.“ und 3791 „… have initiated a ready check.“; xivapi v2, 09.12.2026, wörtlich
gelesen), bis zur Abschlussmeldung (3794 „Ready check complete …“), einem Gebietswechsel oder dem Beginn eines Kampfes.
RSR hört die Meldungen über `IChatGui.LogMessage` (Dalamud 2f9bd339, Werkzeugquelle) an ihrer Zeilennummer, nicht am Text,
also in jeder Sprache. *Verworfen: die Einträge der Anfrage lesen* (`AgentReadyCheck`, 48 Einträge, Status
`AwaitingResponse`; FFXIVClientStructs 72cb1757, Werkzeugquelle, ohne ein Feld „läuft“; sein Mitschnitt und die Spur vom
09.12.2026). Die Einträge sagen nicht, ob eine Anfrage läuft: Um 19:08:00 zählte RSR „1 not answered“, 5,5 Minuten
nach der letzten Anfrage (19:02:24, im Gebiet davor gestellt, ohne Abschlussmeldung durch den Gebietswechsel um 19:02:45
beendet); um 15:35:33 zählte es 24 offene Antworten eine Sekunde nach „23/24 bereit, 1/24 nicht bereit“; um 12:18:53 zählte
es 40 in einer Allianz von 24. Die Sperre hielt dadurch bis zur nächsten Anfrage, über Gebiete hinweg. Im Mitschnitt kostete
es nichts (gehalten wurde um 19:03:14,8 Shinryu, der nicht Ziel war), weil seine Einstellung außerhalb des Kampfes ohnehin nur
mit Countdown oder Vorrangregel eröffnet.
- *Optionen:* (0) die Einträge weiter lesen – hält nach jeder hängenden Anfrage jede Eröffnung durch eine Vorrangregel oder
  „All targets … (Tanks/Autoduty)“ bis zur nächsten Anfrage. (a) die Meldungen, gewählt. (b) die Einträge mit einer festen
  Höchstdauer der Anfrage (in seinen drei Fällen ohne volle Antwort kam die Abschlussmeldung 30 bis 31 s nach dem Start) –
  braucht einen Start, den die Einträge nicht verlässlich zeigen (24 „wartet“ nach dem Abschluss), und eine feste Zahl.
  (c) das Fenster der Anfrage (`AddonReadyCheck`) – zeigt nur, ob du selbst noch antworten musst, nicht die Gruppe.
- *SWOT (a):* Stärke – Beginn und Ende kommen vom Spiel selbst, in jeder Sprache, mit dem Ende durch Zeitablauf oder volle
  Antwort (beides in seinem Mitschnitt mit Abschlussmeldung). Schwäche – eine Anfrage, die vor dem Laden des Plugins begann,
  sieht RSR nicht: dafür gilt keine Sperre. Chance – die Spurzeile nennt, seit wann die Anfrage
  läuft. Bedrohung – ein Ende ohne Meldung, ohne Gebietswechsel und ohne Kampf (etwa wenn die Gruppe sich auflöst;
  [Schätzung: selten]) hielte die Sperre bis zum nächsten Kampf, Gebiet oder Abschluss; für seine Einstellung ist das ohnehin
  das Verhalten, und ein Tank drückt selbst.
- *Gegenthesen:* (1) Kein Defekt, die Anfrage lief noch – widerlegt: 5,5 Minuten nach der einzigen Anfrage und eine Sekunde
  nach ihrer Abschlussmeldung. (2) Option falsch, das Ereignis kommt nicht, wenn die Meldung im Chat ausgeblendet ist –
  Dalamud liest die Warteschlange der Meldungen, bevor der Chat sie zeigt (`ChatGui`, Werkzeugquelle); kommt es dennoch
  nicht, gilt keine Sperre. (3) Ausgeliefert, und nichts ändert sich – mit seiner Einstellung ist der
  Unterschied nur nach einer hängenden Anfrage bei einer Vorrangregel ohne Countdown sichtbar; die Spurzeile nennt die Zeit
  seit der Meldung, sodass eine hängende Anfrage auffiele.

*Anlass (A877):* Shinryu (Unreal), 17.11.2026: Bereitschaftsanfrage des Tanks um 19:14:33, kein Countdown, 19:14:35,975
Ruinga des Beschwörers auf Shinryus Herz, das seit seinem Erscheinen (19:14:19) kein Ziel hielt (Mitschnitt, Zeile 261
`NPCTargetID` E0000000). Beide Schwingen schlugen ihn, Tod nach 8 s, danach die Gruppe. RSR war aktiv (Sprint 1,6 s vorher
außerhalb des Kampfes in Bewegung, die Einstellung „Use movement speed abilities out of combat in duties“).

*Wer drückte:* unbelegt; die Spur dieses Builds schrieb keinen Angriff außerhalb des Kampfes (die Zeile dafür kam mit
A879). *Sein Hinweis (18.11.2026):*
„normal habe ich eigentlich eingestellt, dass kein eigenständiger angriff auf nicht im kampf begriffene gegner erfolgt
(no-tank)“ – die Einstellung „Previously engaged targets (non-tanks)“ (`TargetHostileType.TargetsHaveTarget`). Am Code
(`ObjectHelper.IsAttackable`): Damit ist ein Gegner ohne Ziel nur angreifbar, wenn ein Countdown läuft, im PvP, als
Black Star oder Mythic Idol, wenn er dich anvisiert, im Modus „Henched“, wenn ein anderes Plugin über IPC die
Einstellung oder einen Namensvorrang setzt, oder über eine Vorrangregel (`IsTopPriorityHostile`): ein Status „stirbt
durch jeden Treffer“, eine Tötungsregel des Crucible, Schatzgewölbe, die Verlorene im FATE, M9/M10 (episch), das dritte
Crucible-Brett, drei Objekte in Verliesen, Ereignisgegner in Kreszentia, das Ziel des eigenen Wildfeuers (Wildfire).
Keine davon traf das Herz. Aktionsziele kommen nur über `TargetHelper.GetTargetsByRange`, das `IsAttackable` liest; die
Wege am Spielerziel vorbei sind Sprünge (`HostileMovingForward`, nur mit Countdown oder seinem Befehl) und freundliche
Flächen. *Schluss:* Mit seiner Einstellung hat RSR das Herz sehr wahrscheinlich nicht gewählt; er oder ein anderes
Werkzeug drückte. Shinryu eröffnete RSR in den Spuren seither nur mit Countdown (05. bis 31.12.2026).

*RSR eröffnet mit seiner Einstellung trotzdem, in der offenen Welt* (dieselben Spuren): gut zwanzig Zeilen „pull: RSR
opened …“ mit Countdown 0, ohne Vorrangregel, allein oder zu zweit, an Hochwild wie Ouzelum, Chupacabra oder Kurma. Von
den Wegen oben bleiben dafür der Modus „Henched“ und ein Namensvorrang über IPC [Schätzung: „Henched“, denn das Plugin
Henchman, das diese Jagden führt, ist bei ihm eingerichtet]. Beides ist gewollt: Ein anderes Werkzeug hat den Gegner für
ihn gewählt. Damit die Zeile das künftig selbst sagt, nennt sie den Modus und, ob ein Name über IPC Vorrang hatte.

*Warum trotzdem eine Sperre:* Mit „All targets that are in range for any abilities (Tanks/Autoduty)“ – die Einstellung,
die der Text Tanks empfiehlt, und er spielt alle Kampfjobs – zieht RSR jeden Gegner in Reichweite, auch während die
Gruppe noch antwortet; ebenso jede Vorrangregel. Eine offene Anfrage sagt, dass jemand noch nicht bereit ist; ein Pull
in dieser Zeit ist nie Schaden wert (Sicherheit der Gruppe vor Schaden), und die Wahrscheinlichkeit misst das Spiel
selbst („Wann eine Anfrage offen ist“, A1036).

*Optionen:* (0) nichts ändern, nur die Spurzeile – lässt Tanks und Vorrangregeln während der Anfrage ziehen. (1) Sperre
während einer offenen Anfrage, gewählt. (2) Außerhalb des Kampfes ohne Countdown nie einen nicht kämpfenden Gegner –
bräche „All targets … (Tanks/Autoduty)“, dessen Text bindet, und AutoDuty, das darüber zieht. (3) Vorrangregeln nur im
Kampf des Spielers – verworfen: Keine belegt einen Fall gegen seine Einstellung, und die Verlorene im FATE oder ein
Ereignis in Kreszentia beginnen, bevor er kämpft.
*SWOT (1):* Stärke – kein Pull von RSR, solange die Gruppe antwortet, für alle Jobs und Wege. Schwäche – ein Tank, der
während der Anfrage ziehen will, drückt selbst; danach kämpft der Gegner, und RSR folgt. Chance – die Spurzeile beantwortet,
wer zieht. Bedrohung – eine Anfrage, deren Ende RSR nicht sieht; sie enden an Meldung, Gebiet oder Kampf („Wann eine Anfrage
offen ist“, A1036).
*Gegenthesen:* (a) kein Defekt – mit seiner Einstellung zog RSR nicht: möglich, deshalb die Spurzeile; die Sperre
kostet nur, was unter SWOT als Schwäche und Bedrohung steht. (b) Option falsch – ein Countdown während der offenen Anfrage: Der Countdown gibt frei. (c) Ausgeliefert,
und nichts ändert sich: Er drückte selbst – dann zeigt die Spur keine Zeile „pull: RSR opened“, und der Befund ist
erledigt; eine Sperre gegen seine eigenen Tasten baut RSR nicht.
*Vorhersage:* Im nächsten Kampf mit Bereitschaftsanfrage ohne Countdown, in dem ein Gegner vor dem Kampf angegriffen
wird: entweder „pull: held“ und kein „pull: RSR opened“ vor „combat started“, oder ein „pull: RSR opened“ nur mit
„ready check none“.

*Pull ohne Countdown: die Vorbereitung vor dem ersten GCD (A924):* Wer in der offenen Welt, in einem Dungeon oder an der
Puppe einen Gegner angreift, pullt ohne Countdown – das ist der Normalfall (A924).
- *Gilt:* Außerhalb des Kampfes, ohne Countdown, wenn der gewählte GCD einen Gegner angreift (der Pull steht an), fragt
  RSR vor ihm den Countdown-Pfad der Rotation so, als endete der Countdown jetzt (Restzeit 0), und lässt dabei nur
  Aktionen zu, die keinen Schaden angeben und den Spieler nicht bewegen. Was der Pfad dann liefert, geht vor dem ersten
  GCD; danach fragt er erneut, bis nichts mehr kommt. Für jeden Job an derselben Stelle, ohne eine Zeile in den
  Rotationen.
- *Ohne die Regel:* Außerhalb des Kampfes wählt `CustomRotation.Invoke` bei freiem GCD nur den GCD (eine Fähigkeit davor
  nur als Notfallheilung); was der Countdown-Pfad einer Rotation vor dem Pull vorbereitet (`CountDownAction`), liefe nur
  mit Countdown. Die erste Aktion eines Pulls ohne Countdown wäre immer ein GCD, und die Vorbereitung käme danach oder
  nie. *Gemessen (sein Mitschnitt 19.11.2026):* Der Samurai eröffnete an der Puppe mit Gyofu und zog Meikyo Shisui erst
  danach; The Balance (7.4) legt Meikyo vor den Pull, damit die ersten drei GCDs Sen geben – ein GCD ohne Sen ist der
  Preis.
- *Erhoben (alle 21 eigenen Countdown-Pfade, 19.11.2026):* Vorbereitung ohne Schaden und ohne Bewegung – Samurai Meikyo
  und True North, Maschinist Reassemble, Tänzer Standard Step und Schritte, Monk Meditation und Form Shift, Schnitter
  Soulsow, Piktomant Striking Muse, Beschwörer und Gelehrter ihr Begleiter, Astrologe Earthly Star und Astral Draw,
  Weiser Eukrasia, Dunkelritter The Blackest Night, Paladin Divine Veil (Option), Gelehrter Recitation (Option),
  Tinkturen (nur wo „Tincture usage“ sie zulässt). Die Tinkturen gehen am Pull ohne Countdown nicht: Eine Burst-Arznei
  geht nur im Kampf oder im Countdown („Burst-Arznei nur im Kampf oder im Countdown“). Angriffe, die den Pull selbst
  bilden: vorgewirkte Zauber (Malefic, Stone, Ruin, Fire III, Veraero, Holy Spirit), Harpe, Air Anchor, Tomahawk,
  Lightning Shot, Unmend, Lückenschließer.
- *Ausgenommen, mit Grund:* Fenster mit Untergrenze (Weißmagier Regen und Benison bei 3 bis 5 s, Gelehrter Adloquium bei
  6 bis 7 s und Deployment bei 3 bis 4 s) erreicht Restzeit 0 nicht; für den Tank vor dem Pull gibt es die vorbeugenden
  Heilungen (Konzept 02, „Pflege auf dem Tank im Pull“). Der Ninja: Sein Countdown-Pfad setzt beim Fragen sein
  Ninjutsu-Ziel (Suiton), das dann außerhalb des Pfads Mudras auslöste; Suiton selbst ist ein Angriff und bliebe
  ausgesperrt – die Mudras liefen ins Leere.
- *Im Kampf:* Der Samurai eröffnet mit Meikyo und Gekko, Kasha, Yukikaze wie in der Eröffnung von The Balance; der
  Maschinist mit Reassemble vor Air Anchor; der Tänzer mit Standard Step. Der erste Treffer kommt um die Sperre je
  Vorbereitung später (eine Fähigkeit rund 0,6 s; Standard Step und zwei Schritte rund 3,5 s, die der Countdown ebenso
  kostet).
- *Optionen:* (0) Nullvariante unter *Ohne die Regel*. (A) Gebaut: der Countdown-Pfad bei Restzeit 0, nur ohne Schaden
  und ohne Bewegung, für jeden Job an einer Stelle. (B) Je Rotation eine eigene Vorbereitung: Jeder Job ohne sie
  behielte den Defekt, und jede Rotation trüge eine zweite Fassung ihres Countdown-Pfads. (C) Der ganze Pfad, auch
  Angriffe und Bewegung: Ein Lückenschließer oder ein vorgewirkter Zauber ersetzte den gewählten Pull-GCD. (D) Auch die
  Fenster mit Untergrenze: Sie erreichen Restzeit 0 nicht, und ihre Heilungen gingen in der offenen Welt ohne Bedarf.
- *Abwägung im Kampf:* (A) stärkt: Der Samurai hat Sen ab dem ersten GCD, der Maschinist Reassemble auf Air Anchor, der
  Tänzer Standard Step vor dem Pull. Schwäche: Der erste Treffer kommt um die Sperre später (0,6 s, beim Tänzer rund 3,5
  s). Chance: Kein Job braucht eine eigene Zeile. Bedrohung: ein Rudel, das vor dem Ende der Vorbereitung fällt. (0)
  verliert die Vorbereitung, (B) lässt Jobs aus, (C) und (D) ändern den Pull selbst. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt* – widerlegt am Mitschnitt (Gyofu vor Meikyo) und am Code. (2) *Option falsch: Die
  Verzögerung kostet mehr, als die Vorbereitung bringt* – an einem Gegner, der in Sekunden fällt (Dungeon-Rudel), kommt
  der erste Treffer später; die Vorbereitung ist aber dieselbe, die der Autor für den Countdown gewählt hat, und eine
  Fähigkeit kostet eine Sperre. *Preis:* bei Rudeln, die vor dem Ende der Vorbereitung fallen, die Sperre ohne Nutzen.
  (3) *Ausgeliefert, und nichts ändert sich:* Liefert der Pfad bei Restzeit 0 nichts Zulässiges, geht der GCD zuerst;
  die Spur schreibt je Pull eine Zeile „pull prepared: X before Y, no countdown“ mit der ersten vorbereitenden Aktion
  und dem GCD, vor den sie geht – weitere Vorbereitungen desselben Pulls nicht –, sodass ein Pull ohne Zeile das
  Ausbleiben zeigt.

### Countdown und Notfallslot

Die Countdown-Aktionen der Standardrotationen decken sich mit den Openern von The Balance (gelesen 25.10.2026, je Job
die erste Opener-Grafik, A346): Vorwirken des ersten Zaubers bei Paladin, Heilern, Black Mage, Summoner, Red Mage,
Pictomancer und Reaper; Fernangriff kurz vor dem Pull bei Warrior und Gunbreaker; The Blackest Night und Unmend beim
Dark Knight; Mudras und Suiton beim Ninja; Meikyo Shisui und True North beim Samurai; Standard Step beim Dancer;
Reassemble und Air Anchor beim Maschinisten. Beim Trank liegen einige um Sekunden anders (Gunbreaker vor dem Pull statt
nach dem zweiten GCD, Dancer im Kampf statt bei −1 s); seine 30 s decken die Fenster in beiden Fällen. Monk, Viper und
Dragoon springen am Ende des Countdowns ans Ziel, wenn es außerhalb der Nahkampfreichweite steht; die Regel gilt nur für
diese Nahkämpfer und steht in Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns“. Dragoon sonst: Standard-Opener
ohne Vorlauf, True Thrust zum Pull, Trank nach dem zweiten GCD.

*Die Variante mit Piercing Talon zum Pull* (The Balance, Dragoon Openers, Stand 27.06.2026, Patch 7.5, wörtlich gelesen
24.12.2026) gilt einem Ziel, an das niemand vor dem Pull in Nahkampfreichweite darf; der Schaden sei vergleichbar, und eine
einzige Eröffnung für alles sei ebenso gut. Sie ist im Countdown nicht gebaut (A1460): Piercing Talon mit 200 Potenz ginge rund 0,85 s vor dem Pull und
schöbe True Thrust auf 1,65 s danach; mit dem Sprung fällt er 0 bis 0,4 s danach. Das sind 1,25 bis 1,65 s oder ein halber bis
zwei Drittel GCD Verschiebung der ganzen Folge, bei rund 400 Potenz je GCD also 200 bis 265 gegen 200. Wird das Ziel erst mit dem Pull
anwählbar, geht der Sprung nicht, weil RSR im Kampf nur auf Befehl springt; Piercing Talon geht dann ohne eigene Regel, sobald
das Ziel angreifbar und der Spieler außer Reichweite ist und nicht so schnell herankommt, dass der Nahkampf-GCD mehr bringt
(„C4“, `MeleeWorthWaitingFor`).

Den Rollen-Notfall stellt `CustomRotation.EmergencyAbility` für jeden Job; welche Jobs eine eigene Notfallaktion haben,
steht in Konzept 02, „Wo die Gruppe auseinanderläuft“, bei Tanks und Nahkämpfern.

## Tötungsregeln: zuerst, gemeinsam, erst danach

Manche Gegner verlangen eine Reihenfolge, die keine Gefahrenrechnung findet: einer stirbt am nächsten Treffer, zwei
müssen zusammen fallen, einer erst nach einem anderen oder nur an einem Ort. Die Regeln gelten für jeden Job und jede
Zielart (`KillRules`, A588); welche Gegner sie betreffen, steht je Kampf im Konzept des Inhalts (Crucible: Konzept 21,
K12). Sie gehen der Zielart vor, wie die Gegner mit Vorrang und die Stopp-Markierung.

**1 · Ein Treffer tötet ihn: zuerst.** Trägt ein Gegner einen Zustand, dessen englischer Wirktext sagt „Taking damage
results in instant death" (Stone Curse 437, 1417, 4537, 5058; xivapi v2, 05.11.2026), ist er ein Gegner mit Vorrang
(`IsTopPriorityHostile`). *Im Kampf:* Im Medusa-Kampf von Brett 5 versteinert ihr Blick den cyclops piece; er stirbt
versteinert am ersten Treffer (BossModReborn 27be42256: „These will also instantly die upon taking any damage while
petrified", dort der höchste Vorrang) und deckt sonst nach der Versteinerung wieder die Arena mit Flächen ein. *Ohne
Option:* Der Nutzen steht im Wirktext – ein Treffer nimmt einen Gegner vom Feld –, und RSR kennt keinen Gegner, der so
versteinert stehen bleiben müsste. *Gegenthese:* Er steht außer Reichweite. Wie jeder Gegner mit Vorrang zählt er nur,
wenn eine Aktion ihn erreicht.

**2 · Gemeinsam fallen.** Eine Gruppe, deren Überlebende beim Fall eines Mitglieds eine Aktion beginnen – Wut, die die
Arena räumt, oder Wiederbelebung des Gefallenen –, muss so fallen, dass der Letzte vor dem Ende dieser Aktion liegt.
- *Fenster W:* die Wirkzeit dieser Aktion aus dem Aktionsblatt (`Cast100ms`), zur Laufzeit gelesen. Das Wirken endet
  im Mitschnitt 0,3 s vor dem Blattwert (Endlos-Schlag 48214: 8,7 statt 9,0 s); die Marge (W − T)/2 deckt das.
- *Schadensstrom r:* der größte LP-Verlust je Sekunde, den RSR in diesem Kampf an einem Mitglied der Gruppe gemessen
  hat, aus ihrer LP-Historie (`TimeToKillTracker`, Anteil je Sekunde mal maximale LP) – dein Schaden und der deines
  Begleiters. Du greifst eines nach dem anderen an, und das gerade angegriffene zeigt deinen Strom. Der Höchstwert
  sinkt nicht, solange ein Mitglied lebt (A687): Die Historie eines Gegners beginnt neu, sobald er LP zurückgewinnt,
  und ein frischer Fit über wenige Abtastungen zeigt fast nichts. In seinem Lauf vom 11.11.2026 (Brett 2, Lauf 4) fiel
  der Wert so 0,6 s vor der Freigabe von 155 auf 12 LP/s, während das Jüngere rund 570 LP/s verlor; die Rücklage
  schrumpfte von 698 auf 55 LP, das Ältere (526 LP) wurde frei, und das Jüngere fiel 0,85 s vor dem Ende seines
  Endlos-Schlags. Mit dem Höchstwert hätte RSR das Ältere gehalten, bis das Jüngere ebenfalls bei 698 LP stand; der Rest
  beider (höchstens 698 + 526 LP) fällt dann bei 570 LP/s in gut 2 s, beim Höchstwert 155 LP/s in knapp 8 s – beides
  innerhalb der 8,7 s, die der Endlos-Schlag im Mitschnitt wirkte.
- *Rücklage L = r × (W − T) / 2, je Paar.* Ein Mitglied mit höchstens L LP hält RSR zurück – kein Ziel, keine Fläche –,
  solange ein anderes lebendes Mitglied mehr als die L dieses Paars hat. Haben alle höchstens L, hält RSR keines mehr;
  die Zielart ordnet. Fällt dann eines, hat jeder Überlebende höchstens L: Bei gleichem Strom liegt er nach dem Weg
  T und (W − T)/2. Das setzt voraus, dass ein Mitglied auf dem Weg nach unten im Bereich „höchstens L“ ankommt.
  Das leistet der nächste Punkt.
- *Ein Treffer größer als L (A1386).* Schaden fällt in Treffern: Von über L fällt ein Mitglied direkt, während das andere
  noch voll steht. Deshalb hält RSR ein Mitglied auch, sobald dein größter Treffer in diesem Gebiet es fällen könnte
  (`CrucibleBoard.LargestOwnHit`) und ein anderes um mehr als L voller ist.
  - *Im Kampf:* Im Lauf vom 11.11.2026 ist L mit dem Höchstwert 155 LP/s und W = 9 s höchstens 698 LP; das Jüngere verlor
    dort rund 570 LP/s, ein GCD dieses Stroms sind rund 1.400 LP. Steht das Jüngere bei 1.200 und das Ältere bei 4.000
    LP, wechselst du jetzt zum Älteren und kommst zurück, sobald es höchstens 1.898 LP hat; ohne den Punkt nahm der
    nächste Treffer das Jüngere, und das Ältere begann mit 4.000 LP den Endlos-Schlag.
  - *Am Ende* hat der Überlebende höchstens deinen größten Treffer und L dazu. Das liegt im Fenster, wo dein Strom
    richtig gemessen ist: L ist dann das halbe Fenster und größer als ein Treffer; der Punkt greift nur, wo der Strom zu
    klein gemessen oder der Weg lang ist.
  - *Warum die Spanne L:* Ohne sie wechselte das Ziel unterhalb deines größten Treffers mit jedem Treffer.
  - *Nie beide:* Gehalten wird nur, wer weniger LP hat als der andere; das vollste Mitglied bleibt immer frei.
  - *Preis:* ein oder zwei Wechsel mehr, wo der Punkt greift; und ist das vollere gerade nicht anwählbar, wartest du beim
    anderen früher als bei L. Ein Treffer deines Begleiters zählt nicht in den größten Treffer; ist er größer als
    deiner, kann er das Mitglied noch fällen.
  - *Verworfen – die Rücklage selbst auf den größten Treffer heben:* Ein seltener großer Treffer, größer als die vollen
    LP beider, höbe L über beide; dann hielte die Regel keines mehr, und ihr Schutz fiele ganz weg.
- *Weg T (A730):* die Zeit, die du vom Gefallenen zum Überlebenden brauchst – ihr Abstand, weniger der Reichweite
  deines Jobs (`DataCenter.JobRange`) und des Trefferkreises des Überlebenden, geteilt durch deine Laufgeschwindigkeit;
  0, wo der Überlebende schon in Reichweite steht, also für Fernkämpfer fast immer. Die Geschwindigkeit liefert
  BossModReborn (`AI.PlayerSpeed`: Grundgeschwindigkeit mal Zuschlägen, `WorldStateGameSync`, 2087153c2); ohne
  BossModReborn misst RSR sie an deiner letzten Bewegung von mindestens einem GCD, als gelaufener Weg über die Zeit.
  Sprint hebt diese Messung, und eine zu hohe Geschwindigkeit verkürzt den Weg: Der Fehler führt zur Rücklage ohne Weg,
  nie dazu, dass RSR gar nicht hält. Eine gerade Strecke über die Zeit wäre falsch: Kurven drückten sie,
  und ein zu langer Weg über W schaltete das Halten ab. Ohne beide Werte bleibt T bei 0. Ist T
  mindestens W, erreichst du den Überlebenden nicht vor dem Ende seiner Aktion; dann hält RSR ihn nicht, denn Warten
  ändert daran nichts.
- *Wer lebt* (für Regel 2 und 3): jeder Gegner der Objekttabelle des Spiels mit LP über null, der in diesem Gebiet
  schon einmal anwählbar war, auch wenn er es gerade nicht ist oder unverwundbar ist (A683). Seine Aktion beim Fall
  eines anderen beginnt er auch dann. Die Gegnerliste von RSR führt nur anwählbare Gegner und taugt allein dafür nicht.
  Nie anwählbare Figuren zählen nicht: In jedem Tablitauren-Kampf seines Laufs vom 11.11.2026 standen sechs
  unsichtbare Figuren mit 44 LP und den Namen der Tablitauren in der Objekttabelle (A687) – Helfer, die Zauber
  ausführen. Gezählt hielt die Regel sie in jedem Kampf fest, und ein Helfer über einer kleinen Rücklage hätte ein
  echtes Mitglied bis zum Verfall des Stroms gesperrt. Dasselbe Merkmal trennt in `EnemyDanger` echte Gegner von
  Helfern (A674).
- *Warum die Hälfte:* Die andere Hälfte des Fensters bleibt für den Weg zum Überlebenden – nach dem Fall des ersten steht
  er nicht neben dir – und für einen Strom, der am Ende sinkt (Begleiter zieht sich zurück, Bewegung). Mit dem ganzen
  Fenster wäre nichts für den Weg übrig; mit weniger als der Hälfte wechselt das Ziel öfter, ohne dass die Lage am Ende
  sicherer würde: Sie hängt an L, nicht an der Zahl der Wechsel.
- *Wechsel:* zwei je Gruppe – erst bis L auf das eine, dann bis L auf das andere, dann nacheinander zu Ende. Die Zielart
  „das vollere zuerst" wechselte ohne Spanne mit jedem Treffer, mit fester Spanne (Daedalus: 10 % der LP; BossModReborn:
  30 % der LP des Jüngeren) ist der Rest beim ersten Fall eine Zahl ohne Bezug zum Fenster: bei 30 % ein Drittel der LP in
  den 9 s des Endlos-Schlags (48214, `Cast100ms` 90).
- *Begleiter:* Er folgt deinem Ziel („Gegner mit Stacheln": binnen 0 bis 1,7 s, zweimal 4 bis 6 s); bis dahin trifft er
  das zurückgehaltene Mitglied weiter. Was er in dieser Zeit wegschlägt: sein Anteil (Brett 1: rund ein Drittel deines
  Schadens) bis 1,7 s lang gegen W/2 des ganzen Stroms, klein; im längsten Fall (6 s) ein Drittel des Stroms über 6 s,
  also 2 von 4,5 Strom-Sekunden der Rücklage bei W = 9 s – fast die Hälfte, nicht klein. Preis: Im längsten Fall bleibt
  das Restfenster um bis zu 2 Strom-Sekunden kleiner; wie oft der Begleiter 4 bis 6 s braucht, ist unbelegt (zweimal in
  Brett 1).
- *Vor der ersten Messung* (r unbekannt) hält RSR nichts: Alle Mitglieder stehen dann noch voll.

**3 · Erst nach einem anderen, nur an einem Ort, oder nur zu einer Zeit.** Ein Gegner, dessen Fall schadet, solange ein
anderer lebt, außerhalb eines Ortes oder zu einer Zeit, ist in dieser Lage kein Ziel; wo sein Fall selbst schadet,
trifft ihn auch keine Fläche. Die Lagen stehen je Kampf in Konzept 21, K12; ein Ort ist ein Bodenobjekt des Kampfes mit
dem Wirkradius der Aktion, die es legt; eine Zeit liest RSR an dem Objekt, das sie anzeigt, und an der gemessenen
Laufzeit deines Tastendrucks bis zum Treffer. Schadet sein Fall zu spät ebenso – ein Wirken, das ungebrochen dasselbe
auslöst –, geht er außerhalb dieser Zeit jedem Gegner vor wie in Regel 1.

*Nummerierte Gegner der Schatzkarten-Dungeons (A1678).* Fünf Gegner mit den Nummern 1 bis 5 auf dem Namensschild geben die volle Beute nur, wenn sie
in dieser Reihenfolge fallen (BossModReborn 078172423, Werkzeugquelle: die Reihenfolge 1 bis 5 gibt die höchste Beute). Die strenge
Reihenfolge („Treasure dungeons - Strict numbered mob order“, ab Werk an) nimmt jede höhere Nummer aus der Zielwahl, solange eine kleinere lebt.
Flächen treffen sie weiter, und das soll so sein: Jeder Treffer dort ist Schaden, den die Gruppe später nicht mehr braucht. Nur der letzte Treffer
darf nicht zu früh kommen. Deshalb trifft eine höhere Nummer keine Fläche mehr, sobald dein größter Treffer in diesem Gebiet sie fällen könnte.
- *Gemessen (Mitschnitte vom 06. und 21.12.2026, je ein Satz, beide in der richtigen Reihenfolge gefallen):* Am 21.12., vor der strengen
  Reihenfolge in RSR, nahmen drei Flächen beim Aufzug der 5 fast die Hälfte ihrer LP, Einzeltreffer und Schaden über Zeit den Rest: Beim Fall der 4
  stand sie bei 12 %. Ein einziger Treffer der größten Fläche des Weißmagiers (Afflatus Misery) machte dort 186.330 Schaden, 94 % der vollen LP eines
  solchen Gegners; er fällte die 3 gut eine Sekunde nach der 2. Eine angeschlagene höhere Nummer fällt so an einem Flächentreffer.
- *Nullvariante:* Flächen immer erlauben. Eine große Fläche um die kleinste Nummer fällt dann die angeschlagene Nachbarin zuerst, und die Beute sinkt.
- *Verworfen – gar keine Fläche auf höhere Nummern:* Sie kostet die Fläche auf vier von fünf Gegnern über den ganzen Satz (42 und 34 s in den beiden
  Mitschnitten), obwohl erst der letzte Treffer schadet.
- *Verworfen – Fläche nur, solange die höhere Nummer voller ist als die kleinere:* Nach dem Fall der ersten stehen die übrigen etwa gleich; die Fläche
  wäre dann fast immer gesperrt.
- *Preis:* Der Schaden der Mitspieler zählt nicht; ihre Fläche kann die Reihenfolge weiter brechen. Ist ein eigener Treffer noch unterwegs, während der
  nächste fällt, liest RSR die LP vor ihm; der größte Treffer enthält kritische Treffer und deckt den gewöhnlichen Fall.
  Gemessen wird an deinem größten Treffer, nicht an der Aktion, die gerade fällt: Nach einem Afflatus Misery sperrt das auch kleinere Flächen früher, als sie müssten.

*Beutegegner, die nach einer Weile verschwinden*, gehen allen anderen vor („Treasure dungeons - Timed mob logic“). In der Aquapolis sind das Goblin
Treasure Hunter (5058) und Arges (5059): Ihre Namenszeilen stehen im Blatt unmittelbar vor denen der übrigen Aquapolis-Gegner, und das Wiki nennt
goldene Goblins und Arges als Bonusgegner (consolegameswiki, „The Aquapolis“, 31.12.2026 wörtlich gelesen). Dass sie verschwinden, ist für die Aquapolis
unbelegt; bleiben sie stehen, ändert der Vorrang nur, wer zuerst fällt.

*Einstellung* „Kill rules of known fights", ab Werk an: Regeln 2 und 3; aus greift RSR diese Gegner an wie jeden. Regel
1 gilt ohne Einstellung; die nummerierten Gegner folgen allein ihrer eigenen. Die Eier des Zu (Konzept 21, K12) folgen ihrer eigenen Einstellung
„Crucible of the Unbroken - Zu logic“ (A572).

*Spur:* Je Gegner und Wechsel eine Zeile ins `DefenseTrace.log`: beim Zurückhalten „kill rule: X held“ mit dem Grund,
bei Gegnern, die gemeinsam fallen sollen, dazu Rücklage, Strom, Fenster und Weg; beim Freigeben „kill rule: X released“
nur mit dem Grund – die Regel hält ihn nicht mehr, oder er ist gefallen –, frühestens einen GCD nach der Zeile des
Zurückhaltens. Ein Halt, der kürzer als ein GCD dauert, steht so mit seiner Freigabe einen GCD später in der Spur.

*Verworfen:* (a) Statt eigener Regeln nur BossModReborns Rang nehmen („BossModReborns Reihenfolge und Sperren“): Er kennt weder das
Fenster des Überlebenden noch deinen Schaden, und ohne Modul gäbe es keine Regel. (b) Die Rücklage als feste Spanne der LP (Daedalus, BossModReborn): ohne Bezug zum
Fenster und zum eigenen Schaden. (c) Eine Gruppe nur über die Zielart „das vollere zuerst" ordnen: Flächen träfen beide
weiter, und das zurückgehaltene Mitglied fiele mit ihnen. (d) Der Strom als Summe über die angreifbaren Mitglieder: Beim
ersten Zurückhalten fiele er auf den Verlust des anderen, das bis dahin nicht geschlagen wurde, die Rücklage auf null,
und das zurückgehaltene fiele doch.

*Nullvariante und Abwägung im Kampf:* (0) Ohne Tötungsregeln ordnet die Zielart: Fällt ein Tablitaur vor dem anderen,
beginnt der Überlebende seinen Endlos-Schlag; der versteinerte cyclops piece steht wieder auf und deckt die Arena mit
Flächen ein. (A) Gebaut: Regeln 1 bis 3. Dazu die Verworfenen (a) bis (d). Stärke von (A): Die Reihenfolge folgt dem
Fenster aus dem Blatt und dem eigenen gemessenen Schaden, mit und ohne BossModReborn. Schwäche: zwei Zielwechsel je
Gruppe, der Kampf dauert um Wechsel und Weg länger. Chance: Konzept 21, K12 führt die Lagen je Kampf. Bedrohung: ein
Treffer, größer als jeder bisher in diesem Gebiet, und ein Begleiter, der 4 bis 6 s bis zum neuen Ziel braucht.
(0) lässt die Aktion des Überlebenden zu, (a) bis (d) haben keinen Weg ohne BossModReborn oder keinen Bezug zum Fenster.
Es überwiegt (A).

*Gegenthese 1 – Ein Mitglied ist eine Weile nicht anwählbar:* Es zählt weiter („Wer lebt").
- *Gemessen (Konzept 21, „K12 – Tötungsregeln der Bretter“, *Tablitauren, Brett 2 – gemeinsam*):* Der Ältere Tablitaur
  ist für seinen Endlos-Schwung 26 s nicht anwählbar.
- *Was ohne das geschieht:* Zählt die Regel nur angreifbare Mitglieder, gibt sie in dieser Zeit den anderen frei; dort
  kam der Jüngere dem Fall auf etwa 3 s nahe, und beide fielen nur deshalb 2 s nacheinander, weil der Ältere rechtzeitig
  zurückkam.
- *Was gedroht hätte:* Fällt einer, während der andere nicht anwählbar ist, läuft dessen Fenster ab, ohne dass jemand
  ihn treffen kann.
- *Preis:* Bleibt ein Mitglied nach seiner ersten Anwählbarkeit für immer unangreifbar, wartet RSR mit dem anderen.
  Die Spur nennt den Halt mit Grund, und von Hand geht es weiter. Ein solches Mitglied nennt keine Quelle, und sein
  Überlebender begänne seine Aktion ohnehin. Ein Mitglied, das nie anwählbar war, zählt nicht („Wer lebt"); ein
  echtes, das erst spät anwählbar wird, zählt ab dann – vorher hält es kein anderes zurück.
*Gegenthese 2 – Der Begleiter oder ein DoT trifft das zurückgehaltene Mitglied:* Die Flächensperre gilt für
deine Aktionen und die Flächen, die dein Begleiter auf deinen Befehl wirkt („Gegner, die keine Fläche treffen darf“); seine automatischen
Angriffe und ein laufender DoT schlagen weiter. Preis: Das zurückgehaltene Mitglied verliert weiter LP. Reicht das bis zu seinem Fall, bevor das andere bei L steht, beginnt die Aktion des Überlebenden
doch – so selten wie ein Begleiter, der eine Rücklage von W/2 des ganzen Stroms allein abträgt.
*Gegenthese 3 – Die Gruppe steht weit auseinander:* Liegt der Weg zum Überlebenden über W/2, reichte eine Rücklage von
r × W / 2 nicht. Abgedeckt durch den Weg T („Weg T“, A730): Die Rücklage schrumpft um den Weg, und beide fallen näher
beieinander. *Preis:* Eine kleinere Rücklage hält später und enger: Beide Mitglieder werden weiter heruntergebracht, bevor eines
fällt, und der Kampf dauert um Zielwechsel und Weg länger. Wo der Gefallene liegt, schätzt RSR mit seinem jetzigen Ort;
wechselst du vorher das Ziel, ist der Weg kürzer als gerechnet, und RSR hält nur enger als nötig.
*Gegenthese 4 (ausgeliefert, und nichts ändert sich):* Die Zielwahl kennt die zurückgehaltenen Gegner weiter. Widerlegt:
Sie fehlen in der Gegnerliste (`DataCenter.AllHostileTargets`), aus der jede Aktion ihr Ziel wählt, und stehen in der
Liste, die Flächen meiden.
*Gegenthese 5 – Der Höchstwert überschätzt den Strom:* Ein Burst hebt den Fit über 30 s, danach sinkt der wahre Strom.
Die Rücklage ist W/2 des Höchstwerts; der Überlebende liegt dann auch bei einem doppelt so hohen Höchstwert wie dem
wahren Strom noch innerhalb von W. Dass sich ein Fit über 30 s durch einen Burst nicht verdoppelt, ist ein Schluss aus
der Fensterlänge, nicht gemessen. Preis: ein früherer Halt, der den Kampf um wenige Sekunden verlängert.

### BossModReborns Reihenfolge und Sperren

**Was gilt (A1702).** Läuft ein Kampfmodul von BossModReborn (ab 7.5.8.40, `Hints.GetTargets`), nennt es zu jedem Gegner eine Rangzahl. RSR nutzt sie
zweifach, in PvE, für jeden Job und jede Rolle:
- *Reihenfolge:* Unter den Gegnern, die eine Aktion erreicht, wählt RSR nur noch unter denen mit dem höchsten Rang; dort entscheidet wie sonst die
  Zielart. Ein Gegner, den das Modul nicht nennt, hat Rang 0. Weil nur zwischen erreichbaren Gegnern verglichen wird, steht RSR deshalb nie still:
  Ist der niedrigste Rang der einzige in Reichweite, greift RSR ihn an.
- *Sperre:* Rang −4 heißt bei BossModReborn „attacking this enemy will probably lead to a wipe“. Ein solcher Gegner ist kein Ziel, keine Fläche
  trifft ihn, und steht er im Ziel, ruht dein Auto-Angriff, bis die Sperre fällt.

| Rang | Bedeutung bei BossModReborn | Was RSR daraus macht |
|---|---|---|
| 1 und höher | zuerst: Adds vor dem Boss, unter ihnen nach Dringlichkeit | geht vor |
| 0 | im Kampf mit dir oder der Gruppe | wie jeder |
| −1 | stirbt schon am Treffer, der unterwegs ist, oder bringt nichts | nur, wenn sonst keiner erreichbar ist |
| −2 | nimmt keinen Schaden; steht über 12 Yalm höher oder tiefer; gehört zu einer fremden FATE | ebenso |
| −3 | kämpft nicht oder gegen eine fremde Gruppe; in wenigen Kämpfen der falsche Gegner für deine Rolle | ebenso |
| −4 | Treffer schadet der Gruppe | nie, solange der Rang gilt |

*Im Kampf:*
- Leviathan (Extrem): Sahagin und Boss stehen zugleich im Feld, und der Boss wirft Schüsse zurück (Veil of the Whorl 478, „Reflecting damage dealt by
  ranged attacks“). Ein Barde mit der Zielart „meiste LP“ schösse auf den Boss; mit der Reihenfolge fällt zuerst der Sahagin.
- Be Gu (Pharos Sirius, schwer) wirkt Shocking Counter: Wer schlägt, wird getroffen. RSR hält an, bis der Zustand weg ist, auch den Auto-Angriff.
- Shinryu (Extrem, Unreal): Die Reiryu müssen voll geheilt werden. Ohne Sperre griffe RSR sie an, und die Heiler heilten dagegen.
- Suzaku (Extrem): Die Vögel sollen außerhalb der Flächen fallen, die ihre Federn legen („Kill birds outside of AOEs!“). RSR schlägt einen Vogel erst,
  wenn er draußen steht.

*Wer vorgeht:* die Stopp-Markierung, dann RSRs eigene Gegner mit Vorrang (Regel 1, die Zeitregel aus 3, Beutegegner), dann diese Reihenfolge, dann
die Zielart. Ein ausgesprochener Befehl für eine Zielart übergeht die Reihenfolge, nicht die Sperre. Beim Verteilen eines Schadens über Zeit
zählen Ränge über 0 wie 0: Der Boss lebt am längsten, und sein DoT soll nicht warten, bis die Adds liegen.

*Wo die Sperre nicht gilt* (der Rang ordnet dort weiter, er sperrt nicht):
- *Kämpfe einer Quest:* Dort hält BossModReborn mit −4 nur seine eigene Automatik zurück (Naadam, The Rematch, Uldah's Most Wanted und andere). RSR
  stünde still, obwohl Schaden gebraucht wird.
- *Trainingspuppen:* In der Halle der Neulinge trägt jede Puppe −4, weil die Automatik dort eine Übung vorführt.
- *Gegner mit Directional Parry:* Welche Seite pariert, misst RSR selbst und lässt den Gegner nur aus, wo ein anderer steht („Gegner, die deine Seite
  pariert“).
Im Crucible gilt beides nicht: Dort ordnen die gemessene Gefahr und die Tötungsregeln der Bretter (Konzept 21, K12), die aus denselben Modulen stammen
und dazu den eigenen Schaden kennen.

*Ohne BossModReborn*, ohne Modul oder mit einer älteren Fassung wählt RSR nach Zielart und eigenen Regeln.

*Geprüft (BossModReborn 7.5.8.40, 4be471545 vom 31.12.2026, Werkzeugquelle):* Rund 600 Moduldateien aller Erweiterungen setzen Ränge. Alle Stellen mit
−4 sind einzeln gelesen. Außerhalb von Quests, Puppen und Crucible steht hinter jeder ein Schaden für die Gruppe oder ein Gegner, den dein Angriff nicht
erreicht. Zwei hängen an der Aufgabenverteilung im Fatal (Garudas Federn, Ifrits Nägel im UWU); der Boss bleibt dort angreifbar.

*Einstellung* „Follow BossModReborn's target order“, ab Werk an, weil Adds, die zu spät fallen, und Gegner, die niemand treffen darf, die Gruppe töten;
aus gilt weder Reihenfolge noch Sperre.

*Spur:* „bossmod order: … first (rank n)“ bei jedem Wechsel der vorderen Gegner, „bossmod order: X forbidden“, „… free again“ und, ist er tot oder fort, „… gone“ je Sperre.

*Kosten:* Lesen der Liste je Aktualisierung 5 µs bei einem Gegner, 19 µs bei zwölf (gemessen 31.12.2026, .NET 10), nur solange ein Modul läuft.

*Optionen im Kampf:*
- (0) Nichts übernehmen: Die Zielart entscheidet. „Meiste LP“ lässt Adds stehen, „wenigste LP“ greift Gegner an, die leben müssen.
- (A) Gebaut: Reihenfolge weich, Sperre hart. *Stärken:* jeder Kampf mit Modul, ohne eigene Liste. *Schwächen:* gilt nur mit Modul; ein Fehler darin
  lenkt RSR um. *Chancen:* Neue Kämpfe kommen mit BossModReborns Modulen. *Bedrohungen:* eine Sperre, die nur seine Automatik meint – ausgenommen,
  wo gefunden, und jede steht in der Spur.
- (B) Auch −1 bis −3 sperren: Ein Boss, den gerade eine andere Gruppe hält, trägt −3; RSR stünde still.
- (C) Nur sperren, nicht ordnen: ließe den häufigeren Fall liegen, das Add, das zuerst fallen muss.
Es überwiegt (A).

*Gegenthese 1 – RSR verlässt mit einem Tank den Boss:* Ein Tank schlägt das Add in seiner Reichweite. Seine Bedrohung am Boss trägt die Haltung, und
eine Fläche trifft beide; wo eine Rolle beim Boss bleiben soll, setzen die Module den Rang nach Rolle (Leviathan).
*Gegenthese 2 – Der Burst geht in ein Add:* Das Add liegt schneller, und dafür nennt das Modul es zuerst. Preis: Wo der Boss mehr gebracht hätte, fehlt
Schaden am Boss, nicht Sicherheit.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* In Kämpfen ohne Adds und ohne Modul ändert sich nichts. Es ändert sich, wo mehrere Gegner in
Reichweite stehen und ihr Rang verschieden ist.

## Unterbrechen, Betäuben, Provozieren: welcher Gegner

*Was gilt (A612):*
- **Gestoppt wird nur, was jemanden bedroht.** Das Wirken eines Gegners bricht RSR nur ab, wenn er im Kampf ist – das
  Spiel führt ihn so, er hat ein Ziel, oder sein Wirken zielt auf einen anderen (`ObjectHelper.IsEngaged`) – oder wenn
  sein Wirken eine Fläche ist, die dich oder zwei Mitglieder erreicht (`ObjectHelper.CastAreaReachesParty`). Das gilt
  für jede Unterbrechung über `ObjectHelper.CanInterrupt` (Zwischenruf, Stolperfalle, Haarscharfer Schuss, Phantom- und
  Blaumagier-Aktionen), für den Tiefschlag auf ein Wirken, das Zwischenruf nicht nimmt, und für den Stopp der Heiler und
  Magier mit Betäubung oder Schlaf (Konzept 08, „Ein gegnerisches Wirken stoppen").
- **Jede Form und Länge zählt (A1667).** Jedes unterbrechbare Wirken, das jemanden bedroht, wird unterbrochen: auch ein
  Kegel, ein Ring, eine kleine Fläche und ein kurzes Wirken, solange mehr davon übrig ist als die Laufzeit des Drucks
  (`ObjectHelper.CanStillBeStopped`), bei einer Betäubung dazu die Zeit, bis sie greift (Konzept 08, „Wann eine
  Kontrolle greift“). Stolperfalle geht dabei nur auf einen Nicht-Boss, den eine Betäubung noch trifft;
  das unterbrechbare Wirken eines Bosses stoppen Zwischenruf, Haarscharfer Schuss und die übrigen echten Unterbrecher.
- **BossModReborn nennt, was sonst erst der erste Treffer lehrt (A1702).** Sagt sein Modul, dass ein Wirken zu betäuben ist
  (`ShouldBeStunned`), stoppt RSR es wie ein bekannt schädliches, auch wenn es weder unterbrechbar ist noch je gesehen wurde, und auch bei einem Boss:
  Teratotaur (Qarn) legt mit Mortal Ray Doom, und eine Betäubung bricht es ab (Konzept 08, „Erkennung“). Wirken zwei Gegner zugleich unterbrechbar, geht der vor, dessen Wirken das Modul
  zu unterbrechen nennt (`ShouldBeInterrupted`): Zwischenruf ist erst nach 30 s wieder bereit. Eine Unterbrechung, die RSR sonst ausließe, bringt
  diese Meldung nicht, weil RSR jedes unterbrechbare Wirken eines kämpfenden Gegners schon stoppt.
- **Das Ziel wählt jede Aktion selbst.** RSR führt alle Gegner, deren Wirken eine Unterbrechung stoppen soll
  (`DataCenter.InterruptCandidates`), und alle, die ein Tank provozieren soll (`DataCenter.ProvokeCandidates`), in je
  einer Liste. Jede Aktion nimmt den ersten davon, der unter ihren eigenen Zielen steht: in ihrer Reichweite und nach
  der Zielart der Einstellungen angreifbar. Die Verzögerungen der Einstellungen („Interrupt delay", „Provoke delay")
  laufen ab dem ersten Kandidaten; ein Wirken mit höchstens einem GCD Rest geht sofort (A500), ebenso ein
  Gegner, dessen Provokation nicht warten kann – je Gegner verfolgt, wann er sich einem Mitglied zugewandt hat.
  `DataCenter.InterruptTarget` und `DataCenter.ProvokeTarget` bleiben als der erste bereite Kandidat für die
  Statusflaggen und abgeleitete Rotationen.

*Im Kampf:*
- Ein Tank zieht in Pilgers Pfad allein eine Gruppe; daneben zaubert ein noch nicht gezogener Gegner. RSR unterbricht
  ihn nicht; sonst zöge der Zwischenruf ihn als zweite Gruppe dazu: Allein in einem Gebiet stellt die Zielart
  „All targets when solo in duty" (ab Werk) jeden Gegner als angreifbar.
- Zwei Gegner zaubern unterbrechbar, einer 15 y, einer 35 y entfernt, und der ferne steht in der Liste vorn. Ein Barde
  unterbricht den nahen. Mit nur einem Kandidaten je Bild unterbräche er keinen, bis der ferne fertig oder tot ist – in
  der Gruppe ebenso, wenn der vordere ein noch nicht gezogener Gegner ist, den die Zielart ausschließt.
- Ein Gegner 30 y entfernt greift einen Magier an, ein zweiter 10 y entfernt den Heiler. Der Tank provoziert den nahen,
  statt auf den fernen zu warten.
- Ein Boss wirkt einen unterbrechbaren Kegel auf den Tank. Der Barde unterbricht ihn mit Haarscharfem Schuss, der Tank
  mit Zwischenruf. Mit einer Sperre für Kegel hielte der Barde seinen Schuss bereit und sähe zu, und der Tank hätte
  keinen Stopper: Tiefschlag geht nicht auf Bosse.

*Begründung:*
- Eine Sperre nach der Form hat keinen Grund im Kampf. Sie stammt aus RotationSolver vom 31.01.2023 und hing damals an
  einer Einstellung, die sie abschalten konnte; heute schaltet dieselbe Einstellung, „Interrupt enemy casts“, die
  Unterbrechung ganz, und ihr Text nennt keine Ausnahme. Gedacht war sie als Sparen für ein Wirken, dem niemand
  ausweichen kann [Schätzung: aus der Wahl der Formen]. Zwischenruf und Haarscharfer Schuss haben aber keinen anderen
  Nutzen und sind nach 30 s wieder bereit; das Wirken, das jetzt landet, wiegt schwerer als eines, das vielleicht kommt.
- Ein einziger Gegner je Bild aus der ganzen Feindesliste – bis 48 y, in der Reihenfolge der Objekttabelle, nicht nach
  Entfernung (`GetAllTargets`) –, bei dem erst die Aktion prüft, ob er in ihrer Reichweite liegt und angreifbar ist,
  ließe die Aktion liegen, sobald er außerhalb liegt, auch wenn ein zweiter erreichbar ist (A612).
- Ein Gegner außerhalb des Kampfes zielt mit seinem Wirken auf niemanden; es abzubrechen schützt niemanden und zieht
  ihn. BossMod nimmt deshalb bei jeder Unterbrechung und Betäubung seiner KI nur Gegner im Kampf: „deep dungeon enemies
  can randomly cast interruptible spells out of combat - interjecting causes aggro" (ffxiv_bossmod a9f4e5f1f vom
  20.01.2025, in BossmodReborn 27be422 vom 05.11.2026 unverändert; Werkzeugquelle).
- Sein Mitschnitt vom 26.10.2026 (Pilgers Pfad, Ebenen 71–90, A427): Wirken vor der ersten Berührung mit der Gruppe kam
  von Gegnern, die gerade gezogen wurden (2 bis 11 s davor; sie haben ein Ziel und bleiben Kandidaten), und von nicht
  anvisierbaren Helfern der Bosskämpfe, die in keiner Feindesliste stehen. Einen ungezogenen Zauberer zeigt dieser
  Mitschnitt nicht; dafür steht BossMod.

*Verworfen:* (a) Den einen Kandidaten auf die größte Reichweite der eigenen Unterbrechungen begrenzen: Jede Aktion hat
ihre eigene (Zwischenruf 3 y, Haarscharfer Schuss 25 y), und die Zielart bliebe außen vor. (b) Ungezogene Gegner ganz ausnehmen:
Trifft ihre Fläche die Gruppe, schützt der Abbruch. (c) Die Liste nach Entfernung sortieren: Die Zielart bliebe außen
vor, und die nächste Aktion fände wieder nur einen Gegner. (d) Kegel, Ringe und kleine Flächen nur unterbrechen, wenn
sie dich oder zwei Mitglieder erreichen: Der Kegel auf den Tank träfe dann ungestört.

*Nullvariante und Abwägung im Kampf:* (0) Ein Kandidat je Bild aus der ganzen Feindesliste, auch ungezogene Gegner – der
Zwischenruf zieht in Pilgers Pfad eine zweite Gruppe, und ein Kandidat außer Reichweite blockiert die Unterbrechung des
nahen. (A) Gebaut: nur bedrohliches Wirken, jede Aktion nimmt den ersten Kandidaten in ihrer Reichweite. Dazu die
Verworfenen (a) bis (c). Stärke von (A): Der nahe Zauberer wird unterbrochen, kein Rudel wird durch eine Unterbrechung
gezogen. Schwäche: Ob ein gerade gezogener Gegner sofort als kämpfend gilt, ist unbelegt (Gegenthese 1). Chance:
Dieselbe Liste dient Betäubung und Schlaf der Heiler und Magier. Bedrohung: ein ungezogener Zauberer, dessen Fläche die
Gruppe knapp verfehlt und der danach doch angreift. (0) zieht Rudel und lässt Unterbrechungen liegen, (a) bis (c) lassen
die Zielart außen vor oder gefährden die Gruppe. Es überwiegt (A).

*Gegenthese 1 – Ein gerade gezogener Gegner zählt noch nicht als kämpfend:* Ob das Spiel ihn sofort so führt, ist nicht
belegt. Sein Ziel und ein Wirken auf jemanden tragen die Erkennung auch ohne; ein Wirken ohne beides, das die Gruppe
trifft, zählt über die Fläche.
*Gegenthese 2 – Eine Unterbrechung hilft einem anderen Spieler:* Ein Gegner, der einen fremden Spieler angreift,
hat ein Ziel und bleibt Kandidat; daran ändert sich nichts.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* In der Gruppe schloss die Zielart ungezogene Gegner schon aus,
und meist zaubert nur einer. Dann ändert sich nichts; es ändert sich, sobald mehrere zaubern oder einer außer Reichweite
vorn steht – in Rudeln mit mehreren Magiern, in der offenen Welt und in Kreszentia mit vielen Gegnern im Umkreis.

**Provoziert wird nur für die eigene Gruppe (A1055).**
- *Was gilt:* Ein Gegner, der einen Spieler außerhalb deiner Gruppe angreift oder dessen Begleiter, ist kein Ziel für
  Provozieren (`ObjectHelper.CanProvoke`). Für die Lage „ein Co-Tank in Gefahr“ (`TakesEnemyFromCoTank`) gilt dasselbe.
  Der Abstand zu dir zählt nicht; wann ein naher Gegner der Fläche bleibt, steht in Konzept 02, „Ein Gegner auf einem
  Nicht-Tank, während Herausforderung abklingt“.
  Mit „Provoke any enemy not on the Don't provoke list“ entfällt sie für den allgemeinen Fall, wie dessen Text sagt
  („Skips RSR's usual checks“). Für den Co-Tank gilt sie immer, denn dessen Text nennt den Co-Tank. Dieselbe Liste trägt
  den Fernangriff des Tanks (Konzept 02, „Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt“), der damit
  ebenso nur für die eigene Gruppe geht. Das gilt auch in der eigenen FATE: Einen Gegner der FATE, der ein Mitglied
  ohne Tankrolle angreift, provoziert RSR; einen, der einen Fremden angreift, nicht.
- *Was als Gruppe zählt:* Mitglieder, die RSR als Gruppe führt (`IsParty`: die Gruppenliste des Spiels und, nach deinen
  Einstellungen, Chocobo, NPC-Begleiter und freundliche NPCs). Dazu kommt jede Figur, die kein Spieler ist und keinem
  fremden Spieler gehört. Trust-Begleiter und Eskorten bleiben so Ziele, auch wenn ihre Einstellung aus ist.
- *Bindender Text:* „Provoke an enemy that is attacking a non-tank party member“ („Provoke when there is another tank in
  the party“) und „you provoke an enemy off the co-tank“ („Take the enemy from a co-tank in danger“). Der Code prüfte nur,
  ob das Ziel des Gegners kein Tank ist, mit jeder Figur in 48 y. Ein Tank provozierte deshalb einen Gegner, der einen
  Fremden jagte, und zog ihn auf sich. Das betrifft die offene Welt, Eureka, Bozja und
  Kreszentia.
- *Anlass:* Daedalus cefa3204 (12.12.2026, Werkzeugquelle, eine Notiz): In Eureka nahm sein Tank einen Gegner, der einen
  Fremden an der Gruppe vorbei jagte. Am Code von RSR bestätigt.
- *Im Kampf:* In Kreszentia jagt ein Gegner einen fremden Magier an dir vorbei. RSR provoziert ihn nicht, und er läuft
  weiter; ohne die Regel zöge RSR ihn auf dich, und dein Heiler müsste einen Gegner mehr tragen. Greift er dich oder
  dein Mitglied an, provoziert RSR.
- *Allianz:* Ein Mitglied einer anderen Gruppe der Allianz ist nach dem bindenden Text („party member“) kein
  Gruppenmitglied; RSR provoziert dort nicht. Preis: Ein Gegner auf dem Heiler einer anderen Allianzgruppe bleibt dort,
  bis jemand ihn holt; vor dieser Regel hätte RSR ihn genommen. Ob deren Tank ihn holt, ist kein Grund, denn das
  Verhalten anderer Spieler trägt keine Regel.
- *Optionen:*
  - (0) Nullvariante: Der Tank zieht fremde Gegner, gegen den Text.
  - (a) Gewählt: Fremde Spieler und ihre Begleiter ausnehmen; Gruppe und NPCs bleiben Ziele.
  - (b) Nur `IsParty`: Trust-Begleiter fielen heraus, wenn ihre Heil-Einstellung aus ist. Für deine Begleiter wäre das
    eine Verschlechterung.
  - (c) Auch die Allianz einschließen: gegen den Text; nur mit einem neuen Text einer eigenen Option möglich.
- *Gegenthesen:*
  - (1) „Einem Fremden zu helfen ist gut.“ Ob er Hilfe will, entscheidet nicht RSR. Ein gezogener Gegner kostet deine
    Gruppe Sicherheit, und das wiegt schwerer (Spielweise).
  - (2) „In einer FATE helfen alle.“ Ob ein Fremder Hilfe will, entscheidet auch dort nicht RSR (Gegenthese 1). Preis:
    Ein Gegner der FATE auf einem fremden Spieler bleibt dort, bis dieser oder ein anderer ihn holt. In der eigenen FATE
    gilt dasselbe wie außerhalb: Ein Gegner auf deinem Mitglied oder auf einer Figur ohne fremden Spieler (Eskorte) wird
    provoziert, einer auf einem Fremden nicht. Upstream nahm Gegner der eigenen FATE von jeder Provokation aus, solange
    „Provoke any enemy not on the Don't provoke list" aus ist (49b076263, 02.05.2025, ohne Grund im Commit); ein Gegner
    der FATE auf deinem Heiler blieb dort, gegen „Provoke an enemy that is attacking a non-tank party member". Die
    Sperre für Fremde deckt, was eine solche Ausnahme schützen könnte; sie entfällt.
  - (3) *Ausgeliefert, und nichts ändert sich:* in Inhalten ohne fremde Spieler, also in Instanzen der eigenen Gruppe.

## Sichtlinie: das Urteil des Spiels zuerst

*Was gilt (A621):*
- **Ein befreundetes Ziel prüft das Spiel.** Ob eine Aktion ein Gruppenmitglied, einen Toten oder eine Figur hinter einer
  Säule erreicht, fragt RSR das Spiel selbst (`ActionManager.GetActionInRangeOrLoS`, dieselbe Prüfung, mit der die
  Leiste ein Symbol außer Reichweite rot zeigt): 0 heißt in Sicht, 562 heißt verdeckt („Du kannst das Ziel nicht
  sehen.", LogMessage 562). Jede andere Antwort – außer Reichweite (566) oder ein anderer Code – entscheidet RSRs eigener
  Strahl (`ObjectHelper.CanSee`: von 2 Yalm über den Füßen des Spielers zu 2 Yalm über denen des Ziels, gegen die
  Kollision der Umgebung). Das gilt für jede Aktion mit befreundetem Ziel, die keine Fläche am Boden setzt
  (`ActionTargetInfo.CanUseTo`, `ObjectHelper.InSightFor`); alle 106 Spieleraktionen mit Gruppenziel verlangen laut
  Action-Blatt eine Sichtlinie (xivapi v2, `RequiresLineOfSight`, 06.11.2026).
- **Auch für Tote fragt RSR das Spiel (A1414).** Die Totenliste (`TargetFilter.GetDeath`) entsteht ohne Aktion und fragt
  deshalb mit Raise (125), gleich welcher Job. Raise reicht 30 Yalm, so weit wie die Liste selbst, und keine
  Wiederbelebung eines Spielers reicht weiter; alle, die er wirken kann, verlangen eine Sichtlinie (xivapi v2,
  23.12.2026). So gilt die Antwort auch für Phönixfeder und die Wiederbelebungen eines Inhalts.
- **Die Gegnerliste prüft weiter mit dem Strahl.** Sie entsteht ohne Aktion (jeder Gegner in 48 Yalm mit Sichtlinie),
  und die Frage an das Spiel braucht eine. Ebenso die Gegnerzahl für „Mobs time".
- **Weichen Spiel und Strahl ab, steht es im Protokoll:** `DefenseTrace.log` schreibt je Ziel eine Zeile, wenn die
  Abweichung beginnt („line of sight: …"), mit beiden Urteilen und der Aktion.

*Im Kampf:* Ein Mitglied steht hinter einer Säule oder einem Eisblock, um einem Angriff auszuweichen. RSR heilt, wen das
Spiel heilen lässt. Mit dem Strahl allein gälte: Sieht der Strahl es, das Spiel nicht, wählt RSR die Heilung, das Spiel
lehnt sie ab, und RSR wählt sie im nächsten Bild wieder – der GCD bleibt leer, solange das Mitglied verdeckt steht;
sieht das Spiel es, der Strahl nicht, geht die Heilung an einen anderen oder gar nicht, während das Mitglied fällt. In
den ACT-Mitschnitten vom 25.10. bis 05.11.2026 (A621) steht die Meldung 562 kein einziges Mal; ob das Spiel sie auch für
die Aktionen eines Plugins in den Chat schreibt, ist unbelegt, und den zweiten Fall zeigt kein Mitschnitt. Wie oft beide
Urteile auseinanderliegen, misst die Protokollzeile: Für Lebende steht sie in 16 Spuren vom 05. bis 31.12.2026
kein einziges Mal. Der Server lehnte in denselben Spuren 14 Aktionen mit 562 ab („Was das Spiel hier ablehnt“).

*Tote:* Dieselben Spuren führen zehn Tote der Gruppe als verdeckt, weil der Strahl sie nicht sah; drei davon lagen
anfangs höchstens 6 Yalm entfernt, einer 0,1 Yalm; er blieb 15 s lang verdeckt. Ob das Spiel sie sah, sagen die Spuren
nicht. Mit dem Strahl allein gibt es zwei Fehler: Ein Toter, den das Spiel beleben ließe, bleibt liegen. Und einer, den
nur der Strahl sieht, steht als nächster zur Wiederbelebung an; die Aktion lehnt ihn ab, und die anderen Toten warten
mit. Mit der Antwort des Spiels fällt der erste Fehler weg, und beim zweiten rückt der nächste Tote nach.

*Warum das Spiel zuerst:* Was das Spiel zur Laufzeit liefert, hat Vorrang (seine Vorgabe, 12.10.2026); der Strahl ist
ein Modell seiner Prüfung, mit einer festen Augenhöhe für jedes Volk und jede Gegnergröße. Andere Werkzeuge fragen das
Spiel ebenso: WrathCombo (1e64c866c, 03.11.2026) für das Ziel seiner Reinigung, Daedalus (c4a788f, 05.11.2026) für jede
Reichweite – Werkzeugquellen.

*Optionen und Abwägung im Kampf:* (0) Nullvariante: der Strahl allein – sieht er ein Mitglied, das das Spiel verdeckt
sieht, bleibt der GCD leer, solange es verdeckt steht; im umgekehrten Fall geht die Heilung an einen anderen oder gar
nicht. (A) Gebaut: für befreundete Ziele, lebend oder tot, das Urteil des Spiels, bei jeder anderen Antwort der Strahl.
(B) Das Spiel auch für die Gegnerliste: Sie entsteht ohne Aktion, und die Reichweite, bis zu der das Spiel antwortet,
hängt an der Aktion. (C) Nur das Spiel, ohne Strahl: Bei „außer Reichweite“ oder einem anderen Code fehlte jedes Urteil. Stärke von
(A): RSR heilt, wen das Spiel heilen lässt. Schwäche: eine Frage je Ziel, für 33 ms behalten. Chance: Die Protokollzeile
misst, wie oft beide abweichen. Bedrohung: Antwortet das Spiel für eine Aktion eines anderen Jobs mit einem fremden
Code, entscheidet weiter der Strahl. (0) hält den falschen Stand, (C) verliert den Rückfall. (A) überwiegt.

*Gegenthese 1 – Kosten:* Jede Aktion fragt für jedes Mitglied. Eine Antwort von 0 oder 562 gilt deshalb wie der Strahl
33 ms je Ziel, solange beide stehen bleiben. Annahme: Die Sichtlinie hängt nicht von der Aktion ab, nur von Quelle und
Ziel; stimmt das nicht, gilt eine falsche Antwort höchstens 33 ms.
*Gegenthese 2 – Flächen am Boden* (Asylum, Sacred Soil, Earthly Star): ob die Funktion für einen Punkt antwortet, ist
unbelegt; sie behalten den Strahl.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Spiel und Strahl stimmen immer überein. Dann kostet die Regel eine
Frage je Ziel und 33 ms und ändert nichts; die Protokollzeile zeigt, ob es so ist, und mit ihr, ob die Gegnerliste
denselben Weg braucht.

## Was das Spiel hier ablehnt

*Was gilt (A683):*
- RSR plant keinen Gegenstand und keine Aktion, die das Spiel an diesem Ort ablehnt. Maßgeblich ist die Antwort des
  Spiels (`ActionManager.GetActionStatus`) mit einem Ortsgrund:
  - 593 „Cannot be used here.";
  - 2651 „Unable to use that item in this area.";
  - 639 „Unable to use in PvP areas.";
  - 656 „Unable to use action outside of PvP.";
  - 663 „Unable to use outside duels or Frontline." (LogMessage, xivapi v2, 08.11.2026).
- Diese Gründe hängen am Gebiet, nicht am Augenblick. Gegenstände (`ConfigurationHelper.BadStatus`, für die normale und
  die hochwertige Fassung) und Aktionen (`BadStatusAction`) lesen dieselben Codes.
- *Messung:* Lehnt das Spiel den Einsatz eines Gegenstands trotzdem ab (`UseAction` liefert false), schreibt RSR je
  Gegenstand und Gebiet einmal beide Codes ins `DefenseTrace.log` („item refused by the game: …").
- *Gedrückt, nicht nur gewählt (A737):* Jeder Gegenstand, den das Spiel annimmt, schreibt „item pressed: …" mit seiner
  Fassung. Die Zeile „HP potion -> …" nennt nur die Wahl: RSR wählt in jedem Bild neu und drückt eine Fähigkeit erst im
  Webfenster nach der Klickverzögerung; steigen die LP vorher über die Schwelle, geht eine andere. In seinem Lauf in
  Pilgers Pfad (12.11.2026, 19:20) wählte RSR den Wallfahrt-Trank fünfmal in 46 s, der Mitschnitt zeigt keinen; ob er
  nicht gedrückt wurde oder nicht im Inventar lag (der erste dieses Abends kam laut Chat um 19:23), sagte das Protokoll
  nicht.
- *Die Fassung, die RSR schickt (A730):* Ein Gegenstand gilt als abgelehnt, wenn das Spiel die Fassung ablehnt, die
  `UseAction` schicken wird: die hochwertige, wenn du sie besitzt, sonst die normale, nicht erst, wenn das Spiel beide
  Fassungen ablehnt. Seine Mitschnitte vom 11.11.2026 zeigen die Folge davon: Der Ultratrank (Ultra-Potion, #47701)
  wurde in zwei Gebieten abgelehnt, mit 583 „You do not have that item." für die normale Fassung und 0 für die
  hochwertige, die er nicht besaß. RSR zählte sie als vorhanden (`HasIt` zählt den Bestand, den das Spiel dort nicht
  anbietet) und wählte sie unter der Trankschwelle im selben Gebiet erneut (19:39 und 19:41, A687). Jeder Versuch
  belegte ein Webfenster, in dem ein anderer Trank oder eine Abwehr hätte gehen können. Die Antwort für die geschickte
  Fassung sperrt, und ein anderer Trank rückt nach. *Gegenthese:* 583 ist ein Grund des Augenblicks, der Gegenstand
  kommt gleich wieder. Dann liest die nächste Prüfung 0, und er geht wieder; gesperrt ist nur, was das Spiel in diesem
  Augenblick ablehnt.

*Im Kampf ohne die Regel (seine Läufe vom 08.11.2026):* Als Beastmaster ohne Heiler wählte RSR in Sägerschrei unter 43 % LP siebenmal den
Wallfahrt-Trank (Pilgrim's Potion, Item 47102, „Only available for use in Pilgrim's Traverse"), alle 2,5 s bis zum Tod,
in Mor Dhona sechsmal, dazu dreimal auf den Brettern des Crucible und einmal in Alexandria: 17-mal in fünf Gebieten. Die
Zeile „critical class" nannte ihn bereit. Geheilt hat er nie, laut ACT-Mitschnitt lehnte das Spiel jeden Versuch ab. In
Sägerschrei lag der gewöhnliche Trank in seiner Abklingzeit (Ultratrank um 19:29:18, Tod um 19:29:42); dort hätte ein
anderer Trank nicht geholfen, aber jeder Versuch belegte ein Webfenster. Für die übrigen Versuche ist nicht ausgewertet,
ob ein anderer Trank bereit war. RSR plant ihn außerhalb von Pilgers Pfad nicht.

*Ursache:* Die Liste `BadStatus` enthielt nur Gründe des Augenblicks – Abklingzeit, kein Gegenstand, Zustand, nicht
gelernt –, keinen Ortsgrund. Die Regel der Regenerationstränke der Sonderinhalte (A613) nahm an, das Spiel prüfe selbst,
dass sie nur in ihrem Inhalt nutzbar sind. Das Spiel lehnt ab, aber RSRs Prüfung las die Ablehnung nicht, weil der
Ortsgrund (593, 2651) in der Liste fehlte; deshalb wählte RSR den Trank auch außerhalb (C179).

*Was der Server ablehnt (Upstream 7.5.8.11, 513ed3739, ausgewertet A971):* Eine Aktion, die der Client angenommen hat,
kann der Server noch ablehnen; er meldet das mit ActorControl 0x2BC, der Aktions-Id und der Nummer der Meldung
(`Watcher`, `DataCenter.AddActionRejected`). Upstream nutzt das für Bodenziele: Lehnte der Server eine Bodenheilung ab,
geht sie 5 s lang auf den Wirker selbst (Konzept 07, „Bodenflächen dort, wo die Gruppe steht“). Die Dynamische Rotation
(D1, „Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative“) liest dagegen, was der Client beim Drücken
ablehnt, und lässt Bodenziele aus. Beides ergänzt sich ohne Doppelung. RSR schreibt jede Serverablehnung einmal je
Aktion, Meldung und Gebiet ins `DefenseTrace.log` („the server rejected …“).

*Gemessen* (228 solche Zeilen in 16 Spuren vom 05. bis 31.12.2026, gegen die Mitschnitte derselben Abende):
- 563 „Invalid target.“, 128-mal: Bei 100 der 126 mit Mitschnitt starb ein Gegner zwischen 2 s davor und 3,5 s danach. Für den Server war das
  Ziel schon tot, der Client zeigte es noch. Die nächste eigene Aktion fiel im Median 1,2 s später. Keine Regel: Vor der Meldung
  weiß der Client es nicht.
- 579 „Cannot execute at this time.“ 26-mal, 565 und 566 „Target is not in range.“ 33-mal, 562 „Target not in line of sight.“ 14-mal, auch
  für Regena und Tetragrammaton auf Mitglieder, 606 achtmal; je einmal 564, 581 und 9401. Je Gebiet einzelne Fälle ohne gemeinsame Ursache;
  RSR wählt im nächsten Bild neu.
- 582 „Not yet ready.“, 16-mal, davon elfmal Refugium (Asylum), sonst je einmal Glockenspiel, Regena, Tetragrammaton, Göttlicher Segen
  und Klingenbiss. Hier gibt es eine Ursache und eine Regel.

*Bodenaktionen und Notfallheilungen erst, wenn sie ganz bereit sind.* Der Client meldet eine Aktion schon als bereit, wenn ihre Restzeit höchstens
0,5 s beträgt (`ActionManager.IsActionOffCooldown`, am Client vom 19.12.2026 disassembliert); er rechnet damit, dass der Druck in der Warteschlange
auf den Ablauf wartet. Ein Druck über `UseAction` tut das. Eine Bodenaktion geht aber über `UseActionLocation` sofort hinaus, ebenso eine
Notfallheilung, die RSR an der Warteschlange vorbei schickt; der Server lehnt beide ab.
- *Im Kampf:* Das Refugium des Weißmagiers fällt aus, sein Webfenster ist verbraucht, und der nächste Versuch kam 0,9 bis 2,9 s später, einmal 7,4 s.
  Bei einer Notfallheilung ist das die Zeit, in der das Mitglied stirbt.
- *Regel:* Was RSR unmittelbar sendet, sendet es erst mit Restzeit null (`ActionCooldownInfo.ChargeReturned`); alles andere läuft weiter über die
  Warteschlange des Clients. Eine Bodenfähigkeit gilt bis dahin als nicht bereit, sodass das Webfenster einer anderen Fähigkeit bleibt; eine
  Notfallheilung behält ihren Platz und geht im ersten Bild nach dem Ablauf (`UseAheadOfQueue`). *Preis:* höchstens 0,5 s späterer Druck, der
  davor ohne Wirkung war.
- *Offen:* Einzelne Ablehnungen lagen nach dem Protokoll mehr als 0,5 s vor dem Ablauf (Glockenspiel 1,42 s, Göttlicher Segen 1,08 s, Refugium bis 2,2 s). Die
  Protokollzeit läuft nicht auf der Uhr des Clients; das Ablehnungspaket selbst trägt verstrichene und ganze Abklingzeit des Servers. Die
  Spurzeile „the server rejected …“ nennt beide, damit der nächste Lauf entscheidet, ob ein Vorlauf bleibt.
- *Verworfen:* den Druck nach einer Ablehnung sofort wiederholen – das Webfenster ist dann schon verbraucht.

*Bodenziele auf Gegner* (A1300): Ob ein Gegner in Reichweite ist, misst RSR bis zu seinem Trefferkreis; ein Bodenziel
misst das Spiel bis zu dem Punkt, den es bekommt *[Schätzung: so gebaut ist auch Upstreams Prüfung für Heilflächen]*.
Steht ein großer Boss am Rand der Reichweite, ist sein Mittelpunkt zu weit, das Spiel lehnt ab, und RSR versucht dieselbe
Aktion (beim Blaumagier Feather Rain und Eruption) jeden Frame erneut und hält damit das Webfenster besetzt. Upstream
prüft das seit 513ed3739 für Heilflächen: Punkt in Reichweite ziehen, auf den Boden setzen, Sicht prüfen. Dieselbe
Prüfung gilt jetzt für Gegner (`ActionTargetInfo.TryPlaceOnHostile`): zuerst der Mittelpunkt des Gegners, dann der Rand
seines Trefferkreises auf der Seite des Spielers, etwa bei einem Boss außerhalb der Plattform. Der Punkt gilt nur, wenn
die Fläche den Gegner von dort noch trifft; sonst fällt die Aktion weg und das Fenster ist frei. Gemessen wird das
waagerecht, weil der Boden unter einem schwebenden Gegner bis zu 10 Yalm tiefer liegen darf (Upstreams Grenze,
7.5.8.30) *[Schätzung: Das Spiel misst Flächen ohne Höhe, wie BossModReborn sie führt]*. Haben mehrere Gegner gleich viele Treffer,
fallen die ohne gültigen Punkt weg, bevor RSR unter ihnen wählt. Bewegungen mit Bodenziel
setzen ihr Ziel auf den Boden dort statt auf die eigene Höhe, damit ein Hang sie nicht verhindert.

*Fehlender Boden* (Upstream 7.5.8.30, cdcf6e3c2; A1408): Bricht in einer Arena ein Stück Boden weg, bleibt seine
Kollision stehen, und ein Strahl nach unten trifft sie weiter. Ob es gerade abgeschaltet ist, sagt der Client selbst
(`Service.IsFloorDisabled`). Gelesen am Client vom 19.12.2026: Die Signatur trifft genau eine Funktion; sie prüft vier
Materialarten, sucht an der Stelle einen Bereich dieser Art und fragt, ob er aktiv ist; sie schreibt nichts. Eine Bodenfläche geht
nicht auf einen Punkt ohne Boden oder mit abgeschaltetem, weil das Spiel sie dort nicht annimmt; sie geht an die nächste
Stelle der Reihenfolge.
- *Gegenprobe am eigenen Standort* (`ObjectHelper.GroundReadable`): Der Spieler steht auf Boden. Findet derselbe
  Strahl unter ihm keinen oder einen abgeschalteten, liest er diese Arena falsch; dann gilt jeder Punkt wie ohne die Prüfung.
  Upstream prüft ohne Gegenprobe und legt dann auch auf den Spieler selbst nichts: In einer solchen Arena fiele jede
  Bodenheilung aus. Auf den Spieler selbst geht sie im Fork immer.
- *Preis:* Hat allein der gewählte Punkt eine Kollision, die der Strahl nicht trifft, geht die Fläche an die nächste Stelle.

*Optionen und Abwägung im Kampf:* (0) Nullvariante: nur Gründe des Augenblicks – der Wallfahrt-Trank 17-mal in fünf
Gebieten gewählt, jeder Versuch ein Webfenster. (A) Gebaut: die Ortsgründe des Spiels für die Fassung, die RSR schickt.
(B) Eine eigene Liste der Gegenstände je Inhalt: Sie veraltete mit jedem Patch und wüsste nichts, was das Spiel nicht
schon sagt. (C) Jede Ablehnung beim Drücken eine Weile sperren: Ein Grund des Augenblicks sperrte einen Trank, der
gleich wieder ginge. Stärke von (A): Das Webfenster bleibt für einen anderen Trank oder eine Abwehr frei. Schwäche: Ein
Code, den das Spiel erst beim Einsatz liefert, fängt sie nicht; in 16 Spuren (05. bis 31.12.2026) war unter 23 abgelehnten
Gegenständen keiner mit einem Ortsgrund. Chance: Die Messzeile nennt jeden solchen Code.
Bedrohung: ein Ortsgrund, der doch vorübergehend ist; keine der fünf Meldungen nennt etwas Vorübergehendes. (0)
verschwendet Webfenster bis zum Tod, (B) veraltet, (C) sperrt zu viel. Es überwiegt (A).

*Gegenthesen, mit Versuch der Widerlegung:*
- „Das Spiel antwortet außerhalb mit 0 und lehnt erst beim Einsatz ab": Dann fängt die Liste nichts. Die Messzeile nennt
  dann den Code, mit dem das Spiel ablehnt.
- „Ein Ortsgrund kommt auch kurz, wo die Aktion nutzbar ist": Die fünf Meldungen nennen Gebiet, PvP oder Duell, nichts
  Vorübergehendes. Gründe des Augenblicks (Wirken 580, Springen 1263, Interaktion 592) bleiben außen vor.
- „Ausgeliefert, und nichts ändert sich": wenn das Spiel einen anderen Code liefert. Auch das zeigt die Messzeile.

## Inhalt eines Gebiets

*Was gilt (A807):* Welcher Inhalt läuft – Art, Synchronstufe, Name, Hochleistung, die Zeile der Inhaltssuche –, liest
RSR beim Gebietswechsel aus der `ContentFinderCondition` des Gebiets (`TerritoryInfo`), für alle Jobs an dieser einen
Stelle. Nennt das Gebietsblatt keine, gilt die `ContentFinderCondition`, die das Gebiet nennt; nennen es mehrere, die
erste. Das betrifft 39 Gebiete (xivapi, 14.11.2026): die fünf Bretter des Crucible, die zehn Gebiete der Himmelssäule,
die Karten von Crystalline Conflict, Chocobo-Rennen, Lord of Verminion, Mahjong, Air Force One und das Diadem. Wo
mehrere ein Gebiet nennen, stimmen Art, Stufe und Hochleistung in allen 39 überein; die erste ändert nur Zeile und
Namen (ein Rennen heißt in der Zeitleiste nach dem ersten seiner Strecke, „Race 2 - Keep Away"; kein Leser urteilt nach
ihnen).
*Warum:* Mit der Zeile 0 gälte die Himmelssäule nicht als Tiefes Gewölbe – Pomander und Magicite (Konzept 23) ruhten dort –,
und auf den Brettern läse RSR kein Brett: kein Bonus, kein Teamrang, kein Verlust je Brett (Konzept 21). Die Spalte
des Gebiets bleibt erste Quelle, wo sie etwas nennt.
*Preis:* Die Bretter tragen ihre Synchronstufe (30, 40, 50). Wird der Beastmaster dort nicht auf sie
synchronisiert, steht er über ihr, und die lernenden Tabellen legen dort nichts ab (Konzept 13, „Ohne
Stufensynchronisation") – eine tragende Annahme, geprüft mit der Vorhersage „crucible-synced" (A807).

*Optionen und Abwägung im Kampf:* (0) Nullvariante: Zeile 0, wo das Gebietsblatt keine nennt – die Himmelssäule gälte
nicht als Tiefes Gewölbe, auf den Brettern läse RSR kein Brett. (A) Gebaut: die Spalte des Gebiets, ersatzweise die
erste Zeile, die das Gebiet nennt. (B) Alle nennenden Zeilen zusammenführen: In allen 39 Gebieten stimmen Art, Stufe und
Hochleistung überein, (B) bringt dort nichts mehr als (A). (C) Eine Liste der Gebiete von Hand: veraltet mit jedem neuen
Gebiet. Stärke von (A): Pomander, Magicite und die Bretter wirken. Schwäche: Zeile und Name sind die der ersten Zeile.
Chance: Die Spalte des Gebiets bleibt erste Quelle. Bedrohung: ein künftiges Gebiet, dessen nennende Zeilen in der Art
abweichen. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt – mit Zeile 0 ruhten die Regeln der
Himmelssäule und der Bretter. (2) *Option falsch:* die Bedrohung; heute in keinem der 39 Gebiete. (3) *Ausgeliefert, und
nichts ändert sich?* In jedem Gebiet, dessen Blatt eine Zeile nennt.

### Anforderungen und tragende Annahmen (Kampferöffnung, Tötungsregeln, Unterbrechen, Sichtlinie, Gebiet)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Wichtig bei allen Klassen mit Schadensflächen: erst, wenn die Bewegung stoppt (sein Hinweis und Vorschlag, 25.10.2026) | Eine Fläche fällt erst, wenn die Gegner seit einem GCD in ihr sind, nicht weniger werden und der Tank das Rudel gesammelt hat | „Schadensflächen erst, wo die Gegner bleiben“ | A350–A354; `damage_area_model.py` | `DefenseTrace.log`, Zeile der *Selbstbewertung* je gelegter Fläche |
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | Während einer offenen Bereitschaftsanfrage ohne Countdown greift RSR außerhalb des Kampfes keinen Gegner an, der noch nicht kämpft; die Anfrage endet an Abschlussmeldung, Gebietswechsel oder Kampf | „Den Kampf eröffnen: Bereitschaftsanfrage und Countdown“ | A877, A879, A1036; Mitschnitte 17.11. und 09.12.2026 | `DefenseTrace.log` „pull: held“ und „pull: RSR opened“; *Vorhersage* im Abschnitt |
| keine eigene; die Opener von The Balance (A346) | Am Pull ohne Countdown geht die Vorbereitung des Countdown-Pfads ohne Schaden und ohne Bewegung vor dem ersten GCD | „Den Kampf eröffnen“, *Pull ohne Countdown* | A924; Mitschnitt 19.11.2026 (Samurai) | `DefenseTrace.log` „pull prepared“ |
| keine eigene; Gegner, die eine Reihenfolge verlangen | Ein Gegner, dessen Fall schadet, ist in dieser Lage kein Ziel und trifft keine Fläche; einer, der am nächsten Treffer stirbt, geht vor | „Tötungsregeln: zuerst, gemeinsam, erst danach“ | A588, A683, A687, A730 | `DefenseTrace.log`, je Gegner eine Zeile beim Zurückhalten und Freigeben |
| Sicherheit der Gruppe vor Schaden | Mit Modul fällt unter den erreichbaren Gegnern zuerst der mit dem höchsten Rang; einen mit Rang −4 trifft keine Aktion von dir | „BossModReborns Reihenfolge und Sperren“ | A1702; BossModReborn 7.5.8.40 | `DefenseTrace.log` „bossmod order: …“; ACT: keine Zeile 21 oder 22 des Spielers auf den Gegner zwischen „forbidden“ und „free again“ |
| Sicherheit der Gruppe vor Schaden | Unterbrochen und betäubt wird nur, wer im Kampf ist oder dessen Fläche dich oder zwei Mitglieder erreicht; jede Aktion nimmt den ersten Kandidaten in ihrer Reichweite | „Unterbrechen, Betäuben, Provozieren: welcher Gegner“ | A612; Mitschnitt 26.10.2026 (A427) | ACT: jede Zeile 21 einer Unterbrechung oder Betäubung des Spielers trifft einen Gegner, der vorher ein Mitglied traf oder getroffen wurde oder dessen Wirken (Zeile 20) ein Mitglied als Ziel hat; sonst liegt der Ort des Wirkens (Zeile 263) so, dass seine Fläche dich oder zwei Mitglieder erreicht |
| Der Text einer Einstellung bindet (`code.md`): „party member“ | Kein Provozieren eines Gegners, der einen Spieler außerhalb der Gruppe oder dessen Begleiter angreift | „Provoziert wird nur für die eigene Gruppe“ | A1055 | ACT: keine Zeile 21 einer Provokation des Spielers auf einen Gegner, dessen letzte Zeile 21 einen Spieler außerhalb der Gruppe (Zeile 11) oder dessen Begleiter traf |
| Was das Spiel zur Laufzeit liefert, hat Vorrang (seine Vorgabe, 12.10.2026) | Ein befreundetes Ziel erreicht eine Aktion, wenn das Spiel es so beurteilt | „Sichtlinie: das Urteil des Spiels zuerst“ | A621 | `DefenseTrace.log` „line of sight: …“ |
| ebenso | Kein Gegenstand und keine Aktion, die das Spiel an diesem Ort ablehnt, nach der Fassung, die RSR schickt | „Was das Spiel hier ablehnt“ | A683, A730, A737; Mitschnitte 08. und 11.11.2026 | `DefenseTrace.log` „item refused by the game“, „item pressed“, „the server rejected …“ |
| keine eigene | Der Inhalt eines Gebiets kommt aus der Zeile der Inhaltssuche, ersatzweise aus der, die das Gebiet nennt | „Inhalt eines Gebiets“ | A807 | Vorhersage „crucible-synced“ |

**Tragende Annahmen**
- Ein Rudel, das seinem Tank folgt, durchquert eine Fläche in weniger als einem GCD. Prüft: das Modell
  (`damage_area_model.py`) und die *Selbstbewertung* der Flächen; die Marge ist klein
  („Schadensflächen erst, wo die Gegner bleiben“, *Gemessen*).
- Ein Gegner außerhalb des Kampfes trägt das Kampfkennzeichen nicht und hat kein Ziel; belegt durch WrathCombo, nicht
  durch eine Spielquelle. Ein Mitschnitt entscheidet es nicht: ACT schreibt das Ziel eines Gegners mit, sein Kampfkennzeichen nicht. Stimmt
  es nicht, gilt ein ruhender Gegner als kämpfend, und eine Fläche zieht ihn wie ohne die Regel.
- Eine Bereitschaftsanfrage endet mit Abschlussmeldung, Gebietswechsel oder Kampf. Prüft: die Zeile „pull: held“ nennt
  die Zeit seit der Meldung.
- Die Sichtlinie hängt nur von Quelle und Ziel ab, nicht von der Aktion. Prüft: die Zeile „line of sight: …“.
- Die Ortsgründe 593, 2651, 639, 656 und 663 hängen am Gebiet, nicht am Augenblick. Prüft: die Zeile
  „item refused by the game“ mit beiden Codes; keine der 23 Zeilen in 16 Spuren trägt einen Ortsgrund.
- Der Schaden, den du je Sekunde nimmst, bleibt nach einem Zielwechsel etwa gleich („Tötungsregeln“, Regel 2). Prüft: die Zeile „kill rule: … released“ gegen
  die LP danach; in 16 Spuren kam keine vor.

## Limit Break allein

*Was gilt (A628, A630):* Ist kein anderer Spieler in der Gruppe – Duty Support, Trust, allein –, setzt RSR das Limit
Break des Jobs, sobald die Leiste voll ist – im letzten Kampf des Inhalts auch der gefüllte Teil, wenn der nächste Balken
nicht mehr voll wird – und seine Rolle es verlangt – Option „Use the Limit Break when no other player
is in the party", ab Werk an. Die Regel sitzt für alle Jobs an einer Stelle (`CustomRotation_LimitBreak.cs`); die Rollen
unterscheiden nur, wann es lohnt. Eine Jobstufe gibt es nicht: Die Stufe-3-Limit-Breaks einer Rolle wirken gleich, nur
ihre Aktion ist je Job eine andere („functionally identical", consolegameswiki, Limit Break, 06.11.2026), und welche,
nennt das Spiel (`GetActionId`).

**Für alle Rollen:**
- **Leiste voll:** `LimitBreakController`: Einheiten ≥ Balken × Einheiten je Balken. Gesetzt wird die Stufe der Balkenzahl
  (`LimitBreak1/2/3` des Jobs, aus `ClassJob` erzeugt). Die Leiste füllt nicht über voll; solange der Inhalt keinen
  weiteren Balken hinzufügt, geht jede weitere Füllung verloren. In Dungeons kommt der zweite Balken beim Beginn des
  Kampfs mit dem letzten Boss hinzu, ohne die Füllung zu löschen; gelöscht wird sie nur, wenn ein dritter Balken
  hinzukommt (consolegameswiki, „Limit Break“, wörtlich gelesen 17.12.2026: „The second bar is added when engaging the
  final boss.“, „The addition of a third bar resets the progress of the gauge.“). Vor dem letzten Boss geht die volle
  Leiste sofort: Je Balken bringt die höhere Stufe kaum mehr (Schaden Stufe 1/2/3 beim Nahkämpfer 1 / 2,2 / 3,5, also je
  Balken 1 / 1,1 / 1,17; Wiki, wörtlich gelesen 24.12.2026), und wer spart, verliert jede Füllung bis zum Boss.
- **Der letzte Kampf** (A1445): Folgt im Inhalt kein Kampf mehr (`DataCenter.NoFightFollowsInThisDuty`), ist mindestens ein
  Balken voll und fallen die Gegner, bevor der nächste voll wird, geht die Stufe der vollen Balken. Die Zeit bis zum nächsten Balken
  misst RSR am Anstieg der Leiste in diesem Kampf; ist sie oder die Restzeit der Gegner noch unbekannt, wartet es. *Messung*
  (34 Kämpfe gegen den letzten Boss eines Dungeons in 27 Mitschnitten, 88–279 s lang, 28 davon mit einem vollen Balken
  begonnen): Die Leiste füllt mit rund 60 Einheiten je Sekunde, der zweite Balken braucht 167 s. Im Modell mit diesen
  Kampflängen bringt „nur volle Leiste“ 18 Einsätze der Stufe 2, die Regel dazu 14 der Stufe 1: ein Drittel mehr
  Limit-Break-Schaden. Eine um 60 % zu lange Restzeit ändert daran nichts, eine um 40 % zu kurze kostet ein Zwanzigstel,
  weil dann zwei Einsätze der Stufe 1 einen der Stufe 2 ersetzen. Mit NPCs dauern Kämpfe länger [Schätzung: der Gewinn
  bleibt, weil fast jeder Kampf mitten in einem Balken endet].
- **Allein:** In der Gruppenliste von RSR steht kein Spieler außer dir; NPCs zählen nicht. Mit einem Spieler entscheiden
  Menschen über die Leiste, und RSR nimmt sie ihnen nicht weg. Einzelne NPC-Begleiter setzen das Limit Break selbst:
  Alisaie „Uses Limit Break against bosses as soon as it becomes available“, Estinien „similarly uses it often“,
  Minfilia „Never uses Limit Break if the player is a DPS“ (consolegameswiki, „Duty Support“ und „Trust“, wörtlich
  gelesen 17.12.2026, Gemeinschaftsquelle). Mit einem solchen Begleiter setzt am Boss, wer zuerst frei ist. RSR lässt ihm
  den Vortritt nicht: Welcher Begleiter wartet, nennt kein Spieldatum, und eine Leiste, auf die beide warten, verfällt.
  *Preis:* Setzt RSR zuerst, kostet es dich die 5 bis 8 s des Fensters, die der Begleiter dir abgenommen hätte, und als
  Fernkämpfer oder Magier bringst du einem einzelnen Gegner nur 54 bis 60 % dessen, was ein Nahkämpfer unter den Begleitern brächte. Eine Leiste gibt
  es erst ab vier Gruppenmitgliedern (Wiki); ganz allein ist sie leer, und die Regel ruht.
- **Das Fenster** ist Wirkzeit (Action-Blatt) plus Animationssperre; in ihm kannst du weder handeln noch gehen
  („noticeable animation lock … higher-level limit breaks have longer animation locks", Wiki).
- **Die Sperre:** Kein Blatt nennt sie. RSR misst sie selbst: Fällt die Leiste nach seinem Einsatz, gilt die erste
  Animationssperre nach dem Ende der Wirkzeit (`ActionManager.AnimationLock`) für dieses Limit Break in der Sitzung. Bis
  dahin die Obergrenze je Stufe aus seinen ACT-Mitschnitten vom 25.10. bis 05.11.2026 (70 Limit Breaks von Mitspielern;
  kürzeste Lücke vom Treffer bis zur nächsten Aktion desselben Spielers, Reaktionszeit eingeschlossen): Stufe 1 4,4 s
  (Braver 4,36, Skyshard 3,65), Stufe 2 5,8 s (Starstorm 5,80, Desperado 4,76, Bladedance 4,37), Stufe 3 8,4 s
  (Vermilion Scourge 8,39, Doom of the Living 4,23). Sie deckt auch Tank und Heiler: Das Wiki nennt für Tanks 1,93 /
  3,86 / 3,86 s, für Heiler 2,1 / 5,1 / 8,1 s nach 2 s Wirkzeit.
- **BossMod muss dich nicht bewegen:** Seine KI läuft nicht (`BMRIsMoving`), und seine Wurfzeitgrenze trägt das ganze
  Fenster (`Hints.MaxCastTime`: „maximal time we can spend casting before we need to move", BossmodReborn 27be422,
  `AIHints.cs`). Gemessen wird gegen Wirkzeit plus Sperre, nicht nur gegen die Wirkzeit: Auch in der Sperre kannst du
  nicht aus einer Fläche gehen. Ohne Modul ist die Grenze unbegrenzt, und nur RSRs eigene Prüfungen gelten.
- **Lohnt es:** Die Gegner im Kampf leben länger als das Fenster (`IsLongerThan`, solange die Zeit bis zum Fall
  unbekannt ist, gilt das). Fällt alles vorher, endet mit ihnen auch der Schaden, den das Limit Break mindern oder heilen
  soll.
- Eine Spurzeile je Einsatz mit Rolle, Grund, Stufe und Fenster, eine je gemessener Sperre und gemessener Dauer.
- *Kosten:* Die Prüfung läuft je Frame nur im Kampf, allein und bei voller Leiste; sie legt nichts an. Die Stufe zur
  Id des Spiels und die kürzeste genannte Dauer liest sie aus den drei Eigenschaften einzeln, ohne neues Feld der drei Stufen je
  Aufruf (A844).

**Damage Dealer** (Nahkampf, Fernkampf, Magie; A628): sobald die Leiste voll ist, solange in seinem Fenster kein
angekündigter Treffer auf dich liegt – ein Cast auf dich oder dich erreichend, ein Marker, ein Raidwide oder Tankbuster
von BossMod (`RaiseProtection.FirstWithin`, dieselbe Frage wie beim Schutz nach der Wiederbelebung) – und du nicht in
der kritischen Klasse stehst. Schaden lohnt immer; gesperrt wird nur, was dich im Fenster treffen kann. Ein Raidwide
trifft dich mit und ohne Limit Break gleich; im Fenster kostet es aber die Gruppenminderung (Feint, Addle, Troubadour)
und die Selbstheilung, die du in der Sperre nicht setzen kannst. Warten kostet wenig: In den 34 gemessenen Kämpfen gegen
letzte Bosse kam ein Fenster von 6,4 s spätestens nach 11 s, eines von 8,8 s spätestens nach 16 s; je Sekunde gehen
60 von 10.000 Einheiten eines Balkens verloren. Deshalb sperrt ein Raidwide den Damage Dealer weiter. Das Fenster der
Stufe 3 (12,9 s) ließ in einem Kampf 48 s auf sich warten; drei Balken gibt es nur zu acht, also nicht mit NPCs.

**Tank** (A630): Das Limit Break mindert den Schaden aller Mitglieder in 50 Yalm, dich eingeschlossen (Stufe 1 20 %,
Stufe 2 40 %, Stufe 3 80 %; Action-Blatt), ohne Wirkzeit. Es geht, wenn die Abwehr ohnehin fragt:
- ein angekündigter Treffer auf die Gruppe (`AutoStatus.DefenseArea`: gelisteter Flächen-Cast, Raidwide von BossMod), oder
- einer auf dich (`AutoStatus.DefenseSingle`: Tankbuster auf dich, die Zugregel – mehrere Gegner greifen dich an und
  deine LP liegen unter der Schwelle –, kein lebender Heiler), solange du nicht unverwundbar bist;
- und der Treffer landet, solange der Status steht: Ein Raidwide oder Tankbuster auf dich liegt in seiner Dauer
  (`RaiseProtection.FirstWithin`), oder der Schaden strömt schon (Zugregel, kein Heiler). Die Dauer misst RSR beim ersten
  eigenen Einsatz am Status gleichen Namens auf dir; bis dahin gilt die im Wirktext genannte, bei leerem Text die
  kürzeste der Stufen des Jobs. Die Blätter nennen 10 / 15 / 12 s, das Wiki 10 / 12 / 8 s – die erste Messung
  entscheidet.
- Vor den eigenen Minderungen des Jobs: Die volle Leiste verliert jede weitere Füllung, ein Cooldown bleibt für den
  nächsten Treffer.
- Nicht in der kritischen Klasse: Dort gehen Unverwundbarkeit und Notfallabwehr vor, und die Sperre hielte sie bis zu
  4 s zurück.
- Kein Treffer, dem du ausweichen musst, in der Sperre („Ausweichen in der Sperre (Tank, Heiler)“).

**Heiler** (A630): Das Limit Break heilt dich und alle Mitglieder in 50 Yalm um 25 / 60 / 100 % der maximalen LP nach 2 s
Wirkzeit (Action-Blatt); Stufe 3 belebt dazu alle Toten mit vollen LP und MP und ohne Schwäche (Wiki; Wirktext von Pulse
of Life, Aktion 208, xivapi v2, gelesen 18.12.2026: „Restores 100% of own HP and the HP of all nearby party members,
including ones KO'd.“). Es geht,
- wenn mehr als ein Mitglied in Reichweite in der kritischen Klasse steht – die volle Leiste kostet nichts außer der
  Sperre, und ihre Füllung ginge sonst verloren –, oder
- als Stufe 3, wenn ein Mitglied in Reichweite tot ist und noch nicht belebt wird.
- Nach der Notfall-Fähigkeit: Eine sofortige Heilung, die ein Mitglied der kritischen Klasse erreicht, geht vor, die
  Flächenheilung zuerst (`EmergencyHealAheadOfGcd`), denn in den 2 s Wirkzeit kann es sterben. Das Limit Break nimmt den Platz des nächsten
  Heilzaubers ein.
- Kein Treffer, dem du ausweichen musst, im Fenster.

**Ausweichen in der Sperre (Tank, Heiler):** Für sie ist ein Raidwide oder ein Tankbuster auf sie gerade der Grund, also
sperrt er nicht. Gesperrt wird, was sie nur durch Gehen vermeiden: ein Stapel- oder Serienmarker auf ihnen, oder ein
Cast, dessen Form sie erreicht und der nicht auf sie zielt (`RaiseProtection.FirstDodgeableWithin`). Ein gelisteter
Flächen-Cast zählt hier nur, wenn seine gemessene Form sie erreicht und ein lebendes Mitglied draußen lässt
(`CastCertainlyDodgeable`, dieselbe Frage wie die Sperre vor einem Zauberbeginn). Ein Raidwide erreicht alle und sperrt
nicht. Die Flächenliste nimmt auf, was die ganze Gruppe traf; ob sich die Fläche verlassen lässt, entscheidet erst die
Form im Moment (Konzept 13, „Raidwide oder ausweichbare Fläche“, A750). Ein ungelisteter Cast zählt schon, wenn seine
Form sie erreicht. Das trägt, solange die Flächenliste aufnimmt: Ein Gruppentreffer stünde dann in ihr. Für gelistete
Flächen ist die Formfrage die richtige: Nach den Modulen von BossModReborn sind fast alle aufgenommenen Flächen
Gruppentreffer (Zählung und Ausnahmen in Konzept 13, „Raidwide oder ausweichbare Fläche“). Nimmt die Liste nicht auf –
Aufnahme ausgeschaltet, Kreszentia allein –, sperrt ein ungelisteter Cast nicht mehr, sobald er sie einmal traf, ohne zu
töten, und der Rand seines Kreises weiter weg liegt, als sie in der Restzeit läuft (Konzept 13, „Was nur ein Schritt
vermeidet, liest jeden wirkenden Gegner, gelistet oder nicht“, A1377).
- *Im Kampf:* Steht der Heiler im gelisteten Kreis der Hunde in Dun Scaith und ein anderes Mitglied draußen, startet er
  keinen langen Kanal; ohne diese Prüfung und ohne Modul von BossMod stünde er darin. Für das Limit Break tritt die Lage
  dort nicht ein: Dun Scaith ist ein Allianzraid ohne Duty Support, und die Regel gilt nur ohne anderen Spieler.
- *Preis:* Erreicht ein Raidwide ein lebendes Mitglied nicht, etwa einen Fernkämpfer jenseits von Reichweite 30, wartet
  das Limit Break bis nach dem Treffer. So geht RSR auch mit dem ersten Auftreten eines ungelisteten Casts um, der den Spieler erreicht.
  Dasselbe gilt für einen gelisteten Stack auf einem anderen Mitglied, in dem er schon steht, solange ein Drittes noch
  draußen ist: Das Limit Break wartet einen Stack ab, so wie bei einem ungelisteten Stack-Cast und einem
  Stack-Marker auf ihm. Allein, ohne zweites Mitglied, bleibt eine gelistete Fläche unausweichlich.

**Von Hand gedrückt** (A629, seine Meldung vom 06.11.2026: Teraflare auf Shinryu Unreal startet und bricht ab,
„wie ein Stottern"): RSR fängt ein Limit Break nicht ab (`ActionQueueManager.ShouldInterceptAction`); der Druck geht mit
seinem Ziel unverändert ans Spiel. Den Abbruch eines laufenden Wurfs machen drei Wege möglich: BossMods KI läuft los,
wenn ihr Ausweichen nicht bis zum Ende des Wurfs warten kann (`AIController`, 27be422: Spielraum kürzer als Restwirkzeit
− 0,5 s; danach hält sie Würfe), BossMod bricht bei verbotenem Ziel oder einem Mechanik-Abbruch ab (`CancelCastTweak`),
und RSR spiegelt diesen Mechanik-Abbruch (`CancelCastUpdater`, Upstream f72a0a93e, 04.08.2026 – verdoppelt BossMods
eigenen Abbruch, ändert nichts am Ausgang). Jeder Abbruch durch RSR schreibt „cast cancelled by RSR" mit Grund; fehlt
die Zeile bei einem abgebrochenen Wurf, brach BossMod oder das Spiel ab (Dalamud-Log: „[AI] Movement will interrupt
cast", „[CancelCast]"). Die Limit Breaks der Magier haben ein Bodenziel: Vor dem Wurf steht der Zielkreis, und den
schließt jede andere Aktion, die in ihm ausgeführt wird; RSR drückt deshalb nicht, solange er steht. Ohne diese Regel
fiel sein Limit Break auf Shinryu (Unreal) nie, weil der Kreis nur bis zu RSRs nächster Aktion hielt („Zielkreis von
Hand: RSR drückt nicht dazwischen“).

*Im Kampf:* Im Duty Support füllt sich die Leiste über einen Dungeon; ohne die Regel bliebe sie voll stehen.
- Ein Schwarzmagier setzt Starstorm (3 s Wirkzeit, 10 y) auf die Gruppe, sobald beide Balken voll sind und in den
  nächsten 8,8 s kein Cast auf ihn zielt oder ihn erreicht; kommt ein Raidwide in 6 s, wartet er, bis es vorbei ist.
- Ein Krieger mit voller Leiste (vor dem letzten Boss ein Balken) zieht eine große Gruppe; sobald die Zugregel greift,
  setzt er Shield Wall, und für 10 s nehmen er und die NPCs 20 % weniger Schaden, ohne dass Rampart oder Vengeance
  fallen. Am letzten Boss (zwei Balken) geht Stronghold (40 %) kurz vor einem angekündigten Raidwide, und Shake It Off
  bleibt für das nächste.
- Ein Weißmagier sieht Tank und Nahkämpfer nach einem Raidwide in der kritischen Klasse; Benediction geht auf den Tank,
  danach Breath of the Earth: Nach 2 s stehen alle 60 % höher, und in den gut 5 s Sperre ist niemand mehr in Gefahr. In
  einer Prüfung mit drei Balken belebt er einen toten NPC mit Pulse of Life statt mit Raise – ohne Schwäche, mit vollen
  LP, und die übrigen dazu.

*Begründung:* Upstream sperrt jedes Limit Break in der Grundprüfung (`ActionBasicInfo`, 54fba5714, 23.08.2025:
„potential issues with PvE LB being incorrectly activated"), nachdem ein früherer Pfad sie an allen Prüfungen vorbei
freigab. Die Sperre bleibt; nur dieser Pfad öffnet sie für die Dauer seiner Prüfung
(`IBaseAction.LimitBreakPathRunning`), und alle übrigen Prüfungen gelten. BossModReborns Rollen-KI setzt das Limit Break
unter derselben Bedingung (kein anderer Spieler) nur für Damage Dealer und nur mit laufendem Modul (A618); Tank und
Heiler bietet es nur als Strategie, die der Spieler plant (`GenericUtility.LBOption`). RSR braucht kein Modul, weil es
die Treffer selbst sieht. Dass das Wiki Heiler-Limit-Breaks der Stufen 1 und 2 „not worth using in most situations"
nennt, gilt in Gruppen, in denen ein Damage Dealer die Leiste besser nutzt. Allein, ohne einen Begleiter, der die Leiste
selbst nutzt („Allein“ unter „Für alle Rollen“), ginge die Füllung einer vollen Leiste sonst verloren.

*Optionen (A628, A630):* (0) belassen – die volle Leiste steht im Duty Support bis zum Ende, ihre Füllung geht verloren;
(1) alle Rollen sofort bei voller Leiste (verworfen, „Nicht gebaut, mit Grund“); (2) Damage Dealer sofort, Tank und
Heiler auf die Rufe ihrer Abwehr- und Heilketten, gewählt; (3) Upstreams Sperre aufheben – holte den Fehler zurück, den
Upstream abstellte („Begründung“); (4) in jeder Jobrotation einzeln – gegen „Universell zuerst“; (5) beim Heiler nur
Stufe 3 – die gibt es in Leichtgruppen mit zwei Balken nie, also im Duty Support kaum. *Bilanz von (2) im Kampf:* Stärke
– Schaden, Minderung oder Heilung aus einer Leiste, deren Füllung sonst verloren geht, beim Tank und Heiler genau dort,
wo die Abwehr ohnehin fragt. Schwäche – das Fenster ohne Bewegung und Handeln (bis 12,9 s beim Damage Dealer, beim
Heiler bis 10 s). Chance – die Spurzeilen messen Sperre und Dauer je Limit Break. Bedrohung – eine Fläche ohne Cast im
Fenster (Gegenthese 1) und ein NPC-Begleiter, der die Leiste selbst nutzt („Allein“). Es überwiegt der Nutzen, weil das
Fenster nur ohne angekündigten Treffer beginnt.

*Nicht gebaut, mit Grund:*
- Tank und Heiler sofort bei voller Leiste wie die Damage Dealer: Eine Minderung ohne Treffer und eine Heilung ohne
  Verletzte nützen nichts, und die Sperre kostet trotzdem. Das gilt auch im letzten Kampf: Dort ändert sich nur, welche
  Stufe auf ihren Ruf hin geht.
- Eine Schwelle, ab der die Heilmenge des Limit Breaks die der Heilzauber in derselben Zeit übertrifft: Das hinge an
  Zahlen, die nur gemessen gälten (Heilung je Zauber bei Stufensynchronisation); ausgelöst wird stattdessen von der Gefahr
  selbst, und dort zählt, dass die volle Leiste außer der Sperre nichts kostet.
- Ein Limit Break vor voller Leiste am Ende eines Kampfs, dem im Inhalt ein weiterer folgt: Die Leiste bleibt in der
  Instanz stehen, außer an Prüfpunkten mancher Prüfungen und Raids, an denen das Spiel sie zurücksetzt („the limit break
  gauge will reset when reaching a certain point in the duty", Wiki); dort geht ein Rest verloren.

*Gegenthese 1 – Ein Treffer ohne Ankündigung:* Eine Fläche ohne Cast trifft in der Sperre. Preis benannt; RSR sieht sie
nicht, ebenso wenig ohne Limit Break bei jedem anderen Zauber mit Wirkzeit.
*Gegenthese 2 – Die Obergrenze ist zu kurz:* Ein Limit Break, das in seinen Mitschnitten nicht vorkommt (etwa Big Shot,
Meteor), sperrt länger als die Stufe sagt. Die erste eigene Messung ersetzt die Grenze; für Tank und Heiler liegt sie
nach dem Wiki darüber.
*Gegenthese 3 – Der Tank verbraucht die Leiste an einem kleinen Treffer:* Ein Raidwide, das kaum schadet, nimmt Stronghold,
und das große danach trifft ohne. Widerlegt, soweit RSR es misst: Die Flächenabwehr öffnet nur für Casts, die nach ihrer
gelernten Größe eine Minderung lohnen („Skip mitigation for small area casts"), und die Zugregel erst unter ihrer LP-Schwelle;
das Limit Break folgt denselben Flaggen. Für ein großes Raidwide vor der nächsten Füllung bleiben die Minderungen des Jobs.
*Gegenthese 4 – Die Sperre des Heilers lässt einen Sterbenden liegen:* In den bis zu 8 s nach Stufe 3 heilt er nichts.
Alle stehen dann bei vollen LP; nach Stufe 1 (25 %) und 2 (60 %) ist die Sperre 2 und 5 s lang. Bleibt ein Mitglied
trotzdem in Gefahr, ist das der Preis.
*Gegenthese 5 (ausgeliefert, und nichts ändert sich):* Er spielt nur mit anderen Spielern, die Leiste füllt sich nie
ganz, ein NPC-Begleiter verbraucht sie zuerst, oder als Tank greift weder Flächenabwehr noch Zugregel (beide stehen ab
Werk an) und als Heiler steht nie mehr als ein Mitglied in der kritischen Klasse. Dann setzt RSR kein Limit Break.

## Zielkreis von Hand: RSR drückt nicht dazwischen

*Was gilt:* Drückst du eine Aktion mit Bodenziel und Reichweite – das Limit Break eines Magiers (Skyshard, Starstorm,
Meteor, Teraflare, Vermilion Scourge), Sacred Soil, Asylum, Earthly Star, Liturgy of the Bell, Shukuchi, Between the
Lines, die Bodenzauber des Blaumagiers und jede andere mit `TargetArea` im Aktionsblatt –, oder setzt du eine
Feldmarkierung, zeigt das Spiel einen Zielkreis, bis du klickst oder abbrichst. Solange er steht
(`ActionManager.AreaTargetingActionId` ungleich 0), gilt bei jedem Job, in PvE und PvP (`ActionUpdater.CanDoAction`,
vor allen übrigen Sperren):
- *RSR drückt nichts* aus Rotation, Befehlen und abgefangenen Drücken – außer einer Aktion, die ein Leben rettet
  (`CustomRotation.SavesALife`):
  - die Notfallheilfähigkeit vor dem GCD (Konzept 07, „Die Notfallheilung zwischen zwei Zaubern“);
  - jede freundliche Aktion, die nach ihrem Wirktext heilt oder schützt (wiederhergestellte LP, Heilung über Zeit,
    Barriere, weniger erlittener Schaden; `ActionTooltip.CareOf`) und deren Ziel oder Wirkbereich ein Mitglied in der
    kritischen Klasse erreicht, zu jedem Zeitpunkt des GCD, auch der Heil-GCD für ein Mitglied der kritischen Klasse
    (Konzept 07, „Der Heil-GCD für ein Mitglied der kritischen Klasse“); ein freundlicher Schadensbuff wie Lance Charge
    heilt und schützt nicht und wartet;
  - die Unverwundbarkeit des Tanks gegen einen gemeldeten tödlichen Treffer (Konzept 09, „Ein gemeldeter Treffer, der
    tötet“) und das Mittel des Tankbuster-Plans (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“);
  - in PvP die Reinigung (Purify), solange du unter einer Kontrolle stehst, die sie löst.
  Eine solche Aktion schließt den Kreis, wenn sie kein Bodenziel hat; du setzt ihn erneut.
- *Eine Aktion, die RSR schon in die Warteschlange des Spiels gegeben hat,* nimmt RSR beim Öffnen des Kreises heraus
  (`ActionQueued` auf aus), sofern die Warteschlange sie seit RSRs Druck ununterbrochen hält; einen eingereihten Druck
  von dir lässt es stehen. RSR drückt sie wieder, sobald der Kreis zu ist.
- *Brichst du ab,* verfällt ein Befehl derselben Aktion, den RSR aus deinem abgefangenen Druck angelegt hat („Also pass
  your press to the game“), mit der Spurzeile „manual placement of #<Id> cancelled: RSR's command for it dropped“;
  sonst setzte RSR die Aktion danach selbst, an seinem eigenen Ort.
- *Spur:* je Kreis beim Öffnen „manual placement of #<Id> open: RSR holds its presses“ (mit „, removed RSR's queued
  #<Id>“, wenn es eine eingereihte Aktion herausnahm) und beim Schließen „manual placement of #<Id> closed after <s> s:
  <Folge>“. Die Folge liest RSR am Zähler der gesendeten Anfragen (`LastUsedActionSequence`), den `UseActionLocation`
  bei jeder Anfrage erhöht, auch beim Klick in den Kreis, und an den Wurffeldern, die es dabei schreibt: „no request“
  (abgebrochen), „cast of it“ (du wirkst die platzierte Aktion), „used“ (die platzierte Aktion ohne Wirkzeit ging in
  ihre Abklingzeit) oder „other request“ (eine andere Aktion schloss ihn).

*Warum:* Jede Aktion ohne Bodenziel, die ausgeführt wird, schließt einen offenen Kreis, gleich wer sie auslöst.
- *Spiel* (ffxiv_dx11.exe vom Stand 2026.11.25, disassembliert; Funktionsnamen aus FFXIVClientStructs `ida/data.yml`,
  a437db3, 19.12.2026): `UseActionLocation` prüft beim Ausführen Bit 1 im Byte 0x3C der Aktionszeile; das ist
  `TargetArea` (Offset 60, Bit 1 in Lumina.Excel 7.5.0). Fehlt es, entfernt sie den Kreis (`RemoveAreaTargetingVfx`) und
  setzt `AreaTargetingActionId` auf 0; eine Aktion mit Bodenziel lässt ihn stehen. Bei einer Aktion mit Wirkzeit schreibt
  sie vorher `CastActionId` und `CastTimeTotal`. `UseAction` führt jede Aktion über `UseActionLocation` aus. Den Kreis
  öffnen `UseAction`, die Platzierungsfunktion (in `ida/data.yml` als `NextActionSequence` geführt; sie liest Maus und
  Bodenpunkt), `UsePetAction` und `UseFieldMarkerAction` (`StartAreaTargetingMode`, Aufrufer in der exe). Die Platzierungsfunktion ruft beim Klick `UseActionLocation` und setzt erst danach
  `AreaTargetingActionId` auf 0. `ActionManager.Update` führt eine eingereihte Aktion über `UseAction` aus, sobald ihre
  Abklingzeit frei ist, ohne den Kreis zu prüfen.
- *RSR* fängt ein Limit Break nicht ab („Von Hand gedrückt“ unter „Limit Break allein“), der Kreis öffnet sich – und
  RSR drückt weiter, dazu reiht es seinen GCD vor dem Freiwerden ein (Konzept 07, „Hinter dem eingereihten GCD“). Im
  Mitschnitt vom 16.12.2026 (Shinryu, Unreal, zwei Siege, du als Beschwörer) folgte im Fenster voller Leiste von
  17:08:40 bis 17:09:26 auf jede deiner Aktionen die nächste nach 0,6 bis 2,4 s. In beiden Fenstern voller Leiste (dazu
  17:22:03 bis 17:23:14) steht von dir weder Wirkbeginn noch Treffer noch Abbruch eines Limit Breaks und keine
  Fehlermeldung des Spiels im Chat: Ausgeführt wurde keines. Auch deine 15 Mitschnitte vom 25.10. bis 05.11.2026
  enthalten kein eigenes Limit Break. Das Bild deiner Meldung vom 06.11.2026 – starten, stoppen, starten, „wie ein
  Stottern“ – ist dasselbe: Der Kreis erscheint mit dem Druck und verschwindet mit RSRs nächster Aktion.
- *Aktionen* (xivapi v2, gelesen 19.12.2026): Teraflare (Aktion 4246) hat ein Bodenziel, Reichweite 25 y, Radius 15 y,
  4,5 s Wirkzeit; alle Limit Breaks der Magier haben ein Bodenziel, die der Tanks, Heiler, Nah- und Fernkämpfer nicht.
  Salted Earth und Doton liegen ohne Kreis an deinen Füßen (kein Bodenziel). Ley Lines und Retrace haben ein Bodenziel
  mit Reichweite 0; [Schätzung: Das Spiel setzt sie ohne Kreis an deinen Ort].

*Die Grenze der Ausnahme:* Gehalten wird, was nur Schaden, Ressourcen oder eine Heilung ohne Todesgefahr kostet; vorbei
geht, was RSR selbst als Rettung eines Lebens wählt. Das folgt seiner Spielweise (Sicherheit der Gruppe vor Schaden,
gewichtet mit der Wahrscheinlichkeit): Die kritische Klasse und der gemeldete tödliche Treffer sind RSRs Maß dafür,
dass ein Tod nahe ist; eine Platzierung dauert dagegen [Schätzung: um eine Sekunde]. Eine Grenze, die mehr vorbeilässt
– jede Heilung, jede Abwehr –, schlösse den Kreis eines Heilers bei fast jeder Platzierung im Kampf; eine, die weniger
vorbeilässt – nur die Notfallheilung vor dem GCD –, hielte eine Benediktion bis zu einem GCD zurück, während ein
Mitglied fällt.

*Optionen:* (0) belassen – eine Bodenaktion von Hand fällt nur, wenn du vor RSRs nächstem Druck klickst, ein Limit
Break der Magier praktisch nie; (1) nichts drücken, solange der Kreis steht, eingereihte Aktion heraus, Lebensretter
vorbei, gewählt; (2) RSR setzt die gedrückte Bodenaktion selbst, auf dein Ziel oder an den Mauszeiger, wie
BossModReborns `GTMode` – nimmt dir den Ort, und auf Shinryu ist es ein Punkt zwischen Kopf und Flügeln, den kein Ziel
trägt; (3) eine feste Pause nach deinem Druck – eine Zahl ohne Bezug: zu kurz verliert den Kreis, zu lang verschenkt
GCDs; (4) nur für Limit Breaks – ließe Sacred Soil, Asylum und Earthly Star von Hand im selben Fehler, gegen
„Universell zuerst“; (5) ohne die eingereihte Aktion herauszunehmen – der GCD, den RSR vor dem Freiwerden einreiht,
schlösse den Kreis bei jedem Druck kurz vor dem freien GCD; (6) nur die Notfallheilung vor dem GCD vorbeilassen – siehe
„Die Grenze der Ausnahme“.
*Bilanz von (1) im Kampf:* Stärke – jede Bodenaktion von Hand fällt, wo du klickst. Schwäche – solange der Kreis steht,
fällt keine Aktion außer einer Lebensrettung. Chance – die Spurzeilen zeigen je Kreis Dauer und Folge. Bedrohung – ein
vergessener Kreis hält RSR an, bis du ihn schließt, nur Lebensretter gehen vorbei; das Herausnehmen schreibt ein Feld
des Spiels, das sonst nur das Spiel selbst nach dem Ausführen leert (`ActionManager.Update`). Es überwiegt (1): Den
Kreis öffnest du selbst, du siehst ihn und schließt ihn mit einem Klick oder Escape; ohne die Regel verlierst du die
Aktion fast jedes Mal.
*Selbstnachsteuerung:* Gehalten wird nur, was keinen Tod verhindert; trifft die Annahme nicht zu, dass du gleich klickst,
kostet das Schaden und Heilung ohne Todesgefahr, solange der Kreis steht, und das darf bleiben (`code.md`,
„Entscheidung zur Laufzeit“). Einen Kreis nach einer Zeit zu schließen stellte den Fehler wieder her, den die Regel
behebt.

*Nicht gehalten, mit Grund:* Was nicht über `CanDoAction` geht, hält die Regel nicht: der Befehl `/rsr` für die nächste
Aktion von Hand und deine eigenen Makros (deine Eingabe), das Ausschalten des Auto-Angriffs unter einem Status, unter
dem nicht gehandelt werden soll, die Beutel und Steine der Tiefen Gewölbe, Gegenstände des Beastmasters und
`/statusoff`. Ob diese Anfragen den Kreis schließen, ist unbelegt: Die Prüfung im Spiel gilt nur für Zeilen des
Aktionsblatts.

*Preis:* Ist die Lebensrettung selbst eine Bodenaktion (Asylum, Earthly Star, Liturgy of the Bell), lässt sie den Kreis
stehen; ist es dieselbe Aktion, die du platzierst, liegt sie danach in der Abklingzeit, und dein Klick wird abgelehnt.
Die Spur sieht nur Frames, in denen RSR eingeschaltet ist und lebt: Schaltest du RSR bei offenem Kreis aus, erscheint
das Schließen erst beim nächsten Lauf, mit falscher Dauer.

*Gegenthese 1 – kein Defekt, du hast nicht gedrückt:* Nicht messbar. Den Befund trägt es nicht: Unabhängig von deinem
Druck schließt jede Aktion von RSR einen offenen Kreis, und RSR drückte im Abstand von höchstens 2,4 s.
*Gegenthese 2 – RSR hält sich selbst an:* Einen Kreis öffnet nur ein Druck über `UseAction`, eine eingereihte Aktion,
ein Begleiterbefehl oder eine Feldmarkierung mit Bodenziel. RSR drückt Bodenaktionen mit ihrem Ort über
`UseActionLocation`, das keinen Kreis öffnet, und seine übrigen Drücke haben kein Bodenziel. Einen Kreis öffnet also
dein Druck, dein Makro oder ein anderes Plugin. Fängt RSR deinen Druck einer Bodenaktion ab und reicht ihn ans Spiel
weiter, wartet sein Befehl, bis du klickst; danach liegt die Aktion in der Abklingzeit, und der Befehl verfällt.
*Gegenthese 3 (ausgeliefert, und nichts ändert sich):* (a) BossModReborn mit `UseManualQueue2` und `GTMode` „AtTarget“
oder „AtCursor“ nimmt deinen Druck in seine Warteschlange, statt den Kreis zu öffnen, und überspringt ein Limit Break,
dessen Wirkzeit über seiner Wurfzeitgrenze liegt (`ActionQueue`: Wirkzeit über `Hints.MaxCastTime`); die Spur vom
16.12.2026 zeigt die Grenze sechsmal bei 0 s. Ab Werk sind beide aus (BossModReborn e5bdd0b, `ActionTweaksConfig`);
deine Einstellung ist nicht hochgeladen, unbelegt. (b) Ein anderes Plugin drückt im Kreis, etwa BossModReborns
Autorotation. (c) Der Wurf beginnt und bricht ab (die Wege unter „Von Hand gedrückt“).
*Andere Plugins, geprüft:* Ohne dass du es für diese Aktion einrichtest, drückt im Kreis oder bricht einen Wurf ab nur
BossModReborn: Seine Autorotation drückt und schließt den Kreis; seine KI bewegt dich, setzt die Wurfzeitgrenze auf 0
und bricht einen laufenden Wurf ab (`AIController`, `CancelCastTweak`), und RSRs Voreinstellungen schalten diese KI ein
(→ „BossModReborn ab 7.5.8.16: Voreinstellungen laufen über die KI“); dazu kommt (a). Nur mit eigener Einrichtung für
genau diese Aktion greifen ein: ReAction mit einem Aktionsstapel und „Block Original on Stack Fail“ („Enable Instant
Ground Targets“ setzt den Ort ohne Kreis und hilft eher; „Enable Ground Target Queuing“ ist ab Werk aus), MOAction mit
einem Stapel für die Aktion (setzt den Ort ohne Kreis), Skripte von Splatoon (eines wirkt den Limit Break der Magier in
Dragonsong's Reprise; ob Skripte installiert sind, ist unbelegt) und Makros von SomethingNeedDoing. Orbwalker mit
„Buffer Initial Cast“ (ab Werk aus) hält einen im Laufen gedrückten Wurf zurück und löst ihn aus, sobald du stehst: Das
verzögert, es verhindert nicht. NoSillyReborn kennt keine Regel für Limit Breaks und prüft nichts, solange RSRs
Autorotation läuft. Alle übrigen drücken nur außerhalb des Kampfes, in ihrem eigenen laufenden Ablauf (Dungeon-,
Quest-, Sammel- und Handwerkshelfer) oder auf deinen Klick. Umfang: die 143 Plugins, die deine Konfiguration vom
16.12.2026 einschaltet (132 im Protokoll vom 15.12.2026 geladen); im Quelltext durchsucht 124 nach Aktionsaufrufen,
Warteschlange, Feldern des Kreises, Wurfabbruch und Tastendruck; 19 ohne öffentliche Quelle sind unbelegt. Grenze der
Methode: Ein Aufruf über eine Signatur oder unter anderem Namen bleibt ungefunden. Stände: BossModReborn e5bdd0b
(18.12.2026), Orbwalker b304528 (02.12.2026), ReAction 9436e0c (29.04.2026), MOAction 8c8ba60 (07.05.2026),
NoSillyReborn cd9d243 (13.12.2026). Deine Einstellungen dieser Plugins sind nicht hochgeladen, unbelegt. Welcher Weg
bei Shinryu greift, zeigt die Spurzeile des Kreises: „other request“ bei einem fremden Druck, „no request“ beim
Schließen ohne Druck, „cast of it“ bei einem Wurf; bricht der Wurf danach ab, war es (c) oder BossModReborns Abbruch.

*Kosten:* je Frame ein Feldzugriff in `CanDoAction`; bei offenem Kreis zusätzlich die Prüfung der Lebensrettung für die
nächste Aktion (die Mitglieder der kritischen Klasse); die Spurzeilen nur beim Öffnen und Schließen.

*Im Kampf:* Shinryu (Unreal), Flügelphase, Beschwörer mit voller Leiste: Du drückst Teraflare 0,4 s vor dem freien GCD,
Ruin III liegt schon in der Warteschlange; RSR nimmt es heraus und wirkt nichts, bis du auf Shinryus Mitte klickst;
dann wirkst du 4,5 s Teraflare und triffst Kopf und beide Flügel. Ein Weißmagier zielt mit Liturgy of the Bell, der
Tank fällt in die kritische Klasse: Benediction geht sofort, der Kreis schließt sich, und er setzt ihn neu.

## Hilfsfenster

*Was gilt (A633, sein Vorschlag vom 06.11.2026: „das hilfsfenster sollte evtl. besser aussehen und den rebornmaterials
entsprechen"; A654, seine Vorgaben vom 07.11.2026: „es gibt allgemeingültige ui/ux regeln, wie etwas gut erkennbar und
lesbar sein muss. das wurde missachtet", „dabei ist für mich uninteressant, was upstream macht", „ich will von dir keine
nicht nutzbaren fenster bekommen"):* Alle Empfehlungsfenster – Crucible-Team, -Laden, -Schatz, -Beute, -Campsite, -Weg
und der Masked-Carnivale-Satz – teilen ein Gerüst (`RecommendationWindow`): das Schema von RebornMaterial in der knappen
Dichte,
jeder Teil als Karte mit Symbol und Titel, jede Empfehlung als Zeile mit einem Chip für das Urteil (empfohlen, sicher,
hinzu; Warnung, wo etwas fehlt oder nicht bezahlbar ist), Gründe und Grundlagen in der gedämpften Textrolle, die Aktion
als gefüllter Material-Knopf, der ausgegraut ist, solange nichts zu tun ist. Maßstab für Größe und Satz sind die
allgemeinen Regeln, nicht die Vorgaben einer Bibliothek:

- *Geschlossen bis zum nächsten Anlass* (A896; seine Meldung vom 18.11.2026: „bei wechsel zwischen den brettern wird die
  begleiterauswahl irgendwann nicht mehr angezeigt"):
  - *Regel:* Schließt der Spieler ein Empfehlungsfenster, gilt das für den laufenden Anlass – diesen Teambildschirm,
    diesen Laden, diese Beute. Tritt die Bedingung des Fensters neu ein, ist es wieder da. Jedes Schließen schreibt die
    Spur („recommendation window closed by the player: …").
  - *Warum RSR es selbst wieder öffnen muss (A896):* Dalamud fragt die Bedingung eines Fensters (`DrawConditions`) nur,
    solange es offen ist, `PreOpenCheck` dagegen jeden Frame (Dalamud d0e93484, `WindowHost.DrawInternal`, gelesen
    19.11.2026; Werkzeugquelle). Einmal mit dem X oder der Gamepad-Taste „Zurück" geschlossen, bliebe es sonst bis zum
    Neuladen des Plugins zu, für jedes weitere Brett.
  - *Takt (A1299):* Die Bedingung wird im Takt des Spiels gefragt (`RecommendationWindow.FollowOccasion`, aus
    `UpdateDisplayWindow`), nicht im Zeichnen. Ein Fenster ist nur offen, solange es etwas zeigt; sonst
    griffe Upstreams Sparregel nie, die ohne offenes Fenster gar nicht zeichnet. Im Zeichnen gefragt, käme ein Fenster unter ihr nicht wieder, weil dann niemand mehr fragt.
  - *Grundlage:* ISO 9241-110, Steuerbarkeit: Der Spieler bestimmt, was er sieht. Ein Schließen, das keinen Weg zurück
    lässt, nimmt ihm die Empfehlung für den Rest der Sitzung, ohne dass er es gewollt hat.
  - *Falsifikation:*
    - *Kein Defekt:* Wer ein Fenster schließt, braucht es nicht mehr. Widerlegt: Auf dem nächsten Brett ist es ein
      anderer Anlass mit einer anderen Empfehlung.
    - *Option falsch – er wollte es für immer weg:* Laden, Schatz, Beute und Weg hängen an der Option der Rotation, die
      auch das Handeln trägt (ab Werk an; aus: kein Fenster, RSR handelt nicht). Die Campsite ebenso; nur der Hinweis
      beim Füttern, wem das Futter am meisten nützt, erscheint auch dann, weil er nichts anklickt. Teamfenster und
      Carnivale-Satz haben keine: Sie erscheinen nur, solange das Teamfenster oder die Einweisung des Spiels offen ist,
      und handeln nur auf seinen Klick. Eine eigene Option dafür wäre eine Funktion ohne Bedarf, weil ein Handgriff je
      Öffnung genügt und nichts ungefragt geschieht.
    - *Ausgeliefert, und nichts ändert sich:* wenn `RecommendCrucibleTeam` leer bleibt (ein Brett ohne Teamgröße). Die
      Spurzeile „crucible team screen open: board …, team size …, … picks" nennt dann 0 picks.
- *Eine Anzeige ändert keine Einstellung des Spielers* (A1299). Der Schalter Auto / Manual / Off trägt für Manual eine
  eigene Wahl der Flächenaktionen. Beim Eintritt in Manual merkt sich der Schalter die Wahl des Spielers in „AoE usage“
  und setzt sie zurück, sobald ein Klick Manual verlässt oder nach einem Chatbefehl der nächste Klick kommt; eine
  Änderung, die der Spieler währenddessen trifft, bleibt stehen. Ohne das bekäme, wer „Cleave“ oder „Off“ gewählt hat,
  nach einem Klick auf Auto wieder jeden Flächenangriff, und Gegner, die er schlafen lassen wollte, wachten auf.
  Ausgeschlossen: „Full“ als Bedeutung von Auto –
  der Text der Einstellung nennt keinen Modus.
- *Eine Wahl in einem Fenster ist sofort gespeichert* (A1696). Jeder Klick, der eine Einstellung ändert, meldet sie dem Speicher
  (`Configs.Save`). Ohne die Meldung steht der Wert bis zur nächsten fremden Änderung nur im Speicher des Spiels und ist
  nach einem Absturz weg: Wer im Kontrollfenster Burst ausschaltet und abstürzt, zieht den nächsten Boss mit Burst.
- *Das Fenster zur abgefangenen Aktion zeigt nur, was noch wartet* (A1696). Verfällt der Druck, ohne dass RSR ihn ausführen
  konnte, ist er auch im Fenster vorbei. Gefragt wird die Warteschlange der Befehle, kein zweiter Merker.
- *Ein Anzeigefenster schaltet nur der Spieler ab, und nur ausdrücklich* (A1597). Zustandsfenster, Kontrollfenster,
  nächste Aktion, abgefangene Aktion, Zeitleiste und Diagnose stehen offen, solange ihre Einstellung an ist. Die
  Einstellung ändern das X im Fenster, beim Zustandsfenster `/rotation Control` und das Einstellungsfenster, sonst nichts.
  - *Escape und die Zurück-Taste des Gamepads gelten dem Spiel.* Dalamud schließt damit das Fenster, das den Fokus hat
    (`WindowHost.DrawInternal`, c55be22, gelesen 27.12.2026; Werkzeugquelle), und den hat es noch lange nach einem Klick auf Auto oder
    Manual. Wer danach mit Escape sein Ziel abwählt, will kein Fenster schließen. Diese Fenster melden sich deshalb von
    der Taste ab (`RespectCloseHotkey`): Escape geht an das Spiel, das Fenster bleibt. Die Zurück-Taste fragt Dalamud
    ohne diese Abmeldung; das Fenster steht im nächsten Bild wieder da, und die Einstellung bleibt an.
  - *Kein Fokus beim Erscheinen.* Diese Fenster kommen von selbst, das Kontrollfenster etwa mit dem ersten Gegner. Sie
    nehmen dabei einem Eingabefeld, in dem der Spieler gerade schreibt, nicht die Tastatur weg.
  - *Die Einstellung führt, das Fenster folgt.* Schriebe das Fenster sein Schließen in die Einstellung zurück, würde jedes
    Schließen von anderer Seite zur dauerhaften Wahl, und das Fenster fehlte nach dem nächsten Start.
  - *Ausgeschlossen:* Escape als Schließen gelten lassen, weil es dieselbe Geste wie das X sei – ein Fenster, das man
    öffnet, liest und schließt (Einstellungen, Neuigkeiten, Einführung), hört weiter darauf; eine Anzeige für den Kampf
    öffnet man einmal und lässt sie stehen. Escape nur bis zum nächsten Start gelten lassen: Mitten im Kampf fehlte der
    Schalter für Aus, ohne dass der Spieler ihn weggeräumt hat. *Preis:* Es gibt keinen Tastendruck mehr, der sie
    schließt; ein Klick auf das X genügt.
- *Eine Einstellung wirkt dort, wo ihr Text es sagt* (A1299): „Use the game's cooldown overlay“ gilt für die Symbole des
  Kontrollfensters. Der Lehrmodus hebt auch Tränke
  hoher Qualität hervor: Das Spiel nummeriert sie getrennt vom normalen Gegenstand (Dalamud, `ItemUtil`), verglichen
  wird die Grundnummer *[Schätzung: dass die Leiste die Nummer der hohen Qualität trägt, folgt daraus, dass das Spiel den
  Gegenstand mit ihr benutzt]*. „Reset everything“ legt zuerst eine Kopie an (`RotationSolver_SafetySave.json`, dieselbe
  wie beim Wiederherstellen) und setzt nichts zurück, wenn sie nicht geschrieben werden kann; ein Klick löschte sonst
  jede Einstellung unwiderruflich.
- *Zwei oder drei Möglichkeiten stehen als Knopfreihe* (A1299), wo sie neben die Beschriftung passen, sonst als Liste
  (`MainWindow.ShowsSegments`): Man sieht ohne Klick, wozwischen man wählt und was gilt. Upstream setzt die Knopfreihe je
  Option von Hand und bisher an einer; gemessen wird stattdessen die Breite in der Sprache des Fensters, sodass eine
  lange Übersetzung von selbst zur Liste wird.
- *Das Änderungsfenster zeigt Upstreams Notizen*, nicht die des Forks: Dessen Text umfasst mehrere hundert
  Kilobyte und steht auf der Release-Seite; ein Auszug im Fenster wäre eine zweite Fassung, die gepflegt werden müsste.
- *Ein gesperrtes Fenster bleibt erreichbar.* Kontrollfenster, nächste Aktion, abgefangene Aktion und Diagnose lassen
  sich gegen Verschieben sperren. Liegt die Mitte eines gesperrten Fensters auf keinem Bildschirm – nach einem Wechsel
  von Auflösung oder Monitor lässt ImGui nur einen schmalen Rand sichtbar –, rückt RSR es ganz ins Bild
  (`LockedWindow.KeepInSight`), ohne dass der Spieler erst in den Einstellungen entsperren muss. Ein Fenster, das er
  absichtlich ein Stück über den Rand geschoben hat, bleibt liegen, solange seine Mitte sichtbar ist. Upstream rückt nur
  das Einstellungsfenster zurück, dieses immer ganz (2d34fdef6).
- *Größe frei, in Breite und Höhe.* Der Spieler zieht das Fenster an jedem Rand; ImGui merkt sich die Größe. Grundlage:
  ISO 9241-110, Steuerbarkeit; Windows UX Guide: „Use resizable windows whenever practical to avoid scroll bars and
  truncated data".
- *Startbreite nach dem Inhalt.* Ein Text bis 75 Zeichen steht in einer Zeile; ein längerer bricht bei 65 Zeichen um. Das
  Fenster ist so breit wie der breiteste Text danach, höchstens so breit wie der Bildschirm. Gemessen wird in Zeichen des
  Textes selbst (Breite durch Zeichenzahl), nicht in einer angenommenen Zeichenbreite. Grundlage: Windows UX Guide („consider
  limiting line widths to 65 characters"; „Choose a default window size appropriate for its contents"); Emil Ruder und
  Baymard (50–75 Zeichen); WCAG 2.2, 1.4.8 (höchstens 80).
- *Mindestbreite.* Kein Text wird schmaler als 50 seiner Zeichen gesetzt, außer er ist kürzer; nichts, was nicht umbricht –
  Titelzeile, Chip, Knopf –, wird abgeschnitten. Unter 50 Zeichen springt das Auge zu oft zurück und bricht den Lesefluss
  (Ruder, Baymard); kürzer zieht das Fenster nicht. Grundlage: Windows UX Guide („Set a minimum window size if there is a
  size below which the content is no longer usable"); WCAG 2.2, 1.4.4 (kein Verlust von Inhalt). Breiter darf er es
  ziehen; die Zeilen werden dann länger, und das ist seine Wahl (WCAG 1.4.8 verlangt, dass 80 Zeichen erreichbar sind,
  Technik G204).
- *Nie höher als der Bildschirm, nie über seinen Rand* (seine Vorgabe vom 14.11.2026: „beim begleiterauswahlfenster
  beachten, dass es nicht zu hoch wird und die bildschirmauflösung des spiels überschreitet“; A816). Das Fenster ist so
  hoch wie sein Inhalt, höchstens so hoch wie der Bildschirm. Ragt es dabei unten hinaus, rückt es nach oben, bis es
  ganz im Bild steht. Ändert sich der Inhalt oder die Breite, folgt die Höhe. Zieht er es kürzer, bleibt es so und rollt,
  bis er es wieder bis zum Inhalt aufzieht; höher als der Inhalt geht nicht, dort stünde nichts. Grundlage: Windows UX
  Guide („Size controls to eliminate unnecessary scrolling"; „If the first thing users do is resize a window […], its
  size is wrong"). Grund (A816): Auf seinem Bild lief das Teamfenster mit 12 Begleitern im Kader und 11 bis 12, die gehen, über
  die ganze Höhe des Bildschirms, unten abgeschnitten.
- *Die Aktion steht immer im Bild.* Knopf und Statuszeile eines Fensters stehen in einer festen Fußzeile unter dem
  Inhalt; gerollt wird nur der Inhalt darüber. Grundlage: ISO 9241-110, Steuerbarkeit; WCAG 2.2, 2.4.11 (nicht verdeckt).
  Grund (A816): Am Ende des Inhalts wäre „Apply“ bei langem Kader erst nach dem Rollen zu sehen.
- *Lange Listen in Spalten* (sein Vorschlag vom 15.11.2026: „warum nicht zwei spalten?“). Eine Liste – die Begleiter des
  Kaders, die Angebote eines Ladens – verteilt sich spaltenweise von oben nach unten auf so viele Spalten, dass das
  Fenster nicht höher als breit ist, solange jede Spalte die Mindestbreite von 50 Zeichen behält und alle in die
  Bildschirmbreite passen. Grund: „Hoch und schmal“ ist das Bild aus A816; ab der Grenze, an der das Fenster so hoch
  wie breit ist, überwiegt keine Richtung. Jede Spalte bricht für sich nach der Regel der Zeilenlänge um. Eine kurze
  Liste bleibt in einer Spalte, ihr Fenster ist ohnehin breiter als hoch. *Preis:* Ein Fenster mit zwei Spalten ist
  doppelt so breit und kann Fenster des Spiels verdecken; er zieht es an den Rand oder schmaler, dann rollt es.
- *Was nichts entscheidet, steht knapp.* Begleiter, die den Kader verlassen, stehen in einer Zeile mit ihren Namen statt
  je einer eigenen Zeile; sie haben keinen eigenen Grund (Grund steht bei dem, der kommt).
- *Grund und Wiedererkennen.* Jede Empfehlung nennt im Fenster ihren Grund gegen die Alternativen – was die andere Wahl
  gebracht hätte, in derselben Einheit –, die Dinge mit den Namen, die das Spiel zeigt (Sprache des Clients), und das,
  woran man die Wahl im Spiel findet (Richtung auf dem Brett, Name im Fenster des Spiels) statt einer inneren Nummer
  wie „offer 2" (seine Vorgaben vom 07.11.2026: „solche empfehlungen gehören auch ingame rein", „der grund der auswahl
  sollte im tooltip drin stehen"; A656). Grundlage: ISO 9241-110, Selbstbeschreibungsfähigkeit.
- *Tooltips.* Ihr Text bricht nach derselben Regel um – bis 75 Zeichen eine Zeile, sonst bei 65, je Absatz in Zeichen
  des Textes selbst –, an einer Stelle, die aus dem Text kommt und nicht vom Fensterrand; der Tooltip wächst mit seinem
  Inhalt. Ungebrochen läge in einem Fenster von höchstens 1200 px der Rest langer Optionsbeschreibungen außerhalb (A654,
  A655). Das gilt für jeden
  Tooltip, der über `ImguiTooltips` läuft, auch für die von RebornMaterial (`M3Tooltip.Handler`), für die Beschreibungen
  der Optionen und die der Rotationen. Die Regel sitzt einmal (`ReadableText`), Fenster und Tooltips lesen sie.
- *Inhalt der Tooltips* (A891; sein Auftrag vom 18.11.2026: „einige tooltips sind im branch wirklich sehr lang. wie
  können sie anhand ingameverhalten besser und kürzer aber verständlich formuliert werden?“). *Anlass:* Die Tooltips der
  Einstellungen des Forks erklärten die ganze Regel samt Ausnahmen und Herleitung (gemessen mit
  `check_setting_tooltips.py`, A891). *Maßstab* (Windows UX Guide, „Tooltips and Infotips“, wörtlich gelesen
  24.12.2026): Für jeden Infotip gilt „Avoid large infotips“ und „Format infotips to make their content easier to read and
  scan“; ein Tooltip ist Ergänzung, die man nicht lesen muss. „Be concise. Use 25 words or less“ steht nur unter den
  Infotips des Startmenüs und der Systemsteuerung, die ein Programm von einem anderen unterscheiden sollen. Eine
  Einstellung muss mehr sagen: was sie tut, ihre Grenze und was ohne sie gilt. Deshalb gilt das Maß hier je Zeile, nicht für
  den ganzen Text (A1461).
  *Was gilt:* Höchstens drei Zeilen zu je höchstens 25 Wörtern, jede ein Satz über das Spielgeschehen: (1) „In a fight:“
  was RSR tut und wann, (2) die eine Grenze oder Ausnahme, die man beim Einstellen kennen muss, (3) „Off:“ (oder „Lower:“
  und „Higher:“ für einen Wert) was ohne sie geschieht. Herleitung, Messungen und die übrigen Ausnahmen stehen im
  Konzept und in `fork-changes-in-play.md`, nicht im Tooltip. Der Umbruch und
  die Schlüsselwörter der ersten und der letzten Zeile gliedern den Text, sodass jede Zeile für sich gelesen werden kann.
  *Verworfen:* 25 Wörter für den ganzen Text; dann fiele die Grenze oder „Off:“
  weg, und das ist, wonach man beim Einstellen sucht. Der Text bleibt wahr gegen den Code (der Text bindet,
  `code.md`); gekürzt wird, was er erklärt, nicht was er verspricht. `check_setting_tooltips.py` hält die Grenze für die
  Einstellungen des Forks.
- *Gespeicherte Größe.* Eine Breite unter der Mindestbreite kann unter diesen Regeln nicht entstehen; findet das Fenster
  beim ersten Bild einer Sitzung eine, stammt sie aus dem früheren Auto-Größenmodus (im Modell 116 px, A654), und es nimmt die
  Startbreite. Die Position bleibt.
- *Hierarchie.* Kartentitel stehen in der kleinsten Titelrolle von RebornMaterial, die größer ist als der Fließtext:
  TitleLarge (19 px × Textskalierung), sonst HeadlineSmall. Die Rolle, die RebornMaterial selbst nimmt (TitleMedium,
  16 px), ist bei Dalamuds Standardschrift (Axis 12 pt = 16 px, Dalamud a7409604) so groß wie der Fließtext. Ein Titel,
  der sich nur durch die Stelle vom Text unterscheidet, gibt dem Auge keinen Einstieg. Grundlage: Windows UX Guide,
  „Focus".
- *Chips in Textgröße.* Das Urteil steht in der Schrift des Fließtexts, Farbe aus den Container-Rollen des Schemas
  (Erfolg, Info, Warnung). RebornMaterials Badge setzt es in 11 px, kleiner als die kleinste Axis-Größe des Spiels
  (9,6 pt = 12,8 px). Die Bedeutung trägt das Wort, nicht die Farbe allein (WCAG 2.2, 1.4.1).
- *Nähe.* Eine Empfehlung und ihr Grund stehen eng beieinander (Abstand der Dichte), zwischen zwei Empfehlungen und vor
  einer Grundlage am Ende einer Karte eine Zeilenhöhe – der Absatzabstand von 1 em, den Browser vorgeben. Grundlage:
  Gesetz der Nähe (Nielsen Norman Group: „Items close together are likely to be perceived as part of the same group");
  Windows UX Guide („Related elements are close together and unrelated elements are relatively far apart").
- *Kontrast*, gerechnet am 07.11.2026 am Schema von RebornMaterial (0bd2517) für sechs Akzentfarben, vor schwarzem und
  vor weißem Spielbild (Fensterhintergrund zu 97 % deckend): Fließtext ≥ 13,2:1, Gründe ≥ 10,0:1, Chips ≥ 7,2:1,
  Knopfbeschriftung ≥ 7,6:1 – alle über 4,5:1 (WCAG 2.2, 1.4.3). Die Chipfläche hebt sich mit 1,85:1 von der Karte ab;
  1.4.11 verlangt 3:1 nur für Bedienelemente und Grafik, die zum Verstehen nötig ist, und der Chip ist keins, sein
  Wort trägt die Aussage. Knöpfe sind mindestens 40 px × Skalierung hoch, über den 24 px von WCAG 2.2, 2.5.8.

*Im Kampf mittelbar:* Was empfohlen ist und warum, steht getrennt; vor dem Kampf liest man den Chip, nicht die ganze
Zeile, und das Fenster ist beim ersten Erscheinen lesbar, ohne dass er es zieht. *Universell zuerst:* Das Gerüst sitzt
einmal; ein neues Fenster erbt Größe, Satz und Messung, statt sie zu kopieren. *Messmittel:* `window_layout_model.py`
spielt das Gerüst in einer echten Dear ImGui (imgui-bundle, ImGui 1.93) Bild für Bild durch: Startgröße, Mindestgröße,
gespeicherte Altgröße, kürzer gezogene und wieder aufgezogene Höhe, wachsender Inhalt, doppelte Textgröße, und sein
Fall (A816): ein Kader mit 12 Begleitern und 11, die gehen, auf 1920 × 1080, 2560 × 1440 und 1280 × 720, unten am
Bildschirm geöffnet – das Fenster steht ganz im Bild, nicht höher als breit, wo sein Inhalt auf den Bildschirm passt,
die Aktion ohne Rollen sichtbar. Es zeigt auch den
Fehler des Auto-Größenmodus (Teamfenster 116 × 664 px, Titel abgeschnitten). Es misst die Logik in ImGui, nicht Dalamud und
nicht RebornMaterial; Schrift ist dort eine Ersatzschrift. `check_window_layout.py` weist in der CI jedes Fenster und
jeden Tooltip ab, der den Auto-Größenmodus mit Umbruch am eigenen Rand verbindet. *Unbelegt:* der Zeilenabstand innerhalb eines umbrochenen
Absatzes. ImGui setzt Zeilen im Abstand der Schrifthöhe, wie die Voreinstellung „normal" der Browser. Die 1,5-fache
Schriftgröße von WCAG 1.4.8 (AAA) misst am Geviert, das ImGui für Axis nicht ausweist; AA und der Windows UX Guide
verlangen keinen Mindestabstand.

## Die Protokolldatei `DefenseTrace.log`

**`DefenseTrace.log` liegt im Konfigurationsordner von RSR und wird über Sitzungen und Builds fortgeschrieben; jede
Sitzung beginnt mit Datum, Uhrzeit und dem Commit des Builds** (A208, A232). Sie ist das Messmittel der Regeln, deren
Antwort erst im Kampf fällt: Abwehr, Größe der Flächen und Tankbuster, Tankwechsel und jede weitere Regel, die eine
Zeile schreibt. Welche Zeilen eine Regel schreibt, steht in ihrem Konzept (die Abwehr: Konzept 13,
„Protokoll der Abwehrentscheidungen“; der Tankwechsel: Konzept 09, „Messmittel und Nachsteuerung“).
- *Rahmen:* Jeder Gebietswechsel, Kampfbeginn und jedes Kampfende steht darin, unabhängig von den übrigen Zeilen (A417).
  Grund: Ohne sie ist eine Zeile keinem Kampf zuzuordnen.
- *Schreibfehler:* Ein gescheiterter Schreibversuch öffnet die Datei neu, nennt Fehlerart und Meldung in ihr („trace
  reopened: …“ mit dem Grund „a write failed …“) und schreibt die Zeile nach; ein Zeichen, das sich nicht kodieren
  lässt, steht als „�". Scheitert auch das Neuöffnen, bleibt die Datei bis zum nächsten Gebietswechsel zu (A418). Grund:
  Ein einziger gescheiterter Schreibversuch macht sie so nicht für die ganze Sitzung stumm.

## Weben, Animationssperre und Latenz

**Seine Vorgaben (13.11.2026):**
- RSR übernimmt bei Animationssperre, Weben und Clipping die volle Funktion von XivAlexander, NoClippy und den Action
  Tweaks von BossModReborn, sodass er sie nicht braucht. Dazu nutzt es das Optimum dieser Funktionen dynamisch, um im
  Spiel schnellstmöglich zu handeln.
- Ohne Vorgabewerte: keine 20 ms oder ähnliches zum Eintragen, sondern aus Verbindungs- und Geschwindigkeitsdaten
  gemessen, abgeleitet und situationsbezogen optimiert. Das ist seine Regel „keine festen Werte“, auf diesen Fall angewandt.
- RSR darf eine Option haben, die die konkurrierenden Funktionen der anderen Plugins abschaltet. Es muss nur besser sein
  als diese.

**Geltender Stand (A753).** Er gilt für jede Aktion und jeden Job (Ebene „alle“); kein Job hat eine eigene Regel dazu.
- *Verhalten des Servers* (gemessen am 15.11.2026, 21 Jobs an der Puppe, A820): Er hält die Sperre selbst ein – zwei
  Aktionen kamen in dieser Sitzung nie unter 620 ms Abstand an – und hält eine frühere Anfrage zurück, statt sie abzulehnen (0
  Anfragen ohne Antwort). Kürzere Abstände stehen in zwei anderen Messungen: 530 ms am 11.11.2026 und 490 ms nach Sprüngen
  („Nach einem Sprung zum Ziel kein Fernangriff“). Ob die erste Aktion dort eine kürzere Sperre trug, ist unbelegt; gegen ein
  Ablehnen spricht auch das, denn beide Aktionen kamen an. Die Lagen „ablehnen“ und „ignorieren“ im *Modell* sind Gegenthesen, die die Spur weiter misst
  („Gemessen am 15.11.2026“).
- *Messen, immer, ohne Schalter* (`AnimationLockTweak`, `ActionManagerEx`): Zu jeder eigenen Sofortaktion mit Sequenz
  misst RSR die Verzögerung von der Anfrage bis zur Antwort. Ebenso misst es die Sperre, die der Server der Aktion gibt,
  und wie lange sie die nächste tatsächlich zurückhielt. Die Statistik gilt je Gebiet: Anzahl, Mittel, mittlere
  Abweichung, kleinster Wert und alle Verzögerungen. Mit dem Gebiet ändert sich die Route; deshalb beginnt sie neu.
  Dazu misst RSR die mittlere Frame-Zeit des Gebiets.
- *Sperre verkürzen* („Remove lag-induced animation lock delay“, ab Werk an, ohne Wert zum Eintragen): Die nächste
  Anfrage darf den Server frühestens erreichen, wenn seine Sperre für die vorige endet. Abziehen darf RSR also die
  Netzlaufzeit hin und zurück; die Wartezeit auf den Tick des Servers bleibt.
  - Sicher ist die untere Hüllkurve: die kleinste Verzögerung des Gebiets abzüglich ihrer mittleren Abweichung. Wer mehr
    abzieht als die kürzeste Laufzeit, schickt die nächste Anfrage bei schneller Verbindung zu früh.
  - Darüber hinaus lernt ein Regler einen Zuschlag. Jede Antwort hebt ihn um r Frames, jede Anfrage ohne Antwort senkt
    ihn um (1 − r) Frames. r ist die gemessene Frame-Zeit geteilt durch die Sperre beim Drücken.
  - Der Anteil abgelehnter Anfragen pendelt sich so bei r ein. Dort wiegt der Verlust einer Ablehnung, eine neue
    Drücksperre, den Gewinn eines Frames Schnitt auf. Eine verspätete Antwort ist kein Verlust, denn der Server hat die
    Anfrage zurückgehalten und trotzdem verarbeitet; sie zählt nicht.
  - *Große Schritte bis zur ersten Ablehnung* (A1715): Solange im Gebiet keine Anfrage ohne Antwort blieb, ist die Schrittweite
    nicht ein Frame, sondern die Spanne zwischen größter Verzögerung und Hüllkurve; die erste Ablehnung nimmt diese Spanne
    zurück, danach gilt der Frame. Grund: Mit dem Frame als Schritt steigt der Zuschlag je Antwort um das Quadrat der
    Frame-Zeit, bei 60 Bildern um 0,56 ms, bei 144 um 0,10 ms. Für 40 ms bräuchte er dort rund 400 Antworten, und mit jedem
    Gebiet beginnt er neu. *Gerechnet* (Modell, je 200 GCDs nach dem Betreten, 2,0 und 2,5 s GCD, 60 und 144 Bilder, 0,03
    bis 0,25 s Laufzeit; den Abstand im Burst hält der Selbsttest von `action_timing_model.py`): hält der Server zurück, im Mittel 1,90 statt 1,77 Fähigkeiten je GCD, bei 144 Bildern und 0,1 s im
    Burst 2,94 statt 2,14; lehnt er ab, gleich viele (1,49). *Verworfen:* die Spanne als Schritt auch nach der ersten
    Ablehnung (lehnt er ab, 1,45) und ein fester Schritt von einem Sechzigstel (1,84 und 1,49).
  - Als Ablehnung zählt nur eine Sofortaktion ohne Antwort, die RSR als Anfrage gesehen hat. Ein Zauber, den Bewegung
    abbricht, bekommt ebenfalls keine Antwort mit Wirkung, hat aber mit der Sperre nichts zu tun. Zählte er mit, kürzte
    der Regler bei jedem Wirker, der im Gehen abbricht, unnötig weniger. Ebenso eine Sequenznummer, die nie als Anfrage
    durch die Aktionsfunktion lief (A800): Sie ist kein Druck zur Unzeit, und ihr Zeitpunkt ist unbekannt. *Gemessen
    (14.11.2026, Beastmaster im Crucible, 5 Kämpfe):* 50 von 50 Lücken waren solche Nummern („sequence N not seen as a
    request"); der Regler sank mit jeder, und der Schnitt stand in jedem Kampf bei 0 bis 1 ms. Woher die Nummern stammen
    (Befehle an den Begleiter, Gegenstände des Crucible), ist unbelegt; die Spur nennt sie weiter.
  - Der Schnitt steigt höchstens bis zur größten Verzögerung des Gebiets; mehr lässt sich nicht abziehen. Ohne diese
    Grenze wüchse der Zuschlag bei einem Server, der nichts ablehnt, unbegrenzt. Lehnte der Server dann später doch ab,
    etwa auf einer anderen Route im selben Gebiet, bräuchte der Regler viele Ablehnungen, um wieder herunterzukommen.
  - Gilt in PvE und PvP gleich (seine Vorgabe, 13.11.2026: in PvP dasselbe Optimum zum eigenen Vorteil). Eine Sperre
    für PvP hätte keinen technischen Grund (A755): Der Server antwortet in PvP mit
    demselben Paket samt Sperre, und weder BossModReborn noch XivAlexander oder NoClippy unterscheiden PvP. Im Kampf
    ist in PvP nach jeder Sofortaktion die nächste Aktion um den gekürzten Netzrest früher frei, wie in PvE.
  - *Mudras behalten die Sperre ihrer Anfrage.* Bei Ten, Chi und Jin übernimmt der Client die Sperre aus dem Paket des Servers nicht, außer das Paket erzwingt sie (`ForceAnimationLock`); so
    behandeln es BossModReborn (`ExpectAnimationLockUpdate`, Stand 2851935a9 vom 26.12.2026) und Upstream seit 595a79609
    – Werkzeugquellen, am Client nicht nachgemessen. Dort gibt es nichts zu kürzen, und
    die Paketprüfung (*Andere Werkzeuge*) läse den Unterschied zwischen Paket und Spiel als Schnitt eines fremden Werkzeugs: Die Verkürzung ruhte für einen Ninja nach dem ersten Mudra im ganzen
    Gebiet. RSR zählt die Antwort eines Mudras deshalb nur für die Buchführung der Anfragen ohne Antwort; Verzögerung, Schnitt und Rest misst es an ihm nicht. *Im Kampf:* Ein Ninja behält die
    Verkürzung über das ganze Gebiet, und ein Mudra folgt dem vorigen im Takt des Spiels. *Prüfgrad:* am Code
    hergeleitet; in den Mitschnitten vom 02. bis 25.12.2026 steht kein eigenes Mudra. Die Puppensitzung vom 15.11.2026
    enthält
    einen Ninja, und der Schnitt stieg über die ganze Sitzung; ob er nach dessen Mudras stehen blieb, ist dort nicht ausgewertet, und der Mitschnitt liegt nicht mehr vor.
- *Verzug durch die Bildrate* („Remove framerate-induced cooldown delay“, ab Werk an): Löst das Spiel eine eingereihte
  Aktion erst einen Frame nach dem Ende von Sperre oder Abklingzeit aus, schreibt RSR den Überhang der nächsten
  Abklingzeit und Sperre gut. Gutgeschrieben wird höchstens eine mittlere Frame-Zeit des Gebiets. Das Verfahren stammt
  von BossModReborn, ohne dessen feste Obergrenze von 100 ms. Ein Ruckler darüber hinaus wird nicht gutgeschrieben (A1462):
  - *Zeitmaß:* die Frame-Zeit mal dem Zeitfaktor des Spiels (`GameSpeedMultiplier`), die Zeit, in der das Spiel selbst
    Sperre und Abklingzeit herunterzählt (BossModReborn und Upstream seit 595a79609). RSRs
    mittlere Frame-Zeit, die Obergrenze der Gutschrift und der Schritt des Reglers, zählt im selben Maß. Wann der Faktor von 1 abweicht, ist unbelegt.
  - *Restzeit der eingereihten Aktion:* aus der Abklingzeitgruppe der Aktion, auf die das Spiel den Knopf gerade
    umstellt; bei Ladungen die Zeit bis zur ersten Ladung, gerechnet mit der Ladungszahl auf
    Stufe 100, weil die Abklingzeit des Spiels die auf niedriger Stufe fehlenden Ladungen mitzählt. Mit der Ladungszahl
    der eigenen Stufe galt eine Aktion mit dort nur einer Ladung als nie bereit, und ihre
    Gutschrift fiel in heruntergestuften Inhalten aus (Upstream 595a79609).
  - *Was es kostet:* Sein nächster GCD käme mit der ganzen Gutschrift um den Rest des Rucklers früher, bei 80 ms und 60
    Bildern je Sekunde um 63 ms. Unter 3.838 eigenen GCDs in gleichmäßiger Folge (27 Mitschnitte) kamen 16 um 70 bis 200 ms
    später als ihr Takt, Ruckler und alle anderen Ursachen zusammen; der Verlust liegt damit im Mittel unter 1 ms je GCD
    (unter 0,04 %).
  - *Was dagegen steht:* Dass der Server einen GCD so viel früher annimmt, ist unbelegt. Unter 54.491 Abständen gleicher
    GCDs aller Spieler in gleichmäßiger Folge lagen 12 mehr als 70 ms unter dem Takt, und nach 112 verspäteten kam einer
    entsprechend früher. Eine abgelehnte Anfrage kostet mindestens eine Netzlaufzeit.
  - *Verworfen:* die feste Grenze von 100 ms; eine gelernte Grenze, die nach einer Ablehnung zurückgeht, weil Mechanik für
    einen Gewinn dieser Größe nur eine Fehlerquelle ist.
  Es gilt wie die Verkürzung in PvE und PvP.
- *Webregel* (`ActionHelper.AbilityClipWindow`, `AbilityWindowFor`): Eine Fähigkeit beginnt nur, wenn ihre Sperre samt
  erwartetem Rest endet, bevor der GCD frei wird. True North fragt dasselbe Fenster ein zweites Mal selbst
  (A1593): Der Knopf bleibt so auch zu, solange kein GCD läuft, außer im Countdown.
  - Der erwartete Rest ist das, was der aktuelle Schnitt von den Verzögerungen des Gebiets übrig lässt, als Mittel plus
    mittlere Abweichung. Kürzt ein anderes Werkzeug, ist es der gemessene Rest nach allen Werkzeugen.
  - *Welche Sperre zählt* (A1463): die eigene der Fähigkeit, sobald der Server sie einmal gegeben hat; bis dahin, und wo
    noch keine bestimmte Fähigkeit gewählt ist, die übliche – der Median über die gesehenen Aktionen, meist 0,6 s. Die
    zuletzt gegebene taugt dafür nicht: Ein Trank sperrt 1,1 s, und Zauber mit Wirkzeit liefern keine neue Messung. Ein
    Heiler, dessen Füllzauber 1,5 s wirkt, hat danach rund 1 s Platz vor dem nächsten GCD; mit 1,1 s als Maß webte er nach
    einem Trank nichts mehr, bis die nächste Sofortaktion kam, beim Weißmagier also bis zur nächsten Dia oder Lilie. In
    seinen Spuren stand das Fenster am Ende von 15 der 1.013 Kämpfe über 1,1 s.
  - *Tränke* gehen im selben Fenster wie eine Fähigkeit mit üblicher Sperre und können den GCD deshalb verschieben. Gemessen
    in 27 Mitschnitten: Unter 28 eigenen Tränken im Kampf folgte der GCD in vieren 0,2 bis 0,3 s zu spät. Mit 1,1 s als
    Maß fände ein Heiler zwischen Zaubern von 1,5 s nie einen Platz dafür, die Tinktur verpasste den Burst und der
    Heiltrank käme zu spät.
  - *Welcher Rest vor der ersten Messung im Gebiet zählt* (A1463): der des vorigen Gebiets, und zwar die ungekürzte
    Verzögerung als Mittel plus Abweichung, weil RSR auch die ersten beiden Antworten im neuen Gebiet nicht kürzt; kürzt
    ein anderes Werkzeug, der Rest, den es ließ. Upstreams festes Fenster von 0,5 s gilt nur noch bis zur ersten
    Sofortaktion nach dem Start. Es lag unter der üblichen Sperre; eine Fähigkeit mit 0,5 bis 0,7 s GCD-Rest verschob dort
    den GCD, vor allem bei Magiern nach einem gewirkten Opener. *Preis:* Führt das neue Gebiet über eine bessere Route,
    unterbleibt vor der ersten Sofortaktion höchstens eine Fähigkeit, die noch gepasst hätte.
    *Verworfen:* den Rest über das Beenden hinaus zu speichern (gewinnt höchstens eine Fähigkeit je Spielstart); die
    kleinste gesehene Sperre als übliche (eine einzelne kurze ließe jede unbekannte zu früh beginnen).
  - *Ausnahmen:* Die Notfallheilung zwischen zwei Zaubern (`IsEmergencyHealAhead`; Konzept 07, „Die Notfallheilung
    zwischen zwei Zaubern“) beginnt auch im Fenster: Ein Mitglied, das sonst stirbt, ist den verschobenen GCD wert. Ebenso
    die Minderung vor einem angekündigten Treffer, wenn sie sonst keinen Platz mehr fände (nächster Punkt).
    Für die Mudras des Ninja gilt die Webregel nicht: Ten, Chi und Jin tragen neben ihrer eigenen die Abklinggruppe der GCDs,
    und jede Waffenfertigkeit löst ihre Abklingzeit aus (Blatt, Wirktext). Ein Mudra geht also erst mit freiem GCD und belegt
    dann dessen Platz (0,5 s); im Fenster davor nimmt das Spiel es nicht an. Die Prüfung beim Senden nimmt Mudras aus
    (`DoAction`, Upstream 92f109d3d).
  - *Minderung im letzten Einschub vor dem Treffer* (A1715; Ebene alle, meine Ableitung). Nach einem Zauber mit 2,0 s Wirkzeit
    bleiben 0,5 s bis zum nächsten GCD, das Webfenster ist 0,635 s: In einer Kette solcher Zauber (Cure II, Medica III, Adloquium,
    Prognosis, Fire IV) passt keine Fähigkeit, nach 1,5 s Wirkzeit genau eine. Ist ein Treffer angekündigt, die Minderung fällig
    und läge jeder spätere Platz erst nach dem Treffer, beginnt sie deshalb auch im Fenster, einmal je Treffer. Eine zweite
    Minderung für denselben Treffer schiebt den GCD nicht.
    *Die letzte Lücke, nicht die erste:* Geschoben wird erst, wenn die nächste Lücke – nach dem Rest dieses GCD, der Wirkzeit des
    kommenden und zwei Drückabständen – hinter dem Ende des Abwehrfensters liegt; bis dahin kann ein Sofortzauber einen freien Platz
    bringen. Ohne bekannten Zeitpunkt (Marker, Befehl) schiebt nichts.
    *Was sie nimmt:* was Abwehrpfad und Tankbusterplan im gewöhnlichen Fenster nähmen, mit allen ihren Sperren.
    *Schon gedeckt* ist der Treffer, wenn eine eigene Aktion desselben Pfads bis zu ihm noch wirkt oder vor weniger als einem GCD
    fiel; Fläche und Einzelziel zählen getrennt, denn Divine Benison auf dem Tank mindert keinen Raidwide.
    *Beginn:* sobald das Webfenster zu ist, nicht erst ab „Action ahead“; dasselbe gilt für die Notfallheilung. Jede Zehntelsekunde
    früher verkürzt den Verzug des GCD um dieselbe.
    *Im Kampf:* Raidwide in 5 s, die Gruppe ist verletzt, der Weißmagier wirkt Medica III und Cure II. Ohne die Regel trifft der
    Raidwide ungemindert; mit ihr geht Temperance, und der nächste Heilzauber kommt 0,15 s später. Der Beschwörer setzt Addle im
    Rubin-Ritus (2,8 s Wirkzeit bei 3,0 s) mit 0,45 s Verzug.
    *Optionen:* (0) warten: Die Minderung fällt in jeder solchen Kette aus. (A) Davor einen Sofortzauber wählen: kostet den
    Heiler die Heilung oder die MP eines anderen Zaubers, und nicht jeder Job hat einen. (B) Gewählt: einmal schieben. (C) Immer
    schieben, sobald eine Minderung fällig ist: kostet den Verzug auch dort, wo der nächste Platz noch reicht.
    *SWOT:* Stärke: rund 10 % weniger vom Treffer für die ganze Gruppe. Schwäche: 0,15 bis 0,45 s GCD. Chance: gilt für
    jeden Job ohne eigene Liste. Bedrohung: Bricht der Gegner ab, war der Verzug umsonst; das gilt für die Minderung auch.
    *Falsifikation:* (1) Kein Defekt? Gilt nur, wo die Kette durch einen Sofortzauber unterbrochen wird; eine heilende Gruppe
    ist gerade dann in der Kette, wenn Treffer folgen. (2) Option falsch? Hielte, wenn die Zeit bis zum Treffer zu kurz geschätzt
    wäre: Dann schiebt RSR einen GCD, obwohl noch ein Platz käme, und verliert 0,15 bis 0,45 s. (3) Ausgeliefert, und nichts
    ändert sich? Wenn zwischen Ankündigung und Treffer ohnehin ein Platz liegt; dann kostet die Regel nichts.
  - *Fähigkeiten mit Wirkzeit* (A486): Eine Fähigkeit mit Wirkzeit geht zwischen zwei GCDs nur, wenn ihre Wirkzeit vor
    dem freien Fenster endet; sonst verschöbe sie den GCD um den Teil der Wirkzeit, der in ihn läuft. Das gilt für jede
    Aktion in PvE und PvP; unter den Aktionen der Jobs haben in PvE nur die Hörner des Beastmasters eine solche Wirkzeit (1 s;
    Blatt über alle Aktionen), dazu Aqua Vitae (1 s) und Frontentrank (2 s) als Inhaltsaktionen. Eine Wirkzeit ab der Länge des GCD endet nie
    vor dem Fenster; die Grenze hielte sie für immer zurück und gilt für sie nicht. Das Elixier in PvP (4,5 s, A755) liegt ohnehin
    allein auf der Abklinggruppe der GCDs und geht nie zwischen zwei GCDs. Läuft kein GCD, oder fand RSR
    keinen, gilt die Grenze nicht, weil dann auch das Fenster nicht gilt. Die Hörner nimmt der Beastmaster aus,
    weil sein Begleiter mehr bringt als der Aufschub kostet (Konzept 01, „W1 – Kampfhorn vor dem GCD“).
  - „Action ahead“ bleibt der Vorlauf, ab dem RSR den GCD meldet. Eine Fähigkeit, die nach der Messung noch passt, geht
    auch danach. Dreifach webt RSR also, wo der gemessene Rest es zulässt. *Preis des dritten Weaves:* An der Puppe kam der GCD
    danach 40 bis 90 ms später, ein bis zwei Takte des Servers (44,5 ms): Die Regel rechnet mit dem mittleren Rest, und vier
    Fenster von 0,61 s füllen 2,45 s ganz aus. Der Verzug kostet 2 bis 4 % eines GCD, die Fähigkeit bringt mehr als das.
- *Andere Werkzeuge* („Take over BossMod's and NoClippy's animation lock functions“, ab Werk an): Solange RSRs Verkürzung
  an ist, schaltet RSR zwei Werkzeuge ab.
  - Bei BossModReborn sind es „Remove extra lag-induced animation lock delay“ und „Remove extra framerate-induced cooldown
    delay“, nur für die Sitzung (`BossMod.Configuration.SetTransient`). Den Wert des Spielers stellt RSR für dieses Feld
    wieder her, ohne zu speichern, sobald seine Verkürzung aus ist oder RSR entladen wird.
  - Bei NoClippy geht es nur mit `/noclippy off` und `/noclippy on`; das speichert NoClippys Einstellung. RSR liest
    deshalb vorher NoClippys gespeicherten Wert (`EnableAnimLockComp` in `pluginConfigs/NoClippy.json`). Übernommen und
    später wieder eingeschaltet wird nur, was an war; hattest du es aus, bleibt es aus.
  - Ist NoClippy geladen und nicht übernommen – die Option aus, oder sein gespeicherter Wert fehlt oder ist unlesbar –, ruht RSRs
    Verkürzung, solange NoClippys Ausgleich an ist oder sein Wert unbekannt; sonst kürzten beide, und die Sperre fiele
    doppelt. Ist sein Ausgleich gespeichert aus, kürzt RSR: NoClippy kürzt dann nicht, und ohne RSR behielte jede
    Sofortaktion die volle Sperre samt Laufzeit. Schaltet er NoClippys Ausgleich im Gebiet von Hand ein, fängt die
    Paketprüfung unten die doppelte Kürzung beim ersten Paket, bis RSR ihn beim nächsten Gebietswechsel übernimmt.
  - RSR prüft bei jedem Gebietswechsel den tatsächlichen Zustand und schaltet erneut ab, was wieder an ist. Das betrifft
    etwa ein neu geladenes BossMod, das seinen gespeicherten Wert wieder trägt, oder ein von Hand wieder eingeschaltetes
    NoClippy. Den Wert, den es dem Spieler zurückgibt, merkt es sich beim ersten Abschalten. Das geschieht im nächsten
    Takt von Dalamuds `Framework.Update`, nicht im Hook des Spiels, in dem der Gebietswechsel bemerkt wird (Konzept 24,
    „Fehlertoleranz: Code, den das Spiel aufruft“, A795).
  - XivAlexander lässt sich aus Dalamud nicht schalten. Läuft es, ruht RSRs Verkürzung, und die Webregel webt nach dem,
    was XivAlexander übrig lässt.  - Ändert ein Plugin die Sperre zwischen Paket und Spiel, oder liegt die Sperre im Paket nicht auf einem Vielfachen von
    10 ms (dieselbe Prüfung wie in BossModReborn), ruht die Verkürzung bis zum nächsten Gebiet. Die Einstellung
    des Spielers bleibt dabei unberührt; RSR schaltet sie nicht dauerhaft ab (A753).
- *Messmittel* (`DefenseTrace.log`, eine Zeile je Kampf): Verzögerung bis zur Antwort (Mittel; im Gebiet kleinster Wert
  und Abweichung), Rest nach der Sperre, Zustand der Verkürzung, Schnitt und Zuschlag des Reglers, verkürzte Sperren,
  Webfenster und Frame-Zeit. Dazu kommen GCDs und Fähigkeiten je GCD, GCDs, die eine Sperre zurückhielt (Anzahl, Summe),
  freie GCD-Zeit ohne eingereihte Aktion und Anfragen ohne Antwort. Gezählt wird das Clipping wie bei NoClippy: Ist der GCD
  frei und steht noch die Sperre einer Fähigkeit, zählt ihr Rest einmal je Aktion.

**Was die Werkzeuge tun** (Werkzeugquellen, je Commit und Datum):
- *Spiel:* Eine Sofortaktion setzt beim Drücken eine Sperre von 0,5 s. Die Antwort des Servers ersetzt sie durch die
  Sperre der Aktion, meist 0,6 s, gezählt ab Eintreffen. Die nächste Aktion wartet also Sperre plus Verzögerung. Bei
  Zaubern läuft die Sperre erst nach der Wirkzeit; dort entsteht kein Verzug (Kommentar in BossModReborn
  `AnimationLockTweak`, 7550528, 13.11.2026).
- *BossModReborn* (7550528, 13.11.2026): Verkürzt auf einen festen Rest, ab Werk 20 ms. Laut Tooltip ermöglichen 20 ms
  dreifaches Weben und 26 ms verhindern es; dass FFLogs 20 ms annimmt, steht dort ohne Beleg. Es gleicht den Verzug
  durch die Bildrate bis 100 ms aus. Das Weben plant es über eine Frist (`ActionQueue.FindBest`). Es schaltet sich ab,
  wenn der Paketwert nicht auf ganze 10 ms fällt oder das Spiel nach dem Paket einen anderen Wert hat.
- *XivAlexander* (382e7ea, 12.11.2026, `NetworkTimingHandler.cpp`): Misst die Netzlaufzeit am Socket. Ab Werk zieht es
  sie ab und behält die geschätzte Verarbeitungszeit des Servers. Es stapelt offene Anfragen, wenn der Server länger als
  500 ms schweigt.
- *NoClippy* (3f4b377, 29.04.2026): Simuliert 40 ms Laufzeit und schlägt bei Schwankung über dem Mittel einen Anteil auf.
  Es merkt sich die Sperre je Aktion. Hält dreifaches Weben bei 2,5 s ohne Clipping für unmöglich.

**Gemessen an seinem Mitschnitt vom 11.11.2026** (ACT; 5629 eigene Aktionen als Weißmagier, Beastmaster und Druide):
- Die Ergebnisse eigener Aktionen kommen auf einem Raster von 44,5 ms an. Die mittlere Phasenabweichung ist 0,039 eines
  Ticks; zufällig wären es 0,25. Der Server löst also im Takt auf (Schluss aus dem Raster).
- Zwischen zwei Sofortaktionen lagen mindestens 0,53 s (12 Ticks), im Median 0,625 s (14 Ticks). 12 Ticks sind kürzer
  als die Sperre von 0,6 s; woher die 0,53 s kommen (Aktionen mit kürzerer Sperre, Zeitstempel von ACT), ist unerklärt.
  Am 15.11.2026 lagen nie weniger als 620 ms dazwischen („Gemessen am 15.11.2026“).
- Webte RSR mit weniger als etwa 0,7 s Rest, kam der nächste GCD später: bei rund 0,60 s Rest im Median 0,23 s, im
  oberen Zehntel 0,46 s; bei 0,65 s Rest im oberen Zehntel 0,45 s. Ab 0,70 s Rest gab es keinen Verzug. Drei Fähigkeiten
  zwischen zwei GCDs (Beastmaster, 11-mal) verlängerten den GCD im Median um 0,45 s. Eine feste Grenze von 25 % des GCD
  erlaubte Weben bis 0,61 s Rest (25 % von 2,44 s).

**Modell** (`action_timing_model.py`, gezählt in der Zeit des Servers; Annahmen dort genannt): Es vergleicht das Spiel,
den festen Rest von 20 ms, XivAlexander, NoClippy, die rein gemessene Hüllkurve und den Regler, jeweils mit fester und
dynamischer Webregel. Durchgerechnet wird bei 60 und 144 Bildern je Sekunde und für drei Verhaltensweisen des Servers
bei zu früher Anfrage: zurückhalten, ablehnen, ignorieren.
- Die dynamische Webregel lässt in keiner Lage einen GCD wesentlich später kommen. Die feste kommt ohne Verkürzung bei
  2,5 s GCD und 0,1 s Laufzeit auf 5,9 ms Verzug je GCD.
- Mischfall (die Hälfte der Fähigkeiten sofort bereit), 2,5 s GCD, 60 Bilder je Sekunde, 0,1 s Laufzeit, Fähigkeiten je
  GCD beim Server: Spiel 1,20; fester Rest 1,51 (lehnt der Server ab: 1,15 und 7,5 ms GCD-Verzug); XivAlexander 1,39;
  NoClippy 1,35; Regler 1,56 (lehnt der Server ab: 1,29).
- Burst (jede Fähigkeit bereit), 2,5 s, 144 Bilder je Sekunde, 0,03 s Laufzeit: fester Rest 3,00 (abgelehnt 1,99);
  XivAlexander 2,38; NoClippy 2,00; Regler 2,98 (abgelehnt 2,16).
- Bilanz (alle Zahlen dieses Abschnitts mit einem Frame als Schritt): Hält der Server zurück oder ignoriert er die Sperre, ist
  der Regler bis 0,1 s Laufzeit gleichauf mit dem festen Rest und vor XivAlexander und NoClippy. Bei 0,25 s und 144 Bildern
  fällt er zurück (Mischfall 1,33 gegen 1,39 und 1,51; Burst bei 2,0 s GCD 1,51 gegen 2,00), weil sein Schritt dort zu klein
  ist; das beheben die großen Schritte bis zur ersten Ablehnung („Geltender Stand“, *Sperre verkürzen*). Lehnt der Server ab, liegt der
  Regler je nach Lage bis 0,51 Fähigkeiten hinter dem besten anderen, meist NoClippy (Burst, 2,0 s GCD, 0,25 s Laufzeit: 1,01
  gegen 1,52); der feste Rest bricht dort am stärksten ein. Der Mitschnitt spricht gegen das Ablehnen („Gemessen an seinem
  Mitschnitt vom 11.11.2026“), und an seiner Verbindung lag der Rest nach der Sperre in 403 Kämpfen im Mittel bei 11 bis 12 ms.

**Warum mit dreifachem Weben geworben wird, und was davon stimmt** (seine Frage, 13.11.2026):
- Rechnerisch geht es: Bei 2,5 s GCD brauchen GCD und drei Fähigkeiten viermal Sperre plus Rest. Mit 0,6 s Sperre bleiben
  25 ms Rest je Aktion. Das schaffen nur Verkürzung und Ausgleich der Bildrate zusammen. Ohne den Ausgleich kostet
  jede Aktion bei 60 Bildern je Sekunde bis 17 ms Rundung; bei 144 Bildern bleibt sie klein.
- Was die Werbung verschweigt: Mit 20 ms Rest kommt im Modell die Hälfte der Anfragen beim Server vor dem Ende seiner
  Sperre an. Dreifaches Weben ist nur dann echt, wenn der Server das hinnimmt. Hält er sie zurück, webt man dreifach am
  Bildschirm, beim Server kommen die Aktionen nacheinander, und der GCD kommt dort später: 10 ms je GCD im Burst bei
  0,1 s Laufzeit. Lehnt er sie ab, gehen Aktionen verloren.

**Optionen und Bilanz im Kampf:**
- *Nullvariante* (fest, Verkürzung aus): In seinem Mitschnitt kam ein GCD nach spätem Weben bis 0,46 s später. Ein
  Heiler, der in der Not eine Fähigkeit einwebt, bekommt den nächsten Heil-GCD um diesen Betrag später.
- *Fester Rest* (BossMod): am schnellsten, wenn der Server frühe Anfragen hinnimmt; am schlechtesten, wenn
  er sie ablehnt. Den Wert muss der Spieler kennen.
- *XivAlexander-Prinzip:* RSR kommt aus Dalamud nicht an die Laufzeit des Sockets.
- *Nur gemessene Hüllkurve:* nie zu früh, aber langsamer. Die kleinste Verzögerung liegt unter der Laufzeit der meisten
  Anfragen, also bleibt mehr Rest stehen (Burst, 2,0 s GCD, 0,1 s Laufzeit: 1,14 bis 1,31 statt 2,00 Fähigkeiten).
- *Hüllkurve plus Regler (gewählt):* findet die Grenze des Servers an seiner Verbindung selbst. Ohne Wert zum Eintragen
  ist er so schnell wie der feste Rest, wo der Server frühe Anfragen hinnimmt. Wo er ablehnt, bricht der Regler weniger
  ein als der feste Rest (Modell: 1,29 gegen 1,15 im Mischfall, 2,16 gegen 1,98 im Burst), liegt dann aber bis 0,51
  Fähigkeiten je GCD hinter XivAlexander oder NoClippy.
  Zusammen mit der dynamischen Webregel kommt im Modell bis 0,1 s Laufzeit kein GCD mehr als 3 ms später, bei 0,25 s im Burst
  bis 14 ms. Zwischen zwei Sofort-Heilungen passen eine Minderung und eine Heilfähigkeit, ohne die nächste zu verschieben, nach
  1,5 s Wirkzeit eine von beiden; nach 2,0 s passt keine, dort gilt „Minderung im letzten Einschub vor dem Treffer“.
- *Verworfen, ein Regler mit fester Obergrenze nach der ersten Ablehnung:* Eine frühe Ablehnung legte ihn auf die
  vorsichtige Hüllkurve fest (Burst, 2,0 s: 1,12 statt 1,60).

**Gegenthesen:**
- *Der Server lehnt doch ab:* Dann senkt der Regler den Schnitt, bis höchstens der Anteil r der Anfragen ohne Antwort
  bleibt. Die Zeile je Kampf nennt die Anfragen ohne Antwort.
- *Eine fehlende Antwort hat andere Gründe* (Paketverlust, Aktion ohne Wirkung): Der Regler sinkt kurz und steigt danach
  wieder; der Preis ist ein Frame Schnitt für eine Weile.
  - *Gemessen am 13.11.2026* (A765; Weißmagier, Build dca6fb8e8, 16 Kämpfe): 33 Anfragen ohne Antwort bei 366 Antworten.
    Das sind 8 %, bei r um 2,5 %. Der Schnitt blieb bei 1 bis 34 ms, und der Rest nach der Sperre lag im Mittel bei rund
    100 ms. Im Kampf kostete das nichts Sichtbares: Eine Sperre hielt in 637 GCDs einen GCD zurück, 0,00 s. Im
    ACT-Mitschnitt kommt ein GCD nach ein oder zwei Fähigkeiten nicht später als ohne (90 % unter +0,1 s; am 11. und 12.11.
    ebenso). Ein Heiler webt aber wenig (0,15 Fähigkeiten je GCD). Die Messung vom 15.11.2026 an 21 Jobs fand 0 Anfragen
    ohne Antwort; der Server lehnt danach nicht ab. Die Ursache der 33 Anfragen ohne Antwort vom 13.11. ist unbelegt.
  - *Welche Jobs doppelt und dreifach weben* (seine Frage, 14.11.2026; gemessen an FFLogs, AAC Heavyweight M1, die
    besten ein bis zwei Pulls je Job, Fähigkeiten zwischen zwei GCDs, GCD nach Abklinggruppe 58; Community-Quelle, kein
    Spielblatt): Doppelt in 8 bis 20 % der GCD-Lücken bei Dragoon 20, Barde 19, Paladin 17, Revolverklinge 17, Viper 17,
    Dunkelritter 15, Maschinist 13, Tänzer 13, Rotmagier 12, Beschwörer 10, Astrologe 8, Schnitter 8 %; selten bei
    Mönch, Gelehrtem, Schwarzmagier und Ninja (3–4 %; beim Ninja zählen die Mudras als Fähigkeit), Weißmagier 1 %.
    Dreifach nur vereinzelt: Viper 3 %, Revolverklinge und Barde 1 %, sonst unter 1 %. Krieger, Weise, Samurai und
    Piktomant lieferte die Abfrage nicht. Am meisten doppelt weben Dragoon und Barde; ein Mitschnitt mit ihnen zeigt am
    ehesten, ob unter Last Anfragen ohne Antwort bleiben.
  - *Messmittel:* je Anfrage ohne Antwort im Kampf eine Zeile „request without an answer“. Sie nennt die Aktion, ob GCD
    oder Fähigkeit, die Zeit von der vorigen Antwort bis zur Anfrage und die Sperre jener Antwort. Liegt die Zeit meist
    knapp über der Sperre, lehnt der Server zu frühe Anfragen ab, und der kleine Schnitt ist richtig. Liegt sie weit
    darüber oder nennt sie eine Aktion auf ein Ziel, das gerade fiel, hat die fehlende Antwort andere Gründe. Eine
    Nummer, die nie als Anfrage lief, zählt schon nicht („Sperre verkürzen“, A800). Eine gesehene Anfrage auf ein gerade
    gefallenes Ziel zählt als Ablehnung und senkt den Schnitt kurz, mit dem Preis eines verlorenen Pakets; nach den 0
    Anfragen ohne Antwort am 15.11.2026 begründet das keinen Umbau.
- *Ein fremdes Werkzeug kürzt weiter:* BossMod und NoClippy schaltet RSR ab; XivAlexander und jede Änderung zwischen Paket
  und Spiel lassen die Verkürzung ruhen, die Webregel misst weiter.
- *Ausgeliefert, und nichts ändert sich:* wenn XivAlexander läuft. Dann misst RSR dessen Rest und webt danach.
- *Die Statistik eines Gebiets ist zu Beginn dünn:* Vor der zweiten Antwort kürzt RSR nichts, und die Hüllkurve zieht
  die Abweichung ab, solange es wenige Antworten gibt. Der Regler beginnt bei null.

**Betroffene:** Alle Jobs und Rotationen, auch die fremden in den Jobordnern. Die öffentlichen Eigenschaften
`EnoughWeaveTime` und `CanWeave` rechnen mit der gemessenen Grenze statt mit „Action ahead“. `DelayEstimate` und
`DelayAverage` von `AnimationLockTweak` nennen den erwarteten Rest und die mittlere Verzögerung des Gebiets. Die
Einstellungen „Max simulated animation lock delay“, „Delay smoothing factor“ und „Max cooldown adjustment“ gibt es nicht
(A753); ein gespeicherter Wert wird nicht gelesen. BossModReborn und NoClippy werden umgeschaltet, solange die Übernahme an
ist.

**Ort und Kosten:** Gemessen wird in den vorhandenen Hooks (`ActionManagerEx`), einmal je Antwort. Dabei geht RSR einmal
über die Verzögerungen des Gebiets, eine Liste mit einem Eintrag je Antwort. Die Zählung des Clippings und der Frame-Zeit
läuft einmal je Frame mit wenigen Feldern des `ActionManager`. Der Rest unter dem aktuellen Schnitt wird je Antwort
über die Verzögerungen des Gebiets neu gerechnet und dazwischen behalten. Beim Lesen wählt die Webregel nur, ob RSR
gerade kürzt. So folgt sie dem Umschalten der Option, und einer Sperre im Gebiet sofort, nicht erst
mit der nächsten Antwort. Rotationen fragen die Webregel viele Male je Frame; jede Frage ist ein Vergleich und eine
Addition. Je Frame wird nichts angelegt.

**Gemessen am 15.11.2026** (ACT und Spur, 21 Jobs an der Puppe, Build 9036b6874, A820):
- *Abstand zweier Aktionen beim Server* in dieser Sitzung: mindestens 620 ms, im Median 625 bis 670 ms, bei jedem Job und jedem Schnitt.
  Der Server hält die Sperre also selbst ein. Eine Anfrage, die früher kommt, wartet bei ihm und wird nicht abgelehnt:
  0 Anfragen ohne Antwort.
- *Doppel-Weave* kostet bei 2,1 bis 2,5 s GCD nichts (Median der Verzögerung des nächsten GCD 0 bis 41 ms).
- *Dreifach-Weave* verschiebt den GCD um 40 bis 90 ms (A820); gegen den Grund-GCD von 2,45 bis 2,49 s gerechnet, bei
  einem GCD-Abstand von 2,45 bis 2,55 s, um 0 bis 90 ms (A871, A873). Die Fälle: Dragoon mit True North als drittem Weave, Paladin und
  Dunkelritter mit Abwehr an der Puppe (A818).
- *„GCD held back by a lock":* höchstens 0,05 s je Kampf, außer wo Abwehr an der Puppe den letzten Weave nahm. Das waren
  Samurai mit Tengentsu (0,78 s), Schwarzmagier mit Stumpfsinn (1,05 s), Revolverklinge (0,31 s) und Rotmagier
  (0,37 s und 0,46 s). An der Puppe setzt RSR keine Abwehr mehr ein (A818).
- *Der Schnitt stieg von 62 auf 500 ms.* Ohne Ablehnung wächst der Regler bis zur längsten Verzögerung des Gebiets; so
  ist er gebaut. Abgezogen wird je Aktion aber höchstens ihre eigene Verzögerung (`Math.Min(cut, delay)`), im Mittel 26
  bis 58 ms. Die angezeigte Zahl ist eine Obergrenze, kein Abzug.
- *„zone: least 0":* Eine Antwort im selben Frame wie die Anfrage zählt mit 0 ms. Weil der Abzug je Aktion an der
  eigenen Verzögerung endet, ändert das nichts, sobald der Zuschlag des Reglers die Verzögerung erreicht hat (wie am
  15.11. mit 62 bis 500 ms). Davor ist die untere Hüllkurve des Gebiets null; in einem neuen Gebiet beginnt der Regler bei
  null, und bis er die Verzögerung erreicht, bleibt je Aktion mehr Rest. Eine Antwort im Frame der Anfrage ist keine
  Netzlaufzeit von 0 ms [Schätzung: ein Messartefakt eines langen Frames].

### Die eigene Geschwindigkeit: Ausrüstung, Materia, Essen

- *Sein Hinweis (17.11.2026):* „die geschwindigkeit von aktionen wird auch durch das Equipment und das melding beeinflusst“;
  Ausrüstung ändert sich im Kampf nicht („nur zu beginn des kampfes“); Essen wirkt je nach Gericht auf Schnelligkeit,
  Zaubertempo, Konstitution oder kritische Treffer und ist ein Status mit Ablaufzeit („wie lange und ob die statuseffekte
  aktiv sind“).
- *Seine Vorgaben (17.11.2026):* Essen ist ein Buff und wird „auf bestand, effekt und dauer“ geprüft; die Ausrüstung nur
  „zu beginn des kampfes“, nicht je Bild; dazu,
  „inwieweit diese punkte das weaving verbessern könnten und ggfls. auch rotationen optimieren könnten“. Nicht Teil des
  Auftrags: das Essen zu erneuern (seine Präzisierung, 17.11.2026:
  „rsr braucht essen nicht zu erneuern, das war kein teil der anfrage“; sein Grund: RSR müsste das richtige Essen wählen
  und überschriebe beim Jobwechsel das Essen des einen Jobs durch das eines anderen –
  „zu komplex und daher erst einmal kein teil deines auftrages“). Sein Hinweis: Essen geht auch im Kampf, seit 1.0.

Geltender Stand (A865, A872): Zu Beginn jedes Kampfs stellt RSR Schnelligkeit, Zaubertempo, Hast, das Essen und die
Zeiten seiner GCDs fest und schreibt sie in die Spur („Feststellen statt annehmen“). RSR rechnet GCD-Länge, Wirkzeit und
Abklingzeit nicht selbst aus Werten, sondern liest sie aus dem Spiel – die laufende GCD-Länge aus der Abklinggruppe 58,
die Wirkzeit aus `GetAdjustedCastTime`, die Abklingzeit einer Aktion aus `GetAdjustedRecastTime`. Darin stecken
Schnelligkeit und Zaubertempo aus Ausrüstung und Materia, Essen, solange sein Status wirkt, und jeder Tempo-Buff (Ley
Lines, Fuka des Samurai, Army's Paeon); läuft das Essen ab, ändert das Spiel den Wert im selben Augenblick. Eine eigene
Prüfung der Ausrüstung je Frame gibt es deshalb nicht und braucht es nicht.
- *Befund am Code:* Läuft kein GCD – zwischen zwei Pulls, außer Reichweite, vor dem ersten GCD –, stand für die Länge
  der zuletzt gelaufene GCD, sonst die Länge einer Waffenfertigkeit. Beides ist falsch: Der letzte GCD kann ein
  verkürzter sein (Tanzschritt 1,0 s, Enshroud und Brandschuss (Blazing Shot) 1,5 s), und eine Waffenfertigkeit trägt
  für Zauberer und Heiler ihr Zaubertempo nicht. Im Kampf: Vorläufe und Fenster, die in GCDs rechnen (zwei GCDs vor
  Living Dead, „in einem GCD“), fielen dann zu kurz oder für Zauberer um ihren Tempoanteil zu lang aus.
- *Gewählt:* Läuft kein GCD, gilt die Länge, die das Spiel jetzt für einen gewöhnlichen GCD der eigenen Art rechnet – für
  Heiler und Magier einen Zauber (Cure, Zeile 120, Recast 2,5 s), sonst eine Waffenfertigkeit (Heated Split Shot); also mit
  Ausrüstung, Materia, Essen und Buffs dieses Augenblicks. Läuft ein GCD, bleibt seine Länge maßgeblich. Dieselbe Länge
  trägt die Vorausschau über n GCDs (`DataCenter.GCDTime`), die nach Statusenden, Ladungen und Abklingzeiten einige GCDs voraus fragen.
- *Upstreams Fassung der Vorausschau* (c79f584a5, 26.11.2026): `GCDTime` nahm eine Länge ab 1,8 s, darunter die letzte
  solche des Jobs, nach einem Jobwechsel 2,5 s. Bei Upstream ist die Länge ohne laufenden GCD 0, und die Vorausschau
  fiele dort auf 0 [Schätzung: der Anlass]; das deckt hier schon die gewöhnliche Länge. Was sie darüber hinaus änderte,
  ist die erste Antithese unten, die hält: In Überhitzung (Brandschuss zu 1,5 s), unter Enshroud (Reapings zu 1,5 s) und
  zwischen Tanzschritten (1,0 s) liegen alle Übergänge bis auf den letzten innerhalb der Phase. Mit Upstreams Fassung irrt die
  Vorausschau dort bei jedem dieser Übergänge um 1 bis 1,5 s je GCD zu lang, mit der laufenden Länge nur am letzten um
  dasselbe zu kurz; die feste Länge nach dem Jobwechsel kommt dazu. Zurückgesetzt auf die laufende, sonst die
  gewöhnliche Länge. Preis: Am Ende einer solchen Phase nennt „in einem GCD“ bis zu 1,5 s zu wenig – ein oGCD, dessen
  Abklingzeit in den nächsten, gewöhnlichen GCD fällt, gilt als später bereit, als er ist.
- *Antithese, geprüft:* Die Vorausschau über mehrere GCDs ganz auf die gewöhnliche Länge umzustellen, wäre falsch: Innerhalb einer
  Phase verkürzter GCDs sind auch die nächsten verkürzt (Tanzschritte bis zum Finale, Enshroud bis Communio); dort ist die
  laufende Länge die richtige. Zweite Antithese: Der gemerkte letzte GCD trug Tempo-Buffs, die gerade wirkten – die Länge
  des Spiels trägt sie ebenso, sie rechnet mit dem Zustand dieses Augenblicks. Dritte: Im Ruhezustand mitten in einer Phase
  verkürzter GCDs (Tänzer wartet zwischen zwei Schritten) wäre die gewöhnliche Länge zu lang; die Lücke ist ohne GCD, die
  Rechnung greift erst wieder mit dem nächsten Schritt, der den Wert des Spiels liefert.
- *Tragende Annahme und Messweg:* Das Spiel rechnet die angepasste Abklingzeit eines Zaubers auch für einen Job, der ihn
  nicht hat – für die Waffenfertigkeit gilt das bei jedem Job (A240), für den Zauber beobachtet beim Beschwörer, der
  Cure nicht hat (Upload vom 17.11.2026: „ordinary GCD 2,35 s (spell), weaponskill 2,50 s“, A877). Die Zeile
  „combat started“ nennt die gewöhnliche Länge, ihre Art und die Länge einer Waffenfertigkeit. **Grundlagen** (Quellen
  je Punkt):
- *Essen* (Spielblätter, xivapi v2, 17.11.2026): Status „Gut gesättigt“ (48). Sein Parameter ist die Zeile in `ItemFood`,
  plus 10000 bei hoher Qualität – in seinen Mitschnitten `0x2966` = 10598, Zeile 598, der Tandoori-Raptor (Zaubertempo,
  Konstitution, Frömmigkeit je +10 %, höchstens 103, 143, 62 bei HQ). `ItemFood` führt je Gericht drei Werte mit Anteil
  und Obergrenze, getrennt für NQ und HQ; die Dauer einer Mahlzeit steht in `ItemAction` (Daten 48, Zeile, 1800 s). Zwei
  Mahlzeiten stapeln bis 60 Minuten (consolegameswiki, „Food“; seine Mitschnitte: 2531 s und 3528 s nach erneutem Essen).
- *Tempo:* Formel und Stufen stehen in Konzept 26, „Die Werte und ihre Formeln“. Für das Essen folgt daraus: Der
  Tandoori-Raptor gibt +10 %, bei HQ höchstens 103 (`ItemFood` 598); bei 520 Zaubertempo sind das +52, der GCD geht von
  2,49 auf 2,48 s; den vollen Zuschlag gibt es erst ab 1030. Gemessen: 1501 → 1604 Zaubertempo (+103), die Formel gibt
  2,37 → 2,36 s.
- *Ausrüstung:* Die Werte des Spielers stehen in `PlayerState.Attributes` je BaseParam (45 Schnelligkeit, 46 Zaubertempo;
  FFXIVClientStructs 80cb4a7, Werkzeugquelle). Im Kampf ändern sie sich nur durch Essen (sein Hinweis).
- *In seinen Mitschnitten* (11. bis 16.11.2026): Das Essen lief neunmal ab, dreimal im Kampf (Alexandria, Richtfeuer von
  Ridorana, die Puppe in Mist), einmal in Pilgers Pfad mit zehn Minuten ohne Essen danach.

**Feststellen statt annehmen** (sein Auftrag, 17.11.2026:
„da du immer igendwelche sekundenwerte für GCDs ANNIMMST. Also ist das eine methode zur FESTSTELLUNG“; Ziel:
Schnelligkeit und Zaubertempo für das Weben, nicht Schaden): Zu Beginn jedes Kampfs schreibt RSR (`OwnSpeed`) in die
Zeile „combat started“ Schnelligkeit, Zaubertempo und Hast (BaseParam 47: 100 ohne Hast, 80 unter Geistesgegenwart
(Presence of Mind) mit ihren 20 % – im Upload vom 17.11.2026 um 19:55:18 mit GCD 1,90 statt 2,38 s, A877) aus
Ausrüstung, Materia und Essen, das Essen nach Bestand, Effekt und Dauer (Gericht, Qualität, Restzeit, jeder Wert mit
Anteil und Obergrenze) oder „no food“, und je GCD der Rotation (Stufe erreicht, eingeschaltet, laufender Modus, jede
Aktion, zu der das Spiel auflöst, einmal) Abklingzeit und Wirkzeit, wie das Spiel sie bei diesem Tempo gibt,
zusammengefasst je Paar. Endet das Essen im Kampf, liest RSR den Status zum gemerkten Ende erneut: Isst er nach, gilt
das neue Ende; sonst folgt eine Zeile „food ended in combat“ mit den Werten davor und danach und der GCD-Länge danach.
Ohne Essen liest RSR im Kampf je Frame die Status des Spielers; isst er, folgt „food eaten in combat“ mit Gericht,
Effekt und Dauer. Hast steht in der Zeile, löst aber keine aus: Ein Tempo-Buff bewegt sie (Geistesgegenwart), auch
während das Essen endet. Damit stehen Auswertungen seiner Mitschnitte auf festgestellten statt angesetzten Zeiten
(C223). Im Spiel beobachtet (Upload vom 17.11.2026, Build 6a4af80c4, 41 Kampfbeginne, A877): jede Zeile mit Werten,
Essen und Tabelle; „food eaten in combat“ 0 s nach dem Kampfbeginn, im ACT-Mitschnitt 0,4 s später; zweimal
„food ended in combat“ zur selben Zeit wie das Statusende im Mitschnitt, mit Zaubertempo 1604 → 1501 und GCD
2,36 → 2,38 s (die Formel gibt für 1501 2,375 s, abgeschnitten 2,37 s; [Schätzung: die Spur rundet, die Formel schneidet
ab]), unter Stufensynchronisation 545 → 496 und 2,40 → 2,42 s; zweimal endete das Essen außerhalb des Kampfes, ohne
Zeile.

**Weben:** Die Webregel nimmt keine Sekunde an. Ihre Größen sind der Rest des laufenden GCD (Abklinggruppe 58 des
Spiels), die Wirkzeit (`GetAdjustedCastTime`), die Sperre, die der Server gab, der gemessene Rest danach, und
„Action ahead“ als Anteil der GCD-Länge des Spiels (`DataCenter.CalculatedActionAhead`). Schnelligkeit und Zaubertempo
stecken in den ersten beiden schon; ein eigener Leser der Werte änderte keine Entscheidung. Was Tempo am Weben ändert:
Ein schnellerer GCD lässt weniger Platz, ein langsamerer mehr Platz und weniger GCDs; die 0,02 s des Essens verschieben
die Zahl der Weaves nur, wo ein Fenster auf 0,02 s genau passt (Dreifach-Weaves an der Puppe: „Gemessen am 15.11.2026“).
Fest bleiben nur die 0,5 s bis zur ersten Sofortaktion nach dem Start des Spiels; ein neues Gebiet beginnt mit dem Fenster
des vorigen (*Webregel* unter „Geltender Stand (A753)“, A1463).

**Wie stark das Tempo sich ändern müsste** (seine Frage, 17.11.2026; A873): Ein GCD ohne Wirkzeit trägt n Weaves, solange
(n + 1) Webfenster in ihn passen – die Sperre des GCD selbst und je Weave eine. Das Webfenster ist die Sperre des Servers
(meist 0,6 s, sie bleibt) plus der Rest nach der Verkürzung; gemessen in seinen 403 Kämpfen vom 15. und 16.11.2026 im Median
0,635 s (Rest im Mittel 11 bis 12 ms). Sperre und mittlerer Rest ergeben 0,611 bis 0,612 s; woher die übrigen rund 23 ms
des Medians kommen (Sperren über 0,6 s, die mittlere Abweichung, mit der die Webregel rechnet), ist unbelegt. Daraus:
- *Ein dritter Weave* braucht einen GCD ab 4 · 0,635 = 2,54 s. Das langsamste Tempo der Ausrüstung (Grundwert 420) gibt
  2,50 s; mehr Tempo verkürzt nur. Mit dem Median ist ein dritter Weave nach einem GCD mit 2,5 s Grundzeit über das Tempo also
  nie zu gewinnen. Platz dafür lassen Sofort-GCDs mit längerer Grundzeit: Uncoiled Fury (3,5 s), die Coils der Viper (3,0 s), Comet
  in Black (3,3 s), Six-sided Star (4 s); mit Sperre
  und mittlerem Rest (0,612 s) passen vier Fenster ab 2,45 s (an der Puppe beobachtet, „Gemessen am 15.11.2026“). Zu
  gewinnen ist er über ein kürzeres Webfenster: bei 2,50 s höchstens 0,625 s, bei seinen gemessenen 2,44 bis 2,49 s
  höchstens 0,61 bis 0,62 s.
- *Der zweite Weave* geht verloren unter 3 · 0,635 = 1,91 s. Gemessen an der Puppe (15.11.2026, Median der Abstände
  zwischen zwei Sofort-GCDs ohne Weave): Mönch 1,96 s (0,06 s Abstand), Ninja 2,10, Viper 2,13, Samurai 2,14, alle übrigen
  2,36 bis 2,49 s. Beim Mönch reicht ein Webfenster ab 0,66 s – im Bereich seiner Kämpfe (0,60 bis 0,70 s) –, und der zweite
  Weave schiebt den GCD; ein Tempo, das den Mönch unter 1,91 s brächte, läge rund 600 Punkte Schnelligkeit über seinem
  heutigen [Schätzung aus der Formel mit 20 % Hast: 1,96 s entspricht ungehastet 2,45 s, 1,91 s etwa 2,38 s].
- *Folge:* Für das Weben zählt das Webfenster, nicht das Tempo. Die Webregel rechnet mit dem gemessenen Fenster und dem
  echten GCD-Rest und lässt einen Weave aus, der nach dem mittleren Rest nicht passt.

**Angenommene Sekunden im Code** (Durchsicht 17.11.2026): `RPR_Reborn` hält Sacrificium, solange Arkaner Kreis (Arcane Circle) binnen 2,5 s bereit wird – ein Zeitfenster
bis zum Buff, kein GCD (unter Enshroud läuft der GCD mit 1,5 s; C227); die Raise-Regel mit Swiftcast nennt Swiftcast als GCD, sobald keine Fähigkeit mehr davor passt
(Konzept 11, „Die Regel“); `DPSTaken` polstert die Zeitspanne um 2,5 s (Upstream, kein GCD).

**Rotationen:** Feste Sekundenschwellen in den Reborn-Rotationen (Abklingzeit und Statusdauer): Die von 9 s an richten
Fähigkeiten an Buff-Fenstern von 60 oder 120 s aus und hängen am Tempo nicht. Die von 1 bis 6 s (etwa „wird
in 3 s bereit“) meinen einen oder zwei GCDs: Ausrüstungsstufen verschieben sie um Hundertstel, eine dauernde Hast um bis zu 20 % (Mönch 20 %,
Trait 367; Ninja 15 %, Trait 584; Viper 15 %, Swiftscaled; Samurai 13 %, Fuka mit Trait 278; xivapi v2, 17.12.2026) – mit
der die Autoren sie gespielt haben. Ein Befund im Kampf liegt nicht vor; die
GCD-Tabelle der Spur macht ihn messbar.

- *Optionen:* 0 nur die Zeiten des Spiels (Stand A865); 1 dazu die Feststellung in der Spur (gewählt); 2 zusätzlich
  Vorläufe über das Ende des Essens mit dem Tempo danach rechnen; 3 Tempo aus den Werten und der Formel selbst rechnen.
  - *1, Stärken:* Jede Auswertung steht auf den Zeiten, mit denen RSR rechnete; endet das Essen im Kampf, steht da, was
    es am GCD änderte. *Schwächen:* keine Wirkung im Kampf. *Kosten:* zu Kampfbeginn ein Statuslesen und je GCD der
    Rotation zwei Abfragen beim Spiel; je Frame mit Essen ein Zeitvergleich, ohne Essen ein Lesen der eigenen Status (die
    Spanne des Spiels, nichts angelegt).
  - *2, Antithese gegen 1, verworfen:* korrigierte unter 0,1 s einmal je Mahlzeit und bräuchte an jeder Vorlaufstelle eine
    zweite GCD-Rechnung.
  - *3, Antithese gegen 1, verworfen:* Die Formel (Konzept 26, „Die Werte und ihre Formeln“) gibt nur den
    GCD ohne Hast; die Zeiten des Spiels tragen Hast, Merkmale und Buffs dazu. Die Formel bleibt Gegenprobe der Spur.
  - *Antithese gegen „ohne Prüfung je Bild“:* Isst er im Kampf, ändert sich der Bestand ohne Zutun von RSR. Abgefangen
    über das erneute Lesen zum gemerkten Ende.
- *Falsifikation:* „kein Defekt“ – richtig für die Zeiten, falsch für seine Vorgabe (ohne Feststellung prüfte niemand
  das Essen, und Auswertungen setzten Sekunden an, C223); „Option falsch“ – hielte, wenn RSR eine Zeit selbst rechnete; es liest sie fertig;
  „ausgeliefert, und nichts ändert sich“ – im Kampf ja, gewollt: Die Feststellung dient der Auswertung.
- *Messweg:* Zeile „combat started“ mit „skill speed …, spell speed …, haste …“, dem Essen oder „no food“ und „GCDs
  recast/cast“; Zeilen „food ended in combat“ und „food eaten in combat“. *Vorhersagen* (A872): Jede Zeile „combat
  started“ trägt „skill speed“, „spell speed“ und „GCDs recast/cast“; läuft das Essen im Kampf ab, folgt „food ended in
  combat“ mit der GCD-Länge davor und danach; beim Tandoori-Raptor ist das Zaubertempo danach kleiner und der GCD eines
  Zauberers um ein bis zwei Hundertstel länger.
- *Abgrenzung:* Gegnerische Wirkzeiten kommen aus dem Blatt oder der Wirkleiste des Gegners und hängen nicht an der eigenen
  Geschwindigkeit.

## Ein Kampf, der vor dem Laden begann

**Was gilt für jeden Kampf, den der Gegner vor dem Spieler begann** (A1715; Ebene alle, meine Ableitung). Der Kampfbeginn ist
der frühere von zwei Zeitpunkten: das erste Bild mit eigenem Kampfstatus und das erste Bild, in dem RSR einen Gegner kämpfen
sah, der jetzt mit der Gruppe kämpft. War dieser Gegner schon im Kampf und verletzt, als RSR ihn zum ersten Mal sah, ist der Beginn
unbekannt wie nach einem Laden mitten im Kampf; mit vollen LP zählt der erste Anblick, denn ein Rudel, das erst beim Betreten
erscheint, steht sofort im Kampf und ist doch ein Zug. Trainingspuppen zählen nicht: An ihnen schlägt oft ein anderer.
- *Wer mit der Gruppe kämpft:* wer auf der eigenen Feindesliste steht, ein Mitglied zum Ziel hat oder in einer Instanz ohne Fremde
  kämpft. Ein Ziel allein reicht in der offenen Welt und in Kreszentia nicht; dort gehört es oft einem Fremden. Führt das Spiel
  beim ersten eigenen Kampfstatus noch keinen solchen Gegner, entscheidet der erste, der danach erscheint.
- *Wie lange das Gesehene gilt:* solange RSR die Gegner ohne Lücke von mehr als einem GCD liest. War RSR länger aus, beginnt die
  Beobachtung neu, und ein verletzter Gegner hat einen unbekannten Beginn.
- *Wer spät eintritt* – der eigene Kampfstatus setzt mehr als einen GCD nach dem Beginn ein oder der Beginn ist unbekannt –, dessen
  erster gesehener Burst ist nicht der des Zugs: Die Tinktur wartet nicht auf einen späteren, und er prägt die Trankplanung nicht.
- *Warum:* Der Kampfstatus setzt auch neu ein, wer mitten im Bosskampf wiederbelebt wird [Schätzung: Das Spiel löscht ihn beim
  Tod; unbelegt] oder einem laufenden Kampf in der offenen Welt beitritt (FATE, Kreszentia). Ohne die Regel gälte das als Zug:
  Mönch, Krieger, Dunkelritter und Samurai spielten ihren Opener, und der Schwarzmagier fragte den Trank der ersten Sekunden,
  minutenlang nach dem Zug.
- *Warum nicht einfach „unbekannt“, sobald der Gegner vor dem Spieler kämpfte:* Zieht der Tank, kämpft der Boss bei jedem
  Heiler und Fernkämpfer etwas früher als der Spieler; sie verlören den Opener in jedem Kampf. Mit dem Zeitpunkt des Gegners
  sind sie eine Sekunde im Kampf, und der Opener geht.
- *Optionen:* (0) nur der eigene Kampfstatus: falscher Opener nach Tod und Beitritt. (A) Den Beginn über den eigenen Tod hinweg
  merken: deckt den Beitritt nicht. (B) Gewählt: der Beginn des Gegners. *Preis:* Kämpft ein Gegner, der sich der Gruppe
  zuwendet, schon lange mit anderen, fehlt der Opener auch dort, wo er sich gelohnt hätte; die Burst-Aktionen gehen dann sofort
  nach ihren übrigen Bedingungen.
- *Falsifikation:* (1) Kein Defekt? Widerlegt für den Beitritt: Der Beginn ist das erste Bild mit eigenem Kampfstatus. (2) Option
  falsch? Nach einem Wipe wird der Boss zurückgesetzt und verliert seinen Kampfstatus; der nächste Zug beginnt neu. (3)
  Ausgeliefert, und nichts ändert sich? In jedem Kampf, den die Gruppe beginnt, höchstens um die Sekunde zwischen Zug und
  eigenem Kampfstatus – gewollt.

- *Befund (A1033):* RSR setzte den Kampfbeginn beim ersten Bild mit Kampfstatus (`ActionUpdater.UpdateCombatTime`). Lud
  das Plugin mitten in einem Kampf – ein Update, ein Neuladen –, galt der Moment des Ladens als Beginn, und jede Regel,
  die nach der Kampfzeit fragt, hielt ihn für den Zug. Am 06.12.2026 um 16:03:58 schrieb RSR „combat started“ beim Laden
  in Vanaspati, für einen Kampfstatus von 3 s beim Betreten. Den laufenden Bosskampf zeigt sein Upload nicht; die Gefahr
  besteht trotzdem, weil die Regeln es nicht unterscheiden.
- *Wer davon liest:* `CombatElapsedLess` und `CombatElapsedLessGCD` in den Rotationen (Opener: Perfect Balance unter 3 s
  beim Monk, Bunshin ab 5 s beim Ninja, Arcane Circle beim Schnitter, die ersten GCDs bei Krieger, Dunkelritter,
  Weißmagier, Samurai); Vergleiche der Kampfzeit bei Piktomant, Schwarzmagier (auch der Trank in den ersten Sekunden)
  und Maschinist, die `CombatElapsedLess` fragen („Umsetzung“); die Trankregel der Lernphase
  („Arzneien: Tinktur, Heiltrank, Äther“, *In der Lernphase*: Die Tinktur wartet im ersten Burst des Zugs, im Countdown
  und solange ein Opener-Trank noch wirken würde); die Minutenlogik (`IsEvenMinute`; gelesen nur von fremden Rotationen,
  Stand 09.12.2026, A1033).
- *Optionen:* (0) belassen. (A) Ein Kampf, der beim Laden schon lief, hat einen unbekannten Beginn: Keine Frage nach
  „früh im Kampf“ ist dann wahr, die Kampfzeit zählt ab dem Laden. (B) Den Beginn schätzen, etwa aus der Zeit der Instanz
  – nur in Instanzen, und dort liegt der Zug nicht am Beginn der Instanz. (C) Die Kampfzeit auf einen festen großen Wert
  setzen – ein Wert ohne Herleitung.
- *Wahl:* A. Kein Opener in einem Kampf, dessen Zug RSR nicht sah; alles, was erst nach dem Opener gilt, gilt sofort.
  *SWOT:* Stärke: kein Opener mitten im Kampf, kein Trank „zum Zug“. Schwäche: Ein Burst, den eine Rotation nach der
  Kampfzeit taktet, liegt in diesem einen Kampf nicht am Zug ausgerichtet; ohne die Regel wäre er das beim Laden ebenso
  wenig. Chance: Die Spurzeile „combat joined at plugin load“ zeigt jeden solchen Kampf. Bedrohung: Fiele der
  Kampfstatus beim Laden nur kurz an und gälte ein echter Zug danach noch als unbekannt, fehlte dort der Opener; der
  Status endet aber mit dem Kampf (Vanaspati: nach 3 s), und der nächste Zug ist wieder ein bekannter.
- *Umsetzung:* `DataCenter.CombatStartUnknown` wird beim ersten Bild nach dem Laden gesetzt, wenn schon Kampf herrscht
  und ein Gegner mit der Gruppe kämpft (Option D der Gegenlage), und endet mit dem Kampf. `CombatElapsedLess` antwortet dann „nein“; die direkten Vergleiche in `PCT_Reborn`,
  `BLM_Reborn` und `MCH_Reborn` fragen `CombatElapsedLess`. `CombatElapsedLessGCD` fragt `CombatElapsedLess` und antwortet ebenso. Die Trankregel der Lernphase
  hält in einem solchen Kampf nichts zurück (A1451): Der erste gesehene Burst ist nicht der des Zugs, und die Tinktur
  geht in ihm. Eine Rotation, die `CombatTime` direkt vergleicht, bekommt sie in diesem Kampf um einen
  vollen Zwei-Minuten-Takt erhöht: Jeder Opener-Vergleich fällt aus, und jede Rechnung nach geraden und ungeraden
  Minuten bleibt die, die sie ab dem Laden wäre (A1451). Die Leser, die mit dem Abstand zum Beginn rechnen,
  lassen ihn in diesem Kampf aus: Die Länge des Kampfs gilt dem nächsten Zug im Gebiet nicht als „letzter Zug“
  (`LastPullTime` 0, wie ohne Zug), der zweite Burst dieses Kampfs prägt nicht die Trankplanung des Gebiets, und die
  Tankbuster-Abstände zählen den Abstand vom Beginn zum ersten Treffer nicht mit (ein einzelner Treffer sagt dann keinen
  nächsten vorher, wie ohne Treffer). Die Spur schreibt „combat joined at plugin load - its start is not known, …“ und
  am Ende „combat ended after at least … s“. `IsEvenMinute` und die Minutenzählung bleiben ab dem Laden; ihre Leser sind
  fremde Rotationen (Stand 09.12.2026).
- *Die Kampfbeginn-Zeile beim Laden:* Im ersten Bild liest RSR die Kampfzeit vor der Rotation (`MajorUpdater`), also gibt es
  noch keine Rotation, deren GCDs die Zeile „combat started“ nennen könnte (06.12.2026, 16:03:58: die Zeile ohne
  „GCDs recast/cast“). Sie sagt dann „GCD table follows once a rotation is loaded“, und das erste Bild mit Rotation schreibt
  „combat GCDs … s into the fight, once a rotation loaded; GCDs recast/cast …“ (`OwnSpeed`).
- *Falsifikation:* Kein Defekt? Widerlegt am Code: Der Beginn ist der Moment des Ladens. Option falsch? Nein: Die Regel
  kostet in einem Kampf mit bekanntem Beginn nichts und nimmt im anderen nur den Opener und den Trank „zum Zug“. *Fremde
  Rotationen:* Jeden ihrer Vergleiche auf `CombatElapsedLess` umzustellen, hieße rund zwanzig Zeilen in fremden Dateien
  gegen Upstream zu pflegen; der Aufschlag von zwei Minuten an der einen Stelle, die alle lesen, wirkt gleich. Er ist
  keine Schätzung des Beginns (Option C), sondern der kleinste Wert, der die Minutenzählung nicht verschiebt; kein
  Vergleich dieser Rotationen
  fragt nach einem Opener jenseits von 65 s. *Preis:* Die von Hand eingetragenen Trankzeiten der Churin-Rotationen lesen
  die Rohzeit und zählen weiter ab dem Laden. Ausgeliefert, und nichts ändert sich?
  Im Normalfall gewollt. *Tragende Annahme:* Ein Gegner, der beim Laden mit der Gruppe kämpft, ist im ersten Bild lesbar. *Vorhersage:* Nach
  einem Laden mitten im Kampf steht „combat joined at plugin load“ in der Spur, und in diesem Kampf folgt kein
  Opener-Trank.
- *Gegenlage: ein Kampfstatus beim Laden ohne Kampf.* Für einen Status beim Betreten ist die tragende Annahme nicht
  belegt: In Vanaspati stand der Kampfstatus beim Betreten 3 s an (Befund dieses Abschnitts); ob dabei ein Gegner
  kämpfte, zeigt die Spur nicht [Schätzung: keiner, weil der Status beim Betreten anlag, vor jedem Weg zu einem Gegner].
  Unter A gilt dann der Beginn als unbekannt, bis der Status endet. Endet er vor dem ersten Zug, kostet A nichts: Der
  nächste Zug hat einen bekannten Beginn und bekommt Opener und Trank. Zieht der Spieler, solange der Status noch
  anliegt, wird der Zug Teil dieses Kampfs [Schätzung: Das Spiel hält den Kampfstatus durchgehend, statt ihn zu beenden
  und neu zu setzen; unbelegt]; dann fehlen in genau diesem Zug Opener und Trank, im Dungeon also für das erste Rudel
  oder den ersten Boss. Wahrscheinlichkeit: klein, weil zwischen Betreten und erstem Gegner ein Weg liegt [Schätzung:
  länger als die 3 s des Befunds; gemessen ist nur der eine Fall]. *Optionen dazu:* (A) unbekannt bei jedem Kampfstatus beim Laden, mit diesem Preis.
  (D, gewählt) Unbekannt ist der Beginn nur, wenn beim Laden ein Gegner schon mit der Gruppe kämpft
  (`IsEngagedWithParty`: Ziel, Feindliste des Spiels, in Instanzen der Kampfstatus des Gegners; alles steht im Speicher
  des Spiels, unabhängig davon, wann RSR lud); sonst gilt als Beginn der
  erste Moment, in dem einer mit ihr kämpft, und bis dahin bleibt die Kampfzeit null. Das trennt den Rest eines Status vom laufenden Kampf an der Größe, nach der
  die Regel fragt – ob ein Zug stattfand –, ohne feste Zeit. (E) Eine Mindestdauer des Status vor „unbekannt“ – ein Wert ohne Herleitung,
  verworfen wie C. *Abwägung:* (D) bringt den Nutzen von A ohne dessen Preis (A1451). *Falsifikation von (D):* (1) Kein Defekt?
  Gilt, solange kein Zug in den Rest eines Status fällt; der Mitschnitt kann es nicht ausschließen. (2) Option falsch?
  Hielte, wenn ein laufender Kampf beim Laden keinen kämpfenden Gegner zeigte, etwa in einer Pause zwischen zwei Wellen;
  dann gälte der nächste Gegner als Zug und bekäme den Opener – derselbe Preis wie heute ohne die Regel, nicht mehr. (3)
  Ausgeliefert, und nichts ändert sich? Wenn der Rest eines Status nie in einen Zug fällt; dann kostet (D) nur die Frage
  nach dem kämpfenden Gegner. *Messweg:* Die Spur nennt den Fall beim
  Laden: „combat joined at plugin load“ oder „combat status on at plugin load“ ohne kämpfenden Gegner, danach den Moment, in dem einer kämpft.

### Anforderungen und tragende Annahmen (Limit Break, Zielkreis, Weben, Kampf vor dem Laden)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“); ohne andere Spieler nimmt RSR Menschen nichts weg | Ein Limit Break nur ohne anderen Spieler, nur bei voller Leiste oder, wenn der nächste Balken im letzten Kampf nicht mehr voll wird, mit den vollen Balken, nie mit einem angekündigten Treffer im Fenster, dem man ausweichen muss | „Limit Break allein“ | A628, A630 | `DefenseTrace.log`, je Einsatz eine Zeile mit Rolle, Grund, Stufe und Fenster; je gemessener Sperre und Dauer eine |
| Seine Vorgaben vom 13.11.2026: volle Funktion der Werkzeuge, keine festen Werte, besser als sie | Keine Zahl zum Eintragen; kein GCD später als ohne Weben, außer nach einem dritten Weave (40 bis 90 ms), einem Trank, der Notfallheilung und der Minderung im letzten Einschub vor dem Treffer; Schnitt aus der gemessenen Verbindung | „Weben, Animationssperre und Latenz“ | A753, A820, A871, A873 | `DefenseTrace.log`, eine Zeile je Kampf; „request without an answer“ |
| Feststellen statt annehmen (sein Auftrag, 17.11.2026) | Tempo, Essen und GCD-Zeiten stehen je Kampf in der Spur, ein Ende des Essens im Kampf ebenso | „Die eigene Geschwindigkeit: Ausrüstung, Materia, Essen“ | A865, A872, A877 | „combat started“, „food ended in combat“, „food eaten in combat“ |
| Seine Meldung vom 06.11.2026 und sein Auftrag vom 16.12.2026: das Limit Break, das du von Hand drückst, muss fallen | Solange dein Zielkreis steht, drückt RSR nichts außer einer Lebensrettung, und seine eingereihte Aktion schließt ihn nicht | „Zielkreis von Hand: RSR drückt nicht dazwischen“ | A1203, A1204 | „manual placement of #… closed after … s: cast of it“; *Vorhersage* in A1204 |
| keine eigene; ein Kampf, dessen Zug RSR nicht sah | Kein Opener und kein Trank „zum Zug“ in einem Kampf, der beim Laden schon lief | „Ein Kampf, der vor dem Laden begann“ | A1033 | „combat joined at plugin load“; *Vorhersage* im Abschnitt |

**Tragende Annahmen**
- Die Obergrenze der Sperre je Stufe aus seinen Mitschnitten deckt jedes Limit Break bis zur ersten eigenen Messung.
  Prüft: die Spurzeile je gemessener Sperre („Limit Break allein“, Gegenthese 2).
- Duty Support und Trust zählen als „kein anderer Spieler“, weil ihre Begleiter keine Spieler sind. Prüft: die
  Gruppenliste von RSR; ein Begleiter, der die Leiste selbst nutzt, bleibt unberücksichtigt („Allein“ unter „Für alle
  Rollen“).
- Jede ausgeführte Aktion ohne Bodenziel schließt den Zielkreis, eine mit Bodenziel nicht; der Stand der exe vom
  2026.11.25 gilt, bis ein Spielpatch `UseActionLocation` ändert. Prüft: die Spurzeile „manual placement … closed“ und
  im Mitschnitt der Wirkbeginn der platzierten Aktion.
- `ActionManager.Update` führt eine eingereihte Aktion aus, ohne den Kreis zu prüfen, und leert danach selbst
  `ActionQueued`; eine Warteschlange, die RSR beim Öffnen leert, führt deshalb nichts aus. Prüft: die Spurzeile „…
  open: RSR holds its presses, removed RSR's queued #…“, gefolgt von „… closed after … s: cast of it“.
- Der Server hält zu frühe Anfragen zurück, statt sie abzulehnen. Prüft: Messung vom 15.11.2026 (0 Anfragen ohne
  Antwort) und die Zeile „request without an answer“ in jedem weiteren Kampf.
- Ein Gegner, der beim Laden mit der Gruppe kämpft, steht im ersten Bild schon auf der Feindliste des Spiels oder hat
  ein Ziel. Prüft: „combat joined at plugin load“ nach einem Laden mitten im Kampf.

## Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative

Geltender Stand (A930): Eine Rotation ist eine Vorrangliste, die je Frame neu gefragt wird; was `CanUse` ablehnt, gibt
den Platz an die nächste Aktion. Zwei Lücken schließt RSR für alle Jobs an einer Stelle: Lehnt das Spiel einen Druck mit
einem Grund ab, ist die Aktion für die Wahl gesperrt, bis das Spiel sie wieder annimmt (D1). Sperren die Bedingungen der
Rotation selbst länger als einen GCD jeden GCD, obwohl das Spiel einen annähme, kommt der stärkste, den das Spiel
annimmt (D2).

**Seine Vorgabe** (19.11.2026):
„und dynamische rotationen zeichnen sich dadurch aus: wenn etwas gerade nicht möglich ist, wird eine alternative gewählt.“

**Beschädigen D1 und D2 Burstfenster?** (seine Frage, 21.11.2026, A958:
„war die entscheidung der dynamisierung der rotationen ein strategischer fehler, da ja anscheinend die rotationen nun
schlechter als the balance agieren?“) Nein. Am Upload vom 20.11.2026 (22 Puppenkämpfe, 19 Jobs, Build 4f9790fd4 mit D1
und D2) sperrte D1 keine Aktion (keine Zeile „left out until the game takes it“), und D2 griff nie (keine Zeile „instead
of none“). Die vier Schäden an Burstfenstern dieses Uploads (A957) hatten Ursachen in einzelnen Rotationen und Prüfungen
und sind behoben (Konzept 14, „Seine These vom 20.11.2026“); aus der Bindung von Searing Light an die eigene Solar-Phase
folgt die Regel „Grundlage jedes Burstfensters: das Raster der Gruppe“ (Teil F).
- *Gegenthese 1 („feste Folgen wie bei The Balance wären besser“):* Sie hätten die Fehler, die am 20.11.2026
  Burstfenster kosteten, ebenso, wo sie falsch geschrieben sind, und sie reagieren nicht auf Bewegung, Pausen und Tode,
  für die The Balance selbst Ausnahmen beschreibt. Widerlegt als Gesamturteil; für die Ausrichtung der Buffs bestätigt,
  daraus die Regel „Grundlage jedes Burstfensters: das Raster der Gruppe“.
- *Gegenthese 2 („D2 kann einen zurückgehaltenen Burst-GCD außerhalb des Fensters zünden“):* Möglich, weil D2 ohne
  `ActionCheck` fragt. Er greift aber erst nach einem ganzen freien GCD; ein verlorener GCD kostet immer, ein
  verschobener Burst-GCD nur seinen Aufschlag. Am 20.11.2026 nicht eingetreten, ebenso in keiner der 34 Auslösungen vom
  09. bis 22.12.2026 („Dynamische Rotation“, *Welche Aktion der Ausweg fragt*). Die Vorhersage
  `dynamic-fallback-line-form` zeigt jeden Einsatz mit Namen.

**Grundlagen**
- *RSR:* Jede Rotation fragt ihre Aktionen der Reihe nach (`if (X.CanUse(out act)) return true;`). Was `CanUse`
  ablehnt – Abklingzeit, Reichweite, Status, eigene Bedingung (`ActionCheck`) –, überspringt sie; insoweit ist sie schon
  dynamisch. Zwei Fälle fallen durch:
  - *D1, das Spiel lehnt ab, RSR nicht:* `CanUse` fragt das Spiel nur nach einigen Gründen und ohne Ziel
    (`BadStatusAction`: nicht gelernt, falscher Job, hier nicht nutzbar, keine Ladung). Gründe wie Statusbann (581,
    etwa Pacification gegen Waffenfertigkeiten), Sichtlinie oder Reichweite aus Sicht des Spiels (562, 566) oder „kann
    gerade nicht ausgeführt werden“ (579, „Cannot execute at this time.“, ein Grund des Augenblicks) sieht es erst beim
    Drücken. `RSCommands` drückt, `UseAction` liefert „nein“;
    ohne D1 schriebe das nur ein Debug-Protokoll, und im nächsten Frame wählte die Rotation dieselbe Aktion wieder – ohne
    Ende.
  - *D2, die Rotation sperrt sich selbst:* Bedingungen einer Rotation sind teils Vorlieben (Samurai: kein Kombo-Schlag
    über 85/90/95 Kenki gegen Überlauf). Fällt der Weg aus, über den sie sich lösen (der Verbraucher), sperrt jede
    Bedingung ihren GCD, und es kommt keiner. Gemessen: Samurai an der Puppe 28,3 s und 15,9 s nur Auto-Attacke (A923,
    A925). Beim Samurai gehen die Kenki-Verbraucher seither mit „Zanshin Ready“ weiter, solange danach Zanshins Kosten
    bleiben (A925); die Klasse bleibt für jede andere Bedingung.
- *Vorbild:* BossModReborns Warteschlange (`ActionQueue.FindBest`, 8d5ff8e21) überspringt jede Aktion, deren Bedingung
  gerade nicht erfüllt ist („no point waiting forever“), und nimmt die nächste nach Vorrang; vor dem Drücken fragt sie das
  Spiel (`GetActionStatus`). Werkzeugquelle.
- *Spiel:* `ActionManager.GetActionStatus(Typ, Aktion, Ziel, Abklingzeit prüfen, Wirken prüfen)` nennt den Grund einer
  Ablehnung als Zahl (`ActionStatus`), 0 heißt annehmbar; ohne die beiden Prüfungen nennt es den Grund unabhängig von
  laufendem GCD und Zauber.

**Optionen**
- *N:* nichts ändern; eine Ablehnung durch das Spiel hält die Rotation fest, eine Selbstsperre bis ihre Bedingung fällt.
- *Je Rotation Ausweichpfade:* 21 Jobs, jeder mit eigenen Lücken; die nächste Bedingung bringt den nächsten Stillstand.
  Verworfen (Universell zuerst).
- *Alle Bedingungen beim Spiel gegenprüfen (vor jeder Wahl `GetActionStatus` mit Ziel):* deckt D1 vorab, kostet je Frame
  eine Spielabfrage je gefragter Aktion (code.md, „Struktur und Kosten“) und deckt D2 nicht. Verworfen.
- *D1, Sperre nach Ablehnung (gewählt):* Liefert `UseAction` „nein“ und nennt das Spiel für Aktion und Ziel einen Grund,
  ist die Aktion für dieses Ziel gesperrt; `CanUse` fragt das Spiel nur für gesperrte Aktionen, und sobald es 0 sagt,
  ist die Sperre weg. Kein fester Zeitraum: Das Spiel sagt, wann es wieder geht. D1 gilt für Aktionen mit Ziel;
  Bodenziele lässt es aus, dort meldet der Server die Ablehnung („Was das Spiel hier ablehnt“). Ohne Grund (0 beim Nachfragen, etwa
  Zeitpunkt) sperrt RSR nicht. Die Spurzeile dazu („refused by the game without a reason“) steht je Aktion und Ziel
  einmal je Kampf (A957): Am 20.11.2026 waren es 5.523 der 6.521 Zeilen einer Sitzung, fast jede Aktion bei ihrem
  ersten Druck, und damit ein Zeitpunkt, kein Befund.
- *D2, Ausweg aus dem Leerlauf (gewählt):* Steht der GCD länger als einen GCD frei (dieselbe Strecke, die `GcdIdleWatch`
  misst) und wählt die Rotation keinen, fragt RSR die eigenen Schadens-GCDs der Rotation (mit im Wirktext genannter
  Potenz) ohne deren eigene Bedingungen (`ActionCheck`, `RotationCheck`), aber mit jeder zentralen Prüfung (Ziel,
  Reichweite, Blick, Kanal, Bewegung, Rudel, Wiederbelebungsschutz, Spielstatus) und nimmt den mit der höchsten
  genannten Potenz, den das Spiel für sein Ziel annimmt. Im nächsten GCD fragt RSR wieder zuerst die Rotation.
- *Welche Aktion der Ausweg fragt (A1268):* Zeigt der Knopf einer Aktion gerade eine andere, für die die Rotation eine
  eigene Aktion führt, übergeht der Ausweg den Knopf und fragt nur diese andere. Grund: Gedrückt wird, was der Knopf
  zeigt, geprüft würde aber mit Ziel, Wirkzeit und Sprungprüfung des Knopfs. Beim Beschwörer steht Lichtstrom (Astral
  Flow, 25822: Ziel ist er selbst, ohne Wirkzeit) unter Ifrits Gunst für Zinnober-Zyklon (Crimson Cyclone, 25835: Sprung
  zum Gegner). Der Ausweg las dessen Potenz, bestand alle Prüfungen des Knopfs und schickte den Sprung mit ihm selbst als
  Ziel; das Spiel lehnte ihn jedes Mal ab, und kein anderer GCD kam an die Reihe. Gemessen in den Spuren vom 09. bis
  22.12.2026: 31 von 34 Auslösungen, alle beim Ausweichen des Beschwörers, während die Sprungprüfung Zinnober-Zyklon
  selbst wegen einer Gefahrenzone zurückhielt.
- *Kein Sprung aus dem Ausweg (A1268):* Eine Aktion, die den Spieler bewegt, nimmt der Ausweg nur, wenn er schon am Ziel
  steht (0 Yalm) und sie ihn nicht bewegt. Grund: Wie weit ein Sprung gehen darf, steht in den Einstellungen der Rotation
  (beim Beschwörer 3 Yalm, darüber nur mit eingeschaltetem Schalter), und der Ausweg fragt sie nicht; er holte den
  Spieler sonst für Schaden aus einer sicheren Position (seine Vorgabe, CLAUDE.md, „Spielweise“). Preis: Steht er
  innerhalb der erlaubten Distanz, aber nicht am Ziel, und die Rotation wählt den Sprung nicht, bleibt dieser GCD leer.
- *Reihenfolge nach Potenz je Sekunde (A1715):* Der stärkste GCD ist der mit der höchsten ersten Potenz je Zeit, die er den GCD
  belegt: seine Wiederholzeit bei der eigenen Geschwindigkeit, nie weniger als die Wirkzeit. Einen GCD mit eigener Abklingzeit
  (Bohrer) fragt der Ausweg nicht. Die
  bloße Potenz stellte beim Mönch Six-sided Star (780 in 4 s) vor zwei gewöhnliche Waffenfertigkeiten (ab 320 in je 2 s). Unter
  Perfect Balance fragt der Ausweg nur Waffenfertigkeiten mit Form (ihr Wirktext: „Changes form to“): Six-sided Star hat keine, setzt kein
  Chakra und schließt alle offenen; in einer anhaltenden Sperre füllte er die 20 s, und kein Blitz käme.
  Eine Aktion, die der Spieler abgeschaltet hat, bleibt auch im Ausweg aus: Die Prüfung auf den Schalter der Aktion
  (`IsActionEnabled`) gehört zu den zentralen und läuft vor den Bedingungen der Rotation. Übergangen wird dagegen jede
  Bedingung der Rotation (`ActionCheck`, `RotationCheck` und was sie vor ihrer Frage selbst prüft), auch ein Schalter.
- *Kein DoT vor der Zeit im Ausweg (A1756):* In Bewegung erneuern die Heiler ihren DoT selbst vor der Zeit, mit Prüfung auf Mana und
  Nutzen (`DotWorthWhileCastBlocked`) und beim Weißmagier hinter einem Schalter. Der Ausweg überginge beides.
- *Zuerst, was die Rotation selbst schon gewählt hat (A1449):* Der Ausweg nimmt den stärksten GCD unter denen, die die Rotation seit
  ihrem Laden schon einmal von sich aus wählte. Erst wenn das Spiel davon keinen annimmt, fragt er die übrigen. Grund: Ein GCD hinter einem
  ausgeschalteten Schalter wird nie gewählt und fällt damit heraus, ohne dass RSR den Schalter kennen muss. Eine Aktion, die der Spieler von Hand
  einreiht, zählt nicht dazu und beendet auch die Sperre nicht (A1564): Sonst drückte RSR sie im nächsten Stillstand vor allen anderen, obwohl die Rotation sie nicht will. *Preis:* Ein
  Schalter, den der Spieler erst danach ausschaltet, zählt bis zum nächsten Laden nicht.
- *D2 nicht:* solange ein Ablauf läuft, den ein fremder GCD zerstört (Mudra, Ten Chi Jin, Standard und Technical Step),
  und solange die Rotation auf einen gesendeten Schritt wartet (`WaitingForActionUpdate`: Unter ihm hält `GCD()` mit
  Absicht, und D2 höbe den Halt sonst auf; beim Ninja greift D2 dort ohnehin nicht, weil jeder Mudra die Abklingzeit der
  Waffenfertigkeiten von 0,5 s mit auslöst und damit die Leerlaufstrecke beendet, Action 2259 und 18805, xivapi v2,
  12.12.2026; A1052),
  in jeder anderen Pause, die `GCD()` mit Absicht macht (A1541), und solange eine Wiederbelebung als nächste Aktion ansteht.
  Eine Aktion, die laut Wirktext den Wirker kampfunfähig macht, nimmt der Ausweg nie (Blaumagier: Final Sting und
  Self-destruct); sonst gilt er für jeden Job, auch die begrenzten, und in PvP (A1449). Die Rotation eines Inhalts
  (Kreszentia, Bozja) ist keine eigene Rotation, sondern eine Schicht über der des Jobs; der Ausweg fragt die GCDs des
  Jobs.
- *Absichtliche Pausen gelten auch für den Ausweg (A1541):* `GCD()` gibt keinen GCD, solange „NoCasting“ steht (BossModReborns Halt vor Pyretisch und gleichartigen
  Mechaniken, ein Wirken der Liste „Gaze/Stop“), Himmlischer Schild einen Treffer abfängt (Kloster von Orbonne), Waffengang oder Collective Unconscious auf den
  angekündigten Treffer warten, Phantom Flurry läuft, ein Mudra-Schritt fällig ist, in PvP Wehr steht oder unter halben LP Genesung
  zuerst geht. Jede davon dauert länger als einen GCD oder darf es, und jeder GCD beendete sie: Phantom Flurry verlöre seinen
  Abschluss, Waffengang den Block für die Gruppe vor dem Treffer. `GCD()` merkt sich deshalb, ob es vor der Wahl angehalten hat, und der
  Ausweg greift dann nicht. Eine neue Pause dort gilt ohne weiteres Zutun auch für ihn. *Verworfen:* jede Pause im Ausweg
  einzeln wiederholen; so fehlten sechs von neun. *Preis:* keiner; jede Pause endet mit ihrem Status, dem Treffer oder der Aktion, auf die sie
  wartet. In PvP wartet die Pause für Genesung nur, solange Genesung angewählt ist, sonst endete sie unter halben LP nie.
- *Eine anhaltende Sperre füllt D2 ohne neue Wartezeit (A1449):* Hat der Ausweg gegriffen und wählt die Rotation seither keinen GCD selbst,
  gilt die Sperre als dieselbe, und der nächste kommt, sobald der GCD frei steht. Sobald die Rotation wieder einen GCD wählt oder der Kampf
  endet, gilt wieder die volle Strecke. Grund: Die Strecke unterscheidet eine Sperre von einem Augenblick ohne Wahl; ist die Sperre
  erkannt, kostet jede weitere nur Schaden.

**Abwägung im Kampf (SWOT)**
- *D1:* Stärke – nach einer Ablehnung kommt im nächsten Frame die nächste Aktion statt Auto-Attacke bis zum Ende der
  Ursache. Schwäche – ein Druck je Aktion und Ziel geht verloren; ein Statusbann gegen Waffenfertigkeiten kostet einen
  Druck je Waffenfertigkeit. Bedrohung – das Spiel nennt einen Grund, der im nächsten Frame
  schon weg ist; dann prüft `CanUse` neu und lässt die Aktion zu. Chance – die Spur zählt, wie oft das Spiel
  ablehnt.
- *D2:* Stärke – in einer Selbstsperre kommt nach einem leeren GCD ein Schadens-GCD, statt dass bis zum Ende der
  Sperre keiner kommt (beim Samurai 28 s). Der Verlust ist ein GCD je Sperre. Schwäche – der Ausweg
  kennt Kombos und Leisten nicht; er nimmt einen GCD, den die Rotation an dieser Stelle nicht gewollt hätte: Nach der
  ersten genannten Potenz steht Gyofu (240, +5 Kenki) vor Gekko, Kasha und Yukikaze (je 160), und in einer anhaltenden
  Sperre wiederholt der Ausweg den Kombo-Beginn, ohne Sen aufzubauen (Wirktexte 36963 und 7481, xivapi, 17.12.2026).
  Ein verlorener GCD wiegt trotzdem mehr als ein Überlauf einer Leiste: Ein Kombo-Schlag trägt ein Vielfaches der
  Potenz von 10 Kenki (Shinten 250 für 25 Kenki). Bedrohung – eine Rotation, die absichtlich keinen GCD wählt;
  RSRs absichtliche Pausen sind zentrale Prüfungen (Blick, Kanal, Bewegungssperre, Wiederbelebung) oder stehen am Anfang
  von `GCD()`; beide halten auch D2. Eine Rotation, die auf einen gesendeten Schritt wartet, meldet das selbst
  (`WaitingForActionUpdate`, Upstream 207d2414c).
- *Bilanz:* beide; D1 ohne Preis außer einem Druck, D2 mit dem Preis eines nicht gewollten GCD gegen einen Stillstand.

**Falsifikation**
- (1) *Kein Defekt:* widerlegt für D2 am Mitschnitt (A923, A925). Für D1 lag kein Mitschnitt vor, weil RSR die
  Ablehnung ohne D1 nicht schrieb – tragende Annahme A1 („Tragende Annahmen“); die Spur misst sie.
- (2) *Option falsch:* D2 nimmt einen GCD, der einen Ablauf zerstört. Abgedeckt sind die bekannten (Mudra, Ten Chi Jin,
  Schritte). Ob die Liste vollständig ist, ist nicht widerlegt, sondern tragende Annahme A3.
- (3) *Ausgeliefert, nichts ändert sich – warum?* Das Spiel lehnt nie ab, und keine Rotation sperrt sich; dann schreibt
  die Spur nichts, gewollt. Außerhalb der 31 Fälle mit Lichtstrom griff der Ausweg in den zwölf Spuren vom 05. bis
  22.12.2026 fünfmal: beim Weißmagier mit Sanctus (nach 1,9 s), Afflatus miseriae (5,2 s) und Windra (5,8 s), beim Schnitter
  zweimal mit Gibbet (2,5 s, gegen Shinryu). Die Zeile daneben nennt als Ablehnung der übrigen GCDs fast nur ein Ziel außer
  Reichweite, einen laufenden Zauber oder den Spielstatus; die Strecke zählt auch diese Zeit mit, deshalb liegt sie über einem
  GCD. Bei Sanctus hielt die Rotation ihn für die Betäubung zurück, und kein anderer GCD hatte ein Ziel. Bei Windra lief
  der Weißmagier: 57 von 59 Bildern ohne Ziel, jeder andere Zauber mit Wirkzeit; keine Selbstsperre. Beim Schnitter war es eine
  Selbstsperre (22.12.2026, 16:28:46 bis 16:29:04, an Spur und Mitschnitt): ein Lemuren-Stapel, in Bewegung, Communio nicht wirkbar, und
  Schatten des Todes galt nur, wenn sein Status fällig war. Der Ausweg drückte den Knopf von Gibbet, unter Enshroud
  Nichtsmäher, verbrauchte damit den letzten Stapel, und Communio entfiel zweimal in 16 s, beim zweiten Mal samt Perfectio. Die Füllung steht
  jetzt in der Rotation (Konzept 01, „Communio beim letzten Lemuren-Stapel“).

**Anforderungen**

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| R1 | Geht etwas nicht, kommt eine Alternative (19.11.) | nach einer Ablehnung durch das Spiel wird die Aktion bis zur Annahme nicht mehr gewählt | D1 | statisch | „dynamic rotation: … refused by the game“ |
| R2 | dieselbe | nach höchstens einem leeren GCD je Sperre ein Schadens-GCD, sofern das Spiel einen annimmt und keine zentrale Prüfung hält | D2 | statisch | „dynamic rotation: … instead of none“; zwischen zwei solchen Zeilen derselben Sperre höchstens eine GCD-Länge und ein Bild |
| R3 | Sicherheit vor Schaden | jede zentrale Prüfung und jede absichtliche Pause von `GCD()` gilt auch im Ausweg | D2 | Code | keine Zeile „instead of none“ unter einem gehaltenen Kanal |
| R4 | Alle Jobs (Universell zuerst) | an einer Stelle für jede Rotation | `BaseAction`, `CustomRotation_Invoke` | Code | Zeilen bei mehreren Jobs |

**Tragende Annahmen**
- A1: `UseAction` liefert „nein“ nur bei einer echten Ablehnung, nicht bei einem Zeitproblem. Gesperrt wird nur, wenn
  das Spiel beim Nachfragen einen Grund nennt; sonst schreibt die Spur die Ablehnung ohne Sperre.
- A2: Was der Wirktext als erste Potenz nennt, ordnet die Schadens-GCDs eines Jobs hinreichend. [Schätzung: für einen
  Ausweg, der nur nach einer Selbstsperre greift, genügt das; der Kombo-Zuschlag fehlt in der Ordnung.] Preis: In einer
  anhaltenden Sperre wiederholt der Ausweg den Kombo-Beginn mit der höchsten ersten Potenz.
- A3: Die Liste der Abläufe, die ein fremder GCD zerstört oder verfälscht (Mudra, Ten Chi Jin, Schritte), ist
  vollständig. Perfect Balance gehört nicht hinein: Eine Waffenfertigkeit mit Form verbraucht dort einen Stapel und setzt ein
  Chakra nach ihrer Form (andere fragt der Ausweg dort nicht, „Reihenfolge nach Potenz je Sekunde“), drei Chakren tragen aber in jeder Mischung einen Blitz; ohne Ausweg liefe Perfect Balance (20 s) in
  einer Selbstsperre ab, und kein Blitz käme. Lauf: jede Zeile „instead of none“ unter einem laufenden Ablauf.

*Messweg:* „dynamic rotation: <Aktion> refused by the game on <Ziel> (<Grund>) - left out until the game takes it“,
„dynamic rotation: <Aktion> taken again“, „dynamic rotation: <Aktion> instead of none - no GCD for <s> s“.

## Bereit, aber nicht genutzt

*GCD-Leerlauf (A923):* Steht der GCD im Kampf frei, ein Gegner in Reichweite, RSR spielt und der Spieler wirkt nicht,
und kommt länger als einen GCD lang keiner, schreibt RSR am Ende dieser Strecke eine Zeile: wie lange, welchen GCD die
Rotation in der Strecke gewählt hatte (keinen oder welchen) und welche GCDs `CanUse` mit welchem Grund ablehnte.
*Anforderung:* Seine Samurai-Sitzung vom 19.11.2026 lief 44 s nur mit Auto-Attacke, und die Spur sagte nicht, warum –
die Bilanz zählt nur „GCD free with nothing queued 50,90 s“. Ohne die Zeile bleibt jeder solche Stillstand eine
Vermutung; der Schaden ist ein ganzer Burst. *Bauart:* Es sitzt dort, wo die Rotation entscheidet
(`ActionUpdater.UpdateNextAction`), liest die Ablehnungen, die `ActionTracer.Reject` ohnehin meldet, und greift nicht
ein. Kosten je Frame: ein Vergleich, solange kein Leerlauf läuft. *Nur beobachtete Zeit (A973):* Liegt zwischen zwei
Aufrufen mehr als ein GCD – RSR stand aus, oder zwischen zwei Gebieten lief keine Rotation –, endet die Strecke dort,
und die nächste beginnt neu. Ohne diese Grenze zählte der erste Frame des nächsten Kampfs die ganze Pause: Seine Spur vom 22.
bis 25.11.2026 nannte „gcd idle: 1680,6 s“, 592,7 s, 538,0 s, 232,9 s und 171,7 s, jeweils kurz nach Kampfbeginn. Im
Kampf wirkt dasselbe Maß über D2: Mit der aufgeblähten Strecke hätte der Ausweg schon im ersten Frame eines Kampfs
gegriffen, in dem die Rotation bewusst keinen GCD wählt (in diesem Upload nicht beobachtet).

Geltender Stand (A820): Kommt ein Cooldown, der eine eigene Abklinggruppe hat, im Kampf länger als einen GCD nicht,
obwohl er bereit ist, schreibt RSR am Kampfende je Aktion, wie lange er bereit stand, wie oft ihn die Rotation fragte
und mit welchem Grund `CanUse` ablehnte. Das Messmittel greift nicht ein; es zeigt, wo eine Rotation Schaden liegen
lässt. Beobachtet werden auch die Sprungangriffe mit eigener Abklinggruppe (`HostileMovingAttack`: Sternensturz,
Wyrmodem und andere), weil sie Schaden sind; Brachiale Gewalt (Primal Rend) und Zinnober-Zyklon (Crimson Cyclone) liegen
in der Abklinggruppe der GCDs (58; xivapi, 18.12.2026) und fallen unter *GCD-Leerlauf*; ausgenommen bleiben reine
Bewegung und Schutz (A960). Grund: Am 20.11.2026 kam Sternensturz in 2 von 11 Fenstern von Drachengeist (Life of the
Dragon), und die Zeile nannte ihn nicht, weil sie Sprünge ausnahm. Die Ursache stand erst im Mitschnitt: Der Sprung
wählte eine fernere Puppe, und die Grenze für Sprungangriffe lehnte ihn nach `CanUse` ab, ohne dass die Zeile einen
Grund sah („Abstand für Sprungangriffe“, *Welches Ziel ein Sprung nimmt*, A961). Sagt `CanUse` zu
und nimmt die Rotation die Aktion in diesem Bild trotzdem nicht, zählt die Zeile das eigens: „accepted, not taken“ mit
der Zahl der Bilder (A1452). „not asked“ heißt damit nur noch, dass die Rotation nie fragte, und eine Sperre hinter der
Zusage ist als solche zu sehen. Genommen ist eine Aktion, wenn sie in diesem Bild als nächste Aktion oder nächster GCD
steht; die Zusage an eine Vorausfrage (`ActionTracer.Suppressed`) zählt nicht. *Preis:* Ein Bild, in dem eine andere,
wichtigere Aktion nach der Zusage gewählt wurde, zählt mit; die Zahl sagt, wo zu suchen ist, nicht, dass dort ein Fehler
liegt.

- *Anlass:* In seiner Puppensitzung vom 15.11.2026 (Build 9036b6874) kam der erste Burst bei Tänzer, Maschinist und
  Rotmagier 44 bis 73 s nach Kampfbeginn, und die Spur nannte keinen Grund, weil sie nur Entscheidungen der Abwehr
  schrieb (A824, A867).
  - Die Ursache war der Jobwechsel (*Ursache des späten ersten Bursts an der Puppe*).
  - Beim Maschinisten lief nach der Eröffnung 30 s lang keine Ability, während die GCDs weiterliefen. Das Weben im
    Ganzen hielt nicht (88 Abilities in 77 GCDs über den Kampf), die offene Abwehrflagge ebenso wenig: Nach
    „single defence open, nothing chosen" läuft die Wahl weiter zu `AttackAbility`. Den Laufstabilisator sperrte die
    Gruppe des Vorjobs bis 47,5 s, die Überhitzung folgte ihm (A867, A868). Doppelschach hielt seine letzte Ladung
    zurück; die Messzeile zeigte das am 20.11.2026 als „Cooldown:ChargesKept“. Seither geht jede Ladung, sobald sie bereit
    ist (Konzept 01, „MCH“, „Doppelschach und Schachmatt gehen, sobald eine Ladung bereit ist“; A1336).
    Schachmatt kam bei 53,4 s, 3,5 s bevor seine Gruppe 16 nach dem Dunkelritter (Salzige Erde, 90 s) geendet hätte. Eine
    andere Sperre braucht es dafür nicht: Jeder Blazing Shot nimmt Doppelschach und Schachmatt 15 s Abklingzeit
    (Wirktext #36978, xivapi, 31.12.2026), und die Überhitzung begann nach dem Laufstabilisator bei rund 49 s
    [Schätzung: Der erste Blazing Shot gab die Gruppe frei; der Mitschnitt von damals liegt nicht mehr vor].
  - Beim Beschwörer hielt die Abwehr an der Puppe Sol-Bahamut über `RadiantAegisDueBeforeDemi` 40 s zurück. Seither
    verlangt „angegriffen“ einen Treffer eines Gegners in diesem Kampf, und allein an der Puppe bleibt jede Abwehr zu
    (A818).
- *Ursache des späten ersten Bursts an der Puppe (A867):* keine Rotation, sondern der Jobwechsel. Abklinggruppen sind
  Nummern, die verschiedene Jobs für verschiedene Aktionen nutzen, und die Gruppe läuft beim Wechsel weiter. In der
  Puppensitzung vom 15.11.2026 endete die Gruppe der Burst-Aktion jedes betroffenen Jobs zu der Zeit, zu der die Aktion
  kam, auf höchstens 1,5 s genau (Schattenschemen 67,8 s gegen 67,0 s, Laufstabilisator 48,5 gegen 47,5, Komplexe
  Choreographie 44,3 gegen 43,3, Präparation und Ermutigen 67,2 und 73,4 gegen 67,2 und 73,4, Hissatsu: Senei 56,2 gegen
  56,2, Sternenmuse 21,8 gegen 20,9); die zweite kam pünktlich. RSR liest dieselbe Gruppe des Spiels und hielt nichts
  zurück. Für Puppensitzungen nach einem Jobwechsel zählt der erste Burst erst, wenn die Gruppen des Vorjobs frei sind;
  die Messzeile nennt den Fall als `Cooldown:Recast`.
- *Abdrift über den Kampf (A868):* Wo eine Fähigkeit länger bereit stand, lag es an der Rotation selbst und war gewollt:
  Eröffnung (Bohrer, Justieren, Schlagfänge nur bis 11 s), Zurückhaltung für den Burst (Trance und Einfache
  Choreographie um die Komplexe, die letzte Ladung Schattenbringer bis zum Zwei-Minuten-Burst) oder Reichweite (Arret-Stoß,
  solange der Rotmagier 5,5 Yalm und weiter von der Puppe stand). Die Auswertung des Mitschnitts zählte je Abklinggruppe mit allen ihren Aktionen – nach Namen getrennt zählte die
  Einfache Choreographie ohne Finishing Move und erschien als Abdrift. Die Messzeile (unten) zählt dagegen je Aktion:
  Teilen zwei Aktionen eine Gruppe (Einfache Choreographie und Finishing Move, Gruppe 7), steht dieselbe bereite Zeit bei
  beiden, jede mit ihren Gründen – bei Finishing Move der fehlende Status, bei der Choreographie die Zurückhaltung der
  Rotation. Die Zeit gehört dann der Gruppe, nicht jeder Aktion.
- *Anforderung:* Ein verschobener Burst kostet den ganzen Kampf. Der Zwei-Minuten-Zyklus läuft danach neben den Buffs
  der Gruppe, und im ersten Fenster fehlen Burst und Trank. Ob die Rotation absichtlich wartet (Ladungen sammeln,
  Fenster abwarten) oder eine Prüfung sie sperrt, muss aus der Spur hervorgehen, ohne dass er etwas einschaltet.
- *Was zählt:* jede Aktion der laufenden Rotation, die der Job hat (Jobkategorie des Spielblatts, `IsInJob`), deren
  Jobkategorie weder fehlt noch „Alle Klassen“ ist (Zeilen 0 und 1) und die zum laufenden Modus gehört (`IsPvP`), mit
  einer eigenen Abklinggruppe neben dem GCD – Abilities ebenso
  wie GCDs mit eigenem Recast, etwa die Komplexe Choreographie. Die eigene Gruppe steht im Spielblatt in `CooldownGroup`; ein GCD mit eigenem Recast trägt die Gruppe des
  GCD (58) in `AdditionalCooldownGroup` (Bohrer 5/58, Komplexe Choreographie 20/58), und keine Aktion hat 58 in
  `CooldownGroup` und eine weitere Gruppe (xivapi v2, Suche über das ganze Aktionsblatt, 19.12.2026; Gegenprobe: dieselbe
  Suche mit 5/58 findet Bohrer, Bioblaster, Makrokosmos). Ohne den Filter auf Jobkategorie und Modus stand in jeder der 118 Zeilen
  seines Uploads vom 16.11.2026 abends dieselbe Gruppe – Teleport, Rückführung, Entziffern, Ausgraben und acht
  Fahrzeugaktionen (Kategorie „Alle Klassen“ oder keine) –, beim Weißmagier dazu PvP-Aktionen (Wunder der Natur,
  Diablose); die Burst-Aktionen gingen darin unter (A855). Die Spalte `IsPlayerAction` trennt nicht: Über alle 1491
  PvE-Aktionen aus `ActionId.resx` (xivapi, 17.11.2026) tragen 245 Job- und Rollenaktionen mit eigener Abklinggruppe sie
  falsch, darunter Sternenmuse, Sol-Bahamut, Phönix, Finishing Move und Umbral Draw – der Filter von A855 hätte gerade
  den Burst des Piktomanten und des Beschwörers ausgeblendet (A864). Die Jobspalte (`ClassJob`) trennt ebenso wenig:
  Rollenaktionen haben keine, und Beastskin des Beastmasters steht unter dem Abenteurer. Heilfähigkeiten bleiben: Steht
  ein Heil-oGCD bereit, während ein GCD heilt, kostet das einen Schadens-GCD. Ohne die Jobkategorie nannte die Zeile
  beim Weißmagier Rollenaktionen anderer Rollen als „not asked" (Interject, Peloton; Upload vom 15.11.2026 nachmittags,
  A828), denn die Rotation führt die Rollenaktionen aller Rollen. Ausgenommen sind Abwehr (`DefensiveValues`), reine
  Bewegung ohne Schaden und alles außerhalb des Kampfes oder ohne Gegner in Reichweite. Ausgenommen ist auch
  eine Aktion, die nur Auskunft gibt (`ActionTooltip.OnlyInvestigates`, A1523): Analysieren (Gauge) des Beastmasters nennt
  die Aussicht, einen Gegner zu fangen, und tut im Kampf nichts. Ein Feld des Aktionsblatts trennt es nicht, sein
  Wirktext schon: Er beginnt als einziger unter 3.406 Aktionen mit „Investigates“ (xivapi, Lesung vom Dezember 2026).
  *Verworfen:* jede Aktion ohne Potenz, Dauer und Statusangabe auszunehmen – das träfe auch Transpose, Continuation und
  Serpent's Tail.
- *Nur solange RSR spielt:* Spielt er selbst, ruht die Zählung (`DataCenter.IsActivated`). Ein Cooldown, den er
  liegen lässt, ist nicht der Rotation anzulasten, und die Zeile nennte ihn sonst als ihren.
- *Wann gezählt wird:* solange eine Ladung bereit ist und die Aktion nicht kommt. Eine Zeile entsteht nur, wenn die Zeit
  einen GCD übersteigt.
- *Gründe:* Jede Ablehnung über `ActionTracer.Reject` wird je Aktion gezählt (der Grund ist eine feste Zeichenkette).
  Fragt die Rotation die Aktion gar nicht, steht „not asked"; sagt `CanUse` zu und kommt sie nicht, „accepted, not taken“. Die Grundprüfung (`ActionBasicInfo.BasicCheck`) nennt die
  Teilprüfung, die abgelehnt hat, als `BasicCheck:<Teil>` – Stufe, Slot, MP, Nutzbarkeitsauskunft des Spiels, benötigter
  oder schon gegebener Status, Combo, Wirkzeit, Prüfung der Aktion, Prüfung der Rotation und die übrigen. Grund (A855):
  Im Upload vom 16.11.2026 abends stand für Geistesgegenwart je Kampf rund hundertmal „BasicCheck“, und welche
  Teilprüfung das war, blieb offen; die Puppensitzung, die den späten ersten Burst klären soll, hätte an derselben
  Stelle geendet. Ebenso nennt die Abklingprüfung (`ActionCooldownInfo.CooldownCheck`) ihren Teil als `Cooldown:<Teil>`:
  Animationssperre (`AnimationLock`, vorübergehend nach jeder Aktion), keine Ladung (`NoCharge`), zurückgehaltene
  Ladungen (`ChargesKept`: die Rotation fragt ohne `usedUp`, und die volle Ladung ist noch nicht in Sicht) und die
  Abklingzeit selbst (`Recast`, `GcdRecast`). Beim Beastmaster standen im selben Upload Kampfhörner und Dressur 40 bis
  90 s bereit, abgelehnt mit „Cooldown“ – ob Sperre oder zurückgehaltene Ladung, sagte die Zeile nicht. Die Teilnamen
  sind feste Zeichenketten, der Pfad legt nichts an.
- *Ort und Kosten:* `BurstWatch`, einmal je Frame im Kampf über die vorab gefilterte Liste der Rotation (einige Dutzend
  Aktionen, je ein Abklingvergleich). Je Ablehnung kommt ein Wörterbuchzugriff hinzu. Nichts wird je Frame angelegt;
  die Zeile entsteht einmal je Kampf.
- *Falsifikation:*
  - *Ausgeliefert, und nichts ändert sich – warum?* Weil es nur misst. Erst die nächste Puppensitzung zeigt die Gründe;
    das ist der Zweck, nicht ein Ersatz für eine Regel.
  - *Zu viele Zeilen:* eine Zeile je Kampf, die Aktionen darin nach gehaltener Zeit geordnet.
  - *Falsche Ruhe:* Eine Aktion, die nie bereit ist, erscheint nicht – richtig so, denn sie lässt nichts liegen.
- *Messweg:* Zeile „ready but unused over the fight: …" in `DefenseTrace.log`. Vorhersage `burst-held-traced` (A820):
  Nach jedem Kampf von mehr als einem GCD gibt es diese Zeile oder keine Aktion, die länger bereit stand.

## Bewegungsaktionen: Landepunkt, Bewegungstyp, Zielwahl

Welche Aktion eines Jobs bewegt und wo sie verdrahtet ist, steht in Konzept 05, „Bewegungsfähigkeiten“; hier steht, was jede
Bewegungsaktion darf.

**Sicherheit des Landepunkts (A313, A498, A934).** Mit „Check where movement actions land" (ab Werk an) fragt RSR vor
jeder Bewegungsaktion BossModReborn, ob sie in einer Gefahrenzone endet, und den Client und das Bodennetz von vnavmesh oder MappingTheRealm, ob am Landepunkt Boden liegt
(`ActionTargetInfo.CheckMovementSafety`; je Aktion abschaltbar mit
„Skip the check where this movement action lands (BossModReborn, vnavmesh or MappingTheRealm)", `SkipPositionSafetyCheck`).

BossModReborn prüft den Landepunkt, nicht den Weg (`ActionPredicate.IsDashSafe`, Werkzeugquelle, gelesen am Stand
100f4d5 vom 18.12.2026). Unsicher ist ein Sprung dort, wenn das Modul in dieser Phase jeden Sprung verbietet
(`ForbidDashes`, etwa in Teilen von UCOB und von Lone Swordmaster), wenn der Landepunkt außerhalb der Arena liegt, wenn
in einer Arena eigener Form die Wand zwischen Start und Landepunkt liegt – nur dort fragt es den Weg –, oder wenn der
Landepunkt in einer verbotenen Zone oder einem vorübergehenden Hindernis liegt, gleich wann diese Zone trifft. Im
Kampf: Ein Sprung durch eine Linie auf die sichere Seite geht, und steht der Spieler in einer Fläche, geht der Sprung
hinaus, wenn er außerhalb jeder Fläche landet; ein Sprung, der in einer Fläche endet, die erst in zehn Sekunden trifft,
bleibt aus wie einer in eine, die sofort trifft.

Den Landepunkt gibt RSR je Art der Bewegung vor:
- Sprung auf ein Ziel: der Rand seiner Trefferfläche auf der Linie zum Spieler, gefragt mit
  `Hints.IsDashSafe(Spieler, Rand)`, dazu der Boden dort nach dem Client; steht der Spieler schon dort (0 Yalm), nichts
  zu prüfen.
- fester Sprung entlang der Blickrichtung: gefragt mit `Hints.IsFixedDashSafe(Weite, rückwärts)`; BossModReborn rechnet
  den Landepunkt aus seiner Kopie von Position und Blickrichtung, RSR denselben Punkt für die Bodenprüfung. Die Weite
  stammt aus dem Wirktext (`ActionSetting.BackstepDistance`) – Hell's Ingress und Smudge („Quickly dash 15 yalms
  forward"), Aetherial Shift (ebenso), En Avant („Quickly dash 10 yalms forward"), Hell's Egress („… 15 yalms
  backwards"), Elusive Jump („Executes a jump to a location 15 yalms behind you"). Die PvP-Sprünge tragen ihre Weite
  ebenso (Konzept 25, „PvP: Bewegung“). Ohne bekannte Weite kein Landepunkt: mit BossModReborn abgelehnt, ohne es
  erlaubt. Da die Prüfung im Kampf läuft (A498), ginge ein fester Sprung ohne Weite neben BossModReborn nie; deshalb
  trägt jeder feste Sprung der Basisrotationen seine Weite.
- Rücksprung vom Ziel (Displacement 15, Hissatsu: Yaten 10, Repelling Shot 10 Yalm, Wirktexte): weg vom Ziel um diese
  Weite, gefragt mit `Hints.IsDashSafe(Spieler, Landepunkt)`, dazu die Bodenprüfung. Nicht `IsFixedDashSafe`: Der
  Rücksprung führt weg vom Ziel, nicht entgegen der Blickrichtung, und bei abgeschaltetem „Auto face“ fallen beide
  Punkte auseinander. Repelling Shot („Jump 10 yalms away from current target") ist ein solcher Rücksprung (A313): Als
  fester Rückwärtssprung zielte es auf den Spieler selbst, was die Aktion nicht annimmt.
- Bewegung zu einem platzierten Objekt (Regress zu Hell's Gate, Between the Lines zu Ley Lines, Retrograde in PvP zum
  Pole Star): dessen Ort, gefragt mit `Hints.IsDashSafe`, dazu die Frage an den Client nach dem Boden (O5). Der Ort trug den
  Spieler beim Setzen, aber bis zur Rückkehr vergehen bis zu 10 s (Hell's Gate) oder 20 s (Ley Lines), und eine Plattform kann
  inzwischen weggebrochen sein. Das Netz wird dort nicht gefragt: Es kennt nur den Boden vor dem Kampf.
- Bewegung an einen Ort am Boden: der Ort, den die Zielwahl gesetzt hat („Bewegung zu einem Ort am Boden“), gefragt mit
  `Hints.IsDashSafe`, dazu die Bodenprüfung.

**Ohne BossModReborn fragt RSR die laufenden Wirken selbst** (A1757; Ebene alle, für jede Art der Bewegung). Trifft die Form eines gegnerischen
Wirkens nach dem Spielblatt den Landepunkt und den Standort nicht, bleibt die Bewegung aus, bis es gelandet ist (`DataCenter.CastCoversOnly`; dieselbe
Formprüfung, mit der RSR fragt, wen ein Wirken trifft: Konzept 13, „Wen die Form erreicht, aus den Spieldaten“).
- *Im Zweifel bleibt er stehen:* Am Landepunkt zählt die eigene Trefferfläche mit, am Standort nicht. Wer knapp außerhalb steht, gilt also nicht als
  schon getroffen.
- *Steht er selbst in der Fläche*, hält RSR nichts: Er muss ohnehin hinaus, und der Sprung kann der Weg sein. Ein Raidwide trifft beide Orte und sperrt deshalb keinen Sprung.
- *Sprung zu dem Mitglied, auf das gewirkt wird:* zählt nicht. Ob es eine Sammelfläche ist, in die er gehört, oder eine, die jeder für sich nimmt, sagt das Blatt
  nicht; der Befehl nennt dieses Mitglied, und er gilt.
- *Preis:* Der Sprung wartet höchstens eine Wirkzeit. Ein Kegel, dessen Winkel das Blatt nicht nennt, zählt als voller Kreis und hält auch einen Sprung neben ihn.
  Flächen ohne Wirkleiste sieht ohne BossModReborn niemand.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt; ohne BossModReborn galt jeder Landepunkt als sicher, auch mitten in einem Wirken. (2) *Option falsch:* wenn das
  Halten mehr kostet als der Treffer. Ein Sprungangriff verliert höchstens eine Wirkzeit, seine Ladung bleibt; der Treffer kostet Heilung oder das Leben. (3) *Ausgeliefert, und
  nichts ändert sich:* mit BossModReborn immer; es baut auch ohne Modul Zonen aus den Wirken.

*Grenze:* BossModReborn wertet jede Zone am Landepunkt gleich, auch eine, die erst nach der Zone am Standort
trifft. Steht der Spieler in einer Fläche und liegt der Landepunkt in einer zweiten, die später trifft, bleibt der
Sprung aus, der ihn vor dem früheren Treffer rettete; er kann gehen. Warum das so bleibt, sagt Option (C).

*Optionen, Abwägung im Kampf und Falsifikation (Landepunkt oder Weg):*
- (0) Nullvariante, keine Prüfung: Jeder Sprung geht, auch in eine angekündigte Fläche oder über eine Kante (Fall A498:
  Hell's Ingress lief auf „Move Forward“ in eine Fläche). Stärke: Kein Sprung fällt aus. Schwäche: Ein Sprung, den RSR
  drückt, trägt ihn in einen Treffer, den er ohne RSR nicht nähme. Verworfen nach „Sicherheit vor Schaden“.
- (A) Landepunkt, wie BossModReborn ihn prüft und wie er heute gilt: Der Sprung geht, wenn sein Endpunkt außerhalb jeder
  Fläche liegt. Stärke: Ein Sprung durch eine Linie auf die sichere Seite geht – im Kampf der Weg aus einer Fläche
  heraus. Schwäche: Liegt der Endpunkt in einer zweiten Fläche, die später trifft als die am Standort, bleibt auch der
  Sprung aus, der vor dem früheren Treffer rettet. Bedrohung: Trifft eine Fläche, die den Weg schneidet, während des
  Sprungs, trifft sie ihn unterwegs [Schätzung: Ob der Server den Spieler während des Flugs an einem Zwischenpunkt
  trifft, ist unbelegt].
- (B) Weg: Der Sprung geht, wenn keine Fläche den Weg schneidet. Stärke: kein Treffer unterwegs. Schwäche: Steht er
  selbst in einer Fläche, beginnt jeder Weg darin, und gerade der Sprung, mit dem er sie auf Befehl verlassen will,
  bleibt aus; der Treffer kommt dann sicher. BossModReborn bietet diese Frage nicht an; RSR müsste die Flächen selbst
  gegen den Weg schneiden.
- (C) Konstruktion: Landepunkt; steht er in einer Fläche, geht der Sprung, wenn der Landepunkt außerhalb jeder Fläche
  liegt oder in einer, die später trifft als die am Standort. Sie bringt den Nutzen von A, die Flucht aus der Fläche,
  auch in die später treffende Fläche, und sperrt den Sprung in einen früheren Treffer; der Preis von B, der Treffer
  unterwegs, bleibt nur, falls der Server unterwegs trifft. Bedrohung: BossModReborn antwortet nur mit Ja oder Nein. Ein
  Nein kann auch der Rand der Arena, die Wand dazwischen oder ein Sprungverbot des Moduls sein, und die Schnittstelle nennt nur Mitte und Radius
  der Arena, nicht ihre Form (e5bdd0b6d, 18.12.2026). RSRs eigener Flächentest erklärt ein Nein, widerlegt aber keinen der anderen
  Gründe: Setzt er sich darüber hinweg, trägt der Sprung den Spieler im schlimmsten Fall in eine Todeswand.
- *Abwägung:* (A) überwiegt. (C) tauscht einen Treffer, dem er auch zu Fuß ausweicht, gegen einen möglichen Tod an der
  Wand. In zwölf Spuren (05. bis 22.12.2026) lehnte die Prüfung ein einziges Mal eine Aktion ab, die nur
  bewegt; alle anderen Ablehnungen galten Ansturmaktionen auf einen Gegner.
- *Falsifikation:* (1) Kein Defekt? Widerlegt am Fall A498. (2) Option falsch? (A) wäre falsch, wenn der Server
  unterwegs trifft; dann gälte für eine Fläche, die während des Flugs trifft, der Weg. Prüft: im ACT-Mitschnitt ein
  Flächentreffer (Zeile 21/22) auf den Spieler innerhalb der Animationssperre eines Sprungs, an einer Stelle zwischen
  Start und Landepunkt. (3) Ausgeliefert, und nichts ändert sich? Wenn BossModReborn kein Modul hat und keine Fläche
  kennt – dann prüft nur der Boden („Arenagrenzen ohne BossMod-Modul“) – oder wenn er den Schalter abschaltet.
- *Messweg:* die Spurzeile „movement check: … held - …“ je Ablehnung; im Mitschnitt ein Flächentreffer nach einem
  Sprung, den RSR drückte (Zeile 21 des Sprungs, dann Zeile 21/22 der Fläche auf ihn).

*Endpunkt für feste Sprünge:* BossModReborns `Hints.IsFixedDashSafe` nimmt Weite und Richtung aus der Blickrichtung,
nicht zwei Punkte; RSR abonniert ihn mit dieser Signatur (`BossModUpdater`, `(float, bool)`). Grund: Mit zwei Punkten
abonniert (`(Vector3, Vector3)`, Upstream `33e6acb1f`, 07.05.2026) schlug jeder Aufruf fehl, der sichere Wrapper
lieferte „unsicher", und solange BossModReborn lief, ging kein fester Sprung und kein Rücksprung.

Ein fester Sprung hat kein Ziel (Reichweite und Wirkradius 0 in den Blättern). Für solche Aktionen gibt die Zielwahl
sofort den Spieler zurück (`FindTarget`), und die Prüfung sitzt deshalb in diesem Pfad selbst. Grund (Fall A498): Stand
sie nur hinter ihm, wurde kein fester Sprung im Kampf geprüft; Hell's Ingress lief auf „Move Forward" in eine
angekündigte Fläche, während das Aktionsfenster „Fail" zeigte. Im Kampf: Auf einen Bewegungsbefehl bleibt der feste
Sprung aus, solange die Prüfung ihn ablehnt. Der Befehl gilt weiter, solange seine Dauer läuft
(„Special state duration", ab Werk 3 s); vergeht die Fläche oder dreht sich der Spieler in der Zeit, geht der Sprung,
sonst gar nicht.

**Arenagrenzen ohne BossMod-Modul** (sein Auftrag vom 19.11.2026: „wie erkennt man aber diese umrandungen bei inhalten
ohne bmr? über das gelände? über vnavmesh? konzept im vollen kritischen loop mit antithese und research“; A934).

*Sachstand.* Es gilt die Prüfung aus „Sicherheit des Landepunkts“ (gespeichert als `BmrSafetyCheckAuto`). BossModReborn
antwortet aus der Arena seines Moduls; ohne Modul gilt seine Vorgabe, ein Quadrat von 30 Yalm Halbbreite um den Spieler
(`AIHints.DefaultBounds`, 8d5ff8e21), und ohne BossModReborn gibt es keine Arena: Dort fragt RSR nur die laufenden Wirken („Ohne
BossModReborn fragt RSR die laufenden Wirken selbst“). Den Abgrund und das Loch im Boden kennt die Bodenprüfung, mit und ohne Modul
(`DataCenter.FloorAt`), aus zwei Quellen. Zuerst der Client (O5): ein Strahl nach unten und die Frage, ob das getroffene
Bodenstück abgeschaltet ist („Was das Spiel hier ablehnt“, *Fehlender Boden*). Danach das Bodennetz: von vnavmesh oder,
wo es nicht läuft oder für den Ort kein Netz hat, von MappingTheRealm. Sagt eine der
beiden, dass Boden fehlt, gilt der Landepunkt als unsicher; antwortet keine, als sicher. Im Kampf: Ohne Modul springt Elusive Jump, Hell's Egress,
Displacement, Repelling Shot oder Hissatsu: Yaten rückwärts, En Avant, Smudge oder Aetherial Shift vorwärts nicht über
eine Kante, unter der eine der beiden keinen Boden kennt; eine Todeswand ohne Modul kennt keine der beiden Prüfungen (O3; TODO,
„Todeswand ohne BossMod-Modul lernen“). Rückstöße betrifft das nicht: Arm's Length und Surecast gehen auf jeden
gelisteten Rückstoß, der den Spieler erreicht (Konzept 13,
„Ein gelisteter Rückstoß zählt nur, wenn er den Spieler erreicht“, A701).

*Grundlagen (Quellen, 19.11.2026).*
- *Wie das Spiel den Rand führt:* drei Arten. Ein Abgrund, wo der Boden endet; eine unsichtbare Wand, die nur hält; eine
  Todeswand am Rand, die beim Pull entsteht. Die Todeswand ist ein Objekt in der Mitte (BossModReborn 8d5ff8e21 führt es
  als „Deathwall“, 43 Dateien) und trifft mit einer namenlosen Ringaktion ohne Wirkzeit; ihr Blatt nennt den Ring als
  Form (`CastType` 10) und den äußeren Radius (`EffectRange` 30 oder 60), nicht den inneren, also nicht den Rand (Action
  24246, 24711, 41400, 49557 u. a., xivapi). Ihr Name steht nur in BossModReborns Listen, nicht im Spielblatt.
- *vnavmesh* (awgil/ffxiv_navmesh 38d2a24, 06.11.2026) baut sein Netz aus der Kollision der Zone: Löcher in Arenen
  (Materialbit 0x2000000) und unsichtbare Zonenwände sind nicht begehbar. Über IPC fragt man `Nav.IsReady` und
  `Query.Mesh.IsPointOnMesh(Punkt, halbe Höhe, auch Unerreichbares)`: ob unter einem Punkt Netz liegt. Eine Todeswand
  kennt es nicht – sie ist keine Kollision; keine Stelle im Quelltext nennt sie.
- *MappingTheRealm löst vnavmesh ab.* vnavmesh 1.2.3.16 (awgil/ffxiv_navmesh 3db649f43, 30.12.2026) bietet beim Laden seinen
  Nachfolger an und erklärt sich für ersetzt; MappingTheRealm (PunishXIV/MappingTheRealm ef0706ecf, 31.12.2026, Version
  2.0.0.7) bittet, vnavmesh abzuschalten. Danach ist „vnavmesh“ nicht mehr geladen. MappingTheRealm meldet dann dessen alte
  Schnittstelle an, aber ohne `Query.Mesh.IsPointOnMesh` (`LegacyNavigationIpc.Bind`): Wer nur diese Abfrage kennt, fragt nach
  dem Wechsel kein Netz mehr. Seine eigene Abfrage ist `MappingTheRealm.GetFloor(Punkt, auch Unerreichbares, Weite)`:
  der höchste Boden, der nicht über dem Punkt liegt, bevorzugt genau senkrecht darunter, sonst ein Randpunkt innerhalb der
  Weite; keine Antwort, wo innerhalb der Weite kein Netz liegt oder sich die Kollision seit dem Bau geändert hat.
  `GetNearestPointOnMesh` taugt nicht: Es sucht den räumlich nächsten Punkt, am Hang also seitlich versetzt. Boden mit dem
  Lochmerkmal 0x2000000 führt auch dieses Netz nicht (`MaterialRules`).
- *BossModReborn* führt jede Arena von Hand je Modul (`ArenaBounds`), die Todeswand meist als Änderung der Arena beim
  Pull; ohne Modul hat es keine.
- *Seine Mitschnitte* (20 Dateien, 10. bis 19.11.2026): keine der 20 Todeswand-Aktionen, die BossModReborn kennt, traf ihn
  oder ein Mitglied; kein Tod durch Sturz. Gemessen, wie oft die Lage eintrat: nie – sie zählt über alle Inhalte, nicht
  über seine Abende (CLAUDE.md, „Maßstab“).

*Optionen.*
- *O0 Nullvariante:* unverändert. Ohne Schalter und ohne Modul springt RSR blind.
- *O1 Schalter ab Werk an:* die bestehende Prüfung läuft immer; mit Modul kennt sie Rand und Flächen.
- *O2 Boden über vnavmesh:* unter dem Landepunkt muss Netz liegen; zuvor die Gegenprobe, dass unter dem Spieler selbst
  Netz liegt – sonst beschreibt das Netz diese Arena nicht (eine Plattform, die erst im Kampf erscheint), und die Frage
  bleibt offen (Lücke am Rand: siehe Abwägung, O2).
- *O6 Dasselbe über MappingTheRealm:* zuerst `GetFloor` mit Weite 0 – liegt der Boden senkrecht unter dem Landepunkt und nicht
  tiefer, als der Sprung weit ist, ist er da (ein begehbarer Hang bis 45° fällt auf die Länge des Sprungs höchstens um diese Länge
  [Schätzung: steiler ist nichts begehbar]; *Preis:* Eine tiefere Ebene innerhalb dieser Tiefe gilt als Boden, der Spieler fällt
  dann auf sie und muss zurück – unter den Arenen seiner Mitschnitte kam das nicht vor). Kommt nichts, dieselbe Frage mit einer Weite bis zum Spieler, unter dem Netz
  liegt: Findet sie Boden anderswo, fehlt er am Landepunkt; findet sie nichts, hat sich dort die Kollision geändert, und
  das Netz schweigt.
- *O7 vnavmesh allein weiter fragen* (Nullvariante zum Wechsel) oder *die alte Schnittstelle über die Brücke:* `NearestPoint`
  und `PointOnFloor` gibt es dort, `IsPointOnMesh` nicht.
- *O3 Todeswand lernen:* trifft eine namenlose Ringaktion ohne Wirkzeit und ohne Omen ein Mitglied, liegt der Rand
  innerhalb seines Abstands zur Quelle; Mitglieder, die sie nicht traf, liegen innen. Je Gebiet gelernt.
- *O4 Ohne Modul in einem Bosskampf kein fester Sprung.*
- *O5 Boden über den Client:* ein Strahl vom Landepunkt nach unten, so tief, wie der Sprung weit ist, und
  `Service.IsFloorDisabled` für das getroffene Stück; zuvor dieselbe Frage am eigenen Standort (`GroundReadable`).

*Abwägung im Kampf.*
- *O1:* Stärke: Jeder Sprung eines Moduls geht nicht mehr in eine angekündigte Fläche oder über den Rand. Schwäche: Ein
  Sprung, den eine Fläche sperrt, bleibt aus (eine Fläche, die den Weg nur kreuzt, sperrt ihn nicht; „Sicherheit des Landepunkts“)
  – der Nahkämpfer erreicht das Ziel einen Moment später, ein Rücksprung mit Proc (Elusive Jump, Hell's Egress) fällt,
  solange die Fläche liegt. Seine Regel „Sicherheit vor Schaden“ und das Text-Code-Gebot (dieser Abschnitt sagt
  „vor jeder Bewegungsaktion“) sprechen für an.
- *O2:* Stärke: ein Abgrund oder ein Loch im Boden ohne Modul und mit Modul, dessen Arena das Loch nicht kennt. Schwäche:
  braucht vnavmesh mit geladenem Netz für das Gebiet; ohne es prüft nur BossModReborn. Netz endet einen halben Yalm vor der Kante
  (Agentenradius): ein Sprung bis knapp an die Kante bleibt aus – der Preis ist ein Sprung, nicht ein Leben. Daraus
  folgt aber auch: Steht der Spieler selbst im letzten halben Yalm vor einer Kante, liegt unter ihm kein Netz, die
  Gegenprobe schlägt fehl, und jeder Landepunkt gilt als unbekannt und damit sicher – gerade in der Stellung, in der
  ein Rücksprung über die Kante am wahrscheinlichsten ist (unbelegt, ob `IsPointOnMesh` waagerecht eine Toleranz hat).
  In dieser Stellung antwortet O5, dessen Boden bis an die Kante reicht.
- *O6:* Stärke: Das Loch mit Kollision, das der Strahl des Clients für Boden hält, bleibt nach dem Wechsel bekannt. Ändert
  sich die Arena im Kampf, schweigt dieses Netz für das geänderte Feld, statt wie das von vnavmesh ein starres Loch zu
  melden; dann entscheidet der Client, der den Boden dieses Augenblicks kennt. Schwäche: Wo man fliegen kann, nennt
  `GetFloor` nur Boden, auf dem ein Reittier landen darf; ein Sprung auf anderen Boden bleibt dort aus – der Preis ist ein Sprung in
  der offenen Welt, in Instanzen fliegt niemand. Bedrohung: Die Schnittstelle ist jung; fällt die Abfrage weg oder ändert
  sich, schlägt die Gegenprobe am eigenen Standort fehl, und es gilt der Client.
- *O7:* Ohne O6 bliebe nach dem Wechsel der Client allein: Abgründe und weggebrochener Boden wären weiter bekannt, das Loch
  mit Kollision nicht. Eine Stärke hat es nicht. Die Brücke bietet dieselbe Frage nur, solange vnavmesh fehlt
  und der Spieler sie nicht abschaltet (`/mtr vnavipc off`); die eigene Schnittstelle gilt immer.
- *O3:* Stärke: kennt die Todeswand nach dem ersten Treffer. Schwäche: der erste Treffer, und in seinen Mitschnitten
  trat die Lage nie ein; ein Ring ohne Wirkzeit ist auch manche gewöhnliche Mechanik (Bedrohung: falsch gelernter Rand
  sperrt Sprünge in der Mitte). Ohne einen beobachteten Fall fehlt die Anforderung, an der sich die Regel messen ließe.
- *O4:* Jeder Sprung fiele auch auf sicherem Boden weg, ohne dass dort ein Rand bekannt ist.
- *O5:* Stärke: braucht weder vnavmesh noch ein Modul, gilt bis an die Kante und kennt Boden, der erst im Kampf wegbricht oder
  zurückkommt; das Netz von vnavmesh entsteht beim Gebietswechsel und führt solche Stücke starr als Loch. Schwäche: Boden,
  den der Strahl nicht trifft, während er den unter dem Spieler trifft, sperrt einen Sprung; Preis ist der Sprung, nicht
  ein Leben. Chance: Auch ein Sprung auf ein Ziel lässt sich so prüfen, wo das Netz unter einem Boss auf einem Podest
  fehlen kann und deshalb nicht gefragt wird. Bedrohung: Ein Patch verschiebt die Funktion; dann bleibt nur die Frage nach dem
  Strahl, und ein weggebrochenes Stück gilt wieder als Boden.

*Antithesen.* (1) *Kein Defekt:* Er springt selten, BossModReborn hat für fast jeden Inhalt seines Profils ein Modul –
widerlegt für die Lage mit abgeschalteter Prüfung: Dann fragt RSR auch mit Modul nicht; deshalb steht sie ab Werk an.
(2) *O2 falsch:* Das Netz kennt keine Plattformen, die eine Phase bringt – abgefangen durch die Gegenprobe am eigenen
Standort. (3) *Ausgeliefert, und nichts ändert sich:* Ohne Netz-Plugin oder ohne Netz für das Gebiet antworten O2 und O6
nicht; dann gelten O1 und O5, die beide Plugins nicht brauchen. So ist es auch, solange das Netz einer Instanz noch gebaut
wird. Er hatte am 27.12.2026 beide Plugins entfernt; für ihn trägt in diesem Stand allein der Client. Eine Todeswand ohne Modul bleibt unbekannt (O3; TODO, „Todeswand ohne BossMod-Modul lernen“).

*Entscheidung.* O1, O2, O5 und O6 zusammen (O7 verworfen), O3 als offene Arbeit mit Auflösungsbedingung: der erste beobachtete Treffer einer
Todeswand ohne Modul. Umgesetzt wie unter *Sachstand* beschrieben. Geprüft werden auf Boden der feste Sprung, der
Rücksprung vom Ziel, der Ort am Boden und der Sprung auf ein Ziel, dieser am Rand der Trefferfläche und nur nach O5: Ein
Gegner kann neben der Plattform stehen oder über einer Lücke schweben. *Im Kampf:* Sternensturz oder ein anderer
Sprung auf einen Boss, dessen Trefferfläche über weggebrochenem Boden endet, bleibt aus,
bis der Boss über Boden steht.

*Am Effekt, an Textur oder Mesh erkennen?* (sein Hinweis und Vorschlag vom 20.11.2026: „meist enteht in der
anfangsphase dort ein vfx, um den rand optisch anzuzeigen oder die texturbeschaffenheit oder meshes sind ort anders
(stecheln, zacken …). kann man das erkennen?“; sein Hinweis desselben Tages: „manche arenen sind eckig, andere rund,
einige haben sonderformen“; A935.)
- *Was der Client führt* (FFXIVClientStructs 80cb4a7b, 10.11.2026): Das Layout der Zone hält seine Teile getrennt nach
  Art, darunter Effekte (`VfxLayoutInstance`: Lage, Drehung, Größe, Prüfsumme des Pfads), Gruppen mit Zeitleiste
  (`SharedGroupLayoutInstance`: Lage, laufende Zeitleiste), Modelle (`BgPart`) und Kollision. Ein Rand, der beim Pull
  erscheint, ist im Client ein Effekt oder eine Gruppe, die ein Kartenereignis einschaltet (ACT-Zeile 257).
- *Was das sagt:* *dass* und *wo* etwas erscheint – der Mittelpunkt aus der Lage –, nicht, *wie weit* es reicht und
  welche Form es hat. Die Ausdehnung steckt in der Effektdatei (Emitter, Partikel), und die sichtbare Linie ist nicht
  zwingend die Linie, an der der Server trifft. Seine Formen – eckig, rund, Sonderform – lassen sich aus Lage und Größe
  nicht ablesen.
- *Beleg aus dem Vorbild:* BossModReborn (8d5ff8e21) liest dasselbe Ereignis (`OnMapEffect`/`OnEventEnvControl`, 237
  Module, gezählt am 20.11.2026) und trägt die Form danach von Hand ein – `new ArenaBoundsSquare(20f)` in D062Amalgam;
  kein Modul leitet sie aus dem Effekt ab.
- *In seinen Mitschnitten* (die 20 vom 10. bis 19.11.2026, gezählt am 20.11.2026): Kartenereignisse in fast jedem
  Inhalt, hundertfach (Second Board 1278, M4 400, Pilgrim's Traverse 91–100 288) – auch Licht, Plattformen, Türen;
  allein ist das Ereignis kein Rand.
- *Textur und Mesh (Stacheln, Zacken):* Das sind Modelle mit Material zum Zeichnen. Die Materialbits der Kollision, die
  vnavmesh auswertet, heißen Durchflug, nicht landbar, nicht begehbar, Angelplatz – kein Schaden [Schätzung: Das Spiel
  führt Schaden am Rand nur am Server; belegt ist, dass weder vnavmesh noch BossModReborn ein solches Bit lesen]. Haben sie Kollision, stehen sie in vnavmeshs Netz und gelten als
  nicht begehbar; dann deckt sie die Bodenprüfung (*Sachstand*).
- *Was die Grenze wirklich verrät:* der Treffer. Eine Todeswand trifft mit einer Ringaktion ohne Wirkzeit und ohne
  Namen im Spielblatt; ihr Ursprung ist die Mitte. In seinen Mitschnitten trafen 452 verschiedene ungewirkte
  Gegneraktionen Spieler, darunter 4 Ringe, alle mit Namen (Bastion of Twilight, Bog Bequest, Rapid Rotary, Growing
  Circles of Ablution) – keine Todeswand. Kein benannter Ring war also eine Wand, und ein namenloser kam nicht vor; dass der
  fehlende Name beide trennt, ist Annahme und wird an der Zeile „arena edge“ geprüft.
- *Daraus O3 in einer Form, die jede Form trägt:* je Gebiet die Trefferpunkte einer namenlosen Ringaktion ohne Wirkzeit,
  um ihren Ursprung nach Richtung geordnet (Winkelsektoren); ein Landepunkt im selben Sektor mindestens so weit draußen
  gilt als unsicher. Eckig, rund und Sonderform ergeben je Sektor ihren eigenen Abstand.
- *Entscheidung:* Kein Erkennen am Effekt oder an der Textur – beides sagt nicht, wo die Grenze liegt. Als ersten
  billigen Kontakt zur Laufzeit schreibt RSR jeden solchen Treffer einmal je Aktion und Gebiet in die Spur
  („arena edge: …“, `ArenaEdgeWatch`); die Lernregel nach Sektoren folgt, wenn die Zeile im Spiel erscheint und ihre
  Annahmen trägt (Ursprung in der Mitte, kein Name). Antithesen: (1) *kein Defekt* – richtig für Inhalte mit Modul,
  nicht für neue Inhalte in den Tagen nach einem Patch, bevor BossMod Module hat; (2) *Option falsch* – eine namenlose
  Ringaktion, die kein Rand ist, lernte einen falschen Rand; die Spur zeigt das, bevor eine Regel danach handelt; (3)
  *ausgeliefert, und nichts ändert sich* – trifft der Rand niemanden, entsteht keine Zeile; das ist der erwünschte Fall.

| Anforderung | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|
| Kein Sprung von RSR über einen Abgrund | Landepunkt ohne Boden nach dem Client oder ohne Netz → abgelehnt | `ActionTargetInfo.MovementSafety`, `DataCenter.FloorAt` | Client vom 19.12.2026, vnavmesh `IsPointOnMesh`, MappingTheRealm `GetFloor` | Spurzeile „movement check: … held - …“ mit dem Grund „lands where there is no floor“ |
| Jede Ablehnung lesbar, ohne Flut | je Aktion und Grund eine Zeile je Gebiet, auch wenn mehrere Sprünge im selben Frame abgelehnt werden | `ActionTargetInfo.TraceRefusal` | – | Spurzeile „movement check: … held - …“ |
| Kein falscher Abbruch auf unbekanntem Boden | eigener Standort ohne Boden oder nicht auf dem Netz → diese Quelle schweigt | `DataCenter.FloorAt` | Gegenprobe | keine Ablehnung aus diesem Grund, wo er steht |
| Prüfung ab Werk | Schalter an | `Configs.CombatAndTarget` | seine Regel „Sicherheit vor Schaden“ | Einstellungsfenster |

**Welche Aktion bewegt, sagen die Blätter** (`Action.AffectsPosition`). `check_movement_types.py` hält jede Aktion des
PvE und des PvP mit diesem Merkmal gegen einen Bewegungstyp in ihrer Basisrotation: jede Jobaktion, der Blaumagier
eingeschlossen, und jede Inhaltsaktion, die eine Rotation wirkt (Phantomjobs in Kreszentia, Bozja, Quest-Gefechte); eine
ohne Typ fällt in der CI. Upstream setzte den Typ in 7.5.7.14 für Dragonfire Dive, Stardiver und Forked Raiju, die ihn
im Fork schon trugen (A174); En Avant, Smudge, Aetherial Shift und Elusive Jump hatten keinen und gingen auf den
Bewegungsbefehl ungeprüft.

Den Blaumagier und die Inhaltsaktionen erfasst die Prüfung, weil beide zu seinem Profil gehören (A519). Ohne sie blieben
ungeprüft (Fall A519):
- *Gewissenstritt (J Kick) und Rasender Sturz (Flying Frenzy)*, Blaumagier, „Delivers a jumping physical attack to
  target". Die Rotation wirkt Gewissenstritt im Mondflöten-Fenster und Rasenden Sturz als Flächenfüller, aus jedem
  Abstand in Reichweite (25 und 20 Yalm), ohne Prüfung des Landepunkts.
- *Treten (Phantom Kick)*, Phantom-Mönch, „Leap towards your target". Ab Werk aus. Eingeschaltet galt nur die eigene
  Grenze der Phantom-Rotation (ab Werk 5 Yalm), nicht „Only use damaging gap closers within this distance".
- *Kreszenter Schritt (Occult Featherfoot)*, Phantom-Jäger, „Quickly dash 15 yalms forward". Lief auf „Move
  Forward" in eine angekündigte Fläche wie En Avant im Fall A498.

Es gilt:
- Die drei Sprünge auf das Ziel sind `HostileMovingAttack` und tragen die Grenze „Only use damaging gap closers within
  this distance" (`GapCloserAllowed` in der Basisrotation, wie Intervene und die Ansturme des Beastmasters, A358). Die
  Grenze der Phantom-Rotation bleibt als zweite Obergrenze.
- Kreszenter Schritt ist ein fester Sprung mit 15 Yalm aus dem Wirktext.
- Im Kampf: Gewissenstritt und Rasender Sturz gehen erst, wenn der Blaumagier nah genug am Ziel steht (ab Werk bis
  einschließlich 3 Yalm), auf einen Bewegungsbefehl, im Countdown oder wenn er sie selbst drückt; sonst bleiben sie
  bereit, und im Mondflöten-Fenster fehlt dann Gewissenstritt. Warum RSR Quasar nicht an seiner Stelle nutzt, steht in
  Konzept 01, „BLU“. Die Prüfung des Landepunkts läuft mit „Check where movement actions land" („Sicherheit des Landepunkts“);
  die Abstandsgrenze gilt immer.

Ausnahmen, je mit Grund im Skript:
- Rescue: bewegt das Gruppenmitglied, nicht den Spieler.
- Steadfast Stance (Phantom-Tänzer): RSR wirkt es nur auf den Spieler. Den Ansturm gibt es nur auf ein Gruppenmitglied.
- Night Stallion (Quest-Gefecht): Die Weite des Rutschens nennt kein Text, und ohne Weite lehnte die Prüfung neben
  BossModReborn ab.
- Lost Seraph Strike: Bozja liegt außerhalb seines Profils und kommt in keinem seiner Mitschnitte vom 25.10. bis
  03.11.2026 vor. Erfasst, nicht bearbeitet.

**Bewegung zu einem Ort am Boden** (`SpecialActionType.GroundTargetMove`, A520): Böse Ahnung (Loom, Blaumagier),
Shukuchi (Ninja) und Cloud Skim (Beastmaster, alle fünf Fassungen) bewegen den Spieler zu einem Ort, den die Aktion setzt
(„Move quickly to the specified location", „… in the selected direction").
- *Fall A520, ohne Bewegungstyp und ohne Bewegungszielwahl:* Böse Ahnung galt als Bodenheilung (`IsFriendly`) und landete
  auf „Move Forward" an einem gespeicherten Punkt, an der Arenamitte, unter dem Boss oder bei einem Gruppenmitglied.
  Shukuchi, das die Ninja-Basisschicht auf „Move Forward" wirkt (`MoveForwardAbility`), lief in die Platzierung der
  Flächenangriffe, also auf Gegner. Beide ohne Prüfung des Landepunkts.
- *Gebaut:* Die Zielwahl für Bewegung (`TargetType.Move`, `FindTargetAreaMove`) setzt den Ort. Mit „Move as far as
  possible with ground-targeted movement actions" (ab Werk aus) liegt er in voller Reichweite in Blickrichtung oder zur
  Bildschirmmitte („Aim movement actions at the screen center"). Sonst liegt er beim entferntesten Mitspieler oder Gegner
  im Kegel vor ihm („Movement target angle"), in Reichweite der Aktion, dessen Platz die Prüfung des Landepunkts besteht
  (A1447). Ein Gegner, der noch nicht kämpft, zählt nur, wenn der Spieler ihn selbst angewählt hat. Bleibt kein Kandidat,
  liegt der Ort in voller Reichweite in Blickrichtung wie mit der Option. Der Ort selbst wird geprüft (`MovementSafety`, wie beim Objekt-Sprung). Drückt er die Aktion selbst, fängt RSR sie nicht ab
  (`ActionQueueManager`): Den Ort, den er setzt, ersetzte sonst die Zielwahl.
- *Ein Sprung im GCD-Platz muss sich lohnen (A1715):* Ein Sprung, der trifft, ist auf jedem Weg seinen GCD wert; eine Mindestweite gilt nur für Sprünge ohne Schaden. Böse Ahnung macht keinen Schaden und hält den Spieler für 1 s Wirkzeit fest. Auf den Befehl geht sie
  nur, wenn ihr Ort weiter liegt, als er in dieser Zeit liefe: Wirkzeit mal Laufgeschwindigkeit, rund 6 Yalm [Schätzung: 6 Yalm je Sekunde; der Code misst
  die eigene, `KillOrder.OwnSpeed`]; ist die Geschwindigkeit noch nicht gemessen, geht sie. Gemessen wird der Weg zum Ort, nicht der Abstand zum „Ziel“: Ohne Kandidaten im Kegel ist das der Spieler selbst (A1564). Forked Raiju
  (Ninja) bringt dieselben 700 Potenz wie Fleeting Raiju, der GCD ist also auch auf kurzem Weg nicht verloren. Ebenso Crimson Cyclone, Primal Rend und Rocky Roll (Tiefe
  Gewölbe): Rocky Roll hat kein Ziel, sein Weg maß deshalb 0 Yalm, und mit einer Mindestweite ging es auf den Befehl nie.
- *Die Grenze im Kegel:* Die Zielwahl für Bewegung liest „Only use damaging gap closers within this distance" (ab Werk
  3 Yalm) nicht. Ihr Text nimmt den Bewegungsbefehl aus („Not limited: a move-forward command"), und diese Zielwahl läuft nur
  auf ihn: für die Bodenziele, für die Sprünge mit Schaden (`HostileMovingAttack`) und für Freundessprünge ohne
  Fokus. Upstream setzte die Grenze dort im Oktober 2026 (6b52e1dfd). Der Text bindet: Dort begrenzt nur die Reichweite
  der Aktion (A520). Welches Ziel ein Sprung auf den Befehl nimmt, regelt „Sprung zu einem Ziel auf den Befehl“.

*Optionen, Abwägung im Kampf und Falsifikation (Ort am Boden):*
- (0) Nullvariante, die Zielwahl einer Bodenheilung (Fall A520): Der Ort lag an einem gespeicherten Punkt, an der
  Arenamitte, unter dem Boss oder bei einem Gruppenmitglied; Shukuchi lief in Gegner. Verworfen: Der Sprung trägt ihn an
  einen Ort, den er nicht wollte.
- (A) Der entfernteste Kandidat im Kegel, in Reichweite der Aktion, und sonst nichts. Stärke: Der Ort liegt bei einem Mitspieler
  oder Gegner, also dort, wo jemand steht. Schwäche: Ohne Kandidaten ist der Ort nicht festgelegt; zählt ein Gegner, der
  noch nicht kämpft, zieht der Sprung ihn ins nächste Rudel. Bedrohung: Steht der entfernteste Kandidat in einer Fläche,
  lehnt die Prüfung des Landepunkts ab, und der Befehl bleibt aus, obwohl ein näherer Kandidat sicher wäre.
- (B) Volle Reichweite in Blickrichtung (die Option „Move as far as possible …“): Stärke: die Weite, die „Move Forward“
  verlangt, ohne Kandidaten. Schwäche: Der Ort hat keinen Bezug zur Arena; ihn hält nur die Bodenprüfung („Arenagrenzen
  ohne BossMod-Modul“).
- (C) Gewählt: Kandidaten sind Mitspieler und Gegner im Kampf; es gilt der entfernteste, dessen Platz die Prüfung
  besteht; ohne Kandidaten volle Reichweite in Blickrichtung wie (B). Sie bringt den Bezug von A und die Weite von B und
  beseitigt die Bedrohung von A. *Preis:* Der Befehl springt auch, wo niemand steht; ihn halten dort nur BossModReborn und
  die Bodenprüfung.
- *Sprung zu einem Ziel auf den Befehl* (A1503): PvE und PvP gleich. Zuerst gilt das Ziel, auf das du zeigst: bei Aktionen zu einem Mitglied oder zu
  Freund und Feind das Mitglied im Fokus, sonst dein angewähltes Ziel, soweit die Aktion es trifft. Ohne beides springst du zum
  entferntesten Kandidaten im Kegel vor dir; steht dort keiner, bleibst du stehen. Aktionen zu Freund oder Feind (Icarus,
  Thunderclap, Slither) haben Mitglieder und Gegner als Kandidaten. Ein Gegner, der noch nicht kämpft, zählt nur, wenn du ihn angewählt hast.
  - *Fall A1503:* In PvE lief der Befehl ohne die Zielwahl für Bewegung; nur das Kontrollfenster zeigte sie. Gewissenstritt und
    Icarus sprangen ohne Fokus zum Mitglied, das die Zielreihenfolge nennt, ab Werk das mit den meisten LP und damit meist zum Tank, auch
    wenn er hinter dir stand. Icarus nahm nie einen Gegner, auch nicht den angewählten Boss; Thunderclap und Slither in PvE nie ein Mitglied, in PvP nie einen Gegner:
    Jede Aktion hatte nur eine der beiden Seiten als Kandidaten. Beim abgelehnten Landepunkt blieb der Sprung in PvE ganz aus.
  - *Optionen:* (0) wie im Fall. (A) nur das angewählte Ziel, sonst nichts: Ohne Ziel wäre der Befehl tot, und Gewissenstritt trifft einen Gegner nie. (B) gebaut.
  - *Preis:* Hast du den Boss angewählt und willst mit Icarus zu einem Mitglied, musst du es anwählen oder in den Fokus nehmen.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt am Text von „Movement target angle“, der den Kegel verspricht, und am Wirktext von Icarus, der beide Ziele nennt.
    (2) *Option falsch:* wenn du den Gegner im Ziel hast und trotzdem meist zum Mitglied willst; dagegen steht der Fokus, der vorgeht. (3) *Ausgeliefert, und nichts ändert
    sich?* Bei Schadenssprüngen auf den angewählten Gegner: Sie trafen ihn schon.
- *Abgelehntes Ziel bei Sprüngen zu einem Ziel:* Lehnt die Prüfung auf „Move Forward“ das entfernteste Ziel ab, gilt das
  nächstnähere im Kegel, das sie besteht. Hat der Spieler das abgelehnte Ziel selbst angewählt oder im Fokus, bleibt der
  Sprung aus: Ein anderes Ziel hat er nicht gemeint.
- *Falsifikation:* (1) Kein Defekt? Widerlegt am Fall A520. (2) Option falsch? Wäre sie, wenn „Move Forward“ einen
  festen Weg in Blickrichtung meint und kein Ziel; dann gälte B immer. Dagegen: Der Text der Zielwahl für Bewegung nennt
  den Kegel als Zielwahl, und B bleibt als Option für den, der es so will. (3) Ausgeliefert, und nichts ändert sich?
  Wenn er diese Aktionen selbst drückt: Dann setzt er den Ort, und RSR fängt sie nicht ab – gewollt.
- *Messweg:* die Spurzeile „movement check: … held - …“ für Böse Ahnung, Shukuchi und Cloud Skim; im ACT-Mitschnitt die
  Position nach der Aktion (Quelle x/y der nächsten eigenen Zeile 21) gegen die Positionen der Kandidaten.

**Nach einem Sprung zum Ziel kein Fernangriff** (`MeleeRangedAfterMove`; A1448). Trug die letzte Aktion den Spieler auf
sein Ziel, bleiben die Fernangriffe der Nahkämpfer und Tanks höchstens einen GCD lang aus: Piercing Talon, Throwing
Dagger, Lightning Shot, Writhing Snap, Enpi, Shield Lob, Tomahawk, Harpe und Unmend. Grund: Der Client führt die eigene
Figur erst rund 0,7 s nach dem Druck am Ziel, der nächste Druck kommt schon ab 0,6 s. Bis dahin steht das Ziel für RSR noch in
der Ferne, der Nahkampf-GCD scheidet aus, und der schwächere Fernangriff ginge an seiner Stelle. Der Bewegungstyp der
letzten Aktion sagt, ob es ein solcher Sprung war (`DashLanding.CarriedToTarget`).
- *Ein GCD, nicht länger:* Danach steht er am Ziel oder das Ziel ist fort. Ist es fort, muss der Fernangriff gehen, sonst steht der
  GCD, bis eine andere Aktion fällt.
- *Ein fester Sprung nach vorn sperrt nur, wo er in Nahkampfreichweite eines Gegners landet (A1715):* RSR kennt den Landepunkt aus Standort und Blickrichtung beim Druck (`DashLanding`). Liegt er am Ziel, gilt
  dieselbe Lage wie nach einem Sprung auf das Ziel, und Slice (420 Potenz) kommt vor Harpe (300). Liegt er weiter weg, ist Harpe die
  richtige Folge: Hell's Ingress trägt 15 Yalm, Harpe reicht 25, und Hell's Ingress schaltet den sofortigen Harpe frei („Next Harpe
  can be cast immediately“, xivapi, 17.12.2026). Ein Rücksprung sperrt nie: Nach Elusive Jump ist Piercing Talon die Folge, die er
  freischaltet.
- *Unmend* trägt die Sperre, nicht die Mindestentfernung von 3 y der anderen. Steht der Dunkelritter am Gegner, geht
  Hard Slash in der Rangfolge vor Unmend; im Countdown hat er die Eröffnung mit Unmend selbst gewählt, und sie fällt
  auch aus der Nahkampfreichweite.
- *Messung* (27 Mitschnitte, Sprünge über 8 y zum Ziel): 0,6 s nach dem Sprung hatten 79 % der Figuren neun Zehntel des Wegs
  hinter sich, nach 0,7 s 92 %; bei seiner eigenen Figur nach 0,6 s vier von zwölf, nach 0,7 s acht von zehn. Seine nächste Aktion fiel
  in 14 von 18 Fällen nach 0,49 bis 0,71 s.

*Optionen, Abwägung im Kampf und Falsifikation (Fernangriff nach dem Sprung):*
- (0) Nullvariante, keine Sperre: ein Fernangriff statt eines Nahkampf-GCD, wo die Position beim Druck noch fehlt.
- (A) Sperre nach jeder Aktion, die nach vorn bewegt, bis eine andere Aktion fällt, und Unmend ohne Sperre (Upstream):
  Unmend mit 150 Potenz fällt nach Shadowstride statt eines Nahkampf-GCD, der sofortige Harpe (300) bleibt nach
  Hell's Ingress aus, und läuft das Ziel davon, steht der GCD.
- (B) Gewählt: Sperre nach einem Sprung, der am Ziel landet, längstens einen GCD, auch für Unmend. *Preis:* Entkommt das Ziel im selben
  GCD, wartet der Fernangriff dessen Rest ab.
- (C) Keine Sperre, die Entfernung nach der Landung lesen: scheitert an der Messung, denn beim nächsten Druck fehlt oft noch ein
  Teil des Wegs.
- *Falsifikation:* (1) Kein Defekt? Hell's Ingress und Shadowstride widerlegen es an Wirktext und Code. (2) Option
  falsch? (B) sperrte zu Unrecht, wenn der Sprung nicht im Nahkampf endete; ein Sprung auf ein Ziel endet an dessen
  Rand. (3) Ausgeliefert, und nichts ändert sich? In (A) fiel Unmend nach Shadowstride nur, wenn der GCD in den ersten 0,1 bis
  0,3 s nach der Animationssperre frei wurde; in seinen 34 Fällen kam das nicht vor. Beim Schnitter wirkt die Änderung bei jedem
  Hell's Ingress außerhalb des Nahkampfs.
- *Messweg:* im ACT-Mitschnitt ein Harpe als erste GCD nach Hell's Ingress; kein Unmend als erste GCD nach Shadowstride,
  außer das Ziel ist fort.

**Eine Prüfung, zwei Leser** (A465, für feste Sprünge A498). Das Aktionsfenster („BMR Safetycheck")
zeigt das Ergebnis und den Grund der Prüfung, die im Kampf entscheidet (`ActionTargetInfo.MovementSafety`), ohne eine
Ablehnung zu buchen.
`CheckMovementSafety` bucht sie für das Protokoll. Das Fenster rechnet die Prüfung nicht selbst nach: Eine eigene
Rechnung kannte die Regel „am Ziel ist ein Sprung nur Schaden" nicht und zeigte „Fail" für einen Gapcloser, den RSR im
Kampf drückte (Fall A465).

### Abstand für Sprungangriffe

„Only use damaging gap closers within this distance" (ab Werk 3 Yalm) begrenzt jeden Angriff, der den Spieler auf sein
Ziel trägt; dass die Grenze seine Entscheidung bleibt, steht in Konzept 18, „Ziele“. Sie gilt einschließlich, wie
„within" sagt: Steht sie auf 0 Yalm, geht ein Sprung auf ein Ziel, das er schon berührt – dann ist er nur Schaden
(seine Regel; A528).

*Zwischen 0 Yalm und der Grenze bewegt der Sprung* (A1715). Die 3 Yalm ab Werk sind die Nahkampfreichweite: Wer dort steht,
kämpft schon am Ziel, und der Sprung trägt ihn höchstens 3 Yalm an dessen Rand. Mit 0 ab Werk bliebe jeder Sprungangriff eines
Nahkämpfers aus, der am Rand seiner Reichweite steht. Die Gefahr ist eine Fläche, die knapp über den Rand des Ziels reicht: Er
steht 2,5 Yalm entfernt sicher, und der Sprung holt ihn hinein. Mit BossModReborn hält ihn die Prüfung des Landepunkts. Ohne
BossModReborn fragt RSR selbst: Wirkt ein Gegner eine Fläche, deren Form nach dem Spielblatt den Landepunkt trifft und den
Standort nicht, bleibt der Sprung aus, bis sie gelandet ist („Sicherheit des Landepunkts“).

**Eine Grenze für alle, die Rotationen nur enger.** Die zentrale Grenze (`CustomRotation.GapCloserAllowed`) gilt für
jeden Angriff, der den Spieler auf sein Ziel trägt; eine Grenze der Rotation gilt zusätzlich. Nicht begrenzt sind: ein
Vorwärts-Befehl, diese Aktion, wenn er sie selbst in die Warteschlange gelegt hat (abgefangener Druck oder
`/rotation`-Befehl), der Countdown, und ein Schalter der Rotation, den er ausdrücklich für Sprünge ohne Rücksicht auf
den Abstand einschaltet. Der Zustand „Abfangen" selbst öffnet nichts: Er gilt nach jedem Druck einige Sekunden lang,
auch nach einer Heilung, und hätte in dieser Zeit jeden Sprung freigegeben.

| Aktion | Typ | Grenze |
|---|---|---|
| Onslaught, Corps-a-corps, Hissatsu: Gyoten | Vorstoß mit Schaden | zentral; Onslaught als Schaden nur mit seiner Option (Konzept 02, „Ansturm der Tanks im Kampf“) |
| Trajectory, Shadowstride | Vorstoß ohne Schaden (Wirktexte: nur Ansturm und Feindseligkeit) | keine; die Rotationen nutzen sie nur zur Bewegung (Konzept 02, „Ansturm der Tanks im Kampf“) |
| Intervene (Paladin) | Sprungangriff | zentral (`PaladinRotation`, gilt für jede Paladin-Rotation); als Schaden nur mit seiner Option (Konzept 02, „Ansturm der Tanks im Kampf“) |
| Stardiver, Dragonfire Dive (Dragoon) | Sprungangriff | zentral und die Rotation (ab Werk 20 Yalm) |
| Primal Rend (Krieger) | Sprungangriff | zentral und die Rotation (ab Werk 3,5 Yalm); „Dangerous"-Schalter |
| Crimson Cyclone (Beschwörer) | Sprungangriff | zentral und die Rotation (ab Werk 3 Yalm); „at any range"-Schalter |
| Forked Raiju (Ninja) | Sprungangriff | nur mit „Use Forked Raiju … outside of range (Dangerous)" oder auf Befehl |

*Warum die Grenze an der Aktion sitzt.* Die Sprungangriffe haben seit Upstream 33e6acb1f (07.05.2026) einen eigenen
Typ (`HostileMovingAttack`) und nehmen die gewöhnliche Zielwahl, weil ein Angriff ein gültiges feindliches Ziel
braucht; die Zielwahl der Vorstöße nimmt das harte Ziel oder das fernste im Kegel. Die Grenze steht nur in der
Zielwahl der Vorstöße, also prüft jede Sprungaktion sie selbst (`GapCloserAllowed`). Intervene war bis dahin ein
Vorstoß und verlor die Grenze mit dem neuen Typ: Der Paladin sprang aus bis zu 20 Yalm auf sein Ziel, sobald er stand
(A358). Primal Rend und Crimson Cyclone bringen eigene Grenzen mit; Stardiver, Dragonfire Dive und Forked Raiju tragen
den Typ im Fork (A174) und seit 7.5.7.14 auch bei Upstream.

*Welches Ziel ein Sprung nimmt (A961).* Ein Sprungangriff wählt sein Ziel unter denen innerhalb der zentralen Grenze,
sobald dort eines steht; erst wenn keines dort steht, bleiben alle in Reichweite, und es entscheiden die Grenze der
Rotation, ihr „Dangerous"-Schalter oder die Bedingung nach `CanUse`. Die Einengung sitzt vor der Wahl nach Trefferzahl
(`ActionTargetInfo`, vor `GetMostCanTargetObjects`), für jeden Sprung mit dem Typ `HostileMovingAttack`, in PvE und PvP,
in jeder Rotation. Grund: Die gewöhnliche Zielwahl ordnet nach seiner Zielart und kennt die Grenze nicht; die Bedingung
danach lehnte den Sprung auf dieses Ziel ab, und RSR fragte kein anderes. So brach der Code den Text der Einstellung,
der den Sprung auf ein Ziel, an dem er steht, auch bei 0 Yalm verspricht (A961), und der Text bindet. *Im Kampf,
20.11.2026, Puppen:* Der Dragoon stand in allen elf Fenstern von Drachengeist (Life of the Dragon, Status 3177) in der
Trefferfläche seiner Puppe (−1,09 y). Sternensturz wählte die Puppe mit den meisten HP, in neun Fenstern eine andere,
6,66 oder 14,77 y entfernt; Hochsprung und Illusionssprung, die nicht bewegen, gingen in denselben Fenstern auf genau
diese Puppe. Seine Grenze lag darunter, Sternensturz blieb im Fenster aus und mit ihm Sternenkreuz. In den zwei
Fenstern, in denen seine eigene Puppe die meisten HP hatte, kam er. *Vorhersage* (A961): Mit der Einengung springt er in
jedem Fenster auf die Puppe, an der er steht; im Spiel noch nicht beobachtet.

*Warum kein harter Filter wie bei den Vorstößen.* Er hätte die „Dangerous"-Schalter des Kriegers, des Beschwörers und
des Ninja außer Kraft gesetzt, deren Text Sprünge auf jeden Abstand verspricht. Die Einengung mit Rückfall tut das
nicht: Sie greift nur, wenn ein Ziel innerhalb steht, und auf dieses springt auch der Schalter. Ein Vorwärts-Befehl, der
Countdown und sein eigener Druck heben sie auf wie die Grenze selbst (`GapCloserAllowed`). Intervene und die Sprünge des
Blaumagiers, des Beastmasters und der Phantomjobs tragen die Grenze zusätzlich als Zielfilter; für sie ändert sich
nichts. Der Schildansturm des Beastmasters gehört nicht unter die Einengung: Nach seiner Entscheidung B (04.11.2026;
Konzept 01, W5; A529) wählt er nach eigener Grenze unter den Gegnern bis zur Nahkampfreichweite den, dessen 6 y die
meisten Gegner erreichen – die Mitte der Gruppe –, unabhängig von der zentralen Grenze, und nie weiter. Eine Aktion mit eigener Grenze sagt das an
sich selbst (`ActionSetting.HasOwnLeapBound`), und die Einengung lässt ihre Ziele, wie ihr Zielfilter sie lässt (A1340).
Ohne das gäbe ihm die Einengung mit seiner Einstellung 0 y das berührte Ziel, auch am Rand des Rudels: Steht er bei vier
Gegnern am äußeren und erreichen dessen 6 y nur zwei, ginge der Ansturm auf zwei statt auf vier, 600 Potenz weniger.
*Optionen:* (0) so lassen – bricht seine Entscheidung B; (1) die Einengung für jede Aktion mit Zielfilter weglassen –
gleichwertig für alle heutigen, aber eine stille Kopplung zweier Bedingungen, die ein Filter aus anderem Grund bräche;
(2) die Aktion nennt ihre Grenze selbst – gewählt. *Preis:* derselbe wie der von Entscheidung B, bis zu 3 y Weg ins Rudel;
der Landepunkt wird gegen bekannte Flächen geprüft.

*Optionen* (A358, A961):
- (0) Nullvariante: Die Grenze steht nur in der Zielwahl der Vorstöße. Intervene springt aus bis zu 20 Yalm auf sein
  Ziel, sobald der Paladin steht – in die Fläche, der er ausgewichen ist –, und der Text der Einstellung bricht.
  Verworfen.
- (a) Die Grenze als harter Filter in der Zielwahl der Sprungangriffe: setzt die „Dangerous"-Schalter des Kriegers, des
  Beschwörers und des Ninja außer Kraft. Verworfen.
- (b) Nur Intervene an seiner Aufrufstelle: lässt den Dragoon (ab Werk 20 Yalm), den Krieger und den Beschwörer gegen
  den zentralen Text. Verworfen.
- (c) Eine Prüfung je Sprungaktion (`GapCloserAllowed`): zentrale Grenze und die der Rotation zugleich, mit den
  Ausnahmen unter „Eine Grenze für alle“. Gewählt (A358).
- (d) Zu (c) die Einengung der Ziele mit Rückfall vor der Wahl nach Trefferzahl: Ohne sie lehnte (c) den Sprung auf ein
  fernes Ziel nach `CanUse` ab, und RSR fragte kein nahes (Sternensturz, A961). Gewählt. Verworfen in A961: das nächste
  Ziel für jeden Sprung – übergeht seine Zielart auch innerhalb der Grenze; nur `DRG_Reborn` ändern – lässt Krieger
  und Beschwörer in derselben Lage.
- Rückbau: Ohne (d) kehrt der Fall A961 zurück, ohne (c) der Fall A358.

*Falsifikation.* (1) Kein Defekt: widerlegt am Code für Intervene (A358) und am Mitschnitt vom 20.11.2026 für
Sternensturz, der nur in den Fenstern kam, in denen die Puppe, an der er stand, die meisten HP trug (A961). (2) Option
falsch: Die Einengung trägt den Sprung nur auf Ziele innerhalb seiner Grenze; was sie mit einem Schalter und bei
Flächen kostet, steht unter *Preis*; (a) widerspricht dem Text der Schalter, (b) dem zentralen Text. (3) Ausgeliefert,
und nichts ändert sich: wenn die Grenze der Rotation enger steht als der Abstand zum Ziel innerhalb der zentralen –
sie ist nur Obergrenze, beim Dragoon ab Werk 20 Yalm –, oder wenn der Sprung nach der Wahl an einer anderen Bedingung
scheitert. Nicht widerlegt, solange die Vorhersage A961 offen ist; deshalb tragende Annahme in „Anforderungen und
tragende Annahmen (Bewegungsaktionen)“.

*Preis:* (1) Mit einem Schalter für Sprünge auf jeden Abstand geht der Sprung auf das nahe Ziel, solange eines innerhalb
steht, nicht auf ein fernes mit mehr HP; die Lücke zum nächsten Rudel schließt er dann erst, wenn das nahe Ziel fällt.
(2) Bei einem Sprung mit Fläche zählt die Trefferzahl erst unter den nahen Zielen; ein ferner Sprung mit mehr Treffern
geht nur, wenn keines innerhalb steht – das ist, was die Grenze verspricht.

*Ausgeschlossen:* die Grenzen der Rotationen entfernen – sie dürfen enger sein als die zentrale, und ihr Text („Max
distance") verspricht nur eine Obergrenze, die weiter gilt; die Rückwärtssprünge mit Angriff (Displacement, Yaten)
begrenzen – sie schließen keine Lücke, sie öffnen eine.

*Bilanz im Kampf.* *Stärke:* Ein Paladin, der für eine Mechanik abseits steht, springt nicht mit Intervene zurück auf
den Boss – in die Fläche, der er ausgewichen ist; ein Dragoon nicht mit Stardiver oder Dragonfire Dive aus 20 Yalm. Bei
0 Yalm ist jeder Sprung nur Schaden, bis 3 Yalm Schaden und höchstens so viel Weg. *Schwäche:* Steht er länger abseits, wartet der Sprung. Intervene geht
als Schaden nur mit seiner Option (Konzept 02, „Ansturm der Tanks im Kampf“); eingeschaltet hat es zwei Ladungen bei
30 s Abklingzeit, und eine Ladung geht nur verloren, wenn er lange genug fernbleibt, dass beide voll sind. Stardiver ist
an Life of the Dragon gebunden (20 s); bleibt der Dragoon die ganze Zeit fern, entfällt er und mit ihm Starcross.
Dragonfire Dive (120 s) verschiebt sich nur. Werte aus dem Job-Guide, abgerufen am 25.10.2026. *Chance:* Dieselbe
Prüfung steht jeder Rotation offen (`GapCloserAllowed`, öffentlich im Paket). *Bedrohung:* Ein Spieler, der die Sprünge
als Rückweg zum Boss nutzt, läuft selbst; sein Vorwärts-Befehl hebt die Grenze auf. *Überwiegt:* die Sicherheit. Der
Fall, in dem der Sprung schadet – er steht abseits, weil dort eine Mechanik liegt –, ist der wahrscheinliche Grund,
abseits zu stehen; der Verlust ist ein verschobener oder einzelner verlorener Angriff.

*Grenzen.*
- Eine Sprungaktion ohne den Typ `HostileMovingAttack` liest die Grenze nicht; die CI hält jede bewegende Aktion gegen
  einen Bewegungstyp („Welche Aktion bewegt, sagen die Blätter“, A498). Eine neue Sprungaktion von Upstream ohne eigene
  Prüfung bekommt nur die Einengung mit Rückfall: Steht kein Ziel innerhalb, springt sie auf ein fernes.
- Die fremden Rotationen (in den Jobordnern ohne Jobkürzel vor dem Namen) sind nicht angepasst: Wer dort Intervene
  nutzt, bekommt die Grenze über `PaladinRotation`; Forked Raiju in `BeirutaNIN` bleibt, wie diese Rotation es baut.
- *Prüfgrad:* statisch am Code, Versionsgeschichte für die Herkunft, Compile; im Spiel beobachtet ist nur der Defekt
  vor der Einengung (20.11.2026), nicht ihre Wirkung (Vorhersage A961). Die Wirkung hat keine Laufzeitfrage: Der Sprung
  fällt oder nicht, je nach Abstand.

### Anforderungen und tragende Annahmen (Bewegungsaktionen)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | Keine Bewegungsaktion von RSR endet in einer angekündigten Fläche oder über einer Kante, die BossModReborn, der Client, vnavmesh oder MappingTheRealm kennt | „Sicherheit des Landepunkts“, „Arenagrenzen ohne BossMod-Modul“ | A313, A498, A934 | „movement check: … held - …“ |
| dieselbe; Blaumagier und Inhaltsaktionen in seinem Profil (A519) | Jede Aktion mit `AffectsPosition` trägt einen Bewegungstyp | „Welche Aktion bewegt, sagen die Blätter“ | A174, A519 | `check_movement_types.py` in der CI |
| Nichts empfehlen, was ihn für Schaden aus einer sicheren Position holt (CLAUDE.md, „Spielweise“); der Text einer Einstellung bindet (code.md, „Kausalität“) | Ein Sprungangriff geht ohne Vorwärts-Befehl, eigenen Druck, Countdown oder Gefahrenschalter nur innerhalb der Grenze „Only use damaging gap closers within this distance“; steht dort ein Ziel, springt er auf eines davon | „Welche Aktion bewegt, sagen die Blätter“, *Es gilt*; „Abstand für Sprungangriffe“ | A358, A519, A961 | Vorhersage A961: Sternensturz in jedem Fenster von Drachengeist auf die Puppe, an der er steht |
| Der Text einer Einstellung bindet (code.md, „Kausalität“) | Auf den Bewegungsbefehl begrenzt nur die Reichweite der Aktion den Ort am Boden; drückt er die Aktion selbst, fängt RSR sie nicht ab | „Bewegung zu einem Ort am Boden“ | A520 | ACT-Mitschnitt: Position nach Böse Ahnung, Shukuchi oder Cloud Skim (Quelle x/y der nächsten eigenen Zeile 21) gegen Reichweite und Kandidaten |
| keine eigene; Regel von Upstream, begrenzt | Nach einem Sprung auf das Ziel einen GCD lang kein schwächerer Fernangriff | „Nach einem Sprung zum Ziel kein Fernangriff“ | Mitschnitte: Position 0,6 bis 0,7 s nach dem Sprung | ACT-Mitschnitt: erste GCD nach einem eigenen Sprung, Aktion und Abstand Quelle–Ziel aus Zeile 21 |
| keine eigene | Das Aktionsfenster zeigt dieselbe Prüfung, die im Kampf entscheidet | „Eine Prüfung, zwei Leser“ | A465, A498 | Aktionsfenster gegen „movement check“ |

**Tragende Annahmen**
- Der Strahl trifft jeden Boden, auf dem man stehen kann (Materialmaske 0x4000, dieselbe wie bei der Sichtlinie).
  Unbelegt; trifft er ihn unter dem Spieler nicht, schweigt die Prüfung, trifft er ihn nur am Landepunkt nicht, bleibt ein
  Sprung aus. Prüft: die Spurzeile „movement check: … held - …“ in Arenen ohne Kante.
- vnavmesh oder MappingTheRealm hat das Netz einer Instanz fertig, bevor der erste Sprung fällt. Unbelegt; bis dahin gelten O1 und O5.
- Er steht abseits seines Ziels meist wegen einer Mechanik. Unbelegt; davon hängt die *Bilanz im Kampf* in „Abstand
  für Sprungangriffe“ ab: Steht er ohne Gefahr abseits, kostet die Grenze einen verschobenen Angriff ohne Nutzen.
- Eine Todeswand trifft mit einer namenlosen Ringaktion ohne Wirkzeit aus der Mitte (die vier Ringe seiner
  Mitschnitte trugen Namen und waren keine Wand; ein namenloser kam nicht vor). Prüft: die Spurzeile „arena edge: …“.
- Der Server trifft einen springenden Spieler nicht an einem Zwischenpunkt seines Wegs. Unbelegt; davon hängt ab, ob für
  den Landepunkt Option (A) in „Sicherheit des Landepunkts“ trägt. Prüft: ein Flächentreffer auf ihn innerhalb der
  Animationssperre eines Sprungs, an einer Stelle zwischen Start und Landepunkt.

## Bewegungssperre beim Wirken und die KI von BossMod

**Geltender Stand** (A649–A652): „Lock movement while casting" (ab Werk aus) hält die Figur, damit Bewegung keinen Zauber
und keinen Kanal bricht – aber nie dort, wo RSR oder BossMod sieht, dass Bewegung schützt. Der Text verspricht nur das und nennt
die Löse-Tasten: „Stops your character from moving while casting, until the spell can no longer be interrupted, and while using the
actions ticked below.“, „Lets go where BossMod or the game shows danger on your spot, a marker or a debuff about to end; it cannot see
a step nothing announces.“ und „The unlock key below and R1 always let go. A ticked party mitigation holds on only to save a member
from a measured hit.“ Die Entscheidung fällt je Bild in `MovementLock`
(`MovingUpdater.UpdateCanMove` liest sie); lösen kann der Spieler weiter mit der Modifikatortaste und R1, mit beiden Maustasten nur, wenn
er es einschaltet (`DataCenter.NoPoslock`).
- *Zauber:* Die Sperre hält, bis das Spiel die Antwort auf den Zauber hat (`CastInfo.ResponseSourceSequence` gleich
  `SourceSequence`, Beginn des Gleitfensters), und hält nicht, solange BossMod dich bewegt (`Movement.IsMoving`) oder
  dein Ort in Gefahr ist: BossMod legt eine Fläche darauf, oder RSR sieht einen Treffer, dem nur ein Schritt entgeht
  (`RaiseProtection.FirstDodgeableWithin`), gleich wann er landet. *Warum nicht nur vor dem Ende des Zaubers:* Eine Wiederbelebung von 8 s
  hielte dich bis 7,5 s in einem Kreis von 8 Yalm, der bei 8,3 s landet; in den 0,8 s danach kommst du knapp 5 Yalm weit und stehst noch
  darin. Die frühere Freigabe kostet nichts, solange niemand geht. RSR liest dafür jeden wirkenden Gegner,
  unanvisierbare Helfer und ungelistete Casts eingeschlossen (`DataCenter.CastingEnemies`, Konzept 13,
  „Was nur ein Schritt vermeidet“, A750). Dazu drei Zeichen, dass eine Mechanik deine Füße braucht, auch ohne Fläche an
  deinem Ort (`DataCenter.MechanicNeedsFeet`, A1338): ein Kopfmarker auf dir, gleich welcher, von seinem Erscheinen bis
  zum nächsten Treffer, den du danach nimmst, längstens bis zum Kampfende; ein
  Kopfmarker auf einem anderen Mitglied bis zum nächsten Treffer, den dieses nimmt, ausgenommen ein Tankbustermarker; ein schädlicher
  Zustand auf dir, der bis einen GCD nach dem Ende des Zaubers abläuft, weil der Weg hinaus Zeit braucht. Als Treffer zählen dabei
  keine automatischen Angriffe, und einer, der jedes lebende Mitglied trifft, nur für das Mitglied, auf das die Aktion zielt: Ein
  Raidwide, den der Gegner auf sich wirkt, beendete die Freigabe sonst zwischen Marker und Auflösung, und die Sperre hielte dich in der
  Gruppe, wenn das Verteilen auflöst; ein Sammeln, zu dem alle gekommen sind, zielt auf den Markierten und löst seinen Marker auf. Lebt
  nur noch einer, löst jeder Treffer auf. Ein abgewehrter Treffer (unverwundbar, ausgewichen, widerstanden) zählt wie ein genommener; der
  Tod des Markierten beendet seinen Marker. Vor einem Zauber ebenso; gehst du dann in der Gefahr, beginnt RSR keinen
  Zauber (`ActionBasicInfo.CastStartBlockedNow`, `NeedsCasting`), stehst du, wirkt RSR.
- *Kanäle* (alle acht angehakt ab Werk; Waffengang, Numinosum, Tanzimprovisation, Flammenwerfer, Meditieren, Phantom
  Flurry, Apokalypsis, Chelonian Gate): Die Sperre hält gegen das Nachrücken der KI. Eine weitere Aktion beendet den
  Kanal weiter; ob RSR sie zurückhält, regeln die Aktionssperren je Job (Konzept 14,
  „Wo Angriff die Abwehr beendet: die Kanäle“), und damit auch, wie lange ein Kanal läuft, der nichts mehr trägt.
  Freigabe:
  - *Du gehst in Gefahr* (`Movement.IsMoveRequested`): sofort.
  - *Ohne gehende KI* bei jeder Gefahr bis zum Ende des Kanals: Dann geht nur, wer mit der Hand geht, die Freigabe kostet
    nichts.
  - *Mit gehender KI* (`AI.IsNavigating`) erst, wenn Gehen nötig wird, denn die KI kennt den Kanal nicht und geht sofort.
    BossMods Spielraum auf dem eigenen Weg sagt, wie lange du noch stehen kannst. Ab 7.5.8.40 nennt es ihn in jeder Einstellung der KI
    (`AI.NaviLeeway`), davor nur mit dem Bewegungsmodul (`Hints.MaxCastTime`): Die Sperre hält, solange er über null liegt. Das ist
    rechtzeitig, weil BossMod ihn mit einer Sekunde Reserve vor jeder Landung rechnet (`ActivationTimeCushion`).
    Kennt RSR den Spielraum nicht (klassische KI einer älteren Fassung), gibt die Sperre sofort frei, sobald BossMod an deinem Ort eine Fläche führt,
    die vor dem Ende seines Zwecks plus dem Weg zum Ziel der KI aktiv wird (`AI.NaviTargetPos`, `AI.PlayerSpeed`), oder
    sobald ein Treffer aus RSRs Erkennung ansteht; sie wartet nicht bis kurz vor der Aktivierung.
    Der Zweck eines Gruppenschutzes wie Waffengang endet mit dem angekündigten Gruppentreffer (BossMods Raidwide oder
    ein gelisteter Flächenzauber im Wirken), der von Tanzimprovisation mit ihrem Abschluss, der eines anderen Kanals mit
    seiner Restzeit.
    Wann eine Fläche an deinem Ort aktiv wird, sagt BossModReborn (`Hints.PositionSafeFor`, ab 7.5.8.40; A1705). Bei einer älteren
    Fassung gilt die früheste Fläche überhaupt, solange dein Ort verboten ist (`Hints.ForbiddenZonesNextActivation`): Die Sperre gibt dann
    eher zu früh frei, nie zu spät. Stehst du außerhalb der Arena, wie das Modul sie kennt, meldet BossModReborn „sofort“, auch ohne
    Fläche. Zum *Zurückhalten* eines Zaubers oder Kanals zählt das nicht (`Hints.IsInArena`): Sonst erwartete RSR am Rand einer Arena, deren
    Boden weiter reicht als die Grenze des Moduls, in jedem Bild, dass du gleich gehst. Zum *Freigeben* im Zauber und ohne gehende KI
    zählt es: Dort kostet die Freigabe nichts, und mancher Rand ist tödlich (Kreszentia, CE104: Die Arena des Moduls endet bei 23 Yalm,
    und dort beginnt die Todeswand).
    *Ausgeschlossen:* die Felder von BossModReborn selbst zu lesen. Ein umbenanntes Feld machte die Auskunft still ungenau, und die
    Schnittstelle beantwortet dieselbe Frage.
  - *Waffengang hält in Gefahr* nur, wenn das Bleiben ein Leben rettet (A1392): Ein Gruppentreffer steht aus
    (`DataCenter.AreaHitPending`), du selbst stehst nicht in der kritischen Klasse, kein Ersatz ist bereit, und für ein
    anderes Mitglied der kritischen Klasse mit Arms Up gilt beides:
    - *Der Treffer landet nach dem liegenden Arms Up.* Arms Up (Status 1176, 15 % weniger Schaden) bleibt nach einem Schritt
      liegen, bis es abläuft; RSR liest die Restzeit am Mitglied. Gemessen an 64 Waffengängen in 27 Mitschnitten: Er
      liegt mit dem Druck auf der Gruppe, dauert 5,0 s und wird alle 3 s erneuert, auch wenn der Kanal nach 0,2 s endete.
      Landet der Treffer in dieser Restzeit, verliert die Gruppe durch das Gehen nichts.
    - *Die 15 % entscheiden über sein Leben.* Ist der Treffer gemessen (Flächentabelle, in dieser Spielversion bestätigt),
      hält der Paladin nur, wenn das Mitglied ohne Arms Up stirbt und mit ihm überlebt, Barriere eingerechnet. Bei einem
      ungemessenen Treffer geht er: Dass der Treffer gerade in die schmale Spanne fällt, in der die 15 % retten (bei 25 % LP von 25 bis
      29,4 % der maximalen LP), ist unwahrscheinlich; die Fläche träfe den Haupttank dagegen sicher, und ihren Schaden kennt niemand.
  - *Ersatz:* Heiliger Quell, sobald er bereit ist: eine Barriere von 10 % der maximalen LP des Paladins auf jedem
    Mitglied in 30 Yalm, dazu eine Heilung von 400 Potenz. Reflexion (10 % weniger Schaden der Gegner in 5 Yalm um den Paladin; Wirktexte
    3540 und 7535, xivapi, 17.12.2026) nur, wenn vom Ziel der KI aus – ohne bekanntes Ziel von deinem Ort – ein Gegner in dieser Reichweite steht.
    Als Ersatz zählt ein Mittel nur, wenn das Mitglied den gemessenen Treffer mit ihm überlebt: Reflexion rettet bei 25 % LP bis
    27,8 %, Waffengang bis 29,4 %.
    Mit einem Ersatz geht der Paladin, und RSRs Flächenabwehr setzt ihn für den Treffer (Konzept 09, „Reflexion und
    Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab“).
  - *Preis:* Ist der Treffer ungemessen oder die Flächentabelle zu klein, geht der Paladin, und das Mitglied stirbt an einem Treffer, den
    die 15 % abgewendet hätten. Heilt jemand das Mitglied bis zum Treffer, blieb er umsonst in der Fläche.
  - *Numinosum* hält so nicht. Die Minderung des Numinosums (Status 849, 10 s) vergibt das
    Wirken einmal, und sie bleibt nach dem Abbruch (Konzept 14, „Wo Angriff die Abwehr beendet: die Kanäle“); der Kanal
    erneuert danach nur das Regen im Ring. Was das Regen nach dem Gang nicht mehr heilt, heilt RSRs Heilung nach den LP.
    Tanzimprovisation: nächster Punkt.
  - *Tanzimprovisation hält bis zum Abschluss* (A1394). Ihr Regen liegt mit dem Druck auf der Gruppe und bleibt nach dem Abbruch:
    Endete der Kanal binnen 3 s, lief das Regen auf dem Tänzer in 26 von 27 Fällen trotzdem 15 s (43 Tanzimprovisationen in 27
    Mitschnitten). Der Kanal trägt nur die Barriere von Improvised Finish – 5 % (ohne Stapel) bis 10 % (4 Stapel Rising
    Rhythm, einer je 3 s) der maximalen LP auf dem Tänzer und der Gruppe in 8 Yalm für 30 s (Wirktexte 16014 und 25789,
    xivapi, 17.12.2026) –, denn Improvised Finish lässt sich nur wirken, solange er läuft. RSR schließt sofort ab, sobald
    die Ausführungssperre endet; in den Mitschnitten kam der früheste Abschluss 0,75 s nach dem Druck, und in 9 von 43
    Fällen beendete ein Schritt den Tanz ohne Barriere, fünfmal binnen einer Sekunde. Der Zweck des Kanals endet deshalb mit dem
    Abschluss, eine gemessene Ausführungssperre nach dem Druck, nicht nach 15 s. Daraus folgt:
    - *Freigabe:* Mit gehender KI gibt die Sperre nur für eine Fläche oder einen Treffer frei, der vor dem Abschluss plus dem
      Weg kommt. Kommt er später, wirkt RSR erst Improvised Finish, dann geht die Figur. Kommt er früher, geht sie sofort:
      5 % Barriere wiegen den Treffer nicht auf. Früher als mit dem Ende der Ausführungssperre nimmt das Spiel keinen
      Abschluss an; eine weitere Beschleunigung gibt es nicht.
    - *Beginn:* siehe *Kanalbeginn*.
  - *Meditieren* hält nur gegen die KI und nur, solange BossMods Zeitleiste die Pause länger anzeigt als den Weg zum
    Ziel der KI (`Timeline.NextDowntimeEndIn`): RSR wirkt es nur in einer Pause ohne Gegner in Reichweite
    (`InCombatPause`), und das Kenki ist dann gewonnen, ohne dass der Samurai zu spät kommt. Ohne bekanntes Pausenende,
    mit deiner Taste und ohne KI hält es nicht – in einer Pause gehst du dorthin, wo der Kampf weitergeht.
- *Kanalbeginn:* Einen Kanal aus dieser Liste beginnt RSR nicht, wenn ihn ein Schritt beendete, bevor er etwas trägt
  (`MovementLock.ChannelStartBarred`), mit und ohne Sperre: Eine Fläche von BossMod an deinem Ort oder ein Zauber, der
  dich sicher erreicht, landet innerhalb seines Zwecks – Waffengang bis zum Gruppentreffer, für den er gewirkt wird,
  sonst seine Dauer (`DefensiveValues.DurationByActionId`) –, oder BossMods KI geht und muss sofort weiter (Spielraum
  null) oder wird von der Sperre des Spiels nachweislich nicht angehalten (in der Sitzung gemessen: die Figur ging,
  während die Sperre hielt und BossMod gehen wollte). Sicher erreicht heißt: ein Kreis, eine Linie, ein Kegel mit Winkel
  oder ein Ring mit Innenradius aus dem Omen (Konzept 13, „Wen die Form erreicht, aus den Spieldaten“, A731), nicht auf
  dich gezielt, die dich erreicht und ein lebendes Mitglied auslässt – dem entgeht ein Schritt; ein Zauber, der alle
  erreicht, ist ein Raidwide, und vor ihm beginnt Waffengang gerade. Waffengang für einen Raidwide in 3 s beginnt also
  auch, wenn unter dem Paladin eine Fläche in 8 s folgt. Landet der Raidwide binnen 5 s nach dem Druck, beginnt er immer (A1392):
  Arms Up liegt mit dem Druck und deckt ihn, auch wenn der Paladin sofort aus einer Fläche geht. Landet er später, beginnt
  Waffengang vor einer Fläche unter ihm nicht, denn der Schritt nähme die Minderung vorher weg. Numinosum beginnt immer: Seine
  Minderung bleibt nach dem Abbruch. Im Gehen, wo die Sperre dich nicht anhält, beendet der nächste
  Schritt den Kanal, und seine Abklingzeit ist verbraucht (A1394). Dann beginnen nur Numinosum, Waffengang für einen Treffer, der binnen
  der 5 s von Arms Up landet, und Tanzimprovisation mit einem Mitglied in der kritischen Klasse. Landet der Raidwide später, wartet
  Waffengang, bis er in diese 5 s fällt oder der Paladin steht: Im Gehen gedrückt für einen Treffer in 7 s, liefe Arms Up 2 s davor ab, und
  die 120 s Abklingzeit wären weg.
  *Auch Drehen beendet jeden dieser Kanäle* („… or moving (including facing a different direction)“). Ein Blick, dem du dich abwenden
  musst, zählt deshalb wie eine Fläche unter dir: Fällt er in den Zweck des Kanals, beginnt der Kanal nicht, mit denselben Ausnahmen. Läuft
  der Kanal schon, geht der Blick vor, denn er trifft sicher.
- *Tanzimprovisation beginnt, wo ihr Abschluss noch geht* (A1394), mit und ohne Sperre: Bis zum nächsten GCD müssen beide passen,
  Tanzimprovisation und Improvised Finish, denn der GCD beendet den Tanz. Als zweiter Einschub oder zwischen Tanzschritten
  passt der Abschluss nicht, und die Gruppe bekäme das Regen ohne die Barriere; RSR beginnt sie dann mit dem ersten Einschub
  des nächsten GCDs. Eine Fläche unter dem Tänzer hält sie nur auf, wenn sie vor dem Abschluss aktiv wird, nicht mehr jede innerhalb von 15 s.
  Steht ein Mitglied in der kritischen Klasse, beginnt sie in jeder Lage: Dann zählt das Regen sofort.
  - *Optionen:* (0) wie bisher – das Regen kommt sofort, die Barriere geht im zweiten Einschub verloren, und eine Fläche
    in 14 s hält beides zurück. (A) Abschluss vor der Freigabe erzwingen – nicht baubar, er geht schon beim ersten
    Zeitpunkt, den das Spiel zulässt. (B) Zweck bis zum Abschluss, Beginn nur mit Platz für ihn. (C) immer sofort beginnen,
    weil das Regen bleibt – verschenkt die Barriere bei jedem Schritt.
  - *Bilanz von (B):* Stärke: 5 % der maximalen LP als Barriere auf jedem Mitglied in 8 Yalm für 30 s, die bisher im zweiten
    Einschub und beim Gehen fehlte. Schwäche: Das Regen kommt bis zu einen GCD später, beim Gehen, sobald die Figur steht. Chance:
    Flächen in mehr als einer Sekunde halten Regen und Barriere nicht mehr auf. Bedrohung: Wer durchgehend geht, bekommt
    sie erst im Stand oder mit einem Mitglied in der kritischen Klasse; Curing Waltz geht im Gehen und steht in der Reihenfolge davor. Es überwiegt (B).
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt, weil jede weitere Aktion den Tanz beendet und RSR nach jeder Fähigkeit
    den fälligen GCD drückt. (2) *Option falsch, das Regen ist wichtiger als die Barriere:* Es kommt höchstens einen GCD
    später und läuft dann ebenso 15 s; ist jemand kritisch, wartet es nicht. (3) *Ausgeliefert, und nichts ändert sich:*
    wenn RSR sie immer im ersten Einschub wählt; dann war nichts verloren. Die Spurzeile „ImprovisationPvE ended after …“ nennt je Tanz,
    ob der Abschluss ging.
- *Zauberbeginn:* Keinen Zauber über BossMods Wurfzeitgrenze (A649); passt kein Zauber des Jobs, gilt „kein Zauber
  startbar" für C6 (A650).
- *BossMod ohne diese Schnittstellen:* Ältere Fassungen von BossModReborn laufen nach Dalamud-Änderungen und
  Spielpatches nicht mehr (sein Hinweis, 07.11.2026). Von den Funktionen, die RSR schon vor 7.5.8.40 las, kam die jüngste mit BossmodReborn
  f4764f0 (21.07.2026); Dalamud zog danach Lumina 7.7.0 für einen Spielpatch nach (09505638, 22.09.2026). Eine Fassung
  ohne sie läuft also nicht. Was erst 7.5.8.40 nennt (`Hints.PositionSafeFor`, `Hints.IsInArena`, `AI.NaviLeeway`), hat bei 7.5.8.39
  seinen Rückfall unter *Kanäle*. Und das ursprüngliche BossMod von awgil liest RSR nicht: Die Schnittstellen gelten nur, wo ein
  Plugin namens BossModReborn geladen ist. Bleibt eine künftige Fassung, die eine Funktion umbenennt oder entfernt; mit
  ihr rechnen „Gegenthesen“, 2 (e), und „Tödlicher Zähler: BossMod führt dich zur Heilung“ selbst.
  *Was dann gilt* (A1395): Fehlt eine Funktion, sagt BossMod zu ihr nichts, und RSR entscheidet aus der eigenen Erkennung. Eine fehlende
  Funktion meldet sich als Fehler, und RSR setzt den Wert „keine Aussage“ ein: Grenze der Wurfzeit unbegrenzt, keine
  Fläche in Sicht, Ort erlaubt. Bei der Wurfzeitgrenze und der frühesten Aktivierung einer Fläche schluckte die Einbindung
  den Fehler und lieferte 0 s, bevor der eigene Rückfall griff; mit der Grenze 0 s hätte RSR keinen Zauber mehr begonnen, und ein
  Magier oder Heiler spielte nur Sofort-GCDs. Beide melden den Fehler jetzt weiter. Die übrigen Abfragen bleiben, wie sie sind, weil
  ihr Standardwert schon „keine Aussage“ heißt: BossMod bewegt nicht, die KI hat kein Ziel, kein Plan, keine Voreinstellung aktiv.
  - *Optionen:* (0) wie bisher; (A) beide Abfragen melden den Fehler; (B) alle Abfragen dieser Einbindung melden ihn –
    dann brauchen die Aufrufe der Voreinstellungen je einen eigenen Fang, ohne dass sich im Kampf etwas ändert. Es gilt (A).
  - *Falsifikation:* (1) *Kein Defekt:* heute keiner, denn BossModReborn führt beide Funktionen; er träte mit der ersten
    Umbenennung ein und träfe jeden Zauber. (2) *Option falsch, 0 s war die sichere Seite:* Die Grenze schützt vor einem Zauber,
    den BossMods Weg abbräche; ohne Aussage entscheidet RSRs eigene Erkennung wie ohne BossMod. (3) *Ausgeliefert, und nichts
    ändert sich:* richtig, solange beide Funktionen da sind.
- *Schnittstelle unter neuem Namen* (A1593): BossModReborn benennt nach 7.5.8.39 jede seiner Funktionen um, von `BossMod.…` in
  `BossModReborn.…` (2d5577afa vom 26.12.2026, veröffentlicht mit 7.5.8.40), damit sie sich nicht
  mehr mit dem ursprünglichen BossMod überschneiden. Was RSR liest, bleibt unter dem neuen Namen mit gleicher Bedeutung; nur die
  Voreinstellungen entfallen („Bewegung über BossMods Voreinstellungen“).
  - *Im Kampf ohne Anpassung:* RSR verlöre mit der nächsten Fassung alle Vorhersagen auf einmal: Raidwides und Tankbuster erst ab ihrem
    Wirkbalken, keine Prüfung der Landepunkte, kein Halt vor Pyretic, kein Plan, keine Gattungen im Crucible. Zu sehen wäre nichts, weil
    „keine Aussage“ aussieht wie ein ruhiger Kampf.
  - *Was gilt:* RSR fragt je Bild, unter welchem der beiden Namen BossModReborn antwortet, und bindet alle Funktionen und das Ereignis des
    Plans neu, sobald der andere antwortet (`BossModIpc`). Antworten beide, gilt der neue Name: Unter dem alten kann das ursprüngliche BossMod
    antworten. Antwortet keiner, bleibt der letzte.
  - *Optionen:* (0) Nichts tun, bis Upstream den Namen ändert: Bis dahin fehlen die Vorhersagen. (A) Nur den neuen Namen binden: Sie fehlen
    heute, mit 7.5.8.39. (B) Den Namen einmal beim Laden wählen: Dalamud erneuert Plugins auch in der laufenden Sitzung, und RSR bliebe bis zu
    seinem nächsten Laden ohne Vorhersage. (C) Je Bild prüfen, bei Wechsel neu binden: Kosten zwei Abfragen je Bild. Es gilt (C).
  - *Funktionen gegen den Hauptzweig* (`check_bmr_contract.py`): Jede Funktion, die RSR bindet, muss dort angemeldet sein, unter einem der
    beiden Namen. Ausgenommen sind nur die Voreinstellungen, die es dort nicht mehr gibt. *Wogegen:* Benennt BossModReborn eine Funktion um,
    fällt ihre Vorhersage still aus, für jeden Job in jedem Kampf mit Modul. *Aufwand:* ein Abruf je Prüflauf im vorhandenen Skript.
  - *Falsifikation:* (1) *Kein Defekt:* mit 7.5.8.39 keiner, mit der nächsten Fassung alle Funktionen; am Quelltext beider Fassungen belegt.
    (2) *Option falsch, die neue Fassung kann noch anders heißen:* Dann antwortet keiner der beiden Namen, wie ohne Anpassung;
    `check_bmr_contract.py` hält Namen und Funktionen gegen den Hauptzweig und meldet es vor der Veröffentlichung. (3) *Ausgeliefert, und nichts
    ändert sich:* richtig, solange BossModReborn 7.5.8.39 oder älter läuft.
- *Spurzeilen:* je Freigabe eine (Grund, Aktion, Restzeit, Ort sicher), und je Episode eine, ob die Figur ging, während die
  Sperre hielt und BossMod gehen wollte – zugleich die Messung, nach der sich der Kanalbeginn richtet.

### Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause

*Was gilt (A880, A1339):* Wo die Bewegungssperre dich nicht hält – ohne die Option überall, mit ihr in jeder Gefahr, in
der sie freigibt („Zauber“ in „Bewegungssperre beim Wirken und die KI von BossMod“) –, beginnt RSR keinen Zauber, dessen
Beginn nach deinem eigenen Maß mehr kostet als bringt:
- *Vorlauf:* Erreicht dich ein Treffer, dem ein Schritt entgeht (RSRs Erkennung, `MovementLock.CertainDodgeableWithin`),
  oder liegt eine Fläche von BossMod auf deinem Ort (`MovementLock.SpotDangerIn`), misst RSR, wie viele Sekunden vor der
  Landung du losgehst. Ein Zauber beginnt nur, wenn der erwartete Verlust durch deine gemessenen Vorläufe dieser Sitzung
  kleiner ist als der Verlust durch einen Sofort-GCD (*Schwelle*); ohne Messung, wenn er vor der Landung endet. Eine Messung zählt erst, wenn der Treffer dich danach vor seiner
  Landung nicht mehr erreicht – ein Schritt aus anderem Grund lehrt nichts (A883). Gemessen wird nur an einer Landung,
  die vor dir liegt und die eine Uhrzeit fassen kann (A989): BossMod gibt einer Fläche ohne Zeitangabe
  `DateTime.MinValue` (schon aktiv; über die IPC rund −6,4·10¹⁰ s) und einer dauerhaften `DateTime.MaxValue` (dauerhafte
  Flächen, etwa auf dem dritten Brett des Crucible). Beide sind keine Landung, vor der du losgehen könntest; eine von
  ihnen warf am 28.11.2026 auf dem ersten Brett beim Messen eine Ausnahme (welche, zeigt die Spur nicht). Ob ein Zauber
  beginnt, entscheiden sie so: Die aktive Fläche hält ihn zurück, die dauerhafte nicht.
- *Durchgestandener Treffer (A1844):* Bleibst du bis zur Landung stehen, zählt der Treffer als einer, vor dem du nicht gehst, und er geht in den
  erwarteten Verlust mit null ein. Grund: Zählten nur die Treffer, vor denen du gingst, hielte RSR jeden Zauber so zurück, als gingst du immer, und
  sobald jeder gemessene Vorlauf verstrichen ist, hielte es ihn sicher zurück, obwohl gerade dann feststeht, dass du stehen bleibst. Landungen
  binnen eines GCD sind eine Messung, weil eine Entscheidung für einen Zauber alle trifft. Verschwindet die Gefahr vor der Landung (Wirken
  unterbrochen, Fläche verlegt) oder bist du tot, lehrt sie nichts. Der Hornruf (Konzept 01, B6) rechnet nur dann mit deinem Gehen, wenn du vor mindestens
  der Hälfte der gemessenen Treffer gingst. Modell (`cast_start_model.py`, 5 und 20 Messungen; Verlust je Entscheidung in Sekunden, ohne und mit Zählung):
  Bleibst du bei jedem zweiten Treffer stehen, sinkt er beim Zauber von 1,5 s von 0,36–0,40 auf 0,22–0,25, bei 2,5 s von 0,42–0,44 auf 0,36–0,37; bei 8 s und
  wenigen Messungen bleibt er gleich (höchstens 0,005 mehr). Gehst du immer, ändert sich nichts. Dein Anteil ist nicht gemessen; die Regel misst ihn selbst.
- *Pause:* Bricht dein Gehen einen Zauber, gilt bis zum nächsten vollständigen Zauber dieselbe Rechnung mit den Zeiten, die du
  in solchen Phasen stehst, ehe du wieder gehst; ein Halt über einen GCD oder durch einen ganzen Zauber zählt als einer, der keinen bricht. Ohne
  Messung wartet RSR nicht. Einen Zauber, den RSR selbst abbrach (`CancelCastUpdater`), zählt sie nicht als gebrochen
  (A883). BossMods KI hält dafür fest 0,5 s (`CastSettleHold`); hier ist es dein gemessenes Maß.
- *Schwelle (`MoveForecast.StartCostsMore`):* Geht er während des Zaubers los, ist die verstrichene Wirkzeit weg, und der
  Sofort-GCD folgt danach ohnehin; bleibt er stehen, kostet der Zauber nichts. Hält RSR ihn zurück, kostet das den
  Unterschied zum Sofort-GCD, höchstens einen GCD. Verglichen wird über alle Messungen, die noch vor dir liegen; ein
  Zauber gilt als sicher, sobald das Spiel ihn angenommen hat (das Gleitfenster misst RSR an deinen eigenen Zaubern).
  Wie viel ein Sofort-GCD gegen den Zauber wert ist, reicht von nichts verloren (Toxikon, Lilien mit ihrer
  Blüte) bis alles verloren (kein Sofort-GCD bereit). Der Verlust geht linear ein, deshalb entscheidet nur sein
  Mittel, und ohne Wissen über die Lage ist das die Hälfte eines GCD.
- *Eingabe:* Drückst du eine Bewegungstaste, sieht BossMod das vor der Bewegung der Figur (`Movement.IsMoveRequested`);
  ohne Sperre beginnt dann kein Zauber.
- *Nicht für eine Fähigkeit mit Wirkzeit, die zwischen zwei GCDs passt* (kürzer als ein GCD; in PvE nur die Kampfhörner,
  1 s): Der Vorlauf hält einen Zauber zurück, weil ein gebrochener den GCD und die verstrichene Wirkzeit kostet. Ein
  gebrochener Hornruf kostet nichts davon – der GCD rollt weiter, das Horn bleibt bereit –, ein zurückgehaltener lässt
  den Kampf ohne Begleiter. Laufen, Rückstoß, BossMods Wirkgrenze und ein Treffer vor dem Ende der Wirkzeit halten ihn
  weiter zurück (Konzept 01, B6, „Wo der Ruf ausbleibt“). Das Elixir in PvP (4,5 s) ist länger als ein GCD und bleibt
  unter der Regel.
Passt so kein Zauber, gehen die Sofortzauber (C6). Je gebrochenem Zauber eine Spurzeile „cast broken by moving“ mit
Aktion, Zeit im Zauber, gelerntem Vorlauf und gelernter Pause; je neuem Lernwert „move forecast“, für einen durchgestandenen
Treffer „move forecast: stood through a hit“ mit dem Anteil.

*Mit eingeschalteter Bewegungssperre* hält die Sperre dich, solange kein Zeichen einer Gefahr da ist; dort bricht dein
Gehen keinen Zauber, und die Regel hält keinen zurück. Gibt sie frei, bräche derselbe Zauber wie ohne Option, und die
Regel gilt.

*Seine Vorgabe (18.11.2026):* „wenn ich aus schadensflächen laufe, dann warte ich nicht bis zum letzten augenblick, ob ein
cast noch durchgeht. ebenso muss man für wechsel shinryu, herz und schwanz, für das weggehen vor eispfeilen oder das
sammeln im wasser oder das verteilen bei blitz sich halt bewegen. da ist sicherheit wichtiger als dmg.“ Daraus: RSR richtet
den Zauberbeginn nach seinem Gehen, nicht sein Gehen nach dem Zauber.

*Messung (Mitschnitt 17.11.2026, 108 eigene Abbrüche „Cancelled“, 58,3 s im Zauber, 26 in den ersten 0,25 s):* in den
4 s davor ein gegnerischer Zauberbeginn 34 (19,0 s), ein Wechsel der Anvisierbarkeit 25 (12,4 s; zum Teil nur ein
neu beschworener Begleiter), ein eigener Abbruch 18 (8,9 s), ein Kopfmarker 6 (4,5 s), nichts davon 25 (13,5 s). Darunter
zwei Wiederbelebungen (1,2 und 1,7 s) und eine Heilung. Die Zeile „Cancelled“ nennt keine Ursache: Darin stecken Brüche
durch Gehen, RSRs eigene Abbrüche (`CancelCastUpdater`) und Abbrüche, weil das Ziel unanvisierbar wurde [Schätzung: das
Spiel bricht einen Zauber dann selbst ab]. Die 58,3 s sind deshalb die Obergrenze des Verlusts durch Gehen, kein
gemessener Verlust. Die Einteilung nach dem, was in den 4 s davor geschah, trennt ein Gehen wegen einer Mechanik nicht vom
Zufall, denn im Bosskampf liegt vor fast jedem 4-s-Fenster ein gegnerischer Zauberbeginn [Schätzung]. Wie viele der 108
Abbrüche die Regel erreichen kann (erkannter ausweichbarer Treffer oder Fläche auf deinem Ort), ist nicht gemessen.

*Ohne Vorlauf und Pause* hielte der Zauberbeginn nur bei einem sicheren Treffer, der vor dem Ende des eigenen Zaubers
landet, bei BossMods Wurfzeitgrenze und bei sichtbarer Bewegung (`Player.IsMoving` erst, wenn sich der Ort geändert hat).
Wer früh geht, bräche damit jeden Zauber, der zwischen Ankündigung und Landung beginnt.

*Optionen:* (0) nichts – bis zu 58 s im Zauber verloren, darunter Wiederbelebungen. (1) feste Wartezeiten wie BossMod – feste
Werte, und sie passen nicht zu seinem Maß. (2) gelernter Vorlauf, gelernte Pause, Eingabe – gewählt. (3) Zauber an
Mechanik-Erkennung je Kampf (Marker, Phasenwechsel) – je Inhalt gebaut, und die Pause deckt den Wechsel ohne Erkennung.
*SWOT (2):* Stärke – weniger gebrochene Zauber, Sofortzauber statt verlorener Wirkzeit, sein Gehen bleibt ungehindert.
Schwäche – ein Zauber wartet, wo er ihn hätte zu Ende stehen können. Chance – lernt sich pro Spieler und Sitzung. Bedrohung – ein ungewöhnlich frühes Gehen verschiebt den Median kaum;
ohne Treffererkennung oder BossMod-Fläche (unbekannte Mechanik) greift nur die Pause.
*Warum der erwartete Verlust und nicht der Median (A1339):* Modell mit streuenden Vorläufen (Streuung 30 % und 60 %),
3 und 15 Messungen, Zaubern von 1,5, 2,5 und 8 s, Sofort-GCD mit 10, 50 und 90 % Verlust. Bei Zaubern bis 2,5 s liegen Median
und erwarteter Verlust gleichauf (im Mittel der drei Verluste höchstens 4 % Unterschied); dass der Median die Hälfte der
erreichbaren Brüche durchlässt, ist dort kein Fehler, weil ein zurückgehaltener Zauber ähnlich viel kostet. Bei der
Wiederbelebung von 8 s spart der erwartete Verlust 15 bis 22 % (Verlust des Sofort-GCD 50 %), denn dort kostet ein Bruch bis
zu sieben Sekunden. Der längste gemessene Vorlauf als Schwelle kostet bei Zaubern bis 2,5 s bis gut zum Doppelten
(`cast_start_model.py`).
*Gegenthesen:* (a) kein Defekt – Abbrüche sind der Preis seiner Spielweise: widerlegt, der Preis fällt in der Wirkzeit an,
die ein Sofortzauber gefüllt hätte. (b) Option falsch – der Vorlauf sperrt Heilungen in Not: Er hält nur Zauber mit
Wirkzeit zurück; Fähigkeiten und GCDs ohne Wirkzeit (Lilien, eukratische Heilungen, Zauber unter Lightspeed) gehen weiter.
Hat ein Heiler keine davon bereit, wartet die Heilung mit Wirkzeit bis nach seinem Schritt. Dieser Preis fällt nur an, wo
er den Zauber zu Ende gestanden hätte; ging er, wäre eine begonnene Heilung gebrochen und hätte ebenfalls nicht geheilt.
Teilweise widerlegt; der Rest ist die Schwäche im SWOT. (c) Ausgeliefert, und nichts ändert sich – die
Abbrüche ohne erkannten Treffer: Für sie greift die Pause; die Zeile „cast broken by moving“ zeigt den Rest.
*Vorhersage:* je Kampf weniger Zeilen „cast broken by moving“ mit gelerntem Vorlauf als in den ersten Kämpfen derselben
Sitzung ohne Lernwert (Vorlauf „ohne Messung“), bei gleichem Inhalt; jede solche Zeile trägt den gelernten Vorlauf.
Verglichen wird nur mit Zeilen „cast broken by moving“, nicht mit den Abbrüchen „Cancelled“ eines Mitschnitts: Diese
enthalten RSRs eigene Abbrüche und Abbrüche aus anderem Grund, und der Vergleich wäre auch ohne Wirkung der Regel
erfüllt.

Einen laufenden Zauber bricht BossMod selbst nur bei Blick- und Pyretisch-Mechaniken ab (`ForceCancelCastMechanic`,
`Plugin.cs` mit `CancelCastTweak`); der zweite Abbruchweg in `CancelCastUpdater` hängt an „Use BossModReborn's timeline
for proactive mitigation" (Upstream f72a0a93e).

**Wie BossMods KI mit einem Zauber umgeht** (BossmodReborn 27be422, 05.11.2026, Werkzeugquelle):
- Sie sieht jeden Zauber, auch RSRs, an der Aktionsanforderung (`ActionManagerEx.UseActionDetour`,
  `MoveMightInterruptCast`).
- Mitten im Zauber geht sie nur, wenn ihr Spielraum nicht mehr bis zum Gleitfenster reicht: Spielraum ≤ Restwirkzeit
  − 0,5 s (`AIController.Update`, `mustMoveNow`). Der Spielraum ist die kleinste Zeitreserve auf ihrem Weg, bevor dort eine
  verbotene Fläche aktiv wird (`ThetaStar.PathLeeway`), abzüglich einer Sekunde je Landung (`ActivationTimeCushion`, in 27be422 und
  7.5.8.40 gleich) und 0,1 s; er misst Gefahr. Einem Anführer oder Ziel folgt sie im Zauber
  nicht.
- Sonst wartet sie und geht los, sobald das Spiel die Antwort auf den Zauber hat (`MoveMightInterruptCast = false` bei der
  eigenen Aktionswirkung). Ab dann bricht Bewegung den Zauber nicht mehr: das Gleitfenster („at this point cast can't be
  cancelled - this is the start of the slidecast window", `CastInfo.ResponseSourceSequence`, FFXIVClientStructs 0adb2e5,
  06.11.2026), nach BossMods und RSRs Kommentaren rund 0,5 s vor dem Ende des Balkens.
- Kanäle ohne Zauberbalken kennt sie nicht (`MoveMightInterruptCast` gilt nur bei laufender Wirkzeit): Während eines
  Kanals geht sie zu jedem Ziel, auch nur um nachzurücken, und jeder Schritt beendet ihn („Effect ends upon using another
  action or moving (including facing a different direction)“); eine Drehung beendet ihn ebenso. Diesen Satz tragen in seinen Jobs Waffengang (Passage of Arms, 18 s), Flammenwerfer (10 s),
  Tanzimprovisation (15 s), Numinosum (Collective Unconscious, 18 s) und Meditieren (Meditate, 15 s), dazu beim Blaumagier
  Apokalypsis, Phantom Flurry und Chelonian Gate und in Sonderinhalten Fixed Sign und Banner of Solemn Clarity
  (ActionTransient, Suche „or moving", xivapi v2, 07.11.2026).
- Nach einem Gang, der einen Zauber bricht, hält sie neue Zauber zurück, bis die Figur eine halbe Sekunde steht
  (`CastSettleHold`, als `HoldCasts` veröffentlicht) – gegen die Schleife aus Wirken und Abbrechen mit einer fremden
  Rotation wie RSR.
- Ohne Modul legt sie ihre Karte um den Spieler (`AIHintsBuilder`, Mitte = Position des Spielers); verboten ist sein Ort
  dann nur durch eine Fläche, nicht durch den Kartenrand.
- Ihr Gehen sieht RSR als `Movement.IsMoving` (erzwungene Bewegung oder zurückgehaltene Zauber). Mit dem Bewegungsmodul
  ihrer Autorotation (`NormalMovement`, Wirkstrategie „Leeway") meldet sie den Spielraum vorab als Wurfzeitgrenze, und
  ihre eigene Rotation beginnt keinen längeren Zauber (`ActionQueue`, `candidate.CastTime > hints.MaxCastTime`). Ab 7.5.8.40 gilt das mit
  der Einstellung „Cast while there's time to reach safety“ von „Casting while moving“; ab Werk steht sie auf „Leave it to the
  rotation“. Dort wie mit der klassischen KI davor ist die Grenze unbegrenzt, oder null, solange sie Zauber zurückhält, ein Rückstoß ansteht oder der Spieler
  eine Bewegungstaste drückt (`AIHintsBuilder.Update`).
- Ob die Sperre des Spiels auch BossMods Gehen anhält, steht in keiner Quelle. Abgeleitet: BossMod ersetzt die Eingabe des
  Spielers in der Gehfunktion (`MovementOverride`), und dieselbe Sperre hält diese Eingabe an (Schluss, nicht gemessen; die
  Spurzeile misst es). Gemessen wird im Kanal: Steuert BossMods KI die Figur zu einem Ziel (`AI.IsNavigating`,
  `AI.NaviTargetPos`), hält die Sperre, drückt der Spieler keine Bewegungstaste und kommt die Figur dem Ziel der KI dennoch
  näher, dann hält die Sperre die KI nicht an. Stand sie dagegen länger als einen GCD still, während die KI steuerte, hält
  sie; die jüngste Messung gilt. `Movement.IsMoving` taugt dafür nicht: BossModReborn meldet damit eine gewünschte
  Bewegung oder zurückgehaltene Zauber (`hints.ForcedMovement != null || hints.HoldCasts`, 2087153c2), auch wenn die KI
  nicht geht, und eine Verschiebung durch den Gegner – ein Rückstoß im Kanal – ist kein Schritt der KI (A725).

**Was ohne diese Regel im Kampf geschähe, mit Option und KI:**
1. *Treffer mitten im Zauber.* Ein Weißmagier ohne Spontaneität beginnt Wiederbeleben (8 s, Aktion 125); nach 3 s
   erscheint unter ihm eine Fläche, die 3 s später landet, 1 s Weg hinaus. Der Spielraum (rund 0,9 s mit der Reserve) reicht nicht bis zum
   Gleitfenster (in 4,5 s); die KI will sofort gehen, die Sperre hält, der Treffer landet mit der Wiederbelebung noch im
   Wirken.
2. *Losgehen im Gleitfenster.* Ein Schwarzmagier wirkt 2,5 s; nach 1 s erscheint eine Fläche, die bei 3,2 s landet, 1 s Weg
   hinaus. Der Spieler, der mit der Hand geht, geht im Gleitfenster (bei etwa 2,0 s) los und wäre bei
   3,0 s draußen. Die Sperre hält bis zum Ende des Balkens; draußen erst bei 3,5 s, nach dem Treffer. So trifft ihn jede Fläche,
   der er erst im Gleitfenster ausweicht und für die der Rest des Balkens fehlt. BossMods KI wartet hier nicht bis zum Gleitfenster: Mit ihrer
   Reserve bleiben ihr 0,1 s, und sie will wie in Fall 1 sofort gehen.
3. *Kanal.* Ein Paladin hält Waffengang für einen angekündigten Raidwide; der Boss rückt, die KI will nachrücken – die
   Sperre hält, Waffengang bleibt (gewollt). Erscheint eine Fläche unter ihm, hält die Sperre ihn ebenso.
4. *Zauberbeginn gegen die Wurfzeitgrenze*: Mit dem Bewegungsmodul meldet BossMod etwa 1,2 s bis zum nötigen
   Gehen, und RSR beginnt trotzdem einen Zauber von 1,5 s. Ohne Sperre bricht der Gang ihn ab, mit Sperre hält sie den
   Spieler über seinen Spielraum hinaus.

Ohne KI steuert der Spieler selbst; die Sperre hält auch ihn bis zum Ende des Balkens, und das Gleitfenster bleibt
ungenutzt, es sei denn, er drückt die Taste. Ohne die Option läuft die KI ohnehin, und RSR beginnt im Laufen keinen
Zauber.

Daedalus kam an dieselbe Stelle mit einer eigenen Pause (`AI.PauseMovement`), die BossMods Ausweichen für den ganzen Zauber
anhielt: Ein Heiler starb mitten in der Wiederbelebung (Feldnotiz 02.08.2026, `ResurrectionModule`; Daedalus c4a788f,
05.11.2026, Werkzeugquelle). Seitdem gibt Daedalus die Pause frei, sobald ein Schaden oder eine Fläche vor dem Ende des
Zaubers liegt („a dead cast beats a dead toon", `CastMovementHoldService`), und beginnt eine harte Wiederbelebung nicht
auf unsicherem Boden.

**Warum diese Regel – und warum sie keine Entscheidung braucht:**
- *Eine Freigabe im Zauber kostet nichts, solange niemand geht.* Die KI wartet im Zauber, solange ihr Spielraum reicht; der
  Spieler geht nur mit seiner Hand. Deshalb gibt die Sperre im Zauber bei jedem Gefahrenzeichen frei, auch bei unsicheren
  (ein Ort, den BossMod vorsichtig verbietet; ein Treffer, den RSRs Erkennung für ausweichbar hält), und gibt das
  Gleitfenster frei, in dem nichts den Zauber mehr bricht.
- *Ein Zauberbeginn wird nur nach sicheren Zeichen gesperrt:* Gehen in Gefahr, BossMods Wurfzeitgrenze, und ein Zauber
  aus RSRs Erkennung, der dich erreicht, ein lebendes Mitglied auslässt und vor dem Ende des eigenen Zaubers landet
  (`MovementLock.CertainDodgeableWithin`): Dort müsstest du im Zauber gehen oder den Treffer nehmen; RSR wirkt
  stattdessen sofort, und passt kein Zauber mehr, greifen die Sofortwege aus C6. Ein Zauber, der alle erreicht, sperrt
  nicht – so sperrt ein ungelernter Raidwide keine harte Heilung genau vor sich (A650). Allein, ohne ein Mitglied zum
  Vergleich, bleibt es bei BossMods Zeichen.
- *Geht BossMod mitten im Zauber, gibt die Sperre nach.* BossMod geht dort nur, wenn sein Ziel sonst unerreichbar wird
  (`mustMoveNow`); es kennt Weg, Spielraum und Ziel, RSR nicht. Nach dem Abbruch hält BossMod neue Zauber zurück, bis die
  Figur steht (`CastSettleHold`), RSR wirkt bis dahin nicht (`BMRIsMoving`) – keine Schleife.
- *Im Kanal kostet eine Freigabe den Kanal,* weil die KI ihn nicht kennt und sofort geht. Deshalb hält die Sperre dort,
  bis Gehen nötig wird: bis BossMods Spielraum auf dem eigenen Weg null ist. Ohne ihn
  (klassische KI vor 7.5.8.40) gibt sie frei, wie „Kanäle“ (*Mit gehender KI*) es beschreibt; der Kanal verliert dann die Zeit bis
  zur Fläche. Ohne gehende KI gibt sie frei wie im Zauber.
- *Schutzkanal gegen Tank:* Bleibt der Tank in der Fläche, nimmt er den Treffer. Geht er, verliert die Gruppe die
  Minderung nur für einen Treffer, der nach dem Ablauf des liegenden Arms Up landet („Kanäle“). Die Lösung nimmt beides mit: Hat der Paladin eine andere Gruppenminderung bereit (Heiliger Quell,
  Reflexion), geht er, und RSRs Flächenabwehr setzt sie für denselben Treffer. Nur ohne Ersatz entscheidet seine Regel
  „Sicherheit der Gruppe geht vor, gewichtet mit der Wahrscheinlichkeit" zur Laufzeit: Halten nur, wo die Minderung ein
  Leben rettet (ein gedecktes Mitglied in der kritischen Klasse, das ohne die 15 % stirbt und mit ihnen nicht) und der Tank nicht selbst
  in Not ist. Beispiel: Paladin mit Waffengang für einen Raidwide in 4 s, eine Fläche unter ihm in 2 s, hinter ihm ein
  Heiler mit 25 % LP und Arms Up. Geht er nach 2 s, liegt Arms Up noch 2 bis 5 s, und der Raidwide 2 s später trifft den Heiler
  gemindert: Er geht. Kommt der Raidwide erst 6 s nach der Fläche, trägt es nicht mehr. Dann entscheidet das Band: Mit h LP überlebt
  der Heiler ohne Waffengang einen Treffer D < h, mit ihm D < h/0,85 ≈ 1,18·h. Bei 25 % LP rettet Waffengang ihn also
  nur vor einem Treffer zwischen 25 % und 29,4 % seiner maximalen LP; darüber stirbt er trotzdem, darunter überlebt er
  ohnehin. Nur bei einem gemessenen Treffer in diesem Band bleibt der Paladin und nimmt die Fläche.
- *Heilkanäle und Meditieren:* Die Gründe stehen bei der Regel je Kanal („Kanäle“).
- *Die übrigen Kanäle ab Werk an:* Wer einen Kanal laufen lässt, will dort stehen, denn ein Schritt beendet ihn; die Sperre
  nimmt der KI das Nachrücken, gibt bei Gefahr frei und bei der Löse-Taste. Hält RSR keine weitere Aktion zurück, endet der
  Kanal mit ihr und die Sperre mit ihm.
- *Was die Option selbst bleibt:* „Lock movement while casting" an heißt auch, dass RSR einen Spieler, der mit der Hand
  geht, für einen Zauber anhält. Ob er das will, ist seine Spielweise: Sein absichtlicher Schritt und der Schritt, den die
  Sperre verhindern soll, sind dieselbe Eingabe, keine Konstruktion trennt sie. Deshalb bleibt sie eine Option, ab Werk
  aus wie bei Upstream. An der Sicherheit kostet sie den Paladin unter den Bedingungen von „Waffengang hält in Gefahr“:
  Er bleibt in einer Fläche. Eine Mechanik, die das Spiel mit keinem Zeichen ankündigt, das RSR lesen kann – kein Marker,
  kein Zauber, kein Zustand, keine Fläche von BossMod, etwa ein Stellungswechsel, den nur die Kampfkenntnis verlangt –,
  erkennt sie nicht; dort bleibt die Löse-Taste.
- *Warum jeder Marker, nicht nur ein gelisteter (A1338):* Gemessen in 27 Mitschnitten: Von 687 Kopfmarkern auf ihm
  stehen 538 in keiner Liste, und die Liste fürs Verteilen traf drei. Ob ein Marker Sammeln, Verteilen oder Wegtragen
  meint, braucht die Sperre nicht zu wissen: Jeder verlangt einen Platz, und die Freigabe zwingt niemanden zum Gehen.
  *Warum bis zum Treffer, nicht fünf Sekunden:* 562 der 687 hatten binnen 25 s einen Treffer, davon 326 bis 5,2 s nach dem
  Marker, 132 zwischen 5,2 und 10 s und 104 später; RSR führt einen Marker auf einem Spieler sonst fünf Sekunden, und
  die Sperre hielte ihn in 236 Fällen kurz vor dem Treffer wieder fest. Für den Marker eines anderen, zu dem du zum Sammeln gehst, gilt
  dieselbe Mechanik und deshalb dieselbe Dauer. Ob der erste Treffer jeweils der des Markers war, ist nicht ausgezählt.
  *Warum ein Treffer auf alle nach seinem Ziel zählt:* Gezählt am 01.01.2027 in 37 Mitschnitten an 6.589 Markern der Gruppe, denen ein
  Treffer folgte, traf der erste in 1.223 Fällen jedes lebende Mitglied. Zählte er nie, bliebe die Sperre danach im Mittel (Median) noch
  47 s offen, denn auch ein Sammeln trifft alle. BossModReborn löst einen Sammelmarker ebenso über das Ziel der Aktion auf
  (`StackSpread.cs`, 7.5.8.40); ein Sammeln, das der Gegner auf sich selbst wirkt, erkennt das Ziel nicht, dort bleibt die Sperre bis zum
  nächsten Treffer offen, wie beim Marker ohne Treffer.
  *Optionen:* (0) nichts – der Optionstext trügt bei fast jedem Verteilen. (1) die Listen ergänzen – je Inhalt gepflegt,
  und jeder neue Kampf beginnt ohne Eintrag. (2) jedes Zeichen des Spiels – gewählt. (3) die Sperre ganz aufheben,
  solange BossMod kein Modul hat – nähme ihr den Zweck in jedem Rudel.
  *Preis:* Wer mit gedrückter Bewegungstaste spielt und sich von der Sperre für jeden Zauber anhalten lässt, läuft
  während der Freigabe weiter, und RSR beginnt dann keinen Zauber. Das trifft auch Marker anderer, die ihn nichts
  angehen; ein Tankbustermarker auf einem anderen zählt deshalb nicht. Der Schaden eines Zaubers wiegt weniger als ein
  Verteilen, in dem er steht (seine Vorgabe vom 18.11.2026).
  *Gegenthesen:* (a) kein Defekt, Marker führt RSR schon: nur Sammelmarker aus zwei Listen und drei Verteilmarker,
  gemessen 68 der 687. (b) Option falsch, die Sperre ist mit so vielen Zeichen nie zu: Zwischen den Markern hält sie wie
  vorher; Rudel und die meiste Zeit eines Bosskampfs tragen keinen. (c) ausgeliefert, und nichts ändert sich: Er spielt
  ohne die Option (Konfiguration vom 16.12.2026); bei ihm ändert sich nichts, solange er sie nicht einschaltet.

**Abwägung der gewählten Bauart im Kampf (SWOT):**
- *Stärke:* Ein Zauber oder Kanal bricht nicht mehr am Nachrücken der KI (Fall 3: Waffengang bleibt für den Raidwide);
  bei jedem Zeichen von Gefahr am eigenen Ort gibt die Sperre im Zauber frei, und das Gleitfenster bleibt nutzbar (Fälle
  1 und 2); vor einem sicheren Zeichen beginnt RSR keinen Zauber, sondern wirkt sofort (Fall 4).
- *Schwäche:* Bei einem Stellungswechsel, den kein Zeichen des Spiels ankündigt, hält ihn die Sperre bis zum Gleitfenster, beim
  Wiederbeleben bis zu 7,5 s, beim Rotmagier und Blaumagier bis zu 9,5 s, wenn er nicht die Löse-Taste drückt. Der Optionstext darf deshalb nur
  versprechen, was erkannt wird: Sie gibt frei, wo BossMod oder das Spiel eine Gefahr an deinem Ort zeigt, und die Löse-Taste gibt immer frei.
  Ein Kanal mit der klassischen KI vor 7.5.8.40 verliert die Zeit bis zur Fläche; der Paladin bleibt unter den Bedingungen von
  „Waffengang hält in Gefahr“ in einer Fläche.
- *Chance:* Mit BossMods Spielraum auf dem echten Weg hält die Sperre einen Kanal, bis Gehen nötig wird; die Spurzeilen je Freigabe und je Episode zeigen, wo sie greift.
- *Bedrohung:* Hält die Sperre des Spiels BossMods Gehen nicht an (tragende Annahme dieses Abschnitts), bleibt nur der
  Nutzen für den Spieler ohne KI. Fehlt nach einer Umbenennung nur die Auskunft zum eigenen Ort, gibt die Sperre früher frei, nie später;
  fehlen auch die zwei gröberen (Ort erlaubt, früheste Fläche), sieht sie BossMods Flächen nicht und hält, bis RSRs eigene Erkennung oder ein
  Marker etwas findet (*Gegenthesen*, 2 (e)). `check_bmr_contract.py` meldet eine Umbenennung vor der Veröffentlichung.
- *Bilanz:* Die Stärke überwiegt dort, wo Zauber brechen – Wiederbelebung, harte Heilung, Kanäle –, und ihr Preis trifft
  nur die Lagen der Schwäche, die der Spieler mit der Löse-Taste beendet. Weil sein absichtlicher Schritt und der
  verhinderte dieselbe Eingabe sind, bleibt sie eine Option, ab Werk aus (*Was die Option selbst bleibt* in diesem
  Abschnitt).

**Verworfen:**
- *A, so lassen:* Fälle 1 und 2 treffen; ohne KI steht der Spieler in der Fläche fest.
- *B, die ganze Sperre weicht der KI* (A595): opferte jeden Kanal dem Nachrücken (C169).
- *P-Ort, Zauberbeginn nach BossMods Flächen* (Daedalus `MechanicCastGate`): rechnet mit der frühesten Fläche überhaupt und
  sperrt vor jedem Raidwide.
- *Daedalus' Freigabe* (Fläche oder Schaden irgendwo im Fenster Restwirkzeit + 1,5 s): gröber als BossMods eigene
  Entscheidung.
- *V, der Wert eines Zaubers gegen den Treffer:* BossMods Flächen tragen keinen Schaden, und ein gelernter Schaden sagt
  nichts über Verwundbarkeit und andere Folgen.
- *Mit der klassischen KI bis zur Fläche minus Weg halten:* Der Weg ist dort nur die Gerade zum Ziel; BossMods echter Weg
  um andere Flächen ist länger, und ein zu kurz geschätzter Weg ließe die Figur in der Fläche. Ab 7.5.8.40 nennt
  BossMod den Spielraum auf dem echten Weg selbst.
- *Die KI über BossModReborns Pause anhalten* (`AI.PauseMovement`): Ab 7.5.8.40 gilt die Pause befristet und nur für das Plugin, das sie setzt;
  davor wurde sie gespeichert. Verworfen ist sie trotzdem: Solange die KI pausiert, plant sie keinen Weg und meldet keinen Spielraum, und
  RSR verlöre genau das Zeichen, nach dem es freigibt. Damit hielte die Pause auch das Ausweichen an – so starb Daedalus' Heiler. RSR misst stattdessen, ob die Sperre des Spiels die KI anhält,
  und beginnt sonst keinen Kanal, den die KI sofort bräche.
- *Eigene Häkchen für Fixed Sign und Banner of Solemn Clarity:* Eureka und Bozja liegen nicht in seinem Profil (erfasst).

**Gegenthesen:**
- *1 – kein Defekt:* Hält die Sperre BossMods Gehen gar nicht an, ändert die Freigabe für die KI nichts; Gleitfenster und
  Gefahr helfen dem Spieler ohne KI trotzdem. Die Messung erkennt es und hält dann keinen Kanal mehr für die KI offen.
- *2 – Regel falsch:* (a) „Wer in der Fläche steht, will fertig wirken" – die Freigabe zwingt niemanden zu gehen. (b) „Eine
  fast fertige Wiederbelebung ist mehr wert als der Treffer" – BossMod geht nur, wenn es bis zum Treffer nicht mehr ins
  Gleitfenster reicht; tötet der Treffer den Heiler, ist auch die Wiederbelebung verloren. (c) „Der Tank sollte nie in der
  Fläche bleiben" – er bleibt nur ohne Ersatzminderung und nur, wo ein gefährdetes Mitglied ohne Waffengang stürbe und er
  selbst nicht in Not ist. (d) „BossMods Spielraum ist zu knapp" – er enthält gut eine Sekunde Reserve; die
  Freigabe fällt im selben Bild, in dem er null wird. (e) „Die Schnittstelle ändert sich" – fehlt die Auskunft zum eigenen Ort, gilt die
  früheste Fläche überhaupt, und die Freigabe kommt früher. Fehlen beide, bleibt RSRs eigene Erkennung.
- *3 – ausgeliefert, und nichts ändert sich:* ohne Option (ab Werk aus) oder ohne Fläche. Die Spurzeilen zeigen, ob und
  wie oft die Regel greift.

*Vorhersage:* In einer Sitzung mit Freigabezeilen der Bewegungssperre zeigt keine Episodenzeile, dass die Figur ging,
während die Sperre hielt und BossMod gehen wollte; und trifft ihn im ACT-Mitschnitt in einem eigenen Zauber eine Fläche
(Zeile 20 des eigenen Zaubers, Zeile 21/22 der Fläche vor seinem Ende), steht in der Spur davor eine Freigabezeile für
diesen Zauber. Widerlegt ist die Bauart durch eine Episodenzeile mit gehender Figur – dann hält die Sperre des Spiels
die KI nicht – oder durch einen solchen Treffer ohne vorherige Freigabezeile; ein Treffer nach einer Freigabe, in dem er
stehen blieb, widerlegt sie nicht, weil die Freigabe niemanden zum Gehen zwingt.

### Anforderungen und tragende Annahmen (Bewegungssperre, Zauberbeginn)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“); Optionstext (bindet; seine Zusage gilt der erkannten Gefahr, *Schwäche*) | Die Sperre hält nie, solange BossMod eine Fläche auf deinen Ort legt oder RSR einen Treffer sieht, dem nur ein Schritt entgeht, oder ein Marker oder ein ablaufender Zustand eine Mechanik ansagt; die Löse-Taste gibt sie immer frei | „Bewegungssperre beim Wirken und die KI von BossMod“, *Zauber* | A649 bis A652, A1338 | Spurzeile je Freigabe (*Spurzeilen*) |
| dieselbe | Ein Kanal hält gegen die KI nur, bis Gehen nötig wird; Waffengang hält in Gefahr nur unter seinen Bedingungen | *Kanäle* | A649 bis A652 | Spurzeile je Freigabe |
| dieselbe | Kein Kanal aus der Liste beginnt, wenn ein Schritt ihn beendete, bevor er etwas trägt | *Kanalbeginn* | A649 bis A652 | Spurzeile je Episode, ob die Figur ging, während die Sperre hielt |
| Seine Vorgabe vom 18.11.2026 („da ist sicherheit wichtiger als dmg“) | Wo die Bewegungssperre dich nicht hält, beginnt kein Zauber, dessen erwarteter Verlust durch dein Gehen größer ist als der durch einen Sofort-GCD (ausgenommen eine Fähigkeit, deren Wirkzeit zwischen zwei GCDs passt: ihr Abbruch kostet keinen GCD); nach einem gebrochenen Zauber dieselbe Rechnung mit deinen Pausen | „Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause“ | A880, A883, A989, A1339 | „cast broken by moving“, „move forecast“; *Vorhersage* dort |

**Tragende Annahmen**
- Die Sperre des Spiels hält auch BossMods Gehen an (Schluss aus `MovementOverride`, nicht gemessen). Prüft: die
  Spurzeile je Episode; hält sie die KI nicht, beginnt RSR keinen Kanal mehr, den die KI sofort bräche.
- Arms Up dauert 5,0 s ab jeder Erneuerung (529 Meldungen in 27 Mitschnitten; das Spielblatt nennt keine Dauer). Für das
  Halten liest RSR die Restzeit am Mitglied; nur der Kanalbeginn stützt sich auf den Wert.
- Deine gemessenen Vorläufe trennen ein Gehen wegen einer Mechanik hinreichend vom Zufall [Schätzung]. Prüft: die
  *Vorhersage* des Zauberbeginns.
- Ein Sofort-GCD kostet im Mittel die Hälfte eines GCD gegen den Zauber (Mitte zwischen den Grenzen, nicht gemessen).
  Stimmt sie nicht, verschiebt sich die Schwelle; bei Zaubern bis 2,5 s ändert das im Modell wenig.

## Bewegung über BossMods Voreinstellungen

Zwei Bewegungen von RSR laufen über BossMod, bis 7.5.8.39 über eine Voreinstellung, danach über seine KI: die Positional-Bewegung der Nahkämpfer (Konzept 02,
B2b) und die Bewegung zum Ende eines tödlichen Zählers („Tödlicher Zähler: BossMod führt dich zur Heilung“). Beide
fragen über dieselbe Stelle (`BossModMove`), ob BossMods KI selbst geht und ob eine fremde Voreinstellung aktiv ist oder die Bewegung angehalten wurde.

**Die KI in diesem Kampf.** BossMod meldet nur, ob seine KI gerade ein Ziel hat (`AI.IsNavigating`); ihr Ziel gibt es
nur bei eingeschalteter KI (`AIManager.Beh`, sonst kein `AIBehaviour`). Zwischen zwei Zielen meldet sie keines. Deshalb
gilt die KI ab ihrem ersten Ziel im Kampf bis zu seinem Ende als gehend, für beide Bewegungen über dieselbe Prüfung
(`BossModMove`, A990). Grund: Sonst öffnete die Positional-Bewegung in jeder solchen Lücke und schlösse 20 bis 50 ms
später wieder (seine Spur vom 23.11.2026, 17:37:20). Preis: Schaltet er sie mitten im Kampf ab, bewegt RSR erst im
nächsten.

**BossModReborn nach 7.5.8.39: RSR schaltet die KI für das Fenster ein** (2d5577afa vom 26.12.2026, veröffentlicht mit 7.5.8.40; A1593, A1614).
BossMod ersetzt seine Voreinstellungen durch Einstellungen seiner KI (`AIConfig`) und streicht alle Funktionen `Presets.…`. Dafür sagt es,
ob die KI eingeschaltet ist (`AI.IsEnabled`), lässt sie schalten (`AI.SetEnabled`) und nimmt Einstellungen befristet an, je Plugin
einzeln und nie gespeichert (`Config.SetTemporary`, `Config.ClearTemporarySetting`).
- *Was gilt:*
  - Ist die KI aus, setzt RSR für die Dauer des Fensters seine befristeten Werte und schaltet sie ein; am Ende schaltet es sie aus und
    nimmt die Werte zurück. Beide Bewegungen laufen über dieselbe Stelle (`BossModMove`), und nur eine hält die KI; beginnt der Zähler,
    fällt sie an ihn.
  - *Positional:* Bewegungsart „Positional only“, gewünschte Seite die des GCD, eigene Aktionen der KI aus. In dieser Bewegungsart geht die
    KI nur in Nahkampfreichweite, nur bis in die Seite, nur um dein Ziel und nicht, solange du in einer Fläche stehst; sie weicht nicht
    aus und folgt niemandem. Damit ist die Bewegung kleiner als über die Voreinstellung, die daneben auswich.
  - *Tödlicher Zähler:* Bewegungsart „Full“, eigene Aktionen aus, dazu alles aus, was dich an einen anderen Ort zöge: Folgen eines
    Mitglieds oder deines Ziels, Nähe zu Ziel oder Rolle, Ley Lines, Positional, fester Platz, Reichweite vor Sicherheit. Damit entscheidet
    allein das Modul, wo du stehst. Ein von dir eingestellter fester Platz ließe dich sonst am Zähler sterben, denn zu ihm geht die KI, ohne
    die Zonen des Moduls zu lesen; „deinem Ziel folgen“ wiegt leichter als die Heilung und ist nur zur Vorsorge aus. Lehnt BossMod einen dieser Nebenwerte ab (ein anderer Name), geht es
    trotzdem; nur Bewegungsart und, bei Positionals, die Seite sind Bedingung.
  - Ist die KI schon an, gehört sie dir oder einem anderen Plugin: RSR schaltet sie weder ein noch aus. Läuft ein tödlicher Zähler, setzt es die
    befristeten Werte des Zählers aber auch dann und nimmt sie danach zurück; sonst führte sie dich zu deinem festen Platz statt zur
    Heilung. Bis dahin beginnt RSR keinen Zauber, solange sie geht, wie auf seinem eigenen Weg; Ziele und Sprint wählt sie für diese Zeit
    nicht. Ist ihre Bewegung angehalten oder lief derselbe Zähler in diesem Gebiet zweimal ab, bleiben deine Werte unberührt. Das liest RSR jetzt unmittelbar, statt es aus ihren
    Zielen zu schließen; die Regel „Die KI in diesem Kampf“ gilt nur für die Fassungen davor. Die Bewegungsart „Full“ gehört zu den Werten des
    Zählers; bei einer Fassung mit Voreinstellungen stellt RSR nur sie um, wenn „Positional only“ steht („Tödlicher Zähler: BossMod führt
    dich zur Heilung“).
  - Ist BossMods Bewegung angehalten (`AI.IsMovementPaused`), öffnet RSR nichts und nennt den Grund.
  - Die Bewegung in die Seite verlangt, dass der GCD deinem gewählten Ziel gilt: BossMod liest das Ziel vom Client, nicht von RSR, und
    führte dich sonst um einen anderen Gegner. Das gilt für jede Fassung von BossMod.
  - Lehnt BossMod die Bewegungsart oder die Seite ab (ein anderer Name in einer neuen Fassung), endet die Bewegung in die Seite für
    dieses Ziel (A1672). RSR fragte sonst in jedem Bild erneut, schaltete dabei Werte um und füllte die Spur.
- *Optionen:* nichts tun (beide Bewegungen fallen mit der nächsten Fassung weg; der Zähler tötet wie unter N); die KI dauernd einschalten
  (deine Wahl, nicht die von RSR); Bewegungsart „Full“ auch für Positionals (weicht im Fenster aus und folgt dem Ziel: mehr Bewegung als
  gewollt); je Bewegung die passende Bewegungsart – gewählt.
- *Preis:* In „Positional only“ endet der Schritt, sobald du in der Seite stehst, also näher an der Kante als mit dem Puffer von 0,5 y.
  Dreht sich das Ziel danach, geht die KI nach, solange das Fenster offen ist. Schaltest du die KI in einem Fenster selbst aus und wieder
  ein, schaltet RSR sie am Fensterende aus. Ein Abklingplan in BossMod, der die Bewegung sperrt, sperrt auch diese.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt, ohne `Presets.…` antwortet BossMod keiner der beiden Bewegungen. (2) *Option falsch* – „die KI
  bleibt nach dem Fenster an“: RSR schaltet bei jedem Schließen aus, auch bei Tod, Gebietswechsel und Entladen; nach einem Absturz des
  Spiels ist sie aus, weil BossMod ihren Zustand nicht speichert. (3) *Ausgeliefert, und nichts ändert sich:* solange 7.5.8.39 oder älter
  läuft; dort gilt der Weg über die Voreinstellung unverändert.
- *Tragende Annahme:* Die Schnittstelle des Hauptzweigs (gelesen am Stand 5fba58d03, 28.12.2026) kommt so in die Veröffentlichung.
  `check_bmr_contract.py` hält jede gebundene Funktion und jeden Namen dieser Einstellungen dagegen, weil eine umbenannte Einstellung sonst
  erst im Kampf auffällt. Lehnt BossMod eine Bedingung ab, nimmt RSR alles zurück, schreibt den Grund in die Spur, und es gilt N.

**BossModReborn ab 7.5.8.16: Voreinstellungen laufen über die KI** (6489ec632, veröffentlicht 12.12.2026; A1054).
- *Was sich in BossMod änderte:*
  - Die Module einer Voreinstellung führt nur noch die KI aus (`AIPresetModules`, aufgerufen aus `AIManager.Update`, das
    ohne eingeschaltete KI sofort endet). `NormalMovement` bewegt nicht mehr selbst; seine Spuren – Ziel, Abstand,
    Puffer – liest die KI.
  - `Presets.SetActive` setzt die Voreinstellung der KI. Eine ausgeschaltete KI schaltet es dabei im Folgemodus ein
    (`SetPreset(…, true)` → `SwitchToFollow(FollowSlot)`). `Presets.ClearActive` schaltet sie wieder aus, wenn die
    Voreinstellung sie eingeschaltet hatte (`SwitchToIdle`, das ihr Ziel im selben Aufruf leert).
  - Beide Aufrufe heben BossMods Planaussetzung auf (`PlanSuspended = false`). Diese Aussetzung trägt seither die
    frühere Zwangsabschaltung (`Presets.GetForceDisabled`). BossMod setzt sie bei einem Pull vor Ende des Countdowns,
    bei einem Pull ohne Countdown mit gewähltem Plan und bei deinem Tod im Kampf, damit sein Plan dich nach der
    Wiederbelebung nicht gleich wieder tötet.
- *Ohne Anpassung im Kampf:*
  - Das erste Fenster schaltet die KI ein, und sie bekommt ein Ziel (`AI.IsNavigating`). RSR liest das im nächsten Bild
    als „die KI geht selbst“ und schließt. Bis zum Kampfende öffnet dann kein Fenster mehr: Die Positional-Bewegung ging
    ein Bild lang, die zum Ende eines Zählers nicht mehr, und der Zähler tötet wie unter N.
  - Dazu höbe RSR mit jedem Fenster eine Aussetzung auf, die BossMod nach deinem Tod gesetzt hat.
- *Was gilt:*
  - (a) Ein Ziel der KI zählt nicht als „die KI geht“, solange RSRs eigene Voreinstellung die aktive ist
    (`BossModMove.AiWalks`). Geprüft wird das an `Presets.GetActive`, nicht an RSRs Merker, denn dann geht die KI für
    RSR. Bis 7.5.8.15 setzt eine eingeschaltete KI bei einem Ziel ihre eigene Voreinstellung; dann ist RSRs nicht mehr
    aktiv, und das Ziel zählt als Gehen der KI.
  - (b) Eine Planaussetzung zählt wie eine fremde Voreinstellung (`BossModMove.ForeignPreset`,
    `Presets.GetForceDisabled`): RSR öffnet kein Fenster darüber. Bis 7.5.8.15 meldet derselbe Aufruf die
    Zwangsabschaltung, die dort schon als leerer Name zählte.
  - (c) Setzt BossMod während eines Fensters aus (dein Tod), schaltet RSR seine Voreinstellung ab und stellt die
    Aussetzung gleich danach wieder her (`BossModMove.Clear`, `Presets.SetForceDisabled`). Bis 7.5.8.15 ersetzt die
    Zwangsabschaltung RSRs Voreinstellung, und RSR schaltet nichts ab.
  - Bis 7.5.8.15 ändert sich damit nichts.
- *Preis:*
  - Für die Dauer des Fensters läuft BossMods KI mit deinen Einstellungen (`AIConfig`). Ab Werk wählt sie keine Ziele
    (`AllowActions` aus) und folgt niemand anderem (`FollowSlot` 0, du selbst). Mit „Follow target“ (ab Werk an) legt
    sie beim Zähler schwache Zielzonen um dein Ziel (Gewicht 1 und 2) neben die Heilung des Moduls (beim Taurus 10 und
    50). [Schätzung: Die Heilung gewinnt.]
  - Hast du Zielwahl oder einen anderen Folgeplatz eingestellt, wählt sie im Fenster Ziele oder folgt ihm. Das kostet
    Schaden, ist keine Gefahr und wirkt nur im Fenster.
  - Mit „Forbid movement“ geht sie nicht; die Selbstkontrolle urteilt dann wie bei einem Stillstand.
  - Option K ist damit für die Dauer des Fensters BossMods eigenes Verhalten; außerhalb bleibt die KI aus.
  - Neue Mechanik zur Abwehr dieser Einstellungen baut RSR nicht: Sie kosten nur Schaden und nur im Fenster.
  - Der Plan läuft seit 7.5.8.16 neben der Voreinstellung (`AIPresetModules.Rebuild` nimmt beide). Bis 7.5.8.15 setzte
    eine aktive Voreinstellung ihn aus („Tödlicher Zähler: BossMod führt dich zur Heilung“, *Grenzen mit Preis*, (3)).
- *Falsifikation:*
  - (1) *Kein Defekt* – „ein Ziel der KI ist ein Gehen der KI“: Die Sperre hat ihren Grund darin, dass die KI selbst zur
    Heilung geht. Hier geht sie nur, weil RSR sie rief, und die Sperre beendet genau diesen Gang. Am Quelltext
    widerlegt.
  - (2a) *Option falsch* – „ein Ziel deiner eigenen KI bleibt im Fenster ungezählt“: Deine KI mit eigener Voreinstellung
    sperrt als fremde Voreinstellung. Deine KI ohne Voreinstellung führt im Fenster RSRs Voreinstellung aus, mit
    denselben Zonen. Nach dem Fenster zählt wieder jedes Ziel. Hält nicht.
  - (2b) *Option falsch* – „Ein alter Wert nach dem Abschalten zählt“: RSR liest `AI.IsNavigating` am Anfang des Bildes
    (`BossModUpdater` in `ActivatedCoreUpdate`, vor den Bewegungen), und das Abschalten leert das Ziel der KI sofort.
    Hält nicht.
  - (3) *Ausgeliefert, und nichts ändert sich*: mit BossModReborn bis 7.5.8.15, weil der alte Weg unverändert bleibt,
    oder wenn eine Einstellung der KI das Gehen verbietet; dann schreibt die Spur den Grund.
- *Tragende Annahme:* Unbelegt ist die Laufzeit, denn keine Spur zeigt 7.5.8.16. Die Vorhersage
  `predictions/2026-12-13.json`, „positional-move-reaches-press“, sagt: Nach „BossMod walks you to the …“ folgt ein
  beurteilter Druck. Dazu kommt „death-counter-move-outcome“ (A990).

### Tödlicher Zähler: BossMod führt dich zur Heilung

*Anlass (seine Spur vom 28.11.2026, A989; gebaut A990):* Im Crucible, zweites Brett, Kampf 8, legte Tödlicher Strahl des Taurus
(48143) zweimal Verhängnis (5421) für 25 s auf den Beastmaster; tot war er 26,5 s und rund 26 s nach der Aktion
(01:58:37,96 → 01:59:04,43 und 02:00:46,41 → 02:01:12). Zweimal davor im selben Kampf stand er rechtzeitig auf einer Kachel. Geheilt wird dieses Verhängnis nur
dort: auf einer der vier Kacheln um die Mitte, die in vier Schritten zu je 2 s aufladen (BossModReborn d73435e,
`TaurusPiece.Doom`, Werkzeugquelle). Esuna wirkt nicht (`CanDispel` false), Heilen auch nicht.

*Grundlagen:*
- *Was ein tödlicher Zähler ist:* Das Spielblatt beschreibt 22 Status mit „… death when (the) counter reaches zero“
  (xivapi v2, `Status`, englisch, 29.11.2026; dazu „Zombification when …“ und ein Söldnervertrag, die nicht töten).
  Andere tödliche Zähler beschreibt es mit anderen Worten: „Cursed to perish when this effect expires“ (3295, 3296), „Condemned … to perish“
  (4391, 4392), „KO will occur when countdown reaches 0“ (2258, 2259, 3263, 3264), „resulting in KO when this effect expires“ (3933, 4020,
  4518), dazu 2206, 2965 und 4829 (Blatt, 01.01.2027). Für sie gilt die Regel nicht: Die gelesenen Module dazu nennen der KI keinen Ort (3295, 3296, 4391, 4392), und im
  Ultimate (3263, 3264) entscheidet die Strategie der Gruppe, wer sich wann befreit. Dort bleibt es beim eigenen Gehen.
  Drei beendet Heilung: 1769 und 5473 bei vollen LP („dissipates once fully healed“), 2303 (True Walking Dead), sobald
  die Heilung insgesamt die maximalen LP erreicht (Wirktexte xivapi, 17.12.2026). Diesen Weg geht RSRs Heilung
  (`DoomNeedHealing`, Konzept 07, „Reinigung oder Heilung“); er zählt hier nicht. True Walking Dead legt der Krieger des
  Lichts auf alle (BossModReborn e5bdd0b6d, 18.12.2026, Status-Id 2303 in den Modulen der Prüfung und der Extrem-Prüfung); seine Module führen dafür
  keinen Ort. Von den übrigen 19 lassen sich sechs bannen (`CanDispel`), dreizehn nicht: Diese heilt nur eine Mechanik
  des Kampfes, oder nichts.
- *Wer die Mechanik kennt:* nur das Modul des Kampfes. BossModReborn beschreibt sie seinen Modulen je eigen: beim Taurus
  Zielzonen auf den Kacheln (Gewicht 10, auf einer ladenden 50), bei Shinryu (Unreal) eine umgekehrte Verbotszone,
  bei D112 einen bannbaren Status. Sein Bewegungsmodul (`NormalMovement`, „Destination: Pathfind“) geht zum Ort
  höchsten Werts aus Zielzonen und Verbotszonen; Zielzonen liest es nur, solange die Figur nicht zaubert
  (`NavigationDecision`, „don't rasterize goal zones if casting“).
- *Wer dich bewegt:* Mit BossMods KI geht sie selbst dorthin. Ohne sie gehst du selbst – oder nicht, wie zweimal am
  28.11. Ob seine KI lief, zeigt die Spur nicht. RSR bewegt dich schon an einer Stelle über BossMod: in die Seite eines
  Positionals (Konzept 02, B2b, `PositionalMove`): eine eigene Voreinstellung mit BossMods Bewegungsmodul, nur für das
  Fenster aktiv.

*Anforderungen:*

| # | Seine Vorgabe | Prüfbares Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| D1 | Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | Läuft ein tödlicher Zähler, den RSR nicht selbst beendet, führt BossMod dich zur Heilung, wo sein Modul sie kennt | „Was gilt“ | Spur 28.11., BossMod-Quelltext | „death counter move“ |
| D2 | Eine neue Regel darf nicht dazu führen, dass er bis zur Behebung immer wieder an ihr stirbt; sie wertet im Spiel aus und lernt daraus (14.11.2026) | Ein Fehlschlag kostet höchstens zweimal je Status und Besuch des Gebiets; danach gilt N. Je Besuch genügt, weil ein Fehlschlag nie schlechter ist als N: Ohne die Bewegung tötet der Zähler ebenso | „Selbstkontrolle“ | statisch | „death counter move: … ran out“ |
| D3 | Nichts, was ihn für Schaden aus einer sicheren Position holt (Spielweise) | bewegt wird nur, solange ein Zähler läuft, den kein Bannen und kein Heilen beendet, nie für Schaden | „Was gilt“ | Code | – |
| D4 | Universell zuerst | jeder Job, jeder Inhalt mit Modul, jeder Zähler mit „death when … counter reaches zero“ im Blatt; die anders beschriebenen mit Grund ausgenommen | „Grundlagen“ | Blatt | – |
| D5 | Option, ab Werk an (code.md, „Option und Beobachtbarkeit“) | Einstellung mit Text, der das Verhalten nennt | „Option“ | Code | – |

*Optionen:*
- *N, nichts:* Er geht selbst. Stärke: kein Eingriff. Schwäche: Wer nicht geht, stirbt sicher, wie am 28.11. zweimal.
- *W, nur warnen:* Die Spur oder eine Meldung nennt den Zähler. Schwäche: BossMod zeigt schon „Cleanse Doom!“, und er
  starb trotzdem; eine zweite Anzeige bringt keinen Schritt. Er nutzt das Diagnosefenster nicht.
- *E, eigener Weg von RSR:* RSR kennt keine Kachel. Jeder Kampf bräuchte ein eigenes Modul in RSR, das BossMod schon hat.
  Verworfen wie B1 in Konzept 02.
- *K, BossMods KI einschalten:* bewegt, zielt und folgt dann für alles, nicht nur für den Zähler. Verworfen: Das ist
  seine Wahl, nicht RSRs. Ab BossModReborn 7.5.8.16 schaltet BossMod die KI für die Dauer von RSRs Voreinstellung
  selbst ein („BossModReborn ab 7.5.8.16“); außerhalb bleibt sie aus.
- *B, BossMods Bewegungsmodul für die Dauer des Zählers:* Gewählt. Stärken: dieselbe Wegsuche, die bei
  Positionals schon läuft; jedes Modul, das die Heilung als Zielzone oder Verbotszone beschreibt, wirkt ohne eigene Zeile in
  RSR; Flächen meidet sie (eine Bewegung aus der Gefahr, nie hinein). Schwächen: Ohne BossMod oder ohne Modul gilt N,
  und kennt das Modul die Heilung nicht, bleibt die Figur stehen (keine Zielzone) oder weicht nur Flächen aus. Fern vom Ziel
  verliert er Schaden für die Strecke. Chancen: Heiltürme, Pfützen und Kacheln anderer Kämpfe, sobald ihr Modul sie
  beschreibt. Bedrohungen: Andere Zielzonen desselben Moduls ziehen mit (beim Taurus die Ecken für Ray of Ignorance,
  Gewicht 1 gegen 10 und 50). BossMod ändert Namen von Modul oder Option: Dann lehnt es die Voreinstellung ab, die Spur
  schreibt es einmal, und es gilt N.
- *Laden:* Die Todesrüstung („Doom Resistance +100%“) nimmt RSR schon im Laden, wo er sie anbietet (Konzept 21, K10);
  das bleibt. Es deckt nur das Crucible und nur, wenn sie angeboten wird; am 28.11. wurde sie es nicht.

*Abwägung:* Verhängnis ohne Heilung tötet sicher (Wahrscheinlichkeit 1, wenn er nicht geht). B kostet Schaden für die
Strecke und die Ladezeit (beim Taurus rund 8 s abseits) und nur, solange der Zähler läuft. Ein Tank zieht dabei den Gegner mit: Der Boss dreht
sich, sein Angriff nach vorn schwenkt über die Gruppe, und Nahkämpfer verlieren Seite und Reichweite. Tragen mehrere den Zähler, steuern
alle dieselbe nächste Zone an. N kostet den Tod, beim Tank meist den Kampf. B überwiegt.

*Was gilt (A990, Ebene alle; `DeathCounterMove`, Einstellung „Move to end a death counter through BossMod“):*
- *Fenster:* Auf dir läuft ein Status, dessen englischer Wirktext „death when“ und „counter reaches zero“ nennt, außer
  einem, den Heilen beendet („Grundlagen“), und einem, den Esuna bannt (`CanDispel`, sechs Zeilen; A990): Den bannt der
  Heiler. Bleiben 13 Zeilen, darunter 5421. Du bist im Kampf, und RSR spielt. PvP ist nicht ausgenommen (A1396), weil
  kein technischer Grund dafür besteht [Schätzung: Kein PvP-Inhalt legt einen dieser Zähler, dann ist die Regel dort
  ohne Wirkung].
- *Voraussetzungen:* BossMod läuft, seine KI ist in diesem Kampf nicht gegangen (sonst geht sie selbst zur Heilung, mit
  denselben Zonen und ab 7.5.8.40 mit den befristeten Werten des Zählers, „BossModReborn nach 7.5.8.39“), keine Voreinstellung von dir ist aktiv (die von RSR zählen nicht als deine), und für diesen Status
  in diesem Gebiet ist die Bewegung nicht abgeschaltet (Selbstkontrolle). Wann die KI als gehend gilt:
  „Die KI in diesem Kampf“ in „Bewegung über BossMods Voreinstellungen“.
- *KI im Modus „Positional only“ (BossModReborn 7a157cc, 13.12.2026; A1003):* In diesem Modus läuft die KI nur für
  Positionals (`AIBehaviour.PlanNavigation` → `PlanPositional`, bevor es RSRs Ziel liest): Steht er im Nahkampf nahe der
  gewünschten Seite, ersetzt sie die Zielzonen des Moduls durch die Seite, sonst bleibt sie stehen. Zur Heilung geht sie
  nie. RSRs eigene
  Voreinstellung hilft nicht: `NormalMovement` führt selbst nichts aus (`Execute` leer, BossModReborn 7a157cc,
  13.12.2026); ihre Spuren liest nur die KI (`AIPresetModules.Execute` in `AIManager.Update`, nur bei eingeschalteter
  KI), und im Modus „Positional only“ plant `AIBehaviour.PlanNavigation` die Seite (`PlanPositional`), bevor es das
  Ziel der Voreinstellung liest. Ob die KI eingeschaltet ist, sagt
  BossMod über keine Schnittstelle; `AI.IsNavigating` ist auch bei eingeschalteter KI zwischen zwei Zielen falsch, und
  ein Nahkämpfer, der schon auf seiner Seite steht, oder ein Fernkämpfer erzeugt im Modus nie ein Ziel. *Optionen:*
  - (0) belassen: Niemand geht zur Heilung, der Zähler tötet.
  - (1) die KI pausieren (`AI.PauseMovement`) und RSRs Voreinstellung aktivieren: wirkt nicht. Bis 7.5.8.15 setzt
    `NormalMovement` bei jeder eingeschalteten KI aus, auch pausiert (die Prüfung fragt nur nach `Beh`); ab 7.5.8.16
    führt nur die KI die Voreinstellung aus, und eine pausierte KI geht nicht. Dazu schreibt die Pause `ForbidMovement`
    ohne Rücknahme beim Neuladen von BossMod.
  - (2) den Modus für die Dauer des Zählers vorübergehend auf „Full“ stellen (`Configuration.SetTransient`, nie
    gespeichert). Dann geht eine eingeschaltete KI selbst zur Heilung, mit den Zonen des Moduls, wie es die
    „Voraussetzungen“ für den Modus „Full“ annehmen.

  *Gewählt:* (2), unabhängig davon, ob die KI eingeschaltet ist, weil RSR das nicht lesen kann: Bei ausgeschalteter
  KI ist der Modus bis 7.5.8.15 ein Feld ohne Wirkung, und RSRs Voreinstellung geht allein; ab 7.5.8.16 schaltet
  RSRs Voreinstellung die KI ein, und der Modus wirkt immer. Den Modus liest RSR je Zähler einmal
  über `Configuration` mit `["AIConfig", "MovementMode"]`. Steht er auf „PositionalOnly“, stellt RSR ihn auf „Full“ und
  prüft durch erneutes Lesen, dass „Full“ steht. Geht danach die KI, gibt RSRs Voreinstellung nach („Voraussetzungen“); der
  Modus bleibt „Full“ bis zum Ende des Zählers. Eine fremde Voreinstellung hält nur RSRs Voreinstellung zurück, nicht
  den Modus: Bei eingeschalteter KI ist ihre eigene gesetzt, sobald sie ein Ziel hat. Endet der Zähler oder entfällt
  eine Grundbedingung (Option, RSR spielt, Kampf, PvP, BossMod läuft), stellt RSR den alten Wert ungespeichert zurück,
  nach dem Muster der Übernahme der Animationssperre (`AnimationLockTweak.GiveBackOtherTools`), aber nur, wenn noch
  „Full“ steht. *Selbstkontrolle:* wie bei RSRs Voreinstellung – ein Zähler, der abläuft, während RSR den Modus gestellt
  hat, ist ein Fehlschlag; der zweite für denselben Status schaltet den Eingriff für ihn bis zum Gebietswechsel ab.
  *Preis:* Für die Dauer des Zählers bewegt die KI wie im Modus „Full“, also auch Ausweichen, Folgen und der Abstand
  zum Ziel, die du sonst ausgeschaltet hast; das wiegt gegen einen sicheren Tod leicht. Stellst du in der Zeit selbst
  auf „Full“, ist das von RSRs Wert nicht zu unterscheiden und wird zurückgestellt; gespeichert bleibt deine Wahl.
  Endet RSR mitten im Zähler unsauber (Absturz), bleibt „Full“ bis zum nächsten Laden von BossMod; gespeichert wird es
  nicht. Kennt BossMod das Feld nicht (ältere Fassung), antwortet es mit einer Fehlermeldung, und RSR ändert nichts.

  *Übersteuerung des Modus (BossModReborn 02022cf0e, 20.12.2026):* Ein anderes Plugin kann der KI einen Modus geben, der
  vor der Einstellung gilt (`AI.SetMovementModeOverride`). Die Einstellung sagt dann nicht mehr, wie die KI geht: Steht
  sie auf „Full“ und die Übersteuerung auf „PositionalOnly“, ginge niemand zur Heilung, und der Zähler tötete. Nennt
  BossMod den wirksamen Modus (`AI.GetMovementMode`), liest RSR deshalb ihn und stellt über dieselbe Übersteuerung auf
  „Full“; danach hebt es sie auf oder gibt die fremde zurück. Deine Einstellung bleibt dabei unberührt, auch wenn du sie
  währenddessen änderst. Antwortet BossMod nicht (ältere Fassung), gilt der Weg über die Einstellung. *Preis:* keiner
  gegenüber dem Weg über die Einstellung. *Annahme:* [Schätzung: Kein bekanntes Plugin setzt die Übersteuerung bisher;
  dann ändert sich nur, dass deine Wahl während des Zählers erhalten bleibt.]

  Spur: „death counter move: … runs, … s left - BossMod's AI walks you in movement mode Full“, „death counter move: movement mode X given back“ (X: der Modus davor, etwa PositionalOnly).
- *Im Fenster:* RSR legt einmal je Sitzung die Voreinstellung „RSR Death Counter“ an („Automatic movement“: Ziel Pathfind)
  und aktiviert sie; das Positional-Fenster schließt solange („a death counter runs“). Endet der Zähler oder eine
  Bedingung, deaktiviert RSR sie wieder; du bleibst stehen, wo du bist.
- *Zauber (A1396):* Zielzonen liest BossMods Wegsuche nur, solange die Figur nicht zaubert (`NavigationDecision.Build`,
  BossModReborn e5bdd0b6d, 18.12.2026); sie rechnet neben dem Spielthread, das Ergebnis gilt frühestens beim nächsten
  Bild. RSR legt den nächsten Zauber aber schon vor dem Ende des laufenden in die Warteschlange. Reiht sich Zauber an
  Zauber (Wirkzeit nahe dem GCD oder darüber: Schwarzmagier, Rotmagier, ein gewirktes Wiederbeleben mit 8 s), entsteht
  kein Bild ohne Zauber, BossMod nennt nie ein Ziel, und der Zähler tötet. Deshalb beginnt im Fenster kein Zauber mit
  Wirkzeit,
  - solange BossMod ein Ziel hat (`AI.IsNavigating`) oder RSR für einen Blick steht („Blicke“). Das Ziel entfällt, sobald die Figur auf dem besten Platz steht; dort
    zaubert sie weiter, etwa auf einer ladenden Kachel. Mit „Lock movement while casting“ hielte ein Zauber sie sonst
    unterwegs fest.
  - bevor BossMod nach dem letzten Zauber oder nach dem Beginn des Fensters antworten konnte: drei Bilder (Auftrag,
    Rechnung, Übernahme). *Nachsteuerung:* Nennt BossMod ein Ziel erst, während der danach begonnene Zauber schon läuft,
    kam die Antwort zu spät, und die Frist wächst um ein Bild je solchem Zauber, höchstens auf einen GCD. Gehalten wird
    hier nur der Druck, nicht die Wahl: Sonst fiele die Rotation für drei Bilder auf einen schwächeren Sofort-GCD zurück.
  Sofort-GCDs und Fähigkeiten gehen weiter; eine Wiederbelebung mit Spontaneität auch. *Verworfen:* kein Zauber mit
  Wirkzeit im ganzen Fenster – ohne Zielzone im Modul stünde ein Magier oder Heiler bis zu 25 s ohne Zauber, für nichts.
  Ebenso BossMods eigene Zaubervorgabe der Voreinstellung (`Cast`): Sie sperrt erst, wenn schon ein Ziel da ist, und
  bricht für eine Fläche, der noch Zeit bleibt, einen Zauber ab oder hält ihn in ihr fest. *Preis:* je Zauber im Fenster
  drei Bilder (bei 60 Bildern je Sekunde 0,05 s); auf dem Weg heilt ein Heiler nur mit Sofortzaubern und Fähigkeiten.
- *Blicke (A1396):* Gehen dreht die Figur („Anforderungen und tragende Annahmen (Blickwache)“, B6), und ein Blick, auf den
  du zuläufst, trifft dich; beim Taurus legt der Blick des Ahriman ein weiteres Verhängnis (ob es den laufenden Zähler
  verkürzt, ist unbelegt). Einen Blick, den BossMod kennt, übernimmt es selbst: 0,5 s vor der Landung lässt es jede
  Bewegung fallen (`AIBehaviour.Execute`, `gazeImminent`), und die Blickwache dreht dich dann weg. Einen Blick, den nur RSR
  kennt (gelernt, Marker, Liste), kennt BossMod nicht. Deshalb schaltet RSR seine Voreinstellung für den gemessenen
  Vorlauf der Blickwache aus (`GazeWatch.MeasuredLead`) und danach wieder ein – vom ersten Mal an, nicht erst nach einem
  Fehlschlag. Nicht, wenn nach der Pause die Zeit bis zum Ablauf nicht mehr für den Weg reicht (Weg nach BossMods Ziel und
  deinem Lauftempo): Der Zähler tötet sicher, der Blick nicht. Schaltet RSR seine Voreinstellung ab, kann BossMod sein Ziel
  noch ein Bild lang melden; es gilt nicht als Weg der KI, bis BossMod einmal kein Ziel meldet – sonst hielte RSR die KI für
  gehend und führte dich im ganzen Kampf nicht mehr. *Verworfen:* bis
  zur Landung jedes anstehenden Blicks stehen (N nach dem ersten Fehlschlag) – ein Blick mit 5 s Wirkzeit nähme 5 s Weg
  für einen Drehmoment von Sekundenbruchteilen. *Preis:* die Dauer des Vorlaufs. Ohne Messung der Laufzeit im Gebiet
  entfällt die Pause, und es bleibt bei BossMods eigener. Führt BossMods KI selbst (Modus vorübergehend auf „Full“),
  greift nur BossMods Regel. Die Positional-Bewegung wartet jeden anstehenden Blick ab, denn sie geht für Schaden.
- *Selbstkontrolle* (code.md, „Entscheidung zur Laufzeit“):
  - Urteil: Endet der Status, den RSR führte, wartet das Urteil seine letzte Restzeit und einen GCD ab. Stirbst du in
    dieser Zeit oder vorher, während der Zähler zuletzt höchstens einen GCD zeigte, ist es ein Fehlschlag; sonst ist er
    geheilt. Grund (A990): Beim Ablauf
    kann der Tod ein Bild nach dem Ende des Status ankommen, und ein Bild kann länger sein als das mittlere; ein
    Urteil im selben Bild schriebe dann „cleansed“, und die Abschaltung nach zwei Fehlschlägen griffe nie. Preis: Ein
    Tod aus anderem Grund im letzten GCD des Zählers oder in der Spanne danach zählt als Fehlschlag. Ein Tod, während der Zähler zuletzt noch mehr als einen
    GCD zeigte, kommt dagegen nicht von ihm und ist kein Fehlschlag (A1001): Er tötet erst bei null, und
    zwei solche Tode hätten die Bewegung für den Status bis zum Gebietswechsel abgeschaltet.
  - Ein zweiter Zähler mit weniger Restzeit wechselt nicht, für welchen RSR geht: Die Bewegung läuft, bis der erste endet.
  - Die Bewegung führt aus Flächen, nicht hinein; darum bleibt sie nach dem ersten Fehlschlag. Nach dem zweiten für
    diesen Status in diesem Gebiet ist sie für ihn bis zum Gebietswechsel aus; dann gilt N. Was bei falscher Annahme mehr
    als Schaden kostet, der Schritt in einen Blick, ist vom ersten Mal an ausgeschlossen („Blicke“).
  - Spur: „death counter move: <Status> runs, <s> left – BossMod walks you“, „… ended after <s> s, <s> left (cleansed)“,
    „… ran out while BossMod walked you“, „… you died with <s> left – not the counter“, „off for <Status> – <Grund>“,
    „not now – <Grund>“ (einmal je Grund), „… stands for a gaze, <s> left“ (je Pause), „… BossMod answered during a cast -
    casts wait <n> frames“ (je Nachsteuerung).
- *Absturz:* Bleibt „RSR Death Counter“ aktiv, schaltet RSR sie beim ersten Lauf mit BossMod einmal ab, wie die
  Positional-Voreinstellung.
- *Option:* „Move to end a death counter through BossMod“, ab Werk an (D5). Aus gilt N.

*Falsifikation:*
- *1 – kein Defekt:* „Er hätte selbst gehen können.“ Zweimal am 28.11. ging er nicht. Ob er es wollte, zeigt nichts.
  Die Regel greift nur, solange der Zähler läuft, und gibt die Bewegung frei, sobald er geht (BossMods Hook lässt
  seine Taste vor).
- *2 – Option falsch:* (a) „BossMods Wegsuche findet die Kachel nicht.“ Sie geht zur Zielzone höchsten Werts. Ob sie
  in 25 s ankommt, hängt am Weg; das misst die Selbstkontrolle (Erfolg oder Ablauf). (b) „Ein Zauber hält ihn fest.“
  RSR beginnt im Fenster keinen, bevor BossMod antworten konnte, und keinen, solange es gehen will („Zauber“); ein
  laufender endet in höchstens seiner Wirkzeit.
  (c) „Die Regel folgt jeder Zielzone, nicht nur der Heilung.“ Bestätigt (A990): BossMods Bewegungsmodul setzt selbst
  Zielzonen – zu einem Ziel, mit dem du interagieren sollst (Gewicht 100), und für einen Tank, den ein Gegner mit
  Wunschposition angreift, zu dieser Position (`NormalMovement`) –, und das Modul des Kampfes setzt sie für andere
  Mechaniken (beim Taurus die Ecken für Ray of Ignorance). Ohne Modul weicht die Wegsuche den Flächen aus, die
  BossMod aus den Zaubern ableitet. Deshalb gilt die Regel nicht für bannbare Zähler: Dort brächte sie nur den Preis.
  Bei den übrigen nimmt sie ihn, solange der Zähler läuft, weil er sonst sicher tötet.
- *3 – ausgeliefert, und nichts ändert sich – warum?* Ohne BossMod, mit seiner KI, mit eigener Voreinstellung oder
  in einem Kampf, dessen Modul die Heilung nicht beschreibt. Die Spur nennt den Grund („not now - …“).

*Grenzen mit Preis (A990):*
- (1) Das Taurus-Modul schaltet seine Kacheln ab, sobald irgendein Akteur sein Verhängnis verliert
  (`TaurusPiece.Doom.OnStatusLose`, d73435e), nicht nur der Spieler. Trägt ein Begleiter Verhängnis und verliert es
  zuerst, enden die Zielzonen, während deines läuft. Unbelegt, ob Begleiter Verhängnis tragen; behebbar nur in
  BossModReborn.
- (2) Niedrig: Bis 7.5.8.15: Ist BossMods KI an, ging aber in diesem Kampf noch nicht (sie pausiert), aktiviert RSR
  seine Voreinstellung; die KI überschreibt sie, und ein Ablauf zählt als Fehlschlag, ohne dass RSR ging; dann geht
  niemand, und der Zähler tötet wie unter N.
- (3) Niedrig: BossMods Zwangsabschaltung (leerer Name, beim Pull ohne Countdown) zählt als fremde Voreinstellung; sonst
  höbe RSR sie auf, auch in der Positional-Bewegung. Bis 7.5.8.15 setzt eine aktive Voreinstellung außerdem einen Plan
  von ihm aus; RSR erkennt Pläne nicht. Ab 7.5.8.16 trägt die Planaussetzung die Zwangsabschaltung und zählt ebenso als
  fremde Voreinstellung („Bewegung über BossMods Voreinstellungen“, „BossModReborn ab 7.5.8.16“, (b)).
- (4) Niedrig: Spielt RSR nicht, liest es `AI.IsNavigating` nicht neu; ein alter Wert hält die Sperre bis Kampfende;
  dann gilt N.
- (5) Niedrig: Zielzonen liest die Wegsuche nur, solange du nicht zauberst und dein Punkt ganz sicher ist
  (`NavigationDecision`); in einer bleibenden Fläche führt sie dich zuerst hinaus. Gehen dreht die Figur auch, wenn ein
  Blick ansteht und keine Zielzone lockt.

*Tragende Annahmen:* Bis BossModReborn 7.5.8.15 liest BossMods Wegsuche die Zielzonen des Moduls auch ohne seine KI (ab
7.5.8.16 führt die KI die Voreinstellung aus, „Bewegung über BossMods Voreinstellungen“, „BossModReborn ab 7.5.8.16“;
Quelltext bis 7.5.8.15: `AIHintsBuilder` füllt die Hinweise ohne KI, `RotationModuleManager` baut die Module der aktiven
Voreinstellung, `NormalMovement` hält nur mit KI an, `Plugin.ExecuteHints` gibt die Richtung an `MovementOverride`;
Werkzeugquelle, der Weg am Quelltext geprüft (A990); Laufzeit unbelegt, auch für die Positional-Bewegung: Keine Spur
zeigt sie gehen) – geprüft durch „cleansed“ in der nächsten Spur mit Verhängnis. Die Kacheln brauchen vier Schritte zu
je 2 s Stehen (Kommentar im Modul) – unbelegt am Spiel.
*Vorhersage:* `predictions/2026-11-29.json`, „death-counter-move-line-form“ und „death-counter-move-outcome“.

## Blickangriffe: nicht in einen Blick drehen

**Nicht in einen Blick drehen** (A770, alle Jobs; seine Vorgabe, 13.11.2026: „Die Rsr Funktion soll wirken, wenn bmr
nicht aktiv ist oder selbst Fehlern bei der Beachtung hat“). Solange ein Gegner einen Blick wirkt, der den Spieler
erreicht, wählt eine Aktion, die zum Ziel dreht (`NeedToFaceTarget`, Reichweite nicht 0), kein Ziel, zu dem sich der
Spieler in den Blick drehen müsste. Nahkampfaktionen tragen im Blatt die Reichweite −1 (True Thrust, Heavy Swing, Fast
Blade, Bootshine und weitere, xivapi 14.11.2026); 0 heißt „um sich selbst“. Grund (Fall A789): Mit „über 0“ fiel jede
Nahkampf-Waffenfertigkeit aus der Regel: keine Sperre, kein Ersatz der Drehung beim Auslösen. Ein Nahkämpfer auf Angra
Mainyu wurde von jedem GCD zurück ins Auge gedreht. BossModReborn nimmt nur 0 aus (`GetSpellOrientation`). Die Regel
liest BossModReborn zur Laufzeit nicht. Sie wirkt mit ihm, ohne ihn und dort, wo er einen Blick nicht kennt; die Liste
aus seinen Modulen ist nur eine Datenquelle neben Blatt und Name. Pilgers Pfad, 12.11.2026: Für die gerufenen Gegner hat
BossModReborn kein Modul. Der einzige Blick war „Tödlicher Blick“ des Gerufenen Destrudo (#44355, 9 Wirken, Kennzeichen
25). Er traf zweimal einen Spieler mit Verhängnis und blieb 14-mal ohne Wirkung. „Starren“ (#44354), „Honigsüße
Front/Linke/Rechte“ (#44356 bis #44358, Kegel 30 Yalm) und „Vielsagender Glanz“ (#44783, Kreis 6 Yalm) sind Flächen mit
Omen, keine Blicke (A773).
- *Nur der Name* (A1265): 37 gegnerische Aktionen ohne Marke heißen wie ein Blick, 15 davon mit Balken (Aktionsblatt,
  xivapi v2, 22.12.2026). Zwölf der 15 sind andere Angriffe: Erratic Blaster des Flauros-Ebenbilds (#49189, Tankbuster mit
  Paralyse auf ein Ziel), Paradise Lost bei Prim-Eden und Guardian (Kreise mit 6 y, Raidwides), Soul Douse (Stack),
  Absolute Terror (Rechteck), Headlight (Bodenfläche). Für sie drehte RSR ihn weg, hielt Aktionen auf den Gegner zurück und
  lernte aus dem Treffer, der ihn auch abgewandt trifft, ein falsches Urteil. *Gemessen:* Erratischer Puls traf am
  21.12.2026 den Begleiter mit Paralyse bei 66° Abstand zum Wirkenden, ein Blick endet bei 45°; Verlorenes Paradies traf am
  selben Abend zwei Spieler im Kreis, einer davon abgewandt.
  - *Regel:* Der Name zählt nicht, wo die Aktion eine Bodenanzeige trägt – sie sagt dann, wo der Angriff trifft –, und
    nicht, wo ein Modul sie als Fläche, Tankbuster, Raidwide oder Stack führt. Die Liste erzeugt `gaze_actions.py` aus den
    Modulen und nimmt gleichnamige Aktionen desselben Moduls ohne Blick mit (den sichtbaren Balken des Gegners, dessen
    Helfer trifft) sowie Zwillinge mit gleichem Namen, gleicher Form, Reichweite und Wirkzeit (dieselbe Mechanik in anderer
    Schwierigkeit).
  - *Optionen:* (0) Nullvariante: falsches Wegdrehen, bis der gestufte Rückfall greift, in jeder Sitzung neu. (A) Gebaut.
    (B) Den Namen gar nicht zählen: Dann fehlen Demon Eye (#50023), Indolent Will (#10468) und der Balken von Mortal Gaze
    (#48152), die nur er erkennt. (C) Nur die Bodenanzeige: lässt acht der zwölf stehen.
  - *Bilanz:* Elf der zwölf Fehlgriffe entfallen, kein Blick geht verloren. *Bleibt:* Paradise Lost, der Kampfabbruch in
    Futures Rewritten (#40328, dort tötet er ohnehin), und neue Inhalte ohne Modul und ohne Bodenanzeige; für sie bleibt der
    gestufte Rückfall.
  - *Falsifikation:* „Ein Modul irrt und der Angriff ist doch ein Blick“ – dann trifft er ihn wie ohne die Blickwache, bis
    das Modul berichtigt ist; mit Kennzeichen 25 zählt er unabhängig vom Modul. „Nichts ändert sich“ – die zwei Drehungen
    der Spur (#49189, #15776) fallen beide unter die Regel.
- *Was ein Blick ist:* eine Aktion mit dem Blick-Kennzeichen des Blatts (`VFX` 25, wie BossMod), eine Aktion, die
  BossModReborns Kampfmodule als Blick führen (A772, „Blicke ohne Kennzeichen, aus BossModReborns Modulen“), oder eine
  gegnerische Aktion ohne eigene Wirkmarke (`VFX` 0) mit demselben Namen wie eine dieser beiden, sofern sie keine
  Bodenanzeige trägt (`Omen`) und kein BossModReborn-Modul sie als anderen Angriff führt („Nur der Name“ unten). Eine gleichnamige
  Aktion mit einer anderen eigenen Wirkmarke ist kein Blick (A846): Am Blatt gezählt (xivapi v2, 17.12.2026): 230
  Aktionen tragen das Kennzeichen, keine davon eine Spieleraktion, unter 93 Namen. 100 gegnerische Aktionen heißen wie
  eine davon und tragen es nicht: 55 mit einer anderen eigenen Marke, alle mit Wirkzeit, und 45 ohne Marke, 22 davon mit
  Wirkzeit. Die 55 sind keine Blicke; BossModReborns Liste führt 3 von ihnen als Blick. Beide BossMod-Fassungen führen
  die geprüften als Fläche oder Raidwide: Tödlicher Strahl des Taurus (#48143, `RaidwideCast` „Raidwide + Doom“ in
  BossModReborn 8d5ff8e21 und BossMod 9c9e68b3), Mortal Ray in Qarn (#42229, Kreis mit 50 y; BossModReborn 7a157cc führt
  danach jeden Getroffenen mit Verhängnis zur leuchtenden Plattform, `MortalRay`, und als Unterbrechungshinweis), Hex
  Eye bei Cerberus (#1914, Kreis), Shifting Light (#9818, Raidwide). Über den Namen hielt RSR beim Taurus Aktionen
  zurück und drehte ihn weg. Ob das Verhängnis haftet, hing nicht an der Richtung: Am 14.11.2026 blieb es abgewandt zweimal aus, am 15.11. lag es nach einer
  Drehung um 180° ebenso wie zugewandt, und einmal blieb es aus (Brett 2). Wovon es abhängt, ist unbelegt. Von den 45
  ohne Marke bleiben Blicke, was „Nur der Name“ nicht ausnimmt, darunter die Helferfassungen von „Mortal Gaze“, „Hex
  Eye“, „Petrifaction“ und
  „Evil Eye“. Die Namen liest RSR einmal im Hintergrund, am englischen Blatt; bis dahin zählt das Kennzeichen. Scheitert
  das Lesen, versucht RSR es nach dem nächsten Gebietswechsel erneut, statt die Sitzung ohne Namen zu bleiben. Was
  BossModReborn nur in selbst gebauten Blicken führt, kommt als verbotene Richtung („BossModReborns verbotene
  Richtungen“, A1704); Status, Kopfmarker und umgekehrte Namen ergänzen die Quellen (A776, „Umkehrung und Auge zur Laufzeit“).
- *In den Blick drehen:* Mit „Auto face target“ dreht das Spiel die Figur beim Auslösen genau aufs Ziel. Liegt das Auge
  dann innerhalb von 45°, blickt die Figur es an. Mit „Turn away from gaze attacks“ ersetzt RSR dieses Drehen im Vorlauf
  durch eine sichere Richtung im Kegel der Aktion („Richtig stehen und weiter treffen“, A778). Das Auge eines Wirkens
  liegt bei einem Bodenziel an dessen Ort, sonst beim Wirkenden (A776, A786). Die 45° sind BossMods halbe Breite einer
  verbotenen Richtung (`AIHintsBuilder`, `ForbiddenDirections`; Werkzeugquelle). Das Spiel nennt keinen Winkel.
- *Zeitraum und Wegdrehen* (A774, seine Frage vom 13.11.2026 nach anderen Plugins, die wegdrehen): RSR dreht die Figur
  selbst weg und hält Aktionen nur im letzten Stück zurück.
  - *Vorlauf L:* die größte Verzögerung bis zur Antwort des Servers im Gebiet plus ein Bild (gemessen von der
    Animationssperre, A753). Bis L vor dem Blick handelt RSR wie sonst, auch auf den Wirkenden. Ab L vor dem Blick nimmt
    eine Aktion, die dreht, kein Ziel mehr in Richtung des Blicks (eine Aktion zählt mit ihrer Sperre, A809). Zeigt die
    Figur hinein, dreht RSR sie wie unter „Wegdrehen im Vorlauf“: zuerst innerhalb des Kegels um das Ziel, erst wenn
    dort nichts sicher ist, in die Mitte der breitesten sicheren Lücke.
  - *Zauber mit Wirkzeit:* Während des Wirkens schaut die Figur zum Ziel. Ein Zauber beginnt nur, wenn innerhalb von 75°
    um sein Ziel bis zu seinem Ende plus Vorlauf eine sichere Richtung bleibt („Sperre“ unter
    „Richtig stehen und weiter treffen“); in diese dreht RSR ihn im Vorlauf.
  - *Ohne Messung:* Solange im Gebiet keine Antwort gemessen ist, gilt das ganze Wirken als Zeitraum. Ebenso, wenn er
    „Turn away from gaze attacks“ abschaltet. Dann dreht RSR weder im Vorlauf noch beim Auslösen, und eine frühe Aktion
    ließe ihn am Ende noch hinsehen.
  - *Ende des Blicks:* Der Server löst ein Wirken etwa 0,3 s nach dem Ende des Balkens auf. Gemessen an seinen
    Mitschnitten vom 11. bis 13.11.2026, 6863 gegnerische Wirken: Das Effekt-Paket kam in 99 % der Fälle 0,26 bis 0,30 s
    nach dem Balkenende, in Ausreißern bis 1,6 s (A786; BossModReborn führt dafür `NPCFinishDelay = 0.3f`). Ein Blick
    bleibt deshalb über den Balken hinaus fällig (A786); mit dem Balken verschwunden, gäbe er in diesen 0,3 s eine
    Aktion auf das Auge wieder frei. Er bleibt fällig, bis sein Effekt-Paket kommt: vom selben Wirkenden mit derselben
    Aktion. Kommt keines, endet er mit der größten im Gebiet gemessenen Verzögerung vom Balkenende bis zum Effekt plus
    Vorlauf. Ein abgebrochenes Wirken endet sofort. Das erkennt RSR am Rest des Balkens bei der letzten Berechnung: mehr
    als der Vorlauf plus der gemessene Abstand zwischen zwei Berechnungen.
  - *Drehen:* über die Spielfunktion, die eine Aktion zum Ziel dreht (`ActionManager.AutoFaceTargetPosition`), mit der
    Spieloption „Auto face target“ für diesen Aufruf eingeschaltet und danach zurückgesetzt, wie BossModReborn
    (`ActionManagerEx.FaceDirection`). BossModReborn setzt dazu `DesiredRotation` einer laufenden Drehung, sonst drehe
    das Spiel die Figur im nächsten Bild zurück. Das Feld führt FFXIVClientStructs nicht, BossModReborn schreibt es über
    eigene Offsets. RSR schreibt dort nicht: Verschiebt ein Patch das Feld, überschriebe RSR fremden Speicher. RSR misst
    stattdessen im nächsten Bild, ob die Richtung noch steht, und schreibt sonst „gaze: turn undone …“. Es dreht in
    jedem Bild neu, solange der Blick fällig ist. Wird eine Drehung im nächsten Bild zurückgenommen, ohne dass RSR
    selbst gedreht hat, hält es für diesen Blick bis zu seinem Paket jede Aktion mit Richtung zurück (Gegenthese 2 unter
    „Zeitraum und Wegdrehen“). Ein Wirken im Gang bricht dabei womöglich ab. Gewogen gegen Versteinerung oder Verhängnis
    ist das der kleinere Preis. Gedreht wird nur im Kampf mit eingeschaltetem RSR. Die Position ändert sich nicht; das
    ist keine Bewegung im Sinn seiner Vorgabe.
  - *Erhebung fremder Werkzeuge (13.11.2026):*
    - BossModReborn 8ad17f97f (`SmartRotationTweak`) und BossMod (Original) 6a8f5f304: wie unter *Was BossModReborn tut*
      („Richtig stehen und weiter treffen“), mit 0,5 s Vorlauf ab Werk, einstellbar.
    - „Don't Look Back“ (Atomoxide 1.1.0.0, nur gebaut, kein Quelltext; gelesen aus den Metadaten): Es dreht die Figur
      nach jeder eigenen Aktion auf die Kamerarichtung zurück (`GameObject.SetRotation`, Kamera-Matrix) und kennt keine
      Blicke. Man schaltet es von Hand ein. Verworfen als Vorbild: Es dreht auch ohne Blick und richtet sich nach der
      Kamera, nicht nach den Wirkenden.
  - *Optionen:* (0) Das ganze Wirken zurückhalten: RSR hält Aktionen auf den Wirkenden das ganze Wirken zurück, bei
    Beatrice bis 8 s, also gut drei GCDs. (1) Wie BossModReborn mit 0,5 s (dort einstellbar, ab Werk 0,5 s). (2) Vorlauf aus der Messung, Drehen
    wie unter „Wegdrehen im Vorlauf“. *Gewählt:* (2). Es spart gegen (0) fast den ganzen Ausfall, braucht keinen festen
    Wert und dreht bei einer Verbindung mit großer Verzögerung früher.
  - *Gegenthese 1 (Option falsch, der Server sieht die Drehung zu spät):* L ist die größte gemessene Verzögerung bis zur
    Antwort, also Hin- und Rückweg. Die Drehung braucht nur den Hinweg. Der Client sieht das Balkenende aber selbst erst
    nach einem Rückweg. Den Rest deckt, dass der Blick bis zu seinem Effekt-Paket fällig bleibt („Ende des Blicks“). Mit
    Schwankungen größer als alles Gemessene bleibt ein Rest. Den hält die Zeile „gaze: …“ fest, und ein Treffer zeigt
    sich im Effekt-Paket („Im Spiel auswerten und lernen“).
  - *Gegenthese 2 (Doppel mit BossModReborn):* Beide drehen nur, solange die Richtung unsicher ist. Das hält nur, wo
    beide dieselben Augen kennen. BossModReborns Automatik setzt das Auge ans Ziel des Wirkens, seine Module an den Ort;
    RSR lässt dessen selbst gebaute Blicke aus. Hält jeder die Richtung des anderen für unsicher, drehen beide
    abwechselnd. Das misst RSR: Steht die Richtung im nächsten Bild nicht mehr, ohne dass RSR selbst gedreht hat,
    schreibt es „gaze: turn undone …“ und hält für diesen Blick bis zu seinem Paket jede Aktion mit Richtung zurück,
    damit keine weitere Drehung beginnt (A789); bei Marker, Status und Mitglied, die kein eigenes Paket haben, bis der
    Blick verschwindet, nicht bis zum Kampfende: Sonst hielt ein wiederkehrender Status danach jede Aktion mit Richtung
    zurück, auch eine sichere (B2).
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* mit abgeschalteter Option oder ohne Messung; dann gilt *Ohne
    Messung*.
  - *Lauf im Vorlauf:* Läuft er im Vorlauf, dreht das Spiel die Figur in die Laufrichtung, Bild für Bild. Läuft er vom
    Wirkenden weg, ist die Richtung sicher, und RSR tut nichts – es sei denn, kurz zuvor ging eine Aktion zum Auge (
    „Richtung einer Aktion“). Läuft er auf ihn zu, dreht RSR ihn jedes Bild weg, und das Spiel dreht ihn mit dem
    nächsten Schritt zurück. RSR greift nicht in die Bewegung ein; BossModReborn tut es (`PlayerMove`). Das wäre
    Bewegung im Sinn seiner Vorgabe. Der Preis ist ein Flackern der Figur für den Vorlauf L und die Zeit bis zum Paket
    des Blicks (meist 0,3 s, „Ende des Blicks“). Ein Blick, auf den er zuläuft, trifft ihn, wie ohne RSR.
  - *Lücke ohne Breite:* Berühren sich zwei gesperrte Bögen, liegt die Mitte der Lücke auf einer Grenze und sieht noch
    hinein. RSR prüft jede Mitte gegen alle Blicke, bevor es dreht; gibt es keine, dreht es nicht.
  - *Abstand zur Grenze* (A789): Gemessen an #3499 und #44355 (sechs Wirken, Pakete mit 24 Zielen): getroffen bis 44°
    Abweichung, verschont ab 45°. Die 45° stimmen also. Ausgenommen sind zwei Getroffene bei 85° und 179° im Wirken vom
    11.11.2026, 18:12:49, darunter er selbst; beide erklärt die „Richtung einer Aktion“.
  - *Richtung einer Aktion* (A791; gemessen am 11.11.2026, 18:12:49, #3499): Eine eigene Sofortaktion zum Auge kam
    0,19 s vor dem Balkenende an (Richtung im Paket −1,72 rad, Auge bei −1,77 rad). Danach lief er 3,3 Yalm in 0,45 s
    nach Osten, stand beim Paket des Blicks 179° vom Auge weg und bekam trotzdem Verhängnis. Gegenprobe am 13.11.2026,
    18:27:01: dieselbe Lage mit 0,24 s vor dem Balkenende, verschont. *Schluss aus zwei Fällen:* Der Server hält die
    Richtung einer Aktion noch eine Weile nach ihr, und eine spätere Drehung des Clients zählt dann nicht. Deshalb wählt
    RSR beim Auslösen die sichere Richtung schon für Blicke, die innerhalb von Vorlauf plus Sperre dieser Aktion landen.
    Das kostet nichts, solange das Ziel im Kegel bleibt. Ebenso weit reicht die Sperre
    („Ein Zeitraum für Sperre, Richtung und Lernen: Vorlauf plus Sperre der Aktion“). Die Zeile „gaze: landed …“ nennt,
    wie lange vor dem Paket RSR zuletzt eine Aktion mit Richtung auslöste; daran entscheidet seine nächste Aufnahme.
    Jeder gesperrte Bogen wird um den Winkel verbreitert, den die Bewegung von Spieler und Auge bis zur Auflösung
    erzeugt: Geschwindigkeit beider aus den letzten Bildern, mal Vorlauf plus gemessener Verzögerung bis zum Paket, im
    Verhältnis zum Abstand. Im Stand ist das 0. Grund (Fall A789): Ohne diesen Zuschlag lag die gewählte Richtung im
    Nahkampf womöglich 2,5° vor der Grenze, und 0,2 Yalm Bewegung des Bosses verschoben das um mehrere Grad.
  - *Welche Lücke:* Ohne Ziel im Kegel dreht RSR in die Mitte der breitesten Lücke, wie BossModReborn, nicht der
    nächsten. Grund: Die Mitte der breitesten hält den größten Abstand zu jedem Blick, wenn der Kegel des Servers
    breiter ist als 45° oder ein Auge sich bewegt. Die nächste Lücke, um wenig zu drehen, bringt ohne Ziel nichts
    (A786).
- *Richtig stehen und weiter treffen* (A777, A778; seine Vorgabe vom 14.11.2026:
  „wenn man bereits richtig rum steht, den Gegner trifft, braucht nicht gedreht werden und der Kampf angehalten“; sein
  Hinweis dazu:
  „Spieler selbst kennen ja die Kämpfe auch und können sich selbst ja so positionieren, dass sie bedenkenlos weiter
  kämpfen können“). Einordnung: Vorgabe und Hinweis.
  - *Spielmechanik (BossModReborn `ActionManagerEx`, empirisch, Werkzeugquelle):*
    - Eine Aktion mit Richtung geht nur, wenn ihr Ziel innerhalb von 45° vor der Figur liegt.
    - Ein Zauber bricht erst ab, wenn sein Ziel zu Beginn des Slidecast-Fensters mehr als 75° seitlich liegt.
      BossModReborn prüft dafür `CurrentCastTime + 0.5 < TotalCastTime`. RSR nimmt die Antwort des Spiels
      (`CastInfo.ResponseSourceSequence`, wie `MovementLock`), ab der die Richtung nicht mehr zähle. *Unbelegt:* was das
      Feld genau bedeutet. Irrt RSR hier, dreht es einen Zauber außerhalb der 75° und bricht ihn ab. Das kostet Schaden,
      kein Leben.
    - Mit der Spieloption „Auto face target“ dreht das Spiel die Figur beim Auslösen genau aufs Ziel.
  - *Was BossModReborn tut* (`SmartRotationTweak` mit „Smart character orientation“ und „Automatically avoid gazes“, ab
    Werk an; 8ad17f97f und 35a908ad7, Werkzeugquelle): Es erkennt einen Blick am Kennzeichen des Blatts (`VFX` 25, auch
    ohne Modul, `AIHintsBuilder`) und an seinen Kampfmodulen. Ab 0,5 s vor dem Blick dreht es die Figur in die breiteste
    sichere Lücke nahe der Zielrichtung. Beim Auslösen einer Aktion aus seiner eigenen Warteschlange schaltet es
    „Auto face target“ ab und dreht nur, wenn das Ziel nicht im Kegel vor der Figur liegt oder die Richtung in einen
    Blick sieht; dann in das breiteste sichere Stück innerhalb des Kegels um das Ziel, 45° beim Auslösen, 75° während
    eines Zaubers. Gibt es dort keines, hält es die Aktion zurück. Eine Aktion aus der Warteschlange des Spiels – jede
    von RSR und jede von Hand – lässt sein Hook durch: Sie läuft in `_updateHook.Original` mit „Auto face target“, wie
    der Spieler die Option gesetzt hat, und dreht genau aufs Ziel (`UpdateDetour`). RSR sperrt es dann nur Zauber
    („BossModReborns Halt“).
  - *Befunde an RSR:*
    - A770–A776: RSR ließ das Spiel genau aufs Ziel drehen. Deshalb sperrte es jedes Ziel, in dessen genauer Richtung
      ein Auge lag, auch wenn eine Richtung innerhalb von 45° um das Ziel sicher war. Wer sich so stellte, dass das Ziel
      vorn und das Auge seitlich liegt, wurde trotzdem angehalten oder vom Spiel ins Auge gedreht. Ein Beispiel sind die
      Ahriman-Ebenbilder am Rand des zweiten Crucible-Bretts.
    - A774: Im Vorlauf drehte RSR in die Mitte der nächsten Lücke, bis zu 180°, also oft weg vom Ziel.
  - *Regel (A777, A778):*
    - *Beim Auslösen* einer Aktion mit Richtung, während ein Blick im Vorlauf liegt (`GazeWatch.PrepareFacing`):
      - Liegt das Ziel im 45°-Kegel vor der Figur und sieht sie in keinen Blick, bleibt die Richtung.
      - Sonst dreht RSR in die Mitte des breitesten sicheren Stücks innerhalb von 45° um das Ziel.
      - Gibt es dort keines und landet ein Blick innerhalb von Vorlauf plus Sperre der Aktion, weist RSR sie ab
        („Abweisen ohne sichere Richtung“). Sonst dreht RSR nicht; liegt das Ziel außerhalb des Kegels, lehnt das Spiel
        die Aktion ab.
      - In allen Fällen ist „Auto face target“ für diesen Aufruf aus und danach wieder wie zuvor.
    - *Wo das wirkt:* im Aufruf, mit dem das Spiel eine Aktion ausführt (`UseActionLocation`, RSRs `ActionManagerEx`).
      Dort kommt jede Aktion durch: die RSR drückt, die das Spiel aus seiner Warteschlange nachholt, und die der Spieler
      selbst drückt, solange RSR an ist und gekämpft wird, nicht nur RSRs eigener Druck (`BaseAction.Use`; A786): RSR
      drückt einen GCD, solange der Recast noch läuft. Das Spiel legt ihn dann in seine Warteschlange und führt ihn bis
      zu einer Animationssperre später aus, mit „Auto face target“, wie der Spieler die Option gesetzt hat. Dann dreht
      es genau aufs Ziel; liegt ein Auge 30° daneben, sieht die Figur hinein.
    - *Sperre:* Eine Aktion wartet nur, wenn es innerhalb von 45° um ihr Ziel keine sichere Richtung gibt. Für einen
      Zauber gilt zusätzlich: innerhalb von 75° bis zu seinem Ende plus Vorlauf. Das trifft vor allem den Wirkenden
      selbst, wenn sein Auge bei ihm liegt: Dort trennt keine Richtung Treffen und Blick. Gezählt wird ab dem Zeitpunkt,
      an dem das Spiel die Aktion ausführt: jetzt plus der Rest der Animationssperre, bei einem GCD auch der Rest des
      GCD. Bei einer Aktion, die den Spieler zu einem Gegner bewegt (`AffectsPosition`: Sprung, Ansturm), zählt die
      genaue Richtung zum Ziel, ohne Kegel, vom Druck bis zur Landung (ihre gemessene Sperre) plus Vorlauf: Bis zur
      Landung kann RSR die Figur nicht drehen (BossModReborn 100f4d5, Kommentar in `ActionManagerEx.cs`, Werkzeugquelle:
      „movement abilities … can take multiple frames until they allow changing facing“). Das gilt auch ohne
      `NeedToFaceTarget` (Thunderclap #25762, Slither #34646). *Schluss, unbelegt:* Während des Ansturms blickt die
      Figur in Laufrichtung, also zum Ziel; der 75°-Kegel eines Zaubers, als könne RSR während der Aktion wegdrehen,
      gilt hier nicht (A789).
    - *Wegdrehen im Vorlauf:*
      - Läuft ein eigener Zauber, den das Spiel noch nicht hat, dreht RSR innerhalb von 75° um dessen Ziel.
      - Sonst dreht es innerhalb von 45° um das aktuelle Ziel des Spielers, damit der Kampf weiterläuft.
      - Erst wenn dort nichts sicher ist, dreht es in die breiteste Lücke. Sicherheit geht vor dem Treffer.
    - Ohne „Turn away from gaze attacks“ oder ohne Messung gilt *Ohne Messung* unter „Zeitraum und Wegdrehen“.
  - *Optionen:*
    - (0) Nichts ändern: Das Spiel dreht beim Auslösen genau aufs Ziel, und RSR sperrt jedes Ziel, in dessen genauer
      Richtung ein Auge liegt (*Befunde an RSR*). Im Kampf: Wer richtig steht, wird angehalten oder ins Auge gedreht.
    - (1) Wie BossModReborn, mit 0,5 s Vorlauf ab Werk: Bei einer Verbindung, deren Antwort länger braucht, sieht der
      Server die Drehung zu spät; der Wert stünde ohne Beleg.
    - (2) Die Regel dieses Punkts mit dem gemessenen Vorlauf: Wer richtig steht, kämpft weiter; der Preis steht unter
      *Preis*.
    - *Gewählt:* (2). Nur sie erfüllt seine Vorgabe, ohne festen Wert.
  - *Im Kampf:*
    - *Crucible, zweites Brett:* Die Ebenbilder blicken von West und Ost, der Taurus steht nördlich. RSR greift den
      Taurus ohne Pause an, denn er liegt im Kegel und kein Auge davor. Das Spiel allein dreht bei jedem Druck genau zum
      Taurus; gesperrt würde nur, wenn ein Ebenbild in dieser genauen Richtung stünde.
    - *Ein Auge 30° neben dem Ziel:* Statt jede Sofortaktion auf das Ziel warten zu lassen, dreht RSR 30° zur anderen
      Seite: Das Ziel liegt im Kegel, das Auge 60° seitlich.
    - *Angra Mainyu, Zauber von 2,5 s, Blick nach 1,5 s:* Der Zauber beginnt; kurz vor dem Blick dreht RSR 60° weg. Er
      trifft, der Blick nicht.
    - *Sofortaktion auf den Wirkenden selbst, Auge bei ihm:* Sie wartet ab Vorlauf plus ihrer Sperre vor dem Blick bis
      zu dessen Paket.
  - *Gegenthese 1 (kein Defekt, er stellt sich selbst):* Gerade dann drehte das Spiel ihn beim nächsten Druck genau aufs
    Ziel. Nur RSR kann das beim Auslösen verhindern, und BossModReborn tut es nur für Aktionen aus seiner eigenen
    Warteschlange.
  - *Gegenthese 2 (die 45° oder 75° gelten nicht):* Beide Werte sind empirisch. Ist der Aktionskegel enger, lehnt das
    Spiel den Druck ab, und RSR versucht es im nächsten Bild; die Richtung ist sicher. Ist der Blickkegel des Servers
    breiter als 45°, liegt die gewählte Richtung womöglich darin, am ehesten bei einem schmalen Stück: Auge 5° neben dem
    Ziel, Richtung 42,5° auf der anderen Seite, Abstand zur Grenze 2,5°. Gemessen ist die Grenze bei 45°
    („Abstand zur Grenze“); den Abstand für Bewegung rechnet RSR selbst. RSR hält 1° Abstand zur Grenze
    („Rand der Messung“); einen größeren festen Abstand wie BossModReborns 5° (`_minWindow`) setzt es nicht: Er stünde
    ohne Beleg.
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ist RSR aus oder außerhalb des Kampfes, dreht das Spiel ihn
    beim eigenen Druck wie immer. Im Kampf mit RSR an fängt RSR auch seine eigenen Drücke ab (A786).
  - *Preis:* Während eines Vorlaufs schaut die Figur bis zu 45° neben das Ziel. Bei Angriffen von hinten oder der Seite
    zählt der Standort, nicht die Blickrichtung; Positionals ändern sich nicht.
- *Im Spiel auswerten und lernen* (A783; seine Vorgabe vom 14.11.2026:
  „bei testumsetzung darf bloß nicht der supergau entstehen, dass durch die neue regel sofort und immer bis zum fix
  gestorben wird … ingame auswertung und ingame daraus lernen“; dazu: „ziel ist es doch erst einmal ein tragfähiges
  theoretisches konzept zu haben. dass wird dann entweder durch interne tests untermauert, oder durch externe logs
  widerlegt oder auch untermauert“). Einordnung: Vorgabe.
  - *Was zählt als Eingriff:* jede Handlung RSRs wegen des Blicks: im Vorlauf gedreht (`TurnAway`, `PrepareFacing`),
    beim Auslösen eine Richtung gewählt, behalten oder die Aktion abgewiesen, oder ein Ziel aus der Wahl genommen
    („Anmelden“ unter „Lernen und gestufter Rückfall“). Auch die reine Sperre zählt: Ohne sie bliebe ein Blick mit
    falschem Sinn ungelernt, und RSR hielte bei jedem Wirken das Ziel zurück, das zum echten Auge dreht.
  - *Woran RSR es erkennt* (A786, an seinem Mitschnitt vom 13.11.2026, Angra Mainyu): Der Server schickt zu jedem Wirken
    ein Effekt-Paket an alle Ziele in Reichweite. Bei #3499 standen alle 24 Spieler darin. Wer getroffen wurde, trug den
    Effekt „Status setzen“ (0x0E) mit Verhängnis (210), die übrigen „verfehlt“ (1). Das Paket entscheidet:
    - *Wirken:* Das Paket kommt vom Wirkenden des Blicks mit dessen Aktion. Legt es dem Spieler einen schädlichen Status
      auf (`StatusCategory` schädlich), ist es ein Fehlschlag; Schaden allein zählt nicht („Was als Fehlschlag zählt“).
      Sonst ist der Blick vermieden, auch wenn der Spieler nicht im Paket steht.
    - *Helferfassung:* Ein Paket mit dem Namen des Blicks, das dem Spieler einen schädlichen Status auflegt, gilt als
      Fehlschlag desselben Blicks (#3499 zu #3281, die Strafaktion in Windurst).
    - *Marker:* Als Auge gilt ein wirkender Gegner, dessen Wirken mit dem Marker endet: Der Rest des Balkens liegt
      höchstens die gemessene Verzögerung bis zum Paket plus ein Bild (mit Messung: plus Vorlauf) unter dem Rest des
      Markers. Ist im Gebiet noch keine Verzögerung gemessen, nennt sie das Wirken selbst: Die Wirkzeit des Blatts minus
      die Länge des Balkens, den das Spiel zeigt (#3281 3,0 − 2,7 s; #3499 4,5 − 4,2 s) – das Stück, um das der Balken
      vor der Auflösung endet (A1320). Damit zählt auch vor dem ersten Paket nur ein Wirken, das mit dem Marker endet,
      gleich wie lang es ist. *Verworfen:* jeden Wirkenden gelten zu lassen (ein größerer Gegner, der etwas anderes
      wirkt, gälte als Auge, und RSR drehte bei „Look“ vom echten Auge weg, in Verhängnis oder Versteinerung), und nur
      ein Wirken mit der Blattdauer aus dem Markerpfad (ein Marker mit anders langem Wirken bliebe ohne Schutz). Nennt
      das Blatt keine längere Zeit als der Balken, gilt der Vorlauf allein; findet sich kein Auge, dreht das Spiel wie
      ohne die Regel. Einmal zugeordnete Augen
      bleiben (A791): Im letzten Stück wirkt das echte Auge nicht mehr, und dann passte jeder Gegner, dessen Wirken
      gerade endet, etwa ein Helfer mit einer Fläche. Neu zugeordnet wird nur, solange keines der bisherigen Augen wirkt
      und der Marker noch nicht in diesem Stück ist. Die Zeile „gaze: marker …“ nennt die Augen. Grund (A789): Der
      Balken eines Gegners ist 0,3 s kürzer als das Blatt (#3281 2,7 statt 3,0 s, #3499 4,2 statt 4,5 s); der Marker
      sagt „7s“, das Wirken #49121 hat 7,0 s im Blatt, also 6,7 s Balken. Mit dem Vorlauf allein fand RSR bei guter
      Verbindung kein Auge. Unter mehreren gilt der mit dem größten Trefferkreis. Der Marker bleibt fällig bis zu seiner
      Dauer plus dieser Verzögerung; BossModReborn löst ihn bei 7,1 s auf (`A35ShinryuParadox`). Gibt es kein solches
      Wirken, gilt der Marker nicht als Blick, und RSR tut nichts; der größte Wirkende, gleich was er wirkt, gilt nicht
      (A786).
    - *Marker, Status auf dem Spieler, Mitglied als Auge* (A791): Jedes Paket eines Gegners, das dem Spieler einen
      schädlichen Status auflegt, ab der Frist des Blicks (ein Bild früher) bis zur größten gemessenen Verzögerung plus
      Vorlauf danach, ist ein Fehlschlag („Urteil“ unter „Lernen und gestufter Rückfall“). Aufgelöst werden diese Blicke
      von Helfern ohne Wirken: Nymeia über #31316 und #31317, Lapis Manalis über #31385 (BossModReborns Enums,
      „Helper->self, no cast“); die Wirken in Windurst (#49121, #49161) sind laut BossModReborn nur Bild. Zählte nur das
      Paket des Auges, gäbe es nie einen Fehlschlag, und RSR schriebe „avoided“ ohne Beleg (A791). Ohne schädlichen
      Status schreibt es „avoided“, wo RSR für diesen Blick gedreht hat, sonst „held“ – nach einem Fehlschlag, bei
      ausgeschalteter Drehung, ohne gemessenen Vorlauf oder weil der Spieler schon richtig stand –,
      und vermerkt, dass kein Schaden zu sehen war (`GazeWatch.Survived`). *Preis:* Eine gleichzeitige Fläche mit
      schädlichem Status zählt als
      Fehlschlag, und RSR dreht für diesen Blick nicht mehr.
    - Automatische Angriffe (`ActionCategory` 1) zählen nie (A786): Sie gehören zu keinem Blick, und ein Tank steht im
      Zeitraum eines Markers fast immer unter ihnen.
    - *Frist ohne Paket:* Ein gewirkter Blick wartet auf sein Paket, bis der Kampf endet; erst dann schreibt RSR
      „gaze: unknown …". Ein Blick aus Status, Marker oder Mitglied hat kein eigenes Paket: Er schließt nach der größten
      im Gebiet gemessenen Verzögerung vom Balkenende bis zum Effekt-Paket plus Vorlauf. *Gemessen (14.11.2026, Brett 2,
      A801):* Mit dieser Frist auch für gewirkte Blicke schrieb RSR beim Tödlichen Strahl des Taurus (#48143)
      „unknown – its packet unseen" 0,15 s, bevor das Paket kam: Früh im Gebiet war die gemessene Verzögerung kürzer als
      diese. Nach Vorlauf plus Antwortzeit als vermieden zu schließen, fiele vor das Paket („Ende des Blicks“).
    - *Was als Fehlschlag zählt* (A801): ein schädlicher Status, den das Paket des Blicks auf dich legt. Ein Blick wirkt
      durch seinen Status (Verhängnis, Versteinerung, Lähmung); Schaden trifft oft auch, wer wegsieht. *Gemessen
      (14.11.2026):* Beide Tödlichen Strahlen trafen ihn abgewandt mit 1 % seiner LP und legten keinen Status. Zählte
      jeder Schaden (A801), hätte RSR das Paket gesehen, hätte es einen Fehlschlag gelernt, und da auch die Abgewandten
      Schaden nahmen, den Blick als widerlegt – RSR hätte dich bei ihm nicht mehr gedreht. Der Strahl ist selbst kein
      Blick („Nur der Name“); dass auch ein echter Blick Abgewandte mit Schaden trifft, ist
      unbelegt, und die Regel gilt als Vorsicht. *Preis:* Ein Blick, der nur
      Schaden macht, wer hinsieht, lernt keinen Fehlschlag; RSR dreht für ihn weiter. Gilt ebenso für die Gegenprobe an
      den anderen Getroffenen und für Blicke aus Status, Marker und Mitglied.
  - *Folge eines Fehlschlags* (A789, A791): Das Paket, das ihn zeigt, sagt auch, ob RSRs Annahme über Auge und Richtung
    stimmt. Gezählt werden die anderen Getroffenen: wie viele nach der Annahme ins Auge sahen, wie viele weg.
    - *Widerlegt* (Getroffene sahen weg, keiner hin; A813): RSR greift bei diesem Blick gar nicht mehr ein, also das
      Verhalten ohne die Regel. Grund: Ist das Auge oder die Richtung falsch, verhinderte die Sperre gerade die Aktion,
      die den Spieler zum echten Auge dreht.
    - *Bestätigt oder unbelegt* (sonst, auch ohne andere Getroffene): RSR dreht für diesen Blick nicht mehr und wählt
      keine Richtung, hält aber Aktionen über das ganze Wirken zurück, die genau ins Auge drehen würden, wie A770. Die
      Sperre dreht nicht selbst; sie nimmt nur Ziele aus der Wahl. Ohne andere Getroffene lässt RSR den Blick nicht ganz
      los (A791): Allein oder zu viert in Pilgers Pfad (Pakete mit 2 bis 3 Zielen, gemessen am 12.11.2026) hätte ein
      einziger Treffer sonst jeden weiteren Angriff auf Destrudo ins Auge gedreht.
    - *Zweiter Treffer:* Trifft der Blick den Spieler, während nur noch die Sperre gilt, lässt RSR ihn ganz los. Das
      deckt einen in Wahrheit umgekehrten Blick, bei dem die Sperre gerade die Ziele zum Auge hin ausnimmt. Was ein
      falsches Modell so höchstens kostet, steht unter „Lernen und gestufter Rückfall“, *Grenze*.
  - *Dauer:* bis RSR neu geladen wird, bei jedem Spielstart und mit jedem neuen Build; bei ihm je Build, weil er vor
    jedem Spielen kompiliert. Der Schlüssel ist der Blick selbst: beim Wirken seine Zeile, bei Markern die Marker-Art,
    bei Status die Status-Id (A809, „Lernen und gestufter Rückfall“), nicht je Gebietsbesuch (A789): Setzte jeder
    Gebietswechsel das zurück, kostete ein falsches Modell mit jeder neuen Runde desselben Dungeons erneut einen Tod.
    *Ausnahme:* „widerlegt“ bleibt über den Neustart (`RefutedGazes`, je Aktion mit Spielversion und der Art, als die RSR sie las: wegsehen oder hinsehen), bis
    sich eines von beiden ändert, denn sonst kostete dasselbe falsche Modell an jedem Spieltag erneut bis zu zwei Treffer. Eine neue erzeugte Blickliste löst
    den Eintrag nur, wo sie diese Aktion anders einstuft; an den übrigen ändert sie nichts. Nur gewirkte Blicke kann ein Paket widerlegen, deshalb stehen nur sie
    darin. Die Liste ist im Fenster der gelernten Werte zu sehen. *Abwägung:* Ein einzelner Fehlschlag verfällt wie bisher; er kann an einer späten Drehung
    liegen, und dauerhaft gespeichert nähme er dir den Schutz bei einem richtigen Modell. „Widerlegt“ beruht auf dem Paket selbst: Getroffen wurde, wer wegsah.
    Die Zeile „gaze: hit despite …“ steht im `DefenseTrace.log` und nennt die Folge.
  - *Messmittel für Richtung und Auge:* Zu jedem Paket eines Blicks schreibt RSR einmal, wie viele Spieler im Paket
    getroffen wurden und wie viele davon nach RSRs Annahme zum Auge sahen, ebenso für die Verschonten
    („gaze: landed …“). Widerspricht das der Annahme, etwa „getroffen, sah weg“, ist die Richtung oder der Ort des Auges
    falsch. Das belegt seine nächste Aufnahme, ohne dass er stirbt. *Vorhersage* (A786): Bei Angra Mainyu, #3499, zeigt
    die Zeile getroffene Spieler, die zum Auge sahen, und keine getroffenen, die wegsahen. Getroffene, die wegsahen,
    widerlegen den Ort.
  - *Gegenthese 1 (falscher Fehlschlag):* Eine gleichzeitige andere Wirkung mit demselben Namen, oder bei Marker, Status
    und Mitglied ein anderer Treffer, kann als Fehlschlag zählen. *Preis:* RSR dreht bei diesem Blick bis zum nächsten
    Laden nicht mehr und sperrt nur noch, das kostet Schaden. Ganz los lässt es ihn nur, wenn das Paket die Annahme
    widerlegt oder der Blick ein zweites Mal trifft.
  - *Gegenthese 2 (Fehlschlag, während RSR nur sperrte):* Dann sah der Spieler selbst hin, und RSR lernt einen
    Fehlschlag, den es nicht verursacht hat. *Preis:* Sperre statt Drehung für diesen Blick, nach einem weiteren Treffer
    nichts. Ohne dieses Lernen gäbe es für einen Blick mit falschem Sinn keine Grenze (Gegenthese unter
    „Lernen und gestufter Rückfall“).
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ein Status, den der Server ohne das Paket des Blicks setzt,
    etwa über eine andersnamige Aktion, erkennt RSR nicht. Bei Angra Mainyu steht Verhängnis im Paket
    („Lücke ohne BossModReborn ab 7.5.8.16“). Für andere Kämpfe entscheidet die Zeile „gaze: landed …“.
- *Im Kampf:* Während der 4,5 s von #3499 kämpft RSR weiter, auch auf Angra Mainyu, bis Vorlauf plus Sperre einer Aktion
  vor dem Blick. Ab dann bis zu seinem Paket drückt es nichts mehr auf ihn und nichts auf ein Ziel, für das im Kegel
  keine sichere Richtung bleibt, und es dreht die Figur weg. Der Ausfall schrumpft so von zwei GCDs auf Vorlauf plus
  Sperre einer Aktion und die Zeit bis zum Paket. Der Heiler heilt weiter, denn Heilungen auf ein Mitglied drehen nicht; eine Bodenheilung und
  Zermürben oder Stumpfsinn auf den Wirkenden warten bis zum Paket. Schutz für einen Treffer, der in diese Zeit fällt, geht deshalb vorher: Das Fenster, in dem
  RSR auf einen angekündigten Treffer antwortet, öffnet zwei GCDs und schließt einen GCD vor ihm und ist damit länger als Vorlauf, Sperre und Paketzeit zusammen. Ein Ziel in
  einer anderen Richtung bleibt wählbar. Ohne Messung im Gebiet hält RSR das ganze Wirken zurück; dann setzen Nahkämpfer
  ein bis zwei GCDs aus, wie es die Mechanik von Spielern verlangt.
- *Mehrere Blicke zugleich* (sein Hinweis, 13.11.2026: auf dem zweiten Crucible-Brett
  „von den Seiten Ringe … mehrere Punkte, von denen man sich wegdrehen muss“). Am Mitschnitt vom 11.11.2026 (15:42 und
  15:58):
  - Der Taurus ruft zwei Ahriman-Ebenbilder an die Ränder, bei x 502 und 538 (der Mittelpunkt liegt bei 520), also West
    und Ost.
  - Jedes wirkt „Tödlicher Blick“ selbst (#48152, ohne Fläche) und über einen Helfer an derselben Stelle (#48153, Kreis
    50 Yalm), je 4,5 bis 5 s. Zwei solche Wellen folgen 4 s nacheinander.
  - Keine der beiden Aktionen trägt das Blick-Kennzeichen; beide heißen wie #3281 und zählen deshalb als Blick.
  - Jeder Wirkende sperrt ±45° um seine Richtung. Ein Ziel bleibt wählbar, solange innerhalb von 45° um es eine Richtung
    außerhalb beider Bögen liegt („Richtig stehen und weiter treffen“). Bei einem Auge ist nur ein Ziel gesperrt, das auf 1° genau in dessen
    Richtung liegt („Rand der Messung“). Liegen beide Ebenbilder links und rechts des Ziels und höchstens 92° auseinander, verschmelzen ihre
    Bögen und decken oft den ganzen Kegel um es. *Gerechnet* (Brett 39 × 30 Yalm, Taurus in der Mitte): Der Taurus ist auf 22 % der Fläche gesperrt, bis
    6 Yalm Abstand auf 5 %, ab 12 Yalm auf 35 %. Ein Magier am Süd- oder Nordrand greift ihn in beiden Wellen also nicht an. Steht der Spieler westlich der Mitte auf der Linie der
    Ebenbilder, liegt der Taurus genau vor dem östlichen und bleibt gesperrt, bis beide Wellen gelandet sind. Einen Yalm
    neben der Linie und 10 Yalm vom Taurus liegen Taurus und Auge 3,7° auseinander, und der Taurus ist frei. Sperren die Blicke jede Richtung,
    drückt RSR keine Aktion, die dreht.
  - BossModReborn führt #48153 im Modul (`TaurusPiece`, `CastGaze`, höchstens zwei).
- *Blicke ohne Kennzeichen, aus BossModReborns Modulen* (A772; sein Hinweis, 13.11.2026:
  „Einen ähnlichen Effekt hatte beatrice aus Troja“).
  - Beatrice (Fell Court of Troia) wirkt „Tödliche Vorsehung“ über Helfer: #29821 (5 s, ein Blick) und #29828 (8 s, zwei
    zugleich). Danach folgt Verhängnis #3364; Esuna wirkt hier (`CanDispel` true).
  - Beide tragen nicht das Kennzeichen 25, sondern die Wirk-Effekte 295 und 319 (`z5d1_magannoganko`, nur dieser Kampf).
    Das Blatt markiert Blicke also nicht einheitlich. Das Kennzeichen und der Name hätten beide übersehen.
  - BossModReborn führt Blicke je Kampf in seinen Modulen (`Components.CastGaze`, `CastGazes`; BSD-3, Werkzeugquelle).
    `gaze_actions.py` liest daraus nur die Ids und ob der Blick umgekehrt ist (`inverted`). Es schreibt sie nach
    `GazeActions.g.cs` und prüft sie in der CI gegen das Aktionsblatt. Eigene Blickformen eines Moduls (`GenericGaze`)
    bleiben außen vor; ihre Ids stehen nicht im Aufruf. Ausgenommen sind die Klassen unter *Unsicher*
    („Umkehrung und Auge zur Laufzeit“).
  - *Umgekehrter Blick:* Dort trifft, wer wegsieht. Für diese Ids gilt die Regel umgekehrt. Eine Aktion, die dreht,
    nimmt ein Ziel nur, wenn innerhalb von 45° um das Ziel eine Richtung liegt, die das Auge innerhalb von 45° ansieht,
    also ein Ziel bis knapp 90° neben der Richtung des Wirkenden. Der Name zählt als umgekehrt nur, wenn ihn ausschließlich
    umgekehrte Blicke tragen („Ave Maria“); tragen ihn beide Arten, zählt er nicht.
  - *Stand der Liste* (A1054, A1211): Commit von BossModReborn und Zahl der Blicke stehen im Kopf und in der Liste der erzeugten Datei
    (`GazeActions.g.cs`). Der Generator läuft mit jeder Erfassung von BossModReborn in `source_versions.json`;
    `gaze_actions.py --check` weist in der CI und im Pre-Push-Gate eine Liste aus einem anderen Stand ab. Grund: Ein
    neuer Stand bringt Blicke, die RSR sonst nicht kennt. Die Liste blieb vom 13.11. bis 12.12. beim Stand 35a908ad7,
    obwohl am 05.12. 30dea8fa2 als ausgewertet erfasst wurde; dessen Module hätten netto 13 Blicke mehr geliefert. Der
    Stand 078172423 brachte 15 Blicke mehr, darunter #3499 (Angra Mainyu), `A22Forgall`, `Ex4RubyWeapon` und #49434
    (`KingAhrimanPiece`, Crucible); #7197 (`A36DiabolosHollow`) fiel heraus, weil das Modul sein Auge seitdem selbst
    setzt (`GenericGaze`, unsicher). e5bdd0b6d bringt #3230 Seelenschauer (Wanderer's Palace (Hard), Verhängnis): Das
    Blatt führt den Wirk-Effekt 24, nicht 25, und der Name ist kein Blickname (xivapi v2, 19.12.2026); RSR dreht dort
    jetzt weg. Neu erkannt sind nur Blicke, die weder das Kennzeichen noch den Namen eines Blicks tragen; #3499 (Name)
    und #49434 (Kennzeichen 25, xivapi v2, 17.12.2026) deckten beide schon.
  - *Gegenthese (veraltet):* Ein neuer Kampf kommt erst mit dem nächsten Lauf des Generators. Bis dahin gelten das
    Kennzeichen und der Name.
- *Was ohne die Regel schützt:* BossModReborn, wie unter *Was BossModReborn tut* („Richtig stehen und weiter treffen“):
  Es dreht vor einem Blick, den es kennt, lässt aber Aktionen von RSR und von Hand durch, und eine solche Aktion dreht
  genau aufs Ziel. Upstreams Liste „Gaze/Stop“ führt fünf Aktionen (#3715, #3719 bis #3722) hinter
  „Stop acting while an enemy casts a Gaze/Stop action (Experimental)“ (ab Werk aus) und sperrt nur Zauber
  (`AutoStatus.NoCasting`); sie besteht neben der Regel fort.
- *Lücke ohne BossModReborn ab 7.5.8.16* (sein Hinweis, 13.11.2026:
  „In Welt der Dunkelheit besteht das Risiko Doom zu bekommen … bmr hat da anscheinend auch keinen Schutz“): Wer ohne
  BossModReborn oder mit einer Fassung bis 7.5.8.15 spielt, ist ohne die Regel vor einem Blick ohne Kennzeichen nicht
  geschützt. Belegt an seinem Mitschnitt vom 13.11.2026, 18:26 bis 18:28: Angra Mainyu wirkt „Tödlicher Blick“ zweimal
  zugleich.
  - #3281 dauert 3 s und trägt das Blick-Kennzeichen (`VFX` 25). Ein Helfer wirkt #3499, 4,5 s, ohne Kennzeichen.
  - Verhängnis (#210, 10 s) kam beide Male 0,6 s nach #3499, zuerst auf 2, dann auf 9 Spieler.
  - BossModReborns Modul `A31AngraMainyu` führt #3499 seit 7.5.8.16 (6489ec632) als `MortalGaze2` (`CastGaze`). Bis
    7.5.8.15 kannte es nur #3281, seine Automatik erkannte #3499 nicht, und nach #3281 drehte BossModReborn nicht mehr
    weg; eine Aktion auf den Boss drehte die Figur in den zweiten Blick.
  - Verhängnis lässt sich hier nur auf einer leuchtenden Glyphe aufheben (consolegameswiki, „Doom (Status Effect)“),
    also durch Bewegung, und Esuna wirkt nicht (`CanDispel` false). RSR bewegt selbst nicht; liefert BossMods Modul eine
    Heilzone für Verhängnis, führt BossMod ihn über RSRs Voreinstellung dorthin
    („Tödlicher Zähler: BossMod führt dich zur Heilung“). Den Blick selbst verhindert nur das Nicht-Hinsehen.
- *Optionen:* (0) nichts. (1) Upstreams Liste „Gaze/Stop“ füllen: eine Id je Kampf, und sie sperrt nur Zauber. (2)
  Nur BossModReborn fragen: Seine verbotenen Richtungen gibt es erst ab 7.5.8.40 heraus, ohne es fehlte jeder Schutz, und #3499
  kannte es bis 7.5.8.15 nicht. Als zweite Quelle nimmt RSR sie auf („BossModReborns verbotene Richtungen“).
  (3) Die Regel „Nicht in einen Blick drehen“. *Gewählt:* (3). Sie deckt jeden Kampf aus dem Blatt, auch ohne
  BossModReborn, und mit ihm wirkt sie in dieselbe Richtung. Kennt nur BossModReborn ein Auge, hält RSR sich beim eigenen
  Drehen davon fern. Drehen beide trotzdem gegeneinander, misst das RSR („gaze: turn undone …“) und hält dann zurück (Gegenthese 2 unter
  „Zeitraum und Wegdrehen“).
- *Gegenthese 1 (kein Defekt, er dreht sich selbst weg):* Das tut er, und RSR drehte ihn mit der nächsten Aktion zurück.
  Am Mitschnitt: Das Verhängnis traf 9 von 24, alle nach #3499.
- *Gegenthese 2 (Option falsch, gleicher Name ist kein Blick):* Einige der 45 Namensvettern ohne Marke könnten
  Begleitaktionen ohne Blick sein. *Preis:* Für ein Wirken hält RSR Aktionen in einer Richtung zurück, ein bis zwei
  GCDs. Gewogen gegen Versteinerung oder Verhängnis wiegt das wenig. Für Namensvettern mit eigener anderer Wirkmarke
  hält die Gegenthese (Tödlicher Strahl des Taurus, A846); sie zählen deshalb nicht als Blick („Was ein Blick ist“). Für
  die ohne Marke bleibt der Preis.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ohne „Turn away from gaze attacks“ oder ohne gemessenen Vorlauf
  dreht RSR ihn nicht weg, wenn er schon mit Blick zum Wirkenden steht; das kann dann nur er oder BossModReborn. Mit der
  Option dreht RSR im Vorlauf weg, und das Auslösen wählt die Richtung auch für Bodenzauber, zum Ort hin (A774, A786).

- *Umkehrung und Auge zur Laufzeit* (A776; seine Hinweise vom 13. und 14.11.2026:
  „Bei kefka … wird ein Fragezeichen beigepackt. Hinsehen ist da dann wegsehen und umgekehrt. Solche Sonderfälle gibt es
  auch woanders“; „beim endboss des letzten ally raids windurst scheint bmr einige Dinge falsch zu interpretieren“).
  Einordnung: Hinweise.
  - *Erhebung* (BossModReborn 8ad17f97f, gezählt am 14.11.2026): alle 24 Klassen, die einen Blick selbst bauen
    (`GenericGaze`), dazu die Blätter `Lockon` (726 Zeilen) und `Status` (5.851 Zeilen, englisch). Auslöser und Ort des
    Auges:
    - *Eigene Aktion für die Täuschung:* Kefka in O8S wirkt „Indolent Will“ (#10468, lila Auge, wegsehen) oder
      „Ave Maria“ (#10467, gelbes Auge mit Fragezeichen, hinsehen; consolegameswiki, O8S). Das Fragezeichen ist eine
      eigene Aktion. „Ave Maria“ tragen nur umgekehrte Blicke, auch O8Ns #10539; RSR führt #10467 deshalb als umgekehrt
      (*Regel*, Wirken).
    - *Kopfmarker:* Der Windurst-Endboss (BossModReborn `A35ShinryuParadox`) setzt je Spieler „Look“ (`Lockon` 681,
      `z6r3_b4_lock_lk_7s_c0k2`) oder „No Look“ (680, `…_no_lk_7s…`). Zeitgleich endet ein Wirken von 7 s: in Phase 1
      von Shinryu (#49121), in Phase 2 vom Hollow King (#49161); das Wirken selbst ist nur Bild. In Phase 2 löst
      das Paket #49163 den Blick auf, 0,3 bis 0,4 s nach dem Balken von #49161. BossModReborn setzt das Auge in beiden Phasen auf
      Shinryu (`PrimaryActor`, 7.5.8.40). In Phase 2 wirkt aber der Hollow King, und 22 von 23 Getroffenen sahen höchstens 60° neben den Wirkenden (Messung unter
      *Regel*): Das Auge ist der Wirkende, und BossModReborn dreht in Phase 2 vom falschen Gegner weg. Im ganzen Blatt tragen nur diese zwei Marker „lk“ im Namen.
    - *Status auf dem Spieler:* „Arcane Attraction“ (3385) und „Attraction Reversed“ (3386) bei Althyk und Nymeia
      (Euphrosyne). Der Text sagt es selbst: „Seduced if gazing at Nymeia“ und
      „… if looking away from Nymeia when this effect expires“. Sonst trägt kein Status diese Form.
    - *Ein Mitglied wird zum Auge:* „Glassy-eyed“ (3511, Lapis Manalis:
      „unleash a petrifying attack in all directions“). Wer den Status trägt, wird beim Ablauf zum Auge für alle
      anderen. „Spell-in-Waiting: Shadoweye“ (1812, 2456) sagt nur „Designated target of Shadoweye“; Shadoweye trägt
      weder das Kennzeichen noch den Namen eines Blicks, und die Id im Ultimate führt BossModReborn nur im selbst
      gebauten Blick.
    - *Auge woanders als beim Wirkenden:* BossModReborns `CastGaze` setzt das Auge an den Ort des Wirkens
      (`spell.LocXZ`). Den liest es aus dem Paket des Zauberbeginns (`ProcessPacketActorCastDetour`), mit dem Kommentar
      „unfortunately, game only saves cast location for area-targeted spells“. RSR nahm den Wirkenden. Bei Thordan
      (#5257, `VFX` 25) liegt das Auge am Ort; bei Merciful Moon (#23212, `VFX` 25) an einer erzeugten Kugel; in P8S
      (#31019, gleichnamig) bei den Gorgonen.
    - *Umkehrung, die RSR nicht lesen kann:* Kefkas Statuen im Ultimate (Animation einer Figur), Nier „Distortion“
      (Animation), Owain (Verbindung), „Cursed Shriek“ im Ultimate (echt oder falsch nach einem Status des Bosses mit
      Zusatzwert), Bozja CE34 (das Wirken des Bosses kehrt die Augen um). Ebenso Lala (Ausrichtung aus mehreren Status)
      und das Erosive Eye (Reihenfolge der Wirken). Shadoweye (*Ein Mitglied wird zum Auge*) und
      „petrifying light upon those nearby“ („Crown of the Gorgon“, „Authority's Gaze“): Der Text sagt Nähe, nicht Blick,
      und trennt beides nicht.
  - *Regel:* RSR führt jeden Blick als Auge mit Ort, Richtung (normal oder umgekehrt) und Restzeit. Geprüft an allen
    Zeilen (14.11.2026): Die Statusregel trifft genau 3385 und 3386, die Markerregel genau 680 und 681, die Regel für
    ein Mitglied genau 3511. Die Quellen:
    - Wirken: Kennzeichen und Name wie unter „Nicht in einen Blick drehen“; dazu gilt ein Name, den nur umgekehrte
      Blicke tragen, als umgekehrt (#10467). Ein Name, den beide Arten tragen, zählt nicht. Das Kennzeichen `VFX` 25
      zählt nicht für eine Aktion, deren Name ein umgekehrter Blick trägt: Es sagt nicht, in welche Richtung der Blick
      wirkt. #27363 und #27369 heißen „Avert Your Eyes“, tragen beide das Kennzeichen, und #27369 ist umgekehrt (xivapi,
      14.11.2026). Namen vergleicht RSR am englischen Blatt, wie die Zählung der Namensvettern; im deutschen Client
      trennen die Namen anders.
    - *Ort des Auges:* Bei einer Aktion mit Bodenziel (`TargetArea`) der Ort des Wirkens, sonst der Wirkende. Der Client
      hält den Ort nur bei Bodenzielen (BossModReborns Kommentar unter *Auge woanders als beim Wirkenden*); bei anderen
      Aktionen kann dort ein alter Ort stehen. RSR liest den Ort deshalb nicht bei jeder Aktion (A786). Am Mitschnitt
      vom 13.11.2026: Der Ort im Paket (ACT-Zeile 263) ist bei #3499, #3281, den Crucible-Blicken und Destrudo die
      Position des Wirkenden (höchstens 0,24 Yalm Abstand). Den Helfer von #3499 setzt das Spiel 45 ms vor dem
      Zauberbeginn auf Angra Mainyus Position (Zeile 271); die 4,7 Yalm Abstand, die A786 las, stammten aus dem
      veralteten Feld der Zeile 20.
    - Status auf dem Spieler nach seinem Text: „if gazing at / looking at <Name> when this effect expires“ ist ein
      Blick, „if looking away from <Name> …“ ein umgekehrter. Das Auge ist der nächste Gegner mit diesem englischen
      Namen, die Restzeit die des Status.
    - Kopfmarker auf dem Spieler, deren Effektpfad „_no_lk_“ (wegsehen) oder „_lk_“ (hinsehen) trägt, mit der Dauer aus
      dem Pfad („7s“). Augen sind unter den Gegnern, deren Wirken mit dem Marker endet („Marker“ unter
      „Im Spiel auswerten und lernen“), die mit dem größten Trefferkreis: in Phase 1 Shinryu und sein Teil
      „ShinryuGroin“ (beide 25 y, beide wirken #49121/#49122), in Phase 2 der Hollow King (25 y). Liegen zwei Augen in
      verschiedenen Richtungen, gilt jedes; bei „Look“ bleibt nur eine Richtung, die beide ansieht. *Belegt* an den
      Mitschnitten vom 02. bis 19.12.2026 (sechs Abende; je Träger des Markers der Winkel zwischen Blickrichtung und dem
      Wirkenden beim Paket): Von 23 mit „No Look“ Getroffenen sahen 22 höchstens 60° neben ihn, von 40 Verschonten sahen
      39 mindestens 76° daneben; mit „Look“ umgekehrt.
    - *Zeitpunkt beim Marker:* Der Blick fällt mit dem Balkenende des Wirkenden, nicht mit dem Ende des Markers. Der
      Marker läuft 7 s, der Balken endet 6,7 s nach dem Zauberbeginn und damit rund 0,2 s vor dem Marker; das Paket kommt
      0,3 bis 0,4 s nach dem Balken, wie bei jedem Blick („Ende des Blicks“). RSR nimmt deshalb als Restzeit den Balken des
      Auges, solange dessen Ende höchstens um die gemessene Verzögerung vor dem des Markers liegt; ohne Auge oder Messung
      den Marker. *Grund:* Nach dem Marker gerechnet drehte RSR am 16.12.2026 erst 0,2 s vor dem Balkenende, und am 19.12.
      drehte BossModReborn (0,5 s vor 7,1 s) ebenso spät, während RSR noch zurückhielt. Beide Male stand er auf 1 LP,
      am 19.12. mit 60° Abstand. *Abstand beim Marker:* Die Grenze des Kegels liegt nach der Messung irgendwo bis 76°; ob sie wie bei
      gewirkten Blicken bei 45° liegt, ist unbelegt. RSR rechnet deshalb beim Marker zum Wegsehen mit 76° beiderseits des Auges (`WidenMarkers`), und nur
      wo dann keine Richtung sicher bleibt, mit 45°. Es dreht also auch, wer 60° danebensteht. Das kostet etwas, wenn ein zweites Ziel in diesem Bereich steht, und
      einen Zauber auf das Auge, der in den Blick hinein liefe: Ihn beginnt RSR nicht. *Bilanz:* Aktionen mit Richtung zum Auge ruhen
      0,2 s früher, bei den wenigen Markern eines Kampfs; dafür kommt die Drehung beim Server an. *Falsifikation:* „Der Kegel ist
      weiter als 45°“ – nicht widerlegt: Bei gewirkten Blicken zeigen 117 Ziele die Grenze bei 45°, und
      seine Richtung wechselte erst 0,1 bis 0,2 s vor dem Balken; beides sagt über die übrigen Getroffenen zwischen 45° und 60° nichts. Daher der
      größere Abstand (Vorhersage `gaze-marker-by-the-bar`). „Ausgeliefert, und nichts ändert sich“ – ohne
      gemessene Verzögerung gilt weiter der Marker; gemessen wird sie an jedem Wirken des Gebiets.
    - Mitglied als Auge nach dem Statustext („petrifying attack in all directions“), ein normaler Blick vom Träger aus,
      solange der Träger nicht der Spieler ist und lebt.
    - *Unsicher:* Ids, die BossModReborn nur in selbst gebauten Blicken führt, zählen nicht als Blick, auch mit
      Kennzeichen oder Namen. Ausgenommen sind Klassen ohne Umkehrung und ohne Einstellung des Moduls, die das Auge beim
      Wirken an dessen Ort setzen (Thordan Extrem, Cloud of Darkness „Break IV“) oder an die Position des Wirkenden mit dem
      Ende seines Balkens (Thordan Unreal, #35272 und #35273; A1419). Diese Ids führt `gaze_actions.py` als Blick.
      - *Das Auge steht beim Wirkenden.* Alle diese Aktionen sind Kreise ohne Bodenziel (xivapi v2, 23.12.2026); das Spiel legt
        einen solchen Kreis um den, der ihn wirkt. Dieselbe Mechanik steht in BossModReborn zweimal: In Extrem liest das Modul
        den Ort des Wirkens, in Unreal die Position des Wirkenden. Das zweite Auge des Kampfs (#5258, #35273) wirkt ein Helfer,
        der am Drachenauge steht. Bei „Break IV“ streicht das Modul ein Auge erst, wenn der Helfer mit der Wirkung am selben
        Ort steht wie der sichtbare Wirkende. *Gemessen* an 27 Mitschnitten: 5.981 Wirken von 651 Kreisaktionen ohne Bodenziel;
        bei 5.714 (96 %) lag der Paketort höchstens 1 Yalm neben dem Wirkenden, und die übrigen lesen zum Teil eine alte
        Position. Diese Blicke selbst enthält kein Mitschnitt.
      - *Draußen bleibt* P8N (#30972): Dort steht das Auge zwar beim Wirkenden, der Blick fällt aber 1,5 s nach dem Balken. RSR
        gäbe die Drehung zu früh frei.
  - *Optionen:* (0) nichts: RSR dreht bei Ave Maria in O8S und bei „Look“ in Windurst in den Tod, wo es angreift, und
    bei Merciful Moon und P8S vom falschen Punkt weg. (1) Nur die unsicheren Ids herausnehmen: Das beseitigt die falsche
    Richtung, schützt aber bei Kefka, Nymeia und Windurst nicht. (2) Die *Regel* dieses Punkts. *Gewählt:* (2).
  - *Gegenthese 1 (kein Defekt, BossModReborn regelt es):* Er will Schutz ohne BossModReborn (A773). Und in Windurst,
    Phase 2, irrt BossModReborn nach seinem Modul.
  - *Gegenthese 2 (Option falsch, der größte Wirkende ist nicht das Auge):* Wirkt beim Marker ein größerer Gegner etwas
    anderes, dreht RSR vom falschen Punkt. Bei „Look“ heißt das: weg vom echten Auge, also in den Tod. Deshalb zählt nur
    ein Wirkender (A786), dessen Wirken mit dem Marker endet („Im Spiel auswerten und lernen“). In Windurst haben neben
    Shinryu, seinem Teil und dem Hollow King nur Helfer (0,5 y), Sphären (1 y), Gulool Ja Ja (5 y) und eine unbenannte
    Figur (2 y) einen Kreis. *Preis:* in einem anderen Kampf mit Marker eine falsche Richtung für höchstens die
    Markerdauer. Bisher gibt es nur diesen einen Kampf.
  - *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Kefkas Statuen, Distortion und Owain sieht RSR nicht. Dort
    tut RSR nichts, wie ohne die Regel, und der Spieler oder BossModReborn dreht.
  - *Gegenthese 4 (falsche Zuordnung des Namens):* Ein Gegner mit dem Namen aus dem Statustext muss nicht das Auge sein,
    wenn mehrere so heißen. Gewählt wird der nächste. Bei Nymeia gibt es eine.
  - *Gegenthese 5 (das Kennzeichen sagt die Richtung nicht):* Von den Aktionen mit `VFX` 25 führten BossModReborns
    Listen am 14.11.2026 (8ad17f97f) 60, darunter eine umgekehrte (#27369); jede andere zählt als normaler Blick. Ist
    einer davon umgekehrt, dreht RSR vom Auge weg, das man ansehen muss. So hält es BossModReborns Automatik ohne Modul
    auch. *Preis:* ein Treffer je Blick und Laden, dann nur noch die Sperre. Nur zu sperren statt zu drehen, nähme den
    Schutz bei den Blicken, für die es gebaut ist: Destrudo in Pilgers Pfad (#44355) steht in keiner Liste.
  - *Im Kampf:*
    - O8S, Ave Maria: RSR dreht im Vorlauf zur Statue hin und nimmt kein Ziel mehr, das ihn wegdreht.
    - Windurst mit „Look“: Er schaut den Boss an. RSR greift weiter an, denn der Angriff dreht zum Boss.
    - Windurst mit „No Look“: RSR dreht ihn im Vorlauf weg.
    - Euphrosyne: Mit „Attraction Reversed“ hält RSR Ziele, die von Nymeia wegdrehen, und dreht zu ihr. Beschleunigt
      Althyk die Frist, dreht es nach der wirklichen Zeit („Status, unter denen nicht gehandelt werden soll“,
      *Beschleunigte Frist*).

### Anforderungen und tragende Annahmen (Blickwache)

Wofür jede Mechanik der Blickwache da ist, was sie kostet und welche Annahme sie trägt (A792). Prüfgrad: statisch, an
seinen Mitschnitten und im Spiel zum Teil. Beobachtet ist am Tödlichen Strahl des Taurus (#48143, Crucible, Brett 2,
14. bis 16.11.2026), den RSR über den Namen als Blick nahm: das Wegdrehen, die Frist ohne Paket (A801) und der gestufte
    Rückfall – nach dem ersten Treffer nur noch Sperre, nach dem zweiten dem Spieler überlassen (A828). Der Strahl ist
    kein Blick (A846, „Was ein Blick ist“). Am 17.11.2026 folgte auf jede Drehung kein Treffer (Vorhersage
    `gaze-no-hit-after-turn`, A877). Nicht beobachtet sind ein echter Blick mit seinem Paket und Urteil (#3499) und die
    Augen aus Marker, Status und Mitglied.

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| B1 | Wirken ohne BossModReborn und wo er irrt (13.11.) | jeder Blick aus Blatt, Liste, Name, Status, Marker zählt, ohne BossModReborn zu lesen | „Nicht in einen Blick drehen“, „Umkehrung und Auge zur Laufzeit“ | statisch, Blätter, Mitschnitte | Zeilen „gaze: …“ ohne BossModReborn |
| B2 | Richtig stehen, weiter treffen, nicht anhalten (14.11.) | keine Sperre und keine Drehung, wenn die Richtung sicher ist und das Ziel im Kegel liegt | „Richtig stehen und weiter treffen“ | statisch, Modell | keine „holding“-Zeile bei sicherer Richtung |
| B3 | Kein Supergau, im Spiel lernen (14.11.) | ein falsches Modell kostet je Blick höchstens zwei Treffer je Laden von RSR | „Im Spiel auswerten und lernen“ | statisch; im Spiel am Taurus, Crucible, 15.11.2026 (A828) | „hit despite“, „hit again“ |
| B4 | Sicherheit vor Schaden, nach Wahrscheinlichkeit | gesperrt wird nur, wo keine sichere Richtung trifft | „Sperre“ | statisch | Zahl der „holding“-Zeilen |
| B5 | Alle Jobs (Universell zuerst) | jede Aktion mit Richtung, Nahkampf eingeschlossen | „Was ein Blick ist“ | Blatt (Reichweite −1) | Waffenfertigkeit in „turned … for an action“ |
| B6 | Keine Bewegung (Spielweise) | Die Blickwache dreht, bewegt aber nie; die Bewegung in die Seite (Konzept 02, „Positionals: wo stehen, wer bewegt, wann True North“) schaltet RSR nicht ein, solange ein Blick ansteht – Gehen dreht die Figur | „Drehen“ | Code | – |

*Mechanik, je mit Anforderung und Preis:*
- *Sperre* (B1, B4): nimmt Ziele aus der Wahl. Preis: Schaden, wo kein sicheres Stück trifft.
- *Drehen im Vorlauf* (B2): statt das ganze Wirken zu sperren. Preis: ein Zauber außerhalb von 75° bricht ab.
- *Auslösen ohne „Auto face target“* (B2, B1): Ohne ihn dreht jede Aktion, auch aus der Warteschlange des Spiels, genau
  aufs Ziel. Preis: die Figur sieht bis zu 45° neben das Ziel.
- *Ein Zeitraum für Sperre, Richtung und Lernen: Vorlauf plus Sperre der Aktion* (B4, B3; A809): Die Richtung einer
  Aktion hält der Server eine Weile (T1). Jeder Blick, der in diesem Zeitraum landet, zählt dreifach gleich: Die Wahl
  der Ziele sperrt ein Ziel, für das keine sichere Richtung im Kegel bleibt; das Auslösen wählt die Richtung gegen ihn;
  und er wird zum Lernen angemeldet, sobald RSR seinetwegen handelt („Lernen und gestufter Rückfall“). Grund: Zählten
  die Sperre nur den Vorlauf und die Anmeldung nur Blicke im Vorlauf, ging eine Sofortaktion auf den Wirkenden 0,19 s
  vor dem Balkenende ins Auge (gemessen 11.11.2026, „Richtung einer Aktion“), und eine früh gewählte Richtung blieb
  ungelernt. Preis: Auf den Wirkenden wartet eine Aktion ab Vorlauf plus ihrer Animationssperre vor dem Blick statt erst
  ab dem Vorlauf.
- *Abweisen ohne sichere Richtung* (B4, B1; A809): Findet das Auslösen für einen Blick in diesem Zeitraum keine sichere
  Richtung im Kegel der Aktion, geht sie nicht – auch aus der Warteschlange des Spiels und von Hand gedrückt.
  BossModReborn lässt im selben Hook alles durch und hält über seine KI und über „NoCasting“ („BossModReborns Halt“);
  RSR hält hier, weil es Blicke kennt, die BossModReborn nicht kennt (#3499 über den Namen, bis BossModReborn 7.5.8.15).
  Ginge die Aktion, liefe sie mit der Richtung auf das Auge. Preis: Ein eigener Druck auf den Wirkenden geht in diesem
  Zeitraum nicht; die Spur sagt es einmal je Blick („gaze: refused …“, mit dem Blick, der die Richtung nimmt, auch
  einem, der nur noch sperrt). Legt das Spiel RSRs Druck in die Warteschlange und weist RSR ihn bei der Ausführung ab,
  zählt RSR ihn trotzdem als gedrückt; da die Sperre der
  Ziele dieselben Blicke zählt, geschieht das nur, wenn sich die Lage zwischen Druck und Ausführung ändert. Mit
  „Turn away from gaze attacks“ aus und ohne gemessenen Vorlauf weist RSR nichts ab.
- *Rand der Messung* (B4; A809): RSR wählt seine Richtung mit 1° Abstand zur Grenze von 45°. Gemessen: der letzte
  Getroffene 44,2°, der erste Verschonte 45,1° vom Auge (#3499, #44355, #48153, 117 Ziele, 33 getroffen), ACT führt die
  Richtung auf 0,57° genau; die Grenze liegt also bis zu 45,4°. Die Auswertung, wer getroffen wurde, rechnet ohne ihn.
  Der Rand von 1° ist fest und größer als diese 0,4° (A1420). *Grund:* Die Grenze oben stützt sich auf einen einzigen
  Verschonten bei 45,1°. Liegt sie weiter außen, versteinert der Blick den Spieler, und in manchen Kämpfen tötet er. Ein Rand
  von 0,4° brächte dagegen fast nichts: RSR wählt immer die Mitte der sicheren Lücke, der Rand entscheidet also nur, ob ein
  Ziel überhaupt angreifbar bleibt. Der Wirkende selbst ist in beiden Fällen gesperrt. Ein anderes Ziel müsste in einem
  Winkel zwischen 0,4° und 1° neben dem Auge stehen; das sind 1,2° von 360°, also eines von 300 bei gleich verteilten
  Richtungen, und nur im Vorlauf des Blicks. Das gilt für ein Auge; zwei sperren mehr (*Mehrere Blicke zugleich*). *Preis:* In diesem Fall wartet eine Aktion bis nach dem Blick.
- *Nachlauf bis zum Paket* (B4): wie unter „Ende des Blicks“. Preis: Sperre bis 0,3 s länger. Das Lernen wartet bei
  einem gewirkten Blick bis zum Paket, nicht bis zu einer Frist (B3, A801). Gemessen wird nur an einem Balken, den RSR
  bis in sein letztes Stück gesehen hat: Ein abgebrochenes Wirken, das derselbe Gegner Minuten später wiederholt, maß
  sonst Minuten, und jeder Zeitraum des Gebiets – „dieselbe Mechanik“, Abschluss, Markerzuordnung, Abstand aus Bewegung
  – wäre so weit geworden. Ebenso zählt der Abstand zwischen zwei Aktualisierungen, der den Vorlauf verlängert, nur,
  solange RSR läuft; nach einer Pause im Kampf hätte er sonst einen Vorlauf von der Länge der Pause ergeben.
- *Lernen und gestufter Rückfall* (B3; A809): eine Regel an einer Stelle. Preis: nach einem falschen Fehlschlag Schaden
  durch Sperre.
  - *Anmelden:* Ein Blick wird zum Lernen angemeldet, sobald RSR seinetwegen handelt: dreht, beim Auslösen eine Richtung
    wählt, behält oder die Aktion abweist, oder ein Ziel aus der Wahl nimmt – dann jeder Blick, der dieses Ziel hält,
    nicht nur der erste. Sonst blieb ein zweiter Blick mit falschem Sinn, für den RSR jedes Ziel zurückhielt, ungelernt,
    weil eine zurückgehaltene Aktion nie gedrückt wird. Das gilt für jede Herkunft (Wirken, Marker, Status, Mitglied),
    für einen vertrauten wie für einen, der nur noch sperrt, und auch ohne gemessenen Vorlauf oder mit
    „Turn away from gaze attacks“ aus, denn auch dann nimmt die Sperre Ziele aus der Wahl. Jeder Blick ist einmal
    angemeldet, auch wenn er im selben Kampf wiederkommt (der Status von Euphrosyne): Das Doppel erkennt RSR an der
    Anmeldung, nicht an einer Liste für den Kampf.
  - *Urteil:* Ein Paket eines Gegners schadet dem Spieler (ein schädlicher Status) und gehört zu einem angemeldeten
    Blick: sein eigenes Wirken, ein Wirken gleichen Namens (ein Helfer, der es auflöst), oder bei Marker, Status und
    Mitglied jedes Paket ab der Frist des Blicks, ein Bild früher, bis zur größten gemessenen Verzögerung plus Vorlauf
    danach. Vor der Frist zählt dort kein Paket – sonst hätte ein fremder Flächenangriff mit „Vulnerability Up“ den
    Blick als Fehlschlag gelesen –, und danach auch nicht, selbst wenn die Anmeldung offen blieb, weil RSR im Kampf aus
    war.
  - *Gelernt wird je Blick in drei Stufen:* noch nichts gelernt → nach dem Fehlschlag sperrt RSR nur noch, oder lässt
    den Blick ganz, wenn das Paket Modell und Sinn widerlegt. Sperrt RSR nur noch, lässt es ihn nach einem zweiten
    Treffer ganz. Ein gelassener Blick bleibt gelassen. Dieselbe Mechanik zählt nicht doppelt: Pakete innerhalb der
    größten gemessenen Verzögerung plus Vorlauf nach dem ersten Fehlschlag (#3281 und #3499 bei Angra Mainyu; zwei Augen
    eines Markers) gehören zu ihm. Die Stufe liest RSR aus dem Gelernten, nicht aus der Anmeldung und nicht aus dem
    Blick, wie das Spiel ihn beim Balkenende weitergab; so überschreibt ein zweiter Blick, der noch als vertraut
    angemeldet war, nichts Gelerntes (sonst drei Treffer statt zwei).
  - *Widerlegt* ist das Modell eines gewirkten Blicks, wenn unter den anderen Getroffenen des Pakets welche sicher
    standen und keiner ins Auge sah, so wie RSR das Auge setzt (A813); „mehr sicher als hin“ genügt nicht: Eine einzige
    vom Server gehaltene Richtung (85° und 179° getroffen, A809 N3) ließ in einer kleinen Gruppe einen richtigen Blick
    beim ersten Treffer los, und danach drehte das Spiel bei jedem Angriff ins Auge. Bei falschem Sinn sieht kein
    Getroffener nach RSRs Auge hin; steht dort doch einer, sperrt RSR erst und lässt beim zweiten Treffer los, innerhalb
    von B3. Gemessen wird gegen den Blick, dessen Paket es ist, einmal je Paket; nicht gegen jeden angemeldeten Blick
    gleichen Namens. Sonst las ein zweites Auge gleichen Namens auf der anderen Seite die Getroffenen als „weggesehen“
    und ließ einen richtigen Blick fallen. Marker, Status und Mitglied widerlegt kein Paket: Es ist nicht ihres, und wer
    darin getroffen wurde, sagt nichts über ihr Auge. Ein Flächenangriff kurz nach einem „No Look“-Marker traf sonst
    Mitglieder, die eben vom Auge wegsahen, galt als Widerlegung und ließ den Marker bis zum nächsten Laden los. Ihr
    erster Fehlschlag führt immer zur Sperre. Preis: Trifft ein fremder schädlicher Status im Zeitraum nach der Frist,
    sperrt RSR für diesen Blick nur noch, statt zu drehen.
  - *Abschluss ohne Treffer:* Ein gewirkter Blick wartet auf sein eigenes Paket bis zum Kampfende (A801). Marker, Status
    und Mitglied gelten als überstanden, wenn der Blick verschwunden ist und danach die größte gemessene Verzögerung
    plus Vorlauf ohne Schaden vergangen ist; bis dahin rückt die Frist mit dem Blick nach. Ein Marker, dessen Auge erst
    nach der Markerdauer auflöst, schloss sonst vor seinem Paket. Ist im Gebiet noch keine Verzögerung gemessen, gilt
    der Vorlauf allein, ohne Vorlauf ein Bild; sonst bliebe die Anmeldung bis zum Kampfende offen, und jeder spätere
    Flächenangriff mit „Vulnerability Up“ zählte als Fehlschlag. Preis: Kommt das Paket früh im Gebiet später als dieser
    Zeitraum, bleibt dieser eine Treffer ungelernt.
  - *Kampfende:* Was ein Kampf angemeldet hat, endet mit ihm, auch nach einer Wiederholung des Kampfes und wenn RSR aus
    ist – an der Stelle, die den Kampfbeginn und das Kampfende jedes Bild misst (`ActionUpdater`). Räumte nur die
    Blickwache selbst ab, wenn sie läuft, läse nach einem Wipe – RSR schaltet sich dann ab – beim nächsten Versuch der
    erste schädliche Status von Euphrosynes Althyk die offene Anmeldung von „Attraction Reversed“ als Fehlschlag. Was
    gelernt ist, bleibt bis zum nächsten Laden.
  - *Grenze:* Damit kostet ein falsches Modell je Blick höchstens zwei Treffer je Laden von RSR, für jede Herkunft; mehr
    nur unter *Bekannte Grenzen*. Ein Treffer bei falschem Sinn (in Wahrheit umgekehrt) kostet in der Sperre höchstens
    den zweiten: Der Sinn ist nur bei BossModReborns Liste belegt, beim Kennzeichen und beim Namen nicht; die Sperre
    bleibt trotzdem, weil ohne sie allein in Pilgers Pfad jeder Angriff ins Auge drehte (A791, H1). Gelernt wird je
    Blick, nicht je Gebiet: Pilgers Pfad wechselt alle zehn Ebenen das Gebiet und zahlte den Fehlschlag sonst in jedem
    neu. Und je Zeile des Wirkens, nicht je Name: „Tödlicher Blick“ tragen Angra Mainyu (#3281, #3499), die Ahriman des
    Crucible (#48152, #48153) und Destrudo (#44355). Zwei Wellen im Crucible hätten unter dem Namen auch Destrudo in
    Pilgers Pfad losgelassen, dessen Modell nie fehlschlug, und das Spiel hätte dort jeden Angriff ins Auge gedreht. Den
    Zwilling eines Helfers (gleicher Name) beurteilt dasselbe Paket; jeder zugehörige angemeldete Blick lernt unter
    seiner eigenen Zeile.
  - *Ein Blick, der nur noch sperrt,* bekommt keine eigene Drehung. Dreht RSR für einen anderen Blick, meidet die
    gewählte Richtung auch ihn: Stimmt sein Modell, schützt das; stimmt es nicht, kostet es den zweiten Treffer, nach
    dem RSR ihn ganz lässt.
  - *Bekannte Grenzen:* Der Zeitraum „dieselbe Mechanik“ ist die größte Verzögerung im Gebiet; löst eine Aktion spät
    auf, wird er weit, und ein echter zweiter Treffer darin zählt nicht (Preis: ein weiterer Treffer über die Grenze von
    zwei). Ein Treffer bei Verfolgung des Modells – der Spieler sieht selbst ins Auge, während RSR nur sperrt – lässt
    den Blick los, wie die Regel es für jeden zweiten Fehlschlag vorsieht (`code.md`, „Entscheidung zur Laufzeit“). Ein
    über einen Helfer gleichen Namens aufgelöstes Wirken schließt mit dessen Paket ohne Schaden, sobald es selbst nicht
    mehr zu sehen ist. Wie viele Getroffene als „weggesehen“ zählen, liest RSR an der Richtung im Client; eine vom
    Server gehaltene Richtung kann dort anders stehen (A809, N3). Gibt ein Blick mit seinem Paket jedem Ziel einen
    schädlichen Status, gleich wohin es sieht, zählt jeder Erfolg als Fehlschlag; T9 ist nur an #3499 gemessen (unbelegt
    an weiteren Blicken). Jede davon wäre eine neue Mechanik ohne Anforderung.
  - *Gegenthese (die Anmeldung beim Zurückhalten lernt aus Fehlern des Spielers):* Steht er selbst falsch, während RSR
    nur ein Ziel zurückhält, lernt RSR einen Fehlschlag, den es nicht verursacht hat. Preis: Sperre statt Drehung für
    diesen Blick, nach einem weiteren Treffer gar nichts. Ohne die Anmeldung beim Zurückhalten hielte ein Blick mit
    falschem Sinn bei jedem Wirken das Ziel zurück, das ihn zum echten Auge dreht – ohne Grenze. Die Grenze von zwei
    Treffern wiegt schwerer.
- *BossModReborns verbotene Richtungen* (A1704; `Hints.GetForbiddenDirections`, BossModReborn ab 7.5.8.40): Seine Module nennen Richtungen,
  in die du zu einem Zeitpunkt nicht sehen darfst, auch wo weder Blatt noch Status noch Marker es sagen.
  - *Im Kampf:*
    - Achamoth (The Lost City of Amdapor (Hard)): Neuro Squama legt vor jede Figur einen Kegel; wer zur Mitte sieht, trifft die Gruppe. RSRs nächste
      Sofortaktion drehte dich zum Boss.
    - Suzaku (normal und extrem): Auf der Plattform zählt die Richtung ihres Pfeils.
    - False Idol (Nier-Allianzraid): Black Dissonance verlangt den Blick zum Ring, White Dissonance den Blick weg.
  - *Was RSR daraus macht:* Eine solche Richtung zählt wie ein Blick, wenn eine Aktion dich dreht: Im Vorlauf nimmt sie kein Ziel, um das
    keine sichere Richtung bleibt, sonst dreht RSR dich beim Auslösen in den sicheren Teil des Kegels. Dreht RSR dich weg von einem eigenen
    Blick, meidet es auch diese Richtungen; bleibt dann keine übrig, zählt der Blick allein, weil er sicher trifft.
  - *Was RSR nicht tut:* Es dreht dich nicht von sich aus aus einer Richtung, die nur das Modul verbietet. Manche hängen an einem Plan des
    Moduls (Wingmark bei Sugar Riot: der gewählte Absprungpunkt), und wer nach einem anderen steht, würde falsch gedreht. BossModReborn dreht
    dort selbst, ab Werk an. RSR lernt aus ihnen auch nichts: Welcher Treffer zu einer Richtung gehört, sagt die Meldung nicht. Ein Irrtum
    des Moduls kostet deshalb eine wartende Aktion, kein Leben.
  - *Noch keine Verzögerung gemessen* (vor der ersten Aktion im Gebiet): Dann hält RSR nur im letzten Bild, ohne Wegdrehen dazu einen GCD davor. Über die ganze Ansage zu
    halten, sperrte jede drehende Aktion, und ohne Aktion käme nie eine Messung zustande.
  - *Doppelt gemeldet:* Kennt RSR den Blick selbst – gleiche Richtung, gleicher Zeitpunkt bis auf den Nachlauf der Wirkung und den Vorlauf –, gilt
    seine eigene Fassung. Sonst kehrte ein Blick zurück, den der gestufte Rückfall schon losgelassen hat.
  - *Ohne Wegdrehen* („Turn away from gaze attacks“ aus) hält RSR einen GCD vor dem Vorlauf zurück, damit du dich nach der letzten Aktion
    selbst ausrichten kannst (wie vor einem Zwangsmarsch), nicht über die ganze Ansage: Module nennen Richtungen viele Sekunden im Voraus.
  - *Optionen:* (0) Nichts: Achamoth, Suzaku und False Idol wie oben. (A) Gebaut. (B) Auch von sich aus drehen: Doppelung mit BossModReborn, mit
    dem Risiko des falschen Plans. (C) Nur halten, nie den sicheren Teil suchen: verliert Aktionen, die von der Seite gehen.
    *Stärken von (A):* deckt jeden Kampf, dessen Modul eine Richtung nennt. *Schwächen:* nur mit BossModReborn; Schaden im Vorlauf.
    *Chancen:* neue Kämpfe ohne eigene Liste. *Bedrohungen:* eine falsche Richtung, begrenzt auf Schaden.
  - *Gegenthese (BossModReborn dreht dich ohnehin zurück):* Der Server hält die Richtung einer Aktion eine Weile fest (A809), und seinen
    eigenen Halt setzt BossModReborn nur gegen Zauber. Eine Sofortaktion im letzten Augenblick traf deshalb trotzdem.
  - *Gegenthese (nichts ändert sich):* Wo Blatt, Liste oder Status den Blick schon nennen, ändert sich nichts. Neu sind die selbst gebauten
    Mechaniken der Module.
  - *Spur:* „gaze: holding actions that turn … a direction BossModReborn forbids“.
- *BossModReborns Halt* (Wechselwirkung, A809): BossModReborn setzt bei RSR jedes Bild „NoCasting“, solange eine
  verbotene Richtung weniger als 0,75 s voraus liegt, für den Rest der Mechanik oder 1 s (`AIHintsBuilder`, 7.5.8.40).
  Bei jedem Blick, den BossModReborn kennt, beginnt RSR so etwa 2 s keinen Zauber, auch wenn er richtig
  steht (B2); Sofortaktionen laufen weiter. RSR behält das: Der Zustand sagt nicht, wer ihn setzt – BossModReborn vor
  einem Blick, vor Pyretisch oder der Spieler selbst mit dem Befehl –, und ein übergangener Halt vor Pyretisch tötet. Für Destrudo (#44355,
  Kennzeichen 25) kommt der Halt über BossModReborns Automatik auch ohne Modul, für #3499 erst ab BossModReborn
  7.5.8.16; wo er fehlt, schützt RSR selbst.
- *Marker ohne Auge* (T8, A809): Findet ein Marker kein Wirken, das mit ihm endet, schreibt RSR das einmal
  („gaze: marker … no eye found“); dann dreht das Spiel wie ohne die Regel. In der Spur vom 14. bis 22.12.2026 fand jeder
  Marker sein Auge.
- *Marker, Status, Mitglied als Auge* (B1; seine Hinweise zu Kefka und Windurst): Preis: Ein falsch zugeordnetes Auge
  dreht falsch, bis der Rückfall greift.
- *Rückdrehung* (B4): In den Spuren vom 09. bis 22.12.2026 wurde die Drehung viermal im nächsten Bild zurückgenommen;
  drei dieser Blicke gingen vorbei, der vierte ist der Marker vom 16.12., der aus dem Zeitpunkt oben traf. Die Sperre
  bleibt. Wer zurückdreht, ist unbelegt; BossModReborn kann es, wenn man dort die Richtung nach einer Aktion
  wiederherstellen lässt (ab Werk aus).
- *Abstand aus Bewegung* (B4): Er bleibt. Wer im Vorlauf geht, verschiebt die Richtung zum Auge um den Winkel aus
  Weg und Abstand; eine Richtung, die beim Auslösen knapp sicher war, ist es bei der Landung nicht mehr. Das ist Geometrie
  und braucht keine Beobachtung. Gerechnet (31.12.2026; Lauftempo 6 Yalm/s, Auge in 3 bis 25 Yalm, Ziel, Gangrichtung und
  Winkel gleich verteilt, Vorlauf samt Nachlauf 0,5 s): Ohne den Zuschlag träfe der Blick in 7,5 % der Fälle, mit ihm in
  0,3 %; dafür wartet in 8,6 % eine Aktion höchstens bis zur Landung. Bei 1,0 s sind es 13,5 %, 1,9 % und 15,4 %. Ein Blick
  versteinert oder tötet, eine wartende Aktion kostet unter einem GCD. Im Stand ist der Zuschlag null. *Grenze:* Die
  Rechnung nimmt gleich verteilte Winkel an; wie oft er im Kampf greift, ist nicht gemessen.

*Tragende Annahmen, je mit dem Lauf, der sie prüft:*

| Nr. | Annahme | Beleg | Lauf | Vorhersage |
|---|---|---|---|---|
| T1 | Der Server liest die Richtung bei der Auflösung, eine Aktion hält ihre Richtung eine Weile | zwei Fälle, 11. und 13.11. | Angra Mainyu | `gaze-3499-landed-model` |
| T2 | Der Blickkegel ist 45° | gemessen an #3499, #44355, #48153; für Kopfmarker unbelegt (bis 76° möglich) | jeder gewirkte Blick; beim Marker der größere Abstand | dieselbe |
| T3 | Aktionskegel 45°, laufender Zauber 75° | BossModReborn, empirisch; der Aktionskegel gemessen (unter der Tabelle) | jede Drehung beim Auslösen | unter der Tabelle |
| T4 | Die Drehung über `AutoFaceTargetPosition` sieht der Server sofort | unbelegt | Angra Mainyu | `gaze-3499-avoided` |
| T5 | Jede ausgeführte Aktion läuft durch `UseActionLocation` | FFXIVClientStructs 8de5337f, Kommentar zu `UseActionLocation`: gerufen für alle Aktionen | jede Aktion aus der Warteschlange | `actions-pass-the-hook` |
| T6 | Das Auge liegt am Wirkenden, außer bei Bodenzielen | Paketort (Zeile 263) = Wirkender | jeder Blick | `gaze-3499-landed-model` |
| T7 | Ein nicht gelisteter Blick mit `VFX` 25 ist normal | von 60 gelisteten (Liste 8ad17f97f, 14.11.2026): 57 normal, 1 umgekehrt, 2 unsicher | Pilgers Pfad, Destrudo | `gaze-no-hit-after-turn` |
| T8 | Das Auge eines Markers ist der Wirkende, dessen Wirken mit ihm endet; der Blick fällt mit dessen Balken | Auge an 63 Trägern gemessen, Zeitpunkt aus zwei Treffern geschlossen | Windurst | `gaze-marker-by-the-bar` |
| T9 | Der Fehlschlag steht im Paket des Blicks | gemessen an #3499 | jeder Blick | `gaze-no-hit-after-turn` |

- *T3, gemessen (A1575):* In vier Lagen drehte RSR beim Auslösen, und der Server begann den Zauber: 5°, 20°, 37° und 44° neben
  dem Ziel (Blendga, Steinga, Schlummer, Blendga; Spuren und ACT-Mitschnitte vom 06., 16. und 24.12.2026). Der Aktionskegel
  trägt also bis an seinen Rand. Der Kegel eines laufenden Zaubers ist nicht beobachtet: Keine Drehung in den Spuren fiel in
  einen. Ist er enger, bricht der Zauber ab; das kostet einen GCD und dreht niemanden in den Blick. *Vorhersage:* Auf eine
  Spurzeile „gaze: turned … away from“ ohne „for an action“ während eines Zaubers folgt im ACT-Mitschnitt dessen Landung,
  nicht Zeile 23 mit „Cancelled“.
- *T5, Messweg:* Die Antwort des Servers nennt die Nummer der Anfrage. RSR zählt je Kampf die beantworteten Nummern, die es
  im Haken nie gesehen hat; die Kampfzeile „action timing over the fight“ endet mit dieser Zahl. Steht dort nicht 0, führt
  das Spiel Aktionen am Haken vorbei aus, und die Blickwache hält sie nicht.

## Blickrichtung halten vor einem Zwangsmarsch

Alle Jobs (A1007).
- *Spielmechanik (Statusblatt, xivapi v2, 05.12.2026):*
  - Forward March, About Face, Left Face, Right Face:
    „Have received the order to advance / retreat / move left / move right. Order will be executed when status fades“
    (oder „expires“). Es gibt 34 Zeilen, je Inhalt eigene Ids: 1293 bis 1296, 1958 bis 1961, 2161 bis 2164, 2381 bis
    2384, 3538 bis 3541, 3698 bis 3701, 3715 bis 3718, 5142 und 5143, 5192 bis 5195.
  - Beim Ablauf marschiert die Figur einige Sekunden in diese Richtung, relativ zu ihrer Blickrichtung in diesem
    Augenblick: Forced March, „Advancing in the ordered direction“, 1257, 3629, 3719, 3737, 5174.
  - BossModReborn rechnet so: `Components/ForcedMarch.cs`, Richtung = Blickrichtung plus 0°, 90°, 180° oder 270°;
    während des Marschs gilt die Blickrichtung als Marschrichtung (30dea8fa2, Werkzeugquelle).
  - Laudas Unseen Force (5341, zweites Meisterbrett): Beim Ablauf wirft eine Schockwelle die Figur 40 Yalm.
    BossModReborn führt das als Rückstoß nach vorn, relativ zur Blickrichtung der Figur (`LaudaTheSpellcleaver.cs`,
    `UnseenForce`, `Kind.DirForward`, `actor.Rotation + offset`). Der Statustext nennt die Richtung nicht, deshalb steht
    5341 mit dieser Herkunft in einer eigenen Liste.
  - *Andere Wirkungen beim Ablauf in Blickrichtung* (A1413; alle 5.850 Zeilen des Statusblatts durchsucht, und jeder
    Status, dessen Richtung BossModReborn e5bdd0b6d aus der Blickrichtung des Trägers rechnet):
    - *Wurf der Figur:* Forward, Back, Left und Right with Thee (2240 bis 2243, Idol of Darkness), Wingmark (4450,
      Sugar Riot, 34 Yalm), Flesh Forward und Back (4747, 4748, 4759, 4760, Lindwurm, 15 Yalm), Buyer's Remorse
      (4344, Kreszentia, 35 Yalm).
    - *Treffer von der Figur aus, der die Gruppe trifft:* Glossomorph (3314, 3322, 3400) und Chelomorph (3315,
      Hegemone; Chelomorph nach hinten), Eye of the Gorgon (3351, Hephaistos, versteinert), Oversampled Wave Cannon
      Loading (3452, 3453, The Omega Protocol, zur Seite), Directed Grotesquerie (4751, 4976, Lindwurm), Glowering Dark
      (3765).
    - *Sprung vor oder hinter die Figur:* Spineshatter Dive Target und Elusive Jump Target (2756, 2757, Dragonsong's
      Reprise).
    - Erkannt werden sie am Wirktext; fünf, deren Text die Blickrichtung nicht nennt (2756, 2757, 3452, 3453, 4344),
      stehen wie Unseen Force mit ihrer Herkunft in einer Liste.
    - *Nicht dabei:* Fore, Rear, Left und Right Mark of the Tides (Himmelsrichtungen), Paying the Piper und Looming
      Crescendo (vom Boss bestimmt), die Portents (zum Mitspieler). Bei Rite of Passage (3277) ist unbelegt, worauf sich
      „specified direction“ bezieht.
    - *Gemessen* (27 Mitschnitte, Lindwurm): Bei acht Würfen war die letzte bekannte Richtung der Figur höchstens 0,6 s
      alt; sieben gingen bis auf 3° genau in sie (Flesh Back in die Gegenrichtung).
- *Wo das vorkommt:* BossModReborn führt `StatusDrivenForcedMarch` oder `ActionDrivenForcedMarch` in 29 Modulen
  (BossModReborn 30dea8fa2, gezählt am 05.12.2026). Darunter sind aus seinem Profil Brett 2 (Voidmancer, Mindjack) und
  Brett 3 (Siren) des Crucible, Masked Carnivale Stufe 28, Varianten- und Kriteriumsdungeons, Schatzgewölbe, Jagden und
  FATEs in Kreszentia (InconstantGardener).
- *Der Defekt:* Eine Aktion, die zum Ziel dreht (`NeedToFaceTarget`, Reichweite nicht 0) oder zum Ziel springt, dreht
  die Figur beim Auslösen genau aufs Ziel. Steht der Ablauf kurz bevor, bestimmt RSRs Aktion die Marschrichtung, nicht
  der Spieler und nicht BossMod. BossMods Module legen die sichere Richtung teils als verbotene Richtung an (Voidmancer:
  `ForbiddenDirections` nach außen und zu den Kugeln). BossMods „Smart character orientation“ dreht danach, aber eine
  Aktion aus der Warteschlange des Spiels dreht wieder aufs Ziel („Richtig stehen und weiter treffen“, *Was
  BossModReborn tut*). Laudas Wurf plant BossModReborns KI aus der Blickrichtung, die beim Ablauf steht. Im Kampf: Die
  Figur marschiert oder fliegt aus der Arena oder in eine Fläche. Laut den Notizen von displeased-crucible
  (earth-displeased, 20153dd, 16.11.2026: ein RSR-Fork mit Crucible-Hilfen; die Notizen schrieb ein LLM) flog dessen
  Spieler am 13.11.2026 bei Lauda von der Plattform und starb; das ist eine Behauptung aus einer Wiederholung, nicht von
  RSR gemessen.
- *Optionen:*
  - (0) Nichts tun: RSRs Aktionen bestimmen im letzten Augenblick die Richtung.
  - (1) Halten: Kurz vor dem Ablauf und während des Marschs wählt keine Aktion, die dreht oder springt, ein Ziel. Die
    Richtung bleibt, wie der Spieler, BossMod oder seine KI sie gesetzt haben.
  - (2) Halten und selbst in eine sichere Richtung drehen, wie bei Blicken. Dafür bräuchte RSR das Ziel des Marschs:
    Arenagrenze und Flächen. Beides kennt nur BossMods Modul; ohne Modul kennt RSR keine sichere Richtung, und eine
    eigene Drehung ohne Kenntnis der Lage kann genau in die Gefahr drehen.
  - (3) Wie (1), aber nur mit BossMod-Modul.
- *Abwägung im Kampf:*
  - (1) kostet Schaden und verschiebt Schutz: Aktionen, die drehen, warten im Fenster. Das ist ein Teil eines GCD vor dem Ablauf plus die
    Dauer des Marschs, nach den Modulen 2 bis 3 s. Aktionen ohne Drehung laufen weiter, also Fähigkeiten auf sich selbst,
    Flächen um sich und Heilungen auf ein Mitglied. Zum Ziel oder zum Ort drehen nach dem Spielblatt (`NeedToFaceTarget`) aber auch Zermürben, Stumpfsinn,
    Zerlegen, Herausforderung, Unterbrechung und Betäubung sowie die Bodenheilungen Refugium, Geweihte Erde, Glockenspiel und Irdischer Stern.
    Hielte das ganze Fenster sie zurück, fehlten sie bei einem Treffer kurz nach dem Marsch. Deshalb gilt für sie ein kürzeres
    Fenster (*Fenster*), und Schutz für einen Treffer, der hineinfällt, geht vorher. Es nützt mit und ohne BossMod, mit KI und mit Hand. Eine Bedrohung ist es nur, wenn der Spieler
    sich selbst noch drehen will: Das kann er, denn RSR dreht nicht.
  - (2) hat den Nutzen nur, wo ein Modul die Richtung kennt. Dort dreht BossMods eigene Ausrichtung schon. Halten
    genügt, damit RSR sie nicht zurückdreht. (2) ist deshalb eine Doppelung mit dem Risiko des Gegeneinanderdrehens;
    verworfen. Das gilt auch, seit BossModReborn die Richtungen herausgibt („BossModReborns verbotene Richtungen“).
  - (3) lässt die Lage ohne Modul offen, in der der Spieler selbst zielt und RSR ihn ebenso verdreht. Verworfen.
- *Gewählt:* (1). Die Regel gilt für alle Jobs und Lagen.
- *Zeit zum Ausrichten:* Jede Aktion, die dreht, dreht die Figur wieder zum Ziel. Ein Spieler, der von Hand steht, muss
  sie danach zurückdrehen und weiß nicht, welche Aktion die letzte ist. Deshalb beginnt das Halten einen GCD vor dem
  Fenster unten: Zwischen der letzten Drehung und dem Ablauf liegt so mindestens ein GCD. Hat BossMods KI die Figur in
  diesem Kampf bewegt (`BossModMove.AiWalks`), entfällt der Zuschlag; sie dreht im nächsten Bild. *Preis:* von Hand je
  Status bis zu ein GCD, der dreht. *Verworfen:* 3 s ohne jeden Druck. Das sperrt auch Heilung und Schutz auf sich
  selbst, die niemanden drehen.
- *Fenster:* Ein Marschbefehl hält, wenn sein Rest höchstens so lang ist wie der Weg einer jetzt gedrückten Aktion bis
  zu ihrer Wirkung (Restsperre oder Rest-GCD, `GazeWatch.StartsIn`) plus ihre Wirkzeit plus ihre Sperre (der Server hält
  die Richtung einer Aktion so lange, A809) plus der gemessene Vorlauf (größte Verzögerung bis zur Antwort im Gebiet
  plus ein Bild, wie bei Blicken). Ist noch kein Vorlauf gemessen, hält der ganze Befehl, wie bei Blicken ohne Messung.
  *Für Schutz am Gegner, Bodenheilung, Herausforderung und Unterbrechung* (alles, dessen Text keinen Schaden nennt, das auf Mitglieder zielt oder den Schaden des
  Gegners senkt; `FacingHold.Protects`) entfällt, was nur dem Ausrichten von Hand dient: Sie warten ab Vorlauf plus
  Sperre vor dem Ablauf bis zum Ende des Marschs, Angriffe zusätzlich den einen GCD davor. *Preis:* Wer von Hand steht, hat nach einer solchen Aktion nur Vorlauf
  und Sperre, um sich zurückzudrehen. Deshalb geht der Schutz, wo er kann, vor diesem GCD.
  *Schutz vorher* (`FacingHold.ShieldBefore`): Marsch und Sperre dauern zusammen 3 bis 4 s, das Fenster für einen angekündigten Flächentreffer nur einen GCD; es kann
  ganz in das Halten fallen. Läuft der Befehl ab, bevor der Treffer landet, öffnet die Flächenabwehr deshalb schon im letzten GCD vor dem Halten, wenn die Minderung
  bei der Landung noch steht (Dauer von Reflexion auf der Stufe des Spielers), und kein Schadensdruck schiebt sie in das Halten hinein. Das gilt für
  ein erkanntes Wirken und für BossModReborns Vorhersage. *Gegenthese:* „Früher gesetzt deckt sie den nächsten Treffer nicht mehr.“ Sie liegt höchstens wenige Sekunden früher,
  und ohne das Vorziehen deckte sie diesen gar nicht.
  Während Forced March hält jede solche Aktion bis zu dessen Ende, weil unbelegt ist, ob eine Drehung im Marsch ihn
  umlenkt. Laudas Unseen Force hält wie ein Marschbefehl.
- *Wechselwirkungen:*
  - Die Positional-Bewegung über BossMods Voreinstellung (Konzept 02,
    „Positionals: wo stehen, wer bewegt, wann True North“) läuft und dreht die Figur dabei. Sie gibt im Fenster nach
    („a forced march is due“).
  - Die Bewegung zur Heilung des Todeszählers geht vor: Der Zähler tötet sicher, der Marsch nur vielleicht.
  - RSRs eigene Drehung weg von einem Blick geht ebenfalls vor: Ein Blick trifft sicher, wer hinsieht. Fallen beide
    zusammen, trägt die Spur beide Zeilen. *Preis:* Die Lücke weg vom Blick nimmt auf den Marsch keine Rücksicht, und er kann in eine Gefahr führen.
- *Selbstkontrolle:* Die Regel greift nicht ein, sie hält nur zurück; ein Irrtum kostet Schaden und höchstens den Schutz am Gegner oder die Bodenheilung
  für die Dauer des kürzeren Fensters. RSR
  schreibt die Blickrichtung beim Beginn des Haltens und beim Ablauf ins `DefenseTrace.log`:
  - „facing hold: Forward March (2161) 2.4 s left - holding actions that turn you“
  - „facing hold: Forward March (2161) ran out, facing moved 0° since the hold began“
  - Eine Abweichung über einem Grad heißt: Gedreht hat der Spieler, BossMod oder RSRs eigene Drehung weg von einem Blick, die Vorrang hat.
- *Einstellung:* „Keep your facing before a forced march“, ab Werk an. Aus: Aktionen drehen wie ohne die Regel.
- *Falsifikation:*
  - (a) Kein Defekt, wenn Aktionen während eines Befehls nicht drehen. Am Spiel unbelegt; nach BossMods Hook dreht jede
    Aktion aus der Warteschlange des Spiels genau aufs Ziel („Richtig stehen und weiter treffen“, *Was BossModReborn
    tut*), und displeased-crucible hält RSR aus demselben Grund 1,5 s vor Laudas Wurf von jeder Aktion ab.
  - (b) Option falsch, wenn der Server die Richtung früher liest als beim Ablauf: Dann hält das Fenster zu kurz. Der
    Vorlauf enthält Hin- und Rückweg und die Sperre der Aktion. Ein Rest bleibt; die Zeile „ran out“ zeigt die Richtung.
  - (c) Ausgeliefert, und nichts ändert sich: Hat der Spieler vorher selbst falsch gestanden, marschiert er falsch, wie
    ohne RSR. Das ist keine Aufgabe einer Rotation; RSR bewegt nicht.
- *Vorhersage* (`predictions/2026-12-05.json`): Nach „facing hold: … left - holding actions that turn you“ steht
  „facing hold: … ran out, facing moved 0° since the hold began“, wenn der Spieler sich nicht selbst dreht.

### Anforderungen und tragende Annahmen (Zwangsmarsch)

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z1 | Sicherheit vor Schaden (Spielweise) | im Fenster vor dem Ablauf und während des Marschs wählt keine Aktion, die dreht oder springt, ein Ziel | *Fenster* | statisch | „facing hold: … ran out, facing moved 0°“ |
| Z2 | Keine Bewegung (Spielweise) | RSR dreht und bewegt die Figur für den Marsch nicht, es hält nur zurück; weg von einem Blick dreht es auch hier | *Gewählt*, *Selbstkontrolle* | statisch | „facing moved“ zeigt nur eine Drehung durch den Spieler oder BossMod |
| Z3 | Alle Jobs (Universell zuerst) | jede Aktion, die zum Ziel dreht (`NeedToFaceTarget`, Reichweite nicht 0) oder zum Ziel springt, bei jedem Job | *Der Defekt* | statisch | „facing hold“ bei jedem Job |

*Tragende Annahmen, je mit dem Lauf, der sie prüft:*

| Nr. | Annahme | Beleg | Lauf | Vorhersage |
|---|---|---|---|---|
| ZT1 | Der Marsch geht in die Blickrichtung beim Ablauf | Statustext („Order will be executed when status fades“), BossModReborn `ForcedMarch` (Werkzeugquelle) | jeder Marschbefehl | `facing-hold-line-form`, `facing-hold-kept` |
| ZT2 | Eine Drehung während des Marschs lenkt ihn um | unbelegt; deshalb hält RSR bis zum Marschende | ein Marsch mit Drehung | nur aus einer eigenen Drehung des Spielers im Marsch: Der Weg knickt mit der Drehung ab (heading und x/y seiner Zeilen 21 davor und danach, ACT) |
| ZT3 | Laudas Unseen Force wirft relativ zur Blickrichtung | BossModReborn 30dea8fa2, `UnseenForce`, `Kind.DirForward` (Werkzeugquelle) | Lauda, Crucible | Der Weg nach Unseen Force liegt in seiner Blickrichtung davor (heading seiner letzten Zeile 21 vor dem Wurf, x/y seiner nächsten danach, ACT) |

## Sonderaktionen und Ausnahmen einzelner Kämpfe

Ein Kampf, der eine eigene Aktion verleiht oder eine Regel für alle Jobs außer Kraft setzt, steht hier mit dem Beleg
seiner Mechanik. Jede Ausnahme gilt nur in ihrem Gebiet.

### Kloster von Orbonne, Agrias: Himmlischer Schild und Himmlisches Schwert

*Mechanik* (ACT-Mitschnitt vom 07.12.2026, 24 Spieler; Führer und BossModReborn stimmen überein): Der Himmlische Schild
nimmt einen Treffer von vorn ganz auf. Er deckte Klinge des Urteils, Tödlicher Hieb und Göttliche Zerstörung; alle
Treffer bis 42° neben der Blickrichtung waren geblockt, ab 52° keiner. Er wirkt ab 0,2 s nach dem Status, und der liegt
0,4 s nach dem Druck. Jede Aktion und jede Bewegung beendet ihn. Ohne Schild trafen:

| Wirken | Wen | Schaden |
|---|---|---|
| Klinge des Urteils (Agrias, 8 s) | alle, dazu Rückstoß 30 Yalm | 26 % der maximalen LP der eigenen Figur, bis 60 % bei anderen |
| Tödlicher Hieb (zwei Schwertritter zugleich, 5 s) | Umkreis 30 Yalm um jeden Ritter | 58 und 65 % der maximalen LP der eigenen Figur, zusammen tödlich |
| Göttliche Zerstörung (Agrias, 8 s) | die mit ihr verbundenen Spieler, Linie | hoch, trifft zweifach |

*Regel:* RSR setzt den Schild gegen jedes der drei Wirken, sobald es binnen eines GCD einschlägt, dich erreicht und der
Wirkende höchstens 45° neben deiner Blickrichtung steht. Es reicht einer der Ritter: Der gedeckte Treffer fällt weg;
der andere ließ die eigene Figur von vollen LP am Leben, tötet aber, wer unter zwei Dritteln steht oder stärker getroffen wird (Klinge des Urteils traf andere
gut doppelt so stark). Deshalb gehen in der ersten Hälfte des Wirkens (5 s) die Minderungen gegen einen Flächentreffer und die Heilung davor,
in der zweiten der Schild. Das leistet die allgemeine Regel für Flächentreffer, weil RSR den Tödlichen Hieb ab dem ersten Kampf als
solchen führt: Er fehlt in den mitgelieferten Listen, weil BossModReborn ihn als gewöhnlichen Kreis anlegt, und käme sonst erst
nach seiner ersten Landung hinzu. Göttliche Zerstörung gilt nur dem, der mit Agrias verbunden ist. Die
Verbindungslinie geht
vom Spieler aus zu Agrias (BossModReborn, `A32AgriasEnums`), und das Spiel führt eine Linie nur bei der Figur, von der
sie ausgeht; RSR liest deshalb beide Figuren. Der Schild geht vor den
Minderungen der Gruppe, weil er den Treffer ganz nimmt. Solange er steht und eines der Wirken noch aussteht, drückt RSR nichts. Bis
der Status nach dem Druck da ist, zählt der Druck selbst, längstens für die Abklingzeit des Schildes (1 s im Spielblatt). Danach
entscheidet allein der Status: Hat eine Bewegung den Schild beendet, greift RSR weiter an und wehrt ab, und er geht erneut, solange
der Wirkende vorn steht (A1559). Gelesen wird jeder Wirkende der Gegnerseite, auch einer, den RSR gerade nicht angreifen darf (A1870).
RSR dreht nicht: Steht niemand der Wirkenden vorn, bleibt der Schild liegen und jede
andere Abwehr frei; dreht sich die Figur dorthin, geht er im selben Bild.

*Optionen:* (0) nur gegen Klinge des Urteils – der Tod durch zwei Tödliche Hiebe bleibt. (1) Gegen die drei Wirken, nur
bei passender Blickrichtung – gewählt. (2) Auch ohne passende Blickrichtung – kostet einen GCD und hält die Figur still,
ohne zu schützen. (3) Gegen jeden Treffer von vorn, auch Donnerhieb und Göttliches Licht – im Mitschnitt schützte sich
niemand damit dagegen, der Nutzen ist unbelegt, und jeder Einsatz kostet einen GCD.
*Preis:* ein GCD je Einsatz; ein Schritt der Figur beendet den Schild, das hält RSR nicht auf.

*Himmlisches Schwert:* Es zerstört mit einem Hieb die Schilde des Schildritters, das Falsche Heiligtum und die Makellosen
Seelen, die ihre Verwundbarkeit verringern. Im Mitschnitt traf es bis 63° neben der Blickrichtung, bei 66° nicht mehr,
und bis 6 Yalm vor den Rand der Figur. RSR drückt es bei höchstens 60° und dieser Reichweite. *Preis:* Dreht sich die
Figur beim Druck weg, verfehlt der Hieb; er kommt nach 1,2 s wieder.

### Götterdämmerung und Zenit der Götter, Lakshmi: Vril

*Mechanik* (consolegameswiki, beide Seiten wörtlich gelesen am 24.12.2026; BossModReborn): Vril hält 30 s, in der
schweren Fassung 50 s, und verbraucht sich an einer Attacke. Unter Chanchala hebt es deren Verstärkung auf; ohne
Chanchala macht es aus der Attacke eine Heilung. In der leichten Fassung trägt man eine Ladung, in der schweren drei, die
nur selten zurückkommen. Göttliche Leugnung wirft ohne Vril von der Plattform, die Lockende Umarmung tötet ohne Vril jeden.
Ihr geht Jagadishwari ohne Wirkzeit voraus.

*Regel, leichte Fassung:* gegen Göttliche Leugnung, gegen das zweite Stotram (9374) und nach Jagadishwari.
*Regel, schwere Fassung:* gegen Göttliche Leugnung, Göttliche Bestürzung und Göttliche Lockung immer; unter Chanchala
gegen Stotram, gegen Flut des Lichts, wenn sie dich erreicht, und gegen Strom des Lichts, wenn er dir gilt, gegen die Hand der Schönheit, wenn sie dich
markiert (sie markiert beide Heiler), und gegen den Speer der Gnade, wenn er dich erreicht; nach
Jagadishwari. *Hand der Schönheit:* Ohne Vril ist der Heiler 15 s verlangsamt und steht in einer stark wachsenden Pfütze; die drei Ladungen der ersten
Phase reichen für Leugnung, Hand und Lockung. *Speer der Gnade:* Der Führer verlangt dort Vril von allen und danach das Nachfüllen an den Kugeln; wer außerhalb steht, behält seine Ladung. Gemeint
sind die beiden großen Flächen mit 10 s Wirkzeit (Kreis mit 20 Yalm, Streifen von 42 mal 13 Yalm), die ein unsichtbarer Helfer wirkt, nicht
die gleichnamigen Kreuze ohne Wirkzeit
(consolegameswiki, „Emanation (Extreme)“, wörtlich gelesen 01.01.2027). Ein gewöhnliches Stotram bekommt keine Ladung: Zwei davon kommen vor der ersten Göttlichen Leugnung, und
danach fehlten die Ladungen für Leugnung und Lockung. Strom des Lichts verbraucht die Ladung nur bei dem Tank, den er
trifft, nicht bei der ganzen Gruppe.

*Nicht erfasst, mit Preis:* Pfad des Lichts trifft den Tank ohne Wirkzeit nach einer Markierung; dort bleibt ihm seine Minderung. *Tragende Annahme:* Jagadishwari geht auch in der schweren Fassung
der Lockenden Umarmung voraus; trifft sie nicht zu, bleibt es dort beim Druck von Hand.

### M10S und M11S

*M11S, Charybdis des Herrschers:* Sie setzt alle auf 1 LP, gleich wie viel vorher da war (drei FFLogs-Berichte von 2026,
gelesen am 24.12.2026); der nächste Treffer kommt 15 s später. Während des Wirkens von 5 s fallen deshalb Heilung,
Minderung und Heiltrank weg, danach heilt RSR wie sonst. Die Regel stimmt mit dem Kampf überein.
*M10S, Ultimatives Extremmanöver:* Beide Gegner sind 0,7 s nach dem Wirken nicht mehr angreifbar. Der Maschinist hält
Reassemble in diesen 4 s zurück; fällt noch ein Werkzeug, fehlt ihm der sichere kritische Direkttreffer, und der nächste
bekommt ihn. Die Bilanz ist nahezu null, die Regel bleibt.

### Anforderungen und tragende Annahmen (Sonderaktionen einzelner Kämpfe)

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| SK1 | Sicherheit vor Schaden (Spielweise) | in Orbonne geht der Schild gegen jedes der drei Wirken, das dich von vorn erreicht | *Regel* zu Agrias | Mitschnitt, statisch | „heavenly shield against #…“ |
| SK2 | dito | nach dem Druck folgt bis zum Einschlag keine Aktion von RSR | ebenda | statisch | Zeilen 21 der eigenen Figur bis zum Einschlag (ACT) |
| SK3 | dito | in Zenit der Götter geht keine Ladung Vril an ein gewöhnliches Stotram | *Regel, schwere Fassung* | Führer, statisch | Zeilen 21 mit Vril gegen Zeilen 20 von Lakshmi (ACT) |

## E · Strukturschwächen der Codebasis

Welche Schwächen der Codebasis alle Jobs gleich treffen und wie weit sie behoben sind, steht in Konzept 04,
„Strukturschwächen der Codebasis“.

## F · Über den Augenblick hinaus: Wechselwirkungen, Fenster, Pausen

**Sein Auftrag (19.11.2026):** „kann man die rotationen weiter verbessern für alle jobs? the balance ist zwar hilfreich,
gibt aber nur bekanntes. es geht mir darum, zu forschen, ob es noch bessere rotationen aufgrund der wechselwirkungen
gibt, ob es bessere ausnutzung von synergieeffekten gibt. wie der erste schritt beim beastmaster von reinen kombos hin
zu länderen aufbauenden abläufen. im loop mit antithese prüfen“; dazu: „und dass die rotationen evtl dynamisch auf das
spielgeschehen reagieren und sich im kampf anpassen“. *Einordnung:* Vorgabe (Forschungsauftrag) für alle Jobs.

**Anforderungen und tragende Annahmen (F)**

| Vorgabe | Kriterium im Kampf | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| sein Auftrag vom 19.11.2026 (bessere Rotationen aus Wechselwirkungen, dynamisch im Kampf) | Ein eigener Verstärker fällt nicht in eine vorhergesagte Pause, wo Halten bis zum Fall des Ziels mehr Verstärkerzeit bringt | „K1 – Pausen: Grundlagen“ | Modell `burst_downtime_model.py` (Gegenthese 1 dort) | Spurzeile „downtime hold:“, Vorhersage `downtime-hold-weighed` |
| ebenso | Keine Angriffsfähigkeit mit Ladungen hält beim Tod des letzten Bosses eine Ladung, die vor dem Tod in kein eigenes Fenster mehr käme; an einem Boss davor keine auf ein einzelnes Ziel | „K2 – Kampfende: Grundlagen“ | Rechnung (1 − q) > q · P (*Die Rechnung* dort) | Spurzeile „fight end: … charges released“, Vorhersage `fight-end-charges-line-form` |
| ebenso | Das Fenster der Gruppe gilt als offen nur, solange ein beobachteter Raidbuff eines anderen auf dem Spieler oder seinem Ziel liegt oder er unter dem Trank steht; kein Verstärker wartet auf eine Vorhersage | „K3 – Fenster der Gruppe am Spiel messen“ | Spur vom 21. bis 25.11.2026 (A977) | Spurzeile „group burst:“ |
| ebenso | Ein begrenzter Sofortzauber fällt nicht im Stehen kurz vor einer vorhergesagten Bewegung; verworfen, weil die Rotationen im Stehen nur ausgeben, was Halten verlöre | „K4 – Bewegung: Sofortzauber für eine vorhergesagte Bewegung aufheben“ | keiner | gemessen (A1469) |
| ebenso | Eine Fläche zählt nur Gegner, die den Treffer erleben | „K5 – Mehrere Ziele: wer noch lebt, wenn der Treffer ankommt“ | 19 Mitschnitte vom 19.11.2026 | Holy-Würfe mit weniger als drei Getroffenen nach einem Tod in den 3 s davor (*Vorhersage* dort) |
| ebenso | Was ein Job zwischen zwei Rudeln und für ein Fenster vorbereiten kann, nutzt seine Rotation | „K6 – Aufbauende Abläufe je Job“ | Wirktexte aller Jobs (A978) | je Job bei ihm in Konzept 01 |
| ebenso (A380, A733) | Ein Kanal, den eine weitere Aktion beendet, endet nicht durch RSRs nächste Aktion, solange er nützt; ein Sicherheitsweg und seine Folgeaktion gehen durch | „Kanäle halten, solange sie nützen“ | Wirktexte der Kanäle | Spurzeile `DefenseTrace.log` am Ende des Kanals (Dauer, letzte Aktion, Bewegung) |
| Einstellungstext „GCDs left on the DoT or status when it is reapplied" (A166) | Ein Verbraucher mit Statusbedingung geht, solange sein Status bis zum Losgehen liegt | „Die Statusbedingung: Der Status muss bis zum Losgehen liegen“ | Review A166, A167 | ACT-Mitschnitt: Zeile 30 (Status ab) vor der Zeile 21 eines Verbrauchers, der den Status braucht |
| ebenso | Ein wartender Verbraucher fällt in der letzten Gelegenheit vor dem Ende seines Fensters | „Rückfälle vor Ablauf“ | Rechnung aus GCD-Restzeit, GCD-Länge und Wirkzeit | ACT-Mitschnitt: Zeile 30 eines Fensters (etwa Hypercharged beim Maschinisten) ohne die Zeile 21 seines Verbrauchers davor |
| ebenso (A413) | Die letzte Waffenfertigkeit auf einem Ziel ist erkannt, wenn die nächste erst nach seinem Tod oder dem Beginn einer vorhergesagten Pause beginnen könnte | „Der letzte Schlag auf ein Ziel“ | `GetCorrectedTTK`, Zeitleiste von BossModReborn | ACT-Mitschnitt: beim Monk die letzte eigene Zeile 21 auf ein Ziel vor dessen Zeile 25, ob es Six-sided Star war, und ob danach noch eine Waffenfertigkeit auf es fiel |
| ebenso (A591) | Eine Aktion mit Laufzeit fällt nur, solange die Gruppe sie überlebt | „Das Ende der Gruppe“ | Rechnung gegen den Mittelwert (Boss und vier Adds: 64 s statt 300 s) | ACT-Mitschnitt: Zeile 21 einer Aktion mit Laufzeit und die Zeile 25 des letzten Gegners der Gruppe; Abstand gegen die Laufzeit |
| ebenso (A464, A604) | Eine Abklingzeit wartet auf einen Buff nur, solange das keinen Einsatz kostet und ihre Ladungen nicht voll stünden | „Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet“ | Modell A464 | ACT-Mitschnitt: Abstände der Zeilen 21 derselben Abklingzeit über ihre Abklingzeit hinaus und die Zahl ihrer Einsätze gegen die mögliche im Kampf |

*Tragende Annahmen:*
- Die Raidbuffs der Gruppe heben das Fenster um P = 0,25 *[Annahme]*; daraus folgt die Schwelle q < 0,8 in K2. K1 nimmt
  P nicht an, es rechnet mit den in diesem Kampf gesehenen Raidbuffs.
- `GetCorrectedTTK` ist eine grobe Schätzung. *Gemessen* (175 Gegner mit mindestens 90 s Kampf in 35 Gebieten, Mitschnitte vom Dezember 2026): Im Median
  nennt sie 0,86 bis 0,95 der wirklichen Restzeit; nur 48 bis 51 % der Werte liegen innerhalb von 30 %, je ein Zehntel unter 0,42 bis 0,48 oder
  über 1,64 bis 1,96. K1 rechnet deshalb mit einer Spanne statt mit dem einen Wert. Um mehr als 60 s länger als geschätzt lebt das Ziel je nach
  Schätzung in 5 bis 23 % der Fälle, weit unter den vier von fünf, ab denen K2 schadete.
- Einzeln entschiedene Haltefragen kosten zusammen nicht mehr, als ein gemeinsamer Planer gewönne
  („Bauart: Plan, Vorrangliste oder beides“, mit Lauf und Vorhersage).

*Optionen je Klasse, mit Nullvariante:*
- K1: (0) kein Halten; (a) Halten nach der örtlichen Rechnung f · (1 + P) < 1 – verworfen, hält in der Gruppe bis s = 14
  falsch; (b) allein bei jedem t < d, in der Gruppe innerhalb eines GCD – verworfen: Allein gewinnt Halten nur in einem
  Teil der Lagen, in der Gruppe auch über einen GCD hinaus; (c) „jetzt“ und „nach der Pause“ bis zum Fall des Ziels
  durchrechnen, mit den gesehenen Raidbuffs (`DowntimeHold`) – gebaut (A1466, A1468, A1470).
- K2: (0) Rücklage bis kurz vor dem Überlaufen; (a) Freigabe vor dem Tod des letzten Bosses nach der Uhr des eigenen
  Bursts – gebaut; (b) nach dem Fenster, an das die Rotation die Ladung bindet (`OwnWindows`) – gebaut (A1467), (a) gilt nur
  noch ohne eigenen Verstärker auf der Stufe; (c) die Ladungen am Ende eines Rudels freigeben – verworfen, gemessen 501 statt
  870 Potenz.
- K3: (0) keine Beobachtung; (a) Status mit dem Text eines Raidbuffs zählen – verworfen (*Störquellen mit demselben
  Text*); (b) Aktionen der anderen zählen – gebaut; (c) auf den vorhergesagten Gruppenburst warten – verworfen
  („Gemessen: Warten auf die Uhr verworfen“).
- K4: (0) nichts – geltend; (a) allgemeine Halteregel für Sofortzauber – verworfen, an 27 Mitschnitten gemessen.
- K5: (0) jeder Gegner in der Fläche zählt; (a) nur, wer den Treffer erlebt – gebaut; (b) dazu die Schwelle jeder Fläche
  nach Stufe – gebaut (A1465).
- K6: je Job, bei ihm in Konzept 01.

**Grundlage: wie RSR entscheidet.** Je Frame genau eine Aktion aus einer festen Vorrangliste je Job („A · Der Rahmen: eine
Entscheidung pro Frame“, „B · Die Slot-Kette (identisch für jeden Job)“). Die
Liste schaut nicht voraus; was sie über den nächsten GCD hinaus weiß, steckt in einzelnen Bausteinen:
- *Burst-Uhr* (`BurstClock`, alle Jobs): Takt des eigenen Bursts aus den Rufen nach der Tinktur
  („Arzneien: Tinktur, Heiltrank, Äther“; „Der Burst des Jobs als Uhr“).
- *Kampfende:* `HoldCostsUse` (ein Warten kostet einen Einsatz bis zum Tod des Ziels, A464), kein DoT auf Gegner, die
  bald sterben („Wahl des DoT-Ziels“), freie Ladungen vor dem Tod des Bosses (K2, A916).
- *Ketten über mehrere Kombos:* nur der Beastmaster – Rally und Rallying Cheer tragen eine Kombo in die nächste (Konzept
  01, „Ketten: Rally und Rallying Cheer tragen die Kette weiter“) –, das Vorbild seines Auftrags.
- *Pause aus der Zeitleiste von BossMod* (gezählt am 19.12.2026 in den Reborn- und Basisrotationen und im zentralen
  Code, Bezeichner im Code): Ihren Beginn (`BMRDowntimeWithin`, `BMRNextDowntimeIn`) lesen die Erkennung der letzten
  Waffenfertigkeit vor der Pause („Die letzte Waffenfertigkeit auf einem Ziel“, Leser der Monk), der Blaumagier vor der
  Mondflöte (Konzept 01, BLU, „Mondflöte“), der Maschinist (Konzept 01, MCH, „Queen Overdrive vor einer Pause und vor dem Fall der
  Gruppe“) und die Stütze eines Dunkelritters unter Walking Dead, die vor einer angekündigten Pause voll heilt
  (`WalkingDeadCarriedBySelfHeal`, Konzept 09); ihr Ende
  (`BMRDowntimeEndIn`) liest der Schnitter für Soulsow (Konzept 01, RPR, „Soulsow in der Pause“). Zentral hält sie einen
  eigenen Verstärker vor der Pause (K1). Unter den fremden Rotationen liest sie ChurinDNC.

**Grundlage jedes Burstfensters: das Raster der Gruppe** (alle Jobs; A958, A974). Setzt ein anderes Mitglied in diesem
Kampf einen Raidbuff, ist die Grundlage jedes Burstfensters das Raster, das The Balance nennt: Buffs der Gruppe bei
Abklingzeit, eigene Abklingzeiten nicht verschoben. Setzt kein anderes Mitglied einen Raidbuff (allein, Tiefe Gewölbe,
eine Gruppe ohne Raidbuff), gibt es kein Raster, und ein eigener Buff liegt in der eigenen Burstphase. Jede andere
Abweichung nach der Lage (warten, binden, vorziehen) gilt erst, wenn ein Modell oder eine Messung über den Kampf belegt,
dass sie in ihrer Lage mehr Schaden bringt als diese Grundlage, und nur für die Lage, die der Beleg zeigt (Bewegung,
Pause, Tod, zweiter Spieler desselben Jobs). Eine Sicherheitsregel, die Schaden kostet (Swiftcast für die
Wiederbelebung, die Trankregel der Lernphase), fällt nicht darunter: Weniger Schaden aus ihr ist gewollt.
- *Grund:* An die eigene Solar-Phase gebunden, auf der Annahme, der Buff falle mit Solar ohnehin zusammen, und nicht
  gegen The Balance gerechnet, hielt Searing Light am 20.11.2026 in einem Kampf, in dem andere Mitglieder Raidbuffs
  setzten, den Buff zurück, sobald die Zeitgeber auseinanderliefen. Bei Abklingzeit ohne Raidbuff eines anderen fiel er
  am 23.11.2026 in Pilgers Pfad fünfmal 17 bis 32 s vor Sol-Bahamut, und ein Buff von 20 s deckte die Phase von 15 s
  höchstens 3 s oder gar nicht (Konzept 12, „Läuft Solar dem Buff davon“).
- *Abgleich je Job gegen das Raster:* Konzept 14, „Seine These vom 20.11.2026“ (A967).
- *Gegenthese („ausgeliefert, und nichts ändert sich“):* Ohne Abgleich je Job bliebe jede weitere Bindung ungeprüft;
  deshalb gilt die Regel für jede neue und jede angefasste Bindung, nicht nur für Searing Light.

**Gemessen, welche Rotation welches Signal liest** (gezählt am 19.11.2026 in den Reborn-Rotationen, Pause und Kampfende am 19.12.2026 in ihren Abschnitten, der Maschinist bei
den Buffs der anderen am 16.12.2026; *Surrogat:* gezählt ist, ob ein Bezeichner im Code steht, nicht ob er wirkt), und
was zentral für alle Jobs gilt:

| Signal | in der Rotation | zentral, für alle Jobs |
|---|---|---|
| vorhergesagte Pause (BossMod) | „Grundlage: wie RSR entscheidet“, *Pause aus der Zeitleiste von BossMod* | letzte Waffenfertigkeit vor der Pause; eigene Verstärker warten vor der Pause (K1); volle Stütze unter Walking Dead; kein Zeitgeber, kein DoT |
| Kampfende (TTK) | „K2 – Kampfende: Grundlagen“, *Gemessen* | kein DoT auf Gegner, die bald sterben; `HoldCostsUse` für Manafication, die Abklingzeiten vor der Mondflöte, die Verstärker vor einer Pause (K1) und Phantom Aim; freie Ladungen vor dem Tod des Bosses (K2); Flächen zählen nur, wer den Treffer erlebt (K5) |
| Burst-Uhr oder Burst-Schalter | alle außer BLU, BST, GNB, PLD, SAM, SGE, WHM | Tinktur, Phantom Aim (`BurstClock`) |
| Buffs der anderen in der Gruppe | RPR (`GroupBurstWatch.ActiveOn`), SMN (`GroupBurstWatch.AnySeen`), BLM, MCH und WHM (`DamageWindowOpen`) | Beobachtung der Raidbuffs der Gruppe (`GroupBurstWatch`, K3) |
| vorhergesagte Bewegung | keine (PLD, SCH und SMN lesen die vergangene Bewegungszeit; SMN zählt Bewegung erst nach 0,3 s, Upstream 996f28183) | ja: Ein Zauber, der länger wirkt als BossMods erlaubte Wirkzeit (`Hints.MaxCastTime`), beginnt nicht, und der Zaubernde nimmt dann einen Sofortzauber (C6, `ExceedsBossModCastLimit`, `NoCastFitsNow`); die Bewegungssperre liest die nächste Gefahrenzone |
| Raidwide (BossMod) | BRD, DNC, MCH, SMN | Minderung und Heilung (`StateUpdater`, Konzept 08) |

**Warum nicht alle Jobs diese Signale lesen** (seine Frage, 19.11.2026: „warum werden kampfpausen, raidbuffs,
vorhergesagte bewegungen nicht von allen jobs gelesen? gründe?"; an der Versionsgeschichte gemessen):
- *Pause:* Die Zeitleiste von BossMod kam mit Upstream 25c5f342c (12.04.2026) – laut Nachricht
  „for predictive mitigation, knockback, and healing logic". Im selben Commit las Upstream sie nur beim Maschinisten für
  den Schaden (`BmrDumpBeforeDowntime`); die übrigen Rotationen schreiben verschiedene Autoren je in ihrer eigenen
  Datei, und kein allgemeiner Mechanismus nahm sie auf.  Der Burst-Schalter taugt nicht als allgemeiner Hebel: Er sperrt
  alle Burst-Aktionen zugleich und kennt keine Dauer (K1). Allgemein gebaut ist das Halten eines eigenen Verstärkers vor
  einer Pause (K1, A914).
- *Raidbuffs:* Die allgemeine Erkennung über die Texte ist K3. Sie lesen die Rotationen, die einen Einsatz in das Fenster legen
  können, ohne ihn dafür zu verlieren: Schnitter (Perfectio), Beschwörer (ob in diesem Kampf Raidbuffs kommen), Maschinist,
  Schwarzmagier und Weißmagier (ob das Fenster offen ist). Die übrigen binden ihren Burst an den eigenen Verstärker.
- *Bewegung:* Die Vorhersage *liest* RSR für jeden Job zentral (Tabelle). Die Rotationen brauchen sie dafür nicht. Die
  umgekehrte Richtung, Sofortzauber für eine kommende Bewegung aufheben, solange man noch steht, ist gemessen und
  verworfen (K4).

**Vorbild: die Kampfrotationen von BossMod** (seine Frage, 19.11.2026: „bringt eigentlich der ai-kampf modus in bossmod
reborn oder in bossmod was? ist da was, dass rsr verbessern könnte? … ich meine die dortige kampfrotation";
Werkzeugquelle, gelesen am Quelltext, BSD-3-Lizenz; Ideen, kein übernommener Code):
- *BossModReborn* (7a157cc, 13.12.2026) hat keine Kampfrotation: Seine Rotationsmodule je Klasse
  (`Automation/Planner/Utility`) setzen nur Hilfs- und Schutzaktionen für den Abklingzeitplaner („This is NOT a rotation
  preset"), und `RaidCooldowns` schätzt nur, wann die Raidbuffs der Gruppe kommen. RSR liefert es Zeitleiste und Hinweise.
- *BossMod* (awgil, 1758cc8e, 17.11.2026) hat sie (`BossMod.Autorotation`, Rotationen der Autoren xan, akechi, kage,
  veyn für alle Jobs). Was RSR davon fehlt:
  - *Gemeinsame Planungsgrößen in einer Basisklasse* (`Basexan`): Raidbuffs in/übrig, Pause in, Rückkehr in, nächste
    Stellung. Jede Rotation liest dieselben Größen (xan: 8 von 37 Dateien die kommenden Raidbuffs, 7 die Pause; kage:
    11 von 12 die Raidbuffs, 12 die Pause, 12 die Zeit bis zum Tod). Das ist „universell zuerst" für den Schaden; RSR hat
    es für Minderung und Heilung, nicht für Schaden.
  - *Raidbuffs aus den Aktionen der anderen* („K3 – Fenster der Gruppe am Spiel messen“).
  - *Pause und Rückkehr:* Der Mönch drückt Brotherhood und Riddle of Fire nur, wenn die Pause später als in 20 s
    beginnt, und nutzt die Pause, um auf die Rückkehr vorzubereiten (Form, Perfect Balance bis zur Rückkehr,
    `UptimeIn`). *Antithese, an unserem Modell:* Ihre Haltebedingung ist die örtliche Regel aus K1. Sie stimmt, wenn die
    Gruppe ebenso hält – in geplanten Gruppen üblich –, und kostet, wenn die Gruppe bei Abklingzeit drückt. RSR rechnet deshalb
    beide Wahlen mit den gesehenen Raidbuffs bis zum Fall des Ziels durch (K1), statt eine feste Spanne zu setzen. Das Vorbereiten in der Pause auf die Rückkehr ist eine Frage je Job und gehört zu K6
    („K6 – Aufbauende Abläufe je Job“, *In der Pause auf die Rückkehr vorbereiten*).
  - *Strategien je Aktion und Pläne je Kampf* (`Strategy`, `Plan`, `PlanDatabase`): Der Spieler kann je Kampf festlegen,
    wann ein Verstärker kommt; ohne Plan entscheidet „Automatic". Für ihn verworfen: Ein Plan je Kampf ist ein Fenster,
    das er erst einrichten muss (code.md, „Oberfläche"), und RSR rechnet dieselbe Frage aus der Zeitleiste selbst.
  - *Nicht übernommen:* die feste Annahme 120 s und die Liste von Hand – das Spielblatt nennt beides.

**Bauart: Plan, Vorrangliste oder beides** (seine Frage, 19.11.2026: „sind pläne vor vorranglisten für alle jobs
sinnvoll? gibt es ein besseres optimum? hybrid?"):
- *Nur Vorrangliste (RSR):* reagiert je Frame auf alles Neue, kostet wenig. Aber sie schaut nicht voraus: Sie kann nicht
  abwägen, ob „jetzt" oder „später" mehr bringt. Genau daran scheitert die örtliche Regel in K1.
- *Nur Plan (eine Folge von Aktionen über den Kampf, gesucht über ein Modell je Job):* optimal, solange das Modell stimmt.
  Es stimmt aber selten lange: Zufallsprocs, Tode, eine falsche Zeitleiste, Latenz. Dazu kommt ein Modell je Job mit
  Potenzen, Leisten und Procs, das jeder Patch ändert (21 Jobs), und eine Suche, die je Frame Rechenzeit kostet
  (code.md, „Struktur und Kosten").
- *Beides, und das ist die Empfehlung (Hybrid mit rollendem Horizont):* Die Vorrangliste bleibt der Ausführende – sie
  trägt das Wissen des Jobs und reagiert je Frame. Darüber beantwortet ein gemeinsamer Planer nur die wenigen Fragen,
  in denen die Liste kurzsichtig ist: halten oder jetzt drücken (Verstärker, Abklingzeiten, Ladungen, Leiste). Er rechnet
  dafür den Rest des Kampfes mit gemessenen Größen – Kampfende aus `GetCorrectedTTK`, Pause aus BossMod, ob ein Raidbuff
  der Gruppe anliegt (K3) – und rechnet bei jeder Entscheidung neu, statt einem einmal gefassten Plan zu folgen.
- *Gebaut ist davon kein Planer,* sondern zwei einzelne Haltefragen an der allgemeinen Stelle ihrer Aktion: Verstärker
  vor einer Pause (K1, `HeldForDowntime` in `BasicCheck`; Aktionen mit mindestens seiner Abklingzeit warten mit), Ladungen vor dem Tod des Bosses (K2, `CooldownCheck`).
  Die gesehenen Raidbuffs der anderen gehen in die erste ein, nicht in die zweite. Phantom Aim (`HoldCostsUse`) zählt Einsätze bis zum
  Kampfende; das Modell zu K1 ist ein Skript außerhalb des Spiels, das Schwellen herleitet.
- *Wo ein Plan je Job dazukommt (K6):* nur wo der Job eine echte kombinatorische Wahl hat und ein Modell den Gewinn
  belegt, wie die Ketten des Beastmasters (A886). Wo die Standardrotation fest und schon optimal ist, kostet ein Plan nur.
- *Gegenposition, für eine Frage bestätigt:* Beantwortet der Planer eine Frage nach der anderen, können sich zwei Entscheidungen
  stören. Ein Beispiel: Halten des Verstärkers und Sparen der Leiste für dasselbe Fenster, jede für sich richtig,
  zusammen zu spät. Die Antwort wäre ein Planer für alle offenen Haltefragen eines Frames, der sie gemeinsam rechnet; er
  ist nicht gebaut. *Gerechnet* (`burst_downtime_model.py`, Verstärker und gebundener Burst, einzeln gegen gemeinsam
  entschieden): Für diese eine Frage trägt die Gegenposition; einzeln entschieden kostet sie bis zu 5,98 s eigenen
  Schaden je Pause. Die Antwort ist kein Planer, sondern eine Entscheidung, der alle folgen: Der Verstärker entscheidet,
  sein Burst liest das Ergebnis („K1 – Pausen: Grundlagen“, *Was mitwartet*). Die zweite gebaute Frage, Ladungen
  vor dem Tod des Bosses (K2), stört sie nicht: Beide rechnen mit demselben Fall des Ziels, und wo nach der Pause
  kein Fenster mehr kommt, hält auch der Verstärker nicht, weil sein gehaltener Einsatz dann nichts bringt.
- *Ein besseres Optimum als den Hybrid* gibt es nur mit einem vollständigen Modell je Job, also einem Löser, der jede
  Folge kennt. Sein Mehrgewinn über den Hybrid liegt in Entscheidungen, die der Planer nicht stellt
  *[Schätzung: klein, weil die Vorrangliste die Standardfolge schon optimal trägt, The Balance]*. Sein Preis ist die
  Pflege von 21 Modellen und ein Modellfehler, der sich durch jede Entscheidung zieht.

**Die Klassen, in denen ein Plan über den nächsten GCD hinaus Schaden bringt, den eine Vorrangliste verliert:**
1. *Pause und Phase (K1):* Ein Verstärker, ein Zeitgeber oder ein DoT, der in eine Pause läuft (Boss unangreifbar,
   Zwischenphase), wirkt dort auf nichts. The Balance nennt das je Kampf in Zeitleisten von Hand; RSR kennt die Pause
   aus BossMods Modul (`BMRDowntimeIn`, Ende `Timeline.NextDowntimeEndIn`) und kann sie für jeden Job lesen.
2. *Kampfende (K2):* Ressourcen, die beim Tod des Ziels übrig sind, sind verloren; eine Abklingzeit, die vor dem Ende
   noch einmal zurückkäme, ist ein Einsatz mehr. Gebaut: `HoldCostsUse`, DoT, Freigabe der Ladungen (A916).
3. *Fenster der Gruppe (K3):* Die Raidbuffs der anderen kommen nicht immer zum eigenen Takt – Tod, späte Wiederkehr,
   andere Eröffnung. RSR liest am Spiel, ob einer anliegt (`DamageWindowOpen`), und ob in diesem Kampf welche kommen;
   auf eine Vorhersage wartet kein Verstärker („Gemessen: Warten auf die Uhr verworfen“).
4. *Bewegung (K4):* Zauber wirken, solange man steht (zentral am Zauberbeginn, C6); Sofortzauber dafür aufzuheben bringt
   den Reborn-Rotationen nichts (gemessen).
5. *Mehrere Ziele (K5):* ob sich AoE, DoT oder ein langer Aufbau lohnt, hängt an Zahl *und* Restleben des Rudels; die
   Schwelle an der Aktion (C3) zählt nur, wer den Treffer erlebt (K5).
6. *Aufbauende Abläufe (K6):* Ressourcen über mehrere GCDs so ordnen, dass die stärksten Aktionen im Fenster landen
   (Beastmaster: Rally und Rallying Cheer tragen eine Kombo in die nächste). Je Job verschieden, deshalb nach K1 bis K5,
   die für alle gleich gelten.

**Wirkung im Kampf, nach dem Stand** [Schätzung; Messweg je Klasse in „Anforderungen und tragende Annahmen (F)“]: K2
trifft jedes Bossende und K5 jedes Rudel, in jedem Inhalt; K1 nur mit BossMod-Modul und Zwischenphase, dort aber ein
ganzes Fenster; K3 liefert den Zustand „Raidbuff liegt an“, kein Warten; K6 je Job.

### Kanäle halten, solange sie nützen

Welche Aktionen Kanäle sind und was nach ihrem Abbruch bleibt, zeigt die Tabelle der Kanäle (Konzept 14,
„Wo Angriff die Abwehr beendet: die Kanäle“).

**Ein Kanal, den eine weitere Aktion beendet, hält RSR, solange er nützt** (A380, für alle Kanäle A733). Gilt für jeden
Kanal, der mit einer weiteren Aktion endet und dessen Nutzen bis zu seinem Ende anhält, gleich wer ihn gedrückt hat:
- *Flamethrower (Maschinist)* und *Apokalypsis (Blaumagier)*, Kanäle für Schaden: solange ihr Status liegt, der Spieler
  steht und ein Gegner in ihrer Reichweite im Kegel vor ihm steht (`ActionTargetInfo.HostileInFacingCone`). Für
  Apokalypsis, eine Linie, ist der Kegel weiter als der Strahl (Schluss: der Wirktext nennt keine Breite); ein Gegner
  schräg neben dem Strahl hält dann länger als nötig, nie kürzer.
- *Chelonian Gate (Blaumagier)*, ein Schutzkanal (−20 % erlittener Schaden, 10 s): solange sein Status liegt und der
  Spieler steht. Seine Folgeaktion Divine Cataract (nach Auspicious Trance) geht durch: Sie ist der Ertrag des Tors.
  Solange einer läuft (`DataCenter.KeptChannelRunning`), verweigert `BaseAction.CanUse` jede andere Aktion
  („KeepsTheChannel"), einen Trank ebenso (`MedicineItem`). Durch geht, was ein Sicherheitsweg verlangt – Heilung,
  Flächen- und Einzelabwehr, Unterbrechung, Reinigung, Wiederbelebung, Provokation, Schutz gegen Rückstoß –, die
  Folgeaktion des Kanals und was der Spieler drückt. Sicherheit vor dem Kanal: Ein Treffer wiegt mehr als die restlichen
  Ticks oder Sekunden Minderung.
- *Im Kampf:* Drückt der Blaumagier Apokalypsis, trifft der Strahl die vollen 10 s, statt mit RSRs nächster Aktion nach
  höchstens einem GCD zu enden. Drückt er Chelonian Gate, bleibt die Minderung 10 s und kann zu Auspicious Trance
  werden. Ohne die Regel beendete RSRs nächste Aktion beide.
- *Nicht hier:* Kanäle mit eigener Regel. Passage of Arms und Collective Unconscious hält RSR bis zum angekündigten
  Treffer (`PldlockCasting`, `AstlockCasting`; Konzept 01, PLD und AST), Phantom Flurry mit „Don't break Phantom Flurry"
  (`BlulockCasting`, ab Werk an) – wer sie ausschaltet, will, dass RSR weiter handelt. Improvisation schließt
  `DNC_Reborn` sofort ab, und Meditate wirkt RSR nur in der Pause, wo die nächste Aktion ihn absichtlich beendet
  (Konzept 01, DNC und SAM).
- *Gegenthese 1 – Er wollte den Kanal abbrechen:* Er bricht ihn mit einer Bewegung oder einer eigenen Aktion ab; was er
  drückt, geht durch.
- *Gegenthese 2 – RSR steht 10 s still:* Für Chelonian Gate ohne Gegner im Strahl hält RSR nichts zurück, was die Gruppe
  schützt; liegen bleiben nur Schaden und Unterstützung ohne Sicherheitsweg. Das wählte er mit dem Druck.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Chelonian Gate wirkt RSR vor einem Tankbuster, Apokalypsis nach
  eigenem Wert (Konzept 01, „Kanäle: Phantomhast und Apokalypsis“); die Haltung gilt dort ebenso wie beim Druck des Spielers.
- *Messung:* `DefenseTrace.log` schreibt bei jedem Ende eines solchen Kanals, wie lange er lief, die letzte Aktion und
  ob der Spieler sich bewegte.

Bewegt sich der Spieler, endet der Kanal ohnehin; RSR sperrt seine Bewegung nur mit „Lock movement while casting" (ab
Werk aus) und dem Haken beim jeweiligen Kanal (ab Werk an; wann sie nachgibt:
„Bewegungssperre beim Wirken und die KI von BossMod").

### Die Statusbedingung: Der Status muss bis zum Losgehen liegen

**Stufe „alle":** Eine Aktion mit Statusbedingung (`StatusNeed`, auf der Zielseite `TargetStatusNeed`) ist nutzbar,
solange der benötigte Status liegt, bis die Aktion losgeht und ihr Wirken endet (`ActionBasicInfo.NeededStatusMargin`:
Wirkzeit, bei einem GCD dazu die Restzeit des laufenden GCD). Ein GCD wird vor dem Ablauf des GCD gewählt
(`CalculatedActionAhead`) und geht los, wenn er abläuft; deshalb zählt die Restzeit mit. Die Wirkzeit ist die angepasste
des Spiels — unter Swiftcast oder Dualcast null (belegt an WrathCombo, das „Wiederbelebung nur mit Swiftcast" über
`GetAdjustedCastTime == 0` prüft). Auf der Zielseite gilt die Bedingung, solange `ActionConfig.ShouldCheckTargetStatus`
an ist: ab Werk an und ohne Schalter in der Oberfläche, eine abgeleitete Rotation kann sie je Aktion abschalten. Der
Schalter gehört zur öffentlichen Schnittstelle des Pakets und steht wie bei Upstream (A434).

**Warum so:** Eine solche Aktion ist nicht gesperrt, sobald ihr Status in `StatusRefreshGcdCount` GCDs (ab Werk 2, rund
5 s; bei Gruppen-Schadensbuffs 0) endet (A166). Die Einstellung heißt in der Oberfläche „GCDs left on the DoT or status when it is reapplied"
und erscheint nur bei Aktionen, die einen Status vergeben; ihr Text bindet, und er spricht vom Erneuern, nicht vom
Verbrauchen. Eingeführt hatte die Verwendung auf der Bedarfsseite Upstream-Commit `dc067e0d3` (April 2025,
„for better status determination"); vorher lag die Grenze bei 0. Im Kampf war damit jeder Proc-Verbraucher aller Jobs in
den letzten ~5 s seines Fensters gesperrt, und jede Regel „vor Ablauf nutzen" mit kleinerem Horizont war wirkungslos
(Rotmagier Prefulgence, Weißmagier Divine Caress, Gelehrter Baneful Impaction, Ninja Meisui, Pictomancer Tempera
Grassa).

**Wo eine Grenze bleibt:** Einige Statusbedingungen sind keine Proc-Verbraucher, sondern „nur unter dem Buff". Retrace
(Schwarzmagier) versetzt Ley Lines und lohnt nur, wenn der Kreis den nächsten GCD überdauert; diese Grenze steht in
seinem `ActionCheck`. Upheaval (Krieger; die Basisrotation verlangt Surging Tempest, der Wirktext nicht) geht sofort los
und trifft unter dem Buff, solange er liegt; keine Grenze nötig.

**Betroffen:** alle Jobs (Endnutzer), jede abgeleitete Rotation mit `StatusNeed` (Paketnutzer), Upstream-Pflege.

### Eine Aktion auf dich selbst wartet auf ihren stehenden Status

**Stufe „alle“** (A1556): Eine Aktion, die ihrem Ziel einen Status gibt (`TargetStatusProvide`), geht auch dann nicht, solange er noch steht,
wenn das Ziel du selbst bist – gleich, ob die Aktion immer auf dich geht oder die Rotation dich für diesen Einsatz als Ziel nennt. Es gilt derselbe
Horizont wie bei jedem anderen Ziel (`StatusRefreshGcdCount`) und dieselbe Obergrenze für volle Statuslisten.
- *Was sonst geschieht:* Die Zielwahl nimmt dich ungeprüft. Der Dunkelritter legt die zweite Ladung Oblation über die laufende erste (10 % Minderung
  für 10 s statt für 20), die Revolverklinge mit Aurora nur auf sich ebenso, der Weise erneuert in Kampfpausen Eukrasian Diagnosis auf sich in jedem
  zweiten GCD, und in Zenit der Götter gehen alle drei Ladungen Vril während eines einzigen Wirkens, sodass für Göttliche Leugnung und
  Lockung keine bleibt.
- *Nur der gegebene Status zählt, nicht der verlangte:* `TargetStatusNeed` beschreibt, was ein fremdes Ziel tragen soll; nennt eine Rotation dich, hat sie das
  schon entschieden (PvP-Aquaveil, The Warden's Paean).
- *Wer erneuern will,* sagt es mit `skipStatusProvideCheck`, wie der Tankbuster-Plan.

### Die Sperre bis zur Ankunft des Status endet mit der nächsten Aktion

**Stufe „alle“** (A1593): Zwischen dem Druck einer Fähigkeit und ihrem Status vergeht ein Augenblick, in dem die Statusprüfung noch nichts sieht.
Eine Rotation überbrückt ihn mit der Frage, ob die Fähigkeit die letzte *Aktion* war (`IsLastAction`). Der nächste GCD beendet die
Brücke, und dann entscheidet der Status selbst.
- *Warum nicht die letzte Fähigkeit* (`IsLastAbility`): GCDs ändern sie nicht. Die Sperre hielte über den ganzen Status hinaus, bis
  irgendeine andere Fähigkeit fällt. Im Kampf: Die zweite Ladung True North, Lightspeed, Oblation oder Aurora bliebe nach Ablauf der ersten
  liegen, ebenso Retrace nach Ley Lines; die Rettungsheilung mit Excogitation bliebe aus, obwohl ein GCD Recitation verbraucht hat; und als Brücke gelesen
  (Neutral Sect, große Minderung vor Schutzwall) gälte ein Status als vorhanden, der längst abgelaufen ist: eine Barriere ohne Neutral Sect,
  ein Tankbuster ohne Schutzwall. Upstream hat dieselbe Sperre bei Life Surge so berichtigt (7.5.8.31 bis 7.5.8.33).
- *Gegenthese: Der Status kommt erst nach dem nächsten GCD, und die Ladung geht doppelt.* Gemessen an 14 seiner Mitschnitte (Dezember 2026,
  Zeit von der Wirkung bis zum Status): True North, Lightspeed und Recitation im Median 0,0 s; Ley Lines samt Circle of Power 0,5 s; Neutral
  Sect, Aurora und die großen Minderungen der vier Tanks 0,5 bis 0,7 s; Oblation als längste 0,8 s. Nach dem GCD, der die Brücke beendet, kann
  die nächste Fähigkeit erst nach zwei Ausführungssperren fallen (je rund 0,6 s), also nach dem Status. Hält nicht.
- *Ausgenommen:* die Lieder des Barden: Das laufende Lied steht in der Anzeige, und bis zu seinem Ablauf ist fast immer eine andere
  Fähigkeit gefallen. Dazu Paarungen, die auf genau die vorige Fähigkeit folgen sollen (Mönch: Riddle of Fire nach Brotherhood oder
  Perfect Balance; Paladin: Requiescat nach Fight or Flight; Blaumagier: die Ladungen von Surpanakha hintereinander).

### Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist

**Stufe „alle“.** Legen zwei Spieler denselben Schadensbuff auf die Gruppe oder den Gegner, ersetzt der zweite den ersten; die Restzeit des ersten
ist verloren. Seine Vorgabe (25.12.2026): „jede einzelne überschnittene sekunde ist eine zuviel“. RSR drückt einen solchen Buff deshalb erst,
wenn der eines anderen auf null steht. Der allgemeine Vorlauf von `StatusRefreshGcdCount` = 2 GCDs (höchstens 5 s bei 2,5 s GCD) gilt hier nicht.

| Vorgabe | prüfbares Kriterium | Messweg |
|---|---|---|
| Keine überschnittene Sekunde bei Gleißender Schein und jedem gleichartigen Buff (seine Vorgabe; die Ausdehnung auf alle Jobs folgt aus „Universell zuerst“) | Beim Druck von RSR hat derselbe Buff eines anderen keine Restzeit und ist nicht unterwegs | `DefenseTrace.log`, Zeile „own group buff: …“; ACT, Zeilen 21/22 und 26 |

- *Für welche Aktionen:* Der gegebene Status erhöht nach seinem Text den Schaden der Gruppe oder den erlittenen des Gegners, die Aktion prüft auch fremde
  Status (`StatusFromSelf = false`), und sie ist kein GCD. Das sind Searing Light, Arcane Circle, Brotherhood, Battle Litany, Battle Voice, Radiant
  Finale, Divination, Embolden, Starry Muse, Chain Stratagem, Mug und Dokumori, dazu in Sonderinhalten Aktionen wie Mesmerize. Gelesen
  wird der englische Statustext (`RaisesDamageDealt`, `RaisesDamageTaken`), keine Liste.
- *Als Voreinstellung, nicht als feste Sperre:* Der Schieber „GCDs left on the DoT or status when it is reapplied“ bindet nach seinem Text. Die Voreinstellung
  dieser Aktionen ist 0, der Schieber beginnt bei 0. Wer seinen Wert nie verändert hat, bekommt die neue; ein eigener Wert bleibt.
- *Was unterwegs ist, zählt schon:* Der Einsatz eines anderen erreicht den Client als Aktion, der Status steht erst 0,8 bis 2,0 s später in der Liste (Median 1,3 s,
  3.105 Empfänger in zehn Mitschnitten vom Dezember 2026). RSR merkt sich deshalb je Ziel und Status, was eine fremde Aktion gerade gelegt hat, für einen GCD
  (`ArrivingStatuses`). Das gilt für *jede* Aktion mit `StatusFromSelf = false`, auch für Minderungen: Zwei Barden legen sonst Troubadour übereinander, und
  dem nächsten Treffer fehlt eine.
- *Auch der Buff an den anderen zählt.* War der Spieler beim Einsatz des anderen tot oder außer Reichweite, trägt er den Buff nicht, die übrigen
  aber doch, und sein eigener überschriebe ihn bei jedem von ihnen. Ein Buff, der nach seinem Text die Gruppe erreicht (`ActionTooltip.ReachesParty`), wartet deshalb auch auf den
  Buff eines lebenden Mitglieds in seinem Wirkradius, mit demselben Vorlauf und einschließlich dessen, was unterwegs ist (`ReplacesBuffOnMember`). *Bilanz:* Bei n Sekunden Rest an sieben
  Mitgliedern verlöre die Gruppe beim Überschreiben 7 · n Buff-Sekunden; Warten lässt den Spieler selbst n Sekunden länger ohne Buff, höchstens 20. *Gegenthese (ein einziger Träger hält den
  Buff für sieben andere auf):* Trifft nur zu, wenn der erste fast alle verfehlte; er steht dann meist abseits und außerhalb des Wirkradius. Das Warten kostet
  auch dann keinen Einsatz, nur bis zu 20 s Aufschub. *Verworfen:* zählen, ob mehr Mitglieder den Buff tragen als nicht – überschneidet wieder, gegen seine Vorgabe.
- *Nur diese Sperre liest es.* `HasStatus` und `StatusTime` sehen den ankommenden Status nicht: Sonst fiele etwa Necrotize, bevor der Buff wirkt.
- *Embolden und Starry Muse:* Beide nannten den Status, den die anderen tragen, nicht (Embolden 1297, der Wirkende trägt 1239; Starry Muse 3685). Der Buff eines zweiten Rotmagiers
  oder Piktomanten war für RSR unsichtbar und wurde in voller Länge überschrieben. Beide stehen jetzt in `StatusProvide`.
- *Technical Step:* Der Buff kommt erst mit dem Finale, 5,5 s nach dem Druck („Der Tanz“ unter K1). Der Tanz beginnt, wenn ein fremdes Technical
  Finish spätestens mit seinem Ende abläuft, und nicht, solange ein anderes Mitglied Technical Step tanzt oder sein Finale unterwegs ist. Solange der Tanz wartet, hält RSR Last Dance
  nicht zurück: Er liefe sonst aus und fällt so in den fremden Buff. Standard Finish betrifft es nicht:
  Es erreicht nur den Tänzer und seinen Partner und wird im Takt erneuert.
- *Minderungen und Barrieren behalten den Vorlauf:* In einer Lücke kann der Treffer fallen, und Sicherheit geht vor Schaden.
- *GCDs behalten ihn:* Sie halten ihren Status dauernd; Warten risse dort eine Lücke.
- *Tastendruck von Hand:* geht ohne diese Sperre, weil der Spieler ihn will.

**Bilanz.** *Stärken:* Die Buffs folgen ohne Überschneidung aufeinander, getrennt nur durch die 0,8 bis 2,0 s bis zur
Ankunft; drei um 30 s versetzte Beschwörer decken 50 statt 42 % der Zeit und 52 statt 44 % des eigenen
Schadens (`searing_light_coverage.py`). *Schwächen:* Der zweite Buff kommt bis zu 5 s später, der eigene Takt rückt mit. Bei zwei bis vier
Beschwörern kostet das in keiner gerechneten Lage etwas; bei fünf, die um 10 s versetzt sind, 6 Punkte des eigenen Schadens, bei 20 bis 60 s Versatz bringt es
10 bis 11. *Chancen:* Dieselbe Regel bei zwei Spielern mit diesem Build verteilt die Einsätze von selbst. *Bedrohungen:* Drücken beide, bevor die Aktion des
anderen sie erreicht, geht eine Ladung verloren; das trägt nur die Laufzeit über den Server. Ein Status, der angekündigt war und nicht haftet, kostet höchstens einen GCD Warten.

**Verworfen:** (0) *Vorlauf von zwei GCDs lassen* – verliert je Einsatz bis zu 5 s Buff, genau seine Meldung. (a) *Vorlauf um die Laufzeit des Status (0,8 s)* – füllte die Lücke zwischen
Druck und Wirkung, überschneidet aber, sobald der Status schneller ankommt. (b) *Feste Sperre am Schieber vorbei* – sein Text verspricht die Wahl. (c) *Eine Liste der
Buffs* – veraltet mit jedem Patch. (d) *Den ankommenden Status in `ApplyStatus` eintragen* – jede Frage „steht der
Buff?“ sähe ihn vor seiner Wirkung. (e) *Warten auch auf andere, nicht gleiche Buffs* – die stapeln und sollen
zusammenfallen. (f) *Vorrang für einen der beiden, falls sie im selben Augenblick drücken* – das kam in 2 von 23 Paaren
vor; der Nachrangige verschöbe seinen Buff aber jedes Mal um einen Einschiebeplatz oder GCD, und wer versetzt drückt,
träfe sich dann neu.

**Falsifikation.** *Kein Defekt?* Widerlegt durch seine Beobachtung: Der zweite Buff kam rund 5 s vor dem Ende des
ersten, genau an der Grenze des Vorlaufs. *Option falsch?* Dass Warten die Ladung verschenkt,
widerlegt das Modell bis vier Beschwörer. *Ausgeliefert, und nichts ändert sich?* Gespeicherte Einstellungen tragen den
alten Wert 2; ohne Übernahme der neuen Voreinstellung bliebe er stehen. `BaseAction.Config` zieht jeden Wert nach, der
der früheren Voreinstellung gleicht.

**Tragende Annahme:** Der zweite gleiche Buff ersetzt den ersten. Für Searing Light ist das belegt: In seinem Mitschnitt vom 25.12.2026 endete der Buff des ersten Beschwörers viermal im
selben Augenblick, in dem der zweite wirkte, mit bis zu 18 s Rest. Für die übrigen folgt es aus derselben Bauart
[Schätzung: ein Status gleicher Id steht je Träger einmal]. Stapelte einer, kostete das Warten bis zu 20 s Buff. Lauf:
ACT-Mitschnitt mit zwei gleichen anderen Jobs.

### Rückfälle vor Ablauf

Wartet ein Verbraucher auf eine Ausrichtung (Burst, Debuff), verfällt sein Fenster, wenn die Ausrichtung nicht kommt.
Ein Rückfall wirkt ihn in der letzten Gelegenheit; vorher bleibt jede Ausrichtung unberührt.
- **Stufe „alle":** `CustomRotation.IsLastChanceBeforeStatusEnds(action, status)` — wahr, wenn die nächste Gelegenheit
  einen GCD nach dieser käme und das Fenster dann vor Losgehen und Wirken der Aktion endete (GCD-Restzeit + GCD-Länge +
  Wirkzeit, alle aus dem Spiel). Worauf ein Verbraucher wartet, bleibt die Regel des Jobs. Leser, je bei seinem Job in
  Konzept 01: Maschinist (Hypercharged), Samurai (Ogi Namikiri), Revolverklinge (Sonic Break, Reign of Beasts), Ninja
  (Phantom Kamaitachi), Gelehrter (Recitation) und Beschwörer („Searing Flash vor dem Ende von Ruby's Glimmer“).
- **Rückfälle mit eigenem Horizont** (Paladin Atonement-Kette, Rotmagier Prefulgence, Weißmagier Divine Caress,
  Gelehrter Baneful Impaction, Ninja Meisui, Pictomancer Tempera Grassa, Monk Fire's/Wind's Reply): Fähigkeiten ohne
  Wirkzeit oder mit großzügigem Horizont; sie greifen, weil die Statusbedingung das Ende des Fensters nicht sperrt
  („Die Statusbedingung: Der Status muss bis zum Losgehen liegen"). Nicht auf den gemeinsamen Baustein umgestellt, weil
  es sie nicht ändert.

### Der letzte Schlag auf ein Ziel

**Die letzte Waffenfertigkeit auf einem Ziel** (`CustomRotation.LastWeaponskillOnTarget`, A413) steht für alle Jobs
bereit. Die gewählte Waffenfertigkeit ist die letzte, die trifft, wenn die nächste danach erst beginnen könnte, nachdem
das Ziel tot ist – der Gegner, den RSR angreift (`HostileTarget`), nach seiner korrigierten Zeit bis zum Tod
(`GetCorrectedTTK`) und nur, solange er der letzte in Reichweite ist, weil sonst ein anderer den nächsten Schlag nimmt – oder nachdem die Pause begonnen hat, die die
Zeitleiste von BossModReborn vorhersagt. Ohne Zeitleiste ist eine Pause erst bekannt, wenn sie begonnen hat; den Rückzug
aus einer großen Fläche sagt nichts voraus. Leser: der Monk (Konzept 01, MNK,
„Six-sided Star als letzte Waffenfertigkeit“).

### Das Ende der Gruppe

**Die Restzeit der Gruppe** (A591). Was eine Aktion über ihre Laufzeit einbringt – eine Beschwörung, ein Buff, eine
Unverwundbarkeit, ein Kanal –, lohnt nur, solange es etwas zu treffen gibt.
- **Stufe „alle":** die *Restzeit der Gruppe* (`DataCenter.PackTimeToKill`): die LP aller Gegner in der Gegnerliste (im
  Kampf, in Reichweite und Sicht wie für die Zielwahl) geteilt durch ihren gemeinsamen LP-Verlust je Sekunde (Anteil je
  Sekunde mal maximale LP aus der LP-Historie, `TimeToKillTracker`). Das ist die Zeit, bis der letzte fällt, wenn der
  eigene Schaden und der der Gruppe nach jedem Fall auf die übrigen geht. Unbekannt, solange kein Gegner einen
  gemessenen Verlust hat; dann lässt jeder Leser die Aktion ohne diese Prüfung durch.
- **Leser:** die Restzeit-Sperre jeder Aktion („Time to kill needed to use this action", `BaseAction`), `IsLongerThan`
  (Ninja, die Heilsperre am Kampfende), Doton, Flamethrower, die Bereitschaft der Unverwundbarkeit; beim Maschinisten
  die Automaton Queen und Queen Overdrive (Konzept 01, MCH, „Die Automaton Queen auf einer fallenden Gruppe“ und
  „Queen Overdrive vor einer Pause und vor dem Fall der Gruppe“), im Crucible die Endfenster der Gegenstände und
  Schlussstich vor dem Fall. Queen Overdrive vor dem Fall und die Endfenster lesen die korrigierte Restzeit (*Die
  korrigierte Restzeit der Gruppe*), die übrigen die unkorrigierte. Sie lesen nicht den Mittelwert der Restzeiten aller
  Gegner (`AverageTTK`, Upstream; A591). Der Mittelwert beantwortet „wann fällt der durchschnittliche Gegner", nicht
  „wann fällt der letzte":
  - Ein Gegner ohne gemessenen Verlust fehlt im Mittel. Schlägt der Maschinist einen Gegner aus einer Gruppe an, gilt
    dessen Restzeit als die des Kampfes: Fällt er in 3 s, sperrt die Sperre (16 s) die Automaton Queen, obwohl drei weitere
    stehen.
  - Boss und Adds mitteln sich: 300 s Boss und vier Adds zu je 5 s ergeben 64 s. `AverageTTK` bleibt als öffentliche
    Größe für abgeleitete Rotationen bestehen.
- *Gegenthese 1:* Die Restzeit der Gruppe zählt Gegner, die noch niemand schlägt, und überschätzt so die Restzeit eines
  Bosses, der allein fällt, während Adds stehen bleiben. Hingenommen: Solange Adds stehen, gibt es etwas zu treffen –
  die Frage der Sperre. *Gegenthese 2:* Gegner im Kampf außer Reichweite zählen mit. Gezählt wird nur, wer in der
  Gegnerliste steht (Reichweite und Sicht wie für die Zielwahl). *Gegenthese 3 (ausgeliefert, und nichts ändert sich):*
  Ohne gemessenen Verlust wirkt jede Aktion wie ohne die Regel; bei einer Gruppe aus gleichen Gegnern unter einer Fläche
  liegen Mittel und Restzeit der Gruppe beieinander.
- *Verworfen* (A591): eine LP-Schwelle des stärksten Gegners (Daedalus), ein fester Wert; den Mittelwert behalten und
  nur die Automaton Queen umstellen – sein Fehler träfe weiter jeden anderen Leser.

**Welche Aktion die Restzeit-Sperre trägt, und wo sie nicht gilt** (A1292). Die Sperre hebt eine Abklingzeit für den
nächsten Kampf auf, wenn die Gegner fallen, bevor die Wirkung sich lohnt. Sie gilt für jede Aktion, deren Schwelle über
0 steht, zweimal: für die Gruppe (`IsTimeToKillValid`) und für das einzelne Ziel (`CheckTimeToKill`), damit ein Debuff
nicht auf dem Gegner landet, der als Erster fällt.
- **Auch für Aktionen, die dem Ziel einen Status geben.** Upstream setzte seit e86a2c023 (08.01.2025) die Schwelle jeder
  Aktion mit `TargetStatusProvide` beim Anlegen ihrer Einstellung auf 0, ohne Grund in der Nachricht. Damit stand sie
  bei Mug, Trick Attack, Dokumori, Kunai's Bane, Wildfire und Chain Stratagem (je 10 s) und bei Higanbana (48 s) nie:
  Der Debuff für die nächsten 15 bis 20 s fiel auf ein Rudel, das in 5 s lag, und fehlte dem nächsten; 60 oder 120 s
  Abklingzeit für ein Drittel der Wirkung. In seiner Konfiguration vom 16.12.2026 stehen genau diese Aktionen auf 0,
  jede andere auf ihrem Vorgabewert. Die Vorgabe der Rotation gilt auch hier. Die DoTs außer Higanbana tragen keine Schwelle (0);
  ob sie sich noch lohnen, rechnet „Wahl des DoT-Ziels“.
- **Für jeden Gruppen-Schadensbuff** (A1584). Searing Light und Starry Muse trugen als einzige selbständig gedrückte
  keine Schwelle und fielen auf Gegner, die vor dem ersten verstärkten Treffer lagen. Beide haben jetzt die 10 s der
  übrigen: die Hälfte ihrer 20 s. Radiant Finale trägt absichtlich keine: Es folgt Battle Voice, das
  die Schwelle hat, und eine eigene risse die Folge auseinander, wenn die Restzeit zwischen beiden darunter sinkt.
- **Nicht am letzten Boss.** Am Boss einer Prüfung oder eines Raids für acht und am letzten Boss eines Dungeons folgt
  kein Kampf, für den es etwas aufzuheben gäbe; gegen den Enrage zählt jeder Treffer. Mit der Schwelle ab Werk geht jede
  Aktion mit Abklingzeit dort bis zum letzten GCD (`DataCenter.NoFightFollowsInThisDuty`: Inhaltsart Prüfung oder Raid, kein
  Allianz-Raid, oder Dungeon mit zweitem Limit-Break-Balken; das Ziel ist ein Boss). Ein sterbendes Add hält sie weiter
  zurück, sie wartet auf den Boss. Eine Schwelle, die der Spieler selbst gesetzt hat, gilt überall. Ein Ultimate hat mehrere
  Bosse nacheinander und behält die Sperre, ebenso jeder Boss in der Mitte eines Dungeons.
  - *Woran der letzte Boss eines Dungeons erkannt wird:* Das Spiel gibt der Gruppe den zweiten Limit-Break-Balken beim
    Beginn des Kampfs mit ihm (consolegameswiki, „Limit Break“, wörtlich gelesen 17.12.2026). *Verworfen:* das Spielblatt des
    Inhalts, das den Endboss nennt (`InstanceContent`, Spalte BNpcBaseBoss) – es ist nur bei 60 von 104 Dungeons gefüllt
    (xivapi, 23.12.2026). Bleibt der zweite Balken aus, gilt das Verhalten jedes anderen Bosses.
- **Verlangt die Rotation die Aktion ohne Sperre** (`skipTTKCheck`), gilt auch die Prüfung am einzelnen Ziel nicht; sonst
  sperrte sie, was die Rotation eben freigab (Higanbana auf einem Boss).
- **Was an der zurückgehaltenen Aktion hängt, wartet mit** (`HeldForTheNextFight`): Beim Ninja fallen Suiton und Kassatsu
  für ein Fenster, das nicht kommt, nicht (Konzept 14, „Ninja: das Fenster um Kunai's Bane“); beim Samurai wartet Meikyo
  nicht auf ein Higanbana, das nicht geht (Konzept 01, „Meikyo Shisui und Higanbana“).
- **Gespeicherte Werte:** Eine Einstellung merkt sich die Vorgabe, aus der sie stammt. Ändert sich die Vorgabe, folgt der
  Wert nur, wenn er noch der alten Vorgabe entspricht; einen selbst gewählten überschreibt sie nicht. Das gilt für die
  Schwelle, die Zielzahl und die Auffrischung gleich. Eine Schwelle 0 aus der Zeit der Nullung wird einmal zur Vorgabe:
  Ob der Spieler sie wollte, ist ihr nicht anzusehen, und sie war bei jedem 0. Bekommt eine Aktion erst später eine Schwelle
  (Searing Light, Starry Muse), nennt sie ihre frühere Vorgabe (`TimeToKillBefore`): Eine Einstellung ohne Vermerk – ein
  Job, der seit der Einführung des Vermerks nicht geladen war – gilt dann als diese und übernimmt die Schwelle (A1584).
- *Optionen:* (0) Nullvariante: der Debuff verfällt auf jedem fallenden Rudel. (1) Nullung streichen, sonst nichts:
  verworfen, weil die sechs Debuffs dann am Ende eines Raids fehlten, wo sie bisher gingen. (2) Gewählt. (3) Die Sperre
  in jeder Rotation einzeln: verworfen, eine Regel für alle Jobs gehört an eine Stelle.
- *Bilanz:* Besser wird jedes Rudel, das nach einem fallenden kommt: ein ganzes Fenster statt eines Drittels. Schlechter:
  Am letzten Boss eines Dungeons, an dem der zweite Limit-Break-Balken ausbleibt, bleibt ein Debuff in den letzten 10 s liegen, obwohl nichts
  folgt. Das kostet höchstens 10 % eines Schadens von unter 10 s, und nur wenn die Abklingzeit gerade
  dort endet. Eine zu kurze Schätzung hält ihn auf dem Rudel zurück; dann steht er für das nächste bereit.
- *Falsifikation:* (1) *Kein Defekt, die Nullung war Absicht:* Dann trügen die sieben Aktionen in ihren Rotationen keine
  Schwelle; Upstream setzte sie dort danach selbst. (2) *Option falsch, der Debuff geht zu selten:* Zu Beginn eines Pulls
  ist die Restzeit unbekannt und sperrt nichts; über 10 s sperrt sie nichts. (3) *Ausgeliefert, und nichts ändert sich:*
  Ohne die Übernahme bliebe die gespeicherte 0 stehen; deshalb wird sie einmal ersetzt.

**„Bereit in n Sekunden“ zählt ab jetzt oder ab dem nächsten GCD** (A1584). `WillHaveOneCharge(n)` antwortet ab dem
nächsten GCD: Die Fähigkeit ist bereit, wenn ihre Restzeit höchstens n und den Rest des laufenden GCDs beträgt. Eine
Spanne, die selbst ab jetzt zählt – der Rest des GCDs, ein laufender Status, die Zeit bis zu einem
Treffer –, fragt `ReadyWithin(n)`; sonst zählt der Rest des GCDs doppelt, und die Antwort ist bis zu 2,5 s zu günstig.
Betroffen waren: der Platz vor der Demi (Beschwörer), die Unverwundbarkeit und jede angekündigte Abwehr, die bis zum
letzten GCD vor dem Tankbuster zurück sein muss, der Fernangriff des Tanks, der auf Provoke wartet,
Kassatsu, das auf Trick Attack wartet, und der Gruppen-HoT, der eine Reinigung ersetzt.

**Die korrigierte Restzeit der Gruppe** (A1228). Kurz vor dem Fall ist die Restzeit der Gruppe zu lang: Die Rate ist eine
Gerade über die LP-Anteile der letzten 30 s und trägt die langsameren Abschnitte davor – Wirkphasen des Bosses, Phasen ohne
Treffer, den schwächeren Anfang –, während der Schaden am Ende in großen Treffern fällt.
- **Befund** (Modell über seine ACT-Mitschnitte vom 01. bis 16.12.2026: 2.134 Gegner über
  5.000 LP, deren LP 0 erreichen, LP aus Zeile 37 im Sekundentakt, Rate und Korrekturfaktor gerechnet wie in RSR): Bei 1
  bis 8 s wirklicher Restzeit sagt die unkorrigierte Restzeit im Median das 1,28- bis 1,49-Fache der wirklichen voraus,
  die je Gegner mit seinem Faktor korrigierte (Konzept 08, „Die Schätzung prüft sich selbst“: wie schnell seine LP
  wirklich fielen, gemessen an der Vorhersage eine Sekunde vorher) das 0,86- bis 0,94-Fache. In den elf Endkämpfen von
  Brett 3 öffnete ein Fenster von zwei GCDs (ein Heilgegenstand im Crucible) mit der unkorrigierten Restzeit in fünf
  erst unter 1 s vor dem Fall, mit der korrigierten in einem. Im Spiel am 13.12.2026: zweimal ging der letzte Trank bei
  vorhergesagten 3,6 s, der Kampf endete 0,02 und 0,09 s danach (Spur gegen Mitschnitt, die Uhren 1,7 s versetzt), die
  Heilung kam nicht mehr an.
- **Regel:** `DataCenter.PackTimeToKillCorrected` teilt die LP aller Gegner der Gruppe durch ihren gemeinsamen Verlust
  je Sekunde, jeder mit dem Korrekturfaktor seiner Vorhersage (`GetTtkBias`) multipliziert. Bekannt, wenn die
  Restzeit der Gruppe bekannt ist. Ein Gegner ohne gemessenen Faktor zählt mit 1.
- **Welcher Leser welche Restzeit liest, entscheidet die Richtung, in der sein Irrtum schadet:**
  - *Wer vor dem Fall handeln muss* – zu spät geht die Wirkung ganz verloren, zu früh kostet sie wenig –, liest die
    korrigierte: die Endfenster der Gegenstände im Crucible (Konzept 21, *Vorlauf des Auffüllens*, *Gemeinsames
    Endfenster*, *Unversehrte Bestien*) und Queen Overdrive im letzten GCD vor dem Fall der Gruppe (Konzept 01, MCH).
    Alle fragen nach dem Ende in wenigen GCDs, dem Bereich, in dem der Befund gilt.
  - *Wer aus einem langen Rest Sicherheit zieht*, liest die unkorrigierte, weil sie im Median die längere ist und eine zu
    kurze dort Leben kostet: der heilende Begleiter bleibt, bis Entlastung kommt, und ein heilender Begleiter kommt,
    solange du vorher fielest (Konzept 01, BST, „Entlastung“); die Bereitschaft der Unverwundbarkeit; `IsLongerThan`
    mit der Heilsperre am Kampfende. Ebenso Schlussstich vor dem Fall der Gruppe (A624): Er vergleicht mit Abklingzeiten
    von mehreren zehn Sekunden, und eine zu kurze Restzeit ließe dich dort ohne Begleiter und seine Deckung kämpfen.
  - *Die Sperren „lebt länger als“* (die Restzeit-Sperre jeder Aktion, Doton, Flamethrower, das Halten der Äxte) lesen
    die unkorrigierte. Außerhalb des Crucible trifft die korrigierte bei 8 bis 30 s im Median zwar genauer (0,92 bis 0,96
    gegen 1,36 bis 1,47; im Crucible umgekehrt 0,71 gegen 1,07 bis 1,10), aber nicht der Median entscheidet, sondern was
    ein Irrtum kostet: Eine zu lange Restzeit verliert den Rest der Wirkung nach dem Fall, eine zu kurze hält eine bereite
    Aktion über mehrere Sekunden auf einem Rudel zurück, das noch lange lebt, und die korrigierte streut stärker nach
    unten. Durchgespielt an 27 Mitschnitten vom Dezember 2026 (die Aktion geht, sobald sie bereit ist und die Sperre sie
    lässt; gezählt sind die Sekunden ihrer Wirkung auf lebende Gegner; 95-%-Spanne über die Gebiete), korrigiert gegen
    unkorrigiert:

    | Schwelle / Wirkung / Abklingzeit | außerhalb des Crucible | im Crucible |
    |---|---|---|
    | 10 / 20 / 120 s | +0,5 % (−0,1 bis +1,2) | −0,6 % (−1,6 bis +0,4) |
    | 10 / 15 / 60 s | −0,1 % (−0,6 bis +0,3) | −3,6 % (−5,2 bis −2,2) |
    | 16 / 15 / 60 s | −0,1 % (−0,8 bis +0,5) | −6,4 % (−8,6 bis −4,4) |
    | 16 / 16 / 20 s | −1,8 % (−2,6 bis −1,0) | −7,1 % (−8,4 bis −5,7) |
    | 20 / 20 / 30 s | −2,6 % (−3,8 bis −1,5) | −6,4 % (−8,6 bis −4,5) |

    Die korrigierte gewinnt nirgends gesichert und verliert bei kurzer Abklingzeit. Doton auf zwei und mehr Gegner (80
    Potenz je Treffer über 18 s gegen Katon mit 350): Der Gewinn über Katon ist mit der unkorrigierten bei jedem
    Gleichstand zwischen 11 und 15 s Restzeit größer (außerhalb des Crucible um 15 bis 16 %, im Crucible um 41 bis 47 %).
    *Grenze:* 21 % der Sekunden zählen nicht, weil ein Gegner des Rudels im Mitschnitt nie auf 0 fiel (Wipe, verschwunden).
- *Preis:* Die korrigierte streut stärker nach unten: In einem von zehn Takten bei 1 bis 8 s sagt sie weniger als die
  Hälfte der wirklichen Restzeit (10-%-Quantil 0,26 bis 0,47, die unkorrigierte 0,46 bis 0,69). Ein Endfenster öffnet
  dann früher; in drei der elf Endkämpfe mehr als einen GCD früher als nötig. Ohne Gegenstandsbonus kostet das einen
  Gegenstand, den nach dem Kampf nichts mehr braucht, und ein Treffer danach senkt die aufgefüllten LP wieder; unter
  einem Bonus wiegt die gemessene Ankunftsquote (Konzept 21, „Gegen einen erhaltenen Gegenstandsbonus“). Queen
  Overdrive einen GCD zu früh kostet die letzten Angriffe der Automaton Queen; zu spät kostete den Abschluss ganz.
- *Optionen:* (0) Nullvariante: Endfenster öffnen zu spät, Folge unter *Befund*. (1) Die korrigierte für jeden Leser:
  verworfen, weil die Sicherheitsleser dann eine zu kurze Entlastung läsen und die Sperren im Crucible schlechter würden.
  (2) Gewählt: die korrigierte für die Leser, die vor dem Fall handeln müssen. (3) Ein eigener, je Brett aus dem
  Kampfende gelernter Faktor: verworfen, weil er die vorhandene Korrektur doppelt, die sich je Gegner jede Sekunde
  nachsteuert und ab dem ersten Kampf wirkt; ein eigener Faktor bräuchte erst Läufe. (4) Ein fester Zuschlag auf die
  Fenster: ein fester Wert ohne Herleitung (`code.md`, „Keine festen Werte“). (5) Der größte Fall eines Gegners im
  Gebiet über die Spanne des Fensters (`TimeToKillTracker.AreaFall`): beantwortet „kann der Kampf so schnell enden“
  über alle Gegner des Gebiets, den Tötungsstoß der Adds eingeschlossen, nicht „wann endet dieser“; nicht gemessen,
  verworfen, weil er über das Ende dieses Kampfs nichts sagt.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt durch den Befund und die zwei Läufe vom 13.12.2026. (2) *Option falsch –
  ein großer Treffer setzt den Faktor auf 4 und die Restzeit auf ein Viertel:* Der Fall liegt im Modell, das den Faktor
  wie RSR rechnet; der Median bleibt 0,86 bis 0,94. *Das Modell ist nicht RSR:* Es tastet die LP aus den Netzzeilen ab,
  RSR die LP im Speicher, beide im Sekundentakt; an den vier Endheilungen vom 13.12.2026 lag die unkorrigierte Restzeit
  des Modells bei 4,3, 6,2, rund 5 und 1,7 s gegen 3,6, 3,6, 7,1 und 4,5 s in der Spur – gleiche Größenordnung, die
  Abtastung verschiebt den Zeitpunkt um bis zu eine Sekunde. Tragende Annahme, geprüft im nächsten Lauf (Vorhersage
  in A1228). (3) *Ausgeliefert, und nichts ändert sich:* Bleibt der Faktor der Endgegner nahe 1, sind beide gleich, und
  die Endfenster öffnen wie bisher; die Spurzeile der Gegenstände nennt deshalb beide Werte.

### Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet

`CustomRotation.HoldCostsUse` (A464). The Balance stellt die Frage beim Rotmagier
(„Align with Embolden only if you're sure you won't lose a use") und beim Beschwörer
(„Will I lose a use of a demi-primal by delaying?"). Die Prüfung gilt für jeden Job: Passen nach dem Warten weniger
Einsätze der Abklingzeit in die Zeit bis zum Tod des Ziels als ohne, kostet das Warten einen. Gelesen wird die
korrigierte Zeit bis zum Tod (Konzept 08, „Der Grenzwert gilt für den gesamten Schadenseingang“) des Gegners, den RSR
angreift (`HostileTarget`), nicht des Ziels im Spiel: Beim Heiler steht dort oft das Gruppenmitglied, das er zuletzt
geheilt hat, und ohne Gegner gälte jedes Warten als kostenlos. Kämpfen mehrere Gegner, zählt die Zeit bis zum Fall des letzten
(`DataCenter.PackTimeToKillCorrected`, „Das Ende der Gruppe“), denn so lange geht der Kampf weiter: Ein Rudel, das in 20 s fällt, hält keine Abklingzeit
für einen Burst in 60 s zurück. Die längste Einzelschätzung trüge dort nicht: Ein noch unberührter Gegner hat keine, und der nächste im Rudel fällt schneller, sobald alle auf ihn schlagen. Ohne Messung – ein Boss vor dem ersten Schaden, eine Phase, in
der er nicht fällt – wartet die Abklingzeit auf den Buff. Leser: Manafication beim Rotmagier, die Abklingzeiten vor der
Mondflöte beim Blaumagier, die eigenen Verstärker vor einer Pause (K1) und Phantom Aim („Ein Verstärker, der ihm folgt:
Phantom Aim“).
- *Wo gehalten wird* (Reborn-Rotationen, erhoben am 30.10.2026): Fast alle Halteregeln warten nur, solange der Buff
  bereit, aber noch nicht gedrückt ist (Flourish vor Technical Step), oder ihre
  Abklingzeit teilt die des Buffs (Lance Charge 60 s zu Battle Litany 120 s, Gnashing Fang 30 s zu No Mercy 60 s); dann
  verschiebt das Warten nichts auf Dauer. Andere halten eine Ressource statt einer Abklingzeit (Ninki, Heat, Soul,
  Shroud, Karten); für sie zählt das Überlaufen und das Kampfende („K2 – Kampfende: Grundlagen“, *Gesparte Leisten*), nicht
  der Einsatz. Eine Abklingzeit, die bei jedem Warten weiter
  wandert, hat nur der Rotmagier: Manafication mit 110 s auf Embolden mit 120 s. Empyreal Arrow wartet nicht auf Raging
  Strikes (Konzept 01, „Empyreal Arrow auf Abklingzeit“): Mit 15 s Abklingzeit kostet fast jedes Warten einen Einsatz.
- *Ladungen, die voll stehen* (`CustomRotation.HoldCapsCharges`, A604): Wartet eine Aktion mit mehreren Ladungen, lädt
  sie nicht weiter, sobald alle voll sind; jede Sekunde dort ist verlorene Abklingzeit und schiebt jeden späteren
  Einsatz nach hinten. Sie wartet deshalb nur, solange ihre Ladungen bis zum Ende des Wartens nicht voll stünden; sonst
  geht eine jetzt, und die nächste ist zum Buff wieder da. Lange hält so nur der Pictomancer: Striking Muse (zwei
  Ladungen zu 60 s, Merkmal 540, Spielblätter über xivapi, 06.11.2026) bis zu 60 s auf Starry Muse (Scenic Muse 120 s).
  In langen Kämpfen steht die zweite Ladung genau zu Starry Muse voll; kommt Starry Muse später – eine Phase ohne Ziel,
  der Burst aus –, verlor sie bis dahin Abklingzeit. Mit dem Burst aus wirkt RSR Starry Muse nie; Scenic Muse steht dann
  bereit, und das Warten auf sie gilt als endlos: Striking Muse geht, sobald die Ladungen voll stünden, statt unbegrenzt
  zu warten. Der Preis der Regel: Ein Hammer-Kombo fällt dann außerhalb von Starry Muse (+5 % der Gruppe); eine Sekunde
  mit voller Ladung kostet 1/60 eines Kombos, die Ausrichtung bringt 5 % davon – ab drei Sekunden überwiegt der Verlust
  (Rechnung aus diesen Werten). Die übrigen Halteregeln mit Frist betreffen Aktionen mit einer Ladung (Lance Charge,
  Swiftcast) oder eine Ressource (Bhavacakra, Lord of Crowns), erhoben am 06.11.2026. Nicht darin: Meikyo Shisui
  (Samurai, zwei Ladungen zu 55 s), der seit A962 auf Higanbana auf dem Ziel wartet; seine Lage ohne Higanbana steht in
  Konzept 01, SAM, „Meikyo Shisui und Higanbana“, offen.
- *Optionen zu den vollen Ladungen* (A604): die Nullvariante – warten, bis der Buff kommt; mit dem Burst aus fiel
  Striking Muse so nie; Striking Muse auf Abklingzeit (Daedalus, ohne Gruppen-Burst) – verliert die +5 % auf jedes Kombo
  auch dort, wo das Warten nichts kostet; halten, solange die Ladungen bis zum Ende des Wartens nicht voll stünden,
  gewählt. *Gegenthesen:* *Kein Defekt* – mit dem Burst aus fiel Striking Muse nie; mit dem Burst an verliert der
  Gleichtakt nichts, der Defekt liegt außerhalb. *Option falsch* – ohne die Ausrichtung auf Starry Muse verliert ein
  Kombo 5 %; das trifft nur das eine, das sonst Abklingzeit verlöre. *Ausgeliefert, und nichts ändert sich* – im
  Gleichtakt langer Kämpfe; gewollt.
- *Leser beim Rotmagier:* Konzept 01, RDM, „Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet“.

### K1 – Pausen: Grundlagen

*Stand:* gebaut (A914, A1466, A1468, A1470, A1760); im Spiel nicht beobachtet. Verworfen: Halten nach der Uhr der Gruppe ohne Pause (K3, „Gemessen: Warten auf die Uhr verworfen“).

- *Der Burst-Schalter ist kein Hebel.* `IsBurst` (`AutoStatus.Burst`, in `StateUpdater` gesetzt, solange
  „Burst automatically" an ist) gibt in vielen Rotationen den Burstbeginn frei (Technical Step, Devilment, Embolden,
  Divination, Brotherhood, Starry Muse, Arcane Circle, Serpent's Ire). Er sperrt alle Burst-Aktionen zugleich und kennt
  keine Dauer; vor einer Pause soll nur warten, wessen Fenster in sie hineinreicht (t < d je Aktion). Als
  „im Fenster verbrauchen" liest ihn nur der Astrologe bei Astral Draw (`usedUp: IsBurst`), ohne Wirkung, weil Astral
  Draw keine Ladungen hat.
- *Der allgemeine Ort:* `BasicCheck` prüft jede Aktion. Ein Verstärker ist erkennbar an seinem eigenen englischen
  Wirktext oder dem seines Status (*Was ein Fenster ist*), seine Dauer am Wirktext
  der Aktion („Duration: 20s"), sein Takt an der Abklingzeit. Eine Prüfung dort deckt alle Jobs ohne eine Zeile in den
  Rotationen.
- *Die Rechnung (A1466, A1468, `DowntimeHold`):* Beide Wahlen werden bis zum Fall des Ziels durchgespielt, jetzt drücken
  und bis zum Ende der Pause halten; gehalten wird, wenn das mehr Schaden gibt. Die Uhr ist die Echtzeit: Das Ziel
  verliert in der Pause keine LP, sein Fall rückt um ihre Länge nach hinten (`GetCorrectedTTK` enthält eine kommende Pause
  nicht, weil es die LP durch den gemessenen Verlust teilt); die Abklingzeit läuft weiter. Fällt ein Einsatz in die
  Pause, liegt er an ihrem Ende. Gezählt wird in Sekunden des eigenen Schadens außerhalb eines Fensters, je Einsatz:
  - die Zeit des Fensters, in der das Ziel getroffen werden kann, mal dem Anteil des Verstärkers und mal dem Schaden, der
    in ihm liegt. Im eigenen Fenster liegt der Burst, ein *Überschuss* über den gewöhnlichen Schaden: gemessen 0,29 bis
    1,09, im Median 0,65 (zwölf Verstärker, 27 Mitschnitte, Schaden je Sekunde im Fenster gegen den in der Minute davor und
    danach, der eigene Verstärker herausgerechnet, 24.12.2026; fremde Buffs im Fenster sind darin enthalten, der Wert liegt
    also etwas zu hoch). Erreicht der Verstärker die Gruppe, zählt jedes weitere lebende Mitglied mit, und dessen
    Überschuss dort, wo die Raidbuffs der anderen liegen;
  - der Burst selbst: Er geht mit dem Verstärker. Fällt ein Einsatz des Verstärkers aus, fällt auch er aus;
  - jeder Raidbuff eines anderen über dem Fenster, mit seinem Anteil am Schaden, am Burst und am Verstärker. Zählte nur
    die Verstärkerzeit, wöge ein Raidbuff je nach Job drei- bis elfmal zu wenig, und die Regel hielte in der Gruppe zu oft.
- *Der Fall des Ziels ist eine Spanne, kein Zeitpunkt* (A1715, A1760). Ob Halten gewinnt, hängt daran, wie viele Einsätze bis zum Fall noch kommen, und die
  Schätzung der Restzeit trifft nur in der Hälfte der Fälle auf 30 % genau (*Tragende Annahmen* unter F). Beide Wahlen werden deshalb
  für 17 Restzeiten zwischen der Hälfte und dem Zweieinhalbfachen der Schätzung gerechnet und gemittelt; gehalten wird, wenn das
  Mittel gewinnt. So weit liegt der Fall wirklich: zwischen 0,4 und 2,7 der Schätzung in acht von zehn Messwerten, öfter später als früher. Ist der Fall unbekannt, gilt dieselbe Rechnung über Kämpfe, die noch 1 bis 10 Minuten dauern (*Ohne Messung*).
  Verlust je Pause gegen die bessere Wahl, in Sekunden eigenen Schadens, mit dem gemessenen Schätzfehler (Raster unten):

  | Regel | allein | in der Gruppe |
  |---|---|---|
  | ein geschätzter Zeitpunkt | 1,75 | 0,67 |
  | nie halten | 1,01 | 0,22 |
  | immer halten | 5,74 | 11,88 |
  | gemittelt über die Hälfte bis zum Anderthalbfachen | 0,75 | 0,23 |
  | gemittelt über die Hälfte bis zum Zweieinhalbfachen (gebaut) | 0,73 | 0,18 |
  | gemittelt über die gemessenen Quantile | 0,78 | 0,21 |

  *Im Kampf:* Der Boss ist auf 50 s geschätzt, in 8 s verschwindet er für 15 s; der Verstärker dauert 20 s und kommt alle 60 s. Stimmt die Schätzung,
  deckt Halten 20 s am Ziel, sofort Drücken 8 und nach 60 s noch 5. Lebt der Boss 18 s länger, sind es 20 gegen 28. Mehr als das
  Anderthalbfache lebt er bei einer Schätzung von 30 bis 60 s in 37 % der Messwerte.
  *Verworfen:* die Spanne bis zum Anderthalbfachen – in der Gruppe verliert sie mehr als gar kein Halten, außer Reichweite und beim Tanz mehr
  als die längere; die gemessenen Quantile – sie gewinnen nichts und brächten eine Zahlentabelle in den Code, die mit jeder Änderung an der Schätzung veraltet;
  *nie halten* – verliert allein und in der Gruppe mehr und verschenkt das letzte Fenster vor einem sicheren Ende; weniger als
  17 Stützstellen – fünf liegen so weit auseinander wie ganze Abklingzeiten und verfehlen den Wechsel der Einsatzzahl.
  *Gegenthese:* „Die Rechnung gewinnt 0,04 bis 0,28 s je Pause gegen gar keine Regel; das trägt den Aufwand nicht.“ Die Rechnung steht
  schon und braucht nur die Schleife; ohne sie schadet die Regel, und ihr Rückbau kostete die Fälle, in denen Halten sicher gewinnt
  (Pause im ersten GCD, kein späteres Fenster). Der Preis sind 17 statt einer Rechnung je Entscheidung, nur solange eine Pause im
  Fenster liegt.
- *Der eigene Anteil* kommt aus dem Wirktext der Aktion, auf dieselbe Weise wie der eines Raidbuffs; Kunai's Bane und
  Trick Attack nennen ihn als Schaden, den du dem Ziel zufügst, Devilment Kritrate und Direkttrefferrate zugleich, beide
  zählen. *Vereinfacht:* Devilment gilt als Verstärker nur für den Tänzer, obwohl er auch den Partner erreicht; der
  Partner zählte ein Mitglied, der Raidbuffteil bliebe gleich.
- *Ein Wert für den Überschuss statt einer Messung je Job:* Über ein Raster aus Verstärkern (3 bis 25 %, für sich oder die
  Gruppe), Überschuss, Raidbuffs, Abklingzeit, Pause und *bekanntem* Rest des Kampfes verliert die Regel mit dem Median 0,066 s
  eigenen Schaden je Pause gegen die bessere Wahl, mit dem wahren Wert des Jobs 0,057 s, ohne Überschuss 0,630 s, mit der
  festen Grenze „ein GCD“ 0,685 s (`burst_downtime_model.py`). Eine Messung im Kampf brächte also 0,009 s und brauchte erst
  zwei Fenster; sie entfällt.
- *Die Raidbuffs der anderen* kommen aus `GroupBurstWatch`: je Buff der Anteil und die Dauer aus dem Wirktext seiner
  Aktion, der letzte Einsatz und die Abklingzeit. Ein Buff auf den Schaden zählt mit seinem Prozentwert, einer auf die
  Direkttrefferrate mit einem Viertel (ein Direkttreffer macht das 1,25-Fache), einer auf die Kritrate mit dem
  kleinsten Aufschlag eines kritischen Treffers, 40 % (der wirkliche Aufschlag hängt an den Werten des Spielers und liegt
  darüber; die Entscheidung kippt daran selten, weil sie an der Summe aller Buffs hängt). Hängt der Prozentwert an
  Coda oder Schritten, gilt der höchste. Ist die Abklingzeit noch nicht gemessen (Komplexes Finale vor seinem zweiten
  Einsatz), gilt die des eigenen Verstärkers. Ein Buff, der mehr als einen GCD überfällig ist, wird gehalten oder kommt
  nicht: er zählt ab dem Ende der Pause.
- *Allein* heißt: Kein anderes Mitglied hat in diesem Kampf einen Raidbuff gesetzt. Dann gibt es nichts, wogegen Halten
  verschiebt, auch in einer vollen Gruppe und mit Begleitern (Trust, Duty Support), gleich ob sie Raidbuffs setzen: Tun sie
  es, sieht `GroupBurstWatch` es. Eine Zählung der Mitglieder kommt nicht vor.
- *Gegenthese 1 – Halten verschiebt jedes spätere Fenster gegen die Gruppe: trägt, und die Rechnung enthält sie.* Drückt
  die Gruppe bei Abklingzeit, kostet jedes spätere Fenster neben ihren Raidbuffs mehr, als das eine jetzt gewinnt.
  Anteil der Lagen, in denen Halten gewinnt, nach der Zahl der späteren eigenen Fenster bis zum Fall (Rest des Kampfes gleich
  verteilt von 20 bis 450 s):

  | Spätere Fenster | Gruppe, Pause in den ersten 4 s | Gruppe, Pause später | Allein, Pause in den ersten 4 s | Allein, Pause später |
  |---|---|---|---|---|
  | keines | 99 % | 32 % | 100 % | 75 % |
  | eines | 35 % | 8 % | 52 % | 40 % |
  | zwei | 16 % | 3 % | 60 % | 43 % |
  | drei und mehr | 9 % | 1 % | 39 % | 24 % |

  Eine feste Grenze ist deshalb für die meisten Lagen falsch. Alle Lagen sind gleich gewichtet; wie oft sie im
  Spiel vorkommen, ist nicht erhoben.
- *Was ein Fenster ist:* eine Aktion, deren eigener Wirktext den Schaden, den Schaden am Ziel, die Kritrate oder die
  Direkttrefferrate um einen Prozentsatz erhöht (`ActionTooltip.RaisesDamage`), oder die einen Status gibt, dessen englischer Text das
  sagt (`RaisesDamageDealt`, `RaisesDamageTaken`), wenn die Wirkung kürzer ist als ihre Abklingzeit. Der Statustext allein
  reicht nicht (A1474): Die Rotationen nennen bei No Mercy und Devilment keinen Status, bei Fight or Flight und Starry Muse
  nur die Nebenwirkungen, und Kunai's Bane und Trick Attack beschreiben ihren Schaden anders. Diese sechs galten nicht als
  Fenster; bei Revolverklinge, Paladin, Tänzer, Ninja und Piktomant wartete nichts vor einer Pause, und Ladungen vor dem
  Tod des Bosses richteten sich nach der gemessenen Burstuhr statt nach dem eigenen Fenster. *Zusammen bleiben:*
  - *Bloodfest wartet mit No Mercy:* No Mercy geht ab Stufe 100 nur unter Bloodfest (30 s); ginge Bloodfest vor der Pause
    allein, fehlte No Mercy danach bis zum nächsten Bloodfest, eine Minute lang;
  - *Devilment wartet nicht, solange das eigene Komplexe Finale liegt:* Beide sind ein Burst, und das Finale läuft nach 20 s ab;
  - *Kunai's Bane* braucht Shadow Walker (20 s). Dauert die Pause länger, wirkt der Ninja danach noch einmal Suiton; das kostet rund 160
    Potenz (Suiton 580 statt Raiton 740) gegen ein Fenster von 10 % über 15 s mit seinem Burst.

  *Nicht gehalten* wird, was denselben Text trägt und kein Fenster ist:
  - ein Dauerverstärker, der nie ablaufen soll (Disembowel und Spiral Blow, Storm's Eye, Hunter's Sting, Darkside, das
    Einfache Finale): Seine Aktion kommt öfter, als er dauert; zurückgehalten fehlt ein GCD, und die Kombination
    stockt;
  - ein Finale: Der Tanz läuft schon und verfällt nach 15 s; seine Aktion hat keine eigene lange Abklingzeit;
  - die drei Lieder des Barden: Ihr Wert ist das Repertoire, das im Kampf alle 3 s kommen kann, und sie lösen einander
    ab; zurückgehalten liefe bis zu 45 s keines.
- *Was mitwartet:* der ganze Burst. Ginge er, während der Verstärker wartet, kostete das im Mittel 1,42 s eigenen Schaden
  je Pause, im schlimmsten Fall 5,98 s (Modell). Drei Wege decken ihn:
  - was die Rotation an den Status des Verstärkers bindet, wartet von selbst;
  - was sie an seine nahe Abklingzeit bindet, wartet, weil `WillHaveOneCharge` für einen wartenden Verstärker das Ende
    der Pause als seinen nächsten Zeitpunkt nennt. Liegt es weiter weg, als die Rotation sonst spart, gibt sie die
    Leiste frei, wie bei jeder langen Abklingzeit;
  - jede Aktion mit Schaden, einer Ladung und mindestens der Abklingzeit des Verstärkers wartet mit, wenn sie das bis zum Fall
    des Ziels nichts kostet: Gezählt werden ihre Einsätze, jeder unter dem Fenster des Verstärkers um dessen Anteil mehr, im
    Mittel über dieselbe Spanne des Falls. Verlust je Pause gegen die bessere Wahl, in Einsätzen der Aktion, mit dem gemessenen
    Schätzfehler (Verstärker 5 bis 25 %, Abklingzeiten 60 bis 120 s, Pausen 8 bis 60 s; 01.01.2027): immer mitwarten 0,30, nie
    0,22, nach einem geschätzten Zeitpunkt ohne den Anteil 0,19, mit dem Mittel 0,10. Auch bei gleicher Abklingzeit kippt „immer“:
    Ein verlorener Einsatz wiegt mehr als 5 bis 25 % auf die übrigen.

  *Die Tinktur wartet mit (A1477):* Manche Rotationen trinken bis zu 5 s vor ihrem Verstärker. Kommt ein eigenes Fenster (auch der Tanz) zurück, solange
  die Tinktur wirkte (30 s), und wartet es nach derselben Rechnung auf das Ende der Pause, wartet die Tinktur auch, außer ein eigenes Fenster liegt
  schon. Sonst liefe sie in der Pause ab, und der Burst danach hätte keine: 10 % mehr Hauptwert über 30 s, frühestens nach 270 s wieder. Spurzeile
  „tincture held: … the burst waits for the end of a pause“.

  Aktionen mit kürzerer Abklingzeit und mit mehreren Ladungen gehen weiter, soweit die Rotation sie nicht selbst an den
  Verstärker bindet. Bindet sie die Aktion daran, dass er *zuerst* geht (`WaitsFor` ohne Vorlauf: Blasting Zone auf No Mercy, Circle of Scorn und
  Expiacion auf Fight or Flight und Imperator, Sidewinder auf Raging Strikes, Jump auf Lance Charge, High Jump auf Geirskogul), ruht das
  Warten, solange er noch mehr als einen vollen GCD zurückgehalten wird (`DowntimeHold.LongHeld`, A1673).
  *Im Kampf:* In 5 s verschwindet der Boss für 10 s, No Mercy wartet darauf. Blasting Zone (800, 30 s) geht jetzt und in 30 s wieder, dann noch unter
  dem No Mercy nach der Pause; ihre Abklingzeit läuft in der Pause. Wartete sie mit, fielen alle ihre Einsätze 15 s später, im Mittel
  ein halber Einsatz weniger im Kampf. *Preis:* Fällt der zweite Einsatz knapp hinter das Fenster, verliert er den Verstärker (No Mercy
  20 %, 160 Potenz) gegen den gewonnenen halben Einsatz (400). *Ein GCD als Grenze:* Außer Reichweite hält RSR einen Verstärker je Bild für höchstens einen
  GCD zurück; dafür löst sich nichts. Beim Schnitter galt Arcane Circle zusätzlich als nah, sobald seine Abklingzeit nicht läuft; diese
  zweite Frage sagt außerhalb einer Pause dasselbe wie die erste und entfällt, sonst ginge Enshroud unverstärkt vor der
  Pause.
- *Zwei eigene Verstärker:* Liegt schon einer dieses Bursts (seine Abklingzeit läuft kürzer, als er wirkt), wartet keiner
  mehr. Sonst blieben beide für den Rest des Kampfes getrennt.
- *Außer Reichweite (A1470):* Steht im Kampf kein Gegner in der Reichweite des Jobs (3 Yalm für Tanks und Nahkämpfer, sonst
  25), ist das für den Verstärker eine Pause, die jetzt läuft und deren Ende unbekannt ist. Dieselbe Rechnung entscheidet,
  jeden Augenblick neu, mit einer Pause von einem GCD: Ob Warten gewinnt, hängt nicht an seiner Länge – Gewinn und Preis
  wachsen beide mit ihr –, sondern an der Zahl der späteren Fenster und den Raidbuffs; kostet der nächste GCD einen
  Einsatz, kippt sie. Steht noch ein Gegner in 25 Yalm, ist die Pause nur die eigene: Die anderen treffen weiter, ihre
  Raidbuffs kommen in ihrem Takt, und das Ziel fällt ohne Aufschub. Ein Verstärker für die ganze Gruppe wartet deshalb seltener
  als einer nur für den Spieler.
  - *Im Kampf:* Ein Nahkämpfer, der vor einer Mechanik wegläuft, zündet allein und vor dem letzten Fenster erst, wenn er
    wieder am Gegner steht; neben starken Raidbuffs mit langem Restkampf sofort.
  - *Modell* (`burst_downtime_model.py`, Weg 1 bis 15 s, sonst das Raster oben): je Fall verliert sofort Drücken 0,620 s eigenen Schaden
    gegen die bessere Wahl, Warten bis zur Reichweite 2,371 s, die Rechnung bei bekanntem Fall 0,004 s. Mit dem gemessenen Schätzfehler verliert
    (allein / in der Gruppe) sofort Drücken 1,02 / 0,46 s, der eine geschätzte Wert 0,98 / 0,49 s, das Mittel der Spanne 0,62 / 0,30 s.
  - *Wie oft* (27 Mitschnitte, Einsätze im Kampf, erster eigener Treffer später als 3 s nach dem Druck, 24.12.2026): Nahkämpfer und
    Tanks 2 bis 4 %, Beschwörer, Rotmagier und Barde 4 bis 5 %, Tänzer 9 %, Piktomant 12 %, Astrologe 21 % (diese drei
    wirken danach oft etwas anderes); seine Figur 0 von 29 als Schnitter, 1 von 56 als Beschwörer. Der Nutzen ist also klein.
  - *Ist der Fall des Ziels unbekannt,* gilt *Ohne Messung* unten.
  - *Falsifikation:* (1) *Kein Defekt* – selten, aber je Fall ein verlorener Teil des Fensters. (2) *Option falsch* – ein
    Sprung schließt den Weg in unter 1 s; dann kostet das Warten ebenso wenig. (3) *Nichts ändert sich* – wo die Rotation
    ihren Verstärker schon an Gegner in Reichweite bindet, stimmt das. *Nicht gelesen* wird, ob BossMod dich gleich wegführt:
    Solange ein Gegner in Reichweite steht, geht der Verstärker. In PvP gilt die Regel nicht: Die Verstärker dort wirken
    rund 6 s und tragen oft Schutz oder Bewegung; geprüft ist das nicht.
- *Der Tanz (A1477):* Die Komplexe Choreographie öffnet ihr Fenster erst mit dem Komplexen Finale, 5,5 s nach dem Druck (Median von 344
  Tänzen in 27 Mitschnitten, 24.12.2026). Sie fällt deshalb unter dieselbe Rechnung, mit dem Fenster des Finales (20 s, 5 % für
  die Gruppe) und Beginn nach dem Tanz: jetzt tanzen gegen nach der Pause tanzen. Beginnt die Pause während des Tanzes,
  wartet das Finale bis zu 14 s auf den Gegner; endet sie vorher, geht der Tanz sofort, denn seine Schritte kosten in der Pause nichts.
  Devilment und Flourish warten mit, weil die Rotation sie an Finale und Abklingzeit bindet. Last Dance geht, solange der Tanz wartet: Es verfällt
  nach 30 s, und die Rotation spart es sonst ab 103 s der Abklingzeit für das Fenster.
  - *Modell* (`burst_downtime_model.py`, Pausen von 8 bis 60 s, Beginn 1 bis 25 s nach dem Druck): je Pause verliert sofort Tanzen 0,748 s eigenen
    Schaden gegen die bessere Wahl, immer Warten 18,1 s, die Rechnung bei bekanntem Fall 0,042 s; sie wartet in 18 % der Fälle. Mit dem gemessenen
    Schätzfehler verliert (allein / in der Gruppe) sofort Tanzen 2,14 / 0,28 s, der eine geschätzte Wert 3,09 / 0,83 s, das Mittel der Spanne
    1,62 / 0,28 s.
  - *Verworfen:* die Komplexe Choreographie allgemein als Fenster führen – ihr Wirktext trägt keinen Verstärker, und die Fragen nach dem
    nächsten eigenen Fenster beantwortet beim Tänzer Devilment mit derselben Abklingzeit; das Ende der Pause als Zeitpunkt des Finales nach dem
    Warten – das gilt nur, wenn der Tanz in der Pause beginnen darf, was die Einstellung für Technical Step ohne Ziel ab Werk
    sperrt. Gerechnet wird mit dem Tanz nach der Pause, also eher gegen das Warten.
  - *Falsifikation:* (1) *Kein Defekt* – ohne Modul mit Pause stimmt das; mit einem läuft sonst der Burst der ganzen Gruppe ins Leere. (2) *Option
    falsch* – das Warten verschiebt jedes spätere Finale gegen die Raidbuffs: Die Rechnung enthält es. (3) *Nichts ändert sich* – außer
    Reichweite, wo Technical Step nach seiner Einstellung ohnehin auf ein Ziel wartet; dort gilt die Regel zur Reichweite nicht. Spurzeile und Vorhersage
    wie bei jedem Verstärker (`downtime-hold-weighed`).
- *Ohne Messung:* Ist der Fall des Ziels noch nicht messbar, mittelt dieselbe Rechnung über Kämpfe, die noch 1 bis 10 Minuten dauern. Allein
  jede Pause zu halten, verlöre dort 6,27 s je Pause gegen die bessere Wahl, nie zu halten 0,92 s, das Mittel 0,82 s; in der Gruppe verlöre Halten vor jeder
  Pause, die vor dem nächsten GCD beginnt, 1,18 s, nie zu halten und das Mittel je 0,11 s. Ohne BossMod-Modul und ohne bekanntes
  Ende der Pause wartet nichts. Die Option „Use BossModReborn's timeline for proactive mitigation“ gilt nach ihrem Text
  der Abwehr und sperrt diese Regel nicht.
- *Gegenthese 2 – Die Gruppe hält ebenfalls:* Halten vor einer Pause ist üblich. Dann deckt sich Halten mit ihr und
  gewinnt immer; die Rechnung nimmt an, dass sie drückt, bis ein Buff mehr als einen GCD überfällig ist. *Preis:* Hält die
  Gruppe und läuft ihr Buff mit dem eigenen zugleich ab, drückt RSR zu früh. Eine Beobachtung, die das vorher wüsste, gibt es
  nicht (K3, „Gemessen: Warten auf die Uhr verworfen“).
- *Gegenthese 3 – Die Zeitleiste stimmt nicht:* Eine falsche Vorhersage kostet ein verschobenes Fenster, nie Sicherheit.
  Pausen nennen in BossModReborn (e12406745) die Module von 37 Kämpfen, vor allem Extreme, Savage und die epischen Raids.
- *Falsifikation:* (1) *Kein Defekt:* In zwölf Spuren (05. bis 22.12.) steht keine Zeile dazu; seine Kämpfe darin haben
  kein Modul mit Pause. Die Regel wirkt also selten, wo sie wirkt aber mit bis zu einem ganzen Fenster: ein Verstärker von
  10 % über 20 s mit seinem Burst sind rund 3 s Schaden des Spielers, unter Raidbuffs mehr. (2) *Option falsch:* Das Modell teilt die Annahme „gleichmäßiger
  Schaden“ mit der Regel. Fällt der Burst in die ersten Sekunden des Fensters, verliert Drücken weniger, als die Zeit
  sagt, und die Regel hält zu oft; wie der Burst im Fenster verteilt liegt, ist nicht gemessen. (3) *Ausgeliefert, und nichts ändert sich:* Erkennt RSR den Verstärker nicht
  oder sagt BossMod keine Pause voraus, wartet nichts. *Tragende Annahme, geprüft durch die Spur:* Der Verstärker geht nach
  der Pause wirklich; Zeile „downtime hold: Name waits - pause in X s for Y s, its window is N s“ mit beiden Summen,
  Vorhersage `downtime-hold-weighed`.

### Der eigene Verstärker spät im GCD

*Stand:* gebaut (A1475, `LateBuff`, `CustomRotation_LateBuff.cs`); im Spiel nicht beobachtet.

*Problem:* Ein Verstärker von 20 s deckt bei 2,42 s GCD acht GCDs, wenn er gleich nach dem GCD fällt, und neun, wenn er erst nach der
Hälfte des GCD fällt: Seine Uhr beginnt mit der Wirkung, und der neunte GCD beginnt dann noch vor ihrem Ende. RSR drückt sofort.

*Grundlagen:*
- The Balance nennt für No Mercy drei Bereiche (Gunbreaker Basic Guide, Stand Patch 7.4, 17.12.2025, wörtlich gelesen 24.12.2026): bei 2,48 bis
  2,50 s früh, bei 2,45 bis 2,47 s abwechselnd, bei 2,40 bis 2,44 s spät.
- Zwischen Druck und Status liegen 0,624 s im Median (No Mercy, Lance Charge, Fight or Flight; 10. bis 90. Hundertstel 0,62 bis 0,67),
  bei Raging Strikes 0,535 s, bei Riddle of Fire 0 s (27 Mitschnitte, 2.514 Einsätze).
- In ununterbrochenen Fenstern stimmt die Zahl der gedeckten GCDs in 110 von 138 Fällen mit der Rechnung aus Landung, Dauer und GCD überein.

*Regel:*
- *Wann es sich lohnt:* Es gibt im GCD einen Augenblick, ab dem ein GCD mehr hineinpasst, er liegt hinter dem frühesten Druck und mindestens 0,1 s
  vor der Mitte des Rests, in dem der Verstärker den nächsten GCD nicht verschiebt; und der Aufschub je Einsatz bleibt unter
  einem halben GCD. Der Aufschub ist die Zeit, um die die Abklingzeit vor derselben Stelle des GCD endet: bei 2,44 s 1,0 s, bei 2,45 s 1,25 s.
- *Was geschieht:* Der Verstärker fällt in der Mitte zwischen diesem Augenblick und dem letzten möglichen Druck. Bis dahin gehen andere Fähigkeiten,
  solange ihre Sperre vor dem letzten Druck endet; danach keine Angriffsfähigkeit mehr. Heilung, Abwehr und Wiederbelebung gehen immer.
- *Für wen:* jeder eigene Verstärker, der nur dir gilt (*Was ein Fenster ist*, K1) und dessen Status auf dir liegt: No Mercy, Fight or Flight,
  Lance Charge, Raging Strikes, Riddle of Fire. Einer für die Gruppe wartet nicht, sonst verschöbe er sich gegen die Raidbuffs
  der anderen. Läuft schon ein anderes eigenes Fenster, wartet er auch nicht.
- *Nicht:* in PvP, ohne laufenden GCD und in einem GCD abweichender Länge (nach einem Finale des Tänzers).
- *Selbstmessung:* Den Verzug zwischen Druck und Status misst RSR bei jedem Einsatz; vor dem ersten geht der Verstärker sofort.

*Modell* (`late_buff_model.py`, GCD 1,90 bis 2,50 s, Abklingzeit 60 und 120 s): In jeder Lage, in der die Regel wartet, gewinnt sie 0,88 bis 0,98 GCDs je
Einsatz. Ein Verstärker von 20 % auf einen GCD sind bei No Mercy rund 90 Potenz je Minute (0,55 %), bei Fight or Flight 0,7 %, bei Lance Charge 0,3 %.

| Option | Wirkung | Urteil |
|---|---|---|
| Nichts ändern | Bei 2,40 bis 2,44 s fehlt in jedem Fenster ein GCD | verworfen |
| Immer spät | Bei 2,46 bis 2,50 s rutscht der Einsatz oft einen GCD weiter; bis 1,4 GCDs Verlust je Einsatz | verworfen |
| Nur für No Mercy, nach den Zahlen des Guides | Dieselbe Lage bleibt bei Paladin, Dragoon und Barde offen; andere Laufzeit, falsche Grenze | verworfen |
| Rechnung aus GCD, Laufzeit, Abklingzeit und gemessenem Verzug | wartet nur, wo es gewinnt | gebaut |

- *Schwächen und Bedrohungen:* Eine zweite Angriffsfähigkeit im selben GCD kann um einen GCD weiterrutschen; sie geht dann im Fenster. Läufst du
  im neunten GCD vom Gegner weg, bringt er nichts; verloren ist dann höchstens der Aufschub, unter einem halben GCD je Einsatz.
- *Falsifikation:* (1) *Kein Defekt:* Bei 2,50 s stimmt das; bei Ausrüstung mit Tempo nicht. (2) *Option falsch:* Der Aufschub könnte am Kampfende
  einen Einsatz kosten; er wächst in zehn Minuten auf höchstens zehnmal einen halben GCD, und das Modell zählt ihn als Anteil eines Einsatzes mit.
  (3) *Nichts ändert sich:* Bei 2,45 bis 2,50 s, bei Riddle of Fire (zwischen 1,93 und 2,00 s GCD passt der Druck nicht mehr) und in jedem ersten Einsatz nach dem
  Start stimmt das. *Tragende Annahme:* Der Druck landet, wo er geplant ist; Zeile „late buff: Name went at … s of the GCD“, Vorhersage `late-buff-covers-one-more`.

### K2 – Kampfende: Grundlagen

*Stand:* gebaut (A916, A1761).

- *Gemessen (gezählt am 19.12.2026 in den Reborn- und Basisrotationen, Bezeichner im Code):* Das nahe Kampfende
  (`IsDying`, Zeit bis zum Tod eines Gegners oder des Rudels, `HoldCostsUse`, `BuffReturnsAfterDeath`) lesen SMN, BST,
  BLU, MCH, RPR, SCH, GNB, RDM, SAM und VPR, dazu Phantom Aim; die übrigen nicht. Unter den fremden Rotationen lesen es
  BeirutaSCH, BeirutaWHM, BeirutaPCT, RabbsBLM, ChurinMNK und ChurinBRD.
- *Der zentrale Hebel ist da:* Jede Fähigkeit mit Ladungen behält eine zurück, solange `usedUp` falsch ist
  (`ActionCooldownInfo.CooldownCheck`, „Cooldown:ChargesKept"); die Reborn-Rotationen setzen es selbst. RSR gibt zentral
  alle Ladungen frei, wenn er Heilung befiehlt (`IBaseAction.AllEmpty`). Für das Kampfende fragt dieselbe Prüfung je
  Aktion, ob eine zurückgehaltene Ladung vor dem Tod des Ziels überhaupt noch in ein eigenes Fenster käme. Wenn nicht,
  ist sie frei („Gebaut (A916)“). Kein Eingriff in die Rotationen.
- *Wofür eine Ladung zurückgehalten wird:* für das Fenster, an das ihre Rotation sie bindet – den eigenen Verstärker (Life
  Surge unter Lance Charge, Engagement unter Embolden, Ninjutsu unter Kunai's Bane, Gnashing Fang unter No Mercy). Frei ist
  sie, wenn kein solches Fenster vor dem Tod des Bosses mehr aufgeht (A1467, `OwnWindows`): Ein Verstärker geht noch auf, wenn
  seine Abklingzeit endet, solange der Boss danach mindestens so lange lebt, wie die Aktion verlangt („Time to kill“; am
  letzten Boss nichts). Welche Aktion ein Fenster öffnet, sagt „K1 – Pausen: Grundlagen“, *Was ein Fenster ist*. Hat
  der Job auf dieser Stufe keines (Maschinist, Schwarzmagier, Dunkelritter, Krieger, Weiser), gilt die Uhr seines Bursts: der
  gemessene Takt, in dem die Rotation nach der Tinktur fragt (`TinctureClock`, eine Uhr der Klasse `BurstClock` für die Dauer
  der Tinktur). Diese Uhr allein genügte nicht: Beim Dragoon fragt die Rotation unter Battle Litany alle 120 s, Lance Charge kommt
  alle 60 s; eine Ladung ging also frei, obwohl ihr Fenster vor dem Tod noch kam. Der Gewinn ist klein: der Aufschlag des
  Verstärkers auf einen Einsatz, rund 50 Potenz je Boss.
- *Gegenthese 1 – Dungeon:* Nach einem Rudel kommt das nächste, und die Ladung trägt hinüber. Darum nur am Ende eines
  Bosses (`IsBossFromTTK`), nicht beim Rudel. *Gemessen* (27 Mitschnitte, alle Spieler, Pausen von 8 bis 120 s zwischen zwei
  eigenen Treffern, 24.12.2026; enthält auch Pausen im Bosskampf): Auf dem Weg läuft über, was am Ende noch zurückgehalten
  war – Phlegma 134,6 von 1.512 Einsätzen, Vicewinder 73,9 von 1.187, Double Check und Checkmate je 1,3 %, Shadowbringer 3,9 %; bei
  den Aktionen, die seine eigene Figur nutzte (Maschinist, Dunkelritter), 1,9 von 583. Je Pause mit einer Ladung sind das bei
  Phlegma 0,22 Einsätze. *Bilanz:* Eine am Ende des Rudels freigegebene Ladung trifft dort einen oder zwei Gegner
  (Phlegma III statt Dosis III auf einem: 690 gegen 380, 310 mehr), im nächsten Rudel drei und mehr (statt Dyskrasia II bei
  dreien: 1380 gegen 510, 870 mehr). Halten bringt 870, Freigeben 310 + 0,22 · 870 = 501; auf zwei Gegnern 846. Freigeben
  gewinnt auf einem Gegner erst, wo der Überlauf 0,64 einer Ladung übersteigt; so lange Wege sind vorab nicht bekannt. Nicht gebaut.
  *Für den Boss mitten im Dungeon gilt dieselbe Bilanz* (A1715): Auch nach ihm kommt ein Rudel. Eine Aktion, die mehrere Ziele trifft, behält
  ihre Ladung deshalb, solange noch ein Kampf folgt („Das Ende der Gruppe“, *Nicht am letzten Boss*); eine Aktion auf ein einzelnes Ziel gibt sie frei,
  denn im Rudel trifft sie auch nur einen. *Im Kampf:* Der Weise behält am zweiten Boss sein Phlegma und trifft damit das nächste Rudel.
  *Preis:* Wo RSR das Ende nicht erkennt – Allianz-Raid, offene Welt, Erkundung –, behält eine solche Aktion auch am letzten Boss eine Ladung; sie
  verfällt dann (beim Phlegma 310 Potenz gegen die Dosis). Trägt sie ins nächste Rudel, bringt sie 870.
- *Gegenthese 2 – Die Zeit bis zum Tod schätzt zu früh:* Stirbt der Boss später, als die Schätzung sagt, fehlt die
  verbrauchte Ladung im nächsten Burst. `GetCorrectedTTK` steuert ihren Fehler nach; was bleibt, ist eine Ladung, die
  eine Abklingzeit früher wiederkommt – der Preis ist klein, weil die Ladung bis zum Burst ohnehin nachlädt, wenn der
  Burst mehr als eine Ladezeit entfernt ist.
- *Die Rechnung (A916):* Trifft die Schätzung, gewinnt die Freigabe einen ganzen Einsatz, der sonst mit dem Tod des
  Bosses verfällt. Irrt sie (der Boss lebt über den nächsten Burst hinaus), verliert sie höchstens den Aufschlag des
  Bursts auf diesen einen Einsatz – die Ladung lädt nach und geht später. Mit der Wahrscheinlichkeit q eines solchen
  Irrtums und dem Aufschlag P lohnt sie, solange (1 − q) > q · P; bei P = 0,25 *[Annahme]* bis q = 0,8. Die
  Schätzung müsste also in vier von fünf Fällen um mehr als den Abstand zum Burst danebenliegen, damit sie schadet; um mehr
  als 60 s zu kurz liegt sie in 5 bis 23 % (*Tragende Annahmen* unter F).
- *Gebaut (A916):* In `CooldownCheck`, an der Stelle „Cooldown:ChargesKept“: Eine Fähigkeit mit Ladungen, die nur aus
  Sparsamkeit wartet, geht, wenn der Gegner, den RSR angreift (`HostileTarget`), ein Boss (`IsBossFromTTK`) und der letzte in Reichweite ist
  und laut `GetCorrectedTTK` stirbt, bevor ihre Ladungen voll wären und bevor ihr Fenster wiederkommt (*Wofür eine Ladung
  zurückgehalten wird*; ohne Fenster und ohne gemessenen Takt zählt nur der Überlauf). Nicht für Heilung und Schutz (deren
  letzte Ladung wartet auf Gefahr, Konzept 07, „Gilt für jeden Heiler, nicht nur den Weißmagier“) und nicht für Bewegungsaktionen jeder
  Art (`SpecialType`), auch nicht für den Sprung mit Schaden: Ihre zurückgehaltene Ladung ist der Weg zum nächsten
  Rudel, und ein Boss in der Mitte einer Instanz ist nicht ihr Ende (CLAUDE.md, „Spielweise“, Ansturm mit Ladungen beim
  Tank). Die übrige Art, der Fernangriff der Nahkämpfer und Tanks (`MeleeRangedAttack`), trägt keine Ladungen.
  Vier Aktionen auf den Spieler selbst dienen nur dem eigenen Schaden und zählen deshalb mit (`RaisesOwnDamage`, A1603): Ley Lines, Life
  Surge, Meikyo Shisui und Ten, dessen Ladung ein Ninjutsu ist. Als freundliche Aktionen fielen sie sonst unter die Ausnahme für den Schutz, und ihre
  zurückgehaltene Ladung blieb am Boss ungenutzt: beim Ninja ein Raiton (740 Potenz), beim Schwarzmagier ein Kreis (15 % kürzere Wirk- und
  Wiederholzeiten bis zum Tod), beim Dragoon ein sicherer kritischer Treffer.
  Spurzeile je Aktion und Kampf „fight end: … charges released“, Vorhersage `fight-end-charges-line-form`.
  *Ausgeliefert, und nichts ändert sich:* Ohne gemessene Zeit bis zum Tod oder bei mehreren Gegnern bleibt die Ladung
  zurückgehalten.
- *Gesparte Leisten (A1304):* Eine Rotation spart ihre Leiste für ein eigenes Fenster. Fällt der letzte Boss, bevor dieses
  Fenster zurückkommt, verfällt, was gespart ist. `CustomRotation.SavedForNothing` fragt beides: kein Kampf folgt („Das
  Ende der Gruppe“, *Nicht am letzten Boss*) und die Abklingzeit des Fensters endet erst nach dem Tod des Ziels
  (`BuffReturnsAfterDeath`). Trifft es zu, geht die Leiste ohne Warten. Gewinn je Kampf gegen die Aktion, die sonst liefe,
  aus den Wirktexten (xivapi, 23.12.2026), ohne Verstärker:

  | Job | gespart für | geht am Kampfende | Gewinn in Potenz |
  |---|---|---|---|
  | Schnitter | Shroud für Arcane Circle | ein Enshroud (4860 in 8,5 s) | rund 3100 |
  | Viper | Serpent Offerings für Serpent's Ire | ein Reawaken (4620 in 13 s, dazu die Legacy-Fähigkeiten) | rund 1900 |
  | Barde | Soul Voice für Raging Strikes | Apex Arrow ab 80, damit Blast Arrow folgt (1260 in zwei GCDs) | rund 800 |
  | Schwarzmagier | Polyglot für Ley Lines und Gruppenbuffs | je Stapel ein Xenoglossy (890) in den letzten GCDs | rund 400 je Stapel |
  | Tänzer | Esprit für Technical Step, Federn für Devilment | Saber Dance (540) ab 50 Esprit; jede Feder (180) | rund 300; 180 je Feder |
  | Revolverklinge | Patronen für No Mercy | Burst Strike mit Hypervelocity (600); die letzte Patrone bleibt für Gnashing Fang, solange es noch kommt | rund 200 je Patrone |
  | Dunkelritter | Blood für Delirium | Bloodspiller (600) ab 50 Blood | rund 200 |
  | Maschinist | Heat für Wildfire | Hypercharge | eine Überhitzung |
  | Astrologe | The Balance, The Spear, Lord of Crowns für Divination | die Karten sofort | 6 % eines Mitglieds über 15 s; 400 |
  | Samurai | 25 bis 49 Kenki für Senei oder Guren | ein Shinten | 250 |
  | Ninja | Ninki für Bunshin | Bhavacakra | 400 |
  | Pictomancer | schwarze Farbe für Starry Muse | Comet in Black (940 in 3,3 s) | rund 300 |

  Der Schwarzmagier hat kein Fenster mit eigener Abklingzeit, an dem alle Stapel hängen; bei ihm zählen die GCDs bis zum
  Tod (`CustomRotation.FightEndsWithin`): Sobald nur noch so viele ganze GCDs übrig sind, wie Stapel liegen, gehen sie;
  der angebrochene GCD deckt den Fehler der Schätzung.
  Krieger, Paladin, Mönch, Dragoon, Beschwörer (sterbender Boss schon geregelt), Rotmagier (A966), Gelehrter (A1298) und
  Weißmagier (A1298) sparen am Kampfende nichts mehr oder nichts, was mehr brächte; der Weise hat keine Leiste, die er für ein Schadensfenster spart.
  Bei der Viper zählen für ihre Rattling Coils ebenso die GCDs bis zum Tod, mit den 3,5 s, die Uncoiled Fury belegt
  (680 und bis zu 340 aus den zwei Folgefähigkeiten je Coil; A1483). In der Mitte eines Dungeons bleiben sie für das
  nächste Rudel, wo Uncoiled Fury mehrere trifft.
  - *Optionen:* (0) Nullvariante: Die Leiste verfällt mit dem Boss. (1) Upstreams Schalter für den Schnitter („Use Enshroud
    when the boss is about to die“, ab Werk aus) zur Voreinstellung machen: nur ein Job, und er fragt eine feste Restzeit statt der Rückkehr des
    Fensters; er bleibt als Wahl des Spielers. (2) An jedem Boss: In der Mitte eines Dungeons trägt die Leiste ins nächste
    Rudel und bringt dort als Flächenschaden mehr. (3) Gewählt.
  - *Bilanz:* Nutzen einmal je Kampf, sicher, wenn die Schätzung trifft. Schaden, wenn der Boss länger lebt als geschätzt:
    Die Leiste ging ohne den Aufschlag des Fensters, beim Schnitter höchstens ein Viertel von 4860, und füllt sich
    wieder. Die Schätzung steuert ihren Fehler nach (`GetCorrectedTTK`).
  - *Falsifikation:* *Kein Defekt* – der Überlaufschutz gibt die Leiste ohnehin frei? Nur voll; mit 50 bis 90 Shroud
    verfällt ein ganzer Enshroud. *Option falsch* – in einem Kampf mit Phasen fällt die Schätzung vor einem Phasenwechsel
    zu kurz aus? Sie rechnet auf 0 LP; endet eine Phase früher, war die Leiste nur ohne Aufschlag ausgegeben.
    *Ausgeliefert, und nichts ändert sich* – solange die Restzeit nicht gemessen ist, das Fenster vor dem Tod
    zurückkommt oder ein zweiter Gegner in Reichweite steht.
- *Nur Fähigkeiten mit Ladungen (A957):* Abklinggruppen gelten über den Jobwechsel hinweg („Bereit, aber nicht genutzt“,
  *Ursache des späten ersten Bursts an der Puppe*); im Upload vom 20.11.2026 kamen Bruderschaft, Ley-Linien und das
  erste Wildfeuer jeweils auf die Sekunde, als Ikishoten, die Komplexe Choreographie und Sperrfeuer des Vorjobs ihre
  Gruppe 20 nach 120 s freigaben. Eine Aktion mit einer Ladung hat keine zurückzuhalten: Die Prüfung gilt nur, wo die
  Aktion selbst mehr als eine Ladung hat (`MaxCharges` des Spiels für Stufe und Aktion). Grund: Ohne diese Grenze las
  die Ladungsprüfung die Gruppe samt der Gesamtdauer der Aktion, die sie zuletzt gefüllt hatte: Nach Ley-Linien (zwei
  Ladungen, 240 s Gesamtdauer) hielt sie Gleißender Schein – eine Ladung – noch 120 s, nachdem das Spiel ihn freigab,
  und die Sol-Bahamut-Beschwörung wartete 29 s auf ihn (keine Beschwörung wartet auf den Buff, Konzept 12, „Die Beschwörung wartet nie auf den Buff“). *Im
  Kampf:* Nach einem Jobwechsel kommt jede Abklingzeit mit einer Ladung, sobald das Spiel sie freigibt. *Gegenthese:*
  „Eine Aktion mit einer Ladung, die frei ist, steht nie in der Prüfung.“ Ohne fremde Füllung der Gruppe trifft das zu
  (die Restzeit ist dann 0); die Grenze ist dort ohne Wirkung und nur nach dem Wechsel wirksam.

### K3 – Fenster der Gruppe am Spiel messen

*Stand:* Beobachtung gebaut (A904); Warten auf die vorhergesagte Gruppe verworfen (A977); `DamageWindowOpen` gebaut
(A1078).

- *Erkennbar für alle Jobs* (Status-Wirktexte, xivapi v2, 19.11.2026): Die Raidbuffs tragen allgemeine Texte –
  „Damage dealt is increased." (Divination 1878, Brotherhood 1185, Embolden 1297, Technical Finish 1822, Searing Light
  2703, Arcane Circle 2599, Radiant Finale 2964, Starry Muse 3685), „Critical hit rate is increased." (Battle Litany
  786), „Direct hit rate is increased." (Battle Voice 141), beides (Devilment 1825); auf dem Gegner
  „Damage taken is increased." (Dokumori 3849) und „Rate at which critical hits are taken is increased." (Chain
  Stratagem 1221). Derselbe Text steht auch an eigenen Verstärkern; ein Raidbuff ist er, wenn ein *anderes*
  Gruppenmitglied ihn auf dich legt (oder auf dein Ziel). Eine Liste der Ids braucht das nicht. Wie leicht
  eine Liste veraltet, zeigt Upstreams Merge d1e376bdd (19.11.2026): Er strich Radiant Finale (2722, der Status des Barden
  selbst) ohne Ersatz, und der Schnitter sah den Burst des Barden nicht mehr. Auch der Schnitter führt deshalb keine (A1457):
  Perfectio fragt, ob ein Raidbuff eines anderen auf dem Spieler oder am Ziel liegt (`GroupBurstWatch.ActiveOn`). Neu
  zählen damit Chain Stratagem und Dokumori; ein Buff, der nur auf einem anderen Mitglied liegt, zählt nicht mehr, weil er
  den Treffer des Schnitters nicht hebt.
- *Störquellen mit demselben Text* (xivapi v2, 19.11.2026): Standard Finish (1821, „Damage dealt is increased.") liegt
  auf dem Tanzpartner fast ständig, weil der Tänzer es alle 30 s erneuert; die Karten des Astrologen The Balance (3887)
  und The Spear (3889) tragen ihn je Minute einzeln. Eine Uhr, die jeden solchen Status zählt, sähe beim Tanzpartner
  einen einzigen Dauerburst und beim Astrologen einen Takt von 60 s. Deshalb zählt die Beobachtung Aktionen, nicht
  Status („Besser als der Status: die Aktion der anderen“).
- *Besser als der Status: die Aktion der anderen* (Vorbild BossMod, `RaidCooldowns`, awgil/ffxiv_bossmod 1758cc8e,
  17.11.2026; Werkzeugquelle, nur als Idee). BossMod merkt sich, wann ein Gruppenmitglied seinen Raidbuff *drückt*, und
  sagt daraus den nächsten voraus (`NextDamageBuffIn2`). Das kennt das Fenster der Gruppe, *bevor* es beginnt – der
  Status zeigt es erst, wenn es schon läuft, und dann ist es für Halten oder Sparen zu spät. BossMod führt dafür eine
  Liste von elf Aktionen und nimmt für jede 120 s an. RSR kann beides aus dem Spiel lesen: Jede Aktion eines anderen
  kommt durch dasselbe Ereignis, das RSR für Gegner und für sich schon liest (`ActionEffect.ActionEffectEvent`,
  `Watcher`). Legt sie einen Status mit dem Text eines Raidbuffs auf dich oder dein Ziel, ist sie ein Raidbuff, und
  ihre Wiederverwendung steht im Aktionsblatt (`Recast100ms`). Standard Finish (Wiederverwendung 30 s) und die Karten
  des Astrologen fallen damit heraus („Gebaut (A904, `GroupBurstWatch`)“, „Was zählt“).
- *Gebaut (A904, `GroupBurstWatch`): die Beobachtung mit Spurzeile, ohne Warten (A977).*
  - *Was zählt:* Eine Aktion eines anderen Gruppenmitglieds, die einen Status mit dem Text eines Raidbuffs auf einen
    Gegner legt (Chain Stratagem, Dokumori), oder auf mehr Gruppenmitglieder als den Wirkenden und einen weiteren. Das
    schließt ohne eigene Zahl aus, was nur Tänzer und Partner trifft (Standard Finish), und was nur einen trifft (die
    Karten). In einer Gruppe aus zwei misst die Uhr deshalb nur Debuffs auf dem Gegner.
  - *Wann sie wiederkommt:* nach der Wiederverwendung der Aktion aus dem Aktionsblatt (`Recast100ms`); ein Einsatz ist
    dann die Aktion des Wirkenden. Ist die Aktion selbst ein GCD (die vier Technical Finishes; die Abklingzeit trägt
    Technical Step), nach dem gemessenen Abstand zwischen den letzten beiden Anwendungen desselben Status durch denselben
    Wirkenden; vorher ist sie unbekannt. Den Status benennt, was auf einem anderen als dem Wirkenden liegt (Embolden legt
    auf sich 1239, auf die Gruppe 1297).
  - *Vorhersage:* `NextIn` (nur für die Spurzeile) – Sekunden bis zum frühesten erwarteten Raidbuff der Gruppe in
    diesem Kampf; unbekannt,
    solange keiner beobachtet ist. Ein Raidbuff, der mehr als einen GCD überfällig ist (Wirkender tot, gehalten), zählt
    nicht mehr (A906). Neuer Kampf, neue Liste. Ein Mitglied ohne Job (NPC) heißt in der Spur „NPC“.
  - *Spur:* je Raidbuff eine Zeile „group burst: JOB used AKTION, status #ID on N members, recast R s - next group buff
    in X s“ (Job statt Name).
- *Gemessen: Warten auf die Uhr verworfen (A977, seine Spur vom 21. bis 25.11.2026, 337 Zeilen „group burst:“, 192
  Gruppenbursts).* Die Erkennung stimmt: jeder Raidbuff der Gruppe (Technical Finish, Searing Light, Arcane Circle,
  Embolden, Battle Litany, Chain Stratagem, Dokumori, Mug, Battle Voice, Radiant Finale, Divination, Brotherhood), kein
  Fremdkörper. Die Vorhersage trägt nicht: In Kämpfen über 180 s kam der nächste Gruppenburst 36 von 90 Mal innerhalb
  von ±5 s der Vorhersage (Median +2,4 s, zehntes Perzentil −49 s, neunzigstes +31 s); eine Uhr aus Bursts mit
  mindestens zwei Buffs und 120 s Takt traf 23 von 44 Mal. Auch eine Uhr, die sich selbst prüft – halten nur, wenn die
  letzte Vorhersage im selben Kampf eintraf –, lag danach 14 von 17 Mal (±2,5 s) und 16 von 24 Mal (±5 s) daneben. In
  seinen Inhalten (Allianzraids, Prüfungen und Dungeons in Zufallsgruppen) setzen die Mitspieler ihre Buffs nicht im
  festen Takt. *Folge:* Kein eigener Verstärker wartet auf die vorhergesagte Gruppe. *Gegenprobe
  nach Überlagerung (A1457):* 128 Kämpfe ab 180 s mit 1.166 Raidbuffs aus zwölf Spuren (05. bis 22.12.2026), ein eigener
  Verstärker von 20 s mit 120 s Wiederverwendung, erster Einsatz 0 bis 40 s nach dem Pull, gehalten nur, wo das keinen
  Einsatz kostet (mit bekannter Kampflänge, also zugunsten des Haltens). Ohne Warten überlagert jeder Einsatz 18,0
  Buff-Sekunden der Gruppe, mit höchstens 10 s Warten 19,3, mit höchstens 60 s 21,5. Ein Raidbuff hebt den Schaden um rund
  5 %: Mit dem Verstärker wandert sein Burst, gemessen 0,65 zusätzlicher eigener Schaden je Sekunde Fenster („K1 – Pausen: Grundlagen“): Der
  Gewinn beträgt 0,05 und 0,13 s eigenen Schadens je Einsatz, der Verlust an Einsätzen (0,2 % und 0,6 %, wenn der erwartete
  Buff ausbleibt) 0,03 und 0,10 s. Es bleiben 0,02 bis 0,03 s je zwei Minuten, und jede Regel dafür setzte auf das
  Verhalten der anderen. Die Beobachtung bleibt: Sie sagt, *ob* Gruppen-Buffs kommen; ihre Leser sind der Beschwörer
  (`GroupBurstWatch.AnySeen`; Konzept 12, „Läuft Solar dem Buff davon“, A974: Searing Light bei Abklingzeit nur dann). *Gegenthese (feste Gruppe, Savage):*
  Dort hielte der Takt. Nicht widerlegt, aber nicht sein Profil; diese Messung ist das Werkzeug, mit dem ein späterer
  Upload aus einer festen Gruppe das zeigen würde (Skript im Archiv A977).

- *`DamageWindowOpen` – Raidbuff liegt an* (gebaut A1078, alle Jobs): Das Fenster ist offen, wenn ein Status, den
  `GroupBurstWatch` als Raidbuff eines anderen Mitglieds beobachtet hat, auf dem Spieler liegt oder – bei einem Raidbuff
  auf den Gegner (Chain Stratagem, Dokumori) – auf seinem Ziel, oder wenn der Spieler unter dem Trank steht
  (`Medicated`). Es liest, was jetzt anliegt, keine Vorhersage, und trägt jeden Raidbuff aller Jobs aus seinem Wirktext,
  auch in Zufallsgruppen. Allein ohne Trank und in einer Gruppe ohne Raidbuffs gibt es kein Fenster.
  - *Nicht dazu zählen die Lieder des Barden:* Sie liegen als Aura von 5 s auf den Mitgliedern, die ständig erneuert
    wird (am Mitschnitt vom 09.12.2026 alle Lieder mit 4,96 oder 5,00 s, die Raidbuffs mit 20 s), und `GroupBurstWatch`
    führt sie nicht (A977: zwölf erkannte Raidbuffs, kein Lied). Ein Lied bringt 1 bis 3 %; mit ihnen stünde das Fenster
    in einer Gruppe mit Barde fast immer offen. Ebenso wenig eine Karte des Astrologen auf dem Spieler (The Balance
    3887, The Spear 3889, „Damage dealt is increased.“), weil `GroupBurstWatch` ausschließt, was nur einen trifft; in
    einer Gruppe aus zwei öffnet deshalb nur ein Debuff auf dem Gegner das Fenster.
  - *Verworfen:* das eigene Wildfeuer des Maschinisten als Fenster (es zählt nur Waffenfertigkeiten, Job-Guide; eine
    Fähigkeit darin trifft nicht härter, und was es mit dem Fenster der Gruppe teilt, liest `DamageWindowOpen` direkt);
    jeder Status, der den Schaden erhöht (`RaisesDamageDealt`, jede Quelle: die Lieder und das Finale des Tanzpartners
    liegen fast ständig an, das Fenster stünde fast immer offen); die Burst-Uhr (`BurstClock.InBurstNow`: beim
    Maschinisten fragt die Rotation die Tinktur nur im Wildfeuer, derselbe Einwand); der vorhergesagte Gruppenburst
    (`GroupBurstWatch.NextIn`, „Gemessen: Warten auf die Uhr verworfen“).
  - *Leser* (A1457): Weißmagier (Afflatus Misery in High-End) und Schwarzmagier (Polyglot im Burst), die vorher alle
    Raidbuffs der Gruppe zugleich verlangten; das galt nur in 37 % der Burstphasen („Im Kampf trinken“); dazu der
    Maschinist, dessen Reassemble im Fenster auch Drill nimmt (Konzept 17, A1458). Doppelschach
    und Schachmatt des Maschinisten für das Fenster zu sammeln kostet Schaden (Konzept 01, „MCH“, „Doppelschach und
    Schachmatt gehen, sobald eine Ladung bereit ist“). Wo die Rotationen
    des Forks `usedUp` an ein Fenster binden, lesen sie ihren eigenen Verstärker (Dragoon Lance Charge, Rotmagier
    Embolden, Revolverklinge No Mercy, Paladin Fight or Flight, Krieger Inner Release, Ninja Trick Attack; Suche über
    `RotationSolver/Rotations` ohne Churin, Beiruta, PvP und begrenzte Jobs, 16.12.2026); ihr Fenster ist ihr eigener
    Buff, auf den die Gruppe ihren legt. Die übrigen binden es an Bewegung oder eine eigene Ressource (Weiser,
    Schwarzmagier, Samurai, Weißmagier). Ein Fenster der Gruppe ohne den eigenen Buff nutzen sie nicht zusätzlich („K6 – Aufbauende
    Abläufe je Job“, *Eine zurückgehaltene Ladung im Fenster der Gruppe*). Der Astrologe liest
    `usedUp: IsBurst` bei Astral Draw ohne Wirkung: Astral Draw hat keine Ladungen (xivapi v2, 16.12.2026), und die
    Rücklage gilt nur für Aktionen mit mehr als einer Ladung („K2 – Kampfende: Grundlagen“, *Nur Fähigkeiten mit
    Ladungen*).
  - *Kosten je Bild:* eine Schleife über die beobachteten Raidbuffs (je Kampf eine Handvoll) und die Status des Spielers
    oder Ziels, einmal je Frage eines Lesers; nichts wird angelegt.

*Verworfen (A977): auf die vorhergesagte Gruppe warten.* Ein eigener Verstärker (Abklingzeit ab 60 s) hätte bis zum
nächsten Gruppenburst nach der Uhr der Gruppe gewartet, höchstens bis zu ihm plus einen GCD und nur, wenn das bis zum
Kampfende keinen Einsatz kostet (`HoldCostsUse`), wie Phantom Aim auf den eigenen Burst. Die Begründung und die
Gegenprobe stehen unter „Gemessen: Warten auf die Uhr verworfen“.

### K4 – Bewegung: Sofortzauber für eine vorhergesagte Bewegung aufheben

*Stand:* gemessen, verworfen (A919, A1469).

- *Was RSR schon weiß:* wann eine Fläche auf deinem Platz aktiv wird (`MovementLock.SpotDangerIn`, aus BossModReborns
  Zonen, `Hints.ForbiddenZonesNextActivation`), und wie lange gezaubert werden darf (`Hints.MaxCastTime`). Passt kein
  Zauber mehr, nimmt die Rotation einen Sofortzauber (C6, `NoCastFitsNow`). Was fehlt, ist die Gegenrichtung: einen
  begrenzten Sofortzauber (aus einem Proc, einer Leiste, Ladungen) im Stehen nicht verbrauchen, wenn gleich bewegt
  werden muss.
- *Gemessen* (27 Mitschnitte, Zaubernde und Heiler, 24.12.2026): GCDs, die in der Bewegung leer blieben (0,6 bis 6 s
  über der Folge, mindestens 1,5 Yalm gelaufen), obwohl in den vier GCDs davor ein begrenzter Sofortzauber im Stehen ging.
  Das ist die Obergrenze dessen, was eine Regel holen könnte; ob BossModReborn die Bewegung angesagt hätte, steht im
  Mitschnitt nicht:

  | Job | Fälle je GCDs | Womit |
  |---|---|---|
  | Weißmagier, seine Figur | 51 von 24.692 (0,2 %) | 37 Heilungen mit Lilien, 14 Afflatus Misery |
  | Weißmagier, andere | 167 von 21.814 (0,8 %) | 102 Heilungen, 65 Afflatus Misery |
  | Schwarzmagier, andere | 184 von 18.219 (1,0 %) | Xenoglossy, Foul |
  | Weiser, andere | 82 von 18.343 (0,4 %) | Toxikon |
  | Piktomant, andere | 134 von 2.628 (5,1 %) | Holy in White, Hammer Stamp, Comet in Black, Rainbow Drip |
  | Beschwörer, seine Figur und andere | 0 von 10.305, 3 von 2.497 | Ruin IV |
- *Erwogen, allgemein:*
  „Ein Sofortzauber-GCD, der einen von einer anderen Aktion gegebenen Status braucht, wartet, solange ein Zauber passt
  und eine Bewegung auf deinem Platz vor dem Ende des Status vorhergesagt ist.“ Er träfe Ruin IV (Further Ruin) und
  Hammer Stamp (Hammer Time), nicht Holy in White (kostet White Paint, 34662), Xenoglossy oder Toxikon (Leiste) – welche
  Sofortzauber Bewegungsmittel sind, ist je Job verschieden, wie oft sie nachkommen auch.
- *Verworfen, weil die Reborn-Rotationen es schon tun oder Halten mehr kostet:* Xenoglossy und Foul gehen im Stehen nur
  im Burst, vor dem Überlauf oder am Kampfende (dazu die Option „Keep one Polyglot stack for movement“). Holy in White geht
  im Stehen in den ersten 5 s des Kampfs und vor dem Überlauf, sonst in der Bewegung („Use HolyInWhite or CometInBlack while moving“).
  Hammer Stamp folgt Striking Muse, das am Fenster von Starry Muse hängt; gehalten verlöre er das Fenster. Rainbow Drip mit
  Rainbow Bright schließt den Burst. Toxikon geht im Stehen, wo er mehr Schaden macht als der Füllzauber, bei Gleichstand nur mit
  voller Leiste. Afflatus Misery wartet in High-End auf den Burst; sonst geht sie sofort, weil bis dahin keine Blutlilie
  dazukommt. Die Heilungen mit Lilien gehen nach dem Bedarf der Gruppe; sie für eine Bewegung aufzuheben, kostete
  Sicherheit.
- *Was übrig bleibt:* Bei seiner Figur 14 GCDs auf 24.692, unter einem Promille des Schadens. Die Fälle der anderen
  zeigen, was Spieler verlieren, nicht was RSR verlöre.
- *Gegenthese:* 5 % beim Piktomanten sind viel. Sie stammen aus 2.628 GCDs, in denen zwei von fünf Abständen zu lang waren,
  mit und ohne Bewegung; und von den vier Aktionen hält die Rotation die eine, die nicht am Burst hängt, schon zurück.

### K5 – Mehrere Ziele: wer noch lebt, wenn der Treffer ankommt

*Stand:* gebaut (A917, A1465).

- *Gemessen (alle 19 Mitschnitte seiner Uploads, 19.11.2026):* Holy und Holy III des Weißmagiers (Wirkzeit 1,5 s,
  Schwelle 3) trafen in 56 von 845 Würfen weniger als drei Gegner; in 28 davon starb ein Gegner in den 3 s vor dem
  Treffer. Die Zielwahl zählt für die Schwelle jeden Gegner in der Fläche, dessen Zeit bis zum Tod über `TimeToKill` der
  Aktion liegt – ab Werk 0, also jeden, auch einen, der vor dem Eintreffen fällt.
- *Gebaut:* Für einen Angriff zählt ein Gegner nicht zu den Getroffenen, wenn seine geschätzte Zeit bis zum Tod
  (`GetTTK`) kürzer ist als die Zeit bis zum Treffer – Wirkzeit plus, bei einem GCD, der Rest des laufenden GCD
  (`NeededStatusMargin`). Gilt für jede Fläche jedes Jobs an derselben Stelle wie `TimeToKill`; ohne Schätzung zählt er
  mit. Das Ziel eines Einzelangriffs bleibt unberührt.
- *Wirkung im Kampf:* Ein Holy III auf drei Gegner, von denen einer in der Wirkzeit fällt, wird zur Einzelaktion. Ab
  Stufe 82 bringt Glare III (350) auf zwei Gegner mehr als Holy III (2 × 150 = 300) und auf einen deutlich mehr;
  zwischen Stufe 72 und 81 liegen Glare (290) und Holy (2 × 140 = 280) fast gleichauf; darunter bringt Holy auf zwei
  Gegner mehr als der Steinzauber der Stufe (Stone II 190, Stone III 220, Stone IV 260) und betäubt die zwei
  Überlebenden 4 s (Wirktexte 139, 25860, 25859, 16533, 7431, 3568, 127, xivapi, 17.12.2026). In stufensynchronen
  Dungeons unter Stufe 72 geht Holy deshalb auch auf die zwei Überlebenden: Seine AoE-Zahl folgt dem Potenzvergleich der
  Stufe („Die AoE-Zahl folgt den Wirktexten der Stufe“, A1465), und K5 nimmt es erst unter dieser Zahl zurück. Der
  Einzelzauber meidet keinen Gegner, der in seiner Wirkzeit fällt; gemessen bringt das nichts (A1416). *Größe:* klein – 28
  Fälle in allen Mitschnitten *[Schätzung: unter einem Promille des Schadens]*; gebaut, weil der Eingriff eine Bedingung
  an der allgemeinen Stelle ist und jede Fläche jedes Jobs trifft.
- *Falsifikation:* (1) *Kein Defekt:* Die übrigen 28 Fälle ohne Tod ändert die Regel nicht; ihre Ursache ist nicht
  ausgezählt [Schätzung: Gegner, die aus der Fläche liefen, oder Holy für die Betäubung]. (2) *Option falsch – die
  Schätzung ist im Burst zu kurz:* Dann zählt ein Gegner nicht, der den Treffer erlebt hätte, und die Einzelaktion geht;
  auf drei Gegner verliert sie den Anteil der Fläche über dem Einzelangriff, im Fenster von höchstens einer Wirkzeit und
  einem GCD. *Preis:* derselbe kleine Betrag in die andere Richtung, wo die Schätzung irrt („Wahl des DoT-Ziels“: drei
  von 34 Verzichten beim DoT lagen falsch). (3) *Ausgeliefert, und nichts ändert sich:* Ohne Schätzung (Pullbeginn)
  zählt jeder Gegner in der Fläche. *Vorhersage:* Im nächsten Upload mit Weißmagier sinkt der Anteil der Holy-Würfe mit
  weniger als drei Getroffenen, bei denen ein Gegner in den 3 s davor starb, unter 28 von 845 (dieselbe Zählung je Wurf
  am Mitschnitt).
- *Lange Aufbauten auf einem Rudel, das vor ihrem Abschluss fällt – auf der Stufe „alle" geprüft, keine Regel (A918):*
  Eine angefangene Flächenkombo hat am Ende eines Rudels keine Alternative, die mehr bringt: Ihr nächster Schritt ist
  die stärkste Fläche, und ob überhaupt eine Fläche geht, entscheidet die Zählung der Getroffenen (K5). Ob eine Leiste
  oder ein Aufbau mit dem Rudel verfällt, hängt am Job – manche Leisten bleiben zwischen zwei Kämpfen stehen, andere
  laufen ab –; seine 19 Mitschnitte (gezählt am 19.11.2026, A918) belegen es für den Weißmagier (619 von 764 Übergängen
  unverändert, die übrigen an der Lilien-Uhr), Revolverklinge und Rotmagier (je 2 von 2 unverändert), Beschwörer (2 von
  3), Dunkelritter (0 von 1) und Beastmaster (0 von 8, Brettwechsel); für Nahkampf-Leisten sind es zu wenige Fälle
  (A918). Das gehört deshalb zu K6 („K6 – Aufbauende Abläufe je Job“), je Job mit dessen Wirktexten. Gebaut ist auf der
  Stufe „alle", was für jeden Job gleich gilt: die Zählung der Flächen (K5), kein DoT auf Gegner, die bald sterben
  („Wahl des DoT-Ziels“), freie Ladungen vor dem Tod des Bosses (K2).

### K6 – Aufbauende Abläufe je Job

*Stand:* je Job; gebaut beim Beastmaster (Ketten, A886), beim Schwarzmagier (Umbral Soul, A983), beim Schnitter (Soulsow, A271) und als Vorbereitung
in der Pause bei Tänzer, Mönch und Weisem (A1472). Was ein Job tut, steht bei ihm in Konzept 01; hier steht, was für alle Jobs geprüft
ist.

- *Ketten über mehrere Kombos:* Beastmaster – Rally und Rallying Cheer tragen eine Kombo in die nächste (Konzept 01,
  „Ketten: Rally und Rallying Cheer tragen die Kette weiter“).
- *Leisten zwischen zwei Rudeln, aus den Wirktexten aller Jobs (A978; xivapi v2, ActionTransient und TraitTransient,
  Suche nach „combat“, 26.11.2026, 169 und 3 Treffer, jeder Satz gelesen; die Suche nach „battle“ am 17.12.2026 fand
  einen weiteren Text, Soulsow):* Kein Text nennt eine Leiste, die beim Verlassen des Kampfs verfällt; seit 7.2 laufen
  auch Astral Fire und Umbral Ice nicht mehr ab (The Balance, Black Mage Basic Guide, Patch 7.4, über das Abrufwerkzeug:
  „the removal of Astral Fire/Umbral Ice timers in Patch 7.2“; der Wirktext von Blizzard III und Fire III nennt keine
  Dauer). Was verfällt, sind Status mit Dauer – das gilt im Kampf wie danach und braucht keine Regel für das Rudelende.
  Die Texte nennen dagegen Vorbereitungen, die *nur außerhalb* des Kampfs wirken; je Job geprüft, ob die Rotation sie
  zwischen den Rudeln nutzt:
  - Mönch, „Opens all five chakra when used outside of combat“ (Steeled/Forbidden/Enlightened Meditation): genutzt, ohne
    Gegner in Reichweite und im Countdown (`MNK_Reborn`).
  - Piktomant, Motive „Cast immediately when used outside of combat“: genutzt (`PCT_Reborn.DrawMotifs`, `!InCombat`).
  - Ninja, Hide „Restores 2 charges to all mudra“, „Cannot be executed while in combat“: genutzt außerhalb des Kampfs
    (Option „UseHide“) und im Countdown.
  - Weiser, Addersgall „Can be charged outside of combat“: läuft ohne Zutun.
  - Beastmaster, Hörner „Retreat outside of combat will not affect recast timer“: im Rückzug vor dem nächsten Kampf (B5,
    A681).
  - Schnitter, Soulsow „Cast time is instant when used outside of battle“: genutzt außerhalb des Kampfs und in der Pause
    (Konzept 01, RPR, „Soulsow in der Pause“, A271).
  - *Schwarzmagier, Umbral Soul*
    „Grants Umbral Ice III and 3 Umbral Hearts, and also restores 10,000 MP when used while outside of combat. Can only
    be executed while under the effect of Umbral Ice.“ Genutzt, ohne Gegner in Reichweite außerhalb des Kampfs und im
    Kampf (Konzept 01, „BLM“, „Pause zwischen zwei Rudeln (Stufe 1)“).
- *Ladungen für das Fenster der Gruppe sammeln:* beim Maschinisten gerechnet und verworfen (Konzept 01, „MCH“,
  „Doppelschach und Schachmatt gehen, sobald eine Ladung bereit ist“, A1336).
- *Eine zurückgehaltene Ladung im Fenster der Gruppe, wenn der eigene Verstärker fehlt (A1471):* geprüft an jeder Stelle
  der Reborn-Rotationen, die eine Ladung zurückhält, und verworfen. Angriffe mit zurückgehaltener Ladung haben nur drei
  Jobs; die übrigen halten Bewegung, Schutz oder Vorbereitungen zurück oder geben jede Ladung sofort aus:
  - *Weiser, Phlegma:* auf einem Gegner bleibt eine Ladung für die Bewegung, bis die zweite voll wird. Im Raidbuff statt eines Dosis III
    ausgegeben, bringt sie bei 5 bis 25 % Raidbuffs 16 bis 78 Potenz (Anteil mal 690 − 380). Fehlt sie dann in der Bewegung,
    bleibt ein GCD leer, 380 Potenz. Gemessen an fremden Weisen (1.441 Phlegma, 27 Mitschnitte, 24.12.2026) folgte binnen 20 s in
    57 % der Fälle ein leerer GCD in der Bewegung, binnen 40 s in 76 %: im Mittel 217 gegen höchstens 78. Das widerspricht The
    Balance (Sage Basic Guide, wörtlich gelesen 24.12.2026), das Phlegma zuerst unter die Raidbuffs legt und danach in die
    Bewegung; das setzt voraus, dass der Spieler seine Wege kennt und plant.
  - *Revolverklinge, Gnashing Fang:* bleibt für No Mercy. Ohne Verlust ginge die Ladung nur, wenn beide bis dahin wieder
    voll sind (30 s je Ladung, No Mercy alle 60 s), also nur in den ersten Sekunden nach dem eigenen Fenster; die
    Patrone dafür fehlte unter No Mercy.
  - *Rotmagier, Engagement:* 180 Potenz, im Raidbuff 9 bis 45 mehr, höchstens einmal je zwei Minuten: unter einem Promille.
- *In der Pause auf die Rückkehr vorbereiten (A1472;* Vorbild BossMod, „Vorbild: die Kampfrotationen von BossMod“): Ein GCD,
  der nur vorbereitet, kostet in der Pause nichts und nach der Rückkehr einen Angriff. Er geht deshalb in der Pause
  (`InCombatPause`), wenn seine Wirkung bis zur Rückkehr hält. *Gemessen* (27 Mitschnitte, 29,5 Stunden im Kampf, Lücken von
  mindestens 5 s, in denen niemand aus der Gruppe einen Gegner traf): 647 Pausen; 57 % unter 10 s, 23 % 10 bis 15 s,
  12 % 15 bis 30 s, 8 % länger. Je Job geprüft, alle Kampfjobs ohne die begrenzten:
  - *Tänzer, Einfache Choreographie:* Getanzt wird in der Pause, das Finale fällt auf den zurückgekehrten Gegner
    (`FinishTheDance` hält es bis dahin, höchstens die 15 s des Tanzes). Vorher verlangte `DNC_Reborn` einen Gegner in
    25 Yalm und tanzte in der Pause nur, wenn der Buff des letzten Finales in 5 s ablief. Gewinn: 3,5 s Tanz, für die
    sonst Angriffe ausfallen, rund 390 Potenz (Füller im Mittel 280 je 2,5 s). Kommt der Gegner erst nach den 15 s, verpufft das
    Finale, und das nächste kommt um den Rest seiner 30 s später: höchstens 15 s, rund 230 Potenz; dauert die Pause 30 s,
    kostet es nichts. Bei den gemessenen Längen trifft das 20 % der Pausen. Nennt BossMod das Ende und liegt es zwischen
    15 und 30 s, wartet der Tanz, bis es in seine 15 s fällt. Die Option „Holds Standard Step if no targets in range“ hält
    ihn weiter.
  - *Tänzer, Komplexe Choreographie:* in der Pause nur, wenn BossMod ihr Ende innerhalb der 15 s nennt. Verpufft ihr Finale, liegt der
    Raidbuff von 20 s in der Pause und ist 120 s weg. Die Option „Holds Tech Step if no targets in range“ (ab Werk an) hält sie
    ohne diese Kenntnis.
  - *Mönch, Form Shift:* Die Form hält 30 s; nach einer längeren Pause steht er ohne, und der erste Schlag bringt weder
    Bonus noch Fury (200 Potenz beim nächsten Leaping Opo). Sind die fünf Chakren offen und ist keine Form mehr da, geht
    Form Shift, erneuert vor Ablauf. Solange eine Form steht, nicht: Formless Fist statt der laufenden Form zieht nur einen
    Opo-Schlag vor (unter 60 Potenz *[Schätzung]*), und kommt der Gegner während seines GCDs von 2,5 s zurück, fehlen bis zu
    2,5 s Schläge.
  - *Weiser, Eukrasian Diagnosis:* Bricht ihr Schild, gibt sie eine Ladung für Toxikon (Merkmal Addersting, ab Stufe 66,
    höchstens drei), den Sofortzauber für die Bewegung. In der Pause geht sie auf den Tank, dann auf den Weisen, solange
    offene Schilde und Ladungen zusammen unter drei bleiben und die MP nicht unter dem Stand liegen, von dem aus ein Lucid
    Dreaming die Leiste wieder füllt (6150; Konzept 18, „Wiederbelebung, Verbrauchsgüter, MP“). Der Schild des Tanks bricht an den ersten Hieben nach der Rückkehr, der eigene am nächsten Raidwide.
    Nutzen: je Ladung ein GCD in der Bewegung, der sonst leer bleibt (380 Potenz; andere Weise ließen 2.930 von 18.343
    GCDs in der Bewegung leer, „K4 – Bewegung: Sofortzauber für eine vorhergesagte Bewegung aufheben“), dazu 540 Potenz Schild.
    The Balance rät dasselbe (Sage Basic Guide, wörtlich gelesen 24.12.2026). Preis: die MP; bricht der Schild in 30 s nicht, war er umsonst.
    Eine angekündigte Fläche oder ein Tankbuster geht vor, wie sonst.
  - *Schon gebaut:* Schnitter (Soulsow), Samurai (Meditate), Mönch (Chakren), Schwarzmagier (Umbral Soul, Manafont),
    Weißmagier (Lilien), Piktomant (Motive: `RefreshMotifsAsFallback` malt jede leere Leinwand, sobald kein Angriff geht),
    Barde (Lieder verlangen keinen Gegner).
  - *Nicht gebaut, mit Grund:* Perfect Balance und Meikyo Shisui halten 20 s; sie brächten nur den Rest einer vollen
    Ladung (bei 10 s Vorlauf ein Viertel bis ein Sechstel), und ihre Schläge fehlten im eigenen Verstärker. Mudra des Ninjas
    halten 6 s: ein um 6 s verfehltes Ende kostet das ganze Ninjutsu, ein getroffenes bringt 1,5 s. Vercure des Rotmagiers
    für Dualcast (15 s) zieht nur einen Verthunder vor, unter einem Promille des Kampfes.
  - *Übrige:* Bei Paladin, Krieger, Dunkelritter, Revolverklinge, Dragoon, Viper, Maschinist, Beschwörer, Gelehrtem und Astrologen nennt
    kein Wirktext einen GCD, der ohne Gegner Schaden vorbereitet.
  - *Falsifikation:* „Kein Defekt“ – widerlegt am Code für die drei Jobs. „Option falsch“ – der Tanz verlöre, wenn die meisten
    Pausen zwischen 15 und 30 s lägen; es sind 12 %. „Ausgeliefert, und nichts ändert sich“ – möglich, wo die Pause den
    Kampf beendet; dann gilt die Vorbereitung außerhalb des Kampfs.

## Offene Punkte zu diesem Konzept

Sie stehen nur in `TODO.md`; jeder Eintrag nennt am Ende „Konzept 03“ und den Abschnitt.
