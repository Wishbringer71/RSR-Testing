#!/usr/bin/env python3
"""Am I actually synced, and is what I am measuring against still alive?

Run this before changing code, and again before making any statement about branch, tag or sync
state. It exists because that statement was made wrong: upstream was reported as twenty-one commits
ahead when it was two. The measurement had used the local `main`, which had been sitting at an
August commit while main itself moved forward through pull request merges on GitHub - a local branch
follows nothing on its own. Git had been saying so all along, in `git branch -vv`: "behind 382".

The working clone here is long-lived, not a fresh checkout per session, so every local ref is a
claim about the past rather than about the remote. This script refuses to take any of them at face
value:

- It fetches both remotes with --prune first, because a measurement against unfetched refs measures
  the last fetch, not the remote.
- It measures HEAD - what is actually checked out - against upstream/main, never a named local
  branch. That single substitution is what produced the wrong number.
- It reports every local branch that is behind its remote, and every one whose remote is gone.
- It names every branch of origin that origin/main holds in full, or says there is none, so a statement about
  them rests on a measurement, not on an earlier claim (A1082).

Exit code 1 when HEAD is behind upstream/main or that could not be measured, because being level with it is the
precondition for changing code.
Stale and orphaned branches are printed but do not fail the run; the script surfaces them and does not
act. A local branch whose remote is gone is deleted by Claude and reported, without approval
(CLAUDE.md, "Grenzen und Löschungen"). What the script tells apart is whether
deleting it loses a change: a commit counts as held when a remote branch has it, by id or as the same
patch (`git cherry`) - a commit carried over by a merge, a rebase or a cherry-pick has another id. Before
A999 only the id was compared, and a branch whose one commit main held as the same patch was named
"only here" and held for an approval.

Not part of CI. In CI the clone is fresh and every ref is current, so there would be nothing to
find; the failure this guards against belongs to a persistent working copy.

Usage: python3 .github/scripts/audit/check_sync_state.py [--no-fetch]
"""
import subprocess
import os
import sys

UPSTREAM_URL = 'https://github.com/FFXIV-CombatReborn/RotationSolverReborn.git'


def git(*args, check=True):
    result = subprocess.run(('git',) + args, capture_output=True, text=True)
    if check and result.returncode != 0:
        raise RuntimeError('git %s failed: %s' % (' '.join(args), result.stderr.strip()))
    return result.stdout.strip()


def counts(left, right):
    """Commits in `left` not in `right`, and the other way round."""
    out = git('rev-list', '--left-right', '--count', '%s...%s' % (left, right))
    a, b = out.split()
    return int(a), int(b)


def changes_held_nowhere(branch):
    """How many commits of <branch> no remote branch holds, by id or as the same patch."""
    candidates = set(git('rev-list', branch, '--not', '--remotes').split())
    if not candidates:
        return 0
    for remote in git('for-each-ref', '--format=%(refname:short)', 'refs/remotes').split():
        if remote.endswith('/HEAD') or '/' not in remote:
            continue
        for line in git('cherry', remote, branch).split('\n'):
            if line.startswith('- '):
                candidates.discard(line[2:].strip())
        if not candidates:
            return 0
    return len(candidates)


def remotes():
    return set(git('remote').split())


def merged_remote_branches():
    """(merged, unchanged) branches of origin: every change held by origin/main, by id or as the same patch; and those
    without a change of their own, standing on a state main itself once had - a branch just made for new work.

    A branch taken in by a merge commit is beside main's chain of first parents, a new one on it; one taken in by a
    fast-forward is on it too and is named with the new ones. main and the branch HEAD tracks are left out: the one is
    the base, the other the branch in use.
    """
    if 'origin/main' not in git('for-each-ref', '--format=%(refname:short)', 'refs/remotes/origin').split():
        return None
    tracked = git('rev-parse', '--abbrev-ref', '--symbolic-full-name', '@{upstream}', check=False)
    own_states = set(git('rev-list', '--first-parent', 'origin/main').split())
    merged, unchanged = [], []
    for ref in git('for-each-ref', '--format=%(refname:short)', 'refs/remotes/origin').split():
        if ref in ('origin', 'origin/HEAD', 'origin/main', tracked):
            continue
        if git('rev-parse', ref) in own_states:
            unchanged.append(ref.removeprefix('origin/'))
        elif not any(line.startswith('+ ') for line in git('cherry', 'origin/main', ref).split('\n')):
            merged.append(ref.removeprefix('origin/'))
    return merged, unchanged


