#!/usr/bin/env python3
"""Potency accounting for the Summoner phases, single target, level 100.

Answers two questions that the Searing Light concept left open:

1. How much damage does a Solar Bahamut / Bahamut / Phoenix window produce
   compared with an equally long window of the Ifrit / Titan / Garuda blocks,
   with no Searing Light applied?
2. Does pulling the strongest primal block forward, so that it falls inside a
   running Searing Light, pay for itself?
3. Upstream's "Do not summon a new primal while attuned or holding Ifrit's/
   Garuda's Favor" (444388102): what does waiting cost where a follow-up is held
   back, against summoning and losing it (A495)?
4. Ifrit ahead of the configured order while the Crimson Cyclone may follow at
   once (A499): what does a round gain where Ifrit would otherwise come last and
   lose the Cyclone to the next summon, against Garuda coming last instead?
5. With every burst phase held by others: what does Searing Light buff behind
   Ifrit's summon without the Crimson Cyclone approach, against Titan's, in each
   summon order the rotation offers?

Every potency carries its source.  ``resx`` means the value was read from
``RotationSolver.SourceGenerators/Properties/ActionId.resx`` in this
repository, which mirrors the game's own tooltip text.  ``game`` means the
tooltip in that file has the number blanked out -- the game writes a
placeholder wherever a trait rewrites the potency -- and the value was read
from the official job guide (na.finalfantasyxiv.com/jobguide/summoner,
02.10.2026, level 100 values).  Cast and recast times come from the game's
Action sheet (v2.xivapi.com, Cast100ms / Recast100ms / CooldownGroup,
02.10.2026); they agree with the job guide.

The phase composition is taken from RotationSolver/Rotations/Magical/Summoner/
SMN_Reborn.cs: the dispatch order in GeneralGCD (UseSummonsAndTrances ->
UsePrimalFollowUps -> SummonPrimals -> UseFillers) and in AttackAbility.
"""

import sys

REPO_RESX = 'resx'
GAME = 'game'

# --- potency table -------------------------------------------------------
# name -> (potency, source)
POTENCY = {
    # demi fillers and their pet answer
    'Umbral Impulse': (640, REPO_RESX),
    'Luxwave': (160, REPO_RESX),
    'Astral Impulse': (500, GAME),
    'Wyrmwave': (150, REPO_RESX),
    'Fountain of Fire': (580, GAME),
    'Scarlet Flame': (150, REPO_RESX),
    # demi finishers
    'Sunflare': (1000, REPO_RESX),
    'Exodus': (1500, REPO_RESX),
    'Deathflare': (500, REPO_RESX),
    'Akh Morn': (1300, REPO_RESX),
    'Revelation': (1300, REPO_RESX),
    'Rekindle': (0, REPO_RESX),          # cure potency only, no damage
    # primal blocks
    'Inferno': (800, GAME),
    'Earthen Fury': (800, GAME),
    'Aerial Blast': (800, GAME),
    'Ruby Rite': (620, GAME),
    'Topaz Rite': (340, GAME),
    'Emerald Rite': (280, GAME),
    'Crimson Cyclone': (560, GAME),
    'Crimson Strike': (560, GAME),
    'Slipstream': (520, GAME),
    'Mountain Buster': (160, GAME),
    # fillers outside every window
    'Ruin III': (400, GAME),
    'Ruin IV': (520, GAME),
    # abilities RotationSolver parks inside the Solar Bahamut window
    'Energy Drain': (200, REPO_RESX),     # EnergyDrainPvE_16508; 100 is Scholar's Energy Drain (167)
    'Necrotize': (500, REPO_RESX),
    'Searing Flash': (700, REPO_RESX),
}

# --- cast and recast times -----------------------------------------------
# A buff is applied when the cast snapshots, so an action started inside the
# buff but finishing after it is not buffed.  Recast is the time until the next
# GCD.  Game data (Action sheet): Ruby Rite 2.8 s cast / 3.0 s recast, Emerald
# Rite instant / 1.5 s, Slipstream 3.0 s / 3.5 s, Ruin III 1.5 s / 2.5 s; every
# other GCD here is instant with 2.5 s.  The demi summons sit in cooldown group
# 10 with the GCD group (58) as their additional group, so each costs a GCD.
CAST_UNKNOWN = None
CAST_TIME = {
    'Slipstream': (3.0, GAME),
    'Ruby Rite': (2.8, GAME),
    'Emerald Rite': (0.0, GAME),
    'Ruin III': (1.5, GAME),
}
RECAST = {
    'Slipstream': 3.5,
    'Ruby Rite': 3.0,
    'Emerald Rite': 1.5,
}


def cast_time(name):
    """Cast time in seconds, or None when it is a cast of unknown length."""
    if name not in CAST_TIME:
        return 0.0
    return CAST_TIME[name][0]


