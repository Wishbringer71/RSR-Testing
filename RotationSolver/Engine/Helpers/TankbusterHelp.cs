using Player = ECommons.GameHelpers.Player;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Whether help from the player for another member's tankbuster is called for: the decision both the target selection
/// (<see cref="ActionTargetInfo"/>) and the check of an outward mitigation in the single defence
/// (<see cref="BaseAction"/>) read, so the two cannot disagree (concept 09, "Hilfe für das Ziel eines Tankbusters", A373).
/// </summary>
/// <remarks>
/// The facts come from <see cref="DataCenter"/> - whom a tankbuster is aimed at, whether he stands impervious past it,
/// what the measured hit leaves him -; the options and thresholds are read here.
/// </remarks>
internal static class TankbusterHelp
{
	/// <summary>
	/// A member a tankbuster is aimed at (<see cref="DataCenter.IsTankbusterAimedAt"/>) who needs help from you for it.
	/// Under "Spend only the mitigation a measured tankbuster needs" not one who takes every such hit under Hallowed
	/// Ground or Superbolide - a tank the hit cannot touch gets nothing from a mitigation on him -, and not one whose measured hit calls for no help (<see cref="MeasuredHitCallsForNoHelp"/>).
	/// </summary>
	internal static bool IsTargetToProtect(IBattleChara t)
	{
		return DataCenter.IsTankbusterAimedAt(t)
			&& !(Service.Config.HoldMitigationUnderInvulnerability
				&& (DataCenter.ImperviousPastAimedTankbuster(t) || MeasuredHitCallsForNoHelp(t)));
	}

	/// <summary>
	/// A member a tankbuster is aimed at whom <see cref="IsTargetToProtect"/> passed over, in the single defence the player
	/// has not commanded. Not taken back by the attacked target's fallback: a BossModReborn prediction keeps the healer's
	/// single defence open beside such a tankbuster (StateUpdater, review of A260), and through that fallback the help went
	/// to the tank the boss attacks all the same - Aquaveil on a tank under Hallowed Ground (A373). Heal paths and the area
	/// defence are not help for this hit.
	/// </summary>
	internal static bool NeedsNothingFromYou(IBattleChara t)
	{
		return !IBaseAction.HealPathRunning && !IBaseAction.AreaDefenceRunning && !IBaseAction.CommandedDefenceRunning
			&& DataCenter.IsTankbusterAimedAt(t) && !IsTargetToProtect(t);
	}

	/// <summary>
	/// Whether the single defence is open for tankbusters that only reach members who need nothing from you: at least one
	/// tankbuster is aimed at a party member, every one of them at a member <see cref="NeedsNothingFromYou"/> - those
	/// BossModReborn names among them -, and no BossModReborn tankbuster leaves its target open: that one may be a hit on
	/// someone else. Then an outward mitigation such as Reprisal has no hit to cover (A374, A1796).
	/// </summary>
	internal static bool OnlyForMembersNeedingNothing()
	{
		if (DataCenter.BMRTankbusterLeavesTargetOpen)
		{
			return false;
		}

		var any = false;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || !DataCenter.IsTankbusterAimedAt(member))
			{
				continue;
			}

			if (!NeedsNothingFromYou(member))
			{
				return false;
			}

