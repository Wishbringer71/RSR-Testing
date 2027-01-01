#!/usr/bin/env python3
"""The learned tables across a game version: which rule lowers an old reading, and when may a reading save protection
(concept 13, "Gelernte Tabellen über Spielversionen"): survival counts first, so a reading that saves protection needs
failsafe and hardening.

Not a code scanner - a model calculator. One enemy action whose hit is learned as a share of a member's maximum HP,
stored as the highest reading. A decision that SAVES protection - "Skip mitigation for small area casts", the tankbuster
plan's "spend only what it needs" - skips when the reading lies below a threshold T; it is WRONG when the hit that then
lands is at or above T. A decision that ADDS protection reads the same value the other way and cannot go wrong by a
reading that is too high.

Readings carry the game's damage roll: every hit taken is multiplied by rand[95,105] before mitigation (Allagan
Studies, "How to be a Math Wizard", Shadowbringers edition, damage taken; a community source, not stated for Dawntrail).
A barrier does not lower a reading: the game reports only what got through it, and the plugin adds the part it absorbed
once the hit is applied (concept 13, "Der geschluckte Teil eines Treffers", A1281). A reading the code can tell apart that shows too little is one taken out of level sync - above the
content's level, or without its item-level limit. ASSUMPTIONS, not from a source, and named where used: the share of
landings read out of sync and how much smaller they come out; the distribution of how many members share a stack.

Rules compared, for the readings after a version change:
  NEW       reference: the action as if never seen before the change, learned by today's rule - unrated mitigates,
            the first reading decides the next cast; the risk today accepts for every new action
  NEWC      NEW, but a saving decision needs one clean reading - in sync (hardening within a version)
  NEW2      NEW, but a saving decision needs two clean readings, the fewest that show a spread, and none while they
            vary beyond the roll (hardening within a version)
  TODAY     no revision: the highest reading over all versions, used for every decision
  FIRST     the first reading of the new version replaces the old value (the form concept 13 rejected)
  SYM       the old value stands until the new version has at least as many clean readings (in sync) as it had;
            then the highest new reading replaces it if lower; any new reading at or above confirms it
  ASYM      SYM, and until the new version has one clean reading the old value may only add protection: a saving
            decision treats the action as unrated, which mitigates
  CLEAN     TODAY within one version, but a saving decision needs one clean reading of the action: a value learned
            only out of sync adds protection and saves none
  PROP      the proposal: ASYM and CLEAN, and an old value is lowered only when the new version has at least as many
            clean readings as the old one and at least two - the fewest that show a spread -, they vary at least as
            much as the old ones did, give or take one damage roll, and the new highest lies below the old by more
            than a roll: a lower reading set by the roll alone, or new readings that have not yet met the variants
            the old ones met (a stack shared by fewer), keep the old value

Measured per scenario and rule: the probability that a saving decision skips protection for a hit at or above T, over
the casts that follow the version change, and the casts until a lowered action saves protection again.

The second part plays two examples through for a tankbuster that only an invulnerability survives: (1) a hit that was
harmless is rebuilt into a lethal one-shot, known only after the death or the landing; (2) a lethal one-shot that needed
an invulnerability is now a harmless area hit of 10 %, also known only after the landing. Sometimes a change is clear
after one landing. The plan uses the invulnerability where the value says the
hit kills and the invulnerability is back; a hit under Hallowed Ground or Superbolide reads nothing (effect type 7,
Invulnerable, no amount); otherwise it reads the hit with the roll. Measured per rule: deaths the rule decided (a hit
that kills while the invulnerability was ready and not taken - one that lands while it recharges is the fight's tank
swap, not a decision) and invulnerabilities spent on a hit that would not have killed. Example 2 as stated -
the hit now reaches the whole party - ends at the first landing that adds it to the area list, under every rule, since
the tankbuster readers pass over an action on that list (TankbusterTable.IsPartyWide); the model plays the case without
that intake: a party under four, "Record enemy AoE actions" off, or a hit that stays on the tank.
  PROPX     PROP, and where the old readings show a fixed hit - at least two, within one roll of each other - one clean
            reading below them by more than a roll replaces the old value at once: a change too large for the roll is
            clear after one landing. A single old reading tells no spread: two new readings, within a roll of each
            other, below it by more than a roll

The third part runs over several version changes (rule 2, "Eintrag"): what the ending version's readings do to the
evidence - the number and the spread of clean readings - the next version is measured against.
  SUM       all versions added up (the hurdle of rule 5 grows with every hotfix)
  LAST      the youngest version that confirmed the value, alone
  KEEP      the code: the confirming version when it knows at least as much as the evidence, else the evidence, its
            spread widened; both with the readings below the value kept as begun evidence for the next version

Usage: python3 .github/scripts/audit/learned_revision_model.py [--self-test]
"""
import random
import sys

