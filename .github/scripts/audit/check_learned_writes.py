#!/usr/bin/env python3
"""No code outside the store writes the learned tables with revisions the readers see (concept 13, "Stufe 1", "Stufe 6").

Since stage 1 of the revisions, `HostileCastingAreaPotential` and `TankbusterPotential` are set from the revisions
alone: every writer reports its reading (`OtherConfiguration.MeasureAreaShare`, `MeasureTankbuster`), and the store sets
the table to the higher of the running and the taken-over layer. A writer that still sets the table itself puts a value
there that no layer holds - the next load rebuilds the table from the layers, and the value is gone, or it stands for the
session beside layers that say otherwise. Nothing throws; in a fight the table and the revisions disagree, and stage 2
reads the revisions.

Stage 6 (A1047) adds the hit series, their gaps, their damage and the area series spans, and the hits after a tankbuster marker
(`MeasureMarkerHit`, which keeps their game version and refutes a delay a new version lays steadily later): their readings go in through
`MeasureHitSeries` and `MeasureAreaSeriesSpan`, a whole series clean at its end and a rise in the middle of one unclean.
The second check holds that split - a rise sent as clean would count partial series for a refutation, so a series the
player half dodged could lower the figure; an end sent as unclean would never refute anything.

Stage 7 (A1049) adds the harmful enemy casts (concept 08, A995), which only rise: their sightings (`SightingRules`,
`HarmfulCastSightings.json`) refute a mark a new version shows steadily without. The second check holds the wiring - the
reader skips a refuted mark, every landing with a mark is a sighting with it, a landing without counts only where it
reached the place of every learned mark (a status on a member only where the hit did damage), and the sightings load whole,
from the copies beside the file where it is unreadable. Without any of it the refutation never comes, or comes from landings that could not have shown the mark.

Stage 7 also gives the Crucible's values by rank (A1050) their revisions: each declared with the key filter that passes the
run counts through, loaded through it; every reading goes into it (the lower one too, or nothing could refute), a fight's
load, net loss and dip clean at its end, a use unclean, and a run's familiar losses clean only once the next run begins
(CloseRunLosses) - a partial run sent as clean would refute a heavier one.

What counts as a write, in every C# file of the repository outside .github/, bin/ and obj/ except the two files of the
store (OtherConfiguration.cs, whose load sets the field, and OtherConfiguration.Revision.cs, the store): an indexer
assignment, an assignment to the field, and Add, TryAdd, Remove, Clear or TryRemove on it. Reading it - TryGetValue,
ContainsKey, Count, a foreach - is left alone. NOT SEEN: a write through a local alias of the table (`var t =
OtherConfiguration.HostileCastingAreaPotential; t[id] = x;`) - the one alias there is, in the list window, only reads; and
a change inside a TankbusterReading, which its init-only figures rule out at compile time.

Usage: python3 .github/scripts/audit/check_learned_writes.py
"""

import re
import sys
from pathlib import Path

SKIPPED = ('.github', 'bin', 'obj')
TABLES = ('HostileCastingAreaPotential', 'TankbusterPotential', 'AimedHitPotential', 'HitSeriesOnPlayer',
          'HitSeriesGapOnPlayer', 'HitSeriesShareOnPlayer', 'AreaSeriesSpan', 'TankbusterMarkerHits', 'CrucibleFightLoadsByRank',
          'CrucibleFightNetByRank', 'CrucibleFamiliarLossByRank')
COMBAT = Path('RotationSolver/Engine/State/DataCenter.Combat.cs')
HIT_SERIES = Path('RotationSolver/Engine/Helpers/HitSeries.cs')
AREA_SERIES = Path('RotationSolver/Engine/Watcher.AreaDamage.cs')
HITS = Path('RotationSolver/Engine/Watcher.cs')
STORE = Path('RotationSolver/Configuration/OtherConfiguration.cs')
HARMFUL = Path('RotationSolver/Engine/Helpers/HarmfulCasts.cs')
UNIVERSAL = Path('RotationSolver/Engine/Watcher.Universal.cs')
BOARD = Path('RotationSolver/Engine/Helpers/CrucibleBoard.cs')
# (table, revision): each store of stage 6 and each value by rank of stage 7 has its revision and loads its layers through it.
RANK_STORES = (('CrucibleFightLoadsByRank', 'CrucibleFightLoadsRankRevision'),
               ('CrucibleFightNetByRank', 'CrucibleFightNetRankRevision'),
               ('CrucibleFamiliarLossByRank', 'CrucibleFamiliarLossRankRevision'))
SERIES_STORES = (('HitSeriesOnPlayer', 'HitSeriesRevision'), ('HitSeriesGapOnPlayer', 'HitSeriesGapRevision'),
                 ('HitSeriesShareOnPlayer', 'HitSeriesShareRevision'), ('AreaSeriesSpan', 'AreaSeriesSpanRevision')) + RANK_STORES
