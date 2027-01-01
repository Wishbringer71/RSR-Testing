#!/usr/bin/env python3
"""The Machinist against The Balance: Automaton Queen timing and the Auto Crossbow breakpoint (concept 14,
"Maschinist", and concept 01, "Auto Crossbow nur, wo es mehr bringt als Blazing Shot", A342).

Not a code scanner - a model calculator. Two questions:

1. Queen: when does MCH_Reborn summon the Automaton Queen over ten minutes, single target, level 100, 2.50 GCD,
   and does it lose battery to the gauge's cap? Compared with The Balance's table (Machinist Basic Guide, "Patch
   Applicable: 7.3", last updated 5 Aug 2025, read 24.10.2026). The rotation's logic is mirrored by hand from
   RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.cs (GeneralGCD, EmergencyAbility, UseQueen, ToolChargeSoon as
   of 262c292bd); check_model_mirrors.py reports a change there.
2. Auto Crossbow: from how many enemies in its cone it out-damages Blazing Shot with the recast Blazing Shot takes
   off Double Check and Checkmate, for each number of enemies those two reach. The plugin computes the same
   comparison at runtime from the tooltips (MachinistRotation.AutoCrossbowOutdamagesBlazingShot); the figures here
   are the official job guide's (na.finalfantasyxiv.com/jobguide/machinist, patch 7.5, read 24.10.2026).
3. Flamethrower: from how many enemies in its cone it out-damages the filler it replaces, with and without the value of
   the Heat and Battery the filler brings - The Balance: "If gauge is not usable, beats filler on 2+" (A380). Job guide,
   patch 7.5 (read 26.10.2026): Flamethrower 120 potency to every enemy in its cone for 10 s, per second by the German
   text ("im Sekundentakt"), eleven hits with the one at the start (The Balance, Skills Overview); it stops the
   auto-attacks, estimated at 60 to 100 potency in the time of a GCD; the Heated combo 220, 320, 420 with 5 Heat each and 10 Battery on the last; Scattergun 130
   to every enemy with 10 Heat. Heat is worth what Hypercharge makes of it: 50 Heat buy five Blazing Shots (or Auto
   Crossbow where it wins) in the time of three filler GCDs; Battery is worth 237 of the player's
   potency per 10 (The Balance: the Queen's 2660 at full battery are about 2367 of the player's).

4. Wildfire without a pending Full Metal Field (A964): Barrel Stabilizer comes back later than Wildfire (a job change, a
   death); Wildfire with the next Overheat against waiting for the next Full Metal Field, as the stacks it gathers
   (effect text: 240 potency per weaponskill landed, 6 at most, 10 s). The rotation's Wildfire branches are mirrored by
   hand from MCH_Reborn.AttackAbility and EmergencyAbility as of A964.

5. Charges (A1336): Double Check and Checkmate spent as soon as a charge is ready, against keeping them for the group's
   raid buffs - until nearly full, or only in the last seconds before the group's next buff by its clock - in eight
   fights with the buff times recorded on 09.12.2026. An Overheat takes 75 s off each action; on full charges that is
   lost.

Simplifications of the queen model: no movement, no downtime, no raid buffs, no potion; Reassemble spent in the
countdown; the Queen takes 16 s from summon to finish (The Balance: "roughly 16 seconds"), the effect text's 12 s
of action plus her start.

The self-test checks the arithmetic of both parts against hand-computed cases and The Balance's stated
breakpoints, and that a constructed defect - the summon that guards the cap switched off - shows as lost battery.

Usage: python3 .github/scripts/audit/machinist_balance_model.py [-t]
"""
import sys

GCD = 2.5
OH_GCD = 1.5
COMBO = 30.0
WF_TIME, WF_PER_STACK, WF_STACKS = 10.0, 240, 6   # Wildfire effect text: 10 s, 240 per weaponskill landed, 6 at most
QUEEN_ACTIVE = 16.0  # The Balance: "roughly 16 seconds from start to finish"; effect text: 12 s of action


class S:
    pass