ROLL = (0.95, 1.05)
THRESHOLD = 0.25          # LargeShieldShare: The Blackest Night's 25 % from its effect text (concept 13)
TRIALS = 20000
CASTS_AFTER = 12


def roll(rng):
    return rng.uniform(*ROLL)


class Action:
    """One enemy action: its true unmitigated share and how a reading of one landing comes about."""

    def __init__(self, share, unsynced_rate=0.0, unsynced_hides=0.0, stack=None):
        self.share = share
        self.unsynced_rate = unsynced_rate    # ASSUMPTION per scenario
        self.unsynced_hides = unsynced_hides  # ASSUMPTION per scenario
        self.stack = stack                    # None, or [(sharers, probability), ...] for a share split by sharers

    def hit(self, rng):
        """The share one landing takes from the member hit hardest."""
        share = self.share
        if self.stack:
            pick = rng.random()
            for sharers, p in self.stack:
                pick -= p
                if pick <= 0:
                    share = self.share * self.stack[0][0] / sharers
                    break
        return share * roll(rng)

    def reading(self, rng, hit):
        """What the table stores of that landing, and whether the reading was clean (taken in level sync)."""
        if rng.random() < self.unsynced_rate:
            return hit * (1.0 - self.unsynced_hides), False
        return hit, True


def learn(action, rng, n):
    """The old version's state: highest reading, its clean readings, and their lowest and highest."""
    best, clean, low, high = 0.0, 0, float("inf"), 0.0
    for _ in range(n):
        value, is_clean = action.reading(rng, action.hit(rng))
        best = max(best, value)
        clean += is_clean
        if is_clean:
            low, high = min(low, value), max(high, value)
    return best, clean, low, high


ROLL_RATIO = ROLL[1] / ROLL[0]


def spread(low, high):
    """How far clean readings vary, highest over lowest; 1 when there are fewer than two."""
    return high / low if 0 < low < high else 1.0


def clearly_lower(old_clean, old_low, old_high, new_clean, new_low, new_high):
    """A drop no roll explains: below a fixed old hit by more than a roll, after one clean reading where the old readings
    showed the hit fixed, after two agreeing ones where a single old reading showed nothing about its spread."""
    if new_clean == 0:
        return False
    if old_clean >= SPREAD_READINGS:
        # Old readings that vary beyond a roll show a varying hit; only the count rule may lower it.
        return spread(old_low, old_high) <= ROLL_RATIO and new_high * ROLL_RATIO < old_low
    return (new_clean >= SPREAD_READINGS and spread(new_low, new_high) <= ROLL_RATIO
            and new_high * ROLL_RATIO < old_high)


# The fewest clean readings that show a spread; definitional, not a tunable (concept 13, A446).
SPREAD_READINGS = 2


