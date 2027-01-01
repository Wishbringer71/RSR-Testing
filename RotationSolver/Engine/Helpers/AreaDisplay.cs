using ECommons.GameHelpers;
using ECommons.SplatoonAPI;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A920, A921): each enemy area cast is shown by the one
/// source that knows its shape, and no second one contradicts it.
/// <list type="number">
/// <item>With a ground marker the game draws it. A ring Splatoon's projection would draw against that marker (it reads the
/// omen's digits as yalms), or a cone whose angle it cannot read and draws as a half circle, goes into Splatoon's projection
/// blacklist; the game's marker stays.</item>
/// <item>A cast without one that the running module lists, while BossMod projects it into the world: BossMod alone, Splatoon's
/// projection is silenced for the cast.</item>
/// <item>Any other circle, line or cross without one: Splatoon's
/// projection, which draws them as RSR would, except the circles it leaves out by size; else RSR, through Splatoon
/// (<see cref="DataCenter.PlainAreaShape"/>, the shape <see cref="DataCenter.CastReachesPlayer"/> tests). An action in
/// Splatoon's blacklist RSR never draws, and a fixed circle only while one can still leave it.</item>
/// <item>Cones and rings without a marker name no angle or inner circle anywhere and are left out, and so is a charge.</item>
/// </list>
/// Nothing happens without Splatoon.
/// </summary>
internal static class AreaDisplay
{
	private const string Namespace = "RotationSolver.Areas";
	private static readonly Dictionary<ulong, (uint Action, float Total)> _drawn = [];
	private static bool? _tracedConnected;
	private static string? _tracedSource;
	private static DateTime _bossModStamp;
	private static bool _bossModRead, _bossModInWorld, _bossModUnreadableTraced;

	/// <summary>
	/// Goes through the enemy casts that are new and settles who shows each area: the game's marker, BossMod,
	/// Splatoon's projection, or a shape RSR draws through Splatoon until the cast ends. With DrawAreasWithoutMarker
	/// off or Splatoon not connected it only releases what it drew and forgets the casts settled.
	/// </summary>
	internal static void Update()
	{
		if (!Service.Config.DrawAreasWithoutMarker)
		{
			SplatoonProjection.ReleaseEnded(null);
			_drawn.Clear();
			return;
		}

		var connected = Splatoon.IsConnected();
		if (_tracedConnected != connected)
		{
			_tracedConnected = connected;
			DefenseTrace.Line($"area display: {(connected ? "connected to Splatoon" : "Splatoon is not connected - nothing is drawn")}");
		}

		var casters = DataCenter.CastingEnemies;
		if (!connected || casters == null)
		{
			SplatoonProjection.ReleaseEnded(null);
			_drawn.Clear();
			return;
		}

		SplatoonProjection.ReleaseEnded(casters);

		for (var i = 0; i < casters.Count; i++)
		{
			var h = casters[i];
			if (h == null || !h.IsValid() || !h.IsCasting || h.CastActionId == 0)
			{
				continue;
			}

			var total = h.TotalCastTime;
			if (_drawn.TryGetValue(h.GameObjectId, out var drawn) && drawn.Action == h.CastActionId && drawn.Total == total)
			{
				continue;
			}

			_drawn[h.GameObjectId] = (h.CastActionId, total);
			if (Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(h.CastActionId) is not { } act || act.EffectRange == 0)
			{
				continue;
			}

			var left = Math.Max(0f, total - h.CurrentCastTime);
			if (act.Omen.RowId != 0)
			{
				BlockMisreadRing(h, act);
				BlockHalfCone(h, act);
			}
			else if (LeftToBossMod(h, act))
			{
				continue;
			}
			else if (Drawable(h, act, left) is { } shape)
			{
				var until = Environment.TickCount64 + (long)TimeSpan.FromSeconds(left).TotalMilliseconds;
				Splatoon.AddDynamicElement(Namespace, Build(shape), until);
				if (shape.Cross)
				{
					// The bar across; a quarter turn in the plane.
					Splatoon.AddDynamicElement(Namespace, Build(shape with { Direction = new(shape.Direction.Z, 0f, -shape.Direction.X) }), until);
				}
			}
		}

		PruneEnded(casters);
	}

