using RotationSolver.Updaters;

namespace RotationSolver.Configuration.RotationConfig;

internal abstract partial class RotationConfigBase
{
	private readonly string _displayName;

	private protected PropertyInfo Property => _property;

	/// <summary>
	/// An option's text in the language of the window, <paramref name="part"/> naming the attribute's member. A rotation of
	/// another assembly shows its own text: one of the same class name would take a translation that is not its own
	/// (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache").
	/// </summary>
	internal static string Translated(PropertyInfo property, string english, string part)
		=> property.DeclaringType is { } owner && owner.Assembly == typeof(RotationConfigBase).Assembly
			? Loc.Get($"{Loc.TypeKey(owner)}.{property.Name}.{part}", english)
			: english;

	/// <summary>
	/// The key this rotation's settings are stored under for the player's job: the choice when it names this rotation,
	/// otherwise its full type name, which the window writes when it is chosen. What a player who never chose one stored
	/// under the empty choice is read as a former value (<see cref="FormerValue"/>, A1459). Settings were read
	/// and written under the choice alone, so a rotation running in place of a chosen one that could not be loaded took
	/// the chosen one's values for its settings of the same name (concept 03, "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	private string OwnChoiceKey()
	{
		var rotation = _rotation!;
		var type = rotation.GetType();
		var pvp = RunsInPvP(rotation);
		var choice = (pvp ? Service.Config.PvPRotationChoice : Service.Config.RotationChoice) ?? string.Empty;
		if (RotationUpdater.MatchesRotationName(type, choice))
		{
			return choice;
		}

		return type.FullName ?? type.Name;
	}

	/// <summary>
	/// True when the rotation is for PvP, or is for both and the player is in PvP; a rotation without the attribute
	/// counts as PvE.
	/// </summary>
	private static bool RunsInPvP(ICustomRotation rotation)
	{
		var combatType = rotation.GetAttributes()?.Type ?? CombatType.PvE;
		return combatType == CombatType.PvP || (combatType != CombatType.PvE && DataCenter.IsPvP);
	}

	/// <summary>The value under a name this rotation was stored by before; the empty choice is that of the job's
	/// own default rotation.</summary>
	private string? FormerValue()
	{
		var rotation = _rotation!;
		return Service.Config.FormerRotationConfiguration(rotation.GetType(),
			RotationUpdater.OwnsUnchosenValues(rotation, RunsInPvP(rotation) ? CombatType.PvP : CombatType.PvE), Name);
	}

	private static readonly HashSet<string> _unusableReported = [];

	/// <summary>
	/// The enum member <paramref name="value"/> names: by its member name, which the window stores, or by the text of its
	/// <see cref="DescriptionAttribute"/>, which it stored before (concept 03, "Ein gespeicherter Wert, den die Rotation
	/// nicht nehmen kann", A1071).
	/// </summary>
	internal static bool TryParseEnum(string value, Type type, out object? result)
	{
		if (Enum.IsDefined(type, value))
		{
			result = Enum.Parse(type, value);
			return true;
		}

		foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
		{
			if (field.GetCustomAttribute<DescriptionAttribute>()?.Description == value)
			{
				result = field.GetValue(null);
				return true;
			}
		}

		result = null;
		return false;
	}

	/// <summary>
	/// The value the rotation runs with, as the enum member name or number text the store also takes. Differs from
	/// <see cref="Value"/> when the stored value is one the rotation cannot take and its default applies.
	/// </summary>
	internal string? AppliedValue
	{
		get
		{
			object? owner = _rotation == null ? _dutyRotation : _rotation;
			return owner == null ? null : _property.GetValue(owner)?.ToString();
		}
	}

	/// <summary>
	/// Once per rotation and setting in a session: the stored value names no member of the setting's enum - a value
	/// written for another rotation before A1057, or a description upstream has since reworded - so the default applies.
	/// The stored value stays; a choice in the window replaces it.
	/// </summary>
	private void ReportUnusableStoredValue(string value)
	{
		object? owner = _rotation == null ? _dutyRotation : _rotation;
		var rotationName = owner?.GetType().FullName ?? string.Empty;
		lock (_unusableReported)
		{
			if (!_unusableReported.Add(rotationName + "/" + Name))
			{
				return;
			}
		}

		DefenseTrace.Line($"rotation option {Name} of {rotationName}: the stored value '{value}' names no choice of"
			+ $" {_property.PropertyType.Name}; '{DefaultValue}' applies");
	}
}
