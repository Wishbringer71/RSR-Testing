namespace RotationSolver.Engine.Helpers;

// Concept 03, "Vorteile bannen: welche das Spiel entfernen lässt" (A1679).
public static partial class StatusHelper
{
	/// <summary>
	/// Whether an action that "removes one beneficial status from target" can take this one, by the client's status sheet: the
	/// column is still unnamed in the schema, and it is set for every benefit seen removed and for none seen to stay.
	/// </summary>
	internal static bool IsRemovableBenefit(uint statusId)
	{
		return TryGetStatusRow(statusId, out var row) && row.Unknown8;
	}

	/// <summary>Whether the enemy carries a removable benefit that lasts longer than this many seconds.</summary>
	internal static bool HasRemovableBenefit(this IBattleChara battleChara, float seconds)
	{
		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (status.StatusId != 0 && IsRemovableBenefit(status.StatusId) && LeftOrLasting(battleChara, in status) > seconds)
			{
				return true;
			}
		}

		return false;
	}
}
