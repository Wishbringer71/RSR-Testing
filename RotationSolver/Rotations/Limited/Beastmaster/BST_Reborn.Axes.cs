namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, Beastmaster: the axes, the finishers and the interrupt, on the target where they reach the most enemies.</summary>
public sealed partial class BST_Reborn
{
	protected override bool InterruptAbility(IAction nextGCD, out IAction? act)
	{
		// W4 (concept 01, A486): Soul Crush deals 1,000 instead of 300 and grants 100 TP when it interrupts - on a caster
		// whose cast can be interrupted first; otherwise it goes as before.
		if (SoulCrushPvE.CanUse(out act))
		{
			return true;
		}

		return base.InterruptAbility(nextGCD, out act);
	}

	// K1 (concept 01, A487): with a heart standing, the axe that follows it clockwise - its status need is that heart;
	// with none, the axe before the Trick's affinity, so the familiar's Trick closes an intentional combo after it. Any
	// other case, or that axe not learned, falls through to the order below. Same TP, same recast: only which axe.
	/// <summary>
	/// Picks the axe that keeps the hearts turning clockwise. With a heart standing, the axe that needs it; without
	/// one, the axe whose heart comes just before the one the current familiar's Trick lays, so that Trick completes
	/// the combo. False when that axe cannot go or the familiar's Trick lays no known heart.
	/// </summary>
	private bool CompassAxe(out IAction? act)
	{
		act = null;
		if (HasVolantHeart || HasRampantHeart || HasDurantHeart || HasEldritchHeart)
		{
			return AvalancheAxePvE.CanUse(out act, usedUp: true) || MistralAxePvE.CanUse(out act, usedUp: true)
				|| SpinningAxePvE.CanUse(out act, usedUp: true) || GaleAxePvE.CanUse(out act, usedUp: true);
		}

		var axe = (FamiliarOf(CurrentPet)?.TrickHeart ?? 0) switch
		{
			StatusID.RampantHeart => GaleAxePvE,
			StatusID.DurantHeart => AvalancheAxePvE,
			StatusID.EldritchHeart => MistralAxePvE,
			StatusID.VolantHeart => SpinningAxePvE,
			_ => null,
		};
		return axe != null && axe.CanUse(out act, skipStatusNeed: true, usedUp: true);
	}

	// W3 (concept 01, A486): the finisher that does not move you first. Risen Fall is Brutal Rage without the rush - the
	// same potency, affinity, circle and reach. Between Calamity's line and Hawkish Talons' circle the one that reaches
	// more enemies, a tie to Calamity. Sunstrider before Moonstalker as before.
	private bool Finisher(bool skipStatusNeed, out IAction? act)
	{
		if (RisenFallPvE.CanUse(out act, usedUp: true, skipStatusNeed: skipStatusNeed)
			|| BrutalRagePvE.CanUse(out act, usedUp: true, skipStatusNeed: skipStatusNeed))
		{
			return true;
		}

		var line = CalamityPvE.CanUse(out var calamity, usedUp: true, skipStatusNeed: skipStatusNeed);
		var rush = HawkishTalonsPvE.CanUse(out var talons, usedUp: true, skipStatusNeed: skipStatusNeed);
		if (line && (!rush || Reached(CalamityPvE) >= Reached(HawkishTalonsPvE)))
		{
			act = calamity;
			return true;
		}

		act = talons;
		return rush;
	}

	private static int Reached(IBaseAction action)
	{
		return Math.Max(1, action.Target.AffectedTargets?.Length ?? 0);
	}
}
