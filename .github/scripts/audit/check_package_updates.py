#!/usr/bin/env python3
"""Whether every dependency the build names is at its newest stable release.

A release brings fixes or features, so the build uses it (concept 24, "Abhängigkeiten auf dem neuesten Stand", A1073).
This measures each dependency the repository pins against its source and names the ones that fell behind:

- every PackageReference and MSBuild SDK in a tracked .csproj, against nuget.org; a version given through a property of
  Directory.Build.props (RoslynVersion) is held at the newest stable release that every package reading it has, because
  the compiler package and the generator's Microsoft.CodeAnalysis must stay equal (CS9057);
- every `#:package` directive of a tracked C# file-based script (Localization/Export.cs), against nuget.org; one that
  reads a package held by a property must name the property's version, because the script compiles against the
  generator built with it (CS1705 otherwise, measured 16.12.2026);
- every packages.lock.json: each direct dependency resolved at the version its project asks for, so the locked restore
  of publish.yaml builds what the project names;
- the .NET SDK channel of cloud_build.sh and of the workflows' setup-dotnet, against the newest supported channel;
- every action a workflow uses, against the newest major tag of its repository.

A source that cannot be reached is named as not measured and does not fail the run: an outage of nuget.org or GitHub
says nothing about the repository. Everything else that is behind fails it.

A release that does not build, or asks for a Dalamud the player does not run yet, is no improvement for him: it stands in
package_exceptions.json with the refused version, the Dalamud distribution it failed on and the technical reason, and in
concept 24. It is named instead of failing the run - until another newest release or another distribution appears, because
either can change the outcome of the attempt. An entry nothing needs any more fails the run.

Usage: python3 .github/scripts/audit/check_package_updates.py [--self-test]
"""
import json
import re
import subprocess
import sys
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
TIMEOUT = 30
NUGET_INDEX = 'https://api.nuget.org/v3-flatcontainer/{}/index.json'
DOTNET_INDEX = 'https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json'
DALAMUD_VERSION = 'https://goatcorp.github.io/dalamud-distrib/version'
EXCEPTIONS = ROOT / '.github/scripts/audit/package_exceptions.json'
CONCEPT = ROOT / 'docs/rotation-flow/24-code-structure-and-cost.md'
SUPPORTED = ('active', 'maintenance')

PACKAGE = re.compile(r'<PackageReference\s+(?:Include|Update)="([^"]+)"\s+Version="([^"]+)"')
SDK = re.compile(r'Sdk="([^"/]+)/([^"]+)"')
PROPERTY = re.compile(r'<(\w+)>([^<]*)</\1>')
REFERENCE = re.compile(r'^\[?\$\((\w+)\)\]?$')
SDK_CHANNEL_SCRIPT = re.compile(r'^DOTNET_SDK_CHANNEL=(\d+)\.(\d+)\s*$', re.M)
SDK_CHANNEL_WORKFLOW = re.compile(r"dotnet-version:\s*'(\d+)\.(\d+)\.x'")
FILE_PACKAGE = re.compile(r'^#:package\s+([\w.]+)@(\S+)\s*$', re.M)
USES = re.compile(r'^\s*(?:-\s*)?uses:\s*([\w.-]+/[\w.-]+)@v(\d+)\s*$', re.M)
# An action bound to one commit, its version in the comment: a tag can be moved by whoever holds its repository.
PINNED = re.compile(r'^\s*(?:-\s*)?uses:\s*([\w.-]+/[\w.-]+)@([0-9a-f]{40})\s*#\s*(v\d+(?:\.\d+)+)\s*$', re.M)
ANY_USES = re.compile(r'^\s*(?:-\s*)?uses:\s*([\w.-]+/[\w.-]+)@', re.M)


def stable(versions):
    return [v for v in versions if '-' not in v]


def key(version):
    return tuple(int(part) for part in re.findall(r'\d+', version))


def fetch_json(url):
    try:
        with urllib.request.urlopen(url, timeout=TIMEOUT) as response:
            return json.load(response)
    except (OSError, ValueError):
        return None


def nuget_versions(name):
    """The published versions of a package, or None when nuget.org cannot be reached."""
    data = fetch_json(NUGET_INDEX.format(name.lower()))
    return None if data is None else data.get('versions', [])


