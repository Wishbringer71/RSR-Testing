using Dalamud.Interface.Colors;
namespace RotationSolver.Rotations.Ranged.Dancer;

public partial class DancerRotation
{
	// Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", Tanzabschlüsse (A1428). No finish while
	// it would reach an enemy it has to spare; no dance begins then either, because it could not be ended. Every finish
	// reaches the same 15 yalms, so the standard one answers for the dance. In a countdown the dance begins all the same.
	private static bool FinishMayLand
		=> DataCenter.CurrentRotation is not DancerRotation dancer || !dancer.DoubleStandardFinishPvE.TargetInfo.FinishHitsSpared();

	private static bool DanceMayBegin => Service.CountDownTime > 0 || FinishMayLand;

	private static bool TechnicalDanceMayBegin => DanceMayBegin && !AnotherTechnicalFinishOutlastsTheDance;

	// Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist" (A1581): the buff of this dance comes with
	// its finish. The dance waits while another dancer's finish would still run then, is on its way, or is being danced.
	private protected static bool AnotherTechnicalFinishOutlastsTheDance
	{
		get
		{
			if (Player is not { } player)
			{
				return false;
			}

			if (ArrivingStatuses.Arrives(player, StatusID.TechnicalFinish)
				|| player.StatusTime(false, StatusID.TechnicalFinish) > DowntimeHold.DanceSeconds)
			{
				return true;
			}

			foreach (var member in DataCenter.PartyMembers)
			{
				if (member.GameObjectId != player.GameObjectId && !member.IsDead
					&& (member.HasStatus(false, StatusID.TechnicalStep) || ArrivingStatuses.Arrives(member, StatusID.TechnicalStep)))
				{
					return true;
				}
			}

			return false;
		}
	}

