using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayAppInfo
{
	[JsonProperty("name")]
	public string Name { get; set; } = string.Empty;

	[JsonProperty("version")]
	public string Version { get; set; } = string.Empty;

	[JsonProperty("mock")]
	public bool Mock { get; set; }

	[JsonProperty("platform")]
	public string Platform { get; set; } = string.Empty;

	[JsonProperty("node")]
	public string Node { get; set; } = string.Empty;
}
