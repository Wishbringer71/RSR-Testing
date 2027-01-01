# Engine.Helpers.StatusHelper

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## StatusHelper

The helper for the status. (1× bestätigt)

[StatusHelper.FacingHold.cs](../../RotationSolver/Engine/Helpers/StatusHelper.FacingHold.cs) · [StatusHelper.GroupBurst.cs](../../RotationSolver/Engine/Helpers/StatusHelper.GroupBurst.cs) · [StatusHelper.HealTarget.cs](../../RotationSolver/Engine/Helpers/StatusHelper.HealTarget.cs) · [StatusHelper.Invulnerability.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Invulnerability.cs) · [StatusHelper.Lasting.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Lasting.cs) · [StatusHelper.PvP.cs](../../RotationSolver/Engine/Helpers/StatusHelper.PvP.cs) · [StatusHelper.Raise.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Raise.cs) · [StatusHelper.Removable.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Removable.cs) · [StatusHelper.Tables.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Tables.cs) · [StatusHelper.TankProtection.cs](../../RotationSolver/Engine/Helpers/StatusHelper.TankProtection.cs) · [StatusHelper.Text.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Text.cs) · [StatusHelper.Universal.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Universal.cs) · [StatusHelper.cs](../../RotationSolver/Engine/Helpers/StatusHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyOutlasts(IBattleChara, float, ReadOnlySpan\<StatusID\>) | Whether any of statusIDs on battleChara is still up after seconds: the longest counts, since each protects by itself, where StatusTime names the shortest (concept 07, "Geschützte zuletzt: das Vorzeichen der Schutzprüfung", A1695). | beschrieben |
| AnyPartyMemberHasStatus(bool, ReadOnlySpan\<StatusID\>) | True when any party member, the player included, carries one of the statuses; with isFromSelf only those put on by the player or what he owns. | beschrieben |
| AnyStatusMatches(IBattleChara?, bool, ReadOnlySpan\<StatusID\>) | True when the character carries one of the statuses; with isFromSelf only one put on by the player or something he owns, and false without a player. | beschrieben |
| CanBeHealed(IBattleChara) | True when the target has no NoNeedHealingStatus (an invulnerability) lasting beyond 2 GCDs; of several the longest counts. The list holds genuine invulnerabilities only; what blocks healing outright is HealingIneffectiveStatus. | beschrieben |
| CanDispel(in GameStatus, float) | = status.StatusId != 0 && status.RemainingTime \> minRemaining && TryGetStatusRow(status.StatusId, out var row) && row.CanDispel | abgeleitet |
| CanDispel(IStatus) | True while the status can be dispelled and has more left than one second beyond the rest of the GCD; false for null and for one that runs out sooner. | beschrieben |
| CanStatusOff(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.CanStatusOff == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| Carries(IBattleChara, Func\<uint, bool\>) | Whether battleChara carries a status for which isOfKind holds; the one loop for such questions, used by tank protection, healing targets, raise, PvP and deep dungeons (concept 24). | 1× bestätigt |
| CarriesDamageUp(IBattleChara) | Whether battleChara carries any damage-up status. | 1× bestätigt |
| CarriesTankbusterVulnerability(IBattleChara) | Whether battleChara carries what makes the next tankbuster hit harder. | 1× bestätigt |
| CarriesVulnerabilityUp(IBattleChara) | Whether battleChara carries any vulnerability debuff. | 1× bestätigt |
| ContainsId(uint, ReadOnlySpan\<StatusID\>) | True when the id is one of the statuses given. | beschrieben |
| CounteredAttacks(uint) | Which attacks this status turns back on whoever makes them, by its own text in the English status sheet: spikes, counters and reflections (concept 03, "Gegner mit Stacheln", A571, A588). | beschrieben |
| CountersFromBehindOnly(uint) | Whether the status turns attacks back only from the sides and rear of its bearer, by its own text in the English status sheet: "Attacks from the sides and rear are turned back on the attacker." (Strong of Shield 2538, Stronger Together … | beschrieben |
| DeathStillLikely(IBattleChara, float) | Is the fall to zero still the likely continuation for a bearer at this health? | 1× bestätigt |
| DiesToAnyHit(uint) | Whether the next damage kills the bearer of this status, by its own text in the English status sheet: "Turned into stone. | beschrieben |
| DoomNeedHealing(IBattleChara) | True when the target, looked up anew in the object table, carries a status only full healing ends: a Doom of DoomHealStatus, or any status whose text says it ends once fully healed (Gradual Petrification, Accretion, True Walking Dead). | beschrieben |
| EndsInDeath(StatusID) | True when the status's English text contains "KO" or "death". | beschrieben |
| EndsWhenFullyHealed(uint) | Concept 07, "Reinigung oder Heilung" (A573): whether this status ends only once its bearer is fully healed, by its own text in the English status sheet ("Effect dissipates once fully healed": Doom 1769 and 5473, Gradual Petrification 1628 … | beschrieben |
| FacingBoundOf(uint) | Returns how a status binds the player's facing: Order for those of the fixed list FacingThrowStatus, whose text does not say so, otherwise by its English text; none when the sheet cannot be read. | beschrieben |
| ForgetRunOut(DateTime, float) | Forgets remembered status ends that lie more than one GCD in the past. | beschrieben |
| FullHealingDeadline(IBattleChara) | Seconds until character dies of a status only full HP ends - Doom 1769 and 5473, True Walking Dead -; float.MaxValue without one (concept 07, "Der letzte Ausweg", A1646). | 1× bestätigt |
| GetStatuses(IBattleChara?) | Returns the character's status slots in use, straight from game memory without a copy; empty for an invalid character. Slots can hold id 0, and the span must not be kept beyond the frame. | beschrieben |
| GetStatusName(StatusID) | Returns a status' name in the client's language; empty when it has no row. | beschrieben |
| HasApplyStatus(IBattleChara, ReadOnlySpan\<StatusID\>) | Checks if the specified battleChara currently has any of the statuses being applied, as tracked by DataCenter.ApplyStatus during effect time. | 1× bestätigt |
| HasEnemyInWeaponskillReach(IBattleChara) | Reach is the game's range for Hard Slash, his basic weaponskill, hitbox to hitbox. | **verlässlich** |
| HasHealerReadyFor(IBattleChara) | True when a living healer of the party, the player included, stands within Cure range of the member and can act; the player does not count while his healing is punished. | beschrieben |
| HasInvincibleStatus(IBattleChara) | True when the character carries a status that makes it invulnerable, by the game's own text or by the player's list of invincible statuses. | beschrieben |
| HasKnownOccultWeakness(uint) | True when the built-in table of the Occult Crescent zone the player is in lists a weakness for this enemy name id; false elsewhere. Learned weaknesses do not count here. | beschrieben |
| HasKnownOccultWeakness(uint, StatusID) | True when this status is a known weakness of the enemy: listed for the Occult Crescent zone the player is in, or learned from fights. | beschrieben |
| HasLearnedOccultWeakness(uint, StatusID) | Whether Occult Libra once showed status on this kind of enemy (concept 03, "Gelernte Elementarschwächen", A1293). The hand-kept tables answer first; this one covers the enemies they leave out. | 1× bestätigt |
| HasPriorityStatus(IBattleChara) | True when the character carries a status of the player's priority list; false when the list is empty. | beschrieben |
| HasRemovableBenefit(IBattleChara, float) | Whether the enemy carries a removable benefit that lasts longer than this many seconds. | 1× bestätigt |
| HasStatus(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns whether the character has any of the statuses, or an own action just used is still putting one on it; isFromSelf counts only those from the player or his pets and summons. | beschrieben |
| HasStatusEndedByFullHealing(IBattleChara) | A573: whether the character carries a status that ends only at full HP. | 1× bestätigt |
| HealOverTimeLeft(IBattleChara) | How long the heal over time running longest on battleChara lasts, from any source - the healer's, the co-healer's, a tank's own (Aurora), a ground effect's (Kerachole); float.MaxValue while an action that lays one is on its way to it, or … | 1× bestätigt |
| HoldsActionsUntilCleansed(StatusID) | Concept 07, "Reinigung oder Heilung" (A1366): whether this status keeps its bearer from his actions, by its own text in the English status sheet - a stun, a paralysis, a petrification, Amnesia, which takes a tank's abilities and with them … | 1× bestätigt |
| HoldsInPlaceUntilCleansed(StatusID) | Concept 07, "Festgesetzt vor dem nächsten Angriff" (A1642): whether this status keeps its bearer from acting and walking, by its own text in the English status sheet - a petrification, a stun, a Deep Freeze. | **verlässlich** |
| IconOf(StatusID) | The icon the client's status sheet gives this status; one no status has when it cannot be read. | 1× bestätigt |
| IdsByName(Func\<string, bool\>) | Returns the ids of all statuses whose English identifier in the code meets the condition; it looks at the names, not at the game's sheet. | beschrieben |
| IdsByNamePrefix(string\[\]) | = IdsByName(name =\> Array.Exists(prefixes, prefix =\> name.StartsWith(prefix, StringComparison.Ordinal))) | abgeleitet |
| ImperviousThrough(IBattleChara, float) | Whether battleChara stands under an ImperviousStatus that is still up in seconds. | beschrieben |
| InDeathTriggerWindow(IBattleChara) | Whether battleChara is inside a death-triggered window that still has room for the death to arrive - that is, DeathTriggeredStatus is up and not about to expire. | beschrieben |
| InvulnerableThrough(IBattleChara, float) | Whether battleChara stands under an InvulnerabilityStatus that is still up in seconds. | beschrieben |
| IsAnyHealOverTime(StatusID) | Whether this status heals over time for the heal thresholds: by its own text ( IsHealOverTime), or as one of AreaHots and SingleHots - kept as the fallback for a status whose text says it another way and for a sheet that cannot be read. | 1× bestätigt |
| IsApplyingStatus(ulong, ReadOnlySpan\<StatusID\>) | = DataCenter.ApplyStatus.TryGetValue(objectId, out var statusId) && ContainsId(statusId, statusIDs) | abgeleitet |
| IsCrowdControlImmune(IBattleChara) | Whether the character carries a status that nullifies the crowd control Purify lifts. | 1× bestätigt |
| IsDamageOverTime(ReadOnlySpan\<StatusID\>) | Whether any of these statuses deals damage over time, by its own text in the English status sheet ("Sustaining damage over time.", "Toxins are causing damage over time.", "Sustaining lightning damage over time."). | 1× bestätigt |
| IsDamageUp(uint) | The game's "damage dealt is increased" statuses - Damage Up, Physical and Magic Damage Up - by the generator's names from the status sheet, as IsVulnerabilityUp does for the debuffs. | 1× bestätigt |
| IsDangerous(in GameStatus, float) | True when a debuff that can be dispelled and lasts longer than minRemaining (seconds) should go first: it ends in death, has more than two stacks, runs longer than 20 seconds or is on the dangerous list. | beschrieben |
| IsDangerous(IStatus) | Check if the status needs to be dispelled immediately. True if the status needs to be dispelled, otherwise false. | 1× bestätigt |
| IsDeathCounter(uint) | Concept 03, "Tödlicher Zähler" (A990): a status whose English text says the counter kills when it reaches zero - 22 rows of the sheet on 29.11.2026, Doom among them - that Esuna cannot end ( CanDispel) and healing to full HP does not end … | beschrieben |
| IsFromPlayer(in GameStatus, ulong) | Whether status comes from the player or from an object the player owns or has owned in this area - the test SourceId == playerId \|\| SourceObject?.OwnerId == playerId, without a search of the object table per status, and true still after … | 1× bestätigt |
| IsHealingArea(StatusID) | Whether this status is a healing area on the ground, by its own text in the English status sheet ("A veil of succor is healing party members in the area.": Asylum, Sacred Soil, Collective Unconscious). | 1× bestätigt |
| IsHealOverTime(StatusID) | Whether this status heals over time, by its own text in the English status sheet ("Regenerating HP over time.", "Self and nearby party members are regenerating HP over time.") - 84 statuses of every job, the healers' and the tanks' own … | 1× bestätigt |
| IsInvincible(IStatus) | Check if the status is invincible. True if the status is invincible, otherwise false. | 1× bestätigt |
| IsInvincibleByRemovableOnly(IBattleChara) | Whether this enemy is invulnerable, and by nothing but statuses an action can remove. | 1× bestätigt |
| IsInvincibleStatus(uint) | = TellsInvulnerability(statusId) \|\| IsListedInvincible(statusId) | abgeleitet |
| IsKeptFromActing(IBattleChara) | True when the character carries a status that locks its actions, however long it lasts. | beschrieben |
| IsListedInvincible(uint) | Whether the list of invulnerable statuses holds this one as invulnerability. | 1× bestätigt |
| IsOccultWeaknessStatus(StatusID) | = Array.IndexOf(OccultWeaknessStatuses, status) \>= 0 | abgeleitet |
| IsPlayerOrOwned(ulong, ulong) | Whether objectId is the player or an object the player owns or has owned in this area - pet, summons, companions -, read from the same ids as the "from self" test of the statuses. | 1× bestätigt |
| IsPriority(IStatus) | Check if the status is a priority. True if the status is a priority, otherwise false. | 1× bestätigt |
| IsRemovableBenefit(uint) | Whether an action that "removes one beneficial status from target" can take this one, by the client's status sheet: the column is still unnamed in the schema, and it is set for every benefit seen removed and for none seen to stay. | 1× bestätigt |
| IsStatusCapped(IBattleChara) | Determines if the specified battle character has reached the maximum number of status effects. true if the character's status list is at the cap (30 for players, 60 for NPCs); otherwise, false. | 1× bestätigt |
| IsTankbusterVulnerability(uint) | Whether a status makes the next tankbuster hit harder: a vulnerability, or a resistance down a tankbuster laid in this area ( NoteTankbusterStatuses). | 1× bestätigt |
| IsTether(IStatus) | True when the status sheet's unnamed column Unknown3 marks the status as a tether and it still runs longer than 1 s plus the rest of the GCD; a status shown without remaining time answers no. | beschrieben |
| IsVulnerabilityUp(uint) | The game's "damage taken is increased" debuffs, recognised by the names the generator gives them from the status sheet (Vulnerability Up, Physical and Magic Vulnerability Up) rather than by a hand-kept id list. | 1× bestätigt |
| KeepShownWeaknesses(IBattleChara) | Leaves of the weaknesses recorded for this kind of enemy those it carries now: called when it has just shown one that was not recorded. | beschrieben |
| LeftOrLasting(IBattleChara, in GameStatus) | Seconds left on status of bearer; float.MaxValue for one without an end, shown as 0 or less. | 1× bestätigt |
| LivingDeadLeft(IBattleChara) | Not pressed yet, all of it lies ahead: the plan asks before it draws Living Dead. | 1× bestätigt |
| LockActions(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockActions == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LockControl(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockControl == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LockMovement(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockMovement == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LocksActions(in GameStatus, float) | True when the status keeps its bearer from acting for longer than minRemaining seconds, by the game's sheet, its text or a few known ids; a remaining time of 0 counts as endless. | beschrieben |
| MinStatusRemainingTime(IBattleChara?, bool, ReadOnlySpan\<StatusID\>, out bool) | Returns the shortest seconds left among the character's matching statuses; MaxValue when none matches (found is false) or only endless ones do. One the client shows with a negative time comes back negative. | beschrieben |
| MinStatusStack(IBattleChara?, bool, ReadOnlySpan\<StatusID\>, out bool) | Returns the lowest stack count among the character's matching statuses; a status without stacks counts as 255, which is also returned with found false when none matches. | beschrieben |
| NamedInEnglish(ConcurrentDictionary\<uint, bool\>, uint, string) | Whether the status bears exactly this name in the English status sheet, whatever language the client shows. | beschrieben |
| NoteOwnedObjects() | Brings the ids of the player's objects up to date: adds every object the player owns now, drops an id the table shows under another owner, and forgets them all when the player or the area changes. | 1× bestätigt |
| NoteOwnedObjectsWhileOff() | NoteOwnedObjects while RSR is off and no automatic start is set, at the pace the hostile list is built then: a familiar replaced in that time leaves its status standing, and turned on again, RSR would take a Carbuncle's Radiant Aegis for … | 1× bestätigt |
| NoteTankbusterStatuses(List\<uint\>) | Notes the resistance downs among applied, the statuses a tankbuster laid on a tank. | 1× bestätigt |
| NullifiedAttacks(uint) | Which attacks on its bearer this status nullifies, by its own text in the English status sheet: "Impervious to most physical attacks" (Blink 4849) physical ones, "Impervious to most attacks" (Excellence 3301, 5463) every one. | beschrieben |
| NullifiesCrowdControl(uint) | Whether the status nullifies the crowd control Purify lifts, read from its English text: Guard and Swift ("All Stun, Heavy, Bind, Silence ... | beschrieben |
| NullifiesEveryHit(uint) | A1221: whether this status nullifies any hit on its bearer, magic and other kinds included. | 1× bestätigt |
| NullifiesMagicHit(uint) | A1223: whether this status turns a magic hit away from its bearer - Reflect, and every status nullifying any hit. | 1× bestätigt |
| NullifiesPhysicalHit(uint) | A1221: whether this status nullifies a physical hit on its bearer. | 1× bestätigt |
| OutlastsNextHeal(IBattleChara, ReadOnlySpan\<StatusID\>) | Whether any of statusIDs covers the next GCD and the one after it, the GCD in which a cast heal lands (concept 07, "Geschützte zuletzt: das Vorzeichen der Schutzprüfung"). | beschrieben |
| OutlivesHit(IBattleChara, float) | Whether no hit landing in landsIn seconds kills the bearer: Undead Redemption keeps the HP at 1 or more for 10 s. | 1× bestätigt |
| PlayerAbilitiesLocked(out float) | Whether the player can use no ability right now, and for how much longer: a status that holds every action as LocksActions reads it - LockActions in the client's status sheet (a stun, sleep, petrification and some 260 others), Out of the … | 1× bestätigt |
| PlayerCanBeHealed() | True when the player has no NoNeedHealingStatus (an invulnerability) lasting beyond 2 GCDs; the longest counts. False without a player. | beschrieben |
| PlayerDoomNeedHealing() | True when the player carries a status only full healing ends: a Doom of DoomHealStatus, or any status whose text says it ends once fully healed (Gradual Petrification, Accretion, True Walking Dead). | beschrieben |
| PlayerHasApplyStatus(ReadOnlySpan\<StatusID\>) | Checks if the player currently has any of the statuses being applied, as tracked by DataCenter.ApplyStatus during effect time. true if any of the specified statuses are currently being applied to the character; otherwise, false. | 1× bestätigt |
| PlayerHasStatus(bool, ReadOnlySpan\<StatusID\>) | Returns whether the player has any of the statuses, or an own action just used is still putting one on him; isFromSelf counts only those from him or his pets and summons. False without a player. | beschrieben |
| PlayerHealingPunished() | Whether a heal from the player would be punished or wasted right now: Scalebound (1495: "unable to heal wounds via any method save mega potions"), or Shackled Healing (4564: "Use of HP-restoring actions will inflict Shackles of Penitence … | 1× bestätigt |
| PlayerInDeathTriggerWindow() | True while the player is under Living Dead with time left for the death to come: more than two GCDs remain, or he is low enough that it is still likely. | beschrieben |
| PlayerStatusStack(bool, ReadOnlySpan\<StatusID\>) | Gets the lowest stack count among the given statuses on the player; 255 while one was only just applied or shows no stack figure, 0 when he carries none of them. | beschrieben |
| PlayerStatusTime(bool, ReadOnlySpan\<StatusID\>) | Returns the seconds left on the player's earliest-ending matching status, without taking off the GCD's rest; 0 when there is none or it has just run out; float.MaxValue for one shown at 0 because it has no end, and while one is just being … | beschrieben |
| PlayerWillStatusEnd(float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the player any more in time seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| PlayerWillStatusEndGCD(uint, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the player any more in gcdCount GCDs plus offset seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end; False without a player. | beschrieben |
| RaisesDamageDealt(StatusID) | K3 (A904): whether this status raises a member's damage as a raid buff does, by its own text in the English status sheet - damage dealt, critical hit rate or direct hit rate increased. | beschrieben |
| RaisesDamageTaken(StatusID) | K3 (A904): whether this status on an enemy raises the damage it takes - "Damage taken is increased.", "Rate at which critical hits are taken is increased." - by its own text in the English status sheet. | beschrieben |
| ReflectsMagic(uint) | A1223: whether this status turns magic away and nothing else - Reflect, whose rate is measured. | 1× bestätigt |
| RestrictsResurrection(uint) | Concept 11, "Tote, die nur die Wiederbelebung des Inhalts aufhebt" (A616): whether this status lets only the duty's own means raise its bearer, by its text in the English status sheet - "making resurrection by certain means impossible" … | beschrieben |
| RowAnswer\`2(ConcurrentDictionary\<uint, TAnswer\>, uint, TArgument, Func\<StatusRow, TArgument, TAnswer\>) | What judge makes of the status's row in the English status sheet, kept per status in known; the one reader for every question about a status's English words (concept 24). | beschrieben |
| StatesInvulnerability(uint) | Whether this status keeps all damage from its bearer, by its own text in the English status sheet: a statement ending in "to all damage." or "to all attacks." (Magitek Field 1444, Sapling's Crown 4723). | beschrieben |
| StatusNameOf(uint) | The name of a status in the client's language, empty without a row (A864: the sheet's row read safely, as every other status reader does). | 1× bestätigt |
| StatusOff(StatusID) | Removes the specified status from the player by the /statusoff chat command, only while RSR is active and he has it; otherwise does nothing. | beschrieben |
| StatusStack(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns the lowest stack count among the matching statuses on the character; 0 when there is none, 255 while one is just being applied and for a status that carries no stack number. | beschrieben |
| StatusTime(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns the seconds left on the character's earliest-ending matching status, without taking off the GCD's rest; 0 when there is none or it has just run out; float.MaxValue for one shown at 0 because it has no end, and while one is just … | beschrieben |
| StopsRegeneration(uint) | Concept 07, "Heilung außerhalb des Kampfes" (A1647): whether this status turns the natural regeneration off, by its own text in the English status sheet - the Auto-heal Penalty of deep dungeon floors. A sheet that cannot be read answers no. | 1× bestätigt |
| TankbusterVulnerabilityRemaining(IBattleChara) | Seconds the longest status that makes the next tankbuster hit harder ( IsTankbusterVulnerability) still runs on battleChara: 0 without one, float.MaxValue for one that names no end. | 1× bestätigt |
| TellsInvulnerability(uint) | Whether the client's sheet tells that this status makes invulnerable, by its icon or its text. A status of the built-in list is left to that list: a player who took it out attacks its bearer. | 1× bestätigt |
| TextAnswer\`1(ConcurrentDictionary\<uint, TAnswer\>, uint, Func\<string, TAnswer\>) | What judge makes of the status's English effect text when it needs nothing besides the text. | beschrieben |
| TextAnswer\`2(ConcurrentDictionary\<uint, TAnswer\>, uint, TArgument, Func\<string, TArgument, TAnswer\>) | What judge makes of the status's own English effect text and the argument, kept per status in known; the default when the sheet cannot be read. | beschrieben |
| TextHolds(System.Collections.Concurrent.ConcurrentDictionary\<uint, bool\>, StatusID, System.Text.RegularExpressions.Regex) | True when the status' English effect text matches the wording and does not describe a sleep; false when the sheet cannot be read. Answers are kept in the table given. | beschrieben |
| TextSays(System.Collections.Concurrent.ConcurrentDictionary\<uint, bool\>, StatusID, string) | Whether the status's own text in the English sheet holds the phrase, once per status and phrase. | beschrieben |
| TextSaysAny(ConcurrentDictionary\<uint, bool\>, StatusID, string\[\]) | Whether the status's English effect text contains any of the phrases, in any case. | beschrieben |
| TimedStatusLeft(IBattleChara, uint) | Seconds left on a timed status as the client counts them, any source; 0 when it is not there or has counted out. | 1× bestätigt |
| TryGetStatusRow(uint, out StatusRow) | = (\_statusSheet ??= Service.GetSheet\<StatusRow\>()).TryGetRow(statusId, out row) | abgeleitet |
| TurnsWorseOnExpiry(StatusID) | Concept 07, "Reinigung oder Heilung" (A574): whether this status turns into something worse when it runs out, by its own text in the English status sheet - a Deep Freeze, a Sleep, a detonation. | beschrieben |
| UnableToExecuteActions(uint) | Whether the status's own effect text in the client's English sheet says the bearer is "unable to execute actions", whatever language the client shows: Out of the Action without the LockActions flag, Fetters 3755, Bonds of Loathing and … | beschrieben |
| WalkingDeadCarriedBySelfHeal(IBattleChara, out string) | Whether a Walking Dead bearer is still carried by his own attacks, and if not, why. | beschrieben |
| WalkingDeadIsSecured(IBattleChara) | Whether the healing Walking Dead asks of darkKnight - his maximum HP within its ten seconds - is secured, so that the death his Living Dead waits for may come (concept 09, "Die Living-Dead-Rückhaltung", case 1b, A1324): he carries himself … | 1× bestätigt |
| WalkingDeadRisk(IBattleChara) | What leaves the healing of WalkingDeadIsSecured open; empty when it is secured. | 1× bestätigt |
| WillStatusEnd(IBattleChara, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the character any more in time seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| WillStatusEndGCD(IBattleChara, uint, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the character any more in gcdCount GCDs plus offset seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| Without(StatusID\[\], StatusID\[\]) | Returns the first list without the statuses of the second, in the same order. | beschrieben |
