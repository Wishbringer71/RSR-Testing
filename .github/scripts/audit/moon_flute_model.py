#!/usr/bin/env python3
"""When the Blue Mage's Moon Flute goes: at the first window that pays, or at the best one within reach.

Model of concept 01, "Mondflöte": one target, DPS mimicry, 2.5 s GCD, Sonic Boom as the filler, potencies and recasts from
the effect texts (Action sheet). Moon Flute raises damage by 50 % for 15 s, then 15 s without any action.

  first  goes as soon as a window begun now gains more than Waning costs; a multi-hit spell counts one hit, a spell ready in
         the last moment of Waxing counts in full, one that comes back in Waning costs nothing
  plan   weighs a start now against each start within Waxing's length: full potencies, the spells held for it and those that
         stand still in Waning priced by their potency per second of recast, a later start by the share of a cycle it costs;
         a spell waits only while the wait is shorter than the raise times its recast

Left out: critical hits, movement, raid buffs, more than one enemy, Phantom Flurry's second use (its five ticks count: the
channel runs on past the end of Waxing at no GCD). Run: moon_flute_model.py [--self-test]
"""
import sys

GCD, FILLER, WAXING, WANING, RAISE = 2.5, 210.0, 15.0, 15.0, 0.5
# recast, potency the "first" rule reads, whole potency, GCDs taken (0 = ability)
SPELLS = {
    "Quasar": (60, 300, 300, 0), "Shock Strike": (60, 400, 400, 0), "Feather Rain": (30, 220, 300, 0),
    "Glass Dance": (90, 350, 350, 0), "Nightbloom": (120, 400, 1900, 0), "Sea Shanty": (120, 500, 500, 0),
    "Being Mortal": (120, 800, 800, 0), "Surpanakha": (120, 800, 1400, 0), "Phantom Flurry": (120, 200, 1000, 0),
    "The Rose of Destruction": (30, 400, 400, 1), "Matra Magic": (120, 50, 1200, 2), "Triple Trident": (90, 150, 1350, 3),
    "Winged Reprobation": (90, 300, 1300, 4),
}
BREATH = (60, 0, 3600, 2)  # 120 every 3 s for 60 s, under Bristle
DOTS = {"Breath of Magic"}
# Lists, not sets: of two spells worth the same per GCD the first goes, and a set's order changes with every run of Python.
SETS = {
    "whole set": list(SPELLS),
    "no 120 s spells": ["Quasar", "Shock Strike", "Feather Rain", "Glass Dance", "The Rose of Destruction", "Triple Trident",
                        "Winged Reprobation"],
    "small set": ["Quasar", "Feather Rain", "The Rose of Destruction"],
    "abilities only": ["Quasar", "Shock Strike", "Feather Rain", "Nightbloom", "Sea Shanty", "Being Mortal", "Surpanakha"],
}


def worth_first(ready, spells, now, left):
    gain_span, loss_span = min(WAXING, left), min(WANING, max(0.0, left - WAXING))
    burst = gcds = 0
    for name, at in ready.items():
        if at <= now + gain_span:
            burst += spells[name][1]
            gcds += 1 if spells[name][3] else 0
    return RAISE * (burst + FILLER * max(0.0, gain_span / GCD - gcds)) - FILLER * (1 + loss_span / GCD)


def worth_plan(ready, spells, now, delay, left):
    start = now + delay + GCD  # Waxing begins as the flute's cast ends
    left -= delay + GCD
    if left <= 0:
        return float("-inf")
    gain_span, loss_span = min(WAXING, left), min(WANING, max(0.0, left - WAXING))
    burst = gcds = held = 0.0
    # The spells of a GCD by potency per GCD: Waxing holds only as many as it has GCDs.
    for name in sorted(ready, key=lambda n: -(spells[n][2] / spells[n][3] if spells[n][3] else float("inf"))):
        recast, _, potency, taken = spells[name]
        at = max(ready[name], now)
        if name in DOTS:
            potency *= min(1.0, max(0.0, left) / recast)
        rate = potency / recast
        if at < start:
            if start - at < RAISE * recast:
                held += (start - at) * rate
                at = start
            else:
                at += recast
        if at <= start + gain_span - max(1, taken) * GCD and (gcds + taken) * GCD <= gain_span:
            burst += potency
            gcds += taken
        elif at < start + gain_span + loss_span:
            held += (start + gain_span + loss_span - at) * rate
    return RAISE * (burst + FILLER * max(0.0, gain_span / GCD - gcds)) - FILLER * (1 + loss_span / GCD) - held


