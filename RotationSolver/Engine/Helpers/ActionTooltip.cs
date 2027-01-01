using Dalamud.Game;
using ECommons.DalamudServices;
using Lumina.Excel.Sheets;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// An action's effect text as its tooltip shows it at the player's synced level: the client's effect text
/// (ActionTransient, English sheet) evaluated by Dalamud's SeString evaluator. The evaluation fills in the figures a
/// level or trait decides, which the raw text - and ActionId.resx made from it - leaves blank ("a potency of .",
/// "Duration: s"). English whatever the client language, so a German client reads the same figures (A316, A342).
/// </summary>
/// <remarks>
/// What the game gives at runtime weighs more than a table fetched beforehand: it shows
/// the patch that is running. Whether the evaluation follows a level sync is not documented; a reader whose answer
/// depends on it says how it guards against a figure of the unsynced level.
/// </remarks>
internal static partial class ActionTooltip
{
	private static readonly Dictionary<(uint ActionId, (int Job, int Level) State), string> _texts = [];
	private static readonly Dictionary<(Regex Pattern, uint ActionId, (int Job, int Level) State, bool Highest), float> _statedFigures = [];
	private static readonly object _gate = new();

	private static readonly Regex StatedComboPotency = new(@"Combo Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedPotency = new(@"potency of (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedCurePotency = new(@"Cure Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedHealerCurePotency = new(@"[Cc]ure potency is increased to (?<value>\d[\d,]*) when you are under", RegexOptions.Compiled);
	private static readonly Regex StatedPositionalPotency = new(@"(?m)^(?<value>\d[\d,]*) when executed from a target's", RegexOptions.Compiled);
	private static readonly Regex StatedFuryPotency = new(@"Fury Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedGaugeGain = new(@"(?:Increases|increasing the) (?:[A-Z]\w+ )+Gauge by (?<value>\d+)", RegexOptions.Compiled);
	private static readonly Regex StatedGaugeCost = new(@"Gauge Cost: (?<value>\d+)", RegexOptions.Compiled);
	private static readonly Regex StatedHealthBelow = new(@"HP is below (?<value>\d{1,3})%", RegexOptions.Compiled);
	private static readonly Regex StatedPeakHealth = new(@"maximum value when the target has (?<value>\d{1,3})% HP or less", RegexOptions.Compiled);
	private static readonly Regex StatedRaisedPotencyLowHealth = new(@"[Pp]otency is increased to (?<value>\d[\d,]*) when your HP is below", RegexOptions.Compiled);
	private static readonly Regex StatedHealthCost = new(@"Consumes (?<value>\d{1,3})% of your maximum HP", RegexOptions.Compiled);
	private static readonly Regex DealsWithGuard = new(@"Ignores the effects of Guard|Removes (?:target's )?Guard|Removes Guard from|defensive bonus of Guard",
		RegexOptions.Compiled);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _handlesGuard = new();
	private static readonly Regex SetsCrowdControl = new(@"Additional Effect: (?:Stun|Bind|Heavy|Silence|Deep Freeze)\b|Forcibly transforms target",
		RegexOptions.Compiled);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _appliesCrowdControl = new();

	// "Cannot be executed while bound.", "Unable to cast if bound."
	private static readonly Regex BarredWhileBound = new(@"\b(?:while|if) bound\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _barredWhileBound = new();
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _statesDamage = new();
	private static readonly Regex DealsWord = new(@"\b(?:deals?|dealing|delivers?|delivering)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
	private static readonly HashSet<(uint ActionId, int Level)> _unreadPotency = [];
	private static readonly Regex StatedFalloff = new(@"(?<value>\d{1,2})% less for all remaining enemies", RegexOptions.Compiled);
	private const string DamageAreaText = "enemies who enter";
	private static readonly Regex AdditionalDamageArea = new(@"Additional Effect: Creates [^.]*enemies who enter", RegexOptions.Compiled);
	private static readonly Regex StatedHighestPotency = new(@"Potency increases up to (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedDuration = new(@"Duration: (?<value>\d{1,3})s", RegexOptions.Compiled);
	private static readonly Regex StatedManaGain = new(@"(?:White|Black) Mana by (?<value>\d+)", RegexOptions.Compiled);
	private static readonly Regex StatedDamageOverTime = new(@"(?<!Cure )Potency: (?<tick>\d[\d,]*)\s+Duration: (?<seconds>\d{1,3})s", RegexOptions.Compiled);
	private static readonly Regex PotencyWord = new(@"[Pp]otenc", RegexOptions.Compiled);
	private static readonly Regex ConditionalWording = new(@"\b(when|while|increase[sd]?|over time|fold|each hit|[Cc]ombo|rear|flank|front|[Bb]onus|[Cc]ure)\b", RegexOptions.Compiled);
	private static readonly Regex StatedFixedDamage = new(@"fixed (?<value>\d[\d,]*) points of", RegexOptions.Compiled);
	private static readonly Regex StatedPercent = new(@"(?<value>\d{1,3})%", RegexOptions.Compiled);
	private static readonly Regex StatedHealthShare = new(@"(?:dealing|equal to) (?<shares>[^.|\n]*?) of (?:their|target's) (?:current )?HP", RegexOptions.Compiled);
	private static readonly Regex StatedDamageUp = new(@"increasing damage dealt by (?<value>\d{1,3})%", RegexOptions.Compiled);
	private const string IgnoresHigherLevelText = "no effect on enemies whose level is higher than your own";
	private static readonly Regex StatedLevelMultiple = new(@"level must be a multiple of (?<value>\d{1,3})", RegexOptions.Compiled);
	private static readonly Regex StatedUndeadPotency = new(@"[Pp]otency increases to (?<value>\d[\d,]*) when used against undead", RegexOptions.Compiled);
	private const string DiminishingText = "Repeated use";
	// A832: a sentence that begins with "Deals" - the action itself deals the damage around the player. Not "creating a
	// Stellar Burst that deals ...": that damage falls where a placed object is (Stellar Detonation, 8324), and the party is
	// healed there.
	private static readonly Regex DamagesAllNearby = new(@"(?:^|\.\s)Deals [^.]*damage[^.]*to all nearby enemies", RegexOptions.Compiled | RegexOptions.Multiline);

	// The wording of a weaponskill: "Delivers an attack ... to all nearby enemies" (A1428).
	private static readonly Regex AttacksAllNearby = new(@"(?:^|\.\s)Delivers an attack[^.]*to all nearby enemies", RegexOptions.Compiled | RegexOptions.Multiline);

	// The other wordings of an attack without a target of its own in PvP: "a flurry of blade strikes on nearby enemies",
	// "Afflicts nearby enemies with ...", "to all enemies in a straight line before and behind you" (concept 25, A1496).
	private static readonly Regex StrikesEnemiesUnaimed = new(@"\bon nearby enemies|Afflicts nearby enemies|to all enemies in a straight line", RegexOptions.Compiled);

	// The Beastmaster's Gauge, the one text of the sheet that begins so (concept 03, A1523).
	private static readonly Regex Investigates = new(@"^Investigates\b", RegexOptions.Compiled);

	// Where the game's text module keeps the two parameters the effect texts ask for (FFXIVClientStructs, MacroDecoder.cs;
	// the texts count them from one): the player's job and the synced level.
	private const int TextJobParameter = 67;
	private const int TextLevelParameter = 71;

	/// <summary>
	/// The job and the synced level the game evaluates an effect text with at this moment - what a kept text or a figure read
	/// from one holds for. Read from the game's text module itself: role actions state their trait only for a job of the role,
	/// so the level alone would keep the text of the job played before, and the character's job may change before the text
	/// module follows. The player's own job and synced level where the module is not there (concept 03, "Die AoE-Zahl folgt den
	/// Wirktexten der Stufe").
	/// </summary>
	internal static unsafe (int Job, int Level) TextState()
	{
		var module = FFXIVClientStructs.FFXIV.Client.UI.Misc.RaptureTextModule.Instance();
		if (module == null || module->GlobalParameters.LongCount <= TextLevelParameter)
		{
			return ((int)DataCenter.Job, DataCenter.PlayerSyncedLevel());
		}

		return (module->GlobalParameters[TextJobParameter].IntValue, module->GlobalParameters[TextLevelParameter].IntValue);
	}

	/// <summary>
	/// The evaluated effect text of <paramref name="actionId"/>, empty when the sheet has no row for it or the
	/// evaluation fails.
	/// </summary>
	public static string Text(uint actionId)
	{
		var state = TextState();
		lock (_gate)
		{
			if (_texts.TryGetValue((actionId, state), out var known))
			{
				return known;
			}

			var text = string.Empty;
			try
			{
				if (!EnglishSheet.TryRow<ActionTransient>(actionId, out var row))
				{
					return string.Empty;
				}

				if (row is { } found)
				{
					text = Svc.SeStringEvaluator.Evaluate(found.Description, default, ClientLanguage.English).ToString();
				}
			}
			catch (Exception)
			{
				// As a sheet that cannot be read: each reader keeps its own fallback, and nothing is kept, or a failure of the
				// moment would stand for the action for the rest of the session.
				return string.Empty;
			}

			_texts[(actionId, state)] = text;
			return text;
		}
	}

	/// <summary>
	/// The effect text of <paramref name="actionId"/> as the English sheet has it, without the figures a level or trait
	/// decides; on any thread. Empty when the sheet has no row, null when it cannot be read.
	/// </summary>
	private static string? SheetText(uint actionId)
		=> EnglishSheet.TryRow<ActionTransient>(actionId, out var row) ? row?.Description.ToString() ?? string.Empty : null;

	// The evaluated text for a question whose answer does not depend on the level; null where there is none.
	private static string? EvaluatedText(uint actionId) => Text(actionId) is { Length: > 0 } text ? text : null;

	/// <summary>
	/// What <paramref name="judge"/> makes of the action's effect text as <paramref name="read"/> gives it, kept per action in
	/// <paramref name="known"/> (concept 24); <paramref name="unread"/>, not kept, while there is no text to judge.
	/// </summary>
	private static TAnswer KeptAnswer<TAnswer>(System.Collections.Concurrent.ConcurrentDictionary<uint, TAnswer> known, uint actionId,
		Func<uint, string?> read, Func<string, TAnswer> judge, TAnswer unread = default) where TAnswer : struct
		=> known.TryGetValue(actionId, out var answer) ? answer : read(actionId) is { } text ? known[actionId] = judge(text) : unread;

	// A834: a heal in the text - "Restores own HP and the HP of nearby party members" (Assize).
	private static readonly Regex RestoresHp = new(@"Restores [^.]*HP", RegexOptions.Compiled);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _healsToo = new();

	/// <summary>
	/// A834: whether the effect text of <paramref name="actionId"/> also heals the party - Assize, Macrocosmos, Pneuma -, kept
	/// per action. A heal of the player alone or of the Kardion target (Holy Circle, Dyskrasia, Abyssal Drain) is a side
	/// effect of an attack and does not count. Game thread. False when the sheet has no row; a sheet that cannot be read
	/// answers no for this call only.
	/// </summary>
	public static bool HealsToo(uint actionId) => KeptAnswer(_healsToo, actionId, SheetText, HealsParty);

	private static bool HealsParty(string text)
		=> RestoresHp.IsMatch(text) && text.Contains("party members", StringComparison.Ordinal);

	// The sentence an action that cleanses at once begins with - Esuna, the Warden's Paean, Exuviation, Scouring Ash (all 17 texts of the sheet
	// with "detrimental effect" read, xivapi v2, 01.01.2027). Recuperation cleanses only when its effect expires and is left out by the small letter.
	private static readonly Regex CleansesText = new(@"Removes (a single|one|one select) detrimental effect from", RegexOptions.Compiled);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _cleanses = new();

	/// <summary>
	/// Whether <paramref name="actionId"/> takes a status off a member as it lands, by its English effect text (concept 07, "Reinigung oder
	/// Heilung", A1861). Kept per action.
	/// </summary>
	public static bool Cleanses(uint actionId) => KeptAnswer(_cleanses, actionId, SheetText, static text => CleansesText.IsMatch(text));

	private static readonly Regex RestoresAnyHp = new(@"\brestores [^.]*HP", RegexOptions.Compiled | RegexOptions.IgnoreCase);

	// A1010: what keeps HP without "restores ... HP" in the text - healing over time, a barrier, Regen - and what lowers the
	// damage taken (all 194 actions of the four healers read from ActionTransient, xivapi v2, 05.12.2026).
	private static readonly Regex KeepsHpText = new(@"healing over time|\bRegen\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
	private static readonly Regex ProtectsText = new(@"absorbs damage|\bbarrier\b|damage taken|suffer \d+% of all damage",
		RegexOptions.Compiled | RegexOptions.IgnoreCase);

	// What only strengthens a heal to come (concept 07, "Heilung außerhalb des Kampfes", A1405).
	private static readonly Regex AmplifiesText = new(@"healing magic potency|HP recovery|cure potency of|also recover HP|critical HP is restored",
		RegexOptions.Compiled | RegexOptions.IgnoreCase);
	private static readonly Regex EndsUponReuse = new(@"effect ends upon reuse", RegexOptions.Compiled | RegexOptions.IgnoreCase);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _lastsUntilReuse = new();
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, CareKind> _care = new();

	/// <summary>A1010: how an action cares for HP by its effect text.</summary>
	public enum CareKind : byte
	{
		/// <summary>Neither heals nor protects.</summary>
		None,

		/// <summary>Restores HP, now or over time.</summary>
		Heal,

		/// <summary>A barrier or less damage taken - of use only against a hit to come.</summary>
		Protect,

		/// <summary>Strengthens a heal to come and restores nothing itself (Zoe, Krasis, Synastry).</summary>
		Amplify,
	}

	/// <summary>
	/// A1010: whether <paramref name="actionId"/> heals (HP restored, healing over time, Regen) or protects (a barrier, less
	/// damage taken) or only strengthens a heal to come, by its English effect text; protection first where a text names both. Kept per action once the sheet is
	/// read. None when the sheet has no row.
	/// </summary>
	public static CareKind CareOf(uint actionId) => KeptAnswer(_care, actionId, SheetText, CareIn);

	/// <summary>How an effect text cares for HP: protection first where it names both, None where it names neither.</summary>
	private static CareKind CareIn(string text)
		=> ProtectsText.IsMatch(text) ? CareKind.Protect
			: RestoresAnyHp.IsMatch(text) || KeepsHpText.IsMatch(text) ? CareKind.Heal
			: AmplifiesText.IsMatch(text) ? CareKind.Amplify : CareKind.None;

	/// <summary>
	/// Whether the effect of <paramref name="actionId"/> lasts until it is used again (Mighty Guard, Wisdom of the Templar):
	/// put on once before the fight, it is there for all of it (concept 07, "Heilung außerhalb des Kampfes", A1783). Kept per
	/// action.
	/// </summary>
	internal static bool LastsUntilReuse(uint actionId)
		=> KeptAnswer(_lastsUntilReuse, actionId, SheetText, static text => EndsUponReuse.IsMatch(text));

	/// <summary>
	/// Whether the effect text of <paramref name="actionId"/> says the action itself deals damage to the enemies around the
	/// player, as Holy, Assize and Macrocosmos do (concept 03, "Flächen, die Gegner treffen", A826, A832). Read from the sheet's text without
	/// evaluating it: the answer is needed when the action is created, on any thread, and the wording does not depend on
	/// the level. False when the sheet has no row.
	/// </summary>
	public static bool DamagesEnemiesAround(uint actionId) => TextMatches(actionId, DamagesAllNearby);

	/// <summary>
	/// Whether the effect text of <paramref name="actionId"/> delivers an attack to the enemies around the player, the
	/// wording of a weaponskill (Standard Finish, Tenka Goken; concept 03, A1428). Read as <see cref="DamagesEnemiesAround"/>.
	/// </summary>
	public static bool DeliversAttackAround(uint actionId) => TextMatches(actionId, AttacksAllNearby);

	/// <summary>
	/// Tells whether the effect text of actionId strikes or afflicts enemies without one as its target, by PvP
	/// wordings; ask it only of PvP actions, since 'to all enemies in a straight line' also stands in PvE texts. Reads
	/// the sheet's text without evaluating it, on any thread; false when the sheet has no row.
	/// </summary>
	internal static bool StrikesEnemiesWithoutTarget(uint actionId) => TextMatches(actionId, StrikesEnemiesUnaimed);

	/// <summary>
	/// Whether <paramref name="actionId"/> only tells something about its target and does nothing in a fight (concept 03,
	/// "Bereit, aber nicht genutzt", A1523). Read as <see cref="DamagesEnemiesAround"/>.
	/// </summary>
	internal static bool OnlyInvestigates(uint actionId) => TextMatches(actionId, Investigates);

	// The ways the texts name a heal over time: "healing over time", "Regen", "Gradually restores". One that also makes the next
	// heal spell instant ("Changes Adloquium to ...", Seraphism) does more at once than its ticks.
	private static readonly Regex OverTimeText = new(@"healing over time|\bRegen\b|\bgradually restores\b",
		RegexOptions.Compiled | RegexOptions.IgnoreCase);
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _onlyOverTime = new();

	/// <summary>
	/// Whether <paramref name="actionId"/> heals and does so only with its ticks to come: Asylum, Aurora, Whispering Dawn,
	/// Physis, Aetherpact, Improvisation. A text that opens with "Restores" heals at once, one with a barrier or less damage
	/// taken protects at once (concept 07, "Die Notfallheilung zwischen zwei Zaubern", A1687). Kept per action once the sheet
	/// is read; game thread not needed.
	/// </summary>
	public static bool HealsOnlyOverTime(uint actionId)
		=> KeptAnswer(_onlyOverTime, actionId, SheetText, static text => CareIn(text) == CareKind.Heal && OverTimeText.IsMatch(text)
			&& !text.StartsWith("Restores", StringComparison.Ordinal) && !text.Contains("Changes ", StringComparison.Ordinal));

	/// <summary>
	/// Tests the action's English tooltip text against the pattern; false when the sheet or the row is missing or
	/// reading it throws.
	/// </summary>
	private static bool TextMatches(uint actionId, Regex wording) => SheetText(actionId) is { } text && wording.IsMatch(text);

	/// <summary>
	/// The figure the first match of <paramref name="pattern"/> captures as "value" in the text of
	/// <paramref name="actionId"/>; false when the text states none.
	/// </summary>
	public static bool TryStated(uint actionId, Regex pattern, out float value)
	{
		value = 0f;
		var match = pattern.Match(Text(actionId));
		return match.Success && float.TryParse(match.Groups["value"].Value.Replace(",", string.Empty),
			NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}

	/// <summary>
	/// The potency the tooltip of <paramref name="actionId"/> first states, without a trace line when it states none: for
	/// a reader that expects actions without potency, as a familiar's Tempered Release that only protects (B5, A522).
	/// </summary>
	public static bool TryStatedPotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedPotency, out potency);
	}

	/// <summary>
	/// The potency <paramref name="actionId"/> reaches at a full gauge ("Potency increases up to 1,000 as TP nears maximum",
	/// the Beastmaster's axes and Tricks); false when the text states none (A1533).
	/// </summary>
	public static bool TryStatedHighestPotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedHighestPotency, out potency);
	}

	/// <summary>
	/// The potency <paramref name="actionId"/> deals as the next step of its combo ("Combo Potency: 160"); false when the text
	/// states none (A1426).
	/// </summary>
	public static bool TryStatedComboPotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedComboPotency, out potency);
	}

	/// <summary>
	/// The potency of each tick and the seconds of the damage over time the tooltip of <paramref name="actionId"/> states
	/// ("Additional Effect: Poison, Potency: 20, Duration: 45s"); false when it states none.
	/// </summary>
	public static bool TryStatedDamageOverTime(uint actionId, out float tick, out float seconds)
	{
		seconds = 0f;
		var match = StatedDamageOverTime.Match(Text(actionId));
		return float.TryParse(match.Groups["tick"].Value.Replace(",", string.Empty), NumberStyles.Float, CultureInfo.InvariantCulture, out tick)
			&& float.TryParse(match.Groups["seconds"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out seconds);
	}

	/// <summary>
	/// The healing a Blue Mage spell gives under Aetheric Mimicry: Healer, as its tooltip states it (Pom Cure 500, else 100);
	/// false when the text names none.
	/// </summary>
	public static bool TryStatedHealerCurePotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedHealerCurePotency, out potency);
	}

	/// <summary>
	/// The healing the tooltip of <paramref name="actionId"/> first states ("Cure Potency: 16,000"); in PvP one potency is
	/// one HP (concept 25, "PvP: Gemeinsame Aktionen", A756).
	/// </summary>
	public static bool TryStatedCurePotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedCurePotency, out potency);
	}

