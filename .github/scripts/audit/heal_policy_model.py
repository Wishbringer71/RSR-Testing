#!/usr/bin/env python3
"""When a healer heals: fixed thresholds, or what the fight shows (concept 18, "Heilung"; concept 07; A470).

Not a code scanner - a model calculator, in a closed loop. The question: can the healing
thresholds - when healing starts, how far apart the members may be for an area heal, when an ability and when a spell
heals - give way to what RSR measures in the fight, so that little is overhealed, nobody comes into real danger, and
everybody stays at or just under full health, where natural regeneration also works.

Measured in ACT logs, not assumed (White Mage, 8- and 24-player content; A470):
  natural regeneration in combat  1.0 % of a member's maximum HP per 3-s tick (line 39, pairs 3 s apart with nothing
                                  else on the member between; median of 166, 29, 611 and 72 pairs; 10 % out of combat)
  overheal of the heals           Afflatus Solace and Tetragrammaton about 8 %, Cure II 18 %, Medica III 0-35 %,
                                  Medica II 48 %; Afflatus Rapture 62-67 % and Assize 84-97 % - Rapture spent at the
                                  lily cap, Assize a damage ability on its recast: both fall whatever the party needs

ASSUMPTIONS, not from a source: one GCD of 2.5 s, a heal spell lands 1.8 s after it starts; amounts in units of a
damage dealer's maximum HP - a spell heal 0.30 (Cure II; the measured heals of 800 potency, Afflatus Solace and Cure II, gave a
median of 31 % of the target's maximum HP over 49 heals), an area spell 0.17 to everyone, an instant heal 0.28 every
60 s and one of 0.18 on two charges of 30 s, an instant area heal 0.15 every 60 s, a lily every 20 s up to three,
spent on an instant spell of 0.30 or 0.15 to everyone; a tank holds 1.55 of that, a healer 0.95; no critical heals;
the amounts known from the first cast (in the plugin the smallest full heal is measured per area, from the first
landing on). Each fight's damage is drawn at random per seed (scenarios below); a member who dies stays dead. A
tankbuster comes at the size it has after the tank's own mitigation, which the model does not play; the healer's help
ahead of it (TankbusterHelp: a barrier or heal when the hit would leave the tank under the single spell threshold) is
modelled as an instant single heal, else a spell, for every rule alike.

Rules compared (each healer of the party follows the same one; the co-healer of a full party follows THRESH in the
second set, since other players' behaviour is never a carrying reason):
  YIELD    the plugin: THRESH, and where only the single spell is called for, the area spell in its place when nobody
           stands in the critical class, it restores more over the party than the single spell on its target, and it lifts
           that target over the single threshold (concept 07, "Die Fläche statt der Einzelheilung, wo sie mehr heilt")
  THRESH   the plugin without that rule, at its defaults: the four flags at 70/65 % (single) and 75/65 % (area), each on the
           health forecast for the heal's landing (party_ttk_model.Forecaster, ANCHOR); the area flag on the lowest
           four when more than four members, average under the threshold and spread under 25 %, or three members under
           the single threshold; heal target the lowest forecast under the heal's own ratio of 80 %; the heal ahead of
           an announced area hit when it would leave a member who is not full at or under 15 %, with one share for the
           whole party as the plugin reads it; a lily at the cap goes on the area spell first, as the White Mage does
  THRESHHI THRESH with every threshold 10 points higher; THRESHHI2 20 points higher
  AREAFULL THRESH, but the spread for the area flag replaced by the measured amounts: the area heal where it heals more
           of what is missing than the single heal would on the member who lacks most
  CAPLILY  THRESH, but the lily at the cap goes where it heals most: the single spell on the member who lacks most
           when that heals more than the area spell over everyone in reach - a choice by measured amount and deficit
  CAPALL   CAPLILY, and every instant single heal whose charges are all ready goes on the member who lacks most where
           it lands fully - a free heal by deficit and measured amount, the threshold not asked
  NEARFREE CAPALL for any ready instant, and lilies wherever they land fully - the free means topping up, spells by
           THRESH
  NEAR     topping up taken literally: a heal goes wherever it lands fully - the instant ones first, then the
           spells -, on top of THRESH
  LEARN    THRESH, but the single start learned in the fight: the largest hit each member has taken so far plus the
           critical line of 15 %, the defaults until his first hit
  DANGER   heals only where the forecast falls under 30 % or the announced hit would leave a member under it; the lily
           at the cap as THRESH

Measured per rule over the random fights of each scenario: deaths per 100 fights and their paired difference to THRESH with
its standard error, member-seconds under 30 %, heal spells per fight (each one a damage GCD lost; a lily spell is not,
Afflatus Misery pays it back), overheal as a share of all healing, and natural regeneration used as a share of what full
health had cost. Without an argument 80 fights per scenario, with --rules 6000: 300 fights are too few - the standard
error of the deaths is then more than four times as large.

Result of --rules (31.12.2026; the figures are in concept 18, "Heilung"): no rule beats THRESH in every scenario at the same
price. NEAR is as safe as THRESHHI2 for 0.5 to 2 spells less a fight and up to 6 points less overheal
(the dungeon apart, 12 more). LEARN is safer in
the raid and more dangerous in the light party; DANGER loses members in every scenario but the dungeon; NEARFREE is safer
than THRESH and costs 1 to 3 spells more outside the dungeon; AREAFULL and CAPLILY stay within noise;
CAPALL on top of YIELD saves 1.2 of 74 members with partial hits (error 0.5, 24000 fights) and nothing elsewhere. YIELD
is safer than THRESH wherever members die and saves 0.4 to 2.7 spells a fight outside the dungeon, where it costs 0.2, so
the plugin carries it.

Two scenarios ("... measured") draw the unannounced hits as often, as wide and as large as they come in the logs (MEASURED);
the others stress the rules with more of them. Result (01.01.2027, 6000 fights): the order of the rules stays. There is no
knee above which higher thresholds save nobody: all four 5 points lower lose 0.6 members more per 100 fights in the light
party, 5 to 10 points higher save 0.2 to 0.3 there and 0.8 to 1.5 in the raid, at 320 to 525 heal spells a life - the
defaults stay, weighed in concept 18. The cap, the skipped samples, the grounds, the shorter lead and the constants judge
as they do in the other scenarios.

The comparisons below each move one mechanism of the rule the plugin follows (PLUGIN), 6000 fights per scenario, calculated
31.12.2026; the figures are in concept 08.

--sample-cap compares, on the same seeds, the plugin's correction of the forecast with the variant that counts one sample
at most up to the factor's upper limit before smoothing. One large hit then no longer sets the factor to its limit, and
the forecast warns less often after it. Result: the cap costs members with partial hits (+2.0) and in the light party
(+0.6) and saves 0.2 to 3.9 heal spells a fight; the plugin keeps the uncapped sample.

--lead compares how far ahead of the free GCD a heal spell reads the health: a full GCD as the plugin does, the cast of the
spell, or nothing for a lily - and the cast with both spell thresholds a little higher. Result: the shorter look-ahead
saves spells and costs members wherever members die; at the same number of spells neither is better in every scenario. A
healer decides once per GCD, so the full GCD is the time to his next decision (concept 08, A1307).

--constants moves each constant of the forecast and its correction below and above its value, and the spell thresholds
beside them. Every constant that warns earlier costs spells, and so do higher thresholds, so a constant is worth changing
only below their curve. Result: none is (concept 08, A1311).

--full-samples compares counting the seconds at full health, as the plugin does, with skipping them, at the same and at
higher spell thresholds. Skipped, the fall after a stretch at full health is measured from an old level just below full,
over all that time, and looks many times too slow. Result: skipping them loses 88 instead of 76
members per 100 fights with partial hits and saves 0.2 to 4.9 spells a fight.

--grounds compares the forecast on every fall with the forecast on grounds alone, as the plugin reads it: the falls repeat
within two GCDs, or one more hit of the largest size a member of the same class took in the last 30 s would leave him at
the threshold of the heal that asks or under it. Beside them stand lower spell thresholds, as a rule that saves spells is
worth its price only against them, a lower line, the spells' line for abilities too ("one line"), and the second ground
ending with the member's own last fall ("fresh"). Its scenarios include large hits without a cast bar on one member, which
no other scenario has: there a healed member lives and a held one dies. Result: a fifth of the heal spells less in the
dungeon, at most 0.1 a fight elsewhere, no members lost beyond noise; a line at 40 % loses 9.4 members per 100 fights with
the large hits, an end 5 s after the last fall 2.2 there and 3.8 with partial hits (concept 08, A1574, A1669).

--ability-line compares the abilities' own line with the spells' line at thresholds far apart, 90/65 and 75/50 % for
abilities and spells, 4000 fights. Beside them stand ability thresholds 3 points higher. Result: no difference at 90/65 %;
at 75/50 % 4.8 members fewer lost with the large hits, noise elsewhere.

--barrier-healers compares YIELD with THRESH at the spells of the Sage (Diagnosis 450, Prognosis 300) and the Scholar
(Adloquium 300, Concitation 200; and with their barriers of 180 % counted as healing), in proportion to the 800 potency of
SPELL and without lilies. The barrier scales both of the Scholar's spells alike, so the two runs bracket him.

Usage: python3 .github/scripts/audit/heal_policy_model.py [--self-test | --rules | --sample-cap | --lead | --constants |
       --full-samples | --barrier-healers | --grounds [scenario ...] | --ability-line [scenario ...]]
"""
import multiprocessing
import random
import sys

