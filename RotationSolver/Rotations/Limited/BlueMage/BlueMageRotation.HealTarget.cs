using CombatRole = RotationSolver.Engine.Data.CombatRole;

namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>
	/// Whether the player's own health, carried forward by its measured trend over seconds, falls into the heal chain's
	/// critical class (concept 07). False while health is not falling on balance, true once the forecast time to death
	/// has run out.
	/// </summary>
	protected static bool PlayerFallsWithin(float seconds)
	{
		var player = Player;
		if (player == null)
		{
			return false;
		}

		var ttk = player.GetCorrectedTTK();
		if (float.IsNaN(ttk))
		{
			return false;
		}

		if (ttk <= 0f)
		{
			return true;
		}

		var left = player.GetEffectiveHpPercent() * Math.Max(0f, 1f - (seconds / ttk));
		return left <= HealthForDyingTanks * 100f;
	}

	/// <summary>
	/// Whether White Wind, which heals everyone in reach by the caster's current HP, fills every hurt member there (concept 01,
	/// "Gruppenheilung, Reihenfolge").
	/// </summary>
	protected bool WhiteWindFillsEveryone
	{
		get
		{
			if (Player is not { } player)
			{
				return false;
			}

			foreach (var member in PartyMembers)
			{
				if (member is { IsDead: false } && member.MaxHp - member.CurrentHp > player.CurrentHp
					&& Vector3.Distance(player.Position, member.Position) - member.HitboxRadius <= WhiteWindPvE.TargetInfo.EffectRange)
				{
					return false;
				}
			}

			return true;
		}
	}

	/// <summary>
	/// Moon Flute's Waxing and Waning Nocturne and the damage it adds, from its effect text; false when the text states them
	/// not.
	/// </summary>
	protected bool TryMoonFluteText(out float damageUp, out float waxing, out float waning)
	{
		waxing = 0f;
		waning = 0f;
		return ActionTooltip.TryStatedDamageUp(MoonFlutePvE.ID, out damageUp)
			& ActionTooltip.TryStatedDuration(MoonFlutePvE.ID, out waxing)
			& ActionTooltip.TrySecondStatedDuration(MoonFlutePvE.ID, out waning);
	}

	/// <summary>
	/// Whether the member to cleanse stands in Exuviation's reach around the player: the spell takes no target, so it goes out
	/// on the player, and without the member in reach it does nothing for him (concept 07, "Wer reinigt", A1694).
	/// </summary>
	protected bool ExuviationReachesDispelTarget => Player is { } player && DataCenter.DispelTarget is { } member
		&& Vector3.Distance(player.Position, member.Position) - member.HitboxRadius <= ExuviationPvE.TargetInfo.EffectRange;
}