	/// <summary>
	/// The potency of the heal <paramref name="actionId"/> gives the moment it lands: its tooltip begins with it. False for
	/// a heal over time, and where the heal comes with an attack.
	/// </summary>
	public static bool TryStatedDirectHeal(uint actionId, out float potency)
	{
		potency = 0f;
		return Text(actionId).StartsWith("Restores", StringComparison.Ordinal) && TryStatedCurePotency(actionId, out potency);
	}

	/// <summary>
	/// Adds up every 'potency of N' in the tooltip of actionId: an attack and the additional damage it deals after it,
	/// as Meteodrive's two hits. Potencies worded otherwise - a combo, a positional, the ticks of a damage over time -
	/// are left out. False when it states none.
	/// </summary>
	public static bool TryStatedTotalPotency(uint actionId, out float total)
	{
		total = 0f;
		foreach (Match match in StatedPotency.Matches(Text(actionId)))
		{
			if (float.TryParse(match.Groups["value"].Value.Replace(",", string.Empty), NumberStyles.Float,
				CultureInfo.InvariantCulture, out var value))
			{
				total += value;
			}
		}

		return total > 0f;
	}

	/// <summary>
	/// Whether the tooltip of <paramref name="actionId"/> says it deals with Guard in PvP: it ignores it ("Ignores the
	/// effects of Guard"), removes it ("Removes target's Guard", "Removes Guard from enemies") or halves it ("Halves the
	/// defensive bonus of Guard"). Such an action may choose a target under Guard (concept 25, "PvP: Ziele unter Guard und
	/// Unverwundbarkeit", A757). Kept per action: the text does not change within a session.
	/// </summary>
	public static bool HandlesGuard(uint actionId)
		=> KeptAnswer(_handlesGuard, actionId, EvaluatedText, static text => DealsWithGuard.IsMatch(text));

