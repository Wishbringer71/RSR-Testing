# 02 · Ablaufstruktur je Jobgruppe

**Leitfrage:** Was ist je Jobgruppe im Ablauf **gleich**, **ähnlich** und **unterschiedlich**, und welche Regeln gelten
für eine ganze Rolle (Heiler, Tanks, Nahkämpfer, physische Fernkämpfer, Magier)? Aufbauend auf `01-jobs.md`. Hooks und
Voreinstellungen der Tabellen am 16.12.2026 aus dem Code gemessen. Farbcode in allen Diagrammen:

- durchgezogen = bei jedem Job der Gruppe vorhanden
- gestrichelt = bei einigen Jobs der Gruppe vorhanden
- Raute = Verzweigung, an der sich die Jobs unterscheiden

---

## Heiler (WHM · AST · SGE · SCH)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Raise ansteht<br/>und Swiftcast bereit?}
    B -- ja --> C[Kurzschluss: base / RaiseGCD]
    B -- nein --> D{Sustain-Zweig<br/>vorhanden?}
    D -- "WHM AST" --> E[TrySustain…OnTank]
    D -- "SGE SCH" --> F[kein Sustain-Zweig]
    E --> G[Job-Ressource]
    F --> G
    G --> H[AoE-Zweig]
    H --> I[DoT-Kette<br/>Gelehrter: vor dem AoE-Zweig]
    I --> J[Filler-Level-Kette]
    J --> K[base.GeneralGCD]

    style C fill:#4a3,color:#fff
    style E fill:#36c,color:#fff
    style F fill:#a33,color:#fff
```

### Identisch in allen vier

1. **Raise-Kurzschluss ganz oben.** `SwiftRaisePending` ist je Datei privat und gleichlautend definiert, weil
   `SwiftLogic` eine Einstellung jeder Rotation ist; jeder Heiler prüft ihn zusätzlich in `HealSingleGCD` und
   `HealAreaGCD`. Ausgenommen ist eine Sofort-Heilung für ein kritisches Mitglied (Konzept 11, „Die Regel“, *Läuft
   Spontaneität schon*). Der einzige Zweig, der die Methode verlässt, bevor irgendeine Rotationsentscheidung fällt.
2. **Filler ist immer eine Level-Kette** (Glare/Malefic/Dosis/Broil).
3. **`CanHealSingleSpell`/`CanHealAreaSpell`** lesen dieselbe Methode, `base && GcdHealsAllowed(GCDHeal)`: Mit
   „Use GCDs to heal" aus gehen GCD-Heilungen, wenn kein anderer Heiler lebt oder ein Mitglied in der kritischen Klasse
   steht oder die Heiler hinter der Frist einer Figur liegen, die nur Heilung besiegt – die universelle Schicht, der jede strategische Rückhaltung weicht (Konzept 18, „Sachstand“,
   „Use GCDs to heal" weicht der Gefahr; A360). Paladin, Rotmagier und Beschwörer lesen sie ebenso, keiner trägt eine
   eigene Kopie (A360: die wortgleichen Kopien je Job ließen die Gefahrenausnahme aus).

### Ähnlich, aber abweichend

| | WHM | AST | SGE | SCH |
|---|---|---|---|---|
| Kurzschlüsse | 1 (Raise mit Swiftcast) | 1 | 1 | 2 (dazu MP unter der Schwelle) |
| Reihenfolge der Angriffe | AoE → DoT → Filler¹ | AoE → DoT → Filler¹ | AoE → DoT → Filler¹ | DoT → Art of War → Filler |
| Sustain-Zweig in `GeneralGCD` | Regen | Aspected Benefic | **keiner** | **keiner** |
| Pflege auf dem Tank im Pull (`TryPullUpkeepOnTank`) | Regen | Aspected Benefic | Eukr. Diagnosis | **keine** (verworfen) |
| Untergrenze der Pflege (nur darüber) | `RegenHeal` 0.3 | `AspectedBeneficHeal` 0.4 | keine | – |
| `GCDHeal`-Default | **true** | **true** | **true** | **true** |
| Ressourcenlogik in GeneralGCD | Lily | **keine** | Phlegma | MP-Schwelle |
| Zweistufiger Cast | nein | nein | **ja** (Eukrasia) | nein |
| Pet-Verwaltung | nein | nein | nein | **ja** (Eos) |

Zu den Zeilen:
- *Kurzschluss:* Jeder Heiler hat den einen, Raise mit Swiftcast; über das Hartwirken entscheidet allein der zentrale
  Pfad (Konzept 11, „`HardCastRaiseType`“). Der Gelehrte hat einen zweiten: Unter seiner MP-Schwelle („Minimum MP before
  prioritizing emergency healing and rezzing“, ab Werk 2400, der Preis einer Wiederbelebung) greift er in der Gruppe nicht
  mehr an, und der GCD geht an die Heilung und Wiederbelebung der Basis; Seraphism wartet dann nicht mehr auf Seraph. Im
  Kampf: Bei einem Beinahe-Wipe wirkt er keinen Broil, der das MP für die nächste Wiederbelebung kostete. Mit der
  Manarücklage aller Rezzer (Konzept 11, „Das Mana für die Wiederbelebung“, ab Werk an) hören seine Angriffe schon 2400 MP
  plus ihren Preis vorher auf; die Schwelle trägt nur noch, wenn sie aus ist. Allein greift er weiter an: Es gibt niemanden
  wiederzubeleben, und ohne Angriff stünde der Kampf.
- *Reihenfolge der Angriffe:* Weißmagier, Astrologe und Weiser prüfen erst den Flächenangriff, dann den DoT, dann den
  Filler. ¹ Ein fälliger DoT, der mehr bringt als die Fläche auf alle Getroffenen, geht vor ihr (Konzept 03, „Fälliger DoT
  vor dem Flächenzauber“). Der Gelehrte prüft je Stufe erst den DoT, und zwar nur, solange weniger Gegner nahe stehen, als Art of War
  braucht, um ihn aufzuwiegen (`GetAoWBreakevenTargets`, verschoben um „Number of fewer mobs required to favor AoW spam
  over Bio“); dann Art of War, dann den Filler. Im Kampf: Gegen ein Rudel unter dieser Zahl liegt Biolysis auf dem
  Ziel, bevor Art of War fällt; ab ihr fällt nur Art of War.
- *Sustain-Zweig:* Der Weise hat keinen eigenen; seine Barriere im Pull läuft über die gemeinsame Regel
  `TryPullUpkeepOnTank` und wird nach seiner Vorgabe bei Ablauf und bei Verbrauch erneuert („Pflege auf dem Tank im
  Pull“). Der Gelehrte hat weder Zweig noch Pflege im Pull; die Gründe und der verworfene Vorab-HoT über die Fee stehen
  unter „Eine Regel für alle Heiler“, Zeile „Gelehrter“.
- *Untergrenze der Pflege:* Die Pflege fällt nur, solange der Tank über der Schwelle steht; darunter geht eine Heilung
  vor. Weißmagier 30 %, Astrologe 40 %. Der Weise hat keine Untergrenze (Grund: „Eine Regel für alle Heiler“, Zeile
  „Weiser“).
- *`GCDHeal` ab Werk:* Gründe je Heiler: Konzept 18, „Sachstand“ („Use GCDs to heal" weicht der Gefahr). Er steht
  bei allen vier an; aus heilt ein Heiler neben einem lebenden zweiten per GCD nur ein Mitglied in der kritischen Klasse
  („Identisch in allen vier“, Punkt 3).

### Pflege auf dem Tank im Pull

**Jeder Heiler mit einer Sofortaktion dafür hält Regen oder eine Barriere auf dem Tank, solange dieser sich einer Gruppe
nähert oder sie bindet, und erneuert sie bei Ablauf und bei Verbrauch** (A184, A251). Weißmagier, Astrologe und Weiser
pflegen; der Gelehrte hat keine Sofortbarriere und pflegt nicht. Die Idee stammt aus WrathCombo (Konzept 15,
„V1: Vorbeugender HoT oder Schild auf den Tank im Pull“); Umfang, Erneuerung und Kriterium sind seine Vorgaben.

#### Seine Angaben zur Pflege

| Datum | Wortlaut | Einordnung |
|---|---|---|
| 27.09.2026 | „hatten wir doch schon mit dem hot des whm als standard vorhanden. schild bei schildheilern ist ebenso sinnvoll mit regelmäßiger erneuerung bei ablauf/verfall solange walltowall läuft. gleiche bedingungen wie bei whm hot. gibt es denn geringere instaschilde, die ohne aufwand erneuerbar sind, und die nicht overschilden?" | Hinweis (Weißmagier-Regen, am Code zu prüfen) und Vorgabe (Schildheiler: Schild mit Erneuerung bei Ablauf oder Verbrauch während Wall-to-Wall, Bedingungen wie beim Weißmagier-Regen), dazu eine Frage, beantwortet unter „Sofortaktionen der Heiler im Laufen“ |
| 27.09.2026 | „beim konzept zum preschild und prehot: der whm kann während des laufens den hot erneuern. das laufen ist also wichtig, ebenso die zeitverlustfreie erneuerung. weiterhin kann der whm während des laufens auch einen dot wirken. wenn man also das auf schildheiler und astro ausweiten will: ist der hot des astros instawirkbar? hat der astro einen insta-schadensspell? haben die schildheiler instaschilde? da während des laufens MP regenerieren, können es sogar vorzugsweise MP-verbrauchende schilde sein, solange sie insta sind. haben die schildheiler insta-schadensspells? stehenbleiben ist erst am ende des wall-to-walls, da wo der whm dann holy casted. wenn die anderen heiler ebenfalls stuns haben, diese so wie beim whm nutzen. das alles ebenfalls im vollständigen kritischen loop bearbeiten." | Hinweis (der Weißmagier erneuert Regen und wirkt einen DoT im Laufen, am Code zu prüfen); Präzisierung seiner V1-Vorgabe: Kriterium ist das Wirken **im Laufen** ohne Zeitverlust, also nur Sofortaktionen; MP-verbrauchende Sofortschilde ausdrücklich zulässig; Stehenbleiben erst am Ende des Wall-to-Wall (wo der Weißmagier Holy wirkt); Betäubungen der anderen Heiler wie beim Weißmagier nutzen; dazu vier Fragen nach Sofort-HoT und Sofort-Schadenszauber (Astrologe) sowie Sofortschild und Sofort-Schadenszauber (Schildheiler); voller kritischer Loop |
| 27.09.2026 | „beim gelehrten könnte evtl. die fee helfen? deren fähigkeiten mit prüfen im konzept" | Prüfauftrag: die Feen- und Seraph-Fähigkeiten des Gelehrten in die Pflege im Pull aufnehmen |
| 27.09.2026 | „also hat der gelehrte doch über die fee auch einen hot. der wie beim astro oder whm genutzt werden kann. da heiler dem tank folgen, sollten die 30y nicht so schlimm sein. was ist mit dots beim schildheiler? instacastbar? überhaupt vorhanden?" | Vorschlag: Aetherpact/Fey Union als Pre-HoT des Gelehrten wie Regen und Aspected Benefic; seine Einschätzung der 30-y-Grenze ist im Loop zu prüfen (die Fee folgt dem Gelehrten, der Tank läuft im Wall-to-Wall voraus); dazu eine Frage nach DoTs der Schildheiler — Antwort in der Tabelle unter „Sofortaktionen der Heiler im Laufen“ |
| 28.09.2026 | „punkt 2 ist uninteressant, da der heiler dem tank folgt" | Hinweis zur Spielweise (zur 30-y-Grenze von Fey Union): Der Heiler folgt dem Tank, die 30-y-Grenze der Fee trägt kein Argument gegen Aetherpact im Pull |
| 03.10.2026 | „ein schild kann auf zwei arten verschwinden: zeitablauf und durch aufbrauchen durch eingehenden schaden. also ist verfall das zweite, da ablauf parallel genannt wurde" | Präzisierung seiner V1-Vorgabe: Erneuert wird bei Ablauf **und** beim Aufbrauchen durch Schaden. Umgesetzt (A251) |

#### Sofortaktionen der Heiler im Laufen

Job-Guide, abgerufen 27.09.2026 und 17.12.2026. Kriterium seiner Präzisierung ist das Wirken im Laufen, also „Instant".

| Heiler | HoT oder Schild sofort | Schaden sofort | Betäubung |
|---|---|---|---|
| Weißmagier | Regen: sofort, 400 MP, 18 s; Göttlicher Segen (oGCD, Barriere 500 Potenz, 15 s, zwei Ladungen, 30 s) | Dia (DoT), Afflatus Misery, Glare IV | Holy, Holy III: 1,5 s Wirkzeit, Betäubung 4 s |
| Astrologe | Aspected Benefic: sofort, 400 MP, Regen 15 s; Schild nur unter Neutral Sect; Celestial Intersection (oGCD, Heilung 200, als Wirkung der Lehre Barriere 200 % davon, 30 s, zwei Ladungen, 30 s) | Combust III (DoT, 400 MP); Macrocosmos (180 s); Gravity II hat 1,5 s Wirkzeit | keine |
| Weiser | Eukrasia (sofort, Wiederaufnahme 1 s), dann Eukrasian Diagnosis: sofort, 800 MP, Schild 180 % der Heilung, nicht stapelbar mit Eukrasian Prognosis und Galvanize; Haima (oGCD, 120 s) | DoT Eukrasian Dosis I–III und Eukrasian Dyskrasia (Fläche), sofort über Eukrasia, 400 MP; Toxikon II (Addersting), Phlegma III (Ladungen), Dyskrasia II (Fläche) | keine |
| Gelehrter | kein Sofortschild ohne Seraphism: Adloquium hat 2 s Wirkzeit; Manifestation (sofort, 900 MP, Heilung 360, Barriere 180 % davon) nur unter Seraphism, das nur im Kampf geht und 20 s wirkt (180 s Abklingzeit), vor dem ersten Treffer also nicht; Excogitation (oGCD, 45 s, greift bei 50 % HP) | Ruin II; DoT Bio, Bio II, Biolysis (alle sofort, 300–400 MP); Art of War II (Fläche) | keine |
| Fee/Seraph (Gelehrter) | Whispering Dawn (oGCD, Gruppen-HoT 21 s, 60 s); Aetherpact/Fey Union (oGCD, HoT auf ein Ziel gegen Feenäther, endet, wenn das Ziel mehr als 30 y von der Fee entfernt ist); Embrace automatisch, nur Heilung; Seraph: Seraphic Veil automatisch mit Schild; Consolation (Seraph, oGCD, Gruppenheilung 250 und Barriere in gleicher Höhe, 30 s, zwei Ladungen, 30 s) | — | — |

Die Rollenaktionen der Heiler (Repose, Esuna, Lucid Dreaming, Swiftcast, Surecast, Rescue) enthalten keine Betäubung;
Repose ist Schlaf mit 2,5 s Wirkzeit. Swiftcast bleibt nach seiner Vorgabe für Wiederbelebungen.

**Seine Frage nach geringeren Sofortschilden** („gibt es denn geringere instaschilde, die ohne aufwand erneuerbar sind,
und die nicht overschilden?“): Ja. Göttlicher Segen (Weißmagier) und Celestial Intersection (Astrologe) sind oGCDs ohne
MP mit zwei Ladungen und 30 s Wiederaufladung; sie kosten keinen GCD und erneuern sich über ihre Ladungen. Consolation
ist eine Gruppenbarriere mit zwei Ladungen, nur solange Seraph steht; Haima steht in der Tabelle. In die Pull-Pflege
kommen sie nicht als eigene Aktion: Eine Ladung an der Grenze geht ohnehin auf das Mitglied, das ein Gegner angreift
und keine ihrer Barrieren trägt – im Pull der Tank (Konzept 08, „Die Stufen“, „Keine Ladung an der Grenze“). Die übrige
Ladung gehört der Abwehr: Legte die Pflege auch sie, stünde der nächste Tankbuster ohne sie.

#### Eine Regel für alle Heiler

Eine Regel auf der Stufe „Heiler“ („Universell zuerst“, CLAUDE.md; A184): `TryPullUpkeepOnTank` in
`CustomRotation_OtherInfo.Channels.cs`. Sie hält eine Sofort-Regen- oder Sofort-Barriereaktion auf dem Tank, solange er
sich einer Gruppe nähert oder sie bindet (`TankApproachingMobGroup`: genug Gegner in 20 y um den Tank – dieselbe
Zählvorgabe wie beim Weißmagier-Regen, seine Vorgabe „gleiche bedingungen wie bei whm hot“ –, nicht in Prüfungen und
Raids), und erneuert sie, sobald der Status fehlt oder innerhalb der Auffrischfrist endet. Eine verbrauchte Barriere
nimmt das Spiel vom Ziel; dieselbe Prüfung erneuert deshalb bei Ablauf wie bei Verbrauch. Nur die Aktion ist je Job
verschieden. Sie gilt auch vor dem Kampfbeginn: Die Sperre für Heilungen außerhalb des Kampfes (Konzept 07, „Heilung außerhalb des Kampfes“) lässt
genau diese Aktion durch, solange die Pflege sie verlangt (A1651). Die Regel gibt nie das MP aus, das die eigene Wiederbelebung braucht: Nach der Pflege bleibt die Rücklage aus Konzept 11,
„Das Mana für die Wiederbelebung“, also ihr Preis oder „Don't raise below this MP“, wo das höher steht. Dieselbe Rücklage hält
die Schadens-GCDs danach; beide zusammen lassen den Preis der Wiederbelebung stehen — meine Ableitung aus seiner Vorgabe, Swiftcast für Wiederbelebungen zu halten: Die Pflege ist vorbeugend;
fällt sie aus, heilen die übrigen Pfade den Treffer, wenn er kommt. Ein Toter, den der Heiler mangels MP nicht aufheben
kann, fehlt dagegen sicher für den Rest des Kampfes, mit seinem Schaden und seiner Heilung.

| Heiler | Aktion | Stand |
|---|---|---|
| Weißmagier | Regen, auch im Countdown | „Keep Regen on the tank through a pull", über die gemeinsame Regel |
| Astrologe | Aspected Benefic | „Keep Aspected Benefic on the tank through a pull", über die gemeinsame Regel |
| Weiser | Eukrasia + Eukrasian Diagnosis, beide sofort | „Keep Eukrasian Diagnosis on the tank through a pull", ab Werk **an** (A251: Er hat die Erneuerung bei Ablauf und Verfall ausdrücklich verlangt, Wortlaut unter „Seine Angaben zur Pflege“). Rang in der Eukrasia-Wahl: nach Flächen- und Einzelabwehr, vor den DoTs. Nicht gelegt, solange der Tank Galvanize oder Eukrasian Prognosis trägt (laut Wirktext nicht stapelbar): Der Tank trägt dann schon eine Barriere, und die Pflege hält eine, nicht die größte. Die Einzelabwehr dagegen sperrt nur Eukrasian Diagnosis und Galvanize (Upstream) und legt über eine Eukrasian Prognosis hinweg — richtig, weil die neuere Barriere des Weisen die ältere ganz ersetzt (Wiki „Eukrasian Diagnosis", Community-Quelle, nicht offiziell) und die der Diagnose größer ist (Heilung 300 × 180 % gegen 100 × 320–360 %, Job-Guide); vor einem Tankbuster ist das Zugewinn, kein verschenkter GCD. Keine Gesundheitsuntergrenze: Anders als Regen ist Eukrasian Diagnosis selbst der beste Sofort-GCD im Notfall. Außerhalb des Kampfs erst, wenn ein Gegner in Reichweite des Weisen ist — sonst nimmt die bestehende Eukrasia-Bereinigung den Status wieder ab. |
| Gelehrter | kein Sofortschild (Adloquium 2 s Wirkzeit; Manifestation erst unter Seraphism, also erst im Kampf) | nicht gebaut: Sein Kriterium ist das Wirken im Laufen, und Adloquium geht nur im Stehen; am Ende des Wall-to-Wall, wo der Gelehrte steht, kostete jede Erneuerung einen Flächen-GCD wie beim Weisen, aber 900 statt 800 MP und ohne Addersting, der einen Teil zurückgibt, und Heilung ohne GCD hat er dort genug (Lustrate, Sacred Soil, Excogitation, Fee). *Whispering Dawn als Vorab-HoT* (oGCD, Gruppen-HoT 21 s, 60 s Abklingzeit) ist geprüft und nicht gebaut: Es kostet auch beim ersten Schaden keinen GCD, vorab spart es also nichts; vor dem ersten Treffer heilen seine Ticks einen vollen Tank, und im Pull fehlt es dann 60 s, wenn er sinkt. RSR wirkt es, sobald jemand Heilung braucht, vor jeder GCD-Heilung. Sein Vorschlag Aetherpact/Fey Union als Vorab-HoT ist geprüft und nicht gebaut (A283): Aetherpact ist ein sofortiger oGCD, beim ersten Schaden kostet er im Pull keinen GCD, anders als Regen und Aspected Benefic, deren Vorab-Wirkung genau den GCD spart; vorab gewirkt verbraucht Fey Union je Takt 10 Feenäther an einem vollen Tank (Job-Guide: „Faerie Gauge is depleted by 10 periodically while HP is restored.“), während die Fee ohnehin mit Embrace auf Schaden antwortet. Weitere Gegenargumente: Jede andere Feenaktion (Whispering Dawn, Fey Illumination, Fey Blessing) beendet die Verbindung; Nachschub an Feenäther gibt es nur über Aetherflow-Aktionen, je +10. Die 30-y-Grenze zählt nicht, der Heiler folgt dem Tank (sein Hinweis). Ob die Fee während Fey Union Embrace aussetzt, ist nicht belegt. Er kollidiert zudem mit zwei bestehenden Einstellungstexten („Remove Aetherpact if … above 90 %", „Do not start Aetherpact if … above 80 %"), deren Zweck genau dieser Verbrauch an einem gesunden Ziel ist. |

#### Lagen: kein Tank, zwei Tanks, NPC-Tank

- *Kein Tank lebt oder keiner ist in der Gruppe:* Die Pflege ruht. Sie bereitet den vor, der ein Rudel sammelt; ohne Tank
  verteilen sich die Gegner auf mehrere Mitglieder, und jeder Schlag bringt eines davon rasch unter die Heilschwelle.
  Dort heilt der GCD, den die Pflege vorab ausgäbe, sofort und den Richtigen.
- *Zwei Tanks* (Kreszentia, Schatzkarten, Tiefe Gewölbe): Es zählt der mit Haltung, um ihn werden die Gegner gezählt und auf ihn geht
  die Pflege (`DataCenter.PartyTank`). Tragen beide oder keiner eine, der erste der Gruppenliste. Erreicht der Heiler ihn
  nicht, ruht sie, statt auf den Tank ohne Rudel zu gehen. *Preis:* Tragen beide Haltung und sammelt der zweite, steht die
  Pflege auf dem falschen; die Heilschwellen gelten für beide.
- *NPC-Tank* (Gemeinschaft, Trust): Die Rolle kommt aus der Gruppenliste und gilt für NPCs wie für Spieler; ohne erkannte Haltung
  trägt der zweite Teil der Regel. Er sammelt kleinere Gruppen; unter der eingestellten Gegnerzahl ruht die Pflege.

#### Was die Erneuerung im Kampf kostet

*Schlussfolgerung, am Spiel nicht gemessen.* Regen wird kurz vor dem Ende seiner 18 s erneuert, innerhalb der
Auffrischfrist. Eine Barriere bricht in einem großen Pull, sobald der Tank ihren Wert an Schaden nimmt. Bricht sie jeden
GCD, gehen die GCDs des Weisen an sie: je Erneuerung Eukrasia (1 s) und Eukrasian Diagnosis (1,5 s), zusammen 2,5 s,
so lange wie ein GCD, und 800 MP, nie unter die Wiederbelebungsreserve. **Das ist sein Wortlaut, nicht ein
Nebeneffekt:** „erneuerung bei ablauf/verfall solange walltowall läuft" (27.09.2026) nennt beides, und „da während des
laufens MP regenerieren, können es sogar vorzugsweise MP-verbrauchende schilde sein, solange sie insta sind" nimmt den
MP-Preis an.
- **Im Laufen** hat der Weise ohnehin nur Sofortaktionen; Dosis III mit Wirkzeit fällt dort nicht, die Erneuerung
  verdrängt eine Sofortaktion.
- **Beim Binden am Ende** läuft die Regel weiter. Meine Lesart seines Wortlauts: Das Stehenbleiben liegt am Ende des
  Wall-to-Wall („stehenbleiben ist erst am ende des wall-to-walls"), gehört also noch zu ihm. Dort schlagen alle Gegner,
  die Barriere bricht am häufigsten, und jede Erneuerung verdrängt einen Schadens-GCD: Dyskrasia II (Fläche um den
  Weisen, 170 Potenz je Gegner, dazu 170 Heilung auf das Kardion-Ziel, Wirktext) oder Dosis III. Der Tank bekommt eine
  Barriere von 540 (300 × 180 %) und 300 Heilung statt 170 Heilung; die Gruppe verliert je Erneuerung einen
  Flächenschaden, und der Pull dauert länger. Jede ganz aufgezehrte Barriere gibt dafür einen Addersting, und Toxikon II
  (380 am ersten Ziel, 190 an jedem weiteren) ersetzt ein Dyskrasia II: Bei drei Gegnern kostet die Erneuerung 510 und
  bringt 250 zurück, bei fünf 850 gegen 290, bei acht 1360 gegen 350 (Konzept 01, „Toxikon, wo es mehr bringt als der
  Füllzauber“). Netto kostet die Barriere von 540 bei drei Gegnern 260 Potenz. Bricht sie jeden GCD, kommt Toxikon II während des Pulls nicht an die Reihe;
  nach drei Brüchen ist der Vorrat voll, jeder weitere Addersting verfällt, und der Preis nähert sich den vollen 510. Die Barriere bricht nur, wenn der Tank ihren Wert an Schaden genommen
  hat: Die Erneuerung folgt gemessenem Schaden, nicht einer Annahme. Wie lange das geht, begrenzt die MP-Reserve für
  die Wiederbelebung.

Die Entfernung vom 05.09.2026 (Konzept 06, „2.1 SGE-Sustain stand vor jedem Schaden und ohne MP-Reserve“) traf eine
Barriere ohne Auftrag; seine Vorgabe ist dieser Auftrag. Deshalb ab Werk an (A251).

#### Anforderungen und tragende Annahmen

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| H1 | Schild bei Schildheilern mit Erneuerung bei Ablauf und Verbrauch, solange das Wall-to-Wall läuft, Bedingungen wie beim Weißmagier-Regen (seine Vorgabe, 27.09.2026; Präzisierung 03.10.2026) | solange genug Gegner in 20 y um den Tank stehen und der Inhalt weder Prüfung noch Raid ist, trägt der Tank Regen, Aspected Benefic oder Eukrasian Diagnosis des Heilers; fehlt der Status oder endet er in der Auffrischfrist, erneuert der nächste GCD ihn | „Eine Regel für alle Heiler“ | A184, A251 (statisch) | Mitschnitt: Zeile 26 der Aktion vom Heiler auf den Tank vor dem ersten Treffer eines Pulls und nach jeder Zeile 30 derselben Barriere, solange der Pull läuft |
| H2 | Nur was im Laufen ohne Zeitverlust geht (seine Präzisierung, 27.09.2026) | jede Aktion der Pflege ist ohne Wirkzeit | „Sofortaktionen der Heiler im Laufen“ | Job-Guide | Mitschnitt: Zeile 21 der Pflegeaktion ohne Zeile 20 davor |
| H3 | Swiftcast und MP bleiben für Wiederbelebungen (meine Ableitung aus seiner Vorgabe zu Swiftcast) | die Pflege fällt nie, wenn danach die Wirkkosten der eigenen Wiederbelebung nicht mehr gedeckt sind | „Eine Regel für alle Heiler“ | statisch | keiner |

**Tragende Annahmen**, je mit dem Lauf, der sie prüft:
- *Gegnerzahl als Zeichen des Pulls (H1):* Genug Gegner in 20 y um den Tank heißen, dass ein Pull bevorsteht oder läuft.
  Stimmt sie nicht – der Tank läuft an einem Rudel vorbei, ohne es zu ziehen –, gibt der Heiler GCDs und MP für eine
  Pflege ohne Treffer aus; die Reserve der Wiederbelebung begrenzt es. Lauf: Mitschnitt, Pflegeaktion auf den Tank, ohne
  dass ihn innerhalb ihrer Dauer ein Gegner trifft.
- *Verbrauch wie Ablauf (H1):* Eine verbrauchte Barriere nimmt das Spiel vom Ziel, sodass die Frage, ob der Status
  fehlt, Verbrauch und Ablauf gleich erkennt. Stimmt sie nicht, erneuert der Weise nur bei Ablauf. Lauf: Zeile 30 der
  Eukrasian Diagnosis vor dem Ende ihrer Dauer, gefolgt von einer neuen Zeile 26.
- *Kosten beim Binden (H1):* Schlussfolgerung, nicht gemessen („Was die Erneuerung im Kampf kostet“). Lauf: Zahl der
  Eukrasian Diagnosis je Pull gegen die Zahl der Dyskrasia II im selben Pull.

**Falsifikation.** *Kein Defekt:* Ohne die Regel trüge der Tank im Pull ohne Countdown keine Pflege, bis eine Heilregel
nach dem ersten Treffer greift; ob das je einen Tod kostete, ist nicht gemessen. Die Regel steht als seine Vorgabe,
nicht als Behebung eines gemessenen Fehlers. *Option falsch:* Beim Weisen kostet die Erneuerung beim Binden
Schadens-GCDs; seine Vorgabe nimmt diesen Preis an („Was die Erneuerung im Kampf kostet“). Beim Gelehrten wäre
Aetherpact ein Vorab-HoT; geprüft und verworfen (Zeile „Gelehrter“ der Tabelle). *Ausgeliefert, und nichts ändert sich:*
in Prüfungen und Raids, mit weniger Gegnern als der Zählvorgabe, beim Gelehrten und mit MP unter der Reserve greift die
Regel nicht.

**Optionen.** (0) Nullvariante: keine Pflege – im Pull ohne Countdown trägt der Tank nichts, bis eine Heilregel nach dem
ersten Treffer greift. (A) Gebaut: eine Sofortaktion je Heiler, erneuert bei Ablauf und bei Verbrauch, nie unter die
Reserve der Wiederbelebung. (B) Erneuerung nur bei Ablauf: Nach dem ersten großen Treffer bliebe der Tank des Weisen bis
zum Ablauf ohne Barriere; seine Präzisierung vom 03.10.2026 verlangt beides. (C) Aetherpact als Vorab-HoT des Gelehrten:
geprüft und verworfen (Zeile „Gelehrter“ der Tabelle). (D) Erneuerung nur im Laufen, nicht beim Binden: spart die
Schadens-GCDs des Weisen am Ende, gegen seinen Wortlaut, nach dem das Stehenbleiben zum Wall-to-Wall gehört. *Abwägung
im Kampf:* (A) stärkt: Der Tank kommt mit Regen oder Barriere am Rudel an, und die Erneuerung folgt gemessenem Schaden.
Schwäche: Beim Binden verdrängt jede Erneuerung des Weisen einen Schadens-GCD („Was die Erneuerung im Kampf kostet“).
Chance: Im Laufen regeneriert MP. Bedrohung: Läuft der Tank an einem Rudel vorbei, ohne es zu ziehen, pflegt der Heiler
ohne Treffer (tragende Annahme *Gegnerzahl als Zeichen des Pulls*). (0) lässt den ersten Treffer ungedeckt, (B) und (D)
widersprechen seinen Angaben, (C) verbraucht Feenanzeige an einem vollen Tank. Es überwiegt (A).

### Wo die Gruppe wirklich auseinanderläuft

Im Aufbau an drei Stellen: **Eukrasia-Vorstufe** (SGE), **Pet** (SCH) und
**Kartenlogik** (AST, komplett außerhalb `GeneralGCD`). Alles andere ist
dieselbe Leiter mit anderen Aktionsnamen; die Unterschiede in Pflege und Voreinstellung stehen in der Tabelle.

---

## Tanks (PLD · WAR · DRK · GNB)

```mermaid
flowchart TD
    A[GeneralGCD] --> B[Ressource: Kartuschen / Blut / Beast Gauge]
    B --> C{Gegneranzahl}
    C -- "≥ AoeCount" --> D[AoE-Combo]
    C -- "sonst" --> E[ST-Combo]
    D --> F[Ranged-Pull-Fallback]
    E --> F
    F --> G[base.GeneralGCD]

    H[DefenseAreaAbility] --> J[Reprisal-Sustain]
    L[DefenseSingleAbility] --> J

    style J fill:#36c,color:#fff
