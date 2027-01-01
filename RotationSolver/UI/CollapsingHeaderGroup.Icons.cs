namespace RotationSolver.UI;

internal partial class CollapsingHeaderGroup
{
	// The title as a question, not as a text: a text would be the one of the language at load, and the icon lost with a change.
	private readonly List<(Func<string> Title, FontAwesomeIcon Icon)> _icons = [];

	/// <summary>For a title that is the same in every language.</summary>
	public void SetHeaderIcon(string title, FontAwesomeIcon icon) => SetHeaderIcon(() => title, icon);

	/// <summary>
	/// Returns the icon registered for a header title in the language shown now; the default icon value when none is
	/// registered.
	/// </summary>
	private FontAwesomeIcon IconOf(string name)
	{
		foreach (var (title, icon) in _icons)
		{
			if (title() == name)
			{
				return icon;
			}
		}

		return default;
	}
}
