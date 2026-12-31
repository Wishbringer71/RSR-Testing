using Lumina.Excel.Sheets;

namespace RotationSolver.Engine.Data;

// Concept 03, "Tinktur nur in schwierigen Kämpfen" (A1455): what counts as a hard fight today.
public partial class TerritoryInfo
{
	private static (uint Floor, HashSet<uint> Groups)? _hardToday;

	private bool? _isHardForNow;

	/// <summary>
	/// Whether the content is hard with today's gear: the game's own high-end flag, or content of a hard group that asks for
	/// at least the item level the running Savage tier asks for. No Extreme trial carries the flag, the running ones included;
	/// an older one is fought with today's gear, as it syncs no item level.
	/// </summary>
	internal bool IsHardForNow => _isHardForNow ??= IsHighEndDuty || AsksForTheRunningTier();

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