def report_merged_remote_branches():
    """Name every merged branch of origin, or say there is none, so no statement about them rests on memory (A1082)."""
    measured = merged_remote_branches()
    if measured is None:
        print('\nremote branches: origin/main not present, not measured')
        return
    merged, unchanged = measured
    print('\nremote branches of origin fully held by origin/main (deletion cases; this session may not delete refs):')
    for name in merged:
        print('  %s' % name)
    if not merged:
        print('  none')
    if unchanged:
        print('remote branches of origin without a change of their own (new, or fast-forwarded; no deletion case): %s'
              % ', '.join(unchanged))


def measure(do_fetch=True):
    """Measure the working copy in the current directory and say so; 1 when no change may be made.

    Every verdict this script gives is made here, so the self-test can hold each one against a
    constructed repository instead of testing git's own counting.
    """
    present = remotes()

    fetch_failed = []
    if do_fetch:
        for remote in ('origin', 'upstream'):
            if remote in present:
                print('fetching %s ...' % remote)
                result = subprocess.run(('git', 'fetch', '--prune', '--tags', remote),
                                        capture_output=True, text=True)
                # A fetch that fails leaves the refs of the last one, and every count below would
                # describe that older state while reading exactly like a current one - the error this
                # script exists to prevent. Say so and refuse the verdict.
                if result.returncode != 0:
                    fetch_failed.append(remote)
                    print('  FETCH FAILED for %s: %s' % (remote, (result.stderr.strip().splitlines() or [''])[-1]))
        print()

    head = git('rev-parse', '--abbrev-ref', 'HEAD')
    print('checked out: %s (%s)' % (head, git('rev-parse', '--short', 'HEAD')))

    failed = bool(fetch_failed)

    # A shallow clone cannot answer this question at all: rev-list walks history that is not there,
    # and the count it returns is not wrong-looking, it is simply wrong. Found the hard way - a
    # freshly provisioned working copy reported "0 behind, 123 ahead" where the real figures were
    # "0 behind, 390 ahead". The first number happened to be right, which is the dangerous kind of
    # silent null result: it reads exactly like a clean measurement.
    if git('rev-parse', '--is-shallow-repository') == 'true':
        print('\nThis is a SHALLOW clone. Every count below is unreliable, because the history the\n'
              'comparison needs is not present. Run `git fetch --unshallow origin` (and fetch\n'
              'upstream afterwards) before making any statement about sync state.')
        return 1

    if 'upstream' in present:
        behind, ahead = counts('upstream/main', 'HEAD')
        print('HEAD vs upstream/main: %d behind, %d ahead' % (behind, ahead))
        if behind:
            print('  -> not synced. Merge upstream/main before changing code.')
            failed = True
    else:
        print('no upstream remote configured')

    print('\nlocal branches measured against their remote:')
    for line in git('for-each-ref', '--format=%(refname:short)|%(upstream:short)|%(upstream:track)',
                    'refs/heads').split('\n'):
        if not line:
            continue
        name, tracked, track = (line.split('|') + ['', ''])[:3]
        if not tracked:
            print('  %-34s no remote-tracking branch' % name)
        elif 'gone' in track:
            lost = changes_held_nowhere(name)
            if lost:
                print('  %-34s remote is GONE, %d change(s) held by no remote branch - carry them over or drop them'
                      ' with a reason in the archive, then delete it and report it' % (name, lost))
            else:
                print('  %-34s remote is GONE, every change held by a remote branch - delete it (git branch -D),'
                      ' then report it' % name)
        elif 'behind' in track:
            print('  %-34s %s - stale, do not measure against it' % (name, track))
        elif track:
            print('  %-34s %s' % (name, track))
        else:
            print('  %-34s up to date' % name)

    report_merged_remote_branches()

    if fetch_failed:
        print('\nThe fetch of %s failed, so the figures above are those of the last fetch. No statement '
              'about sync state.' % ' and '.join(fetch_failed))
        return 1

    if failed:
        print('\nHEAD is behind upstream. Syncing is the precondition for changing code.')
        return 1

    # After the last section, where the session brief still shows it: a clone without the remote measured nothing.
    if 'upstream' not in present:
        print('\nNOT MEASURED against upstream: this clone has no upstream remote. Add it before changing code:\n'
              '  git remote add upstream %s' % UPSTREAM_URL)
        return 1

    print('\nHEAD is up to date with upstream/main.')
    return 0