```

### Identisch in allen vier

1. **Ressource → AoE/ST-Verzweigung → Combo → Ranged-Fallback.** Gleiche
   Makrostruktur, gleiche Reihenfolge.
2. **Ranged-Pull-Fallback am Ende von `GeneralGCD`**, direkt vor `base`, nur
   durch das eigene `CanUse` gegated: Tomahawk (WAR), Lightning Shot (GNB),
   Shield Lob (PLD), Unmend (DRK). Vier strukturgleiche Zeilen.
3. **Flächen-Combo ab zwei Gegnern, wo der Tank Gegner für andere hält** (eigene Haltung, ein weiteres Mitglied in der
   Gruppe); allein oder ohne Haltung ab der Zahl, bei der sie je GCD mindestens so viel bringt wie die Einzelziel-Combo
   („Allein und ohne Haltung: die Flächen-Combo nach ihrem Schaden“): `AoeCount = 2` für Overpower, Unleash, Total Eclipse und Demon Slice, bei
   allen vier ausdrücklich gesetzt (allgemeine Voreinstellung 3); je Aktion einstellbar über „Targets needed to use
   this action“. Die Zahl ist eine Sicherheitsregel mit Preis:
   - *Nutzen:* Jeder Füll-GCD trifft beide Gegner, und die Flächen-Aktionen tragen laut Wirktext zusätzliche
     Feindseligkeit (Job-Guide, Patch 7.5: Overpower, Mythril Tempest, Total Eclipse, Prominence, Unleash, Stalwart
     Soul, Demon Slice und Demon Slaughter mit erhöhter Feindseligkeit als Zusatzeffekt; die Einzelziel-Combos ohne
     ihn). Weil die Ausgaben unter ihrer Lohn-Schwelle auf dem Ziel bleiben
     („Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“), ist die Combo bei zwei und drei Gegnern die
     GCD-Quelle für Feindseligkeit am zweiten Gegner.
   - *Preis gegen genau zwei Gegner*, Potenz je Füll-GCD, Fläche gegen Einzelziel, Leisten ungerechnet. Unter Stufe 84
     zahlt ihn nur der Krieger mit 10 Potenz, darüber wächst er mit den Merkmalen der Stufen 84 und 94, die nur die Einzelziel-Combo stärken:

     | Tank | ab 94 | 84 bis 93 | darunter, mit beiden Schritten der Flächen-Combo |
     |---|---|---|---|
     | Krieger | 250 gegen 360 | 250 gegen 313 | 250 gegen 260 |
     | Dunkelritter | 280 gegen 387 | 260 gegen 267 | 260 gegen 237 |
     | Revolverklinge | 260 gegen 380 | 260 gegen 287 | 260 gegen 237 |
     | Paladin, mit der Atonement-Kette (ab Stufe 76) | 340 gegen 418 | 340 gegen 360 | 340 gegen 318, ohne sie 340 gegen 257 |

     Summanden ab 94: Overpower 110 und Mythril Tempest 140 gegen Heavy Swing 240, Maim 340, Storm's Path 500; Unleash
     120 und Stalwart Soul 160 gegen Hard Slash 300, Syphon Strike 380, Souleater 480; Demon Slice 100 und Demon
     Slaughter 160 gegen Keen Edge 300, Brutal Shell 380, Solid Barrel 460; Total Eclipse 120 und Prominence 220 gegen
     Fast Blade 220, Riot Blade 330, Royal Authority 460, Atonement 460, Supplication 500, Sepulchre 540 (Wirktexte,
     Merkmalstexte der Stufen 84 und 94 in xivapi v2; die Combo-Potenzen unter Stufe 94 aus dem Community-Wiki
     consolegameswiki, wörtlich gelesen 30.12.2026).
   - *Abweichung von der Referenz:* The Balance setzt die Flächen-Combo erst ab drei Zielen an (Warrior Basic Guide,
     Zusammenfassung der Zielzahlen: bei zwei oder weniger Zielen Storm's Eye und Storm's Path; Gunbreaker Basic Guide:
     Demon-Slaughter-Combo ab drei; beide Stand Patch 7.4, wörtlich gelesen 17.12.2026). Die Referenz rechnet auf
     Schaden.
   - *Maß der Wahrscheinlichkeit:* zwei Gegner in 5 y um den Tank.
   - Die Bilanz gegen den Preis steht unter „Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“,
     *Optionen, Flächen-Combo ab zwei Gegnern*. Die Zahl stammt aus Upstreams Vorgänger (24.02.2024), ohne Begründung
     dort; sie bleibt aus den Gründen dieser Bilanz.
4. **Kein Raise.** Die GCD-Heilung des Paladins steht unter „Wo die Gruppe auseinanderläuft“.
5. **Reflexion in Flächen- und Einzelabwehr** über `UseReprisal`, die zentrale Regel für Gegner-Debuffs
   (Konzept 03, „C2“), bei allen vier. Am Tankbuster wartet sie (`KeepsPartyHelpForRaidwide`, für jede Rolle), wenn
   jeder Getroffene gedeckt ist und ein Raidwide nach ihrem Ende und vor ihrer neuen Bereitschaft
   angesagt ist; sie weicht bei Gefährdungsklasse 1 (Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“; A244).
6. **Abtausch (Arm’s Length) im Pull für seine Verlangsamung, nie auf einen Boss** (`ArmsLengthSlowsPull`, A194, A236):
   Option „Use Arm's Length on a pull for its Slow", je Tank, ab Werk an. Abtausch mindert den Treffer nicht, der ihn
   auslöst; sein Wert ist die Verlangsamung der folgenden Angriffe eines Rudels, und an einem Boss-Tankbuster bringt er
   nichts (sein Hinweis vom 01.10.2026, Boss allein in der Arena). Ein Pull sind so viele Gegner in Reichweite wie die
   globale Zahl „Use tank mitigation when this many enemies target you" der Abwehr (Dunkelritter: seine Barrierenzahl,
   dazu die Barrierenrückhaltung); Bosse zählen nicht (`SlowableHostilesInRange`): Von 33 Gegnern mit Bossrang, die in
   Abtausch schlugen, nahm in 27 Mitschnitten keiner Gemach an, von 223 Rudelgegnern der Dungeons 189 (A1483). Nicht,
   solange die Gruppe schon
   verlangsamt ist, und nicht, solange BossModReborn einen Rückstoß nach Wirkende (6 s, Wirktext) und vor Ende der
   Abklingzeit ankündigt (A212, A219); einen Rückstoß innerhalb der Wirkung deckt der Einsatz mit ab. Ohne Modul gibt es
   keine Ankündigung: Abtausch fällt im Pull, und ein Rückstoß in den folgenden 120 s (Abklingzeit, Wirktext) trifft
   ohne ihn – der Preis der Option in Inhalten ohne Modul. Die zentrale Rückfallstufe der Einzelabwehr wirkt ihn nur für
   Rotationen ohne eigene Pull-Regel (`HasOwnArmsLengthPullRule`) und nur unter derselben Bedingung. Er kostet nur die
   eigene Abklingzeit, 120 s; deshalb geht er im Pull erst, wenn der gemessene Verlauf ihn braucht, wie jede Minderung
   außer der kurzen (Konzept 09, „Die Abwehr im Pull“).

### Wo die Gruppe auseinanderläuft

| | PLD | WAR | DRK | GNB |
|---|---|---|---|---|
| `EmergencyAbility` | ✓ Reborn | ✓ Basisschicht (Holmgang) | ✓ Basis + Reborn | ✓ Basis + Reborn |
| `HealSingleGCD` | ✓ Clemency | – | – | – |
| `HealSingleAbility` | – | ✓ | ✓ | ✓ |
| `MyInterruptGCD` | ✓ | – | – | – |

### Ansturm der Tanks im Kampf

Ein Ansturm mit Ladungen geht bei jedem Tank im Kampf als Schaden nur hinter einer Option, ab Werk aus, und auch
eingeschaltet nur gegen einen Boss (`IsBossFromIcon`); ohne sie bleibt er der Bewegung
(`MoveForwardAbility`). Betroffen sind Intervene (Paladin, „Use Intervene for damage in combat“) und Onslaught (Krieger,
„Use both stacks of Onslaught during burst while standing still“ und „… when its about to overcap …“); Trajectory
(Revolverklinge) und Shadowstride (Dunkelritter) nutzen die Rotationen nur zur Bewegung. Zum Pull springt der
Dunkelritter nur, wenn der Spieler „Use Shadowstride“ als „Opener action“ wählt (ab Werk Unmend): in der letzten halben
Sekunde des Countdowns und nur auf ein Ziel außerhalb der Nahkampfreichweite (A1295). Grund: Eine ganze Sekunde vorher
stünde der Boss schon vor dem Ende des Countdowns im Kampf, bevor die Zauber der Gruppe unterwegs sind; und in
Reichweite kostete der Sprung eine Ladung und brächte nur etwas Feindseligkeit, die der erste GCD ohnehin setzt; Schaden macht er nicht.
- *Grund* (seine Vorgabe, 20.11.2026, A954):
  „warum werden bei tanks auch die anstürmeffekte im nahkampf als angriff genutzt? … gerade bei wall to wall pulls rennt
  doch der tank zur nächsten gruppe und nutzt dafür das heranspringen. das ist durch den verbrauch im kampf weg … wenn
  überhaupt, dann solche nutzungen im kampf als option, aber eben nicht per default an.“
  Seine Präzisierung desselben Tages:
  „bei kämpfen direkt beim endboss mag das manchmal klappen, da keine großen wege, aber nicht bei dungeon instanzen, ally-raid“.
  Bis zum Tod eines Bosses folgt kein Rudel, für das die Ladung fehlen könnte.
- *Im Kampf:* Im Burst fehlen dem Paladin bis zu zwei Intervene, dem Krieger bis zu drei Onslaught an Schaden (The
  Balance gibt sie dort aus); dafür springt der Tank nach dem Rudel mit voller Ladung zum nächsten. Wer den Schaden am
  Boss will, schaltet die Option ein (CLAUDE.md, „Spielweise“). Abgleich mit The Balance: Konzept 14, „Tanks“.

*Optionen:* (0) Nullvariante: die Rotationen von Upstream, die den Ansturm im Kampf als Schaden ausgaben – im
Wall-to-Wall fehlt die Ladung für den Weg zum nächsten Rudel. (A) Gebaut: Schaden nur hinter einer Option, ab Werk aus,
eingeschaltet nur gegen einen Boss. (B) Die Option ohne Bossbedingung: eingeschaltet fehlte die Ladung im Dungeon wie in
(0). (C) Ab Werk an gegen einen Boss: widerspricht seiner Vorgabe „nicht per default an“. *Abwägung im Kampf:* (A)
stärkt: Der Tank springt nach jedem Rudel mit voller Ladung zum nächsten. Schwäche: Am Boss fehlen ab Werk bis zu zwei
Intervene und drei Onslaught an Schaden. Chance: Wer den Schaden am Boss will, schaltet ihn ein. Boss heißt hier der
Rang im Spielblatt, nicht die geschätzte Lebensdauer: Sie hielt Rudelgegner in 11 % der Sekunden für einen Boss (A1483),
und dort ginge die Ladung. (0) und (B) nehmen den Weg, (C) seine Voreinstellung. Es überwiegt (A).
*Falsifikation:* (1) *Kein Defekt mit Upstreams Ansturm:* widerlegt durch seine Vorgabe und den Wall-to-Wall-Pull, für
den die Ladung fehlt. (2) *Option falsch:* Ein Boss ohne Rang im Blatt bekäme den Ansturm nicht; das kostet nur Schaden. (3) *Ausgeliefert, und nichts ändert sich?*
Bei der Revolverklinge und dem Dunkelritter, deren Rotationen den Ansturm schon nur zur Bewegung nutzen, und mit
eingeschalteter Option gegen einen Boss.
*Messweg:* Mitschnitt eines Dungeons mit Paladin oder Krieger: zwischen zwei Rudeln eine Zeile 21 von Intervene oder
Onslaught auf einen Gegner des nächsten Rudels; mit der Option aus keine Zeile 21 davon auf ein Ziel, das schon in
Nahkampfreichweite steht (Abstand aus Zeile 261).

### Ausgaben in der Fläche erst, wo sie mindestens so viel bringen

**Sachstand:** Die Ausgabe-Aktionen von Krieger und Dunkelritter gehen in die Fläche erst, wo sie auf den Gegnern in
ihrer Reichweite mindestens so viel Potenz bringen wie die Einzelversion auf einem – nach den Wirktexten des laufenden
Patches (`CustomRotation.AreaWorthOver`, `ActionTooltip.AreaAtLeastSingle`; A473). Die Gegnerzahl der Aktion bleibt
die Untergrenze („Targets needed to use this action"). Bei Gleichstand geht die Fläche: gleicher Schaden,
Feindseligkeit auf allen. Die Flächen-Combo (Overpower, Unleash, Total Eclipse, Demon Slice) bleibt bei 2 Gegnern für
die Feindseligkeit („Identisch in allen vier").

| Paar (Wirktext, Patch 7.5) | Lohnt ab |
|---|---|
| Krieger: Decimate 180 gegen Fell Cleave 580 (ab Stufe 94) | 4 |
| Krieger: Decimate 180 gegen Fell Cleave 520 (Stufe 60–93) | 3 |
| Krieger: Chaotic Cyclone 200 gegen Inner Chaos 700 (beide kritisch direkt) | 4 |
| Krieger: Orogeny 150 gegen Upheaval 420 | 3 |
| Krieger: Chaotic Cyclone 200 (kritisch direkt) gegen Fell Cleave 520 (Stufe 72–79, vor Inner Chaos) | 2 |
| Krieger: Steel Cyclone 160 gegen Fell Cleave 520 (Stufe 54–59) | 4 |
| Krieger: Steel Cyclone 160 gegen Inner Beast 330 (Stufe 45–53) | 3 |
| Dunkelritter: Quietus 240 gegen Bloodspiller 600 (unter Stufe 94 200 gegen 500) | 3 |
| Dunkelritter: Flood of Shadow 160 gegen Edge of Shadow 460 (darunter Flood/Edge of Darkness 100/300) | 3 |
| Dunkelritter: Impalement 300 gegen Torcleaver 820 (der stärkste Schritt der Delirium-Combo) | 3 |

Die Stufen der Krieger-Zeilen folgen dem Job-Guide: Inner Beast wird mit Stufe 54 zu Fell Cleave, Steel Cyclone mit 60
zu Decimate, Chaotic Cyclone kommt mit 72, Inner Chaos mit 80; Fell Cleave steigt mit 94 von 520 auf 580. Der Code
liest den Wirktext in der Fassung der eigenen, auch der angeglichenen Stufe (`ActionTooltip.Text`) und rechnet deshalb in
jedem Stufenbereich mit den dort geltenden Zahlen. Zwischen 72 und 79 steht ein sicher kritischer
Direkttreffer gegen einen gewöhnlichen Treffer. [Schätzung: Er bringt rund das 1,6- bis 1,75-Fache eines Durchschnittstreffers; bei zwei
Gegnern genügt das 1,3-Fache (520 gegen 400).] Deshalb geht Chaotic Cyclone dort ab der Gegnerzahl der Aktion (ab Werk 2), ohne
Vergleich der bloßen Potenz, und trifft dabei beide Gegner (A1427). Bereit ist die Aktion, sobald sich Decimate in sie verwandelt; Fell
Cleave verwandelt sich erst ab Stufe 80 in Inner Chaos und sagt darunter nichts über sie.

The Balance stimmt für den Krieger überein (Decimate und Chaotic Cyclone ab 4, Orogeny ab 3; Stand des Guides 7.4,
27.12.2025, an 7.5 nicht angepasst – die Rechnung aus den Wirktexten von 7.5 kommt auf dieselben Zahlen). **Im Kampf:**
Unter der Zahl der Tabelle bleiben Inner Release und die Blut-Ausgaben auf dem Ziel – bei zwei Gegnern Fell Cleave 580
statt Decimate 360, Inner Chaos 700 statt Chaotic Cyclone 400. Die Feindseligkeit auf dem zweiten und dritten Gegner
hält die Flächen-Combo: Sie läuft zwischen den Ausgaben weiter, trifft jeden Gegner und trägt zusätzliche
Feindseligkeit („Identisch in allen vier“, Punkt 3). *Preis:* Unter Inner Release gehen bis zu vier GCDs in Folge auf
ein Ziel (drei Fell Cleave und Inner Chaos). Vorher trifft er jeden Gegner in Reichweite zweimal („Ein
Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten“). Ab der Zahl der Tabelle gehen die Ausgaben in die Fläche.

**Ohne eigene Lohn-Schwelle:** Paladin – Holy Circle und Holy Spirit sind unter Divine Might (250/500) und Requiescat
(350/700), wo sie in der Rotation fallen, bei zwei Gegnern gleich stark. Die Abyssal Drain des Dunkelritters vergleicht
nach derselben Rechnung (A391). Die Revolverklinge folgt derselben Rechnung mit eigener Zählung im Pull (Fated Circle
300 gegen Burst Strike 420, ab 2; Konzept 01, „GNB“, „Feindseligkeit im Pull: Patronen in der Fläche“).

*Optionen, Lohn-Schwelle der Ausgaben:* (0) Nullvariante: Die Ausgaben bleiben immer auf dem Ziel – gegen fünf Gegner
Fell Cleave 580 statt Decimate 900 und keine Feindseligkeit aus den Ausgaben auf den übrigen. (A) Eine feste Gegnerzahl
je Aktion ohne Wirktext (allgemeine Voreinstellung 3): Decimate ginge bei drei Gegnern mit 540 statt Fell Cleave 580 und
bliebe nach einem Patch, der die Potenzen verschiebt, auf der alten Zahl. (B) Gebaut: die Fläche ab der Gegnerzahl, bei
der sie nach den Wirktexten mindestens die Einzelversion bringt, bei Gleichstand die Fläche. (C) Die Ausgaben in die
Fläche ab zwei Gegnern, für die Feindseligkeit: bei zwei Gegnern 220 Potenz je Fell Cleave und 300 je Inner Chaos
weniger. *Abwägung im Kampf:* (B) stärkt: Jede Ausgabe bringt den größeren Schaden, und ab der Schwelle trägt sie
Feindseligkeit auf alle. Schwäche: Unter Inner Release gehen bis zu vier GCDs in Folge auf ein Ziel (*Preis*). Chance:
Die Schwelle folgt den Wirktexten des laufenden Patches. Bedrohung: Sie vergleicht nur Potenz; wo eine Seite sicher
kritisch trifft und die andere nicht (Stufe 72–79), gilt sie deshalb nicht. (0) verliert Schaden und Feindseligkeit ab der Schwelle, (A) verliert Schaden unter
ihr und veraltet mit dem Patch, (C) zahlt Schaden für Feindseligkeit, die die Flächen-Combo schon trägt. Es überwiegt
(B).

*Optionen, Flächen-Combo ab zwei Gegnern* („Identisch in allen vier“, Punkt 3): (0) Nullvariante: die allgemeine
Voreinstellung 3 – gegen zwei Gegner trägt beim Krieger und beim Dunkelritter kein GCD Feindseligkeit auf den zweiten,
weil auch jede Ausgabe dort auf dem Ziel bleibt (Tabelle). (A) Gebaut: ab zwei bei allen vier. (B) Je Tank nach Potenz:
der Paladin ab zwei (340 gegen 337), die übrigen ab drei wie die Referenz. (C) Ab zwei nur, solange ein Gegner in
Reichweite der Combo nicht dich anvisiert, sonst ab drei: Die Zahl der Gegner, die dich anvisieren, liest RSR schon für
die Abwehr (Punkt 6). *Abwägung im Kampf:* (A) stärkt: Jeder Füll-GCD trägt Feindseligkeit auf beide Gegner, bevor ein
Damage Dealer sie zieht. Schwäche: der *Preis gegen genau zwei Gegner* (110, 107 und 120 Potenz je Füll-GCD). Chance:
Die Gegnerzahl ist je Aktion einstellbar. Bedrohung: Zwei Gegner, die beide schon den Tank angreifen, kosten denselben
Preis ohne Nutzen. (0) und (B) lassen den zweiten Gegner beim Krieger und beim Dunkelritter ohne Feindseligkeit aus
GCDs. (C) deckt sich mit der Regel für einmal getroffene Gegner, die auch bei einer höheren Gegnerzahl zwei Treffer auf
jeden legt und einen abgewandten zurückholt; über sie hinaus trägt (A) also die Treffer ab dem dritten. Der Preis von
(C): Wendet sich der zweite Gegner einem Damage Dealer zu, trifft er ihn, bis der nächste GCD des Tanks die
Flächen-Combo wirkt. Diese Treffer senken die Verluste noch einmal: nach zwei Treffern verlor der Tank 11 von 770
Gegnern, nach vier 2 von 617. *Messung (27 Mitschnitte, Gruppen aus vier):*
Genau zwei Gegner traf die Flächen-Combo in 4 bis 14 % der Combo-GCDs eines Tanks (Revolverklinge 45 von 1.109, Dunkelritter unter RSR
51 von 766, Krieger 147 von 1.890, Paladin 98 von 694). (C) brächte dem Dunkelritter dort 107 Potenz je GCD, [Schätzung: rund ein Prozent
seines Schadens, zwei Promille des Schadens der Gruppe]. Dafür endeten nach dem zweiten Treffer alle weiteren auf dem zweiten Gegner,
und das Risiko, ihn zu verlieren, sinkt mit jedem Treffer weiter („Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den
Einzelzielketten“, Tabelle). Es überwiegt (A), solange der Tank für andere hält; ohne diesen Nutzen bleibt nur ihr Preis.

### Allein und ohne Haltung: die Flächen-Combo nach ihrem Schaden

**Was gilt (A1619):** Der Grund der Zwei ist die Feindseligkeit auf dem zweiten Gegner. Allein greift jeder Gegner den Tank
ohnehin an; ohne Haltung hält er keinen, und zusätzliche Feindseligkeit nützt niemandem. Ebenso, wenn jeder weitere
Gegner in Reichweite der Combo einen anderen lebenden Tank angreift, etwa den zweiten der Gruppe oder den einer anderen Gruppe der Allianz:
Er soll ihn halten. In allen drei Lagen beginnt die Flächen-Combo deshalb erst, wo sie je GCD mindestens so viel bringt wie die Einzelziel-Combo, gerechnet aus den
Wirktexten der eigenen Stufe über alle gelernten Schritte beider Combos, beim Paladin samt Atonement-Kette
(`AreaComboPays`). Ab Stufe 94 sind das drei Gegner bei allen vier; unter 84 bleiben es zwei beim Dunkelritter, bei der
Revolverklinge und beim Paladin. Eine begonnene Flächen-Combo läuft zu Ende: Ihr zweiter Schritt
trifft zwei Gegner mit 280 bis 440, der erste Einzelziel-Schritt bringt 220 bis 300. Die Gegnerzahl der Aktion bleibt
die Untergrenze. Unter Delirium geht der Dunkelritter wie sonst ab zwei in die Fläche, wenn keine Delirium-Aktion
möglich ist, weil seine Einzelziel-Combo dort ruht.

*Im Kampf:* Allein gegen zwei Gegner fallen sie mit 360 statt 250 Potenz je Füll-GCD (Krieger, Stufe 100) früher, und der
Tank nimmt kürzer Schaden; zuerst fällt der angegriffene und mit ihm die Hälfte der Schläge. Der zweite Tank einer
Achtergruppe gegen Boss und Begleiter verliert keine Potenz an eine Feindseligkeit, die der Haupttank halten soll.
*Optionen:* (0) Nullvariante: der Preis ohne Nutzen. (A) Ab drei als feste Zahl in beiden Lagen: unter Stufe 84 bei drei
Tanks zu hoch. (B) Gebaut. (C) Dasselbe auch in der Gruppe mit Haltung: „Optionen, Flächen-Combo ab zwei Gegnern“.
*Gegenthese:* Ohne Haltung, weil er sie vergaß, verlöre der Tank Gegner an andere. RSR setzt die Haltung selbst, wenn kein
anderer Tank sie trägt („Use tank stance“, ab Werk an); ohne sie hält auch die Flächen-Combo nicht (A1390).
*Preis:* Der zweite Tank steht ohne Haltung schlechter da, wenn der erste stirbt: Bis er sie annimmt, hat der zweite Gegner
bis zu zwei Treffer weniger von ihm. Danach gilt „Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den
Einzelzielketten“.

### Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten

**Was gilt (A1426):** Droht ein Gegner im Kampf dem Tank zu entgleiten und würde die gewählte Aktion ihn verfehlen, wirkt der
Tank stattdessen seine Flächen-Combo, wenn sie ihn erreicht. Ein Gegner droht zu entgleiten, wenn
- er ein Mitglied der Gruppe angreift, das kein Tank ist, solange der Tank seine Feindseligkeit nicht schon anführt und nicht
  schon zwei Flächen des Tanks ihn ohne Wirkung trafen, oder
- er den Tank angreift und dieser ihn in diesem Kampf höchstens einmal getroffen hat (Autoangriffe nicht mitgezählt).

Ein Gegner auf einem anderen Tank zählt nicht. Die Regel gilt für alle vier Tanks und jede Rotation, nur mit der eigenen Haltung und
nur mit einem weiteren Mitglied in der Gruppe. Eine Aktion, die ihn selbst mittrifft (Confiteor, Holy Circle, Double Down, Decimate,
Quietus), bleibt. Eine begonnene Gnashing-Fang- oder Reign-Kette läuft zu Ende, und unter Inner Release, Berserk, Delirium und
Requiescat wartet die Flächen-Combo, sobald ein weiterer GCD eine Ladung verfallen ließe.

*Messung (27 Mitschnitte, Gruppen aus vier mit einem Tank, 1.644 Gegner mit Autoangriffen):* 53-mal wandte sich ein Gegner nach
Autoangriffen auf den Tank einem anderen Mitglied zu, je nach Zahl der Treffer, die der Tank bis dahin auf ihm hatte:

| Treffer des Tanks | alle Dungeons: verloren von | fünf Dungeons ab Stufe 80 mit Verlusten: verloren von |
|---|---|---|
| 1 | 26 von 750 | 19 von 294 |
| 2 | 11 von 770 | 5 von 306 |
| 3 | 7 von 705 | 2 von 290 |
| 4 | 2 von 617 | 1 von 248 |

Der zweite Treffer senkt das Risiko in den fünf Dungeons auf ein Viertel, der dritte spart noch einmal einen von hundert Gegnern und
kostete in jedem Rudel einen weiteren GCD; deshalb zwei. Je Tank: Revolverklinge 21 von 281, Paladin 18 von 272, Krieger 9 von 605,
Dunkelritter 5 von 486. Unter RSR spielte darin nur ein Dunkelritter: null von 160. Keiner der 53 Verluste fiel auf einen Gegner, der
allein kämpfte. *Grenzen der Messung:* Treffer zählen dort mit Autoangriffen; ob die anderen Tanks ihre Haltung trugen, ist nicht
geprüft; die Ursache eines Wechsels (Schaden, Heilung, Mechanik) ist je Fall nicht getrennt.

*Im Kampf:* Der Krieger wirft gegen zwei oder drei Gegner unter Inner Release nicht mehr vier GCDs auf einen, bevor er die anderen
zweimal getroffen hat; ebenso der Dunkelritter mit der Delirium-Kette, der Paladin mit Goring Blade und die Revolverklinge mit
Gnashing Fang. *Preis:* Zu Beginn eines Rudels rückt eine Einzelzielausgabe um bis zu zwei GCDs nach hinten, und ruft ein Boss
Zusatzgegner, gehen bis zu zwei GCDs in die Fläche.

*Optionen:* (0) Nullvariante: Die ersten GCDs unter dem Verstärker gehen auf einen Gegner. (A) Nur für die Revolverklinge, an der der
Hinweis auffiel: Der Krieger hat dieselbe Lücke unter Inner Release. (B) Zusätzlich ab dem zehnfachen fremden Schaden eingreifen: Von
den Verlusten in den fünf Dungeons lagen 26 von 29 bei höchstens zwei Treffern; das Verhältnis fände kaum weitere und verlangte eine
Buchführung über den Schaden aller. (C) Gebaut. (D) Dazu ein Fernangriff auf jeden Gegner außerhalb der Fläche: kostet je Gegner einen
GCD; „Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt“ holt ihn, sobald er sich abwendet.
*Abwägung im Kampf:* (C) stärkt: Heiler und Damage Dealer bekommen seltener einen Gegner. Schwäche: der *Preis*. Chance: Die Regel
sitzt vor jeder Rotation, auch einer fremden. Bedrohung: Ein Gegner, der aus einer Mechanik heraus ein Mitglied verfolgt, dreht auf
keine Fläche; nach zweien gibt die Regel ihn auf.
*Falsifikation:* (1) *Kein Defekt?* Unter RSR ist kein Verlust gemessen, aber nur an einem Dunkelritter, dem Tank mit den wenigsten
Verlusten; für die Revolverklinge, den mit den meisten, liegt der Hinweis vor (Konzept 01, „GNB“). (2) *Option falsch?* Die Treffer
des Tanks wären dann ohne Einfluss auf das Risiko; die Tabelle zeigt das Gegenteil. (3) *Es ändert sich nichts?* Ab vier Gegnern geht
der Krieger, ab drei der Dunkelritter schon ohne die Regel in die Fläche; sie wirkt beim Krieger bei zwei und drei, beim Dunkelritter bei zwei, dazu beim Paladin und bei der Revolverklinge.
*Nachsteuerung:* Wendet sich ein Gegner nach zwei Treffern doch ab, holt ihn die erste Bedingung mit dem nächsten GCD; die
Protokolldatei schreibt jeden Eingriff und jeden solchen Verlust.

**Anforderungen und tragende Annahmen der Flächenregeln:**

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| F1 | Sicherheit vor Schaden (CLAUDE.md, „Spielweise“); die Regel ist meine Ableitung | In der Gruppe und mit eigener Haltung wirken alle vier Tanks gegen zwei und mehr Gegner in Reichweite die Flächen-Combo als Füll-GCD; allein oder ohne Haltung erst, wo sie je GCD mindestens die Einzelziel-Combo bringt | „Identisch in allen vier“, Punkt 3 | Wirktexte (Feindseligkeit als Zusatzeffekt) | Mitschnitt eines Pulls: Zeile 22 der Flächen-Combo mit zwei Zielen, keine Zeile 21 der Einzelziel-Combo, solange zwei Gegner stehen |
| F2 | Schaden, wo die Sicherheit es zulässt; die Regel ist meine Ableitung (A473) | Eine Ausgabe geht in die Fläche ab der Gegnerzahl der Tabelle, darunter auf das Ziel | dieser Abschnitt | Wirktexte des laufenden Patches | Mitschnitt: Zeile 22 der Flächenversion mit mindestens der Zahl der Tabelle als Ziele, Zeile 21 der Einzelversion bei weniger |
| F3 | Sein Hinweis vom 31.10.2026 (Feindseligkeit der Revolverklinge im Pull) | Ab Stufe 72 geht eine Patrone gegen zwei Gegner auf Fated Circle, Gnashing Fang beginnt gegen drei nicht | Konzept 01, „GNB“, „Feindseligkeit im Pull: Patronen in der Fläche“ | The Balance, Wirktexte | Mitschnitt eines Pulls der Revolverklinge: Zeile 22 von Fated Circle, keine Zeile 21 von Gnashing Fang bei drei und mehr Gegnern |
| F4 | Sein Hinweis vom 31.10.2026, auf alle Tanks übertragen; Sicherheit vor Schaden | Jeder Gegner in Reichweite der Flächen-Combo, der auf dem Tank steht, hat zwei Treffer von ihm, bevor eine Einzelzielaktion ihn auslässt | „Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten“ | Messung an 27 Mitschnitten | Protokollzeile „enmity: area first“, danach keine Zeile „turned to a member“ für diesen Gegner |

**Tragende Annahme (F1, F2):** *Die Flächen-Combo zwischen den Ausgaben hält die übrigen Gegner, während unter Inner
Release bis zu vier GCDs auf ein Ziel gehen* (*Schätzung* unter *Preis*). Stimmt sie nicht, wendet sich ein Nebengegner
in diesen GCDs einem Damage Dealer oder Heiler zu. Lauf: ein Mitschnitt eines Krieger-Pulls mit Inner Release.
*Vorhersage:* bestätigt, wenn zwischen dem ersten und dem letzten Ziel-GCD unter Inner Release kein Nebengegner ein
Mitglied außer dem Tank trifft (Zeile 21 oder 22, Quelle der Gegner, Ziel kein Tank); widerlegt, wenn einer es tut.

*Falsifikation:* (1) *Kein Defekt ohne die Regeln:* widerlegt an den Zahlen – ohne Lohn-Schwelle Decimate 360 gegen Fell
Cleave 580 bei zwei Gegnern; ohne Flächen-Combo ab zwei keine Feindseligkeit aus GCDs auf dem zweiten Gegner. (2)
*Option falsch:* (C) der Flächen-Combo spart zwei Promille des Schadens der Gruppe und nimmt dem zweiten Gegner die
weiteren Treffer. (3) *Ausgeliefert, und nichts ändert sich?* Gegen einen Gegner,
mit „AoE usage“ auf Off oder wenn die Gegnerzahl einer Aktion über ihrer Lohn-Schwelle eingestellt ist.

### Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt

*Was gilt (A1035):* Greift ein Gegner ein Mitglied an, das kein Tank ist, und steht er unter den Provozieren-Zielen
(`DataCenter.ProvokeCandidates`, Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher Gegner“), während
Herausforderung (Provoke) in diesem GCD nicht bereit wird, nimmt der Tank ihn mit seinem Fernangriff: Shield Lob
(Paladin), Tomahawk (Krieger), Unmend (Dunkelritter), Lightning Shot (Revolverklinge). Ein Gegner, den RSR einem Co-Tank
abnehmen soll (`TakesEnemyFromCoTank`), bleibt Herausforderung vorbehalten. Die Bedingung sitzt einmal für die Rolle
(`CustomRotation.TankRangedPickUp`); jeder Tank nennt nur seinen Fernangriff (`ProvokeGCD`).

*Rangfolge und Ende, für alle vier Tanks gleich (A1620):*
1. Erreicht die Flächen-Combo den Gegner – 5 y um den Tank, mindestens so viele Gegner, wie ihre Aktion verlangt –, geht
   sie vor, höchstens zweimal: Sie trägt dieselbe erhöhte Feindseligkeit und trifft alle übrigen mit („Ein Gegner, den der
   Tank erst einmal getroffen hat, geht vor den Einzelzielketten“). Wo sie wartet, weil sonst eine Ladung verfiele, geht
   der Fernangriff.
2. Sonst der Fernangriff, in jedem Abstand. Der allgemeine Mindestabstand von 3 y (`MeleeRangedAttack`) hält ihn als
   Lückenfüller zurück, wo ein Nahkampf-GCD dasselbe Ziel träfe; hier gilt der Nahkampf-GCD einem anderen. Mit dem
   Mindestabstand blieb ein Gegner neben Paladin, Krieger und Revolverklinge beim Mitglied, sobald die Flächen-Combo nicht
   ging: sie allein in 5 y neben einem Ziel weiter weg, oder nach zwei Flächen. Auch die Provozieren-Ziele kennen deshalb
   keinen Mindestabstand (A1775; „Herausforderung neben dem Tank“).
3. Keines von beiden, sobald der Tank die Feindseligkeit des Gegners schon anführt (100 % in der Gegnerliste des Spiels) und
   der Gegner trotzdem das Mitglied angreift: Dann folgt er einer Mechanik, und kein Treffer dreht ihn. Unter 100 % bringt
   jeder Treffer ihn dem Wechsel näher, und der Fernangriff geht weiter. Die Spur nennt einen solchen Gegner nach einem GCD.

*Herausforderung neben dem Tank (A1775):* Herausforderung nimmt einen Gegner auf einem Nicht-Tank in jedem Abstand, mit
zwei Ausnahmen (`CustomRotation.ProvokeTurnsIt`):
- *Die Fläche holt ihn.* Trifft der nächste GCD ihn mit einer Fläche, deren Radius bis zu seiner Mitte reicht, geht
  Herausforderung nicht: Der GCD fällt ohnehin, trägt erhöhte Feindseligkeit, und die 30 s Abklingzeit bleiben für einen
  Gegner außer Reichweite. Das gilt für höchstens zwei Flächen je Gegner und nur mit Haltung; danach geht Herausforderung.
  Ein Einzelziel-GCD zählt nicht als Abholung.
- *Der Tank führt schon.* Steht er bei 100 % der Feindseligkeit und schlägt der Gegner trotzdem das Mitglied, setzt
  Herausforderung ihn nur dorthin, wo er schon steht.

Auf deinen Befehl gilt keine der beiden: Dann geht sie sofort.

*Grund:* Upstream ließ einen Gegner, dessen Mitte höchstens 5 y vom Tank entfernt ist, ganz aus den Provozieren-Zielen. Ein
kleiner Boss oder ein einzelner Gegner, der nach einer Wiederbelebung des Tanks neben ihm den Heiler schlug, bekam weder
Herausforderung noch den Fernangriff, obwohl beide bereitlagen; nur die Kombo trug Feindseligkeit nach. Der Text der
Einstellung nennt keinen Abstand: „Provoke an enemy that is attacking a non-tank party member“.
*Optionen:* (0) Abstand behalten: der Heiler trägt den Gegner, bis die Kombo ihn holt oder er fällt. (a) Nur den Fernangriff
freigeben: kostet einen GCD, wo Herausforderung nichts kostet. (b) Den Abstand ersatzlos streichen: Im Rudel ginge
Herausforderung auf den ersten, den die Fläche im selben GCD ohnehin holt, und fehlte danach 30 s. (c) Gewählt.
*Bilanz:* Besser wird jeder nahe Gegner, den keine Fläche holt: Er dreht sich im nächsten Webplatz. Schlechter wird nichts,
was heute dreht; im Rudel kommt Herausforderung nach zwei erfolglosen Flächen dazu, wo sie bisher ausblieb.
*Gegenthesen:* (1) „Der nahe Gegner kommt von allein.“ Unter Haltung meist, aber erst, wenn die Kombo die Heilung überholt; so
lange schlägt er den Heiler. (2) „Zwei Tanks zerren am Boss.“ Nein: Ein Gegner auf einem Tank ist kein solches Ziel, und mit
zwei Tanks entscheidet „Provoke when there is another tank in the party“. (3) Ausgeliefert, und nichts ändert sich: im Rudel
mit laufender Fläche.

Die Prozentzahl steht je Gegner in `UIState.Hater` (FFXIVClientStructs); dass sie der Anteil an der höchsten Feindseligkeit
ist und 100 die Spitze heißt, belegen zwei Werkzeugquellen: BossModReborn schreibt die Einträge der Liste mit „%“ aus, und
WrathCombo liest 100 als „hat die Feindseligkeit“. Fehlt der Tank auf der Liste, gilt der Gegner als holbar.
*Spieldaten (xivapi v2, 09.12.2026, wörtlich gelesen):* alle vier Waffenfertigkeit oder Zauber mit 20 y Reichweite und
`PreservesCombo` (die Kombo bricht nicht); Tomahawk:
„Delivers a ranged attack with a potency of 150. Additional Effect: Increased enmity“.
*Anlass:* Daedalus a6d3148 (08.12.2026, Werkzeugquelle, eine Notiz): ein Gegner auf einem Heiler bekam nicht den
Fernangriff des Tanks. Am Code bestätigt: `ProvokeGCD` setzte außer dem Blaumagier keine Rotation um; der Fernangriff
stand nur am Ende der GCD-Folge, ohne Ziel aus der Provozieren-Liste.
*Optionen:* (0) Nullvariante: Bis Herausforderung zurück ist (bis 30 s), schlägt der Gegner den Heiler, außer er fällt.
(a) Gewählt. (b) Auch bei bereiter Herausforderung: ein GCD Schaden weniger für eine Feindschaft, die Herausforderung
allein schon an die Spitze setzt. (c) Den Gegner nur als Ziel der normalen GCD-Folge vorziehen: Nahkampf-GCDs erreichen
ihn auf 20 y nicht, und der Tank müsste das Rudel verlassen.
*Abwägung im Kampf:* Ein Rudel im Dungeon, einer der Gegner wendet sich dem Heiler zu, Herausforderung lief vor 10 s auf
einen anderen. Mit (a) trifft ihn im nächsten GCD der Fernangriff mit erhöhter Feindschaft, und die Kombo läuft danach
weiter. Der Fernangriff geht in jedem GCD erneut auf den Gegner, solange er einen Nicht-Tank angreift, unter den
Provozieren-Zielen steht, der Tank ihn nicht schon anführt und Herausforderung in diesem GCD nicht bereit wird; die Spur
schreibt je Gegner eine Zeile.
Preis je GCD: ein GCD von 100 (Shield Lob) oder 150 Potenz (Tomahawk, Unmend, Lightning Shot; xivapi v2, 16.12.2026)
statt des fälligen GCD – im Rudel statt eines Flächen-GCD auf alle Gegner, der auch deren Feindschaft hält; höchstens 12
GCDs (30 s Abklingzeit von Herausforderung bei 2,5 s GCD). Nicht gewählt: ein oder zwei Versuche je Gegner als feste
Grenze – hält der Treffer ihn nur noch nicht, bliebe er bis zu 30 s auf dem Heiler; die Feindseligkeit des Spiels trennt
diesen Fall von dem eines Gegners, den nichts dreht. Sicherheit vor Schaden: Der Heiler nimmt die Schläge eines
Gegners bis 30 s lang, in der Wahrscheinlichkeit, dass er angegriffen wird – die misst die Liste selbst.
*Gegenthesen:*
- (1) „Ein Treffer holt den Gegner nicht zurück.“ Unbelegt in Zahlen; die Feindschaft eines Tanks in Haltung ist höher
  als die der Heilung, und der Fernangriff kommt jeden GCD wieder, solange der Gegner auf dem Nicht-Tank steht und der Tank
  noch nicht führt. Die Spur
  zeigt, ob er wechselt („tank ranged pick-up: …“, dann kein weiterer für ihn, bis er nicht mehr zu provozieren ist oder
  die Frage einen GCD lang ruhte).
- (2) „Der Tank verliert sein Rudel.“ Nein: Der Fernangriff bewegt ihn nicht, und die Kombo bleibt.
- (3) Ausgeliefert, und nichts ändert sich: wenn „Provoke“ in den Statusflaggen aus ist (`AutoStatus.Provoke`); dann
  gilt auch Herausforderung nicht.

*Nur mit eigener Haltung* (A1390): Ohne Haltung unterbleibt der Fernangriff. Die Widerlegung von Gegenthese (1) setzt
sie voraus: Erst die Haltung hebt die Feindschaft des Tanks über die der Heilung.
- *Im Kampf ohne die Bedingung:* Ein zweiter Tank ohne Haltung warf bis zu zwölf GCDs auf den Gegner, während dieser den
  Heiler weiter schlug, und gab dafür seine Kombo oder seine Fläche auf.
- *Wie die Haltung kommt:* Steht ein Gegner unter den Provozieren-Zielen, nimmt RSR die Haltung im nächsten Webplatz an, vor
  Herausforderung (`ProvokeForParty`), auch wenn ein anderer Tank seine trägt oder „Use tank stance“ aus ist; ohne sie
  fiele der Gegner nach Herausforderung an den Heiler zurück. Der Fernangriff wartet also höchstens auf diesen Webplatz.
- *Preis:* Zwei Tanks tragen danach die Haltung. Der Boss bleibt beim ersten, solange dessen Vorsprung hält: Beide bauen ab
  jetzt gleich schnell auf, und der erste hat früher begonnen [Schätzung: nicht gemessen].

*Zwei Tanks:* Der Fernangriff nimmt nur Gegner aus der Provozieren-Liste. Mit „Provoke when there is another tank in the
party“ aus steht dort bei zwei Tanks kein Gegner, der einen Nicht-Tank angreift; die Option gilt also für Herausforderung
und Fernangriff gleich.

---

## Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Combo-Ablauf<br/>gefährdet?}
    B -- "RPR" --> C[Combo-Rettung]
    B -- nein --> D[Burst-Fenster]
    C --> D
    D --> E{Combo-Darstellung}
    E -- "DRG SAM NIN RPR" --> F[if-Kette]
    E -- "VPR; RPR bei Enhanced-Status" --> G[switch über Status-Tupel]
    E -- "MNK" --> H[Formen-Automat]
    F --> I[AoE-Zweig]
    G --> I
    H --> I
    I --> J[Ranged-Fallback]
    J --> K[base.GeneralGCD]

    style G fill:#4a3,color:#fff
    style H fill:#4a3,color:#fff
```

