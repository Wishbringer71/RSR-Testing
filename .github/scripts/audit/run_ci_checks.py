"""Run every Python step of the build workflow locally, in the order the workflow runs them.

The workflow is the list of record: a local run over check_*.py alone misses the scan*.py and
model scripts the workflow also runs (A264: scan18.py failed on main after a local run that
never called it). Reading the steps from build.yaml keeps this runner from ageing behind it.

A block step (run: |) counts when it holds nothing but calls of scripts. A script the workflow names and this runner neither
reads nor knows from elsewhere (ELSEWHERE) stops the run: such a step would only ever run on GitHub, and a push would pass
here with a finding in it (concept 24, A1594).

Steps that need the upstream remote (fetched by a shell step in the workflow) expect it to be
present locally as `upstream`.

The models (the workflow's MODELS line) run as the workflow runs them: only when their code or the code of a local
module they import changed (model_code_changed.py, one place for both, A1190) - here against --base REV, which the
pre-push gate sets to what the remote branch holds, else the branch's upstream, else where HEAD left origin/main; so
uncommitted and unpushed edits count. Without any of them, and with --models, all run. Never against HEAD: a clean tree
equals it, and no changed model would ever run (A1878). They read no plugin code, so a run without a change to them says
nothing new (A323).

New files must be staged first: the scripts take their file lists from git's index (`git ls-files`),
so a file git does not track yet is invisible to them, and the run would pass where the workflow on
the commit fails (A886: a new setting without a tooltip passed here and failed on f6093e4ba). The
runner refuses while such files exist.

The steps run side by side, one per processor: none writes into the working tree or reads what another prints, their
self-tests build their cases in temporary directories. Every step runs whatever another one finds, and the report keeps
the workflow's order.
"""
import concurrent.futures
import os
import pathlib
import re
import shlex
import subprocess
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import model_code_changed  # noqa: E402

WORKFLOW = pathlib.Path('.github/workflows/build.yaml')
STEP = re.compile(r'^\s*run:\s*(python3\s+\S+\.py(?:\s+[^#\n]*)?)\s*$')
BLOCK = re.compile(r'^(\s*)run:\s*[|>][+-]?\s*$')
CALL = re.compile(r'python3\s+[^\s"$]+\.py(?:\s+[^#]*)?')
NAMED = re.compile(r'\.github/scripts/audit/(\w+)\.py')
# Named by the workflow, run from another place: the models' own filter (changed_models here), and the check of the built
# archive, which the pre-push gate runs after its build.
ELSEWHERE = {'model_code_changed', 'check_plugin_zip'}
MODELS = re.compile(r'^\s*MODELS="([^"]+)"\s*$', re.M)
AUDIT = '.github/scripts/audit/'


def steps(text):
    lines, found, i = text.splitlines(), [], 0
    while i < len(lines):
        single, block = STEP.match(lines[i]), BLOCK.match(lines[i])
        i += 1
        if single:
            found.append(single.group(1).strip())
        elif block:
            body = []
            while i < len(lines) and (not lines[i].strip() or len(lines[i]) - len(lines[i].lstrip()) > len(block.group(1))):
                body.append(lines[i].strip())
                i += 1
            body = [line for line in body if line and not line.startswith('#')]
            if body and all(CALL.fullmatch(line) for line in body):
                found += body
    return [step for step in found if pathlib.Path(shlex.split(step)[1]).stem not in ELSEWHERE]


def unread(text, found):
    """The audit scripts the workflow names outside its comments that no step read here runs."""
    named = {name for line in text.splitlines() if not line.lstrip().startswith('#') for name in NAMED.findall(line)}
    return sorted(named - {pathlib.Path(shlex.split(step)[1]).stem for step in found} - ELSEWHERE)


def models(text):
    match = MODELS.search(text)
    return match.group(1).split() if match else []


def unlisted_models(names, scripts):
    """The model scripts (*_model.py) the MODELS line does not name: they would run nowhere, and a self-test that fails
    in one of them would stay unseen."""
    return sorted(s for s in scripts if s.endswith('_model') and s not in names)


