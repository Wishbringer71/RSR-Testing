namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 21, K5 stage 3 (A1242): the elements an enemy strikes with, for a protection that names one. The fight sheet
/// names at most two actions of each enemy and the action sheet their element; a hit carries its element in the same
/// numbers, and what a kind of enemy hit the player with in this session counts too - the sheet leaves out the water of the
/// Sahagin piece, 70 % of its damage in the ACT logs.
/// </summary>
internal static partial class CrucibleBoard
{
	// The elements seen on the hits of each kind of enemy (BNpcName row) on the player since RSR loaded, a bit per aspect.
	private static readonly Dictionary<uint, byte> _elementsSeen = [];

	/// <summary>The bit of an aspect in a set of elements; 0 for one that is none of fire to water.</summary>
	internal static byte ElementBit(byte aspect)
		=> (Aspect)aspect is >= Aspect.Fire and <= Aspect.Water ? (byte)(1 << aspect) : (byte)0;

	/// <summary>A hit of the enemy named <paramref name="nameId"/> on the player carried <paramref name="aspect"/>.</summary>
	internal static void NoteElement(uint nameId, byte aspect)
	{
		if (nameId != 0 && ElementBit(aspect) is > 0 and var bit)
		{
			_elementsSeen[nameId] = (byte)(_elementsSeen.GetValueOrDefault(nameId) | bit);
		}
	}

	/// <summary>
	/// Whether <paramref name="enemy"/> strikes with one of <paramref name="elements"/>, by its actions on the fight sheet or by
	/// a hit seen.
	/// </summary>
	internal static bool StrikesWith(Enemy enemy, byte elements)
		=> ((enemy.Elements | _elementsSeen.GetValueOrDefault(enemy.NameId)) & elements) != 0;

	/// <summary>As above, for an enemy of the fight in progress by its name row; no outside a fight on a board.</summary>
	internal static bool StrikesWith(uint nameId, byte elements)
		=> EnemyOf(nameId) is { } enemy && StrikesWith(enemy, elements);

	// The elements of up to two rows of XBMBattleDetailAction (Unknown0 its action, EXDSchema: Action).
	private static byte ElementsOnSheet(Lumina.Excel.ExcelSheet<Lumina.Excel.Sheets.XBMBattleDetailAction>? actions, ushort first, ushort second)
	{
		return (byte)(Of(first) | Of(second));

		byte Of(ushort row)
			=> row != 0 && actions?.GetRowOrDefault(row) is { } detail
				&& Service.GetSheet<Lumina.Excel.Sheets.Action>()?.GetRowOrDefault(detail.Unknown0) is { } action
				? ElementBit(action.Aspect)
				: (byte)0;
	}
}