def recast(name, gcd=2.5):
    """Time until the next GCD after this action, scaled with the GCD."""
    return RECAST.get(name, 2.5) * gcd / 2.5


# --- timing --------------------------------------------------------------
GCD = 2.5                # recast assumed for the report
DEMI_DURATION = 15.0     # resx: "Duration: 15s" on all three demi summons
SEARING_LIGHT = 20.0     # resx: "Duration: 20s"
CYCLE = 120.0            # Searing Light recast; two demi rounds
SEARING_LIGHT_BONUS = 0.05   # resx: "Increases damage dealt ... by 5%"


def pot(name):
    return POTENCY[name][0]


# --- phases --------------------------------------------------------------
# The summon costs a GCD (the Action sheet lists the GCD group as its additional
# cooldown group) and the 15 s start with it, so the demi casts begin one GCD
# later and the last one may begin on the 15th second.  Measured in 62 fights of
# the public rankings (FFLogs, seven bosses, 30.12.2026): six casts in 519 of 542
# demis, the first 2.5 s and the last 14.9 s behind the summon (median, at most
# 15.0).  A demi therefore holds the GCD for the summon and its casts, 17.5 s at
# a 2.50 s GCD, not for 15 s.

def demi_casts(gcd=GCD):
    """Casts of a demi behind its summon."""
    return int(DEMI_DURATION / gcd + 1e-6)


def demi_slots(gcd=GCD):
    """GCDs a demi holds, the summon included."""
    return demi_casts(gcd) + 1


def demi_window(filler, pet, flow, enkindle, summon_costs_gcd):
    casts = demi_casts()
    slots = casts + 1 if summon_costs_gcd else casts
    total = casts * pot(filler) + casts * pot(pet) + pot(flow) + pot(enkindle)
    return {'gcds': slots, 'casts': casts, 'potency': total}


def demi_phases(summon_costs_gcd):
    return {
        'Solar Bahamut': demi_window('Umbral Impulse', 'Luxwave',
                                     'Sunflare', 'Exodus', summon_costs_gcd),
        'Bahamut': demi_window('Astral Impulse', 'Wyrmwave',
                               'Deathflare', 'Akh Morn', summon_costs_gcd),
        'Phoenix': demi_window('Fountain of Fire', 'Scarlet Flame',
                               'Rekindle', 'Revelation', summon_costs_gcd),
    }


# A primal block is a list of (name, costs_a_gcd).  The summon spell itself
# costs a GCD and makes the egi fire its signature attack; attunement stacks
# come from the summon tooltips in the resx (Ifrit 2, Titan 4, Garuda 4).  Every
# Topaz Rite grants Titan's Favor for one Mountain Buster (resx: "Additional
# Effect: Grants Titan's Favor"), so an ability stands behind the GCD that
# grants it and is woven there.
PRIMAL_BLOCKS = {
    'Ifrit': [('Inferno', True), ('Crimson Cyclone', True),
              ('Crimson Strike', True), ('Ruby Rite', True), ('Ruby Rite', True)],
    'Titan': [('Earthen Fury', True)] + 4 * [('Topaz Rite', True), ('Mountain Buster', False)],
    'Garuda': [('Aerial Blast', True), ('Slipstream', True),
               ('Emerald Rite', True), ('Emerald Rite', True),
               ('Emerald Rite', True), ('Emerald Rite', True)],
}

# What is left of the Ifrit block when the summoner stays at range.  Crimson
# Strike only exists because Crimson Cyclone granted it ("Grants Crimson
# Strike Ready", ActionId.resx), so declining the approach costs both, and the
# block shrinks from five GCDs to three.
PRIMAL_BLOCKS_AT_RANGE = dict(PRIMAL_BLOCKS)
PRIMAL_BLOCKS_AT_RANGE['Ifrit'] = [('Inferno', True), ('Ruby Rite', True),
                                   ('Ruby Rite', True)]

# SMN_Reborn puts the rites ahead of Slipstream while Searing Light ends within
# its cast (concept 12, "Was in die Restzeit von Searing Light noch hineingeht").
PRIMAL_BLOCKS_RITES_FIRST = dict(PRIMAL_BLOCKS)
PRIMAL_BLOCKS_RITES_FIRST['Garuda'] = [('Aerial Blast', True), ('Emerald Rite', True), ('Emerald Rite', True),
                                       ('Slipstream', True), ('Emerald Rite', True), ('Emerald Rite', True)]

# The one-off action each primal grants on top of its two repeatable gemshine
# forms -- the action Astral Flow or the favor turns into.
PRIMAL_SIGNATURE = {
    'Ifrit': ['Crimson Cyclone', 'Crimson Strike'],
    'Titan': ['Mountain Buster'] * 4,
    'Garuda': ['Slipstream'],
}