def working_read(rev, name):
    """The source of module name at rev, or in the working tree for rev None; None where it does not exist."""
    if rev is not None:
        return model_code_changed.git_read(rev, name)
    path = pathlib.Path(f'{AUDIT}{name}.py')
    return path.read_text(encoding='utf-8') if path.exists() else None


def git_line(*args):
    """The one line git answers, or '' where it fails."""
    out = subprocess.run(['git', *args], capture_output=True, text=True)
    return out.stdout.strip() if out.returncode == 0 else ''


def model_base(given, ask=git_line):
    """The revision the models are compared with, or '' where none is known."""
    return (given or ask('rev-parse', '--abbrev-ref', '@{upstream}') or ask('merge-base', 'HEAD', 'origin/main'))


def changed_models(names, against, read=working_read):
    """The models whose code, or the code of a local module they import, differs between against and the working tree;
    all of them where there is nothing to compare with."""
    return [name for name in names if not against or model_code_changed.changed(read, against, None, name)]


def run_step(command):
    result = subprocess.run(shlex.split(command), capture_output=True, text=True)
    return result.returncode, result.stdout + result.stderr


def run_all(commands, run=run_step, say=print):
    """The commands that failed, in the order given; every one runs."""
    failed = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=os.cpu_count() or 1) as pool:
        for command, (code, output) in zip(commands, pool.map(run, commands)):
            say(f'-- {command}')
            if code != 0:
                failed.append(command)
                say(f'== FAILED: {command} (exit {code})')
                say(output.strip()[-2000:])
    return failed


def self_test():
    # Side by side: a failure is reported under its own step and stops no other one.
    ran, said = [], []
    def fake(command):
        ran.append(command)
        return (1, 'broken b') if command in ('b', 'd') else (0, 'fine')
    assert run_all(['a', 'b', 'c', 'd'], fake, said.append) == ['b', 'd'], 'the failed steps are named, in order'
    assert sorted(ran) == ['a', 'b', 'c', 'd'], 'a failure stops no other step'
    assert said[:4] == ['-- a', '-- b', '== FAILED: b (exit 1)', 'broken b'], said
    sample = (
        "      - name: A\n        run: python3 .github/scripts/audit/check_a.py\n"
        "      - name: B\n        run: python3 .github/scripts/audit/check_b.py --check\n"
        "      - name: C\n        run: |\n          python3 not_a_single_line_step.py\n"
        "      - name: D\n        run: dotnet build\n"
        "      - name: E\n        run: |\n          # why\n          python3 .github/scripts/audit/check_e.py --self-test\n"
        "          python3 .github/scripts/audit/check_e.py\n"
        "      - name: F\n        run: |\n          cd x\n          python3 .github/scripts/audit/check_f.py\n"
        "      - name: G\n        run: |\n          python3 .github/scripts/audit/check_plugin_zip.py bin/latest.zip\n"
        "      # python3 .github/scripts/audit/check_only_in_a_comment.py\n"
    )
    found = steps(sample)
    assert found == ['python3 .github/scripts/audit/check_a.py',
                     'python3 .github/scripts/audit/check_b.py --check',
                     'python3 not_a_single_line_step.py',
                     'python3 .github/scripts/audit/check_e.py --self-test',
                     'python3 .github/scripts/audit/check_e.py'], found
    assert unread(sample, found) == ['check_f'], 'a script only a mixed block runs is reported, one in a comment is not'
    assert unread(sample, found[:2]) == ['check_e', 'check_f'], 'a block step left unread is reported'
    assert models('        run: |\n          MODELS="m_one m_two"\n') == ['m_one', 'm_two'], 'the models line is read'
    assert models("no such line") == [], "without a models line there are none"
    assert unlisted_models(['a_model', 'phases'], ['a_model', 'b_model', 'check_x']) == ['b_model'], \
        'a model script the line does not name is reported, a listed one and a check are not'
    # A1190: a model runs when a module it imports changed, not when only a comment of its own did.
    sources = {('base', 'm'): 'import h\nprint(h.f())\n', ('base', 'h'): 'def f():\n    return 1\n',
               (None, 'm'): 'import h\nprint(h.f())  # reworded\n', (None, 'h'): 'def f():\n    return 2\n',
               ('base', 'n'): 'print(1)\n', (None, 'n'): 'print(1)  # reworded\n'}
    def read(rev, name):
        return sources.get(('base' if rev is not None else None, name))
    assert changed_models(['m', 'n'], 'base', read) == ['m'], 'an imported module\'s code runs a model, a comment does not'
    assert changed_models(['m', 'n'], '', read) == ['m', 'n'], 'without a base every model runs'
    # A1878: a detached checkout and a new branch have no upstream; the base is then where HEAD left main, never HEAD.
    answers = {'rev-parse': '', 'merge-base': 'left-main'}
    def ask(*args):
        return answers[args[0]]
    assert model_base('', ask) == 'left-main', 'without an upstream the base is where HEAD left main'
    assert model_base('pushed', ask) == 'pushed', 'the revision the gate names comes first'
    answers.update({'rev-parse': 'origin/b'})
    assert model_base('', ask) == 'origin/b', 'the branch\'s upstream comes before main'
    answers.update({'rev-parse': '', 'merge-base': ''})
    assert model_base('', ask) == '', 'no base is no base, not HEAD'
    print('self-test ok: single-line Python steps and blocks of nothing else are read with their arguments; a script the '
          'workflow names and nothing runs here is reported; other tools are left out; a model missing from the list is reported; a model runs on changed code of an imported module, '
          'not on a comment, and is compared with what the remote holds or where the branch left main, never with HEAD')


