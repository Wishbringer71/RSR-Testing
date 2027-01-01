#!/usr/bin/env python3
"""Concept 03, "F · Über den Augenblick hinaus", K1 (A901): a damage buff of the job (d s, recast r s) over a whole fight
with one downtime, used on its recast or held past the downtime, alone or with the party's raid buffs (P, the party's
summed damage share while its buffs lie on you) used on their recast or held as well.

What it shows: the value of the buff is its share of the party damage in its window; 0 in the downtime. A local rule -
hold when the window share f before the downtime times (1 + P) is below 1 - is wrong in a group whose buffs go on their
recast: holding then shifts every later window off theirs. The decision needs the rest of the fight and the party's
observed timing.

`forecast` is the plugin's rule (DowntimeHold, A1466, A1468): both choices played to the fall of the target - the own uses on
their recast, each raid buff seen on its own, one due in the downtime after it, and the burst that waits with the buff.
`regret` holds it and simpler rules against the best choice over a grid of fights whose end is known.
`with_error` does the same with the measured error of the time to kill (ESTIMATE): the plugin averages both choices over
FALLS, from half the forecast to two and a half times it, and over UNKNOWN while nothing is measured (A1760). `attack` is the same
question for an attack that waits with the buff.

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


def forecast(hold, start, end, fall, duration, recast, buffs, own=1.0, surplus=0.0, members=1, bound=None,
             only_player=False, first=None):
    """What the windows of a buff bring until the target falls, in seconds of the own damage outside them; now is 0.
    own: the buff's share; surplus: how much more the own attacks deal in a window than outside it (the burst bound to
    it), the same for the others under their raid buffs; members: who the buff reaches; buffs: (share, seconds until the next
    use or minus the seconds since the last one, duration, recast). bound: whether the burst waits with the buff - if not,
    it goes now and only its later uses follow the buff (the questions of one frame answered one by one). only_player: the
    pause is the player's own - out of reach while the others go on hitting, their raid buffs on their recast. first: the first use where it is neither now nor the end of the pause."""
    def met(a, b, others=False):
        a, b = max(a, 0.0), min(b, fall)
        if others and only_player:
            return max(0.0, b - a)
        return 0.0 if b <= a else (b - a) - max(0.0, min(b, end) - max(a, start))

    total, use, first_use = 0.0, end if hold else 0.0, True
    use = use if first is None else first
    while use < fall:
        burst = surplus
        if first_use and hold and bound is False:
            burst, first_use = 0.0, False
            total += surplus * min(duration, met(0.0, fall))
            for share, first, lasts, _ in buffs:
                total += share * surplus * met(max(first, 0.0), min(first + lasts, duration))
        under, longest, shares = 0.0, 0.0, 0.0
        for share, first, lasts, again in buffs:
            at, over, theirs = first, 0.0, 0.0
            while at < min(use + duration, fall):
                over += met(max(at, use), min(at + lasts, use + duration))
                theirs += met(max(at, use), min(at + lasts, use + duration), True)
                at += again
                at = end if start <= at < end and not only_player else at
            under += share * over
            shares += share * theirs
            longest = max(longest, theirs)
        on_target = met(use, use + duration)
        total += own * (1 + burst) * on_target + own * (members - 1) * (met(use, use + duration, True) + surplus * longest)
        total += burst * min(duration, met(use, use + recast))
        total += under * (own * (1 + burst) + burst) + shares * own * (members - 1) * (1 + surplus)
        use += recast
        use = end if start <= use < end else use
    return total


def fights():
    """A grid of downtimes with an own buff: its share, reach, surplus and recast, the raid buffs of the group and how far they
    start beside theirs."""
    for own, members in ((0.05, 6), (0.03, 6), (0.10, 1), (0.15, 1), (0.25, 1)):
        for surplus in (0.3, 0.65, 1.1):
            for share in (0.0, 0.05, 0.11, 0.17, 0.25):
                for recast in (60.0, 120.0):
                    for offset in range(1, 20, 3):
                        for pause in (8.0, 15.0, 30.0, 60.0):
                            for rest in (30.0, 90.0, 180.0, 300.0, 420.0):
                                for late in (0.0, 5.0) if share else (0.0,):
                                    yield own, members, surplus, share, recast, offset, offset + pause, \
                                        rest + pause if rest > offset else rest, rest, late


