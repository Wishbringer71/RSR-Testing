#!/usr/bin/env python3
"""When a spell should still begin although the player will step off before a hit (concept 03, "Zauberbeginn vor dem
eigenen Gehen", A1339).

The player leaves a hit a varying number of seconds before it lands. A spell he breaks costs the time already cast; a
spell held back costs what an instant GCD is worth less than it. The rule knows his measured leads, not the next one, and
not how much less the instant is worth. Compared, in seconds of a spell's worth lost per decision:

  median    begin when the spell ends before "landing less the median lead"
  expected  begin when the expected loss over his leads is below the loss of an instant, the instant taken as worth half
            (`MoveForecast.StartCostsMore`)
  longest   begin only before the longest lead measured

He does not leave every hit: one he stands through breaks no spell. STAYS compares the expected loss over his leads alone
with the one that counts such a hit as a lead that never comes (A1844).

Usage: python3 .github/scripts/audit/cast_start_model.py [--self-test]
"""
import math
import random
import sys

GCD = 2.5
HALF = 0.5
MEDIAN_LEAD = 1.8
DRAWS = 6000
STAYS = (0.0, 0.25, 0.5, 0.75)
NEVER = -math.inf              # the lead of a hit he stands through


def median(samples):
    s = sorted(samples)
    mid = len(s) // 2
    return s[mid] if len(s) % 2 else (s[mid - 1] + s[mid]) / 2


def expected_start(leads, landing, cast, instant_loss=HALF):
    """Whether to begin: the expected loss of a broken spell against that of an instant; leads he has passed are out."""
    ahead = [x for x in leads if x < landing] or leads
    broken = [landing - x for x in ahead if x > landing - cast]
    return sum(max(0.0, e) + instant_loss * GCD for e in broken) / len(ahead) < instant_loss * GCD


RULES = {
    'median': lambda leads, landing, cast: cast <= landing - median(leads),
    'expected': expected_start,
    'longest': lambda leads, landing, cast: cast <= landing - max(leads),
}


def loss(rule, instant_loss, cast, spread, measured, seed=7):
    """The mean loss per decision, over landings spread evenly from half a second to five seconds after the spell."""
    rng = random.Random(seed)
    total = 0.0
    for _ in range(DRAWS):
        leads = [MEDIAN_LEAD * math.exp(rng.gauss(0, spread)) for _ in range(measured)]
        landing = rng.uniform(0.5, cast + 5)
        lead = MEDIAN_LEAD * math.exp(rng.gauss(0, spread))
        if cast >= landing or lead >= landing:   # refused by the certain hit, or he walks already
            continue
        if not rule(leads, landing, cast):
            total += instant_loss * GCD
        elif lead > landing - cast:
            total += landing - lead + instant_loss * GCD
    return total / DRAWS


def loss_with_stays(counted, stays, cast, measured, instant_loss=HALF, spread=0.45, seed=11):
    """The mean loss per decision when he stands through a share of the hits, those counted among the leads or not."""
    rng = random.Random(seed)
    total = 0.0
    for _ in range(DRAWS):
        leads = [NEVER if rng.random() < stays else MEDIAN_LEAD * math.exp(rng.gauss(0, spread)) for _ in range(measured)]
        known = leads if counted else [x for x in leads if x != NEVER]
        landing = rng.uniform(0.5, cast + 5)
        lead = NEVER if rng.random() < stays else MEDIAN_LEAD * math.exp(rng.gauss(0, spread))
        if cast >= landing or lead >= landing:
            continue
        if known and not expected_start(known, landing, cast):
            total += instant_loss * GCD
        elif lead > landing - cast:
            total += landing - lead + instant_loss * GCD
    return total / DRAWS


def self_test():
    # One lead of 2 s, a hit in 4 s: a spell of 1.5 s ends before he leaves, one of 2.5 s does not.
    assert expected_start([2.0], 4.0, 1.5)
    assert not expected_start([2.0], 4.0, 2.5)
    # One of ten leads breaks it after 1 s: 0.1 * (1 + 1.25) = 0.225 against 1.25.
    assert expected_start([3.0] + [0.5] * 9, 4.0, 2.5)
    # A long spell broken in one case of four after 6 s: 0.25 * 7.25 = 1.81 against 1.25, where the median lets it begin.
    assert not expected_start([3.0, 0.5, 0.5, 0.5], 9.0, 8.0)
    assert RULES['median']([3.0, 0.5, 0.5, 0.5], 9.0, 8.0)
    # He stood through every second hit: 0.5 * (1 + 1.25) = 1.13 against 1.25, where his leads alone hold the spell back.
    assert expected_start([3.0, NEVER], 4.0, 2.5) and not expected_start([3.0], 4.0, 2.5)
    # Once he has passed every lead, the hits he stood through say he stays.
    assert expected_start([3.0, NEVER], 2.8, 2.5) and not expected_start([3.0], 2.8, 2.5)
    # With the instant as good as the spell, holding back costs nothing.
    assert not expected_start([3.0, 0.5], 4.0, 2.5, instant_loss=0.0)
    print('self-test ok: kept and broken spells, a rare break, a long spell the median lets begin')


def main():
    self_test()
    if '--self-test' in sys.argv:
        return 0
    print('cast spread leads | instant loses 10 / 50 / 90 %: ' + ', '.join(RULES))
    for spread in (0.3, 0.6):
        for cast in (1.5, 2.5, 8.0):
            for measured in (3, 15):
                row = [' '.join(f'{loss(rule, r, cast, spread, measured):.3f}' for r in (0.1, 0.5, 0.9))
                       for rule in RULES.values()]
                print(f'{cast:4} {spread:6} {measured:5} | ' + ' | '.join(row))
    print('stays cast leads | leads alone, hits stood through counted')
    for stays in STAYS:
        for cast in (1.5, 2.5, 8.0):
            for measured in (5, 20):
                alone, counted = (loss_with_stays(c, stays, cast, measured) for c in (False, True))
                print(f'{stays:5} {cast:4} {measured:5} | {alone:.3f} {counted:.3f}')
    return 0


if __name__ == '__main__':
    sys.exit(main())