def block_potency(block):
    return sum(pot(n) for n, _ in block)


def block_gcds(block):
    return sum(1 for _, g in block if g)


def block_time(block):
    """Seconds the block holds the GCD."""
    return sum(recast(n) for n, g in block if g)


def primal_sequence(order):
    """Flatten the primal blocks into one action list in the given order."""
    seq = []
    for name in order:
        seq.extend(PRIMAL_BLOCKS[name])
    return seq



# --- the summon block (question 3) ---------------------------------------
# Between two demi summons the primals have the round less the demi window; whatever does not start before the next
# demi is lost, since The Balance does not delay a demi ("Unsure: Do not delay demi-primal"). The follow-ups go ahead
# of a summon whenever they can (GeneralGCD: UsePrimalFollowUps before SummonPrimals), so the block only acts while
# one is held back: by movement, or by the Crimson Cyclone distance kept from a safe position. Movement and distance
# are assumptions of the case, not measured; Ruin IV is taken as still available for the block (its one instant).
ROUND_AFTER_DEMI = 60.0 - demi_slots() * GCD


def run_timeline(steps, budget):
    """Potency of the GCD actions that start within the budget; idle steps are ('idle', seconds)."""
    t = 0.0
    total = 0
    for name, costs_gcd in steps:
        if t >= budget - 1e-9:
            break
        if name == 'idle':
            t += GCD
            continue
        total += pot(name)
        if costs_gcd:
            t += recast(name)
    return total


def fillers(ruin_iv=True):
    return ([('Ruin IV', True)] if ruin_iv else []) + [('Ruin III', True)] * 12


def summon_block_cases(moving=1):
    """Potency left in the round, without and with the block, for the three cases where it acts."""
    cases = {}
    # Ifrit first, the target farther than the Cyclone distance for the whole round.
    ifrit_at_range = [('Inferno', True), ('Ruby Rite', True), ('Ruby Rite', True)]
    titan = PRIMAL_BLOCKS['Titan']
    garuda = PRIMAL_BLOCKS['Garuda']
    ifrit = PRIMAL_BLOCKS['Ifrit']
    cases['Ifrit\'s Favor, target out of Cyclone range'] = (
        run_timeline(ifrit_at_range + titan + garuda + fillers(), ROUND_AFTER_DEMI),
        run_timeline(ifrit_at_range + fillers(), ROUND_AFTER_DEMI))
    # Garuda first; Slipstream held by movement after the four rites; Titan ready, so it comes forward while moving.
    garuda_rites = [('Aerial Blast', True)] + [('Emerald Rite', True)] * 4
    idle = [('Ruin IV', True)] + [('idle', True)] * (moving - 1) if moving > 0 else []
    cases['Garuda\'s Favor, moving %d GCD' % moving] = (
        run_timeline(garuda_rites + titan + ifrit + fillers(), ROUND_AFTER_DEMI),
        run_timeline(garuda_rites + idle + [('Slipstream', True)] + titan + ifrit + fillers(False), ROUND_AFTER_DEMI))
    # Ifrit first; the two Ruby Rites held by movement after Crimson Strike; Titan comes forward while moving.
    ifrit_melee = [('Inferno', True), ('Crimson Cyclone', True), ('Crimson Strike', True)]
    cases['Ifrit\'s attunement, moving %d GCD' % moving] = (
        run_timeline(ifrit_melee + titan + garuda + fillers(), ROUND_AFTER_DEMI),
        run_timeline(ifrit_melee + idle + [('Ruby Rite', True)] * 2 + titan + garuda + fillers(False), ROUND_AFTER_DEMI))
    return cases

# The animation lock of an instant action, the least an ability woven behind it waits.
WEAVE_DELAY = 0.6


# --- Ifrit ahead while the Cyclone may follow (question 4) -------------------
#
# A Favor ends with the next summon (concept 01, "Eine offene Gunst verfällt mit der nächsten Beschwörung", A462).
# Measured in an ACT log (Summoner, dungeons; game distance from the combatant radius of line 261): the Cyclone was lost
# in 21 of 32 Ifrit phases the demi followed, and Slipstream in 11 of 36 Garuda phases the demi followed against 7 of 33
# a primal followed. Pulling Ifrit forward while the Cyclone may go at once uses it at once and puts Garuda last.
LOG_20261026 = {
    'cyclone_lost_when_last': (21, 32),
    'slipstream_lost_when_last': (11, 36),
    'slipstream_lost_when_not_last': (7, 33),
}


