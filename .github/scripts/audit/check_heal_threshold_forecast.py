#!/usr/bin/env python3
"""Check that healing thresholds in the default rotations read the forecast health.

"Heal ahead of incoming damage" says in its own text: "Every healing threshold and the heal target
choice read the health a member is heading for". The central gates did (A93, A182), the job
rotations' own thresholds did not - Regen, Essential Dignity, Taurochole, Excogitation, Clemency,
Second Wind and the rest compared the health shown now (A191). With the setting off the forecast is
exactly the plain value, so the two spellings behave the same for anyone who has not switched it
on, and compile the same - which is why nothing but a check keeps a new threshold from slipping
back.

What counts as a healing threshold: a comparison of `GetHealthRatio()` - or of the party's plain
statistics, `PartyMembersAverHP`, `PartyMembersMinHP`, `LowestPartyMembersAverHP`, `PartyMembersDifferHP` - with
a setting whose name says it is one - it contains "Heal" or names a heal (the list below), or is one of
the global single/area/self/healer/tank heal ratios. The party statistics were missed until A358: seven
thresholds on the party's average or minimum (Horoscope, Lady of Crowns, Holos, Pneuma, the Scholar's
emergency and Recitation, the downtime heal) read the level while their single-target neighbours read the
forecast; `PartyMembersForecastAverHP` and `DataCenter.ForecastMinHp` are the forecast spellings. Mitigation thresholds (dying tank, Intervention, Cover,
The Blackest Night) are not healing thresholds and are left alone, and so are the third-party rotations
(layout.is_third_party), which are not the fork's to edit. The shipped PvP rotations count since A1347; there a
comparison of the player's own health now with a plain number is a finding too, whatever the action, as Lady of Crowns
and Meisui carried theirs without a name. Named exceptions (PVP_READS_NOW): actions the game itself weighs by the health
at the moment they go, and mitigation. The duty rotations were left out
as well until A519, as outside the player profile: Occult Crescent is in it, and the Phantom heals
(Occult Potion, Occult Elixir, Occult Chakra, Occult Resuscitation, Blessing, Phantom Judgment) and
the Mega Potion of the Monster Hunter rotation read the health shown now.

Fails on a finding. The self-test runs first.
"""

import re
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import layout  # noqa: E402

ROOT = Path(__file__).resolve().parents[3]
# The shipped rotations, the job base classes, CustomRotation and the duties; not third-party ones (A878: one folder per job
# since c170c9cd5, PvP told by the file name).
PVP_NAME = re.compile(r"\.PvP\.cs$|PVP", re.IGNORECASE)

# The player's own health now against a plain number, with "* 100" or without, and the actions that read it on purpose:
# Impalement grows as the health falls, Riddle of Earth and Heart of Corundum are mitigation.
PVP_NUMBER = re.compile(r"Player\?*\.GetHealthRatio\(\)\s*(?:\*\s*100\s*)?\)?\s*(?:<=?|>=?)\s*\d*\.?\d+")
PVP_READS_NOW = re.compile(r"\b(?:Impalement|RiddleOfEarth|HeartOfCorundum)PvP\b")


def scan_files():
    files = list(layout.shipped_rotation_files())
    return files + layout.base_rotation_files() + sorted(layout.CORE.glob("*.cs")) + sorted(layout.DUTIES.glob("*.cs"))

PARTY = r"\b(?:PartyMembersAverHP|PartyMembersMinHP|LowestPartyMembersAverHP|PartyMembersDifferHP)\b"
PLAIN = re.compile(r"\.GetHealthRatio\(\)\s*(?:<=?|>=?)|(?:<=?|>=?)\s*[\w?.]*\.GetHealthRatio\(\)"
                   r"|" + PARTY + r"\s*(?:<=?|>=?)|(?:<=?|>=?)\s*[\w.]*" + PARTY)
HEAL_NAME = re.compile(
    r"\b\w*(?:Heal(?!th)|HealthSingle|HealthArea|HealthSelf|HealthHealer|HealthTank|Excog|Aetherpact|Dignity|"
    r"Synastry|Krasis|Pneuma|Soteria|Benediction|Clemency|Intuition|Equilibrium|ThrillOfBattle|"
    r"EmergencyTactics|synastryHp|healRatio|floorHealthRatio|Indomitability|HealthDifference|Horoscope|Holos|"
    r"Blessing|Judg(?:e)?ment|Potion|Chakra|Elixir|Resuscitation|EarthsReply)\w*\b")


def findings_in(text, pvp=False):
    """Line numbers and lines where a plain health read meets a healing threshold."""
    found = []
    for number, line in enumerate(text.splitlines(), 1):
        code = line.split("//", 1)[0]
        if PLAIN.search(code) and HEAL_NAME.search(re.sub(PARTY, "", code.replace("GetHealthRatio", ""))):
            found.append((number, line.strip()))
        elif pvp and PVP_NUMBER.search(code) and not PVP_READS_NOW.search(code):
            found.append((number, line.strip()))
    return found


