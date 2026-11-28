using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayLoginAction
{
	[JsonProperty("type")]
	public string Type { get; set; } = string.Empty;

	[JsonProperty("label")]
	public string Label { get; set; } = string.Empty;

	[JsonProperty("detail")]
	public string? Detail { get; set; }
}