def regret():
    """Mean loss per downtime against the better choice, in seconds of own damage: the limit of one GCD in a group, the forecast
    that counts buff seconds only, the one with the median surplus for every job, the one with the job's own."""
    lost, cases = dict.fromkeys(("one GCD", "buff seconds", "median surplus", "own surplus"), 0.0), 0
    for own, members, surplus, share, recast, start, end, fall, rest, late in fights():
        def play(hold, buffs, assumed):
            return forecast(hold, start, end, fall, 20.0, recast, buffs, own, assumed, members)

        true = [(share, late, 20.0, 120.0)] if share else []
        seen = [(share, 0.0, 20.0, 120.0)] if share else []
        real = {hold: play(hold, true, surplus) for hold in (True, False)}
        uses = int(rest // recast) + 1 > (int((rest - end) // recast) + 1 if rest >= end else 0)
        choice = {
            "one GCD": (not share or start < 2.5) and not uses,
            "buff seconds": forecast(True, start, end, fall, 20.0, recast, seen) > forecast(False, start, end, fall, 20.0, recast, seen),
            "median surplus": play(True, seen, 0.65) > play(False, seen, 0.65),
            "own surplus": play(True, seen, surplus) > play(False, seen, surplus),
        }
        for rule, hold in choice.items():
            lost[rule] += max(real.values()) - real[hold]
        cases += 1
    return {rule: total / cases for rule, total in lost.items()}


# The forecast of the time to kill over the time the target really lived: nine evenly spaced quantiles of GetCorrectedTTK,
# targets of 90 s and longer in 16 logs, 20 to 600 s before the fall, 31.12.2026.
ESTIMATE = (0.37, 0.55, 0.67, 0.78, 0.90, 1.01, 1.15, 1.39, 2.49)
FALLS = tuple(0.5 + i / 8 for i in range(17))
UNKNOWN = tuple(60.0 + 540.0 * i / 16 for i in range(17))


def with_error():
    """Mean loss per downtime against the better choice, in seconds of own damage, alone and in a group: the one forecast fall, the
    span of falls, always, never - and, while nothing is measured, the span of unknown fights and the limit of one GCD."""
    lost, cases = {}, {True: 0, False: 0}
    for own, members in ((0.05, 6), (0.10, 1), (0.25, 1)):
        for share in (0.0, 0.05, 0.17, 0.25):
            for recast in (60.0, 120.0):
                for start in (1.0, 7.0, 13.0, 19.0):
                    for pause in (8.0, 15.0, 30.0, 60.0):
                        buffs = [(share, 0.0, 20.0, 120.0)] if share else []

                        def gain(rest):
                            args = (start, start + pause, rest + pause if rest > start else rest, 20.0, recast, buffs, own, 0.65, members)
                            return forecast(True, *args) - forecast(False, *args)

                        unknown = sum(map(gain, UNKNOWN)) > 0
                        for rest in range(23, 450, 47):
                            real = gain(rest)
                            for error in ESTIMATE:
                                seen = rest * error
                                choice = {"one fall": gain(seen) > 0, "span": sum(gain(seen * part) for part in FALLS) > 0,
                                          "always": True, "never": False, "unknown span": unknown,
                                          "unknown, one GCD": not share or start < 2.5}
                                for rule, hold in choice.items():
                                    lost[rule, bool(share)] = lost.get((rule, bool(share)), 0.0) + max(0.0, -real if hold else real)
                                cases[bool(share)] += 1
    return {key: total / cases[key[1]] for key, total in lost.items()}


def attack_worth(first, start, end, fall, recast, window_recast, share, lasts=20.0):
    """The uses of an attack until the target falls, one inside a window of the buff that waited for the end worth its share more."""
    total, use = 0.0, first
    while use < fall:
        total += 1 + (share if use >= end and (use - end) % window_recast < lasts else 0)
        use += recast
        use = end if start <= use < end else use
    return total


def attack():
    """Mean loss per downtime against the better choice, in uses: an attack that waits with the buff - by the uses up to the one
    forecast fall, by their worth over the span, always, never."""
    lost, cases = {}, 0
    for share in (0.05, 0.15, 0.25):
        for window_recast, recast in ((60.0, 60.0), (60.0, 90.0), (60.0, 120.0), (120.0, 120.0)):
            for start in (1.0, 7.0, 13.0, 19.0):
                for pause in (8.0, 15.0, 30.0, 60.0):
                    def gain(rest, worth):
                        args = (start, start + pause, rest + pause if rest > start else rest, recast, window_recast, worth)
                        return attack_worth(start + pause, *args) - attack_worth(0.0, *args)

                    for rest in range(23, 450, 47):
                        real = gain(rest, share)
                        for error in ESTIMATE:
                            seen = rest * error
                            choice = {"uses to one fall": gain(seen, 0.0) >= 0, "worth over the span": sum(gain(seen * part, share) for part in FALLS) >= 0,
                                      "always": True, "never": False}
                            for rule, waits in choice.items():
                                lost[rule] = lost.get(rule, 0.0) + max(0.0, -real if waits else real)
                            cases += 1
    return {rule: total / cases for rule, total in lost.items()}


def one_by_one():
    """The largest and the mean loss when the buff waits but the burst bound to it goes now, against both waiting."""
    worst = mean = cases = 0
    for own, members, surplus, share, recast, start, end, fall, _, _ in fights():
        seen = [(share, 0.0, 20.0, 120.0)] if share else []
        args = (start, end, fall, 20.0, recast, seen, own, surplus, members)
        together, now = forecast(True, *args), forecast(False, *args)
        if together > now:
            loss = together - forecast(True, *args, bound=False)
            worst, mean, cases = max(worst, loss), mean + loss, cases + 1
    return worst, mean / cases


def out_of_reach():
    """Mean loss per use of a buff that is back while the player is out of reach for a while nobody knows, against the better
    choice, in seconds of own damage: press at once, wait until in reach, and the forecast for one GCD, asked again each GCD."""
    lost, cases = dict.fromkeys(("press", "wait", "forecast"), 0.0), 0
    for own, members in ((0.05, 6), (0.03, 6), (0.10, 1), (0.15, 1), (0.25, 1)):
        for surplus in (0.3, 0.65, 1.1):
            for share in (0.0, 0.05, 0.11, 0.17, 0.25):
                for recast in (60.0, 120.0):
                    for away in (1.0, 2.5, 5.0, 7.5, 10.0, 15.0):
                        for fall in range(30, 420, 15):
                            def played(wait, gone, back, assumed):
                                # From the moment the player has been out of reach for `gone` seconds; back in `back` more.
                                buffs = [(share, -gone, 20.0, 120.0)] if share else []
                                return forecast(wait, 0.0, back, fall - gone, 20.0, recast, buffs, own, assumed, members,
                                                only_player=True)

                            gone = 0.0
                            while gone < away and played(True, gone, 2.5, 0.65) > played(False, gone, 2.5, 0.65):
                                gone += 2.5
                            sums = {rule: played(False, after, away - after, surplus)
                                    for rule, after in (("press", 0.0), ("wait", away), ("forecast", min(gone, away)))}
                            for rule, value in sums.items():
                                lost[rule] += max(sums.values()) - value
                            cases += 1
    return {rule: total / cases for rule, total in lost.items()}


DANCE, FINISH_WAITS = 5.5, 14.0  # s: Technical Step to its finish (median of 405), and how long the finish waits for an enemy


def dance_windows(start, end):
    """When the window of Technical Finish opens: the dance now, and the dance after the pause. A finish due in the pause waits
    for the enemy as long as the dance lasts."""
    now = max(DANCE, min(end, FINISH_WAITS)) if start <= DANCE < end else DANCE
    return now, end + DANCE


def dance():
    """Mean loss per pause against the better choice, in seconds of own damage: dance at once, wait whenever the pause begins
    before the window closes, and the forecast with the median surplus (A1477)."""
    lost, cases, held = dict.fromkeys(("dance", "wait", "forecast"), 0.0), 0, 0
    for surplus in (0.3, 0.65, 1.1):
        for share in (0.0, 0.05, 0.11, 0.17, 0.25):
            for offset in range(1, 26, 2):
                for pause in (8.0, 15.0, 30.0, 60.0):
                    for fall in range(40, 500, 30):
                        end = offset + pause
                        buffs = [(share, 5.0, 20.0, 120.0)] if share else []
                        now, after = dance_windows(offset, end)

                        def play(at, assumed):
                            return forecast(False, offset, end, fall + pause, 20.0, 120.0, buffs, 0.05, assumed, 8, first=at)

                        real = {"dance": play(now, surplus), "wait": play(after, surplus)}
                        waits = play(after, 0.65) > play(now, 0.65)
                        real["forecast"] = real["wait" if waits else "dance"]
                        for rule, value in real.items():
                            lost[rule] += max(real.values()) - value
                        cases, held = cases + 1, held + waits
    return {rule: total / cases for rule, total in lost.items()}, held / cases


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
    print("lost per downtime against the better choice, in seconds of own damage: "
          + ", ".join(f"{rule} {lost:.3f}" for rule, lost in regret().items()))
    print("with the measured error of the forecast: " + ", ".join(
        f"{rule} {'group' if group else 'alone'} {lost:.2f}" for (rule, group), lost in with_error().items()))
    print("an attack beside the buff, lost uses per downtime: " + ", ".join(f"{rule} {lost:.2f}" for rule, lost in attack().items()))
    print("out of reach when the buff is back, lost per use: " + ", ".join(f"{rule} {lost:.3f}" for rule, lost in out_of_reach().items()))
    lost, held = dance()
    print("Technical Step before a pause, lost per pause: " + ", ".join(f"{rule} {value:.3f}" for rule, value in lost.items())
          + f"; the forecast waits in {held:.0%}")
    print("the bound burst goes while the buff waits, against both waiting: worst %.2f s, mean %.2f s" % one_by_one())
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
    # The burst bound to the buff moves with it: beside a raid buff it weighs more than the buff, so the hold loses earlier.
    held, now = (forecast(hold, 8, 38, 128, 20, 120, [(0.15, 0.0, 20.0, 120.0)], 0.15, 0.65) for hold in (True, False))
    assert held < now, (held, now)
    # Out of reach the others go on hitting: a party buff loses less to a press now than in a downtime for all.
    press, wait = (forecast(hold, 0, 5, 128, 20, 120, [], 0.05, 0.65, 6, only_player=True) for hold in (False, True))
    all_out = [forecast(hold, 0, 5, 128, 20, 120, [], 0.05, 0.65, 6) for hold in (False, True)]
    assert wait - press < all_out[1] - all_out[0], (press, wait, all_out)
    lost = out_of_reach()
    assert lost["forecast"] < min(lost["press"], lost["wait"]), lost
    lost = regret()
    assert lost["own surplus"] <= lost["median surplus"] < lost["buff seconds"] and lost["median surplus"] < lost["one GCD"], lost
    # With the measured error one forecast fall loses more than no rule at all; the span loses less than both.
    lost = with_error()
    for group in (False, True):
        assert lost["one fall", group] > lost["never", group] > lost["span", group] and lost["always", group] > lost["never", group], lost
        assert lost["unknown span", group] <= lost["never", group] < lost["unknown, one GCD", group], lost
    lost = attack()
    assert lost["worth over the span"] < min(lost["uses to one fall"], lost["always"], lost["never"]), lost
    # A pause that begins during the dance and ends while the finish still waits: dance now, the steps cost nothing in it.
    assert dance_windows(3, 12) == (12, 12 + DANCE) and dance_windows(3, 40)[0] == FINISH_WAITS
    lost, _ = dance()
    assert lost["forecast"] < 0.1 * min(lost["dance"], lost["wait"]), lost
    # A party that holds as well: hold.
    assert better(600, (130, 160), 0.25, "hold") == "hold"
    print("self-test ok: alone hold, party on recast mid-window recast (against the local rule), at the start hold, "
          "party holding hold")


if __name__ == "__main__":
    self_test()
    if "--self-test" not in sys.argv:
        report()
