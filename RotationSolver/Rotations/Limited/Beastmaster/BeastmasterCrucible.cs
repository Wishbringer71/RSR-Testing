namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K2 of the Crucible (concept 21, "Crucible of the Unbroken", stage 1, A548): a familiar that hits only the weakness of
/// enemies still to come waits for them, and comes first once they appear. The fights, weaknesses and the fight in progress
/// come from <see cref="CrucibleBoard"/>.
/// </summary>
public partial class BeastmasterRotation
{
	// K11 (concept 21, "Zähnefletschen und Campsite nach Bedarf", A590): the familiars that heal or protect in the
	// final fight's plan, as the last horn screen before another fight saw it, and the largest HP a use cost in the
	// final fight, without a measure there on this board (A710) - written where the horns are planned.
	internal static readonly HashSet<BeastmasterPet> FinalHealers = [];
	internal static uint FinalLossPerUse;

	// K14 (concept 21, A631): every familiar of that plan, healers and protectors first, and the final fight it was made for.
	internal static readonly List<BeastmasterPet> FinalTeam = [];
	internal static uint FinalBattle;

	/// <summary>
	/// K11 (A585, A590, A710): whether <paramref name="pet"/>, one the final fight needs to heal or protect, would keep less
	/// than a use in the final fight costs after a use that costs <paramref name="lossHere"/> - the fight at hand; without
	/// one (the campsite) a use as large as the final fight's. No before the first measured loss.
	/// </summary>
	internal static bool ShortForFinal(BeastmasterPet pet, uint hp, uint lossHere = 0u)
	{
		var here = lossHere != 0u ? lossHere : FinalLossPerUse;
		return FinalLossPerUse > 0u && FinalHealers.Contains(pet) && (hp < here || hp - here < FinalLossPerUse);
	}

	// The weaknesses each familiar's Trick and Release hit, by familiar; what K2 has traced in this fight.
	private static readonly Dictionary<BeastmasterPet, HashSet<uint>> _familiarElements = [];
	private static int _familiarElementsAt;
	private static readonly HashSet<BeastmasterPet> _crucibleHeldTraced = [];
	private static uint _crucibleHeldFight;

	/// <summary>
	/// The weaknesses (XBMElement rows) the Trick, the Tempered Release and the auto-attack of <paramref name="profile"/> hit
	/// (A586: the auto-attack carries a large part of a familiar's damage).
	/// </summary>
	internal static HashSet<uint> ElementsOf(FamiliarProfile profile)
	{
		// A718: read anew once a hit taught an action's elements - kept for good, K2 and the team choice read the sheet's
		// answer after a hit had corrected it.
		if (_familiarElementsAt != CrucibleBoard.ElementsLearned)
		{
			_familiarElementsAt = CrucibleBoard.ElementsLearned;
			_familiarElements.Clear();
		}

		if (_familiarElements.TryGetValue(profile.Pet, out var known))
		{
			return known;
		}

		var hits = new HashSet<uint>(CrucibleBoard.ElementsOf(profile.TrickId));
		hits.UnionWith(CrucibleBoard.ElementsOf(profile.ReleaseId));
		if (profile.AutoId != 0)
		{
			hits.UnionWith(CrucibleBoard.ElementsOf(profile.AutoId));
		}

		_familiarElements[profile.Pet] = hits;
		return hits;
	}

	/// <summary>
	/// K1 over every source (concept 21, A586): the share of <paramref name="profile"/>'s damage whose source strikes
	/// <paramref name="weakness"/> - its auto-attack, Trick and, on a horn that spends One with Nature on it
	/// (<paramref name="release"/>), Tempered Release, each with its share of familiar damage (CrucibleBoard), over the
	/// shares of the sources it has there, Parting Blow among them (it strikes no weakness). 0 for no weakness. With
	/// <paramref name="measured"/>: only the sources K16 measures per potency, Trick and Release (concept 21, "K16 –
	/// Hornwahl lernt aus dem Kampf").
	/// </summary>
	internal static float WeakShare(FamiliarProfile profile, uint weakness, bool release, bool measured = false)
	{
		if (weakness == 0)
		{
			return 0f;
		}

		var shares = CrucibleBoard.FamiliarDamageShares;
		var all = (measured ? 0f : shares.Auto + shares.Parting) + shares.Trick + (release ? shares.Release : 0f);
		var weak = (!measured && profile.AutoId != 0 && CrucibleBoard.ElementsOf(profile.AutoId).Contains(weakness) ? shares.Auto : 0f)
			+ (CrucibleBoard.ElementsOf(profile.TrickId).Contains(weakness) ? shares.Trick : 0f)
			+ (release && CrucibleBoard.ElementsOf(profile.ReleaseId).Contains(weakness) ? shares.Release : 0f);
		return all > 0f ? weak / all : 0f;
	}

	/// <summary>Follows the Crucible every frame (stage 1, A548).</summary>
	internal static void FollowCrucible()
	{
		CrucibleBoard.Follow();
		CrucibleBoard.NoteInterruptibleCasts();
		if (_crucibleHeldFight != CrucibleBoard.Fight)
		{
			_crucibleHeldFight = CrucibleBoard.Fight;
			_crucibleHeldTraced.Clear();
		}
	}

