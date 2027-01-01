#!/usr/bin/env python3
"""Guard the decisions that hang on a measurement rather than on a set number.

Three of them now, and each is one word away from deciding on a figure again: the emergency full
heal and the bound on the Sanctus hold in WHM_Reborn, and whether an incoming area cast is worth its
mitigation cooldown in DataCenter.

Benediction went out on a player the moment he was raised. A resurrected player
holds a few percent, carries no aggro and is taking no damage, so a health threshold reads him as
the most urgent member in the party while nothing is happening to him - and the once-per-90s full
heal is gone when the tank next needs it.

The condition is danger rather than raising: the emergency heal is right when danger
is coming, and where there is no aggro, no announced area cast and no damage arriving, a HoT and
the smaller heals are enough. Sharper since A1040: the last resort only where the smaller heals in
the time left would not keep the member alive, by the measured size of the coming hit, after the raise protection
for a freshly raised member, and the cheaper instant heal first where it covers what is missing (A1045: Tetragrammaton,
Lustrate, Druochole, Celestial Intersection). The four healers ask that through CustomRotation.ChooseLastResort, which
reads ObjectHelper.LastResortShortfall and through it DataCenter.LastResortDeficit, which reads every cast on screen:
an unlisted area cast reaching the member has no measured size and frees the last resort (A1077).

Nothing fails when the condition is lost. The branch compiles perfectly well without it, an upstream
merge brings the unguarded version back, and the only symptom is a wasted cooldown that nobody
notices until a tank dies two minutes later. So it is checked here, at the source.

The self-test carries constructed defects, because a silent pass is otherwise indistinguishable
from a clean tree.
"""

import re
import sys
from pathlib import Path

WHM = Path('RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.cs')
HELPER = Path('RotationSolver/Engine/Helpers/ObjectHelper.cs')
LAST_RESORT = Path('RotationSolver/Engine/Helpers/LastResortHeal.cs')
TABLE = Path('RotationSolver/Engine/Helpers/TankbusterTable.cs')
UPDATER = Path('RotationSolver/Updaters/TargetUpdater.cs')
CENTER = Path('RotationSolver/Engine/State/DataCenter.cs')
CONFIGS = Path('RotationSolver/Configuration/Configs.CombatAndTarget.cs')
WINDOW = Path('RotationSolver/UI/MainWindow/MainWindow_List.cs')
STATE = Path('RotationSolver/Updaters/StateUpdater.cs')
HOT_CARRY = Path('RotationSolver/Engine/Helpers/HotCarry.cs')
TARGET_INFO = Path('RotationSolver/Engine/Actions/ActionTargetInfo.cs')
WATCHER = Path('RotationSolver/Engine/Watcher.cs')
PLUGIN = Path('RotationSolver/RotationSolverPlugin.cs')

# Since A1040 the branch is a block: the toggle returns at once, the last resort is chosen against Tetragrammaton, and a
# covering Tetragrammaton goes in its place, ahead of Asylum and Divine Benison.
BENEDICTION_BRANCH = re.compile(r'if\s*\(\s*BenedictionPvE\.CanUse\(out act\)')
THREAT_CALL = re.compile(r'ChooseLastResort\(BenedictionPvE,')
THREAT_TOGGLE = re.compile(r'if\s*\(\s*!BenedictionNeedsThreat\s*\)\s*\{\s*return\s+true;')
COVER_CALL = re.compile(r'ChooseLastResort\(BenedictionPvE,\s*BenedictionPvE\.Target\.Target,\s*TetragrammatonPvE,\s*true\)')
COVER_GOES = re.compile(r'case\s+LastResortChoice\.Cheaper\s+when\s+TetragrammatonPvE\.CanUse\(out act,\s*usedUp:\s*true\)'
                        r'\s*:\s*return\s+true;')
LAST_GOES = re.compile(r'case\s+LastResortChoice\.LastResort\s*:\s*return\s+true;')

# The shared choice (A1045): the shortfall first, then the cover of the cheaper heal, measured and on the same target.
CHOOSE_METHOD = re.compile(r'LastResortChoice\s+ChooseLastResort\s*\(')
CHOOSE_PARTS = (
    ('the shortfall', re.compile(r'LastResortShortfall\(lastResort\)')),
    ('nothing missing as no choice', re.compile(r'shortfall\s*<=\s*0f\s*\)\s*\{\s*return\s+LastResortChoice\.None;')),
    ('the cover of the cheaper heal', re.compile(r'CoveredBy\(lastResort,\s*shortfall,\s*CheaperHealCover\(')),
)
CHEAPER_METHOD = re.compile(r'float\s+CheaperHealCover\s*\(')
CHEAPER_PARTS = (
    ('the same target', re.compile(r'cheaper\.Target\.Target\?\.GameObjectId\s*!=\s*target\.GameObjectId')),
    ('the measured heal', re.compile(r'GetObservedHealPerCast\(cheaper\.ID\)')),
)
# The other three healers (A1045): each last resort is chosen against its cheaper instant heal, which goes in its place.
CHEAPER_JOBS = (
    ('Scholar', Path('RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.cs'), (
        ('Excogitation chosen against Lustrate',
         re.compile(r'switch\s*\(\s*ChooseLastResort\(ExcogitationPvE,\s*ExcogitationPvE\.Target\.Target,\s*LustratePvE,\s*false\)')),
        ('Lustrate going in its place', re.compile(r'case\s+LastResortChoice\.Cheaper\s*:\s*return\s+LustratePvE\.CanUse\(out act\);')),
        ('Excogitation going uncovered', LAST_GOES),
        ('both Excogitation branches asking it', re.compile(r'(?s)ExcogitationAsLastResort\(out act\).*ExcogitationAsLastResort\(out act\)')),
        ('Recitation only for an uncovered Excogitation',
         re.compile(r'ChooseLastResort\(ExcogitationPvE,\s*member,\s*LustratePvE,\s*false\)\s*==\s*LastResortChoice\.LastResort')))),
    ('Sage', Path('RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs'), (
        ('Taurochole chosen against Druochole',
         re.compile(r'switch\s*\(\s*ChooseLastResort\(TaurocholePvE,\s*TaurocholePvE\.Target\.Target,\s*DruocholePvE,\s*false\)')),
        ('Druochole going in its place',
         re.compile(r'case\s+LastResortChoice\.Cheaper\s+when\s+DruocholePvE\.CanUse\(out act\)\s*:\s*return\s+(?:true|KrasisAhead\(DruocholePvE, ref act\));')),
        ('Taurochole going uncovered', LAST_GOES))),
    ('Astrologian', Path('RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.cs'), (
        ('the last charge chosen against Celestial Intersection',
         re.compile(r'switch\s*\(\s*ChooseLastResort\(EssentialDignityPvE,\s*EssentialDignityPvE\.Target\.Target,\s*CelestialIntersectionPvE,\s*true\)')),
        ('Celestial Intersection going in its place',
         re.compile(r'case\s+LastResortChoice\.Cheaper\s+when\s+CelestialIntersectionPvE\.CanUse\(out act,\s*usedUp:\s*true\)'
                    r'\s*:\s*return\s+true;')),
        ('the last charge going uncovered', LAST_GOES),
        ('the GCD heals held for either', re.compile(r'CelestialIntersectionPvE,\s*true\)\s*!=\s*LastResortChoice\.None')))),
)
CUSTOM = Path('RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs')
TOGGLE_DECL = re.compile(r'bool\s+BenedictionNeedsThreat\s*\{\s*get;\s*set;\s*\}\s*=\s*(\w+)')

# The parts of the last-resort question (A1040). Losing any one of them changes the rule silently: without the
# reach of a heal GCD the full heal goes before the smaller heals had their turn; without the measured size every
# announced hit frees it again; without the fallback an unmeasured hit holds it back on no figure at all; without
# the raise window a member under his protection takes it; without the trend damage that announces nothing is
# missed; without the learned underestimates a hit that proved larger keeps holding it back; without every cast on
# screen and the whole deficit for an unlisted area reaching the member, a helper's unlisted wave is skipped and kills a
# member the full heal would have kept (A1077, San d'Oria 13.12.2026).
THREAT_METHOD = re.compile(r'bool\s+LastResortDeficitNow\s*\(')
THREAT_ARMS = (
    ('the reach of a heal GCD', re.compile(r'DefaultGCDRemain\s*\+\s*DefaultGCDTotal')),
    ('the measured size of an area hit', re.compile(r'AreaShareNow\(id,\s*h,\s*out\s+share\)')),
    ('the measured size of an aimed hit', re.compile(
        r'share\s*=\s*TankbusterTable\.PredictedShareOf\(id,\s*member,\s*h,\s*landsIn\)\)\s*>\s*0f')),
    ('the fallback for an unmeasured hit', re.compile(
        r'!measured\s*\|\|[^{]*\{\s*(?:castLandsIn\s*=\s*landsIn;\s*)?deficit\s*=\s*1f;\s*return\s+true;')),
    ('the raise window', re.compile(r'landsIn\s*<=\s*raiseWindowLeft')),
    ('the health trend', re.compile(r'IsNaN\(\s*member\.GetCorrectedTTK\(\)\s*\)')),
    ('the hits learned as underestimated', re.compile(r'LastResortHeal\.IsUnderestimated\(id\)')),
    ('the sum of the measured hits', re.compile(r'total\s*\+=\s*share;')),
    ('the whole deficit under aggro', re.compile(
        r'TargetedPartyMembers\.Contains\(member\.GameObjectId\)\s*\)\s*\{\s*deficit\s*=\s*1f;\s*return\s+true;')),
    ('every hit a hold rests on', re.compile(r'_lastResortRelied\.Add\(\(id,\s*landsIn\)\)')),
    ('every cast on screen', re.compile(r'var\s+casters\s*=\s*CastingEnemies;')),
    ('the loop over every cast on screen', re.compile(
        r'for\s*\(\s*var\s+i\s*=\s*0;\s*i\s*<\s*casters\.Count;\s*i\+\+\s*\)\s*\{\s*var\s+h\s*=\s*casters\[i\];')),
    ('the whole deficit for an unlisted area', re.compile(
        r'!onList\s*&&\s*!aimed\s*&&\s*!OnlyAidsEnemy\(id\)\s*&&\s*AreaCastReaches\(h,\s*act,\s*member\)\s*\)'
        r'\s*\{\s*_lastResortUnlisted\s*=\s*\(id,\s*landsIn\);\s*castLandsIn\s*=\s*landsIn;\s*deficit\s*=\s*1f;'
        r'\s*return\s+true;')),
    ('the unlisted cast forgotten at each question', re.compile(r'_lastResortUnlisted\s*=\s*default;')),
    ('the landing of an unmeasured hit', re.compile(
        r'!measured\s*\|\|[^{]*\{\s*castLandsIn\s*=\s*landsIn;\s*deficit\s*=\s*1f;')),
)
# The reader of the measured size of an aimed hit: a tank by the tankbuster table, everyone else by the aimed-hit table
# (A1815); the other way round every aimed hit would count as unmeasured and free the last resort.
SHARE_OF = re.compile(r'float\s+PredictedShareOf\([^)]*\)\s*=>\s*target\.IsJobCategory\(JobRole\.Tank\)'
                      r'\s*\?\s*PredictedShare\(actionId,\s*target,\s*attacker,\s*horizon\)'
                      r'\s*:\s*PredictedAimedShare\(actionId,\s*target,\s*attacker,\s*horizon\);')
