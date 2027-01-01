#!/usr/bin/env python3
"""Refuse fork commits whose author or committer address or name is not one this repository
publishes under, and test the commit hooks that refuse them first.

Why this exists, and why it is not enough on its own
----------------------------------------------------
Six commits in September 2026 carried a real name and a private address into a public repository,
because a `git -c user.name=... -c user.email=...` was placed in front of each commit, overriding
the repository's already correct configuration. They were found on the commit page afterwards.

GitHub's own guard against command line pushes that expose a private email did not catch it. It
checks whether the author address is a private email ON the pushing account. The address in
question was not listed on that account, so GitHub did not recognise it as the account's and let
the push through - while the credential in that environment authenticates AS that account, so the
commits arrived as its own pushes.
A protection that only covers addresses the account knows cannot cover an address supplied from
outside it.

The primary guard is therefore `.githooks/pre-commit`, which refuses the commit before it exists.
This script is the second line, for a clone that has no `core.hooksPath` set: it reports after the
fact, which is late - a commit is public and permanent, and a history rewrite does not reach the
commits GitHub keeps for a pull request. Late is still better than never, because it names the
commits that need cleaning while the number is small.

Names are checked as well (procedure from KSP-MyContracts, 13.11.2026): a local client such as
Visual Studio writes the user.name of its machine into a commit, whatever the address is. The
hooks are tested here against constructed commits, in a temporary repository: a check of the
hooks is a check like any other and fails silently without one (A750).

Scope
-----
Only the fork's own commits, `upstream/main..HEAD`. Everything reachable from upstream carries the
addresses of its own authors, which are none of this repository's business. If that range cannot
be resolved the script FAILS rather than passing: a silent zero-finding is indistinguishable from
a clean tree, and this class is exactly the one where that difference matters.
"""

import re
import subprocess
import os
import sys

ALLOWED = re.compile(
    r"^(noreply@anthropic\.com"
    r"|noreply@github\.com"  # GitHub itself, as committer on a merge done on the web
    r"|[0-9]+\+[A-Za-z0-9_-]+@users\.noreply\.github\.com)$"
)

ALLOWED_NAMES = {"Claude", "GitHub", "Wishbringer", "Wishbringer71"}  # in step with .githooks/pre-commit

SEPARATOR = "\x1f"


def git(*args: str) -> str:
    result = subprocess.run(
        ["git", *args], capture_output=True, text=True, encoding="utf-8", errors="replace"
    )
    if result.returncode != 0:
        raise RuntimeError(f"git {' '.join(args)} failed: {result.stderr.strip()}")
    return result.stdout


def offending_addresses(line: str) -> list[str]:
    """Return the addresses and names on this log line that are not allowed."""
    parts = line.split(SEPARATOR)
    if len(parts) == 4:
        parts = [parts[0], "Claude", parts[1], "Claude", parts[2], parts[3]]
    if len(parts) != 6:
        return []
    _, author_name, author_mail, committer_name, committer_mail, _ = parts
    found = [a for a in {author_mail, committer_mail} if a and not ALLOWED.match(a)]
    found += [n for n in {author_name, committer_name} if n and n not in ALLOWED_NAMES]
    return found


def hook_refuses(name: str, mail: str, merge: bool) -> bool:
    """Run .githooks/pre-commit (or pre-merge-commit) in a temporary repository for a commit by this identity."""
    import os
    import pathlib
    import tempfile
    hooks = pathlib.Path(__file__).resolve().parents[3] / ".githooks"
    with tempfile.TemporaryDirectory() as tmp:
        subprocess.run(["git", "init", "-q", tmp], check=True, capture_output=True)
        env = dict(clean_environment(), GIT_AUTHOR_NAME=name, GIT_AUTHOR_EMAIL=mail, GIT_COMMITTER_NAME=name,
                   GIT_COMMITTER_EMAIL=mail)
        hook = hooks / ("pre-merge-commit" if merge else "pre-commit")
        return subprocess.run(["sh", str(hook)], cwd=tmp, env=env, capture_output=True).returncode != 0