DT = 0.5
GCD = 2.5
CAST = 1.8
ANIM = 0.7
REGEN = 0.01
REGEN_TICK = 3.0
HISTORY = 240
SINCE_START = 2.5
SINCE_WINDOW = 5
# ScoreTtkForecast's correction factor: its bounds, and the share of the old factor against one part of the new sample.
FACTOR_LOW = 0.25
FACTOR_HIGH = 4.0
FACTOR_KEEP = 3
# The rejected variant: one sample counts at most up to the factor's upper limit before smoothing.
SAMPLE_CAP = False
# Whether seconds at full health count: the fall then starts where the member last stood full (A1543).
FULL_SAMPLES = True
# The forecast acts only on grounds (FallGrounds.Count): "both" as the plugin, "none" without that rule, "repeat" with
# repeated falls alone. Without a line of its own the second ground reads the spell threshold.
GROUNDS = "both"
GROUND_LINE = None
# The line for an ability's forecast: "OWN" the highest threshold of the abilities as the plugin, None the spells' line.
GROUND_LINE_ABILITY = "OWN"
GROUND_MEMORY = 30
# The rejected variant: how long after the member's own last fall the second ground counts; None is the plugin.
GROUND_FRESH = None
# How far ahead of the free GCD a heal spell reads the health: "GCD" as the plugin (GetHealLeadTime), "CAST" the cast of
# the spell, "OWN" the cast of the heal that goes, nothing for a lily.
SPELL_LEAD = "GCD"

SPELL = 0.30
AREA_SPELL = 0.17
INSTANT_1 = (0.28, 60.0, 1)
INSTANT_2 = (0.18, 30.0, 2)
AREA_INSTANT = (0.15, 60.0, 1)
LILY_SINGLE = 0.30
LILY_AREA = 0.15
LILY_EVERY = 20.0
LILY_CAP = 3

T_SINGLE_ABILITY = 0.70
T_SINGLE_SPELL = 0.65
T_AREA_ABILITY = 0.75
T_AREA_SPELL = 0.65
SPREAD = 0.25
AUTO_HEAL_RATIO = 0.80
LIGHT_PARTY = 4
DANGER_LINE = 0.30
CRITICAL = 0.15

TANK_MAX = 1.55
HEALER_MAX = 0.95

# The rule the plugin follows: the reference of every comparison of a single mechanism.
PLUGIN = "YIELD"

RULES = ["THRESH", "YIELD", "THRESHHI", "THRESHHI2", "AREAFULL", "CAPLILY", "CAPALL", "NEARFREE", "NEAR", "LEARN", "DANGER"]