def sdk_channels():
    """The supported .NET channels as (major, minor), or None when the release index cannot be reached."""
    data = fetch_json(DOTNET_INDEX)
    if data is None:
        return None
    return [tuple(int(p) for p in r['channel-version'].split('.')) for r in data.get('releases-index', [])
            if r.get('support-phase') in SUPPORTED]


def action_majors(repo):
    """The major version tags (vN) of an action's repository, or None when it cannot be reached."""
    try:
        result = subprocess.run(['git', 'ls-remote', '--tags', f'https://github.com/{repo}'], capture_output=True,
                                text=True, timeout=TIMEOUT)
    except (subprocess.TimeoutExpired, OSError):
        return None
    if result.returncode != 0:
        return None
    return [int(m) for m in re.findall(r'refs/tags/v(\d+)$', result.stdout, re.M)]


def tag_commits(listing):
    """Each full version tag (vX.Y.Z) in a git ls-remote listing with the commit it names; an annotated tag names it in the
    line ending in ^{}."""
    found = re.findall(r'^([0-9a-f]{40})\s+refs/tags/(v\d+(?:\.\d+)+)(\^\{\})?$', listing, re.M)
    commits = {tag: sha for sha, tag, peeled in found if not peeled}
    commits.update({tag: sha for sha, tag, peeled in found if peeled})
    return commits


def action_tags(repo):
    """The version tags of an action's repository with their commits, or None when it cannot be reached."""
    try:
        result = subprocess.run(['git', 'ls-remote', '--tags', f'https://github.com/{repo}'], capture_output=True,
                                text=True, timeout=TIMEOUT)
    except (subprocess.TimeoutExpired, OSError):
        return None
    return tag_commits(result.stdout) if result.returncode == 0 else None


def dalamud_version():
    """The version of the Dalamud distribution the build uses, or None when it cannot be reached."""
    data = fetch_json(DALAMUD_VERSION)
    return None if data is None else data.get('AssemblyVersion')


def apply_exceptions(behind, exceptions, dalamud, concept):
    """(still behind, held, faults): a finding is held only by an entry that names its dependency and exactly its newest
    version, was made on the current Dalamud distribution (an unreachable one does not end it), and is explained."""
    held, faults, used = [], [], set()
    left = []
    for finding in behind:
        what, _, newest = finding
        for index, entry in enumerate(exceptions):
            if what.split(' ')[0] != entry.get('dependency') or newest != entry.get('refused'):
                continue
            used.add(index)
            if dalamud is not None and dalamud != entry.get('dalamud'):
                faults.append(f'{what} {newest}: refused on Dalamud {entry.get("dalamud")}, now {dalamud} - try it again')
            elif not entry.get('reason', '').strip():
                faults.append(f'{what} {newest}: exception without a technical reason')
            elif f'{entry["dependency"]} {newest}' not in concept:
                faults.append(f'{what} {newest}: exception not explained in concept 24')
            else:
                held.append((finding, entry['reason']))
                break
        else:
            left.append(finding)
    faults += [f'exception for {e.get("dependency")} {e.get("refused")}: no longer the newest release behind - remove it'
               for i, e in enumerate(exceptions) if i not in used]
    return left, held, faults


def tracked(pattern):
    out = subprocess.run(['git', 'ls-files', pattern], cwd=ROOT, capture_output=True, text=True, check=True).stdout
    return [ROOT / line for line in out.splitlines() if line]


def references(projects, properties):
    """(package, requested version text, property or None, file) for every package and SDK a project names."""
    found = []
    for path, text in projects:
        for pattern in (PACKAGE, SDK):
            for name, version in pattern.findall(text):
                prop = REFERENCE.match(version)
                if prop:
                    found.append((name, properties.get(prop.group(1), ''), prop.group(1), path))
                else:
                    found.append((name, version.strip('[]'), None, path))
    return found


def script_findings(scripts, refs, versions_of):
    """A file-based script's #:package behind: at the version of the property that holds the same package, else at the
    newest stable release."""
    held = {name: current for name, current, prop, _ in refs if prop}
    behind, unmeasured = [], []
    for path, text in scripts:
        for name, version in FILE_PACKAGE.findall(text):
            if name in held:
                if version != held[name]:
                    behind.append((f'{name} ({path.name})', version, held[name]))
                continue
            versions = versions_of(name)
            if versions is None:
                unmeasured.append(name)
                continue
            newest = max(stable(versions), key=key, default=None)
            if newest and key(newest) > key(version):
                behind.append((f'{name} ({path.name})', version, newest))
    return behind, unmeasured


