namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 01, "Die Rotation als Ganzes: Wohin die TP gehen": which instinctual skill, refill or wait comes next. Two ways
/// to spend the TP in the gauges are played forward with the measured law of the combos until their chain ends, and the
/// first step of the one that deals more is taken. Pure arithmetic without the game: .github/tools/tpplan runs this file.
/// </summary>
internal static class BeastmasterTPPlan
{
	/// <summary>What goes next; <see cref="Wait"/> while the best way spends nothing now.</summary>
	internal enum Step { Wait, Axe, Finisher, Trick, Rally, RallyingCheer }

	/// <summary>No heart, and a heart outside the four affinities (Sunstrider, Moonstalker).</summary>
	internal const int NoHeart = -1;
	internal const int FinisherHeart = 4;
	private const int Affinities = 4;

	// The law of the combos (concept 01, "Ketten"): the additional damage is this factor times the damage of the skill that
	// completes the combo, on the target only. Instinctive, intentional, Universality; then by its place in the chain.
	private const float Instinctive = 1.2f;
	private const float Intentional = 1.5f;
	private const float Infinitive = 2f;
	private static readonly float[] ChainFactors = [1f, 1.5f, 2f, 2.5f, 3f];

	/// <summary>
	/// What holds for the whole plan. Times count in steps, the length of one weave slot; affinities run clockwise
	/// (Volant, Rampant, Durant, Eldritch), <see cref="NoHeart"/> where the Trick states none.
	/// </summary>
	internal readonly record struct Rules
	{
		internal required int AxeNeed { get; init; }
		internal required int TrickNeed { get; init; }
		internal required int Full { get; init; }
		internal required float AxeLeast { get; init; }
		internal required float AxeMost { get; init; }
		internal required float TrickLeast { get; init; }
		internal required float TrickMost { get; init; }
		internal required float FinisherPotency { get; init; }
		internal required int RallyBase { get; init; }
		internal required int RallyEach { get; init; }
		internal required int CheerBase { get; init; }
		internal required int CheerEach { get; init; }
		internal required int MostStacks { get; init; }
		internal required int RefillRecast { get; init; }
		internal required int AxeRecast { get; init; }
		internal required int TrickRecast { get; init; }
		internal required int HeartLasts { get; init; }
		internal required bool HasTrick { get; init; }
		internal required bool HasRally { get; init; }
		internal required bool HasCheer { get; init; }
		internal required bool HasFinisher { get; init; }
		internal required int TrickAffinity { get; init; }
	}

	/// <summary>The gauge, the recasts and the standing heart at one step.</summary>
	internal struct State
	{
		internal float Own;
		internal float Familiar;
		internal int Mastered;
		internal int Natural;
		internal int RallyIn;
		internal int CheerIn;
		internal int AxeIn;
		internal int TrickIn;
		internal int Heart;
		internal int HeartLeft;
		internal int Combos;
		internal bool Glow;
	}

	/// <summary>
	/// The next step for the most damage with the TP that stand now. The TP still to come, the end of the fight and the
	/// number of enemies change nothing measurable in the choice (concept 01), so none of them is asked for.
	/// </summary>
	internal static Step Choose(in State now, in Rules rules)
	{
		if (!rules.HasTrick)
		{
			return Next(Way.Alone, now, rules);
		}

		if (!Ready(now, Step.Axe, rules) && !Ready(now, Step.Finisher, rules) && !Ready(now, Step.Trick, rules)
			&& !Ready(now, Step.Rally, rules) && !Ready(now, Step.RallyingCheer, rules))
		{
			return Step.Wait;
		}

		var stacks = PlayForward(Way.Stacks, now, rules, out var stacksFirst);
		var pairs = PlayForward(Way.Pairs, now, rules, out var pairsFirst);
		var step = pairs > stacks ? pairsFirst : stacksFirst;
		if (step != Step.Wait)
		{
			return step;
		}

		// A full gauge gains nothing by waiting: what comes in is lost, and the other side may never fill (no familiar out).
		if (now.Own >= rules.Full && Ready(now, Step.Axe, rules))
		{
			return Step.Axe;
		}

		return now.Familiar >= rules.Full && Ready(now, Step.Trick, rules) ? Step.Trick : Step.Wait;
	}