class Forecaster:
    """ComputeTTK's anchored fall (ANCHOR in party_ttk_model.py) and ScoreTtkForecast's correction, kept incrementally:
    within one fight of at most HISTORY seconds no sample leaves the window, so the anchor only moves forward."""

    def __init__(self, group=None):
        # The falls of every member of the same class, shared by them: (second, share of health).
        self.group = [] if group is None else group
        self.falls = (-HISTORY, -HISTORY)
        self.at = 0
        self.anchor = None
        self.recent = []
        self.bias = 1.0
        self.last = None
        self.ttk = float("nan")

    def sample(self, t, ratio):
        self.at = t
        if self.last is not None and ratio < self.last[0] - 1e-9:
            self.falls = (self.falls[1], t)
            self.group.append((t, self.last[0] - ratio))
        if FULL_SAMPLES or ratio != 1.0:
            if self.anchor is None or ratio >= self.anchor[1]:
                self.anchor = (t, ratio)
                if FULL_SAMPLES:
                    self.recent = []
            self.recent.append(ratio)
            self.recent = self.recent[-SINCE_WINDOW:]
        rate = float("nan")
        if self.anchor is not None and t - self.anchor[0] >= SINCE_START and self.recent:
            diff = self.anchor[1] - sum(self.recent) / len(self.recent)
            if diff > 0:
                rate = diff / (t - self.anchor[0])
        ttk = ratio / rate if rate == rate and rate > 0 else float("nan")
        if self.last is not None:
            l_ratio, l_ttk = self.last
            fall = l_ratio - ratio
            if l_ttk == l_ttk and l_ttk > 0 and fall > 0:
                expected = l_ratio / l_ttk
                score = fall / expected
                if SAMPLE_CAP:
                    score = min(FACTOR_HIGH, score)
                self.bias = min(FACTOR_HIGH, max(FACTOR_LOW, (self.bias * FACTOR_KEEP + score) / (FACTOR_KEEP + 1)))
        self.last = (ratio, ttk)
        self.ttk = ttk / self.bias if ttk == ttk else ttk

    def grounds(self, ratio, ability=False):
        """FallGrounds.Count: the falls go on, or one more of the largest size seen lately would leave him to be healed."""
        if GROUNDS == "none":
            return True
        before, last = self.falls
        if last - before <= 2 * GCD and self.at - last <= 2 * GCD:
            return True
        if GROUND_FRESH is not None and self.at - last > GROUND_FRESH:
            return False
        largest = max((fall for t, fall in self.group if t > self.at - GROUND_MEMORY), default=0.0)
        line = max(T_SINGLE_ABILITY, T_AREA_ABILITY) if ability and GROUND_LINE_ABILITY == "OWN" else max(T_SINGLE_SPELL, T_AREA_SPELL)
        return GROUNDS == "both" and ratio - largest <= (line if GROUND_LINE is None else GROUND_LINE)

    def forecast(self, ratio, lead, ability=False):
        if not (self.ttk == self.ttk) or self.ttk <= 0 or not self.grounds(ratio, ability):
            return ratio
        return ratio * max(0.0, 1.0 - lead / self.ttk)


class Member:
    def __init__(self, role, falls=None):
        self.role = role
        self.max = TANK_MAX if role == "T" else HEALER_MAX if role == "H" else 1.0
        self.hp = 1.0
        self.alive = True
        self.f = Forecaster(falls)
        self.largest = 0.0

    def deficit(self):
        return (1.0 - self.hp) * self.max if self.alive else 0.0


class Stats:
    def __init__(self):
        self.deaths = 0
        self.below = 0.0
        self.spells = 0
        self.gross = 0.0
        self.over = 0.0
        self.regen_used = 0.0
        self.regen_possible = 0.0
        self.dead_roles = {}


def apply_heal(stats, member, amount):
    if not member.alive:
        return
    need = member.deficit()
    stats.gross += amount
    stats.over += max(0.0, amount - need)
    member.hp = min(1.0, member.hp + amount / member.max)


class Healer:
    def __init__(self, me, rule):
        self.me = me
        self.rule = rule
        self.next_gcd = 0.0
        self.ogcd_free = 0.0
        self.charges = {"i1": INSTANT_1[2], "i2": INSTANT_2[2], "ia": AREA_INSTANT[2]}
        self.recharge = {"i1": None, "i2": None, "ia": None}
        self.lily = 0
        self.lily_at = LILY_EVERY

    def tick_resources(self, t):
        for key, (_, recast, cap) in (("i1", INSTANT_1), ("i2", INSTANT_2), ("ia", AREA_INSTANT)):
            if self.recharge[key] is not None and t >= self.recharge[key]:
                self.charges[key] += 1
                self.recharge[key] = t + recast if self.charges[key] < cap else None
        if t >= self.lily_at:
            self.lily = min(LILY_CAP, self.lily + 1)
            self.lily_at += LILY_EVERY

    def spend(self, key, t):
        recast, cap = {"i1": INSTANT_1, "i2": INSTANT_2, "ia": AREA_INSTANT}[key][1:]
        if self.charges[key] == cap:
            self.recharge[key] = t + recast
        self.charges[key] -= 1


def spell_lead(healer):
    if SPELL_LEAD == "GCD":
        return GCD
    return 0.0 if SPELL_LEAD == "OWN" and healer.lily > 0 else CAST


def flags(party, healer, t, announced):
    """The four flags of StateUpdater and the heal ahead of an announced hit, at the defaults (THRESHHI: each 10 points
    higher)."""
    up = {"THRESHHI": 0.10, "THRESHHI2": 0.20}.get(healer.rule, 0.0)
    lead_spell = max(0.0, healer.next_gcd - t) + spell_lead(healer)
    living = [m for m in party if m.alive]
    fi = [m.f.forecast(m.hp, ANIM, True) for m in living]
    fs = [m.f.forecast(m.hp, lead_spell) for m in living]
    if healer.rule == "LEARN":
        # The single start learned in the fight: the largest hit each member has taken so far, plus the critical line
        # of 15 %; the defaults until his first hit.
        def line(m, normal, extra):
            return normal if m.largest == 0 else min(0.95, m.largest / m.max + CRITICAL + extra)
        sa = sum(1 for m, x in zip(living, fi) if x < line(m, T_SINGLE_ABILITY, 0.05))
        ss = sum(1 for m, x in zip(living, fs) if x < line(m, T_SINGLE_SPELL, 0.0))
    else:
        sa = sum(1 for x in fi if x < T_SINGLE_ABILITY + up)
        ss = sum(1 for x in fs if x < T_SINGLE_SPELL + up)

    def area(values, threshold, amount, single):
        if len(party) <= 2 or not values:
            return False
        group = sorted(values)[:LIGHT_PARTY] if len(party) > LIGHT_PARTY else values
        mean = sum(group) / len(group)
        if healer.rule == "AREAFULL":
            # The spread replaced by what the fight shows: the area heal where it heals more of what is missing than
            # the single heal would on the member who lacks most.
            most = max((m.deficit() for m in living), default=0.0)
            return mean < threshold and area_effective(party, amount) > min(single, most)
        spread = (sum((x - mean) ** 2 for x in group) / len(group)) ** 0.5
        return spread < SPREAD and mean < threshold

    # DataCenter.AnnouncedHitCallsForHealFirst: the hit would leave a member who is not at full health at or under
    # HealthForDyingTanks (15 %), with one share for the whole party - a cast does not tell whom it reaches.
    ahead = False
    if announced is not None:
        ahead = any(m.hp < 1.0 and m.hp - announced / m.max <= CRITICAL for m in living)
    aa = (sa > 2 and healer.rule != "AREAFULL") or ahead or area(fi, T_AREA_ABILITY + up, AREA_INSTANT[0], INSTANT_1[0])
    as_ = (ss > 2 and healer.rule != "AREAFULL") or ahead or area(fs, T_AREA_SPELL + up, AREA_SPELL, SPELL)
    return sa > 0, ss > 0, aa, as_, ahead


