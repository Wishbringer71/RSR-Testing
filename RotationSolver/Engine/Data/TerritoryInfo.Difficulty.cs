using Lumina.Excel.Sheets;

namespace RotationSolver.Engine.Data;

// Concept 03, "Tinktur nur in schwierigen Kämpfen" (A1455): what counts as a hard fight today.
public partial class TerritoryInfo
{
	private static (uint Floor, HashSet<uint> Groups)? _hardToday;

	private bool? _isHardForNow;

	/// <summary>
	/// Tells whether the content is hard with today's gear: the game's high-end flag, or content that requires at least
	/// the running Savage tier's item level and is in a duty finder group with flagged fights or is a variant or
	/// criterion dungeon, or a criterion dungeon of any age, as those sync the item level. Running Extreme trials count, though
	/// they carry no flag; older ones do not.
	/// </summary>
	internal bool IsHardForNow => _isHardForNow ??= IsHighEndDuty || AsksForTheRunningTier() || IsCriterionDungeon();

	/// <summary>
	/// True when the duty requires at least the item level of the running Savage tier and belongs to a duty finder
	/// group with high-end fights, or is a variant or criterion dungeon. False outside duties.
	/// </summary>
	private bool AsksForTheRunningTier()
	{
		if (ContentFinderConditionId == 0
			|| Service.GetSheet<ContentFinderCondition>().GetRowOrDefault(ContentFinderConditionId) is not { } content)
		{
			return false;
		}

		var (floor, groups) = _hardToday ??= HardToday();
		return floor > 0 && content.ItemLevelRequired >= floor
			&& (groups.Contains(content.ContentUICategory.RowId) || ContentType == TerritoryContentType.VcDungeonFinder);
	}

	/// <summary>
	/// True for a criterion dungeon: of the variant and criterion finder's entries, the ones that ask for a tank and a healer.
	/// Variant dungeons take one to four players of any role.
	/// </summary>
	private bool IsCriterionDungeon()
	{
		return ContentType == TerritoryContentType.VcDungeonFinder && ContentFinderConditionId != 0
			&& Service.GetSheet<ContentFinderCondition>().GetRowOrDefault(ContentFinderConditionId)?.ContentMemberType.ValueNullable is
				{ TanksPerParty: > 0, HealersPerParty: > 0 };
	}

	// The lowest item level asked by a flagged fight that syncs none - the running Savage tier - and the duty finder groups
	// a flagged fight stands in: this expansion's Savage raids and high-end trials.
	private static (uint Floor, HashSet<uint> Groups) HardToday()
	{
		uint floor = 0;
		HashSet<uint> groups = [];
		foreach (var row in Service.GetSheet<ContentFinderCondition>())
		{
			if (!row.HighEndDuty)
			{
				continue;
			}

			if (row.ContentUICategory.RowId != 0)
			{
				_ = groups.Add(row.ContentUICategory.RowId);
			}

			if (row.ItemLevelSync == 0 && row.ItemLevelRequired > 0 && (floor == 0 || row.ItemLevelRequired < floor))
			{
				floor = row.ItemLevelRequired;
			}
		}

		return (floor, groups);
	}
}