def run(rule, before, after, n_old, rng):
    """Wrong skips over the casts after the change, and the cast from which a saving uses a lowered value."""
    if rule in ("NEW", "NEWC", "NEW2"):
        n_old = 0
    old, old_clean, old_low, old_high = learn(before, rng, n_old)
    new, new_clean, replaced = 0.0, 0, False
    clean_low, clean_high = float("inf"), 0.0
    wrong = 0
    lowered_at = None
    for cast in range(CASTS_AFTER):
        hit = after.hit(rng)
        if rule in ("TODAY", "CLEAN", "NEW", "NEWC", "NEW2"):
            value = max(old, new)
        elif rule == "FIRST":
            value = new if cast > 0 else old
        else:
            value = new if replaced else max(old, new)
        if rule == "ASYM":
            unconfirmed = new_clean == 0
        elif rule in ("PROP", "PROPX"):
            unconfirmed = new_clean == 0 or (not replaced and old_clean + new_clean == 0)
        elif rule in ("CLEAN", "NEWC"):
            unconfirmed = old_clean + new_clean == 0
        elif rule == "NEW2":
            unconfirmed = new_clean < SPREAD_READINGS or spread(clean_low, clean_high) > ROLL_RATIO
        else:
            unconfirmed = False
        # Nothing read yet is unrated, and unrated mitigates (concept 13).
        rated = n_old > 0 or cast > 0
        skips = rated and not unconfirmed and value < THRESHOLD
        if skips and hit >= THRESHOLD:
            wrong += 1
        if lowered_at is None and value < old and skips:
            lowered_at = cast
        reading, is_clean = after.reading(rng, hit)
        new = max(new, reading)
        new_clean += is_clean
        if is_clean:
            clean_low, clean_high = min(clean_low, reading), max(clean_high, reading)
        if rule in ("SYM", "ASYM", "PROP", "PROPX") and not replaced:
            if new >= old:
                replaced = True
            elif rule in ("PROP", "PROPX"):
                replaced = (new_clean >= max(old_clean, SPREAD_READINGS)
                            and spread(clean_low, clean_high) * ROLL_RATIO >= spread(old_low, old_high)
                            and new * ROLL_RATIO < old)
                if rule == "PROPX" and not replaced:
                    replaced = clearly_lower(old_clean, old_low, old_high, new_clean, clean_low, clean_high)
            elif new_clean >= max(old_clean, 1):
                replaced = True
    return wrong, lowered_at


def scenario(rule, before, after, n_old, seed=1):
    rng = random.Random(seed)
    wrong_casts, lowered = 0, []
    for _ in range(TRIALS):
        wrong, at = run(rule, before, after, n_old, rng)
        wrong_casts += wrong
        if at is not None:
            lowered.append(at)
    p_wrong = wrong_casts / (TRIALS * CASTS_AFTER)
    resumed = sum(lowered) / len(lowered) if lowered else None
    return p_wrong, resumed, len(lowered) / TRIALS


SCENARIOS = [
    ("unchanged, 22 % - near the line, damage roll only", Action(0.22), Action(0.22), 3),
    ("unchanged, 24 %, stacks shared by 8, sometimes 6 or 4 (ASSUMPTION)",
     Action(0.24, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), Action(0.24, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), 3),
    ("unchanged, 30 %, half the landings read out of sync, a third smaller (ASSUMPTION)",
     Action(0.30, 0.5, 0.33), Action(0.30, 0.5, 0.33), 3),
    ("patch lowers 30 % to 18 %", Action(0.30), Action(0.18), 3),
    ("patch raises 18 % to 30 %", Action(0.18), Action(0.30), 3),
    ("patch raises 18 % to 30 %, old value from 10 readings", Action(0.18), Action(0.30), 10),
    ("patch lowers 30 % to 18 %, stacks as above (ASSUMPTION)",
     Action(0.30, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), Action(0.18, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), 3),
]

RULES = ["NEW", "NEWC", "NEW2", "TODAY", "CLEAN", "FIRST", "SYM", "ASYM", "PROP", "PROPX"]

