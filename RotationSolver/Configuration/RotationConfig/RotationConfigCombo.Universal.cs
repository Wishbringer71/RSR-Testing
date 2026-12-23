using RebornMaterial;

namespace RotationSolver.Configuration.RotationConfig;

internal partial class RotationConfigCombo
{
	private (int Version, string[] Names, M3Segment[] Segments)? _shown;

	/// <summary>
	/// The choices as the window shows them, in its language. <see cref="DisplayValues"/> stays English, because a stored
	/// value and a command are recognised by it (concept 18, "Rotationseinstellungen"). A rotation of another assembly
	/// shows its own texts.
	/// </summary>
	internal (string[] Names, M3Segment[] Segments) Shown
	{
		get
		{
			Loc.Refresh();
			if (_shown is not { } shown || shown.Version != Loc.Version)
			{
				var names = Property.PropertyType.Assembly == typeof(RotationConfigCombo).Assembly
					? Array.ConvertAll(EnumNames, name => ((Enum)Enum.Parse(Property.PropertyType, name)).GetDescription())
					: DisplayValues;
				_shown = shown = (Loc.Version, names, OffersSegments ? Array.ConvertAll(names, static label => new M3Segment(label)) : []);
			}

			return (shown.Names, shown.Segments);
		}
	}

	/// <summary>Few enough choices for a row of buttons, the number upstream allows for <see cref="IsSegmented"/>.</summary>
	internal bool OffersSegments => DisplayValues.Length is >= 2 and <= 3;

	/// <summary>
	/// The value the window shows and the parent check reads: the stored one while it names a choice, otherwise the
	/// default the rotation runs with (concept 03, "Ein gespeicherter Wert, den die Rotation nicht nehmen kann", A1071).
	/// </summary>
	internal string ShownValue => FindIndex(Value) >= 0 ? Value : AppliedValue ?? Value;
}
