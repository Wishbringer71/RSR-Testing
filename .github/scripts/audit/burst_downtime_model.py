#!/usr/bin/env python3
"""Concept 03, "F · Über den Augenblick hinaus", K1 (A901): a damage buff of the job (d s, recast r s) over a whole fight
with one downtime, used on its recast or held past the downtime, alone or with the party's raid buffs (P, the party's
summed damage share while its buffs lie on you) used on their recast or held as well.

What it shows: the value of the buff is its share of the party damage in its window; 0 in the downtime. A local rule -
hold when the window share f before the downtime times (1 + P) is below 1 - is wrong in a group whose buffs go on their
recast: holding then shifts every later window off theirs. The decision needs the rest of the fight and the party's
observed timing.

`forecast` is the plugin's rule (DowntimeHold.Worth, A1466): both choices played to the fall of the target - the own uses on
their recast, each raid buff seen on its own, one due in the downtime after it - and `rule_against_truth` holds it and the
fixed limit of one GCD against the best choice over a grid of fights.

Assumptions (named, not measured): the party's raid buffs share one recast with yours and start at the pull; damage is
even outside the downtime; the fight ends at L. Usage: burst_downtime_model.py [--self-test]
"""
import sys


def windows(fight, downtime, duration, recast, policy):
    start, end = downtime
    result, t = [], 0.0
    while t < fight:
        if policy == "hold" and t < end and t + duration > start:
            t = end
        result.append((t, t + duration))
        t += recast
    return result


def value(fight, downtime, party_share, party, mine, duration=20.0, recast=120.0, step=0.5):
    start, end = downtime
    party_windows = windows(fight, downtime, duration, recast, party) if party_share > 0 else []
    own = windows(fight, downtime, duration, recast, mine)
    total, t = 0.0, 0.0
    while t < fight:
        if not start <= t < end and any(a <= t < b for a, b in own):
            total += (1 + (party_share if any(a <= t < b for a, b in party_windows) else 0)) * step
        t += step
    return total


def better(fight, downtime, party_share, party):
    held = value(fight, downtime, party_share, party, "hold")
    used = value(fight, downtime, party_share, party, "recast")
    return "hold" if held > used + 1e-6 else "recast" if used > held + 1e-6 else "equal"


def forecast(hold, start, end, fall, duration, recast, buffs):
    """Seconds of the own buff's window that meet the target, weighted with the raid buffs over them; now is 0.
    buffs: (share, seconds until the next use or minus the seconds since the last one, duration, recast)."""
    def met(a, b):
        a, b = max(a, 0.0), min(b, fall)
        return 0.0 if b <= a else (b - a) - max(0.0, min(b, end) - max(a, start))

    total, use = 0.0, end if hold else 0.0
    while use < fall:
        total += met(use, use + duration)
        for share, first, lasts, again in buffs:
            at = first
            while at < min(use + duration, fall):
                total += share * met(max(at, use), min(at + lasts, use + duration))
                at += again
                at = end if start <= at < end else at
        use += recast
        use = end if start <= use < end else use
    return total


def rule_against_truth():
    """Lost buff seconds against the better choice: the fixed limit (alone always, in a group below one GCD) and the
    forecast, where the group's buffs start up to `late` s beside their recast - what the forecast cannot see."""
    lost_fixed = lost_rule = worst_rule = cases = 0
    for share in (0.0, 0.05, 0.11, 0.17, 0.25):
        for recast in (60.0, 120.0):
            for offset in range(1, 20, 2):
                for pause in (8.0, 15.0, 30.0, 60.0):
                    for rest in (30.0, 90.0, 180.0, 300.0, 420.0):
                        for late in (0.0, 5.0):
                            end = offset + pause
                            fall = rest + pause if rest > offset else rest
                            seen = [(share, 0.0, 20.0, 120.0)] if share else []
                            true = [(share, late, 20.0, 120.0)] if share else []
                            real = {h: forecast(h, offset, end, fall, 20.0, recast, true) for h in (True, False)}
                            best = max(real.values())
                            rule = forecast(True, offset, end, fall, 20.0, recast, seen) > \
                                forecast(False, offset, end, fall, 20.0, recast, seen)
                            uses = int(rest // recast) + 1 > (int((rest - end) // recast) + 1 if rest >= end else 0)
                            fixed = (not share or offset < 2.5) and not uses
                            lost_fixed += best - real[fixed]
                            lost_rule += best - real[rule]
                            worst_rule = max(worst_rule, best - real[rule])
                            cases += 1
    return lost_fixed / cases, lost_rule / cases, worst_rule


def report():
    print("downtime 30 s starting s seconds into the window at 120 s, fight 600 s, buff 20 s / 120 s")
    print(" s   alone   party on recast (P 0.25)   party holds (P 0.25)   local rule f(1+P)<1")
    failures = 0
    for offset in range(0, 21, 2):
        down = (120.0 + offset, 150.0 + offset)
        alone = better(600, down, 0.0, "recast")
        on_recast = better(600, down, 0.25, "recast")
        holds = better(600, down, 0.25, "hold")
        local = "hold" if offset / 20 * 1.25 < 1 else "recast"
        print(f"{offset:2d}   {alone:6s}  {on_recast:25s}  {holds:21s}  {local}")
    fixed, rule, worst = rule_against_truth()
    print(f"lost buff seconds per downtime against the better choice: one GCD limit {fixed:.2f}, forecast {rule:.2f} "
          f"(worst {worst:.1f}) of 20 s")
    return failures


def self_test():
    # Alone, any share lost to the downtime is worth holding for (no use lost in 600 s).
    assert better(600, (130, 160), 0.0, "recast") == "hold"
    # With a party on its recast, a downtime half way through the window: using now is better - the local rule says hold.
    assert better(600, (130, 160), 0.25, "recast") == "recast"
    assert 10 / 20 * 1.25 < 1, "the local rule would hold here"
    # The downtime right at the window's start: hold, with or without the party.
    assert better(600, (120, 150), 0.25, "recast") == "hold"
    # The rule of the plugin agrees with the played fight: alone, mid-window with a party on its recast, at its start.
    for offset, share in ((10, 0.0), (10, 0.25), (1, 0.25), (6, 0.05)):
        buffs = [(share, 0.0, 20.0, 120.0)] if share else []
        rule = "hold" if forecast(True, offset, offset + 30, 480, 20, 120, buffs) \
            > forecast(False, offset, offset + 30, 480, 20, 120, buffs) else "recast"
        assert rule == better(600, (120 + offset, 150 + offset), share, "recast"), (offset, share, rule)
    # A target that falls during what is left before the downtime, or before a held use could run: use now.
    assert forecast(True, 10, 40, 8, 20, 120, []) == 0.0 < forecast(False, 10, 40, 8, 20, 120, [])
    # In real time: 230 s of damage left, 10 s before a downtime of 30 s - the third use exists only without the hold.
    assert forecast(False, 10, 40, 260, 20, 120, []) == 50.0 and forecast(True, 10, 40, 260, 20, 120, []) == 40.0
    fixed, rule, _ = rule_against_truth()
    assert rule < fixed, (rule, fixed)
    # A party that holds as well: hold.
    assert better(600, (130, 160), 0.25, "hold") == "hold"
    print("self-test ok: alone hold, party on recast mid-window recast (against the local rule), at the start hold, "
          "party holding hold")


if __name__ == "__main__":
    self_test()
    if "--self-test" not in sys.argv:
        report()
