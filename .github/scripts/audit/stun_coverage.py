#!/usr/bin/env python3
"""Stun coverage of Holy with and without the insertion, for the concept in docs/rotation-flow/08.

Not a code scanner - a model calculator that replays the game's stun rule GCD by GCD. The rule was read from
28 logs (22.12.2026, one caster per enemy) and predicts the reported effect of 3,238 of 3,409 hits; the misses lie
where hit and landing nearly coincide or the delay changed from one stun to the next:

* A stun is decided at the hit and lands later, `delay` seconds after it. Its length is 4 s, halved once per
  stun that has landed by the time of the hit; after three landings the enemy is immune.
* A hit while a longer stun runs is reported as without effect. It changes nothing and uses nothing up.
* A hit before the earlier stun has landed is put on at the earlier length and uses an application up.

The last point decides what the insertion is worth. The delay differs from enemy to enemy in the same pack
(2.14 to 2.93 s between the 5th and 95th percentile), so a second Holy one recast after the first always meets
some enemies before their stun has landed.

--slow weighs waiting out a slow on the pack (Arm's Length, 15 s, a sixth fewer attacks) against stunning at once, per
remaining life of an enemy: a second stunned in the slow counts 1/1.2, and the held GCDs cost the White Mage a fifth of
its share of the party's damage (18 %), which keeps the pack alive longer.

Usage: python3 .github/scripts/audit/stun_coverage.py [--slow] [gcd_seconds] [cast_seconds]
       Holy's own values: 2.5 1.5, under Presence of Mind 2.0 1.2 (sheet Action, A849).
"""
import sys

# Holy stuns 4 s, halved with each landed application; three use an enemy up.
BASE = 4.0
APPLICATIONS = 3
# Seconds from hit to landing: the middle of each tenth of 961 first stuns in the same logs.
DELAYS = [2.14, 2.14, 2.27, 2.28, 2.40, 2.41, 2.54, 2.67, 2.68, 2.93]
CASTS = 9
EPS = 1e-9


def replay(hits, delay):
    """Effects ('on', 'none', 'immune') and stunned intervals of one enemy hit at the given times."""
    flying, landed, end, intervals, effects = [], 0, -1.0, [], []

    def land(now):
        nonlocal landed, end
        while flying and flying[0][0] <= now + EPS:
            at, length = flying.pop(0)
            landed += 1
            if at + length > end:
                if intervals and at <= intervals[-1][1] + EPS:
                    intervals[-1][1] = at + length
                else:
                    intervals.append([at, at + length])
                end = at + length

    for hit in hits:
        land(hit)
        if landed >= APPLICATIONS:
            effects.append('immune')
            continue
        length = BASE / 2 ** landed
        if end - hit > length + EPS:
            effects.append('none')
            continue
        effects.append('on')
        flying.append((hit + delay, length))
    land(float('inf'))
    return effects, intervals


def covered(intervals, until):
    return sum(min(b, until) - a for a, b in intervals if a < until)


def holy_hits(gcd, cast, delay, insert):
    """When Holy hits. With `insert`, the GCD right after a Holy goes elsewhere while the running stun outlasts the
    landing of a Holy cast now."""
    hits, after_holy, t = [], False, 0.0
    for _ in range(CASTS):
        if insert and after_holy:
            _, intervals = replay(hits, delay)
            left = intervals[-1][1] - t if intervals else 0.0
            if left > cast + delay + EPS:
                after_holy = False
                t += gcd
                continue
        hits.append(t + cast)
        after_holy = True
        t += gcd
    return hits


def expected(gcd, cast, insert, until):
    return sum(covered(replay(holy_hits(gcd, cast, d, insert), d)[1], until) for d in DELAYS) / len(DELAYS)


SLOW = 15.0
SLOWED = 1 / 1.2
HOLD_COST = 0.2 * 0.18


