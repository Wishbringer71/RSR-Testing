using ECommons.GameHelpers;
using Action = Lumina.Excel.Sheets.Action;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// An announced hit on the player: what it is, and in how many seconds it lands.
/// </summary>
internal readonly record struct AnnouncedHitOnPlayer(string Name, float LandsIn);

/// <summary>
/// What the raise protection (Transcendent, status 418) is worth right now: which announced hit on the player lands
/// while it lasts, and which lands after it (concept 11, "Nach der eigenen Wiederbelebung", A539).
/// </summary>
/// <remarks>
/// <para>The protection ends with the first action the player begins - a cast at its start, an instant, an item, the mount
/// - so it is worth something only against hits that land before he acts. Measured in 896 windows of 29 fight logs: an enemy
/// action reached the bearer in 133 while it lasted, 98 of them announced by a cast of the same action.</para>
///
/// <para>Detection only: no option, no threshold. Whether the protection is spent is the dispatch's decision.</para>
/// </remarks>
internal static class RaiseProtection
{
	/// <summary>Seconds the protection has left; zero when the player does not carry it.</summary>
	internal static float Remaining
	{
		get
		{
			var player = Player.Object;
			return player != null ? StatusHelper.TimedStatusLeft(player, (uint)StatusID.Transcendent) : 0f;
		}
	}

	/// <summary>
	/// The first announced hit that can land on the player within <paramref name="remaining"/> seconds: a cast at him or
	/// reaching him that ends by then, a tankbuster or area marker on him - its moment is not known, so it counts as
	/// landing within -, or a BossModReborn raidwide or tankbuster on him predicted by then. Null when none.
	/// </summary>
	internal static AnnouncedHitOnPlayer? FirstWithin(float remaining)
	{
		if (DataCenter.IsTankbusterVfxOnPlayer())
		{
			return new("a tankbuster marker on you", 0f);
		}

		if (DataCenter.IsAreaVfxReachingPlayer())
		{
			return new("a stack or hit series marker on you", 0f);
		}

		if (FirstCast(remaining, within: true) is { } cast)
		{
			return cast;
		}

		if (Service.Config.UseBmrTimeline)
		{
			// No prediction reads as float.MaxValue, and so does the remaining time in the frames the status was only just
			// taken from the action effect: that is no hit within it (A1631).
			if (RaidwideHitsPlayer && DataCenter.BMRNextRaidwideIn is < float.MaxValue and var raidwide && raidwide <= remaining)
			{
				return new("a BossModReborn raidwide", DataCenter.BMRNextRaidwideIn);
			}

			if (TankbusterHitsPlayer && DataCenter.BMRTankbusterOnPlayerIn is < float.MaxValue and var tankbuster && tankbuster <= remaining)
			{
				return new("a BossModReborn tankbuster", tankbuster);
			}
		}

		return null;
	}

	/// <summary>
	/// Returns an announced hit on the player that lands after remaining seconds: the first such cast in the casters'
	/// order, else a BossModReborn raidwide, else its tankbuster, these two only within the window given. Not always
	/// the earliest: a cast goes before a sooner raidwide. Null when none.
	/// </summary>
	internal static AnnouncedHitOnPlayer? FirstAfter(float remaining, float raidwideWindow, float tankbusterWindow)
	{
		if (FirstCast(remaining, within: false) is { } cast)
		{
			return cast;
		}

		if (Service.Config.UseBmrTimeline)
		{
			var raidwide = DataCenter.BMRNextRaidwideIn;
			if (RaidwideHitsPlayer && raidwide > remaining && raidwide <= remaining + raidwideWindow)
			{
				return new("a BossModReborn raidwide", raidwide);
			}

			var tankbuster = DataCenter.BMRTankbusterOnPlayerIn;
			if (TankbusterHitsPlayer && tankbuster > remaining && tankbuster <= remaining + tankbusterWindow)
			{
				return new("a BossModReborn tankbuster", tankbuster);
			}
		}

		return null;
	}

	/// <summary>
	/// The first announced hit within <paramref name="remaining"/> seconds the player could only avoid by moving: a stack or hit
	/// series marker on him, or an enemy cast whose shape reaches him and that is not aimed at him. A raidwide or a cast at him
	/// is no such hit - no step avoids it. Null when none (concept 03, "Limit Break allein", A630).
	/// </summary>
	/// <remarks>The area list holds what hit the whole party, raidwides and stacks alike; whether a step leaves a listed cast is
	/// asked of its shape now, as before a spell begins: it reaches him and leaves a living member outside
	/// (<see cref="DataCenter.CastCertainlyDodgeable"/>; concept 13, "Raidwide oder ausweichbare Fläche", A750).</remarks>
	internal static AnnouncedHitOnPlayer? FirstDodgeableWithin(float remaining)
	{
		if (DataCenter.IsAreaVfxReachingPlayer())
		{
			return new("a stack or hit series marker on you", 0f);
		}

		// The shared walk over the casters (A739, concept 24): a static condition with its values as state, no allocation.
		return FirstCastWhere(remaining, static (h, player, left, remaining) => left <= remaining && h.CastTargetObjectId != player
			&& (OtherConfiguration.HostileCastingArea.Contains(h.CastActionId)
				? DataCenter.CastCertainlyDodgeable(h)
				: DataCenter.CastReachesPlayer(h) && !(ReachesEvenIfHeMoves(h.CastActionId) && DataCenter.CastCannotBeLeft(h, left))));
	}