	/// <summary>
	/// Whether the text of <paramref name="actionId"/> states damage - a potency, or that it deals or delivers something.
	/// Provoke, Reprisal, Feint, Addle, Interject and Low Blow state none, though the sheet gives most of them an attack type
	/// (concept 03, "Gegner mit Stacheln", A1335). True while the text cannot be read.
	/// </summary>
	public static bool StatesDamage(uint actionId)
		=> KeptAnswer(_statesDamage, actionId, EvaluatedText, static text => PotencyWord.IsMatch(text) || DealsWord.IsMatch(text), unread: true);

	/// <summary>Whether the tooltip of <paramref name="actionId"/> says it interrupts its target (Flying Sardine).</summary>
	public static bool InterruptsTarget(uint actionId) => Text(actionId).Contains("Interrupts target", StringComparison.Ordinal);

	/// <summary>
	/// Whether the tooltip of <paramref name="actionId"/> says it changes the Monk's form: under Perfect Balance such a
	/// weaponskill opens a chakra, any other none.
	/// </summary>
	public static bool ChangesForm(uint actionId) => Text(actionId).Contains("Changes form to", StringComparison.Ordinal);

	/// <summary>Whether the tooltip of <paramref name="actionId"/> says it takes the player down (Self-destruct, Final Sting).</summary>
	public static bool IncapacitatesSelf(uint actionId) => Text(actionId).Contains("incapacitating self", StringComparison.Ordinal);

