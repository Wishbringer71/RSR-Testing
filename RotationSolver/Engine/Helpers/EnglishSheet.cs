using Dalamud.Game;
using ECommons.DalamudServices;
using Lumina.Excel;
using Lumina.Excel.Exceptions;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The client's English sheets and their rows, whatever language the client shows (concept 24).
/// </summary>
internal static class EnglishSheet
{
	private static volatile bool _missing;

	/// <summary>
	/// Whether the sheet could be read; <paramref name="row"/> is null when it has no such row. A failed read is one of the
	/// moment and nothing to keep. A client without English sheets is found out once, so its readers do not throw each frame.
	/// </summary>
	internal static bool TryRow<TRow>(uint id, out TRow? row) where TRow : struct, IExcelRow<TRow>
	{
		row = null;
		try
		{
			if (!TrySheet<TRow>(out var sheet))
			{
				return false;
			}

			row = sheet.GetRowOrDefault(id);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>Whether the whole English sheet can be read, for a table made from all its rows.</summary>
	internal static bool TrySheet<TRow>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ExcelSheet<TRow>? sheet) where TRow : struct, IExcelRow<TRow>
	{
		sheet = null;
		if (_missing)
		{
			return false;
		}

		try
		{
			sheet = Svc.Data.GetExcelSheet<TRow>(ClientLanguage.English);
			return sheet != null;
		}
		catch (UnsupportedLanguageException)
		{
			_missing = true;
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
