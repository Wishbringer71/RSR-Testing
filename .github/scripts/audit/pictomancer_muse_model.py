#!/usr/bin/env python3
"""How long before Starry Muse the pictomancer's portrait and last muse wait for it.

Concept 01, PCT, "Porträt und letzte Muse warten auf Starry Muse" (A1476). Three muse charges of 40 s in the order Pom, Wing,
Claw, Maw; Wing and Maw paint a portrait whose use has a recast of 30 s, and a new portrait overwrites the old one. A muse
needs its motif painted first, and none is painted under Starry Muse. Counted is the potency of muses and portraits per two
minutes, more by the share of the buffs under Starry Muse, over fights of 150 to 700 s with and without a known end.

Run: pictomancer_muse_model.py [--self-test]
"""
import argparse
import random
import statistics

MUSE, MOG, MADEEN = 800, 1000, 1100          # potency
CHARGE, PORTRAIT_RECAST, STARRY, WINDOW = 40, 30, 120, 20
STEP = 0.7                                   # s: one ability per animation lock


def fight(portrait_wait, muse_wait, length, share, drift, known_end, seed):
    rng = random.Random(seed)
    charges, count, now, painted, portrait, dealt, used = 3.0, 0, 0.0, 2.0, 0, 0.0, -99.0
    windows, start = [], rng.uniform(3, 7)
    while start < length:
        windows.append(start)
        start += STARRY + drift * rng.random()
    while now < length:
        inside = any(w <= now < w + WINDOW for w in windows)
        after = min((w - now for w in windows if w > now), default=None)
        if after is None:
            after = float("inf") if known_end else windows[-1] + STARRY - now
        paints = count % 4 in (1, 3)
        ready = charges >= 1 and now >= painted
        muse_held = not inside and after <= muse_wait and charges < 2 and charges + after / CHARGE < 3
        worth = 1 + (share if inside else 0)
        if portrait and now - used >= PORTRAIT_RECAST and (inside or after > portrait_wait or (ready and not muse_held and paints)):
            dealt, portrait, used = dealt + portrait * worth, 0, now
        elif ready and not muse_held and not (portrait and paints):
            dealt += MUSE * worth
            charges -= 1
            if paints:
                portrait = MOG if count % 4 == 1 else MADEEN
            count += 1
            free = max(w + WINDOW for w in windows if w <= now) + 3 if inside else now
            painted = free + rng.uniform(6, 9)
        now += STEP
        charges = min(3.0, charges + STEP / CHARGE)
    return dealt / length * STARRY


def mean(portrait_wait, muse_wait, share, known_end, seeds=4):
    return statistics.mean(fight(portrait_wait, muse_wait, length, share, drift, known_end, seed)
                           for seed in range(seeds) for length in range(150, 720, 57) for drift in (0, 4, 15))


def gains(portrait_wait, muse_wait):
    return [mean(portrait_wait, muse_wait, share, end) - mean(0, 0, share, end) for share in (0.05, 0.15, 0.25) for end in (True, False)]


def self_test():
    built = gains(PORTRAIT_RECAST, PORTRAIT_RECAST)
    assert min(built[2:]) > 0 and built[4] > 150, "waiting 30 s wins under the buffs of a group"
    assert gains(STARRY, STARRY)[1] < -100, "waiting without a limit loses when the end of the fight is not known"
    assert fight(0, 0, 300, 0.0, 0, True, 1) == fight(0, 0, 300, 0.0, 0, False, 1), "without a wait the end does not matter"
    print("self-test ok: the wait of one portrait recast wins, the endless one loses, no wait ignores the end")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--self-test", action="store_true")
    if parser.parse_args().self_test:
        self_test()
        return
    self_test()
    print("gain in potency per two minutes against no wait; buffs 5, 15, 25 %, each with the end known / not known")
    for waits in ((30, 0), (0, 30), (30, 20), (30, 30), (60, 30), (STARRY, STARRY)):
        print(f"  portrait {waits[0]:3d} s, muse {waits[1]:3d} s: " + "  ".join(f"{g:+5.0f}" for g in gains(*waits)))


if __name__ == "__main__":
    main()
