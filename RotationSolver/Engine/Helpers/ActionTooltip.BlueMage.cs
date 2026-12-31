using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

// What a Blue Mage's effect texts state beyond the first potency: hits, raised potencies, boosts, knockback (concept 01,
// "Mondflöte" and "Zauber mit Rückstoß", A1511).
internal static partial class ActionTooltip
{
	private static readonly string[] Folds = ["", "", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten"];
	private static readonly Regex StatedFold = new(@"\b(?<value>[a-z]+)fold attack, each hit", RegexOptions.Compiled);
	private static readonly Regex StatedMimicryPotency = new(@"[Pp]otency is increased to (?<value>\d[\d,]*) when you are under the effect of Aetheric Mimicry: DPS", RegexOptions.Compiled);
	private static readonly Regex StatedStunnedPotency = new(@"[Pp]otency is increased to (?<value>\d[\d,]*) when target is stunned", RegexOptions.Compiled);
	private static readonly Regex StatedControlledPotency = new(@"[Pp]otency is increased to (?<value>\d[\d,]*) when enemies are", RegexOptions.Compiled);
	private static readonly Regex StatedWeatherPotency = new(@"[Pp]otency increases to (?<value>\d[\d,]*) during (?<weather>[^.\n]+)", RegexOptions.Compiled);
	private static readonly Regex StatedStackPotency = new(@"Execution at \d stacks increases potency to (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedMaximumStacks = new(@"Maximum Stacks: (?<value>\d+)", RegexOptions.Compiled);
	private static readonly Regex StatedChainRise = new(@"increasing potency of [A-Z]\w+ by (?<value>\d{1,3})%", RegexOptions.Compiled);
	private static readonly Regex StatedNextSpellShare = new(@"potency of the next [a-z ]*spell cast by (?<value>\d{1,3})%", RegexOptions.Compiled);
	private static readonly Regex StatedNextSpellPotency = new(@"potency of the next [a-z ]*spell cast by (?<value>\d{1,4})(?![\d%])", RegexOptions.Compiled);

	private static readonly Regex StatedSecondUse = new(@"again before its effect expires[^\n]*?potency of (?<value>\d[\d,]*)", RegexOptions.Compiled);

	private static readonly Dictionary<uint, int> _hits = [];

	/// <summary>The potency on the first enemy of the second use that ends a channel (Phantom Flurry).</summary>
	public static bool TrySecondUsePotency(uint actionId, out float potency) => TryStatedKept(actionId, StatedSecondUse, out potency);

	/// <summary>
	/// How many hits one use of <paramref name="actionId"/> lands on its target: three for "a threefold attack, each hit
	/// with a potency of 150", one where the text names no such count.
	/// </summary>
	public static int HitsOf(uint actionId)
	{
		lock (_gate)
		{
			if (_hits.TryGetValue(actionId, out var known))
			{
				return known;
			}
		}

		var text = Text(actionId);
		var match = StatedFold.Match(text);
		var hits = match.Success ? Math.Max(1, Array.IndexOf(Folds, match.Groups["value"].Value)) : 1;
		if (text.Length > 0)
		{
			lock (_gate)
			{
				_hits[actionId] = hits;
			}
		}

		return hits;
	}

	/// <summary>The potency the text raises the action to under damage mimicry (Matra Magic).</summary>
	public static bool TryMimicryPotency(uint actionId, out float potency) => TryStatedKept(actionId, StatedMimicryPotency, out potency);

	/// <summary>The potency the text raises the action to on a stunned target (Sharpened Knife).</summary>
	public static bool TryStunnedPotency(uint actionId, out float potency) => TryStatedKept(actionId, StatedStunnedPotency, out potency);

	/// <summary>The potency of the last use in a chain of stacks, and the stacks it takes (Winged Reprobation).</summary>
	public static bool TryStackPotency(uint actionId, out float potency, out float stacks)
		=> TryStatedKept(actionId, StatedStackPotency, out potency) & TryStatedKept(actionId, StatedMaximumStacks, out stacks);

	/// <summary>The potency the text raises the action to on enemies under a control effect (both Knight's Tours).</summary>
	public static bool TryControlledPotency(uint actionId, out float potency) => TryStatedKept(actionId, StatedControlledPotency, out potency);

	/// <summary>What each use raises the next one of the same action by, in percent (Surpanakha).</summary>
	public static bool TryChainRise(uint actionId, out float percent) => TryStatedKept(actionId, StatedChainRise, out percent);

	/// <summary>What the action raises the next spell by, in percent (Bristle, Whistle).</summary>
	public static bool TryNextSpellShare(uint actionId, out float percent) => TryStatedKept(actionId, StatedNextSpellShare, out percent);

	/// <summary>What the action adds to each hit of the next spell, in potency (Tingle).</summary>
	public static bool TryNextSpellPotency(uint actionId, out float potency) => TryStatedKept(actionId, StatedNextSpellPotency, out potency);

	/// <summary>
	/// The potency the text raises the action to in one of the weathers it names, when <paramref name="weather"/> - its
	/// English name - is one of them (Sea Shanty). Whole words: "Thunder" is not "thunderstorms".
	/// </summary>
	public static bool TryWeatherPotency(uint actionId, string weather, out float potency)
	{
		if (weather.Length == 0 || !TryStatedKept(actionId, StatedWeatherPotency, out potency))
		{
			potency = 0f;
			return false;
		}

		var named = StatedWeatherPotency.Match(Text(actionId)).Groups["weather"].Value;
		return Regex.IsMatch(named, $@"\b{Regex.Escape(weather)}\b", RegexOptions.IgnoreCase);
	}

	/// <summary>Whether the text says the action knocks its targets back.</summary>
	public static bool KnocksBack(uint actionId) => Text(actionId).Contains("knockback", StringComparison.Ordinal);

	/// <summary>Whether the text says the knockback takes party members too (Malediction of Water).</summary>
	public static bool KnocksMembersBack(uint actionId) => Text(actionId).Contains("knockback to all enemies and party members", StringComparison.Ordinal);

	/// <summary>Whether the text says the action's stun lands on a target that resists stuns (Perpetual Ray).</summary>
	public static bool IgnoresStunResistance(uint actionId) => Text(actionId).Contains("Ignores target's Stun resistance", StringComparison.Ordinal);

	/// <summary>Whether the text of <paramref name="actionId"/> calls its chance to land low.</summary>
	public static bool HasLowChance(uint actionId)
		=> Text(actionId).Contains("Chance of successful attack is low", StringComparison.Ordinal);
}