# A1077: what the defences' casters filter would bring back - a helper's unlisted cast left out.
THREAT_ABSENT = (
    ('the filter on the defences\' casters', re.compile(r'IsAreaCastEnemy\s*\(')),
    ('the defences\' casters', re.compile(r'\bAreaCasters\b')),
)
# A1077: a cast that freed the last resort keeps it free until a GCD after its bar ends, within the rule's own reach;
# an action without an area is no hit only where it was seen to aid an enemy and harm no member.
KEEP_METHOD = re.compile(r'bool\s+LastResortDeficit\s*\(')
KEEP_PARTS = (
    ('the question at this frame', re.compile(r'LastResortDeficitNow\(member,\s*raiseWindowLeft,\s*out\s+deficit,\s*horizon,'
                                             r'\s*out\s+var\s+castLandsIn\)')),
    ('only a cast within the rule\'s reach', re.compile(
        r'castLandsIn\s*>=\s*0f\s*&&\s*castLandsIn\s*<=\s*DefaultGCDRemain\s*\+\s*DefaultGCDTotal')),
    ('the freedom until a GCD after the bar', re.compile(r'TimeSpan\.FromSeconds\(\s*castLandsIn\s*\+\s*DefaultGCDTotal\s*\)')),
    ('the kept freedom read', re.compile(
        r'_lastResortCastFreed\.TryGetValue\(member\.GameObjectId,\s*out\s+var\s+kept\)\s*\)\s*\{\s*if\s*\(\s*!member\.IsDead'
        r'\s*&&\s*Environment\.TickCount64\s*<=\s*kept\.Until\s*\)\s*\{\s*deficit\s*=\s*kept\.Deficit;\s*return\s+true;')),
)
AID_METHOD = re.compile(r'bool\s+OnlyAidsEnemy\s*\(')
AID_PARTS = (
    ('the learned aid to an enemy', re.compile(r'HarmfulCasts\.Of\(actionId\)')),
    ('aid without harm', re.compile(
        r'HasFlag\(HarmfulCast\.AidsEnemy\)\s*&&\s*!marks\.HasFlag\(HarmfulCast\.HarmsMember\)')),
)
# The decision passes the raise window and notes a hold on every measured hit it rests on (A1046: the smaller hit may be
# the one that proves larger); the class keeps the window from the status and learns from a hold that left the member
# near death at any frame from the landing to a GCD after it, and from one whose member is dead when the fight ends.
DECIDE_METHOD = re.compile(r'float\s+LastResortShortfall\s*\(')
DECIDE_PARTS = (
    ('the raise window', re.compile(r'LastResortHeal\.RaiseWindowLeft\(member\)')),
    ('the note of a hold on every hit', re.compile(
        r'for\s*\([^)]*relied\.Count[^)]*\)\s*\{\s*LastResortHeal\.NoteHeld\(member,\s*relied\[i\]\.Action,')),
    ('the note of an unlisted cast', re.compile(
        r'DataCenter\.LastResortUnlisted;\s*if\s*\(\s*unlisted\.Action\s*!=\s*0\s*\)\s*\{\s*LastResortHeal\.NoteFreed\(member,')),
)
# The cover must lift above the line, not to it; one that failed counts no more, and the one that holds is noted.
COVER_METHOD = re.compile(r'bool\s+CoveredBy\s*\(')
COVER_PARTS = (
    ('a cover strictly above the shortfall', re.compile(r'cover\s*<=\s*shortfall')),
    ('the covers learned as failed', re.compile(r'LastResortHeal\.CoverFailed\(heal\.ID\)')),
    ('the note of a covered hold', re.compile(r'LastResortHeal\.NoteCovered\(')),
)
LEARN_PARTS = (
    ('the window kept from the status', re.compile(r'HasStatus\(false,\s*StatusID\.Transcendent\)')),
    ('the learning from a hold', re.compile(r'_underestimated\.Add\(hold\.ActionId\)')),
    ('the trace of the learning', re.compile(r'last-resort heal hold underestimated')),
    ('the learning from a covered hold', re.compile(r'_coverFailed\.Add\(hold\.HealId\)')),
    ('the scoring when the fight ends', re.compile(
        r'var\s+ended\s*=\s*!DataCenter\.InCombat;\s*ScoreHolds\(now,\s*party,\s*ended\);\s*if\s*\(\s*ended\s*\)\s*\{\s*_holds\.Clear\(\);')),
    ('every frame from the landing', re.compile(r'if\s*\(\s*now\s*<\s*hold\.LandsAt\s*\)\s*\{\s*continue;')),
    ('the trace of a freed heal', re.compile(r'last-resort heal freed: ')),
    # What the hold led to, not where the member is heading: the critical class reads the forecast and failed holds on
    # members at 65 to 100 % of their health, after which the cheaper heal counted no more in the area (A1568).
    ('the verdict on the health as it stands', re.compile(
        r'!member\.IsDead\s*&&\s*\(\s*ended\s*\|\|\s*!member\.StandsNearDeath\(\)\s*\)')),
)
VERDICT_METHOD = re.compile(r'bool\s+StandsNearDeath\s*\(')
VERDICT_PARTS = (
    ('an invulnerability as safe', re.compile(r'IsUnprotectedForHealing\(\)')),
    ('the health after the reported damage', re.compile(r'GetReportedEffectiveHpPercent\(\)\s*<=\s*Service\.Config\.HealthForDyingTanks')),
)
VERDICT_ABSENT = re.compile(r'Forecast|IsInCriticalClass')
LEARN_UPDATE = re.compile(r'LastResortHeal\.Update\(\)')

# The heal over time left alone (A1041, concept 07). Each condition keeps a member in danger from being left: without the
# heal over time nothing heals him; without the aggro a tank under the boss is left; without the hit and the fall within a
# server tick a member losing health to damage nobody announced is left; without the announced damage a raidwide meets him
# half full; without the floor a member is left lower than an unannounced hit here already reached; without the Doom check
# a member who needs full health is left; without the PvP exclusion it decides where the concept does not carry it;
# without the learning a failure repeats in every pull.
HOT_METHOD = re.compile(r'bool\s+CarriesOutOfDanger\s*\(')
HOT_PARTS = (
    ('its option', re.compile(r'Service\.Config\.HotOutOfDanger')),
    ('the fight', re.compile(r'!DataCenter\.InCombat')),
    ('the PvP exclusion', re.compile(r'DataCenter\.IsPvP')),
    ('the learning', re.compile(r'\|\|\s*_off\b')),
    ('the floor', re.compile(r'GetHealthRatio\(\)\s*>\s*Floor\(')),
    ('the heal over time', re.compile(r'HealOverTimeLeft\(\)\s*>\s*0f')),
    ('the Doom check', re.compile(r'!member\.DoomNeedHealing\(\)')),
    ('the aggro', re.compile(r'!DataCenter\.TargetedPartyMembers\.Contains\(id\)')),
    ('the hit within a tick', re.compile(r'!HitWithinTick\(id\)')),
    ('the fall within a tick', re.compile(r'!FellWithinTick\(id,\s*member\.CurrentHp\)')),
    ('the announced damage within two heal GCDs',
     re.compile(r'!DataCenter\.LastResortDeficit\([^;]*DataCenter\.DefaultGCDRemain\s*\+\s*DataCenter\.DefaultGCDTotal'
                r'\s*\+\s*DataCenter\.DefaultGCDTotal\)')),
)
# What the parts read has to be measured: the floor stays out of reach until a hit on an unattacked member was seen -
# a hit on a member an enemy attacks says nothing about what reaches the others -, such a hit raises it, a new area
# starts it anew; a member without a course yet counts as falling.
HOT_MEASURE = (
    ('the floor out of reach before a hit on an unattacked member',
     re.compile(r'_anyUnattackedHit\s*\?\s*Service\.Config\.HealthForDyingTanks\s*\+\s*largest\s*:\s*'
                r'float\.PositiveInfinity')),
    ('the floor raised by a hit on an unattacked member',
     re.compile(r'if\s*\(\s*!attacked\s*\)\s*\{\s*_anyUnattackedHit\s*=\s*true;\s*_largestUnattacked\s*=\s*'
                r'MathF\.Max\(\s*_largestUnattacked\s*,\s*sum\s*\)\s*;')),
    ('the hits of one tick summed', re.compile(r'var\s+sum\s*=\s*sameTick\s*\?\s*hit\.Sum\s*\+\s*share\s*:\s*share;')),
    ('the floor reset with the area', re.compile(r'_largestUnattacked\s*=\s*0f;\s*_anyUnattackedHit\s*=\s*false;')),
    ('a member without a course counting as falling',
     re.compile(r'if\s*\(\s*!_course\.TryGetValue\(id,\s*out\s+var\s+course\)\s*\)\s*\{\s*return\s+true;')),
)
HOT_MEASURED = re.compile(r'_anyUnattackedHit\s*=\s*true')
# Asked only below the threshold and noted there: the watch and the trace count a heal really held back (code review of
# 10.12.2026; concept 07, "Lernen im Spiel").
HOT_SINGLE = re.compile(r'if\s*\(\s*h\s*>=\s*threshold\s*\)\s*\{\s*return\s+false;\s*\}(?:\s*//[^\n]*)*'
                        r'\s*if\s*\(\s*leaveToHot\s*&&\s*HotCarry\.CarriesOutOfDanger\(target\)\s*\)\s*\{\s*'
                        r'HotCarry\.NoteLeftAlone\(target\);\s*return\s+false;')
# The player's own single heal flags under "Only heal yourself as a non-healer" leave him alone as well (concept 07,
# "Ohne Gefahr trägt der HoT").
HOT_SELF = re.compile(r'\|\|\s*h\s*>=\s*threshold\s*\)\s*\{\s*return\s+false;\s*\}(?:\s*//[^\n]*)*'
                      r'\s*if\s*\(\s*HotCarry\.CarriesOutOfDanger\(Player\.Object\)\s*\)\s*\{\s*'
                      r'HotCarry\.NoteLeftAlone\(Player\.Object\);\s*return\s+false;')
HOT_AREA = re.compile(r'&&\s*AnyBelowNotCarried\(threshold,\s*instant\)')
HOT_AREA_COUNT = re.compile(r'Below\(member,\s*threshold,\s*instant\)\s*&&\s*!HotCarry\.CarriesOutOfDanger\(member\)')
HOT_AREA_BELOW = re.compile(r'bool\s+Below\([^)]*\)\s*\{[^}]*GetForecastHealthRatio\(instant\)\s*<\s*threshold')
HOT_AREA_NOTE = re.compile(r'if\s*\(\s*Below\(member,\s*threshold,\s*instant\)\s*\)\s*\{\s*HotCarry\.NoteLeftAlone\(member\);')
# The decision itself notes nothing: it is asked by the target choice too, which holds no heal back.
HOT_DECIDE = re.compile(r'bool\s+Decide\s*\(')
HOT_NOTE = re.compile(r'void\s+NoteLeftAlone\s*\(')
# The cast stop names the single heal threshold in its text: a member left alone still counts there.
HOT_CAST_STOP = re.compile(r'NeedsSingleHealSpell\([^)]*\)\s*\{[^}]*leaveToHot:\s*false\s*[,)]')
HOT_DECL = re.compile(r'bool\s+HotOutOfDanger\s*\{\s*get;\s*set;\s*\}\s*=\s*(\w+)')
# The target choice with the need filter agrees with the flag, except in the filler heal (its own threshold, concept 07).
HOT_TARGETS = (
    ('the heal target filter', re.compile(r'IBaseAction\.HealRatioOverride\s*!=\s*null\s*\|\|\s*'
                                          r'!HotCarry\.CarriesOutOfDanger\(o\)')),
    ('the self-centred area heal', re.compile(r'IBaseAction\.HealRatioOverride\s*!=\s*null\s*\|\|\s*'
                                              r'!HotCarry\.CarriesOutOfDanger\(member\)')),
)
HOT_HIT = re.compile(r'HotCarry\.NoteHit\(effect\.TargetID,[^;]*DataCenter\.TargetedPartyMembers\.Contains\(effect\.TargetID\)\)')
HOT_LEARN = (
    ('the failure turning it off', re.compile(r'_off\s*=\s*true;')),
    ('the failure on death or a fall into the critical class',
     re.compile(r'member\.IsDead\s*\|\|\s*\(\s*member\.IsInCriticalClass\(\)\s*&&\s*ratio\s*<\s*leftAt\s*\)')),
    ('the watch until the single heal threshold', re.compile(r'ratio\s*>=\s*Service\.Config\.HealthSingleSpell')),
    ('the watch ended unscored with the fight', re.compile(r'if\s*\(\s*!DataCenter\.InCombat\s*\)\s*\{[^}]*_watched\.Clear\(\);')),
    ('the trace of the failure', re.compile(r'off in this area')),
    ('the trace of a member left alone', re.compile(r'heal over time left alone: \{member\.Name\.TextValue\} at')),
)
HOT_WIRED = (
    ('the frame update', re.compile(r'HotCarry\.Update\(\)')),
    ('the clearing out of a party', re.compile(r'HotCarry\.Clear\(\)')),
)
HOT_AREA_WIRED = re.compile(r'HotCarry\.AreaChanged\(\)')