def new_state(excavator_policy="asap", queen_active=QUEEN_ACTIVE, cap_guard=True):
    s = S()
    s.cap_guard = cap_guard
    s.wf_desync = True     # A964: Wildfire with the next Overheat when no Full Metal Field is pending
    s.wf_windows = []      # (start, end) of each Wildfire
    s.ws_times = []        # every weaponskill landed
    s.t = 0.0
    s.heat = 0
    s.battery = 0
    s.combo = 0            # 0 none, 1 after split, 2 after slug
    s.combo_until = -1.0
    s.drill_ch = 2
    s.drill_next = None    # time the next charge returns
    s.aa = 0.0
    s.cs = 0.0
    s.exc_until = -1.0
    s.fmm_until = -1.0     # Full Metal Machinist
    s.hyperd_until = -1.0  # Hypercharged
    s.oh_stacks = 0
    s.oh_until = -1.0
    s.hc_ready = 0.0
    s.wf_ready = 0.0
    s.wf_until = -1.0
    s.barrel = 0.0
    s.reas_ch = 1          # one spent in the countdown
    s.reas_next = 55.0 - 4.75
    s.reassembled = False
    s.cm_ch = 3
    s.cm_next = None
    s.dc_ch = 3
    s.dc_next = None
    s.queen_until = -1.0
    s.queen_ready = 0.0
    s.last_summon = 0
    s.step = 0
    s.was_active = False
    s.last_gcd = None
    s.last_action = None
    s.summons = []
    s.wasted = 0
    s.exc_policy = excavator_policy
    s.hold = None          # part 5: (state, time, seconds stored) -> True while a charge of the two is kept
    s.charge_uses = []     # part 5: when a Double Check or a Checkmate went
    s.queen_active = queen_active
    return s


STEPS = [(0, 60), (60, 90), (90, 100), (100, 50), (50, 60), (60, 100), (100, 50), (50, 70), (70, 100), (100, 50),
         (50, 80), (80, 100), (100, 50), (50, 60)]


def tick_charges(s, t):
    for name, rec in (("drill", 20.0), ("cm", 30.0), ("dc", 30.0), ("reas", 55.0)):
        ch = getattr(s, name + "_ch")
        nxt = getattr(s, name + "_next")
        mx = 2 if name in ("drill", "reas") else 3
        while nxt is not None and nxt <= t + 1e-9:
            ch += 1
            nxt = nxt + rec if ch < mx else None
        setattr(s, name + "_ch", ch)
        setattr(s, name + "_next", nxt)


def spend(s, name, rec, t):
    ch = getattr(s, name + "_ch")
    mx = 2 if name in ("drill", "reas") else 3
    if ch == mx:
        setattr(s, name + "_next", t + rec)
    setattr(s, name + "_ch", ch - 1)


def overheated(s, t):
    return s.oh_stacks > 0 and s.oh_until > t


def add_battery(s, n):
    total = s.battery + n
    if total > 100:
        s.wasted += total - 100
    s.battery = min(100, total)


def choose_gcd(s, t):
    combo_left = s.combo_until - t if s.combo else 0.0
    oh = overheated(s, t)
    if s.combo == 2 and GCD <= combo_left <= 2 * GCD and not oh:
        return "clean"
    if s.combo == 1 and GCD <= combo_left <= 2 * GCD and not oh:
        return "slug"
    if oh:
        return "blazing"
    if s.aa <= t:
        return "aa"
    if s.drill_ch >= 2:
        return "drill"
    if s.exc_until > t and s.exc_policy == "asap":
        return "exc"
    if s.exc_until > t and s.exc_policy != "asap" and s.exc_policy(s, t):
        return "exc"
    if s.cs <= t:
        return "cs"
    if (not s.aa <= t and not s.cs <= t and not s.exc_until > t and s.last_gcd != "cs" and s.drill_ch < 2
            and s.fmm_until > t and (s.wf_ready <= t or s.last_action == "wf")):
        return "fmf"
    if s.drill_ch >= 1:
        return "drill"
    if s.fmm_until > t and s.fmm_until - t <= 3:
        return "fmf"
    if s.exc_until > t and s.exc_until - t <= 3:
        return "exc"
    if s.combo == 2 and combo_left > 0:
        return "clean"
    if s.combo == 1 and combo_left > 0:
        return "slug"
    return "split"


