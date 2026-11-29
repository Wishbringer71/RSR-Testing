#!/usr/bin/env python3
"""Git without the repository a hook runs in (concept 24, "Prüfen in dieser Umgebung statt auf GitHub", A986).

Git sets GIT_DIR for a hook: relative (".git") from the main checkout, absolute from a linked worktree. A check started
from the pre-push gate inherits it, and a self-test that builds its own repository with `git -C <temp>` then writes into
the repository that is pushing. On 29.11.2026 three self-tests put their commits on the local main of the worktree
wt-main and emptied its index; the push failed only at their test identity.

Removed are the variables git itself names as bound to a repository (`git rev-parse --local-env-vars`), except the
configuration ones (GIT_CONFIG*), which carry this session's proxy and certificate settings.

  scrub()          in a self-test that builds repositories, before its first git call: os.environ without them
  repository_free  a copy of an environment without them, for a subprocess (the pre-push gate's checks)
  gitenv.py --self-test   both sides of the hazard, then every check script that runs `git init` or `git clone` has its own
                          self-test run with GIT_DIR on a sacrificial repository, which must stay as it was
"""

import os
import pathlib
import re
import subprocess
import sys
import tempfile

# git 2.43's answer, used only when git cannot be asked.
_FALLBACK = ("GIT_ALTERNATE_OBJECT_DIRECTORIES", "GIT_OBJECT_DIRECTORY", "GIT_DIR", "GIT_WORK_TREE",
             "GIT_IMPLICIT_WORK_TREE", "GIT_GRAFT_FILE", "GIT_INDEX_FILE", "GIT_NO_REPLACE_OBJECTS",
             "GIT_REPLACE_REF_BASE", "GIT_PREFIX", "GIT_SHALLOW_FILE", "GIT_COMMON_DIR")


def bound_variables():
    """The repository-bound variables git names, without its configuration variables."""
    try:
        out = subprocess.run(["git", "rev-parse", "--local-env-vars"], capture_output=True, text=True,
                             env=_without(os.environ, _FALLBACK))
        names = [n for n in out.stdout.split() if n] if out.returncode == 0 else []
    except OSError:
        names = []
    return tuple(n for n in (names or _FALLBACK) if not n.startswith("GIT_CONFIG"))


def _without(env, names):
    return {k: v for k, v in env.items() if k not in names}


def repository_free(env=None):
    """A copy of env (default os.environ) without the variables that bind git to a repository."""
    return _without(os.environ if env is None else env, bound_variables())


def scrub():
    """Removes them from this process's environment, so every later git call finds its repository from its path."""
    for name in bound_variables():
        os.environ.pop(name, None)


def _git(args, cwd, env):
    ident = {"GIT_AUTHOR_NAME": "t", "GIT_AUTHOR_EMAIL": "t@t", "GIT_COMMITTER_NAME": "t", "GIT_COMMITTER_EMAIL": "t@t"}
    return subprocess.run(["git", *args], cwd=cwd, env={**env, **ident}, capture_output=True, text=True)


def _state(repo):
    head = _git(["rev-parse", "HEAD"], repo, repository_free()).stdout.strip()
    status = _git(["status", "--porcelain"], repo, repository_free()).stdout
    return head, status


def _sacrificial(base):
    repo = pathlib.Path(base) / "outer"
    repo.mkdir()
    env = repository_free()
    _git(["init", "-q", "-b", "main"], repo, env)
    (repo / "kept.txt").write_text("kept\n")
    _git(["add", "kept.txt"], repo, env)
    _git(["commit", "-q", "-m", "outer"], repo, env)
    return repo


def _inner_commit(base, env):
    inner = pathlib.Path(base) / "inner"
    inner.mkdir()
    _git(["-C", str(inner), "init", "-q"], base, env)
    (inner / "x").write_text("x\n")
    _git(["-C", str(inner), "add", "-A"], base, env)
    _git(["-C", str(inner), "commit", "-q", "-m", "inner"], base, env)


def check_scripts(root):
    """The check scripts that build git repositories (a git "init" or "clone" anywhere in them)."""
    found = []
    for path in sorted((root / ".github" / "scripts").rglob("*.py")):
        if path.name == "gitenv.py":
            continue
        text = path.read_text(encoding="utf-8", errors="replace")
        if re.search(r"""["'](init|clone)["']""", text):
            found.append(path)
    return found


def self_test():
    failed = []
    unit = repository_free({"GIT_DIR": "/x", "GIT_INDEX_FILE": "/i", "GIT_CONFIG_COUNT": "1", "GIT_SSL_CAINFO": "c",
                            "PATH": "p"})
    if "GIT_DIR" in unit or "GIT_INDEX_FILE" in unit:
        failed.append("GIT_DIR and GIT_INDEX_FILE are removed")
    if unit.get("GIT_CONFIG_COUNT") != "1" or unit.get("GIT_SSL_CAINFO") != "c" or unit.get("PATH") != "p":
        failed.append("configuration, certificate and PATH stay")

    with tempfile.TemporaryDirectory() as tmp:
        outer = _sacrificial(tmp)
        before = _state(outer)
        hook_env = {**repository_free(), "GIT_DIR": str(outer / ".git")}
        (pathlib.Path(tmp) / "raw").mkdir()
        _inner_commit(pathlib.Path(tmp) / "raw", hook_env)
        if _state(outer) == before:
            failed.append("the hazard is real: with GIT_DIR set, git -C <other> writes into the outer repository")
    with tempfile.TemporaryDirectory() as tmp:
        outer = _sacrificial(tmp)
        before = _state(outer)
        hook_env = {**repository_free(), "GIT_DIR": str(outer / ".git")}
        (pathlib.Path(tmp) / "clean").mkdir()
        _inner_commit(pathlib.Path(tmp) / "clean", repository_free(hook_env))
        if _state(outer) != before:
            failed.append("without the bound variables the outer repository stays as it was")

    root = pathlib.Path(__file__).resolve().parents[3]
    scripts = check_scripts(root)
    if not any(p.name == "concept_first.py" for p in scripts):
        failed.append("the sweep finds the scripts that build repositories (concept_first.py among them)")
    for script in scripts:
        if "--self-test" not in script.read_text(encoding="utf-8", errors="replace"):
            failed.append(f"{script.name} builds repositories but has no --self-test to run it alone")
            continue
        with tempfile.TemporaryDirectory() as tmp:
            outer = _sacrificial(tmp)
            before = _state(outer)
            env = {**repository_free(), "GIT_DIR": str(outer / ".git")}
            run = subprocess.run([sys.executable, str(script), "--self-test"], cwd=root, env=env, capture_output=True,
                                 text=True, timeout=600)
            if _state(outer) != before:
                failed.append(f"{script.name} --self-test wrote into the repository GIT_DIR named")
            if run.returncode != 0:
                failed.append(f"{script.name} --self-test fails with GIT_DIR set: {(run.stdout + run.stderr)[-300:]}")

    for item in failed:
        print("self-test failed:", item)
    if not failed:
        print(f"self-test ok: with GIT_DIR set git writes into another repository, without the bound variables it does "
              f"not, configuration stays; {len(scripts)} check script(s) that build repositories left a repository "
              f"named by GIT_DIR as it was")
    return 1 if failed else 0


if __name__ == "__main__":
    if sys.argv[1:] == ["--self-test"]:
        sys.exit(self_test())
    print(__doc__)
    sys.exit(2)