			any = true;
		}

		return any;
	}

	/// <summary>
	/// Whether a tankbuster is aimed at someone and everyone aimed at takes it covered: without help on the enemy he does
	/// not end in the critical class. A hit the table has measured in this game version answers by what it leaves; one it
	/// has not, by a tank's big mitigation, Rampart or invulnerability standing until the hit. Anyone else is not covered
	/// without a figure: his own cover is smaller, and so is his health (concept 08, "Gegner-Debuffs am Tankbuster und am
	/// Raidwide", A1319).
	/// </summary>
	internal static bool EveryTankbusterIsCovered()
	{
		var any = false;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead)
			{
				continue;
			}

			var isPlayer = member.GameObjectId == Player.Object?.GameObjectId;
			var predictedOnPlayer = isPlayer && DataCenter.BMRTankbusterReachesPlayer;
			if (!predictedOnPlayer && !DataCenter.IsTankbusterAimedAt(member) && !AimedHitCallsForDefence(member, out _))
			{
				continue;
			}

			if (!TakesTankbusterCovered(member, predictedOnPlayer))
			{
				return false;
			}

			any = true;
		}

		return any;
	}

	/// <summary>
	/// True when a tankbuster on this member needs no help: the learned figure is confirmed and leaves him above the
	/// dying line or, for a tank, Rampart lasts until every hit has landed. False when he would fall below that line.
	/// </summary>
	private static bool TakesTankbusterCovered(IBattleChara member, bool predictedOnPlayer)
	{
		var isTank = member.IsJobCategory(JobRole.Tank);
		uint actionId;
		float left;
		if (isTank ? DataCenter.AimedTankbusterLeaves(member, out actionId, out _, out left)
			: DataCenter.AimedHitLeaves(member, out actionId, out _, out left, out _))
		{
			if (left <= Service.Config.HealthForDyingTanks)
			{
				return false;
			}

			if (isTank ? OtherConfiguration.TankbusterConfirmed(actionId) : OtherConfiguration.AimedHitConfirmed(actionId))
			{
				return true;
			}
		}

		if (!isTank)
		{
			return false;
		}

		var hitWithin = DataCenter.AimedTankbustersLandWithin(member);
		if (predictedOnPlayer)
		{
			hitWithin = Math.Max(hitWithin, DataCenter.BMRTankbusterOnPlayerIn + DataCenter.DefaultGCDTotal);
		}

		return TankbusterForecast.LongestCopy(member, StatusHelper.RampartStatus, false) >= hitWithin;
	}

	/// <summary>
	/// Whether a measured cast aimed at <paramref name="member"/>, a member who is no tank, calls for a defence: by the same
	/// verdict as help for a measured tankbuster (<see cref="MeasuredHitCallsForNoHelp"/>) - its share reaches a large
	/// shield's, or it would leave him under the single heal line -, or its figure is one the running game version has not
	/// confirmed (concept 13, "Auf einen Nicht-Tank gezielt", A540). <paramref name="what"/> names cast, share and what it
	/// leaves, for the trace.
	/// </summary>
	internal static bool AimedHitCallsForDefence(IBattleChara member, out string what)
	{
		what = string.Empty;
		if (!DataCenter.AimedHitLeaves(member, out var actionId, out var share, out var left, out var caster))
		{
			return false;
		}

		var confirmed = OtherConfiguration.AimedHitConfirmed(actionId);
		if (confirmed && !AimedHitIsWorthIt(share, left))
		{
			return false;
		}

		var name = Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(actionId) is { } row
			? row.Name.ToString()
			: string.Empty;
		what = $"aimed cast {name} #{actionId} by {caster?.Name.TextValue} at {member.Name.TextValue}: {share:P0} of max HP"
			+ $" for a non-tank, leaves {left:P0}" + (confirmed ? string.Empty : ", not confirmed in this game version");
		return true;
	}

	/// <summary>
	/// Whether a measured cast aimed at the player, a non-tank, calls for a defence (<see cref="AimedHitCallsForDefence"/>),
	/// or with <paramref name="members"/> one aimed at any other party member - the help a healer gives (A540).
	/// </summary>
	internal static bool AimedHitCallsForDefenceInParty(bool members)
	{
		var player = Player.Object;
		if (player != null && AimedHitCallsForDefence(player, out _))
		{
			return true;
		}

		if (!members)
		{
			return false;
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null && member.GameObjectId != player?.GameObjectId && AimedHitCallsForDefence(member, out _))
			{
				return true;
			}
		}

		return false;
	}

	// Whether a measured aimed hit is worth a cooldown: a large shield's share, or it leaves him under the single heal line.
	private static bool AimedHitIsWorthIt(float share, float left)
		=> share >= DefensiveValues.LargestStatedBarrierShare || left < Service.Config.HealthSingleSpell;

	/// <summary>
	/// Whether casts aimed at two or more living members who are no tanks land within the same global cooldown, each worth a
	/// mitigation by its measured size: a hit on the party, which one member's help does not cover. An unconfirmed figure
	/// does not count here - two bolts of a pack would else open the party's long cooldowns (concept 13, "Auf einen
	/// Nicht-Tank gezielt").
	/// </summary>
	internal static bool AimedHitsOnSeveral()
	{
		var hit = 0;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { } member && DataCenter.AimedHitLeaves(member, out var actionId, out var share, out var left, out _)
				&& OtherConfiguration.AimedHitConfirmed(actionId) && AimedHitIsWorthIt(share, left) && ++hit > 1)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether nothing but a barrier or mitigation keeps <paramref name="member"/> alive: an enemy attacks him, he is in the
	/// critical class, and no heal reaches him (concept 07, "Heilung, die nur geschwächt ankommt", A1641). An announced hit
	/// opens the defence without this; it stands for the attacks nothing announces.
	/// </summary>
	internal static bool OnlyProtectionHelps(IBattleChara member)
	{
		return DataCenter.TargetedPartyMembers.Contains(member.GameObjectId)
			&& member.HealingDoesNothing()
			&& member.IsInCriticalClass();
	}

	/// <summary>Whether a party member stands whom <see cref="OnlyProtectionHelps"/>.</summary>
	internal static bool OnlyProtectionHelpsSomeone()
	{
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { IsDead: false } member && OnlyProtectionHelps(member))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// True when another member's measured tankbuster needs no help from you: confirmed in this game version, below a
	/// large shield's share and leaving him at or above the single heal line; writes a trace line. False without a
	/// figure, for the player, for a commanded defence, and on the heal and area defence paths.
	/// </summary>
	private static bool MeasuredHitCallsForNoHelp(IBattleChara t)
	{
		if (IBaseAction.HealPathRunning || IBaseAction.AreaDefenceRunning || IBaseAction.CommandedDefenceRunning
			|| Player.Object is not { } self || t.GameObjectId == self.GameObjectId
			|| !DataCenter.AimedTankbusterLeaves(t, out var actionId, out var share, out var left))
		{
			return false;
		}

		var line = Service.Config.HealthSingleSpell;
		if (share >= DefensiveValues.LargestStatedBarrierShare || left < line)
		{
			return false;
		}

		// Small by a figure the running game version has not confirmed: the help goes as for an unmeasured tankbuster
		// (concept 13, "Stufe 2").
		if (!OtherConfiguration.TankbusterConfirmed(actionId))
		{
			DataCenter.NoteUnconfirmedReading($"help for {t.Name.TextValue} is not held", actionId, share);
			return false;
		}

		DataCenter.NoteTankbusterHelpHeld(t, actionId, share, left, line);
		return true;
	}
}