def area_covers_single(party, healer, target, lead):
    """The area spell restores more than the single one and lifts its target over the single threshold; a member in the
    critical class keeps the single spell."""
    single, area_amount = (LILY_SINGLE, LILY_AREA) if healer.lily > 0 else (SPELL, AREA_SPELL)
    if any(m.alive and m.f.forecast(m.hp, GCD) <= CRITICAL for m in party):
        return False
    return (area_effective(party, area_amount) > min(single, target.deficit())
            and target.f.forecast(target.hp, lead) + area_amount / target.max >= T_SINGLE_SPELL)


def heal_target(party, lead, ratio=AUTO_HEAL_RATIO, ability=False):
    best = None
    for m in party:
        if not m.alive:
            continue
        fc = m.f.forecast(m.hp, lead, ability)
        if fc >= ratio:
            continue
        # The critical class first, then the lowest forecast; at the same health healer before tank before the rest.
        key = (fc > CRITICAL, round(fc, 2), m.role != "H", m.role != "T")
        if best is None or key < best[0]:
            best = (key, m)
    return best[1] if best else None


def most_lacking(party, amount=0.0):
    living = [m for m in party if m.alive and m.deficit() >= amount]
    return max(living, key=lambda m: m.deficit()) if living else None


def area_effective(party, amount):
    return sum(min(amount, m.deficit()) for m in party if m.alive)


def act(party, healer, t, announced, buster, pending, stats):
    rule = healer.rule
    if rule != "DANGER":
        sa, ss, aa, as_, ahead = flags(party, healer, t, announced)
    else:
        lead_spell = max(0.0, healer.next_gcd - t) + spell_lead(healer)
        living = [m for m in party if m.alive]
        sa = any(m.f.forecast(m.hp, ANIM) < DANGER_LINE for m in living)
        ss = any(m.f.forecast(m.hp, lead_spell) < DANGER_LINE for m in living)
        ahead = announced is not None and any(m.hp * m.max - announced < DANGER_LINE * m.max for m in living)
        under = sum(1 for m in living if m.f.forecast(m.hp, lead_spell) < DANGER_LINE)
        aa = as_ = ahead or under > 2
    # TankbusterHelp: an announced tankbuster that would leave the tank under the single spell threshold draws help
    # from the healer - a barrier or a heal on the tank, modelled as the instant single heal, else the spell. Every rule
    # alike, DANGER included: it is a defence layer of the plugin, not a healing threshold.
    help_tank = None
    if buster is not None:
        tank, amount = buster
        if tank.alive and tank.hp - amount / tank.max < T_SINGLE_SPELL:
            help_tank = tank
    # Instants: one per animation lock, never while a spell is being cast.
    if t >= healer.ogcd_free:
        done = False
        if help_tank is not None:
            for key, spec in (("i1", INSTANT_1), ("i2", INSTANT_2)):
                if healer.charges[key] > 0:
                    healer.spend(key, t)
                    apply_heal(stats, help_tank, spec[0])
                    done = True
                    help_tank = None
                    break
        if done:
            pass
        elif aa and healer.charges["ia"] > 0:
            healer.spend("ia", t)
            for m in party:
                apply_heal(stats, m, AREA_INSTANT[0])
            done = True
        elif sa:
            for key, spec in (("i1", INSTANT_1), ("i2", INSTANT_2)):
                if healer.charges[key] > 0:
                    target = heal_target(party, ANIM, DANGER_LINE if rule == "DANGER" else AUTO_HEAL_RATIO, True)
                    if target is not None:
                        healer.spend(key, t)
                        apply_heal(stats, target, spec[0])
                        done = True
                    break
        if not done and rule in ("CAPALL", "NEARFREE", "NEAR"):
            for key, spec in (("i1", INSTANT_1), ("i2", INSTANT_2)):
                full = healer.charges[key] == spec[2]
                if healer.charges[key] > 0 and (full or rule in ("NEARFREE", "NEAR")):
                    target = most_lacking(party, spec[0])
                    if target is not None:
                        healer.spend(key, t)
                        apply_heal(stats, target, spec[0])
                        done = True
                        break
            if not done and rule in ("NEARFREE", "NEAR") and healer.charges["ia"] > 0 \
                    and area_effective(party, AREA_INSTANT[0]) >= INSTANT_2[0]:
                healer.spend("ia", t)
                for m in party:
                    apply_heal(stats, m, AREA_INSTANT[0])
                done = True
        if done:
            healer.ogcd_free = t + ANIM
    if t < healer.next_gcd:
        return
    healer.next_gcd = t + GCD
    lily_capped = healer.lily == LILY_CAP or (healer.lily == LILY_CAP - 1 and healer.lily_at - t <= 3.0)
    lead_spell = spell_lead(healer)

    def lily(single_target=None, area=False):
        healer.lily -= 1
        if area:
            for m in party:
                apply_heal(stats, m, LILY_AREA)
        else:
            apply_heal(stats, single_target, LILY_SINGLE)

    def spell(target=None, area=False):
        stats.spells += 1
        healer.ogcd_free = t + CAST
        pending.append((t + CAST, None if area else target, AREA_SPELL if area else SPELL))

    if help_tank is not None and help_tank.hp < 1.0:
        if healer.lily > 0:
            lily(help_tank)
        else:
            spell(help_tank)
        return
    if as_:
        if healer.lily > 0:
            lily(area=True)
        else:
            spell(area=True)
        return
    if ss:
        target = heal_target(party, lead_spell, DANGER_LINE if rule == "DANGER" else AUTO_HEAL_RATIO)
        if target is not None:
            wide = rule == "YIELD" and area_covers_single(party, healer, target, lead_spell)
            if healer.lily > 0:
                lily(None if wide else target, area=wide)
            else:
                spell(None if wide else target, area=wide)
            return
    if rule == "NEARFREE" and healer.lily > 0:
        target = most_lacking(party, LILY_SINGLE)
        if area_effective(party, LILY_AREA) >= LILY_SINGLE and area_effective(party, LILY_AREA) > (target.deficit() if target else 0):
            lily(area=True)
            return
        if target is not None:
            lily(target)
            return
    if rule == "NEAR":
        target = most_lacking(party, SPELL)
        if area_effective(party, AREA_SPELL) >= SPELL and area_effective(party, AREA_SPELL) > (target.deficit() if target else 0):
            if healer.lily > 0:
                lily(area=True)
            else:
                spell(area=True)
            return
        if target is not None:
            if healer.lily > 0:
                lily(target)
            else:
                spell(target)
            return
    if lily_capped and healer.lily > 0:
        if rule in ("CAPLILY", "CAPALL", "NEARFREE", "NEAR"):
            target = most_lacking(party)
            if target is not None and min(LILY_SINGLE, target.deficit()) > area_effective(party, LILY_AREA):
                lily(target)
                return
        lily(area=True)
        return
    # A damage GCD.