### Identisch in allen sechs

1. **Feint-Sustain** in `DefenseAreaAbility` **und** `DefenseSingleAbility` bei jedem der sechs; beim Ninja in
   `NinjaRotation`, `DefenseAreaAbility` dort versiegelt. Dragoon, Mönch und Ninja fragen `UseFeint`. Schnitter, Samurai und Viper
   halten das vorausschauende und das einfache Feint mit verschiedenen Sperren zurück (Konzept 08, „Die Abwehrsperren“) und
   fragen deshalb `SustainMitigationDebuff` und Feint einzeln.
2. **`HealSingleAbility`** (Second Wind/Bloodbath) bei allen sechs; beim Mönch trägt `HealAreaAbility` dazu Earth's Reply (Flächenheilung, Potenz 300, nur unter Earth's
   Rumination) und Mantra (+10 % empfangene Heilung für 15 s, heilt selbst nicht; xivapi 36944 und 65, 17.12.2026).

### Bloodbath nur, wo getroffen wird

Bloodbath wandelt nur ausgeteilten körperlichen Schaden in LP („Converts a portion of physical damage dealt into HP“,
20 s) und bringt ohne Gegner in Reichweite fast nichts: Nur ein körperlicher Fernangriff wie Piercing Talon heilte noch, ein schwacher Wurf je GCD; fällt es dort, fehlt es danach 90 s, und beim Samurai beendet es
Meditate (Konzept 01, SAM, „Meditate in der Pause“). Deshalb fällt es bei jedem Nahkämpfer nur im Kampf, unter der
Einzelheilschwelle und mit mindestens einem Gegner in Nahkampfreichweite (`CustomRotation.ModifyBloodbathPvE`,
Bedingung `HasHostilesInRange`; Reichweite 3 Yalm, `DataCenter.JobRange`). Die Bedingung sitzt in der Aktion selbst und
gilt für jede Rotation, die sie ruft. Preis: Kommt ein Gegner erst kurz danach heran, fällt Bloodbath dann.

