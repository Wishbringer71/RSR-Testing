#!/usr/bin/env python3
"""The hook input of the scripts in .claude/settings.json, read without waiting for ever.

Claude Code hands a hook its JSON on stdin and closes it. Run by hand or by the CI, stdin may be a pipe that never
sends and never closes; a plain read waits for ever there (found 27.10.2026: run_ci_checks.py hung on
session_brief.py, and KSP-MyContracts found stop_check.py and rule_inject.py built the same way). So the input is read
only when data is there within FIRST seconds; nothing or nothing but blanks reads as no hook call. Half a second was too
short: an input 1.5 s late read as no call, and concept_first.py let a code edit through (concept 24,
"Ein Prüfmittel, das nicht gemessen hat, sagt es").

The wait is a reading thread with a time limit, not select(): on Windows select() takes sockets only, and every hook
there read no input and let each call through (issue #26, 16.11.2026; select documentation of Python).

  hook_io.py --self-test  the three cases against a child process: open silent pipe, closed empty input, JSON
"""

import json
import os
import subprocess
import sys
import threading
import time
from pathlib import Path


# The two limits together stay below the shortest timeout of a hook in .claude/settings.json, so a slow input ends here and
# not in Claude Code's cancellation; the self-test holds them to it.
FIRST, WHOLE = 5.0, 3.0


def read_hook_input(wait=FIRST, whole=WHOLE):
    """The hook's JSON as a dict, or None when no hook call is there (a terminal, a silent pipe, empty input). The first
    data must come within wait seconds, the end of the input within whole seconds after it."""
    if sys.stdin is None or sys.stdin.isatty():
        return None
    try:
        fd = sys.stdin.fileno()
    except (OSError, ValueError):
        return None
    chunks = []
    first, done = threading.Event(), threading.Event()

    def read():
        try:
            while True:
                chunk = os.read(fd, 65536)
                first.set()
                if not chunk:
                    break
                chunks.append(chunk)
        except OSError:
            pass
        finally:
            first.set()
            done.set()

    threading.Thread(target=read, daemon=True).start()
    if not first.wait(wait) or not done.wait(whole):
        return None
    text = b"".join(chunks).decode("utf-8", errors="replace")
    if not text.strip():
        return None
    return json.loads(text)


def self_test():
    probe = ("import sys; sys.path.insert(0, %r); import hook_io; d = hook_io.read_hook_input(); "
             "print('none' if d is None else d.get('k'))" % str(__import__("pathlib").Path(__file__).resolve().parent))
    failed = []
    silent = subprocess.Popen([sys.executable, "-c", probe], stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True)
    start = time.monotonic()
    try:  # stdin stays open and silent while the child runs, as a pipe that never sends
        silent.wait(timeout=20)
        out = silent.stdout.read().strip()
    except subprocess.TimeoutExpired:
        silent.kill()
        out = "hung"
    finally:
        silent.stdin.close()
    if out != "none" or time.monotonic() - start > FIRST + WHOLE:
        failed.append(f"an open silent pipe reads as no hook call without waiting: got {out!r}")
    empty = subprocess.run([sys.executable, "-c", probe], stdin=subprocess.DEVNULL, capture_output=True, text=True,
                           timeout=10).stdout.strip()
    if empty != "none":
        failed.append(f"closed empty input reads as no hook call: got {empty!r}")
    given = subprocess.run([sys.executable, "-c", probe], input='{"k": "v"}', capture_output=True, text=True,
                           timeout=10).stdout.strip()
    if given != "v":
        failed.append(f"the hook's JSON is read: got {given!r}")
    late = subprocess.Popen([sys.executable, "-c", probe], stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True)
    time.sleep(1.5)
    got = late.communicate('{"k": "v"}', timeout=20)[0].strip()
    if got != "v":
        failed.append(f"an input 1.5 s late is read: got {got!r}")
    settings = Path(__file__).resolve().parents[3] / ".claude" / "settings.json"
    limits = [h["timeout"] for groups in json.loads(settings.read_text(encoding="utf-8"))["hooks"].values()
              for group in groups for h in group["hooks"]]
    if FIRST + WHOLE >= min(limits):
        failed.append(f"waiting {FIRST + WHOLE} s does not end within a hook's {min(limits)} s")
    if failed:
        print("self-test FAILED: " + "; ".join(failed))
        return 1
    print("self-test ok: open silent pipe and empty input read as no hook call; JSON is read, 1.5 s late too; the wait ends "
          "before a hook's timeout")
    return 0


if __name__ == "__main__":
    sys.exit(self_test() if "--self-test" in sys.argv else 0)