def secret_refused(staged: str, secret: str, before: str = "") -> bool:
    """Run .githooks/pre-commit with FFLogsClientSecret set to a constructed value and a staged file; before is what the
    last commit holds of it."""
    import pathlib
    import tempfile
    hook = pathlib.Path(__file__).resolve().parents[3] / ".githooks" / "pre-commit"
    with tempfile.TemporaryDirectory() as tmp:
        env = dict(clean_environment(), GIT_AUTHOR_NAME="Claude", GIT_AUTHOR_EMAIL="noreply@anthropic.com",
                   GIT_COMMITTER_NAME="Claude", GIT_COMMITTER_EMAIL="noreply@anthropic.com", FFLogsClientSecret=secret)
        def run(*args):
            subprocess.run(["git", *args], cwd=tmp, env=env, check=True, capture_output=True)
        run("init", "-q")
        file = pathlib.Path(tmp) / "a.txt"
        file.write_text(before or "first\n", encoding="utf-8")
        run("add", "-A")
        run("commit", "-q", "-m", "base")
        file.write_text(staged, encoding="utf-8")
        run("add", "-A")
        done = subprocess.run(["sh", str(hook)], cwd=tmp, env=env, capture_output=True, text=True)
        if secret and secret in done.stdout + done.stderr:
            raise RuntimeError("the hook printed the value it guards")
        return done.returncode != 0


def clean_environment() -> dict:
    """The environment without git's own variables. Run from a git hook or with git -c, GIT_DIR, GIT_INDEX_FILE and
    GIT_CONFIG_PARAMETERS would point the test's git calls at the outer repository (KSP-MyContracts, passed on in
    KerbalMissionDirector #5, 14.11.2026)."""
    import os
    return {k: v for k, v in os.environ.items() if not k.startswith("GIT_")}


def outgoing_offenders(updates: str) -> list[str]:
    """The commits a push sends, from the lines git gives pre-push on stdin (local ref, local sha, remote ref,
    remote sha), each checked as the CI checks it. A cherry-pick and --no-verify pass pre-commit; this is the last
    point before a name or an address reaches origin (from Retainer-Repricer, passed on in KerbalMissionDirector #5)."""
    zero = "0" * 40
    found = []
    for update in updates.splitlines():
        parts = update.split()
        if len(parts) != 4 or parts[1] == zero:
            continue
        local, remote = parts[1], parts[3]
        # Upstream's commits are not the fork's to answer for; the CI checks only upstream/main..HEAD, and so does this.
        span = [local, "--not", "--remotes"] if remote == zero else [f"{remote}..{local}", "--not", "--remotes=upstream"]
        log = git("log", f"--format=%h{SEPARATOR}%an{SEPARATOR}%ae{SEPARATOR}%cn{SEPARATOR}%ce{SEPARATOR}%s", *span)
        for line in log.splitlines():
            found += [f"{line.split(SEPARATOR)[0]} {o}" for o in offending_addresses(line)]
    return found


def push_refused(name: str, mail: str, from_upstream: bool = False, without_python: bool = False) -> bool:
    """Push a commit by this identity to a throwaway remote through .githooks/pre-push; True when refused. With
    from_upstream the commit is also reachable from upstream/main, as after merging an upstream release; without_python the
    push finds no Python to check it with."""
    import pathlib
    import shutil
    import tempfile
    hooks = pathlib.Path(__file__).resolve().parents[3] / ".githooks"
    with tempfile.TemporaryDirectory() as tmp:
        remote, work = f"{tmp}/remote.git", f"{tmp}/work"
        env = clean_environment()
        def run(*args, cwd=None, **extra):
            return subprocess.run(["git", *args], cwd=cwd, env=dict(env, **extra), capture_output=True)
        run("init", "-q", "--bare", remote)
        run("init", "-q", work)
        run("config", "core.hooksPath", str(hooks), cwd=work)
        good = dict(GIT_AUTHOR_NAME="Claude", GIT_AUTHOR_EMAIL="noreply@anthropic.com",
                    GIT_COMMITTER_NAME="Claude", GIT_COMMITTER_EMAIL="noreply@anthropic.com")
        run("commit", "-q", "--allow-empty", "-m", "base", cwd=work, **good)
        run("remote", "add", "origin", remote, cwd=work)
        if run("push", "-q", "origin", "HEAD:refs/heads/main", cwd=work).returncode != 0:
            raise RuntimeError("the clean base commit was refused")
        # --no-verify stands for every way past pre-commit, cherry-pick among them.
        run("commit", "-q", "--allow-empty", "--no-verify", "-m", "next", cwd=work,
            GIT_AUTHOR_NAME=name, GIT_AUTHOR_EMAIL=mail, GIT_COMMITTER_NAME=name, GIT_COMMITTER_EMAIL=mail)
        if from_upstream:
            run("update-ref", "refs/remotes/upstream/main", "HEAD", cwd=work)
        if without_python:
            tools = pathlib.Path(tmp) / "bin"
            tools.mkdir()
            for tool in ("git", "sh", "dirname", "cat"):
                (tools / tool).symlink_to(shutil.which(tool))
            return run("push", "-q", "origin", "HEAD:refs/heads/main", cwd=work, PATH=str(tools)).returncode != 0
        return run("push", "-q", "origin", "HEAD:refs/heads/main", cwd=work).returncode != 0


