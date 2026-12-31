#!/usr/bin/env python3
"""Every model is bound to the plugin functions whose rule it rebuilds (concept 27, "Modelle, die eine Regel des Codes
nachbilden", F7).

A model plays a rule of the plugin in Python and gives the figures a concept argues with. When the rule changes in C# and
the model does not, it goes on calculating the old one without a word. So `model_mirrors.json` holds per model the functions
it rebuilds, each with the fingerprint the function register (docs/functions/register) had when model and code were last
compared, the day of that comparison and what it found; or, where a model rebuilds none, why. The check fails where

- a model script has no entry, or an entry names a script that is gone;
- a function named is not in the register, or its fingerprint is another one: the code changed since the comparison;
- an entry says neither what the comparison found nor why there is nothing to compare.

It compares two files and builds nothing; that the register holds today's code is what `function_docs.py check` ensures.

    python3 .github/scripts/audit/check_model_mirrors.py                     # check
    python3 .github/scripts/audit/check_model_mirrors.py --compared MODEL "what the comparison found"
    python3 .github/scripts/audit/check_model_mirrors.py --self-test

--compared takes one model: after reading the changed functions against it, and after adapting it where they differ.
"""
import datetime
import json
import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
MIRRORS = HERE / 'model_mirrors.json'
REGISTER = ROOT / 'docs' / 'functions' / 'register'
WORKFLOW = ROOT / '.github' / 'workflows' / 'build.yaml'


def fingerprints(lines):
    """Function key to code fingerprint, from the lines of the register."""
    found = {}
    for line in lines:
        if line.strip():
            entry = json.loads(line)
            found[entry['k']] = entry['c']
    return found


def models(workflow, scripts):
    """The models that need an entry: every script named *_model and every other one the CI's MODELS line runs. Another
    script may have one: it is bound the same way."""
    named = re.search(r'MODELS="([^"]*)"', workflow)
    return sorted({s for s in scripts if s.endswith('_model')} | set(named.group(1).split() if named else ()))


def problems(mirrors, code, names, scripts=()):
    found = [f'{name}: no entry - name the functions whose rule it rebuilds, or why it rebuilds none'
             for name in names if name not in mirrors]
    for name, entry in sorted(mirrors.items()):
        if name not in names and name not in scripts:
            found.append(f'{name}: no such model')
            continue
        functions = entry.get('functions', {})
        if functions and not (entry.get('found') and entry.get('compared')):
            found.append(f'{name}: the comparison has no result or no day')
        if not functions and not entry.get('none'):
            found.append(f'{name}: names no function and no reason')
        for key, known in functions.items():
            if key not in code:
                found.append(f'{name}: {key} is not in the function register')
            elif code[key] != known:
                found.append(f'{name}: {key} changed since {entry.get("compared")} - compare the model with it, adapt it where '
                             'they differ, then --compared')
    return found


def compared(mirrors, code, name, result, day):
    """The entry of one model after a comparison: today's fingerprints, the day, what it found."""
    entry = mirrors[name]
    if not entry.get('functions'):
        raise SystemExit(f'{name} names no function to compare')
    if not result.strip():
        raise SystemExit('say what the comparison found')
    gone = [key for key in entry['functions'] if key not in code]
    if gone:
        raise SystemExit(f'not in the function register: {", ".join(gone)}')
    entry.update(functions={key: code[key] for key in entry['functions']}, compared=day, found=result.strip())


def self_test():
    code = {'A.Rule()': 'aaa', 'A.Other()': 'bbb'}
    good = {'x_model': {'functions': {'A.Rule()': 'aaa'}, 'compared': '2027-01-01', 'found': 'as in the code'},
            'phases': {'none': 'game data only'}}
    names = ['phases', 'x_model']

    def expect(why, mirrors, fragment, code=code, names=names):
        got = problems(mirrors, code, names)
        assert (not got) if fragment is None else (len(got) == 1 and fragment in got[0]), f'{why}: {got}'

    expect('bound, compared, unchanged', good, None)
    expect('another function of the class changes', good, None, code={**code, 'A.Other()': 'ccc'})
    expect('the rule changes', good, 'changed since 2027-01-01', code={**code, 'A.Rule()': 'ccc'})
    expect('the rule is renamed', good, 'not in the function register', code={'A.Rule(int)': 'aaa'})
    expect('a new model', good, 'no entry', names=names + ['y_model'])
    expect('a model removed', good, 'no such model', names=['x_model'])
    assert not problems({**good, 'z': good['x_model']}, code, names, ['z']), 'a script outside the list may be bound'
    expect('no result', {**good, 'x_model': {'functions': {'A.Rule()': 'aaa'}, 'compared': '2027-01-01'}}, 'no result')
    expect('neither function nor reason', {**good, 'phases': {'functions': {}}}, 'no reason')
    changed = json.loads(json.dumps(good))
    compared(changed, {**code, 'A.Rule()': 'ccc'}, 'x_model', 'the lead grew, adapted', '2027-01-02')
    expect('compared again', changed, None, code={**code, 'A.Rule()': 'ccc'})
    for name, result in (('phases', 'x'), ('x_model', ' ')):
        try:
            compared(changed, code, name, result, 'd')
        except SystemExit:
            continue
        raise AssertionError(f'{name} was recorded without a comparison')
    assert models('MODELS="phases x_model"', ['x_model', 'y_model', 'check_z']) == ['phases', 'x_model', 'y_model']
    print('self-test ok: a changed, a renamed and an unnamed rule are reported, a model without entry, an entry without model, '
          'result or reason too; a change elsewhere is not')


def main(argv):
    if '--self-test' in argv:
        self_test()
        return 0
    mirrors = json.loads(MIRRORS.read_text(encoding='utf-8'))
    code = fingerprints(line for path in sorted(REGISTER.glob('*.jsonl'))
                        for line in path.read_text(encoding='utf-8').split('\n'))
    if argv[:1] == ['--compared'] and len(argv) == 3:
        if argv[1] not in mirrors:
            raise SystemExit(f'no entry for {argv[1]}')
        compared(mirrors, code, argv[1], argv[2], datetime.datetime.now(datetime.timezone.utc).date().isoformat())
        MIRRORS.write_text(json.dumps(mirrors, indent=1, ensure_ascii=False) + '\n', encoding='utf-8')
        return 0
    if argv:
        print(__doc__)
        return 2
    self_test()
    scripts = [path.stem for path in HERE.glob('*.py')]
    names = models(WORKFLOW.read_text(encoding='utf-8'), scripts)
    found = problems(mirrors, code, names, scripts)
    for line in found:
        print(line)
    bound = [entry for entry in mirrors.values() if entry.get('functions')]
    print(f'{len(mirrors)} models, {len(bound)} bound to {sum(len(e["functions"]) for e in bound)} functions; {len(found)} problem(s)')
    return 1 if found else 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
