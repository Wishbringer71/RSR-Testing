#!/usr/bin/env python3
"""The level each action of the rotations is learned at, for .github/tools/levelgates (concept 04, "A2′ · Wächter gegen
widersprüchliche Level-Prädikate").

levelgates works out which branch of a rotation no level reaches; it needs the level of every action the rotations gate
on. action_levels.json holds them, and this check holds the file from both sides:

  * every action a rotation asks for its level or its use (`X.EnoughLevel`, `X.CanUse`) is listed - one that is missing
    counts as open there, and a dead branch behind it would go unreported;
  * no entry is left that no rotation asks any more;
  * every level is the one the game's Action sheet gives (xivapi v2, ClassJobLevel, the field the plugin reads). A patch
    that moves a level shows here; an unreachable xivapi skips this part, so an outage is not a defect.

    check_action_levels.py             check
    check_action_levels.py --write     write the file from the sheet
    check_action_levels.py --self-test
"""
import glob
import json
import os
import re
import sys

from check_action_names import API, RESX, ROOT, XIVAPI_PAGE, fetch_json, load_identifiers

LEVELS = os.path.join(ROOT, '.github', 'tools', 'levelgates', 'action_levels.json')
ASKED = re.compile(r'\b(\w+PvE(?:_\d+)?)\s*\.\s*(?:Info\s*\.\s*)?(?:EnoughLevel(?:AndQuest)?|CanUse|Level)\b')


def asked_in(sources, identifiers):
    return sorted({name for source in sources for name in ASKED.findall(source) if name in identifiers})


def game_levels(rows, fetch=fetch_json):
    """ClassJobLevel by row, or None when the sheet cannot be read."""
    rows, levels = sorted(set(rows)), {}
    for start in range(0, len(rows), XIVAPI_PAGE):
        page = ','.join(map(str, rows[start:start + XIVAPI_PAGE]))
        answer = fetch(f'{API}/sheet/Action?rows={page}&fields=ClassJobLevel')
        if answer is None or 'rows' not in answer:
            return None
        levels.update({row['row_id']: row['fields']['ClassJobLevel'] for row in answer['rows']})
    return levels


def problems(asked, listed, identifiers, by_row):
    found = [f'{name} is asked in a rotation, but action_levels.json does not list it' for name in asked if name not in listed]
    found += [f'{name} is listed, but no rotation asks it' for name in listed if name not in asked]
    if by_row is not None:
        found += [f'{name} is listed at level {listed[name]}, but the game gives {by_row.get(identifiers[name])}'
                  for name in asked if name in listed and by_row.get(identifiers[name]) != listed[name]]
    return found


def self_test():
    ids = {'HolyPvE': 139, 'HolyIiiPvE': 25860, 'JoltPvE_7': 7}
    source = 'if (!HolyIiiPvE.Info.EnoughLevelAndQuest() && HolyPvE.CanUse(out act)) { } if (JoltPvE_7.EnoughLevel) { } Other.CanUse(x);'
    asked = asked_in([source], ids)
    assert asked == ['HolyIiiPvE', 'HolyPvE', 'JoltPvE_7'], asked
    right = {'HolyPvE': 45, 'HolyIiiPvE': 82, 'JoltPvE_7': 2}
    sheet = {139: 45, 25860: 82, 7: 2}
    assert not problems(asked, right, ids, sheet), 'a sound file was reported'
    assert not problems(asked, right, ids, None), 'an unreachable sheet was taken for a contradiction'
    assert len(problems(asked, {**right, 'HolyPvE': 46}, ids, sheet)) == 1, 'a moved level passed'
    assert len(problems(asked, {k: v for k, v in right.items() if k != 'HolyPvE'}, ids, sheet)) == 1, 'a missing action passed'
    assert len(problems(asked[1:], right, ids, sheet)) == 1, 'an entry nobody asks passed'
    assert len(problems(asked, right, ids, {139: 45, 7: 2})) == 1, 'a row the game does not hold passed'

    def paged(url):
        rows = [int(row) for row in re.search(r'rows=([\d,]+)', url).group(1).split(',')]
        assert len(rows) <= XIVAPI_PAGE, 'more rows asked than a page answers'
        return {'rows': [{'row_id': row, 'fields': {'ClassJobLevel': row % 100}} for row in rows]}
    assert len(game_levels(range(1, 2 * XIVAPI_PAGE + 5), paged)) == 2 * XIVAPI_PAGE + 4, 'a page was lost'
    assert game_levels([1], lambda url: None) is None, 'an unreachable xivapi was not told apart'
    print('self-test ok: a missing, a left-over and a moved level are reported; a sound file and an unreachable sheet are not')


def main(argv):
    if '--self-test' in argv:
        self_test()
        return 0
    with open(RESX, encoding='utf-8') as handle:
        identifiers = load_identifiers(handle.read())
    sources = []
    for path in glob.glob(os.path.join(ROOT, 'RotationSolver', 'Rotations', '**', '*.cs'), recursive=True):
        with open(path, encoding='utf-8-sig') as handle:
            sources.append(handle.read())
    asked = asked_in(sources, identifiers)
    by_row = game_levels([identifiers[name] for name in asked])
    if '--write' in argv:
        if by_row is None:
            print('xivapi cannot be reached, nothing written')
            return 1
        with open(LEVELS, 'w', encoding='utf-8') as handle:
            json.dump({name: by_row[identifiers[name]] for name in asked}, handle, indent='\t')
            handle.write('\n')
        print(f'{len(asked)} levels written')
        return 0
    with open(LEVELS, encoding='utf-8') as handle:
        listed = json.load(handle)
    found = problems(asked, listed, identifiers, by_row)
    for line in found:
        print(line)
    print(f'{len(asked)} actions asked by the rotations, {len(found)} problem(s)'
          + ('; xivapi unreachable, levels not held against the game' if by_row is None else ''))
    if found:
        print('Run check_action_levels.py --write and read what changed: a moved level can make a branch dead.')
    return 1 if found else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