# The set has to be filled, or the heal target choice (class 2, concept 07) answers "nobody is being aimed at"
# forever - a silent null result that looks exactly like a safe party. Both sources are required: the attack target is
# aggro, the cast target is what is about to land, and a boss beating on the tank while casting at
# a caster is the case that separates them.
SET_FILL = re.compile(r'DataCenter\.TargetedPartyMembers\s*=')
SET_SOURCES = (
    ('the attack target', re.compile(r'hostile\.TargetObjectId')),
    ('the cast target', re.compile(r'hostile\.CastTargetObjectId')),
)
# And it has to be cleared where the rest of the frame state is, or it names whoever was last under
# fire for as long as the party stays out of combat.
SET_CLEAR = re.compile(r'DataCenter\.TargetedPartyMembers\.Clear\(\)')

# The other rule in this file that must not decide on an invented number. The bound on the
# Sanctus hold is that the incoming damage must stay manageable: the measured question "does anyone
# actually fall inside the GCD this costs". Without that call only a set enemy-output figure decides,
# and the optional ceiling must stay off by default for the same reason.

# Third decision of the same kind, in DataCenter: whether an incoming area cast is worth its
# mitigation cooldown. It hangs on a measured share rather than on a set figure, and its fallback for
# an action nothing has been measured on must stay "mitigate" - that fallback is the only thing
# keeping 850 shipped entries from losing their mitigation the moment this ships.
AREA_WORTH_METHOD = re.compile(r'bool\s+AreaCastIsWorthMitigating\s*\(')
# Since A441 the decision passes the caster and reads the share through DataCenter.AreaShareNow, which scales the
# stored unmitigated figure by the mitigation standing when the cast lands, since A1398 through
# DataCenter.AnnouncedShareOf, which adds what other casts take with it; all three forms are accepted.
AREA_WORTH_CALL = re.compile(r'AreaCastIsWorthMitigating\(act\.RowId(?:,\s*h)?\)')
AREA_UNRATED_FALLBACK = re.compile(
    r'(?:TryGetValue\(actionId,\s*out\s+var\s+share\)|(?:AreaShareNow|AnnouncedShareOf)\(actionId,\s*\w+,\s*out\s+var\s+share\))'
    r'.{0,80}?return\s+true;', re.DOTALL)
AREA_HEAL_THRESHOLD = re.compile(r'Service\.Config\.HealthAreaSpell')
# Since A301 the size rule is its own method, asked by the cast path and by the BossModReborn path alike;
# the threshold is then checked where the rule is.
AREA_SIZE_RULE_METHOD = re.compile(r'bool\s+AreaShareCallsForMitigation\s*\(')
AREA_SIZE_RULE_CALL = re.compile(r'AreaShareCallsForMitigation\(share(?:,\s*AreaHitHorizon\(actionId,\s*caster\))?\)')
# Since A1376 a barrier comes off the share in the first stage. Only the smallest in the party that outlasts the hit may:
# the player's own, or the largest, would withhold the mitigation from a member standing without one.
AREA_FIRST_STAGE = re.compile(r'\(share\s*-\s*([^)]*\)?)\s*>=\s*LargeShieldShare')
AREA_LEAST_BARRIER = re.compile(r'float\s+LeastBarrierAt\s*\(')
AREA_LEAST_BARRIER_MIN = re.compile(r'Math\.Min\(\w+,\s*TankbusterForecast\.BarrierAt\(member,\s*horizon,')
AREA_DYING_THRESHOLD = re.compile(r'HealthForDyingTanks')
AREA_TOGGLE_DECL = re.compile(
    r'bool\s+SkipMitigationForSmallAreaCasts\s*\{\s*get;\s*set;\s*\}\s*=\s*(\w+)')

# And the probe, which this domain requires rather than merely benefits from: whether a rule that
# only ever fires in combat fires at all cannot be settled by reading it. The gap is real and was hit
# once already - an earlier draft compared against 0.15 and could never have fired, and that was
# caught by thinking it through, not by any measurement. Both halves are needed: the decision has to
# record that it withheld a mitigation, and something has to show it. Either half alone leaves the
# effect unobservable, and nothing fails when one is lost.
AREA_PROBE_WRITE = re.compile(r'AreaMitigationSkipped\[actionId\]\s*=')
AREA_PROBE_NOTE = re.compile(r'\bNoteMitigationSkipped\(actionId,')
AREA_PROBE_HELPER = re.compile(r'void\s+NoteMitigationSkipped\s*\(')
AREA_PROBE_READ = re.compile(r'DataCenter\.AreaMitigationSkipped')

HOLD_METHOD = re.compile(r'bool\s+ShouldHoldHolyWhilePackSlowed\s*\(')
HOLD_MEASURED = re.compile(r'ObjectHelper\.AnyPartyMemberFallingWithinHealWindow\(\)')
OUTPUT_CAP_DECL = re.compile(r'int\s+HoldHolyMaxHostileOutput\s*\{\s*get;\s*set;\s*\}\s*=\s*(\d+)')


def body_of(text, pattern):
    """The source of one method, so a match elsewhere in the file cannot stand in."""
    start = pattern.search(text)
    if start is None:
        return None
    i = text.index('{', start.end())
    depth = 0
    for j in range(i, len(text)):
        if text[j] == '{':
            depth += 1
        elif text[j] == '}':
            depth -= 1
            if depth == 0:
                return text[i:j + 1]
    return None


def check_branch(text):
    """The Benediction branch must ask the danger question, behind its toggle."""
    branch = BENEDICTION_BRANCH.search(text)
    if branch is None:
        return ['the Benediction branch was not found - renamed or removed']

    condition = body_of(text[branch.start():], BENEDICTION_BRANCH) or ''
    problems = []
    if THREAT_CALL.search(condition) is None:
        problems.append('Benediction no longer asks whether the target is in danger: a player who '
                        'was just raised takes the once-per-cooldown full heal')
    else:
        if THREAT_TOGGLE.search(condition) is None:
            problems.append('the danger condition is no longer behind BenedictionNeedsThreat - it '
                            'cannot be turned off any more')
        cover = COVER_CALL.search(condition)
        if cover is None:
            problems.append('Benediction no longer asks whether Tetragrammaton covers the shortfall: it is the first '
                            'choice again')
        elif COVER_GOES.search(condition[cover.end():]) is None:
            problems.append('a covering Tetragrammaton no longer goes in place of Benediction: Asylum or Divine Benison '
                            'can take the turn and the cover lands after the hit')
        if LAST_GOES.search(condition) is None:
            problems.append('Benediction no longer goes where nothing cheaper covers: the last resort is gone')

    decl = TOGGLE_DECL.search(text)
    if decl is None:
        problems.append('BenedictionNeedsThreat is not declared')
    elif decl.group(1) != 'true':
        problems.append('BenedictionNeedsThreat no longer defaults to true, so the reported '
                        'behaviour is back for anyone who does not change a setting')
    return problems


def check_hold_bound(text):
    """The Sanctus hold's bound has to be the measured one, not the invented number."""
    body = body_of(text, HOLD_METHOD)
    if body is None:
        return ['ShouldHoldHolyWhilePackSlowed not found - renamed or removed']

    problems = []
    if HOLD_MEASURED.search(body) is None:
        problems.append('the hold no longer asks whether anyone is actually falling: its bound is '
                        'back to a set number of enemies, which a pull the healing keeps up with '
                        'trips for no reason')

    decl = OUTPUT_CAP_DECL.search(text)
    if decl is None:
        problems.append('HoldHolyMaxHostileOutput is not declared')
    elif decl.group(1) != '0':
        problems.append('HoldHolyMaxHostileOutput no longer defaults to 0, so an unmeasured output '
                        'figure decides again')
    return problems


def check_area_worth(text):
    """The area-cast decision must read a measurement and fall back to today's behaviour."""
    problems = []
    if AREA_WORTH_CALL.search(text) is None:
        problems.append('IsHostileCastingArea no longer asks whether the cast is worth mitigating: '
                        'every learned action raises party mitigation again, however small')

    body = body_of(text, AREA_WORTH_METHOD)
    if body is None:
        problems.append('AreaCastIsWorthMitigating not found - renamed or removed')
        return problems

    if AREA_UNRATED_FALLBACK.search(body) is None:
        problems.append('an unrated action no longer falls back to mitigating: the shipped entries '
                        'lose their mitigation until each one has been measured')
    rule = body
    if AREA_SIZE_RULE_CALL.search(body) is not None:
        rule = body_of(text, AREA_SIZE_RULE_METHOD)
        if rule is None:
            problems.append('AreaShareCallsForMitigation is called but not found')
            return problems
    first = AREA_FIRST_STAGE.search(rule)
    if first is not None and (first.group(1) != 'LeastBarrierAt(horizon)' or AREA_LEAST_BARRIER_MIN.search(
            body_of(text, AREA_LEAST_BARRIER) or '') is None):
        problems.append('the first stage takes a barrier off the share that is not the smallest in the party: a '
                        'member without one loses the mitigation')
    if AREA_HEAL_THRESHOLD.search(rule) is None:
        problems.append('the comparison no longer uses the area healing threshold')
    if AREA_DYING_THRESHOLD.search(rule) is not None:
        problems.append('the comparison is back on HealthForDyingTanks, which practically never '
                        'fires - a thirty percent hit leaves a full player at seventy')
    # Every "do not mitigate" records itself, in place or through NoteMitigationSkipped, whose body is then read: one
    # record somewhere in the method does not cover a second branch that withholds.
    helper = body_of(text, AREA_PROBE_HELPER) or ''
    note_writes = AREA_PROBE_WRITE.search(helper) is not None
    withheld = body.split('return false;')[:-1]
    if not withheld or not all(
            AREA_PROBE_WRITE.search(part) or (note_writes and AREA_PROBE_NOTE.search(part)) for part in withheld):
        problems.append('the decision no longer records that it withheld a mitigation: whether the '
                        'rule ever fires becomes unobservable in play')

    return problems