	// To the end of the chain, at most until a refill is back: every skill spends its gauge and every refill goes once, so
	// the chain runs out by itself.
	private static float PlayForward(Way way, State state, in Rules rules, out Step first)
	{
		first = Next(way, state, rules);
		var sum = Play(ref state, first, rules);
		for (var i = 1; i < rules.RefillRecast && state.Heart != NoHeart; i++)
		{
			sum += Play(ref state, Next(way, state, rules), rules);
		}

		return sum;
	}

	/// <summary>Whether <paramref name="step"/> can go in <paramref name="state"/>.</summary>
	internal static bool Ready(in State state, Step step, in Rules rules)
	{
		return step switch
		{
			Step.Axe => state.AxeIn <= 0 && state.Own >= rules.AxeNeed && (state.Own < rules.Full || !rules.HasFinisher),
			Step.Finisher => rules.HasFinisher && state.AxeIn <= 0 && state.Own >= rules.Full,
			Step.Trick => rules.HasTrick && state.TrickIn <= 0 && state.Familiar >= rules.TrickNeed,
			Step.Rally => rules.HasRally && state.RallyIn <= 0,
			Step.RallyingCheer => rules.HasCheer && state.CheerIn <= 0,
			_ => true,
		};
	}

	/// <summary>Plays one step: the damage in potency, and the state one weave slot later.</summary>
	internal static float Play(ref State state, Step step, in Rules rules)
	{
		var potency = 0f;
		switch (step)
		{
			case Step.Axe:
				var axe = Between(state.Own, rules.AxeNeed, rules.Full, rules.AxeLeast, rules.AxeMost);
				potency = axe + Close(ref state, FactorOfAxe(state), axe, AxeHeart(state, rules), rules, false);
				state.Own = 0f;
				state.AxeIn = rules.AxeRecast;
				break;
			case Step.Finisher:
				var factor = state.Heart == NoHeart ? 0f : state.Glow ? Infinitive : Intentional;
				potency = rules.FinisherPotency + Close(ref state, factor, rules.FinisherPotency, FinisherHeart, rules, false);
				state.Own = 0f;
				state.AxeIn = rules.AxeRecast;
				break;
			case Step.Trick:
				var trick = Between(state.Familiar, rules.TrickNeed, rules.Full, rules.TrickLeast, rules.TrickMost);
				potency = trick + Close(ref state, FactorOfTrick(state, rules), trick, TrickHeart(rules), rules, true);
				state.Familiar = 0f;
				state.TrickIn = rules.TrickRecast;
				break;
			case Step.Rally:
				state.Own = Math.Min(rules.Full, state.Own + RallyGives(state, rules));
				state.Mastered = 0;
				state.RallyIn = rules.RefillRecast;
				break;
			case Step.RallyingCheer:
				state.Familiar = Math.Min(rules.Full, state.Familiar + CheerGives(state, rules));
				state.Natural = 0;
				state.CheerIn = rules.RefillRecast;
				break;
		}

		if (state.Heart != NoHeart && --state.HeartLeft <= 0)
		{
			EndChain(ref state);
		}

		state.RallyIn = Math.Max(0, state.RallyIn - 1);
		state.CheerIn = Math.Max(0, state.CheerIn - 1);
		state.AxeIn = Math.Max(0, state.AxeIn - 1);
		state.TrickIn = Math.Max(0, state.TrickIn - 1);
		return potency;
	}

	/// <summary>Ends the combo chain of a planned state: no heart, no combos counted, no glow.</summary>
	private static void EndChain(ref State state)
	{
		state.Heart = NoHeart;
		state.Combos = 0;
		state.Glow = false;
	}

