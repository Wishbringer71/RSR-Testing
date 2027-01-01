using System.Collections.Concurrent;

namespace RotationSolver.Engine.Actions;

/// <summary>
/// How many enemies an area attack needs before it brings more than the single target attack it stands in for, by the
/// potencies the tooltips state at the level played (concept 03, "C3 · AoE-vs-ST-Verzweigung", A1465). One fixed number is
/// wrong for most of them: both sides grow at different levels, and a duty played under a level sync goes back to the
/// lower ones.
/// </summary>
internal static class AreaCount
{
	/// <summary>
	/// One area attack or combo and the single target one it replaces: every step with its versions in the order they are
	/// learned; the last learned one counts.
	/// </summary>
	private sealed record Exchange(ActionID[][] Area, ActionID[][] Single);

	/// <summary>
	/// The potency per GCD of both sides at one level; <see cref="RaiseOnly"/> where the single target side fills its gauge
	/// faster, whose worth no tooltip names.
	/// </summary>
	private readonly record struct Figures(float First, float Further, float Single, bool RaiseOnly);

	private static readonly Exchange[] Exchanges =
	[
		// White Mage.
		new([[ActionID.HolyPvE, ActionID.HolyIiiPvE]],
			[[ActionID.StonePvE, ActionID.StoneIiPvE, ActionID.StoneIiiPvE, ActionID.StoneIvPvE, ActionID.GlarePvE, ActionID.GlareIiiPvE]]),
		// Scholar.
		new([[ActionID.ArtOfWarPvE, ActionID.ArtOfWarIiPvE]],
			[[ActionID.RuinPvE_17869, ActionID.BroilPvE, ActionID.BroilIiPvE, ActionID.BroilIiiPvE, ActionID.BroilIvPvE]]),
		// Sage.
		new([[ActionID.DyskrasiaPvE, ActionID.DyskrasiaIiPvE]],
			[[ActionID.DosisPvE, ActionID.DosisIiPvE, ActionID.DosisIiiPvE]]),
		// Astrologian.
		new([[ActionID.GravityPvE, ActionID.GravityIiPvE]],
			[[ActionID.MaleficPvE, ActionID.MaleficIiPvE, ActionID.MaleficIiiPvE, ActionID.MaleficIvPvE, ActionID.FallMaleficPvE]]),
		// Dancer.
		new([[ActionID.WindmillPvE], [ActionID.BladeshowerPvE]],
			[[ActionID.CascadePvE], [ActionID.FountainPvE]]),
		new([[ActionID.RisingWindmillPvE]],
			[[ActionID.ReverseCascadePvE]]),
		new([[ActionID.BloodshowerPvE]],
			[[ActionID.FountainfallPvE]]),
		new([[ActionID.FanDanceIiPvE]],
			[[ActionID.FanDancePvE]]),
		// Bard.
		new([[ActionID.QuickNockPvE, ActionID.LadonsbitePvE]],
			[[ActionID.HeavyShotPvE, ActionID.BurstShotPvE]]),
		new([[ActionID.WideVolleyPvE, ActionID.ShadowbitePvE]],
			[[ActionID.StraightShotPvE, ActionID.RefulgentArrowPvE]]),
		new([[ActionID.RainOfDeathPvE]],
			[[ActionID.BloodletterPvE, ActionID.HeartbreakShotPvE]]),
		// Machinist.
		new([[ActionID.SpreadShotPvE, ActionID.ScattergunPvE]],
			[[ActionID.SplitShotPvE, ActionID.HeatedSplitShotPvE], [ActionID.SlugShotPvE, ActionID.HeatedSlugShotPvE], [ActionID.CleanShotPvE, ActionID.HeatedCleanShotPvE]]),
		// Summoner.
		new([[ActionID.OutburstPvE, ActionID.TridisasterPvE]],
			[[ActionID.RuinPvE, ActionID.RuinIiPvE, ActionID.RuinIiiPvE]]),
		new([[ActionID.AstralFlarePvE]],
			[[ActionID.AstralImpulsePvE]]),
		new([[ActionID.BrandOfPurgatoryPvE]],
			[[ActionID.FountainOfFirePvE]]),
		new([[ActionID.UmbralFlarePvE]],
			[[ActionID.UmbralImpulsePvE]]),
		new([[ActionID.RubyOutburstPvE, ActionID.RubyDisasterPvE, ActionID.RubyCatastrophePvE]],
			[[ActionID.RubyRuinPvE, ActionID.RubyRuinIiPvE, ActionID.RubyRuinIiiPvE, ActionID.RubyRitePvE]]),
		new([[ActionID.TopazOutburstPvE, ActionID.TopazDisasterPvE, ActionID.TopazCatastrophePvE]],
			[[ActionID.TopazRuinPvE, ActionID.TopazRuinIiPvE, ActionID.TopazRuinIiiPvE, ActionID.TopazRitePvE]]),
		new([[ActionID.EmeraldOutburstPvE, ActionID.EmeraldDisasterPvE, ActionID.EmeraldCatastrophePvE]],
			[[ActionID.EmeraldRuinPvE, ActionID.EmeraldRuinIiPvE, ActionID.EmeraldRuinIiiPvE, ActionID.EmeraldRitePvE]]),
		// Red Mage: in the second row Verfire takes the place of Jolt once it is learned.
		new([[ActionID.ScatterPvE, ActionID.ImpactPvE]],
			[[ActionID.VerthunderPvE, ActionID.VerthunderIiiPvE]]),
		new([[ActionID.VerthunderIiPvE]],
			[[ActionID.JoltPvE, ActionID.VerfirePvE]]),
		new([[ActionID.VeraeroIiPvE]],
			[[ActionID.JoltPvE, ActionID.VerfirePvE]]),
		// Ninja.
		new([[ActionID.DeathBlossomPvE], [ActionID.HakkeMujinsatsuPvE]],
			[[ActionID.SpinningEdgePvE], [ActionID.GustSlashPvE], [ActionID.AeolianEdgePvE]]),
		new([[ActionID.KatonPvE]],
			[[ActionID.RaitonPvE]]),
		new([[ActionID.HutonPvE]],
			[[ActionID.SuitonPvE]]),
		new([[ActionID.DotonPvE]],
			[[ActionID.RaitonPvE]]),
		// Reaper.
		new([[ActionID.SpinningScythePvE], [ActionID.NightmareScythePvE]],
			[[ActionID.SlicePvE], [ActionID.WaxingSlicePvE], [ActionID.InfernalSlicePvE]]),
	];

