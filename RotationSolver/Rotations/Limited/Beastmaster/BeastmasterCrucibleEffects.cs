using ECommons.DalamudServices;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RotationSolver.Rotations.Limited.Beastmaster;

// A1016 (concept 21, "Wirkungen außerhalb der Skala"; an item either has a use or has none, and a use is shown, measured
// and weighed - and so is its absence): the
// effects of beast gear beyond its stats - block strength, an element absorbed as HP, and the statuses it grants on an
// event - read from the English effect text, weighed over the hits of the heaviest fight with the rates the fights measure.
public partial class BeastmasterRotation
{
	/// <summary>A1016: what makes a piece grant its status.</summary>
	private enum ProcTrigger : byte
	{
		Block,
		Damage,
		Crit,
		Kill,
		Combo,
		Flee,
		Evade,
	}

	/// <summary>A1016: what the granted status does, by its effect text.</summary>
	private enum ProcEffect : byte
	{
		NullPhysical,
		NullAll,
		NullMagic,
		Shield,
		MagicCut,
		TakenCut,
		Regen,
		Other,
	}

	/// <summary>A1016: a status a piece grants - on what, by what chance, what it does (its share), how long, how many stacks.</summary>
	private readonly record struct CrucibleProc(ProcTrigger Trigger, float Chance, ProcEffect Effect, float Share, float Duration,
		int MaxStacks, string Status, float Dealt = 0f, float Haste = 0f, float Evasion = 0f);

