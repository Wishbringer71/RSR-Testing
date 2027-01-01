using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause" (A880): when the player walks, measured on
/// him, so that RSR begins no spell his walking will break - how many seconds before a hit that reaches him he steps off,
/// and how long he stands, after a walk broke a spell, before he walks again. Learned per session; without a measurement
/// the rule is the one before it.
/// </summary>
internal static class MoveForecast
{
	private static DateTime _frame;

	// Seconds until a hit that reaches the player lands, read once per frame (every spell of the rotation asks).
	private static float _mustLeaveIn = float.MaxValue;
	private static bool _wasMoving;
	private static bool _wasCasting;
	private static bool _castAnswered;
	private static uint _castAction;
	private static float _castElapsed;

	private static DateTime _castStart = DateTime.MinValue;

	// The hit whose dodge was measured last: a lead is taken once per hit, and only once the hit stops reaching the player
	// before it lands - a step taken for another reason teaches nothing (code review A883).
	private static DateTime _sampledLanding = DateTime.MinValue;
	private static float _candidateLead = float.NaN;
	private static DateTime _candidateLanding = DateTime.MinValue;
	private static readonly List<float> _leads = [];
	private static readonly List<float> _pauses = [];

	// The hits he stood through to the landing: no spell breaks on them, and without them every hit counted as one he leaves
	// (A1844). _standLanding: when the hit he stands in now lands.
	private static int _stays;
	private static DateTime _standLanding = DateTime.MinValue;

	// After a walk broke a spell, until a spell ends whole: a phase in which the player stops and walks again.
	private static bool _inPhase;
	private static DateTime _stoppedAt = DateTime.MinValue;

	/// <summary>The median of the measured leads, seconds before the landing; 0 without a measurement.</summary>
	internal static float Lead { get; private set; }

	// How long before the end of a spell the game has it and walking breaks it no more, from the last spell that ended whole.
	private static float _slide;

	/// <summary>
	/// Whether a spell of castTime seconds must not begin: it is longer than the time until a hit that reaches the
	/// player, or, by his measured leads before a hit or his measured pauses after a broken spell, beginning it costs
	/// more than an instant GCD.
	/// </summary>
	internal static bool Refuses(float castTime)
	{
		Observe();
		if (castTime <= 0f)
		{
			return false;
		}

		if (_inPhase && !_wasMoving && _pauses.Count > 0 && StartCostsMore(_pauses, (float)(DateTime.UtcNow - _stoppedAt).TotalSeconds, 1f, castTime))
		{
			return true;
		}

		if (_mustLeaveIn == float.MaxValue)
		{
			return false;
		}

		return castTime > _mustLeaveIn || (_leads.Count > 0 && StartCostsMore(_leads, _mustLeaveIn, -1f, castTime, _stays));
	}

	/// <summary>
	/// Whether the expected loss of beginning a spell now is at least that of an instant GCD. Each measurement says when the
	/// player walks on a clock that reads <paramref name="now"/> and runs in <paramref name="direction"/> (his leads count
	/// down to the landing, his pauses up from the stop); those already passed are out. <paramref name="stays"/> counts the
	/// measurements in which he did not walk at all. A walk before the game has the spell
	/// costs the time cast, and the instant follows all the same; one held back costs what the instant is worth less.
	/// </summary>
	/// <remarks>That worth runs from nothing lost (Toxikon) to all of it (no instant ready). The loss is linear in it, so only
	/// its mean decides, and with nothing known of the moment that is half a GCD (<c>cast_start_model.py</c>).</remarks>
	private static bool StartCostsMore(List<float> walks, float now, float direction, float castTime, int stays = 0)
	{
		var breakable = Math.Max(0f, castTime - _slide);
		var instantLoss = DataCenter.DefaultGCDTotal / 2f;
		var ahead = stays;
		var loss = 0f;
		foreach (var walk in walks)
		{
			var walksIn = (walk - now) * direction;
			if (walksIn <= 0f)
			{
				continue;
			}

			ahead++;
			if (walksIn < breakable)
			{
				loss += walksIn + instantLoss;
			}
		}

		// Before a hit, standing later than ever measured: he is about to go. In a pause: he has stopped for good.
		return ahead == 0 ? direction < 0f : loss / ahead >= instantLoss;
	}

	/// <summary>
	/// Whether the player is likely walking off a hit during the span that begins in <paramref name="from"/> seconds and ends
	/// in <paramref name="to"/>: the hit lands after the span begins, and he steps off by his measured lead before it ends.
	/// A hit that lands before the span is over by then. Not when he stood through more of the measured hits than he left. For a cast that is due later (the Beastmaster's relief, concept 01, B6).
	/// </summary>
	internal static bool WalksWithin(float from, float to)
	{
		Observe();
		return _leads.Count >= _stays && _mustLeaveIn < float.MaxValue && _mustLeaveIn > from && to > _mustLeaveIn - Lead;
	}

	// Seconds until a hit that reaches the player lands: RSR's certain one, or BossMod's zone on his spot.
	private static float MustLeaveIn()
	{
		var certain = MovementLock.CertainDodgeableWithin(float.MaxValue)?.LandsIn ?? float.MaxValue;
		return Math.Min(certain, MovementLock.SpotDangerIn());
	}