	private static readonly Dictionary<uint, Exchange> ByArea = Index();
	private static readonly ConcurrentDictionary<(uint Action, int Level, (int Job, int Level) Text), Figures> Known = [];
	private static readonly ConcurrentDictionary<uint, (int Level, int Count)> Told = [];

	/// <summary>Whether the number of <paramref name="action"/> follows from the potencies until the player sets one.</summary>
	public static bool FollowsPotency(IBaseAction action) => ByArea.ContainsKey(action.ID);

	/// <summary>
	/// The number of enemies <paramref name="action"/> has to reach: the player's own number where one is set, otherwise the
	/// one that follows from the potencies, or the default for an action without an exchange.
	/// </summary>
	public static int Of(IBaseAction action)
	{
		var config = action.Config;
		int set = config.AoeCount;
		if (set != config.AppliedDefaultAoeCount || !ByArea.TryGetValue(action.ID, out var exchange)
			|| !TryFigures(action.ID, exchange, out var figures))
		{
			return set;
		}

		var (first, further, single) = (figures.First, figures.Further, figures.Single);
		Situation(exchange, ref first, ref further, ref single);
		if (further <= 0f)
		{
			return set;
		}

		// Strictly more than the single target: on a tie that one goes, because its enemy falls sooner.
		var count = first > single ? 1 : 1 + (int)MathF.Floor((single - first) / further) + 1;
		if (figures.RaiseOnly)
		{
			count = Math.Max(count, set);
		}

		Tell(action, count, first, further, single);
		return count;
	}

