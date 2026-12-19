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
SUPPORTED = ('active', 'maintenance')

PACKAGE = re.compile(r'<PackageReference\s+(?:Include|Update)="([^"]+)"\s+Version="([^"]+)"')
SDK = re.compile(r'Sdk="([^"/]+)/([^"]+)"')
PROPERTY = re.compile(r'<(\w+)>([^<]*)</\1>')
REFERENCE = re.compile(r'^\[?\$\((\w+)\)\]?$')
SDK_CHANNEL_SCRIPT = re.compile(r'^DOTNET_SDK_CHANNEL=(\d+)\.(\d+)\s*$', re.M)
SDK_CHANNEL_WORKFLOW = re.compile(r"dotnet-version:\s*'(\d+)\.(\d+)\.x'")
FILE_PACKAGE = re.compile(r'^#:package\s+([\w.]+)@(\S+)\s*$', re.M)
USES = re.compile(r'^\s*(?:-\s*)?uses:\s*([\w.-]+/[\w.-]+)@v(\d+)\s*$', re.M)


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


def action_findings(workflows, majors_of):
    behind, unmeasured, cache = [], [], {}
    for path, text in workflows:
        for repo, major in USES.findall(text):
            if repo not in cache:
                cache[repo] = majors_of(repo)
            if not cache[repo]:
                unmeasured.append(repo)
                continue
            if max(cache[repo]) > int(major):
                behind.append((f'{repo} ({path.name})', f'v{major}', f'v{max(cache[repo])}'))
    return behind, unmeasured


def run(projects, props_text, locks, sdk_texts, workflows, versions_of, channels_of, majors_of, scripts=()):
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
    more, missing = action_findings(workflows, majors_of)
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
                             scripts)
    for what, current, newest in behind:
        print(f'behind: {what}: {current}, newest {newest}')
    for what in unmeasured:
        print(f'not measured (source unreachable): {what}')
    print(f'{len(behind)} dependency finding(s), {len(unmeasured)} source(s) not measured.')
    return 1 if behind else 0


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
    print('self-test ok: an older package, SDK, property, lock entry and action are named; the current ones, a newer '
          'pre-release, a property newer in only one of its packages, transitive lock entries and unreachable sources '
          'are not counted as behind; a script package is held at its property or at the newest release')


if __name__ == '__main__':
    if '--self-test' in sys.argv:
        self_test()
    else:
        sys.exit(main())