def do_gcd(s, t, g):
    if g == "clean":
        s.heat = min(100, s.heat + 5)
        add_battery(s, 10)
        s.combo = 0
    elif g == "slug":
        s.heat = min(100, s.heat + 5)
        s.combo = 2
        s.combo_until = t + COMBO
    elif g == "split":
        s.heat = min(100, s.heat + 5)
        s.combo = 1
        s.combo_until = t + COMBO
    elif g == "blazing":
        s.oh_stacks -= 1
        for n in ("cm", "dc"):
            nxt = getattr(s, n + "_next")
            if nxt is not None:
                setattr(s, n + "_next", nxt - 15.0)
        tick_charges(s, t)
    elif g == "aa":
        s.aa = t + 40.0
        add_battery(s, 20)
    elif g == "drill":
        spend(s, "drill", 20.0, t)
    elif g == "cs":
        s.cs = t + 60.0
        add_battery(s, 20)
        s.exc_until = t + 30.0
    elif g == "exc":
        s.exc_until = -1.0
        add_battery(s, 20)
    elif g == "fmf":
        s.fmm_until = -1.0
    if s.combo and s.combo_until <= t:
        s.combo = 0
    if s.wf_until > t and g:
        pass
    s.reassembled = False if g not in ("blazing",) or True else s.reassembled
    s.last_gcd = g
    s.last_action = g


def tool_charge_soon(s, t):
    rest = 8.0
    if s.aa <= t + rest:
        return True
    if s.drill_ch >= 2 or (s.drill_ch == 1 and s.drill_next is not None and s.drill_next <= t + rest):
        return True
    if s.cs <= t + rest:
        return True
    return False


def can_hypercharge(s, t):
    return s.hc_ready <= t and not overheated(s, t) and (s.heat >= 50 or s.hyperd_until > t)


def do_hypercharge(s, t):
    if s.hyperd_until > t:
        s.hyperd_until = -1.0
    else:
        s.heat -= 50
    s.hc_ready = t + 10.0
    s.oh_stacks = 5
    s.oh_until = t + 10.0
    s.last_action = "hc"


def summon(s, t):
    s.summons.append((round(t, 2), s.battery))
    s.last_summon = s.battery
    s.battery = 0
    s.queen_until = t + s.queen_active
    s.queen_ready = t + 6.0
    s.last_action = "queen"


def choose_ogcd(s, t, late, next_gcd, combat_time):
    # Robot step tracking (EmergencyAbility)
    active = s.queen_until > t
    if active and not s.was_active:
        s.step += 1
    s.was_active = active
    found = s.step < len(STEPS) and s.last_summon == STEPS[s.step][0] and s.battery == STEPS[s.step][1]
    # Emergency: Hypercharge after FMF under Wildfire; since A964 also after a Wildfire with no FMF pending
    if s.wf_until > t and (s.last_action == "fmf" or (s.wf_desync and s.fmm_until <= t)) and can_hypercharge(s, t):
        do_hypercharge(s, t)
        return "hc"
    if s.fmm_until > t and s.last_action == "wf":
        return None
    # Reassemble
    if s.reas_ch > 0 and not s.reassembled and next_gcd in ("cs", "exc", "aa"):
        spend(s, "reas", 55.0, t)
        s.reassembled = True
        s.last_action = "reas"
        return "reas"
    if s.cm_ch == 3:
        spend(s, "cm", 30.0, t)
        s.charge_uses.append(t)
        s.last_action = "cm"
        return "cm"
    if s.dc_ch == 3:
        spend(s, "dc", 30.0, t)
        s.charge_uses.append(t)
        s.last_action = "dc"
        return "dc"
    if s.barrel <= t:
        s.barrel = t + 120.0
        s.hyperd_until = t + 30.0
        s.fmm_until = t + 30.0
        s.last_action = "barrel"
        return "barrel"
    if (s.heat >= 50 or s.hyperd_until > t) and late and next_gcd == "fmf" and s.wf_ready <= t:
        s.wf_ready = t + 120.0
        s.wf_until = t + WF_TIME
        s.wf_windows.append((t, t + WF_TIME))
        s.last_action = "wf"
        return "wf"
    # A964: no Full Metal Field pending, Barrel Stabilizer not back within Wildfire's duration, Hypercharge may go
    if (s.wf_desync and late and s.wf_ready <= t and not overheated(s, t) and s.fmm_until <= t
            and s.barrel > t + WF_TIME and not tool_charge_soon(s, t) and can_hypercharge(s, t)):
        s.wf_ready = t + 120.0
        s.wf_until = t + WF_TIME
        s.wf_windows.append((t, t + WF_TIME))
        s.last_action = "wf"
        return "wf"
    # UseQueen
    if not active and s.queen_ready <= t:
        if s.battery == 60 and s.last_gcd == "exc" and combat_time < 15:
            summon(s, t)
            return "queen"
        if found and s.battery >= 50:
            summon(s, t)
            return "queen"
        if s.cap_guard and ((next_gcd == "clean" and s.battery > 90) or (next_gcd in ("aa", "cs", "exc") and s.battery > 80)):
            summon(s, t)
            return "queen"
    # Hypercharge outside Wildfire
    combo_left = s.combo_until - t if s.combo else 0.0
    wf_in_30 = s.wf_ready <= t + 30.0
    if not s.reassembled and (not wf_in_30 or s.heat == 100) and not (0 < combo_left <= 9.0):
        if not tool_charge_soon(s, t) and can_hypercharge(s, t):
            do_hypercharge(s, t)
            return "hc"
    if next_gcd != "fmf":
        name = "cm" if stored(s, "cm", t) >= stored(s, "dc", t) else "dc"   # the one with more recast behind it
        if getattr(s, name + "_ch") > 0 and (s.hold is None or not s.hold(s, t, stored(s, name, t))):
            spend(s, name, 30.0, t)
            s.charge_uses.append(t)
            return name
    return None


