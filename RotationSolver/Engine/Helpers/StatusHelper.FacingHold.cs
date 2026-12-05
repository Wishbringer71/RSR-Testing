using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>How a status on the player binds its facing (concept 13, "Blickrichtung halten vor einem Zwangsmarsch", A1007).</summary>
internal enum FacingBound : byte
{
	None,

	/// <summary>When it runs out, the player is moved relative to the facing at that moment: a march order, Lauda's throw.</summary>
	Order,

	/// <summary>The player marches in the ordered direction now.</summary>
	March,
}

public static partial class StatusHelper
{
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, FacingBound> _facingBound = new();

	// Statusblatt, English, 05.12.2026: "Have received the order to advance / retreat / move left / move right. Order will be
	// executed when status fades" (or "expires"), 34 rows; "Advancing in the ordered direction." (Forced March), 5 rows.
	private static readonly System.Text.RegularExpressions.Regex MarchOrder = new(@"order will be executed when (?:this )?status (?:fades|expires)",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	private static readonly System.Text.RegularExpressions.Regex Marching = new(@"advancing in the ordered direction",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Statuses whose expiry throws the player along the facing at that moment, though their text does not say so: Lauda's
	/// Unseen Force on the second Master's Board (BossModReborn 30dea8fa2, <c>LaudaTheSpellcleaver.UnseenForce</c>, a forward
	/// knockback from the player's rotation).
	/// </summary>
	internal static StatusID[] FacingThrowStatus { get; } = [StatusID.UnseenForce];

	/// <summary>
	/// How <paramref name="statusId"/> binds the player's facing, by its English text; none when the sheet cannot be read. A
	/// failed read is not kept, so the next call reads again (A1001, the same for death counters).
	/// </summary>
	internal static FacingBound FacingBoundOf(uint statusId)
	{
		if (_facingBound.TryGetValue(statusId, out var known))
		{
			return known;
		}

		foreach (var id in FacingThrowStatus)
		{
			if ((uint)id == statusId)
			{
				return _facingBound[statusId] = FacingBound.Order;
			}
		}

		try
		{
			var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
			if (sheet == null)
			{
				return FacingBound.None;
			}

			if (!sheet.TryGetRow(statusId, out var row))
			{
				return _facingBound[statusId] = FacingBound.None;
			}

			var text = row.Description.ExtractText();
			return _facingBound[statusId] = MarchOrder.IsMatch(text) ? FacingBound.Order
				: Marching.IsMatch(text) ? FacingBound.March : FacingBound.None;
		}
		catch (Exception)
		{
			return FacingBound.None;
		}
	}
}