def decide(policy, ready, spells, now, left):
    """(flute goes now, the spells that wait for it)."""
    if policy == "none":
        return False, set()
    if policy == "first":
        return worth_first(ready, spells, now, left) > 0, set()
    cycle = max(s[0] for s in spells.values())
    best, best_delay = float("-inf"), 0.0
    for step in range(int(WAXING / GCD) + 1):
        delay = step * GCD
        worth = worth_plan(ready, spells, now, delay, left) * (1 - delay / cycle)
        if worth > best + 1e-6:
            best, best_delay = worth, delay
    if best <= 0:
        return False, set()
    waits = {n for n in ready if best_delay - max(0.0, ready[n] - now) < RAISE * spells[n][0]} if best_delay else set()
    return best_delay == 0, waits


def fight(length, policy, names, breath=False):
    spells = {n: SPELLS[n] for n in names}
    if breath:
        spells["Breath of Magic"] = BREATH
    ready = {n: 0.0 for n in spells}
    now, waxing_until, damage, flutes = 0.0, -1.0, 0.0, 0
    while now < length:
        waxing = now < waxing_until - 1e-9
        waits = set()
        if not waxing:
            go, waits = decide(policy, ready, spells, now, length - now)
            if go:
                now += GCD
                waxing_until = now + WAXING
                flutes += 1
                continue
        raised = 1 + RAISE if waxing else 1.0
        room = round((waxing_until - now) / GCD) if waxing else 99
        ripe = [n for n in spells if spells[n][3] and ready[n] <= now and n not in waits and spells[n][3] <= room
                and spells[n][2] / spells[n][3] > FILLER]
        start = now
        if ripe:
            pick = max(ripe, key=lambda n: spells[n][2] / spells[n][3])
            recast, _, potency, taken = spells[pick]
            if pick == "Breath of Magic":
                potency *= min(1.0, (length - now) / recast)
            ready[pick] = now + recast
            now += taken * GCD
        else:
            potency, taken = FILLER, 1
            now += GCD
        damage += potency * raised
        slots = 2 * taken
        for name in sorted((n for n in spells if not spells[n][3] and ready[n] <= start + 1e-9 and n not in waits),
                           key=lambda n: -spells[n][2]):
            need = 2 if name == "Surpanakha" else 1
            if slots >= need:
                damage += spells[name][2] * raised
                ready[name] = start + spells[name][0]
                slots -= need
        if waxing and now >= waxing_until - 1e-9:
            now = waxing_until + WANING
    return damage, flutes


def table(lengths=range(60, 601, 15)):
    rows = []
    for breath in (False, True):
        for title, names in SETS.items():
            runs = {p: [fight(t, p, names, breath) for t in lengths] for p in ("none", "first", "plan")}
            ratio = [b[0] / a[0] - 1 for a, b in zip(runs["first"], runs["plan"])]
            over_none = [b[0] / a[0] - 1 for a, b in zip(runs["none"], runs["plan"])]
            rows.append((breath, title, sum(ratio) / len(ratio), min(ratio), max(ratio), sum(over_none) / len(over_none),
                         runs["first"][-1][1], runs["plan"][-1][1]))
    return rows


def self_test():
    names = SETS["whole set"]
    spells = {n: SPELLS[n] for n in names}
    fresh = {n: 0.0 for n in names}
    assert decide("plan", fresh, spells, 0.0, 600.0)[0], "a full burst at the pull goes at once"
    used = {n: 100.0 for n in names}
    assert not decide("plan", used, spells, 0.0, 600.0)[0], "no window without a burst"
    soon = dict(fresh, **{n: 14.0 for n in names if SPELLS[n][0] == 120})
    go, waits = decide("plan", soon, spells, 0.0, 600.0)
    assert not go and "Quasar" in waits, "the 60 s spells wait for the 120 s spells ready in 14 s"
    assert decide("first", soon, spells, 0.0, 600.0)[0], "the first-window rule goes at once there"
    assert fight(600, "none", names)[1] == 0
    assert all(isinstance(spells_of, list) for spells_of in SETS.values()), "a set without an order gives each run other figures"
    for row in table():
        assert row[2] > -0.001, f"the plan loses to the first window: {row}"
        assert row[5] > 0, f"the plan loses to no flute at all: {row}"
    print("moon_flute_model: self-test passed")


if __name__ == "__main__":
    if "--self-test" in sys.argv:
        self_test()
        sys.exit(0)
    print(f"{'set':34}{'plan/first':>12}{'worst':>9}{'best':>9}{'plan/none':>12}  flutes in 600 s")
    for breath, title, mean, low, high, none, first, plan in table():
        name = title + (" + Breath of Magic" if breath else "")
        print(f"{name:34}{mean:>12.2%}{low:>9.2%}{high:>9.2%}{none:>12.2%}  {first} / {plan}")