	// Actions that hit the player this session without killing him: for a cast the area list does not hold - recording off,
	// fewer than four members, alone - the evidence the list gives elsewhere (concept 13, "Ungelistet und unausweichlich",
	// A1377). A first cast still counts as avoidable: what only cover saves from has the same large shape. Each with the time
	// of its last hit.
	private static readonly Dictionary<uint, DateTime> _survived = [];

	// Of those, the ones that later missed him alive: he found a way out, so the cast is avoidable for the rest of the session.
	private static readonly Dictionary<uint, DateTime> _missedSince = [];

	// A landing in helpers' casts of their own, one per member, misses him with all but one: a hit and a miss within a
	// global cooldown are one landing.
	private static bool OneLanding(DateTime a, DateTime b) => Math.Abs((a - b).TotalSeconds) <= TankbusterTable.LeastSeriesWindow;

	private static bool ReachesEvenIfHeMoves(uint actionId)
		=> _survived.ContainsKey(actionId)
			&& (!_missedSince.TryGetValue(actionId, out var missed) || OneLanding(DateTime.UtcNow, missed));

	/// <summary>
	/// Notes that a landing of <paramref name="actionId"/> missed the living player, when the action had hit him before. Taken
	/// back when it hits him within a global cooldown: then the two belong to one landing.
	/// </summary>
	internal static void NoteMissOfPlayer(uint actionId)
	{
		if (_survived.TryGetValue(actionId, out var hit) && !OneLanding(DateTime.UtcNow, hit))
		{
			_ = _missedSince.TryAdd(actionId, DateTime.UtcNow);
		}
	}

	/// <summary>
	/// Notes that actionId hit the player for share of his maximum HP. The share is what the game reports, the part
	/// behind his barrier, so his HP alone tell whether he survived it (A1563). A miss noted within a global cooldown
	/// belongs to the same landing and is taken back.
	/// </summary>
	internal static void NoteHitOnPlayer(uint actionId, float share)
	{
		if (Player.Object is { IsDead: false } player && share * player.MaxHp < player.CurrentHp)
		{
			_survived[actionId] = DateTime.UtcNow;
			if (_missedSince.TryGetValue(actionId, out var missed) && OneLanding(DateTime.UtcNow, missed))
			{
				_ = _missedSince.Remove(actionId);
			}
		}
	}

	// Unless the prediction names whom it hits and leaves him out (A273).
	private static bool RaidwideHitsPlayer => DataCenter.BMRRaidwideHitsPlayer ?? true;

	// As everywhere a BossModReborn tankbuster is read for the player (A220).
	/// <summary>
	/// True when BossModReborn's predicted tankbuster counts as one on the player (<see
	/// cref="DataCenter.BMRTankbusterOnPlayerIn"/>): when it names its targets, or, where it names nobody, when he is a tank
	/// or the party has no tank.
	/// </summary>
	private static bool TankbusterHitsPlayer => DataCenter.BMRTankbusterTargetsKnown
		|| DataCenter.Role == JobRole.Tank || DataCenter.PartyTank == null;

	// A cast of an enemy aimed at the player, or one whose shape reaches him, listed or not. A cast that ends while the
	// protection lasts counts as landing within it, although its effect comes a moment after the bar: acted on, the
	// protection would be gone when it lands, which is the costly side of the doubt.
	private static AnnouncedHitOnPlayer? FirstCast(float remaining, bool within)
	{
		return FirstCastWhere((remaining, within), static (h, player, left, s) => (left <= s.remaining) == s.within
			&& (h.CastTargetObjectId == player || DataCenter.CastReachesPlayer(h)));
	}

	// The first enemy cast `wanted` takes - given the caster, the player's id and the seconds left - named for the trace.
	// Over every caster of the enemy side, helpers and unlisted casts included (A750).
	private static AnnouncedHitOnPlayer? FirstCastWhere<T>(T state, Func<IBattleChara, ulong, float, T, bool> wanted)
	{
		var player = Player.Object;
		var hostiles = DataCenter.CastingEnemies;
		if (player == null || hostiles == null)
		{
			return null;
		}

		for (var i = 0; i < hostiles.Count; i++)
		{
			var h = hostiles[i];
			if (h == null || !h.IsValid() || !h.IsCasting)
			{
				continue;
			}

			var left = Math.Max(0f, h.TotalCastTime - h.CurrentCastTime);
			if (!wanted(h, player.GameObjectId, left, state))
			{
				continue;
			}

			var action = Service.GetSheet<Action>().GetRowOrDefault(h.CastActionId);
			var name = action.HasValue ? action.Value.Name.ToString() : string.Empty;
			return new($"{name} #{h.CastActionId} from {h.Name.TextValue}", left);
		}

		return null;
	}
}
