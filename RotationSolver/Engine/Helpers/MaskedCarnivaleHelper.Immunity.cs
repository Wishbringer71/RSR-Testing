namespace RotationSolver.Engine.Helpers;

/// <summary>A control effect the Masked Carnivale briefing lists per enemy (the sheet <c>AOZContentBriefingBNpc</c>).</summary>
public enum CarnivaleControl : byte
{
	/// <summary>Slow.</summary>
	Slow,

	/// <summary>Petrification.</summary>
	Petrification,

	/// <summary>Paralysis.</summary>
	Paralysis,

	/// <summary>Interruption of a cast.</summary>
	Interruption,

	/// <summary>Blind.</summary>
	Blind,

	/// <summary>Stun.</summary>
	Stun,

	/// <summary>Sleep.</summary>
	Sleep,

	/// <summary>Bind.</summary>
	Bind,

	/// <summary>Heavy.</summary>
	Heavy,

	/// <summary>Flat damage or instant death (Missile, Tail Screw, Level 5 Death, Doom).</summary>
	FlatOrDeath,
}

public static partial class MaskedCarnivaleHelper
{
	/// <summary>
	/// Whether the briefing lists the enemy as immune to the effect. The sheet's ten fields are named "...Vuln" (EXDSchema)
	/// but are set where the enemy is immune (concept 22, "Die Kontrollfelder bedeuten Immunität", A762): the stage guides
	/// interrupt 17 of 18 bosses whose Interruption field is clear, and of the Forefather, whose field is set, they write
	/// "Burst cannot be interrupted"; Auric's guide names 19 enemies for death, Heavy and Sleep, all matching this reading,
	/// none the literal one. Until A762 RSR read them literally, and its ten Carnivale blocks held back exactly the
	/// enemies an effect works on. False for an enemy the sheet does not list - an add such as the Shabti of stage 15.
	/// </summary>
	public static bool IsImmuneTo(IBattleChara? target, CarnivaleControl control)
	{
		return target != null && MobDataByNameId.TryGetValue(target.NameId, out var data) && ImmuneFlag(data, control);
	}

	/// <summary>
	/// <see cref="IsImmuneTo(IBattleChara?, CarnivaleControl)"/> for an enemy known only by its name row, as the briefing
	/// lists it.
	/// </summary>
	public static bool IsImmuneTo(uint nameId, CarnivaleControl control)
	{
		return MobDataByNameId.TryGetValue(nameId, out var data) && ImmuneFlag(data, control);
	}

	/// <summary>
	/// The field of the briefing that says whether a fixed or lethal spell works on an enemy: for Ultravibration, which kills
	/// the frozen, Petrification - Kreios and the manticores are listed as immune to death and die to it all the same -, for
	/// every other one fixed damage and death (concept 22, "Kontrollketten im Satz", A1752).
	/// </summary>
	internal static CarnivaleControl LethalControlOf(uint actionId)
	{
		return actionId == (uint)ActionID.UltravibrationPvE ? CarnivaleControl.Petrification : CarnivaleControl.FlatOrDeath;
	}

	/// <summary>
	/// Whether a spell that lives on the effect is lost on the enemy: in the Masked Carnivale the briefing lists it as immune
	/// (concept 22, "Kontrollketten im Satz", A1514).
	/// </summary>
	public static bool LostOn(IBattleChara? target, CarnivaleControl control)
	{
		return DataCenter.IsInMaskedCarnivale && IsImmuneTo(target, control);
	}

	// Kinds immune to an interrupt's element or attack type that it hit during an interruptible cast without stopping it.
	private static readonly HashSet<uint> _interruptFails = [];

	// The game reports a stopped cast as effect 76, which ECommons' list of effects gives as 75: Interject and Head Graze
	// carried it on 68 casting enemies, and one cast came through after it (27 recordings, 23.12.2026).
	private const byte InterruptEffect = 76;

	/// <summary>
	/// Whether the action is worth its press on an enemy immune to its element or attack type (concept 22, "Was die
	/// Immunitätssperre nicht sperrt", A1353): that immunity is about damage, and the sheet lists effects apart. An
	/// interrupt while the game reports the running cast interruptible, or an action whose text states no damage.
	/// </summary>
	private static bool ServesAnEffect(IBattleChara target, IBaseAction action)
	{
		return !ActionTooltip.StatesDamage(action.ID)
			|| (ActionTooltip.InterruptsTarget(action.ID) && target.IsCasting && target.IsCastInterruptible
				&& !_interruptFails.Contains(target.NameId));
	}

	/// <summary>
	/// An own action hit <paramref name="target"/>. An interrupt on an enemy immune to its damage shows here whether it
	/// stops a cast all the same; where it does not, the immunity block holds it back from that kind for the session.
	/// </summary>
	internal static void NoteInterrupt(IBattleChara target, Lumina.Excel.Sheets.Action action, IReadOnlyList<byte> effects)
	{
		if (!ActionTooltip.InterruptsTarget(action.RowId) || ResistanceTo(target.NameId, action) != MobResistance.Immune)
		{
			return;
		}

		foreach (var effect in effects)
		{
			if (effect == InterruptEffect)
			{
				DefenseTrace.Line($"interrupt on an immune enemy: action {action.RowId} stopped the cast of {target.Name.TextValue} (name {target.NameId})");
				return;
			}
		}

		if (target.IsCasting && target.IsCastInterruptible && _interruptFails.Add(target.NameId))
		{
			DefenseTrace.Line($"interrupt on an immune enemy: action {action.RowId} did nothing to the cast of {target.Name.TextValue} (name {target.NameId})"
				+ " - held back from this kind from now on");
		}
	}

	// Listed by the briefing and not immune: what the IsVulnerableTo... methods have meant to answer.
	private static bool IsListedAndNotImmune(IBattleChara? target, CarnivaleControl control)
	{
		return target != null && MobDataByNameId.TryGetValue(target.NameId, out var data) && !ImmuneFlag(data, control);
	}

	/// <summary>
	/// Returns the briefing field for this control effect; true means the enemy is immune to it, although the fields
	/// are named "...Vuln". False for an unknown effect.
	/// </summary>
	private static bool ImmuneFlag(MobData data, CarnivaleControl control)
	{
		return control switch
		{
			CarnivaleControl.Slow => data.SlowVuln,
			CarnivaleControl.Petrification => data.PetrificationVuln,
			CarnivaleControl.Paralysis => data.ParalysisVuln,
			CarnivaleControl.Interruption => data.InterruptionVuln,
			CarnivaleControl.Blind => data.BlindVuln,
			CarnivaleControl.Stun => data.StunVuln,
			CarnivaleControl.Sleep => data.SleepVuln,
			CarnivaleControl.Bind => data.BindVuln,
			CarnivaleControl.Heavy => data.HeavyVuln,
			CarnivaleControl.FlatOrDeath => data.FlatOrDeathVuln,
			_ => false,
		};
	}
}
