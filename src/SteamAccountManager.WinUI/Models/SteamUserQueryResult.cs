namespace SteamAccountManager.WinUI.Models;

public sealed partial class SteamUserQueryResult
{
	public bool Success { get; init; }

	public string PersonaName { get; init; } = "-";

	public string Country { get; init; } = "-";

	public string Steam64Id { get; init; } = "-";

	public string Steam17Id { get; init; } = "-";

	public string PersonaState { get; init; } = "-";

	public string AvatarUrl { get; init; } = string.Empty;

	public string SteamLevel { get; init; } = "-";

	public string SteamEmail { get; init; } = "-";

	public string LastLoginTime { get; init; } = "-";

	public string Message { get; init; } = string.Empty;
}