	/// <summary>
	/// Whether the last step of a begun single target combo beats one GCD of <paramref name="area"/> on the enemies it
	/// would hit: by potency alone, or because it fills the gauge faster while the area reaches no more than the number it
	/// asks for. The area attack would break the combo, whose strongest step is the last. Ask both for <c>CanUse</c>
	/// first. False where the player set a number of his own for the area, or a tooltip states no potency (concept 03,
	/// "Der letzte Schritt einer begonnenen Kombination", A1736).
	/// </summary>
	public static bool FinisherGoesFirst(IBaseAction area, IBaseAction finisher)
	{
		var targets = area.Target.AffectedTargets?.Length ?? 0;
		if (targets == 0 || area.Config.AoeCount != area.Config.AppliedDefaultAoeCount || !ByArea.TryGetValue(area.ID, out var exchange)
			|| !TryFigures(area.ID, exchange, out var figures) || !ActionTooltip.TryStepPotency(finisher.AdjustedID, out var last, out _))
		{
			return false;
		}

		var (first, further, single) = (figures.First, figures.Further, figures.Single);
		Situation(exchange, ref first, ref further, ref single);
		return last > first + (further * (targets - 1))
			|| (targets <= Of(area) && ActionTooltip.GaugeGainOfAll(finisher.AdjustedID) > ActionTooltip.GaugeGainOfAll(area.AdjustedID));
	}

	/// <summary>
	/// Gets the potency per GCD of an area attack and of the single target one it replaces at the synced level, cached
	/// per action, level and the job and level its texts are evaluated with. False when either side has no learned step or a tooltip states no potency.
	/// </summary>
	private static bool TryFigures(uint id, Exchange exchange, out Figures figures)
	{
		var key = (id, DataCenter.PlayerSyncedLevel(), ActionTooltip.TextState());
		if (Known.TryGetValue(key, out figures))
		{
			return true;
		}

		if (!TryAverage(exchange.Area, out var first, out var further, out var areaGauge)
			|| !TryAverage(exchange.Single, out var single, out _, out var singleGauge))
		{
			return false;
		}

		figures = new(first, further, single, singleGauge > areaGauge);
		Known[key] = figures;
		return true;
	}

	/// <summary>What one GCD of a combo brings on the first and on every further enemy, over the steps the level has.</summary>
	private static bool TryAverage(ActionID[][] steps, out float first, out float further, out float gauge)
	{
		first = further = gauge = 0f;
		var count = 0;
		foreach (var versions in steps)
		{
			if (Learned(versions) is not { } step)
			{
				continue;
			}

			if (!ActionTooltip.TryStepPotency((uint)step, out var hit, out var rest))
			{
				return false;
			}

			first += hit;
			further += rest;
			gauge += ActionTooltip.GaugeGainOfAll((uint)step);
			count++;
		}

		if (count == 0)
		{
			return false;
		}

		first /= count;
		further /= count;
		gauge /= count;
		return true;
	}

	/// <summary>
	/// Returns the last action of a list, ordered by level, that the player's synced level has, or null when none is
	/// learned.
	/// </summary>
	private static ActionID? Learned(ActionID[] versions)
	{
		var level = DataCenter.PlayerSyncedLevel();
		for (var i = versions.Length - 1; i >= 0; i--)
		{
			if (DataCenter.LevelOf(versions[i]) <= level)
			{
				return versions[i];
			}
		}

		return null;
	}

