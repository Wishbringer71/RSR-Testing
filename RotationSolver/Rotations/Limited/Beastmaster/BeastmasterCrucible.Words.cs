using Dalamud.Game;
using ECommons.DalamudServices;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// The words the Crucible's reasons share (concept 24, "Begründungen, die Fenster und Protokoll zugleich tragen"): names of
/// the game in the client's language, and sentences more than one window gives.
/// </summary>
public partial class BeastmasterRotation
{
	private static readonly Dictionary<string, Phrase> _statusWords = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>A familiar: its English name in the log, the client's in a window once a screen showed it.</summary>
	private static Phrase PetWords(BeastmasterPet pet) => Phrase.Named(pet.ToString(), FamiliarName(pet));

	/// <summary>Returns the localized names of the familiars joined by commas.</summary>
	private static Phrase PetWords(IEnumerable<BeastmasterPet> pets)
	{
		var words = new List<Phrase>();
		foreach (var pet in pets)
		{
			words.Add(PetWords(pet));
		}

		return Phrase.Join(", ", words);
	}

	private static Phrase KinWords(BeastmasterKinType kin) => Phrase.Named(kin.ToString(), Loc.Name(kin));

	/// <summary>
	/// Returns the localized name of the Crucible goal; anything but Level and Score reads as Safe win.
	/// </summary>
	private static Phrase GoalWords(CrucibleGoal goal) => Phrase.Named(goal.ToString(), goal switch
	{
		CrucibleGoal.Level => Loc.Text("Level"),
		CrucibleGoal.Score => Loc.Text("Score"),
		_ => Loc.Text("Safe win"),
	});

	/// <summary>A bonus of the score, as the client names it.</summary>
	private static Phrase BonusWords(CrucibleBoard.ScoreBonus bonus)
		=> Phrase.Raw(Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMScoreBonus>()?.GetRowOrDefault((uint)bonus)?.Unknown0.ToString()
			is { Length: > 0 } name ? name : bonus.ToString());

	/// <summary>A weakness of the Crucible, as the client names it.</summary>
	private static Phrase ElementWords(uint element)
		=> Phrase.Named(CrucibleBoard.ElementName(element),
			Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMElement>()?.GetRowOrDefault(element)?.Unknown0.ToString().Trim()
				is { Length: > 0 } name ? name : CrucibleBoard.ElementName(element));

	/// <summary>An item or a piece of gear an effect text names in English; as it stands where the text names no single one.</summary>
	private static Phrase ItemWords(string english)
	{
		foreach (var (id, piece) in CrucibleGearTable)
		{
			if (string.Equals(piece.Name, english, StringComparison.OrdinalIgnoreCase))
			{
				return Phrase.Named(english, ClientItemName(id, english));
			}
		}

		foreach (var (id, item) in CrucibleItems)
		{
			if (string.Equals(item.Name, english, StringComparison.OrdinalIgnoreCase))
			{
				return Phrase.Named(english, ClientItemName(id, english));
			}
		}

		return Phrase.Raw(english);
	}

	/// <summary>A status an effect text names in English. The sheet is searched once a name, as soon as it can be read.</summary>
	private static Phrase StatusWords(string english)
	{
		if (_statusWords.TryGetValue(english, out var known))
		{
			return known;
		}

		var words = Phrase.Raw(english);
		if (!EnglishSheet.TrySheet<Lumina.Excel.Sheets.Status>(out var sheet))
		{
			return words;
		}

		foreach (var row in sheet)
		{
			if (string.Equals(row.Name.ToString(), english, StringComparison.OrdinalIgnoreCase))
			{
				words = Phrase.Named(english, Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>()?.GetRowOrDefault(row.RowId)?.Name.ToString()
					is { Length: > 0 } name ? name : english);
				break;
			}
		}

		return _statusWords[english] = words;
	}

	/// <summary>A1009: a trade at the treasure or among the spoils - what the offer brings, what goes for it.</summary>
	private static Phrase TradeReason((ushort Drop, string DropName, float DropWorth, float OfferWorth, Phrase Why) trade)
		=> Loc.Say($"{trade.Why}; drop {trade.DropName} when the game asks - it brings {trade.DropWorth:P0} against {trade.OfferWorth:P0}");

	/// <summary>What a piece of gear costs while worn, behind the reason to take it.</summary>
	private static Phrase GearPrice(CrucibleGear piece, float? allGear = null)
		=> (piece.Movement >= 0f ? Phrase.None
				: allGear is { } movement ? Loc.Say($", movement {piece.Movement:+0%;-0%} (with all your gear {movement - 1f:+0%;-0%})")
				: Loc.Say($", movement {piece.Movement:+0%;-0%}"))
			+ (piece.Slow > 0f ? Loc.Say($", Slow {piece.Slow:+0%;-0%}: your actions come slower") : Phrase.None);

	/// <summary>K14: what a familiar does in the final fight.</summary>
	private static Phrase FinalRole(BeastmasterPet pet)
		=> FinalHealers.Contains(pet) ? Loc.Say("heals or protects in the final") : Loc.Say("fights in the final");

	/// <summary>K14: what a feed gives a familiar with these HP.</summary>
	private static Phrase FeedEffect(float gain, float bare, BeastmasterPet pet, FeedContext context)
		=> gain <= 0f ? Phrase.None
			: context.Health.TryGetValue(pet, out var hp) ? Loc.Say($"effective HP +{gain / bare:P0} at {hp} HP")
			: Loc.Say($"effective HP +{gain / bare:P0} at unread HP");

	/// <summary>K14: the feed slot a feed goes into.</summary>
	private static Phrase FeedSlotWords(bool known, FeedSlots slots, int free) => known
		? Loc.Say($"feed slot {slots.Max - free + 1} of {slots.Max}")
		: Loc.Say("its feed slots not seen yet");
}