LETHAL = 1.0              # a tankbuster at or above the whole maximum HP: only the invulnerability survives it (example 1)
INVULN_EVERY = 4          # ASSUMPTION: the invulnerability is back for every fourth cast of the tankbuster (Hallowed
                          # Ground 420 s against a tankbuster about every 100 s)


def run_tankbuster(rule, before, after, n_old, rng):
    """The two examples: deaths and needless invulnerabilities over the casts after the version change."""
    old, old_clean, old_low, old_high = learn(before, rng, n_old)
    new, new_clean, replaced = 0.0, 0, False
    low, high = float("inf"), 0.0
    deaths = needless = 0
    ready_in = 0
    for cast in range(CASTS_AFTER):
        hit = after.hit(rng)
        value = new if replaced else max(old, new)
        ready = ready_in == 0
        invuln = value >= LETHAL and ready
        if invuln:
            ready_in = INVULN_EVERY
            needless += hit < LETHAL
        elif hit >= LETHAL and ready:
            deaths += 1
        ready_in = max(0, ready_in - 1)
        if invuln:
            continue  # Hallowed Ground, Superbolide: the landing reads nothing
        new = max(new, hit)
        new_clean += 1
        low, high = min(low, hit), max(high, hit)
        if rule == "TODAY" or replaced:
            continue
        if new >= old:
            replaced = True
        elif rule == "PROP":
            replaced = (new_clean >= max(old_clean, SPREAD_READINGS) and spread(low, high) * ROLL_RATIO
                        >= spread(old_low, old_high) and new * ROLL_RATIO < old)
        elif rule == "PROPX":
            replaced = ((new_clean >= max(old_clean, SPREAD_READINGS) and spread(low, high) * ROLL_RATIO
                         >= spread(old_low, old_high) and new * ROLL_RATIO < old)
                        or clearly_lower(old_clean, old_low, old_high, new_clean, low, high))
    return deaths, needless


def tankbuster_scenario(rule, before, after, n_old, seed=3):
    rng = random.Random(seed)
    deaths = needless = 0
    for _ in range(TRIALS):
        d, n = run_tankbuster(rule, before, after, n_old, rng)
        deaths += d
        needless += n
    return deaths / TRIALS, needless / TRIALS


TANKBUSTER_SCENARIOS = [
    ("example 1: harmless 15 % rebuilt into a one-shot of 150 %", Action(0.15), Action(1.50), 3),
    ("example 2 without area intake: one-shot of 150 % now a harmless 10 %, old value from 3 readings",
     Action(1.50), Action(0.10), 3),
    ("example 2 without area intake, old value from 10 readings", Action(1.50), Action(0.10), 10),
    ("example 2 without area intake, old value from a single reading", Action(1.50), Action(0.10), 1),
    ("unchanged one-shot of 150 %", Action(1.50), Action(1.50), 3),
]

TANKBUSTER_RULES = ["TODAY", "PROP", "PROPX"]


def report_tankbuster():
    print(f"\nHis examples: deaths and needless invulnerabilities per fight of {CASTS_AFTER} casts after the version change, "
          f"the invulnerability back every {INVULN_EVERY}th cast (ASSUMPTION).")
    for name, before, after, n_old in TANKBUSTER_SCENARIOS:
        print(f"\n  {name}")
        for rule in TANKBUSTER_RULES:
            deaths, needless = tankbuster_scenario(rule, before, after, n_old)
            print(f"    {rule:6s} deaths {deaths:5.2f}   needless invulnerabilities {needless:5.2f}")


class Evidence:
    """A layer's clean readings: highest value, count, lowest and highest."""

    def __init__(self, value=0.0, clean=0, low=0.0, high=0.0):
        self.value, self.clean, self.low, self.high = value, clean, low, high

    def joined(self, other):
        if other is None or other.clean == 0:
            return Evidence(self.value, self.clean, self.low, self.high)
        low = min(self.low, other.low) if self.clean else other.low
        return Evidence(max(self.value, other.value), self.clean + other.clean, low, max(self.high, other.high))