def stored(s, name, t):
    """Seconds of recast an action has gathered, 90 with three charges."""
    nxt = getattr(s, name + "_next")
    return 90.0 if nxt is None else getattr(s, name + "_ch") * 30.0 + 30.0 - max(0.0, nxt - t)


def run(fight=600.0, excavator_policy="asap", queen_active=QUEEN_ACTIVE, trace=False, cap_guard=True,
        barrel_offset=0.0, wf_desync=True, hold=None):
    s = new_state(excavator_policy, queen_active, cap_guard)
    s.hold = hold
    s.barrel = barrel_offset   # > 0: Barrel Stabilizer comes back later than Wildfire, as after a job change
    s.wf_desync = wf_desync
    # countdown: Reassemble at -4.75 (one charge spent), Air Anchor at 0
    s.reassembled = True
    t = 0.0
    log = []
    while t < fight:
        tick_charges(s, t)
        g = choose_gcd(s, t)
        do_gcd(s, t, g)
        s.ws_times.append(t)
        if g == "blazing":
            pass
        if s.wf_until > t:
            pass
        gl = OH_GCD if g == "blazing" else GCD
        nxt_t = t + gl
        slots = [t + 0.7] if gl < 2 else [t + 0.7, t + 1.4]
        for i, st in enumerate(slots):
            tick_charges(s, st)
            ng = choose_gcd(s, nxt_t)
            o = choose_ogcd(s, st, late=(i == len(slots) - 1), next_gcd=ng, combat_time=st)
            if trace:
                log.append((round(st, 2), "o", o, s.battery, s.heat))
        if trace:
            log.append((round(t, 2), "g", g, s.battery, s.heat))
        t = nxt_t
    return s, log


BALANCE = [(7.5, 60), (68.25, 90), (121.5, 100), (158.25, 50), (188.25, 60), (240.75, 100), (278.25, 50), (306.5, 70),
           (360.75, 100), (398.25, 50), (430.0, 80), (480.75, 100), (518.75, 50), (548.25, 60)]


# Auto Crossbow against Blazing Shot. Job guide, patch 7.5: Auto Crossbow 180 to every enemy in its cone; Blazing
# Shot 240, raised by 20 under Overheated ("single-target weaponskills"), takes 15 s off the recast of both Double
# Check and Checkmate; each of those hits 180, 30 % less for every further enemy around its target, recast 30 s.
CROSSBOW, SHOT, OVERHEAT, CUT = 180, 240, 20, 15
CUT_FIRST, CUT_FALLOFF, CUT_RECAST = 180, 0.30, 30.0


def blazing_value(reached):
    """Blazing Shot plus the share of a Double Check and a Checkmate its recast cut buys, both reaching `reached`."""
    per_cut = CUT_FIRST + CUT_FIRST * (1 - CUT_FALLOFF) * (max(1, reached) - 1)
    return SHOT + OVERHEAT + 2 * min(1.0, CUT / CUT_RECAST) * per_cut


