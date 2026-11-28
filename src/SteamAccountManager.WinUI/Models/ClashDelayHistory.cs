using System;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashDelayHistory
{
	[JsonProperty("time")]
	public DateTimeOffset? Time { get; set; }

	[JsonProperty("delay")]
	public int Delay { get; set; }
}