def refutes(new, old):
    """Rule 5 or 5b of these readings against the taken-over layer."""
    return ((new.clean >= max(old.clean, SPREAD_READINGS)
             and spread(new.low, new.high) * ROLL_RATIO >= spread(old.low, old.high) and new.value * ROLL_RATIO < old.value)
            or clearly_lower(old.clean, old.low, old.high, new.clean, new.low, new.high))


def next_version(rule, taken, begun, ended):
    """The taken-over evidence and the evidence begun against it, once the running version ended."""
    if taken is None:
        taken, begun = begun, None
    if taken is None:
        return ended, None
    joined = taken.joined(ended)
    if rule == "SUM":
        return joined, None
    if ended.high * ROLL_RATIO < taken.value:
        return (Evidence(joined.value, taken.clean, taken.low, taken.high), (begun or Evidence()).joined(ended))
    if rule == "LAST" or ended.clean >= max(taken.clean, SPREAD_READINGS):
        return Evidence(joined.value, ended.clean, ended.low, ended.high), None
    joined.clean = max(taken.clean, ended.clean, min(joined.clean, SPREAD_READINGS))
    return joined, None


def run_versions(rule, phases, rng):
    """Landings over all versions, wrong skips among them, and in the last phase landings the old value still protects."""
    taken = begun = None
    landings = wrong = late = 0
    for index, (action, versions) in enumerate(phases):
        for _ in range(versions):
            current = None
            for _ in range(rng.randint(1, LANDINGS_PER_VERSION)):
                hit = action.hit(rng)
                known = [layer.value for layer in (taken, begun, current) if layer is not None]
                skips = current is not None and max(known) < THRESHOLD
                wrong += skips and hit >= THRESHOLD
                if index == len(phases) - 1:
                    landings += 1
                    late += not skips
                current = (current or Evidence()).joined(Evidence(hit, 1, hit, hit))
                if taken is not None and (refutes(current, taken)
                                          or (begun is not None and refutes(begun.joined(current), taken))):
                    taken = None
            taken, begun = next_version(rule, taken, begun, current)
    return landings, wrong, late


LANDINGS_PER_VERSION = 4  # ASSUMPTION: one to four landings of an action between two hotfixes
SHARED = [(8, 0.7), (6, 0.2), (4, 0.1)]  # ASSUMPTION, as the stacks above
VERSION_RULES = ["SUM", "LAST", "KEEP"]
VERSION_SCENARIOS = [
    ("unchanged stack, 30 % when four share it", [(Action(0.15, stack=SHARED), 12)]),
    ("unchanged fixed 24 %", [(Action(0.24), 12)]),
    ("stack weakened from 60 to 20 %", [(Action(0.30, stack=SHARED), 4), (Action(0.10, stack=SHARED), 12)]),
    ("fixed 30 to 18 %", [(Action(0.30), 4), (Action(0.18), 12)]),
    ("fixed 20, raised to 30, weakened to 18 %", [(Action(0.20), 3), (Action(0.30), 3), (Action(0.18), 12)]),
]