	/// <summary>
	/// Whether the tooltip of <paramref name="actionId"/> says it sets a crowd control Purify lifts on its target ("Additional
	/// Effect: Stun", Bind, Heavy, Silence, Deep Freeze, or Miracle of Nature's "Forcibly transforms target") - which a
	/// target under Resilience, Guard or a like state nullifies (concept 25, "PvP: Wechselwirkungen und Synergien", A757).
	/// </summary>
	public static bool AppliesCrowdControl(uint actionId)
		=> KeptAnswer(_appliesCrowdControl, actionId, EvaluatedText, static text => SetsCrowdControl.IsMatch(text));

	/// <summary>
	/// Whether the tooltip of <paramref name="actionId"/> bars it under Bind (concept 25, "PvP: Gemeinsame Aktionen",
	/// A1345). False while the text cannot be read.
	/// </summary>
	public static bool IsBarredWhileBound(uint actionId)
		=> KeptAnswer(_barredWhileBound, actionId, EvaluatedText, static text => BarredWhileBound.IsMatch(text));

	/// <summary>
	/// Reads the first 'HP is below N%' in the tooltip of actionId as a ratio: the share below which it defeats a
	/// target ('incapacitating foes whose HP is below 50%'), or the share of the player's own HP where the text names
	/// that (Revenge Blast). False when it states none.
	/// </summary>
	public static bool TryStatedHealthBelow(uint actionId, out float ratio)
	{
		var stated = TryStatedKept(actionId, StatedHealthBelow, out var percent);
		ratio = percent / 100f;
		return stated;
	}

