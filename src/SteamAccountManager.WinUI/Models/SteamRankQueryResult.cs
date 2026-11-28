namespace SteamAccountManager.WinUI.Models;

public sealed partial class SteamRankQueryResult
{
	public bool Success { get; init; }

	public int? Rank { get; init; }

	public string Experience { get; init; } = "-";

	public string LastLoginTime { get; init; } = "-";

	public string GcpdIp { get; init; } = "-";

	public string ServiceMedal { get; init; } = "-";

	public string AntiAddiction { get; init; } = "-";

	public string Message { get; init; } = string.Empty;
}
