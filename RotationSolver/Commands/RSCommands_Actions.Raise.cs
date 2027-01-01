using ECommons.GameHelpers;

namespace RotationSolver.Commands;

/// <summary>
/// Handles the plugin's chat commands and what they set off: switching state and special windows, changing settings,
/// queueing actions, pressing the next action, setting the target, and turning RSR on and off by itself.
/// </summary>
public static partial class RSCommands
{
	// The raise protection (Transcendent) ends with the first action begun - a cast at its start, an instant, an item
	// (measured in ten days of logs). It is spent on a heal, a defence or an HP potion that a heal or defence path
	// chose, when an announced hit on the player lands only after it ends or a member is about to die, and no
	// announced hit, marker or prediction can land while it lasts (concept 11, "Nach der eigenen Wiederbelebung",
	// A539). Raising someone else spends it too, on the last of these conditions alone: every second a second corpse lies
	// counts, and an unannounced hit in the rest of the window is rare (A1369). One trace line per window and verdict.
	/// <summary>
	/// Decides in combat whether an action may end the raise protection: a heal or defence chosen as such or an HP
	/// potion, when an announced hit on the player lands only after it or a member is about to die; a raise of another
	/// always; none while an announced hit, marker or prediction can land within it. Always false out of combat. Traces
	/// once per verdict.
	/// </summary>
	private static bool MaySpendRaiseProtection(IAction nextAction)
	{
		var raises = RaisesAnother(nextAction);
		if (!DataCenter.InCombat
			|| (!raises && nextAction is not HpPotionItem
				&& (nextAction is not IBaseAction action || !IBaseAction.ProtectiveChoices.Contains(action.ID))))
		{
			return false;
		}

		var remaining = RaiseProtection.Remaining;
		if (remaining > _raiseTraceRemaining)
		{
			_raiseKeptTraced = _raiseSpentTraced = false;
		}
		_raiseTraceRemaining = remaining;

		if (RaiseProtection.FirstWithin(remaining) is { } within)
		{
			if (!_raiseKeptTraced)
			{
				_raiseKeptTraced = true;
				DefenseTrace.Line($"raise protection kept for {nextAction.Name}: {within.Name} can land within it"
					+ $" ({within.LandsIn:F1} s, {remaining:F1} s left)");
			}
			return false;
		}

		string? reason = null;
		if (RaiseProtection.FirstAfter(remaining, Service.Config.BMRRaidwideMitWindow, Service.Config.BMRTankbusterMitWindow)
			is { } after)
		{
			reason = $"{after.Name} lands {after.LandsIn - remaining:F1} s after it";
		}
		else if (CriticalMemberName() is { } critical)
		{
			reason = $"{critical} is about to die";
		}
		else if (raises)
		{
			reason = "it raises someone else";
		}

		if (reason == null)
		{
			return false;
		}

		if (!_raiseSpentTraced)
		{
			_raiseSpentTraced = true;
			DefenseTrace.Line($"raise protection given up for {nextAction.Name}: {reason}, {remaining:F1} s left");
		}
		return true;
	}

	// A raise, the feather, or the Swiftcast pressed for a raise.
	private static bool RaisesAnother(IAction action)
	{
		return action is PhoenixDownItem
			|| (action is IBaseAction spell && (spell.Info.RaiseAction
				|| (spell.ID == (uint)ActionID.SwiftcastPvE && DataCenter.MergedStatus.HasFlag(AutoStatus.Raise))));
	}

	private static float _raiseTraceRemaining;
	private static bool _raiseKeptTraced;
	private static bool _raiseSpentTraced;

	// The player or a party member in the heal chain's critical class (concept 07).
	private static string? CriticalMemberName()
	{
		if (Player.Object is { } player && player.IsInCriticalClass())
		{
			return "you";
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null && !member.IsDead && member.IsInCriticalClass())
			{
				return member.Name.TextValue;
			}
		}

		return null;
	}
}
