using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

internal static partial class ActionTooltip
{
	// Embolden names the caster's own share first and the party's after it, so the last one of the sentence counts.
	private static readonly Regex StatedRaidDamage = new(@"damage (?:dealt|taken|you deal)[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedRaidCritical = new(@"critical hit(?: rate|s)[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedRaidDirect = new(@"direct hit rate[^.\n]* by (?<value>\d+)%", RegexOptions.Compiled);

	// Radiant Finale by Coda, Technical Finish by steps: the last line is the full one.
	private static readonly Regex StatedRaidByCount = new(@"\d (?:Coda|Steps?): (?<value>\d+)%", RegexOptions.Compiled | RegexOptions.RightToLeft);

	/// <summary>Whether <paramref name="actionId"/> is a song: its text grants Repertoire while it runs.</summary>
	public static bool GrantsRepertoire(uint actionId)
	{
		return Text(actionId).Contains("chance to grant Repertoire", StringComparison.Ordinal);
	}

	// A buff names the damage dealt, the damage of the player on the target or the damage the target takes; a defence that reduces
	// damage taken, or raises critical hits as its side effect ("and increases ..."), is none.
	private static readonly Regex StatedDamageBuff = new(
		@"(?:Increases|increasing) (?:damage dealt|damage you deal|target's damage taken|critical hit rate|direct hit rate|rate at which target takes critical hits)[^.\n]* by \d+%",
		RegexOptions.Compiled);

	private const float DirectHitBonus = 0.25f;
	private const float LeastCriticalBonus = 0.4f;

	/// <summary>
	/// Gives what the damage buff of actionId adds to the damage under it, as a share: its stated percent, the full one
	/// where it grows by Coda or steps, else critical hits times 0.4 plus direct hits times 0.25. 0 where none is
	/// stated. Only for a buff: a text that lowers damage dealt or taken by a percent gives a share too.
	/// </summary>
	public static float RaidBuffShare(uint actionId)
	{
		return TryStatedKept(actionId, StatedRaidDamage, out var percent) ? percent / 100f
			: TryStatedKept(actionId, StatedRaidByCount, out percent) ? percent / 100f
			: (TryStatedKept(actionId, StatedRaidCritical, out percent) ? percent / 100f * LeastCriticalBonus : 0f)
				+ (TryStatedKept(actionId, StatedRaidDirect, out percent) ? percent / 100f * DirectHitBonus : 0f);
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> says itself that it raises the player's damage: No Mercy, Fight or Flight, Devilment, Starry
	/// Muse, Trick Attack and Kunai's Bane carry no status whose text says it (concept 03, "K1, erster Schritt – Grundlagen", A1474).
	/// </summary>
	public static bool RaisesDamage(uint actionId)
	{
		return StatedDamageBuff.IsMatch(Text(actionId));
	}

	/// <summary>Whether the damage buff of <paramref name="actionId"/> reaches the party: it lies on the members, or on the enemy
	/// for whoever hits it - not only for the caster, as Kunai's Bane does.</summary>
	public static bool ReachesParty(uint actionId)
	{
		var text = Text(actionId);
		return text.Contains("nearby party members", StringComparison.Ordinal)
			|| text.Contains("target's damage taken", StringComparison.Ordinal)
			|| text.Contains("target takes critical hits", StringComparison.Ordinal);
	}
}
