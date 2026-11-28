using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayLibraryStats
{
	[JsonProperty("total")]
	public int Total { get; set; }

	[JsonProperty("downloaded")]
	public int Downloaded { get; set; }

	[JsonProperty("missing")]
	public int Missing { get; set; }

	[JsonProperty("corrupted")]
	public int Corrupted { get; set; }

	[JsonProperty("bytes")]
	public long Bytes { get; set; }

	[JsonProperty("demoDir")]
	public string? DemoDir { get; set; }
}