def ifrit_ahead_case(log=LOG_20261026):
    """(gain, cost, net) in potency for a round where Ifrit is pulled ahead while the Cyclone may follow: the Cyclone and
    Strike it would have lost as the last primal, against the Slipstream Garuda then loses more often as the last."""
    lost_last = log['cyclone_lost_when_last'][0] / log['cyclone_lost_when_last'][1]
    slip_last = log['slipstream_lost_when_last'][0] / log['slipstream_lost_when_last'][1]
    slip_not_last = log['slipstream_lost_when_not_last'][0] / log['slipstream_lost_when_not_last'][1]
    gain = lost_last * sum(pot(n) for n in PRIMAL_SIGNATURE['Ifrit'])
    cost = (slip_last - slip_not_last) * pot('Slipstream')
    return gain, cost, gain - cost


# Where the buff begins against the summon GCD: woven behind it, before the first
# demi cast, or in the slot ahead of it.
BEHIND_SUMMON = WEAVE_DELAY
AHEAD_OF_SUMMON = -WEAVE_DELAY


def tail_window(order, gcd=GCD, swiftcast=False, after_demi=True, blocks=None,
                unknown_cast='instant', buff_at=BEHIND_SUMMON):
    """Everything that still snapshots inside Searing Light after the demi.

    The swiftcast argument is a comparison, not a recommendation: this fork's
    user keeps Swiftcast for raises and does not spend it in the rotation, so
    the branch that makes a cast instant is there to show what the cast time
    costs, not to propose paying for it.

    The summon holds the GCD at 0 s, its demi casts follow, and the buff runs
    20 s from buff_at.  From there the primal blocks take over, one action per
    gcd, and an action counts only if it snapshots strictly before the buff ends.
    Outside a demi the buff begins with the block.
    """
    slots = demi_slots(gcd) if after_demi else 0
    ends = SEARING_LIGHT + (buff_at if after_demi else 0.0)
    t = slots * gcd

    hits = []
    unknown = []
    for block_name in order:
        block = (blocks or PRIMAL_BLOCKS)[block_name]
        began = None
        for name, costs_gcd in block:
            if not costs_gcd:
                # Woven behind the GCD that granted it; without that GCD there is nothing to weave.
                if began is not None and began + WEAVE_DELAY < ends - 1e-9:
                    hits.append((name, began + WEAVE_DELAY, pot(name)))
                continue
            if t >= ends:
                break
            cast = cast_time(name)
            if cast is None:
                unknown.append(name)
                # An unproven cast time is reported either way; 'instant' is
                # the upper bound of what can land inside the buff, a full
                # recast the lower one.
                cast = 0.0 if unknown_cast == 'instant' else gcd
            elif swiftcast and cast > 0.0:
                cast = 0.0
            if t + cast < ends:
                hits.append((name, t + cast, pot(name)))
            began = t + cast
            t += recast(name, gcd)
        if t >= ends:
            break
    return {'slots': slots, 'start': slots * gcd, 'ends': ends,
            'hits': hits, 'potency': sum(p for _, _, p in hits),
            'unknown_cast': unknown}


# --- the fallback block at range (question 5) ----------------------------
#
# Where every burst phase is held, the charge goes out behind the summon of a
# primal block (concept 12, "Welcher Block beim Ausweichen").  What it buffs is
# that block and what the configured order puts behind it, until the next demi;
# the summon itself has landed before the buff.
SUMMON_ORDERS = (('Titan', 'Garuda', 'Ifrit'), ('Titan', 'Ifrit', 'Garuda'),
                 ('Garuda', 'Titan', 'Ifrit'), ('Ifrit', 'Garuda', 'Titan'))


def fallback_potency(order, lead, blocks=None):
    """Potency landing within a buff woven behind the summon of block lead, in the round order gives."""
    blocks = blocks or PRIMAL_BLOCKS_AT_RANGE
    steps = []
    begin = 0.0
    for name in order:
        if name == lead:
            break
        begin += block_time(blocks[name])
    for name in order[order.index(lead):]:
        steps.extend(blocks[name])
    steps.extend(fillers())
    until_demi = ROUND_AFTER_DEMI - begin
    start, end = WEAVE_DELAY, WEAVE_DELAY + SEARING_LIGHT
    t = began = 0.0
    total = 0
    for name, costs_gcd in steps:
        if t >= until_demi - 1e-9:
            break
        lands = t + cast_time(name) if costs_gcd else began + WEAVE_DELAY
        if start < lands < end:
            total += pot(name)
        if costs_gcd:
            began = lands
            t += recast(name)
    return total


def cycle_potency(summon_costs_gcd):
    """Raw potency of one 120 s cycle: two demi rounds plus two primal rounds.

    The order of the primal blocks does not enter here -- the same actions are
    cast either way -- which is what makes the reordering question a pure
    question of buff coverage.
    """
    phases = demi_phases(summon_costs_gcd)
    per_round = phases['Solar Bahamut']['potency']
    second = phases['Bahamut']['potency']
    primal = sum(block_potency(b) for b in PRIMAL_BLOCKS.values())
    primal_time = sum(block_time(b) for b in PRIMAL_BLOCKS.values())
    # What is left of a round goes to the filler; a round that ends between two GCDs hands the rest to the next one.
    spare = ROUND_AFTER_DEMI - primal_time
    filler = max(spare / GCD, 0.0) * pot('Ruin III')
    return per_round + second + 2 * primal + 2 * filler


