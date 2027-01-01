using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons.GameHelpers;
namespace RotationSolver.Updaters;

internal static partial class CancelCastUpdater
{
	// The heal being cast: on whom or around whom and how far, when it began, whether it is a downtime heal, and whether the
	// trace has named it.
	private static (uint Action, ulong Target, float Elapsed, DateTime Start, bool Area, float Radius, bool Downtime, bool Traced, bool Kept) _healCast;

	// Whoever needed the heal when its cast began: his HP then and what others had healed him by. One for a single-target heal.
	private static readonly Dictionary<ulong, (uint Hp, uint FromOthers)> _healNeededBy = [];

	/// <summary>
	/// "Stop GCD heals once the target is above the threshold": whoever the heal being cast reaches needed it when the cast
	/// began, healing by others has landed on him since, his health is above what it was then, and nobody in its reach needs
	/// it any longer (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben", A545, A1730).
	/// </summary>
	/// <remarks>
	/// <para>It used to ask whether anybody still called for a heal spell. That flag reads the forecast as well, and the
	/// forecast drops out as soon as a falling trend levels off - with nobody healed, a heal begun for a predicted
	/// danger was broken off and begun again at the next hit. It also broke off casts that are no threshold heal at
	/// all: a barrier on a tank at full health, such as the Adloquium before Recitation runs out (A314). Both stayed
	/// hidden while the setting had no effect; it only reaches the casts since upstream 7.5.7.5 (A332).</para>
	///
	/// <para>Then it took any rise of the target's health for healing, and the own heal in flight for a need met. The
	/// option's text names another healer's healing. In one evening's log ten of eleven "heal stopped" came after the
	/// cast's own effect had arrived - the server had resolved it, the game ignored the cancel and the heal landed in
	/// full -, set off by the tick of natural regeneration (1 % of maximum HP) and the own heal counted ahead. So a cast whose
	/// own effect has arrived is no longer judged, and only healing by another counts (<see cref="HealFromOthers"/>).</para>
	///
	/// <para>An area heal runs on while area damage on the party is announced: it is the cushion or the barrier for it then.</para>
	/// </remarks>
	private static bool HealMadeNeedlessByOthers(IPlayerCharacter player, IBattleChara? castTarget)
	{
		if (!Service.Config.StopHealingAfterThresholdExperimental2
			|| ((ActionID)player.CastActionId).GetActionFromID(true, RotationUpdater.CurrentRotationActions, RotationUpdater.CurrentDutyRotationActions)
				is not IBaseAction heal)
		{
			return false;
		}

		var area = !heal.Setting.GCDSingleHeal;
		if (area ? heal.Action.EffectRange == 0 || !ActionTooltip.TryStatedDirectHeal(player.CastActionId, out _) : castTarget == null)
		{
			return false;
		}

		// A cast is new when it is not the one recorded or its bar has started over.
		var center = castTarget ?? player;
		if (_healCast.Action != player.CastActionId || _healCast.Target != center.GameObjectId || player.CurrentCastTime < _healCast.Elapsed)
		{
			_healCast = (player.CastActionId, center.GameObjectId, player.CurrentCastTime, DateTime.UtcNow.AddSeconds(-player.CurrentCastTime),
				area, heal.Action.EffectRange, CustomRotation.IsDowntimeHeal(player.CastActionId, center.GameObjectId), false, false);
			_healNeededBy.Clear();
			NoteHealNeeds(center);
			return false;
		}

		_healCast.Elapsed = player.CurrentCastTime;

		// The cast's own effect has arrived while its bar still runs: resolved, nothing left to stop.
		if ((uint)DataCenter.LastAction == player.CastActionId
			&& DataCenter.TimeSinceLastAction.TotalSeconds < player.CurrentCastTime)
		{
			return false;
		}

		if (!DataCenter.InCombat || _healNeededBy.Count == 0
			|| DataCenter.CommandNextAction?.AdjustedID == player.CastActionId
			|| (area && (DataCenter.AreaHitAnnounced || DataCenter.AreaHitPending))
			|| AnyoneNeedsHeal(center))
		{
			return false;
		}

		foreach (var (id, atStart) in _healNeededBy)
		{
			var member = area ? PartyMember(id) : center;
			if (member == null || member.CurrentHp <= atStart.Hp)
			{
				return false;
			}

			// The healing of others has to be what ends his need: he would still have it without them (A1318).
			HealFromOthers.Follow(member);
			if (!HealFromOthers.LandedSince(id, _healCast.Start) || !OthersMadeItNeedless(member, atStart.Hp, atStart.FromOthers))
			{
				if (!_healCast.Kept)
				{
					_healCast.Kept = true;
					DefenseTrace.Line($"heal kept: {member.Name.TextValue} rose from {atStart.Hp} to "
						+ $"{member.CurrentHp} HP during the cast, above the {(area ? "area" : "single")} heal threshold, not by the healing of others");
				}

				return false;
			}
		}

		if (!_healCast.Traced)
		{
			_healCast.Traced = true;
			DefenseTrace.Line((area
				? $"area heal stopped: others healed the {_healNeededBy.Count} member(s) who needed it"
				: $"heal stopped: {center.Name.TextValue} healed by others from {_healNeededBy[center.GameObjectId].Hp} to {center.CurrentHp} HP")
				+ $" after {player.CurrentCastTime:F1} of {player.TotalCastTime:F1} s cast, above the {(area ? "area" : "single")} heal threshold");
		}

		return true;
	}