	static partial void ModifyStandardStepPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => DanceMayBegin;
	}

	// Tillana and Finishing Move hold nobody in the dance: they wait for an enemy in their reach, and go without one only
	// with the last GCD their status leaves, for the Esprit and the buff they still give.
	private static bool FinishHitsOrRunsOut(StatusID ready)
	{
		if (!FinishMayLand)
		{
			return false;
		}

		if (DataCenter.CurrentRotation is not DancerRotation dancer || StatusHelper.PlayerWillStatusEndGCD(1, 0, true, ready))
		{
			return true;
		}

		var reach = dancer.FinishingMovePvE.TargetInfo.EffectRange;
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy is { IsDead: false } && enemy.DistanceToPlayer() <= reach)
			{
				return true;
			}
		}

		return false;
	}

	// The statuses that make a member a poor partner - the same set the partner choice skips
	// (ActionTargetInfo.FindDancePartner): Weakness and Brink of Death after a raise, and Damage Down.
	private static bool IsHamperedPartner(IBattleChara member)
		=> member.HasStatus(false, StatusID.DamageDown_2911, StatusID.DamageDown, StatusID.Weakness, StatusID.BrinkOfDeath);

	// Also not another dancer, nor another dancer's partner - the first choice skips both
	// (ActionTargetInfo.FindDancePartner). Counted as available, with a second dancer in the party a
	// partner of the other ranked above ours ended our partnership every 30 s, and Closed Position then
	// picked the same partner again (review of A186). And not out of Closed Position's range, for the
	// same reason: the choice skips them too (A223).
	/// <summary>
	/// Returns whether a member can be the dance partner now: not the player, alive, without Weakness, Brink of Death
	/// or Damage Down, targetable, within the given range and without Dance Partner or Closed Position. Another dancer
	/// who has no partner counts as available.
	/// </summary>
	private static bool IsAvailablePartner(IBattleChara member, float range)
		=> member != Player && !member.IsDead && !IsHamperedPartner(member) && !member.IsConditionCannotTarget()
			&& member.DistanceToPlayer() <= range
			&& !member.HasStatus(false, StatusID.DancePartner, StatusID.ClosedPosition);

	// A member's place in the dance partner priority: the index of the first job of theirs in the list.
	// The partner named in the settings stands before all of them (concept 01, DNC, "Tanzpartner neu wählen", A1695).
	private static int DancePartnerRank(IBattleChara member, string namedPartner)
	{
		if (namedPartner.Length > 0 && member.Name.ToString() == namedPartner)
		{
			return -1;
		}

		var priority = OtherConfiguration.DancePartnerPriority;
		for (var i = 0; i < priority.Count; i++)
		{
			if (member.IsJobs(priority[i]))
			{
				return i;
			}
		}

		return int.MaxValue;
	}

	/// <summary>
	/// The member named in the rotation's settings while he can be the partner now, else null: the priority list then chooses.
	/// </summary>
	private protected IBattleChara? NamedDancePartner(string namedPartner)
	{
		if (namedPartner.Length == 0)
		{
			return null;
		}

		foreach (var member in PartyMembers)
		{
			if (member.Name.ToString() == namedPartner && IsAvailablePartner(member, ClosedPositionPvE.TargetInfo.Range))
			{
				return member;
			}
		}

		return null;
	}

	// The partner is looked up among everyone targetable, not only the party list: a Duty Support
	// partner is not in PartyMembers unless NPCs are counted as party members, and reading it from
	// there took a living partner for a lost one - Ending, Closed Position on the same NPC, and again
	// once the recast allowed (review of A186).
	private static IBattleChara? OwnDancePartner()
	{
		foreach (var member in DataCenter.AllTargets)
		{
			if (member != null && member.HasStatus(true, StatusID.DancePartner))
			{
				return member;
			}
		}

		return null;
	}

	/// <summary>
	/// Whether a change now would only take from <paramref name="partner"/>: Ending removes this dancer's Standard Finish and
	/// Devilment from them at once (measured, 21 of 21), and a new partner gets neither damage nor Esprit before the next
	/// Standard Finish or Devilment. So it waits for the last two weave windows before the dance - two, because Ending and
	/// Closed Position both have to fit, and a dance without a partner gives its finish to nobody.
	/// </summary>
	private bool PartnerKeepsBuffs(IBattleChara partner)
	{
		if (partner.HasStatus(true, StatusID.Devilment))
		{
			return true;
		}

		return partner.HasStatus(true, StatusID.StandardFinish, StatusID.StandardFinish_2105)
			&& !StandardStepPvE.Cooldown.WillHaveOneChargeGCD(1)
			&& !(IsBurst && TechnicalStepPvE.EnoughLevel && TechnicalStepPvE.Cooldown.WillHaveOneChargeGCD(1));
	}

	/// <summary>
	/// Whether the current dance partnership should be ended so Closed Position can pick again (concept 01, DNC,
	/// "Tanzpartner neu wählen"): the partner is dead or gone; or Closed Position is ready, the partner loses nothing
	/// by it (PartnerKeepsBuffs) and another member can be the partner while this one carries Weakness, Brink of Death
	/// or Damage Down or stands behind him in rank. The member named in the settings stands before every rank, then the
	/// dance partner priority list. Never while dancing.
	/// </summary>
	/// <param name="namedPartner">The partner named in the rotation's settings. A partner by that name is
	/// only replaced for death or weakness, never for a higher place in the priority list.</param>
	protected bool DancePartnerNeedsChange(string namedPartner)
	{
		if (!HasClosedPosition || IsDancing || !EndingPvE.EnoughLevel)
		{
			return false;
		}

		var partner = OwnDancePartner();
		if (partner == null || partner.IsDead)
		{
			return true;
		}

		if (ClosedPositionPvE.Cooldown.IsCoolingDown || PartnerKeepsBuffs(partner))
		{
			return false;
		}

		var hampered = IsHamperedPartner(partner);
		var partnerRank = DancePartnerRank(partner, namedPartner);
		foreach (var member in PartyMembers)
		{
			if (member == partner || !IsAvailablePartner(member, ClosedPositionPvE.TargetInfo.Range))
			{
				continue;
			}

			if (hampered || DancePartnerRank(member, namedPartner) < partnerRank)
			{
				return true;
			}
		}

		return false;
	}
}
