using System.Globalization;
using System.Text.RegularExpressions;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 01, "Die Rotation als Ganzes: Wohin die TP gehen" (A1533): the TP of both gauges go as
/// <see cref="BeastmasterTPPlan"/> works out from the gauges, the standing heart and the recasts.
/// </summary>
public sealed partial class BST_Reborn
{
	// The most stacks of Mastered or Natural Instinct the gauge holds (the gauge's three notches each).
	private const int FullInstinctStacks = 3;

	// The combos, whose texts state no potency.
	internal static readonly uint[] ComboActions = [44910, 44911, 44912, 44913, 44914, 44915, 44916];
	private static readonly Regex StatedPotency = new(@"potency of (?<value>\d[\d,]*)", RegexOptions.Compiled);

	// The hearts clockwise, as the plan counts them.
	private static readonly StatusID[] Hearts = [StatusID.VolantHeart, StatusID.RampantHeart, StatusID.DurantHeart, StatusID.EldritchHeart];

	private ((int Job, int Level) Text, BeastmasterPet Pet) _tpRulesFor = ((0, -1), BeastmasterPet.None);
	private BeastmasterTPPlan.Rules _tpRules;
	private BeastmasterTPPlan.Step _tpBlocked;
	private long _tpBlockedAt;
	private long _tpBlockedSeen;

	/// <summary>
	/// The next use of the TP: an axe or a finisher, Trick, Rally or Rallying Cheer, or none while waiting is worth more.
	/// A step that cannot go for a GCD - out of reach, a familiar kept from acting - leaves the slot to the other side.
	/// </summary>
	private bool SpendTP(out IAction? act)
	{
		act = null;
		var rules = TPRules();
		if (rules.AxeNeed <= 0 || rules.Full <= rules.AxeNeed)
		{
			return false;
		}

		var state = TPState(rules);

		// Trick's heart comes with its hit, a median 1.25 s after it is pressed and 2.2 s in nine of ten (517 uses). An axe
		// before it would complete nothing, or the combo Trick was to complete.
		if ((state.Heart == BeastmasterTPPlan.NoHeart || state.Heart != rules.TrickAffinity)
			&& DataCenter.LastUseOf(TrickPvE.ID, TrickPvE.AdjustedID) is { } used
			&& (DateTime.UtcNow - used).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return false;
		}

		var step = BeastmasterTPPlan.Choose(state, rules);
		if (step == BeastmasterTPPlan.Step.Wait)
		{
			_tpBlocked = step;
			return false;
		}

		if (!TakeStep(step, out act))
		{
			var now = Environment.TickCount64;
			var gcd = TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal).TotalMilliseconds;
			// Not asked for a GCD - the fight before, a pause -, the wait begins anew.
			if (step != _tpBlocked || now - _tpBlockedSeen > gcd)
			{
				_tpBlocked = step;
				_tpBlockedAt = now;
			}

			_tpBlockedSeen = now;

			if (now - _tpBlockedAt <= gcd)
			{
				return false;
			}

			var other = step switch
			{
				BeastmasterTPPlan.Step.Trick => state.Own >= rules.Full && rules.HasFinisher ? BeastmasterTPPlan.Step.Finisher : BeastmasterTPPlan.Step.Axe,
				BeastmasterTPPlan.Step.Axe or BeastmasterTPPlan.Step.Finisher => BeastmasterTPPlan.Step.Trick,
				_ => BeastmasterTPPlan.Step.Wait,
			};
			if (!BeastmasterTPPlan.Ready(state, other, rules) || !TakeStep(other, out act))
			{
				return false;
			}

			step = other;
		}
		else
		{
			_tpBlocked = BeastmasterTPPlan.Step.Wait;
		}

