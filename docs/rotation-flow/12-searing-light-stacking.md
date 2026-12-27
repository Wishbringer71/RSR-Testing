# 12 · Searing Light bei einem und bei mehreren Beschwörern

**Leitfrage:** Wann zündet der Beschwörer Searing Light, allein und mit weiteren Beschwörern in der Gruppe?

*Zum Namen: Der Auftraggeber nennt die Aktion „Gleißender Schein". Die Zuordnung zu **Searing Light**
ist belegt und in `.github/scripts/audit/action_names_de.json` geführt; Quelle ist seine eigene
Angabe. Das Dokument benutzt den englischen Bezeichner, weil der Code ihn trägt.*



## Antwort

- **Ein Beschwörer:** Searing Light fällt im Einschiebeplatz **vor** der Burst-Beschwörung (Solar Bahamut,
  unterhalb seiner Stufe Demi-Bahamut), und die Beschwörung wartet dafür, wenn der Buff bereit ist oder in den
  Platz des Warte-GCDs zurückkehrt. So steht der Buff vor dem ersten Burstschaden, und sein Takt bleibt an
  Solar gebunden. Läuft Solar dem Buff davon (schnellerer GCD), geht er bei Abklingzeit, wenn andere Mitglieder
  in diesem Kampf Raidbuffs setzen, sonst in der nächsten Demi-Phase (A957, A974).
- **Mehrere Beschwörer:** Die Ladung bleibt bei Solar, bis ein anderer dort zuvorkommt. Stand im letzten
  eigenen Solar-Fenster ein fremder Searing Light oder läuft Solar dem Buff bei schnellerem GCD davon, ist jede große
  Beschwörung ein Zündfenster. Sind alle
  Burstphasen dauerhaft von anderen belegt, weicht die Ladung in den Titan-Block aus, in den Ifrit-Block,
  wenn der Spieler ohnehin am Ziel steht oder in dieser Runde noch eine Primal folgt. Die Beschwörung wartet auf keinen abkühlenden Buff, nur auf einen,
  der bis zum nächsten GCD bereit ist.
- **Immer:** Ein fremder Searing Light zählt als Buff-Fenster für die eigenen Aetherflow-Ausgaben. Über einen
  laufenden Buff gleich welcher Herkunft zündet RSR nicht, auch nicht in seinen letzten Sekunden. Ein fälliger
  Schimmerschild geht vor jeder Demi vor, und vor einer Wiederbelebung oder Heilung als nächstem GCD
  wartet der Buff.

## Seine Vorgabe: eine Regel, die sich der Lage anpasst

**Die Regel hat nicht fest zu sein, sondern sich optimal auf die bestehende Situation
auszurichten.** Sie darf dabei auf Annahmen aufbauen und diese Schritt für Schritt korrigieren,
sobald die Beobachtung ihnen widerspricht:

1. **Annahme: Ich bin der Erste.** Der Kampf beginnt mit Solar Bahamut, und Searing Light wird dort
   gezündet.
2. **Kommt mir ein anderer Beschwörer zuvor**, halte ich meine Ladung für diese Solar-Phase zurück —
   ein zweiter Buff auf einen laufenden ersten wäre doppelt gezündet und damit verschwendet. Das
   Zurückhalten gilt nur für diese Phase, nicht grundsätzlich.
3. **Nächster Versuch in der nächsten anstehenden Burstphase** (Bahamut oder Phoenix), wieder unter
   der Annahme, dass ich dort der Erste bin.
4. **Kommt mir auch dort jemand zuvor**, rückt der Versuch auf die darauffolgende Burstphase weiter —
   die übriggebliebene von Phoenix beziehungsweise Bahamut, erneut unter derselben Annahme.
5. **Dabei ist zu beachten**, dass der Beschwörer, der beim ersten Solar Bahamut gezündet hat, beim
   nächsten Solar Bahamut wieder dran sein kann. Auch hier gilt zunächst die Annahme, dass ich als
   Erster zünde.
6. **Trifft auch das nicht zu** und er kommt erneut zuvor, ist von der Wahrscheinlichkeit auszugehen,
   dass es bei den übrigen ebenso läuft — bei vier Beschwörern in der Gruppe also durchgehend. Dann
   gehört das eigene Searing Light in eine **Zwischenphase**, und zwar in die, in der der eigene
   Schaden am größten ist: Ifrit oder Titan.

**Die Bauform ist ein hybrides, dynamisches Modell:** eine Regel, die sich an die Lage anpasst und
bei Bedarf zwischen Strategien **wechselt**, statt einer festen Wahl zu folgen. Die Messung stützt
das — keine der geprüften Einzelregeln gewinnt überall: Bei auseinandergelaufenen Rotationen ist die
reine Solar-Regel bereits optimal, weil jeder Beschwörer seinen Buff in seiner stärksten Phase
setzt und die Streuung die Lücken von selbst schließt; bei synchronem Pull mit fremden Beschwörern
gewinnt die Buchführung; folgen alle derselben Regel, gewinnt das reine Lückenfüllen. Eine feste
Regel muss daher in mindestens einer dieser Lagen unterlegen sein.

**Die Buchführung ist genau dafür da.** Sie beantwortet die Frage, in welcher Lage man sich befindet:
Wer belegt welche Phase, und tut er es wiederholt? Erst aus der Wiederholung folgt, dass eine Phase
dauerhaft vergeben ist — ein einmaliges Zuvorkommen ist Zufall und darf keine Phase kosten.

**Gruppengrößen, auf die die Anpassung auszurichten ist:** In einer Vierergruppe sind regulär bis zu
zwei Beschwörer möglich, in einer Achtergruppe bis zu fünf. Eine Vierergruppe aus vier und eine
Achtergruppe aus acht Beschwörern sind nicht auszuschließen, haben bei der Optimierung aber
nachrangig zu gelten: **Vorrang haben die regulären Gruppen.**

**Ausgeschlossen ist damit** die Annahme, ab zwei Beschwörern fielen die Gelegenheiten ohnehin
zusammen. Spielstile und RSR-Einstellungen unterscheiden sich, und schon der Zeitpunkt des
Kampfeintritts streut die Zyklen. Der synchrone Fall ist ein Randfall, kein Regelfall — und eine
Regel, die nur ihn behandelt, behandelt den seltensten Fall.

**Seine Vorgabe zum Zeitpunkt (A115):** „Somit muss ja searing light aktiv sein, bevor der erste
burstschaden entsteht."

**Sein Hinweis auf Schild und Addle:** „schimmerschild kann man nicht im burst um einen gcd nach hinten verschieben,
muss vor demi bei bedarf gecasted werden. addle könnte verschoben werden, solange sicher ist, dass er rechtzeitig vor
castende des gegners draussen ist." Beides sind Tatsachen des Spiels, keine Festlegungen; sie tragen „Der Schimmerschild
geht vor“ und unter „Ausgeschlossen“ den Punkt zu Addle.

**Sein Prüfvorschlag zu mehreren Beschwörern:** „die prüfung der abklingzeit darf aber nicht dazu führen, dass alle
demis verzögert werden (siehe mehrere Beschwörer in gruppe), da erfolgt ein ausweichen auf den nächsten demi bzw. im
negativfall auf den stärksten primal." Er gilt („Die Beschwörung wartet nur, wo sie den Burst nicht verschiebt“).

## Anforderungen und tragende Annahmen

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| S1 | Searing Light ist aktiv, bevor der erste Burstschaden entsteht (seine Vorgabe, A115) | Beim einzigen Beschwörer mit 2,50 s GCD steht der Buff vor dem ersten Umbral Impulse jeder Solar-Phase | „Ein Beschwörer: Zündung vor der Burst-Beschwörung“, Punkte 1 und 2 | Wirktext von Summon Solar Bahamut ohne Potenz („Der erste Burstschaden kommt nach der Beschwörung“) | ACT-Mitschnitt: Searing Light an (Zeile 26) vor dem ersten Umbral Impulse (Zeile 21) der Phase |
| S2 | Die Regel passt sich der Lage an; Zurückhalten nur für die Phase, in der ein anderer zuvorkam (seine Vorgabe, Punkte 1 bis 5) | Die Ladung bleibt bei Solar, bis ein anderer im eigenen Solar-Fenster zündet oder Solar ihr bei schnellerem GCD davonläuft; danach öffnet jede große Beschwörung | „Mehrere Beschwörer: das Zündfenster“ | A70, Modell V8 | `searing_light_coverage.py`, Abschnitt „V8"; ACT: Zündzeitpunkte beider Beschwörer |
| S3 | Ausweichen in eine Zwischenphase erst, wenn ein anderer wiederholt zuvorkommt (seine Vorgabe, Punkt 6) | Außerhalb einer Burstphase nur bei dauerhaft belegten Phasenarten, in den Titan-Block, in den Ifrit-Block am Ziel oder solange noch eine Primal folgt, nur auf einen abgelaufenen Buff | „Das Phasenbuch“, „Welcher Block beim Ausweichen“ | Modell: Gegenspieler in jeder Phasenart; nur der Titan-Block, weil das Modell keinen Standort kennt („Grenzen“) | `searing_light_coverage.py`, Spalte „plugin" (Modus `plugin_narrow`) |
| S4 | Die Prüfung der Abklingzeit verzögert nicht alle Demis (sein Prüfvorschlag) | Die Beschwörung wartet nur auf einen Buff, der bis zum nächsten GCD bereit ist, nie auf einen laufenden fremden | „Die Beschwörung wartet nur, wo sie den Burst nicht verschiebt“ | Rechnung: ein verschobenes Fenster kostet 1450 Potenz | ACT: Abstand der großen Beschwörungen gegen ihre Abklingzeit |
| S5 | Schimmerschild vor der Demi, wenn er nötig ist (sein Hinweis) | Ein fälliger und wirkbarer Schild nimmt den Platz vor jeder Demi vor Searing Light | „Der Schimmerschild geht vor“ | Wirktext „Can only be executed while Carbuncle is summoned", A129 | ACT: Radiant Aegis (Zeile 21) vor der Beschwörung bei angekündigtem Raidwide |
| S6 | Sicherheit der Gruppe vor Schaden (Spielweise) | Vor einer Wiederbelebung oder Heilung als nächstem GCD wartet der Buff; Swiftcast bleibt für Wiederbelebungen | „Ein Beschwörer: Zündung vor der Burst-Beschwörung“, Punkt 3; „Was in die Restzeit von Searing Light noch hineingeht“ | A206 | ACT: Resurrection oder Physick vor der Beschwörung, Searing Light danach |
| S7 | Ohne Gruppen-Buffs gehört der Buff in eine Burstphase (seine Meldung vom 26.11.2026) | Ohne beobachteten Raidbuff eines anderen zündet der einzige Beschwörer nur in einer großen Beschwörung oder im Platz davor | „Ein Beschwörer: Zündung vor der Burst-Beschwörung“, Absatz „Läuft Solar dem Buff davon“ | A974 | ACT: Abstand des Buffs zur nächsten großen Beschwörung in Inhalten ohne fremden Raidbuff |
| S9 | „jede einzelne überschnittene sekunde ist eine zuviel“ (seine Vorgabe, 25.12.2026) | RSR zündet erst, wenn der Buff eines anderen auf null steht, und nicht, solange einer unterwegs ist | „Der Schutz gegen Überschreiben“; Konzept 03, „Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist“ | Modell mit Vorlauf 0 gegen zwei GCDs | `DefenseTrace.log`, „own group buff: …“; ACT: zweiter Einsatz nie vor dem Ende des ersten |
| S8 | Vorrang haben die regulären Gruppen (seine Vorgabe) | Entschieden wird an eins bis fünf Beschwörern | „Der maßgebliche Bereich ist eins bis fünf“ | Modell | `searing_light_coverage.py`; `--all` für sechs bis acht |

