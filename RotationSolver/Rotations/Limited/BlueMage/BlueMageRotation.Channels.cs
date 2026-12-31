namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	// Phantom Flurry and Apokalypsis hit once a second (FFLogs reports, 31.12.2026: ticks 0.5 to 4.5 s after the press of
	// Phantom Flurry, 9 to 11 per full Apokalypsis); no effect text and no sheet names the interval.
	private const float ChannelTickSeconds = 1f;

	/// <summary>Whether <paramref name="action"/> is a damage channel: ticks while the player stands, ended by any action.</summary>
	private protected static bool IsDamageChannel(IBaseAction action)
		=> action.ID is (uint)ActionID.PhantomFlurryPvE or (uint)ActionID.ApokalypsisPvE;

	/// <summary>
	/// What the ticks of <paramref name="channel"/> deal to one enemy within <paramref name="seconds"/>, at most over the
	/// channel's length; 0 where its text states no figure.
	/// </summary>
	private protected static float ChannelPotency(IBaseAction channel, float seconds = float.PositiveInfinity)
		=> ActionTooltip.TryStatedPotency(channel.ID, out var tick) && ActionTooltip.TryStatedDuration(channel.ID, out var lasts)
			? tick * MathF.Floor(Math.Min(lasts, seconds) / ChannelTickSeconds)
			: 0f;

	/// <summary>
	/// Whether no further filler and a weave slot after it fit before Waxing Nocturne ends: a channel begun now costs no GCD, since Waning bars every
	/// action, and keeps Waxing's raise to its last tick (concept 01, "Kanäle: Phantomhast und Apokalypsis", A1683).
	/// </summary>
	private protected bool WaxingIsClosing
		=> HasWaxingNocturne && StatusHelper.PlayerStatusTime(true, StatusID.WaxingNocturne) 
			<= WeaponRemain + (ValueFiller?.Info.CastTime ?? 0f) + ActionHelper.WeaveLimit;

	/// <summary>
	/// Whether Phantom Flurry goes early in Waxing Nocturne: its second use still falls into it, that use brings more than
	/// the fillers in the channel's time, and nothing stronger than the filler comes ready within it.
	/// </summary>
	private protected bool FlurryFitsInWaxing(bool apokalypsisCloses)
	{
		if (!ActionTooltip.TryStatedDuration(PhantomFlurryPvE.ID, out var lasts)
			|| StatusHelper.PlayerStatusTime(true, StatusID.WaxingNocturne) < lasts
			|| !ActionTooltip.TrySecondUsePotency(PhantomFlurryPvE.ID, out var second)
			|| !TryFiller(out var filler, out var time) || second <= filler * lasts / time)
		{
			return false;
		}

		CollectWindowSpells(filler);
		foreach (var spell in _windowSpells)
		{
			if (spell.Group != PhantomFlurryPvE.Cooldown.CoolDownGroup
				&& !(apokalypsisCloses && spell.Group == ApokalypsisPvE.Cooldown.CoolDownGroup)
				&& spell.Ready <= lasts && spell.PerGcd > filler)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Whether Apokalypsis brings more than what it holds back, over the enemies its <c>CanUse</c> chose and at most until they
	/// fall: Being Mortal, which shares its recast, and - unless Waxing Nocturne is closing - the best filler for the
	/// length of the channel and every other spell for the time it would stand ready, each as if it reached those enemies too.
	/// </summary>
	private protected bool ApokalypsisPays()
	{
		if (!ActionTooltip.TryStatedDuration(ApokalypsisPvE.ID, out var lasts) || !TryFiller(out var filler, out _))
		{
			return false;
		}

		var targets = Math.Max(1, ApokalypsisPvE.Target.AffectedTargets?.Length ?? 1);
		var left = DataCenter.IsPackTimeToKillKnown ? DataCenter.PackTimeToKillCorrected : float.PositiveInfinity;
		var lost = BeingMortalPotency();
		if (!HasWaxingNocturne)
		{
			lost += PlainFillerRate(targets) * Math.Min(lasts, left);
			CollectWindowSpells(filler);
			foreach (var spell in _windowSpells)
			{
				lost += spell.Group == ApokalypsisPvE.Cooldown.CoolDownGroup ? 0f : spell.Rate * Math.Max(0f, lasts - Math.Max(0f, spell.Ready)) * targets;
			}
		}

		return ChannelPotency(ApokalypsisPvE, left) * targets > lost;
	}

	/// <summary>
	/// Returns what Being Mortal deals over the enemies in its reach, at least one counted even when none is there,
	/// whether or not it is ready; 0 where it is not in the set, switched off or its text states no potency.
	/// </summary>
	private protected float BeingMortalPotency()
		=> BeingMortalPvE.Info.IsOnSlot && Presses(BeingMortalPvE)
			&& ActionTooltip.TryPotencyOn(BeingMortalPvE.ID, Math.Max(1, NumberOfHostilesInRangeOf(BeingMortalPvE.Info.EffectRange)), out var potency)
				? potency
				: 0f;

	// The best potency a second a plain filler of the set brings on that many enemies.
	private float PlainFillerRate(int targets)
	{
		var best = 0f;
		foreach (var action in AllBaseActions)
		{
			if (action != null && action.Info.IsOnSlot && Presses(action) && IsPlainFiller(action)
				&& ActionTooltip.TryPotencyOn(action.ID, action.Info.EffectRange > 0 ? targets : 1, out var potency))
			{
				best = Math.Max(best, potency / SpellTime(action));
			}
		}

		return best;
	}
}
