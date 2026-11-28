using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplaySettingsPatch
{
	[JsonProperty("demoDir", NullValueHandling = NullValueHandling.Ignore)]
	public string? DemoDir { get; set; }

	[JsonProperty("cs2Path", NullValueHandling = NullValueHandling.Ignore)]
	public string? Cs2Path { get; set; }

	[JsonProperty("steamPath", NullValueHandling = NullValueHandling.Ignore)]
	public string? SteamPath { get; set; }
}