		var standing = state.Heart switch
		{
			BeastmasterTPPlan.NoHeart => "no heart",
			BeastmasterTPPlan.FinisherHeart => "a finisher's heart",
			_ => Hearts[state.Heart].ToString(),
		};
		TraceHorn($"bst tp: {step} | TP {state.Own:F0}, familiar {state.Familiar:F0} | {standing}, chain {state.Combos}{(state.Glow ? ", glow" : string.Empty)}"
			+ $" | stacks {state.Mastered} and {state.Natural}");
		return true;
	}

	/// <summary>
	/// Turns a step of the TP plan into its action: an axe in compass order, else the first of the four that can go; a
	/// finisher whose required status is up, else any; Trick, but not right after Parting Blow; Rally or Rallying
	/// Cheer. False for the waiting step and when nothing of the step can go.
	/// </summary>
	private bool TakeStep(BeastmasterTPPlan.Step step, out IAction? act)
	{
		act = null;
		return step switch
		{
			// The axe that keeps the compass clockwise, so that it or the Trick after it completes intentionally.
			BeastmasterTPPlan.Step.Axe => CompassAxe(out act)
				|| GaleAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true)
				|| SpinningAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true)
				|| MistralAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true)
				|| AvalancheAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true),
			BeastmasterTPPlan.Step.Finisher => Finisher(skipStatusNeed: false, out act) || Finisher(skipStatusNeed: true, out act),
			BeastmasterTPPlan.Step.Trick => !IsLastAction(true, PartingBlowPvE) && TrickPvE.CanUse(out act, skipStatusNeed: true),
			BeastmasterTPPlan.Step.Rally => RallyPvE.CanUse(out act),
			BeastmasterTPPlan.Step.RallyingCheer => RallyingCheerPvE.CanUse(out act),
			_ => false,
		};
	}

	/// <summary>
	/// Builds the start state of the TP plan from the live game: own and familiar TP, instincts, combo count, the
	/// running heart or finisher glow with its time left, and in how many weave slots Rally, Rallying Cheer, Avalanche
	/// Axe and Trick are ready.
	/// </summary>
	private BeastmasterTPPlan.State TPState(in BeastmasterTPPlan.Rules rules)
	{
		var heart = BeastmasterTPPlan.NoHeart;
		var left = 0f;
		for (var i = 0; i < Hearts.Length; i++)
		{
			var time = StatusHelper.PlayerStatusTime(false, Hearts[i]);
			if (time > left)
			{
				(heart, left) = (i, time);
			}
		}

		var glow = MathF.Max(StatusHelper.PlayerStatusTime(false, StatusID.Sunstrider), StatusHelper.PlayerStatusTime(false, StatusID.Moonstalker));
		if (heart == BeastmasterTPPlan.NoHeart && glow > 0f)
		{
			(heart, left) = (BeastmasterTPPlan.FinisherHeart, glow);
		}

		// The next familiar is on its way while another horn is ready: its Trick cannot go yet.
		var trickIn = SlotsUntil(TrickPvE);
		return new BeastmasterTPPlan.State
		{
			Own = TPCount,
			Familiar = PetTPCount,
			Mastered = MasteredInstinct,
			Natural = NaturalInstinct,
			RallyIn = SlotsUntil(RallyPvE),
			CheerIn = SlotsUntil(RallyingCheerPvE),
			AxeIn = SlotsUntil(AvalancheAxePvE),
			TrickIn = ActiveBattlehorn != 0 ? trickIn : Math.Max(1, trickIn),
			Heart = heart,
			HeartLeft = Slots(MathF.Min(left, rules.HeartLasts * WeaveSlot)),
			Combos = ChainCount,
			Glow = glow > 0f,
		};
	}

	// What the plan needs of the sheets and effect texts, read once per level and familiar.
	private BeastmasterTPPlan.Rules TPRules()
	{
		var read = (ActionTooltip.TextState(), CurrentPet);
		if (read != _tpRulesFor)
		{
			var axe = (uint)ActionID.AvalancheAxePvE;
			var axeLeast = PotencyOf(ActionID.AvalancheAxePvE);
			var profile = FamiliarOf(CurrentPet);

			// Kept only once everything was readable; the familiar's row can come a moment after the familiar.
			_tpRulesFor = axeLeast > 0f && (profile != null || CurrentPet == BeastmasterPet.None) ? read : ((0, -1), BeastmasterPet.None);
			var trickLeast = profile is { TrickPotency: > 0f } ? profile.TrickPotency : axeLeast;
			var trickAffinity = Array.IndexOf(Hearts, profile?.TrickHeart ?? 0);
			_tpRules = new BeastmasterTPPlan.Rules
			{
				AxeNeed = AxeTPNeed,
				TrickNeed = TrickTPNeed,
				Full = GaugeFullTP,
				AxeLeast = axeLeast,
				AxeMost = ActionTooltip.TryStatedHighestPotency(axe, out var axeMost) ? axeMost : axeLeast,
				TrickLeast = trickLeast,
				TrickMost = profile != null && ActionTooltip.TryStatedHighestPotency(profile.TrickId, out var trickMost) ? trickMost : trickLeast,
				FinisherPotency = PotencyOf(ActionID.BrutalRagePvE),
				RallyBase = RestoredByStacks(ActionID.RallyPvE, 0),
				RallyEach = RestoredByStacks(ActionID.RallyPvE, 1) - RestoredByStacks(ActionID.RallyPvE, 0),
				CheerBase = RestoredByStacks(ActionID.RallyingCheerPvE, 0),
				CheerEach = RestoredByStacks(ActionID.RallyingCheerPvE, 1) - RestoredByStacks(ActionID.RallyingCheerPvE, 0),
				MostStacks = FullInstinctStacks,
				RefillRecast = Slots(RallyPvE.Cooldown.RecastTimeOneChargeRaw),
				AxeRecast = Slots(AvalancheAxePvE.Cooldown.RecastTimeOneChargeRaw),
				TrickRecast = Slots(TrickPvE.Cooldown.RecastTimeOneChargeRaw),
				HeartLasts = ActionTooltip.TryStatedDuration(axe, out var lasts) ? Slots(lasts) : 0,
				HasTrick = false,
				HasRally = false,
				HasCheer = false,
				HasFinisher = InstinctualMasteryTrait.EnoughLevel,
				TrickAffinity = trickAffinity,
			};
		}

		var trick = TrickPvE.EnoughLevel && TrickPvE.IsEnabled && (ActiveBattlehorn != 0 || ReplacementHornReady);
		return _tpRules with
		{
			HasTrick = trick,
			HasRally = InCombat && RallyPvE.EnoughLevel && RallyPvE.IsEnabled,
			HasCheer = InCombat && trick && RallyingCheerPvE.EnoughLevel && RallyingCheerPvE.IsEnabled,
		};
	}

	// The plan counts in weave slots, two to a GCD.
	private static float WeaveSlot => DataCenter.DefaultGCDTotal / 2;

	private static int Slots(float seconds) => WeaveSlot > 0f ? (int)MathF.Ceiling(seconds / WeaveSlot) : 0;

	private static int SlotsUntil(IBaseAction action) => action.Cooldown.HasOneCharge ? 0 : Slots(action.Cooldown.RecastTimeRemainOneChargeRaw);

	// The first potency the effect text states (an axe: at the least TP; a finisher: on each enemy), 0 without one.
	internal static float PotencyOf(ActionID action)
	{
		var match = StatedPotency.Match(ActionTooltip.Text((uint)action));
		return match.Success && float.TryParse(match.Groups["value"].Value.Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
			? value
			: 0f;
	}
}
