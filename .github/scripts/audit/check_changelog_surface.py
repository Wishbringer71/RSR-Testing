#!/usr/bin/env python3
"""Every fork change to the public surface since the last fork release is named in CHANGELOG.md (concept 20, D10).

The surface: a declaration line under RotationSolver/ with `public` or `protected` (not `private protected`) inside types
that are all public and not sealed (a sealed type, every rotation of a job among them, is derived from by no one); an
`override` counts, because a derived rotation inherits it; not the further part of a partial type, whose members count
on their own. Measured on the diff of such
lines between the last fork release tag (`git describe --match '*+wsh*'`) and HEAD. A line counts as the fork's when
upstream does not carry the same change: an added line neither upstream/main nor the upstream state HEAD merged has, a
removed line the merged upstream state still has, or one the upstream state of the last release never had - the fork's own
member. A line that only moved between files cancels out. Each counted declaration must have its name
in CHANGELOG.md above the section of that release - the Unreleased section, or the section of the release being prepared.

Not seen: a change inside a declaration that runs over several lines whose first line stays; behaviour inherited without a
changed declaration; whether the entry is right.

  check_changelog_surface.py              check HEAD
  check_changelog_surface.py --self-test  both sides of each rule on constructed files
"""

import collections
import re
import subprocess
import sys

TYPE_KEYWORDS = ("class", "struct", "interface", "enum", "record")
MODIFIERS = {"public", "protected", "internal", "private", "static", "sealed", "abstract", "virtual", "override",
             "readonly", "partial", "new", "unsafe", "extern", "async", "const", "required", "volatile", "event",
             "implicit", "explicit", "file"}
DECLARATION = re.compile(r"^\s*(?:\[[^\]]*\]\s*)*((?:[a-z]+\s+)+)")
NAME_OF_TYPE = re.compile(r"\b(?:record\s+(?:class|struct)|class|struct|interface|enum|record)\s+([A-Za-z_]\w*)")


def git(*args):
    return subprocess.run(["git", *args], capture_output=True, text=True, encoding="utf-8", errors="replace")


def modifiers(line):
    """The leading keywords of a declaration, or None when the line declares nothing."""
    m = DECLARATION.match(line)
    if not m:
        return None
    words = m.group(1).split()
    mods = []
    for w in words:
        if w in MODIFIERS:
            mods.append(w)
        else:
            break
    return mods or None


def is_surface_line(line):
    """A public or protected declaration, not private protected, and not a further part of a partial type."""
    mods = modifiers(line)
    if not mods or "private" in mods:
        return False
    if NAME_OF_TYPE.search(line) and ("partial" in mods or "sealed" in mods):
        return False
    return "public" in mods or "protected" in mods


def declared_name(line):
    m = NAME_OF_TYPE.search(line)
    if m:
        return m.group(1)
    head = line.split("//")[0]
    # The earliest stop ends the declared part: a body after "=>" names other members.
    cuts = [i for i in (head.find(stop) for stop in ("(", "=>", " = ", "{", ";")) if i > 0]
    if cuts:
        head = head[:min(cuts)]
    words = re.findall(r"[A-Za-z_]\w*", head.split("<")[0] if head.rstrip().endswith(">") else head)
    return words[-1] if words else ""


def indent(line):
    return len(line) - len(line.lstrip("\t "))


def enclosing_public(lines, index):
    """Whether every type around lines[index] is public (or protected, as a nested type a derived class sees), and
    whether the innermost one is sealed - no rotation derives from it, so an override there changes nothing inherited."""
    level = indent(lines[index])
    sealed = None
    for j in range(index - 1, -1, -1):
        text = lines[j]
        if not text.strip() or indent(text) >= level:
            continue
        mods = modifiers(text)
        if mods is not None and NAME_OF_TYPE.search(text):
            if "private" in mods or not ("public" in mods or "protected" in mods):
                return False, False
            if sealed is None:
                sealed = "sealed" in mods or "static" in mods
            level = indent(text)
            if level == 0:
                return True, bool(sealed)
        elif text.lstrip().startswith("namespace"):
            return True, bool(sealed)
    return True, bool(sealed)


def counts(lines, i):
    """A surface line inside public types that a rotation can derive from; a sealed type's members reach no one."""
    if not is_surface_line(lines[i]):
        return False
    public, sealed = enclosing_public(lines, i)
    return public and not sealed