# (file, what, pattern): the whole series clean at its end, the rise unclean.
SERIES_MEASURES = (
    (HIT_SERIES, 'the whole hit series measured clean at its end', re.compile(
        r'void\s+Close\([^)]*\)\s*\{[^}]*MeasureHitSeries\(actionId,\s*series\.Counted,[^;]*,\s*series\.Learnable,\s*!series\.Cut,\s*'
        r'!series\.Cut\s*&&\s*!series\.Softened\)')),
    (HIT_SERIES, 'the damage of a hit series taken out of sync kept from being learned', re.compile(
        r'float\s+Learnable\s*=>\s*OutOfSync\s*\?\s*0f\s*:\s*Share;')),
    (HIT_SERIES, 'a hit series cut short by his death or the end of the fight kept from counting as whole', re.compile(
        r'void\s+CutShort\(\)\s*=>\s*CutShort\(static\s+_\s*=>\s*true\);(?=.*?void\s+CutShort\(Func<Series,\s*bool>\s+ended\)'
        r'(?:(?!\bstatic\b).)*?series\.Cut\s*\|=\s*ended\(series\)\s*&&\s*!Over\()'
        r'.*?if\s*\(\s*Player\.Object\?\.IsDead\s*==\s*true\s*\)\s*\{\s*CutShort\(\);', re.S)),
    (HIT_SERIES, 'a hit series cut short by the death of its caster kept from counting as whole', re.compile(
        r'CutShort\(static\s+series\s*=>\s*Watcher\.IsDead\(series\.Source\)\);')),
    (COMBAT, 'a hit series cut short at the end of the fight', re.compile(
        r'void\s+ResetCombatRecords\(\)\s*\{(?:(?!\bstatic\b).)*?HitSeries\.CutShort\(\);', re.S)),
    (HIT_SERIES, 'the rise of a hit series measured unclean', re.compile(
        r'void\s+Rise\([^)]*\)\s*\{.*?MeasureHitSeries\(actionId,\s*series\.Counted,\s*gap,\s*series\.Learnable,\s*false,\s*false\)',
        re.S)),
    (HIT_SERIES, 'a hit a barrier swallowed counted into its series when it is reported', re.compile(
        r'void\s+RecordHit\(uint\s+actionId,\s*bool\s+dealtDamage\b[^)]*\)\s*\{(?:(?!\bstatic\b).)*?'
        r'if\s*\(!dealtDamage\s*\|\|\s*!damagedOthers\s*\|\|\s*window\s*<=\s*0f\)', re.S)),
    (HITS, 'a hit of zero handed to the hit series as damage', re.compile(
        r'HitSeries\.RecordHit\(marked\.RowId,\s*hitShare\s*>\s*0f\s*\|\|\s*AbsorbedDamage\.Follow\(set,\s*playerObject\)\s*!=\s*null,')),
    (HIT_SERIES, 'a run that took nothing from him or his barrier learned as no series', re.compile(
        r'void\s+Rise\((?:(?!\bstatic\b).)*?series\.Counted\s*<=\s*1\s*\|\|\s*series\.Share\s*<=\s*0f'
        r'.*?void\s+Close\((?:(?!\bstatic\b).)*?series\.Counted\s*>\s*1\s*&&\s*series\.Share\s*>\s*0f', re.S)),
    (HIT_SERIES, 'the series closed when its window passed', re.compile(
        r'if\s*\(\s*_open\.Remove\(id,\s*out\s+var\s+ended\)\s*\)\s*\{\s*Close\(id,\s*ended\);')),
    (AREA_SERIES, 'the whole area series span measured clean at its end', re.compile(
        r'void\s+CloseAreaSeries\([^)]*\)\s*\{(?:(?!\bstatic\b).)*?MeasureAreaSeriesSpan\(listed,[^;]*,\s*!series\.Cut\)', re.S)),
    (AREA_SERIES, 'an area series cut short by the end of the fight, a wipe or the death of a caster kept from counting as whole', re.compile(
        r'var\s+cut\s*=\s*!DataCenter\.InCombat\s*\|\|\s*!DataCenter\.PartyMembers\.Exists\(.*?'
        r'series\.Cut\s*\|=\s*\(cut\s*\|\|\s*AnyDead\(series\.LandedBy\.Keys\)\)', re.S)),
    (AREA_SERIES, 'the whole sum of an area series measured clean at its end', re.compile(
        r'void\s+CloseAreaSeries\([^)]*\)\s*\{(?:(?!\bstatic\b).)*?series\.Owed\s*&&\s*series\.Clean\s*&&\s*!series\.Cut\s*\)\s*\{\s*'
        r'OtherConfiguration\.MeasureAreaShare\(listed,\s*series\.Sound,\s*true\)', re.S)),
    (AREA_SERIES, 'a running sum of an area series measured unclean', re.compile(
        r'var\s+counts\s*=\s*NoteSeriesReading\(id,\s*sound,\s*clean\s*&&\s*sound\s*>\s*0f\);\s*'
        r'OtherConfiguration\.MeasureAreaShare\(id,\s*highest,\s*counts\s*&&\s*sound\s*>=\s*highest\);'
        r'.*?return\s+clean\s*&&\s*!series\.Owed;', re.S)),
    (AREA_SERIES, 'the hardest hit on a member without a vulnerability measured clean beside a higher one with it', re.compile(
        r'if\s*\(\s*counts\s*&&\s*sound\s*<\s*highest\s*\)\s*\{\s*OtherConfiguration\.MeasureAreaShare\(id,\s*sound,\s*true\);')),
    (AREA_SERIES, 'the members under a vulnerability, a block or a parry left out of the clean reading', re.compile(
        r'float\s+SoundSum\([^)]*\)\s*\{(?:(?!\bstatic\b).)*?if\s*\(\s*!series\.Unsound\.Contains\(member\)\s*\)\s*\{\s*'
        r'sound\s*=\s*Math\.Max\(sound,\s*sum\);\s*party\s*\|=\s*!series\.Tanks\.Contains\(member\);', re.S)),
    (AREA_SERIES, 'a hit under a vulnerability, blocked or parried told as no clean reading', re.compile(
        r'var\s+unsound\s*=\s*member\.CarriesVulnerabilityUp\(\)\s*\|\|\s*IsSoftened\(entry\);')),
    (AREA_SERIES, 'a member without a clean reading at one landing left out of the whole series', re.compile(
        r'series\.Unsound\.UnionWith\(landing\.Unsound\);.*?sound\s*=\s*SoundSum\(series\);', re.S)),
    (AREA_SERIES, 'an area series closed when the next one starts', re.compile(
        r'if\s*\(\s*fresh\s*\)\s*\{.*?CloseAreaSeries\(listed,\s*series\);.*?series\s*=\s*new\s+AreaSeries', re.S)),
    (AREA_SERIES, 'an area series closed once nothing can follow it', re.compile(
        r'_areaSeries\.Remove\(listed\);\s*CloseAreaSeries\(listed,\s*series\);')),
    (AREA_SERIES, 'the rise of an area series span measured unclean', re.compile(
        r'MeasureAreaSeriesSpan\(actionId,\s*span,\s*false\)')),
) + tuple(item for table, revision in SERIES_STORES for item in (
    (STORE, f'the revision of {table}', re.compile(
        rf'RevisedStore<\w+>\s+{revision}\s*=\s*new\(\s*nameof\({table}\)')),
    (STORE, f'the learned file of {table} loaded through its revision', re.compile(
        rf'nameof\({table}\)(?:(?!new\(\s*nameof).)*?revision:\s*{revision}\s*\)', re.S)),
)) + (
    (HARMFUL, 'a refuted harmful cast read as none', re.compile(
        r'HarmfulEnemyCasts\.TryGetValue\(actionId,[^;]*?&&\s*!SightingRules\.IsRefuted\('
        r'OtherConfiguration\.HarmfulCastSightings,\s*actionId\)', re.S)),
    (HARMFUL, 'every landing with a mark counted as a sighting with it', re.compile(
        r'SightingRules\.SeenWith\(OtherConfiguration\.HarmfulCastSightings,')),
    (HARMFUL, 'a landing without counted only where it reached every learned mark', re.compile(
        r'\(HarmfulCast\.HarmsMember\s*\|\s*HarmfulCast\.AidsEnemy\s*\|\s*HarmfulCast\.AidsOther\)\s*'
        r'&\s*~reached\)\s*!=\s*HarmfulCast\.None\)\s*\{\s*return;\s*\}\s*refuted\s*=\s*'
        r'SightingRules\.SeenWithout\(OtherConfiguration\.HarmfulCastSightings,', re.S)),
    (UNIVERSAL, 'a status on a member reached only where the hit did damage', re.compile(
        r'onYourSide\s*&&\s*\(aimedAt\s*==\s*0\s*\|\|\s*aimedAt\s*==\s*effect\.TargetID\)\s*&&\s*HasDamage\(effect\)\s*\?\s*'
        r'HarmfulCast\.HarmsMember')),
    (UNIVERSAL, 'aid to another enemy reached only where the landing reached one', re.compile(
        r'onEnemy\s*&&\s*effect\.TargetID\s*!=\s*source\.GameObjectId\s*\?\s*HarmfulCast\.AidsOther')),
    (UNIVERSAL, 'the reached marks passed to the learning', re.compile(
        r'HarmfulCasts\.Learn\(action,[^;]*,\s*harmedOutside\s*\?\s*reached\s*&\s*~HarmfulCast\.HarmsMember\s*:\s*reached\)')),
    (STORE, 'the sightings of harmful casts loaded whole', re.compile(
        r'new\s+LocalFile<[^(]*\(nameof\(HarmfulCastSightings\)(?:(?!new\s+LocalFile).)*?SightingRules\.Whole\(v\)', re.S)),
    (STORE, 'a local store read back from its copies when its file is unreadable', re.compile(
        r'class\s+LocalFile<T>(?:(?!\bclass\s+\w).)*?void\s+Load\(\)\s*\{(?:(?!\bclass\s+\w).)*?ReadList<T>\(', re.S)),
    (STORE, 'a local store written with its copies', re.compile(
        r'class\s+ListFile\b(?:(?!\bclass\s+\w).)*?return\s*\(\)\s*=>\s*WriteList\(path,\s*json\);', re.S)),
) + tuple((STORE, f'the run counts of {table} passed through its revision', re.compile(
    rf'RevisedStore<int>\s+{revision}\s*=\s*new\(\s*nameof\({table}\)[^;]*?CrucibleBoard\.IsRankValueKey\);', re.S))
    for table, revision in RANK_STORES) + (
    (BOARD, 'every reading at a rank into its revision', re.compile(
        r'bool\s+LearnByRank\([^)]*\)\s*\{\s*if\s*\(rank\s*<=\s*0.*?return\s+false;\s*\}\s*'
        r'OtherConfiguration\.MeasureCrucibleByRank\(which,\s*at,\s*value,\s*clean\);', re.S)),
    (BOARD, 'the load at the end of a fight clean only when whole', re.compile(
        r'CrucibleRankStore\.Load,\s*_fight,\s*_teamRank,\s*percent,\s*whole,\s*whole\)')),
    (BOARD, 'the net loss at the end of a fight clean only when whole', re.compile(
        r'CrucibleRankStore\.Net,\s*_fight,\s*_teamRank,\s*netPercent,\s*whole,\s*whole\)')),
    (BOARD, 'the deepest dip at the end of a fight clean only when whole', re.compile(
        r'CrucibleRankStore\.Net,\s*dipKey,\s*_teamRank,\s*dipPercent,\s*false,\s*whole\)')),
    (BOARD, 'a fight whole only where it ended on the board with the player alive', re.compile(
        r'var\s+whole\s*=\s*onBoard\s*&&\s*Player\.Object\s+is\s*\{\s*IsDead:\s*false\s*\};\s*FinishLoad\(whole\);.*?'
        r'LearnNetAndDip\(whole\);', re.S)),
    (BOARD, 'a use unclean', re.compile(
        r'CrucibleRankStore\.FamiliarLoss,\s*key,\s*_teamRank,\s*value,[^;]*,\s*false\);')),
    (BOARD, 'the run before closed when the next reports its first loss', re.compile(
        r'if\s*\(_lossRun\s*!=\s*_run\)\s*\{\s*CloseRunLosses\(\);')),
    (BOARD, "each fight's heaviest use clean once its run is over", re.compile(
        r'UseLossKey\(battle\),\s*_closingRank,[^;]*,\s*false,\s*true\);')),
)
ALLOWED = {
    Path('RotationSolver/Configuration/OtherConfiguration.cs'),
    Path('RotationSolver/Configuration/OtherConfiguration.Revision.cs'),
}
NAMES = '|'.join(TABLES)
# The table name as a whole word - TankbusterPotentialGate is the lock, not the table.
WRITES = [
    re.compile(rf'\b(?:{NAMES})\b\s*\[[^\]]*\]\s*(?:=(?!=)|\+=|-=|\?\?=)'),
    re.compile(rf'(?<![\w.])(?:OtherConfiguration\.)?(?:{NAMES})\b\s*(?:=(?![=>])|\?\?=)'),
    re.compile(rf'\b(?:{NAMES})\b\s*\.\s*(?:Add|TryAdd|Remove|Clear|TryRemove)\s*\('),
]
COMMENT = re.compile(r'^\s*//')