def self_test() -> None:
    """Run against constructed lines, because a check that never fires proves nothing."""
    # A986: a self-test that builds repositories finds them from its paths, never through a hook's GIT_DIR.
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import gitenv
    gitenv.scrub()
    cases = [
        (f"abc123{SEPARATOR}noreply@anthropic.com{SEPARATOR}noreply@anthropic.com{SEPARATOR}msg",
         [], "the identity this repository publishes under"),
        (f"abc123{SEPARATOR}64041682+Wishbringer71@users.noreply.github.com"
         f"{SEPARATOR}64041682+Wishbringer71@users.noreply.github.com{SEPARATOR}msg",
         [], "a GitHub noreply address"),
        (f"abc123{SEPARATOR}64041682+Wishbringer71@users.noreply.github.com"
         f"{SEPARATOR}noreply@github.com{SEPARATOR}msg",
         [], "a web merge, where GitHub itself is the committer"),
        (f"abc123{SEPARATOR}private.person@example.com"
         f"{SEPARATOR}private.person@example.com{SEPARATOR}msg",
         ["private.person@example.com"], "a private address of a real person, the shape that actually leaked"),
        (f"abc123{SEPARATOR}noreply@anthropic.com"
         f"{SEPARATOR}someone@example.com{SEPARATOR}msg",
         ["someone@example.com"], "a clean author with a leaking committer"),
        (f"abc123{SEPARATOR}someone@example.com"
         f"{SEPARATOR}noreply@anthropic.com{SEPARATOR}msg",
         ["someone@example.com"], "a leaking author with a clean committer"),
        (f"abc123{SEPARATOR}noreply@anthropic.com.evil.example{SEPARATOR}"
         f"noreply@anthropic.com{SEPARATOR}msg",
         ["noreply@anthropic.com.evil.example"], "an address that merely starts with an allowed one"),
        (f"abc123{SEPARATOR}Real Person{SEPARATOR}noreply@anthropic.com{SEPARATOR}Claude"
         f"{SEPARATOR}noreply@anthropic.com{SEPARATOR}msg",
         ["Real Person"], "a machine's user.name with a published address"),
        (f"abc123{SEPARATOR}Wishbringer71{SEPARATOR}64041682+Wishbringer71@users.noreply.github.com"
         f"{SEPARATOR}GitHub{SEPARATOR}noreply@github.com{SEPARATOR}msg",
         [], "the account name and GitHub as web committer"),
    ]
    for line, expected, what in cases:
        found = sorted(offending_addresses(line))
        if found != sorted(expected):
            print(f"SELF-TEST FAILED on {what}: expected {expected}, got {found}")
            sys.exit(2)
    hook_cases = [
        ("Claude", "noreply@anthropic.com", False, False, "the published identity"),
        ("Claude", "private.person@example.com", True, False, "a private address"),
        ("Real Person", "noreply@anthropic.com", True, False, "a machine's user.name"),
        ("Real Person", "noreply@anthropic.com", True, True, "a machine's user.name in a merge without conflict"),
        ("Wishbringer71", "64041682+Wishbringer71@users.noreply.github.com", False, True, "the account in a merge"),
    ]
    for name, mail, refused, merge, what in hook_cases:
        if hook_refuses(name, mail, merge) != refused:
            print(f"SELF-TEST FAILED on the hook, {what}: expected {'refused' if refused else 'accepted'}")
            sys.exit(2)
    import pathlib
    chooser = pathlib.Path(__file__).resolve().parents[3] / ".githooks" / "python.sh"
    def chosen(path):
        env = dict(clean_environment(), PATH=path)
        out = subprocess.run(["/bin/sh", "-c", f'. "{chooser}"; printf %s "$PYTHON"'], env=env, capture_output=True, text=True)
        return out.stdout
    if chosen("/nonexistent") != "" or chosen(os.environ.get("PATH", "")) == "":
        print("SELF-TEST FAILED on .githooks/python.sh: it must find a working Python on the PATH and none without one")
        sys.exit(2)
    for name, mail, refused, what in [
        ("Claude", "noreply@anthropic.com", False, "the published identity"),
        ("Claude", "private.person@example.com", True, "a private address past pre-commit"),
        ("Real Person", "noreply@anthropic.com", True, "a machine's user.name past pre-commit"),
    ]:
        if push_refused(name, mail) != refused:
            print(f"SELF-TEST FAILED on pre-push, {what}: expected {'refused' if refused else 'accepted'}")
            sys.exit(2)
    if not push_refused("Claude", "noreply@anthropic.com", without_python=True):
        print("SELF-TEST FAILED on pre-push: a push nothing could check went through")
        sys.exit(2)
    for staged, secret, before, refused, what in [
        ("key = s3cr*t[1]\n", "s3cr*t[1]", "", True, "the secret in an added line"),
        ("key from the environment\n", "s3cr*t[1]", "", False, "a commit without it"),
        ("s3cr-t1\n", "s3cr*t[1]", "", False, "a text only its characters as a pattern would match"),
        ("removed\n", "s3cr*t[1]", "key = s3cr*t[1]\n", False, "a commit that removes it"),
        ("key = s3cr*t[1]\n", "", "", False, "no secret set"),
    ]:
        if secret_refused(staged, secret, before) != refused:
            print(f"SELF-TEST FAILED on the secret in pre-commit, {what}: expected {'refused' if refused else 'accepted'}")
            sys.exit(2)
    # An upstream release merged into the fork carries upstream's authors; the CI does not check them, nor may the hook.
    if push_refused("Upstream Author", "author@example.com", from_upstream=True):
        print("SELF-TEST FAILED on pre-push: a commit reachable from upstream/main was refused")
        sys.exit(2)
    print(
        "self-test ok: the published identities and GitHub's own merge committer are accepted;\n"
        "  a leaking author, a leaking committer, the address that actually leaked, one that\n"
        "  merely starts with an allowed address and a machine's user.name are each caught;\n"
        "  the hooks refuse the same for a commit and for a merge without conflict, and pre-push refuses\n"
        "  it in a real push of a commit that went past pre-commit, but not upstream's commits; the hook's\n"
        "  Python choice finds one\n"
        "  that starts and none without one, and a push without any is refused; a staged line with the FFLogs secret\n"
        "  is refused, its removal and any other text are not, and the hook never prints it"
    )


