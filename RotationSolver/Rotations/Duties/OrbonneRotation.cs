namespace RotationSolver.Rotations.Duties;

/// <summary>
/// The variant action.
/// </summary>
[DutyTerritory(826)]
public abstract class OrbonneRotation : DutyRotation
{
}

public partial class DutyRotation
{
	/// <summary>
	///
	/// </summary>
	/// <param name="setting">The action setting to modify.</param>
	static partial void ModifyHeavenlyShieldPvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
		setting.StatusNeed = [StatusID.Shieldbearer];
		setting.ActionCheck = EncounterGuard.HeavenlyShieldTakesAHit;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="setting">The action setting to modify.</param>
	static partial void ModifyHeavenlySwordPvE(ref ActionSetting setting)
	{
		setting.IsFriendly = false;
		setting.StatusNeed = [StatusID.Swordbearer];
		setting.ActionCheck = () => HeavenlySwordHasVulnerabilityInCone();
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	private static bool HeavenlySwordHasVulnerabilityInCone()
	{
		var player = Player;
		if (player == null)
		{
			return false;
		}

		if (DataCenter.AllHostileTargets == null)
		{
			return false;
		}

		const float range = 6f;
		// In a fight of 24 players the sword struck targets up to 63 degrees off the facing and missed at 66, and reached them from the
		// edge of their hitbox; 12.5 degrees from their centre left the shields and traps standing (A1486).
		var halfAngleRad = 60 * Math.PI / 180.0;
		var thresholdCos = Math.Cos(halfAngleRad);

		var faceVec = Vector3.Normalize(player.GetFaceVector());

		foreach (var t in DataCenter.AllHostileTargets)
		{
			if (t == null)
			{
				continue;
			}

			var dir = t.Position - player.Position;
			dir.Y = 0;
			var reach = range + t.HitboxRadius;
			if (dir.LengthSquared() > reach * reach)
			{
				continue;
			}

			var ndir = Vector3.Normalize(dir);
			double dot = Vector3.Dot(faceVec, ndir);
			if (dot < thresholdCos)
			{
				continue;
			}

			if (t.HasStatus(false, StatusID.VulnerabilityDown_1782, StatusID.VulnerabilityDown_350))
			{
				return true;
			}
		}

		return false;
	}
}