	/// <summary>
	/// Learns a hit the player stands through: its landing passes while it reached him to the end and he never walked. A hit
	/// that goes away before - a cast interrupted, a zone moved - teaches nothing. Landings within a GCD of the last measured
	/// one are the same measurement, as one spell meets them all.
	/// </summary>
	private static void ObserveStand(DateTime now, bool stands)
	{
		if (stands && _standLanding != DateTime.MinValue && now >= _standLanding)
		{
			_sampledLanding = _standLanding;
			_stays++;
			DefenseTrace.Line($"move forecast: stood through a hit ({_stays} of {_stays + _leads.Count})");
		}

		_standLanding = stands && IsLanding(now) && (now.AddSeconds(_mustLeaveIn) - _sampledLanding).TotalSeconds > DataCenter.DefaultGCDTotal
			? now.AddSeconds(_mustLeaveIn)
			: DateTime.MinValue;
	}

	/// <summary>Whether what reaches the player is a landing ahead of him that a DateTime can hold.</summary>
	/// <remarks>A989: BossMod gives a zone without a time DateTime.MinValue (already active, about -6.4e10 s over its IPC) and a
	/// lasting one DateTime.MaxValue - neither is a landing to walk ahead of, and the first one threw here. One float step below
	/// what is left to DateTime.MaxValue keeps BossMod's own reading of it, a moment apart from this one, out.</remarks>
	private static bool IsLanding(DateTime now)
		=> _mustLeaveIn > 0f && _mustLeaveIn < MathF.BitDecrement((float)(DateTime.MaxValue - now).TotalSeconds);

	/// <summary>
	/// Once per game frame, from the movement update (every frame, the spell's own frames included - the rotation does not
	/// ask for spells while one runs): the walking, the spell, and what to learn from them.
	/// </summary>
	internal static unsafe void Observe()
	{
		var frame = Svc.Framework.LastUpdate;
		if (frame == _frame)
		{
			return;
		}

		_frame = frame;
		var player = Player.Object;
		if (player == null)
		{
			_mustLeaveIn = float.MaxValue;
			return;
		}

		var now = DateTime.UtcNow;
		var moving = Player.IsMoving || DataCenter.BMRMoveRequested;
		// Read only where the spell start uses it: in combat (the reads walk BossMod's zones).
		_mustLeaveIn = DataCenter.InCombat ? MustLeaveIn() : float.MaxValue;

		ObserveStand(now, !moving && !player.IsDead);

		if (!float.IsNaN(_candidateLead))
		{
			if (now >= _candidateLanding)
			{
				_candidateLead = float.NaN;
			}
			else if (_mustLeaveIn == float.MaxValue)
			{
				Lead = Learn(_leads, _candidateLead, "lead before a hit");
				_candidateLead = float.NaN;
			}
		}

		if (moving && !_wasMoving)
		{
			if (IsLanding(now) && now > _sampledLanding)
			{
				_sampledLanding = now.AddSeconds(_mustLeaveIn);
				_candidateLead = _mustLeaveIn;
				_candidateLanding = _sampledLanding;
			}

			if (_inPhase)
			{
				var stood = (float)(now - _stoppedAt).TotalSeconds;
				if (stood <= DataCenter.DefaultGCDTotal)
				{
					Learn(_pauses, stood, "pause in a walking phase");
				}
			}
		}
		else if (!moving && _wasMoving)
		{
			_stoppedAt = now;
		}

		if (_inPhase && !moving && (now - _stoppedAt).TotalSeconds > DataCenter.DefaultGCDTotal)
		{
			// A halt longer than a GCD breaks no spell of that length: it counts among the pauses as one that never ends.
			_inPhase = false;
			_pauses.Add(float.PositiveInfinity);
		}

		var casting = player.IsCasting;
		if (casting && !_wasCasting)
		{
			_castStart = now;
		}

		if (casting)
		{
			var info = ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)player.Address)->GetCastInfo();
			var answered = info != null && info->SourceSequence != 0 && info->ResponseSourceSequence == info->SourceSequence;
			if (answered && !_castAnswered && _wasCasting)
			{
				_slide = Math.Max(0f, info->TotalCastTime - info->CurrentCastTime);
			}

			_castAnswered = answered;
			_castAction = player.CastActionId;
			_castElapsed = player.CurrentCastTime;
		}
		else if (_wasCasting)
		{
			if (!_castAnswered && moving && RotationSolver.Updaters.CancelCastUpdater.OwnCancelAt < _castStart)
			{
				_inPhase = true;
				DefenseTrace.Line($"cast broken by moving: #{_castAction} {_castElapsed:F2} s in | lead {Lead:F2} s ({_leads.Count})"
					+ $" | pauses ({_pauses.Count})");
			}
			else if (_castAnswered)
			{
				if (_inPhase)
				{
					_pauses.Add(float.PositiveInfinity);
				}

				_inPhase = false;
			}
		}

		_wasCasting = casting;
		_wasMoving = moving;
	}

	/// <summary>Adds a measured value in seconds to the samples, traces it and returns the new median.</summary>
	private static float Learn(List<float> samples, float value, string what)
	{
		samples.Add(value);
		var median = Median(samples);
		DefenseTrace.Line($"move forecast: {what} {value:F2} s, median {median:F2} s from {samples.Count}");
		return median;
	}

	/// <summary>
	/// Returns the median of the samples without reordering the list; with an even count the mean of the middle two.
	/// The list must not be empty.
	/// </summary>
	private static float Median(List<float> samples)
	{
		var sorted = samples.ToArray();
		Array.Sort(sorted);
		var mid = sorted.Length / 2;
		return sorted.Length % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2f;
	}
}
