using System.Globalization;
using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): when the protective duty action of one encounter answers a
/// cast - Heavenly Shield against Agrias and her Sword Knights in the Orbonne Monastery, Vril against Lakshmi.
/// </summary>
internal static class EncounterGuard
{
	private const uint JudgmentBlade = 14423;
	private const uint MortalBlow = 14430;
	private const uint DivineRuination = 14424;
	private const uint Jagadishwari = 9026;

	/// <summary>
	/// Area hits of these encounters that none of the shipped lists carries: BossModReborn's module draws Mortal Blow as a circle
	/// to step out of, yet its 30 yalms cover the arena. Listed, mitigation and heals go in the first half of its cast and the
	/// shield in the second, in the first fight already.
	/// </summary>
	internal static readonly uint[] UnlistedAreaCasts = [MortalBlow];

	// The shield took every hit up to 42 degrees off the facing and none from 52 on: the quarter circle in front.
	private const double ShieldHalfAngle = Math.PI / 4;

	private static DateTime _embraceAnnounced = DateTime.MinValue;
	private static readonly Dictionary<ulong, (uint Cast, bool InFront)> _traced = [];

	/// <summary>
	/// Whether Heavenly Shield pressed now takes a hit: one of the three casts it blocks lands within a GCD, reaches the player and
	/// its caster stands in front of him. Not in front, the shield would cost the GCD and protect nothing.
	/// </summary>
	internal static bool HeavenlyShieldTakesAHit()
	{
		if (!DataCenter.Orbonne || Player.Object is not { } player || !StatusHelper.PlayerHasStatus(false, StatusID.Shieldbearer))
		{
			return false;
		}

		var facing = player.GetFaceVector();
		var hostiles = DataCenter.AllHostileTargets;
		for (var i = 0; i < hostiles.Count; i++)
		{
			var h = hostiles[i];
			if (!IsPendingShieldHit(h, player) || h.TotalCastTime - h.CurrentCastTime > DataCenter.DefaultGCDTotal)
			{
				continue;
			}

			var toCaster = h.Position - player.Position;
			toCaster.Y = 0;
			var off = facing.AngleTo(toCaster);
			var inFront = off <= ShieldHalfAngle;
			var now = (h.CastActionId, inFront);
			if (!_traced.TryGetValue(h.GameObjectId, out var traced) || traced != now)
			{
				_traced[h.GameObjectId] = now;
				DefenseTrace.Line(string.Create(CultureInfo.InvariantCulture,
					$"heavenly shield against #{h.CastActionId}, {h.TotalCastTime - h.CurrentCastTime:F1} s left, caster {off * 180 / Math.PI:F0} degrees off your facing: {(inFront ? "in front" : "not in front, no shield")}"));
			}

			if (inFront)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the shield is up, or just pressed, for a hit that has not landed: every action breaks it. A press counts until its
	/// recast has run, its status is long there by then; after that the status alone decides, as a step ends the shield (A1559).
	/// </summary>
	internal static bool HoldsHeavenlyShield()
	{
		if (!DataCenter.Orbonne || Player.Object is not { } player
			|| (!JustPressedShield() && !StatusHelper.PlayerHasStatus(false, StatusID.HeavenlyShield)))
		{
			return false;
		}

		var hostiles = DataCenter.AllHostileTargets;
		for (var i = 0; i < hostiles.Count; i++)
		{
			if (IsPendingShieldHit(hostiles[i], player))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>True while Heavenly Shield was the last action and its recast has not run out since.</summary>
	private static bool JustPressedShield()
		=> IActionHelper.IsLastAction(ActionID.HeavenlyShieldPvE)
			&& Service.GetSheet<Lumina.Excel.Sheets.Action>()?.GetRowOrDefault((uint)ActionID.HeavenlyShieldPvE) is { } shield
			&& DataCenter.TimeSinceLastAction.TotalMilliseconds < shield.Recast100ms * 100;

	// Divine Ruination hits along the line to each tethered player; the two others hit whoever stands in their circle.
	private static bool IsPendingShieldHit(IBattleChara? h, IBattleChara player)
	{
		return h != null && h.IsValid() && h.IsCasting && h.CastActionId switch
		{
			JudgmentBlade or MortalBlow => DataCenter.CastReachesPlayer(h),
			DivineRuination => h.IsTetheredToSpecificTarget(player),
			_ => false,
		};
	}

	/// <summary>
	/// Notes that Alluring Embrace is announced when Jagadishwari lands in Lakshmi's duties, as neither has a cast;
	/// EmbraceAhead reads it. Alluring Embrace kills everyone without Vril. Every other packet is ignored.
	/// </summary>
	internal static void ObserveLanding(in ActionEffectSet set)
	{
		if (set.Action is { RowId: Jagadishwari } && (DataCenter.Emanation || DataCenter.EmanationEX))
		{
			_embraceAnnounced = DateTime.UtcNow;
			DefenseTrace.Line("vril against Alluring Embrace: Jagadishwari landed");
		}
	}

	/// <summary>
	/// Whether Alluring Embrace is still to come in this fight: announced since it began, and no Vril taken since.
	/// </summary>
	internal static bool EmbraceAhead()
	{
		if (_embraceAnnounced == DateTime.MinValue)
		{
			return false;
		}

		if (StatusHelper.PlayerHasStatus(false, StatusID.Vril)
			|| (DateTime.UtcNow - _embraceAnnounced).TotalSeconds > DataCenter.CombatTimeRaw)
		{
			_embraceAnnounced = DateTime.MinValue;
			return false;
		}

		return true;
	}
}