def check_area_probe(text):
    """Something has to show the withheld mitigations, or recording them changes nothing."""
    if AREA_PROBE_READ.search(text) is None:
        return ['nothing reads DataCenter.AreaMitigationSkipped any more: the withheld mitigations '
                'are recorded and never shown, so the effect is as unknown as before it shipped']
    return []


def check_area_toggle(text):
    """The toggle is declared in Configs.cs, away from the method it guards."""
    decl = AREA_TOGGLE_DECL.search(text)
    if decl is None:
        return ['SkipMitigationForSmallAreaCasts is not declared']
    if decl.group(1) != 'true':
        return ['SkipMitigationForSmallAreaCasts no longer defaults to true, so every learned '
                'action raises party mitigation again for anyone who does not change a setting']
    return []


def check_threat(text):
    """Every part of the last-resort question has to be there."""
    body = body_of(text, THREAT_METHOD)
    if body is None:
        return ['LastResortDeficit not found - renamed or removed']

    problems = []
    for name, pattern in THREAT_ARMS:
        if pattern.search(body) is None:
            problems.append('LastResortDeficit no longer reads %s' % name)
    for name, pattern in THREAT_ABSENT:
        if pattern.search(body) is not None:
            problems.append('LastResortDeficit reads %s again' % name)
    keep = body_of(text, KEEP_METHOD)
    if keep is None:
        problems.append('LastResortDeficit (the kept freedom) not found - renamed or removed')
    else:
        problems += ['LastResortDeficit no longer keeps %s' % name for name, pattern in KEEP_PARTS if pattern.search(keep) is None]
    aid = body_of(text, AID_METHOD)
    if aid is None:
        problems.append('OnlyAidsEnemy not found - renamed or removed')
    else:
        problems += ['OnlyAidsEnemy no longer reads %s' % name for name, pattern in AID_PARTS if pattern.search(aid) is None]
    return problems


def check_share_of(text):
    """The one reader of an aimed hit's measured size asks the table of what the target is."""
    return [] if SHARE_OF.search(text) else [
        'TankbusterTable.PredictedShareOf no longer asks the tankbuster table for a tank and the aimed-hit table for everyone else']


def check_decision(text):
    """The decision passes the raise window and notes its holds."""
    body = body_of(text, DECIDE_METHOD)
    if body is None:
        return ['LastResortShortfall not found - renamed or removed']
    return ['LastResortShortfall no longer passes %s' % name
            for name, pattern in DECIDE_PARTS if pattern.search(body) is None]


def check_choose(text):
    """The shared choice asks the shortfall, then the measured cover of the cheaper heal on the same target."""
    choose = body_of(text, CHOOSE_METHOD)
    cheaper = body_of(text, CHEAPER_METHOD)
    if choose is None or cheaper is None:
        return ['ChooseLastResort or CheaperHealCover not found - renamed or removed']
    problems = ['ChooseLastResort no longer reads %s' % name for name, pattern in CHOOSE_PARTS if pattern.search(choose) is None]
    problems += ['CheaperHealCover no longer reads %s' % name for name, pattern in CHEAPER_PARTS
                 if pattern.search(cheaper) is None]
    return problems


def check_cheaper_job(job, parts, text):
    """One healer's last resort is chosen against his cheaper instant heal, which goes in its place."""
    return ['%s: no longer has %s - the most expensive heal is the first choice again' % (job, name)
            for name, pattern in parts if pattern.search(text) is None]


def check_cover(text):
    """The cheaper heal holds the last resort back only above the line, unless it failed in the area, and notes it."""
    body = body_of(text, COVER_METHOD)
    if body is None:
        return ['CoveredBy not found - renamed or removed']
    return ['CoveredBy no longer has %s' % name for name, pattern in COVER_PARTS if pattern.search(body) is None]


def check_learning(text):
    """The class keeps the raise window and learns from a hold that left the member near death."""
    return ['LastResortHeal no longer has %s' % name for name, pattern in LEARN_PARTS if pattern.search(text) is None]


def check_verdict(text):
    """The line a hold is judged by: near death as the member stands, without the forecast."""
    body = body_of(text, VERDICT_METHOD)
    if body is None:
        return ['ObjectHelper.StandsNearDeath not found - renamed or removed']
    problems = ['StandsNearDeath no longer reads %s' % name for name, pattern in VERDICT_PARTS if pattern.search(body) is None]
    if VERDICT_ABSENT.search(body):
        problems.append('StandsNearDeath reads the forecast: a member at full health fails a hold')
    return problems


def check_learning_update(text):
    """The class is updated once per frame, or its window and its learning never run."""
    if LEARN_UPDATE.search(text) is None:
        return ['nothing calls LastResortHeal.Update: no raise window is ever kept and no hold is ever scored']
    return []


def check_hot(text):
    """Every condition of the heal over time left alone, and what they read is measured."""
    body = body_of(text, HOT_METHOD)
    if body is None:
        return ['HotCarry.CarriesOutOfDanger not found - renamed or removed']
    problems = ['CarriesOutOfDanger no longer reads %s' % name for name, pattern in HOT_PARTS
                if pattern.search(body) is None]
    problems += ['HotCarry no longer has %s' % name for name, pattern in HOT_MEASURE if pattern.search(text) is None]
    if len(HOT_MEASURED.findall(text)) != 1:
        problems.append('HotCarry counts a hit as measured outside the unattacked branch: a hit on the tank alone '
                        'puts the floor on the dying threshold')
    return problems


def check_hot_readers(text):
    """Its readers in the heal flags, and the cast stop that does not read it."""
    problems = []
    if HOT_SINGLE.search(text) is None:
        problems.append('the single heal thresholds no longer ask CarriesOutOfDanger: the rule decides nothing')
    if HOT_SELF.search(text) is None:
        problems.append('the own single heal thresholds no longer ask CarriesOutOfDanger below the threshold: a '
                        'non-healer heals himself while a heal over time carries him')
    if HOT_AREA.search(text) is None:
        problems.append('the area heal threshold no longer asks for a member not left to his heal over time')
    if HOT_AREA_COUNT.search(text) is None or HOT_AREA_BELOW.search(text) is None:
        problems.append('the member below the area threshold is no longer asked whether he is left to his heal over time')
    if HOT_AREA_NOTE.search(text) is None:
        problems.append('the members an area heal is held back for are no longer noted: the watch misses them')
    if HOT_CAST_STOP.search(text) is None:
        problems.append('the cast stop no longer passes leaveToHot: false: a member left alone stops a heal his '
                        'threshold text names')
    return problems


def check_hot_targets(text):
    problems = ['%s no longer leaves a member to his heal over time outside the filler heal: flag and target disagree'
                % name for name, pattern in HOT_TARGETS if pattern.search(text) is None]
    if 'HotCarry.NoteLeftAlone' in text:
        problems.append('the target choice notes a member left alone: it holds no heal back, the watch counts in vain')
    return problems


def check_hot_hit(text):
    if HOT_HIT.search(text) is None:
        return ['the effect handler no longer notes enemy hits on members for HotCarry: the floor stays unmeasured and '
                'a hit does not end the rule']
    return []


def check_hot_area(text):
    if HOT_AREA_WIRED.search(text) is None:
        return ['nothing calls HotCarry.AreaChanged: a failure and a floor from one area hold in the next']
    return []


def check_hot_option(text):
    decl = HOT_DECL.search(text)
    if decl is None:
        return ['HotOutOfDanger is not declared']
    if decl.group(1) != 'true':
        return ['HotOutOfDanger no longer defaults to true: the new rule is not tested']
    return []


def check_hot_learning(text):
    note = body_of(text, HOT_NOTE)
    if note is None:
        return ['HotCarry.NoteLeftAlone not found - the watch and the trace of a member left alone are gone']
    problems = ['HotCarry no longer has %s' % name for name, pattern in HOT_LEARN if pattern.search(text) is None]
    if '_watched[' not in note or 'heal over time left alone: {member.Name.TextValue} at' not in note:
        problems.append('NoteLeftAlone no longer watches and notes the member left alone')
    decide = body_of(text, HOT_DECIDE) or ''
    if '_watched' in decide or 'DefenseTrace' in decide:
        problems.append('the decision watches or notes by itself: a member the target choice asks about counts as left alone')
    return problems


def check_hot_wired(text):
    return ['nothing calls %s of HotCarry' % name for name, pattern in HOT_WIRED if pattern.search(text) is None]


def check_targets(text):
    """The set has to be filled from both target sources, and cleared with the rest of the state."""
    problems = []
    if SET_FILL.search(text) is None:
        problems.append('nothing fills DataCenter.TargetedPartyMembers: the first arm answers '
                        '"nobody is being aimed at" for the whole fight')
        return problems

    for name, pattern in SET_SOURCES:
        if pattern.search(text) is None:
            problems.append('the set no longer reads %s, so a member threatened only that way '
                            'reads as safe' % name)

    if SET_CLEAR.search(text) is None:
        problems.append('the set is never cleared on the no-targets path: it keeps naming whoever '
                        'was last under fire after the fight ends')
    return problems