	// A1023 (stage 3): damage the gear deals beside the attacks, and its yield.
	private static readonly Regex GearAutoAdd = new(@"Deals additional [a-z]+ damage with a potency of (?<share>\d+) after each auto-attack",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearCounter = new(@"Deals [a-z]+ damage with a potency of (?<share>\d+) each time you suffer physical damage",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearLootRate = new(@"Loot Drop Rate \+(?<share>\d+)%", RegexOptions.CultureInvariant);
	private static readonly Regex GearTokenRate = new(@"Territory Tokens Earned \+(?<share>\d+)%", RegexOptions.CultureInvariant);
	// A1026 (stage 4): TP, recasts and critical hits.
	private static readonly Regex GearTPAccumulation = new(@"TP Accumulation \+(?<share>\d+)%", RegexOptions.CultureInvariant);
	private static readonly Regex GearTPRecover = new(@"(?<share>\d+)% chance to recover TP upon completing a combo with a beastmaster instinctual skill",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearRapidRecast = new(@"Rapid Recast \+(?<share>\d+)%", RegexOptions.CultureInvariant);
	private static readonly Regex GearCritPower = new(@"Critical Hit Power \+(?<share>\d+)", RegexOptions.CultureInvariant);
	private static readonly Regex EffectDealt = new(@"increases damage dealt by (?<share>\d+)%", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
	private static readonly Regex EffectHaste = new(@"auto-attack delay by (?<share>\d+)%", RegexOptions.CultureInvariant);
	// A1222: the evasion a granted status adds ("... and evasion by 4%"), a chance to escape a physical hit as the stat's.
	private static readonly Regex EffectEvasion = new(@"evasion by (?<share>\d+)%", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

	/// <summary>
	/// Returns the number captured by the pattern's share group as it stands, not divided by 100; 0 when the text does
	/// not match.
	/// </summary>
	private static float PotencyOf(Regex regex, string text)
		=> regex.Match(text) is { Success: true } match ? float.Parse(match.Groups["share"].Value, CultureInfo.InvariantCulture) : 0f;

	private static float ShareOf(Regex regex, string text) => regex.Match(text) is { Success: true } match ? Share(match.Groups["share"].Value) : 0f;

	private static readonly Regex GearBlockStrength = new(@"Block Strength \+(?<share>\d+)%", RegexOptions.CultureInvariant);
	private static readonly Regex GearAbsorb = new(@"(?<chance>\d+)% chance to absorb (?<element>[a-z]+) damage as HP",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearGrant = new(
		@"(?:(?<chance>\d+)% chance (?:to grant|of granting) |Grants )(?:one stack of )?(?<status>[A-Z][A-Za-z' ]*?) (?:upon|for each) (?<event>[a-z][a-z ]*)",
		RegexOptions.CultureInvariant);
	// The share of an effect: what it absorbs, restores or takes off the damage taken - not the damage it adds (High Wire).
	private static readonly Regex EffectShare = new(@"(?:damage taken by|totaling|Restores) (?<share>\d+)%", RegexOptions.CultureInvariant);

	// "Rehabilitation Effect: Restores 3% of maximum HP at regular intervals" - the game's tick of an effect over time.
	// Unproven for this status (concept 21); its healing counts one tick per this many seconds of its duration.
	private const float RegenTickSeconds = 3f;

	/// <summary>
	/// Sums all Block Strength bonuses in an English gear text as a share (0.1 for 10%); 0 when there is none.
	/// </summary>
	private static float ReadBlockStrength(string text)
	{
		var strength = 0f;
		foreach (Match match in GearBlockStrength.Matches(text))
		{
			strength += Share(match.Groups["share"].Value);
		}

		return strength;
	}

	/// <summary>
	/// Reads from an English gear text the chance (0..1) to absorb an element's damage as HP and that element; zero for
	/// both when the text has none or names an unknown element.
	/// </summary>
	private static (float Chance, byte Aspect) ReadAbsorb(string text)
	{
		return GearAbsorb.Match(text) is { Success: true } absorb
			&& Enum.TryParse<Aspect>(absorb.Groups["element"].Value, true, out var aspect)
			? (Share(absorb.Groups["chance"].Value), (byte)aspect)
			: (0f, (byte)0);
	}

	/// <summary>
	/// Reads the statuses a piece of beast gear grants on an event from its English text: trigger, chance, effect kind
	/// and share, duration in seconds and stacks. Skips events it does not know; an effect it does not know becomes
	/// Other.
	/// </summary>
	private static List<CrucibleProc> ReadProcs(string text)
	{
		var procs = new List<CrucibleProc>();
		foreach (Match grant in GearGrant.Matches(text))
		{
			var status = grant.Groups["status"].Value;
			var happening = grant.Groups["event"].Value;
			ProcTrigger? trigger = happening.Contains("blocking", StringComparison.Ordinal) ? ProcTrigger.Block
				: happening.Contains("suffering damage", StringComparison.Ordinal) ? ProcTrigger.Damage
				: happening.Contains("critical hit", StringComparison.Ordinal) ? ProcTrigger.Crit
				: happening.Contains("defeating", StringComparison.Ordinal) ? ProcTrigger.Kill
				: happening.Contains("combo", StringComparison.Ordinal) ? ProcTrigger.Combo
				: happening.Contains("fleeing", StringComparison.Ordinal) ? ProcTrigger.Flee
				: happening.Contains("evad", StringComparison.Ordinal) ? ProcTrigger.Evade
				: null;
			if (trigger is not { } on)
			{
				continue;
			}

			var described = Regex.Match(text, Regex.Escape(status)
				+ @" Effect: (?<effect>[^\n]+)(?:\nDuration: (?<duration>\d+)s)?(?:\nMaximum Stacks: (?<stacks>\d+))?",
				RegexOptions.CultureInvariant);
			var effect = described.Success ? described.Groups["effect"].Value : string.Empty;
			var kind = effect.Contains("Nullifies most physical attacks", StringComparison.Ordinal) ? ProcEffect.NullPhysical
				: effect.Contains("Nullifies most attacks", StringComparison.Ordinal) ? ProcEffect.NullAll
				: effect.Contains("Reflects most magic attacks", StringComparison.Ordinal) ? ProcEffect.NullMagic
				: effect.Contains("Absorbs damage totaling", StringComparison.Ordinal) ? ProcEffect.Shield
				: effect.Contains("magic damage taken", StringComparison.OrdinalIgnoreCase) ? ProcEffect.MagicCut
				: effect.Contains("damage taken", StringComparison.OrdinalIgnoreCase) ? ProcEffect.TakenCut
				: effect.Contains("of maximum HP at regular intervals", StringComparison.Ordinal) ? ProcEffect.Regen
				: ProcEffect.Other;
			var share = kind is ProcEffect.Shield or ProcEffect.MagicCut or ProcEffect.TakenCut or ProcEffect.Regen
				&& EffectShare.Match(effect) is { Success: true } percent ? Share(percent.Groups["share"].Value) : 0f;
			var duration = described.Groups["duration"].Success
				? float.Parse(described.Groups["duration"].Value, CultureInfo.InvariantCulture) : 0f;
			var stacks = described.Groups["stacks"].Success
				? int.Parse(described.Groups["stacks"].Value, CultureInfo.InvariantCulture) : 1;
			// A1222: a status granted on fleeing comes with the escape the same piece offers, at its chance an enemy space.
			var chance = grant.Groups["chance"].Success ? Share(grant.Groups["chance"].Value)
				: on == ProcTrigger.Flee ? (GearEscape.Match(text) is { Success: true } escape ? Share(escape.Groups["chance"].Value) : 0f)
				: 1f;
			procs.Add(new CrucibleProc(on, chance, kind, share, duration, stacks, status, ShareOf(EffectDealt, effect), ShareOf(EffectHaste, effect),
				ShareOf(EffectEvasion, effect)));
		}

		return procs;
	}

	/// <summary>Turns a whole percent number into a share (0.25 for 25); 0 when the text is no whole number.</summary>
	private static float Share(string digits)
	{
		_ = float.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out var percent);
		return percent / 100f;
	}

	/// <summary>
	/// A1016: the factor block strength <paramref name="strength"/> puts on the damage taken - a block (share b of the hits)
	/// takes k × (1 + strength) of a hit instead of k, with b and k measured (CrucibleBoard).
	/// </summary>
	private static float BlockFactor(float strength)
	{
		var bk = CrucibleBoard.BlockShare * CrucibleBoard.BlockCut;
		return Math.Max(0f, 1f - (bk * (1f + strength))) / Math.Max(1f - bk, float.Epsilon);
	}

	// A1016: the cover of a set over the heaviest fight, by the hits it held and the set - kept while neither changes, as the
	// fold runs in the fight's tests too.
	private static readonly Dictionary<(object Hits, int Count, int Set), float> _eventCover = [];

	/// <summary>
	/// A1016: the share of the damage of the heaviest fight a set of gear prevents or heals back by what it does on an event -
	/// an element absorbed, and the statuses granted on a block or on a hit: Blink, Stoneskin, Reflect, Magic Vulnerability
	/// Down, Rehabilitation -, as an expectation over that fight's hits in their order. 0 without such a piece or such a fight.
	/// A1221: with <paramref name="nullifiedInLoad"/>, without what it nullifies (Blink, Excellence) - for taking a measured
	/// load back to no gear, as the load holds the nullified hits already ("Aufgehobene Treffer").
	/// </summary>
	private static float EventCover(List<CrucibleGear> gear, bool nullifiedInLoad = false)
	{
		var hits = CrucibleBoard.HeaviestHits;
		var set = 0;
		var any = false;
		foreach (var piece in gear)
		{
			any |= piece.AbsorbChance > 0f || piece.Procs is { Count: > 0 };
			set = unchecked((set * 31) + piece.Name.GetHashCode(StringComparison.Ordinal));
		}

		if (!any || hits.Count == 0 || Player is not { MaxHp: > 0u } player)
		{
			return 0f;
		}

		set = HashCode.Combine(set, nullifiedInLoad, CrucibleBoard.ReflectRate);

		// A1022: the rates stage 2 weighs with change with each fight timed.
		var key = ((object)hits, hits.Count + (CrucibleBoard.FightsTimed << 16), set);
		if (_eventCover.TryGetValue(key, out var known))
		{
			return known;
		}

		if (_eventCover.Count > hits.Count * 64)
		{
			_eventCover.Clear();
		}

		var maxHp = (double)player.MaxHp;
		var active = new List<(CrucibleProc Proc, double At, double Weight)>();
		double total = 0d, saved = 0d;

		// A1022 (stage 2): the statuses granted on a critical hit, a kill or a combo stand by the measured rates - High Wire's
		// stacks (damage taken), the share of the time within Excellence (most attacks nullified), Rehabilitation's healing.
		var crits = CrucibleBoard.CritsPerSecond;
		var combos = CrucibleBoard.UsesPerSecond(BST_Reborn.ComboActions);
		var length = hits[^1].At;
		double takenCut = 0d, nullAll = 0d;
		foreach (var piece in gear)
		{
			if (piece.Procs is not { } granted)
			{
				continue;
			}

			foreach (var proc in granted)
			{
				var perSecond = proc.Trigger switch
				{
					ProcTrigger.Crit => crits * proc.Chance,
					ProcTrigger.Combo => combos * proc.Chance,
					_ => 0f,
				};
				switch (proc.Effect)
				{
					case ProcEffect.TakenCut:
						takenCut += proc.Share * ProcStacks(proc);
						break;
					case ProcEffect.NullAll when !nullifiedInLoad:
						nullAll = 1d - ((1d - nullAll) * (1d - ProcStacks(proc)));
						break;
					case ProcEffect.Regen when proc.Trigger is ProcTrigger.Crit or ProcTrigger.Combo:
						saved += perSecond * length * proc.Share * maxHp * Math.Floor(proc.Duration / RegenTickSeconds);
						break;
				}
			}
		}

		takenCut = Math.Min(1d, takenCut);
		foreach (var hit in hits)
		{
			total += hit.Amount;
			double left = hit.Amount;
			Expire(hit.At);

			foreach (var piece in gear)
			{
				if (piece.AbsorbChance > 0f && piece.AbsorbAspect == hit.Aspect && hit.Aspect != 0)
				{
					// Absorbed: the damage does not land, and comes back as HP.
					var absorbed = left * piece.AbsorbChance;
					saved += 2d * absorbed;
					left -= absorbed;
				}
			}

			if (hit.Kind == CrucibleBoard.HitKind.Magic)
			{
				// A1223: Reflect turns a magic hit away at its measured rate only; in a load that holds the turned hits
				// already, not at all.
				var reflectRate = nullifiedInLoad ? 0d : CrucibleBoard.ReflectRate;
				var notReflected = 1d;
				var stacks = 0d;
				var cut = 0f;
				var max = 0;
				foreach (var (proc, _, weight) in active)
				{
					if (proc.Effect == ProcEffect.NullMagic)
					{
						notReflected *= 1d - (weight * reflectRate);
					}
					else if (proc.Effect == ProcEffect.MagicCut)
					{
						stacks += weight;
						cut = proc.Share;
						max = Math.Max(max, proc.MaxStacks);
					}
				}

				var reflected = left * (1d - notReflected);
				var lowered = (left - reflected) * cut * Math.Min(stacks, max);
				saved += reflected + lowered;
				left -= reflected + lowered;
			}

			if (hit.Kind == CrucibleBoard.HitKind.Physical && !nullifiedInLoad)
			{
				var blinks = 0d;
				foreach (var (proc, _, weight) in active)
				{
					blinks += proc.Effect == ProcEffect.NullPhysical ? weight : 0d;
				}

				var nullified = Math.Min(1d, blinks);
				saved += left * nullified;
				left -= left * nullified;
				Consume(ProcEffect.NullPhysical, nullified);
			}

			// A1022: within Excellence, then under High Wire.
			var excelled = left * nullAll;
			var wired = (left - excelled) * takenCut;
			saved += excelled + wired;
			left -= excelled + wired;

			// Stoneskin: what stands of it takes the rest of the hit.
			for (var i = 0; i < active.Count && left > 0d; i++)
			{
				if (active[i].Proc.Effect == ProcEffect.Shield)
				{
					var taken = Math.Min(left, active[i].Weight);
					saved += taken;
					left -= taken;
					active[i] = active[i] with { Weight = active[i].Weight - taken };
				}
			}

			// What this hit sets off: on a block, or on damage that landed (the share not prevented).
			var landed = hit.Amount > 0f ? left / hit.Amount : 0d;
			foreach (var piece in gear)
			{
				if (piece.Procs is not { } procs)
				{
					continue;
				}

				foreach (var proc in procs)
				{
					var chance = proc.Trigger == ProcTrigger.Block ? (hit.Blocked ? proc.Chance : 0d)
						: proc.Trigger == ProcTrigger.Damage ? proc.Chance * landed
						: 0d;
					if (chance <= 0d)
					{
						continue;
					}

					switch (proc.Effect)
					{
						case ProcEffect.Shield:
							// A second Stoneskin takes the first one's place.
							Renew(proc.Effect, hit.At, chance, 1d - chance);
							active.Add((proc, hit.At, chance * proc.Share * maxHp));
							break;
						case ProcEffect.Regen:
							saved += chance * proc.Share * maxHp * Math.Floor(proc.Duration / RegenTickSeconds);
							break;
						case ProcEffect.NullPhysical or ProcEffect.NullMagic or ProcEffect.MagicCut:
							Renew(proc.Effect, hit.At, chance, 1d);
							active.Add((proc, hit.At, chance));
							break;
					}
				}
			}
		}

		var cover = total > 0d ? (float)Math.Min(1d, saved / total) : 0f;
		_eventCover[key] = cover;
		return cover;

		void Expire(double now)
		{
			_ = active.RemoveAll(entry => entry.Proc.Duration > 0f && now - entry.At > entry.Proc.Duration);
		}

		// A1247: a new stack renews the duration of those standing, as far as its chance goes; what of them stays is `kept`.
		void Renew(ProcEffect effect, double now, double chance, double kept)
		{
			for (var i = 0; i < active.Count; i++)
			{
				if (active[i].Proc.Effect == effect)
				{
					active[i] = active[i] with { At = active[i].At + (chance * (now - active[i].At)), Weight = active[i].Weight * kept };
				}
			}
		}

		void Consume(ProcEffect effect, double amount)
		{
			for (var i = 0; i < active.Count && amount > 0d; i++)
			{
				if (active[i].Proc.Effect == effect)
				{
					var used = Math.Min(amount, active[i].Weight);
					amount -= used;
					active[i] = active[i] with { Weight = active[i].Weight - used };
				}
			}
		}
	}

	/// <summary>
	/// A1022, A1023: the stacks of a status granted on a critical hit, a kill, a combo or an evasion that stand on the mean,
	/// by the measured rates - for a status that stands a while after one trigger (Excellence), the share of the time it
	/// stands; 0 for the triggers of the hits (block, damage), which the hit sequence weighs. A1222: for a status granted on
	/// fleeing, the share of the fights it stands in (<see cref="FleeShare"/>).
	/// </summary>
	private static double ProcStacks(CrucibleProc proc)
	{
		var perSecond = proc.Trigger switch
		{
			ProcTrigger.Crit => CrucibleBoard.CritsPerSecond,
			ProcTrigger.Combo => CrucibleBoard.UsesPerSecond(BST_Reborn.ComboActions),
			ProcTrigger.Evade => CrucibleBoard.EvadesPerSecond,
			_ => 0f,
		} * proc.Chance;
		return proc.Trigger switch
		{
			ProcTrigger.Kill => Math.Min(CrucibleBoard.EnemiesPerFight(CrucibleBoard.CurrentBoard) * proc.Chance, proc.MaxStacks),
			ProcTrigger.Flee => FleeShare(proc),
			ProcTrigger.Crit or ProcTrigger.Combo or ProcTrigger.Evade => MeanStacks(perSecond, proc.Duration,
				Math.Max(1, proc.MaxStacks), CrucibleBoard.MeanFightSeconds),
			_ => 0d,
		};
	}

	// The points of a fight MeanStacks averages over: finer changes nothing a weighing shows.
	private const int StackSamples = 16;

	/// <summary>
	/// A1247: the mean number of stacks over a fight of <paramref name="length"/> seconds, granted at a rate per second, none
	/// standing at its start. Every stack renews the duration of all of them, as the logs show, so k stand at a time when k
	/// were granted by then and each came before the one before it ran out - the smaller of the two chances, within 0.11
	/// stacks of a simulation. The rate times the duration counted neither the start of the fight nor the renewal.
	/// </summary>
	internal static double MeanStacks(double perSecond, double duration, int maxStacks, double length)
	{
		if (perSecond <= 0d || duration <= 0d || length <= 0d)
		{
			return 0d;
		}

		var renewed = 1d - Math.Exp(-perSecond * duration);
		var sum = 0d;
		for (var sample = 0; sample < StackSamples; sample++)
		{
			var expected = perSecond * length * (sample + 0.5d) / StackSamples;
			var exactly = Math.Exp(-expected);
			var fewer = exactly;
			var chain = 1d;
			for (var stack = 1; stack <= maxStacks; stack++)
			{
				chain *= renewed;
				sum += Math.Min(Math.Max(0d, 1d - fewer), chain);
				exactly *= expected / stack;
				fewer += exactly;
			}
		}

		return sum / StackSamples;
	}

	/// <summary>
	/// A1023 (stage 3): the factor a set of gear puts on the player's damage beyond its stats - damage after each auto-attack
	/// (one piece counts, as the text says) and on each physical hit suffered, by the measured damage per potency over the
	/// player's damage per second; the damage and haste of statuses granted on an event, by their stacks. 1 before measured.
	/// </summary>
	private static float PaceExtra(List<CrucibleGear> gear)
	{
		float accumulation = 0f, recover = 0f, rapid = 0f, power = 0f;
		foreach (var piece in gear)
		{
			accumulation += piece.TPAccumulation;
			recover += piece.TPRecover;
			rapid += piece.RapidRecast;
			power += piece.CritPower;
		}

		var perPotency = OwnHitWatch.DamagePerPotency;
		var dps = CrucibleBoard.PlayerDamagePerSecond;
		var added = 0d;
		if (!float.IsNaN(perPotency) && perPotency > 0f && dps > 0f)
		{
			var auto = 0f;
			var counter = 0f;
			foreach (var piece in gear)
			{
				auto = Math.Max(auto, piece.AutoAddPotency);
				counter += piece.CounterPotency;
			}

			var hits = CrucibleBoard.HeaviestHits;
			var physical = 0;
			foreach (var hit in hits)
			{
				physical += hit.Kind == CrucibleBoard.HitKind.Physical ? 1 : 0;
			}

			var physicalPerSecond = hits.Count > 0 && hits[^1].At > 0d ? physical / hits[^1].At : 0d;
			added = ((auto * CrucibleBoard.AutoAttacksPerSecond) + (counter * physicalPerSecond)) * perPotency / dps;

			// A1026 (stage 4): the TP the set gains beyond no TP gear, at an Avalanche Axe's potency per TP; the abilities its
			// rapid recast brings back sooner, by how far each waits on its recast, at its measured potency.
			added += ((TPExtraPerSecond(accumulation, recover) * PotencyPerTP()) + RecastExtraPerSecond(rapid)) * perPotency / dps;
		}

		var dealt = 1d;
		var haste = 0d;
		foreach (var piece in gear)
		{
			if (piece.Procs is not { } procs)
			{
				continue;
			}

			foreach (var proc in procs)
			{
				var stacks = ProcStacks(proc);
				dealt *= 1d + (proc.Dealt * stacks);
				haste += proc.Haste * stacks;
			}
		}

		// A1026: critical hit power by its measured gain per point, on the critical hits the player lands.
		if (power > 0f && CrucibleBoard.CritPowerPerPoint is var perPoint && !float.IsNaN(perPoint))
		{
			var rate = CrucibleBoard.PlayerCritRate;
			var gain = CrucibleBoard.PaceBasis.CritGain;
			dealt *= (1d + (rate * (gain + (power * perPoint)))) / Math.Max(1d + (rate * gain), double.Epsilon);
		}

		return (float)((1d + added) * dealt / Math.Max(1d - haste, double.Epsilon));
	}

	/// <summary>
	/// A1222 (concept 21, "Guerrilla Tactics nach einer Flucht"): the share of the fights a status granted on fleeing stands
	/// in, one stack. 1 while it stands on you - the status sheet makes it permanent. Otherwise the mean over the fights of a
	/// stretch between two camps (n, measured; 0 before the first) that an escape came before them, at a chance q a fight -
	/// the piece's chance on an enemy space times the share of the fights on enemy spaces, as elite and boss spaces offer
	/// none: 1 - (1 - (1 - q)^n) / (n q). A lower bound: the status outlasts the stretch, and further stacks are not
	/// counted, as their effect is unproven; it assumes you flee when the escape is offered.
	/// </summary>
	private static double FleeShare(CrucibleProc proc)
	{
		if (Player is { } player && PlayerHasStatusNamed(player, proc.Status))
		{
			return 1d;
		}

		var fights = (double)CrucibleBoard.FightsPerStretch;
		var chance = (double)proc.Chance * CrucibleBoard.EnemySpaceShare;
		return fights <= 0d || chance <= 0d ? 0d : 1d - ((1d - Math.Pow(1d - chance, fights)) / (fights * chance));
	}

	/// <summary>A1222: the factor on physical damage taken from the evasion the statuses of <paramref name="gear"/> add, by their share.</summary>
	private static float ProcEvasion(List<CrucibleGear> gear)
	{
		var factor = 1d;
		foreach (var piece in gear)
		{
			if (piece.Procs is not { } procs)
			{
				continue;
			}

			foreach (var proc in procs)
			{
				if (proc.Evasion > 0f)
				{
					factor *= 1d - (proc.Evasion * Math.Min(1d, ProcStacks(proc)));
				}
			}
		}

		return (float)factor;
	}

	/// <summary>A1222: whether a status the gear grants on fleeing stands on you - it changes what the pieces granting it weigh.</summary>
	private static bool FleeStatusStands()
	{
		if (Player is not { } player)
		{
			return false;
		}

		foreach (var piece in CrucibleGearTable.Values)
		{
			if (piece.Procs is not { } procs)
			{
				continue;
			}

			foreach (var proc in procs)
			{
				if (proc.Trigger == ProcTrigger.Flee && PlayerHasStatusNamed(player, proc.Status))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>A1026: the TP a second a set with <paramref name="accumulation"/> and <paramref name="recover"/> gains beyond none.</summary>
	private static double TPExtraPerSecond(float accumulation, float recover)
	{
		return accumulation <= 0f && recover <= 0f ? 0d : TPPerSecondOf(accumulation, recover) - TPPerSecondOf(0f, 0f);

		static double TPPerSecondOf(float accumulation, float recover)
			=> CrucibleBoard.TPGainPerSecond(accumulation) + (CrucibleBoard.UsesPerSecond(BST_Reborn.ComboActions) * recover
				* CrucibleBoard.TPRecoveryRate * CrucibleBoard.RecoveryAmount(accumulation));
	}

	/// <summary>A1026: what a TP buys - an Avalanche Axe's potency over its TP cost (concept 01, "Die Rotation als Ganzes"); 0 unread.</summary>
	private static float PotencyPerTP()
	{
		var need = AxeTPNeed;
		return need > 0 ? BST_Reborn.PotencyOf(ActionID.AvalancheAxePvE) / need : 0f;
	}

	private static readonly List<(uint Action, float PerSecond, float Recast)> _abilityScratch = [];

	/// <summary>
	/// A1026: the potency a second <paramref name="rapid"/> rapid recast brings beyond none - for each ability with a recast
	/// that dealt damage, the part of its uses that waits on its recast (uses a second x its recast with the rapid recast
	/// worn, at most 1) comes 1 / (1 - rapid) as often, at its measured potency. One RSR sets on need waits on no recast.
	/// </summary>
	private static double RecastExtraPerSecond(float rapid)
	{
		if (rapid <= 0f)
		{
			return 0d;
		}

		CrucibleBoard.AbilityUses(_abilityScratch);
		var worn = CrucibleBoard.WornRapidRecast;
		var extra = 0d;
		foreach (var (action, perSecond, recast) in _abilityScratch)
		{
			var potency = OwnHitWatch.MeasuredPotency([action]);
			if (float.IsNaN(potency) || potency <= 0f)
			{
				continue;
			}

			var bound = perSecond * Math.Min(1d, perSecond * recast * (1d - worn));
			var bare = bound * (1d - worn);
			extra += bare * ((1d / Math.Max(1d - rapid, double.Epsilon)) - 1d) * potency;
		}

		return extra;
	}

	/// <summary>
	/// A1026: what a set's movement speed makes of the part of your load that came from named actions, not enemy
	/// auto-attacks - 1 / (1 + speed): with +50 % the logs show 0.59 and 0.61 of it per minute on boards 1 and 3.
	/// </summary>
	private static float MovementFactor(float movement)
	{
		if (movement == 0f)
		{
			return 1f;
		}

		var auto = CrucibleBoard.PaceBasis.Auto;
		return auto + ((1f - auto) / Math.Max(1f + movement, float.Epsilon));
	}

	/// <summary>
	/// A1016: what the event effects of <paramref name="piece"/> rest on - the measured rates and shares -, and those of its
	/// triggers the scale does not weigh yet (crit, kill, combo, flight, evasion: stage 2), for the shop's line.
	/// </summary>
	private static Phrase EffectBasis(CrucibleGear piece)
	{
		var parts = new List<Phrase>();
		if (piece.BlockStrength > 0f)
		{
			parts.Add(Loc.Say($"block strength {piece.BlockStrength:+0%}: {CrucibleBoard.BlockShare:P0} of the hits on you blocked, a block cuts "
				+ $"{CrucibleBoard.BlockCut:P0} x (1 + block strength)"));
		}

		if (piece.AbsorbChance > 0f)
		{
			var aspect = ((Aspect)piece.AbsorbAspect).ToString();
			var row = CrucibleBoard.ElementNamed(aspect);
			var element = row == 0 ? Phrase.Raw(aspect) : ElementWords(row);
			parts.Add(Loc.Say($"absorbs {element} at {piece.AbsorbChance:P0}: {CrucibleBoard.AspectShare(piece.AbsorbAspect):P0} "
				+ $"of your damage taken was of it"));
		}

		if (piece.Procs is { } procs)
		{
			foreach (var proc in procs)
			{
				var status = StatusWords(proc.Status);
				parts.Add(proc.Trigger switch
				{
					ProcTrigger.Block => Loc.Say($"{status} at {proc.Chance:P0} of your blocks"),
					ProcTrigger.Damage => Loc.Say($"{status} at {proc.Chance:P0} of the hits you take"),
					// A1022: the rates measured over the fights timed since RSR loaded.
					ProcTrigger.Crit => Loc.Say($"{status} at {proc.Chance:P0} of your critical hits, {CrucibleBoard.CritsPerSecond:0.00} a second over "
						+ $"{CrucibleBoard.FightsTimed} fight(s)"),
					ProcTrigger.Combo => Loc.Say($"{status} after each combo, {CrucibleBoard.UsesPerSecond(BST_Reborn.ComboActions):0.000} a second over "
						+ $"{CrucibleBoard.FightsTimed} fight(s)"),
					ProcTrigger.Kill => Loc.Say($"{status} on each kill, {CrucibleBoard.EnemiesPerFight(CrucibleBoard.CurrentBoard):0.0} enemies a fight "
						+ $"on this board"),
					// A1222: the share of the fights the status stands in, from the escape chance and the fights a stretch.
					ProcTrigger.Flee => Loc.Say($"{status} after fleeing: stands in {FleeShare(proc):P0} of the fights - escape offered at "
						+ $"{proc.Chance:P0} of the enemy spaces, {CrucibleBoard.EnemySpaceShare:P0} of your fights on them, "
						+ $"{CrucibleBoard.FightsPerStretch:0.0} fights a stretch; one stack, as you flee when offered"),
					_ => Loc.Say($"{status} on evade: pace, not weighed on this scale yet"),
				});
			}
		}

		// A1026 (stage 4): what TP, recast, critical hit power and movement rest on.
		if (piece.TPAccumulation > 0f || piece.TPRecover > 0f)
		{
			parts.Add(Loc.Say($"TP {piece.TPAccumulation:+0%;-0%;+0%} accumulation, {piece.TPRecover:P0} recovery: ~{TPExtraPerSecond(piece.TPAccumulation, piece.TPRecover):0.0} TP "
				+ $"a second more at {PotencyPerTP():0.0} potency a TP ({CrucibleBoard.FightsTimed} fight(s) measured; recoveries {CrucibleBoard.TPRecoveryMeasured})"));
		}

		if (piece.RapidRecast > 0f)
		{
			parts.Add(Loc.Say($"rapid recast {piece.RapidRecast:+0%}: ~{RecastExtraPerSecond(piece.RapidRecast):0.0} potency a second from the abilities that wait "
				+ $"on their recast"));
		}

		if (piece.CritPower > 0f)
		{
			var perPoint = CrucibleBoard.CritPowerPerPoint;
			parts.Add(float.IsNaN(perPoint)
				? Loc.Say($"critical hit power +{piece.CritPower:0}: not weighed - {CrucibleBoard.CritsWithPower} of 10 critical hits with it measured")
				: Loc.Say($"critical hit power +{piece.CritPower:0}: {perPoint:P2} more critical damage a point, {CrucibleBoard.PlayerCritRate:P0} of your hits critical"));
		}

		if (piece.Movement != 0f)
		{
			parts.Add(Loc.Say($"movement {piece.Movement:+0%;-0%}: {1f - CrucibleBoard.PaceBasis.Auto:P0} of your damage taken came from named actions, "
				+ $"they count 1/(1 + speed) - your load x{MovementFactor(piece.Movement):0.00}"));
		}

		return Phrase.Join("; ", parts);
	}
}
