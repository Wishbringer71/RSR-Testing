# Audit scripts

The checks, scans, models and hooks that guard this repository. Each check and scan stands for a defect class the
repository actually had, recorded in `AUDIT_LOG.md`. Every script says in its module docstring what it guards, why, and how it is
called (its `Usage:` line); read that before running it. This file holds only what no single docstring carries: how the
scripts run together, how the folder is grouped, and which defect classes the scans stand for.

Run every script from the repository root.

## Running them

| What | When | What it runs |
|---|---|---|
| `.githooks/pre-push` | every `git push` | `check_commit_identity.py --pre-push`, then `pre_push_gate.py`: it refuses unless every pushed commit is the checked-out HEAD and the working tree is clean, then runs every check (`run_ci_checks.py`), the plugin build (`.github/scripts/cloud_build.sh`), `latest.zip`, and the game-data generator when the push changes it |
| `python3 .github/scripts/audit/run_ci_checks.py` | by hand, before committing | every single-line Python step of `.github/workflows/build.yaml` in the workflow's order, read from the workflow itself, and the models of its `MODELS` line whose script changed (`--models`: all of them); it refuses while untracked files exist, because the scripts take their file lists from git's index |
| `.github/workflows/build.yaml` | on GitHub, when a pull request against `main` is opened, reopened or marked ready, and on `workflow_dispatch` | one Linux job, `DispatchChain`: the checks, the models whose code changed, and the build. The release build in `publish.yaml` runs on Windows |
| `.githooks/pre-commit`, `.githooks/pre-merge-commit` | every commit, and every merge without conflicts | refuse an author or committer name or address this repository does not publish under; `check_commit_identity.py` tests them |
| `.claude/settings.json` | Claude Code sessions | `SessionStart`: `session_brief.py`, which also sets `core.hooksPath` to `.githooks` so git runs the hooks above. `PreToolUse`: `rule_inject.py` (Bash, Read, Edit, Write, MultiEdit, NotebookEdit), `concept_first.py` (Bash, Edit, Write, MultiEdit, NotebookEdit), `review_once.py` (Agent). `Stop`: `stop_check.py` |
| a scan that is no workflow step | by hand, when an area of the tree is audited again | see [Scans](#scans) |

## What is in this folder

| Group | Files | What they do |
|---|---|---|
| Checks | `check_*.py` | Each fails on one defect class. Most are workflow steps; `check_sync_state.py` measures the branch state against both remotes and is run before a statement about branches or a code change. |
| Scans | `scan*.py`, `mitscan.py` | Whole-tree surveys that print a worklist for a reader; see [Scans](#scans). |
| Models | `*_model.py`, `searing_light_coverage.py`, `smn_phase_potency.py`, `stun_coverage.py` | Executable models of a concept's rules. They read no plugin code; `check_model_mirrors.py` holds each against the functions whose rule it rebuilds (`model_mirrors.json`), and the workflow runs those on its `MODELS` line only when their own code changed (`model_code_changed.py`). |
| Generators and lists from outside sources | `generate_action_matrix.py`, `generate_defensive_values.py`, `fetch_trait_durations.py`, `cactbot_casts.py`, `bossmod_casts.py`, `carnivale_sets.py`, `gaze_actions.py` | Build a table or a list the plugin or the documents carry, from the game sheets or another tool; `--check` holds the committed file against its source (each script's `Usage:` line says how). |
| Tools for uploads and the archive | `act_heal_need.py`, `action_ids.py`, `evaluate_predictions.py`, `tincture_windows.py`, `archive.py` | Read an ACT recording, a `DefenseTrace.log` or FFLogs, or open `AUDIT_LOG.md` by entry. |
| Claude Code hooks | `session_brief.py`, `rule_inject.py`, `concept_first.py`, `review_once.py`, `stop_check.py` | Run from `.claude/settings.json` (see [Running them](#running-them)). |
| The pre-push gate and the CI's selection | `pre_push_gate.py`, `run_ci_checks.py`, `model_code_changed.py` | Decide what a push or a workflow run checks and builds. |
| Shared modules | `layout.py`, `classfile.py`, `resx_doc.py`, `cli_args.py`, `gitenv.py`, `hook_io.py` | Imported by the scripts above: where each kind of code lives, a class file with its partial parts, the effect texts of the generated sheets, command-line options, git without the hook's repository, hook input. |
| Data | `*.json`, `regel.sha256`, `predictions/` | Read by the scripts named: the German action names (`check_action_names.py`), the foreign identifiers and quotes the documents may name (`check_concept_identifiers.py`, `check_doc_currency.py`), the accepted fixed values (`check_fixed_values.py`), the fork members still in upstream's files (`check_fork_placement.py`), the functions each model rebuilds (`check_model_mirrors.py`), the review rounds (`review_once.py`), the evaluated sources (`check_source_updates.py`), the trait durations (`generate_defensive_values.py`), the REGEL's checksum (`check_rule_files.py`), the predictions per upload (`evaluate_predictions.py`). |
| `revision_harness/` | `run.sh`, `prepare.py`, C# sources | Runs the learned tables' revision store as C# outside the game; needs a .NET SDK and Dalamud's Newtonsoft.Json, so the pre-push gate runs it and the CI does not (`run.sh`, header). |

## Scans

A scan prints a worklist, not a verdict: each hit is read against the code it names. Every scan runs its self-test
against constructed defects before it reads the tree, so an empty result means a clean tree and not a broken pattern
(rule: `.claude/rules/pruefmittel.md`). Hits that were judged and kept stand in the script as `known`, with their
reason (an archive entry, a commit or a concept). Which scans the workflow runs is the list in `build.yaml`; the others
are run when an area of the tree is audited again, before it is read, so a class that was closed once does not have to
be found by reading a second time.

| Script | Defect class | Cases (AUDIT_LOG) |
|---|---|---|
| `scan.py` | `RotationDesc` naming an action the method does not lead to, directly or through a helper; `CanUse(out _)` returning true where the method never assigns `act`; `[Range]` default outside its range; `RotationConfig` nobody reads; `Target.Target` dereferenced without a guard; two identical consecutive `if` conditions; `HasStatus(true, …)` on an enemy debuff. Overrides that only call `base` are counted, not reported | A8: SAM `MeikyoShisuiCountdown`, BLU `UseBasicInstinct`/`UseMightyGuard`, nine `RotationDesc`, eleven unread configs; checks narrowed to the property they mean in A82 |
| `mitscan.py` | A mitigation action in a method that runs without a danger gate (`GeneralAbility`, `AttackAbility`, `EmergencyAbility`, `GeneralGCD`, `AttackGCD`) | A9, C9: SMN Radiant Aegis in `GeneralAbility` |
| `scan2.py` | Percent scale against a 0..1 setting, ratio against a percent literal, equality on a fractional type, hostile debuff queried without the source flag, division without a guard; `usedUp: true` without a condition, `skipStatusProvideCheck: true` without a refresh gate and a condition repeated in one method are counted, not reported | A10: four HP thresholds compared against the wrong scale; narrowed in A82 |
| `scan3.py` | A discarded `CanUse` result, a second branch the first one already covers, an old action gated behind the new one being learned | A10: Viper duplicate branch; measured at the property itself since A82 |
| `.github/tools/levelgates`, with `check_action_levels.py` | A branch of a rotation no level from 1 to 100 reaches, an action asked only below its level or not at the level it is learned, read with the C# parser before every build; the script holds its list of levels against the game's `Action` sheet | A1520: replaces the check of one action's two polarities in `scan2.py`; Red Mage Impact |
| `function_docs.py`, with `.github/tools/funcdocs` | A function or type without a description, a description older than its code, a text beside a comment, an index page that is not what code and register give; also the tool that looks functions up, takes new texts in and records who compared a text with the code (concept 27) | A1691 |
| `.github/tools/tpplan` | The Beastmaster's TP plan dealing less from TP than the rule it replaced, a step that cannot go, a full gauge that waits, a combo factor that differs from the measured one; it compiles the plugin's own file and runs before every build | A1533: none open |
| `scan4.py` | `[Range]` default outside the declared range, in `Configs` with its partial parts | A8: SAM `MeikyoShisuiCountdown`; A10: none open |
| `scan5.py` | A fork behaviour change in a dispatch path that has no switch of its own | A16: six lines in ungated methods, each with a condition of its own; no violation open |
| `scan6.py` | An enum member whose ordinal moved, split by whether the enum is bound - by stored configuration or by a cast from a foreign int | A16; A286: `SpecialMode`, filled over IPC from BossModReborn's ordinal |
| `scan7.py` | Public and protected members of the former `RotationSolver.Basic` (now `Engine`, `Configuration`, the rotations' base classes) removed or re-signed since a base revision | A16, A17: `HasHostileCountAoeMitigation`, `ShouldCheckTargetStatus` |
| `scan8.py` | A bool member whose name carries a negation, read with both polarities | A21: `NoNeedHealingInvuln`; A27: `IsConditionCannotTarget` ended seven loops with `return null` instead of `continue` |
| `scan9.py` | A bool `params` predicate called with no arguments; a method whose no-argument call is constant by its defaults, compared against a literal | A30: `HasWeaved`; A174, A286: `GCDTime() == 0f` in the Ninja rotations, `known` |
| `scan10.py` | A status identifier whose display name a status of opposite polarity shares | A31: Holmgang 88 instead of 409 in the Beiruta rotations, and Red Mage PvP `StatusProvide` naming the damage over time on the target (C23; removed in A756) |
| `scan11.py` | A status setting checked against the wrong character (player-side field holding a status only the target carries, or the reverse) | A32: Peripheral Synthesis and Magic Hammer; A756: Red Mage and Scholar PvP |
| `scan12.py` | A concept document that tells the history of its own versions (rule: `.claude/rules/konzepte.md`, "Konzepte") | A33 |
| `scan13.py` | A barrier status missing from `StatusHelper.ShieldStatus`, labelled by what the action of the same name does in PvE; exit code 1 for an unlisted PvE barrier | A37, A41, C28, A43 |
| `scan14.py` | A status list in `StatusHelper` (all partial parts, `classfile.read`) missing a sibling id of the same display name | A49: `Rampart_1978`, `Reprisal_2101`; A1521: a hit is a reading hint, held against a recorded fight before an id is added |
| `scan16.py` | An action's second effect on enemies (slow, stun, heavy, bind, blind, silence, paralysis, damage down) that no code reads | A51: the slow of Arm's Length; C168, A519 |
| `scan17.py` | An ability chosen in the GCD path inside the window in which the execution gate refuses abilities | A54: Swiftcast for the raise was chosen and never executed |
| `scan18.py` | A setting declared as a public property in `Configs` that nothing reads, and an accepted entry that went stale | A54: `SwiftcastBuffer`, `IgnoreClipping`; A264, A339 |

`scan5.py`, `scan6.py` and `scan7.py` compare against a base revision. `scan5.py` and `scan6.py` default to
`upstream/main`, `scan7.py` to the newest fork tag. Run `scan6.py` against the newest fork tag as well: the stored
configuration was written by the version that was shipped (A16 ran it against both).