	// The combo a skill completes, and what it leaves: a stack for its side, its heart, one more combo in the chain. A
	// Universality takes the finisher's heart away and leaves none: the chain ends with it.
	private static float Close(ref State state, float factor, float potency, int heart, in Rules rules, bool familiar)
	{
		var combo = 0f;
		if (state.Heart != NoHeart)
		{
			combo = factor * ChainFactors[Math.Min(state.Combos, ChainFactors.Length - 1)] * potency;
			state.Combos++;
			state.Glow = factor == Intentional;
			if (familiar)
			{
				state.Natural = rules.HasCheer ? Math.Min(rules.MostStacks, state.Natural + 1) : 0;
			}
			else
			{
				state.Mastered = rules.HasRally ? Math.Min(rules.MostStacks, state.Mastered + 1) : 0;
			}
		}
		else
		{
			state.Combos = 0;
			state.Glow = false;
		}

		state.Heart = heart;
		state.HeartLeft = rules.HeartLasts;
		if (factor == Infinitive)
		{
			EndChain(ref state);
		}

		return combo;
	}

	// The axe that follows a heart clockwise completes an intentional combo; no axe follows a finisher's.
	private static float FactorOfAxe(in State state) => state.Heart == FinisherHeart ? Instinctive : Intentional;

	private static float FactorOfTrick(in State state, in Rules rules)
	{
		return state.Heart is >= 0 and < Affinities && rules.TrickAffinity == (state.Heart + 1) % Affinities ? Intentional : Instinctive;
	}

	private static int TrickHeart(in Rules rules) => rules.TrickAffinity == NoHeart ? FinisherHeart : rules.TrickAffinity;

	// The axe's own heart: the one clockwise of the standing one, else the one before the Trick's (BST_Reborn.CompassAxe).
	private static int AxeHeart(in State state, in Rules rules)
	{
		if (state.Heart is >= 0 and < Affinities)
		{
			return (state.Heart + 1) % Affinities;
		}

		return rules.TrickAffinity == NoHeart ? FinisherHeart : (rules.TrickAffinity + Affinities - 1) % Affinities;
	}

	/// <summary>
	/// Interpolates linearly from least at the needed TP to most at full TP, clamped at both ends; returns least when
	/// full is not above need.
	/// </summary>
	private static float Between(float tp, int need, int full, float least, float most)
	{
		return full > need ? least + ((most - least) * Math.Clamp((tp - need) / (full - need), 0f, 1f)) : least;
	}

	private static float RallyGives(in State state, in Rules rules) => rules.RallyBase + (rules.RallyEach * state.Mastered);

	private static float CheerGives(in State state, in Rules rules) => rules.CheerBase + (rules.CheerEach * state.Natural);

	private enum Way { Stacks, Pairs, Alone }

	/// <summary>
	/// Returns the next step of the TP plan under the given strategy (stacks, pairs or alone), or Wait when that step
	/// is not ready in this state.
	/// </summary>
	private static Step Next(Way way, in State state, in Rules rules)
	{
		var step = way switch
		{
			Way.Stacks => Stacks(state, rules),
			Way.Pairs => Pairs(state, rules),
			_ => Alone(state, rules),
		};
		return Ready(state, step, rules) ? step : Step.Wait;
	}

