using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayConfigInfo
{
	[JsonProperty("configDir")]
	public string ConfigDir { get; set; } = string.Empty;

	[JsonProperty("configPath")]
	public string ConfigPath { get; set; } = string.Empty;

	[JsonProperty("demoDir")]
	public string DemoDir { get; set; } = string.Empty;

	[JsonProperty("cs2Path")]
	public string? Cs2Path { get; set; }

	[JsonProperty("steamPath")]
	public string? SteamPath { get; set; }

	[JsonProperty("port")]
	public int Port { get; set; }
}
