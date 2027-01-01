namespace RotationSolver.Rotations.Ranged.Machinist;

// Concept 14, "Maschinist": Wildfire deals nothing on an enemy that dies under it.
public sealed partial class MCH_Reborn
{
	private static ulong _detonatorTold;

	/// <summary>
	/// True while the enemy under the player's Wildfire carries a stack and is forecast to die before the next weave: the
	/// rest of this GCD and the lock of the weaponskill after it. Any later Detonator would come too late, and Wildfire
	/// with all its stacks is lost; any earlier one gives up the stack of that weaponskill. False without a forecast, and
	/// while Wildfire was only just applied and its stacks cannot be read.
	/// </summary>
	private static bool DetonatorDue
	{
		get
		{
			if (!HasWildfire)
			{
				_detonatorTold = 0;
				return false;
			}

			foreach (var enemy in AllHostileTargets)
			{
				var stacks = enemy.StatusStack(true, StatusID.Wildfire);
				if (stacks is 0 or byte.MaxValue)
				{
					continue;
				}

				var dies = enemy.GetCorrectedTTK();
				var nextWeave = DataCenter.DefaultGCDRemain + ActionHelper.AbilityClipWindow;
				if (float.IsNaN(dies) || dies >= nextWeave)
				{
					return false;
				}

				if (_detonatorTold != enemy.GameObjectId)
				{
					_detonatorTold = enemy.GameObjectId;
					DefenseTrace.Line($"machinist: Detonator with {stacks} stacks on {enemy.Name} - forecast to die in {dies:F1} s, the next weave is {nextWeave:F1} s away");
				}

				return true;
			}

			return false;
		}
	}
}