def crossbow_wins(cone, reached):
    return CROSSBOW * cone > blazing_value(reached)


def breakpoint(outside):
    """The fewest enemies in the cone from which Auto Crossbow wins, with `outside` of them beyond the cut's reach."""
    for cone in range(1, 20):
        if crossbow_wins(cone, cone - outside):
            return cone
    return None


# Flamethrower against the filler (part 3). The Balance's filler: Heated combo on 1-2 enemies, Scattergun on 3+.
FLAME_TICK, FLAME_HITS, FLAME_SECONDS = 120, 11, 10.0
AUTO_LOST = (60, 100)   # estimate: one shot of 80 to 100 potency every 2.6 to 3.3 s, per GCD
COMBO_AVG, COMBO_HEAT, COMBO_BATTERY = (220 + 320 + 420) / 3, 5, 10 / 3
SCATTER, SCATTER_HEAT = 130, 10
BATTERY_VALUE = 2367 / 100
HYPERCHARGE_HEAT, HYPERCHARGE_SHOTS, HYPERCHARGE_GCDS = 50, 5, 3


def filler_raw(n):
    return COMBO_AVG if n < 3 else SCATTER * n


def heat_value(n):
    """Potency one Heat adds: the Hypercharge window it buys over the filler GCDs that window displaces."""
    window = HYPERCHARGE_SHOTS * max(blazing_value(n), CROSSBOW * n)
    return (window - HYPERCHARGE_GCDS * filler_raw(n)) / HYPERCHARGE_HEAT


def filler_with_gauge(n):
    heat, battery = (COMBO_HEAT, COMBO_BATTERY) if n < 3 else (SCATTER_HEAT, 0)
    return filler_raw(n) + heat * heat_value(n) + battery * BATTERY_VALUE


def flamethrower(n):
    """Flamethrower's potency in the time of one GCD."""
    return FLAME_TICK * FLAME_HITS * (GCD / FLAME_SECONDS) * n


def flame_breakpoint(gauge_usable):
    for n in range(1, 20):
        if flamethrower(n) > (filler_with_gauge(n) if gauge_usable else filler_raw(n)) + AUTO_LOST[1]:
            return n
    return None


def wildfire_potency(s, fight):
    """Wildfire's potency over the fight: each window counts the weaponskills landed in it, six at most."""
    total = 0
    for start, end in s.wf_windows:
        if end <= fight:
            total += WF_PER_STACK * min(WF_STACKS, sum(1 for w in s.ws_times if start < w <= end))
    return total


def wildfire_grid():
    """Part 4 (A964): Barrel Stabilizer back 0 to 110 s after Wildfire (a job change, a death), fights of 3 to 15
    minutes - Wildfire's potency with the next Overheat against waiting for Full Metal Field."""
    gains = []
    for offset in range(0, 120, 10):
        for minutes in range(3, 16):
            fight = minutes * 60.0
            new = wildfire_potency(run(fight, barrel_offset=float(offset))[0], fight)
            old = wildfire_potency(run(fight, barrel_offset=float(offset), wf_desync=False)[0], fight)
            gains.append((offset, minutes, new - old, new, old))
    return gains


