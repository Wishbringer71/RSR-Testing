using ECommons.ExcelServices;

namespace RotationSolver.Engine.State;

internal static partial class DataCenter
{
	/// <summary>
	/// Whether the player's own job has a cleanse for others: the healers, Conjurer, Bard, Blue Mage and Beastmaster (concept
	/// 07, "Wer reinigt", A1694). Not whether it is learned, slotted or ready.
	/// </summary>
	internal static bool JobCleanses => Job is Job.WHM or Job.SCH or Job.AST or Job.SGE or Job.CNJ or Job.BRD or Job.BLU or Job.BST;

	/// <summary>
	/// Whether anything the player has can cleanse: his job, or Recuperation as Phantom Oracle. Only then does RSR look for
	/// a member to cleanse (concept 07, "Wer reinigt", A1694).
	/// </summary>
	internal static bool CanCleanse => JobCleanses || Rotations.Duties.DutyRotation.OracleLevel >= 2;
}