	// For the refills: whichever side still lacks stacks completes the combo, a full side refills at once, and Rally waits
	// for the glow that makes its finisher a Universality.
	private static Step Stacks(in State state, in Rules rules)
	{
		var rally = RallyGives(state, rules);
		var cheer = CheerGives(state, rules);
		var heart = state.Heart != NoHeart;

		// The last weave slot inside the heart, counted from now: a refill now lets its skill follow until then.
		var before = heart ? state.HeartLeft - 1 : 0;
		if (before > 0)
		{
			var trickInTime = state.TrickIn <= before;
			var axeInTime = state.AxeIn <= before;
			if (!((trickInTime && state.Familiar >= rules.TrickNeed) || (axeInTime && state.Own >= rules.AxeNeed)))
			{
				if (trickInTime && state.Familiar + cheer >= rules.TrickNeed && Ready(state, Step.RallyingCheer, rules))
				{
					return Step.RallyingCheer;
				}

				if (axeInTime && state.Own + rally >= rules.AxeNeed && Ready(state, Step.Rally, rules))
				{
					return Step.Rally;
				}
			}
		}

		var masteredFull = state.Mastered >= rules.MostStacks;
		var naturalFull = state.Natural >= rules.MostStacks;
		if (masteredFull && Ready(state, Step.Rally, rules) && (rules.HasFinisher ? state.Glow : state.Own + rally <= rules.Full))
		{
			return Step.Rally;
		}

		if (naturalFull && Ready(state, Step.RallyingCheer, rules) && state.Familiar + cheer <= rules.Full)
		{
			return Step.RallyingCheer;
		}

		if (state.Glow && Ready(state, Step.Finisher, rules))
		{
			return Step.Finisher;
		}

		if (naturalFull || !masteredFull)
		{
			if (state.Own >= rules.AxeNeed && Ready(state, Step.Trick, rules) && state.Heart != TrickHeart(rules))
			{
				return Step.Trick;
			}

			if (heart && Ready(state, Step.Axe, rules))
			{
				return Step.Axe;
			}
		}

		if (masteredFull || !naturalFull)
		{
			if (state.Familiar >= rules.TrickNeed && Ready(state, Step.Axe, rules))
			{
				return Step.Axe;
			}

			if (heart && Ready(state, Step.Trick, rules))
			{
				return Step.Trick;
			}
		}

		return Step.Finisher;
	}

	// For the present combo: the weaker skill opens and the stronger completes, and a refill carries the chain on when
	// neither side has the TP.
	private static Step Pairs(in State state, in Rules rules)
	{
		var axe = Between(state.Own, rules.AxeNeed, rules.Full, rules.AxeLeast, rules.AxeMost);
		var trick = Between(state.Familiar, rules.TrickNeed, rules.Full, rules.TrickLeast, rules.TrickMost);
		var rally = RallyGives(state, rules);
		var cheer = CheerGives(state, rules);
		if (Ready(state, Step.Finisher, rules))
		{
			return Step.Finisher;
		}

		if (state.Heart != NoHeart)
		{
			var left = state.HeartLeft - 1;
			var refills = left > 0;
			if (refills && rules.HasFinisher && state.Mastered >= rules.MostStacks && state.Own + rally >= rules.Full && state.AxeIn <= left
				&& Ready(state, Step.Rally, rules))
			{
				return Step.Rally;
			}

			var axeFollows = state.Own >= rules.AxeNeed && state.AxeIn <= left;
			var trickFollows = state.Familiar >= rules.TrickNeed && state.TrickIn <= left;
			if (axeFollows)
			{
				return Step.Axe;
			}

			if (trickFollows)
			{
				return Step.Trick;
			}

			if (refills && state.Familiar + cheer >= rules.TrickNeed && state.TrickIn <= left && Ready(state, Step.RallyingCheer, rules))
			{
				return Step.RallyingCheer;
			}

			return refills && state.Own + rally >= rules.AxeNeed && state.AxeIn <= left ? Step.Rally : Step.Wait;
		}

		if (state.Natural >= rules.MostStacks && state.Familiar + cheer <= rules.Full && Ready(state, Step.RallyingCheer, rules))
		{
			return Step.RallyingCheer;
		}

		if (!Ready(state, Step.Axe, rules) || !Ready(state, Step.Trick, rules))
		{
			return Step.Wait;
		}

		return trick >= axe ? Step.Axe : Step.Trick;
	}

	// Without a familiar no Trick opens or completes a combo: an axe or a finisher as soon as the TP stand, Rally where
	// nothing of it is lost.
	private static Step Alone(in State state, in Rules rules)
	{
		if (Ready(state, Step.Finisher, rules))
		{
			return Step.Finisher;
		}

		if (Ready(state, Step.Axe, rules))
		{
			return Step.Axe;
		}

		return state.Own + RallyGives(state, rules) <= rules.Full ? Step.Rally : Step.Wait;
	}
}