def self_test():
    good_branch = '''
        public bool BenedictionNeedsThreat { get; set; } = true;

        if (BenedictionPvE.CanUse(out act) &&
            BenedictionPvE.Target.Target.GetForecastHealthRatio(true) < BenedictionHeal)
        {
            if (!BenedictionNeedsThreat)
            {
                return true;
            }

            switch (ChooseLastResort(BenedictionPvE, BenedictionPvE.Target.Target, TetragrammatonPvE, true))
            {
                case LastResortChoice.LastResort:
                    return true;
                case LastResortChoice.Cheaper when TetragrammatonPvE.CanUse(out act, usedUp: true):
                    return true;
            }
        }

        if (TetragrammatonPvE.CanUse(out act, usedUp: true))
        {
            return true;
        }
    '''
    if check_branch(good_branch):
        raise AssertionError('the guarded branch was rejected: %s' % check_branch(good_branch))

    unguarded = good_branch.replace('switch (ChooseLastResort(BenedictionPvE, BenedictionPvE.Target.Target, TetragrammatonPvE, true))',
                                    'switch (LastResortChoice.LastResort)')
    if not any('no longer asks whether the target is in danger' in p
               for p in check_branch(unguarded)):
        raise AssertionError('an unguarded Benediction branch went unnoticed')

    not_toggleable = good_branch.replace('if (!BenedictionNeedsThreat)', 'if (false)')
    if not any('no longer behind BenedictionNeedsThreat' in p
               for p in check_branch(not_toggleable)):
        raise AssertionError('a danger condition without its toggle went unnoticed')

    uncovered = good_branch.replace('TetragrammatonPvE, true))', 'AsylumPvE, true))')
    if not any('covers the shortfall' in p for p in check_branch(uncovered)):
        raise AssertionError('Benediction without the cover question went unnoticed')

    # The Tetragrammaton further down must not stand in for the one inside the branch.
    inner = ('                case LastResortChoice.Cheaper when TetragrammatonPvE.CanUse(out act, usedUp: true):\n'
             '                    return true;\n')
    cover_late = good_branch.replace(inner, '')
    if cover_late == good_branch or not any('goes in place of Benediction' in p for p in check_branch(cover_late)):
        raise AssertionError('a covering Tetragrammaton left to its later turn went unnoticed')
    no_last = good_branch.replace('case LastResortChoice.LastResort:\n                    return true;\n', '')
    if no_last == good_branch or not any('the last resort is gone' in p for p in check_branch(no_last)):
        raise AssertionError('Benediction never going went unnoticed')

    good_choose = '''
        internal static LastResortChoice ChooseLastResort(IBaseAction lastResort, IBattleChara? target, IBaseAction cheaper,
            bool cheaperUsedUp)
        {
            var shortfall = target.LastResortShortfall(lastResort);
            if (shortfall <= 0f)
            {
                return LastResortChoice.None;
            }

            return target.CoveredBy(lastResort, shortfall, CheaperHealCover(cheaper, target, cheaperUsedUp))
                ? LastResortChoice.Cheaper : LastResortChoice.LastResort;
        }
        private static float CheaperHealCover(IBaseAction cheaper, IBattleChara target, bool usedUp)
        {
            if (cheaper.Target.Target?.GameObjectId != target.GameObjectId) { return 0f; }
            return DataCenter.GetObservedHealPerCast(cheaper.ID) / target.MaxHp;
        }
    '''
    if check_choose(good_choose):
        raise AssertionError('the intact shared choice was rejected: %s' % check_choose(good_choose))
    for name, old, new in (('the shortfall', 'LastResortShortfall(lastResort)', 'LastResortShortfall(cheaper)'),
                           ('nothing missing as no choice', 'return LastResortChoice.None;', 'return LastResortChoice.LastResort;'),
                           ('the cover of the cheaper heal', 'CheaperHealCover(cheaper, target, cheaperUsedUp)', '1f'),
                           ('the same target', '!= target.GameObjectId', '== 0'),
                           ('the measured heal', 'GetObservedHealPerCast(cheaper.ID)', 'target.MaxHp'),
                           ('not found', 'float CheaperHealCover(', 'float Other(')):
        if not any(name in p for p in check_choose(good_choose.replace(old, new))):
            raise AssertionError('a shared choice without %s went unnoticed' % name)

    good_jobs = {
        'Scholar': '''
            if (HasRecitation && ExcogitationAsLastResort(out act)) { return true; }
            if (!HasRecitation && ExcogitationAsLastResort(out act)) { return true; }
            || ChooseLastResort(ExcogitationPvE, member, LustratePvE, false) == LastResortChoice.LastResort))
            switch (ChooseLastResort(ExcogitationPvE, ExcogitationPvE.Target.Target, LustratePvE, false))
            {
                case LastResortChoice.LastResort:
                    return true;
                case LastResortChoice.Cheaper:
                    return LustratePvE.CanUse(out act);
            }''',
        'Sage': '''
            switch (ChooseLastResort(TaurocholePvE, TaurocholePvE.Target.Target, DruocholePvE, false))
            {
                case LastResortChoice.LastResort:
                    return true;
                case LastResortChoice.Cheaper when DruocholePvE.CanUse(out act):
                    return KrasisAhead(DruocholePvE, ref act);
            }''',
        'Astrologian': '''
            switch (ChooseLastResort(EssentialDignityPvE, EssentialDignityPvE.Target.Target, CelestialIntersectionPvE, true))
            {
                case LastResortChoice.LastResort:
                    return true;
                case LastResortChoice.Cheaper when CelestialIntersectionPvE.CanUse(out act, usedUp: true):
                    return true;
            }
            || ChooseLastResort(EssentialDignityPvE, EssentialDignityPvE.Target.Target, CelestialIntersectionPvE, true)
                != LastResortChoice.None);''',
    }
    breaks = {
        'Scholar': (('Excogitation chosen against Lustrate', 'Target.Target, LustratePvE', 'Target.Target, AdloquiumPvE'),
                    ('Lustrate going in its place', 'return LustratePvE.CanUse(out act);', 'return false;'),
                    ('Excogitation going uncovered', 'case LastResortChoice.LastResort:\n                    return true;', ''),
                    ('both Excogitation branches', 'if (!HasRecitation && ExcogitationAsLastResort(out act))', 'if (!HasRecitation)'),
                    ('Recitation only for an uncovered', '== LastResortChoice.LastResort))', '!= LastResortChoice.None))')),
        'Sage': (('Taurochole chosen against Druochole', 'DruocholePvE, false))', 'KardiaPvE, false))'),
                 ('Druochole going in its place', 'when DruocholePvE.CanUse(out act):', 'when false:'),
                 ('Druochole going in its place', 'KrasisAhead(DruocholePvE, ref act)', 'KrasisAhead(TaurocholePvE, ref act)'),
                 ('Druochole going in its place', 'KrasisAhead(DruocholePvE, ref act)', 'false'),
                 ('Taurochole going uncovered', 'case LastResortChoice.LastResort:\n                    return true;', '')),
        'Astrologian': (('the last charge chosen against Celestial Intersection', 'Target.Target, CelestialIntersectionPvE, true))\n',
                         'Target.Target, BeneficPvE, true))\n'),
                        ('Celestial Intersection going in its place', 'when CelestialIntersectionPvE.CanUse', 'when BeneficPvE.CanUse'),
                        ('the last charge going uncovered', 'case LastResortChoice.LastResort:\n                    return true;', ''),
                        ('the GCD heals held for either', '!= LastResortChoice.None', '== LastResortChoice.LastResort')),
    }
    plain = good_jobs['Sage'].replace('KrasisAhead(DruocholePvE, ref act)', 'true')
    if check_cheaper_job('Sage', dict((j, p) for j, _, p in CHEAPER_JOBS)['Sage'], plain):
        raise AssertionError('Druochole returned without Krasis ahead of it was rejected')
    for job, path, parts in CHEAPER_JOBS:
        good = good_jobs[job]
        if check_cheaper_job(job, parts, good):
            raise AssertionError('the intact %s paths were rejected: %s' % (job, check_cheaper_job(job, parts, good)))
        for name, old, new in breaks[job]:
            broken = good.replace(old, new)
            if broken == good:
                raise AssertionError('the self-test case for %s (%s) changed nothing' % (name, job))
            if not any(name in p for p in check_cheaper_job(job, parts, broken)):
                raise AssertionError('%s without %s went unnoticed' % (job, name))

    off_by_default = good_branch.replace(
        'BenedictionNeedsThreat { get; set; } = true;',
        'BenedictionNeedsThreat { get; set; } = false;')
    if not any('no longer defaults to true' in p for p in check_branch(off_by_default)):
        raise AssertionError('a toggle flipped to off by default went unnoticed')

    good_hold = '''
        public int HoldHolyMaxHostileOutput { get; set; } = 0;

        private bool ShouldHoldHolyWhilePackSlowed()
        {
            if (ObjectHelper.AnyPartyMemberFallingWithinHealWindow()) { return false; }
            if (HoldHolyMaxHostileOutput > 0) { }
            return true;
        }
    '''
    if check_hold_bound(good_hold):
        raise AssertionError('the measured bound was rejected: %s' % check_hold_bound(good_hold))
    if not any('no longer asks whether anyone is actually falling' in p for p in check_hold_bound(
            good_hold.replace(
                'if (ObjectHelper.AnyPartyMemberFallingWithinHealWindow()) { return false; }', ''))):
        raise AssertionError('a hold back on the invented number went unnoticed')
    if not any('no longer defaults to 0' in p for p in check_hold_bound(
            good_hold.replace('HoldHolyMaxHostileOutput { get; set; } = 0;',
                              'HoldHolyMaxHostileOutput { get; set; } = 600;'))):
        raise AssertionError('an output cap switched back on by default went unnoticed')

    good_area = '''
        public bool SkipMitigationForSmallAreaCasts { get; set; } = true;

        return OtherConfiguration.HostileCastingArea.Contains(act.RowId)
            && AreaCastCanReachPlayer(h, act)
            && AreaCastIsWorthMitigating(act.RowId);

        private static bool AreaCastIsWorthMitigating(uint actionId)
        {
            if (!OtherConfiguration.HostileCastingAreaPotential.TryGetValue(actionId, out var share))
            {
                return true;
            }
            var threshold = Service.Config.HealthAreaSpell;
            AreaMitigationSkipped[actionId] = DateTime.UtcNow;
            return false;
        }
    '''
    if check_area_worth(good_area):
        raise AssertionError('the intact area decision was rejected: %s'
                             % check_area_worth(good_area))

    if not any('no longer asks whether the cast is worth' in p for p in check_area_worth(
            good_area.replace('\n            && AreaCastIsWorthMitigating(act.RowId);', ';'))):
        raise AssertionError('an area cast decided without the measurement went unnoticed')

    if not any('no longer falls back to mitigating' in p for p in check_area_worth(
            good_area.replace('return true;\n            }', 'return false;\n            }'))):
        raise AssertionError('an unrated action falling through to "do not mitigate" went unnoticed')

    if not any('back on HealthForDyingTanks' in p for p in check_area_worth(
            good_area.replace('Service.Config.HealthAreaSpell',
                              'Service.Config.HealthForDyingTanks'))):
        raise AssertionError('the comparison back on the dying threshold went unnoticed')

    if not any('no longer records that it withheld' in p for p in check_area_worth(
            good_area.replace('AreaMitigationSkipped[actionId] = DateTime.UtcNow;\n', ''))):
        raise AssertionError('a decision that withholds mitigation unobservably went unnoticed')

    helper_area = good_area.replace(
        'AreaMitigationSkipped[actionId] = DateTime.UtcNow;', 'NoteMitigationSkipped(actionId, "small");').replace(
        "var threshold", """if (IsGaze(actionId))
            {
                NoteMitigationSkipped(actionId, "gaze");
                return false;
            }
            var threshold""") + '''
        private static void NoteMitigationSkipped(uint actionId, string why)
        {
            AreaMitigationSkipped[actionId] = DateTime.UtcNow;
        }
    '''
    if check_area_worth(helper_area):
        raise AssertionError('two withholding branches recording through the helper were rejected: %s'
                             % check_area_worth(helper_area))
    for defect in ('NoteMitigationSkipped(actionId, "gaze");', 'NoteMitigationSkipped(actionId, "small");',
                   'AreaMitigationSkipped[actionId] = DateTime.UtcNow;'):
        if not any('no longer records that it withheld' in p for p in check_area_worth(helper_area.replace(defect, ''))):
            raise AssertionError('a withholding branch without its record went unnoticed: %s' % defect)

    now_area = good_area.replace('AreaCastIsWorthMitigating(act.RowId);', 'AreaCastIsWorthMitigating(act.RowId, h);') \
        .replace('AreaCastIsWorthMitigating(uint actionId)', 'AreaCastIsWorthMitigating(uint actionId, IBattleChara caster)') \
        .replace('OtherConfiguration.HostileCastingAreaPotential.TryGetValue(actionId, out var share)',
                 'AreaShareNow(actionId, caster, out var share)')
    if check_area_worth(now_area):
        raise AssertionError('the decision reading the share under the standing mitigation was rejected: %s'
                             % check_area_worth(now_area))
    if not any('no longer falls back to mitigating' in p for p in check_area_worth(
            now_area.replace('return true;\n            }', 'return false;\n            }'))):
        raise AssertionError('an unrated action falling through under AreaShareNow went unnoticed')

    sum_area = now_area.replace('AreaShareNow(actionId, caster, out var share)', 'AnnouncedShareOf(actionId, caster, out var share)')
    if check_area_worth(sum_area):
        raise AssertionError('the decision reading the share with the casts landing beside it was rejected: %s'
                             % check_area_worth(sum_area))
    if not any('no longer falls back to mitigating' in p for p in check_area_worth(
            sum_area.replace('return true;\n            }', 'return false;\n            }'))):
        raise AssertionError('an unrated action falling through under AnnouncedShareOf went unnoticed')
    if not any('no longer asks whether the cast is worth' in p for p in check_area_worth(
            now_area.replace('\n            && AreaCastIsWorthMitigating(act.RowId, h);', ';'))):
        raise AssertionError('an area cast decided without the measurement, caster passed, went unnoticed')

    split_area = '''
        return OtherConfiguration.HostileCastingArea.Contains(act.RowId)
            && AreaCastIsWorthMitigating(act.RowId);

        private static bool AreaCastIsWorthMitigating(uint actionId)
        {
            if (!OtherConfiguration.HostileCastingAreaPotential.TryGetValue(actionId, out var share))
            {
                return true;
            }
            if (AreaShareCallsForMitigation(share))
            {
                return true;
            }
            AreaMitigationSkipped[actionId] = DateTime.UtcNow;
            return false;
        }

        private static bool AreaShareCallsForMitigation(float share)
        {
            return HitDropsBelow(share, Service.Config.HealthAreaSpell, false, false, out _);
        }
    '''
    if check_area_worth(split_area):
        raise AssertionError('the size rule as its own method was rejected: %s' % check_area_worth(split_area))
    if not any('back on HealthForDyingTanks' in p for p in check_area_worth(
            split_area.replace('Service.Config.HealthAreaSpell', 'Service.Config.HealthForDyingTanks'))):
        raise AssertionError('the split size rule back on the dying threshold went unnoticed')
    if not any('no longer uses the area healing threshold' in p for p in check_area_worth(
            split_area.replace('Service.Config.HealthAreaSpell', 'threshold'))):
        raise AssertionError('the split size rule without the area threshold went unnoticed')

    barrier_area = split_area.replace('AreaShareCallsForMitigation(share))', 'AreaShareCallsForMitigation(share, AreaHitHorizon(actionId, caster)))') \
        .replace('AreaShareCallsForMitigation(float share)', 'AreaShareCallsForMitigation(float share, float horizon)') \
        .replace('return HitDropsBelow(', 'if (share - LeastBarrierAt(horizon) >= LargeShieldShare)\n            {\n'
                 '                return true;\n            }\n            return HitDropsBelow(') + '''
        private static float LeastBarrierAt(float horizon)
        {
            least = Math.Min(least, TankbusterForecast.BarrierAt(member, horizon, member.MaxHp));
            return least;
        }
    '''
    if check_area_worth(barrier_area):
        raise AssertionError('the size rule less the smallest barrier was rejected: %s' % check_area_worth(barrier_area))
    for wrong in (barrier_area.replace('Math.Min(', 'Math.Max('),
                  barrier_area.replace('share - LeastBarrierAt(horizon)', 'share - BarrierOf(player)')):
        if not any('not the smallest in the party' in p for p in check_area_worth(wrong)):
            raise AssertionError('a barrier other than the smallest in the party went unnoticed')
    if not any('no longer uses the area healing threshold' in p for p in check_area_worth(
            barrier_area.replace('Service.Config.HealthAreaSpell', 'threshold'))):
        raise AssertionError('the size rule with a barrier and without the area threshold went unnoticed')

    good_probe = '''
        ImGui.Text($"Mitigation withheld as too small, this session: "
            + $"{DataCenter.AreaMitigationSkipped.Count} of {rated.Count} rated action(s)");
    '''
    if check_area_probe(good_probe):
        raise AssertionError('the intact probe was rejected: %s' % check_area_probe(good_probe))
    if not any('nothing reads' in p for p in check_area_probe(
            good_probe.replace('DataCenter.AreaMitigationSkipped.Count', '0'))):
        raise AssertionError('a probe that shows nothing went unnoticed')

    good_toggle = 'public bool SkipMitigationForSmallAreaCasts { get; set; } = true;'
    if check_area_toggle(good_toggle):
        raise AssertionError('the area toggle was rejected: %s' % check_area_toggle(good_toggle))
    if not check_area_toggle(good_toggle.replace('true;', 'false;')):
        raise AssertionError('the area toggle switched off by default went unnoticed')
    if not check_area_toggle(''):
        raise AssertionError('a missing area toggle went unnoticed')

    good_threat = '''
        internal static bool LastResortDeficit(IBattleChara member, float raiseWindowLeft, out float deficit, float horizon = 0f)
        {
            if (LastResortDeficitNow(member, raiseWindowLeft, out deficit, horizon, out var castLandsIn))
            {
                if (castLandsIn >= 0f && castLandsIn <= DefaultGCDRemain + DefaultGCDTotal)
                {
                    var until = Environment.TickCount64 + (long)TimeSpan.FromSeconds(castLandsIn + DefaultGCDTotal).TotalMilliseconds;
                    _lastResortCastFreed[member.GameObjectId] = (until, deficit);
                }
                return true;
            }
            if (member != null && _lastResortCastFreed.TryGetValue(member.GameObjectId, out var kept))
            {
                if (!member.IsDead && Environment.TickCount64 <= kept.Until)
                {
                    deficit = kept.Deficit;
                    return true;
                }
            }
            return false;
        }

        private static bool OnlyAidsEnemy(uint actionId)
        {
            var marks = HarmfulCasts.Of(actionId);
            return marks.HasFlag(HarmfulCast.AidsEnemy) && !marks.HasFlag(HarmfulCast.HarmsMember);
        }

        private static bool LastResortDeficitNow(IBattleChara member, float raiseWindowLeft, out float deficit, float horizon,
            out float castLandsIn)
        {
            _lastResortUnlisted = default;
            var reach = DefaultGCDRemain + DefaultGCDTotal;
            if (raiseWindowLeft < reach && TargetedPartyMembers.Contains(member.GameObjectId)) { deficit = 1f; return true; }
            var casters = CastingEnemies;
            for (var i = 0; i < casters.Count; i++)
            {
                var h = casters[i];
                if (landsIn <= raiseWindowLeft || landsIn > reach) { continue; }
                if (!onList && !aimed && !OnlyAidsEnemy(id) && AreaCastReaches(h, act, member))
                {
                    _lastResortUnlisted = (id, landsIn);
                    castLandsIn = landsIn;
                    deficit = 1f;
                    return true;
                }
                var measured = listed ? AreaShareNow(id, h, out share) : (share = TankbusterTable.PredictedShareOf(id, member, h, landsIn)) > 0f;
                if (!measured || LastResortHeal.IsUnderestimated(id))
                {
                    castLandsIn = landsIn;
                    deficit = 1f;
                    return true;
                }
                total += share;
                _lastResortRelied.Add((id, landsIn));
            }
            if (raiseWindowLeft <= 0f && !float.IsNaN(member.GetCorrectedTTK())) { }
        }
    '''
    if check_threat(good_threat):
        raise AssertionError('the intact last-resort question was rejected: %s' % check_threat(good_threat))

    for name, old, new in (
            ('the reach of a heal GCD', 'var reach = DefaultGCDRemain + DefaultGCDTotal;', 'var reach = DefaultGCDTotal;'),
            ('the measured size of an area hit', 'AreaShareNow(id, h, out share)', 'false'),
            ('the measured size of an aimed hit', '(share = TankbusterTable.PredictedShareOf(id, member, h, landsIn)) > 0f', 'false'),
            # A reader of the aimed-hit table alone: a tank's measured tankbuster counts as unmeasured.
            ('the measured size of an aimed hit', 'PredictedShareOf(id, member, h, landsIn)', 'PredictedAimedShare(id, member, h, landsIn)'),
            ('the fallback for an unmeasured hit', 'castLandsIn = landsIn;\n                    deficit = 1f;\n                    return true;\n                }\n                total',
             'return false;\n                }\n                total'),
            ('the raise window', 'landsIn <= raiseWindowLeft || ', ''),
            ('the health trend', '!float.IsNaN(member.GetCorrectedTTK())', 'false'),
            ('the hits learned as underestimated', ' || LastResortHeal.IsUnderestimated(id)', ''),
            ('the sum of the measured hits', 'total += share;', 'total = share;'),
            ('the whole deficit under aggro', '{ deficit = 1f; return true; }', '{ total += 0.1f; }'),
            ('every hit a hold rests on', '_lastResortRelied.Add((id, landsIn));', 'if (share > relied) { reliedOn = id; }'),
            # The forms before A1077: the defences' casters, which leave out a helper's unlisted cast, and the unlisted
            # area skipped, the shape gate that left out every cast without an area, the unlisted cast kept from an earlier
            # question, and the freedom ending with the cast bar.
            ('every cast on screen', 'var casters = CastingEnemies;', 'var casters = AreaCasters;'),
            ('the loop over every cast on screen', 'var h = casters[i];', 'var h = AreaCasters[i];'),
            ('the whole deficit for an unlisted area', '_lastResortUnlisted = (id, landsIn);\n                    castLandsIn = landsIn;\n'
             '                    deficit = 1f;\n                    return true;', 'continue;'),
            ('the whole deficit for an unlisted area', '!onList && !aimed && !OnlyAidsEnemy(id) && ',
             '!onList && !aimed && act.EffectRange > 0 && '),
            ('the unlisted cast forgotten at each question', '_lastResortUnlisted = default;', ''),
            ('the landing of an unmeasured hit', 'castLandsIn = landsIn;\n                    deficit = 1f;\n                    return true;\n                }\n                total',
             'deficit = 1f;\n                    return true;\n                }\n                total'),
            ('the question at this frame', 'if (LastResortDeficitNow(member, raiseWindowLeft, out deficit, horizon, out var castLandsIn))',
             'if (LastResortDeficitNow(member, raiseWindowLeft, out deficit, horizon, out _)) { return true; } if (false)'),
            ('only a cast within the rule\'s reach', 'castLandsIn >= 0f && castLandsIn <= DefaultGCDRemain + DefaultGCDTotal',
             'castLandsIn >= 0f'),
            ('the freedom until a GCD after the bar', 'TimeSpan.FromSeconds(castLandsIn + DefaultGCDTotal)', 'TimeSpan.FromSeconds(castLandsIn)'),
            ('the kept freedom read', 'deficit = kept.Deficit;\n                    return true;', 'deficit = 0f;'),
            ('the learned aid to an enemy', 'HarmfulCasts.Of(actionId)', 'HarmfulCast.None'),
            ('aid without harm', ' && !marks.HasFlag(HarmfulCast.HarmsMember)', '')):
        broken = good_threat.replace(old, new)
        if broken == good_threat:
            raise AssertionError('the self-test case for %s changed nothing' % name)
        if not any(name in p for p in check_threat(broken)):
            raise AssertionError('a last-resort question missing %s went unnoticed' % name)
    good_share = '''
        public static float PredictedShareOf(uint actionId, IBattleChara target, IBattleChara? attacker, float horizon)
            => target.IsJobCategory(JobRole.Tank)
                ? PredictedShare(actionId, target, attacker, horizon)
                : PredictedAimedShare(actionId, target, attacker, horizon);
    '''
    if check_share_of(good_share):
        raise AssertionError('the intact reader of an aimed hit was rejected')
    for old, new in (('? PredictedShare(', '? PredictedAimedShare('), (': PredictedAimedShare(', ': PredictedShare('),
                     ('target.IsJobCategory', '!target.IsJobCategory'), ('attacker, horizon)\n', 'attacker)\n')):
        broken = good_share.replace(old, new)
        if broken == good_share or not check_share_of(broken):
            raise AssertionError('a reader of an aimed hit with "%s" went unnoticed' % new.strip())
    for name, old, new in (
            ('the filter on the defences\' casters', 'if (landsIn <= raiseWindowLeft', 'if (!IsAreaCastEnemy(h) || landsIn <= raiseWindowLeft'),
            ('the defences\' casters', 'for (var i = 0; i < casters.Count; i++)',
             'for (var i = 0; i < casters.Count; i++) { _ = AreaCasters.Count; }\n            for (var i = 0; i < casters.Count; i++)')):
        broken = good_threat.replace(old, new)
        if broken == good_threat:
            raise AssertionError('the self-test case for %s changed nothing' % name)
        if not any(name in p for p in check_threat(broken)):
            raise AssertionError('a last-resort question reading %s went unnoticed' % name)

    good_decision = '''
        internal static float LastResortShortfall(this IBattleChara member, IAction heal)
        {
            if (!DataCenter.LastResortDeficit(member, LastResortHeal.RaiseWindowLeft(member), out var deficit))
            {
                var relied = DataCenter.LastResortRelied;
                for (var i = 0; i < relied.Count; i++)
                {
                    LastResortHeal.NoteHeld(member, relied[i].Action, relied[i].LandsIn, heal.ID);
                }
                return 0f;
            }
            var unlisted = DataCenter.LastResortUnlisted;
            if (unlisted.Action != 0)
            {
                LastResortHeal.NoteFreed(member, unlisted.Action, unlisted.LandsIn, heal.ID);
            }
            return deficit;
        }
    '''
    if check_decision(good_decision):
        raise AssertionError('the intact decision was rejected: %s' % check_decision(good_decision))

    good_cover = '''
        internal static bool CoveredBy(this IBattleChara member, IAction heal, float shortfall, float cover)
        {
            if (member == null || shortfall <= 0f || cover <= shortfall || LastResortHeal.CoverFailed(heal.ID))
            {
                return false;
            }
            LastResortHeal.NoteCovered(member, heal.ID, cover, shortfall);
            return true;
        }
    '''
    if check_cover(good_cover):
        raise AssertionError('the intact cover was rejected: %s' % check_cover(good_cover))
    for name, old, new in (('a cover strictly above the shortfall', 'cover <= shortfall', 'cover < shortfall'),
                           ('the covers learned as failed', ' || LastResortHeal.CoverFailed(heal.ID)', ''),
                           ('the note of a covered hold', 'LastResortHeal.NoteCovered(member, heal.ID, cover, shortfall);', '')):
        if not any(name in p for p in check_cover(good_cover.replace(old, new))):
            raise AssertionError('a cover without %s went unnoticed' % name)
    if not any('the note of an unlisted cast' in p for p in check_decision(good_decision.replace(
            'LastResortHeal.NoteFreed(member, unlisted.Action, unlisted.LandsIn, heal.ID);', ''))):
        raise AssertionError('a decision that notes no unlisted cast went unnoticed')
    if not any('the raise window' in p for p in check_decision(
            good_decision.replace('LastResortHeal.RaiseWindowLeft(member)', '0f'))):
        raise AssertionError('a decision without the raise window went unnoticed')
    if not any('the note of a hold on every hit' in p for p in check_decision(good_decision.replace(
            'LastResortHeal.NoteHeld(member, relied[i].Action, relied[i].LandsIn, heal.ID);', ''))):
        raise AssertionError('a decision that notes no hold went unnoticed')
    largest_only = good_decision.replace('''var relied = DataCenter.LastResortRelied;
                for (var i = 0; i < relied.Count; i++)
                {
                    LastResortHeal.NoteHeld(member, relied[i].Action, relied[i].LandsIn, heal.ID);
                }''', 'LastResortHeal.NoteHeld(member, reliedOn, reliedLandsIn, heal.ID);')
    if largest_only == good_decision or not any('the note of a hold on every hit' in p for p in check_decision(largest_only)):
        raise AssertionError('a decision that notes the largest hit only went unnoticed')

    good_learning = '''
        if (member != null && member.HasStatus(false, StatusID.Transcendent)) { }
        var ended = !DataCenter.InCombat;
        ScoreHolds(now, party, ended);
        if (ended)
        {
            _holds.Clear();
        }
        if (now < hold.LandsAt)
        {
            continue;
        }
        _ = _coverFailed.Add(hold.HealId);
        _ = _underestimated.Add(hold.ActionId);
        DefenseTrace.Line($"last-resort heal hold underestimated: ...");
        DefenseTrace.Line($"last-resort heal freed: ...");
        if (member == null || (!member.IsDead && (ended || !member.StandsNearDeath())))
        {
        }
    '''
    if check_learning(good_learning):
        raise AssertionError('the intact learning was rejected: %s' % check_learning(good_learning))
    for name, old in (('the window kept from the status', 'member.HasStatus(false, StatusID.Transcendent)'),
                      ('the learning from a hold', '_ = _underestimated.Add(hold.ActionId);'),
                      ('the trace of the learning', 'last-resort heal hold underestimated'),
                      ('the learning from a covered hold', '_ = _coverFailed.Add(hold.HealId);'),
                      ('the scoring when the fight ends', 'ScoreHolds(now, party, ended);'),
                      ('every frame from the landing', 'now < hold.LandsAt)'),
                      ('the trace of a freed heal', 'last-resort heal freed: '),
                      ('the verdict on the health as it stands', '!member.StandsNearDeath()')):
        if not any(name in p for p in check_learning(good_learning.replace(old, 'x'))):
            raise AssertionError('learning without %s went unnoticed' % name)
    # The two old forms: holds dropped unscored with the fight, and scored only a GCD after the landing.
    dropped = good_learning.replace('''var ended = !DataCenter.InCombat;
        ScoreHolds(now, party, ended);
        if (ended)
        {
            _holds.Clear();
        }''', '''if (!DataCenter.InCombat)
        {
            _holds.Clear();
            return;
        }''')
    late = good_learning.replace('now < hold.LandsAt)', 'now < hold.LandsAt + grace)')
    if dropped == good_learning or not any('the scoring when the fight ends' in p for p in check_learning(dropped)):
        raise AssertionError('holds dropped unscored with the fight went unnoticed')
    if late == good_learning or not any('every frame from the landing' in p for p in check_learning(late)):
        raise AssertionError('holds scored only a GCD after the landing went unnoticed')
    forecast = good_learning.replace('!member.StandsNearDeath()', '!member.IsInCriticalClass()')
    if not any('the verdict on the health as it stands' in p for p in check_learning(forecast)):
        raise AssertionError('a hold judged by the forecast went unnoticed')
    good_verdict = '''
        internal static bool StandsNearDeath(this IBattleChara battleChara)
        {
            return battleChara.IsUnprotectedForHealing()
                && !battleChara.IsLostToReportedHit()
                && battleChara.GetReportedEffectiveHpPercent() <= Service.Config.HealthForDyingTanks * 100f;
        }'''
    if check_verdict(good_verdict):
        raise AssertionError('the intact verdict was rejected: %s' % check_verdict(good_verdict))
    for old, new in (('GetReportedEffectiveHpPercent', 'GetForecastEffectiveHpPercent'),
                     ('battleChara.IsUnprotectedForHealing()', 'true'),
                     ('return battleChara', 'return battleChara.IsInCriticalClass() || battleChara'),
                     ('StandsNearDeath', 'IsNearDeath')):
        if old not in good_verdict or not check_verdict(good_verdict.replace(old, new)):
            raise AssertionError('a verdict with %s for %s went unnoticed' % (new, old))
    if check_learning_update('LastResortHeal.Update();') or not check_learning_update('LastResortHeal.Clear();'):
        raise AssertionError('the frame update of LastResortHeal is not told from its absence')

    good_hot = '''
        internal static void NoteHit(ulong memberId, float share, bool attacked)
        {
            lock (_hitGate)
            {
                var sameTick = _hits.TryGetValue(memberId, out var hit) && now - hit.Start <= DotTickTracker.TickMs;
                var sum = sameTick ? hit.Sum + share : share;
                _hits[memberId] = (sameTick ? hit.Start : now, sum, now);
                if (!attacked)
                {
                    _anyUnattackedHit = true;
                    _largestUnattacked = MathF.Max(_largestUnattacked, sum);
                }
            }
        }
        internal static bool CarriesOutOfDanger(IBattleChara member)
        {
            if (!Service.Config.HotOutOfDanger || !DataCenter.InCombat || DataCenter.IsPvP || _off || member == null)
            {
                return false;
            }
            var id = member.GameObjectId;
            var carried = member.GetHealthRatio() > Floor(out _)
                && member.HealOverTimeLeft() > 0f
                && !member.DoomNeedHealing()
                && !DataCenter.TargetedPartyMembers.Contains(id)
                && !HitWithinTick(id)
                && !FellWithinTick(id, member.CurrentHp)
                && !DataCenter.LastResortDeficit(member, LastResortHeal.RaiseWindowLeft(member), out _, out _, out _,
                    DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal + DataCenter.DefaultGCDTotal);
            return Decide(member, carried);
        }
        internal static void AreaChanged()
        {
            lock (_hitGate)
            {
                _hits.Clear();
                _largestUnattacked = 0f;
                _anyUnattackedHit = false;
            }
        }
        private static float Floor(out float largest)
        {
            return _anyUnattackedHit ? Service.Config.HealthForDyingTanks + largest : float.PositiveInfinity;
        }
        private static bool FellWithinTick(ulong id, uint hp)
        {
            if (!_course.TryGetValue(id, out var course))
            {
                return true;
            }
        }
    '''
    if check_hot(good_hot):
        raise AssertionError('the intact heal over time rule was rejected: %s' % check_hot(good_hot))
    for name, old, new in (
            ('its option', '!Service.Config.HotOutOfDanger || ', ''),
            ('the fight', '!DataCenter.InCombat || ', ''),
            ('the PvP exclusion', 'DataCenter.IsPvP || ', ''),
            ('the learning', '|| _off ', ''),
            ('the floor', 'member.GetHealthRatio() > Floor(out _)', 'true'),
            ('the heal over time', 'member.HealOverTimeLeft() > 0f', 'true'),
            ('the Doom check', '!member.DoomNeedHealing()', 'true'),
            ('the aggro', '!DataCenter.TargetedPartyMembers.Contains(id)', 'true'),
            ('the hit within a tick', '!HitWithinTick(id)', 'true'),
            ('the fall within a tick', '!FellWithinTick(id, member.CurrentHp)', 'true'),
            ('the announced damage within two heal GCDs', ' + DataCenter.DefaultGCDTotal + DataCenter.DefaultGCDTotal)',
             ' + DataCenter.DefaultGCDTotal)'),
            ('the floor out of reach before a hit on an unattacked member', ': float.PositiveInfinity;', ': 1f;'),
            ('the floor raised by a hit on an unattacked member', 'if (!attacked)', 'if (true)'),
            ('the floor raised by a hit on an unattacked member', 'MathF.Max(_largestUnattacked, sum)', 'sum'),
            ('outside the unattacked branch', 'var sameTick', '_anyUnattackedHit = true;\n                var sameTick'),
            ('the hits of one tick summed', 'hit.Sum + share : share;', 'share : share;'),
            ('the floor reset with the area', '_largestUnattacked = 0f;', ''),
            ('a member without a course counting as falling', 'return true;\n            }\n        }', 'return false;\n            }\n        }')):
        broken = good_hot.replace(old, new)
        if broken == good_hot:
            raise AssertionError('the self-test case for %s changed nothing' % name)
        if not any(name in p for p in check_hot(broken)):
            raise AssertionError('a heal over time rule without %s went unnoticed' % name)

    good_readers = '''
        if (!Player.Object.TryHealSingleThreshold(x, out var threshold) || h >= threshold)
        {
            return false;
        }

        // Concept 07.
        if (HotCarry.CarriesOutOfDanger(Player.Object))
        {
            HotCarry.NoteLeftAlone(Player.Object);
            return false;
        }

        if (h >= threshold)
        {
            return false;
        }

        // Concept 07.
        if (leaveToHot && HotCarry.CarriesOutOfDanger(target))
        {
            HotCarry.NoteLeftAlone(target);
            return false;
        }
        return (difference < Service.Config.HealthDifference && average < threshold)
            && AnyBelowNotCarried(threshold, instant);
        internal static bool NeedsSingleHealSpell(IBattleChara member)
        {
            return ShouldHealSingle(member, Service.Config.HealthSingleSpell,
                Service.Config.HealthSingleSpellHot, false, leaveToHot: false, without: without);
        }
            if (Below(member, threshold, instant) && !HotCarry.CarriesOutOfDanger(member))
            if (Below(member, threshold, instant))
            {
                HotCarry.NoteLeftAlone(member);
            }
        private static bool Below(IBattleChara? member, float threshold, bool instant)
        {
            return member != null && member.GetForecastHealthRatio(instant) < threshold;
        }
    '''
    if check_hot_readers(good_readers):
        raise AssertionError('the intact readers of the heal over time rule were rejected: %s'
                             % check_hot_readers(good_readers))
    for name, old, new in (
            ('the single heal thresholds', 'if (leaveToHot && HotCarry.CarriesOutOfDanger(target))', 'if (false)'),
            ('the area heal threshold', '&& AnyBelowNotCarried(threshold, instant)', ''),
            ('the member below the area threshold', '&& !HotCarry.CarriesOutOfDanger(member)', ''),
            ('the member below the area threshold', 'GetForecastHealthRatio(instant) < threshold', 'true'),
            ('the members an area heal is held back for', 'HotCarry.NoteLeftAlone(member);', ''),
            ('the single heal thresholds', 'HotCarry.NoteLeftAlone(target);', ''),
            ('the single heal thresholds', 'if (h >= threshold)', 'if (h > 2f)'),
            ('the cast stop', 'leaveToHot: false', 'leaveToHot: true'),
            ('the own single heal thresholds', 'if (HotCarry.CarriesOutOfDanger(Player.Object))', 'if (false)'),
            ('the own single heal thresholds', 'HotCarry.NoteLeftAlone(Player.Object);', ''),
            ('the own single heal thresholds', '|| h >= threshold)', ')')):
        if not any(name in p for p in check_hot_readers(good_readers.replace(old, new))):
            raise AssertionError('the heal over time readers without %s went unnoticed' % name)

    good_targets_hot = '''
        && (IBaseAction.HealRatioOverride != null || !HotCarry.CarriesOutOfDanger(o))))
        && (IBaseAction.HealRatioOverride != null || !HotCarry.CarriesOutOfDanger(member))))
    '''
    if check_hot_targets(good_targets_hot):
        raise AssertionError('the intact heal target gates were rejected')
    for name, old, new in (('the heal target filter', 'CarriesOutOfDanger(o)', 'CarriesOutOfDanger(x)'),
                           ('the self-centred area heal', 'CarriesOutOfDanger(member)', 'CarriesOutOfDanger(x)'),
                           ('the heal target filter', 'IBaseAction.HealRatioOverride != null || !HotCarry.CarriesOutOfDanger(o)',
                            '!HotCarry.CarriesOutOfDanger(o)')):
        if not any(name in p for p in check_hot_targets(good_targets_hot.replace(old, new))):
            raise AssertionError('a heal target choice without %s went unnoticed' % name)
    if not any('notes a member left alone' in p
               for p in check_hot_targets(good_targets_hot + 'HotCarry.NoteLeftAlone(o);')):
        raise AssertionError('a target choice noting a member left alone went unnoticed')

    good_hit = ('HotCarry.NoteHit(effect.TargetID, FullAmount(damage) / (float)hitMember.MaxHp,\n'
                '    DataCenter.TargetedPartyMembers.Contains(effect.TargetID));')
    if check_hot_hit(good_hit) or not check_hot_hit(good_hit.replace('HotCarry.NoteHit', 'Other.NoteHit')) \
            or not check_hot_hit(good_hit.replace('DataCenter.TargetedPartyMembers.Contains(effect.TargetID)', 'false')):
        raise AssertionError('the hit noted for HotCarry is not told from its absence or from a lost aggro')
    if check_hot_area('HotCarry.AreaChanged();') or not check_hot_area('HotCarry.Clear();'):
        raise AssertionError('the area reset of HotCarry is not told from its absence')

    if check_hot_option('public bool HotOutOfDanger { get; set; } = true;') \
            or not check_hot_option('public bool HotOutOfDanger { get; set; } = false;') or not check_hot_option(''):
        raise AssertionError('the option of the heal over time rule is not told from its absence or its default off')
    good_hot_learning = '''
        if (!DataCenter.InCombat)
        {
            _watched.Clear();
            _course.Clear();
            return;
        }
        if (!_off && (member.IsDead || (member.IsInCriticalClass() && ratio < leftAt)))
        {
            _off = true;
            DefenseTrace.Line($"heal over time left alone: {member.Name.TextValue} fell ...; off in this area");
        }
        if (_off || member.IsDead || ratio >= Service.Config.HealthSingleSpell)
        internal static void NoteLeftAlone(IBattleChara member)
        {
            _watched[member.GameObjectId] = ratio;
            DefenseTrace.Line($"heal over time left alone: {member.Name.TextValue} at {ratio:P0}");
        }
        private static bool Decide(IBattleChara member, bool carried)
        {
            _decided[member.GameObjectId] = (_frame, carried);
            return carried;
        }
    '''
    if check_hot_learning(good_hot_learning):
        raise AssertionError('the intact learning of the heal over time rule was rejected')
    for name, old, new in (
            ('the failure turning it off', '_off = true;', 'x'),
            ('the failure on death or a fall into the critical class', '&& ratio < leftAt', ''),
            ('the failure on death or a fall into the critical class', 'member.IsDead || (', '('),
            ('the watch until the single heal threshold', 'ratio >= Service.Config.HealthSingleSpell', 'true'),
            ('the watch ended unscored with the fight', '_watched.Clear();', ''),
            ('the trace of the failure', 'off in this area', 'x'),
            ('the trace of a member left alone', '{member.Name.TextValue} at', 'x'),
            ('NoteLeftAlone no longer watches', '_watched[member.GameObjectId] = ratio;', ''),
            ('NoteLeftAlone not found', 'void NoteLeftAlone(', 'void Other('),
            ('the decision watches or notes by itself', '(_frame, carried);',
             '(_frame, carried);\n            _watched[member.GameObjectId] = 1f;')):
        if not any(name in p for p in check_hot_learning(good_hot_learning.replace(old, new))):
            raise AssertionError('the heal over time learning without %s went unnoticed' % name)
    if check_hot_wired('HotCarry.Update(); HotCarry.Clear();') or not check_hot_wired('HotCarry.Update();'):
        raise AssertionError('the wiring of HotCarry is not told from its absence')

    good_targets = '''
        DataCenter.TargetedPartyMembers.Clear();
        if (partyIds.Contains(hostile.TargetObjectId)) { }
        if (partyIds.Contains(hostile.CastTargetObjectId)) { }
        DataCenter.TargetedPartyMembers = targeted;
    '''
    if check_targets(good_targets):
        raise AssertionError('the intact target set was rejected: %s' % check_targets(good_targets))

    if not any('nothing fills' in p for p in check_targets(
            good_targets.replace('DataCenter.TargetedPartyMembers = targeted;', ''))):
        raise AssertionError('a target set that is never filled went unnoticed')

    if not any('the cast target' in p for p in check_targets(
            good_targets.replace('if (partyIds.Contains(hostile.CastTargetObjectId)) { }', ''))):
        raise AssertionError('a target set that ignores the cast target went unnoticed')

    if not any('the attack target' in p for p in check_targets(
            good_targets.replace('if (partyIds.Contains(hostile.TargetObjectId)) { }', ''))):
        raise AssertionError('a target set that ignores the attack target went unnoticed')

    if not any('never cleared' in p for p in check_targets(
            good_targets.replace('DataCenter.TargetedPartyMembers.Clear();', ''))):
        raise AssertionError('a target set that is never cleared went unnoticed')

    print('self-test ok: the guarded branch is accepted; an unguarded branch, a condition without '
          'its toggle\n  and a toggle flipped off are each caught; every part '
          'of the last-resort question, its decision, its cover and its learning,\n  and every condition, reader, the option, learning and wiring of the heal over time left alone\n  is caught when removed; a target set that is unfilled, missing either source, or '
          'never cleared is caught;\n  the Sanctus hold falling back on the invented output '
          'number is caught;\n  and the area-cast decision is caught when dropped, when an unrated '
          'action stops falling back\n  to mitigating, when it compares against the dying threshold '
          'again, and when its toggle is off;\n  and both halves of its probe are caught - the '
          'record of a withheld mitigation, and the readout of it')