	// Records everybody the heal reaches who needs it as its cast begins.
	private static void NoteHealNeeds(IBattleChara center)
	{
		if (!_healCast.Area)
		{
			NoteHealNeed(center);
			return;
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (AreaHealReaches(center, party[i]))
			{
				NoteHealNeed(party[i]);
			}
		}
	}

	/// <summary>
	/// Records the member with his HP and what others have healed him by so far, when he needs the heal whose cast just
	/// began.
	/// </summary>
	private static void NoteHealNeed(IBattleChara member)
	{
		if (NeedsHeal(member))
		{
			_healNeededBy[member.GameObjectId] = (member.CurrentHp, HealFromOthers.LandedTotal(member.GameObjectId));
		}
	}

	// Whether somebody the heal reaches now needs it: one who stepped hurt into an area heal's reach during the cast counts.
	private static bool AnyoneNeedsHeal(IBattleChara center)
	{
		if (!_healCast.Area)
		{
			return NeedsHeal(center);
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (AreaHealReaches(center, party[i]) && NeedsHeal(party[i]))
			{
				return true;
			}
		}

		return false;
	}

	// The edge of his hitbox counts as reached: where the game draws the line closer, the heal only runs to its end.
	private static bool AreaHealReaches(IBattleChara center, IBattleChara? member)
		=> member != null && Vector3.Distance(center.Position, member.Position) - member.HitboxRadius <= _healCast.Radius;

	/// <summary>
	/// Returns the living or dead party member with the given object id, or null when the party has none.
	/// </summary>
	private static IBattleChara? PartyMember(ulong id)
	{
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i]?.GameObjectId == id)
			{
				return party[i];
			}
		}

		return null;
	}

	// Whether he calls for the heal being cast: under the healing threshold of its kind, or for a downtime heal under that
	// heal's own line - its line may lie above the threshold, and by the threshold alone every such cast would be needless
	// from its start (A1406). `without` is a share of the maximum HP to leave out.
	private static bool NeedsHeal(IBattleChara target, float without = 0f)
	{
		if (_healCast.Area ? StateUpdater.NeedsAreaHealSpell(target, without) : StateUpdater.NeedsSingleHealSpell(target, without))
		{
			return true;
		}

		var actual = target.GetHealthRatio();
		return _healCast.Downtime && actual > 0f
			&& target.GetForecastHealthRatio(false) * Math.Max(0f, actual - without) / actual < Service.Config.HealWhenNothingTodoBelow;
	}

	// Whether he would still need the heal without what others brought him since the cast began - at most his whole
	// rise, as a heal beyond the maximum raises nothing (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig
	// gemacht haben", A1318). A rise natural regeneration carries over the threshold alone is no reason to stop: he
	// would stand just above it, without the heal.
	private static bool OthersMadeItNeedless(IBattleChara target, uint hpAtStart, uint fromOthersAtStart)
	{
		var landed = HealFromOthers.LandedTotal(target.GameObjectId) - fromOthersAtStart;
		var rise = target.CurrentHp - hpAtStart;
		return target.MaxHp > 0 && NeedsHeal(target, Math.Min(landed, rise) / (float)target.MaxHp);
	}
}
