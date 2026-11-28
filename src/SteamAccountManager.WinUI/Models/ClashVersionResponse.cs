using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashVersionResponse
{
	[JsonProperty("version")]
	public string Version { get; set; } = string.Empty;

	[JsonProperty("meta")]
	public bool Meta { get; set; }
}