# --- report --------------------------------------------------------------

def report():
    for summon_costs_gcd in (True,):
        label = '%s the GCD (%d filler casts per demi)' % (
            'summon on' if summon_costs_gcd else 'summon off', demi_casts())
        print('== %s ==' % label)
        phases = demi_phases(summon_costs_gcd)
        ref = phases['Solar Bahamut']['potency']

        blocks = {n: (block_potency(b), block_gcds(b))
                  for n, b in PRIMAL_BLOCKS.items()}
        primal_total = sum(p for p, _ in blocks.values())
        primal_gcds = sum(g for _, g in blocks.values())
        window_slots = demi_slots()
        primal_window = primal_total / primal_gcds * window_slots

        print('  phase                potency   per GCD   vs Solar   vs primal window')
        for name, d in phases.items():
            print('  %-18s %8d %9.0f %9.0f%% %14.2fx'
                  % (name, d['potency'], d['potency'] / d['gcds'],
                     100.0 * d['potency'] / ref,
                     d['potency'] / primal_window))
        print('  %-18s %8.0f %9.0f %9.0f%% %14.2fx'
              % ('primal (%.1f s avg)' % (window_slots * GCD), primal_window,
                 primal_total / primal_gcds,
                 100.0 * primal_window / ref, 1.0))
        print()
        print('  primal block         potency   GCDs   per GCD   signature action(s)')
        for name, (p, g) in blocks.items():
            sig = ', '.join('%s %d' % (s, pot(s)) for s in PRIMAL_SIGNATURE[name])
            print('  %-18s %8d %6d %9.0f   %s' % (name, p, g, p / g, sig))
        print()

        # The one-off action of each primal, measured three ways.  Raw potency
        # flatters the two-part Ifrit action; potency per GCD is the rate; the
        # gain over the filler that would otherwise stand in that slot is what
        # the action is actually worth, and an off-GCD action keeps all of it.
        print('  signature action     potency   GCDs   per GCD   gain over Ruin III')
        for name in PRIMAL_BLOCKS:
            actions = PRIMAL_SIGNATURE[name]
            raw = sum(pot(a) for a in actions)
            gcds = sum(1 for a in actions
                       if dict((x, g) for x, g in PRIMAL_BLOCKS[name])[a])
            gain = sum(pot(a) - (pot('Ruin III') if
                                 dict((x, g) for x, g in PRIMAL_BLOCKS[name])[a]
                                 else 0) for a in actions)
            rate = raw / gcds if gcds else float('inf')
            print('  %-18s %8d %6d %9s %10d'
                  % (name, raw, gcds,
                     '%.0f' % rate if gcds else 'no GCD', gain))
        print()

        # Searing Light window: what the order of the primal blocks is worth
        # once the demi has given the GCD back.
        buff_slots = int(round(SEARING_LIGHT / GCD))
        cycle = cycle_potency(summon_costs_gcd)

        # The same question when the buff does not sit on a demi at all --
        # the case V7 creates.  Then the whole buff is primal blocks.
        inside_free = {}
        for order in (('Ifrit', 'Titan', 'Garuda'), ('Titan', 'Garuda', 'Ifrit'),
                      ('Garuda', 'Titan', 'Ifrit')):
            inside_free[order] = tail_window(order, after_demi=False)['potency']
        gain_free = SEARING_LIGHT_BONUS * (max(inside_free.values())
                                           - min(inside_free.values()))
        print('  with the buff entirely outside a demi window (%d GCDs of primal):'
              % buff_slots)
        for order, value in inside_free.items():
            print('    %-24s %5d potency inside the buff' % (' -> '.join(order), value))
        ranged = tail_window(('Ifrit', 'Titan', 'Garuda'), after_demi=False, blocks=PRIMAL_BLOCKS_AT_RANGE)['potency']
        print('    %-24s %5d potency inside the buff, no Crimson Cyclone' % ('Ifrit -> Titan -> Garuda', ranged))
        print('  best minus worst is worth %.1f potency, %.3f %% of the cycle.'
              % (gain_free, 100.0 * gain_free / cycle))
        print()

    # How much still fits into the tail of Searing Light, counted on the
    # clock instead of in GCD slots, because a cast that starts inside the
    # buff and lands after it is not buffed.
    print('== what still fits into the tail of Searing Light ==')
    for gcd in (2.50, 2.45, 2.40):
        for swiftcast in (False, True):
            if swiftcast and gcd != 2.50:
                continue
            note = ' (Swiftcast on the cast)' if swiftcast else ''
            first = tail_window(('Ifrit', 'Titan', 'Garuda'), gcd, swiftcast)
            print('  GCD %.2f s%s: the demi takes %d GCDs and gives the GCD '
                  'back at %.2f s,' % (gcd, note, first['slots'],
                                       first['start']))
            print('  leaving %.2f s of the %.0f s buff.'
                  % (first['ends'] - first['start'], SEARING_LIGHT))
            for lead in ('Ifrit', 'Titan', 'Garuda'):
                order = tuple([lead] + [x for x in ('Ifrit', 'Titan', 'Garuda')
                                        if x != lead])
                w = tail_window(order, gcd, swiftcast)
                names = ', '.join('%s %d' % (n, p) for n, _, p in w['hits'])
                print('    %-7s first: %d attacks, %5d potency  [%s]'
                      % (lead, len(w['hits']), w['potency'], names))
                if w['unknown_cast']:
                    print('      counted as instant although the cast time is '
                          'not established: %s' % ', '.join(w['unknown_cast']))
            print()

    for lead in ('Ifrit', 'Titan', 'Garuda'):
        order = tuple([lead] + [x for x in ('Ifrit', 'Titan', 'Garuda') if x != lead])
        print('    %-7s first, buff in the slot ahead of the summon: %d potency, behind it: %d'
              % (lead, tail_window(order, buff_at=AHEAD_OF_SUMMON)['potency'], tail_window(order)['potency']))
    rites = tail_window(('Garuda', 'Titan', 'Ifrit'), blocks=PRIMAL_BLOCKS_RITES_FIRST)
    print('    Garuda  first, two rites ahead of Slipstream, GCD 2.50 s: %d potency' % rites['potency'])
    print()

    # The same tail, but with the summoner staying at range.  Declining the
    # Crimson Cyclone approach costs Crimson Strike with it.
    print('== the same tail with the Crimson Cyclone approach declined ==')
    for lead in ('Ifrit', 'Titan', 'Garuda'):
        order = tuple([lead] + [x for x in ('Ifrit', 'Titan', 'Garuda')
                                if x != lead])
        high = tail_window(order, blocks=PRIMAL_BLOCKS_AT_RANGE)
        low = tail_window(order, blocks=PRIMAL_BLOCKS_AT_RANGE,
                          unknown_cast='recast')
        names = ', '.join('%s %d' % (n, p) for n, _, p in high['hits'])
        if high['potency'] == low['potency']:
            print('    %-7s first: %d attacks, %5d potency  [%s]'
                  % (lead, len(high['hits']), high['potency'], names))
        else:
            print('    %-7s first: %d to %d attacks, %d to %d potency  [%s]'
                  % (lead, len(low['hits']), len(high['hits']),
                     low['potency'], high['potency'], names))
            print('      the spread is the unproven cast time of %s: instant '
                  'it lands, a full recast long it does not'
                  % ', '.join(sorted(set(high['unknown_cast']))))
    safe = block_potency(PRIMAL_BLOCKS_AT_RANGE['Ifrit'])
    safe_gcds = block_gcds(PRIMAL_BLOCKS_AT_RANGE['Ifrit'])
    spare = block_gcds(PRIMAL_BLOCKS['Ifrit']) - safe_gcds
    print('  the Ifrit block itself falls from %d potency over %d GCDs to %d '
          'over %d,' % (block_potency(PRIMAL_BLOCKS['Ifrit']),
                        block_gcds(PRIMAL_BLOCKS['Ifrit']), safe, safe_gcds))
    print('  and the %d freed GCDs go back to the filler: %.0f potency per GCD '
          'instead of %.0f.'
          % (spare, (safe + spare * pot('Ruin III'))
             / block_gcds(PRIMAL_BLOCKS['Ifrit']),
             block_potency(PRIMAL_BLOCKS['Ifrit'])
             / block_gcds(PRIMAL_BLOCKS['Ifrit'])))
    print()

    # What RotationSolver additionally parks in the Solar Bahamut window.
    # SMN_Reborn.cs holds Necrotize and Fester for a running Searing Light, and
    # Searing Flash only exists because Searing Light
    # granted Ruby's Glimmer, so none of this survives a comparison that
    # switches Searing Light off. Four Necrotizes: the two of the odd-minute
    # Energy Drain wait for this window (aetherflowWaitsForBurst, A375), then
    # Energy Drain grants two more.
    parked = [('Energy Drain', 1), ('Necrotize', 4), ('Searing Flash', 1)]
    extra = sum(pot(n) * c for n, c in parked)
    solar = demi_phases(True)['Solar Bahamut']['potency']
    print('bound to Searing Light and therefore not part of the comparison above:')
    for name, count in parked:
        print('  %-16s %d x %4d' % (name, count, pot(name)))
    print('  total %d potency, which raises the Solar window from %d to %d, '
          '%.0f %% more' % (extra, solar, solar + extra, 100.0 * extra / solar))
    print()

    print('summon block (question 3): potency left in the round after the demi, without / with the block')
    for moving in (1, 2, 3):
        for case, (free, blocked) in summon_block_cases(moving).items():
            if moving > 1 and 'range' in case:
                continue
            print('  %-42s %6d / %6d  (%+d with the block)' % (case, free, blocked, blocked - free))
    print()

    gain, cost, net = ifrit_ahead_case()
    print('Ifrit ahead while the Cyclone may follow (question 4), per round it applies to:')
    print('  Cyclone and Strike no longer lost as the last primal  %+6.0f' % gain)
    print('  Slipstream lost more often with Garuda last           %+6.0f' % -cost)
    print('  balance                                               %+6.0f potency' % net)
    print()

    print('fallback at range (question 5): potency under a buff woven behind the summon of the block, per summon order:')
    for order in SUMMON_ORDERS:
        print('  %-26s Titan %5d   Ifrit %5d' % (' -> '.join(order), fallback_potency(order, 'Titan'),
                                                 fallback_potency(order, 'Ifrit')))
    print()

    from_guide = sorted(n for n, (_, s) in POTENCY.items() if s == GAME)
    print('potencies blanked in this repository by a trait, read from the job guide:')
    print('  ' + ', '.join(from_guide))