# Hits without a warning in the fights themselves (43 logs of 05. to 30.12.2026, 646 and 1,026 fight minutes): on party members
# other than tanks, from 15 % of their HP on and less than all of it, no enemy casting an action of that id or name within
# 10 s before and no cast of the source ended within 2.5 s. Hits per 180 s; how many events took one, two, ... members; the
# size at the shares SIZE_AT of the hits, drawn between them. Size and width were measured to be as good as independent.
SIZE_AT = (0.0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 0.95, 0.98, 1.0)
MEASURED = {
    "mixed measured": (0.93, (159, 13, 6), (0.15, 0.15, 0.16, 0.17, 0.19, 0.20, 0.23, 0.28, 0.34, 0.47, 0.52, 0.70, 0.81)),
    "raid measured": (5.52, (746, 94, 53, 37, 13, 49, 48),
                      (0.15, 0.17, 0.19, 0.20, 0.22, 0.25, 0.28, 0.33, 0.39, 0.53, 0.66, 0.79, 1.0)),
}


def measured_hits(kind, rng, seconds, others):
    """The unannounced hits of one fight as MEASURED: their starts at random, the gaps exponential."""
    hits, events_by_width, sizes = MEASURED[kind]
    widths = [min(width, len(others)) for width in range(1, len(events_by_width) + 1)]
    mean_gap = 180.0 / hits * sum(w * n for w, n in zip(widths, events_by_width)) / sum(events_by_width)
    events = []
    t = rng.expovariate(1.0 / mean_gap)
    while t < seconds:
        share = rng.random()
        part = next(i for i in range(len(SIZE_AT) - 1) if share < SIZE_AT[i + 1])
        size = sizes[part] + (sizes[part + 1] - sizes[part]) * (share - SIZE_AT[part]) / (SIZE_AT[part + 1] - SIZE_AT[part])
        events.append((t, None, rng.sample(others, rng.choices(widths, events_by_width)[0]), size))
        t += rng.expovariate(1.0 / mean_gap)
    return events


def scenario_hits(kind, rng, seconds, party):
    """Damage of one fight: a rate per member and time, and a list of (time, cast start or None when unannounced,
    targets, amount)."""
    tank = [i for i, m in enumerate(party) if m.role == "T"]
    others = [i for i, m in enumerate(party) if m.role != "T"]
    events = []
    auto = rng.uniform(0.02, 0.045) if kind == "dungeon" else rng.uniform(0.01, 0.02)
    if kind == "dungeon":
        # Pulls of 45-60 s with a short walk, enemies' cleaves and puddles on the others, unannounced.
        t = rng.uniform(5, 12)
        while t < seconds:
            events.append((t, None, [rng.choice(others)], rng.uniform(0.08, 0.20)))
            t += rng.uniform(8, 15)
        quiet = []
        t = 0.0
        while t < seconds:
            length = rng.uniform(45, 60)
            quiet.append((t + length, t + length + rng.uniform(8, 15)))
            t = quiet[-1][1]

        def rate(i, now):
            if i != tank[0]:
                return 0.0
            return 0.0 if any(a <= now < b for a, b in quiet) else auto
        return rate, events
    if kind == "surprise":
        t = rng.uniform(8, 15)
        while t < seconds:
            events.append((t, t - 4.0, list(range(len(party))), rng.uniform(0.12, 0.28)))
            t += rng.uniform(20, 35)
        t = rng.uniform(10, 20)
        while t < seconds:
            events.append((t, None, [rng.choice(others)], rng.uniform(0.40, 0.90)))
            t += rng.uniform(15, 30)
        return lambda i, now: auto if i == tank[0] else 0.0, events
    raid = kind.startswith("raid")
    wide = (0.45, 0.70) if raid else (0.30, 0.55)
    t = rng.uniform(10, 20)
    while t < seconds:
        events.append((t, t - 4.0, list(range(len(party))), rng.uniform(*wide)))
        if kind not in ("boss", "partial"):
            for k in range(5):
                events.append((t + 3.0 * (k + 1), None, list(range(len(party))), 0.015))
        t += rng.uniform(20, 35) if raid else rng.uniform(25, 40)
    t = rng.uniform(20, 30)
    while t < seconds:
        events.append((t, t - 4.0, [tank[0]], rng.uniform(0.30, 0.45) * TANK_MAX))
        t += rng.uniform(30, 45)
    if kind == "partial":
        # Hits on part of the party - stacks, spreads, cleaves on a half -, announced like the raidwides.
        t = rng.uniform(12, 18)
        while t < seconds:
            size = rng.randint(2, len(party) - 2)
            events.append((t, t - 4.0, rng.sample(range(len(party)), size), rng.uniform(0.30, 0.60)))
            t += rng.uniform(10, 18)
    if kind in MEASURED:
        for t, start, targets, amount in measured_hits(kind, rng, seconds, others):
            # Sizes are shares of the member's own HP; the model's amounts are in units of a damage dealer's.
            events.extend((t, start, [i], amount * party[i].max) for i in targets)
    elif kind not in ("boss", "partial"):
        t = rng.uniform(8, 15)
        while t < seconds:
            events.append((t, None, [rng.randrange(len(party))], rng.uniform(0.15, 0.40 if not raid else 0.35)))
            t += rng.uniform(12, 25) if not raid else rng.uniform(15, 30)

    def rate(i, now):
        return auto if i == tank[0] else 0.0
    return rate, events


SCENARIOS = [
    ("dungeon: pulls, cleaves and puddles without a cast bar, one healer", "dungeon", "TDHD"),
    ("boss, light party: announced raidwides and tankbusters only", "boss", "TDHD"),
    ("boss, light party: the same, unannounced hits and a bleed after each raidwide", "mixed", "TDHD"),
    ("raid, full party: harder raidwides, unannounced hits, bleed; two healers", "raid", "TTHHDDDD"),
    ("full party: raidwides, and hits on two to six members every 10-18 s; two healers", "partial", "TTHHDDDD"),
    ("boss, light party: unannounced hits as often and as large as measured", "mixed measured", "TDHD"),
    ("raid, full party: unannounced hits as often, as wide and as large as measured; two healers", "raid measured", "TTHHDDDD"),
]
# Only for --grounds: what a heal held back costs most.
SURPRISE = ("light party: light raidwides, and hits of 40 to 90 % without a cast bar on one member", "surprise", "TDHD")