def package_findings(refs, versions_of):
    """(behind, unmeasured): behind as (what, current, newest)."""
    behind, unmeasured, by_property, cache = [], [], {}, {}
    for name, current, prop, path in refs:
        if name not in cache:
            cache[name] = versions_of(name)
        if cache[name] is None:
            unmeasured.append(name)
            continue
        if prop:
            by_property.setdefault(prop, (current, []))[1].append(name)
            continue
        newest = max(stable(cache[name]), key=key, default=None)
        if newest and key(newest) > key(current):
            behind.append((f'{name} ({path.name})', current, newest))
    for prop, (current, names) in by_property.items():
        common = set.intersection(*(set(stable(cache[n])) for n in names))
        newest = max(common, key=key, default=None)
        if newest and key(newest) > key(current):
            behind.append((f'{prop} ({", ".join(sorted(set(names)))})', current, newest))
    return behind, unmeasured


def lock_findings(locks, requested):
    """Direct dependencies a lock file resolves at another version than its project asks for."""
    wrong = []
    for path, data in locks:
        for framework, packages in data.get('dependencies', {}).items():
            for name, entry in packages.items():
                if entry.get('type') == 'Direct' and name in requested and entry.get('resolved') != requested[name]:
                    wrong.append((f'{name} in {path.parent.name}/{path.name} ({framework})', entry.get('resolved'),
                                  requested[name]))
    return wrong


def sdk_findings(texts, channels):
    if channels is None:
        return [], ['.NET release index']
    newest = max(channels)
    behind = []
    for path, text in texts:
        for match in list(SDK_CHANNEL_SCRIPT.finditer(text)) + list(SDK_CHANNEL_WORKFLOW.finditer(text)):
            current = (int(match.group(1)), int(match.group(2)))
            if current < newest:
                behind.append((f'.NET SDK channel ({path.name})', '%d.%d' % current, '%d.%d' % newest))
    return behind, []


def pinned_findings(path, text, tags_of):
    """An action bound to a commit: behind the newest version, or bound to another commit than its comment says. A form
    neither pattern reads is named, or it would leave the measurement unnoticed."""
    behind, unmeasured = [], []
    for repo, sha, version in PINNED.findall(text):
        tags = tags_of(repo)
        if not tags:
            unmeasured.append(repo)
            continue
        newest = max(tags, key=key)
        if key(newest) > key(version):
            behind.append((f'{repo} ({path.name})', version, f'{newest} = {tags[newest]}'))
        elif tags.get(version) != sha:
            behind.append((f'{repo} ({path.name})', sha, f'{version} = {tags.get(version)}'))
    read = [m[0] for m in USES.findall(text)] + [m[0] for m in PINNED.findall(text)]
    for repo in ANY_USES.findall(text):
        if repo in read:
            read.remove(repo)
        else:
            behind.append((f'{repo} ({path.name})', 'a form this check does not read', '@vN or @<commit> # vX.Y.Z'))
    return behind, unmeasured


def action_findings(workflows, majors_of, tags_of):
    behind, unmeasured, cache = [], [], {}
    for path, text in workflows:
        more, missing = pinned_findings(path, text, tags_of)
        behind += more
        unmeasured += missing
        for repo, major in USES.findall(text):
            if repo not in cache:
                cache[repo] = majors_of(repo)
            if not cache[repo]:
                unmeasured.append(repo)
                continue
            if max(cache[repo]) > int(major):
                behind.append((f'{repo} ({path.name})', f'v{major}', f'v{max(cache[repo])}'))
    return behind, unmeasured


def run(projects, props_text, locks, sdk_texts, workflows, versions_of, channels_of, majors_of, scripts=(),
        tags_of=lambda repo: None):
    properties = dict(PROPERTY.findall(props_text))
    refs = references(projects, properties)
    behind, unmeasured = package_findings(refs, versions_of)
    more, missing = script_findings(scripts, refs, versions_of)
    behind += more
    unmeasured += missing
    behind += lock_findings(locks, {name: current for name, current, _, _ in refs})
    more, missing = sdk_findings(sdk_texts, channels_of())
    behind += more
    unmeasured += missing
    more, missing = action_findings(workflows, majors_of, tags_of)
    behind += more
    unmeasured += missing
    return behind, sorted(set(unmeasured))


