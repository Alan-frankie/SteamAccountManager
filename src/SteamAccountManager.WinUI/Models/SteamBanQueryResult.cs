namespace SteamAccountManager.WinUI.Models;

public sealed partial class SteamBanQueryResult
{
	public bool Success { get; init; }

	public bool VacSucceeded { get; init; }

	public bool CooldownSucceeded { get; init; }

	public string VacStatus { get; init; } = "-";

	public string CooldownStatus { get; init; } = "-";

	public string Message { get; init; } = string.Empty;
}
