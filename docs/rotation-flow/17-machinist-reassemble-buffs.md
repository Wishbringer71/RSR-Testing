# 17 · Maschinist: Reassemble in die Gruppenbuffs legen?

**Leitfrage:** Soll der Maschinist eine Reassemble-Ladung für die Gruppenbuffs halten, und welcher Buff zählt am
meisten?

## Entscheidung

**Nein. Reassemble fällt auf das nächste Werkzeug; RSR hält keine Ladung für fremde Buffs** (Nullvariante O0,
entschieden am 02.10.2026, A246). Die Frage kommt aus dem Abgleich mit xivanalysis (Konzept 16, „Beschwörer,
Weißmagier, Krieger, Maschinist: Regel für Regel“).

**Liegt ein Fenster schon offen, zählt auch Drill** (O5, A1458): Liegt ein Raidbuff eines anderen auf dem Spieler oder am
Ziel, oder steht er unter der eigenen Tinktur (`DamageWindowOpen`, Konzept 03, „K3 – Fenster der Gruppe am Spiel messen“),
und ist nur ein Gegner in Reichweite, nimmt Reassemble das nächste der vier Werkzeuge, Drill eingeschlossen. Eine Ladung für
das eigene Trankfenster hält RSR nicht („Die zwei Fälle ohne fremdes Verhalten“).

**Im Rudel vor Stufe 90 nimmt die Fläche es nur, wo sie mehr bringt als das Werkzeug, das es sonst bekäme** (A1603). Reassemble macht jeden
Treffer der nächsten Waffenfertigkeit sicher kritisch und direkt, hebt also beide gleich; es entscheidet die Potenz aus den Wirktexten:
- Ab Stufe 76 ist das Air Anchor (660, alle 40 s, öfter als eine Ladung nachkommt), auf Stufe 58 bis 71 Drill (660, alle 20 s): Spread Shot (110 je
  Gegner) ab sieben, Scattergun (130) ab sechs Gegnern.
- Auf Stufe 72 bis 75 geht die Ladung von Drill im Rudel in Bioblaster, den Reassemble nicht nutzt, und vor Drill kommt höchstens
  Clean Shot (270 in der Kombo): dort jede Fläche ab ihrer Gegnerzahl (ab Werk drei, 330).
- Ab Stufe 90 tragen Chain Saw und Excavator den sicheren Treffer zu allen Gegnern in ihrer Fläche und bleiben vorn.
*Ohne den Vergleich* galten feste Zahlen (fünf, mit Scattergun vier): bei vier Gegnern 520 statt 660 Potenz, auf Stufe 72 bis 75 dagegen lag
Reassemble bei drei und vier Gegnern das ganze Rudel über brach. *Verworfen:* Upstreams dritte feste Zahl (7.5.8.36, drei ohne Drill oder mit
Bioblaster ohne Air Anchor); ihr Gedanke, das verbleibende Werkzeug zu fragen, trägt die Regel. *Preis:* Stirbt das Rudel, bevor Air Anchor
wiederkommt, fällt Reassemble erst im nächsten; die Ladung geht nicht verloren, solange die Leiste nicht voll ist.

**Sein Auftrag (01.10.2026):** prüfen, „wer alles in der gruppe ist und gruppenbuffs liefern kann, wie häufig diese
gecasted werden könnten und wie die abklingzeit wäre, und welcher der gerade möglichen gruppenbuffs den größten
effekt hat … wie optimaler schaden erzielt werden kann vs. den nachteilen eines zurückhaltens."

## Begründung

- **Der einzige Grund zu halten ist das Verhalten anderer Spieler:** die erwartete Buff-Zeit der Gruppe. Seine Regel
  in `CLAUDE.md`: „Das Verhalten anderer Spieler ist eine Annahme, nie ein tragender Grund." Auch ein gemessener Takt –
  derselbe Buff zweimal im Abstand seiner Abklingzeit gesehen – sagt fremdes Verhalten voraus, statt es zu sehen. Ohne
  fremde Buffs gibt es keinen Gewinn; die Abhängigkeit ist das Wesen der Regel.