def signature(line):
    """A method's line without its body: a body on the same line is no more surface than one on the lines below."""
    depth = 0
    for i, c in enumerate(line):
        depth += (c == "(") - (c == ")")
        if c == ")" and depth == 0:
            rest = line[i + 1:]
            body = re.search(r"=>|\{", rest)
            return line[:i + 1] + (rest[:body.start()] if body else rest).rstrip(" ;")
        if depth == 0 and line.startswith(("=", "{"), i):
            return line
    return line


def as_declared(line):
    """The line without a method's body and without `partial` on a type: splitting a type into files changes nothing a
    rotation can derive from."""
    s = signature(line.strip()) if modifiers(line) else line.strip()
    return s.replace("partial ", "", 1) if NAME_OF_TYPE.search(s) and "partial" in (modifiers(s) or []) else s


def surface_changes(old_text, new_text, upstream_text, merged_text=None, old_upstream_text=None):
    """(sign, stripped line, name) for each surface line the fork added (+) or removed (-) in one file.

    upstream_text is upstream/main; merged_text the upstream state the new side merged (their merge base). An added line
    either carries is upstream's - upstream may have changed it again since the merge; a removed line is the fork's while
    the merged upstream state still has it. old_upstream_text is the upstream state the old side merged: a removed line it
    does not have was the fork's own, so its removal is the fork's too."""
    old, new = old_text.splitlines(), new_text.splitlines()
    merged = collections.Counter(as_declared(l) for l in (upstream_text if merged_text is None else merged_text).splitlines())
    up = collections.Counter(as_declared(l) for l in upstream_text.splitlines()) | merged
    old_up = None if old_upstream_text is None else collections.Counter(as_declared(l) for l in old_upstream_text.splitlines())
    old_count = collections.Counter(as_declared(l) for l in old)
    new_count = collections.Counter(as_declared(l) for l in new)
    out = []
    for i, line in enumerate(new):
        s = as_declared(line)
        if new_count[s] > old_count[s] and counts(new, i) and up[s] < new_count[s]:
            out.append(("+", s, declared_name(s)))
            new_count[s] -= 1
    new_count = collections.Counter(as_declared(l) for l in new)
    for i, line in enumerate(old):
        s = as_declared(line)
        forks = merged[s] >= old_count[s] or (old_up is not None and old_up[s] < old_count[s])
        if old_count[s] > new_count[s] and counts(old, i) and forks:
            out.append(("-", s, declared_name(s)))
            old_count[s] -= 1
    return out


def net(changes):
    """Drops a line added in one file and removed in another: it moved."""
    added = collections.Counter(c[1] for c in changes if c[0] == "+")
    removed = collections.Counter(c[1] for c in changes if c[0] == "-")
    moved = added & removed
    out = []
    for c in changes:
        if moved[c[1]] > 0 and c[0] == "+":
            continue
        out.append(c)
    left = collections.Counter(moved)
    final = []
    for c in out:
        if c[0] == "-" and left[c[1]] > 0:
            left[c[1]] -= 1
            continue
        final.append(c)
    return final


def unreleased_text(changelog, tag):
    """The part of CHANGELOG.md above the section of the given release."""
    m = re.search(r"^## " + re.escape(tag) + r"\s*$", changelog, re.M)
    head = changelog[:m.start()] if m else changelog
    first = re.search(r"^## ", head, re.M)
    return head[first.start():] if first else ""


def missing(changes, changelog, tag):
    text = unreleased_text(changelog, tag)
    return [c for c in changes if not c[2] or not re.search(r"\b" + re.escape(c[2]) + r"\b", text)]


def show(rev, path):
    out = git("show", f"{rev}:{path}")
    return out.stdout if out.returncode == 0 else ""


