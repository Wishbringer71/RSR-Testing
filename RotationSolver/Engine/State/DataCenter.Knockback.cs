using RotationSolver.Updaters;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.State;

// Concept 13, the knockback that misses the player, and concept 18, the lead times of BossModReborn's timeline.
internal static partial class DataCenter
{
	private static readonly FrameCached<(IBattleChara Caster, Action Action, float Left)?> _listedKnockback = new(FindListedKnockback);

	/// <summary>
	/// Seconds until the next knockback the anti-knockback actions answer: a listed cast that reaches the player, or the one
	/// BossModReborn names where its timeline is used. <see cref="float.MaxValue"/> without one.
	/// </summary>
	internal static float KnockbackIn
		=> Math.Min(_listedKnockback.Value?.Left ?? float.MaxValue, Service.Config.UseBmrTimeline ? BMRNextKnockbackIn : float.MaxValue);

	/// <summary>
	/// The listed, uninterruptible knockback cast of an enemy or helper that reaches the player and lands first, with the
	/// seconds left to it; null for none. Without a window: its readers set theirs.
	/// </summary>
	private static (IBattleChara Caster, Action Action, float Left)? FindListedKnockback()
	{
		(IBattleChara Caster, Action Action, float Left)? first = null;
		var casters = AreaCasters;
		for (var i = 0; i < casters.Count; i++)
		{
			var h = casters[i];
			if (h == null || h.GameObjectId == 0 || !h.HasNativeState() || !IsAreaCastEnemy(h) || !h.IsCasting || h.IsCastInterruptible
				|| !OtherConfiguration.HostileCastingKnockback.Contains(h.CastActionId))
			{
				continue;
			}

			var left = h.TotalCastTime - h.CurrentCastTime;
			if (left > 0f && (first == null || left < first.Value.Left) && TryGetCastAction(h, out var act) && AreaCastCanReachPlayer(h, act))
			{
				first = (h, act, left);
			}
		}

		return first;
	}

	/// <summary>
	/// True while a listed knockback is to be answered now: from two GCDs before it lands, or earlier when the next spell
	/// would end too late, until a press no longer arrives before it. Stores caster and action in
	/// <see cref="KnockbackReachingPlayer"/>, or null when there is none. The area window closes a GCD before the landing and
	/// leaves a caster whose spells fill the GCD no slot for Surecast.
	/// </summary>
	private static bool IsAnyHostileCastingKnockback()
	{
		KnockbackReachingPlayer = null;
		if (_listedKnockback.Value is not { } cast || !KnockbackCallsNow(cast.Left, GCDTime(2)))
		{
			return false;
		}

		KnockbackReachingPlayer = (cast.Caster, cast.Action);
		return true;
	}

	/// <summary>
	/// Whether a knockback in <paramref name="hitIn"/> seconds is to be answered now: within <paramref name="lead"/>, or
	/// before the next GCD's spell when that would end after the last press that still arrives, and no earlier than the
	/// answer's effect lasts. False once a press would come too late.
	/// </summary>
	internal static bool KnockbackCallsNow(float hitIn, float lead)
	{
		if (!PressReachesBeforeSnapshot(hitIn))
		{
			return false;
		}

		if (hitIn <= lead)
		{
			return true;
		}

		if (hitIn > DefensiveValues.DurationOf((uint)ActionID.SurecastPvE))
		{
			return false;
		}

		// A spell already held back is no longer the next GCD's, so the hold itself calls for the answer.
		var spell = ActionUpdater.NextGCDAction?.Info.CastTime ?? 0f;
		return DateTime.UtcNow < _castHeldUntil
			|| (spell > 0f && DefaultGCDRemain + spell >= hitIn - Math.Max(0f, TankbusterForecast.RoundTrip));
	}

	/// <summary>
	/// Whether a spell of <paramref name="castTime"/> begun now would keep the player from answering a knockback: it ends
	/// after the last press that still arrives, while his anti-knockback action is ready and not yet up. The wait ends with
	/// the press, at the latest with the knockback (concept 18, the lead times of BossModReborn's timeline).
	/// </summary>
	internal static bool KnockbackOutruns(float castTime)
	{
		if (castTime <= 0f || !InCombat || IsPvP || !Service.Config.UseKnockback)
		{
			return false;
		}

		var hitIn = KnockbackIn;
		if (hitIn >= float.MaxValue || castTime < hitIn - Math.Max(0f, TankbusterForecast.RoundTrip) || !PressReachesBeforeSnapshot(hitIn)
			|| CurrentRotation is not CustomRotation { AntiKnockbackReady: true })
		{
			return false;
		}

		_castHeldUntil = DateTime.UtcNow.AddSeconds(hitIn);
		return true;
	}

	// Until when the knockback a spell was held back for lands.
	private static DateTime _castHeldUntil;
}
