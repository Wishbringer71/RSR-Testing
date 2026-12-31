using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.DarkKnight;

public sealed partial class DRK_Reborn : DarkKnightRotation
{
	/// <summary>
	/// Hold a damage mitigation because a barrier is waiting to be spent - group pulls only.
	/// </summary>
	/// <remarks>
	/// The Blackest Night absorbs 25% of maximum HP over 7s and grants Dark Arts only when that
	/// barrier is broken; a barrier that expires unbroken has cost 3000 MP and returned nothing but
	/// the absorption. What decides it is the size of the incoming stream, so every mitigation cast
	/// while the barrier stands works against it: Reprisal takes 10% off every enemy's damage and Dark
	/// Missionary off the party's magic damage, Arm's Length slows what strikes the player, Oblation
	/// and Dark Mind lower the player's own damage taken. So all of them are held while the barrier
	/// is up.
	///
	/// <para>
	/// <b>Group pulls only - in a boss fight the rule does not apply.</b> There the incoming damage arrives as scripted single hits rather than as a stream
	/// of auto-attacks: a tankbuster breaks the barrier on its own whatever Reprisal does, so
	/// holding the mitigation would give up real damage reduction for a reward that is not at risk.
	/// The pull is recognised by the same hostile count the barrier itself requires
	/// (<see cref="BlackestNightMinHostiles"/>) rather than a second number that could drift away
	/// from it. A boss with companions reaches it too, so a boss in the fight ends the hold, and so does a tankbuster on
	/// the player: there stacking is right.
	/// </para>
	///
	/// <para>
	/// <b>Only while a healer lives.</b> The hold trades mitigation for Dark Arts on the premise that the healing carries
	/// the stream; without a healer nothing does.
	/// </para>
	///
	/// <para>
	/// Healing is deliberately not part of this. A barrier absorbs damage before it reaches HP, so
	/// the bearer's health does not change how fast it is spent - the only coupling runs the other
	/// way, since a bearer who dies first gets no Dark Arts at all.
	/// </para>
	///
	/// <para>
	/// The whole party is asked, not just the player: the barrier can be placed on any member
	/// (<c>"self or target party member"</c>), and Reprisal thins the stream for whoever is being
	/// hit - as long as this pack is what strikes him: a barrier on a member nobody in reach attacks is not spent by the
	/// enemies these mitigations weaken. <c>isFromSelf: false</c> for the same reason - a second dark knight's barrier is just
	/// as real as this one's. The one-GCD lead releases the hold before the barrier lapses, so a
	/// mitigation that can no longer affect the outcome is not held back for nothing.
	/// </para>
	///
	/// <para>
	/// <paramref name="onPlayerOnly"/> narrows the hold to a barrier on the player, for a mitigation
	/// that only thins the stream on the player: Arm's Length slows only what strikes the player, so
	/// with the barrier on another member holding it gains nothing and leaves the player's own pack
	/// unslowed for up to seven seconds (concept 10, "Umfang der Sperre").
	/// </para>
	///
	/// <para>
	/// The hold is a Dark Arts question, rung two of concept 09, and yields on the universal layer
	/// when a member is in danger (<see cref="CustomRotation.HoldAreaDefense"/>).
	/// </para>
	/// </remarks>
	private bool HoldMitigationForBarrier(bool area, bool onPlayerOnly)
	{
		return area
			? HoldAreaDefense(BarrierWaitsToBeSpent(onPlayerOnly), "Dark Knight: a barrier waits to be spent")
			: HoldSingleDefense(BarrierWaitsToBeSpent(onPlayerOnly), "Dark Knight: a barrier waits to be spent");
	}