def run():
    tag = git("describe", "--tags", "--match", "*+wsh*", "--abbrev=0", "HEAD").stdout.strip()
    if not tag:
        print("no fork release tag (*+wsh*) reachable from HEAD - fetch the tags", file=sys.stderr)
        return 2
    if git("rev-parse", "--verify", "--quiet", "upstream/main").returncode != 0:
        print("upstream/main is missing - without it fork and upstream changes cannot be told apart", file=sys.stderr)
        return 2
    base = git("merge-base", "HEAD", "upstream/main").stdout.strip() or "upstream/main"
    old_base = git("merge-base", tag, "upstream/main").stdout.strip() or tag
    files = git("diff", "--name-only", "--no-renames", tag, "HEAD", "--", "RotationSolver/").stdout.split()
    changes = []
    for path in files:
        if not path.endswith(".cs"):
            continue
        for c in surface_changes(show(tag, path), show("HEAD", path), show("upstream/main", path), show(base, path),
                                 show(old_base, path)):
            changes.append((*c, path))
    changes = [c for c in net([c[:3] for c in changes])]
    changelog = show("HEAD", "CHANGELOG.md")
    gaps = missing(changes, changelog, tag)
    if gaps:
        print(f"fork changes to the public surface since {tag} without a CHANGELOG.md entry above '## {tag}':")
        for sign, line, name in gaps:
            print(f"  {sign} {name or '?'}: {line[:110]}")
        print("Name each in CHANGELOG.md (Unreleased, or the section of the release being prepared).")
        return 1
    print(f"{len(changes)} fork change(s) to the public surface since {tag}; each is named in CHANGELOG.md.")
    return 0