	// Concept 13: a ring Splatoon's projection draws against the game's marker goes into its blacklist, while the
	// projection draws here; the marker shows the ring.
	private static void BlockMisreadRing(IBattleChara h, Lumina.Excel.Sheets.Action act)
	{
		var territory = DataCenter.TerritoryID;
		if (SplatoonProjection.MisreadRing(act) is not { } ring || !SplatoonProjection.DrawsIn(territory)
			|| !SplatoonProjection.Block(h, act.RowId, territory))
		{
			return;
		}

		DefenseTrace.Line($"area display: {act.Name.ToString()} #{act.RowId} blocked in Splatoon's projection - it draws {ring.Inner}-{ring.Outer} from the marker's name, the game lays the marker to {act.EffectRange}");
	}

	// Concept 13 (A1480): the same for a cone the projection draws as a half circle over the game's marker.
	private static void BlockHalfCone(IBattleChara h, Lumina.Excel.Sheets.Action act)
	{
		var territory = DataCenter.TerritoryID;
		if (SplatoonProjection.HalfCone(act) && SplatoonProjection.DrawsIn(territory) && SplatoonProjection.Block(h, act.RowId, territory))
		{
			DefenseTrace.Line($"area display: {act.Name.ToString()} #{act.RowId} kept out of Splatoon's projection - it draws a half circle, the marker's name gives it no angle");
		}
	}

	// Concept 13 (A1479): the running module knows the shape from recordings, or judged that there is none to show. Splatoon
	// would draw the sheet's shape beside it, so its projection is silenced while the cast runs. An unreadable list leaves
	// every cast to the module and Splatoon alone.
	private static bool LeftToBossMod(IBattleChara h, Lumina.Excel.Sheets.Action act)
	{
		if (!BossModDrawsInWorld() || BossModActions.Knows(act.RowId) is false)
		{
			return false;
		}

		TraceSource("BossMod projects its module into the world - casts without a marker are left to it");
		if (BossModActions.Knows(act.RowId) is true && SplatoonProjection.DrawsIn(DataCenter.TerritoryID))
		{
			SplatoonProjection.Silence(h, act.RowId, DataCenter.TerritoryID);
		}

		return true;
	}

	// The shape RSR draws for a cast without a marker; null where another source draws it or none knows it.
	/// <summary>
	/// Returns the shape RSR draws for a cast without a marker; null for a ring, a cone or a charge, for a shape nobody knows, for
	/// an action on Splatoon's blacklist, where Splatoon's projection draws it, and for a fixed circle the player can
	/// no longer leave.
	/// </summary>
	private static DataCenter.AreaShape? Drawable(IBattleChara h, Lumina.Excel.Sheets.Action act, float left)
	{
		// A ring or cone without a marker reads as a plain circle in the hit test, which stays on the safe side there;
		// drawn, it would show a shape the game does not use. Whether a charge's place still holds when it lands is not known.
		if ((CastType)act.CastType == CastType.Donut || DataCenter.IsCharge(act) || DataCenter.IsConeCastType(act.CastType)
			|| DataCenter.PlainAreaShape(h, act) is not { } shape || SplatoonProjection.Blacklisted(act.RowId))
		{
			return null;
		}

		if (SplatoonProjection.DrawsIn(DataCenter.TerritoryID) && (shape.Line || act.EffectRange < SplatoonProjection.RaidwideSize))
		{
			TraceSource("Splatoon's projection draws circles and lines here - they are left to it");
			return null;
		}

		TraceSource("RSR draws circles and lines without a marker");
		return shape.Line || shape.Follows != 0 || CanLeave(shape, left) ? shape : null;
	}