	/// <summary>
	/// The share of its HP at which <paramref name="actionId"/> reaches its highest potency on a target ("reaching its
	/// maximum value when the target has 50% HP or less"), as a ratio; false when it states none (concept 25, "PvP: Jobs", A1501).
	/// </summary>
	public static bool TryStatedPeakHealth(uint actionId, out float ratio)
	{
		var stated = TryStatedKept(actionId, StatedPeakHealth, out var percent);
		ratio = percent / 100f;
		return stated;
	}

	/// <summary>
	/// The potency the tooltip of <paramref name="actionId"/> says it rises to while the player's HP is below a share
	/// ("Potency is increased to 500 when your HP is below 20%", Revenge Blast); the share itself comes from
	/// <see cref="TryStatedHealthBelow"/>. False when it states none (concept 01, "Rachestoß", A941).
	/// </summary>
	public static bool TryRaisedPotencyLowHealth(uint actionId, out float potency)
	{
		return TryStatedKept(actionId, StatedRaisedPotencyLowHealth, out potency);
	}

	// A figure read once per action, job and level, for a check asked every frame (Revenge Blast's and Wild Rage's ActionCheck):
	// the text does not change at a level, and a Match per frame allocates. NaN marks "the text states none". Only a read
	// from a text that exists is kept, so an empty text before the sheets load is asked again.
	private static bool TryStatedKept(uint actionId, Regex pattern, out float value) => TryStatedKept(actionId, pattern, false, out value);