# --- self test -----------------------------------------------------------

def self_test():
    # every action the model uses must carry a source
    for block in PRIMAL_BLOCKS.values():
        for name, _ in block:
            if name not in POTENCY:
                raise AssertionError('%s has no potency entry' % name)

    # the GCD budget has to add up: summon, six demi casts and the three primal
    # blocks fit a 60 s round, and less than two fillers are left over
    primal_time = sum(block_time(b) for b in PRIMAL_BLOCKS.values())
    if not 0.0 <= ROUND_AFTER_DEMI - primal_time < 2 * GCD:
        raise AssertionError('phase model misses the 60 s round: %.1f s are left for the fillers'
                             % (ROUND_AFTER_DEMI - primal_time))
    if (demi_casts(2.5), demi_casts(2.35), demi_casts(2.1)) != (6, 6, 7):
        raise AssertionError('the demi does not hold the casts that begin within its 15 s')

    # reordering must not change the raw potency of a cycle -- if it did, the
    # buff-coverage argument below would be measuring the wrong thing
    a = sum(pot(n) for n, _ in primal_sequence(('Ifrit', 'Titan', 'Garuda')))
    b = sum(pot(n) for n, _ in primal_sequence(('Garuda', 'Ifrit', 'Titan')))
    if a != b:
        raise AssertionError('primal order changed the raw potency: %d vs %d' % (a, b))

    # the window accounting must actually read the table: zero out the filler
    # of the Solar window and it has to fall behind Bahamut
    saved = POTENCY['Umbral Impulse']
    try:
        POTENCY['Umbral Impulse'] = (0, REPO_RESX)
        phases = demi_phases(False)
        if phases['Solar Bahamut']['potency'] >= phases['Bahamut']['potency']:
            raise AssertionError('constructed defect not detected: Solar still '
                                 'ahead of Bahamut with a zeroed filler')
    finally:
        POTENCY['Umbral Impulse'] = saved

    # the tail after the demi must hold exactly the first two GCD actions of
    # the block that leads, and nothing more
    expect = pot('Inferno') + pot('Crimson Cyclone')
    if tail_window(('Ifrit', 'Titan', 'Garuda'))['potency'] != expect:
        raise AssertionError('the tail did not match the Ifrit opening')
    if tail_window(('Ifrit', 'Titan', 'Garuda'), buff_at=AHEAD_OF_SUMMON)['potency'] != pot('Inferno'):
        raise AssertionError('a buff ahead of the summon did not lose the second GCD of the tail')

    # every Topaz Rite grants a Mountain Buster of its own: four a block, and in
    # the tail exactly as many as rites fit - neither the one after a rite that
    # no longer fits nor none at all
    if [n for n, _ in PRIMAL_BLOCKS['Titan']].count('Mountain Buster') != 4 or block_potency(PRIMAL_BLOCKS['Titan']) != 2800:
        raise AssertionError('the Titan block does not carry a Mountain Buster per Topaz Rite')
    for free in (False, True):
        names = [n for n, _, _ in tail_window(('Titan', 'Garuda', 'Ifrit'), 2.4, after_demi=not free)['hits']]
        if names.count('Mountain Buster') != names.count('Topaz Rite') or 'Mountain Buster' not in names:
            raise AssertionError('the abilities of the Titan block do not follow its rites')

    # the fallback block at range: Ifrit without the approach still puts more into 20 s than Titan first
    at_range = tail_window(('Ifrit', 'Titan', 'Garuda'), after_demi=False, blocks=PRIMAL_BLOCKS_AT_RANGE)['potency']
    if at_range <= tail_window(('Titan', 'Garuda', 'Ifrit'), after_demi=False)['potency']:
        raise AssertionError('Ifrit without the approach fell behind Titan over a whole buff')

    # a cast that starts inside the buff but lands after it must not count,
    # and Swiftcast must bring it back
    plain = tail_window(('Garuda', 'Titan', 'Ifrit'))
    swift = tail_window(('Garuda', 'Titan', 'Ifrit'), swiftcast=True)
    if 'Slipstream' in [n for n, _, _ in plain['hits']]:
        raise AssertionError('a cast landing past the buff was counted')
    if 'Slipstream' not in [n for n, _, _ in swift['hits']]:
        raise AssertionError('Swiftcast did not bring the cast back into the buff')
    if swift['potency'] <= plain['potency']:
        raise AssertionError('Swiftcast did not raise the buffed potency')

    # the rites ahead of Slipstream: the same block, more of it inside the buff
    rites = tail_window(('Garuda', 'Titan', 'Ifrit'), blocks=PRIMAL_BLOCKS_RITES_FIRST)['potency']
    if block_potency(PRIMAL_BLOCKS_RITES_FIRST['Garuda']) != block_potency(PRIMAL_BLOCKS['Garuda']) \
            or rites != pot('Aerial Blast') + pot('Emerald Rite') or rites <= plain['potency']:
        raise AssertionError('the rite ahead of Slipstream did not land in the buff')

    # an action of unproven cast time must be named when it reaches the window,
    # so that a silent zero cannot pass for a measured one
    saved = CAST_TIME.get('Crimson Cyclone')
    try:
        CAST_TIME['Crimson Cyclone'] = (CAST_UNKNOWN, GAME)
        probe = tail_window(('Ifrit', 'Titan', 'Garuda'))
        if 'Crimson Cyclone' not in probe['unknown_cast']:
            raise AssertionError('an unproven cast time went unreported')
    finally:
        if saved is None:
            del CAST_TIME['Crimson Cyclone']
        else:
            CAST_TIME['Crimson Cyclone'] = saved

    # a cycle must be worth more than a single demi window, or the percentages
    # printed against it are meaningless
    if cycle_potency(False) <= demi_phases(False)['Solar Bahamut']['potency']:
        raise AssertionError('cycle total is not plausible')

    # the summon block: holding every primal for a Favor the distance rule never lets go must lose, and the timeline
    # must drop what does not start before the next demi
    far = summon_block_cases(1)["Ifrit's Favor, target out of Cyclone range"]
    if far[1] >= far[0]:
        raise AssertionError('the block held every primal and still did not lose')
    if run_timeline([('Ruin III', True)] * 100, ROUND_AFTER_DEMI) != int(ROUND_AFTER_DEMI / GCD + 0.999) * pot('Ruin III'):
        raise AssertionError('the round budget did not cut the timeline')

    # question 4: the balance must charge the Slipstream risk, and a Slipstream lost every time Garuda is last must cost
    # the whole Slipstream
    gain, cost, net = ifrit_ahead_case()
    if not (gain > 0 and cost > 0 and abs(net - (gain - cost)) < 1e-9):
        raise AssertionError('the Ifrit balance does not charge the Slipstream risk')
    worst = dict(LOG_20261026, slipstream_lost_when_last=(1, 1), slipstream_lost_when_not_last=(0, 1))
    if abs(ifrit_ahead_case(worst)[1] - pot('Slipstream')) > 1e-9:
        raise AssertionError('a Slipstream always lost as the last primal did not cost the whole Slipstream')

    # question 5: the summon ahead of the buff does not count, and the demi cuts what the order leaves
    order = SUMMON_ORDERS[0]
    if fallback_potency(order, 'Titan') != 4 * (pot('Topaz Rite') + pot('Mountain Buster')) + pot('Aerial Blast') \
            + pot('Slipstream') + 2 * pot('Emerald Rite'):
        raise AssertionError('the buff behind Titan does not hold his rites and the opening of Garuda')
    if fallback_potency(order, 'Ifrit') >= fallback_potency(order, 'Titan'):
        raise AssertionError('Ifrit at range as the last primal was not behind Titan')

    print('self-test ok: budget, source coverage, order conservation, window '
          'accounting and a constructed defect all check out')
    print()


def main():
    self_test()
    report()
    return 0


if __name__ == '__main__':
    sys.exit(main())