def main() -> int:
    if sys.argv[1:] == ["--pre-push"]:
        offenders = outgoing_offenders(sys.stdin.read())
        for offender in offenders:
            print(f"pre-push: refusing - {offender} is not a name or address this repository publishes under.",
                  file=sys.stderr)
        return 1 if offenders else 0
    self_test()
    if sys.argv[1:] == ["--self-test"]:
        return 0
    print()

    try:
        git("rev-parse", "--verify", "--quiet", "upstream/main^{commit}")
    except RuntimeError:
        print("FAILED: upstream/main is not available, so the fork's own commits cannot be")
        print("  separated from upstream's. Add the upstream remote and fetch it before running")
        print("  this. Passing here would mean reporting a clean tree without having looked.")
        return 1

    log = git(
        "log",
        f"--format=%h{SEPARATOR}%an{SEPARATOR}%ae{SEPARATOR}%cn{SEPARATOR}%ce{SEPARATOR}%s",
        "upstream/main..HEAD",
    )
    lines = [line for line in log.splitlines() if line.strip()]

    findings: list[tuple[str, str, str]] = []
    for line in lines:
        offenders = offending_addresses(line)
        if offenders:
            sha, subject = line.split(SEPARATOR)[0], line.split(SEPARATOR)[-1]
            for address in sorted(offenders):
                findings.append((sha, address, subject))

    if findings:
        print(f"{len(findings)} commit address(es) or name(s) that this repository does not publish under:")
        print()
        for sha, address, subject in findings:
            print(f"  {sha}  {address}")
            print(f"          {subject[:88]}")
        print()
        print("This repository is public. Such an address stays in every clone, and rewriting")
        print("history does not remove it from the commits GitHub keeps for a pull request.")
        print("Set core.hooksPath to .githooks so the next one is refused before it exists.")
        return 1

    print(f"{len(lines)} fork commit(s) checked against upstream/main.")
    print("Every author and committer address and name is one this repository publishes under.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