def fight(kind, roles, rule, seed, co_rule=None, seconds=180.0):
    rng = random.Random(seed)
    falls = {True: [], False: []}
    party = [Member(r, falls[r == "T"]) for r in roles]
    healers = []
    for i, m in enumerate(party):
        if m.role == "H":
            healers.append(Healer(i, rule if not healers or co_rule is None else co_rule))
    rate, events = scenario_hits(kind, rng, seconds, party)
    events.sort()
    stats = Stats()
    pending = []
    next_regen = REGEN_TICK
    for step in range(int(seconds / DT)):
        t = step * DT
        for i, m in enumerate(party):
            if m.alive:
                m.hp -= rate(i, t) * DT / m.max
        while events and events[0][0] <= t:
            _, _, targets, amount = events.pop(0)
            for i in targets:
                if party[i].alive:
                    party[i].hp -= amount / party[i].max
                    party[i].largest = max(party[i].largest, amount)
        for p in [p for p in pending if p[0] <= t]:
            pending.remove(p)
            if p[1] is None:
                for m in party:
                    apply_heal(stats, m, p[2])
            else:
                apply_heal(stats, p[1], p[2])
        for m in party:
            if m.alive and m.hp <= 0:
                m.alive = False
                m.hp = 0.0
                if m.f.last is not None:
                    m.f.group.append((t, m.f.last[0]))
                stats.deaths += 1
                stats.dead_roles[m.role] = stats.dead_roles.get(m.role, 0) + 1
        if t >= next_regen:
            next_regen += REGEN_TICK
            for m in party:
                if m.alive:
                    stats.regen_possible += REGEN * m.max
                    gain = min(REGEN, 1.0 - m.hp)
                    stats.regen_used += gain * m.max
                    m.hp += gain
        if step % round(1 / DT) == 0:
            for m in party:
                if m.alive:
                    m.f.sample(t, m.hp)
        announced = buster = None
        for e in events:
            if e[1] is not None and e[1] <= t < e[0]:
                if len(e[2]) > 1 and announced is None:
                    announced = e[3]
                elif len(e[2]) == 1 and party[e[2][0]].role == "T" and buster is None:
                    buster = (party[e[2][0]], e[3])
        for h in healers:
            if party[h.me].alive:
                h.tick_resources(t)
                act(party, h, t, announced, buster, pending, stats)
        for m in party:
            if m.alive and m.hp < 0.30:
                stats.below += DT
    return stats


def constant_variants():
    """Each constant of the forecast below and above its value, and the spell thresholds moved instead - the yardstick:
    a constant is worth changing only where it loses fewer members than thresholds that spend as many spells."""
    variants = {"now": (PLUGIN, {})}
    for name, values in (("FACTOR_HIGH", (1.0, 2.0, 8.0, 16.0)), ("FACTOR_LOW", (0.1, 0.5, 1.0)), ("FACTOR_KEEP", (1, 7)),
                         ("SINCE_START", (1.0, 5.0)), ("SINCE_WINDOW", (1, 3, 10))):
        for value in values:
            settings = {name: value}
            if name == "FACTOR_HIGH" and value == 1.0:
                settings["FACTOR_LOW"] = 1.0
            variants[f"{name.removeprefix('FACTOR_').removeprefix('SINCE_')} {value:g}"] = (PLUGIN, settings)
    for up in (-4, -2, 2, 4, 6):
        variants[f"spell {up:+d}"] = (PLUGIN, {"T_SINGLE_SPELL": T_SINGLE_SPELL + up / 100, "T_AREA_SPELL": T_AREA_SPELL + up / 100})
    return variants


def _compare_job(job):
    kind, roles, rule, settings, co_rule, seeds = job
    kept = {name: globals()[name] for name in settings}
    globals().update(settings)
    try:
        rows = []
        for seed in seeds:
            s = fight(kind, roles, rule, seed, co_rule)
            rows.append((s.deaths, s.below, s.spells, s.gross, s.over, s.regen_used, s.regen_possible))
        return rows
    finally:
        globals().update(kept)


def compare(variants, first, runs, scenarios=None, chunk=100, co_rule=None):
    """Every variant - name: (rule, {setting: value}) - on the same seeds of each scenario. The first is the reference.
    Returns per scenario and variant: deaths per 100 fights, the paired difference to the reference with its standard
    error, seconds under 30 %, heal spells, overheal, natural regeneration used."""
    scenarios = scenarios or SCENARIOS
    jobs = [(kind, roles, rule, settings, co_rule, range(a, min(a + chunk, first + runs)))
            for _, kind, roles in scenarios for rule, settings in variants.values()
            for a in range(first, first + runs, chunk)]
    with multiprocessing.Pool() as pool:
        parts = pool.map(_compare_job, jobs, chunksize=1)
    per = len(range(first, first + runs, chunk))
    out = {}
    at = 0
    for _, kind, _roles in scenarios:
        reference = None
        for name in variants:
            rows = [row for part in parts[at:at + per] for row in part]
            at += per
            deaths = [row[0] for row in rows]
            reference = reference or deaths
            diff = [a - b for a, b in zip(deaths, reference)]
            mean = sum(diff) / runs
            error = (sum((d - mean) ** 2 for d in diff) / runs / runs) ** 0.5
            total = [sum(row[k] for row in rows) for k in range(7)]
            out[kind, name] = (100 * total[0] / runs, 100 * mean, 100 * error, total[1] / runs, total[2] / runs,
                               total[4] / total[3] if total[3] else 0.0, total[5] / total[6] if total[6] else 0.0)
    return out


def print_comparison(title, variants, first, runs, scenarios=None, co_rule=None):
    print(f"{title}; {runs} fights per scenario on the same seeds from {first} on")
    out = compare(variants, first, runs, scenarios, co_rule=co_rule)
    for _, kind, _roles in scenarios or SCENARIOS:
        print(f"  {kind}: deaths per 100 fights, difference to {next(iter(variants))} (standard error), s < 30 %, "
              "heal spells, overheal, regeneration used")
        for name in variants:
            d, diff, error, below, spells, over, regen = out[kind, name]
            print(f"    {name:12} {d:7.2f}  {diff:+6.2f} ({error:4.2f})  {below:6.2f}  {spells:6.2f}  {over:6.1%}  {regen:6.1%}")