### Wo die Gruppe auseinanderläuft

| | DRG | MNK | NIN | RPR | SAM | VPR |
|---|---|---|---|---|---|---|
| `CountDownAction` | ✓ (Sprung zum Ziel) | ✓ (mit Sprung zum Ziel) | ✓ | ✓ | ✓ | ✓ (Sprung zum Ziel) |
| `EmergencyAbility` | ✓ | ✓ | ✓ | – (keine job-eigene Notfallaktion) | – (keine job-eigene Notfallaktion) | ✓ |
| `HealAreaAbility` | – | **✓** (Earth's Reply, Mantra) | – | – | – | – |
| `HasOwnInterruptGate` | – | – | – | ✓ | – | ✓ |
| Combo-Form | if-Kette | Automat | if-Kette | if-Kette | if-Kette | switch |
| Trait-Duplikate (`if (X.EnoughLevel)` und `if (!X.EnoughLevel)`) | ✓ | – | – | – | – | – |
| Ranged-Fallback am Ende (Piercing Talon, Writhing Snap, Harpe …) | ✓ | – | ✓ | ✓ | ✓ | ✓ |

### Der Sprung zum Ziel am Ende des Countdowns

**Monk, Viper und Dragoon springen in der letzten halben Sekunde des Countdowns ans Ziel, wenn es außerhalb der
Nahkampfreichweite steht; in Reichweite nicht** (`CustomRotation.PullGapCloser`, A347). Monk mit Thunderclap, Viper mit
Slither, Dragoon mit Winged Glide; alle drei treffen nicht und bewegen nur. Einstellung
„Dash to the target at the end of the countdown when out of melee range", ab Werk an. Nahkampfreichweite ist die
Reichweite der ersten Waffenfertigkeit des Jobs aus dem Spiel (3 y), gemessen von Trefferkreis zu Trefferkreis wie die
Anzeige des Spiels.

- *Seine Angaben (25.10.2026):*
  „Ich spiele bislang keinen monk, also weiß ich es nicht. Monk ist nahkämpfer, daher sollte er im angriffsrange
  stehen." – Hinweis. „Gerade wenn man Gegner explizit bei Wall-to-wall so anspringt, dass man mittig für aoe Angriffe
  rauskommt, kann es Sinn machen." – Vorschlag, geprüft unter „Sein Vorschlag Wall-to-wall“.
- *Quellen:* The Balance, Viper-Opener (Patch 7.55): Slither bei −0,5 s. Gunbreaker:
  „Trajectory can be used at -0.66s to replace Lightning Shot". Monk Basic Guide:
  „uptime should be your top priority … how physically close you are to an enemy". Dragoon Basic Guide: Winged Glide
  „does not deal damage so you can use it freely whenever you need to gapclose longer distances". Job-Guide 7.5:
  Thunderclap und Slither „Rush to a targeted enemy's or party member's location.", Winged Glide
  „Rush to a targeted enemy's location", 20 y (ActionTransient 25762, 34646, 36951, xivapi v2, 16.12.2026).
- *Im Kampf* (`melee_gapcloser_model.py`; Laufgeschwindigkeit und Animationssperre nennt keine Quelle, gerechnet mit
  5–7 y/s und 0,5–0,9 s): Steht er zum Pull 8 y entfernt, fällt die erste Waffenfertigkeit zu Fuß 0,8 s später, bei 12 y
  1,5 s, bei 20 y 2,8 s; mit dem Sprung 0–0,4 s später. Knapp außerhalb der Reichweite, bis 4–6 y je nach Annahme,
  kostet der Sprung bis 0,4 s mehr als die Schritte (Mitte der Annahmen 0,2 s); das Modell rechnet den Weg ab dem Pull,
  ohne die Zeit, bis er losläuft. Upstreams Monk sprang auch in Reichweite – eine Ladung und bis 0,4 s Animationssperre
  für nichts – und mit gesetztem Fokus auf einem Gruppenmitglied zu diesem; beides entfällt.
- *Warum seine Regel zur Bewegung nicht dagegen steht:* Sie schließt aus, ihn für Schaden aus einer sicheren Position zu
  holen. Zum Pull hat der Gegner noch nichts gewirkt, und die Position eines Nahkämpfers ist dann am Ziel (sein
  Hinweis). Wer zum Pull bewusst Abstand hält – ein Gegner, der zum Kampfbeginn springt oder zurückstößt –, schaltet die
  Einstellung ab. Vor dem Sprung prüft „Check where movement actions land" (ab Werk an) den Landepunkt gegen die
  Gefahrenzonen von BossModReborn und den Boden (Konzept 03, „Sicherheit des Landepunkts“, A934).
- *Landeseite:* Der Sprung endet am Trefferkreis des Ziels auf der Seite, von der er kommt, am Pull also vor dem Boss, bis
  der Tank ihn dreht. Zu Fuß kommt er an derselben Stelle an, 0,4 bis 2,8 s später; ein Frontalangriff als erste Aktion
  träfe ihn dort ebenso. Den Unterschied macht nur ein Angriff in genau dieser Zeitspanne, und kein Weg des Spielers führt in ihr auf
  die andere Seite. Es bleibt bei der Einstellung (A1460).
- *Nicht gebaut:* eine Schwelle an der Stelle, ab der der Sprung schneller ist als die Schritte. Sie bräuchte die
  Laufgeschwindigkeit und die Animationssperre des Sprungs, die keine Quelle nennt; messen ließen sich beide erst aus
  früheren Sprüngen und Wegen. Der Unterschied ist höchstens 0,4 s einmal je Pull, der Gewinn darüber Sekunden.
- *Nicht einbezogen:* Samurai (Gyoten kostet 10 Kenki, zum Pull keine), Reaper (Hell's Ingress springt 15 y in
  Blickrichtung, nicht zum Ziel), Ninja (Shukuchi zielt auf einen Ort), Tanks (ihr Pull ist eine eigene Regel:
  Fernangriff kurz vor dem Pull, beim Dark Knight The Blackest Night und Unmend, Konzept 03,
  „Countdown und Notfallslot“).

**Sein Vorschlag Wall-to-wall: RSR springt ins Rudel auf seinen Befehl, nicht von selbst** (A1460). Ein Sprung auf einen
Gegner eines gesammelten Rudels bringt die Flächenangriffe (5 y um den Spieler) an fast alle: Modell, 5 Gegner im Umkreis
4 y, im Mittel 4,6 bis 4,8 erreicht, beim Halt am ersten erreichbaren Gegner 2,5. Der Befehl zur Vorwärtsbewegung holt
das.

*Optionen:* (0) nur auf Befehl; (a) eine Option, ab Werk aus, die von selbst springt; (b) der Befehl wählt den mittigsten Gegner.
*Gewählt:* (0). Der Grund ist nicht die Sicherheitsregel, sondern der Nutzen im Kampf:
- Den Abstand zwischen 2,5 und 4,8 Gegnern schafft nicht der Sprung, sondern wo der Spieler stehen bleibt. Zwei bis drei
  Schritte weiter ins Rudel (3 y, rund eine halbe Sekunde) erreichen dasselbe ohne Ladung und ohne Animationssperre, und
  Sofortangriffe laufen dabei weiter. Die Option sparte diese halbe Sekunde je Rudel.
- Sie nähme die Ladung, die beim Rudelzug den Anschluss an den Tank hält, aus demselben Grund, aus dem der Ansturm der
  Tanks im Kampf zurückgehalten wird („Ansturm der Tanks im Kampf“).
- Sie gälte nur Monk und Viper: Der Flächenangriff des Dragoons ist eine Linie vor ihm und trifft vom Rand mehr als aus der
  Mitte; Gyoten kostet Kenki, Shukuchi und Hell's Ingress zielen auf einen Ort.
- (b) brächte im lockeren Rudel (6 y) 4,1 statt 3,4 Gegner, nähme dem Befehl aber, was sein Text zusagt: das Ziel, das der
  Spieler gewählt hat, oder die größte Entfernung (Konzept 03, „Bewegung zu einem Ort am Boden“).
*Gegenthese:* „Wer Schaden gegen Sicherheit anders gewichtet, braucht eine Option.“ Das gilt, wo die Option Schaden bringt;
hier bringt derselbe Weg zu Fuß ihn ebenso.

### Positionals: wo stehen, wer bewegt, wann True North

Geltender Stand (A819, A926, A928): RSR wählt nach Stellung, wirft True North, wenn der nächste GCD sein Positional
verfehlen würde oder der Spieler so knapp an der Grenze steht, dass das Spiel schon einmal anders geurteilt hat (B3c),
und meldet die gebrauchte Seite nur, wo ein Schritt etwas bringt (B3a). Bewegen tut BossModReborn: mit seiner KI, sonst
schaltet RSR sein Modul „Automatic movement“ für das Fenster der Seite ein („Bewegung in die Seite über BossMods
Bewegungsmodul“). Seine Vorgabe dazu: minimale Bewegung in die richtige Stellung (sein Vorschlag vom 15.11., seit dem
19.11.2026 Vorgabe, A926). Sie ist die Ausnahme von „nichts, was ihn für Schaden aus einer sicheren Position holt“
(seine Spielweise): Er hat die Bewegung selbst verlangt, als „Zittern“ an der Kante zwischen hinten und Flanke
(43–47°), nicht als Lauf um das Ziel. Wo die gebaute Regel darüber hinausgeht, steht unter „Anforderungen“, P6.

**Grundlagen**
- *Geometrie:* Um die Mitte des Ziels liegen vier Sektoren zu 90°, bezogen auf seine Blickrichtung: vorn, zwei Flanken,
  hinten. Die Grenze hinten/Flanke liegt 45° neben der Rückseite. Gemessen wird von der Mitte des Ziels zur Mitte des
  Spielers. Belegt in vier Werkzeugen, übereinstimmend: RSR `FindEnemyPositional` (cos 45°), BossModReborn
  `AIHints.GoalSingleTarget` und `GoToPositional`, Avarice `Util` (90–135° Flanke, 135–180° hinten), Resonant. Dazu
  Gemeinschaftsquellen: Square-Enix-Forum („epicenter" des Zielkreises), akhmorning („Position = Mitte des Modells").
  Kein Spielblatt nennt den Winkel. An der Grenze hinten/Flanke der Trainingspuppe stimmt das Urteil des Spiels mit RSRs
  45°-Grenze überein; Werte und Umfang: „Messung an der Puppe“.
- *Wer Positionals hat (7.x):* alle sechs Nahkämpfer, jeder mit beiden Seiten
  (`ConfigurationHelper.ActionPositional`; consolegameswiki, Kategorie „Positional actions"; Avarice
  `PositionalPotencies`):

  | Job | hinten | Flanke |
  |---|---|---|
  | DRG | Chaos Thrust/Chaotic Spring, Wheeling Thrust | Fang and Claw |
  | MNK | Demolish | Snap Punch/Pouncing Coeurl |
  | NIN | Aeolian Edge, Trick Attack | Armor Crush |
  | RPR | Gallows, Executioner's Gallows | Gibbet, Executioner's Gibbet |
  | SAM | Gekko | Kasha |
  | VPR | Hindsting Strike, Hindsbane Fang, Swiftskin's Coil | Flanksting Strike, Flanksbane Fang, Hunter's Coil |

  Die Regel sitzt auf der Ebene Nahkämpfer; keine Untergruppe weicht ab, Heiler, Tanks und Fernkämpfer haben keine.
  Blaumagier, Goblin Punch (120 Potenz, 220 von vorn; unter Mighty Guard 220 und 320; xivapi v2, `ActionTransient`
  34563, gelesen 17.12.2026): RSR meldet dafür keine Seite und bewegt nicht (meine Ableitung). Grund: Vorn stehen der
  Tank und die Kegel des Gegners; ein Schritt dorthin holte ihn für den Bonus aus einer sicheren Stellung. Hält er den
  Gegner selbst – allein oder unter Mighty Guard als Tank –, steht er ohnehin vorn, und der Bonus fällt von selbst.
  True North hat der Blaumagier nicht. Erfasst, nicht bearbeitet: Sonderinhalte (Lost Assassination).
- *Kein Positional:* Gegner mit `IsOmnidirectional` (BNpcBase) und Gegner unter Directional Disregard (Status 3808)
  werden von überall voll getroffen. So lesen es RSR (`HasPositional`), BossModReborn (`Actor.Omnidirectional`) und
  WrathCombo (`TargetNeedsPositionals`).
  - *Sein Hinweis (15.11.2026):* Endbosse am Rand der Arena, hinter die man nicht kommt, brauchen weder Positional
    noch True North.
  - Am Blatt geprüft (xivapi v2, 15.11.2026), Stichprobe von fünf:
    - rundum markiert, alle drei am Rand: Zodiark (BNpcBase 12877), Valigarmanda (16664), Cloud of Darkness im
      Chaotic (17950);
    - nicht markiert, beide in der Mitte: Rubicante (15756), Hydaelyn (13549).
  - Für einen rundum markierten Gegner wirft RSR kein True North, wählt frei und meldet keine Seite.
- *Wann geurteilt wird:*
  - Die Aktionsanfrage trägt Blickrichtung und Richtung zum Ziel, nicht den Ort (BossMod `ClientIPC.ActionRequest`).
    Der Server urteilt also mit dem Ort, den der Client zuletzt gemeldet hat.
  - Sofortige Waffenfertigkeiten urteilen beim Drücken (akhmorning, Gemeinschaftsquelle).
  - Positionsmeldungen gehen in festen Takten; das Square-Enix-Forum nennt 0,3 s, unbestätigt.
  - Schluss (abgeleitet): Ein Schritt muss vor dem Drücken beendet und gemeldet sein.
- *Ob es traf:* Der Schadenseintrag trägt im dritten Parameter den Bonus in Prozent der Gesamtpotenz, Kombo und
  Positional zusammen (Avarice `Memory`, xivanalysis `bonusPercent`). Ein eigenes Kennzeichen für das Positional gibt
  es nicht. Avarice und xivanalysis führen die Werte je Aktion, Stufe und Buff in Tabellen von Hand.
- *Vorbilder* (Stand je Klon, 15.11.2026):
  - Avarice (PunishXIV, cbf6a9c): Stellungslinien, Trefferrückmeldung als Bild, Ton und Chat, Statistik. Liest die
    Seite aus RSRs `DesiredPositionalChanged` und aus WrathCombo.
  - Positional Assistant (VariableVixen, bbbde44): Linien um das Ziel.
  - Resonant (aulus-asina, 8a27d1a): Sektoren, Nahkampfkreise 2,1 y und 3 y, Hitbox des Spielers.
  - PixelPerfect (Haplo064, 162c07c): Hitbox und Ringe.
  - BossModReborn (35a908ad7) und BossMod (c50e67f3): Stellungshinweis in der Welt (`ShowPositionals`), Bewegung durch
    KI und Modul.
  - WrathCombo (a457838): „Dynamic True North" mit Ladungsrückhalt (`RPR_ST_TrueNorthDynamicHoldCharge`).
  - Splatoon zeichnet nur und ist kein Positionswerkzeug.
- *Was RSR tut:*
  - Wahl nach Stellung bei SAM, RPR, VPR und NIN: Unter Aktionen, die sonst gleich viel bringen, geht die zuerst,
    für die er gerade richtig steht (`CanHitPositional`). DRG und MNK folgen ihrer festen Folge.
    - *Rang gegenüber Verstärkungen* (Job-Guide, Patch 7.5): Eine Verstärkung der anderen Aktion geht der Stellung vor,
      wo sie mindestens den Positionsbonus bringt. Schnitter: Gibbet und Gallows 500, von der Seite 560, verstärkt 560,
      verstärkt von der Seite 620; jede gibt die Verstärkung der anderen. Steht er in der Flanke und trägt Enhanced
      Gallows, bringen zwei GCDs nach Stellung zweimal Gibbet = 1120, nach Verstärkung Gallows 560 und danach Gibbet 620
      = 1180. Viper: Das Gift erhöht den Abschluss um 100, die Seite um 60 (340, von der Seite 400). Welche Seite der
      Abschluss braucht, legt der zweite Schritt der Combo fest – Hunter's Sting führt zu den beiden Abschlüssen von der
      Flanke, Swiftskin's Sting zu den beiden von hinten; der vergiftete Abschluss von der falschen Seite bringt 440,
      ein unvergifteter von der richtigen 400. Ninja: Aeolian Edge nur mit Kazematoi, Armor Crush nur bei höchstens 3
      Kazematoi (er gibt 2, die Leiste fasst 5; Konzept 01, NIN, „Armor Crush nur bei höchstens 3 Kazematoi“); die
      Stellung wählt nur dazwischen.
    - Frei nach Stellung sind Gekko und Kasha sowie Hunter's Coil und Swiftskin's Coil: Beide fallen ohnehin, die
      Reihenfolge kostet nichts. Es zählt die Seite, auf der er steht, wenn der GCD fällt, nicht die, auf der er zu
      Beginn des GCD stand (A1295): Zwingt ihn eine Mechanik auf die andere Seite, wählt die Viper den Coil dieser
      Seite. Die gemerkte Wahl gilt nur, solange er auf keiner der beiden steht, etwa vor dem Gegner; dort hält sie die
      angesagte Seite ruhig, zu der er unterwegs ist. *Preis:* An der Grenze der Seiten wechselt die Ansage mit jedem
      Schritt; verlangt ist dabei immer die Seite, auf der er gerade steht, es bewegt ihn also nichts.
    - Die Rotationen halten diesen Rang (am Code bestimmt 19.12.2026). Der Schnitter wirkt mit einer der beiden
      Verstärkungen die verstärkte Aktion, gleich wo er steht, und wählt nach Stellung nur mit beiden oder keiner
      (`RPR_Reborn`, Gibbet und Gallows wie ihre Executioner-Fassungen). Die Viper wählt den Abschluss nach dem Gift und
      den zweiten Schritt nach dem Gift des kommenden Abschlusses, ohne die Stellung zu lesen (`VPR_Reborn`).
  - True North im letzten Webfenster, wenn der nächste GCD sein Positional verfehlen würde
    (`StateUpdater.ShouldAddPositional`, Option „Use True North“ unter „Use oGCD abilities“), dazu bei vollen Ladungen im
    Unsicherheitsband (B3c).
  - Die Seite des nächsten GCD geht als `DesiredPositional` über IPC hinaus, jeden Frame neu bestimmt und ohne Seite,
    wo True North deckt oder das Ziel kein Positional hat (B3a).
  - `PositionalWatch` misst das Urteil des Spiels je positionaler Aktion (B3b).
  - `PositionalMove` schaltet BossMods Bewegungsmodul für das Fenster der Seite ein („Bewegung in die Seite über
    BossMods Bewegungsmodul“).
- *Wer sie liest:*
  - BossModReborn bewegt den Spieler dorthin. Das tut ihre KI („Follow target", Schalter „Use Rotation Solver
    Reborn's positional", Feld `FollowRSRDesiredPositional`, ab Werk an) oder ihr Modul
    „Misc AI: Goes to specified positional" mit dem Kantenpuffer („Edge buffer“): an der Kante
    („Stand at positional edges") oder 0,5, 1,5 oder 3 y nach innen (Namen und Werte an BossModReborn e124067,
    16.12.2026). Beide lesen RSRs Seite über
    `RotationSolverReborn.ActionUpdater.DesiredPositionalChanged`; BossModReborn fragt `GetDesiredPositional` nur einmal
    beim eigenen Start (`BossMod/Framework/RSR.cs`, d73435e, 28.11.2026).
  - Das Ereignis kommt mit Upstream b515647b7 (28.11.2026) an (A985): Ein statischer Konstruktor von `ActionUpdater`
    ruft `EzIPC.Init` nach allen Feldinitialisierern. Stand der Aufruf in einem Feldinitialisierer, setzte `Init` den
    Auslöser per Reflexion (ECommons a097352, `EzIPC.cs`), und der spätere Initialisierer des Ereignisfelds
    (`= delegate { }`) überschrieb ihn; BossModReborn kannte dann nur die Seite von seinem Start [Schätzung: „Any“, weil
    dann kein GCD ansteht]. Weitere Ereignisfelder mit eigenem Initialisierer hatte der Fork bei der Zählung am
    28.11.2026 nicht (A985).
  - Ihre Navigation stellt Sicherheit vor Uptime vor Positional (`NavigationDecision`).

**Die beste Stellung**
- *Seine Frage (15.11.2026):* „wahrscheinlich hinten im 45 grad winkel".
- Bestätigt: auf der Diagonale hinten, der Grenze zwischen hinten und Flanke. Von dort liegt jede Seite einen
  Bruchteil eines Schritts entfernt.
  - Der Weg ist Abstand zur Mitte mal Winkel. Bei 5 y Abstand sind 43° bis 47° rund 0,35 y, bei 6 y/s
    Laufgeschwindigkeit 0,06 s.
  - Je näher an der Mitte, desto kürzer der Weg.
- *Grenze 1:* Dreht das Ziel – Tankwechsel, der Tank zieht es –, wandert die Grenze mit. Genau auf ihr kippt jede
  kleine Drehung die Seite.
- *Grenze 2:* Die Mechanik bestimmt den Platz (Schweif, Rückenkegel, Verteilung); Sicherheit geht vor.

**Bewegung in die Seite über BossMods Bewegungsmodul (A928)**

*Was gilt (gebaut, A928, Ebene Nahkämpfer; `PositionalMove`, Option „Move into positionals through BossMod“ unter
„Use oGCD abilities“, ab Werk an nach seiner Vorgabe zu Voreinstellungen – neue Regeln werden getestet; aus gilt N):*
- *Fenster:* Im Kampf, außerhalb von PvP und mit der Rolle Nahkämpfer: Der nächste GCD ist positional, True North deckt
  ihn nicht, sein Ziel hat ein Positional und dreht sich nicht mit ihm, und er steht nicht auf der gebrauchten Seite
  (`FindEnemyPositional`, Mitte zu Mitte; dieser Grund geht nicht in die Spur). Ein offenes Fenster bleibt, auch wenn er
  die Seite erreicht, bis zum Druck dieses GCD oder bis eine Bedingung fällt. *Dreht sich mit* heißt gemessen, nicht
  angenommen (A948): Als drehend gilt ein Gegner, solange er ihn als Ziel hält und seine Blickrichtung sich geändert
  hat, seit RSR ihn in diesem Gebiet zum ersten Mal als Ziel eines positionalen GCD sah (genauer Vergleich der
  Blickrichtung; am Code bestimmt 19.12.2026). Hatte er sich bis dahin schon zu ihm gedreht und steht er still, zählt er
  erst mit der nächsten Drehung als drehend. Das Halten als Ziel allein sperrt nicht: Die Trainingspuppe hält im Kampf
  ihren Angreifer als Ziel (A818), dreht sich aber nie, und an ihr übt er Positionals. Dreht sich ein Gegner erst
  während des Fensters mit, zählt er ab dann als drehend: Das laufende Fenster endet beim nächsten Blick auf die
  Bedingung, und es öffnet keines, solange er ihn als Ziel hält – der Preis ist ein Schritt, den ein mitdrehender Gegner
  einmal zunichtemacht. Hält der Gegner ihn nicht mehr als Ziel, öffnen wieder Fenster: Ein gezielter Zauber auf ihn
  macht aus einem Boss keinen Gegner, der sich dauerhaft mitdreht. Ein positionaler oGCD, der vor diesem GCD ansteht
  (Trick Attack), hält das Fenster zu, bis er gedrückt ist.
- *Höchstweg (A1432):* Das Fenster öffnet und bleibt nur, solange die Grenze zur gebrauchten Seite höchstens eine
  Achteldrehung um das Ziel entfernt ist, also näher als jede andere Grenze: aus dem Rücken in die Flanke immer, aus der
  Flanke in den Rücken nur aus ihrer hinteren Hälfte. Bei 5 y Abstand sind das höchstens 3,5 y bis zur Grenze und 0,5 y
  Puffer, bei 6 y/s 0,7 s; der Weg wächst mit dem Abstand zum Ziel (bei 10 y bis 7,1 y), seine Länge begrenzt die nächste
  Regel. Von vorn oder aus der vorderen Hälfte der Flanke in den Rücken geht er nicht: Das wäre ein Lauf
  um das Ziel (von der Mitte vorn 11,8 y Weg), kein Zittern an der Kante; dort deckt True North, oder der GCD verfehlt.
  Dreht sich das Ziel im Fenster weiter weg, endet es.
- *Nur ein Schritt, der ankommt:* Das Fenster öffnet nur, wenn er die Strecke bis 0,5 y hinter die Grenze mit seiner
  gemessenen Laufgeschwindigkeit rechtzeitig schafft: bevor RSR über True North entscheidet (letztes Webfenster vor dem
  GCD), solange eine Ladung bereit ist, sonst einen Meldetakt vor dem GCD („Wann geurteilt wird“). Ein längerer Weg brächte
  nichts: Mit Ladung ginge True North, während er noch läuft, und die Ladung wäre trotz des Schritts weg; ohne Ladung
  verfehlte er im Laufen. Die Regel begrenzt damit auch die Strecke an großen Gegnern: Beim Schnitter (GCD 2,5 s) bleiben
  mit Ladung rund 1,1 s, beim Mönch mit 1,95 s rund 0,5 s, also 3 y samt Puffer. Ohne bekannte Geschwindigkeit gilt nur
  die Achteldrehung. Geprüft wird beim Öffnen; ein laufender Schritt wird nicht mehr zurückgenommen.
- *Ohne laufendes BossMod-Modul des Kampfes (A1432)* öffnet es nur, wo er schon an der Kante steht: höchstens 1 y bis zur
  Grenze, der Puffer und ein Feld der BossMod-Karte (0,5 y), auf dem der vorige Schritt geendet haben kann. So zittert er
  an der Trainingspuppe und in Kämpfen ohne Modul zwischen den Seiten, sobald er sich selbst an die Kante gestellt hat.
  Grund: Ohne Modul führt BossMods Karte nur Flächen mit Wirkbalken, deren Form es aus den Spieldaten errät, keine
  Raidwides und nichts ohne Wirkbalken (BossModReborn e124067, `AIHintsBuilder`).
- *Voraussetzungen*, in dieser Reihenfolge geprüft, der erste fehlende Grund geht einmal in die Spur („not now –
  <Grund>“):
  - kein Fehlschlag an diesem Ziel und kein zweiter in diesem Gebiet (Selbstkontrolle);
  - das Ziel dreht sich nicht mit ihm;
  - BossMod läuft und hat die Voreinstellung nicht abgelehnt;
  - kein tödlicher Zähler läuft (dessen Bewegung hat Vorrang, Konzept 03,
    „Tödlicher Zähler: BossMod führt dich zur Heilung“);
  - BossMods KI ist in diesem Kampf nicht gegangen (A990: ab ihrem ersten Ziel bis Kampfende, Konzept 03,
    „Bewegung über BossMods Voreinstellungen“, „Die KI in diesem Kampf“);
  - kein Blick steht an (Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“, B6: im Standardmodus dreht
    Gehen die Figur; ob BossMods Bewegung die Blickrichtung hält, ist unbelegt);
  - kein Zwangsmarsch steht an (Konzept 03, „Blickrichtung halten vor einem Zwangsmarsch“);
  - keine andere Voreinstellung von ihm ist aktiv, und BossMods Bewegung ist nicht angehalten;
  - der GCD gilt seinem gewählten Ziel: BossMod führt um das Ziel des Clients.
- *Im Fenster:* RSR legt einmal je Sitzung die Voreinstellung „RSR Positionals“ an („Automatic movement“: Ziel Pathfind;
  „Goes to specified positional“: Kantenpuffer 0,5 y), setzt deren Seite als vorübergehende Strategie auf die des GCD
  und aktiviert sie; am Ende des Fensters deaktiviert RSR sie wieder. Er bleibt danach stehen, wo er ist. Ab
  BossModReborn 7.5.8.16 führt BossMods KI die Voreinstellung aus und schaltet sich dafür selbst ein, nur für das
  Fenster; ihr Ziel zählt dann nicht als „die KI geht“ (Konzept 03, „Bewegung über BossMods Voreinstellungen“,
  „BossModReborn ab 7.5.8.16“, A1054); nach 7.5.8.39 gibt es keine Voreinstellung mehr, und RSR schaltet die KI in der
  Bewegungsart „Positional only“ für das Fenster ein (ebenda, „BossModReborn nach 7.5.8.39“). Mit BossMods „Use Rotation Solver Reborn's positional“
  (`AIConfig.FollowRSRDesiredPositional`, ab Werk an; BossModReborn 7a157cc, 13.12.2026) nimmt das Modul statt der
  Strategie RSRs gemeldete Seite (`GoToPositional.Execute`); beide sind dieselbe, denn das Fenster nimmt seine Seite aus
  `ActionUpdater.DesiredPositional`. Die Strategie trägt die Seite, wo er den Schalter abstellt. Ohne das Ereignis
  („Wer sie liest“, A985) las das Modul die Seite von BossMods Start und blieb bei „Any“ untätig.
- *Selbstkontrolle* (code.md, „Entscheidung zur Laufzeit“):
  - Fehlschlag ist: Er stand beim Druck ohne True North seit mindestens 0,3 s still auf der Seite, und das Spiel verfehlt
    trotzdem; oder ein gegnerischer Treffer im Fenster, den der Schritt verursacht haben kann. Nicht: BossMod hielt ihn an
    (Gefahr), er ging selbst, das Ziel drehte sich.
  - *Welcher Treffer zählt (A1432):* jeder, außer er hätte ihn auch am Ort erreicht, an dem das Fenster öffnete. Das steht
    fest bei einer Aktion, die auf ihn selbst gezielt ist (Marker, gezielter Zauber, Kegel eines Tankbusters: sie folgt
    ihm), bei einem Raidwide und bei einem Kreis, der beide Orte deckt (Sammelmarker auf einem anderen, Kreis um den
    Gegner). Kegel, Linien und Ringe zählen immer: Sie treffen nach Seite und Richtung, und ihre Form ist nicht für jede
    Aktion bekannt; der Kegel in den Rücken ist genau der Fall, gegen den die Selbstkontrolle schützt. *Preis:* Ein
    Kegel, der auch die alte Stelle getroffen hätte, stellt die Bewegung am Ziel zu Unrecht ab.
  - *Welches Verfehlen zählt (A1432):* Der Server urteilt mit dem zuletzt gemeldeten Ort („Wann geurteilt wird“). Bewegte er
    sich beim Druck noch oder stand er kürzer als einen Meldetakt still (0,3 s, unbestätigt), sagt das Verfehlen nichts
    über die Seite und zählt nicht. *Preis:* Ist der Takt länger, zählt gelegentlich ein richtiger Schritt als Fehlschlag;
    ist er kürzer, dauert es einen Fehlschlag länger, bis die Bewegung aufhört. Beides kostet höchstens den Positionsbonus.
  - Erster Fehlschlag: keine Fenster mehr für dieses Ziel. Zweiter im Gebiet: keine bis zum Gebietswechsel; dann gilt N.
  - Spur: „positional move: BossMod walks you to the <Seite> for <Aktion>“, „positional move: <Aktion> pressed <x>°
    inside its side, true north yes/no - hit/miss/unknown“, „positional move: off for <Aktion> - <Grund>“, „positional
    move: not now - <Grund>“ (einmal je Grund), „positional move: stopped for this target - <Grund>“ und „positional
    move: stopped for this area - <Grund>, the second time“. Lehnt BossMod die Voreinstellung ab, steht hinter dem Namen
    der Bewegung „BossMod refused the preset Name - its modules or options have other names now“ (Name: „RSR Positionals“). Hat BossMod keine
    Preset-Schnittstelle (ältere Fassung), fragt RSR beim nächsten Fenster erneut.
- *Absturz:* Bleibt „RSR Positionals“ aktiv, weil eine Sitzung ohne Schließen endete, schaltet RSR sie beim ersten Lauf
  mit BossMod einmal ab (Spur hinter dem Namen der Bewegung: „Name was still active from an earlier session - switched off“, Name:
  „RSR Positionals“) – sonst wiche BossMod bis zum Abschalten von Hand selbständig aus.
- *Lernregel (B3b):* urteilt nur über Drücke tief in einer Seite, nicht an der Grenze. Ein Urteil an der Grenze braucht
  die Bewegung nicht: Mit 0,5 y Puffer steht er nicht an der Kante, und ein Urteil nach dem kleinsten gelernten Bonus
  täuschte, wo ein Buff die Potenz ändert (Kazematoi).

*Optionen:*
- *N, True North allein:* an der Puppe ohne Ladung bei fast jedem zweiten Demolieren (Demolish, Action 66;
  „Messung an der Puppe“).
- *B1, RSR bewegt selbst* (eigener Hook auf die Gehsteuerung wie BossMods `MovementOverride`, oder Tasten senden):
  - Stärke: wirkt ohne BossMod.
  - Schwächen: RSR hat keine Gefahrenkarte; ein Schritt über die Grenze kann in eine Fläche führen oder unter Pyretic
    schaden. Der Weg reicht unbegrenzt bis um das Ziel herum; ein Treffer durch den Schritt wird nicht erkannt;
    Sondermodi (Stillstand, Fehlleitung) sind nicht abgedeckt. Der Schritt bricht Zauber und Kanäle (Iaijutsu, Harpe,
    Communio, Meditate; Ten Chi Jin endet laut Wirktext nicht durch Bewegung, Job-Guide, Patch 7.5). Er kämpft gegen
    BossMods KI und gegen seine eigene Bewegungstaste. Dazu eine Signatur, die nach einem Patch eine falsche Funktion
    treffen kann, eine Verkettung mit BossMods eigenem Hook und eine Nachbildung seiner Eingabeprüfung.
  - Bedrohung: seine Vorgabe, nichts zu empfehlen, was ihn für Schaden aus einer sicheren Position holt; Konzept 03,
    „Anforderungen und tragende Annahmen (Blickwache)“, B6 („Die Blickwache dreht, bewegt aber nie“).
  - Bilanz: verworfen. Jede dieser Lücken ist in BossMods `MovementOverride` und `NormalMovement` gelöst; B1 baute nach,
    was in seinem Spiel schon läuft, mit eigenem Absturzrisiko.
- *B2a, BossMods KI:* bewegt, wenn er sie einschaltet; dann folgt sie RSRs Seite (`FollowRSRDesiredPositional`,
  „Wer sie liest“).
- *B2b, BossMods „Automatic movement“, von RSR nur im Fenster der Seite eingeschaltet:* Gewählt.
  - Stärken: Gefahrenkarte und Wegsuche von BossMod; Sondermodi (Pyretic, Stillstand, Rückstoß) über „Special“;
    Fehlleitung und Vorrang seiner Taste in BossMods Hook; das Ziel ist das nächste Stück der Seite mit 0,5 y Puffer –
    ein Weg um die Kante, nicht um das Ziel. [Schätzung: BossMods Wegsuche nimmt das nächste Feld höchsten Werts, also
    den kürzesten Weg in die Seite.]
  - Schwächen: Nur mit BossMod; steht eine eigene Voreinstellung von ihm aktiv, fasst RSR sie nicht an (dann N). Im
    Fenster weicht BossMods Wegsuche auch Flächen aus – eine Bewegung aus der Gefahr, nie in sie, soweit BossMods Karte
    die Gefahr kennt („Tragende Annahmen“, T3).
  - Bedrohung: BossMod ändert Namen von Modul, Spur oder Option; dann lehnt `Presets.Create` ab, die Spur schreibt es
    einmal, und es gilt N.
- *B3, RSR schärft Seite und True North und misst das Urteil des Spiels:* gebaut, gilt neben jeder Variante; im
  Einzelnen unter „Seine Vorgabe: an der Grenze minimal „zittern“, damit er für die Rotation immer richtig steht“.
- *B4, nur Anzeige:* zeigt, bewegt nicht. Avarice gibt es schon und liest RSRs Seite; RSR baut keine eigene.

**Seine Vorgabe: an der Grenze minimal „zittern“, damit er für die Rotation immer richtig steht** (sein Vorschlag vom
15.11.2026, seine Vorgabe seit dem 19.11.2026, A926)

Die Optionen stehen unter „Bewegung in die Seite über BossMods Bewegungsmodul“, *Optionen*; hier B2 und B3 im Einzelnen.
Rückbau von B3: nichts wird gespeichert; ohne die Teile gilt N.

- *B2 (B2a und B2b), BossModReborn bewegt:*
  - Stärke: genau seine Vorgabe. Das Modul geht nur bis in die Seite – mit „Stand at positional edges" bis an die Kante,
    mit dem Puffer, den RSR setzt, 0,5 y darüber hinaus –, und nur wo BossMods Karte den Platz als sicher führt
    („Tragende Annahmen“, T3).
  - Schwäche (a), ohne B3a: Unter True North und vor einem Ziel ohne Positional meldet RSR eine Seite.
    - BossMods KI prüft True North nicht (`AIBehaviour`, nur das Modul prüft es) und läuft umsonst.
    - Avarice zeigt eine Seite, die nichts bringt.
  - Schwäche (b): Genau an der Kante kann eine kleine Drehung des Ziels zwischen Drücken und Urteil die Seite kippen.
    Ob das vorkommt, ist unbelegt; B3b misst es.
- *B3, RSR schärft Seite und True North* (gebaut) – beseitigt B2(a), macht B2(b) messbar und steuert nach:
  - *B3a:*
    - `DesiredPositional` meldet keine Seite, solange True North den nächsten GCD noch deckt oder das Ziel kein
      Positional hat. Der Wert wird jeden Frame neu bestimmt, nicht nur beim Wechsel des GCD.
    - `CanHitPositional` gilt unter True North für beide Seiten; die Wahl nach Stellung folgt dann der Reihenfolge der
      Rotation.
  - *B3b, Urteil des Spiels* (`PositionalWatch`):
    - Gemessen wird beim Drücken jeder positionalen Aktion, auch seiner eigenen: gebrauchte Seite, Abstand zur Grenze
      in Grad, True North.
    - Das wird mit dem Bonus aus dem Schadenseintrag verglichen.
    - Die Bonuswerte lernt RSR selbst, ohne Tabelle, je Aktion, Kombostand und Stufe:
      - Ein Wert unter True North oder tief in der richtigen Seite (näher an ihrer Mitte als an der Grenze) ist ein
        Treffer.
      - Ein Wert tief in der falschen Seite ohne True North ist ein Fehlschlag.
      - Ein Wert in beiden Mengen urteilt nicht.
  - *B3c, Unsicherheitsband:*
    - Urteilt das Spiel gegen RSRs Messung, wächst ein Band auf diesen Abstand zur Grenze. Das gilt für einen
      Fehlschlag mit richtiger Messung ebenso wie für einen Treffer mit falscher.
    - Steht der Spieler für den nächsten GCD auf der richtigen Seite, aber innerhalb des Bands, wirft RSR True North
      nur bei vollen Ladungen. Eine Ladung bleibt so für die Mechanik.
    - Das Band gilt bis zum nächsten Gebietswechsel.
  - Stärken: kein Lauf umsonst, Treffer werden messbar, die Kante wird sicherer.
  - Schwäche: B3c verbraucht eine Ladung, die sonst bis zur Aufladung stehen bliebe. Der Puffer sinkt von 2 auf 1, bis
    sie zurück ist.
  - Bedrohung: Ein Ausreißer – das Ziel dreht genau beim Drücken – weitet das Band für das Gebiet. Preis: True North
    bei vollen Ladungen öfter als nötig, nie die letzte Ladung.
- Abgleich: Sein Ziel ist „immer richtig stehen". B2 bewegt, B3 sorgt dafür, dass die Bewegung nur kommt, wo sie
  etwas bringt, und dass ein Fehlurteil an der Kante True North auslöst. Keine stille Verengung: Ohne BossMods
  Bewegung bleibt die Wahl nach Stellung, True North und B3c.

**Sein Hinweis (15.11.2026): True North, wenn der Platz durch Gefahren belegt ist**
- So wirkt die Regel. Steht er im letzten Webfenster nicht auf der Seite des nächsten GCD, wirft RSR True North,
  solange eine Ladung da ist – ob die Fläche dort belegt ist oder aus einem anderen Grund.
- *Gegenthese:* Ladungen für belegte Flächen aufheben und ohne Gefahr nicht werfen (wie WrathCombos Ladungsrückhalt).
  Kampfbeispiel, DRG ohne Bewegung durch die KI:
  - Ohne Rückhalt: einmal ohne Gefahr zu spät, True North geht von 2 auf 1. Dann belegt eine Fläche den Rücken 12 s
    lang; True North deckt 10 s, ein GCD verfehlt.
  - Mit Rückhalt: der erste GCD verfehlt, die Fläche wird mit zwei Ladungen gedeckt.
  - Beide Wege kosten einen Fehlschlag. Der Rückhalt gewinnt nur bei einer Gefahr, die kurz nach einem Fehlwurf kommt
    und länger dauert als eine Wirkdauer. Er verliert in jedem Fall, in dem keine Gefahr folgt.
- Bilanz: Ausgleich, kein Gewinn; verworfen. Mit BossMods KI gibt es den Fall ohne Gefahr kaum, weil sie ihn vor dem
  letzten Webfenster hinstellt.

**Messung an der Puppe (seine Spur, 19.11.2026, Living Memory; A926)**
- Weder BossMods KI noch eine Voreinstellung mit „Automatic movement“ war aktiv: Er stand still auf der Diagonale
  hinten, 0,2° in der Flanke. Ohne `PositionalMove` bewegt ihn niemand.
- *Am Quelltext (BossModReborn 8d5ff8e21, 15.11.2026):*
  - „Goes to specified positional“ (`GoToPositional`) legt nur ein Zielgebiet in die Hinweise (`GoalZones`), mit einem
    Kantenpuffer von 0, 0,5, 1,5 oder 3 y. Bewegt wird daraus von einem von zwei Wegen: der KI (`AIController`) oder dem
    Modul „Automatic movement“ (`NormalMovement`, Ziel „Pathfind“), das ohne KI läuft, solange es in der aktiven
    Voreinstellung (Preset) steht.
  - Andere Plugins steuern Voreinstellungen über IPC: `Presets.Create`, `Presets.SetActive`, `Presets.ClearActive`,
    `Presets.GetActive`, `Presets.AddTransientStrategy`.
- Monk: Demolieren (Demolish, Action 66) zehnmal im Abstand von 17,6 bis 37 s, sechsmal mit True North (Treffer, 14 %)
  und viermal ohne (0 %, verfehlt); Tigerpeitschenhieb (Pouncing Coeurl, Action 36947) bei +0,2° stets Treffer. True
  North lädt eine Ladung je 45 s; bei diesem Abstand bleibt fast jedes zweite Demolieren ohne Ladung.
- Samurai: an derselben Stelle −0,1° vor der Flanke. Gekko bei +0,1° hinten stets 61 %; Kasha ohne True North dreimal
  56 % gegen 61 % mit – verfehlt, aber als „unknown“ gelesen.
- *Geometrie bestätigt:* Beide Urteile des Spiels stimmen mit RSRs Grenze überein (45°, Mitte zu Mitte): 0,2° in der
  Flanke gilt als Flanke, 0,1° hinten als hinten. Die Grenze des Spiels liegt an dieser Stelle also höchstens 0,2°
  neben RSRs; die drei anderen Grenzen und andere Ziele sind damit nicht gemessen. `ShouldAddPositional`
  (`FindEnemyPositional`, cos 45°) und `PositionalWatch` (`SideMargin`) messen dieselbe Grenze. True North fehlte
  allein an den Ladungen.
- Die Lernregel (B3b) urteilt nur über Drücke „tief“ in einer Seite; an der Kante blieb das Band 0,0°.

**Gegenthesen zur Bauart und ihre Antwort**

| Gegenthese | Antwort |
|---|---|
| E1 Weg unbegrenzt | BossMods Ziel ist die nächste Stelle der Seite; Weg und Ort prüft seine Wegsuche. Weiter als eine Achteldrehung geht er nicht, und nur einen Schritt, der vor dem GCD ankommt („Was gilt“, „Höchstweg“) |
| E2 schädlicher Fehlschlag nicht erkannt | Ein Treffer im Fenster, den der Schritt verursacht haben kann, zählt als Fehlschlag (Selbstkontrolle) |
| E3 Stillstand, Fehlleitung fehlen | BossMods „Special“ und sein Hook decken sie |
| E4 nur Endpunkt geprüft | BossMods Wegsuche plant über die Karte |
| E5 Signatur nach Patch | kein eigener Hook |
| E6 Modul und Schnittstelle übersehen | Grundlage der Bauart (B2b) |
| E7 Verkettung der Hooks | kein eigener Hook; KI und fremde Voreinstellung gehen vor |
| E8 Ein Urteil der Lernregel an der Grenze täuscht unter Buffs | Die Lernregel urteilt nur tief in einer Seite („Lernregel (B3b)“) |
| E9 Ein abgebrochenes Fenster zählte als Fehlschlag | Nur Verfehlen auf der Seite und Treffer im Fenster zählen |
| E10 Das Fenster hinge am vorigen positionalen Druck | Es hängt am nächsten GCD |
| E11 Trick Attack | positionaler oGCD hält das Fenster zu |
| E12 Abstand aus falschem Maß | Kantenpuffer 0,5 y wie BossMods Option (bei 5 y Abstand 5,7°). Eine Drehung des Ziels über den Puffer hinaus verfehlt beim ersten Mal; erst danach deckt True North bei vollen Ladungen, weil das Band auf diesen Abstand gewachsen ist (B3c) |
| E13 Rückstoß im Schritt | BossMods „Special“ |
| E14 Eingabeprüfung | BossMods Hook |

**Falsifikation der Bewegung**
- (1) *Kein Defekt:* widerlegt am Mitschnitt (viermal Demolieren mit 0 %, dreimal Kasha mit 56 %; „Messung an der
  Puppe“).
- (2) *Option falsch:* nicht widerlegt, sondern begrenzt. BossMod bewegt ihn in eine Fläche, die es nicht kennt; die
  Selbstkontrolle stellt erst nach dem Treffer ab. Mit Modul kennt BossMod die Mechanik des Kampfes; ohne Modul geht er
  höchstens 1,5 y, davon 0,5 y über die Kante. Restpreis: ein Treffer je Ziel, zwei je Gebiet, in einer Fläche ohne Wirkbalken, die
  genau an der Kante beginnt – in schweren Inhalten kann ein Treffer töten. Wer an der Kante steht, ist diesem Treffer
  auch ohne RSR nah: Jedes zweite Positional verlangt den Schritt ohnehin von ihm. Die Hypothese steht als tragende
  Annahme T3.
- (3) *Ausgeliefert, nichts ändert sich – warum?* Eine der Voraussetzungen fehlt (BossMod fehlt oder lehnt die
  Voreinstellung ab, seine KI geht, eine eigene Voreinstellung ist aktiv, das Ziel dreht sich mit ihm), oder die
  Selbstkontrolle hat für das Ziel oder das Gebiet abgestellt, oder er steht nicht an der Kante. Jeder Fall schreibt seinen Grund einmal in die Spur.

**Anforderungen (seine Vorgaben → Kriterium → Ort → Beleg → Messweg)**

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| P1 | Minimale Bewegung in die richtige Stellung (15.11., 19.11.) | Ziel ist die nächste Stelle der Seite mit 0,5 y Puffer, höchstens eine Achteldrehung weit und nur, wenn er vor der Entscheidung über True North oder dem GCD ankommt; nach dem Fenster keine Bewegung | „Was gilt“, Fenster, Höchstweg, „Nur ein Schritt, der ankommt“ | BossMod-Quelltext, Code | „positional move: … pressed …° inside its side, true north no - hit“; „positional move: … y further after the window, …, … y in it“ |
| P2 | Sicherheit vor Schaden | Weg und Ziel aus BossMods Gefahrenkarte; kein Fenster unter seiner KI oder fremden Voreinstellung | Voraussetzungen | BossMod-Quelltext | „positional move: not now - <Grund>“ mit „BossMod's AI walks you in this fight“ oder „your BossMod preset <Name> is active“ |
| P3 | Kein Supergau, im Spiel lernen (14.11.) | nach einem Fehlschlag kein Fenster für das Ziel, nach dem zweiten im Gebiet keines | Selbstkontrolle | statisch | „positional move: stopped for this target/area - …“ |
| P4 | Seine Taste geht vor (Spielweise) | Eingabe von ihm überstimmt BossMods Bewegung | BossMods Hook | BossMod-Quelltext (e124067, `MovementOverride`: Die Richtung des Moduls gilt nur, solange die eigene Eingabe null ist) | nicht nötig: Der Vorrang steht in der einen Bedingung, durch die jede Bewegung des Moduls läuft |
| P5 | Alle Nahkämpfer (Universell zuerst) | jeder GCD in `ActionPositional`; positionale oGCDs halten das Fenster | Fenster | Code | Zeilen bei MNK, SAM, DRG, RPR, VPR, NIN |
| P6 | Nichts, was ihn für Schaden aus einer sicheren Position holt (Spielweise), mit P1 als seiner Ausnahme | Bewegung nur an der Kante, mit Höchstweg; ohne Modul des Kampfes höchstens 1 y bis zur Grenze | Fenster, Höchstweg, „Ohne laufendes BossMod-Modul“ | Code | „positional move: not now - …“ mit „the side is more than an eighth of a turn away“ oder „no BossMod module runs and you do not stand at the edge“ |

**Tragende Annahmen**
- T1: Modul-, Spur- und Optionsnamen gelten in seinem BossMod wie in e124067 (16.12.2026). Prüfung: `Presets.Create`
  antwortet „false“, die Spur schreibt „BossMod refused the preset“.
- T2: Deaktivieren hält die Bewegung im selben Frame an. Bis BossModReborn 7.5.8.15 [Schätzung: BossMods Modul läuft nur
  aus der aktiven Voreinstellung]; ab 7.5.8.16 am Quelltext: `Presets.ClearActive` schaltet die von der Voreinstellung
  eingeschaltete KI aus und leert ihr Ziel im selben Aufruf (`SwitchToIdle`, `Controller.Clear`). Prüfung: Spurzeile
  „positional move: … y further after the window, your own keys yes/no“, 0,3 s nach jedem Fenster; mehr als 1 y ohne eigene
  Taste widerlegt die Annahme (Vorhersage `positional-move-stops-with-window`; Gegenfall: ein Rückstoß im selben
  Augenblick). Hält sie nicht, bewegt BossMod ihn nach dem Fenster weiter („Absturz“ nennt die Folge für eine verbliebene
  Voreinstellung).
- T3: BossMods Karte führt die Gefahren am Weg. Mit Modul des Kampfes trägt es die Mechanik; ohne Modul fehlen Treffer
  ohne Wirkbalken und geratene Formen können falsch sein. Deshalb geht er ohne Modul höchstens 1 y bis zur Grenze. Hält
  die Annahme nicht, führt ihn der Schritt für den Positionsbonus in einen Rückenkegel, der an der Kante beginnt.
  Prüfung: Spurzeile „positional move: stopped for this target - …“ nach einem Treffer im Fenster.

*Gemessen* (Spur vom 22.12.2026, Schnitter): sechs Schritte. In zweien stand er beim Druck in der Seite (15 und 43°
tief), beide trafen. Bei vieren verfehlte er sie um 4, 27, 90 und 115°; bei den letzten beiden hatte sich das Ziel
weggedreht, und ein Weg dorthin hätte um den Gegner geführt; diese Fenster öffnen mit dem Höchstweg nicht mehr. Warum er
bei 27° in 1,8 s nicht ankam, sagt die Spur nicht. Mit dem Höchstweg (Spur vom 25.12.2026, Schnitter): acht Fenster, zwei in
den Rücken, sechs in die Flanke. In fünfen kam der GCD ohne True North nach 1,8 bis 2,5 s; alle fünf trafen, 16 bis 35° tief
in der Seite. Eines öffnete 0,1 s vor dem GCD, der ohne Bonus blieb, weil 9° fehlten; ein solches öffnet nach „Nur ein Schritt,
der ankommt“ nicht mehr. In einem kam er in 1,3 s nur 5° der nötigen 18° voran, dann ging True North; ob BossMod ihn vor einer
Fläche anhielt oder das Ziel mitdrehte, sagt die Spur nicht. Eines endete nach 1,5 s ohne GCD. Nach dem Fenster ging er höchstens 0,3 y weiter, einen Treffer im Fenster gab es nicht.
Wie weit er im Fenster lief, stand nicht in der Spur; die Zeile nach dem Fenster nennt es jetzt. Eine Zeile „stopped“ kam
nicht vor: Die Abstellung durch fremde Treffer ist am Code begründet, nicht beobachtet.

*Verworfen:* Höchstweg nur 1 y auch mit Modul – aus der Mitte der Flanke käme er nie an die Kante, und jedes zweite
Positional verfehlte weiter; ohne Modul gar kein Schritt – an der Puppe und in Kämpfen ohne Modul verfehlte wieder jedes
zweite Positional ohne Ladung („Messung an der Puppe“), bei einem Weg von höchstens 1,5 y; ein Höchstweg allein nach der
Zeit bis zum GCD – ohne Ladung erlauben 2,2 s 13 y, also jeden Weg um das Ziel; deshalb gelten Achteldrehung und Zeit
zusammen; eine feste Strecke (1, 3 oder 5 y) – was ein kurzer Schritt ist, hängt an der Größe des Gegners: Um einen Gegner
mit 10 y Radius liegt schon der Schritt aus der Mitte der Flanke darüber, um eine Puppe reichten 3 y um das halbe Ziel.

**Wechselwirkungen**
- *Bewegungssperre beim Wirken (Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“):* BossMods Gehen für
  Positionals fällt zwischen die GCDs. Die Nahkämpfer wirken kaum (Iaijutsu, Harpe); dort hält BossMod über
  `MaxCastTime`.
- *Blickwache (Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“):* Sie dreht und bewegt nicht. True North
  dreht nichts.
- *Avarice:* liest dasselbe Signal und zeigt unter True North keine Seite.

**Falsifikation von B3**
- *Kein Defekt:* B3a widerlegt die These am Code: Die KI lief unter True North umsonst (BossModReborn
  `AIBehaviour`). B3c ebenso: An der Kante bleibt ein Fehlurteil des Spiels ohne Antwort.
- *Option falsch:* Das Band lerne aus Zufall. Dagegen: Nur ein Urteil des Spiels gegen RSRs Messung weitet es, und es
  verbraucht nur Ladungen, die sonst stünden.
- *Ausgeliefert, nichts ändert sich – warum?* Wenn nie ein Bonuswert gelernt wird, weil er nie True North nutzt und
  nie tief in einer Seite steht. Dann bleibt das Band null und B3c wirkt nicht; B3a wirkt davon unabhängig. Die
  Spurzeile mit „unknown" zeigt den Fall.

**Messweg**
- Je positionale Aktion eine Spurzeile „positional: <Aktion> needs <Seite> …, <Abstand>° inside …, true north
  yes/no – hit/miss/unknown (bonus n%), band b°".
- Vorhersage `positional-learns` (A819): Nach einer Zeile mit True North und einem Treffer folgt für dieselbe Aktion
  eine Zeile „hit" ohne True North.

---

## Physische Fernkämpfer (BRD · MCH · DNC)

```mermaid
flowchart TD
    A[GeneralGCD] --> B[DoT / Ressourcen-Erhalt]
    B --> C[Burst-Fenster]
    C --> D{Gegneranzahl}
    D -- AoE --> E[AoE-Level-Kette]
    D -- ST --> F[ST-Level-Kette]
    E --> G[base.GeneralGCD]
    F --> G

    H[Gruppen-Mitigation] -.-> I{welche Aktion}
    I -- BRD --> J[Troubadour]
    I -- MCH --> K[Tactician]
    I -- DNC --> L[Shield Samba]

    style J fill:#36c,color:#fff
    style K fill:#36c,color:#fff
    style L fill:#36c,color:#fff
```

### Identisch in allen drei

1. **Gruppen-Minderung** (Troubadour/Tactician/Shield Samba) —
   dieselbe Rolle, dieselbe Dauer (15 s), dieselbe BMR-Auslösung (`RefreshBeforeHit` vor Raidwide und
   Tankbuster). Die drei sind eine Familie: Die neue ersetzt die stehende, gleich von wem, und aufgefrischt wird nur,
   wenn keine der drei den angekündigten Treffer noch abdeckt (Konzept 08, „Eine fremde Minderung derselben Familie
   zählt wie die eigene", A592).
2. **Level-Ketten dominieren den Filler.**
3. **Kein Raise, keine GCD-Heilung; Second Wind in `HealSingleAbility` bei allen drei.**

### Wo die Gruppe auseinanderläuft

| | BRD | MCH | DNC |
|---|---|---|---|
| `HealAreaAbility` | – | – | **✓** (Curing Waltz, Improvisation) |
| `DispelAbility` | **✓** (Warden's Paean) | – | – |
| `MoveForwardAbility` | – | – | ✓ (En Avant) |
| `MoveBackAbility` | ✓ (Repelling Shot) | – | – |

Die Unterschiede folgen den Aktionen, die nur ein Job hat (Curing Waltz, Improvisation, Warden's Paean, En Avant,
Repelling Shot).

---

## Magische Fernkämpfer (SMN · RDM · PCT · BLM)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Phasen-/Zustandsautomat}
    B -- "BLM" --> C[Stufen: Haltung aus neutral, Fläche, Einzelziel, Bewegung]
    B -- "SMN" --> D[Bahamut / Phoenix / Solar]
    B -- "RDM" --> E[Mana-Balance]
    B -- "PCT" --> F[Motif / Muse]
    C --> G[Filler]
    D --> G
    E --> G
    F --> G
    G --> H[base.GeneralGCD]

    style C fill:#4a3,color:#fff
```

### Identisch in allen vier

1. **Addle-Sustain** über `UseAddle` (zentral, Konzept 03, „C2“)
   in beiden Defense-Slots; derselbe Helfer beim Blaumagier (A943).
2. **Ein Zustandsautomat als Kern**, Filler nur als Rest.

### Wo die Gruppe auseinanderläuft

| | SMN | RDM | PCT | BLM |
|---|---|---|---|---|
| Automat liegt in | benannten Stufen (Konzept 04, „A4a · Zweige oberster Ebene zu benannten Stufen“) | `GeneralGCD` | benannten Stufen (ebenso) | benannten Stufen (`TryEnterStanceFromNeutral`, `TryAoeGCD`, `TrySingleTargetGCD`, `TryMovementFallbackGCD`; ohne Gegner in Reichweite `TryDowntimeMaintenance`) |
| `HealSingleGCD` | ✓ | ✓ | – | – |
| `RaiseGCD` | ✓ | ✓ | – | – |
| `MoveForwardGCD` | ✓ | – | – | – |

SMN, PCT und BLM gliedern ihren Automaten in benannte Stufen, RDM führt ihn in `GeneralGCD`. Der Unterschied ist
Ablauforganisation, nicht Job-Komplexität.

---

## Gruppenvergleich in einer Tabelle

| Gruppe | gemeinsame Makrostruktur | echte Abweichungen | unbegründete Abweichungen |
|---|---|---|---|
| Heiler | Kurzschluss → Sustain → Ressource → AoE → DoT → Filler (Gelehrter: DoT vor AoE, „Ähnlich, aber abweichend“) | Eukrasia, Pet, Karten; Gelehrter ohne Pflege im Pull („Pflege auf dem Tank im Pull“) | – |
| Tanks | Ressource → AoE/ST → Combo → Ranged-Fallback | – | Unverwundbarkeit an zwei Orten (Konzept 05, „Zwei Ebenen der Dispatch-Overrides“) |
| Nahkämpfer | Burst → Combo → AoE → Ranged-Fallback | Mudra, Formen, Positionals | – (DRG, MNK und VPR haben den Sprung zum Ziel im Countdown, 060b8fc82, „Der Sprung zum Ziel am Ende des Countdowns“) |
| Phys. Ranged | DoT/Ressource → Burst → AoE/ST | Tänze (DNC) | – |
| Mag. Ranged | Automat → Filler | Elementphasen | RDM führt den Automaten inline, die anderen drei in Stufen |
