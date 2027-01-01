namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The directions BossModReborn forbids as a source of the gaze watch (concept 03, "BossModReborns verbotene Richtungen", A1704).
/// </summary>
internal static partial class GazeWatch
{
	private static readonly Predicate<Gazer> IsDirection = static gazer => gazer.From == Origin.Module;

	// One key from the first direction named until none is: an entry carries no id, and the trace names the hold once.
	private static uint _directionRun;
	private static bool _directionsBefore;

	/// <summary>
	/// Adds each direction BossModReborn forbids that no gaze known here covers, as an eye one yalm away on its centre. Called
	/// after RSR's own sources and before their distrust, so that a gaze RSR let go of does not come back this way.
	/// </summary>
	private static void AddDirections(IBattleChara player, float lead)
	{
		var directions = DataCenter.BMRDirections;
		if (directions.Count > 0 && !_directionsBefore)
		{
			_directionRun++;
		}

		_directionsBefore = directions.Count > 0;
		var own = _gazers.Count;
		foreach (var direction in directions)
		{
			if (!IsKnown(direction, player, own, lead))
			{
				var eye = player.Position + new Vector3(MathF.Sin(direction.Center), 0f, MathF.Cos(direction.Center));
				_gazers.Add(new Gazer(eye, (ulong)(uint)HashCode.Combine(Origin.Module, _directionRun), false, direction.In, Origin.Module, 0, 0)
				{
					Half = direction.HalfWidth,
				});
			}
		}
	}

	// Whether one of RSR's own gazes - the first <own> of the list - is this direction: its centre lies on the eye, for an
	// inverted gaze opposite it, and both end together. BossModReborn counts to the effect, RSR to the end of the bar.
	private static bool IsKnown(DataCenter.BmrDirection direction, IBattleChara player, int own, float lead)
	{
		var together = SleepInterruptWatch.CastTail + OrFrame(lead);
		for (var i = 0; i < own; i++)
		{
			var gazer = _gazers[i];
			var toEye = gazer.Eye - player.Position;
			var at = MathF.Atan2(toEye.X, toEye.Z) + (gazer.Inverted ? MathF.PI : 0f);
			if (MathF.Abs(gazer.Left - direction.In) <= together && MathF.Abs(Difference(direction.Center, at)) <= gazer.Half)
			{
				return true;
			}
		}

		return false;
	}

	// How long before it counts a direction only BossModReborn knows holds actions where RSR does not turn for it: the lead
	// alone, as a module may name it many seconds ahead, and with turning away off a GCD more, in which the player turns.
	private static float DirectionLead()
		=> OrFrame(MeasuredLead()) + (Service.Config.TurnAwayFromGazes ? 0f : DataCenter.DefaultGCDTotal);

	// The lead, or one frame while none is known: without a measured delay, and with turning away off.
	private static float OrFrame(float lead) => float.IsInfinity(lead) ? AnimationLockTweak.MeanFrameTime : lead;

	// Takes the directions only BossModReborn knows out of this frame's gazes; true when there were any.
	private static bool DropDirections() => _gazers.RemoveAll(IsDirection) > 0;

	/// <summary>
	/// The facing to turn to within the lead: near the running cast's or the target's direction, else the middle of the widest
	/// safe gap; null when none is safe. A running cast the game does not have yet keeps going while the facing stays within
	/// its limit around the cast's target (A777); only where no safe direction is left there does the turn break it.
	/// </summary>
	private static float? SafeFacing(IBattleChara player, float lead)
	{
		var near = CastAim(player, out var aim) ? SafeNear(player, aim, float.DegreesToRadians(CastHalfAngleDegrees), lead)
			: TargetAim(player, out aim) ? SafeNear(player, aim, float.DegreesToRadians(ActionHalfAngleDegrees), lead)
			: null;
		return near ?? SafeRotation(player, lead);
	}
}