def self_test():
    old = ("namespace R;\n\npublic partial class CustomRotation\n{\n\tpublic static bool Old => true;\n"
           "\tinternal static bool Hidden => true;\n}\n\ninternal class Inner\n{\n\tpublic static int X;\n}\n")
    new = ("namespace R;\n\npublic partial class CustomRotation\n{\n\t[Description(\"W\")]\n"
           "\tpublic static bool DamageWindowOpen => true;\n\tinternal static bool Hidden => true;\n"
           "\tprivate protected virtual void Step() { }\n\tpublic override string ToString() => \"\";\n"
           "\tpublic static bool FromUpstream => true;\n}\n\ninternal class Inner\n{\n\tpublic static int X;\n"
           "\tpublic static int Y;\n}\n\npublic partial class PaladinRotation\n{\n"
           "\tprotected override bool ProvokeGCD(out IAction? act) => false;\n}\n\npublic sealed class PLD_Reborn\n{\n"
           "\tprotected override bool GeneralGCD(out IAction? act) => false;\n}\n"
           "\npublic readonly record struct SellAdvice(string Name);\n")
    upstream = old.replace("\tpublic static bool Old => true;\n", "\tpublic static bool Old => true;\n"
                           "\tpublic static bool FromUpstream => true;\n")
    got = {(c[0], c[2]) for c in surface_changes(old, new, upstream)}
    want = {("+", "DamageWindowOpen"), ("-", "Old"), ("+", "ProvokeGCD"), ("+", "SellAdvice"), ("+", "ToString")}
    errors = []
    if got != want:
        errors.append(f"surface changes {sorted(got)}, expected {sorted(want)}")
    # Removed upstream as well: upstream's change, not the fork's.
    up_removed = upstream.replace("\tpublic static bool Old => true;\n", "")
    if ("-", "Old") in {(c[0], c[2]) for c in surface_changes(old, new, up_removed)}:
        errors.append("a removal upstream made too was counted as the fork's")
    # Upstream changed a line again after the merge: the merged state still shows it as upstream's.
    merged_has = upstream.replace("\tpublic static bool FromUpstream => true;\n", "\tpublic static bool FromUpstream => true;\n"
                                  "\tpublic static bool Locked => true;\n")
    newer = new.replace("\tpublic static bool FromUpstream => true;\n", "\tpublic static bool FromUpstream => true;\n"
                        "\tpublic static bool Locked => true;\n")
    if ("+", "Locked") in {(c[0], c[2]) for c in surface_changes(old, newer, upstream, merged_has)}:
        errors.append("a line from the merged upstream state was counted as the fork's")
    if ("+", "Locked") not in {(c[0], c[2]) for c in surface_changes(old, newer, upstream, upstream)}:
        errors.append("a fork line in neither upstream state was not counted")
    # The fork's own member, never upstream's: its removal counts, and a move into another file cancels out.
    own = "namespace R;\n\npublic class C\n{\n\tprotected bool Own => true;\n}\n"
    bare = own.replace("\tprotected bool Own => true;\n", "")
    gone_own = surface_changes(own, bare, bare, bare, bare)
    if ("-", "Own") not in {(c[0], c[2]) for c in gone_own}:
        errors.append("the removal of a member only the fork had was not counted")
    if any(c[2] == "Own" for c in net(gone_own + surface_changes("", own, "", "", ""))):
        errors.append("a member only the fork had, moved to another file, was counted")
    if surface_changes(own, bare, bare, bare, own):
        errors.append("a member the old upstream state had and the merged one dropped was counted as the fork's removal")
    # A type split into files stays the same type; a type that is gone, or turned internal, is a removal.
    whole = "namespace R;\n\npublic static class Queue\n{\n\tpublic static void Enable() { }\n}\n"
    split = whole.replace("static class", "static partial class")
    if surface_changes(whole, split, whole) or surface_changes(split, whole, split):
        errors.append("a type split into files was counted as a change")
    for gone in ("namespace R;\n", split.replace("public static partial class", "internal static partial class")):
        if ("-", "Queue") not in {(c[0], c[2]) for c in surface_changes(whole, gone, whole)}:
            errors.append("a removed public type was not counted")
    # A member moved to another file cancels out.
    moved = net([("-", "public static bool M => true;", "M"), ("+", "public static bool M => true;", "M")])
    if moved:
        errors.append(f"a moved member was counted: {moved}")
    # Changelog: named above the release section passes, below it or missing fails.
    changes = [("+", "public static bool DamageWindowOpen => true;", "DamageWindowOpen")]
    good = "# Changelog\n\n## Unreleased\n\n### Added: `DamageWindowOpen`\n\n## 1.0+wsh1\n\nold\n"
    below = "# Changelog\n\n## Unreleased\n\n## 1.0+wsh1\n\n`DamageWindowOpen`\n"
    prepared = "# Changelog\n\n## 1.1+wsh1\n\n`DamageWindowOpen`\n\n## 1.0+wsh1\n"
    if missing(changes, good, "1.0+wsh1"):
        errors.append("an entry in Unreleased was not found")
    if not missing(changes, below, "1.0+wsh1"):
        errors.append("an entry under the released section was accepted")
    if missing(changes, prepared, "1.0+wsh1"):
        errors.append("an entry in the section of the release being prepared was not found")
    if not missing(changes, "# Changelog\n\n## 1.0+wsh1\n", "1.0+wsh1"):
        errors.append("a missing entry was accepted")
    names = [("public static bool DamageWindowOpen => true;", "DamageWindowOpen"),
             ("protected static bool MeleeWorthWaitingFor(IBaseAction a, IBaseAction b)", "MeleeWorthWaitingFor"),
             ("public sealed class GroupBurst : Base", "GroupBurst"),
             ("public float RecastTimeRemain { get; }", "RecastTimeRemain"),
             ("public static bool Open => StatusHelper.Has(true, StatusID.Medicated)", "Open"),
             ("public static T Pick<T>(T a) where T : class", "Pick")]
    for line, expected in names:
        if declared_name(line) != expected:
            errors.append(f"name {declared_name(line)!r} from {line!r}, expected {expected!r}")
    # A method whose body moves onto its line keeps its signature; one whose parameters or default change does not, nor
    # does a property or a field with another value behind it.
    block = "public class C\n{\n\tpublic static bool M(int a, float b = 1f)\n\t{\n\t\treturn true;\n\t}\n\tpublic static bool P => F(1);\n}\n"
    for body in ("M(int a, float b = 1f) => N(a, b);", "M(int a, float b = 1f) { return N(a); }"):
        if surface_changes(block, block.replace("M(int a, float b = 1f)", body), ""):
            errors.append(f"the same signature with its body on the line was counted as a change: {body}")
    for old_part, new_part in (("float b = 1f)", "float b = 2f) => true;"), ("int a,", "long a,"), ("F(1)", "F(2)"),
                               ("static bool M", "static int M")):
        if ("+" not in {c[0] for c in surface_changes(block, block.replace(old_part, new_part), "")}):
            errors.append(f"a changed declaration was missed: {old_part} to {new_part}")
    if errors:
        print("self-test FAILED:\n  " + "\n  ".join(errors))
        return 1
    print("self-test ok: a fork addition and removal on a public type are found; internal types, private protected, "
          "sealed types and their members, further parts of a partial type, upstream's own changes, moved members "
          "and a method body moved onto its line are left out; an entry counts only above the released "
          "section")
    return 0


if __name__ == "__main__":
    sys.exit(self_test() if "--self-test" in sys.argv else run())
