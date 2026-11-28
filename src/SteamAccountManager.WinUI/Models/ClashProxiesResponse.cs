using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashProxiesResponse
{
	[JsonProperty("proxies")]
	public Dictionary<string, ClashProxy> Proxies { get; set; } = new Dictionary<string, ClashProxy>(StringComparer.Ordinal);
}