def lead_variants():
    """The spell's look-ahead: the plugin's, the spell's own cast, the cast of the heal that goes - and the cast with
    both spell thresholds a little higher, so that it spends as many spells as the plugin's."""
    variants = {"GCD": (PLUGIN, {}), "CAST": (PLUGIN, {"SPELL_LEAD": "CAST"}), "OWN": (PLUGIN, {"SPELL_LEAD": "OWN"})}
    for up in (2, 4, 6):
        variants[f"CAST+{up}"] = (PLUGIN, {"SPELL_LEAD": "CAST", "T_SINGLE_SPELL": T_SINGLE_SPELL + up / 100,
                                              "T_AREA_SPELL": T_AREA_SPELL + up / 100})
    return variants


def self_test():
    # The forecaster agrees with party_ttk_model's ANCHOR on falls, rises and hits, and stays blind on a rise.
    import party_ttk_model
    rng = random.Random(7)
    for _ in range(20):
        mine, theirs = Forecaster(), party_ttk_model.Forecaster("ANCHOR")
        r = 1.0
        for t in range(120):
            r = min(1.0, max(0.01, r - rng.uniform(-0.03, 0.05)))
            mine.sample(t, r)
            theirs.sample(t, r)
            assert (mine.ttk != mine.ttk and theirs.ttk != theirs.ttk) or abs(mine.ttk - theirs.ttk) < 1e-6, (t, mine.ttk, theirs.ttk)
    g = Forecaster()
    for t, r in enumerate([0.5, 0.6, 0.7, 0.8]):
        g.sample(t, r)
    assert g.ttk != g.ttk
    # One spike after a steady fall: the plugin's correction jumps to its limit in one sample, the rejected cap does not.
    global SAMPLE_CAP
    spiked = []
    for cap in (False, True):
        SAMPLE_CAP = cap
        f = Forecaster()
        for t in range(6):
            f.sample(t, 0.99 - 0.005 * t)
        assert f.ttk == f.ttk, f.ttk
        f.bias = 1.0
        f.sample(6, 0.60)
        spiked.append(f.bias)
    SAMPLE_CAP = False
    assert spiked == [4.0, (3 * 1.0 + 4.0) / 4], spiked
    # The forecast's grounds: one hit after which another of its size would still leave the member above the threshold says
    # nothing about the next seconds, a second one within two GCDs does, and so does a hit whose like would take him to it.
    def struck(*course, group=None):
        f = Forecaster(group)
        for t, r in enumerate(course):
            f.sample(t, r)
        return f.forecast(course[-1], GCD) < course[-1]
    steady = (1.0,) * 5
    # Three samples after the hit, as no rate stands before 2.5 s (SINCE_START).
    one, two, hard = (0.88,) * 3, (0.88, 0.88, 0.83), (0.80,) * 3
    assert not struck(*steady, *one) and struck(*steady, *two) and struck(*steady, *hard)
    # Two hits further apart than two GCDs are single ones; what hit another member lately counts, long ago it does not.
    assert not struck(*steady, *(0.95,) * 7, 0.90), "apart"
    assert struck(*steady, *one, group=[(5, 0.45)]) and not struck(*(1.0,) * 40, *one, group=[(5, 0.45)])
    # The line is the spell threshold: a player who heals earlier is warned earlier; a line of its own stands apart from it.
    for name, value, course in (("T_SINGLE_SPELL", 0.80, one), ("GROUND_LINE", 0.40, hard)):
        before, kept = struck(*steady, *course), globals()[name]
        globals()[name] = value
        assert struck(*steady, *course) != before, name
        globals()[name] = kept
    # An ability asks against its own, higher threshold: the hit whose like leaves a member above the spell threshold but
    # under the ability one counts for the ability alone, and only while the line is its own.
    f = Forecaster()
    for t, health in enumerate((*steady, *(0.86,) * 3)):
        f.sample(t, health)
    lines = [f.grounds(0.86), f.grounds(0.86, True)]
    globals()["GROUND_LINE_ABILITY"] = None
    lines.append(f.grounds(0.86, True))
    globals()["GROUND_LINE_ABILITY"] = "OWN"
    assert lines == [False, True, False], lines
    # The second ground outlasts the fall as in the plugin; the rejected variant ends it.
    late = (0.80,) * 9
    assert struck(*steady, *late)
    globals()["GROUND_FRESH"] = 2 * GCD
    assert not struck(*steady, *late) and struck(*steady, *hard)
    globals()["GROUND_FRESH"] = None
    globals()["GROUNDS"] = "none"
    assert struck(*steady, *one)
    globals()["GROUNDS"] = "both"
    # Regeneration: an idle damaged member gains 1 % a tick and stops at full.
    party = [Member("D")]
    party[0].hp = 0.95
    stats = Stats()
    for _ in range(10):
        gain = min(REGEN, 1.0 - party[0].hp)
        party[0].hp += gain
        stats.regen_used += gain
    assert abs(party[0].hp - 1.0) < 1e-9 and abs(stats.regen_used - 0.05) < 1e-9
    # The measured scenarios hit as often as measured, on members other than tanks.
    for kind, count in (("mixed measured", 4), ("raid measured", 8)):
        party = [Member(role) for role in ("TDHD" if count == 4 else "TTHHDDDD")]
        others = [i for i, member in enumerate(party) if member.role != "T"]
        drawn = [event for seed in range(2000) for event in measured_hits(kind, random.Random(seed), 180.0, others)]
        rate = sum(len(event[2]) for event in drawn) / 2000
        assert abs(rate - MEASURED[kind][0]) < 0.1 * MEASURED[kind][0], (kind, rate)
        assert all(party[i].role != "T" for event in drawn for i in event[2])
        large = sum(event[3] >= 0.4 for event in drawn) / len(drawn)
        assert abs(large - (0.155 if count == 4 else 0.19)) < 0.03, (kind, large)
    # A constructed defect: a healer who never heals loses members where THRESH loses none.
    never = summary_one("boss", "TDHD", "NEVER", 10)
    thresh = summary_one("boss", "TDHD", "THRESH", 10)
    assert never[0] > thresh[0], (never, thresh)
    # Overheal: healing wherever a heal lands fully cannot overheal less than... it must not be zero-cost either:
    # NEAR spends more heal spells than THRESH in the mixed fights.
    near = summary_one("mixed", "TDHD", "NEAR", 10)
    thresh = summary_one("mixed", "TDHD", "THRESH", 10)
    assert near[2] > thresh[2], (near, thresh)
    # The comparison: the same variant twice differs nowhere; one that never heals by threshold loses more than its
    # reference, and the settings of a variant do not stay behind.
    pair = compare({"a": ("THRESH", {}), "b": ("THRESH", {}), "none": ("THRESH", {"T_SINGLE_SPELL": 0.0, "T_AREA_SPELL": 0.0,
                   "T_SINGLE_ABILITY": 0.0, "T_AREA_ABILITY": 0.0})}, 0, 20, [SCENARIOS[3]], 10)
    assert pair["raid", "b"][1:3] == (0.0, 0.0) and pair["raid", "none"][1] > 0, pair
    assert T_SINGLE_SPELL > 0 and SPELL_LEAD == "GCD"
    # The area spell in place of the single one: a party that fell evenly, yes; one member short of an otherwise full
    # party, a target too low for the area spell to lift, and a member in the critical class, no.
    def wide(*health):
        members = [Member(role) for role in "TDDH"]
        for member, hp in zip(members, health):
            member.hp = hp
        return area_covers_single(members, Healer(3, "YIELD"), min(members, key=lambda x: x.hp), 0.0)
    cases = [wide(0.68, 0.60, 0.68, 0.70), wide(1.0, 0.60, 1.0, 1.0), wide(0.68, 0.40, 0.60, 0.60), wide(0.68, 0.10, 0.60, 0.60)]
    assert cases == [True, False, False, False], cases
    # A longer look-ahead never reads a falling member higher.
    healer = Healer(0, "THRESH")
    healer.lily = 1
    leads = []
    for mode in ("GCD", "CAST", "OWN"):
        globals()["SPELL_LEAD"] = mode
        leads.append(spell_lead(healer))
    globals()["SPELL_LEAD"] = "GCD"
    assert leads == [GCD, CAST, 0.0], leads
    print("self-test ok: forecaster as ANCHOR, one spike sets the plugin's correction to its limit and the rejected "
          "cap to a quarter of the way, regeneration 1 % a tick up to full, a healer who never heals loses "
          "members, healing wherever it lands fully costs more spells")


