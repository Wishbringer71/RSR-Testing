using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

internal static partial class ActionTooltip
{
	// Embolden names the caster's own share first and the party's after it, so the last one of the sentence counts.
	private static readonly Regex StatedRaidDamage = new(@"damage (?:dealt|taken)[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedRaidCritical = new(@"critical hit(?: rate|s)[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedRaidDirect = new(@"direct hit rate[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);

	// Radiant Finale by Coda, Technical Finish by steps: the last line is the full one.
	private static readonly Regex StatedRaidByCount = new(@"\d (?:Coda|Steps?): (?<value>\d+)%", RegexOptions.Compiled | RegexOptions.RightToLeft);

	/// <summary>Whether <paramref name="actionId"/> is a song: its text grants Repertoire while it runs.</summary>
	public static bool GrantsRepertoire(uint actionId)
	{
		return Text(actionId).Contains("chance to grant Repertoire", StringComparison.Ordinal);
	}

	private const float DirectHitBonus = 0.25f;
	private const float LeastCriticalBonus = 0.4f;

	/// <summary>
	/// What the raid buff of <paramref name="actionId"/> adds to the damage under it, as a share: its stated percent of
	/// damage, of critical hits times the least a critical hit adds, or of direct hits times the quarter one adds
	/// (concept 03, "K1, erster Schritt – Grundlagen", A1466). 0 where its text states none.
	/// </summary>
	public static float RaidBuffShare(uint actionId)
	{
		return TryStatedKept(actionId, StatedRaidDamage, out var percent) ? percent / 100f
			: TryStatedKept(actionId, StatedRaidByCount, out percent) ? percent / 100f
			: TryStatedKept(actionId, StatedRaidCritical, out percent) ? percent / 100f * LeastCriticalBonus
			: TryStatedKept(actionId, StatedRaidDirect, out percent) ? percent / 100f * DirectHitBonus
			: 0f;
	}
}