	/// <summary>
	/// Changes the potencies by a status of the player, as the tooltips state it: Barrage replaces the area's potency
	/// and triples the single target one, Acceleration adds to Impact, a running Doton adds Hollow Nozuchi to the
	/// Ninja's area combo. Adds what a text states beside the hit: the Raiju Raiton grants, and every hit of Doton over its
	/// duration. Leaves them as they are otherwise.
	/// </summary>
	private static void Situation(Exchange exchange, ref float first, ref float further, ref float single)
	{
		if (Learned(exchange.Area[^1]) is not { } last)
		{
			return;
		}

		switch (last)
		{
			case ActionID.WideVolleyPvE or ActionID.ShadowbitePvE when StatusHelper.PlayerHasStatus(true, StatusID.Barrage)
				&& ActionTooltip.TryBarragePotency((uint)last, out var barrage):
				first = further = barrage;
				single *= BarrageHits;
				break;

			case ActionID.ImpactPvE when StatusHelper.PlayerHasStatus(true, StatusID.Acceleration)
				&& ActionTooltip.TryImpactBonus((uint)ActionID.AccelerationPvE, out var bonus):
				first += bonus;
				further += bonus;
				break;

			case ActionID.HakkeMujinsatsuPvE when DataCenter.LevelOf(ActionID.HollowNozuchiPvE) <= DataCenter.PlayerSyncedLevel()
				&& StatusHelper.PlayerHasStatus(true, StatusID.Doton)
				&& ActionTooltip.TryStatedPotency((uint)ActionID.HollowNozuchiPvE, out var nozuchi):
				first += nozuchi / exchange.Area.Length;
				further += nozuchi / exchange.Area.Length;
				break;

			case ActionID.KatonPvE:
				single += RaijuGain();
				break;

			case ActionID.DotonPvE when ActionTooltip.TryStatedDuration((uint)last, out var lasts):
				// The patch hits when it is laid and with every tick after that.
				var hits = 1f + (long)TimeSpan.FromSeconds(lasts).TotalMilliseconds / DotTickTracker.TickMs;
				first *= hits;
				further *= hits;
				single += RaijuGain();
				break;
		}
	}

	private static readonly ActionID[][] NinjaCombo = [[ActionID.SpinningEdgePvE], [ActionID.GustSlashPvE]];

	/// <summary>
	/// What the Raiju that Raiton grants brings over the combo GCD it takes the place of, the combo with its stronger
	/// finisher from its side; 0 before Raiju is learned or where a text states no potency.
	/// </summary>
	private static float RaijuGain()
	{
		if (DataCenter.LevelOf(ActionID.FleetingRaijuPvE) > DataCenter.PlayerSyncedLevel()
			|| !ActionTooltip.TryStepPotency((uint)ActionID.FleetingRaijuPvE, out var raiju, out _)
			|| !TryAverage(NinjaCombo, out var combo, out _, out _)
			|| !ActionTooltip.TryHighestComboPotency((uint)ActionID.ArmorCrushPvE, out var finisher))
		{
			return 0f;
		}

		var steps = NinjaCombo.Length;
		return Math.Max(0f, raiju - (((combo * steps) + finisher) / (steps + 1)));
	}

	// "Upon execution, Refulgent Arrow will strike the selected target three times" (Barrage).
	private const float BarrageHits = 3f;

	/// <summary>
	/// Writes the required number of enemies and its potencies to the trace, once per action until the level or the
	/// number changes.
	/// </summary>
	private static void Tell(IBaseAction action, int count, float first, float further, float single)
	{
		var told = (DataCenter.PlayerSyncedLevel(), count);
		if (Told.TryGetValue(action.ID, out var before) && before == told)
		{
			return;
		}

		Told[action.ID] = told;
		DefenseTrace.Line($"area count of {action.Name} at level {told.Item1}: {count} (per GCD {first:F0} and {further:F0} for each further enemy, against {single:F0})");
	}

	/// <summary>
	/// Builds the lookup from every area action id, in all its versions and combo steps, to the exchange it belongs to.
	/// </summary>
	private static Dictionary<uint, Exchange> Index()
	{
		Dictionary<uint, Exchange> index = [];
		foreach (var exchange in Exchanges)
		{
			foreach (var versions in exchange.Area)
			{
				foreach (var version in versions)
				{
					index[(uint)version] = exchange;
				}
			}
		}

		return index;
	}
}
