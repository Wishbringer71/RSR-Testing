#!/usr/bin/env python3
"""Every learned store of the fork has a tab in the list window's learned tables (concept 13, "Stufe 5", rule 10).

The display exists so that the player sees why RSR mitigates, leaves out, does not sleep, passes a marker over or holds a
spell: each entry with the value the rules read and its state under the game version. A store added later without a tab
is a store whose decisions the player cannot see - nothing fails, it is just missing. So every store in OtherConfiguration.Files
that learns in play - each `LearnedFile`, and each `LocalFile` (the marker and lock stores) - must be
named in RotationSolver/UI/MainWindow/MainWindow_Learned.cs, or read there through the accessor INDIRECT names, or be
listed in EXEMPT with the reason it shows nothing of its own.

A row that begins with an enemy's action names the enemy and the area after it (A1350): action names repeat across
bosses, and without both a row does not say what it is about.

NOT SEEN: whether the tab shows the right columns; that is read in the concept's table and the code.

Usage: python3 .github/scripts/audit/check_learned_display.py [--self-test]
"""

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
STORES = ROOT / 'RotationSolver/Configuration/OtherConfiguration.cs'
DISPLAY = ROOT / 'RotationSolver/UI/MainWindow/MainWindow_Learned.cs'

LEARNED = re.compile(r'new LearnedFile<[^>]*>\(nameof\((\w+)\)')
LOCAL = re.compile(r'new LocalFile<.*?>\(nameof\((\w+)\)')

# Read in the display through another name.
INDIRECT = {
    'TankbusterMarkerWithoutHitGame': 'DataCenter.MarkerLockHolds',
    'HostileCastingAreaPotential': 'OtherConfiguration.AreaRevisionSnapshot',
    'TankbusterPotential': 'OtherConfiguration.TankbusterRevisionSnapshot',
    # A1009: the tab shows the means the shop reads, not the counts per item row.
    'CrucibleSpoilsYield': 'BeastmasterRotation.SpoilsYield',
    # A1062: the tab shows each board's runs as the readers get them, decoded from the ring's keys.
    'CrucibleFamiliarRuns': 'CrucibleBoard.FamiliarRunsOf',
    # A1350: who used an action and where, with what the running session saw.
    'LearnedActionSources': 'LearnedSources.Of',
}

# Stores that show nothing of their own.
EXEMPT = {
    # How an area figure was measured (unmitigated since A441), not what the game does; the area tab shows the figure.
    'AreaPotentialUnmitigated',
    # Counts of clicks and uses: no rule reads them.
    'RotationSolverRecord',
    # The weaknesses recorded in the Occult Crescent: the debug window shows both as a table.
    'NorthHornWeaknessRecords', 'SouthHornWeaknessRecords',
}


ACTION_ROW = re.compile(r'\[ActionLabel\(\w+\),(?!\s*\.\. SourceCells\()')
ACTION_HEAD = re.compile(r'\[Loc\.Text\("Action"\),(?!\s*\.\. SourceColumns\b)')


def sourceless(display_text):
    """The action rows and headers without enemy and area, by line."""
    return sorted(display_text.count('\n', 0, m.start()) + 1
                  for pattern in (ACTION_ROW, ACTION_HEAD) for m in pattern.finditer(display_text))


def stores(text):
    return sorted(set(LEARNED.findall(text)) | set(LOCAL.findall(text)))


def findings(store_text, display_text):
    found = []
    for name in stores(store_text):
        if name in EXEMPT:
            continue
        if re.search(r'\b' + name + r'\b', display_text):
            continue
        if name in INDIRECT and INDIRECT[name] in display_text:
            continue
        found.append(name)
    return found


def self_test():
    store_text = STORES.read_text(encoding='utf-8-sig')
    display_text = DISPLAY.read_text(encoding='utf-8-sig')
    names = stores(store_text)
    for expected in ('HostileCastingAreaPotential', 'SleepLocks', 'ActionPenaltySightings', 'TankbusterMarkerHits',
                     'HarmfulCastSightings', 'TankbusterMarkerWithoutHit', 'TankbusterMarkerWithoutHitGame'):
        if expected not in names:
            raise AssertionError(f'self-test: the store {expected} was not found in OtherConfiguration.Files')
    # A local file added without a tab must be found as well.
    added = store_text.replace('new LocalFile<SleepLockMarks>(nameof(SleepLocks)',
                               'new LocalFile<int>(nameof(LocalButHidden)), new LocalFile<SleepLockMarks>(nameof(SleepLocks)')
    if 'LocalButHidden' not in findings(added, display_text):
        raise AssertionError('self-test: a local store without a tab went unseen')
    # A store without a tab must be found.
    added = store_text.replace('new LearnedFile<int>(nameof(HitSeriesOnPlayer)',
                               'new LearnedFile<int>(nameof(LearnedButHidden)), new LearnedFile<int>(nameof(HitSeriesOnPlayer)')
    if 'LearnedButHidden' not in findings(added, display_text):
        raise AssertionError('self-test: a learned store without a tab went unseen')
    # A tab removed must be found.
    if 'SleepDiminishing' not in findings(store_text, display_text.replace('SleepDiminishing', 'Removed')):
        raise AssertionError('self-test: a store whose tab was removed went unseen')
    # An action row or header without enemy and area must be found, and the tabs as they are must have them.
    for cell in ('.. SourceCells(id), ', '.. SourceColumns, '):
        if cell not in display_text:
            raise AssertionError(f'self-test: no tab carries "{cell}"')
        if len(sourceless(display_text.replace(cell, '', 1))) != len(sourceless(display_text)) + 1:
            raise AssertionError(f'self-test: an action tab without "{cell}" went unseen')
    print(f'self-test ok: {len(names)} learned stores found, a hidden store and a removed tab are caught')


def main():
    self_test()
    found = findings(STORES.read_text(encoding='utf-8-sig'), DISPLAY.read_text(encoding='utf-8-sig'))
    for name in found:
        print(f'{DISPLAY.relative_to(ROOT)}: the learned store {name} has no tab (concept 13, "Stufe 5")')
    for line in sourceless(DISPLAY.read_text(encoding='utf-8-sig')):
        print(f'{DISPLAY.relative_to(ROOT)}:{line}: an action without its enemy and area (concept 13, "Stufe 5")')
        found.append(line)
    if found:
        print(f'{len(found)} finding(s): give each store a tab, or list it in EXEMPT with its reason.')
        return 1
    print('every learned store has a tab in the list window')
    return 0


if __name__ == '__main__':
    sys.exit(main())
