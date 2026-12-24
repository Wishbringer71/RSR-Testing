#!/usr/bin/env python3
"""When inside the GCD an own damage buff should go: at once, or late enough that one GCD more lands under it.

Concept 03, "Der eigene Verstärker spät im GCD" (A1475). A buff of D seconds pressed at offset p of a GCD of length g works a
lag d after the press and covers floor((p + d + D) / g) GCDs. Late means the middle between the first press that covers one GCD
more and the last one that does not delay the GCD. A late press moves every later use, so the policy only waits where the
delay per use stays under a share of the GCD, and only where the room on both sides holds the scatter of the lag.

Counted is the net gain in GCDs under the buff per use: covered GCDs, less the share of a use each second of delay costs,
with a use worth WORTH GCDs under the buff (its burst included).

Run: late_buff_model.py [--self-test]
"""
import argparse
import math
import random
import statistics

LAG, SCATTER, LOCK = 0.624, 0.05, 0.63   # s; median of 1,669 presses in 30 logs, above their scatter (P10 to P90: 0.62 to 0.67); usual lock plus its rest
WORTH = 48                               # GCD units of one window: 8 GCDs and the burst bound to it


def aim(g, lasts, lag, lock):
    """The press aimed at and the room on each side of it."""
    first = (math.floor(lasts / g + 1e-6) + 1) * g - lasts - lag
    last = g - lock
    return (max(first, lock) + last) / 2, (last - max(first, lock)) / 2


def drift(g, recast):
    """Delay per use when every use goes late: the recast runs out this long before the same offset comes round again."""
    return math.ceil(recast / g - 1e-6) * g - recast


def play(g, lasts, recast, waits, seconds=1200, seed=1):
    rng = random.Random(seed)
    ready, uses, covered = LOCK, 0, 0
    offset, _ = aim(g, lasts, LAG, LOCK)
    while ready < seconds:
        n = math.floor(ready / g + 1e-9)
        press = max(ready - n * g, LOCK)
        if press > g - LOCK:
            n, press = n + 1, LOCK
        if waits and press < offset:
            press = offset
        at = n * g + press + rng.uniform(0, 0.017)
        covered += math.floor((at + max(0.0, rng.gauss(LAG, SCATTER)) + lasts) / g) - n
        uses += 1
        ready = at + recast
    delay = (ready - LOCK) / uses - recast
    return covered / uses - delay / recast * WORTH


def gain(g, lasts, recast):
    runs = [(play(g, lasts, recast, True, seed=s), play(g, lasts, recast, False, seed=s)) for s in range(40)]
    return statistics.mean(a - b for a, b in runs)


def rule(g, lasts, recast, share=0.5, room=0.1):
    if math.floor((LOCK + LAG + lasts) / g) > math.floor(lasts / g + 1e-6):
        return False                     # the first press already covers one more
    return drift(g, recast) <= share * g and aim(g, lasts, LAG, LOCK)[1] >= room


def lengths():
    return [round(1.90 + 0.01 * i, 2) for i in range(61)]


def total(share, room):
    """Mean gain per use over all GCD lengths and both recasts, waiting only where the rule says so."""
    return statistics.mean(GAINS[g, r] if rule(g, 20, r, share, room) else 0.0 for g in lengths() for r in (60, 120))


GAINS = {}


def fill():
    for g in lengths():
        for r in (60, 120):
            GAINS[g, r] = gain(g, 20, r)


def self_test():
    # The guide for the Gunbreaker: late from 2.40 to 2.44 s, at once at 2.48 to 2.50 s.
    assert all(rule(g, 20, 60) for g in (2.40, 2.41, 2.42, 2.43, 2.44)), "late range"
    assert not any(rule(g, 20, 60) for g in (2.45, 2.46, 2.47, 2.48, 2.49, 2.50)), "early range"
    assert not rule(2.33, 20, 60) and abs(gain(2.33, 20, 60)) < 0.05, "nothing to win where the first press covers it"
    assert gain(2.42, 20, 60) > 0.2 and gain(2.47, 20, 60) < 0, "the gain behind both"
    # A recast that is a whole number of GCDs has no drift, not a whole GCD of it.
    assert drift(2.4, 60) < 1e-6 and drift(2.5, 60) < 1e-6
    print("self-test ok: the late and the early range of the Gunbreaker, their gains, whole multiples of the GCD")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--self-test", action="store_true")
    if parser.parse_args().self_test:
        self_test()
        return
    fill()
    for r in (60, 120):
        print(f"recast {r} s, buff 20 s: GCD, drift, room, gain of always late, rule waits")
        for g in lengths():
            a = aim(g, 20, LAG, LOCK)
            print(f"  {g:.2f}  {drift(g, r):.2f}  {a[1]:+.2f}  {GAINS[g, r]:+.2f}  {'late' if rule(g, 20, r) else '-'}")
    best = statistics.mean(max(0.0, v) for v in GAINS.values())
    print(f"mean gain per use over all lengths; the better choice each time: {best:.3f}")
    for share in (0.3, 0.4, 0.5, 0.6, 0.7):
        print(f"  share {share}: " + "  ".join(f"room {m:.2f} {total(share, m):.3f}" for m in (0, 0.05, 0.1, 0.15, 0.2, 0.3)))


if __name__ == "__main__":
    main()
