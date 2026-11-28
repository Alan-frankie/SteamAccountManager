using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashDelayResponse
{
	[JsonProperty("delay")]
	public int Delay { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; } = string.Empty;
}