	// A fixed circle is worth drawing while one can still leave it: its depth at the player's place is less than the
	// way BossMod's speed covers in the cast time left. Without a speed every circle is drawn.
	private static bool CanLeave(DataCenter.AreaShape shape, float left)
	{
		var speed = DataCenter.BMRPlayerSpeed;
		if (speed <= 0f || Player.Object is not { } player)
		{
			return true;
		}

		var dx = player.Position.X - shape.Centre.X;
		var dz = player.Position.Z - shape.Centre.Z;
		return shape.Reach - MathF.Sqrt((dx * dx) + (dz * dz)) <= speed * left;
	}

	// BossMod's "Enable projecting radar into the 3D world" draws a running module in the world; read through its settings
	// interface again only when those change.
	private static bool BossModDrawsInWorld()
	{
		if (!DataCenter.BMRHasActiveModule)
		{
			return false;
		}

		var stamp = BMRInfo_IPCSubscriber.ConfigurationLastModified?.Invoke() ?? default;
		if (!_bossModRead || stamp != _bossModStamp || stamp == default)
		{
			_bossModRead = true;
			_bossModStamp = stamp;
			var answer = BMRInfo_IPCSubscriber.Configuration?.Invoke(["BossModuleConfig", "ProjectRadarInto3DWorld"], false);
			if (answer is [var value] && bool.TryParse(value, out var on))
			{
				_bossModInWorld = on;
				_bossModUnreadableTraced = false;
			}
			else
			{
				// Concept 13: what RSR cannot read counts as off and is named once in the trace - here it explains why
				// RSR draws beside a module that may draw the same cast.
				_bossModInWorld = false;
				if (!_bossModUnreadableTraced)
				{
					_bossModUnreadableTraced = true;
					DefenseTrace.Line("area display: BossMod's settings are not readable - its projection into the world counts as off");
				}
			}
		}

		return _bossModInWorld;
	}

	/// <summary>
	/// Writes which source draws the areas to the trace when it differs from the last one written. Compares by
	/// reference, so callers must pass constant strings.
	/// </summary>
	private static void TraceSource(string source)
	{
		if (!ReferenceEquals(_tracedSource, source))
		{
			_tracedSource = source;
			DefenseTrace.Line($"area display: {source}");
		}
	}

	/// <summary>
	/// Turns an area shape into a filled Splatoon element: a line with its half width, the first bar of a cross, a circle that follows an actor,
	/// or a circle at a fixed place. The lifetime is set by the caller.
	/// </summary>
	private static Element Build(DataCenter.AreaShape shape)
	{
		Element element;
		if (shape.Line)
		{
			element = new Element(ElementType.LineBetweenTwoFixedCoordinates);
			element.SetRefCoord(shape.Cross ? shape.Centre - (shape.Direction * shape.Reach) : shape.Centre);
			element.SetOffCoord(shape.Centre + (shape.Direction * shape.Reach));
			element.radius = shape.HalfWidth;
		}
		else if (shape.Follows != 0)
		{
			element = new Element(ElementType.CircleRelativeToActorPosition)
			{
				refActorComparisonType = RefActorComparisonType.ObjectID,
				refActorObjectID = (uint)shape.Follows,
			};
			element.radius = shape.Reach;
		}
		else
		{
			element = new Element(ElementType.CircleAtFixedCoordinates);
			element.SetRefCoord(shape.Centre);
			element.radius = shape.Reach;
		}

		element.Filled = true;
		return element;
	}

	// A caster that stopped casting is forgotten, so its next cast of the same action draws again.
	private static void PruneEnded(List<IBattleChara> casters)
	{
		if (_drawn.Count == 0)
		{
			return;
		}

		List<ulong>? gone = null;
		foreach (var id in _drawn.Keys)
		{
			var stillCasting = false;
			for (var i = 0; i < casters.Count; i++)
			{
				if (casters[i] is { } c && c.GameObjectId == id && c.IsCasting)
				{
					stillCasting = true;
					break;
				}
			}

			if (!stillCasting)
			{
				(gone ??= []).Add(id);
			}
		}

		if (gone != null)
		{
			foreach (var id in gone)
			{
				_ = _drawn.Remove(id);
			}
		}
	}
}