def version_scenario(rule, phases, seed=5):
    rng = random.Random(seed)
    landings = wrong = late = 0
    for _ in range(TRIALS // 5):
        some, bad, kept = run_versions(rule, phases, rng)
        landings, wrong, late = landings + some, wrong + bad, late + kept
    return wrong / landings, late / landings


def report_versions():
    print(f"\nOver several versions of 1 to {LANDINGS_PER_VERSION} landings each (ASSUMPTION): wrong skips per landing of "
          "the last phase, and landings of it that do not save yet.")
    for name, phases in VERSION_SCENARIOS:
        print(f"\n  {name}")
        for rule in VERSION_RULES:
            wrong, late = version_scenario(rule, phases)
            print(f"    {rule:5s} wrong {wrong:6.2%}   not saving {late:6.1%}")


def report():
    print("Wrong skips per cast after a version change (a saving decision skipped protection for a hit at or above "
          f"{THRESHOLD:.0%}), over {CASTS_AFTER} casts, {TRIALS} runs each; in brackets the mean cast from which a "
          "lowered value saves, and how often it does.")
    for name, before, after, n_old in SCENARIOS:
        print(f"\n  {name} (old value from {n_old} readings)")
        for rule in RULES:
            p_wrong, resumed, share = scenario(rule, before, after, n_old)
            extra = f"  [lowered value saves from cast {resumed:.1f}, in {share:.0%} of runs]" if resumed is not None else ""
            print(f"    {rule:6s} {p_wrong:7.2%}{extra}")


def self_test():
    """Constructed defects the model has to tell apart from the rules it reports."""
    raised = (Action(0.18), Action(0.30), 3)
    stacked = (Action(0.24, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), Action(0.24, stack=[(8, 0.7), (6, 0.2), (4, 0.1)]), 3)
    lowered = (Action(0.30), Action(0.18), 3)

    # A raised action: today and the symmetric rule skip on the old small value at the first cast; the proposal never.
    asym, _, _ = scenario("ASYM", *raised)
    today, _, _ = scenario("TODAY", *raised)
    if not asym < today:
        raise AssertionError("the proposal did not keep the first cast after a raise protected")
    if asym > 0.0:
        raise AssertionError("an unconfirmed reading saved protection under the proposal")

    # Stacks: replacing on the first reading is the riskiest rule; the symmetric rule is not.
    first, _, _ = scenario("FIRST", *stacked)
    sym, _, _ = scenario("SYM", *stacked)
    if not first > sym:
        raise AssertionError("replacing on the first reading was not caught as riskier than the symmetric rule")

    # A lowered action saves again under every rule that lowers; under the symmetric one only after the old evidence.
    _, first_at, _ = scenario("FIRST", *lowered)
    _, sym_at, _ = scenario("SYM", *lowered)
    if first_at is None or sym_at is None or not first_at < sym_at:
        raise AssertionError("the symmetric rule did not wait for as many readings as the old value had")
    _, today_at, _ = scenario("TODAY", *lowered)
    if today_at is not None:
        raise AssertionError("today's rule lowered a value - it only rises")

    # The proposal: where the hit did not weaken, no worse than today; where a patch weakened it, no worse than the risk
    # today accepts for every new action; and it still lowers a fixed hit a patch weakened.
    for name, before, after, n_old in SCENARIOS:
        prop, _, _ = scenario("PROP", before, after, n_old)
        today, _, _ = scenario("TODAY", before, after, n_old)
        fresh, _, _ = scenario("NEW", before, after, n_old)
        if prop > (today if after.share >= before.share else fresh):
            raise AssertionError(f"the proposal skipped protection more often than the accepted risk: {name}")
    _, prop_at, _ = scenario("PROP", *lowered)
    if prop_at is None:
        raise AssertionError("the proposal never lowered a hit a patch weakened")

    # A value learned only out of sync saves nothing under CLEAN.
    unsynced = (Action(0.30, 0.5, 0.33), Action(0.30, 0.5, 0.33), 3)
    clean, _, _ = scenario("CLEAN", *unsynced)
    today_unsynced, _, _ = scenario("TODAY", *unsynced)
    if not clean < today_unsynced:
        raise AssertionError("requiring a clean reading did not remove the skips on readings out of sync")

    # The two examples: the first one-shot after a rebuild kills under every rule - nobody knows it before the landing - and
    # never again; a one-shot made harmless costs fewer invulnerabilities under PROPX than under PROP, none under TODAY.
    one_shot = TANKBUSTER_SCENARIOS[0][1:]
    for rule in TANKBUSTER_RULES:
        deaths, _ = tankbuster_scenario(rule, *one_shot)
        if abs(deaths - 1.0) > 1e-9:
            raise AssertionError(f"{rule}: the rebuilt one-shot did not kill exactly once")
    for index in (1, 2, 3):
        harmless = TANKBUSTER_SCENARIOS[index][1:]
        _, needless_prop = tankbuster_scenario("PROP", *harmless)
        _, needless_propx = tankbuster_scenario("PROPX", *harmless)
        _, needless_today = tankbuster_scenario("TODAY", *harmless)
        if not needless_propx <= needless_prop <= needless_today:
            raise AssertionError("a clear drop ended the invulnerabilities later than a slower rule")
    _, slow = tankbuster_scenario("PROP", *TANKBUSTER_SCENARIOS[2][1:])
    _, fast = tankbuster_scenario("PROPX", *TANKBUSTER_SCENARIOS[2][1:])
    if not fast < slow:
        raise AssertionError("a clear drop from a value of many readings did not end the invulnerabilities sooner")
    unchanged = TANKBUSTER_SCENARIOS[4][1:]
    for rule in TANKBUSTER_RULES:
        deaths, _ = tankbuster_scenario(rule, *unchanged)
        today_deaths, _ = tankbuster_scenario("TODAY", *unchanged)
        if deaths > today_deaths:
            raise AssertionError(f"{rule}: an unchanged one-shot killed where today's rule did not")
    # The clear drop holds the same line as PROP: no worse than today where the hit did not weaken, no worse than the risk
    # today accepts for every new action where a patch weakened it.
    for name, before, after, n_old in SCENARIOS:
        propx, _, _ = scenario("PROPX", before, after, n_old)
        today, _, _ = scenario("TODAY", before, after, n_old)
        fresh, _, _ = scenario("NEW", before, after, n_old)
        if propx > (today if after.share >= before.share else fresh):
            raise AssertionError(f"lowering on a clear drop skipped protection more often than the accepted risk: {name}")

    # Several versions: the sum never frees a weakened stack, the evidence does, and with less risk for an unchanged one than
    # the youngest confirming version alone.
    figures = {(name, rule): version_scenario(rule, phases) for name, phases in VERSION_SCENARIOS for rule in VERSION_RULES}
    unchanged_stack, _, weakened_stack, weakened_fixed, raised_fixed = (name for name, _ in VERSION_SCENARIOS)
    if not figures[unchanged_stack, "KEEP"][0] < figures[unchanged_stack, "LAST"][0]:
        raise AssertionError("keeping the evidence was not safer than the youngest confirming version alone")
    for name in (weakened_stack, raised_fixed):
        if not figures[name, "KEEP"][1] < figures[name, "SUM"][1]:
            raise AssertionError(f"the evidence held a weakened hit as long as the sum: {name}")
    if figures[weakened_fixed, "KEEP"][1] > figures[weakened_fixed, "SUM"][1]:
        raise AssertionError("the evidence held a weakened fixed hit longer than the sum")
    alone = Evidence(0.5, 3, 0.25, 0.5)
    if next_version("KEEP", alone, None, Evidence(0.5, 1, 0.5, 0.5))[0].low != 0.25:
        raise AssertionError("one confirming reading made a varying hit look fixed")

    # Determinism: the same seed gives the same figure.
    if scenario("SYM", *stacked, seed=7) != scenario("SYM", *stacked, seed=7):
        raise AssertionError("the model is not deterministic")

    print("self-test ok: the proposal keeps the first cast after a raise protected, replacing on the first reading is "
          "caught as the riskier rule, the symmetric rule waits for the old evidence, today's rule never lowers, the "
          "proposal skips protection in no scenario more often than today and still lowers a weakened fixed hit, a "
          "clean reading removes the skips on readings out of sync, his rebuilt one-shot kills once under every rule and "
          "never again, a clear drop ends needless invulnerabilities sooner within the same line of risk, over several versions the kept evidence frees a weakened stack and risks less "
          "than the youngest version alone, and runs are "
          "deterministic")


if __name__ == "__main__":
    self_test()
    if "--self-test" not in sys.argv:
        report()
        report_tankbuster()
        report_versions()