- **Der Gewinn liegt im Promillebereich und kann negativ sein:** je zehn Minuten höchstens rund 0,55 % in vollen Gruppen
  und rund 0,2 % in seinen leichten Gruppen mit null bis zwei Buff-Jobs; endet der Kampf, während die Ladung gehalten
  wird, fehlt ein ganzer Reassemble, und im Gleichtakt der Buffs ist das mehr, als das Halten in zehn Minuten einbringt
  (Abschnitt „Grenzen der Zahlen", angenommene Spielerwerte). Diese Zahlen tragen die Entscheidung nicht; sie fällt am
  ersten Grund.

## Die Gruppenbuffs (Spieldaten)

Aus den Wirktexten (xivapi, 01.10.2026; am Job-Guide, na., am 16.12.2026 wörtlich nachgelesen); die Gruppenbuffs alle
20 s Dauer, 120 s Abklingzeit, Radiant Finale 110 s:

| Buff | Job | Wirkung | Gewinn, wenn ein Reassemble in den Buff rückt, als Anteil eines Reassemble-Treffers (Modell) |
|---|---|---|---|
| Battle Litany | Dragoon | +10 % Krit-Rate | 3,0 % — am höchsten |
| Chain Stratagem | Gelehrter | +10 % Krit-Rate (auf dem Gegner) | 3,0 % — am höchsten |
| Divination | Astrologe | +6 % Schaden | 2,2 % |
| Radiant Finale | Barde | +2/4/6 % Schaden je Coda | bis 2,2 % |
| Searing Light, Embolden, Brotherhood, Starry Muse, Technical Finish | Beschwörer, Rotmagier, Mönch, Piktomant, Tänzer | +5 % Schaden | je 1,8 % |
| Dokumori | Ninja | +5 % erlittener Schaden (Gegner) | 1,8 % |
| Arcane Circle | Schnitter | +3 % Schaden | 1,1 % — am niedrigsten |
| Battle Voice | Barde | +20 % Direkttreffer-Rate | nicht bezifferbar (siehe „Warum die Krit-Buffs vorn liegen") |
| Devilment | Tänzer | +20 % Krit- und Direkttreffer-Rate | nur für den Tanzpartner |
| The Spear, The Balance (Karten) | Astrologe | +6 % bzw. +3 % Schaden auf einem Mitglied, 15 s (Fernkämpfer: The Spear 6 %, The Balance 3 %) | 2,2 % bzw. 1,1 %, nur wenn die Karte auf ihm liegt |

**Warum die Krit-Buffs vorn liegen:** Laut Wirktext erhöht ein Buff auf Krit- oder Direkttreffer-Rate unter
Reassemble den Schaden. Wie stark, sagt das Spiel nicht; Gemeinschaftsquellen (consolegameswiki, Allagan Studies)
nennen für Krit: Die Rate wird zum Krit-Multiplikator addiert. Für Direkttreffer nennt keine der beiden Quellen eine
Regel — Battle Voice bleibt deshalb unbeziffert. Die Rangfolge bleibt über angenommene Krit-Multiplikatoren 1,5–1,7,
Krit-Raten 20–30 % und Direkttreffer-Raten 30–50 % gleich (Selbsttest des Skripts); die Prozentwerte hängen an diesen
angenommenen Werten. Für die Entscheidung trägt keine dieser Zahlen: Sie scheitert an fremdem Verhalten als Grund,
nicht an der Höhe.

**Wie häufig:** Jeder Buff einmal je 120 s (Radiant Finale 110 s). Gruppen, die ihre Buffs zusammenlegen, haben ein
Fenster je zwei Minuten; in Zufallsgruppen liegen sie auseinander. Reassemble lädt alle 55 s mit zwei Ladungen (ab
Stufe 84, Enhanced Reassemble): Je zwei Minuten ließen sich höchstens zwei Ladungen in ein Fenster legen.

**Größenordnung** (`.github/scripts/audit/reassemble_buff_model.py`, angenommene Werte gekennzeichnet): Eine
Reassemble ist etwa drei Viertel einer 660er-Potenz wert: Ein Werkzeug mit Potenz 660 trifft mit Reassemble als
kritischer Direkttreffer mit dem Gegenwert 1320, ohne im Mittel mit 835 (angenommen: Krit-Multiplikator 1,6, Krit-Rate
25 %, Direkttreffer-Rate 40 %); der Unterschied von 485 ist der Wert einer Ladung. In ein Buff-Fenster verschoben,
bringt sie je Buff 1,1 bis 3,0 Prozent eines Reassemble-Treffers mehr (15 bis 39); in einer vollen Gruppe mit den
sechs stärksten Buffs rund 14 Prozent (185), bei bis zu zwei verschobenen Ladungen je zwei Minuten zusammen etwa eine
halbe 660er-Potenz je zwei Minuten.

## Was RSR zur Laufzeit weiß

- **Wer in der Gruppe ist:** `PartyComposition`, und daraus die Buffs der Gruppe (`StatusList`, `JobBuffs` — Devilment
  fehlt dort, es wirkt nur auf den Partner).
- **Ob ein Buff liegt:** am Spieler (`PlayerHasStatus(false, …)`, jede Quelle) bzw. am Gegner für Chain Stratagem und
  Dokumori. `HasBuffs` fragt „alle zugleich" und taugt für „irgendeiner" nicht.
- **Wann der nächste kommt:** nicht direkt — fremde Abklingzeiten sind nicht lesbar. Lesbar ist nur, wann ein Buff
  zuletzt anfing; jede Vorhersage daraus ist eine über fremdes Verhalten.

## Ausgeschlossen

- **Eine Ladung für das vorhergesagte Fenster halten (O1):** ruht auf fremdem Verhalten (Begründung). Ihre übrigen
  Kosten wären beherrschbar gewesen – gehalten wird nur eine von zwei Ladungen, eine Fehlvorhersage kostet höchstens
  55 s Warten und den Bonus, nicht die Ladung; Kampfende und Pausen ließen sich über `GetCorrectedTTK` und
  `BMRDowntimeWithin` abfangen, ein belegter Einwebeplatz über `BurstWeaveSlotContested` –, aber keine davon hebt den
  tragenden Grund auf. Unter Stufe 84 (eine Ladung) hätte sie ohnehin nicht halten dürfen.
- **Nur für das eigene Zwei-Minuten-Fenster halten, um die Gruppenbuffs zu treffen (O2):** trifft die Gruppe nur
  zufällig. Der Maschinist trägt in seinem Fenster keinen eigenen Schadensbuff; das eigene Trankfenster ist ein
  anderer Fall (Abschnitt „Die zwei Fälle ohne fremdes Verhalten“).
- **Ein Planer über alle kommenden Fenster (O3):** dieselbe Abhängigkeit mit mehr Vorhersagen.
- **Full Metal Field als Ziel im Fenster:** Der Wirktext sagt „Delivers a critical direct hit … This action is not
  affected by Reassemble."

## Die zwei Fälle ohne fremdes Verhalten

- **Unter einem liegenden Fenster auch auf Drill (O5, gebaut A1458):** RSR sieht den Buff, es sagt ihn nicht voraus. Drill,
  Air Anchor, Chain Saw und Excavator haben dieselbe Potenz (660, Wirktexte 24.12.2026); eine Ladung ist auf jedem gleich viel
  wert, im Fenster mehr. *Gerechnet* (`reassemble_buff_model.py`): Über 24 Lagen des Fensters (Versatz 0 bis 115 s) und 22 Kampflängen
  (180 bis 600 s) liegt je Kampf im Mittel ein halbes Reassemble mehr im Fenster (0,56), in keiner der 528 Lagen eines
  weniger, und in keiner sinkt die Gesamtzahl. Je Ladung sind das 15 bis 39 Potenz je Buff, in einer vollen Gruppe rund 185.
  *Preis gegen mehrere Ziele:* Chain Saw und Excavator tragen den garantierten Treffer auf alle, mit 25 % weniger ab dem
  zweiten; schon das zweite Ziel brächte dort 364, mehr als jeder Buff (höchstens 185 in voller Gruppe). Deshalb gilt O5 nur, solange höchstens ein Gegner in
  Reichweite ist. *Gegenthese:* „Die Ladung fehlt dem nächsten Air Anchor.“ Sie fehlt ihm, und er ist gleich stark; fällt er
  noch in dasselbe Fenster, ist es gleich.
- **Eine Ladung für das eigene Trankfenster halten (verworfen A1458):** Mit O5 liegt über zehn Minuten schon ein
  Reassemble mehr im Trankfenster als ohne (drei statt zwei von elf, Tränke bei 0:00 und 6:00, Fenster 30 s); Halten bringt
  dort nichts dazu. Bei Tränken bei 2:00 und 8:00 bringt es eines, im kürzesten Abstand der Wiederverwendung (270 s, also
  0:00, 4:30 und 9:00; Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“) zwei. Jedes ist rund 10 % seines Werts von 485
  wert, also rund 50 Potenz; zwei sind 0,05 % des Schadens von zehn Minuten („Grenzen der Zahlen“). Stirbt das Ziel,
  während die Ladung gehalten wird, fehlen 485: Das Halten lohnt erst, wenn die Vorhersage in mehr als neun von zehn
  Fällen stimmt, und der Trank unter Wildfire hängt an Beutel, Option und Restkampf. The Balance (Leitfaden, keine
  Spielquelle) nennt das Halten als Möglichkeit für ein geplantes Fenster.

## Anforderungen und tragende Annahmen

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| R1 | Das Verhalten anderer Spieler ist nie ein tragender Grund (CLAUDE.md, „Maßstab: das Spielgeschehen“) | keine Reassemble-Ladung wird für einen vorhergesagten fremden Buff gehalten | „Entscheidung“ | „Begründung“, erster Punkt | Mitschnitt oder FFLogs-Report: keine Reassemble wartet, während ein geeignetes Werkzeug bereit ist und beide Ladungen liegen; kein Lauf, unbelegt |
| R2 | Optimaler Schaden gegen die Nachteile eines Zurückhaltens (sein Auftrag, 01.10.2026) | Gewinn und Preis jeder Option beziffert | „Größenordnung“, „Grenzen der Zahlen“ | `reassemble_buff_model.py` mit Selbsttest | Modell; im Spiel unbelegt |

**Tragende Annahmen**, je mit dem, was folgt, wenn sie nicht stimmt:
- *Spielerwerte* (Krit-Multiplikator 1,6, Krit-Rate 25 %, Direkttreffer-Rate 40 %): Die Prozentwerte hängen an ihnen,
  die Rangfolge der Buffs nicht (stabil über 1,5–1,7, 20–30 % und 30–50 %, Selbsttest). Die Entscheidung hängt an
  keiner Zahl.
- *Krit-Rate addiert sich unter garantiertem Krit zum Multiplikator* (Gemeinschaftsquellen): Stimmt es nicht, ändern
  sich die Werte der Krit-Buffs in der Tabelle; die Entscheidung bleibt.
- *Simulation ohne Überhitzung:* Sie begünstigt die Nullvariante. Im Spiel liegen mehr Reassembles zufällig außerhalb
  der Fenster; O5 brächte dann mehr, als die Tabelle zeigt.

**Falsifikation.** *Kein Defekt:* Das Halten (O1) brächte in voller Gruppe netto −0,15 bis +0,55 % je zehn
Minuten; sein einziger Grund ist fremdes Verhalten, die Nullvariante ist nach R1 kein Defekt. *Option falsch:*
O1 wäre richtig, wenn RSR ein fremdes Fenster sähe, statt es vorherzusagen; fremde Abklingzeiten sind nicht lesbar
(„Was RSR zur Laufzeit weiß“). O5 sieht das Fenster und ist gebaut. *Ausgeliefert, und nichts
ändert sich:* O5 greift nur, wenn unter dem Fenster Drill das nächste Werkzeug ist und eine Ladung liegt; ohne Buff-Jobs und
ohne Tinktur ändert sich nichts. Unter der Stufe von Chain Saw zählt Drill ohnehin immer.

## Grenzen der Zahlen

- Die Simulation (`simulate`, `timeline_report`: zehn Minuten, GCD 2,5 s, Werkzeuge sobald bereit, zwei Ladungen,
  Countdown-Einsatz) blendet Überhitzung und andere Verzögerungen der Werkzeuge aus. Das begünstigt die Nullvariante,
  weil die Werkzeuge im Spiel gegen das Raster wandern. Die Optionsnummern sind die des Modells (O0, O5, O1).
  Reassembles gesamt / im Fenster:

  | Lage der Buff-Fenster | Nullvariante O0 (Stand des Codes) | nur Drill im Fenster (O5) | halten (O1) |
  |---|---|---|---|
  | im Zwei-Minuten-Takt ab Pull | 11 / 4 | 11 / 4 | 10 / 5 |
  | 30 s versetzt | 11 / 4 | 11 / 4 | 10 / 9 |
  | 70 s versetzt | 11 / 2 | 11 / 3 | 11 / 8 |

- Der Gewinn des Haltens (O1) je zehn Minuten ist die Zahl der zusätzlichen Reassembles im Fenster mal dem Gewinn je
  verschobener Ladung. Volle Gruppe mit den sechs stärksten Buffs (185 je Ladung): im Gleichtakt einer mehr, rund 185;
  30 s versetzt fünf mehr, rund 920; 70 s versetzt sechs mehr, rund 1110. Leichte Gruppe mit einem Buff von 5 % (24)
  bis zu den zwei stärksten (78): 24 bis 78 im Gleichtakt, 120 bis 470 versetzt.
- Der Preis des Haltens: In den Zeilen „Gleichtakt“ und „30 s versetzt“ endet O1 mit zehn statt elf Reassembles – die
  gehaltene Ladung ist am Ende der zehn Minuten ungenutzt. Sie ist 485 wert. Netto bleiben in der vollen Gruppe im
  Gleichtakt rund −300, 30 s versetzt rund +440, 70 s versetzt +1110; in der leichten Gruppe ist das Halten außer bei
  70 s Versatz ein Verlust. Der Verlust fällt einmal je Kampf an, der Gewinn je zehn Minuten.
- In Prozent: Bezugsgröße sind 240 GCDs in zehn Minuten, jeder wie ein Werkzeug ohne Reassemble gerechnet (835), also
  rund 200.000. [Schätzung: Die Füll-GCDs sind schwächer als ein Werkzeug, Fähigkeiten und die Automaton Queen fehlen; die
  Größenordnung trägt, die zweite Stelle nicht.] Daraus: volle Gruppe −0,15 bis +0,55 %, leichte Gruppe bis +0,23 %.
- Ob die Reassembles im Spiel im Fenster lagen, zeigt ein FFLogs-Report.
