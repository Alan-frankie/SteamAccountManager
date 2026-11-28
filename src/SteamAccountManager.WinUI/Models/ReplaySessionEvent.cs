using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplaySessionEvent
{
	[JsonProperty("session")]
	public ReplaySession? Session { get; set; }
}