def main():
    projects = [(p, p.read_text(encoding='utf-8')) for p in tracked('*.csproj')]
    props = (ROOT / 'Directory.Build.props').read_text(encoding='utf-8')
    locks = [(p, json.loads(p.read_text(encoding='utf-8'))) for p in tracked('*packages.lock.json')]
    workflows = [(p, p.read_text(encoding='utf-8')) for p in tracked('.github/workflows/*.yaml')]
    script = ROOT / '.github/scripts/cloud_build.sh'
    sdk_texts = [(script, script.read_text(encoding='utf-8'))] + workflows
    scripts = [(p, p.read_text(encoding='utf-8')) for p in tracked('*.cs')]
    scripts = [(p, t) for p, t in scripts if t.startswith('#:') or '\n#:package' in t]
    behind, unmeasured = run(projects, props, locks, sdk_texts, workflows, nuget_versions, sdk_channels, action_majors,
                             scripts, action_tags)
    exceptions = json.loads(EXCEPTIONS.read_text(encoding='utf-8'))
    behind, held, faults = apply_exceptions(behind, exceptions, dalamud_version() if exceptions else None,
                                            CONCEPT.read_text(encoding='utf-8'))
    for (what, current, newest), reason in held:
        print(f'held back: {what}: {current}, newest {newest} - {reason}')
    for fault in faults:
        print(f'exception: {fault}')
    for what, current, newest in behind:
        print(f'behind: {what}: {current}, newest {newest}')
    for what in unmeasured:
        print(f'not measured (source unreachable): {what}')
    print(f'{len(behind)} dependency finding(s), {len(unmeasured)} source(s) not measured.')
    return 1 if behind or faults else 0


