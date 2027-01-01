using RotationSolver.Engine.State;

namespace RotationSolver.Rotations.Healer.Scholar;

public partial class ScholarRotation
{
	static partial void ModifySeraphismPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: its effects are on the player alone, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
	/// <summary>
	/// Whether Biolysis may go: strengthened by Recitation, or while Expedient, which grants it, stays away longer than the gap
	/// Biolysis leaves between its own damage and its recast. A cast given up for less than that loses more than the later
	/// one gains (concept 25, "PvP: Jobs", A1509).
	/// </summary>
	private protected bool BiolysisPays
	{
		get
		{
			if (!ExpedientPvP.IsEnabled || StatusHelper.PlayerHasStatus(true, StatusID.Recitation_3094))
			{
				return true;
			}

			_ = ActionTooltip.TryStatedDuration((uint)ActionID.BiolysisPvP, out var lasts);
			return ExpedientPvP.Cooldown.RecastTimeRemain > BiolysisPvP.Cooldown.RecastTimeOneChargeRaw - lasts;
		}
	}

	/// <summary>
	/// Whether another enemy stands in reach of Deployment Tactics around the target and does not carry the player's Biolysis.
	/// </summary>
	private protected static readonly Func<IBattleChara, bool> SpreadsBiolysis = static target =>
		AnotherWithout(DataCenter.AllHostileTargets, target, StatusID.Biolysis_3089);

	/// <summary>
	/// Whether the member carries the player's Galvanize and another in reach of Deployment Tactics around him does not.
	/// </summary>
	private protected static readonly Func<IBattleChara, bool> SpreadsGalvanize = static member =>
		member.HasStatus(true, StatusID.Galvanize_3087) && AnotherWithout(DataCenter.PartyMembers, member, StatusID.Galvanize_3087);

	/// <summary>Whether the member lacks the player's Galvanize.</summary>
	private protected static readonly Func<IBattleChara, bool> WithoutGalvanize = static member =>
		!member.HasStatus(true, StatusID.Galvanize_3087);

	/// <summary>
	/// True when at least one living character other than the centre stands within the effect radius of Deployment
	/// Tactics (PvP) around it and lacks the given status applied by the player.
	/// </summary>
	private static bool AnotherWithout(IReadOnlyList<IBattleChara> around, IBattleChara centre, StatusID status)
	{
		var reach = EffectRangeOf((uint)ActionID.DeploymentTacticsPvP);
		for (var i = 0; i < around.Count; i++)
		{
			var other = around[i];
			if (other is { IsDead: false } && other.GameObjectId != centre.GameObjectId
				&& Vector3.Distance(other.Position, centre.Position) <= reach && !other.HasStatus(true, status))
			{
				return true;
			}
		}

		return false;
	}
}
