using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayWebSession
{
	[JsonProperty("steamID")]
	public string SteamId { get; set; } = string.Empty;

	[JsonProperty("cookies")]
	public List<string> Cookies { get; set; } = new List<string>();
}
