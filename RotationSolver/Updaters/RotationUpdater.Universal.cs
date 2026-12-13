namespace RotationSolver.Updaters;

internal static partial class RotationUpdater
{
	/// <summary>
	/// The rotation that runs when none of <paramref name="rotations"/> is the chosen one: the first that is no extra
	/// rotation, else the first.
	/// </summary>
	private static ICustomRotation Fallback(List<ICustomRotation> rotations)
	{
		foreach (var rotation in rotations)
		{
			if (!rotation.IsExtra())
			{
				return rotation;
			}
		}

		return rotations[0];
	}

	/// <summary>
	/// Whether <paramref name="rotation"/> is the one that runs for the player's job and its combat type when nothing is
	/// chosen - the rotation whose settings a player who never chose one has stored under the empty choice (concept 03,
	/// "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	internal static bool IsFallback(ICustomRotation rotation, CombatType combatType)
		=> CustomRotationsLookup.TryGetValue(DataCenter.Job, out var byType)
			&& byType.TryGetValue(combatType, out var rotations)
			&& rotations.Count > 0
			&& Fallback(rotations).GetType() == rotation.GetType();
}