# Part 5. The buffs of each fight as (kind, second it was laid); a tincture lasts 30 s, a raid buff 20 s and comes back
# after 120 s. The rise of the two actions' damage: tincture 8 %, Chain Stratagem 10 % critical rate, the others by text.
BUFFS = {"T": (30.0, 0.08), "C": (20.0, 0.05), "V": (20.0, 0.05), "A": (20.0, 0.03), "E": (20.0, 0.05), "S": (20.0, 0.05)}
RECORDED = [
    (337, [("T", 12.2), ("A", 16.4), ("E", 17.7), ("S", 17.7), ("C", 20.9), ("E", 138.1), ("A", 139.5), ("S",
          140.7), ("C", 149.9), ("E", 260.0), ("S", 261.7), ("A", 266.3), ("C", 276.3)]),
    (167, [("A", 2.3), ("E", 8.8), ("C", 19.2), ("S", 33.5), ("E", 129.5), ("A", 131.1), ("C", 146.1), ("S",
          154.3)]),
    (257, [("T", 3.9), ("E", 10.4), ("A", 11.2), ("S", 11.7), ("C", 15.5), ("E", 130.9), ("A", 131.9), ("S",
          139.3), ("C", 142.5), ("E", 252.4), ("A", 253.4)]),
    (279, [("T", 3.9), ("A", 8.3), ("E", 10.5), ("S", 14.7), ("C", 15.1), ("A", 129.0), ("E", 131.2), ("C",
          135.8), ("S", 137.8), ("A", 250.1), ("E", 251.0), ("S", 259.9), ("C", 270.2)]),
    (162, [("C", 39.4), ("A", 67.8), ("E", 75.0)]),
    (323, [("T", 3.8), ("E", 8.3), ("A", 8.3), ("S", 11.8), ("C", 15.5), ("A", 129.9), ("C", 142.6), ("E", 151.2),
          ("A", 254.6), ("C", 271.2)]),
    (326, [("T", 0.6), ("A", 5.3), ("V", 13.5), ("C", 19.4), ("A", 130.3), ("V", 137.6), ("C", 145.5), ("A",
          173.3), ("A", 253.0), ("C", 272.4), ("V", 278.8), ("A", 300.5)]),
    (208, [("A", 9.1), ("C", 9.7), ("V", 17.6), ("A", 130.3), ("V", 199.4), ("C", 201.2)]),
]
KEEP_UNTIL_NEARLY_FULL = 85.0   # full within this GCD and the next, as the rule before A1336 kept them
SHIFTS = (0.0, -3.0, 3.0, -6.0, 6.0)


def charges_in(fight, buffs, rule, horizon=0.0):
    """(uses, uses in a window, potency) of both actions under `rule`: ready, full or clock."""
    def open_now(t):
        return [k for k, a in buffs if a <= t < a + BUFFS[k][0]]

    def hold(s, t, have):
        if overheated(s, t) or open_now(t):
            return False
        if rule == "full":
            return have < KEEP_UNTIL_NEARLY_FULL
        last = {k: a for k, a in sorted(buffs, key=lambda b: b[1]) if a <= t and k != "T"}
        due = [max(0.0, a + 120.0 - t) for a in last.values() if a + 120.0 - t >= -GCD]
        return bool(due) and min(due) <= horizon and min(due) < 90.0 - have

    uses = run(fight, hold=None if rule == "ready" else hold)[0].charge_uses
    potency = 0.0
    for t in uses:
        worth = CUT_FIRST
        for k in set(open_now(t)):
            worth *= 1.0 + BUFFS[k][1]
        potency += worth
    return len(uses), sum(1 for t in uses if open_now(t)), potency


def charge_rules(horizons=(5.0, 10.0, 20.0, 40.0, 60.0)):
    """Part 5: each rule over the recorded fights and their shifts, as (name, uses, in a window, potency)."""
    rows = []
    for name, rule, horizon in [("ready", "ready", 0.0), ("nearly full", "full", 0.0)] \
            + [(f"last {h:.0f} s before a buff", "clock", h) for h in horizons]:
        total = [0, 0, 0.0]
        for fight, buffs in RECORDED:
            for shift in SHIFTS:
                got = charges_in(float(fight), [(k, max(0.0, a + shift)) for k, a in buffs], rule, horizon)
                total = [x + y for x, y in zip(total, got)]
        rows.append((name, *total))
    return rows


