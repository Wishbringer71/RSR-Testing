namespace RotationSolver.UI;

public partial class MainWindow
{
	// One place in five thanks a supporter: often enough to be seen, and four tips stand between two of them.
	private const int ThanksEvery = 5;

	/// <summary>
	/// Returns how many usage hints the tip banner has shown before this place, with every fifth place, 0 included,
	/// thanking a supporter: the number of the hint a place between them shows.
	/// </summary>
	private static int HintsBefore(int index) => index - ((index + ThanksEvery - 1) / ThanksEvery);
}
