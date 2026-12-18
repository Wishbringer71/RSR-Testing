# 12 · Searing Light bei einem und bei mehreren Beschwörern

**Leitfrage:** Wann zündet der Beschwörer Searing Light, allein und mit weiteren Beschwörern in der Gruppe?

*Zum Namen: Der Auftraggeber nennt die Aktion „Gleißender Schein". Die Zuordnung zu **Searing Light**
ist belegt und in `.github/scripts/audit/action_names_de.json` geführt; Quelle ist seine eigene
Angabe. Das Dokument benutzt den englischen Bezeichner, weil der Code ihn trägt.*

Die Prüfhistorie steht im Archiv (`archive.py find "Searing Light"`).

## Antwort

- **Ein Beschwörer:** Searing Light fällt im Einschiebeplatz **vor** der Burst-Beschwörung (Solar Bahamut,
  unterhalb seiner Stufe Demi-Bahamut), und die Beschwörung wartet dafür, wenn der Buff bereit ist oder in den
  Platz des Warte-GCDs zurückkehrt. So steht der Buff vor dem ersten Burstschaden, und sein Takt bleibt an
  Solar gebunden. Läuft Solar dem Buff davon (schnellerer GCD), geht er bei Abklingzeit, wenn andere Mitglieder
  in diesem Kampf Raidbuffs setzen, sonst in der nächsten Demi-Phase (A957, A974).
- **Mehrere Beschwörer:** Die Ladung bleibt bei Solar, bis ein anderer dort zuvorkommt. Stand im letzten
  eigenen Solar-Fenster ein fremder Searing Light, ist jede große Beschwörung ein Zündfenster. Sind alle
  Burstphasen dauerhaft von anderen belegt, weicht die Ladung in den Titan-Block aus, in den Ifrit-Block nur,
  wenn der Spieler ohnehin am Ziel steht. Die Beschwörung wartet auf keinen abkühlenden Buff, nur auf einen,
  der bis zum nächsten GCD bereit ist.
- **Immer:** Ein fremder Searing Light zählt als Buff-Fenster für die eigenen Aetherflow-Ausgaben. Über einen
  laufenden Buff gleich welcher Herkunft zündet RSR nicht, außer in seinen letzten GCDs. Ein fälliger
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

**Sein Hinweis auf Schild und Addle:** „schimmerschild kann man nicht im burst um einen gcd nach hinten
verschieben, muss vor demi bei bedarf gecasted werden. addle könnte verschoben werden, solange sicher ist,
dass er rechtzeitig vor castende des gegners draussen ist." Beides sind Tatsachen des Spiels, keine
Festlegungen; eingearbeitet unter „Der Schimmerschild geht vor" und „Ausgeschlossen".

**Sein Prüfvorschlag zu mehreren Beschwörern:** „die prüfung der abklingzeit darf aber nicht dazu führen,
dass alle demis verzögert werden (siehe mehrere Beschwörer in gruppe), da erfolgt ein ausweichen auf den
nächsten demi bzw. im negativfall auf den stärksten primal." Geprüft und so umgesetzt („Die
Beschwörung wartet nur, wo sie den Burst nicht verschiebt“).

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
   und gerät darum nicht in das Henne-Ei-Problem der Ankündigung (Konzept 11).

**Im Kampf:** Searing Light steht vor dem ersten Umbral Impulse jeder Solar-Phase. Kann es vor der
Beschwörung nicht fallen — etwa weil davor Ruby Rite gewirkt wird —, kommt Solar einen GCD später, und
Searing Light geht in den Platz dieses GCDs. Solar und der Buff verschieben sich dabei gemeinsam; der
Burst bleibt geschlossen, weil der einzige Beschwörer ihn selbst setzt.

**Gelesen wird die Bereitschaft der Beschwörung, nicht der nächste GCD.** Andernfalls entstünde dasselbe
Henne-Ei-Problem wie bei der Wiederbelebung (Konzept 11): Der Buff wartete darauf, angekündigt zu
werden, und die Ankündigung auf den Buff.

**„Bereit bis zum nächsten GCD", nicht „bereit".** Fragte die Regel nach abgelaufener Abklingzeit, wäre der Platz davor
schon vorbei, wo die Abklingzeit auf einem GCD-Wechsel endet, und ebenso, wo sie mitten in einem GCD endet (A126).
Auf dem GCD-Raster endet sie nicht sicher: Zwischen zwei Beschwörungen laufen GCDs mit anderer Wiederholzeit
(Emerald Rite 1,5 s, Ruby Rite 3,0 s, Slipstream 3,5 s), die den Takt gegen die Abklingzeit verschieben.