def self_test():
    root = Path('/repo')
    index = {
        'Pkg.Current': ['1.0.0', '1.1.0'],
        'Pkg.Old': ['1.0.0', '2.0.0', '3.0.0-beta1'],
        'Pkg.Pre': ['1.0.0', '1.1.0-rc1'],
        'Roslyn.Compiler': ['5.12.0', '5.13.0', '5.14.0'],
        'Roslyn.Api': ['5.12.0', '5.13.0'],
        'Sdk.Thing': ['15.0.0'],
    }
    projects = [(root / 'A.csproj', '<Project Sdk="Sdk.Thing/15.0.0">'
                 '<PackageReference Include="Pkg.Current" Version="1.1.0" />'
                 '<PackageReference Include="Pkg.Old" Version="[1.0.0]" />'
                 '<PackageReference Include="Pkg.Pre" Version="1.0.0" />'
                 '<PackageReference Include="Roslyn.Compiler" Version="[$(RoslynVersion)]" />'
                 '<PackageReference Include="Pkg.Gone" Version="1.0.0" /></Project>'),
                (root / 'B.csproj', '<PackageReference Include="Roslyn.Api" Version="[$(RoslynVersion)]" />')]
    props = '<Project><PropertyGroup><RoslynVersion>5.12.0</RoslynVersion></PropertyGroup></Project>'
    locks = [(root / 'A' / 'packages.lock.json', {'dependencies': {'net10.0': {
        'Pkg.Current': {'type': 'Direct', 'resolved': '1.1.0'},
        'Pkg.Old': {'type': 'Direct', 'resolved': '0.9.0'},
        'Transitive': {'type': 'Transitive', 'resolved': '9.9.9'}}}})]
    workflow = (root / 'w.yaml', "      - uses: actions/checkout@v6\n        uses: actions/setup-dotnet@v6\n"
                "        with:\n          dotnet-version: '10.0.x'\n      - uses: gone/action@v1\n")
    script = (root / 'cloud_build.sh', 'DOTNET_SDK_CHANNEL=11.0\n')
    majors = {'actions/checkout': [4, 5, 6, 7], 'actions/setup-dotnet': [5, 6], 'gone/action': None}
    export = (root / 'Export.cs', '#:project ../Gen/Gen.csproj\n#:package Roslyn.Api@5.0.0\n'
              '#:package Pkg.Current@1.1.0\n#:package Pkg.Old@1.0.0\n')
    held = (root / 'Same.cs', '#:package Roslyn.Api@5.12.0\n')
    behind, unmeasured = run(projects, props, locks, [script, workflow], [workflow], index.get,
                             lambda: [(11, 0), (10, 0)], majors.get, [export, held])
    found = sorted((w, c, n) for w, c, n in behind)
    expected = sorted([
        ('Pkg.Old (A.csproj)', '1.0.0', '2.0.0'),                     # behind; the pre-release 3.0.0 does not count
        ('RoslynVersion (Roslyn.Api, Roslyn.Compiler)', '5.12.0', '5.13.0'),  # newest both have, not 5.14.0
        ('Pkg.Old in A/packages.lock.json (net10.0)', '0.9.0', '1.0.0'),  # lock resolves another version
        ('.NET SDK channel (w.yaml)', '10.0', '11.0'),
        ('actions/checkout (w.yaml)', 'v6', 'v7'),
        ('Roslyn.Api (Export.cs)', '5.0.0', '5.12.0'),  # a script's package held by a property: the property's version
        ('Pkg.Old (Export.cs)', '1.0.0', '2.0.0'),      # any other script package: the newest stable release
    ])
    assert found == expected, found
    assert unmeasured == ['Pkg.Gone', 'gone/action'], unmeasured
    behind, unmeasured = run(projects, props, locks, [script], [], index.get, lambda: None, majors.get)
    assert '.NET release index' in unmeasured, unmeasured
    assert not [b for b in behind if b[0].startswith('.NET')], behind
    # An action bound to a commit is measured like one bound to a tag, and its commit against the tag its comment names.
    tags = tag_commits(f'{"a" * 40}\trefs/tags/v3.1.0\n{"b" * 40}\trefs/tags/v3.1.1\n{"c" * 40}\trefs/tags/v3.1.1^{{}}\n'
                       f'{"d" * 40}\trefs/tags/v3\n')
    assert tags == {'v3.1.0': 'a' * 40, 'v3.1.1': 'c' * 40}, tags
    for line, expected in ((f'x/y@{"c" * 40} # v3.1.1', None), (f'x/y@{"a" * 40} # v3.1.0', 'v3.1.0'),
                           (f'x/y@{"b" * 40} # v3.1.1', 'b' * 40), (f'x/y@{"c" * 40}', 'a form'), ('x/y@main', 'a form'),
                           ('x/y@v3', None)):
        got, missing = pinned_findings(root / 'w.yaml', f'        uses: {line}\n', lambda repo: tags)
        assert not missing and (not got if expected is None else len(got) == 1 and got[0][1].startswith(expected)), (line, got)
    assert pinned_findings(root / 'w.yaml', f'        uses: x/y@{"c" * 40} # v3.1.1\n', lambda repo: None) == ([], ['x/y'])
    # A refused release is held only while the refusal can still be true.
    old = [('Sdk.Thing (A.csproj)', '15.0.0', '16.0.0'), ('Pkg.Old (A.csproj)', '1.0.0', '2.0.0')]
    entry = {'dependency': 'Sdk.Thing', 'refused': '16.0.0', 'dalamud': '15.0.4.3', 'reason': 'needs Dalamud 16'}
    text = 'Sdk.Thing 16.0.0 needs a Dalamud nobody runs yet.'
    left, held, faults = apply_exceptions(old, [entry], '15.0.4.3', text)
    assert left == old[1:] and [h[0] for h in held] == old[:1] and not faults, (left, held, faults)
    assert apply_exceptions(old, [entry], None, text)[1:] == (held, []), 'an unreachable distribution ended it'
    for changed, dalamud, concept in ((entry, '16.0.0.0', text),                             # new distribution
                                      (dict(entry, reason=' '), '15.0.4.3', text),           # no reason
                                      (entry, '15.0.4.3', 'nothing'),                        # not in the concept
                                      (dict(entry, refused='15.9.0'), '15.0.4.3', text)):    # another newest release
        left, held, faults = apply_exceptions(old, [changed], dalamud, concept)
        assert left == old and not held and len(faults) == 1, (changed, dalamud, left, held, faults)
    assert len(apply_exceptions([], [entry], '15.0.4.3', text)[2]) == 1, 'an entry nothing needs was not named'
    print('self-test ok: an older package, SDK, property, lock entry and action are named; the current ones, a newer '
          'pre-release, a property newer in only one of its packages, transitive lock entries and unreachable sources '
          'are not counted as behind; a script package is held at its property or at the newest release; an action bound to a commit is held to the newest version and '
          'that version\'s commit, and a form not read is named; a refused release is held only with '
          'reason and concept, on its Dalamud and as the newest')


if __name__ == '__main__':
    if '--self-test' in sys.argv:
        self_test()
    else:
        sys.exit(main())
