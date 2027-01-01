namespace RotationSolver.Rotations.Duties;

/// <summary>
/// Concept 03, "Sternenregen vor einer laufenden Phantom-Genesung" (A885): Starfall, which costs up to nine tenths of
/// your HP, waits for the last GCD before a running Phantom Rejuvenation heals, while its card outlasts that heal. And
/// "Sternenregen nur, wo er dich nicht umbringt" (A1717): below nine tenths it kills you, above it leaves at most one.
/// </summary>
public sealed partial class PhantomDefault
{
	private bool _starfallWaitWritten;

	// The share of the maximum HP Starfall costs (41640: "up to 90% of maximum HP").
	private const float StarfallCost = 0.9f;

	/// <summary>
	/// Returns whether Starfall should wait because a running Phantom Rejuvenation will heal the player later than the
	/// next GCD and before the Starfall card runs out. Writes one trace line per wait.
	/// </summary>
	private bool StarfallWaitsForRejuvenation()
	{
		var heal = StatusHelper.PlayerStatusTime(false, StatusID.PhantomRejuvenation);
		var card = StatusHelper.PlayerStatusTime(false, StatusID.PredictionOfStarfall);
		if (heal <= DataCenter.DefaultGCDTotal || card <= heal)
		{
			_starfallWaitWritten = false;
			return false;
		}

		if (!_starfallWaitWritten)
		{
			_starfallWaitWritten = true;
			DefenseTrace.Line($"starfall: waits for phantom rejuvenation, which heals in {heal:F1} s | card {card:F1} s left");
		}

		return true;
	}

	/// <summary>
	/// Returns whether the player lives through Starfall now and through the time until the next heal: under an
	/// invulnerability, or above its cost with a heal close by - a Phantom Rejuvenation ending within a GCD, or a living
	/// healer in the party, the player counted - while no enemy attacks him, no damage over time runs on him and no hit on the
	/// party is announced before that heal.
	/// </summary>
	private bool StarfallSurvived()
	{
		if (HasTankInvuln)
		{
			return true;
		}

		if (Player is not { } player || ObjectHelper.GetPlayerHealthRatio() <= StarfallCost)
		{
			return false;
		}

		var gcd = DataCenter.DefaultGCDTotal;
		var rejuvenation = StatusHelper.PlayerStatusTime(false, StatusID.PhantomRejuvenation);
		var heal = rejuvenation > 0f && rejuvenation <= gcd ? rejuvenation : DataCenter.AnyLivingHealer(false) ? 2f * gcd : 0f;
		return heal > 0f && !DotOnParty.AnyDotOn(player.EntityId) && !DataCenter.AnyEnemyAttacks(player.GameObjectId)
			&& !DataCenter.IsHostileCastingAOE && !MergedStatus.HasFlag(AutoStatus.DefenseArea) && DataCenter.BMRNextRaidwideIn > heal;
	}

	/// <summary>Returns whether the Oracle's own invulnerability is ready and set aside for Starfall.</summary>
	private bool InvulnerabilityKeptForStarfall()
	{
		return SaveInvulnForStarfall && InvulnerabilityPvE.IsEnabled && InvulnerabilityPvE.Setting.ActionCheck?.Invoke() != false
			&& !InvulnerabilityPvE.Cooldown.IsCoolingDown;
	}

	/// <summary>
	/// Plays Starfall as the last card, where letting it lapse costs damage over time: behind the Oracle's own
	/// invulnerability if that is ready, else only above the HP it costs. Below them it kills at once, and the damage over
	/// time can be healed against.
	/// </summary>
	private bool LastCardStarfall(out IAction? act)
	{
		return InvulnerabilityPvE.CanUse(out act, targetOverride: TargetType.Self)
			|| (ObjectHelper.GetPlayerHealthRatio() > StarfallCost && StarfallPvE.CanUse(out act));
	}
}