	/// <summary>
	/// Returns whether damage mitigation should wait so that a barrier of The Blackest Night breaks: a pack strikes its
	/// bearer, a healer lives, no boss or tankbuster is there and he is above HealthForDyingTanks. onPlayerOnly asks
	/// for the player's barrier alone.
	/// </summary>
	private bool BarrierWaitsToBeSpent(bool onPlayerOnly)
	{
		if (NumberOfHostilesInRange < BlackestNightMinHostiles)
		{
			return false;
		}

		var party = DataCenter.PartyMembers;
		if (party == null)
		{
			return false;
		}

		foreach (var member in party)
		{
			if (member == null || (onPlayerOnly && member.GameObjectId != Player?.GameObjectId))
			{
				continue;
			}

			if (member.HasStatus(false, StatusHelper.FullAbsorbRewardStatus)
				&& !member.WillStatusEndGCD(1, 0, false, StatusHelper.FullAbsorbRewardStatus)
				&& PackStrikes(member))
			{
				// The critical class counts barriers: under this one a bearer at 5 % reads as safe, and its break leaves him
				// there without any mitigation. So his health without them ends the hold at the same line.
				return DataCenter.AnyLivingHealer(false) && !DataCenter.BossInFight && !TankbusterOnMe
					&& member.GetHealthRatio() > Service.Config.HealthForDyingTanks;
			}
		}

		return false;
	}

	// Whether as many enemies in the player's reach as make a pull attack the member.
	private bool PackStrikes(IBattleChara member)
	{
		var striking = 0;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile != null && hostile.TargetObjectId == member.GameObjectId && hostile.DistanceToPlayer() <= DataCenter.JobRange)
			{
				striking++;
			}
		}

		return striking >= BlackestNightMinHostiles;
	}

	/// <summary>
	/// Whether Arm's Length is worth spending on the pull rather than kept for a knockback.
	/// </summary>
	/// <remarks>
	/// The action has two effects and the plugin read only one of them: it nullifies knockback, and
	/// it afflicts every physical attacker with Slow +20% for 15s. The slow raises auto-attack delay
	/// as well as cast and recast time, and trash enemies deal most of their damage by auto-attack,
	/// so on a standing pack it throttles the incoming stream by about the size of the debuff - the
	/// same order as Rampart, for nothing but a 120s cooldown.
	///
	/// The obvious objection - it is the job's only knockback protection - does not hold where this
	/// rule fires: knockback is a boss mechanic, and a wall-to-wall pull has none. The hostile-count
	/// condition is what keeps the two apart, so it uses the same threshold as the barrier rather
	/// than a second number that could drift away from it.
	/// </remarks>
	private bool ShouldUseArmsLengthOnPull()
		=> ArmsLengthSlowsPull(UseArmsLengthOnPull, BlackestNightMinHostiles)
			// The slow is the point of casting it here, and it is exactly what a barrier waiting to
			// be spent cannot afford. Only this branch is held: the central anti-knockback uses of
			// Arm's Length stay untouched, because being thrown off a platform is not a damage
			// question.
			&& !HoldMitigationForBarrier(false, true);

	// On another member a tankbuster is aimed at, after his own defence and the barrier on himself (concept 09, "Hilfe für das
	// Ziel eines Tankbusters"). The Balance: a tankbuster in a raid or trial almost never fails to break it, and the break
	// refunds the MP as Dark Arts. Oblation behind it, or where it cannot go: without usedUp it waits for both charges, the
	// last one is his own (A1636).
	private bool HelpForTankbusterTarget(out IAction? act)
	{
		act = null;
		return (BlackestNightOnTankbusterTarget && HelpTankbusterTarget(TheBlackestNightPvE, out act))
			|| (OblationOnTankbusterTarget && HelpTankbusterTarget(OblationPvE, out act));
	}

	public enum BlackestNightStrategy : byte
	{
		[Description("Whenever single-target defences open")]
		WheneverDefensesOpen,

		[Description("Tankbuster, or a big pull with no other mitigation running")]
		TankbusterOrHeavyPull,

		[Description("As above, plus below the health threshold")]
		TankbusterHeavyPullOrLowHealth,
	}

	protected override bool HasOwnArmsLengthPullRule => true;
}