def main():
    self_test()

    problems = []
    for path, checker in ((WHM, check_branch), (WHM, check_hold_bound), (CENTER, check_threat), (TABLE, check_share_of),
                          (HELPER, check_decision), (HELPER, check_cover), (HELPER, check_verdict), (LAST_RESORT, check_learning), (UPDATER, check_learning_update),
                          (UPDATER, check_targets), (HOT_CARRY, check_hot), (STATE, check_hot_readers),
                          (TARGET_INFO, check_hot_targets), (WATCHER, check_hot_hit), (PLUGIN, check_hot_area),
                          (CONFIGS, check_hot_option), (HOT_CARRY, check_hot_learning), (UPDATER, check_hot_wired),
                          (CENTER, check_area_worth), (CUSTOM, check_choose),
                          (CONFIGS, check_area_toggle), (WINDOW, check_area_probe)):
        if not path.exists():
            print('%s not found - run from the repository root' % path)
            return 1
        # A class with its partial parts `Name.Topic.cs` (A740, concept 24).
        parts = [path] + sorted(path.parent.glob(path.stem + '.*.cs'))
        problems += checker('\n'.join(part.read_text(encoding='utf-8') for part in parts))

    for job, path, parts in CHEAPER_JOBS:
        if not path.exists():
            print('%s not found - run from the repository root' % path)
            return 1
        texts = [path] + sorted(path.parent.glob(path.stem + '.*.cs'))
        problems += check_cheaper_job(job, parts, '\n'.join(part.read_text(encoding='utf-8') for part in texts))

    if problems:
        print('the emergency heal is no longer tied to actual danger:')
        for p in problems:
            print('  - %s' % p)
        return 1

    print('Benediction is the last resort: the question reads the reach of a heal GCD, the measured size\n'
          '  of announced hits added up with the unmeasured fallback, the whole deficit under aggro, the raise\n'
          '  window, the health trend and the hits learned as underestimated, over every cast on screen with an\n'
          '  unlisted area reaching the member as unmeasured; the decision notes a hold on every\n'
          '  hit it rests on, scored at any frame from the landing and on death when the fight ends, and the cheaper instant heal covering above the line goes in place of the last\n'
          '  resort in all four healers and is learned when it fails; a member is left to his heal over time only without aggro, hit or fall within a server tick,\n  dangerous announced damage within two heal GCDs or Doom, above the measured floor, in every reader but the filler heal\n  and the cast stop, until it fails in the area; the target set is filled from '
          'both sources once\n  per frame and cleared with the rest of the state; an area cast '
          'is mitigated unless it\n  was measured small enough to leave everyone above the healing '
          'threshold; and every\n  withheld mitigation is recorded and shown.')
    return 0


if __name__ == '__main__':
    sys.exit(main())
