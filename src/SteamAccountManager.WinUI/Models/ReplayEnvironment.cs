using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayEnvironment
{
	[JsonProperty("platform")]
	public string Platform { get; set; } = string.Empty;

	[JsonProperty("arch")]
	public string Arch { get; set; } = string.Empty;

	[JsonProperty("node")]
	public string Node { get; set; } = string.Empty;

	[JsonProperty("cs2")]
	public ReplayCs2Environment Cs2 { get; set; } = new ReplayCs2Environment();

	[JsonProperty("steamPath")]
	public string? SteamPath { get; set; }

	[JsonProperty("cs2Running")]
	public bool Cs2Running { get; set; }
}