	/// <summary>
	/// K2 (A548): <paramref name="profile"/> hits the weakness of an enemy of this fight that was not there when it began and
	/// is not there yet, and the weakness of none that is here.
	/// </summary>
	internal static bool HitsOnlyEnemiesToCome(FamiliarProfile profile)
	{
		// A581: before combat tells the fight, the battle the horn screen named, with the enemies standing now.
		var told = CrucibleBoard.Fight != 0;
		var fight = told ? CrucibleBoard.Fight : CrucibleBoard.Upcoming;
		if (fight == 0)
		{
			return false;
		}

		var hits = ElementsOf(profile);
		var coming = false;
		foreach (var enemy in told ? CrucibleBoard.Enemies : CrucibleBoard.EnemiesOf(fight))
		{
			if (enemy.Weakness == 0 || !hits.Contains(enemy.Weakness))
			{
				continue;
			}

			if (told ? CrucibleBoard.IsHere(enemy.NameId) : CrucibleBoard.PresentNow(enemy.NameId))
			{
				return false;
			}

			coming |= told ? CrucibleBoard.IsToCome(enemy.NameId) : DataCenter.HostileListLive;
		}

		if (coming && _crucibleHeldTraced.Add(profile.Pet))
		{
			DefenseTrace.Line($"crucible: {profile.Pet} held for the enemies to come - it hits their weakness, none of those here");
		}

		return coming;
	}

	private static readonly System.Text.RegularExpressions.Regex ComboPotency = new(@"Combo Potency: (?<value>[\d,]+)",
		System.Text.RegularExpressions.RegexOptions.CultureInvariant);
	private static uint _waveTracedFight;

	/// <summary>
	/// A558: on a board, whether Quelling Wave deals more than the axe combo's mean step on <paramref name="target"/> - its
	/// stated potency times one plus the measured weakness bonus when its element is the target's weakness, against the mean
	/// of Smash Axe's potency and the combo potencies of Axeblade Bite and Shieldsplitter, each with the bonus where it hits
	/// the weakness. It preserves the combo, so it pushes the combo one GCD later; false before the bonus is measured.
	/// </summary>
	internal static bool WaveBeatsCombo(IBattleChara? target)
	{
		if (!IsInCrucible || target == null || CrucibleBoard.Fight == 0)
		{
			return false;
		}

		var weakness = CrucibleBoard.WeaknessOf(target.NameId);
		var bonus = CrucibleBoard.WeaknessBonus;
		if (weakness == 0 || bonus <= 0f || !CrucibleBoard.ElementsOf((uint)ActionID.QuellingWavePvE).Contains(weakness)
			|| !ActionTooltip.TryStatedPotency((uint)ActionID.QuellingWavePvE, out var wave)
			|| !ActionTooltip.TryStatedPotency((uint)ActionID.SmashAxePvE, out var first)
			|| !ActionTooltip.TryStated((uint)ActionID.AxebladeBitePvE, ComboPotency, out var second)
			|| !ActionTooltip.TryStated((uint)ActionID.ShieldsplitterPvE, ComboPotency, out var third))
		{
			return false;
		}

		var waveWorth = wave * (1f + bonus);
		float[] steps = [Worth(ActionID.SmashAxePvE, first), Worth(ActionID.AxebladeBitePvE, second),
			Worth(ActionID.ShieldsplitterPvE, third)];
		var comboWorth = 0f;
		foreach (var step in steps)
		{
			comboWorth += step;
		}

		comboWorth /= steps.Length;
		var beats = waveWorth > comboWorth;
		if (beats && _waveTracedFight != CrucibleBoard.Fight)
		{
			_waveTracedFight = CrucibleBoard.Fight;
			DefenseTrace.Line($"crucible: Quelling Wave before the axes on {target.Name} ({CrucibleBoard.ElementName(weakness)} "
				+ $"weakness, bonus {bonus:P0}): {waveWorth:F0} against the combo's mean step {comboWorth:F0}");
		}

		return beats;

		float Worth(ActionID axe, float potency)
			=> potency * (1f + (CrucibleBoard.ElementsOf((uint)axe).Contains(weakness) ? bonus : 0f));
	}

	/// <summary>
	/// K2 (A548): <paramref name="profile"/> hits the weakness of an enemy here now that was not there when the fight began.
	/// </summary>
	internal static bool HitsEnemyThatCame(FamiliarProfile profile)
	{
		if (CrucibleBoard.Fight == 0)
		{
			return false;
		}

		var hits = ElementsOf(profile);
		foreach (var enemy in CrucibleBoard.Enemies)
		{
			if (enemy.Weakness != 0 && hits.Contains(enemy.Weakness) && CrucibleBoard.IsHere(enemy.NameId)
				&& !CrucibleBoard.WasThereAtStart(enemy.NameId))
			{
				return true;
			}
		}

		return false;
	}
}