	// The highest figure a pattern matches in the text, kept likewise.
	private static bool TryStatedHighestKept(uint actionId, Regex pattern, out float value) => TryStatedKept(actionId, pattern, true, out value);

	// The first figure the pattern matches, or the highest.
	private static bool TryStatedKept(uint actionId, Regex pattern, bool ofAll, out float value)
	{
		var key = (pattern, actionId, TextState(), ofAll);
		float figure;
		lock (_gate)
		{
			if (!_statedFigures.TryGetValue(key, out figure))
			{
				figure = ofAll ? Highest(actionId, pattern) : TryStated(actionId, pattern, out var first) ? first : float.NaN;
				if (Text(actionId).Length > 0)
				{
					_statedFigures[key] = figure;
				}
			}
		}

		value = float.IsNaN(figure) ? 0f : figure;
		return !float.IsNaN(figure);
	}

	/// <summary>The highest figure the pattern captures as "value" in the evaluated text; NaN when it states none.</summary>
	private static float Highest(uint actionId, Regex pattern)
	{
		var highest = float.NaN;
		foreach (Match match in pattern.Matches(Text(actionId)))
		{
			if (float.TryParse(match.Groups["value"].Value.Replace(",", string.Empty), NumberStyles.Float,
				CultureInfo.InvariantCulture, out var figure) && (float.IsNaN(highest) || figure > highest))
			{
				highest = figure;
			}
		}

		return highest;
	}

	/// <summary>
	/// The potency one hit of <paramref name="actionId"/> deals as its tooltip states it. With <paramref name="positionalMet"/>
	/// the highest of "a potency of 310" and "370 when executed from a target's flank"; with <paramref name="fury"/>, the
	/// highest "Fury Potency" (Pouncing Coeurl's "Coeurl's Fury Potency: 460", "Flank Coeurl's Fury Potency: 520") where
	/// the text states one. Without the positional the first figure, the one from any side. False when it states no potency.
	/// Concept 01, MNK, "Je Form die Fläche oder die Einzelziel-Aktion, was mehr bringt" and "Perfect Balance und das Burstfenster".
	/// </summary>
	public static bool TryHitPotency(uint actionId, bool fury, bool positionalMet, out float potency)
	{
		if (fury && (positionalMet
			? TryStatedHighestKept(actionId, StatedFuryPotency, out potency)
			: TryStatedKept(actionId, StatedFuryPotency, out potency)))
		{
			return true;
		}

		var stated = TryStatedKept(actionId, StatedPotency, out potency);
		if (positionalMet && TryStatedHighestKept(actionId, StatedPositionalPotency, out var positional) && positional > potency)
		{
			potency = positional;
			stated = true;
		}

		return stated;
	}

	/// <summary>The points <paramref name="actionId"/> puts on its job's gauge, as its tooltip states them; 0 without any (A1440).</summary>
	public static float GaugeGain(uint actionId)
	{
		return TryStatedKept(actionId, StatedGaugeGain, out var points) ? points : 0f;
	}

