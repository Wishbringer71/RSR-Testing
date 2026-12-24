# 16 · Abgleich mit dem Regelkatalog von xivanalysis

**Leitfrage:** Welche Regeln für gute Rotationen kennt xivanalysis, und wo weicht RSR ab — mit welchem Grund?

## Antwort

**RSR deckt die mechanisch prüfbaren Regeln von xivanalysis ab oder weicht mit Grund ab, meist mit einer
Sicherheitsregel, also gewollt.** Eine Regel ergänzt RSR aus dem Abgleich: Beim Beschwörer ging Searing Flash
verloren, wenn Searing Light außerhalb einer Demi fiel und Ruby's Glimmer vor der nächsten Demi ablief (Konzept 01, SMN,
„Searing Flash vor dem Ende von Ruby's Glimmer“).

**Auftrag (01.10.2026):** „generell schauen, welche regeln dort für gute rotationen gelten und was bei rsr
verbesserungswürdig wäre". Dazu seine Präzisierung: Sicherheit geht vor; eine Rotation, die deshalb weniger
Schaden macht als die Erwartung von FFLogs, ist nicht schlechter.

**Quelle und ihr Status:** `xivanalysis/xivanalysis`, MIT-Lizenz, nur gelesen. Der Abgleich Regel für Regel gilt
dem Stand 25.09.2026 (f532855); die Regeln, die ein Mitschnitt messen kann, sind am Stand 08.11.2026 (deb2253) an
seinen Mitschnitten gemessen (Konzept 14, „Werden die Fenster genutzt?", dritter Durchgang).
Es wertet FFLogs-Reports je Job aus, Patch 7.0 bis 7.5, und bewertet auf Schaden hin. Eine
Community-Auswertung, keine Spielquelle; Code wird nicht übernommen. Der Katalog sind die Vorschlagstexte und
Erwartungen der Module unter `src/parser/core/modules` und `src/parser/jobs/<job>/modules`.

## Allgemeine Regeln (alle Jobs)

| Regel bei xivanalysis | RSR | Einordnung |
|---|---|---|
| GCD rollen lassen (Always Be Casting), nicht zu viel einweben | Ausführungssperre, Animationssperre, Einweben nach Fenster | abgedeckt |
| Kombos nicht brechen | Kombologik je Aktion | abgedeckt |
| Procs nicht verfallen lassen, nicht überschreiben | „Granted windows" (seit 7.5.6.13): Aktionen mit Statusbedarf bis zum Ablauf nutzbar; je Job Regeln „vor Ablauf" | abgedeckt; Lücke nur, wo eine Rotation die Aktion zusätzlich an ein Fenster bindet (Searing Flash: Konzept 01, SMN, „Searing Flash vor dem Ende von Ruby's Glimmer“) |
| DoTs nicht auf unverwundbare Ziele, nicht zu früh erneuern | Ziele mit Unverwundbarkeit ausgeschlossen (`InvincibleStatus`); Erneuerung auf dem letzten GCD ohne verlorenen Tick und nicht vor dem Tod des Ziels („Time DoT refreshes from DoT ticks and time to kill (Experimental)", Upstreams DoT-Planer, ab Werk an, A341) für DoTs mit Potenzangaben, sonst nach „GCDs left on the DoT or status when it is reapplied" (je Aktion; für einen DoT ausgeblendet, solange der Planer an ist); auf mehreren Gegnern zuerst auf den mit den meisten HP, dann in Ablaufreihenfolge (seine Vorgabe, Konzept 03, „Wahl des DoT-Ziels") | abgedeckt; Zeitpunkt der Erneuerung ist Einstellung, Wirkung nicht gemessen |
| Flächenaktionen nur gegen genug Ziele | `AoeCount` je Aktion | abgedeckt |
| Swiftcast vor Ablauf für einen Zauber nutzen | Bei Jobs mit Wiederbelebung für sie zurückgehalten | **abweichend mit Grund:** seine Vorgabe |
| Lucid Dreaming auf Abklingzeit halten | Bei MP-Schwelle | **abweichend mit Grund, seine Entscheidung:** bei vollem MP verfiele die Wirkung, und die Abklingzeit fehlte, wenn MP wirklich gebraucht wird (Konzept 18, „Wiederbelebung, Verbrauchsgüter, MP“, „Use Lucid Dreaming below this MP"). The Balance (White Mage Basic Guide, 02.10.2026): „around 80% MP and keeping it on cooldown“; RSRs Schwelle steht ab Werk bei 6000 MP (60 %) |
| Defensiven „zu hilfreichen Zeiten" nutzen | Gefahrbezogene Abwehr (Konzepte 08, 09, 13) | abgedeckt, nach seiner Sicherheitsregel |
| Overheal vermeiden | Heilziel nach Gefahr, Vorab-Heilung, Schild nicht als Heilung (Konzept 07) | abweichend, wo die Sicherheit früher heilen lässt |
| Nicht sterben | — | Sicherheitsregeln |

## Beschwörer, Weißmagier, Krieger, Maschinist: Regel für Regel

**Beschwörer.** Aetherflow nicht verlieren: Fester und Necrotize fallen spätestens, wenn Energy Drain in so vielen
Einwebungen bereitsteht, wie Ladungen liegen (`WillHaveOneChargeGCD(AetherflowStacks)`), außer sie warten auf das
Zwei-Minuten-Fenster, das spätestens mit Energy Drain kommt (Konzept 01, SMN,
„Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster“, A375) — abgedeckt. Ruin IV nicht in der Demi —
abgedeckt (`UseFillers`). Ruin IV vor dem nächsten Energy Drain: abgedeckt, gerechnet aus Spieldaten (xivapi,
01.10.2026). Energy Drain gewährt Further Ruin für 60 s und hat 60 s Abklingzeit; RSR wirkt es in jeder Demi, und zwischen zwei Demis auf Abklingzeit (Konzept 01, SMN). Ein
Minutenzyklus mit 2,5-s-GCD braucht: Demi 15 s, Ifrit 13,5 s (Beschwörung 2,5 + zwei Ruby Rite je 3,0 + Crimson Cyclone
und Strike je 2,5), Titan 12,5 s (Beschwörung + vier Topaz Rite je 2,5), Garuda 12 s (Beschwörung 2,5 + vier Emerald
Rite je 1,5 + Slipstream 3,5) — zusammen 53 s, dazu die Beschwörung der Demi, die selbst ein GCD ist (Aktionsblatt,
xivapi v2, 16.12.2026: Summon Bahamut liegt neben seiner eigenen Abklinggruppe in Gruppe 58, der des GCD), also 55,5 s.
Es bleiben 4,5 s: ein Füllerplatz je Minute, ab einem GCD von etwa 2,47 s zwei; Ruin IV hat unter den Füllern den ersten
Platz (`UseFillers`). Verloren geht es nur, wenn eine Wiederbelebung oder Heilung diesen Platz nimmt — gewollt.
Höchstens zwei Ruin III je Minute: folgt aus der Reihenfolge (Beschwörungen und Riten vor Füllern), nicht gemessen.
Enkindle und Deathflare je Demi, Rekindle je Phoenix, Mountain Buster nach jedem Topaz — abgedeckt. Sechs Demi-GCDs je
Beschwörung — abgedeckt, außer wo eine Wiederbelebung oder Heilung einen Platz nimmt (gewollt). Searing Flash je Searing
Light — abgedeckt (Konzept 01, SMN, „Searing Flash vor dem Ende von Ruby's Glimmer“). Slipstream über die volle Dauer:
hängt am Gegner, nicht steuerbar. Physick „in Gruppeninhalten nicht": **abweichend mit Grund** — RSR heilt als
Nicht-Heiler nach seinen Einstellungen, Sicherheit vor Schaden. Swiftcast: siehe „Allgemeine Regeln (alle Jobs)".

**Weißmagier.** Glare IV alle drei Ladungen, Lilien nicht überlaufen lassen, Blood Lily nicht überlaufen, Afflatus
Solace vor Cure II, Divine Caress nach Temperance — abgedeckt. Divine Benison und Aquaveil „so oft wie möglich",
Temperance „oft", Divine Benison „nicht für Tankbuster halten": **abweichend mit Grund** — RSR setzt sie gefahrbezogen
ein und streckt sie über die Zeit (Konzept 08), Sicherheit vor Schaden. Nur an der Ladungsgrenze geht Divine Benison
auch ohne Gefahr auf den Angegriffenen (A376): Die zweite Ladung bleibt für die Gefahr, und die Wiederaufladung läuft
wieder. Dia nicht zu früh erneuern: siehe „Allgemeine Regeln (alle Jobs)".

**Krieger.** Beast Gauge nicht überlaufen (Infuriate nur bis 50), Nascent Chaos nicht überschreiben (Infuriate liefert
den Status), Inner Release, Primal Wrath und Primal Ruination nutzen, Surging Tempest halten — abgedeckt. Primal Rend
nur in Zielnähe
(„Max distance you can be from the boss for Primal Rend use (Danger, setting too high will get you killed)", sonst nur
mit „Use Primal Rend while moving (Dangerous)" oder
„Use Primal Rend while standing still outside of configured melee range (Dangerous)"): **abweichend mit Grund** — seine
Bewegungsregel; verfällt Primal Rend Ready, weil das Ziel weiter weg steht, ist das gewollt.

**Maschinist.** Battery nicht überlaufen (Automaton Queen vor 100), Heat nicht überlaufen, Wildfire mit Hypercharge,
Automaton Queen vor einer vorhergesagten Pause beenden, Double Check und Checkmate nicht über die Ladungen —
abgedeckt. Reassemble: xivanalysis erlaubt Drill, Air Anchor, Chain Saw, Excavator; RSR nimmt Drill
unterhalb von Chain Saw und unter einem offenen Schadensfenster (A1458). Sonst kein Verlust, gerechnet aus Spieldaten (xivapi, 01.10.2026): Alle vier treffen mit
Potenz 660, ein Reassemble auf Drill brächte also nicht mehr. Reassemble lädt alle 55 s, höchstens zwei
Ladungen. Air Anchor (40 s), Chain Saw (60 s) und Excavator (nach Chain Saw) geben in zwei Minuten sieben
geeignete GCDs auf gut zwei Ladungen; der längste Abstand zwischen zwei geeigneten GCDs ist höchstens 40 s,
kürzer als eine Ladezeit — eine Ladung läuft nie über.

Für die Potenz ist Drill gleichwertig, für den Zeitpunkt nicht: Unter Gruppenbuffs auf Kritische- oder
Direkttrefferrate wirkt Reassemble als Schaden. Ob RSR dafür eine Ladung hält (nein, weil der Grund das Verhalten
anderer Spieler wäre), Drill unter einem liegenden Buff zulässt (ja) oder eine Ladung für das eigene Trankfenster hält
(nein): Konzept 17, „Entscheidung“ und „Die zwei Fälle ohne fremdes Verhalten“.

## Übrige Kampfjobs

**Die Klasse „Proc verfällt, Leiste läuft über, Status überschrieben" ist für alle Jobs schon geprüft** (Konzept 14,
„Werden die Fenster genutzt?“, A165–A167): Die Aktionsmatrix listet jeden Verbraucher eines Fensters, dessen Aufrufe
alle an eine eigene Bedingung gebunden sind und keinen Rückfall vor Ablauf tragen; jeder Kandidat ist dort von Hand
bewertet. Die xivanalysis-Regeln dieser Klasse decken sich mit dieser Liste. Searing Flash führt die Matrix
„mit Rückfall vor Ablauf" (Konzept 01, SMN, „Searing Flash vor dem Ende von Ruby's Glimmer“). Die übrigen Kandidaten
tragen eine Bedingung, die das Fenster selbst ist (Schnitter, Viper, Monk, Ninja-Mudras, Rotmagier, Pictomancer), deren
Zweck sie ist (Heilbedarf, Burst, Tanzschritte) oder eine Sicherheitsregel (Primal Rend).

Am Code nachgesehen, weil xivanalysis sie eigens nennt: Baneful Impaction, Fire's und Wind's Reply,
Prefulgence, Tenri Jindo, Zanshin tragen eine Ablaufregel; Polyglot, Esprit, Federn, Munition, Blood, MP des
Dunkelritters eine Leistengrenze; Karten des Astrologen werden vor dem nächsten Ziehen ausgespielt.

Die Fenstererwartungen (etwa acht GCDs je Lance Charge) hängen an der Fensterplanung der Rotationen und lassen sich
am Code nicht ohne Kampfverlauf beurteilen. Sie sind an seinen ACT-Mitschnitten gemessen; Umfang, volle Fenster und
erklärte Lücken stehen in Konzept 14, „Werden die Fenster genutzt?“, dritter Durchgang. Regeln zu Leisten, die in
keiner Zeile eines Mitschnitts stehen, prüft der Abgleich je Job am Code (Konzept 14, „Vergleich mit The Balance“).

Die Aktionsmatrix findet nur Verbraucher mit eigener Bedingung in jedem Aufruf; ein Fenster, das an anderer Stelle
verfällt (etwa weil ein höherer Zweig den Platz nimmt), zeigt erst ein Report.

## Ausgeschlossen

- **Regeln übernehmen, die seiner Sicherheitsregel widersprechen** (Swiftcast verbrauchen, Defensiven auf
  Abklingzeit statt auf Gefahr, Primal Rend auf Distanz): ausgeschlossen, seine Vorgabe.
- **xivanalysis als Maßstab für „besser"**: ausgeschlossen. Weniger Schaden aus einer Sicherheitsregel ist
  gewollt (seine Präzisierung); der Abgleich nennt Abweichung und Grund.
- **Laufzeitmessung über FFLogs als Teil einer Regel**: ausgeschlossen, sie wartete auf sein Hochladen und
  eine spätere Auswertung (`.claude/rules/code.md`, „Entscheidung zur Laufzeit"). Ein Report bleibt ein Prüfmittel.
