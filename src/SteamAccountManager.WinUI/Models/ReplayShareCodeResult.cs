using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayShareCodeResult
{
	[JsonProperty("match")]
	public ReplayMatch? Match { get; set; }

	[JsonProperty("added")]
	public int Added { get; set; }

	[JsonProperty("stats")]
	public ReplayLibraryStats? Stats { get; set; }

	[JsonProperty("queued")]
	public ReplayTask? Queued { get; set; }
}