def slow_gain(gcd, cast, life):
    """Seconds of full damage prevented per enemy by waiting until the first stun lands at the end of the slow, over
    stunning at once, for an enemy that lives `life` seconds from the slow's beginning."""
    held = SLOW - cast - min(DELAYS)
    longer = HOLD_COST * min(held, life)

    def prevented(start, until):
        total = 0.0
        for d in DELAYS:
            for a, b in replay(holy_hits(gcd, cast, d, True), d)[1]:
                a, b = a + start, min(b + start, until)
                if b > a:
                    inside = max(0.0, min(b, SLOW) - a)
                    total += inside * SLOWED + (b - a - inside)
        return total / len(DELAYS)

    return prevented(held, life + longer) - prevented(0.0, life) - longer


def self_test():
    # Sequences as the logs hold them: hit times, delay, reported effects.
    seen = [
        ([0.0, 4.9, 7.3, 9.8, 14.6], 2.27, ['on', 'on', 'none', 'on', 'immune']),
        ([0.0, 2.4, 12.4], 2.27, ['on', 'none', 'on']),
        ([0.0, 2.4, 6.5, 10.4], 2.53, ['on', 'on', 'none', 'on']),
        ([0.0, 1.9, 3.9, 5.8, 7.8, 9.8, 11.7], 2.27, ['on', 'on', 'none', 'none', 'on', 'on', 'immune']),
    ]
    for hits, delay, effects in seen:
        assert replay(hits, delay)[0] == effects, (hits, replay(hits, delay)[0])

    # A hit into the running stun uses nothing up: the next one still lasts 2 s, not 1 s.
    _, intervals = replay([0.0, 2.5, 5.0], 2.27)
    assert abs(covered(intervals, 99) - 6.0) < 1e-6, intervals
    # A hit before the landing does: two stuns of 4 s in one stretch, then 1 s.
    effects, intervals = replay([0.0, 2.0, 8.0], 2.5)
    assert effects == ['on', 'on', 'on'] and len(intervals) == 2, (effects, intervals)
    assert abs(covered(intervals, 99) - 7.0) < 1e-6, intervals
    # A fourth hit after three landings finds the enemy immune.
    assert replay([0.0, 8.0, 14.0, 20.0], 2.4)[0][-1] == 'immune'

    # The insertion changes nothing for an enemy whose stun has landed before the second hit, and gains for the others.
    for until in (6, 8, 10, 12, 15, 30):
        same = [covered(replay(holy_hits(2.5, 1.5, 2.27, i), 2.27)[1], until) for i in (False, True)]
        assert abs(same[0] - same[1]) < 1e-6, (until, same)
    assert expected(2.5, 1.5, True, 30) > expected(2.5, 1.5, False, 30) + 0.5
    # Waiting out a slow loses the stun on an enemy that dies in it and gains on one that outlives the chain after it.
    assert slow_gain(2.5, 1.5, 15) < -4 and slow_gain(2.5, 1.5, 24) < 0 < slow_gain(2.5, 1.5, 26) < 1.2
    # It costs one Holy.
    assert len(holy_hits(2.5, 1.5, 2.41, False)) - len(holy_hits(2.5, 1.5, 2.41, True)) == 1
    print('self-test ok: logged sequences, no effect, hits before the landing, immunity, insertion\n')


if __name__ == '__main__':
    self_test()
    numbers = [float(a) for a in sys.argv[1:] if a != '--slow']
    gcd = numbers[0] if numbers else 2.5
    cast = numbers[1] if len(numbers) > 1 else 1.5
    if '--slow' in sys.argv:
        print('remaining life from the slow on: seconds of full damage prevented by waiting, over stunning at once')
        for life in (10, 15, 18, 20, 22, 24, 26, 28, 30, 35, 40):
            print(f'{life:>5}s  {slow_gain(gcd, cast, life):+6.2f}s')
        sys.exit()
    print(f'GCD {gcd:.2f} s, cast {cast:.2f} s: seconds stunned per enemy up to a time after the first cast begins\n')
    print(f'{"until":>6}  {"Holy after Holy":>15}  {"one spell between":>17}')
    for until in (6, 8, 10, 12, 14, 16, 20, 30):
        print(f'{until:>5}s  {expected(gcd, cast, False, until):>14.2f}s  {expected(gcd, cast, True, until):>16.2f}s')