def untracked_files():
    """Files git does not track yet and does not ignore - the scripts' file lists leave them out."""
    out = subprocess.run(['git', 'ls-files', '--others', '--exclude-standard'], capture_output=True, text=True)
    return [line for line in out.stdout.splitlines() if line]


def main():
    self_test()
    if not WORKFLOW.exists():
        print(f'{WORKFLOW} not found - run from the repository root')
        return 2

    untracked = untracked_files()
    if untracked:
        print(f'{len(untracked)} untracked file(s) the checks would not see - stage them first (git add):')
        for name in untracked[:20]:
            print(f'  {name}')
        return 2

    text = WORKFLOW.read_text(encoding='utf-8')
    found = steps(text)
    lost = unread(text, found)
    if lost:
        print('script(s) the workflow runs in a form this runner does not read, so no push would check them:', ', '.join(lost))
        return 2
    named = models(text)
    unlisted = unlisted_models(named, [path.stem for path in pathlib.Path(AUDIT).glob('*.py')])
    if unlisted:
        print('model(s) missing from the MODELS line of the workflow, so nothing runs them:', ', '.join(unlisted))
        return 2
    args = sys.argv[1:]
    given = next((args[i + 1] for i, a in enumerate(args) if a == '--base' and i + 1 < len(args)), '')
    if '--base' in args and not given:
        print('--base needs a revision')
        return 2
    chosen = named if '--models' in args else changed_models(named, model_base(given))
    found += [f'python3 {AUDIT}{name}.py' for name in chosen]
    skipped = [name for name in named if name not in chosen]
    if skipped:
        print('models unchanged, not run (--models runs them):', ', '.join(skipped))
    missing = [s for s in found if not pathlib.Path(shlex.split(s)[1]).exists()]
    if not found or missing:
        print('workflow steps unreadable or pointing at missing scripts:', missing or 'none found')
        return 2

    # --skip NAME leaves out the step whose script is NAME.py, said out loud (the pre-push gate on main: the release text
    # lives in the working branch until it merges, A895).
    skip = {args[i + 1] for i, a in enumerate(args) if a == '--skip' and i + 1 < len(args)}
    if '--skip' in args and not skip:
        print('--skip needs the name of a check')
        return 2
    for name in sorted(skip):
        print(f'skipped on request: {name}')
    found = [s for s in found if pathlib.Path(shlex.split(s)[1]).stem not in skip]

    failed = run_all(found, say=lambda line: print(line, flush=True))
    print(f'{len(found)} workflow step(s) run, {len(failed)} failed.')
    return 1 if failed else 0


if __name__ == '__main__':
    sys.exit(main())