def self_test():
    """Hold every verdict of measure() against a constructed repository.

    The earlier self-test asked git whether it counts and whether it knows a shallow clone, which
    git always does; a broken verdict in this script would have passed it (A286, C2).
    """
    # A986: a self-test that builds repositories finds them from its paths, never through a hook's GIT_DIR.
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import gitenv
    gitenv.scrub()
    import contextlib
    import io
    import tempfile

    def run(*args):
        subprocess.run(('git',) + args, capture_output=True, text=True, check=True)

    def verdict(do_fetch=True):
        buffer = io.StringIO()
        with contextlib.redirect_stdout(buffer):
            code = measure(do_fetch)
        return code, buffer.getvalue()

    original = os.getcwd()
    workspace = tempfile.mkdtemp()
    try:
        upstream = os.path.join(workspace, 'upstream')
        clone = os.path.join(workspace, 'clone')
        os.makedirs(upstream)
        os.chdir(upstream)
        run('init', '-q', '-b', 'main')
        run('config', 'user.email', 't@t')
        run('config', 'user.name', 't')
        open('f', 'w').write('1')
        run('add', 'f')
        run('commit', '-qm', 'one')
        os.chdir(workspace)
        run('clone', '-q', '-o', 'upstream', upstream, clone)
        os.chdir(clone)
        run('config', 'user.email', 't@t')
        run('config', 'user.name', 't')

        code, text = verdict()
        if code != 0 or '0 behind' not in text:
            raise AssertionError('a synced copy was not reported synced:\n' + text)

        # Upstream moves on: the copy is behind and may not change code.
        os.chdir(upstream)
        open('f', 'w').write('2')
        run('commit', '-qam', 'two')
        os.chdir(clone)
        code, text = verdict()
        if code != 1 or '1 behind' not in text:
            raise AssertionError('a copy one commit behind was not refused:\n' + text)

        # A local branch whose remote is gone is named as a deletion candidate.
        run('merge', '-q', '--ff-only', 'upstream/main')
        run('checkout', '-q', '-b', 'topic')
        run('push', '-q', 'upstream', 'topic')
        run('branch', '-q', '--set-upstream-to', 'upstream/topic')
        os.chdir(upstream)
        run('branch', '-q', '-D', 'topic')
        os.chdir(clone)
        code, text = verdict()
        if 'GONE, every change held by a remote branch' not in text:
            raise AssertionError('a merged branch whose remote is gone was not named for deletion:\n' + text)

        # The same with a commit that no remote holds: its change would be lost.
        open('g', 'w').write('x')
        run('add', 'g')
        run('commit', '-qm', 'local only')
        code, text = verdict()
        if '1 change(s) held by no remote branch' not in text:
            raise AssertionError('a branch with a change held nowhere else was named for deletion:\n' + text)

        # A999: the remote's main gets the same change under another id (as a merge, rebase or cherry-pick
        # leaves it) - deleting the branch loses nothing.
        os.chdir(upstream)
        open('g', 'w').write('x')
        run('add', 'g')
        run('commit', '-qm', 'the same change, another id')
        os.chdir(clone)
        code, text = verdict()
        if 'GONE, every change held by a remote branch' not in text:
            raise AssertionError('a change main holds as the same patch was counted as held nowhere:\n' + text)
        run('checkout', '-q', 'main')

        # The fetch fails: the old refs must not pass as current (C3).
        run('remote', 'set-url', 'upstream', os.path.join(workspace, 'nowhere'))
        code, text = verdict()
        if code != 1 or 'FETCH FAILED' not in text:
            raise AssertionError('a failed fetch was taken as a current measurement:\n' + text)

        # A shallow clone gives no verdict at all.
        shallow = os.path.join(workspace, 'shallow')
        os.chdir(workspace)
        run('clone', '-q', '--depth', '1', 'file://' + upstream, shallow)
        os.chdir(shallow)
        code, text = verdict(do_fetch=False)
        if code != 1 or 'SHALLOW' not in text:
            raise AssertionError('a shallow clone was measured:\n' + text)

        # A1082: the branches of origin that main holds are named, by id or as the same patch; one with a change of
        # its own is not; with none merged the report says so.
        origin = os.path.join(workspace, 'origin')
        tracking = os.path.join(workspace, 'tracking')
        os.makedirs(origin)
        os.chdir(origin)
        run('init', '-q', '-b', 'main')
        run('config', 'user.email', 't@t')
        run('config', 'user.name', 't')
        open('f', 'w').write('1')
        run('add', 'f')
        run('commit', '-qm', 'base')
        os.chdir(workspace)
        run('clone', '-q', origin, tracking)
        os.chdir(tracking)
        code, text = verdict()
        if code != 1 or 'up to date with upstream' in text or 'NOT MEASURED' not in text.split('remote branches')[-1]:
            raise AssertionError('a clone without an upstream remote passed as synced:\n' + text)
        if 'fully held by origin/main' not in text or '\n  none' not in text:
            raise AssertionError('with no merged branch the report did not say none:\n' + text)
        os.chdir(origin)
        for branch, name in (('merged', 'm'), ('patched', 'p'), ('open', 'o')):
            run('checkout', '-q', '-b', branch, 'main')
            open(name, 'w').write(name)
            run('add', name)
            run('commit', '-qm', branch)
            run('checkout', '-q', 'main')
        run('merge', '-q', '--no-ff', '-m', 'merge', 'merged')
        run('cherry-pick', 'patched')
        run('branch', 'fresh', 'main')
        run('branch', 'older', 'main~1')
        os.chdir(tracking)
        code, text = verdict()
        listed, _, unchanged = text.partition('fully held by origin/main')[2].partition('without a change of their own')
        if 'fresh' in listed or 'older' in listed or 'fresh, older' not in unchanged:
            raise AssertionError('a branch without a change of its own was named as a deletion case:\n' + text)
        if '\n  merged' not in listed or '\n  patched' not in listed:
            raise AssertionError('a branch main holds by id or as the same patch was not named:\n' + text)
        if '\n  open' in listed or '\n  none' in listed:
            raise AssertionError('a branch with a change of its own was named as merged:\n' + text)

        print('self-test ok: synced, behind, a gone remote with every change held, with one held nowhere and with '
              'one held as the same patch, a failed fetch, a clone without upstream and a shallow clone each get their verdict; merged branches '
              'of origin are named, one with its own change is not, one without any is named apart\n')
    finally:
        os.chdir(original)
        subprocess.run(['rm', '-rf', workspace], capture_output=True)


def main():
    self_test()
    if '--self-test' in sys.argv:
        return 0
    return measure('--no-fetch' not in sys.argv)


if __name__ == '__main__':
    sys.exit(main())