def summary_one(kind, roles, rule, runs):
    if rule == "NEVER":
        total = [0, 0.0, 0]
        for seed in range(runs):
            rng = random.Random(seed)
            party = [Member(r) for r in roles]
            rate, events = scenario_hits(kind, rng, 180.0, party)
            for t, _, targets, amount in sorted(events):
                for i in targets:
                    if party[i].alive:
                        party[i].hp -= amount / party[i].max
                        if party[i].hp <= 0:
                            party[i].alive = False
                            total[0] += 1
        return (total[0] / runs, 0.0, 0)
    total = [0, 0.0, 0]
    for seed in range(runs):
        s = fight(kind, roles, rule, seed)
        total[0] += s.deaths
        total[1] += s.below
        total[2] += s.spells
    return (total[0] / runs, total[1] / runs, total[2] / runs)


def main():
    self_test()
    if "--self-test" in sys.argv:
        return
    runs = 6000
    if "--sample-cap" in sys.argv:
        print_comparison("the correction factor: the plugin's against the sample capped before smoothing",
                         {"plugin": (PLUGIN, {}), "capped": (PLUGIN, {"SAMPLE_CAP": True})}, 300, runs)
        return
    if "--grounds" in sys.argv:
        off = {"GROUNDS": "none"}
        variants = {"without": (PLUGIN, off)}
        for up in (-1, -2):
            variants[f"spell {up:+d}"] = (PLUGIN, {**off, "T_SINGLE_SPELL": T_SINGLE_SPELL + up / 100,
                                                     "T_AREA_SPELL": T_AREA_SPELL + up / 100})
        variants["repeat"] = (PLUGIN, {"GROUNDS": "repeat"})
        variants["line 40 %"] = (PLUGIN, {"GROUND_LINE": 0.40})
        variants["one line"] = (PLUGIN, {"GROUND_LINE_ABILITY": None})
        for seconds in (2 * GCD, 3 * GCD, 4 * GCD):
            variants[f"fresh {seconds:g} s"] = (PLUGIN, {"GROUND_FRESH": seconds})
        variants["plugin"] = (PLUGIN, {})
        chosen = [s for s in SCENARIOS + [SURPRISE] if s[1] in sys.argv] or SCENARIOS + [SURPRISE]
        print_comparison("the forecast on every fall, or only on grounds", variants, 0, runs, chosen)
        return
    if "--ability-line" in sys.argv:
        chosen = [s for s in SCENARIOS + [SURPRISE] if s[1] in sys.argv] or SCENARIOS + [SURPRISE]
        for ability, spell in ((0.90, 0.65), (0.75, 0.50)):
            at = {"T_SINGLE_ABILITY": ability, "T_AREA_ABILITY": ability, "T_SINGLE_SPELL": spell, "T_AREA_SPELL": spell}
            variants = {"one line": (PLUGIN, {**at, "GROUND_LINE_ABILITY": None}), "own line": (PLUGIN, at),
                        "ability +3": (PLUGIN, {**at, "GROUND_LINE_ABILITY": None, "T_SINGLE_ABILITY": ability + 0.03,
                                                "T_AREA_ABILITY": ability + 0.03})}
            print_comparison(f"abilities at {ability:.0%}, spells at {spell:.0%}", variants, 0, 4000, chosen)
        return
    if "--barrier-healers" in sys.argv:
        for title, single, area in (("Sage", 450, 300), ("Scholar, healing alone", 300, 200),
                                    ("Scholar, healing and barrier", 840, 560)):
            spells = {"LILY_EVERY": float("inf"), "SPELL": SPELL * single / 800, "AREA_SPELL": SPELL * area / 800}
            print_comparison(title, {"THRESH": ("THRESH", spells), "YIELD": ("YIELD", spells)}, 0, runs)
        return
    if "--full-samples" in sys.argv:
        skipping = {"FULL_SAMPLES": False}
        variants = {"plugin": (PLUGIN, {}), "skipping": (PLUGIN, skipping)}
        for up in (2, 4, 6):
            variants[f"skip+{up}"] = (PLUGIN, {**skipping, "T_SINGLE_SPELL": T_SINGLE_SPELL + up / 100,
                                                "T_AREA_SPELL": T_AREA_SPELL + up / 100})
        print_comparison("seconds at full health counted, or skipped with the same or higher thresholds", variants, 0, runs)
        return
    if "--constants" in sys.argv:
        print_comparison("the constants of the forecast", constant_variants(), 0, runs)
        return
    if "--lead" in sys.argv:
        print_comparison("how far ahead a heal spell reads the health", lead_variants(), 0, runs)
        return
    runs = 6000 if "--rules" in sys.argv else 80
    rules = {rule: (rule, {}) for rule in RULES}
    print_comparison("the rules, every healer the same", rules, 0, runs)
    print_comparison("the rules, the co-healer at THRESH", rules, 0, runs, [SCENARIOS[3]], "THRESH")


if __name__ == "__main__":
    main()