	/// <summary>
	/// What a point of the gauge is worth when <paramref name="spenderId"/> spends it: its stated potency over its stated
	/// cost; 0 where the tooltip states either not (A1440).
	/// </summary>
	public static float PotencyPerGaugePoint(uint spenderId)
	{
		return TryStatedKept(spenderId, StatedGaugeCost, out var cost) && cost > 0f
			&& TryStatedKept(spenderId, StatedPotency, out var potency) ? potency / cost : 0f;
	}

	/// <summary>
	/// The share of the player's maximum HP the tooltip of <paramref name="actionId"/> says it consumes ("Consumes 50% of
	/// your maximum HP when executed", Wild Rage), as a ratio; false when it states none (concept 01, A941).
	/// </summary>
	public static bool TryStatedHealthCost(uint actionId, out float ratio)
	{
		var stated = TryStatedKept(actionId, StatedHealthCost, out var percent);
		ratio = percent / 100f;
		return stated;
	}

	/// <summary>
	/// The potency one use of <paramref name="actionId"/> deals over <paramref name="targets"/> enemies, as its tooltip
	/// states it: the first enemy's potency, every further one less by the stated falloff ("30% less for all remaining
	/// enemies"), every one alike where the text states none. False when the text states no potency.
	/// </summary>
	/// <remarks>
	/// Only the first stated potency counts: a bonus under a status ("Meisui Bonus: Potency is increased to 550") and a
	/// damage over time are left out, and a reader whose comparison hinges on them weighs them itself.
	/// </remarks>
	public static bool TryPotencyOn(uint actionId, int targets, out float total)
	{
		total = 0f;
		if (targets < 1)
		{
			return false;
		}

		if (!TryStated(actionId, StatedPotency, out var first))
		{
			// Once per action and level: a comparison that falls back for want of a figure is otherwise silent.
			var level = DataCenter.PlayerSyncedLevel();
			bool firstTime;
			lock (_gate)
			{
				firstTime = _unreadPotency.Add((actionId, level));
			}

			if (firstTime)
			{
				DefenseTrace.Line($"Tooltip of action {actionId} at level {level} states no potency - the comparison that asked falls back");
			}

			return false;
		}

		var rest = TryStated(actionId, StatedFalloff, out var falloff) ? first * (1f - (falloff / 100f)) : first;
		total = first + (rest * (targets - 1));
		return true;
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> lays a damage area as its own effect: an area that stays where it is laid and
	/// damages "any enemies who enter" it - Salted Earth, Doton - and not as the additional effect of a hit, as Slipstream's
	/// windstorm (concept 03, "Schadensflächen erst, wo die Gegner bleiben", A350).
	/// </summary>
	public static bool LaysDamageArea(uint actionId)
	{
		var text = Text(actionId);
		return text.Contains(DamageAreaText, StringComparison.Ordinal) && !AdditionalDamageArea.IsMatch(text);
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> leaves a damage area behind, as its own effect or as the additional effect of a
	/// hit - Salted Earth, Doton, Slipstream's windstorm.
	/// </summary>
	public static bool LeavesDamageArea(uint actionId)
	{
		return Text(actionId).Contains(DamageAreaText, StringComparison.Ordinal);
	}

	/// <summary>
	/// The shape before the player that the text of <paramref name="actionId"/> names - "in a cone before you", "in a
	/// straight line before you" - for an action the sheet types as aimed at the caster, as Flamethrower and Apokalypsis
	/// are; null when it names neither (A380).
	/// </summary>
	public static CastType? StatedShapeBeforeYou(uint actionId)
	{
		var text = Text(actionId);
		return text.Contains("in a cone before you", StringComparison.Ordinal) ? CastType.Cone
			: text.Contains("in a straight line before you", StringComparison.Ordinal) ? CastType.StraightLine
			: null;
	}

	/// <summary>
	/// The first "Duration" the text of <paramref name="actionId"/> states, in seconds; false when it states none.
	/// </summary>
	public static bool TryStatedDuration(uint actionId, out float seconds)
	{
		return TryStated(actionId, StatedDuration, out seconds);
	}

	/// <summary>The mana the text of <paramref name="actionId"/> adds to a gauge of the red mage.</summary>
	public static bool TryStatedManaGain(uint actionId, out float mana)
	{
		return TryStated(actionId, StatedManaGain, out mana);
	}

	/// <summary>
	/// The second "Duration" the text of <paramref name="actionId"/> states, in seconds: the effect that follows the first one,
	/// as Moon Flute's Waning Nocturne follows its Waxing Nocturne; false when the text states fewer than two.
	/// </summary>
	public static bool TrySecondStatedDuration(uint actionId, out float seconds)
	{
		seconds = 0f;
		var first = StatedDuration.Match(Text(actionId));
		var second = first.Success ? first.NextMatch() : first;
		return second.Success && float.TryParse(second.Groups["value"].Value, NumberStyles.Float,
			CultureInfo.InvariantCulture, out seconds);
	}

	/// <summary>
	/// The potency of <paramref name="actionId"/> when its text states exactly one and no condition on it - no "when",
	/// "increased", damage over time, multiple hits, combo, positional or bonus wording - so that one hit on the main target
	/// deals that potency and nothing else; false otherwise. The measure of damage per potency counts only such hits
	/// (<see cref="OwnHitWatch"/>, A507).
	/// </summary>
	public static bool TryPlainPotency(uint actionId, out float potency)
	{
		potency = 0f;
		var text = Text(actionId);
		return text.Length > 0 && PotencyWord.Count(text) == 1 && !ConditionalWording.IsMatch(text)
			&& TryStated(actionId, StatedPotency, out potency);
	}

	/// <summary>
	/// The fixed damage the text of <paramref name="actionId"/> states ("Deals a fixed 1,000 points of physical damage"),
	/// false when it states none.
	/// </summary>
	public static bool TryFixedDamage(uint actionId, out float damage)
	{
		return TryStated(actionId, StatedFixedDamage, out damage);
	}

	/// <summary>
	/// The share of each enemy's health the text of <paramref name="actionId"/> states it deals, as a fraction: "damage equal
	/// to 30% of their current HP" gives 0.3, and "randomly dealing 50%, 30%, 20%, or 10% of their HP" the mean of the
	/// four. False when the text states no such share.
	/// </summary>
	public static bool TryHealthShare(uint actionId, out float share)
	{
		share = 0f;
		var match = StatedHealthShare.Match(Text(actionId));
		if (!match.Success)
		{
			return false;
		}

		var sum = 0f;
		var count = 0;
		foreach (Match percent in StatedPercent.Matches(match.Groups["shares"].Value))
		{
			if (float.TryParse(percent.Groups["value"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
			{
				sum += value;
				count++;
			}
		}

		if (count == 0)
		{
			return false;
		}

		share = sum / count / 100f;
		return true;
	}

	/// <summary>
	/// The damage increase in percent a buff of <paramref name="actionId"/> states ("increasing damage dealt by 50%"),
	/// false when it states none.
	/// </summary>
	public static bool TryStatedDamageUp(uint actionId, out float percent)
	{
		return TryStated(actionId, StatedDamageUp, out percent);
	}

	/// <summary>
	/// The number an enemy's level must be a multiple of for <paramref name="actionId"/> to affect it ("Enemy level must be a
	/// multiple of 5", Level 5 Death and Level 5 Petrify); false when the text states none.
	/// </summary>
	public static bool TryLevelMultiple(uint actionId, out int multiple)
	{
		multiple = 0;
		if (!TryStated(actionId, StatedLevelMultiple, out var value) || value < 1f)
		{
			return false;
		}

		multiple = (int)value;
		return true;
	}

	/// <summary>
	/// The potency <paramref name="actionId"/> deals against undead enemies, beside its first stated potency ("Potency
	/// increases to 500 when used against undead enemies", Saintly Beam); false when the text states none.
	/// </summary>
	public static bool TryUndeadPotency(uint actionId, out float potency)
	{
		return TryStated(actionId, StatedUndeadPotency, out potency);
	}

	/// <summary>
	/// Whether the text of <paramref name="actionId"/> says its status wears off with repeated use until targets become
	/// immune for a while (Peripheral Synthesis' Lightheaded): a resisted status then says nothing about the enemy's kind.
	/// </summary>
	public static bool StatusDiminishes(uint actionId)
	{
		return Text(actionId).Contains(DiminishingText, StringComparison.Ordinal);
	}

	/// <summary>
	/// Whether the text of <paramref name="actionId"/> says it has no effect on enemies of higher level than the player:
	/// the Blue Mage's class of fixed, percentage and lethal spells (Missile, Launcher, Dimensional Shift, Tail Screw, Doom,
	/// Level 5 Death, Ultravibration).
	/// </summary>
	public static bool IgnoresHigherLevel(uint actionId)
	{
		return Text(actionId).Contains(IgnoresHigherLevelText, StringComparison.Ordinal);
	}

	/// <summary>
	/// Whether <paramref name="area"/> on <paramref name="targets"/> enemies deals more than <paramref name="single"/>
	/// on one, by the potencies their tooltips state (<see cref="TryPotencyOn"/>). True when either cannot be read, so
	/// a caller falls back to what it did without the comparison.
	/// </summary>
	public static bool AreaOutdamagesSingle(uint area, int targets, uint single)
	{
		return CompareAreaToSingle(area, targets, single, tieToArea: false);
	}

	/// <summary>
	/// <see cref="AreaOutdamagesSingle"/> with a tie going to the area: for a choice where the area spreads the same
	/// damage over every enemy it reaches, as a tank's spender does with enmity (A473).
	/// </summary>
	public static bool AreaAtLeastSingle(uint area, int targets, uint single)
	{
		return CompareAreaToSingle(area, targets, single, tieToArea: true);
	}

	/// <summary>
	/// Compares the total tooltip potency of an area action on the given number of enemies with that of a single-target
	/// action on one; true when either potency cannot be read, and on a tie only with tieToArea.
	/// </summary>
	private static bool CompareAreaToSingle(uint area, int targets, uint single, bool tieToArea)
	{
		if (!TryPotencyOn(area, targets, out var areaTotal) || !TryPotencyOn(single, 1, out var singleTotal))
		{
			return true;
		}

		return tieToArea ? areaTotal >= singleTotal : areaTotal > singleTotal;
	}
}