**Sol-Bahamut läuft dem Buff davon (Upload 20.11.2026, A957).** Die Abklingzeit der Demi-Beschwörungen
verkürzt sich mit dem Zaubertempo (The Balance, Summoner Basic Guide, Patch 7.55, gelesen 21.11.2026:
„the summon demi-primal abilities also scale with spell speed“; „With higher spell speed, subsequent
Summon Solar Bahamuts will become available before Searing Light“). Gemessen bei seinem GCD von 2,35 s:
eine Demi alle 57 s, Sol-Bahamut alle 114 s, Searing Light alle 120 s. Jede Solar-Phase beginnt damit
etwa 6 s früher gegenüber dem Buff: 18:48:58 Solar, Buff 6 s später; 18:50:53 Solar, Buff 11 s später.
Im nächsten Zyklus wäre er erst nach dem Ende der 15-s-Phase frei geworden (Solar um 18:52:47, Buff um
18:53:04, gerechnet; der Kampf endete 18:54:07). Ohne die Regel wartete er dann auf die nächste Solar-Phase,
rund 95 s seiner 120-s-Abklingzeit [Schätzung aus den gemessenen Abständen]. *Die Regel:* Bin ich der
einzige Beschwörer, steht Burst an und haben andere Mitglieder in diesem Kampf Raidbuffs gesetzt (A974,
„„Bei Abklingzeit" nur, wo Gruppen-Buffs kommen“), geht ein bereiter Buff außerhalb von Solar auch dann, wenn Solar
nicht bis zum nächsten GCD bereit ist – bei Abklingzeit, wie The Balance es verlangt („Searing Light
should be used on cooldown to align with all other two minute party buffs“; „Aligning with other party
buffs should be prioritized over aligning with your own burst phases“). Die Beschwörung wartet weiter
höchstens einen GCD (`searingSettled`). The Balance verzögert eine Demi gar nicht, auch nicht, um Lücken zu
füllen („do not delay your demi-primals by inserting additional Ruin III casts“); der eine GCD ist eine eigene
Abwägung: Er stellt den Buff vor den ersten Burstschaden (seine Vorgabe A115) und kostet keine Demi-Nutzung,
solange der Kampf nicht in diesem GCD endet.
*Im Kampf:* Bei 2,50 s GCD fallen Buff und Solar zusammen; bei schnellerem GCD läuft der Buff in einer Gruppe
mit Raidbuffs bei seiner Abklingzeit, ohne sie in der nächsten Burstphase (A974, C239). Mit einem zweiten
Beschwörer gilt das Phasenbuch („Seine Vorgabe: eine Regel, die sich der Lage anpasst“); die Ursache – die
Demi-Abklingzeit schrumpft mit dem Zaubertempo, Searing Light nicht – hebt es nicht auf: Zündet der andere nicht im
eigenen Solar-Fenster, bleiben Bahamut und Phönix zu, und der Buff wartet je dritten Zyklus rund 95 s auf Solar.
*Offen, mit Preis* (TODO, „Searing Light mit zweitem Beschwörer: Solar läuft dem Buff davon“: Konstruktion: die
Bedingung „Solar nicht bis zum nächsten GCD bereit, Buff frei“ für jeden Beschwörer, das Phasenbuch nur für die Wahl
der freien Burstphase; Preis: zündet der andere in dieselbe Lücke, hält die Sperre gegen das Überschreiben die eigene
Ladung zurück, bis sein Buff ausläuft). *Gegenthese:* „Ein Buff vor Bahamut oder Phönix ist schwächer als in Solar.“
Trifft für die Phase zu; Warten kostet aber bis zu 95 s Buff, und die Gruppen-Buffs der anderen liegen
auf dem Zwei-Minuten-Raster, nicht auf seinem Solar. Die Annahme, Buff und Solar fielen beim einzigen
Beschwörer ohnehin zusammen, ist für GCDs unter 2,50 s widerlegt.

**„Bei Abklingzeit" nur, wo Gruppen-Buffs kommen (A974, seine Meldung vom 26.11.2026: „beschwörer abweichung
searing light von burstphase").** Die Begründung von A957 trägt nur dort, wo andere Mitglieder Zwei-Minuten-Buffs
setzen; ohne sie gibt es kein Raster, auf das der Buff fallen könnte, und er fällt neben jede Burstphase.
*Gemessen (seine Mitschnitte vom 20. bis 25.11.2026, 63 eigene Searing Lights):* In Pilgers Pfad (ohne
Raidbuff eines anderen) fiel er fünfmal 17 bis 32 s **vor** Sol-Bahamut – bei 20 s Buff und 15 s Phase deckt er
die Phase dann zu höchstens 3 s oder gar nicht –, in Mistwake (Gruppe mit Barde) 3 bis 14 s nach Solar und danach 17 bis 25 s vor
Phönix und Bahamut, also höchstens in deren ersten 3 s. In Edens Tor fiel er bei der Litanei des Dragoons (+1 bis +2 s),
während Bahamut 8 bis 15 s davor lag – dort trug die Regel. *Die Regel:* Bin ich der einzige Beschwörer,
und hat in diesem Kampf noch kein anderes Mitglied einen Raidbuff gesetzt (`GroupBurstWatch`, K3 in Konzept 03),
zündet der Buff nur in einer Burstphase – jeder großen Beschwörung (Solar, Bahamut, Phönix) – oder im Platz
unmittelbar davor; Solar bleibt die erste Wahl, weil die Burst-Beschwörung weiter höchstens einen GCD auf ihn
wartet. Kommt ein Gruppen-Buff, gilt „bei Abklingzeit". Die Bindung an eine Burstphase folgt aus seiner Meldung; dass Bahamut und Phönix dabei als
Burstphasen gelten, übertrage ich aus Punkt 3 seiner Vorgabe, der den Fall eines zuvorkommenden Beschwörers regelt
(„Seine Vorgabe: eine Regel, die sich der Lage anpasst“: „nächste anstehende Burstphase (Bahamut oder Phoenix)"). *Im Kampf:* Pilgers Pfad, 23.11.2026 20:40:46:
Der Buff ging 27,6 s vor Solar und lief 7,6 s vor ihrem Beginn aus; mit der Regel wartet er bis in den Platz vor Solar.
Mistwake trägt kein Beispiel dieser Regel: Dort setzte der Barde Raidbuffs, und es gilt „bei Abklingzeit“
(„In einer Gruppe mit Buffs“ unten). *Gegenthese 1 (Buff geht verloren):* Das
Warten kostet je Zyklus höchstens den Abstand bis zur nächsten Demi (rund 57 s bei 2,35 s GCD) statt bis zur nächsten
Solar (bis 95 s, A957). Ein Buff außerhalb jeder Demi trägt nur Füller und Searing Flash; die Demi-Phase trägt die
Beschwörung, Enkindle und Astral Flow [Schätzung: der Anteil, um den eine Demi-Phase je Sekunde mehr bringt, ist nicht
gemessen]. *Gegenthese 2 (Gruppe ohne beobachteten Buff):* Am Pull kennt die Uhr noch keinen Gruppen-Buff. Dort geht
der Buff ohnehin mit Solar; danach zählen die beobachteten. Ein Mitglied, das seinen Buff in einem Rudel nicht
setzt, zählt in diesem Rudel nicht – der Buff folgt dann der eigenen Burstphase. *Gegenthese 3 (ausgeliefert, und nichts
ändert sich):* Läge der Buff schon in einer Demi-Phase, änderte sich nichts; gemessen lag er in Pilgers Pfad
außerhalb; Mistwake belegt sie nicht, weil dort der Barde Raidbuffs setzte. *In einer Gruppe mit Buffs* folgt er der eigenen Abklingzeit, nicht einer Uhr der Gruppe; in
Mistwake lag er 10 bis 13 s hinter den Buffs des Barden. Auf die vorhergesagte Gruppe zu warten ist gemessen verworfen:
ihre Bursts kamen in seinen Inhalten zu selten zur vorhergesagten Zeit (Konzept 03, K3, A977).

**Keine Sonde:** Die Entscheidung fällt im Code, aus der Bereitschaft der Beschwörung und des Buffs, die
beide hier und jetzt lesbar sind. Eine Messung, deren Auswertung über das Modell liefe, kostete je Wert
einen Kampf, eine Ablesung, einen Bericht und eine Runde (seine Vorgabe).

### Der Schimmerschild geht vor

**Schimmerschild (Radiant Aegis) geht vor jeder Demi, wenn er fällig ist** (`RadiantAegisDueBeforeDemi`).
Der Wirktext begründet es: „Can only be executed while Carbuncle is summoned" — die Demi ersetzt Carbuncle
für 15 Sekunden (sein Hinweis, A129). Während der Demi ist der Schild deshalb nicht wirkbar
(`ModifyRadiantAegisPvE`: Begleiter und kein laufender Demi-Zeitgeber, A277); genügte ein beliebiger Begleiter,
wählte die Flächenabwehr den Schild die ganze Demi über, das Spiel wiese ihn ab, und Addle dahinter käme nicht. Fällig heißt, was die Rotation ohnehin fragt: ein von BossModReborn angekündigter Raidwide
innerhalb der Wirkdauer des Schilds (aus seinem Wirktext, `DefensiveValues.DurationOf`) oder die stehende
Verteidigungsflagge ohne eigenen Schild, wenn der Treffer den Beschwörer selbst erreicht (`AreaHitOnMe`,
Konzept 13: die Flagge fragt nach der Gruppe, der Schild schützt nur ihn). Wirkbar heißt Stufe, Option,
Carbuncle und eine Ladung. Der Schild nimmt den Platz vor der Beschwörung **vor** Searing Light, und jede
Beschwörung wartet, solange er fällig und wirkbar ist — auch eine, die nicht die Burst-Demi ist, und bei
ausgeschaltetem Burst. Ohne BossModReborn-Modul bleibt nur die Flagge, also ein Cast, der schon läuft;
das ist die Grenze des reaktiven Wegs.
Nach der Beschwörung bleibt der Schild für RSR der eigene, obwohl das Karfunkel, das ihn gelegt hat, ersetzt ist
(Konzept 03, „Vom Spieler heißt auch: von einem Objekt, das ihm gehörte", A514). Gälte er als fremd, zündete die nächste
Abwehr die zweite Ladung auf den stehenden Schild.

**Warum so:** Der angekündigte Schild steht in `GeneralAbility`, das die Kette erst **nach** dem
Angriffszweig fragt. Ohne den Vorrang nähme Searing Light den einzigen Platz vor der Demi, und der Schild
bliebe die ganze Phase aus.

### Mehrere Beschwörer: das Zündfenster

**Das Zündfenster** (`SMN_Reborn.AttackAbility`):

`burstInSolar || burstAboutToStart || SearingLightOnCooldownAlone(bigSummonReady) || SearingLightInAnyDemiAlone(bigSummonReady, inBigInvocation || demiAboutToStart) || (AnotherSummonerInParty && ((inBigInvocation && BurstPhaseHeldByAnother) || (AllSearingPhasesHeld && (TitanActive || (IfritActive && am Ziel stehend)) && !HasAnySearingLight)))`

Die beiden mittleren Glieder gelten nur dem einzigen Beschwörer mit Burst, wenn die Burst-Beschwörung nicht bis
zum nächsten GCD bereit ist: `SearingLightOnCooldownAlone`, wenn in diesem Kampf ein anderes Mitglied einen Raidbuff
gesetzt hat (`GroupBurstWatch.AnySeen`), sonst `SearingLightInAnyDemiAlone` in oder unmittelbar vor einer großen
Beschwörung (`SMN_Reborn.Aetherflow.cs`; „Ein Beschwörer: Zündung vor der Burst-Beschwörung“, A957, A974).

`burstAboutToStart` öffnet den Platz vor der Burst-Beschwörung und, unter `AnotherSummonerInParty &&
BurstPhaseHeldByAnother`, auch den vor Bahamut und Phoenix.

- **Gruppenprüfung als Schalter** (`AnotherSummonerInParty`): ein lebender Beschwörer in der Gruppe, der
  die Stufe von Searing Light hat (`SearingLightPvE.Level`, aus den Aktionsdaten). Tote zählen nicht, denn
  sie zünden nichts; ein Beschwörer unter der Stufe hat keinen Buff zu geben, und ihn mitzuzählen hielte
  diesen hier für einen Buff zurück, der nicht kommen kann — aus demselben Grund zählt `AnyLivingRaiser` nur
  Mitglieder mit der Stufe ihrer Wiederbelebung (Konzept 11). Die Allianz wird nicht gefragt: Searing Light erreicht „nearby party members",
  ein Beschwörer in einer anderen Allianzgruppe verstärkt diesen Spieler nie.
- **Bahamut und Phoenix öffnen erst, wenn ein anderer bei Solar zuvorgekommen ist**
  (`SummonerRotation.BurstPhaseHeldByAnother`, Punkte 2 bis 4 seiner Vorgabe): Stand im letzten eigenen
  Solar-Fenster zu irgendeinem Zeitpunkt ein fremder Searing Light, oder steht er im laufenden, öffnet
  jede große Beschwörung das Fenster. Sonst bleibt die Ladung bei Solar wie beim einzelnen Beschwörer.
  Unterhalb der Stufe von Solar Bahamut ist Demi-Bahamut das beobachtete Fenster.
- **Beobachtet wird das ganze Fenster, nicht sein Betreten.** Das Phasenbuch urteilt beim Betreten; ein
  fremder Buff, der einen Augenblick später fällt, bliebe dort ungesehen, und im synchronen Pull bliebe die
  Ladung bei Solar, das der andere schon hält — im Modell bis zu zehn Punkte weniger.
- **Ausweichen** (Punkt 6 seiner Vorgabe): außerhalb einer Burstphase nur, wenn **alle** Phasenarten
  dauerhaft belegt sind (`AllSearingPhasesHeld`), dann in den Titan-Block, in den Ifrit-Block nur am Ziel
  stehend, und nur auf einen vollständig abgelaufenen Buff.

**Im Kampf:** Zündet der andere Beschwörer nicht im eigenen Solar-Fenster — er spielt von Hand ohne Searing
Light, hat es abgeschaltet oder liegt mit seinem Takt daneben —, und wird die eigene Ladung erst nach
diesem Fenster frei, hält RSR sie bis zur nächsten Solar-Phase: einmalig, höchstens 60 s länger, als sie
bis Bahamut oder Phoenix gewartet hätte. Ohne diese Bedingung zündete es dort und bliebe für den Rest des
Kampfes im Takt der schwächeren Phasen: 842 und 825 Potenz je GCD gegen 1083 bei Solar. Hält der andere
Solar, ändert sich nichts: Sein Buff steht im eigenen Solar-Fenster, und Bahamut und Phoenix sind offen.

**Was die Gruppenprüfung nicht leisten kann:** Sie sieht nicht, ob der andere Beschwörer RSR benutzt, ob
seine Rotation dieselbe ist oder ob er von Hand spielt. Sie beantwortet nur „kann überhaupt ein zweiter
Searing Light kommen". Ob er tatsächlich kommt, beantwortet die Beobachtung des Solar-Fensters; erst beide
zusammen öffnen die schwächeren Phasen.

**Welcher Block beim Ausweichen.** Ifrit ist auf dem Papier der stärkste (632 Potenz je GCD gegen Titans
560), aber die Zahl enthält Crimson Cyclone, einen Gapcloser in den Nahkampf. Ifrit gilt deshalb nur, wo seine
Voraussetzung ohnehin erfüllt ist; der Grund ist die Sicherheit (keine Bewegung für Schaden), nicht der Schaden:
Über die 20 s eines Ausweichblocks bringt Ifrit zuerst auch ohne Anlauf mehr in den Buff als Titan zuerst – Inferno
und zweimal Ruby Rite (2040 Potenz in 8,5 s), danach Earthen Fury und viermal Topaz Rite samt Mountain Buster
(2800), zusammen 4840 gegen 4400 [Rechnung bei 2,50 s GCD; ob der letzte Mountain Buster bei rund 19 s noch im Buff
fällt, ist unbelegt]. Die Umkehr „Titan drei Attacken für 1300, Ifrit eine für 800“ gilt nur für die 5 s Restzeit
nach einer Demi („Was in die Restzeit von Searing Light noch hineingeht“). *Offen, mit Preis* (TODO, „Searing Light:
Ausweichen in den Ifrit-Block ohne Anlauf“: Konstruktion: das Ausweichen öffnet auch im Ifrit-Block, wenn der Anlauf
ausbleibt; Preis: keiner im Schaden, die Ladung fällt früher, und wo die eingestellte Reihenfolge danach keinen
Titan-Block bringt, ist der Wert nicht gerechnet).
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

**Warum nur auf einen abgelaufenen Buff:** Die Sperre lässt eine Ladung in den letzten GCDs eines laufenden
Buffs zu. In einer Burstphase lohnt das, außerhalb verschenkt es den Rest eines fremden Buffs; ohne diese
Bedingung gäbe der Ausweichblock bei drei Beschwörern 1,4 Punkte Schaden unter Buff ab
(`searing_light_coverage.py`, „guard").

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

`IsStatusProvided` (`ActionBasicInfo.cs:662`) sperrt die Zündung, solange der Status nicht innerhalb von
`StatusRefreshGcdCount` GCDs endet (`ActionConfig.cs:71`, ab Werk 2), also etwa fünf Sekunden vor Ablauf.
Entscheidend dafür ist `StatusFromSelf = false` in `ModifySearingLightPvE`: `PlayerHasStatus`
(`StatusHelper.PlayerHasStatus`, Quellenfilter in `AnyStatusMatches`) filtert nur bei `isFromSelf` auf die
eigene Quelle, hier zählt also jeder fremde Buff. Der Schutz verhindert die teuren Fälle und erlaubt die
billigen. **Er ist das einzige Abstimmungsmittel zwischen Clients, die einander nicht kennen**, und jede
Erweiterung des Zündfensters ist nur deshalb ungefährlich, weil er dahinter steht: Mehr Gelegenheiten
führen nicht zu mehr Überschreibungen, sondern zu mehr genutzten Lücken.

### Code-Stellen und Betroffene

| Ort | Was dort steht |
|---|---|
| `SummonerRotation.cs` mit den Teildateien `.SearingLight.cs` und `.Universal.cs` (A746) | `HasAnySearingLight` (Buff gleich welcher Herkunft), `AnotherSummonerInParty`, `NextBigSummonIsBurst` (nächste große Beschwörung ist die Burst-Demi: Jobanzeige, dann Beschwörungstaste, dann Reihenfolge, jede gegen die gekommene Demi gehalten, `CheckDemiNames`), Phasenbuch (`UpdateSearingPhaseBook`, `AllSearingPhasesHeld`, `BookSlot`), Beobachtung des Burst-Fensters (`BurstPhaseHeldByAnother`, in `UpdateSearingPhaseBook` fortgeschrieben) |
| `SMN_Reborn.AttackAbility` | Zündfenster, Platz vor der Beschwörung (`burstAboutToStart`), Schild vor der Demi, Rückhalt vor Wiederbelebung und Heilung (`higherGcdFirst`), Aetherflow-Ausgaben unter `HasAnySearingLight` |
| `SMN_Reborn.UseSummonsAndTrances` | Warten der Beschwörung (`searingSettled`, `RadiantAegisDueBeforeDemi`) |

Betroffen sind Endnutzer als Beschwörer und, über die geschützten Eigenschaften der Basisklasse, Autoren
abgeleiteter Beschwörer-Rotationen — additiv, ohne geänderte Signatur. Die Aktionseinstellungen und der
Sperrmechanismus bleiben unberührt.

## Begründung

### Der erste Burstschaden kommt nach der Beschwörung

`Summon Solar Bahamut` (`ActionId.resx`, 36992) nennt **keine Potenz**: „Enters Lightwyrm Trance and summons
Solar Bahamut to fight your target. Solar Bahamut will execute Luxwave automatically on the targets
attacked by you after summoning.“ Der Beschwörungs-GCD richtet also nichts aus; Luxwave (160) folgt den
**eigenen** Angriffen. Der erste Schaden der Phase ist der erste GCD danach — Umbral Impulse (640) samt
automatischem Luxwave, zusammen 800 Potenz.

**Der Platz hinter der Beschwörung ist umkämpft, der davor nicht.** Der Wirktext der Beschwörung gewährt selbst
Refulgent Lux („Additional Effect: Grants Refulgent Lux Duration: 30s“). Sobald sie aufgeht, wird Lux Solaris wirkbar,
und `HealAreaAbility` fragt die Kette **vor** `AttackAbility` (in `CustomRotation.Ability` stehen die Heilzweige vor dem
Angriffszweig); er kann den Platz dahinter nehmen, sobald die Flächenheilungsflagge steht und die Zündregel von Lux
Solaris sie freigibt (`LuxSolarisDecision`, Konzept 01, „Wann Lux Solaris zündet“). Dazu kommen dort Addle und ein
Trank. Schluss aus Wirktext und Zweigreihenfolge, keine Spielbeobachtung.

**Vor der Beschwörung kommen nur Schild und Addle in Betracht.** Die Zweigkette des Fähigkeitenpfads
(Konzept 03) stellt Notfall, Unterbrechung, Reinigung, Rettungsrückgriff, Haltung, Rückstoßschutz,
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

**Die Rechnung des Auftraggebers geht auf, mit zwei Korrekturen.** Searing Light wirkt 20 Sekunden,
nicht 15 — die 15 sind die Standzeit der Beschwörung. Und die Wiederholzeit läuft ab der Zündung,
nicht ab Buff-Ende; ein Intervall von 135 Sekunden gibt es nicht, der Zyklus ist 120. Damit liegt die
Schwelle für rechnerisch lückenlose Abdeckung bei **sechs** Beschwörern, nicht erst bei acht. Die
Schlussfolgerung — bei acht Beschwörern wäre der Buff nahezu dauerhaft — trifft im Modell für einige Regeln zu: im
synchronen Fall V7 und die ausgeschlossene V4 mit 100 %, bei halbem Versatz V2 mit 83 %. Die gebaute Regel V8 ist für
acht nicht gemessen, weil der maßgebliche Bereich bei fünf endet.

### Was eine Phase wert ist

**Ein Solar-Bahamut-Fenster trägt 6500 Potenz, ein Bahamut- oder Phoenix-Fenster 76 bis 78 Prozent davon
und ein gleich langes Primalfenster 48 Prozent.** Der Zwei-Minuten-Zyklus ist damit nicht annähernd
gleichmäßig: Auf ein Viertel der Zeit – die beiden Demi-Fenster – entfallen 39 Prozent des Schadens (11 550 von
29 950 Potenz je Zyklus aus Solar, Bahamut, zweimal jedem Primal-Block und zwei Füllern), mit den Fähigkeiten, die
RSR zusätzlich in Solar legt, 44 Prozent. Gerechnet bei 2,50 s GCD mit der Beschwörung als GCD (fünf Füller je Demi),
vier Mountain Buster je Titan-Block, Einzelziel, Stufe 100, ohne Searing Light; Aufbau der Phasen aus der
Dispatch-Reihenfolge in `SMN_Reborn.cs`, Dauer 15 s aus dem Tooltip-Text der drei Beschwörungen in `ActionId.resx`.
Das Modell `.github/scripts/audit/smn_phase_potency.py` zählt einen Mountain Buster je Titan-Block, webt ihn ohne
Bindung an Titan's Favor und rechnet den Zuschlag der Fähigkeiten in Solar gegen die Lesart ohne GCD für die
Beschwörung; es weist Titan-Block, Primalmittel, Zyklus und Ausweichblock deshalb zu niedrig aus (*Offen*, TODO,
„Modell der Beschwörerphasen: ein Mountain Buster je Titan-Block“).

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

**Zwei bis drei Attacken, zusammen 800 bis 1360 Potenz — und welche es sind, entscheidet nicht die
Potenz, sondern die Gießzeit.** Searing Light deckt 20 Sekunden, das Solar-Fenster 15; nach dem
letzten Beschwörungs-GCD bleiben bei 2,50 s Wiederholzeit 5,0 Sekunden Buff, also zwei GCD-Plätze und
die daran gewebten Fähigkeiten. Gezählt wird nicht nach Plätzen, sondern auf der Uhr: Ein Zauber, der
innerhalb des Buffs beginnt und nach seinem Ende fertig wird, bekommt ihn nicht.

| Zuerst gerufen | Attacken im Buff | Potenz | was hineingeht |
|---|---|---|---|
| **Ifrit** | 2 | **1360** | Inferno 800, Crimson Cyclone 560 |
| Titan (Voreinstellung) | 3 | 1300 | Earthen Fury 800, Topaz Rite 340, Mountain Buster 160 |
| Garuda | 1 | 800 | Aerial Blast 800 — **Slipstream fällt heraus** |

**Der Ausreißer ist Garuda, nicht Ifrit.** Slipstream beginnt auf dem zweiten Platz bei 17,5 Sekunden
und ist mit seiner Gießzeit erst nach dem Buffende fertig; der Buff greift beim Fertigwerden, nicht
beim Anfangen. Kommt Emerald Rite vor Slipstream, fallen zwei Emerald Rite (sofort, 1,5 s Wiederholzeit) bei 17,5
und 19,0 s in den Buff: 1360 Potenz, so viel wie Ifrit. *Offen, mit Preis* (TODO, „Garuda nach einer Demi: Emerald
Rite vor Slipstream unter Searing Light“: Konstruktion: läuft der Buff vor dem Ende von Slipstream aus, zuerst
Emerald Rite; Preis: Slipstream fällt zwei GCDs später, unbeziffert). Rechnerisch käme Slipstream mit Swiftcast auf 1320, und RSR hat dafür die Option
`AddSwiftcastOnGaruda` — **diese Möglichkeit steht hier nicht offen**, weil der Auftraggeber Swiftcast für
Wiederbelebungen zurückhält. Titan verliert dagegen nichts: Seine GCDs sind sofort wirksam, und Mountain
Buster wird gewebt — deshalb liefert Titan die meisten Attacken bei fast derselben Potenz.

**Bei schnellerer Wiederholzeit ändert sich die Rangfolge nicht.** Bei 2,45 s und 2,40 s trägt das
Beschwörungsfenster sieben statt sechs Zauber, die Restzeit schrumpft auf 2,85 beziehungsweise 3,20
Sekunden — es bleiben dieselben zwei Plätze und dieselben Werte.

**Wer nicht heranspringt, verliert bei Ifrit doppelt.** Crimson Strike entsteht erst aus Crimson
Cyclone („Grants Crimson Strike Ready", `ActionId.resx`); wird der Anlauf aus Sicherheitsgründen
ausgelassen, fällt der Ifrit-Block von 3160 Potenz über fünf GCDs auf 2040 über drei, und die beiden
frei werdenden Plätze gehen an den Füller zurück — 568 Potenz je GCD statt 632. Im Bufffenster ist der
Rückschlag größer, weil der Ersatz auf dem zweiten Platz Ruby Rite ist und Ruby Rite 2,8 s Gießzeit hat:
Bei 17,5 s begonnen, landet es nach dem Buffende.

| Zuerst gerufen, ohne Anlauf | Attacken im Buff | Potenz |
|---|---|---|
| **Titan** | 3 | **1300** |
| Ifrit | 1 | 800 |
| Garuda | 1 | 800 |

**Titan ist der einzige Block, dessen Wert nicht an der Position hängt.** The Balance empfiehlt Titan nach
der Beschwörung ebenso: „Titan first after the demi-primal phase should generally be prioritized" (Summoner
Basic Guide, abgerufen 02.10.2026).

**Die Reihenfolge der Primals bleibt, und das ist die Entscheidung des Auftraggebers.** Zwischen der besten
und der schlechtesten Reihenfolge liegen 560 Potenz innerhalb des Buffs; der Buff steigert um 5 Prozent,
also 28 Potenz gegen 29 950 Potenz Zyklusleistung — 0,09 Prozent. Zwischen Ifrit und der Voreinstellung
Titan sind es 60 Potenz, drei Potenz Schaden, 0,01 Prozent. Liegt der Buff ganz außerhalb eines
Beschwörungsfensters — im Ausweichblock —, füllen ihn 20 s Primalblock: Ifrit zuerst 4960 Potenz, Titan
zuerst 4400, Garuda zuerst bis 4740 (je nachdem, ob der dritte Mountain Buster noch im Buff fällt); zwischen bester
und schlechtester Reihenfolge liegen dann 560 Potenz, 28 Potenz Buffwert, 0,09 Prozent des Zyklus. Ifrit zuerst lohnt nur, wenn man ohnehin am Ziel steht; der
Anlauf von Crimson Cyclone in eine Burstphase hinein ist ein Positionsrisiko, das 0,01 Prozent Schaden
nicht rechtfertigen. Titan ist sicher, erlaubt Bewegung und kostet drei Potenz Schaden je Zyklus.

**Drei Einstellungen ordnen die Wahl.** `PreferTitanWhileMoving` zieht in `SummonPrimals` Titan bei Bewegung vor,
unabhängig von der eingestellten Reihenfolge; ab Werk an (der im Kampf sinnvollere Wert, seine Vorgabe vom 29.09.2026).
`PreferIfritWhileCycloneCanFollow` (Fork, ab Werk an, A499) nimmt danach Ifrit zuerst, solange Crimson Cyclone sofort
folgen darf – im Stehen oder mit „Use Crimson Cyclone when moving", Ziel innerhalb der Grenze des Zyklons –, nicht unter
Searing Light und nicht mit „Use Crimson Cyclone at any range". Grund: Als letzter Primal verlor Ifrit Zyklon und
Crimson Strike in 21 von 32 Runden an die Demi (sein Mitschnitt vom 26.10.2026); unter Searing Light bleibt es bei der Wahl
ohne sie, weil Titans Sofortzauber die Webplätze frei lassen. `AddCrimsonCyclone`, ab Werk **aus**, überspringt laut seinem
Optionstext und der Bedingung vor Crimson Cyclone in `SMN_Reborn` – `AddCrimsonCyclone ||
GapCloserAllowed(Ziel, CrimsonCycloneDistance)` – die Distanzprüfung: Mit ihr springt RSR aus beliebiger Entfernung
heran. Aus gilt die kleinere der beiden Grenzen `CrimsonCycloneDistance` (ab Werk 3 Yalm) und „Only use damaging gap closers within this distance"
(`DistanceForMoving2`), außer bei gesetztem Vorwärts-Befehl und im Countdown (`GapCloserAllowed`; Konzept 18, „Abstand für Sprungangriffe“).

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

**The Balance** (Summoner Basic Guide, 02.10.2026): „Searing Light should be used on cooldown to align with
all other two minute party buffs, unless a specific buff delay is agreed upon by the entire party. Aligning
with other party buffs should be prioritized over aligning with your own burst phases." Für einen einzelnen
Beschwörer trifft RSR das, wo andere Mitglieder in diesem Kampf Raidbuffs setzen: Der Buff geht bei Abklingzeit und
wartet höchstens einen GCD auf Solar; ohne Raidbuffs anderer geht er in der nächsten Burstphase („Sol-Bahamut läuft
dem Buff davon“, A957; „„Bei Abklingzeit" nur, wo Gruppen-Buffs kommen“, A974). Die Zündung im Beschwörungsfenster
fällt nur bei 2,50 s GCD mit „on cooldown" zusammen, weil die Demi-Abklingzeit mit dem Zaubertempo schrumpft. Mehrere
Beschwörer behandelt The Balance nicht; dort gilt seine Vorgabe. Swiftcast auf Slipstream nennt The Balance als situativen Gewinn; nach seiner Spielweise
bleibt Swiftcast für Wiederbelebungen.

### Gemessen: was im Kampf ankommt

**Das Maß ist der Anteil des eigenen Schadens, der unter einem Buff fällt** — nicht die Zahl der
Sekunden mit Buff. Searing Light hebt den Schaden um 5 %, eine Sekunde ist also wert, was sie
produziert, und eine Solar-Sekunde trägt 1083 Potenz je GCD gegen 407 bis 632 in einem Primal-Block.
Sekunden zu zählen beantwortet eine andere Frage als „wo zahlt sich die Ladung aus"; die
Abdeckungstabellen in „Abdeckung in Sekunden, ein bis fünf Beschwörer“ sind Zwischengröße.

**Die Gruppe, die tatsächlich vorkommt, ist die gemischte:** Ein Beschwörer folgt dieser Regel, die
anderen sind fremde Spieler mit eigener Rotation. Gemessen mit `searing_light_coverage.py`
(Abschnitt „V8"), drei Beschwörer, über alle Reihenfolgen gemittelt, wer bei gleichzeitiger
Gelegenheit zuerst zündet. Zwischen den Demis laufen die drei Primals in der voreingestellten
Reihenfolge Titan, Garuda, Ifrit; ausgewichen wird in den Titan-Block. „V2" ist die Regel ohne
Ausweichklausel (jede große Beschwörung mit zweitem Beschwörer), „V8" die gebaute mit ihr; „V8 (Plugin)"
ist das Buch, das `SummonerRotation` führt, „V8 (Modellbuch)" das Buch, aus dem die Regel hergeleitet ist.
Alle Beschwörer beginnen mit freier Ladung; dort liefert die gebaute Bedingung für Bahamut und Phoenix
(`BurstPhaseHeldByAnother`) dieselben Werte wie ein Fenster, das jede große Beschwörung öffnet.

**Gegenspieler, die nur Solar nutzen** — Bahamut und Phoenix bleiben frei, die Klausel greift nie:

| Lage | nur Solar | V2 | V8 (Plugin) | V8 (Modellbuch) |
|---|---|---|---|---|
| synchroner Pull | 26,4 % | 46,1 % | 46,1 % | 46,1 % |
| halb versetzt | 44,4 % | 44,4 % | 44,4 % | 44,4 % |
| voll versetzt | 59,4 % | 59,4 % | 59,4 % | 59,4 % |

**Gegenspieler, die jede Phasenart belegen** — die Lage, für die Punkt 6 gemacht ist:

| Lage | nur Solar | V2 | **V8 (Plugin)** | V8 (Modellbuch) |
|---|---|---|---|---|
| synchroner Pull | 47,6 % | 47,6 % | **53,6 %** | 57,1 % |
| halb versetzt | 44,4 % | 44,4 % | 44,4 % | 44,4 % |
| voll versetzt | 59,4 % | 59,4 % | 59,4 % | 59,4 % |

(Bei vier und fünf Beschwörern liegt V8 im Plugin bei 56,3 und 56,6 %, das Modellbuch bei 57,7 und
57,9 %; bei zwei greift die Klausel mangels Belegung nicht.)

**V8 ist nirgends schlechter als V2** und in der einen Lage, für die seine Klausel gebaut ist, um sechs
Prozentpunkte besser. Das ist die Bedingung, die eine Anpassung erfüllen muss — sie darf keine Lage
verschlechtern, um eine andere zu gewinnen; der Selbsttest des Modells hält sie für das Buch des
Plugins fest. **Sobald die Rotationen auseinanderlaufen, ist schon die reine Solar-Regel optimal** — jeder
Beschwörer setzt seinen Buff in seine stärkste Phase, und die Streuung schließt die Lücken von selbst.
Alle Unterschiede entstehen im synchronen Fall.

**Der Abstand zwischen Plugin und Modellbuch ist gemessen und zerlegt:**

| Unterschied | Wirkung bei drei Beschwörern | Stand |
|---|---|---|
| Bahamut und Phoenix als ein Paar buchen | +3,2 Punkte | gebaut |
| Ausweichen nur auf einen vollständig abgelaufenen Buff | +1,4 Punkte | gebaut |
| Beim Betreten der Phase buchen statt während des ganzen Fensters | Beobachtung über das ganze Fenster **kostet** 2,7 Punkte | Plugin bucht beim Betreten |
| Keine Rücksetzung, wenn eine Phase ohne fremden Buff betreten wird | +2,1 Punkte | nicht übernommen: Die Rücksetzung ist die Selbstheilung ohne Uhr — wer ausfällt, gibt seine Phase beim nächsten Durchgang frei |

Ohne die beiden gebauten Punkte erreichte das Plugin 49,0 % — anderthalb Punkte über V2. Das Modellbuch
führt je Phasenart den zuletzt beobachteten fremden Zünder samt Zeitstempel und lässt den Eintrag nach
Wiederholzeit plus Nachfrist verfallen; das Plugin bleibt beim Merker ohne Uhr und Urheber (Begründung
unter „Das Phasenbuch").

**Wird die eigene Ladung mitten im Zyklus frei, entscheidet die Bedingung für Bahamut und Phoenix.**
Gemessen im Abschnitt „Own charge free mid-cycle" (eigene Ladung nach 30 oder 65 s frei, die der anderen
sofort; 20-Minuten-Kampf; 12.10.2026). „Weit" öffnet mit zweitem Beschwörer jede große Beschwörung, „eng"
ist die gebaute:

| Lage | weit | eng (gebaut) |
|---|---|---|
| zwei Beschwörer, der andere zündet nie, Ladung nach 65 s | 18,1 % | 23,6 % |
| zwei Beschwörer, der andere bei Solar oder in jeder Demi, halb versetzt, Ladung nach 65 s | 30,0 % | 35,5 % |
| drei Beschwörer, Gegenspieler in jeder Demi, synchron | 51,7 und 51,0 % | gleich |
| drei Beschwörer, Gegenspieler bei Solar oder in jeder Demi, halb versetzt, Ladung nach 30 s | 42,2 % | 42,0 % |

Die enge Fassung gewinnt bis zu 5,5 Punkte, wo kein anderer Solar hält: Die weite zündet die frei
gewordene Ladung in Bahamut oder Phoenix und bleibt für den Rest des Kampfes dort. Hält ein anderer Solar,
sind beide gleich. **Der einzige Verlust (0,2 Punkte) hängt an der Kampflänge, nicht an der Regel:** Das
einmalige Warten bis Solar verschiebt den eigenen Takt um bis zu 60 s, und ob dabei am Ende eine Zündung
entfällt, hängt davon ab, wo das Ende liegt. In derselben Lage gewinnt die enge Fassung bei 19, 20,5 und
21 Minuten 2,0 Punkte und verliert bei 19,5 und 20 Minuten 0,2 (gemessen 12.10.2026). Entschieden ist die
Fassung durch seine Vorgabe — Punkte 2 bis 4 rücken erst weiter, wenn ein anderer zuvorgekommen ist —; das
Modell zeigt, dass sie dafür nichts Messbares hergibt. Der Selbsttest hält fest, dass keine Fassung unter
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

Aus `.github/scripts/audit/searing_light_coverage.py`, das die Regeln durchrechnet: 20 s Wirkung, 120 s
Wiederholzeit ab Zündung, Überschreiben statt Stapeln, Beschwörungen 15 s alle 60 s in der Reihenfolge
Solar, Bahamut, Solar, Phoenix, und die Sperre, die fünf Sekunden vor Buff-Ende öffnet. Gemessen wird der
Anteil der Kampfzeit mit laufendem Buff. Die Spalte „Obergrenze" ist, was die Ladungen überhaupt hergeben:
*n* × 20 s je 120 s. V4 und V7 sind ausgeschlossene Regeln („Ausgeschlossen“).

**Synchrone Rotationen — der saubere Pull:**

| Beschwörer | nur Solar | V2 | V4 | V7 | Obergrenze |
|---|---|---|---|---|---|
| 1 | 17 % | 17 % | 17 % | 17 % | 17 % |
| 2 | 17 % | 33 % | 29 % | 33 % | 33 % |
| 3 | 17 % | 33 % | 42 % | 50 % | 50 % |
| 4 | 17 % | 33 % | 54 % | 66 % | 67 % |
| 5 | 17 % | 33 % | 67 % | 83 % | 83 % |

**Voll auseinandergelaufene Rotationen:**

| Beschwörer | nur Solar | V2 | V4 | V7 | Obergrenze |
|---|---|---|---|---|---|
| 1 | 17 % | 17 % | 17 % | 17 % | 17 % |
| 2 | 33 % | 33 % | 33 % | 33 % | 33 % |
| 3 | 50 % | 50 % | 50 % | 50 % | 50 % |
| 4 | 66 % | 66 % | 66 % | 66 % | 67 % |
| 5 | 67 % | 67 % | 67 % | 67 % | 83 % |

**Versatz hilft nur der reinen Solar-Regel.** In der zweiten Tabelle liegen alle Regeln gleichauf. Wo die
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
Versatz die Abdeckung allein von 17 % auf 67 %.

**Mehr Beschwörer heißt nicht immer mehr Abdeckung.** Außerhalb des regulären Bereichs liefert V2 bei
halbem Versatz mit sieben Beschwörern 84 % und mit acht 83 %, und V5 bricht im synchronen Fall bei sieben von 99 % auf 46 %
ein — gierige Zuteilung: Wer zuerst in einem Fenster steht, zündet, und kann jemandem zuvorkommen, dessen
Wiederholzeit eine spätere Lücke gedeckt hätte. Für die Entscheidung ohne Belang; der Selbsttest des
Skripts verlangt deshalb keine Monotonie zwischen Beschwörerzahl und Abdeckung.

### Abdeckung ist nicht Schaden — die Gegenprobe

Raidverstärkungen und Abklingzeiten der ganzen Gruppe sind auf das Burst-Fenster gebündelt, sodass dort ein
Anteil des Schadens liegt, der weit über dem Anteil an der Zeit liegt. Eine Regel, die viel Abdeckung an
den falschen Stellen erzeugt, wäre deshalb möglicherweise schlechter als eine, die wenig Abdeckung genau
im Burst liefert.

**Gemessen ist sie es nicht.** Geprüft an V7, der ausgeschlossenen Regel mit der meisten Buffzeit außerhalb
des Bursts, also am strengsten Fall; für V8 in der Fassung des Plugins hält der Selbsttest dieselbe
Invariante fest. Das Modell gewichtet jede Sekunde mit der Schadensdichte. Wie hoch der Burst-Anteil
tatsächlich ist, hängt von der Gruppenzusammensetzung ab und ist aus diesem Repository nicht zu klären —
deshalb steht er als Parameter. Die Spalte „bestmöglich" ist die optimale Platzierung derselben Ladungen:
erst das Burst-Fenster, dann der Rest.

**Burst-Anteil 30 % (die mittlere der geprüften Annahmen):**

| Beschwörer | nur Solar | V2 | V7 | bestmöglich |
|---|---|---|---|---|
| 1 | 30 % | 30 % | 30 % | 30 % |
| 2 | 30 % | 44 % | 44 % | 44 % |
| 3 | 30 % | 44 % | 58 % | 58 % |
| 4 | 30 % | 44 % | 71 % | 72 % |
| 5 | 30 % | 44 % | 85 % | 86 % |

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
der Zwischenphase denselben Anteil eines viel kleineren Schadens. Bei jeder Regel, jeder Beschwörerzahl und
jeder Versatzstufe bleibt sie bei 99 bis 100 Prozent — **es wandert nichts aus dem Burst heraus**, weil die
Ladung, die den Burst deckt, dauerhaft an ihn gebunden bleibt. Damit gilt seine Folgerung: Sekunden zählen
hier genauso wie Schaden, solange der Burst gedeckt bleibt; der Selbsttest hält fest, dass keine
Erweiterung die Burst-Abdeckung senkt.

**Zwei Eigenschaften der Messung tragen das, und beide stehen als Invariante im Selbsttest:** Steht die
Burst-Abdeckung durchgehend auf 0 %, ist 0 nicht kleiner als 0, und der Vergleich bliebe still — der
Selbsttest verlangt deshalb zusätzlich, dass ein einzelner Beschwörer seinen eigenen Burst tatsächlich
deckt. Und die Toleranz ist begründet gesetzt: Der einzige gemessene Rückgang — 0,8 Prozentpunkte bei zwei
Beschwörern — schrumpft mit zehnfach feinerem Zeitraster auf 0,14; er skaliert mit der Rasterweite und ist
Diskretisierung, kein Verlust.

**Phasen ohne Ziel sind keine Modellgrenze.** Eine Ladung auf einen Abschnitt ohne Gegner wäre reiner
Verlust, aber der Pfad gibt das nicht her: `AttackAbility` wird in `CustomRotation.Ability` nur unter
`HasHostilesInRange` aufgerufen.

## Ausgeschlossen

- **V4 — Zündung ganz von der Beschwörung lösen** (zünden, sobald kein Buff steht, die eigene Wiederholzeit
  frei ist und ein Ziel im Kampf vorliegt; nach diesem Ansatz jenseits der Beschwörungsfenster hat der
  Auftraggeber ausdrücklich gefragt). Im synchronen Fall die höchste Abdeckung erst bei vielen Beschwörern
  (100 % bei acht gegen 33 % mit V2), bei auseinandergelaufenen Rotationen fast gleichauf. **Im
  tatsächlichen Nutzungsprofil schlechter:** Bei zwei Beschwörern synchron 29 % gegen 33 % — es zündet
  früher und bringt die Wiederholzeiten in eine ungünstigere Lage; bei einem Beschwörer verliert es die
  Bündelung mit dem stärksten eigenen Fenster. Es gewinnt erst ab drei, deutlich erst ab sechs Beschwörern —
  Gruppen, die es im Spiel praktisch nicht gibt. Spielt er je in einer Gruppe mit sechs oder mehr
  Beschwörern, liegen die Zahlen hier vor.
- **V7 — außerhalb eines Fensters zünden, sobald der Buff abgelaufen ist, ohne Buchführung.** In Sekunden
  trifft es beim synchronen Pull die Obergrenze; im eigenen Schaden gewinnt es eine Lage und verliert zwei:
  gegen Gegenspieler, die jede Phase belegen, vorn, gegen Gegenspieler auf Solar und bei zwei Beschwörern
  auf derselben Regel mit vollem Versatz unter V2 — es gibt die eigene Burstphase auf, ohne dass eine
  Kollision vorliegt. V8 entscheidet dasselbe Ausweichen aus der Lage statt blind; beides nebeneinander
  hieße, dass die blinde Bedingung die überlegte jedes Mal überholt. Aus V7 übernommen ist die Bedingung
  „vollständig abgelaufen".
- **V5 und V6 — Buch über die Wiederholzeiten der anderen**, mit Zurückstehen, wenn ein anderer die Lücke
  decken könnte (V6 mit Verfallsdatum). Die Information ist verfügbar (`IStatus.SourceId`), beantwortet
  aber keine Frage, die für die eigene Entscheidung zählt: Ein anderer Beschwörer kann ohnehin nicht zünden,
  bevor seine Wiederholzeit frei ist; kann er, zündet er, und die Sperre verhindert die Verschwendung. Im
  maßgeblichen Bereich liefern beide dieselben Werte wie die Fassung ohne Buch. Bei einem dreiminütigen
  Ausfall eines Beschwörers kostet das Buch ohne Verfallsdatum bei drei bis fünf Beschwörern die Hälfte,
  bei zwei nichts (synchroner Pull, über die drei Minuten: 11, 11, 22, 33 % gegen 11, 22, 44, 66 % bei zwei bis fünf
  Beschwörern): Wer Buch führt, hält seine Ladung zurück, weil der Ausgefallene
  „dran" wäre, und der zündet nie. Das Verfallsdatum heilt nur diesen selbst verursachten Schaden. Bei
  sieben und acht Beschwörern fällt V5 im synchronen Fall auf 46 % gegen 100 % mit V7. Ebenso ausgeschlossen ist das Buchen schon
  beim ersten Zuvorkommen: Es gab Phasen auf, die niemand hielt — bei fünf Beschwörern und vollem Versatz
  53 gegen 78 Prozent nach einer früheren Fassung des Modells; das heutige Skript gibt diese Variante nicht mehr aus,
  die Zahl ist am heutigen Stand unbelegt.
- **Einem Beschwörer, der in der Gruppe steht, aber nie zündet, die stärkste Phase überlassen.** Gemessen
  beim synchronen Pull ein Prozentpunkt Gewinn, bei halbem Versatz zwei Punkte Verlust: Die Regel kann
  „durch mich blockiert" nicht von „diesen Zyklus still" trennen.
- **`BahamutBurst` der Basisklasse statt des eigenen Zündausdrucks.** Die kleinste Textänderung, aber mit
  zweiter Verhaltensänderung: `BahamutBurst` ist an `CanBurst` gebunden, also an `AutoStatus.Burst`, der nur
  gesetzt ist, wenn der Nutzer den Burst-Befehl gibt oder `Service.Config.AutoBurst` an ist
  (`StatusFromCmdOrCondition` in `StateUpdater.cs`); `burstInSolar` prüft das nicht. `SMN_Reborn` benutzt
  `BahamutBurst` nicht.
- **Nullvariante (nur Solar).** Für einen Beschwörer nur bei 2,50 s GCD richtig, weil Buff und Solar dort
  zusammenfallen; bei schnellerem GCD läuft Solar dem Buff davon, und die gebaute Regel zündet dann außerhalb von
  Solar („Sol-Bahamut läuft dem Buff davon“, „„Bei Abklingzeit" nur, wo Gruppen-Buffs kommen“). Mit weiteren
  Beschwörern bleibt die Ladung bei Solar, solange keiner von ihnen Solar hält. Als feste
  Regel ab zwei nicht tragfähig, weil zwei Beschwörer in einer Gruppe gewöhnlich sind und die Ladungen dann
  kollidieren.
- **Jede große Beschwörung öffnet mit zweitem Beschwörer das Zündfenster, ohne Beobachtung** (die weite
  Fassung). Wo alle mit freier Ladung beginnen, gleich; wird die eigene Ladung mitten im Zyklus frei, ohne
  dass ein anderer Solar hält, bis zu 5,5 Punkte weniger, weil sie dann für den Rest des Kampfes in Bahamut
  und Phoenix bleibt (Tabelle unter „Gemessen"). Sie rückte zudem weiter, ohne dass jemand zuvorgekommen
  ist, was Punkt 2 seiner Vorgabe nicht vorsieht.
- **Upstreams Schalter „Restrict Searing Light with (Solar) Bahamut" und „Opener/Burst open window"** (33cd2a99b,
  29.10.2026). Der erste gibt Searing Light frei, sobald es bereit ist; der zweite hält es in der Variante „Balance"
  die ersten 5 s des Kampfes zurück, damit es mit den Buffs der Gruppe fällt, die meist nach zwei GCDs kommen. Beides
  richtet Searing Light nach den anderen aus – eine Annahme über sie, die nach seiner Spielweise kein tragender Grund
  ist; die Bindung an die Lage ist seine Vorgabe (Abschnitt „Seine Vorgabe"). „On cooldown" fällt für einen
  Beschwörer nur bei 2,50 s GCD mit dem Solar-Fenster zusammen; darunter gilt „Sol-Bahamut läuft dem Buff davon"
  (A957). Die 5 s sind zudem ein fester Wert ohne Herleitung. Übernommen
  sind aus demselben Commit Energy Drain unter dem eigenen Searing Light – außerhalb einer Demi wirkt das nur auf einen
  sterbenden Boss – und Ruin IV in der Ifrit-Phase (Konzept 14, „Beschwörer").
- **Das Solar-Fenster nur beim Betreten beobachten**, wie das Phasenbuch bucht. Ein fremder Buff, der einen
  Augenblick nach dem Betreten fällt, bliebe ungesehen; im synchronen Pull kostete das im Modell bis zu zehn
  Punkte.
- **Addle hinter Searing Light zurücktreten lassen**, solange er vor dem Castende des Gegners liegt (sein
  Hinweis: sein Wert hängt nur daran, dass er vor dem Treffer steht). Nicht gebaut: Es beträfe nur den
  seltenen Fall, dass beide Plätze hinter der Beschwörung belegt sind, und gewönne dort 15 bis 23 Potenz;
  dafür bräuchte die Verteidigungsregel das Castende als Bedingung.

## Grenzen

**Am Quelltext belegt:** die Kette von der Zündbedingung über die Aktionseinstellung und die Sperrlogik bis
zu den Vorgabewerten und der Filterung nach Statusquelle.

**Am offiziellen Job-Guide belegt** (02.10.2026): Searing Light +5 % für 20 s, 120 s Abklingzeit, und es
gewährt Ruby's Glimmer für 30 s bei der eigenen Ausführung; die großen Beschwörungen haben 60 s Abklingzeit.
Die gemeinsame Abklingzeit und der GCD der Beschwörungen stehen in der Action-Tabelle (xivapi). Die
Reihenfolge Solar Bahamut, dann Bahamut oder Phoenix im Wechsel, nennt The Balance. Dass ein zweiter Searing
Light überschreibt statt zu stapeln, ist die Angabe des Auftraggebers; eine schriftliche Quelle dafür ist
nicht gefunden.

**Die Abdeckungszahlen sind eine Messung am Modell, keine am Spiel**
(`.github/scripts/audit/searing_light_coverage.py`, mit Selbsttest; in der CI, sobald sich das Skript ändert, A323). Das Modell:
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
- rechnet mit 2,50 s GCD und einer Demi alle 60 s. Den Lauf der Demi gegen den Buff bei schnellerem GCD bildet es
  nicht ab; für diese Lage sind die Abdeckungs- und Schadenszahlen nicht belegt.

**Der Burst-Anteil ist eine Annahme;** der Schaden außerhalb des Bursts ist als gleichmäßig modelliert, was
er nicht ist — die Beschwörungsfenster sind selbst Spitzen (das Zwei- bis Zweieinhalbfache eines gleich
langen Primalfensters). Weil die Regel gerade diese Fenster mit abdeckt, wird ihr Vorsprung unterschätzt,
nicht überschätzt.

**Ob das Modell auch die Streckung der Minderung rechnen kann,** beantwortet Konzept 08, „Was ein Baustein
mehrfach trägt“.

## Offene Punkte

Sie stehen in `TODO.md`, dort je Eintrag mit **Konzept:** auf dieses Dokument gekennzeichnet;
`.github/scripts/audit/check_concept_links.py` listet sie je Konzept.