Die Zündung bei Abklingzeit, wo andere Mitglieder Raidbuffs setzen, ist meine Ableitung aus The Balance („on cooldown")
unter S2: Die Lage bestimmt die Wahl, und mit Gruppen-Buffs ist ihr Zwei-Minuten-Raster die Lage.

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *Ein zweiter Searing Light ersetzt den ersten, statt zu stapeln* (seine Angabe, am Spiel gemessen: viermal endete der
  erste Buff in dem Augenblick, in dem der zweite eines anderen Beschwörers kam, Mitschnitt vom 25.12.2026; eine
  schriftliche Quelle ist nicht gefunden). Stapelte er, verschenkte die Sperre gegen das Überschreiben Ladungen, die in einen laufenden Buff gehen
  könnten. Ginge er verloren, ohne zu erneuern, ändert sich nichts, weil RSR nie in einen laufenden Buff zündet. *Vorhersage:* In einem
  ACT-Mitschnitt mit zwei Beschwörern zeigt eine Zeile 26 für Searing Light auf einem Spieler, dessen erster Buff noch
  läuft, die Dauer 20 s und keine zweite gleichzeitige Instanz; zwei gleichzeitige Instanzen widerlegen die Annahme.
- *Jobanzeige oder Beschwörungstaste nennen im Platz vor der Beschwörung schon die nächste Demi* (keine Quelle sagt es).
  Stimmt es nicht, gibt die Regel diese Quelle auf und fällt auf die Reihenfolge zurück
  („Ein Beschwörer: Zündung vor der Burst-Beschwörung“, Punkt 1); ein falsches „ja“ kostet eine Minute Buff vor einer
  schwächeren Demi. Lauf: die Regel selbst, die jede genannte Demi gegen die gekommene hält.
- *Ein Buff in einer Demi-Phase bringt je Sekunde mehr als einer außerhalb* [Schätzung: nicht gemessen; die Demi-Phase
  trägt Beschwörung, Enkindle und Astral Flow, außerhalb nur Füller und Searing Flash]. Stimmt es nicht, kostet das
  Warten auf die nächste Demi ohne Gruppen-Buffs Buffzeit ohne Gegenwert. Lauf: Schaden unter dem Buff je Phase im
  ACT-Mitschnitt (Zeilen 21 und 22 mit Searing Light auf dem Spieler).
- *Der Anteil des Schadens im Burst-Fenster liegt zwischen 30 und 45 %* (Annahme, als Parameter geführt). Liegt er
  außerhalb, verschieben sich die Zahlen in „Abdeckung ist nicht Schaden — die Gegenprobe“, nicht die Rangfolge: Die
  Regel mit der meisten Buffzeit bleibt in jeder geprüften Annahme innerhalb eines Prozentpunkts am Optimum. Lauf: aus
  diesem Repository nicht zu klären.

**Falsifikation je Regelgruppe**, wo sie nicht schon beim Abschnitt steht (ohne Gruppen-Buffs: Absatz
„Läuft Solar dem Buff davon“; die übrigen Fassungen unter „Ausgeschlossen“):
- *Zündung vor der Burst-Beschwörung und Warten.* Nullvariante: Zündung in der Phase ohne Warten – der Buff fällt hinter
  den ersten Umbral Impulse und bleibt dort in jeder Solar-Phase
  („Warum die Beschwörung wartet: sonst bleibt ein Rückstand für immer“). Kein Defekt? Widerlegt durch seine Meldung
  „cooldown von searing light ist später nicht fertig, wenn burst phase läuft." Option falsch? Das Warten innerhalb der
  Demi kostet mehr, als es bringt („Auch das Warten innerhalb der Demi ist teurer als sein Ertrag“). Ausgeliefert, und
  nichts ändert sich? Wo der Platz vor der Beschwörung frei ist, fiel der Buff schon dort; die Regel wirkt nur, wo
  Schild, Addle oder Ruby Rite ihn nehmen.
- *Das Zündfenster mehrerer Beschwörer.* Kein Defekt? Widerlegt im Modell: Gegen Gegenspieler auf Solar bringt nur Solar
  im synchronen Pull 24,7 % gegen 43,2 % mit V8 (drei Beschwörer). Option falsch? Die weite Fassung verliert bis zu 4,1
  Punkte, wo die eigene Ladung mitten im Zyklus frei wird („Gemessen: was im Kampf ankommt“). Ausgeliefert, und nichts
  ändert sich? Bei auseinandergelaufenen Rotationen liegen alle Fassungen gleichauf; sie wirkt im synchronen Fall.
- *Das Phasenbuch.* Nullvariante: kein Ausweichen (V2) – gegen Gegenspieler in jeder Phasenart 44,6 % gegen 51,2 % (drei
  Beschwörer, synchron). Option falsch? Ausweichen ohne Buch (V7) gibt die eigene Burstphase ohne Kollision auf
  („Ausgeschlossen“). Ausgeliefert, und nichts ändert sich? Es greift erst ab drei Beschwörern, deren andere jede Phase
  belegen, und frühestens nach drei Minuten; in den übrigen Gruppen gewollt nie.
- *Der Schimmerschild.* Nullvariante: Searing Light nimmt den einzigen Platz vor der Demi, und der Schild bleibt die
  ganze Phase aus („Warum so“). Kein Defekt? Der Wirktext schließt den Schild unter der Demi aus. Option falsch? Den
  Schild hinter die Demi zu legen geht nicht. Ausgeliefert, und nichts ändert sich? Ohne Modul von BossModReborn wirkt
  er nur auf einen laufenden Cast; das ist die Grenze des reaktiven Wegs.

## Die Regel


### Ein Beschwörer: Zündung vor der Burst-Beschwörung

1. **Zündung.** Im Einschiebeplatz **vor** der Burst-Beschwörung — Solar Bahamut, unterhalb seiner
   Stufe Demi-Bahamut —, sobald deren Abklingzeit bis zum nächsten GCD abläuft (`burstAboutToStart`:
   Burst an, Beschwörung bis zum nächsten GCD bereit, und sie ist die Burst-Demi laut
   `NextBigSummonIsBurst`); sonst in der Phase (`burstInSolar`).

   Welche Demi als nächste kommt, nennt das Spiel zweimal: in der Jobanzeige („The type of Demi is also
   indicated and changes upon summon", The Balance) und auf der Beschwörungstaste. Ob einer der beiden
   Namen im Einschiebeplatz vor der Beschwörung schon gilt, während ihre Abklingzeit noch läuft, sagt
   keine Quelle. Die Regel steuert deshalb selbst nach (A317): Sie hält fest, was Anzeige und Taste
   nannten, als die Beschwörung zum ersten Mal bis zum nächsten GCD bereit war, und vergleicht es beim
   Betreten der Demi mit der, die kam. Eine Quelle, die dort einmal eine andere Demi nannte, fragt sie in
   dieser Sitzung nicht mehr – zuerst die Anzeige, dann die Taste, zuletzt die Reihenfolge (die
   Burst-Demi folgt auf jede andere, und ein Kampf beginnt mit ihr). Die Reihenfolge allein sieht nicht,
   wenn das Spiel sie zurücksetzt, und keine Demi, die beschworen wurde, während die Rotation nicht lief.
   Ein falsches „ja" ist der teure Fehler: Der Buff ginge vor eine schwächere Demi und kühlte noch ab,
   wenn eine Minute später die Burst-Demi kommt; ein falsches „nein" lässt ihn nur einen GCD später in der
   Phase selbst folgen.
2. **Die Beschwörung wartet** (`searingSettled`), wenn der Buff bereit ist oder so früh zurückkehrt, dass
   er noch in den Einschiebeplatz des GCDs passt, den das Warten kostet. Sie wartet nicht bei laufendem
   Buff gleich welcher Herkunft, bei ausgeschaltetem Burst oder Searing Light, vor einer Beschwörung, die
   nicht die Burst-Demi ist, und unterhalb der Stufe von Searing Light.
3. **Nicht vor einer Wiederbelebung oder Heilung als nächstem GCD** (`higherGcdFirst`: Resurrection,
   Physick; A206). Beide stehen im Dispatch vor der Beschwörung, und eine hart gewirkte Wiederbelebung
   dauert acht Sekunden: Ein jetzt gezündeter Buff liefe, während die Beschwörung wartet, und die letzten
   GCDs der Solar-Phase fielen aus seinen 20 s. Die Wiederbelebung behält ihren Vorrang (seine
   Sicherheitsregel), und der Buff bleibt bei Solar. Die Regel fragt, was der nächste GCD **nicht** ist,
   und gerät darum nicht in das Henne-Ei-Problem der Ankündigung (Konzept 11, „Der Abbruch eines laufenden Zaubers trifft keine Wiederbelebung“).

4. **Nur vor einer Beschwörung, die wirklich folgt** (A1584). Drei Lagen, in denen die Abklingzeit bereit ist und die Beschwörung trotzdem nicht kommt:
   - *Karfunkel ist fort.* Jede große Beschwörung verlangt es („Can only be executed while Carbuncle is summoned“), und eine Primal schickt es weg („Current pet will leave the battlefield while Topaz Titan is present, and return once gone“). Es steht
     5,6 bis 8,0 s nach der Primal wieder da, im Median 5,9 s (259 Beschwörungen in den Mitschnitten vom 02. bis 25.12.2026). Der Platz vor der Beschwörung öffnet deshalb nur, solange Karfunkel steht und das Spiel die Beschwörung nicht ablehnt (`CarbuncleStands`).
   - *Der Kampf hat noch nicht begonnen.* RSR beschwört eine Demi erst im Kampf. Eine Primal ging davor als erster Schlag hinaus und hielt die bereite Demi 6 bis 8 s auf (viermal in diesen Mitschnitten). Steht Karfunkel und ist die Demi zum nächsten GCD bereit, eröffnet der Füller – Ruin IV mit Rand
     des Ruins, sonst Ruin III oder Tri-disaster –, und die Demi folgt (`DemiWaitsForCombat`). In Bewegung, wo kein Füller geht, schlägt weiter die Primal zuerst zu; Searing Light wartet dann auf Karfunkel.
   - *Die Gegner fallen vorher.* Searing Light trägt wie die übrigen Gruppen-Schadensbuffs eine Restzeit-Schwelle von 10 s (Konzept 03, „Das Ende der Gruppe“) und bleibt für das nächste Rudel. Die Beschwörung wartet nicht auf den zurückgehaltenen Buff: Ihre Abklingzeit ist halb so lang, und ihre stärksten Treffer
     fallen in den ersten GCDs.

   *Gemessen* (Mitschnitt vom 25.12.2026, vier von 21 eigenen Einsätzen lagen 4,1 bis 7,5 s vor der Beschwörung): zweimal eine Primal am Kampfbeginn (7,5 und 6,4 s), einmal ein Gegner mit 1 % LP, der vor der Beschwörung fiel (6,9 s), einmal die Abfrage der Abklingzeit (4,1 s, „Bereit bis zum nächsten GCD“ unten).
   *Bilanz:* 20 s Buff decken eine Phase von 15 s ganz, wenn er höchstens 5 s vor ihr beginnt; bei 6,4 bis 7,5 s fehlen die letzten 1,4 bis 2,5 s, und auf einem fallenden Rudel fast alles. Die Demi am Kampfbeginn kommt rund 5 s früher und mit ihr jede weitere; der Preis ist
   der stärkere erste Treffer der Primal (800 gegen 400 Potenz), deren Phase nach der Demi wiederkommt. *Gegenthese (die übrige Primal verfällt mit der Demi):* Trifft zu, weil die Demi alle drei neu gibt; ein Kampf reiht aber dieselben Phasen nur in anderer Folge, und der Füller am Anfang kostet einen GCD.
   *Gegenthese (wartet der Buff auf Karfunkel, kann er den Platz verpassen):* Dann kommt die Demi einen GCD später – nur nach einer Primal in Bewegung. *Nicht geändert:* eine Primal im Kampf kurz vor der bereiten Demi (acht Fälle in diesen Mitschnitten); sie bringt 800 Potenz und ihre Riten gegen eine um wenige Sekunden spätere Demi.

**Im Kampf:** Searing Light steht vor dem ersten Umbral Impulse jeder Solar-Phase. Kann es vor der
Beschwörung nicht fallen — etwa weil davor Ruby Rite gewirkt wird —, kommt Solar einen GCD später, und
Searing Light geht in den Platz dieses GCDs. Solar und der Buff verschieben sich dabei gemeinsam; der
Burst bleibt geschlossen, weil der einzige Beschwörer ihn selbst setzt.

**Gelesen wird die Bereitschaft der Beschwörung, nicht der nächste GCD.** Andernfalls entstünde dasselbe
Henne-Ei-Problem wie bei der Wiederbelebung (Konzept 11, „Der Abbruch eines laufenden Zaubers trifft keine Wiederbelebung“): Der Buff wartete darauf, angekündigt zu
werden, und die Ankündigung auf den Buff.

**„Bereit bis zum nächsten GCD", nicht „bereit".** Fragte die Regel nach abgelaufener Abklingzeit, wäre der Platz davor
schon vorbei, wo die Abklingzeit auf einem GCD-Wechsel endet, und ebenso, wo sie mitten in einem GCD endet (A126).
Auf dem GCD-Raster endet sie nicht sicher: Zwischen zwei Beschwörungen laufen GCDs mit anderer Wiederholzeit
(Emerald Rite 1,5 s, Ruby Rite 3,0 s, Slipstream 3,5 s), die den Takt gegen die Abklingzeit verschieben.
Gefragt wird in Sekunden ab jetzt (`ActionCooldownInfo.ReadyWithin`). `WillHaveOneCharge` zählt ab dem nächsten GCD; mit dem Rest des laufenden GCDs als Spanne zählte es ihn doppelt und öffnete den Platz bis zu einen GCD zu früh (A1584).

**Läuft Solar dem Buff davon.** Ist die Burst-Beschwörung nicht bis zum nächsten GCD bereit und der Buff frei (Solar, Bahamut und Phoenix teilen eine Abklingzeit, Gruppe 10 des Aktionsblatts; bereit ist also vor jeder großen Beschwörung eine, und gemeint ist nur die, die den Burst eröffnet, `NextBigSummonIsBurst`), zündet
der einzige Beschwörer mit Burst so: Hat in diesem Kampf ein anderes Mitglied einen Raidbuff gesetzt
(`GroupBurstWatch.AnySeen`, Konzept 03, „K3 – Fenster der Gruppe am Spiel messen“), bei Abklingzeit
(`SearingLightOnCooldownAlone`); sonst nur in einer großen Beschwörung (Solar, Bahamut, Phoenix) oder im Platz
unmittelbar davor (`SearingLightInAnyDemi`), mit Solar als erster Wahl. Die Burst-Beschwörung wartet in beiden
Fällen höchstens einen GCD auf ihn (`searingSettled`). In einer Gruppe mit Buffs folgt er seiner eigenen Abklingzeit,
nicht einer vorhergesagten Uhr der Gruppe. (A957, A974) Mit einem zweiten Beschwörer gilt die zweite Hälfte, solange Solar
öfter wiederkommt als der Buff – zweimal die Wiederholzeit der Demi ist kürzer als die von Searing Light, also bei jedem
GCD unter 2,50 s (`SolarOutrunsSearingLight`): Die lose Ladung zündet in der nächsten großen Beschwörung oder im Platz
davor, auch wenn niemand bei Solar zuvorkam. Bei Abklingzeit zündet sie dort nicht, weil sie außerhalb einer Burstphase
erst ausweicht, wenn alle belegt sind (S3). Bei 2,50 s GCD bleibt sie bei Solar, bis ein anderer dort zuvorkommt
(„Mehrere Beschwörer: das Zündfenster“) (A1330).
*Grund:* Die Abklingzeit der Demi-Beschwörungen verkürzt sich mit dem Zaubertempo, die von Searing Light nicht (The
Balance, Summoner Basic Guide, Patch 7.55, gelesen 21.11.2026:
„the summon demi-primal abilities also scale with spell speed“;
„With higher spell speed, subsequent Summon Solar Bahamuts will become available before Searing Light“). Bei 2,50 s GCD
fallen Buff und Solar zusammen; darunter beginnt jede Solar-Phase früher gegenüber dem Buff, und ohne die Regel wartete
er je dritten Zyklus rund 95 s seiner 120 s auf die nächste Solar. Wo andere Mitglieder Zwei-Minuten-Buffs setzen,
verlangt The Balance die Abklingzeit:
„Searing Light should be used on cooldown to align with all other two minute party buffs“;
„Aligning with other party buffs should be prioritized over aligning with your own burst phases“. Ohne sie gibt es kein
Raster, auf das der Buff fallen könnte, und bei Abklingzeit fiele er neben jede Burstphase; die Bindung an eine
Burstphase folgt aus seiner Meldung vom 26.11.2026 („beschwörer abweichung searing light von burstphase"). Dass Bahamut
und Phoenix dabei als Burstphasen gelten, übertrage ich aus Punkt 3 seiner Vorgabe, der den Fall eines zuvorkommenden
Beschwörers regelt („nächste anstehende Burstphase (Bahamut oder Phoenix)"). The Balance verzögert eine Demi gar nicht,
auch nicht, um Lücken zu füllen („do not delay your demi-primals by inserting additional Ruin III casts“); der eine GCD
ist eine eigene Abwägung: Er stellt den Buff vor den ersten Burstschaden (S1) und kostet keine Demi-Nutzung, solange der
Kampf nicht in diesem GCD endet.
*Gemessen:* Bei seinem GCD von 2,35 s kam eine Demi alle 57 s, Solar Bahamut alle 114 s, Searing Light alle 120 s
(Upload 20.11.2026): 18:48:58 Solar, Buff 6 s später; 18:50:53 Solar, Buff 11 s später; im nächsten Zyklus wäre er erst
nach dem Ende der 15-s-Phase frei geworden (Solar um 18:52:47, Buff um 18:53:04, gerechnet; der Kampf endete 18:54:07).
Ohne die Bindung an eine Burstphase (seine Mitschnitte vom 20. bis 25.11.2026, 63 eigene Searing Lights) fiel er in
Pilgers Pfad (ohne Raidbuff eines anderen) fünfmal 17 bis 32 s **vor** Solar Bahamut – bei 20 s Buff und 15 s Phase
deckt er die Phase dann zu höchstens 3 s oder gar nicht –; in Mistwake (Gruppe mit Barde) 3 bis 14 s nach Solar, danach
17 bis 25 s vor Phoenix und Bahamut, also höchstens in deren ersten 3 s, und 10 bis 13 s hinter den Buffs des Barden; in
Edens Tor bei Battle Litany des Dragoons (+1 bis +2 s), während Bahamut 8 bis 15 s davor lag – dort trug
„bei Abklingzeit“.
*Im Kampf:* Pilgers Pfad, 23.11.2026 20:40:46: Der Buff ging 27,6 s vor Solar und lief 7,6 s vor ihrem Beginn aus; mit
der Regel wartet er bis in den Platz vor Solar. In Mistwake gilt „bei Abklingzeit“, weil der Barde Raidbuffs setzte. Zündet
ein zweiter Beschwörer nicht im eigenen Solar-Fenster, blieben Bahamut und Phoenix ohne diese Regel zu, und der Buff
wartete je dritten Zyklus rund 95 s auf Solar.
*Gerechnet für zwei Beschwörer* (Notizrechnung am 23.12.2026: Demi-Takte von 54 bis 59,5 s, je 500 Kämpfe von 3 bis
12 min, der andere zündet nie, bei Solar, bei Abklingzeit oder in jeder Demi, zufällig versetzt; 32 Lagen): Die offene
Regel hebt die Zeit unter Searing Light in jeder Lage, um 0,3 bis 2,3 Punkte (Standardfehler bis 0,11). Der eigene
Schaden unter dem Buff ändert sich um −0,24 bis +1,6 Punkte; der Verlust entsteht bei Takten ab 58 s, wo die Ladung nach
einer Störung länger in den schwächeren Phasen bleibt. Weil der Buff die ganze Gruppe verstärkt, überwiegt die Zeit
schon in der Vierergruppe in jeder Lage (+0,2 bis +2,1 Punkte, wenn die anderen drei gleichmäßig Schaden machen). Bei
genau 60 s Takt gilt sie nicht: Dort kehrte die lose Ladung nie von selbst zu Solar zurück („Gemessen: was im Kampf
ankommt“); bei kürzerem Takt wandert Solar auf sie zu. *Preis:* Zündet der andere in dieselbe Lücke, hält die Sperre
gegen das Überschreiben die eigene Ladung zurück, bis sein Buff ausläuft; das ist in der Rechnung enthalten.
*Gegenthese 1 (ein Buff vor Bahamut oder Phoenix ist schwächer als in Solar):* Trifft für die Phase zu; das Warten auf
Solar kostet aber bis zu 95 s Buff, das Warten auf die nächste Demi höchstens den Abstand bis zu ihr (rund 57 s bei
2,35 s GCD). Die Annahme, Buff und Solar fielen beim einzigen Beschwörer ohnehin zusammen, ist für GCDs unter 2,50 s
widerlegt. *Gegenthese 2 (Gruppe ohne beobachteten Buff):* Am Pull kennt die Uhr noch keinen Gruppen-Buff. Dort geht der
Buff ohnehin mit Solar; danach zählen die beobachteten. Ein Mitglied, das seinen Buff in einem Rudel nicht setzt, zählt
in diesem Rudel nicht – der Buff folgt dann der eigenen Burstphase. *Gegenthese 3 (ausgeliefert, und nichts ändert
sich):* Läge der Buff schon in einer Demi-Phase, änderte sich nichts; gemessen lag er in Pilgers Pfad außerhalb;
Mistwake belegt es nicht, weil dort „bei Abklingzeit“ galt. *Gegenthese 4 (auf die vorhergesagte Gruppe warten):*
gemessen verworfen; ihre Bursts kamen in seinen Inhalten zu selten zur vorhergesagten Zeit (Konzept 03,
„K3 – Fenster der Gruppe am Spiel messen“, A977).

**Keine Sonde:** Die Entscheidung fällt im Code, aus der Bereitschaft der Beschwörung und des Buffs, die
beide hier und jetzt lesbar sind. Eine Messung, deren Auswertung über das Modell liefe, kostete je Wert
einen Kampf, eine Ablesung, einen Bericht und eine Runde (seine Vorgabe).

### Der Schimmerschild geht vor

**Schimmerschild (Radiant Aegis) geht vor jeder Demi, wenn er fällig ist** (`RadiantAegisDueBeforeDemi`). Der Wirktext
begründet es: „Can only be executed while Carbuncle is summoned" — die Demi ersetzt Carbuncle für 15 Sekunden (sein
Hinweis, A129). Während der Demi ist der Schild deshalb nicht wirkbar (`ModifyRadiantAegisPvE`: Begleiter und kein
laufender Demi-Zeitgeber, A277); genügte ein beliebiger Begleiter, wählte die Flächenabwehr den Schild die ganze Demi
über, das Spiel wiese ihn ab, und Addle dahinter käme nicht. Fällig heißt, was die Rotation ohnehin fragt: ein von
BossModReborn angekündigter Raidwide innerhalb der Wirkdauer des Schilds (aus seinem Wirktext,
`DefensiveValues.DurationOf`) oder die stehende Verteidigungsflagge ohne eigenen Schild, wenn der Treffer den Beschwörer
selbst erreicht (Konzept 13, „Wen ein gelisteter Flächencast erreicht“, Punkt „Selbstschutz fragt nach dem Spieler“: die
Flagge fragt nach der Gruppe, der Schild schützt nur ihn). Wirkbar heißt Stufe, Option, Carbuncle und eine Ladung. Der
Schild nimmt den Platz vor der Beschwörung **vor** Searing Light, und jede Beschwörung wartet, solange er fällig und
wirkbar ist — auch eine, die nicht die Burst-Demi ist, und bei ausgeschaltetem Burst. Ohne BossModReborn-Modul bleibt
nur die Flagge, also ein Cast, der schon läuft; das ist die Grenze des reaktiven Wegs. Nach der Beschwörung bleibt der
Schild für RSR der eigene, obwohl das Karfunkel, das ihn gelegt hat, ersetzt ist (Konzept 03, „„Vom Spieler" heißt auch:
von einem Objekt, das ihm gehörte“, A514). Gälte er als fremd, zündete die nächste Abwehr die zweite Ladung auf den
stehenden Schild.

**Warum so:** Der angekündigte Schild steht in `GeneralAbility`, das die Kette erst **nach** dem
Angriffszweig fragt. Ohne den Vorrang nähme Searing Light den einzigen Platz vor der Demi, und der Schild
bliebe die ganze Phase aus.

### Mehrere Beschwörer: das Zündfenster

**Das Zündfenster** (`SMN_Reborn.AttackAbility`):

`burstInSolar || burstAboutToStart || SearingLightOnCooldownAlone(burstSummonReady) || SearingLightInAnyDemi(burstSummonReady, inBigInvocation || demiAboutToStart) || (AnotherSummonerInParty && ((inBigInvocation && BurstPhaseHeldByAnother) || (AllSearingPhasesHeld && (TitanActive || (IfritActive && (am Ziel stehend || AnyPrimalReady))) && !HasAnySearingLight)))`

Die beiden mittleren Glieder (`SMN_Reborn.Aetherflow.cs`) gelten mit Burst: das erste nur dem einzigen Beschwörer, das
zweite auch mit einem zweiten, solange Solar öfter wiederkommt als der Buff. Wann welches greift, steht unter „Ein
Beschwörer: Zündung vor der Burst-Beschwörung“, Absatz „Läuft Solar dem Buff davon“.

`burstAboutToStart` öffnet den Platz vor der Burst-Beschwörung und, unter `AnotherSummonerInParty &&
BurstPhaseHeldByAnother`, auch den vor Bahamut und Phoenix.

- **Gruppenprüfung als Schalter** (`AnotherSummonerInParty`): ein lebender Beschwörer in der Gruppe, der
  die Stufe von Searing Light hat (`SearingLightPvE.Level`, aus den Aktionsdaten). Tote zählen nicht, denn
  sie zünden nichts; ein Beschwörer unter der Stufe hat keinen Buff zu geben, und ihn mitzuzählen hielte
  diesen hier für einen Buff zurück, der nicht kommen kann — aus demselben Grund zählt `AnyLivingRaiser` nur
  Mitglieder mit der Stufe ihrer Wiederbelebung (Konzept 11, „Die Bezugsmenge: wer gilt als lebender Rezzer“). Die Allianz wird nicht gefragt: Searing Light erreicht „nearby party members",
  ein Beschwörer in einer anderen Allianzgruppe verstärkt diesen Spieler nie.
- **Bahamut und Phoenix öffnen bei 2,50 s GCD erst, wenn ein anderer bei Solar zuvorgekommen ist**
  (`SummonerRotation.BurstPhaseHeldByAnother`, Punkte 2 bis 4 seiner Vorgabe): Stand im letzten eigenen
  Solar-Fenster zu irgendeinem Zeitpunkt ein fremder Searing Light, oder steht er im laufenden, öffnet
  jede große Beschwörung das Fenster. Sonst bleibt die Ladung bei Solar wie beim einzelnen Beschwörer.
  Unterhalb der Stufe von Solar Bahamut ist Demi-Bahamut das beobachtete Fenster.
- **Beobachtet wird das ganze Fenster, nicht sein Betreten.** Das Phasenbuch urteilt beim Betreten; ein fremder Buff,
  der einen Augenblick später fällt, bliebe dort ungesehen, und im synchronen Pull bliebe die Ladung bei Solar, das der
  andere schon hält. Ein früherer Lauf des Modells bezifferte das mit bis zu zehn Punkten; die Ausgabe vom 18.12.2026
  weist diese Fassung nicht aus, die Zahl ist am heutigen Stand unbelegt.
- **Ausweichen** (Punkt 6 seiner Vorgabe): außerhalb einer Burstphase nur, wenn **alle** Phasenarten
  dauerhaft belegt sind (`AllSearingPhasesHeld`), dann in den Titan-Block, in den Ifrit-Block am Ziel
  stehend oder solange in dieser Runde noch eine Primal folgt (`AnyPrimalReady`), und nur auf einen vollständig
  abgelaufenen Buff.

**Im Kampf (2,50 s GCD):** Zündet der andere Beschwörer nicht im eigenen Solar-Fenster — er spielt von Hand ohne Searing
Light, hat es abgeschaltet oder liegt mit seinem Takt daneben —, und wird die eigene Ladung erst nach
diesem Fenster frei, hält RSR sie bis zur nächsten Solar-Phase: einmalig, höchstens 60 s länger, als sie
bis Bahamut oder Phoenix gewartet hätte. Ohne diese Bedingung zündete es dort und bliebe für den Rest des
Kampfes im Takt der schwächeren Phasen: 842 und 825 Potenz je GCD gegen 1083 bei Solar. Hält der andere
Solar, ändert sich nichts: Sein Buff steht im eigenen Solar-Fenster, und Bahamut und Phoenix sind offen.

**Was die Gruppenprüfung nicht leisten kann:** Sie sieht nicht, ob der andere Beschwörer RSR benutzt, ob
seine Rotation dieselbe ist oder ob er von Hand spielt. Sie beantwortet nur „kann überhaupt ein zweiter
Searing Light kommen". Ob er tatsächlich kommt, beantwortet die Beobachtung des Solar-Fensters; erst beide
zusammen öffnen die schwächeren Phasen.

**Welcher Block beim Ausweichen.** Ifrit ist auf dem Papier der stärkste (632 Potenz je GCD gegen Titans 560), aber die
Zahl enthält Crimson Cyclone, einen Gapcloser in den Nahkampf, für den RSR ihn nicht aus einer sicheren Position holt.
Ohne Anlauf bleiben von Ifrit zwei Ruby Rite (1240 Potenz in 6 s), und der Rest der 20 s gehört dem, was danach kommt.
Deshalb entscheidet, ob in dieser Runde noch eine Primal folgt. Potenz, die unter einem Buff hinter der Beschwörung des
Blocks landet, ohne Anlauf, je eingestellter Reihenfolge (`smn_phase_potency.py`, Frage 5):

| Reihenfolge | Titan-Block | Ifrit-Block |
|---|---|---|
| Titan, Garuda, Ifrit (Voreinstellung) | **3880** | 3360 |
| Titan, Ifrit, Garuda | 3420 | **4200** |
| Garuda, Titan, Ifrit | **3420** | 3360 |
| Ifrit, Garuda, Titan | 3320 | **4480** |

Folgt noch eine Primal, trägt der Ifrit-Block in jeder Reihenfolge mehr als der Titan-Block; ist Ifrit die letzte, folgen
bis zur Demi nur Füller, und Titan trägt mehr. Das ist seine Vorgabe, Punkt 6: die Zwischenphase, in der der eigene
Schaden am größten ist, Ifrit oder Titan.
- *Nullvariante* (Ifrit nur am Ziel stehend): In zwei der vier Reihenfolgen wartet die Ladung auf den schwächeren Block,
  780 bis 1160 Potenz unter dem Buff weniger, also 39 bis 58 Potenz je Zündung, und die Gruppe bekommt den Buff bis zu
  zwei Blöcke später.
- *Ifrit immer öffnen:* In der Voreinstellung 520 Potenz weniger unter dem Buff bei jeder weiteren Zündung, weil die
  Ladung nach 120 s in denselben Block zurückkehrt; dafür fiele die erste bis zu 36 s früher. Verworfen: Es
  widerspräche Punkt 6.
- *Garuda-Block:* nicht geöffnet, weil Punkt 6 Ifrit oder Titan nennt.
- *Falsifikation.* Kein Defekt? In der Voreinstellung gab es keinen; der Unterschied liegt in den Reihenfolgen mit einer
  Primal nach Ifrit und dort, wo RSR Ifrit wegen des nahen Ziels vorzieht („Summon Ifrit first while Crimson Cyclone can
  follow“). Falsch gewählt? Wird die Ladung erst am Ende des Ifrit-Blocks frei, trägt der Buff die nächste Primal ganz,
  also mindestens deren Block. Ausgeliefert, und nichts ändert sich? Bei höchstens zwei Beschwörern gewollt nie: Das
  Ausweichen verlangt, dass andere jede Burstphase belegen.
- *Preis:* keiner im Schaden gefunden; das Modell rechnet ohne Bewegung.
**Am Ziel steht, wer 0 Yalm Abstand hat** — seine Präzisierung: „wenn der beschwörer bereits beim boss steht
(0 yalm), dann wäre der gapcloser nur noch damage und kein risiko." Gemessen wird von Trefferfläche zu
Trefferfläche (`ActionTargetInfo.StandsAtTarget`, A138): Die Trefferflächen berühren sich. Ob das Spiel
diesen Abstand ebenso misst und ganze Yalm abrundet — dann zeigte es „0" schon bis unter 1 Yalm —, ist
unbelegt. Dasselbe Maß liest die Sicherheitsprüfung der Gapcloser: Bei 0 Yalm verweigert sie Crimson Cyclone
nicht, auch wenn am Boss eine Gefahrenzone liegt, in der er ohnehin steht. Wo das Spiel den Sprung beendet
(Ringrand oder Berührung), ist unbelegt; bei 0 Yalm bleibt in beiden Fällen höchstens die eigene
Trefferfläche, und die fällt unter seine Grenze. `CrimsonCycloneDistance` bleibt die eigene Grenze des
Spielers für den Anlauf selbst. Auf einen späteren Ifrit-Block zu warten kostet wenig: Die Ladung bleibt
liegen, ihre Wiederholzeit beginnt erst mit der Zündung; der eigene Takt verschiebt sich um die Wartezeit, und am
Kampfende kann dadurch eine Zündung entfallen.

**Nur auf einen abgelaufenen Buff:** Ab Werk verlangt das schon die Sperre („Der Schutz gegen Überschreiben“). Der Ausweichblock fragt es
eigens, weil ein Spieler den Vorlauf der Aktion höher stellen kann; außerhalb einer Burstphase verschenkt ein Einsatz in den laufenden Buff dessen Rest.

### Das Phasenbuch

**Das Buch beantwortet genau eine Frage:** Sind **alle** Phasenarten dauerhaft belegt? Es sagt **nicht**,
welche Phase anzustreben ist — angestrebt wird immer jede freie Burstphase, die gerade steht. Das ist der
Unterschied zwischen „für diese Phase zurückhalten" und „diese Phase aufgeben"; die Vorgabe sagt
ausdrücklich das Erste, und ihr Punkt 5 versucht Solar in der nächsten Runde erneut.

**Wie es bucht** (`SummonerRotation.UpdateSearingPhaseBook`, je Phasenwechsel einmal, fortgeschrieben in
`UpdateInfo`):
- Beim Betreten einer Phase mit fremdem Searing Light ist sie *gesehen*; war sie es schon beim letzten
  Betreten, ist sie *belegt*. Ein Betreten ohne fremden Buff löscht beides.
- Läuft der eigene Buff, bleibt das Fenster ungewertet und wird später in derselben Phase erneut gefragt —
  sonst löschte eine in Solar gesetzte Ladung beim Betreten von Bahamut dessen Eintrag auf die Kraft eines
  selbst gewirkten Buffs hin.
- **Bahamut und Phoenix buchen gemeinsam, wo Solar existiert** (`BookSlot`). Searing Light kommt nach
  120 Sekunden wieder, bei 2,50 s GCD ein Beschwörungsfenster alle 60 — ein Zünder trifft dann stets Fenster
  gleicher Parität. Bei schnellerem GCD kommt die Demi früher (57 s bei 2,35 s), und ein fremder Zünder wandert je
  Zyklus um den Unterschied durch die Fenster; das Buch trifft ihn beim Betreten seltener an, „belegt“ entsteht
  seltener, und die Ausweichklausel greift seltener (im Modell nicht abgebildet, „Grenzen“). Ein fremder Cast in einem Solar-Fenster heißt: Er nimmt dauerhaft Solar; einer in Bahamut oder
  Phoenix: Er wechselt zwischen beiden, beide sind vergeben. Unterhalb von Solar wechseln Bahamut und
  Phoenix jedes Fenster, und ein Zünder kehrt in dasselbe zurück; dort buchen sie getrennt.
- **„Alle belegt" fragt nur die Phasen, die die Stufe hat.** Unterhalb von Solar oder Phoenix wäre die
  Klausel sonst in jedem stufensynchronisierten Inhalt unerreichbar.
- **Außerhalb des Kampfes wird das Buch geleert.** Ein neuer Kampf beginnt beim Verhalten ohne Ausweichen
  und erreicht die Klausel erst, wenn jede Phase zweimal mit fremdem Buff angetroffen wurde — auf Stufe 100
  frühestens nach drei Minuten: Solar ist beim zweiten Betreten nach 120 s belegt, das gemeinsam gebuchte Paar
  Bahamut und Phoenix nach 180 s.

**Warum ohne Zeitwert und ohne Urheber:** Die Rücksetzung geschieht durch die Beobachtung selbst — wer
aufhört zu zünden (gestorben, gegangen, Job gewechselt), wird beim nächsten Durchgang nicht mehr
angetroffen, und seine Phase kommt zurück. Teilen sich zwei fremde Beschwörer eine Phase, ist sie für
den eigenen Beschwörer gleichwohl verloren; der Merker ohne Urheber beantwortet die Frage, die zählt: Ist
diese Phase für mich zu haben? Was der Merker braucht, beobachtet der Client ohnehin: `IStatus.SourceId`
nennt den Urheber des laufenden Buffs. Abfragen fremder Abklingzeiten, die es nicht gibt, braucht die
Regel nicht.

### Die Beschwörung wartet nur, wo sie den Burst nicht verschiebt

Mit einem zweiten Beschwörer wartet die Beschwörung auf keinen abkühlenden Buff, nur auf einen, der bis
zum nächsten GCD bereit ist, und bei einem laufenden fremden Buff auf gar keinen. Wer außerhalb des
Solar-Fensters zündet, setzt Searing Light zu einem anderen Zeitpunkt auf Abklingzeit; wartete die
Solar-Beschwörung dann auf den Buff, verschöbe die Ausweichregel die teuerste Phase des Zyklus — eine
Verschiebung um ein Fenster kostete 1450 Potenz (Solar gegen Bahamut), mehr als der gesamte Zugewinn an Buffzeit. Das ist sein
Prüfvorschlag: kein Verzögern aller Demis, stattdessen Ausweichen auf die nächste Demi oder den stärksten
Primal. Vor Bahamut und Phoenix wartet die Beschwörung nur, solange sie offen sind
(`BurstPhaseHeldByAnother`); sonst fällt dort kein Buff, und das Warten bliebe vergeblich.

**Die drei großen Beschwörungen teilen eine Abklingzeit.** Ihre Wirktexte sagen „does not share a recast
timer with any other actions"; die Action-Tabelle des Spiels führt alle drei samt Aethercharge in
derselben Abklingzeitgruppe 10, dazu die GCD-Gruppe als zweite (xivapi, `CooldownGroup` und
`AdditionalCooldownGroup`, 12.10.2026). `burstAboutToStart` liest auf Stufe 100 die Abklingzeit von Solar
und damit die gemeinsame.

### Der fremde Buff als Buff-Fenster

Painflare, Necrotize und Fester fallen in der Solar-Phase unter `inSolarUnique && HasAnySearingLight`
(`SMN_Reborn.AttackAbility`, dreimal). `HasAnySearingLight` fragt `PlayerHasStatus(false, …)`, also den
Buff gleich welcher Herkunft; `HasSearingLight` zählt nur den eigenen. Im Kampf: Ab zwei Beschwörern
landen die Aetherflow-Ausgaben im laufenden fremden Fenster statt daneben; bei einem Beschwörer fallen
beide Prüfungen zusammen. Ein Nachteil ist nicht erkennbar: Der Buff wirkt multiplikativ, unabhängig von
seiner Herkunft. Eine Defektbehebung: Die Bedingung soll „im Buff-Fenster" heißen und sagte „in meinem
Buff-Fenster"; der Auftraggeber hat das bestätigt.

**Die Burst-Medizin bleibt beim eigenen Buff** (`UseBurstMedicine` unter `HasSearingLight`): Sie ist knapp
(Wiederverwendung 300 s, HQ 270 s; Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“) und gehört unter den eigenen
Buff, der bei 2,50 s GCD im Solar-Fenster liegt, dem stärksten des Zyklus; an einen
fremden Buff gehängt landete sie irgendwo.

### Der Schutz gegen Überschreiben

Ein zweiter Searing Light auf einen laufenden ersten stapelt nicht, er **ersetzt** ihn — die Wirkung
bleibt bei 5 %, die Restzeit springt zurück auf 20 Sekunden (Angabe des Auftraggebers). Der Wert einer
Zündung hängt damit vom Zeitpunkt ab:

| Zündung von Beschwörer B, nachdem A gezündet hat | Nettogewinn |
|---|---|
| sofort (Restzeit 20 s) | 0 s — die Ladung ist vollständig verloren |
| nach 10 s (Restzeit 10 s) | 10 s |
| nach 19 s (Restzeit 1 s) | 19 s |
| nach Ablauf | 20 s, volle Wirkung |

`IsStatusProvided` (`ActionBasicInfo.cs:668`) sperrt die Zündung, solange der Status länger als
`StatusRefreshGcdCount` GCDs steht. Für Searing Light ist das ab Werk 0: RSR zündet, wenn der laufende Buff auf null steht, und jede Zündung bringt volle
20 s (Regel aller Gruppen-Schadensbuffs, Konzept 03, „Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist“). Entscheidend dafür ist `StatusFromSelf = false` in `ModifySearingLightPvE`: `PlayerHasStatus`
(`StatusHelper.PlayerHasStatus`, Quellenfilter in `AnyStatusMatches`) filtert nur bei `isFromSelf` auf die
eigene Quelle, hier zählt also jeder fremde Buff. **Er ist das einzige Abstimmungsmittel zwischen Clients, die einander nicht kennen**, und jede
Erweiterung des Zündfensters ist nur deshalb ungefährlich, weil er dahinter steht: Mehr Gelegenheiten
führen nicht zu mehr Überschreibungen, sondern zu mehr genutzten Lücken.

**Wann trotzdem zwei Buffs binnen Sekunden fallen.** Seine Meldung vom 25.12.2026: Ein anderer Spieler mit seinem Build zündete
wenige Sekunden nach ihm, in derselben Dreiergruppe einer Schatzkarte. Die Sperre liest den Buff am eigenen Körper; sie hält nur, wenn er
dort steht:
- *Kurz vor dem Ablauf (seine genaue Meldung: rund 5 s vorher), behoben:* Die Sperre gab die Zündung bei höchstens 5 s Restzeit frei, also ab 15 s nach dem ersten
  Einsatz. Seit der Voreinstellung 0 wartet sie bis zum Ende.
- *Der Buff ist gewirkt, aber noch nicht angekommen, behoben:* Der Einsatz eines anderen erreicht den Client als Aktion, sein Status
  steht erst 0,8 bis 2,0 s später in der Liste. Für eigene Aktionen überbrückt RSR das (`DataCenter.ApplyStatus`), für fremde mit `ArrivingStatuses`. Ohne das hielte der
  zweite Beschwörer das Feld so lange für frei, und bei gleichem Build und gemeinsamem Kampfbeginn liegen die Einsätze oft genau so dicht beieinander.
- *Andere Allianzgruppe:* Searing Light erreicht nur die eigene Gruppe, gleich wie nah der andere steht. Der zweite trägt den Buff dann nicht, und
  seine Zündung ist richtig, weil seine Gruppe sonst keinen hätte. In zehn seiner Mitschnitte vom Dezember 2026 liegen 85 Paare
  verschiedener Beschwörer unter 19 s auseinander. In 68 hatte der erste Buff den zweiten nicht erreicht, obwohl beide höchstens 30 y voneinander standen.
- *Gleiche Gruppe, aber beim ersten Einsatz tot oder weiter als 30 y entfernt:* wie oben, der Buff steht nicht auf ihm.
- *Von Hand gedrückt:* Ein Tastendruck, auch ein abgefangener („Intercept your action presses“), geht ohne die Sperre, weil der Spieler ihn will.
- *Einstellung der Aktion geändert:* Prüfung des Status aus oder ein Vorlauf über 0 GCDs erlaubt.
- *Im selben Augenblick:* Drücken beide, bevor die Aktion des anderen sie erreicht, geht einer verloren. Das trägt nur die Laufzeit
  über den Server und ist von hier nicht zu verhindern.

In 17 der 85 Paare traf der erste Buff den zweiten Beschwörer. Eines fiel gleichzeitig, sieben zündeten 1,2 bis 1,7 s nach dem ersten, höchstens
0,6 s nachdem der Buff im Mitschnitt angekommen war [Schätzung: gedrückt, bevor er auf ihrem Client stand]. Fünf folgten nach 3,5 bis 4,5 s, wofür keine Ursache belegt ist; vier nach 15,2 bis 18,8 s, passend zur Freigabe kurz vor dem Ablauf. Sein eigener Beschwörer war an keinem beteiligt,
und mit welchem Werkzeug die anderen spielten, zeigt kein Mitschnitt.

**Der gemeldete Kampf** (Mitschnitt vom 25.12.2026, Schatzkarten zu dritt, zwei Beschwörer mit diesem Build, Stand vor der Änderung) zeigt beide Ursachen. Von sechs Einsätzen, die einem des anderen binnen 25 s
folgten, fiel einer im selben Augenblick, einer nach 2,1 s – vor der Ankunft des Status –, drei nach 15,4 bis 16,3 s – im alten Vorlauf, einer davon von ihm –, einer
nach dem Ablauf. Die fünf überschnittenen verloren zusammen rund 50 s Buff.

### Code-Stellen und Betroffene

| Ort | Was dort steht |
|---|---|
| `SummonerRotation.cs` mit den Teildateien `.SearingLight.cs` und `.Universal.cs` (A746) | `HasAnySearingLight` (Buff gleich welcher Herkunft), `AnotherSummonerInParty`, `NextBigSummonIsBurst` (nächste große Beschwörung ist die Burst-Demi: Jobanzeige, dann Beschwörungstaste, dann Reihenfolge, jede gegen die gekommene Demi gehalten, `CheckDemiNames`), Phasenbuch (`UpdateSearingPhaseBook`, `AllSearingPhasesHeld`, `BookSlot`), Beobachtung des Burst-Fensters (`BurstPhaseHeldByAnother`, in `UpdateSearingPhaseBook` fortgeschrieben) |
| `SMN_Reborn.AttackAbility` | Zündfenster, Platz vor der Beschwörung (`burstAboutToStart`), Schild vor der Demi, Rückhalt vor Wiederbelebung und Heilung (`higherGcdFirst`), Aetherflow-Ausgaben unter `HasAnySearingLight` |
| `SMN_Reborn.DemiFollows.cs` | ob die Beschwörung folgen kann (`CarbuncleStands`), die Eröffnung mit dem Füller (`DemiWaitsForCombat`), Zeile „Searing Light ahead of the summon“ in `DefenseTrace.log` |
| `SMN_Reborn.UseSummonsAndTrances` | Warten der Beschwörung (`searingSettled`, `RadiantAegisDueBeforeDemi`) |

Betroffen sind Endnutzer als Beschwörer und, über die geschützten Eigenschaften der Basisklasse, Autoren
abgeleiteter Beschwörer-Rotationen — additiv, ohne geänderte Signatur. Der Vorlauf der
Sperre gilt für alle Gruppen-Schadensbuffs (Konzept 03).

## Begründung

### Der erste Burstschaden kommt nach der Beschwörung

`Summon Solar Bahamut` (`ActionId.resx`, 36992) nennt **keine Potenz**: „Enters Lightwyrm Trance and summons
Solar Bahamut to fight your target. Solar Bahamut will execute Luxwave automatically on the targets
attacked by you after summoning.“ Der Beschwörungs-GCD richtet also nichts aus; Luxwave (160) folgt den
**eigenen** Angriffen. Der erste Schaden der Phase ist der erste GCD danach — Umbral Impulse (640) samt
automatischem Luxwave, zusammen 800 Potenz.

**Der Platz hinter der Beschwörung ist umkämpft, der davor nicht. Preis des Platzes davor: Der Buff läuft über den GCD der Beschwörung, der keinen Schaden macht; The Balance zündet nach diesem GCD (TODO, „Searing Light: Platz vor der Beschwörung, Zahl der Demi-GCDs, Burst aus“).** Der Wirktext der Beschwörung gewährt selbst
Refulgent Lux („Additional Effect: Grants Refulgent Lux Duration: 30s“). Sobald sie aufgeht, wird Lux Solaris wirkbar,
und `HealAreaAbility` fragt die Kette **vor** `AttackAbility` (in `CustomRotation.Ability` stehen die Heilzweige vor dem
Angriffszweig); er kann den Platz dahinter nehmen, sobald die Flächenheilungsflagge steht und die Zündregel von Lux
Solaris sie freigibt (`LuxSolarisDecision`, Konzept 01, „Wann Lux Solaris zündet“). Dazu kommen dort Addle und ein
Trank. Schluss aus Wirktext und Zweigreihenfolge, keine Spielbeobachtung.

**Vor der Beschwörung kommen aus Heilung und Verteidigung nur Schild und Addle in Betracht.** Die Zweigkette des Fähigkeitenpfads (Konzept 03, „B · Die Slot-Kette (identisch für jeden Job)“) stellt Notfall, Unterbrechung, Reinigung, Rettungsrückgriff, Haltung, Rückstoßschutz,
Positionierung, Flächen- und Einzelheilung, Tempo, Spott, Flächen- und Einzelverteidigung, Bewegung,
Trank und Phönixfeder vor den Angriffszweig, in dem Searing Light an erster Stelle steht. „Heilung oder
Verteidigung“ heißt beim Beschwörer Schimmerschild und Addle; seine einzige nennenswerte Heilung ist die
Flächenheilung aus einer laufenden Demi, und die kann **vor** der Beschwörung nicht feuern:
`ModifyLuxSolarisPvE` setzt `StatusNeed = [StatusID.RefulgentLux]`, `ModifyRekindlePvE` prüft `InPhoenix`
— beides entsteht **aus** der Phase. Addle fällt bei gesetzter Verteidigungsflagge; der Schild geht dort
absichtlich vor. Nimmt einer davon den Platz, wartet die Beschwörung einen GCD, und der Buff fällt in dessen
Platz. Eine Absicherung über `CanUse` als Prüfung scheidet aus: `CanUse` weist der Aktion ihr Ziel zu, eine Prüfung damit verändert die Wahl (A415).

**Warum die Beschwörung wartet: sonst bleibt ein Rückstand für immer.** Gemeldet: „cooldown von searing
light ist später nicht fertig, wenn burst phase läuft." Die Abklingzeiten der Beschwörung und des Buffs
laufen ab ihrer **Nutzung**; fällt der Buff einmal hinter die Beschwörung, ist er in der nächsten
Solar-Phase um denselben Betrag zu spät bereit, und in jeder weiteren.
- **Ohne Warten:** Sind beide Plätze hinter der Beschwörung belegt, fällt der Buff hinter den ersten
  Umbral Impulse, und weil nichts ihn zurückholt, bleibt er dort in jeder folgenden Solar-Phase: 15 bis
  23 Potenz eigener Schaden je Zwei-Minuten-Zyklus, mehr mit jedem weiteren solchen Fall.
- **Mit Warten** wird der Rückstand jede Solar-Phase eingeholt. Die Beschwörung kommt einen GCD später,
  Searing Light geht in den Platz dieses GCDs. Der einzige Beschwörer setzt den Burst selbst: Solar und
  der Buff verschieben sich gemeinsam, und im Kampf ändert sich dadurch nur der Zeitplan der späteren
  Demis — spürbar erst am Kampfende, wo die letzte Demi-Phase knapper ausfallen kann.

*Dass hinter Ruby Rite kein Platz bleibt, folgt aus Code und Spieldaten: 2,8 s Gießzeit, 3,0 s
Wiederholzeit (xivapi, 12.10.2026).*

**Auch das Warten innerhalb der Demi ist teurer als sein Ertrag.** Hält man statt der Beschwörung den
ersten GCD der Phase an, bis die offenen Fähigkeiten gewoben sind, verschiebt sich keine Demi — die
Abklingzeit läuft ab der Beschwörung —, aber jeder folgende GCD. Der Zyklus verliert dadurch den
billigsten GCD anteilig: 0,2 bis 0,7 Sekunden kosten 32 bis 112 Potenz, gerechnet mit Ruin III
(400 je 2,5 s). Bei einem GCD unter 2,5 Sekunden kommt ein zweiter Verlust hinzu:
`smn_phase_potency.py` zählt dann sieben statt sechs Würfe in der Phase, der letzte Umbral Impulse
liegt nur 0,12 bis 0,6 Sekunden vor dem Ende der 15 Sekunden, und ein Clip darüber kostet ihn, rund
400 Potenz. Der Ertrag ist, was ein verpasster erster Platz überhaupt kostet: Der Buff fällt dann einen GCD
später, der erste Umbral Impulse (800 Potenz samt Luxwave) läuft ohne die 5 %, und das Buffende
rückt um denselben GCD nach hinten und trägt einen Primal-GCD mehr — mit Titan zuerst Topaz Rite 340,
mit Mountain Buster 500. Netto sind das 15 bis 23 Potenz eigener Schaden, 0,05 bis 0,08 Prozent des
Zwei-Minuten-Zyklus; die Aetherflow-Ausgaben der Phase warten ohnehin auf den Buff und verlieren
nichts. Für die Gruppe verschiebt sich das Fenster um denselben GCD; das ist nicht beziffert. Die übrigen
Fähigkeiten der Phase — Energy Drain, viermal Necrotize (zwei aufgehobene, zwei neue; A375), Exodus,
Sunflare, Searing Flash, Lux Solaris — brauchen kein Warten: rund zehn auf zwölf Einschiebeplätze. *Clipdauer aus Ausführungssperre
und Latenz, beide nicht im Repository, der Code liest sie erst zur Laufzeit.*

**Warum Verzug Schaden kostet** (`ActionId.resx`, beides dort wörtlich): Searing Light wirkt
**20 Sekunden**, Summon Solar Bahamut dauert **15 Sekunden**. Zu Beginn gezündet deckt der Buff die ganze
Phase ab und läuft fünf Sekunden darüber hinaus — dieser Überhang ist eingeplant und harmlos. Jede
Sekunde Verzug tauscht dagegen eine gebuffte Sekunde **innerhalb** der Phase gegen eine **danach**: Die
Demi-GCDs tragen 825 bis 1083 Potenz, die Zwischenblöcke höchstens 632, und die fünf Prozent wirken auf
den jeweils darunterliegenden Wert. Ein Verzug von zwei bis drei GCDs verschiebt damit rund 10 bis 25 Potenz je
GCD von der starken in die schwache Phase. Der Verlust trifft zudem nicht ihn allein: Der Buff gilt für
die nahen Gruppenmitglieder mit.

### Die Zeitstruktur

Die Größen außerhalb des Quelltextes stammen aus dem offiziellen Job-Guide und der Action-Tabelle des
Spiels (siehe „Grenzen").

| Größe | Wert |
|---|---|
| Searing Light, Wirkdauer | 20 s |
| Searing Light, Wiederholzeit | 120 s |
| Wirkung | +5 % Schaden für die ganze Gruppe |
| Große Beschwörung, Standzeit | 15 s |
| Große Beschwörung, Wiederholzeit | 60 s bei 2,50 s GCD, mit dem Zaubertempo kürzer (57 s gemessen bei 2,35 s); gemeinsam für alle drei |
| Reihenfolge der großen Beschwörungen | Solar Bahamut → Bahamut → Solar Bahamut → Phoenix |

Daraus folgt die entscheidende Asymmetrie: **Pro 120 Sekunden gibt es zwei Beschwörungsfenster, aber
nur eines davon ist Solar Bahamut.** Hinge die Zündung allein an `burstInSolar` — die Ausgangslage
„nur Solar" aller Messungen in „Gemessen: was im Kampf ankommt“ —, hätte ein Beschwörer genau **eine** Gelegenheit pro Wiederholzeit,
und sie läge bei allen Beschwörern einer synchron gestarteten Gruppe zur selben Zeit. Für lückenlose
Abdeckung wären sechs Zündungen pro 120 Sekunden nötig (6 × 20 s).

**Ab zwei Beschwörern reicht das Solar-Fenster allein deshalb nicht:** Treffen zwei Beschwörer darin
aufeinander, verfällt eine Ladung. **Der begrenzende Faktor ist nicht die Wiederholzeit, sondern das
Zündfenster:** Sechs Beschwörer haben zusammen genug Ladungen für lückenlose Abdeckung; dass sie nicht
ankommt, liegt allein daran, wann gezündet werden darf.

**Seine Rechnung – 15 s Wirkung und 120 s Wiederholzeit ergäben 135 s, geteilt durch acht Beschwörer knapp 17 s, der
Buff könnte also dauerhaft stehen (A70) – geht auf, mit zwei Korrekturen.** Searing Light wirkt 20 Sekunden, nicht 15 —
die 15 sind die Standzeit der Beschwörung. Und die Wiederholzeit läuft ab der Zündung, nicht ab Buff-Ende; ein Intervall
von 135 Sekunden gibt es nicht, der Zyklus ist 120. Damit liegt die Schwelle für rechnerisch lückenlose Abdeckung bei
**sechs** Beschwörern, nicht erst bei acht. Die Schlussfolgerung — bei acht Beschwörern wäre der Buff nahezu dauerhaft —
trifft im Modell für einige Regeln zu: im synchronen Fall V7 (außerhalb eines Fensters zünden, sobald kein Buff steht,
ohne Buchführung) und die ausgeschlossene V4 (Zündung ganz von der Beschwörung gelöst) mit 100 %, bei halbem Versatz V2
(jede große Beschwörung mit zweitem Beschwörer) mit 84 % (Lauf mit `--all` am 25.12.2026). Die gebaute Regel V8 ist für
acht nicht gemessen, weil der maßgebliche Bereich bei fünf endet.

### Was eine Phase wert ist

**Ein Solar-Bahamut-Fenster trägt 6500 Potenz, ein Bahamut- oder Phoenix-Fenster 76 bis 78 Prozent davon und ein gleich
langes Primalfenster 48 Prozent.** Der Zwei-Minuten-Zyklus ist damit nicht annähernd gleichmäßig: Auf ein Viertel der
Zeit – die beiden Demi-Fenster – entfallen 39 Prozent des Schadens (11 550 von 29 950 Potenz je Zyklus aus Solar,
Bahamut, zweimal jedem Primal-Block und vier Füllern), mit den Fähigkeiten, die RSR zusätzlich in Solar legt, 44
Prozent. Gerechnet bei 2,50 s GCD mit der Beschwörung als GCD (fünf Füller je Demi), vier Mountain Buster je
Titan-Block, Einzelziel, Stufe 100, ohne Searing Light; Aufbau der Phasen aus der Dispatch-Reihenfolge in
`SMN_Reborn.cs`, Dauer 15 s aus dem Tooltip-Text der drei Beschwörungen in `ActionId.resx`. So rechnet
`.github/scripts/audit/smn_phase_potency.py`: ein Mountain Buster hinter jedem Topaz Rite, weil jeder Ritus Titan's
Favor für einen gewährt, eine Ausführungssperre (0,6 s) nach ihm. `searing_light_coverage.py` liest die Phasenwerte
daraus.

| Fenster (15 s) | Potenz | je GCD | gegen Solar | gegen Primalfenster |
|---|---|---|---|---|
| Solar Bahamut | 6500 | 1083 | 100 % | 2,06× |
| Bahamut | 5050 | 842 | 78 % | 1,60× |
| Phoenix | 4950 | 825 | 76 % | 1,57× |
| Primal (Mittel) | 3150 | 525 | 48 % | 1,00× |

**Bahamut und Phoenix sind fast gleichwertig**, obwohl sie verschieden aussehen: Phoenix' stärkerer Füller
(580 gegen 500, fünfmal je Fenster) gleicht bis auf 100 Potenz aus, dass seine Astral-Flow-Aktion Rekindle heilt statt zu schaden,
während Bahamut dort Deathflare mit 500 Potenz hat. Der Vorsprung von Solar Bahamut kommt aus drei
Quellen zugleich: stärkerer Füller (640), stärkerer Begleitangriff (Luxwave 160 gegen 150) und vor
allem die beiden Abschlüsse Sunflare 1000 und Exodus 1500 gegen Deathflare 500 und Akh Morn 1300.

**Der Abstand zur Zwischenphase ist noch größer als die Tabelle zeigt.** RSR legt zusätzlich Energy
Drain, viermal Necrotize und Searing Flash ins Solar-Fenster — Necrotize und Fester unter
`inSolarUnique && HasAnySearingLight`, die zwei aus dem Energy Drain der ungeraden Minute aufgehoben bis
dorthin (A375), Searing Flash, weil es erst durch Searing Light entsteht. Das sind 2900 Potenz obendrauf,
45 Prozent mehr; sie stehen nicht in der Tabelle, weil der Vergleich ohne Searing Light geführt ist.

**Die Beschwörung selbst kostet einen GCD.** Die Action-Tabelle führt bei den Demi-Beschwörungen die
GCD-Gruppe als zweite Abklingzeitgruppe (A247), und RSR ruft sie aus `GeneralGCD` auf. Das Skript rechnet
damit; die Rangfolge wäre in beiden Lesarten dieselbe.

**Die Sonderaktion der drei Primals: Ifrit trägt am meisten je GCD, Titan bringt den größten Zugewinn.** Neben
den beiden wiederholbaren Gemshine-Formen für Einzel- und Gruppenschaden gewährt jeder Primal eine Sonderaktion,
Titan nach jedem Topaz Rite erneut (Titan's Favor, viermal je Block); sie unterscheiden sich nicht nur in der Potenz, sondern auch darin, ob sie einen
GCD-Platz kosten.

| Sonderaktion | Potenz | GCDs | je GCD | Zugewinn gegenüber dem Füller |
|---|---|---|---|---|
| Ifrit — Crimson Cyclone + Crimson Strike | 1120 | 2 | 560 | +320 |
| Titan — viermal Mountain Buster | 640 | 0 | — | +640 |
| Garuda — Slipstream | 520 | 1 | 520 | +120 |

Die letzte Spalte ist das eigentliche Maß: Eine Sonderaktion, die einen GCD belegt, verdrängt einen
Füller (Ruin III, 400) und ist nur die Differenz wert. Mountain Buster kostet keinen GCD und behält
deshalb seinen vollen Wert; viermal je Block ist er der größte Zugewinn. Je GCD führt beim ganzen Block Ifrit:
632 Potenz, Titan 560 (Earthen Fury 800, viermal Topaz Rite 340, viermal Mountain Buster 160, 2800 über fünf
GCDs), Garuda 407.

### Was in die Restzeit von Searing Light noch hineingeht

**Zwei bis drei Attacken, zusammen 1300 bis 1360 Potenz — und welche es sind, entscheidet nicht die
Potenz, sondern die Gießzeit.** Searing Light deckt 20 Sekunden, das Solar-Fenster 15; nach dem
letzten Beschwörungs-GCD bleiben bei 2,50 s Wiederholzeit 5,0 Sekunden Buff, also zwei GCD-Plätze und
die daran gewebten Fähigkeiten. Gezählt wird nicht nach Plätzen, sondern auf der Uhr: Ein Zauber, der
innerhalb des Buffs beginnt und nach seinem Ende fertig wird, bekommt ihn nicht.

| Zuerst gerufen | Attacken im Buff | Potenz | was hineingeht |
|---|---|---|---|
| **Ifrit** | 2 | **1360** | Inferno 800, Crimson Cyclone 560 |
| Titan (Voreinstellung) | 3 | 1300 | Earthen Fury 800, Topaz Rite 340, Mountain Buster 160 |
| Garuda, Slipstream zuerst | 1 | 800 | Aerial Blast 800 — **Slipstream fällt heraus** |
| Garuda, Emerald Rite zuerst (gebaut) | 3 | **1360** | Aerial Blast 800, zweimal Emerald Rite 280 |

**Garuda wäre der Ausreißer, stünde Slipstream dort zuerst.** Er beginnt auf dem zweiten Platz bei 17,5 Sekunden
und ist mit seiner Gießzeit erst nach dem Buffende fertig; der Buff greift beim Fertigwerden, nicht
beim Anfangen. Deshalb gehen die Emerald Rites voran, wenn der Buff noch den nächsten GCD deckt, Slipstream aber erst
nach seinem Ende fertig würde (`SlipstreamMissesSearingLight`): Zwei Emerald Rite (sofort, 1,5 s Wiederholzeit) fallen
bei 17,5 und 19,0 s in den Buff, 1360 Potenz, so viel wie Ifrit; Slipstream folgt, sobald der Buff vorbei ist. Es zählt
jeder Searing Light, auch ein fremder, und jeder Garuda-Block, in dem er ausläuft, nicht nur der erste nach einer Demi.
In der Voreinstellung steht nach der Demi Titan; dort greift die Regel nur bei einem Buff, der außerhalb einer Demi fiel.
- *Bilanz:* Gewinn 280 bis 560 Potenz unter dem Buff, also 14 bis 28 Potenz je Fall. Preis: Slipstream fällt 1,5 bis
  3 s später und geht damit öfter an Bewegung oder die nächste Beschwörung verloren. Gemessen gingen 7 von 33 verloren,
  wenn Garuda nicht zuletzt kam (Konzept 01, „Eine offene Gunst verfällt mit der nächsten Beschwörung“); verteilt auf
  die 12 s des Blocks sind das rund 2 % je Sekunde, also 4 bis 7 Potenz (520 gegen den Füller 400) [Schätzung: ohne
  Messung, wie der Verlust über den Block verteilt ist].
- *Nullvariante:* Slipstream zuerst – der Buff läuft während der 3 s Gießzeit ungenutzt aus.
- *Falsifikation.* Kein Defekt? Widerlegt an den Gießzeiten des Aktionsblatts. Falsch gewählt? Steht Swiftcast oder darf
  RSR ihn auf Slipstream setzen („Use Swiftcast on Garuda“), landet Slipstream sofort, und die Regel ruht; ist kein Rite
  wirkbar, geht Slipstream wie bisher. Ausgeliefert, und nichts ändert sich? In der Voreinstellung am einzelnen
  Beschwörer mit 2,50 s GCD gewollt fast nie.
- *Eine Stufe höher nicht gebaut:* Zwei Pflichtaktionen desselben Blocks, eine mit und eine ohne Gießzeit, in freier
  Reihenfolge hat nur dieser Block; Ifrits Sofortaktionen gehen Ruby Rite ohnehin vor.

Rechnerisch käme Slipstream mit Swiftcast auf 1320, und RSR hat dafür die Option
`AddSwiftcastOnGaruda` — **diese Möglichkeit steht hier nicht offen**, weil der Auftraggeber Swiftcast für
Wiederbelebungen zurückhält. Titan verliert dagegen nichts: Seine GCDs sind sofort wirksam, und Mountain
Buster wird gewebt — deshalb liefert Titan die meisten Attacken bei fast derselben Potenz.

**Bei schnellerer Wiederholzeit ändert sich die Rangfolge nicht.** Bei 2,45 s und 2,40 s trägt das
Beschwörungsfenster sieben statt sechs Zauber, die Restzeit schrumpft auf 2,85 beziehungsweise 3,20
Sekunden — es bleiben dieselben zwei Plätze. Bei 2,45 s fällt nur der Mountain Buster hinter dem ersten Topaz Rite aus
dem Buff (Titan 1140 statt 1300), weil er frühestens eine Ausführungssperre nach dem Ritus geht.

**Wer nicht heranspringt, verliert bei Ifrit doppelt.** Crimson Strike entsteht erst aus Crimson
Cyclone („Grants Crimson Strike Ready", `ActionId.resx`); wird der Anlauf aus Sicherheitsgründen
ausgelassen, fällt der Ifrit-Block von 3160 Potenz über fünf GCDs auf 2040 über drei, und die beiden
frei werdenden Plätze gehen an den Füller zurück — 568 Potenz je GCD statt 632. Im Bufffenster ist der
Rückschlag größer, weil der Ersatz auf dem zweiten Platz Ruby Rite ist und Ruby Rite 2,8 s Gießzeit hat:
Bei 17,5 s begonnen, landet es nach dem Buffende.

| Zuerst gerufen, ohne Anlauf | Attacken im Buff | Potenz |
|---|---|---|
| Titan | 3 | 1300 |
| Ifrit | 1 | 800 |
| Garuda, Emerald Rite zuerst (gebaut) | 3 | **1360** |

**Titan ist der einzige Block, dessen Wert nicht an der Position hängt.** The Balance empfiehlt Titan nach
der Beschwörung ebenso: „Titan first after the demi-primal phase should generally be prioritized" (Summoner
Basic Guide, abgerufen 02.10.2026).

**Die Reihenfolge der Primals bleibt, und das ist die Entscheidung des Auftraggebers.** Zwischen der besten
und der schlechtesten Reihenfolge liegen nach einer Demi 60 Potenz innerhalb des Buffs, ohne Anlauf 560 (Ifrit
zuerst); der Buff steigert um 5 Prozent, also höchstens 28 Potenz gegen 29 950 Potenz Zyklusleistung — 0,09 Prozent. Zwischen Ifrit und der Voreinstellung
Titan sind es 60 Potenz, drei Potenz Schaden, 0,01 Prozent. Liegt der Buff ganz außerhalb eines
Beschwörungsfensters — im Ausweichblock —, füllen ihn 20 s Primalblock: Ifrit zuerst 4960 Potenz, Titan
zuerst 4400, Garuda zuerst 4580 (4740, falls der dritte Mountain Buster bei rund 20 s noch in den Buff fällt); zwischen bester
und schlechtester Reihenfolge liegen dann 560 Potenz, 28 Potenz Buffwert, 0,09 Prozent des Zyklus. Ifrit zuerst lohnt nur, wenn man ohnehin am Ziel steht; der
Anlauf von Crimson Cyclone in eine Burstphase hinein ist ein Positionsrisiko, das 0,01 Prozent Schaden
nicht rechtfertigen. Titan ist sicher, erlaubt Bewegung und kostet drei Potenz Schaden je Zyklus.

**Die Reihenfolge der Primals stellen Einstellungen** (Konzept 01, SMN,
„Eine offene Gunst verfällt mit der nächsten Beschwörung“, Punkte „Titan in Bewegung zuerst“,
„Ifrit vor, solange der Zyklon sofort folgen darf“ und „`AddCrimsonCyclone`“; die Grenze des Anlaufs Konzept 03,
„Abstand für Sprungangriffe“). Für Searing Light zählt: Unter dem Buff greift die Ifrit-Regel nicht, weil Titans
Sofortzauber die Webplätze frei lassen; Crimson Cyclone springt nur innerhalb der eingestellten Grenze heran.

**Gieß- und Wiederholzeiten** (Action-Tabelle über xivapi, 12.10.2026, und Job-Guide, 02.10.2026): Ruby Rite
2,8 s / 3,0 s, Slipstream 3,0 s / 3,5 s, Ruin III 1,5 s / 2,5 s; Emerald Rite, Topaz Rite und Ruin IV
sofort, Emerald Rite mit 1,5 s Wiederholzeit. Die Demi-Beschwörungen kosten einen GCD („Ein Beschwörer: Zündung vor der Burst-Beschwörung“). Das Modell
rechnet damit (`smn_phase_potency.py`).

**Woher die Potenzen kommen.** Ohne Merkmalsaufwertung aus `ActionId.resx` in diesem Repository: Umbral
Impulse 640, Luxwave 160, Wyrmwave 150, Scarlet Flame 150, Sunflare 1000, Exodus 1500, Deathflare 500, Akh
Morn 1300, Revelation 1300, Necrotize 500, Searing Flash 700, Energy Drain 200 (die Zeile des Beschwörers, 16508, nicht
die 100 des Gelehrten; A375). Wo ein Merkmal die Zahl im
Tooltip überschreibt, steht in `ActionId.resx` „with a potency of .“; diese vierzehn Werte stammen aus dem
offiziellen Job-Guide (Stufe 100, abgerufen 02.10.2026): Astral Impulse 500, Fountain of Fire 580, Ruin III
400, Ruin IV 520, Ruby Rite 620, Topaz Rite 340, Emerald Rite 280, Crimson Cyclone 560, Crimson Strike 560,
Slipstream 520, Mountain Buster 160, Inferno 800, Earthen Fury 800, Aerial Blast 800.

**The Balance** (Summoner Basic Guide, 02.10.2026): „Searing Light should be used on cooldown to align with all other
two minute party buffs, unless a specific buff delay is agreed upon by the entire party. Aligning with other party buffs
should be prioritized over aligning with your own burst phases." Für einen einzelnen Beschwörer folgt RSR dem, soweit
andere Mitglieder Raidbuffs setzen („Ein Beschwörer: Zündung vor der Burst-Beschwörung“, Absatz „Läuft Solar dem Buff
davon“). Mehrere Beschwörer behandelt The Balance nicht; dort gilt seine Vorgabe. Swiftcast auf Slipstream nennt The
Balance als situativen Gewinn; RSR nutzt ihn dafür nicht („Was in die Restzeit von Searing Light noch hineingeht“).

### Gemessen: was im Kampf ankommt

**Das Maß ist der Anteil des eigenen Schadens, der unter einem Buff fällt** — nicht die Zahl der
Sekunden mit Buff. Searing Light hebt den Schaden um 5 %, eine Sekunde ist also wert, was sie
produziert, und eine Solar-Sekunde trägt 1083 Potenz je GCD gegen 407 bis 632 in einem Primal-Block.
Sekunden zu zählen beantwortet eine andere Frage als „wo zahlt sich die Ladung aus"; die
Abdeckungstabellen in „Abdeckung in Sekunden, ein bis fünf Beschwörer“ sind Zwischengröße.

**Die Gruppe, die tatsächlich vorkommt, ist die gemischte:** Ein Beschwörer folgt dieser Regel, die anderen sind fremde
Spieler mit eigener Rotation. Gemessen mit `searing_light_coverage.py` (Abschnitt „V8", Lauf am 25.12.2026), drei Beschwörer, über alle Reihenfolgen gemittelt, wer bei gleichzeitiger Gelegenheit zuerst zündet.
Zwischen den Demis laufen die drei Primals in der voreingestellten Reihenfolge Titan, Garuda, Ifrit; ausgewichen wird in
den Titan-Block. „V2" ist die Regel ohne Ausweichklausel (jede große Beschwörung mit zweitem Beschwörer), „V8" die
gebaute mit ihr; „V8 (Plugin)" bildet das Buch nach, das `SummonerRotation` führt (von Hand, „Grenzen“),
„V8 (Modellbuch)" ist das Buch, aus dem die Regel hergeleitet ist. Alle Beschwörer beginnen mit freier Ladung; dort
liefert die gebaute Bedingung für Bahamut und Phoenix (`BurstPhaseHeldByAnother`) dieselben Werte wie ein Fenster, das
jede große Beschwörung öffnet.

**Gegenspieler, die nur Solar nutzen** — Bahamut und Phoenix bleiben frei, die Klausel greift nie:

| Lage | nur Solar | V2 | V8 (Plugin) | V8 (Modellbuch) |
|---|---|---|---|---|
| synchroner Pull | 24,7 % | 43,2 % | 43,2 % | 43,2 % |
| halb versetzt | 52,2 % | 52,2 % | 52,2 % | 52,2 % |
| voll versetzt | 56,5 % | 56,5 % | 56,5 % | 56,5 % |

**Gegenspieler, die jede Phasenart belegen** — die Lage, für die Punkt 6 gemacht ist:

| Lage | nur Solar | V2 | **V8 (Plugin)** | V8 (Modellbuch) |
|---|---|---|---|---|
| synchroner Pull | 44,6 % | 44,6 % | **51,2 %** | 55,3 % |
| halb versetzt | 52,2 % | 52,2 % | 52,2 % | 52,2 % |
| voll versetzt | 56,5 % | 56,5 % | 56,5 % | 56,5 % |

(Bei vier und fünf Beschwörern liegt V8 im Plugin bei 54,3 und 54,6 %, das Modellbuch bei 55,8 und
56,1 %; bei zwei greift die Klausel mangels Belegung nicht. Bei fünf, voll versetzt, liegt das Plugin mit 69,9 %
gleichauf mit V2, das Modellbuch bei 80,7 %.)

**V8 ist nirgends schlechter als V2** und in der einen Lage, für die seine Klausel gebaut ist, um 6,6
Prozentpunkte besser. Das ist die Bedingung, die eine Anpassung erfüllen muss — sie darf keine Lage
verschlechtern, um eine andere zu gewinnen; der Selbsttest des Modells hält sie für das Buch des
Plugins fest. **Sobald die Rotationen auseinanderlaufen, ist bis vier Beschwörer schon die reine Solar-Regel optimal** (bei fünf, voll
versetzt, liegt sie bei 66 % gegen 83 % Obergrenze; TODO, „Searing Light in der Gruppe: zweiter Beschwörer, Buff nicht am eigenen Körper, fünf Beschwörer“) — jeder
Beschwörer setzt seinen Buff in seine stärkste Phase, und die Streuung schließt die Lücken von selbst.
Bis vier Beschwörer entstehen alle Unterschiede im synchronen Fall.

**Der Abstand zwischen Plugin und Modellbuch ist gemessen und zerlegt:**

| Unterschied | Wirkung bei drei Beschwörern | Stand |
|---|---|---|
| Bahamut und Phoenix als ein Paar buchen | +4,5 Punkte | gebaut |
| Beim Betreten der Phase buchen statt während des ganzen Fensters | Beobachtung über das ganze Fenster **kostet** 2,7 Punkte | Plugin bucht beim Betreten |
| Keine Rücksetzung, wenn eine Phase ohne fremden Buff betreten wird | +2,1 Punkte | nicht übernommen: Die Rücksetzung ist die Selbstheilung ohne Uhr — wer ausfällt, gibt seine Phase beim nächsten Durchgang frei |

Die erste Zeile gibt der Lauf vom 25.12.2026 aus (Spalten „kinds" 46,7 %, „plugin" 51,2 %):
Ohne die Paarbuchung erreichte das Plugin 46,7 % — 2,1 Punkte über V2. Die beiden letzten Zeilen
stammen aus einem Lauf mit älteren Phasenwerten; die heutige Ausgabe weist diese Fassungen nicht aus, ihre Zahlen sind am heutigen Stand
unbelegt. Das Modellbuch führt je Phasenart den zuletzt beobachteten fremden Zünder samt Zeitstempel und lässt den
Eintrag nach Wiederholzeit plus Nachfrist verfallen; das Plugin bleibt beim Merker ohne Uhr und Urheber (Begründung
unter „Das Phasenbuch").

**Wird die eigene Ladung mitten im Zyklus frei, entscheidet die Bedingung für Bahamut und Phoenix.**
Gemessen im Abschnitt „Own charge free mid-cycle" (eigene Ladung nach 30 oder 65 s frei, die der anderen
sofort; 20-Minuten-Kampf; 25.12.2026). „Weit" öffnet mit zweitem Beschwörer jede große Beschwörung, „eng"
ist die gebaute:

| Lage | weit | eng (gebaut) |
|---|---|---|
| zwei Beschwörer, der andere zündet nie, Ladung nach 65 s | 18,1 % | 22,1 % |
| zwei Beschwörer, der andere bei Solar oder in jeder Demi, halb versetzt, Ladung nach 65 s | 30,1 % | 34,2 % |
| drei Beschwörer, Gegenspieler in jeder Demi, synchron | 49,2 und 48,3 % | gleich |
| drei Beschwörer, Gegenspieler bei Solar oder in jeder Demi, halb versetzt, Ladung nach 30 s | 46,9 % | 49,7 % |

Die enge Fassung gewinnt bei zwei Beschwörern bis zu 4,1 Punkte, wo kein anderer Solar hält: Die weite zündet die frei
gewordene Ladung in Bahamut oder Phoenix und bleibt für den Rest des Kampfes dort. Hält ein anderer Solar,
sind beide gleich. Bei drei Beschwörern, halb versetzt, gewinnt sie über alle gerechneten Kampflängen von 18 bis 22 Minuten 2,5 bis
6,7 Punkte; verloren hat sie in keiner. Entschieden ist die
Fassung durch seine Vorgabe — Punkte 2 bis 4 rücken erst weiter, wenn ein anderer zuvorgekommen ist —, und das
Modell bestätigt sie. Der Selbsttest hält fest, dass keine Fassung unter
V2 fällt und dass die enge den Fall gewinnt, für den sie gebaut ist.

Beim Phasenbuch misst das Modell die umgekehrte Wahl als besser (Tabelle zum Abstand zwischen Plugin und Modellbuch: Buchen beim Betreten). Beide
Wahlen sind je für sich gemessen; das Buch fragt, ob eine Phase dauerhaft vergeben ist, die Beobachtung
des Burst-Fensters, ob dort überhaupt ein fremder Buff stand.

**Warum die Klausel nicht früher greifen darf, ist die Potenzdichte.** Solar trägt 1083 je GCD,
Bahamut 842, Phoenix 825; ein Primal-Block 407 bis 632. Eine ausgelassene Gelegenheit kostet dabei
wenig: Die Ladung bleibt liegen, ihre Wiederholzeit beginnt erst mit der Zündung, und die nächste
Burstphase kommt in höchstens 60 Sekunden. Erst wenn **keine** Burstphase mehr zu bekommen ist, ist
der Primal-Block besser als gar nichts — und dann ist er es deutlich.

**Der maßgebliche Bereich ist eins bis fünf.** Eine reguläre Achtergruppe trägt vier bis fünf
Schadensklassen, eine Vierergruppe zwei. Sechs und mehr Beschwörer sind Sondergruppen außerhalb des
regulären Spiels; sie bleiben im Modell abrufbar (`--all`), bestimmen aber keine Entscheidung.

### Abdeckung in Sekunden, ein bis fünf Beschwörer

Aus `.github/scripts/audit/searing_light_coverage.py`, das die Regeln durchrechnet: 20 s Wirkung, 120 s Wiederholzeit ab
Zündung, Überschreiben statt Stapeln, Beschwörungen 15 s alle 60 s in der Reihenfolge Solar, Bahamut, Solar, Phoenix,
und die Sperre, die mit dem Ende des Buffs öffnet. Gemessen wird der Anteil der Kampfzeit mit laufendem Buff (Lauf
am 25.12.2026; die Spalte V4 aus der Ausgabe `--csv`). Die Spalte „Obergrenze" ist, was die Ladungen überhaupt hergeben:
*n* × 20 s je 120 s. V4 und V7 sind ausgeschlossene Regeln („Ausgeschlossen“).

**Synchrone Rotationen — der saubere Pull:**

| Beschwörer | nur Solar | V2 | V4 | V7 | Obergrenze |
|---|---|---|---|---|---|
| 1 | 17 % | 17 % | 17 % | 17 % | 17 % |
| 2 | 17 % | 33 % | 33 % | 33 % | 33 % |
| 3 | 17 % | 33 % | 50 % | 50 % | 50 % |
| 4 | 17 % | 33 % | 66 % | 66 % | 67 % |
| 5 | 17 % | 33 % | 83 % | 83 % | 83 % |

**Voll auseinandergelaufene Rotationen:**

| Beschwörer | nur Solar | V2 | V4 | V7 | Obergrenze |
|---|---|---|---|---|---|
| 1 | 17 % | 17 % | 17 % | 17 % | 17 % |
| 2 | 33 % | 33 % | 33 % | 33 % | 33 % |
| 3 | 50 % | 50 % | 50 % | 50 % | 50 % |
| 4 | 66 % | 66 % | 66 % | 66 % | 67 % |
| 5 | 66 % | 70 % | 83 % | 83 % | 83 % |

**Versatz hilft nur der reinen Solar-Regel.** In der zweiten Tabelle liegen bis vier Beschwörer alle Regeln gleichauf. Wo die
Beschwörungsfenster ohnehin gestreut sind, trifft schon die enge Regel die Lücken; die Erweiterungen
finden nichts mehr vor.

**Der Versatz ist der stärkste einzelne Hebel.** Der Auftraggeber nennt Tod, Bewegung und Betäubung;
sie sind kein Problem, sondern der Verbündete der Erweiterung:

| Ursache | Wirkung auf den Zyklus |
|---|---|
| Tod und Wiederbelebung | Beschwörungen und Wiederholzeiten laufen weiter, die Rotation setzt aber versetzt wieder ein; zusätzlich kostet die Schwäche nach der Wiederbelebung Schaden |
| Bewegung | Wirkzeitgebundene Zauber entfallen, die Beschwörungskette verschiebt sich um GCDs |
| Betäubung, Stille, Bewegungsunfähigkeit | dasselbe, in Stufen |
| Phasenwechsel ohne Ziel | die Beschwörung wird nicht gestartet, das Fenster verschiebt sich um bis zu 60 s |

Alle vier streuen die Beschwörungsfenster über die Zeit. Bei synchronen Rotationen liegen zwei
Fenster je 120 Sekunden; bei versetzten liegen bis zu *2n* Fenster verteilt, und jedes davon ist eine
Gelegenheit, die der Sperrmechanismus korrekt filtert. Bei acht Beschwörern und reiner Solar-Regel hebt der
Versatz die Abdeckung allein von 17 % auf 66 %.

**Mehr Beschwörer bringen nicht jeder Regel mehr Abdeckung.** Die reine Solar-Regel steht ab vier Beschwörern bei 66 %, V2 bei halbem Versatz ab
fünf bei 83 bis 84 %: Wer zuerst in einem Fenster steht, zündet, und kann jemandem zuvorkommen, dessen Wiederholzeit eine spätere Lücke gedeckt hätte
(gierige Zuteilung). Für die Entscheidung ohne Belang; der Selbsttest des Skripts verlangt deshalb keine Monotonie zwischen Beschwörerzahl und Abdeckung.

### Abdeckung ist nicht Schaden — die Gegenprobe

Raidverstärkungen und Abklingzeiten der ganzen Gruppe sind auf das Burst-Fenster gebündelt, sodass dort ein
Anteil des Schadens liegt, der weit über dem Anteil an der Zeit liegt. Eine Regel, die viel Abdeckung an
den falschen Stellen erzeugt, wäre deshalb möglicherweise schlechter als eine, die wenig Abdeckung genau
im Burst liefert.

**Gemessen ist sie es nicht.** Geprüft an V7, der ausgeschlossenen Regel mit der meisten Buffzeit außerhalb des Bursts,
also am strengsten Fall; für V8 in der Fassung des Plugins hält der Selbsttest dieselbe Invariante fest. Das Modell
gewichtet jede Sekunde mit der Schadensdichte. Wie hoch der Burst-Anteil tatsächlich ist, hängt von der
Gruppenzusammensetzung ab und ist aus diesem Repository nicht zu klären — deshalb steht er als Parameter. Die Spalte
„bestmöglich" ist die optimale Platzierung derselben Ladungen: erst das Burst-Fenster, dann der Rest (Lauf am
25.12.2026).

**Burst-Anteil 30 % (die mittlere der geprüften Annahmen):**

| Beschwörer | nur Solar | V2 | V7 | bestmöglich |
|---|---|---|---|---|
| 1 | 30 % | 30 % | 30 % | 30 % |
| 2 | 30 % | 44 % | 44 % | 44 % |
| 3 | 30 % | 44 % | 58 % | 58 % |
| 4 | 30 % | 44 % | 72 % | 72 % |
| 5 | 30 % | 44 % | 86 % | 86 % |

**Burst-Anteil 45 % — die für V7 ungünstigste der geprüften Annahmen**, weil sie den einen gut
platzierten Buff der reinen Solar-Regel am stärksten aufwertet:

| Beschwörer | nur Solar | V2 | V7 | bestmöglich |
|---|---|---|---|---|
| 1 | 45 % | 45 % | 45 % | 45 % |
| 2 | 45 % | 55 % | 55 % | 56 % |
| 3 | 45 % | 56 % | 66 % | 67 % |
| 4 | 45 % | 56 % | 77 % | 78 % |
| 5 | 45 % | 56 % | 88 % | 89 % |

**In allen geprüften Annahmen liegt die Regel mit der meisten Buffzeit innerhalb eines Prozentpunkts am
Optimum,** weil sie das Burst-Fenster nicht aufgibt: Der erste Zünder steht in seinem Solar-Fenster, das
bei 2,50 s GCD mit dem Burst der Gruppe zusammenfällt; die übrigen füllen nur die Zeit danach. Wer den Burst gedeckt hat,
ist genau 120 Sekunden später — zum nächsten Burst — wieder bereit. **Die reine Solar-Regel verschenkt
umso mehr, je stärker gebündelt wird:** Bei 45 % Burst-Anteil und fünf Beschwörern deckt sie 45 % des
Schadens ab, möglich wären 89 %.

**Die Burst-Abdeckung wird getrennt gemessen**, weil eine gewichtete Gesamtzahl eine Regression verstecken
kann (Einwand des Auftraggebers): Ein Buff im Burst steigert einen Anteil des Burst-Schadens, ein Buff in
der Zwischenphase denselben Anteil eines viel kleineren Schadens. Bei der gebauten Regel bleibt sie für jede Beschwörerzahl und
jede Versatzstufe bei 99 bis 100 Prozent, bei den Vergleichsregeln ebenso, mit einer Ausnahme: V2 fällt bei fünf voll versetzten Beschwörern auf 63 Prozent,
weil dort Buff an Buff grenzt und eine Ladung aus dem Burst rutscht. Bei der gebauten Regel gilt: **es wandert nichts aus dem Burst heraus**, weil die
Ladung, die den Burst deckt, dauerhaft an ihn gebunden bleibt. Damit gilt seine Folgerung: Sekunden zählen
hier genauso wie Schaden, solange der Burst gedeckt bleibt; der Selbsttest hält für die gebaute Regel fest, dass sie die
Burst-Abdeckung nicht senkt, und nennt die Ausnahme bei V2.

**Zwei Eigenschaften der Messung tragen das, und beide stehen als Invariante im Selbsttest:** Steht die
Burst-Abdeckung durchgehend auf 0 %, ist 0 nicht kleiner als 0, und der Vergleich bliebe still — der
Selbsttest verlangt deshalb zusätzlich, dass ein einzelner Beschwörer seinen eigenen Burst tatsächlich
deckt. Und die Toleranz ist begründet gesetzt: Der gemessene Rückgang im synchronen Fall — 0,8 Prozentpunkte bei zwei
Beschwörern — schrumpft mit zehnfach feinerem Zeitraster auf 0,14; er skaliert mit der Rasterweite und ist
Diskretisierung, kein Verlust.

**Phasen ohne Ziel sind keine Modellgrenze.** Eine Ladung auf einen Abschnitt ohne Gegner wäre reiner
Verlust, aber der Pfad gibt das nicht her: `AttackAbility` wird in `CustomRotation.Ability` nur unter
`HasHostilesInRange` aufgerufen.

## Ausgeschlossen

- **V4 — Zündung ganz von der Beschwörung lösen** (zünden, sobald kein Buff steht, die eigene Wiederholzeit
  frei ist und ein Ziel im Kampf vorliegt; nach diesem Ansatz jenseits der Beschwörungsfenster hat der
  Auftraggeber ausdrücklich gefragt). In Sekunden erreicht sie in jeder gerechneten Lage die Obergrenze. **Im eigenen Schaden ist sie im
  tatsächlichen Nutzungsprofil schlechter:** Bei zwei Beschwörern synchron deckt sie 35,9 statt 42,5 % des eigenen Schadens, wenn der andere nur Solar nutzt, und 37,1 statt 44,4 %, wenn beide ihr
  folgen: Der zweite Buff geht direkt nach dem ersten in den Primal-Block statt in die nächste große Beschwörung. Allein, mit einer
  Ladung, die nach 30 s frei wird, sind es 12,1 statt 22,1 %. Vorn liegt sie erst ab drei Beschwörern, wenn die anderen jede Phase belegen (56,1 gegen 51,2 %) (Lauf am 25.12.2026).
- **V7 — außerhalb eines Fensters zünden, sobald der Buff abgelaufen ist, ohne Buchführung.** In Sekunden
  trifft es beim synchronen Pull die Obergrenze; im eigenen Schaden gewinnt es eine Lage und verliert zwei:
  gegen Gegenspieler, die jede Phase belegen, vorn, gegen Gegenspieler auf Solar und bei zwei Beschwörern
  auf derselben Regel mit vollem Versatz unter V2 — es gibt die eigene Burstphase auf, ohne dass eine
  Kollision vorliegt. V8 entscheidet dasselbe Ausweichen aus der Lage statt blind; beides nebeneinander
  hieße, dass die blinde Bedingung die überlegte jedes Mal überholt. Aus V7 übernommen ist die Bedingung
  „vollständig abgelaufen".
- **V5 und V6 — Buch über die Wiederholzeiten der anderen**, mit Zurückstehen, wenn ein anderer die Lücke decken könnte
  (V6 mit Verfallsdatum). Die Information ist verfügbar (`IStatus.SourceId`), beantwortet aber keine Frage, die für die
  eigene Entscheidung zählt: Ein anderer Beschwörer kann ohnehin nicht zünden, bevor seine Wiederholzeit frei ist; kann
  er, zündet er, und die Sperre verhindert die Verschwendung. Im maßgeblichen Bereich liefern beide dieselben Werte wie
  die Fassung ohne Buch. Bei einem dreiminütigen Ausfall eines Beschwörers kostet das Buch ohne Verfallsdatum bei drei
  bis fünf Beschwörern die Hälfte, bei zwei nichts (synchroner Pull, über die drei Minuten: 11, 11, 22, 33 % gegen 11,
  22, 44, 66 % bei zwei bis fünf Beschwörern): Wer Buch führt, hält seine Ladung zurück, weil der Ausgefallene „dran"
  wäre, und der zündet nie. Das Verfallsdatum heilt nur diesen selbst verursachten Schaden. Ebenso
  ausgeschlossen ist das Buchen schon beim ersten Zuvorkommen: Es gibt Phasen auf, die niemand hält, und ein einmaliges
  Zuvorkommen ist Zufall (Punkt 2 seiner Vorgabe: Zurückhalten nur für diese Phase). Den Verlust beziffert das Modell am
  heutigen Stand nicht (unbelegt).
- **Einem Beschwörer, der in der Gruppe steht, aber nie zündet, die stärkste Phase überlassen.** Gemessen
  beim synchronen Pull ein Prozentpunkt Gewinn, bei halbem Versatz zwei Punkte Verlust: Die Regel kann
  „durch mich blockiert" nicht von „diesen Zyklus still" trennen.
- **`BahamutBurst` der Basisklasse statt des eigenen Zündausdrucks.** Die kleinste Textänderung, aber mit
  zweiter Verhaltensänderung: `BahamutBurst` ist an `CanBurst` gebunden, also an `AutoStatus.Burst`, der nur
  gesetzt ist, wenn der Nutzer den Burst-Befehl gibt oder `Service.Config.AutoBurst` an ist
  (`StatusFromCmdOrCondition` in `StateUpdater.cs`); `burstInSolar` prüft das nicht. `SMN_Reborn` benutzt
  `BahamutBurst` nicht.
- **Nullvariante (nur Solar).** Für einen Beschwörer nur bei 2,50 s GCD richtig, weil Buff und Solar dort
  zusammenfallen; bei schnellerem GCD läuft Solar dem Buff davon („Ein Beschwörer: Zündung vor der Burst-Beschwörung“,
  Absatz „Läuft Solar dem Buff davon“). Mit weiteren Beschwörern bleibt die Ladung bei Solar, solange keiner von ihnen
  Solar hält. Als feste Regel ab zwei nicht tragfähig, weil zwei Beschwörer in einer Gruppe gewöhnlich sind und die
  Ladungen dann kollidieren.
- **Jede große Beschwörung öffnet mit zweitem Beschwörer das Zündfenster, ohne Beobachtung** (die weite Fassung). Wo
  alle mit freier Ladung beginnen, gleich; wird die eigene Ladung mitten im Zyklus frei, ohne dass ein anderer Solar
  hält, bis zu 6,7 Punkte weniger, weil sie dann für den Rest des Kampfes in Bahamut und Phoenix bleibt
  („Gemessen: was im Kampf ankommt“). Sie rückte zudem weiter, ohne dass jemand zuvorgekommen ist, was Punkt 2 seiner
  Vorgabe nicht vorsieht.
- **Upstreams Schalter „Restrict Searing Light with (Solar) Bahamut" und „Opener/Burst open window"** (33cd2a99b,
  29.10.2026). Der erste gibt Searing Light frei, sobald es bereit ist; der zweite hält es in der Variante „Balance" die
  ersten 5 s des Kampfes zurück, damit es mit den Buffs der Gruppe fällt, die meist nach zwei GCDs kommen. Beides
  richtet Searing Light nach den anderen aus – eine Annahme über sie, die nach seiner Spielweise kein tragender Grund
  ist; die Bindung an die Lage ist seine Vorgabe („Seine Vorgabe: eine Regel, die sich der Lage anpasst“). „On cooldown"
  fällt für einen Beschwörer nur bei 2,50 s GCD mit dem Solar-Fenster zusammen; darunter gilt der Absatz
  „Läuft Solar dem Buff davon“ („Ein Beschwörer: Zündung vor der Burst-Beschwörung“). Die 5 s sind zudem ein fester Wert
  ohne Herleitung. Übernommen sind aus demselben Commit Energy Drain unter dem eigenen Searing Light – außerhalb einer
  Demi wirkt dieser Zweig nur auf einen sterbenden Boss – und Ruin IV in der Ifrit-Phase (Konzept 14, „Beschwörer").
- **Das Solar-Fenster nur beim Betreten beobachten**, wie das Phasenbuch bucht: Ein fremder Buff, der einen Augenblick
  nach dem Betreten fällt, bliebe ungesehen („Mehrere Beschwörer: das Zündfenster“, Punkt
  „Beobachtet wird das ganze Fenster, nicht sein Betreten“).
- **Addle hinter Searing Light zurücktreten lassen**, solange er vor dem Castende des Gegners liegt (sein
  Hinweis: sein Wert hängt nur daran, dass er vor dem Treffer steht). Nicht gebaut: Es beträfe nur den
  seltenen Fall, dass beide Plätze hinter der Beschwörung belegt sind, und gewönne dort 15 bis 23 Potenz;
  dafür bräuchte die Verteidigungsregel das Castende als Bedingung.

## Grenzen

**Am Quelltext belegt:** die Kette von der Zündbedingung über die Aktionseinstellung und die Sperrlogik bis
zu den Vorgabewerten und der Filterung nach Statusquelle.

**Am offiziellen Job-Guide belegt** (02.10.2026): Searing Light +5 % für 20 s, 120 s Abklingzeit, und es gewährt Ruby's
Glimmer für 30 s bei der eigenen Ausführung; die großen Beschwörungen haben 60 s Abklingzeit (bei 2,50 s GCD; mit dem
Zaubertempo kürzer, „Die Zeitstruktur“). Die gemeinsame Abklingzeit und der GCD der Beschwörungen stehen in der
Action-Tabelle (xivapi). Die Reihenfolge Solar Bahamut, dann Bahamut oder Phoenix im Wechsel, nennt The Balance. Dass
ein zweiter Searing Light überschreibt statt zu stapeln, ist die Angabe des Auftraggebers und am Spiel gemessen: Viermal endete der erste Buff in dem Augenblick, in dem der zweite
eines anderen Beschwörers kam (Mitschnitt vom 25.12.2026, A1582). Eine schriftliche Quelle dafür ist nicht gefunden.

**Die Abdeckungszahlen sind eine Messung am Modell, keine am Spiel** (`.github/scripts/audit/searing_light_coverage.py`,
mit Selbsttest; wann es läuft: Konzept 24, „Kosten der CI“). Das Modell:
- kennt keinen Standort: Der Ausweichblock ist immer Titan, der Ifrit-Block am Ziel ist nicht abgebildet;
- zählt Sekunden mit Buff, nicht Schaden, außer in den potenzgewichteten Tabellen;
- teilt Fenster gierig zu: Wer zuerst darf, zündet. Real entscheidet der Zufall des Sekundenbruchteils;
  zünden zwei Beschwörer im selben Augenblick, verschwendet einer, und das Modell bildet das nicht ab. Die
  erweiterten Fenster verteilen die Gelegenheiten und machen die Kollision seltener, nicht häufiger;
- modelliert den Versatz gleichmäßig und über den ganzen Lauf fest. Real wächst er mit der Kampfdauer;
  das Modell zeigt, dass keine der Regeln eine Anlaufzeit braucht, aber nicht, wie schnell eine Gruppe von
  der synchronen in die versetzte Tabelle wandert. Die Richtung steht fest — sie verbessert die Lage —,
  ihr Tempo nicht;
- kennt als Anfangslage nur freie Ladungen und eine eigene, die nach 30 oder 65 s frei wird; wie oft eine
  Ladung im Kampf aus dem Solar-Takt fällt (Schimmerschild, Wiederbelebung, Bewegung), sagt es nicht. Es
  zeigt nur, was ein solcher Fall unter jeder Fassung kostet;
- rechnet einen Kampf fester Länge. Wo eine Regel den eigenen Takt verschiebt, entscheidet das Kampfende,
  ob eine Zündung entfällt; solche Unterschiede sind darum über mehrere Längen geprüft, nicht an einer;
- rechnet mit 2,50 s GCD und einer Demi alle 60 s. Den Lauf der Demi gegen den Buff bei schnellerem GCD bildet es nicht
  ab; für diese Lage gilt die Notizrechnung unter „Läuft
  Solar dem Buff davon“;
- bildet die Phasenbuchung des Plugins von Hand nach: Ändert sich `UpdateSearingPhaseBook`, `AllSearingPhasesHeld` oder
  `BurstPhaseHeldByAnother`, gelten die Zahlen der Spalte „V8 (Plugin)" erst nach Anpassung der Modi, die das Buch
  nachbilden (`PLUGIN_MODES`; die Spalte „plugin" der Ausgabe rechnet den Modus `plugin_narrow`, die Regel des Plugins)
  (*Technische Schuld*, TODO, „Searing-Light-Abdeckungsmodell bildet die Phasenbuchung von Hand nach“).

**Der Burst-Anteil ist eine Annahme;** der Schaden außerhalb des Bursts ist als gleichmäßig modelliert, was
er nicht ist — die Beschwörungsfenster sind selbst Spitzen (das Zwei- bis Zweieinhalbfache eines gleich
langen Primalfensters). Weil die Regel gerade diese Fenster mit abdeckt, wird ihr Vorsprung unterschätzt,
nicht überschätzt.



## Offene Punkte

In `TODO.md`: „Searing-Light-Abdeckungsmodell bildet die Phasenbuchung von Hand nach“.
