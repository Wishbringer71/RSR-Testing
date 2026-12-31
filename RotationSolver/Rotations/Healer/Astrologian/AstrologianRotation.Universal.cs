using ECommons.DalamudServices;

namespace RotationSolver.Rotations.Healer.Astrologian;

public partial class AstrologianRotation
{
	// Row 6565 of the BNpcName sheet, "Earthly Star": the figure a placed star stands as, owned by the Astrologian, at the
	// spot its burst goes out from (seen so in an ACT log of 09.12.2026; A1055). The game links no action to it.
	private const uint EarthlyStarName = 6565;

	private static ulong _starSeen;
	private static DateTime _starSeenAt;
	private static bool _starHadIdleInside;
	private static ulong _starSetOff;
	private static ulong _starEntryOf;
	private static string _starEntry = string.Empty;

	/// <summary>
	/// Sets the player's Earthly Star off while an enemy not fighting yet that the pull guard spares is still outside its
	/// reach and, at the rate it has closed in over the last GCD, reaches the edge within one GCD - the longest wait for
	/// the next ability window. Left alone while such an enemy is already inside: setting it off would pull that one now,
	/// and it may walk out again before the star bursts by itself. Stellar Detonation is allowed under Earthly Dominance too
	/// (its effect text), so its Giant Dominance need is skipped here (concept 03, "Flächen, die Gegner
	/// treffen, und Gegner, die noch nicht kämpfen", A1055).
	/// </summary>
	private protected override bool KeepPlacedAreaOffIdleEnemies(out IAction? act)
	{
		act = null;
		var star = OwnStar();
		var now = DateTime.UtcNow;
		if (star == null)
		{
			// Gone since it was last looked at, within a GCD, with a spared enemy inside: the burst reached it - the case
			// the rule could not avert.
			if (_starSeen != 0 && _starHadIdleInside && now - _starSeenAt <= TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal))
			{
				DefenseTrace.Line($"earthly star went off with an enemy not fighting yet in reach: {_starEntry}");
			}

			_starSeen = 0;
			_starHadIdleInside = false;
			return false;
		}

		_starSeen = star.GameObjectId;
		_starSeenAt = now;
		_starHadIdleInside = false;
		if (!DataCenter.AreaMaySparePull(true))
		{
			return false;
		}

		var seconds = HostileMovement.IdleArrival(star.Position, EarthlyStarPvE.Info.EffectRange, true, out var inside, out var gap);
		_starHadIdleInside = inside;
		if (inside && _starEntryOf != star.GameObjectId)
		{
			_starEntryOf = star.GameObjectId;
			_starEntry = HostileMovement.IdleWalkedIn(star.Position, EarthlyStarPvE.Info.EffectRange, true, out var walked)
				? $"it had walked in for a GCD, {walked:F1} y"
				: "no approach to see";
		}

		if (inside || seconds > DataCenter.DefaultGCDTotal
			|| !StellarDetonationPvE.CanUse(out act, skipStatusNeed: true, skipAoeCheck: true))
		{
			return false;
		}

		if (_starSetOff != star.GameObjectId)
		{
			_starSetOff = star.GameObjectId;
			DefenseTrace.Line($"earthly star set off early: an enemy not fighting yet {gap:F1} y outside its reach, "
				+ $"{seconds:F1} s to its edge ({(HasGiantDominance ? "Giant" : "Earthly")} Dominance)");
		}

		return true;
	}

	// The player's own star, while one stands: only then does the player carry one of the two dominance effects.
	private static IBattleChara? OwnStar()
	{
		if ((!HasEarthlyDominance && !HasGiantDominance) || ECommons.GameHelpers.Player.Object is not { } player || Svc.Objects is not { } objects)
		{
			return null;
		}

		var playerId = player.GameObjectId;
		var count = objects.Length;
		for (var i = 0; i < count; i++)
		{
			if (objects[i] is IBattleChara figure && figure.OwnerId == playerId && figure.NameId == EarthlyStarName)
			{
				return figure;
			}
		}

		return null;
	}
}