def self_test():
    bad = "\t\tif (RegenPvE.Target.Target.GetHealthRatio() > RegenHeal)\n"
    good = "\t\tif (RegenPvE.Target.Target.GetForecastHealthRatio() > RegenHeal)\n"
    mitigation = "\t\t&& Player?.GetHealthRatio() <= Service.Config.HealthForDyingTanks)\n"
    comment = "\t\t// was: t.GetHealthRatio() < KrasisHeal\n"
    config = "\t\tsetting.ActionCheck = () => Player?.GetHealthRatio() < Service.Config.HealthSingleAbility;\n"
    party = "\t\tif (PartyMembersAverHP < HoroscopeHeal && HoroscopePvE.CanUse(out act))\n"
    recite = "\t\tif (!IndomitabilityPvE.Cooldown.IsCoolingDown && PartyMembersAverHP <= ReciteIndomitability)\n"
    spread = "\t\t\t\t\t\tif (DataCenter.PartyMembersDifferHP < Service.Config.HealthDifference)\n"
    party_good = "\t\tif (PartyMembersForecastAverHP(true) < HoroscopeHeal && HoroscopePvE.CanUse(out act))\n"
    phantom = "\t\t\tif (Player?.GetHealthRatio() < OccultChakraHPThreshold)\n"
    elixir = "\t\t\tif (InCombat && (PartyMembersAverHP < OccultElixirThreshold))\n"
    assert findings_in(bad), "a plain read at a heal threshold must be caught"
    assert findings_in(party), "the party's plain average at a heal threshold must be caught"
    assert findings_in(recite), "Recitation with Indomitability is a healing threshold"
    assert findings_in(spread), "the plain spread weighed with a heal threshold must be caught"
    assert not findings_in(party_good), "the party's forecast average must be accepted"
    assert findings_in(config), "a global heal ratio must be caught"
    assert not findings_in(good), "the forecast read must be accepted"
    assert not findings_in(mitigation), "a mitigation threshold is not a healing threshold"
    assert not findings_in(comment), "a comment is not code"
    assert findings_in(phantom), "a Phantom heal threshold must be caught (A519)"
    assert findings_in(elixir), "a Phantom party heal threshold must be caught (A519)"
    # A1347: the PvP rotations, each defect as it stood beside its right form.
    crowns = "\t\tif (Player?.GetHealthRatio() < 0.6 && LadyOfCrownsPvP.CanUse(out action))\n"
    meisui = "\t\tif (Player?.GetHealthRatio() < .5)\n"
    reply = "\t\tif (Player?.GetHealthRatio() <= EarthsReplyPercent && InCombat)\n"
    percent = "\t\tif ((Player?.GetHealthRatio() * 100) < 60 && CuringWaltzPvP.CanUse(out action))\n"
    crowns_good = "\t\tif (Player?.GetForecastHealthRatio(true) < HealthSingleAbility && LadyOfCrownsPvP.CanUse(out action))\n"
    impalement = "\t\tif ((Player?.GetHealthRatio() * 100) < 60 && ImpalementPvP.CanUse(out action))\n"
    enemy = "\t\tif (AttackTarget?.GetHealthRatio() * 100 <= 50 && BlastingZonePvP.CanUse(out action))\n"
    for line in (crowns, meisui, reply, percent):
        assert findings_in(line, pvp=True), f"a PvP self-heal by the health now must be caught: {line.strip()}"
    for line in (crowns_good, impalement, enemy):
        assert not findings_in(line, pvp=True), f"no healing threshold on the health now: {line.strip()}"
    print("self-test ok: a plain read at a heal threshold is caught, the party's plain average, minimum and spread "
          "and a global heal ratio too, the Phantom heals as well; the forecast reads, a mitigation threshold and a comment "
          "are left alone")


def main():
    self_test()
    total = 0
    files = scan_files()
    if not any(p.name == "WHM_Reborn.cs" for p in files):
        print("no shipped rotation found - the layout moved again (layout.py); nothing would be checked")
        return 1
    for path in files:
        for number, line in findings_in(path.read_text(encoding="utf-8-sig"), PVP_NAME.search(path.name) is not None):
            print(f"{path.relative_to(ROOT)}:{number}: {line}")
            total += 1
    if total:
        print(f"\n{total} healing threshold(s) read the health shown now, not the health a member is heading "
              "for. Use GetForecastHealthRatio(), for the party PartyMembersForecastAverHP() or DataCenter.ForecastMinHp() "
              "and ComputeForecastAreaStats(): with the setting off each is the same value.")
        return 1
    print("Every healing threshold in the default rotations reads the forecast health.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
