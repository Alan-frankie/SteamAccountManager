using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplaySession
{
	[JsonProperty("loggedIn")]
	public bool LoggedIn { get; set; }

	[JsonProperty("accountName")]
	public string? AccountName { get; set; }

	[JsonProperty("personaName")]
	public string? PersonaName { get; set; }

	[JsonProperty("steamID")]
	public string? SteamId { get; set; }

	[JsonProperty("refreshToken")]
	public string? RefreshToken { get; set; }

	[JsonProperty("savedAt")]
	public string? SavedAt { get; set; }
}