def writes_in(text):
    found = []
    for number, line in enumerate(text.splitlines(), 1):
        if COMMENT.match(line):
            continue
        code = line.split('//', 1)[0]
        if any(pattern.search(code) for pattern in WRITES):
            found.append((number, line.strip()))
    return found


def series_problems(texts):
    return [f'{path}: {what} is missing' for path, what, pattern in SERIES_MEASURES
            if pattern.search(texts.get(path, '')) is None]


def self_test():
    caught = [
        'OtherConfiguration.HostileCastingAreaPotential[id] = highestShare;',
        'OtherConfiguration.TankbusterPotential[series.Key] = new TankbusterReading',
        'OtherConfiguration.HostileCastingAreaPotential.Remove(id);',
        'OtherConfiguration.TankbusterPotential.TryAdd(id, reading);',
        'OtherConfiguration.HostileCastingAreaPotential = [];',
    ]
    passed = [
        'if (!OtherConfiguration.HostileCastingAreaPotential.TryGetValue(id, out var known))',
        'lock (OtherConfiguration.TankbusterPotentialGate)',
        'var rated = OtherConfiguration.HostileCastingAreaPotential;',
        'OtherConfiguration.HostileCastingAreaPotential.ContainsKey(id) == false',
        '// OtherConfiguration.HostileCastingAreaPotential[id] = 0f;',
        'foreach (var (id, reading) in OtherConfiguration.TankbusterPotential)',
    ]
    for line in caught:
        assert writes_in(line), f'a write passed: {line}'
    for line in passed:
        assert not writes_in(line), f'a read was taken for a write: {line}'
    good = {
        HIT_SERIES: '''
            if (_open.Remove(id, out var ended))
            {
                Close(id, ended);
            }
            private static void Rise(uint actionId, Series series)
            {
                if (series.Counted <= 1 || series.Share <= 0f) { return; }
                var gap = Milliseconds(series.LongestGap);
                if (higher) { OtherConfiguration.MeasureHitSeries(actionId, series.Counted, gap, series.Learnable, false, false); }
            }
            private static void Close(uint actionId, Series series)
            {
                if (series.Counted > 1 && series.Share > 0f) { OtherConfiguration.MeasureHitSeries(actionId, series.Counted, Milliseconds(series.LongestGap), series.Learnable, !series.Cut, !series.Cut && !series.Softened); }
            }
            internal static void RecordHit(uint actionId, bool dealtDamage, float unmitigatedShare, bool damagedOthers) {
                if (!dealtDamage || !damagedOthers || window <= 0f) { return; } }
            public float Learnable => OutOfSync ? 0f : Share;
            internal static void CutShort() => CutShort(static _ => true);
            private static void CutShort(Func<Series, bool> ended) { foreach (var (id, series) in _open) { series.Cut |= ended(series) && !Over(id, series, now); } }
            internal static void Update() { if (Player.Object?.IsDead == true) { CutShort(); } else { CutShort(static series => Watcher.IsDead(series.Source)); } }''',
        COMBAT: '''
            internal static void ResetCombatRecords()
            {
                HitSeries.CutShort();
            }''',
        HITS: '''
            HitSeries.RecordHit(marked.RowId, hitShare > 0f || AbsorbedDamage.Follow(set, playerObject) != null, share, others);''',
        AREA_SERIES: '''
            var unsound = member.CarriesVulnerabilityUp() || IsSoftened(entry);
            var counts = NoteSeriesReading(id, sound, clean && sound > 0f);
            OtherConfiguration.MeasureAreaShare(id, highest, counts && sound >= highest);
            if (counts && sound < highest) { OtherConfiguration.MeasureAreaShare(id, sound, true); }
            private static float SoundSum(AreaSeries series)
            {
                foreach (var (member, sum) in series.Sums)
                {
                    if (!series.Unsound.Contains(member)) { sound = Math.Max(sound, sum); party |= !series.Tanks.Contains(member); }
                }
            }
            series.Unsound.UnionWith(landing.Unsound);
            sound = SoundSum(series);
            private static bool NoteSeriesReading(uint listed, float sum, bool clean) { return clean && !series.Owed; }
            private static void CloseAreaSeries(uint listed, AreaSeries series)
            {
                if (series.Last > series.First) { OtherConfiguration.MeasureAreaSeriesSpan(listed, span, !series.Cut); }
                if (series.Owed && series.Clean && !series.Cut) { OtherConfiguration.MeasureAreaShare(listed, series.Sound, true); }
            }
            internal static void CloseEndedAreaSeries()
            {
                var cut = !DataCenter.InCombat || !DataCenter.PartyMembers.Exists(static member => member is { IsDead: false });
                series.Cut |= (cut || AnyDead(series.LandedBy.Keys)) && recent;
                _ = _areaSeries.Remove(listed);
                CloseAreaSeries(listed, series);
            }
            if (fresh)
            {
                if (series != null) { CloseAreaSeries(listed, series); }
                series = new AreaSeries { First = now };
            }
            OtherConfiguration.MeasureAreaSeriesSpan(actionId, span, false);''',
        STORE: '''
            private static readonly RevisedStore<int> HitSeriesRevision = new(nameof(HitSeriesOnPlayer), 1, Math.Max,
            private static readonly RevisedStore<int> HitSeriesGapRevision = new(nameof(HitSeriesGapOnPlayer), 1, Math.Max,
            private static readonly RevisedStore<float> AreaSeriesSpanRevision = new(nameof(AreaSeriesSpan), 1, Math.Max,
            private static readonly RevisedStore<float> HitSeriesShareRevision = new(nameof(HitSeriesShareOnPlayer), 1, Math.Max,
            new LearnedFile<float>(nameof(HitSeriesShareOnPlayer), () => CopySeriesShares(),
                Math.Max, state => HitSeriesShareStoreState = state, "enemy action(s) with a learned series damage",
                share => float.IsFinite(share) && share > 0f, revision: HitSeriesShareRevision),
            new(nameof(AreaSeriesSpan), () => AreaSeriesSpan, value => AreaSeriesSpan = value,
                span => float.IsFinite(span) && span >= 0f, revision: AreaSeriesSpanRevision),
            new(nameof(HitSeriesOnPlayer), () => HitSeriesOnPlayer, value => HitSeriesOnPlayer = value,
                Math.Max, state => HitSeriesStoreState = state, "enemy action(s) hitting in series", revision: HitSeriesRevision),
            new(nameof(HitSeriesGapOnPlayer), () => HitSeriesGapOnPlayer, value => HitSeriesGapOnPlayer = value,
                revision: HitSeriesGapRevision),
            new LocalFile<Dictionary<uint, Sighting>>(nameof(HarmfulCastSightings), CopyHarmfulCastSightings,
                v => { lock (HarmfulCastsGate) { HarmfulCastSightings = SightingRules.Whole(v); } }),
            private abstract class ListFile(string name)
            { public virtual Action PrepareWrite() { return () => WriteList(path, json); } }
            private sealed class LocalFile<T>(string name, Func<T> get, Action<T> set) : ListFile(name)
            { public override void Load() { set(ReadList<T>(FilePath) ?? new T()); } }
            private static readonly RevisedStore<int> CrucibleFightLoadsRankRevision = new(nameof(CrucibleFightLoadsByRank), 1, Math.Max,
                value => value >= 0, value => value > 0 ? value : null, () => CrucibleFightLoadsByRank, CrucibleFightLoadsGate,
                "crucible load by rank", Engine.Helpers.CrucibleBoard.IsRankValueKey);
            private static readonly RevisedStore<int> CrucibleFightNetRankRevision = new(nameof(CrucibleFightNetByRank), 1, Math.Max,
                value => value >= 0, value => value > 0 ? value : null, () => CrucibleFightNetByRank, CrucibleFightNetGate,
                "crucible net loss by rank", Engine.Helpers.CrucibleBoard.IsRankValueKey);
            private static readonly RevisedStore<int> CrucibleFamiliarLossRankRevision = new(nameof(CrucibleFamiliarLossByRank), 1, Math.Max,
                value => value >= 0, value => value > 0 ? value : null, () => CrucibleFamiliarLossByRank, CrucibleFamiliarLossGate,
                "crucible familiar loss by rank", Engine.Helpers.CrucibleBoard.IsRankValueKey);
            new LearnedFile<int>(nameof(CrucibleFightLoadsByRank), () => CopyUnder(CrucibleFightLoadsGate, CrucibleFightLoadsByRank),
                Math.Max, state => CrucibleByRankStoreState[nameof(CrucibleFightLoadsByRank)] = state, "Crucible load value(s) by rank",
                revision: CrucibleFightLoadsRankRevision),
            new LearnedFile<int>(nameof(CrucibleFightNetByRank), () => CopyUnder(CrucibleFightNetGate, CrucibleFightNetByRank),
                Math.Max, state => CrucibleByRankStoreState[nameof(CrucibleFightNetByRank)] = state, "Crucible net loss value(s) by rank",
                revision: CrucibleFightNetRankRevision),
            new LearnedFile<int>(nameof(CrucibleFamiliarLossByRank), () => CopyUnder(CrucibleFamiliarLossGate, CrucibleFamiliarLossByRank),
                Math.Max, state => CrucibleByRankStoreState[nameof(CrucibleFamiliarLossByRank)] = state, "Crucible familiar loss value(s) by rank",
                revision: CrucibleFamiliarLossRankRevision),''',
        BOARD: '''
            private static bool LearnByRank(Dictionary<uint, int> store, OtherConfiguration.CrucibleRankStore which, uint key, int rank,
                int value, bool countRun, bool clean)
            {
                if (rank <= 0 || RankKey(key, rank, RankSlot.Value) is not { } at || RankKey(key, rank, RankSlot.Runs) is not { } runs)
                {
                    return false;
                }

                OtherConfiguration.MeasureCrucibleByRank(which, at, value, clean);
            }
            var whole = onBoard && Player.Object is { IsDead: false };
            FinishLoad(whole);
            LearnNetAndDip(whole);
            byRank = LearnByRank(OtherConfiguration.CrucibleFightNetByRank, OtherConfiguration.CrucibleRankStore.Net, _fight,
                _teamRank, netPercent, whole, whole);
            byRank |= LearnByRank(OtherConfiguration.CrucibleFightNetByRank, OtherConfiguration.CrucibleRankStore.Net, dipKey,
                _teamRank, dipPercent, false, whole);
            byRank = LearnByRank(OtherConfiguration.CrucibleFightLoadsByRank, OtherConfiguration.CrucibleRankStore.Load, _fight,
                _teamRank, percent, whole, whole);
            byRank = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss, key,
                _teamRank, value, _teamRank > 0 && _useRunCounted.Add(battle), false);
            if (_lossRun != _run)
            {
                CloseRunLosses();
                _lossRun = _run;
            }
                _ = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss,
                    UseLossKey(battle), _closingRank, (int)Math.Min(int.MaxValue, heaviest), false, true);''',
        HARMFUL: '''
            return OtherConfiguration.HarmfulEnemyCasts.TryGetValue(actionId, out var marks)
                && !SightingRules.IsRefuted(OtherConfiguration.HarmfulCastSightings, actionId)
                ? (HarmfulCast)marks : HarmfulCast.None;
            lifted = SightingRules.SeenWith(OtherConfiguration.HarmfulCastSightings, action.RowId, before != 0, game);
            if (!OtherConfiguration.HarmfulEnemyCasts.TryGetValue(actionId, out var learned)
                || ((HarmfulCast)learned & (HarmfulCast.HarmsMember | HarmfulCast.AidsEnemy | HarmfulCast.AidsOther) & ~reached) != HarmfulCast.None)
            {
                return;
            }

            refuted = SightingRules.SeenWithout(OtherConfiguration.HarmfulCastSightings, actionId, game);''',
        UNIVERSAL: '''
            reached |= HarmfulCast.AidsEnemy | (onEnemy && effect.TargetID != source.GameObjectId ? HarmfulCast.AidsOther : HarmfulCast.None)
                | (onYourSide && (aimedAt == 0 || aimedAt == effect.TargetID) && HasDamage(effect) ? HarmfulCast.HarmsMember : HarmfulCast.None);
            HarmfulCasts.Learn(action, source.Name.TextValue, marks, shown, harmedOutside ? reached & ~HarmfulCast.HarmsMember : reached);''',
    }
    assert not series_problems(good), f'the intact series measures were rejected: {series_problems(good)}'
    broken_cases = (
        (HIT_SERIES, '{ CutShort(); }', '{ }', 'a hit series cut short by his death or the end of the fight kept from counting as whole'),
        (HIT_SERIES, 'series.Cut |= ended(series) && !Over(id, series, now);', '',
         'a hit series cut short by his death or the end of the fight kept from counting as whole'),
        (COMBAT, 'HitSeries.CutShort();', '', 'a hit series cut short at the end of the fight'),
        (AREA_SERIES, 'series.Cut |= (cut || AnyDead(series.LandedBy.Keys)) && recent;', '',
         'an area series cut short by the end of the fight, a wipe or the death of a caster kept from counting as whole'),
        (AREA_SERIES, 'series.Clean && !series.Cut)', 'series.Clean)', 'the whole sum of an area series measured clean at its end'),
        (HIT_SERIES, '!series.Cut, !series.Cut && !series.Softened)', 'true, !series.Cut && !series.Softened)', 'the whole hit series measured clean at its end'),
        (HIT_SERIES, '!series.Cut, !series.Cut && !series.Softened)', '!series.Cut, !series.Cut)', 'the whole hit series measured clean at its end'),
        (HIT_SERIES, '!series.Cut, !series.Cut && !series.Softened)', '!series.Cut, !series.Softened)', 'the whole hit series measured clean at its end'),
        (HIT_SERIES, 'series.Learnable, !series.Cut,', 'series.Share, !series.Cut,', 'the whole hit series measured clean at its end'),
        (HIT_SERIES, 'OutOfSync ? 0f : Share', 'Share', 'the damage of a hit series taken out of sync kept from being learned'),
        (HIT_SERIES, 'CutShort(static series => Watcher.IsDead(series.Source));', '',
         'a hit series cut short by the death of its caster kept from counting as whole'),
        (HIT_SERIES, 'CutShort(static _ => true);', 'CutShort(static _ => false);',
         'a hit series cut short by his death or the end of the fight kept from counting as whole'),
        (AREA_SERIES, '(cut || AnyDead(series.LandedBy.Keys))', 'cut',
         'an area series cut short by the end of the fight, a wipe or the death of a caster kept from counting as whole'),
        (AREA_SERIES, ' || IsSoftened(entry)', '', 'a hit under a vulnerability, blocked or parried told as no clean reading'),
        (HIT_SERIES, 'series.Learnable, !series.Cut, !series.Cut && !series.Softened)', 'series.Learnable, false, false)',
         'the whole hit series measured clean at its end'),
        (HIT_SERIES, 'series.Counted, gap, series.Learnable, false, false)', 'series.Counted, gap, series.Learnable, true, true)',
         'the rise of a hit series measured unclean'),
        (HIT_SERIES, 'series.Counted, gap, series.Learnable, false, false)', 'series.Counted, gap, 0f, false, false)',
         'the rise of a hit series measured unclean'),
        (HIT_SERIES, 'Milliseconds(series.LongestGap), series.Learnable, !series.Cut,', 'Milliseconds(series.LongestGap), 0f, !series.Cut,',
         'the whole hit series measured clean at its end'),
        (STORE, 'revision: HitSeriesShareRevision)', ')', 'the learned file of HitSeriesShareOnPlayer loaded through its revision'),
        (STORE, 'RevisedStore<float> HitSeriesShareRevision', 'RevisedStore<float> SeriesShareRevision',
         'the revision of HitSeriesShareOnPlayer'),
        (HIT_SERIES, 'if (!dealtDamage ||', 'if (unmitigatedShare <= 0f ||',
         'a hit a barrier swallowed counted into its series when it is reported'),
        (HITS, 'hitShare > 0f || AbsorbedDamage.Follow(set, playerObject) != null', 'hitShare > 0f',
         'a hit of zero handed to the hit series as damage'),
        (HIT_SERIES, 'series.Counted <= 1 || series.Share <= 0f', 'series.Counted <= 1',
         'a run that took nothing from him or his barrier learned as no series'),
        (HIT_SERIES, 'series.Counted > 1 && series.Share > 0f', 'series.Counted > 1',
         'a run that took nothing from him or his barrier learned as no series'),
        (HIT_SERIES, 'Close(id, ended);', '', 'the series closed when its window passed'),
        (AREA_SERIES, 'MeasureAreaSeriesSpan(listed, span, !series.Cut)', 'MeasureAreaSeriesSpan(listed, span, false)',
         'the whole area series span measured clean at its end'),
        (AREA_SERIES, 'MeasureAreaShare(listed, series.Sound, true)', 'MeasureAreaShare(listed, series.Sound, false)',
         'the whole sum of an area series measured clean at its end'),
        (AREA_SERIES, 'NoteSeriesReading(id, sound, clean && sound > 0f)', 'clean', 'a running sum of an area series measured unclean'),
        (AREA_SERIES, 'highest, counts && sound >= highest)', 'highest, counts)', 'a running sum of an area series measured unclean'),
        (AREA_SERIES, 'clean && sound > 0f', 'clean', 'a running sum of an area series measured unclean'),
        (AREA_SERIES, 'if (counts && sound < highest) {', 'if (sound < highest) {',
         'the hardest hit on a member without a vulnerability measured clean beside a higher one with it'),
        (AREA_SERIES, 'if (!series.Unsound.Contains(member)) {', '{', 'the members under a vulnerability, a block or a parry left out of the clean reading'),
        (AREA_SERIES, 'party |= !series.Tanks.Contains(member);', 'party = true;', 'the members under a vulnerability, a block or a parry left out of the clean reading'),
        (AREA_SERIES, 'series.Unsound.UnionWith(landing.Unsound);', '',
         'a member without a clean reading at one landing left out of the whole series'),
        (AREA_SERIES, 'return clean && !series.Owed;', 'return clean;', 'a running sum of an area series measured unclean'),
        (AREA_SERIES, 'if (series != null) { CloseAreaSeries(listed, series); }', '', 'an area series closed when the next one starts'),
        (AREA_SERIES, '_ = _areaSeries.Remove(listed);', '', 'an area series closed once nothing can follow it'),
        (AREA_SERIES, 'MeasureAreaSeriesSpan(actionId, span, false)', 'MeasureAreaSeriesSpan(actionId, span, true)',
         'the rise of an area series span measured unclean'),
        (STORE, 'revision: HitSeriesGapRevision)', ')', 'the learned file of HitSeriesGapOnPlayer loaded through its revision'),
        (STORE, 'RevisedStore<float> AreaSeriesSpanRevision', 'RevisedStore<float> AreaSpanRevision',
         'the revision of AreaSeriesSpan'),
        (HARMFUL, '&& !SightingRules.IsRefuted', '&& SightingRules.IsRefuted', 'a refuted harmful cast read as none'),
        (HARMFUL, 'lifted = SightingRules.SeenWith(', 'lifted = SightingRules.IsRefuted(',
         'every landing with a mark counted as a sighting with it'),
        (HARMFUL, ' & ~reached)', ')', 'a landing without counted only where it reached every learned mark'),
        (HARMFUL, ' | HarmfulCast.AidsOther)', ')', 'a landing without counted only where it reached every learned mark'),
        (UNIVERSAL, ' && HasDamage(effect) ?', ' ?',
         'a status on a member reached only where the hit did damage'),
        (UNIVERSAL, '(aimedAt == 0 || aimedAt == effect.TargetID) && ', '', 'a status on a member reached only where the hit did damage'),
        (UNIVERSAL, 'onEnemy && effect.TargetID != source.GameObjectId ?', 'onEnemy ?',
         'aid to another enemy reached only where the landing reached one'),
        (UNIVERSAL, 'harmedOutside ? reached & ~HarmfulCast.HarmsMember : reached)', 'reached)', 'the reached marks passed to the learning'),
        (UNIVERSAL, 'HarmfulCast.HarmsMember : reached)', 'HarmfulCast.HarmsMember : HarmfulCast.None)', 'the reached marks passed to the learning'),
        (STORE, 'HarmfulCastSightings = SightingRules.Whole(v); } })', 'HarmfulCastSightings = v; } })',
         'the sightings of harmful casts loaded whole'),
        (STORE, 'ReadList<T>(FilePath)', 'ReadFile<T>(FilePath)',
         'a local store read back from its copies when its file is unreadable'),
        (STORE, 'WriteList(path, json)', 'WriteFile(path, json)', 'a local store written with its copies'),
        (STORE, '"crucible net loss by rank", Engine.Helpers.CrucibleBoard.IsRankValueKey);', '"crucible net loss by rank");',
         'the run counts of CrucibleFightNetByRank passed through its revision'),
        (STORE, 'revision: CrucibleFamiliarLossRankRevision),', '),',
         'the learned file of CrucibleFamiliarLossByRank loaded through its revision'),
        (BOARD, '                OtherConfiguration.MeasureCrucibleByRank(which, at, value, clean);',
         '                if (!store.TryGetValue(at, out var known) || known < value) { store[at] = value; }',
         'every reading at a rank into its revision'),
        (BOARD, '_teamRank, percent, whole, whole);', '_teamRank, percent, true, true);', 'the load at the end of a fight clean only when whole'),
        (BOARD, '_teamRank, netPercent, whole, whole);', '_teamRank, netPercent, true, true);',
         'the net loss at the end of a fight clean only when whole'),
        (BOARD, 'var whole = onBoard && Player.Object is { IsDead: false };', 'var whole = onBoard;',
         'a fight whole only where it ended on the board with the player alive'),
        (BOARD, '_teamRank, dipPercent, false, whole);', '_teamRank, dipPercent, false, true);',
         'the deepest dip at the end of a fight clean only when whole'),
        (BOARD, '_useRunCounted.Add(battle), false);', '_useRunCounted.Add(battle), true);', 'a use unclean'),
        (BOARD, '                CloseRunLosses();\n', '', 'the run before closed when the next reports its first loss'),
        (BOARD, '(int)Math.Min(int.MaxValue, heaviest), false, true);', '(int)Math.Min(int.MaxValue, heaviest), false, false);',
         "each fight's heaviest use clean once its run is over"),
    )
    for path, old, new, what in broken_cases:
        broken = dict(good)
        broken[path] = good[path].replace(old, new)
        assert broken[path] != good[path], f'the self-test case for {what} changed nothing'
        assert any(what in problem for problem in series_problems(broken)), f'a series without {what} went unnoticed'
    print(f'self-test ok: {len(caught)} writes caught, {len(passed)} reads, the lock and a comment left alone;'
          f' each of {len(broken_cases)} series measures, revisions and harmful cast sightings is caught when it is sent'
          f' with the wrong cleanness, dropped or unwired')


def main():
    self_test()
    problems = []
    for path in sorted(Path('.').rglob('*.cs')):
        if path in ALLOWED or path.name.endswith('.g.cs') or any(part in SKIPPED for part in path.parts):
            continue
        for number, line in writes_in(path.read_text(encoding='utf-8-sig')):
            problems.append(f'{path}:{number}: {line}')
    series = series_problems({path: path.read_text(encoding='utf-8-sig')
                              for path in sorted({path for path, _, _ in SERIES_MEASURES})})
    if series:
        print('The learned stores no longer revise as concept 13 says ("Stufe 6", "Stufe 7"):')
        for problem in series:
            print('  ' + problem)
        return 1
    if problems:
        print('The tables the readers see are written outside the store - report the reading to it instead '
              '(OtherConfiguration.MeasureAreaShare, MeasureTankbuster):')
        for problem in problems:
            print('  ' + problem)
        return 1
    print(f'{" and ".join(TABLES)}: written only by the store')
    return 0


if __name__ == '__main__':
    sys.exit(main())
