using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>How a status on the player binds its facing (concept 03, "Blickrichtung halten vor einem Zwangsmarsch", A1007).</summary>
internal enum FacingBound : byte
{
	None,

	/// <summary>When it runs out, the player is moved, or an attack goes off from him, relative to the facing at that moment.</summary>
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

	// Statusblatt, English, 23.12.2026 (A1413), 17 rows: a throw or an attack along the facing at the end - "forcibly moved
	// forward" (Forward with Thee), "Will fly forward when" (Wingmark), "burst propulsively when" (Flesh Forward, Flesh
	// Back), "spray in the indicated direction when" (Directed Grotesquerie), "take control of body once" (Glossomorph,
	// Chelomorph), "in the direction of gaze when" (Eye of the Gorgon), "a forward burst of damage when" (Glowering Dark).
	private static readonly System.Text.RegularExpressions.Regex AlongFacing = new(
		@"forcibly moved (?:for|back|left|right)ward|will fly forward when|will burst propulsively when"
			+ @"|will spray in the indicated direction when|will take control of body once|in the direction of gaze when"
			+ @"|forward burst of damage when",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	private static readonly System.Text.RegularExpressions.Regex Marching = new(@"advancing in the ordered direction",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Statuses whose end reads the player's facing though their text does not say so, each by what BossModReborn reckons
	/// from the player's rotation: Lauda's Unseen Force and the third Buyer's Remorse throw forward, Oversampled Wave Cannon
	/// fires to one side, Spineshatter Dive and Elusive Jump land before and behind.
	/// </summary>
	internal static StatusID[] FacingThrowStatus { get; } =
	[
		StatusID.UnseenForce, StatusID.BuyersRemorse_4344, StatusID.OversampledWaveCannonLoading,
		StatusID.OversampledWaveCannonLoading_3453, StatusID.SpineshatterDiveTarget, StatusID.ElusiveJumpTarget,
	];

	/// <summary>
	/// Returns how a status binds the player's facing: Order for those of the fixed list FacingThrowStatus, whose text
	/// does not say so, otherwise by its English text; none when the sheet cannot be read. A failed read is not kept,
	/// so the next call reads again.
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

			var text = row.Description.ToString();
			return _facingBound[statusId] = MarchOrder.IsMatch(text) || AlongFacing.IsMatch(text) ? FacingBound.Order
				: Marching.IsMatch(text) ? FacingBound.March : FacingBound.None;
		}
		catch (Exception)
		{
			return FacingBound.None;
		}
	}
}
