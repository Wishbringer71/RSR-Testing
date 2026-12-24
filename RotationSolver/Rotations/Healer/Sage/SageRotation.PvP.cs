using RotationSolver.Engine.State;

namespace RotationSolver.Rotations.Healer.Sage;

public partial class SageRotation
{
	private static ulong _kardionWanted;

	/// <summary>Whether this member is the one <see cref="KardionMovesPvP"/> found.</summary>
	private protected static readonly Func<IBattleChara, bool> IsKardionWanted = static member => member.GameObjectId == _kardionWanted;

	/// <summary>
	/// Whether Kardion belongs on another member: Kardia costs nothing and is ready again after a second, and the bearer gets
	/// the healing of each Dosis III and the barrier of Eukrasian Dosis III. It goes to an attacked member in the critical class,
	/// else to whom more enemies have as their target than the bearer; at a tie it stays (concept 25, "PvP: Jobs", A1509).
	/// </summary>
	private protected bool KardionMovesPvP
	{
		get
		{
			IBattleChara? bearer = null, wanted = null;
			var most = 0;
			var endangered = false;
			var party = DataCenter.PartyMembers;
			for (var i = 0; i < party.Count; i++)
			{
				var member = party[i];
				if (member is not { IsDead: false } || member.DistanceToPlayer() > KardiaPvP.Action.Range)
				{
					continue;
				}

				var bears = member.HasStatus(true, StatusID.Kardion_2872);
				if (bears)
				{
					bearer = member;
				}

				var attackers = member.EnemiesOn();
				if (attackers == 0)
				{
					continue;
				}

				var falls = member.IsInCriticalClass();
				if ((falls && !endangered) || (falls == endangered && (attackers > most || (attackers == most && bears))))
				{
					wanted = member;
					most = attackers;
					endangered = falls;
				}
			}

			if (wanted == null || wanted.GameObjectId == bearer?.GameObjectId)
			{
				return false;
			}

			_kardionWanted = wanted.GameObjectId;
			return true;
		}
	}
}