def self_test():
    # Hand-computed: three enemies, all reached: 540 against 260 + 2 * 0.5 * (180 + 2 * 126) = 692.
    assert abs(blazing_value(3) - 692) < 1e-9, blazing_value(3)
    assert not crossbow_wins(3, 3) and crossbow_wins(3, 1), "three enemies: Blazing Shot unless two stand outside"
    # The Balance: "Blazing Shot on 1-5, Auto Crossbow on 6+"; "If 1 target is out of range, Auto Crossbow is a gain
    # on 4+ targets".
    assert breakpoint(0) == 6, breakpoint(0)
    assert breakpoint(1) == 4, breakpoint(1)
    # Flamethrower: The Balance, "If gauge is not usable, beats filler on 2+"; on one enemy it loses either way. With the
    # gauge and the auto-attacks the channel stops counted two enemies are even, and three are ahead by the worst estimate.
    assert flame_breakpoint(gauge_usable=False) == 2, flame_breakpoint(False)
    assert flame_breakpoint(gauge_usable=True) == 3, flame_breakpoint(True)
    assert flamethrower(1) < filler_raw(1) + AUTO_LOST[0] and flamethrower(1) < filler_with_gauge(1)
    assert abs(flamethrower(2) - 660) < 1e-9, flamethrower(2)
    assert filler_with_gauge(2) + AUTO_LOST[0] < flamethrower(2) < filler_with_gauge(2) + AUTO_LOST[1], filler_with_gauge(2)
    assert flamethrower(3) > filler_with_gauge(3) + AUTO_LOST[1], filler_with_gauge(3)
    # Queen: no battery lost with the cap guard, the opener and one-minute summons as The Balance has them.
    s, _ = run()
    assert s.wasted == 0, s.wasted
    assert [b for _, b in s.summons[:2]] == [60, 90], s.summons[:2]
    assert abs(s.summons[0][0] - BALANCE[0][0]) < GCD and abs(s.summons[1][0] - BALANCE[1][0]) < GCD, s.summons[:2]
    # Constructed defect: without the summon that guards the cap, battery is lost - a silent zero would not be.
    broken, _ = run(cap_guard=False)
    assert broken.wasted > 0, "the cap guard switched off must show as lost battery"
    # The Balance's even-minute Queens follow Air Anchor at 100 battery.
    assert all(b == 100 for t, b in BALANCE if 115 <= t % 120 or t % 120 <= 5), BALANCE
    # Part 4: aligned at the start, both rules cast every Wildfire with six stacks; offset, the new rule never loses.
    aligned = run(600.0)[0]
    assert all(min(WF_STACKS, sum(1 for w in aligned.ws_times if a < w <= b)) == WF_STACKS
               for a, b in aligned.wf_windows if b <= 600.0), aligned.wf_windows
    assert all(g >= 0 for _, _, g, _, _ in wildfire_grid()), "Wildfire with the next Overheat lost potency"
    # Part 5: with no buff at all a kept charge can only be lost, and every use is worth its bare potency.
    ready, kept = charges_in(300.0, [], "ready"), charges_in(300.0, [], "full")
    assert ready[1] == 0 and ready[2] == ready[0] * CUT_FIRST and kept[0] < ready[0], (ready, kept)
    # Constructed: a buff over the whole fight makes every use land in it, whichever rule.
    assert charges_in(20.0, [("E", 0.0)], "full")[1] == charges_in(20.0, [("E", 0.0)], "ready")[0]
    rows = charge_rules(horizons=())
    assert rows[1][2] > rows[0][2] and rows[1][3] < rows[0][3], "keeping them puts more in the window and loses potency"
    print("self-test ok: breakpoints 6 and 4 as The Balance states them, Flamethrower from 2 without the gauge and 3 with it, no"
          " battery lost, the switched-off cap guard shows as lost battery")


if __name__ == "__main__":
    self_test()
    s, log = run(trace="-t" in sys.argv)
    print("RSR summons (time s, battery):")
    for x in s.summons:
        print("  ", x)
    print("battery lost to overcap:", s.wasted)
    print("The Balance:", BALANCE)
    print("Auto Crossbow from (enemies in the cone): all reached", breakpoint(0), "- one outside", breakpoint(1),
          "- two outside", breakpoint(2))
    print("Flamethrower per GCD against the filler (enemies: flamethrower / filler / filler with gauge):")
    for n in range(1, 7):
        print(f"   {n}: {flamethrower(n):.0f} / {filler_raw(n):.0f} / {filler_with_gauge(n):.0f}")
    g = wildfire_grid()
    print(f"Wildfire without a pending Full Metal Field ({len(g)} cases, Barrel Stabilizer 0-110 s later, 3-15 min):"
          f" gain {min(x[2] for x in g)} to {max(x[2] for x in g)} potency, higher in {sum(1 for x in g if x[2] > 0)},"
          f" lower in {sum(1 for x in g if x[2] < 0)}; six stacks in every window:"
          f" {all(n % (WF_PER_STACK * WF_STACKS) == 0 for _, _, _, n, _ in g)}")
    print("Double Check and Checkmate over the recorded fights (uses, in a window, potency against 'ready'):")
    rows = charge_rules()
    for name, uses, inside, potency in rows:
        print(f"   {name}: {uses}, {inside}, {100 * (potency / rows[0][3] - 1):+.2f} %")
    if "-t" in sys.argv:
        for e in log:
            print(e)
