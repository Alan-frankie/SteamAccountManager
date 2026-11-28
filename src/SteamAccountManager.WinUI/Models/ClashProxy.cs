using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashProxy
{
	[JsonProperty("name")]
	public string Name { get; set; } = string.Empty;

	[JsonProperty("type")]
	public string Type { get; set; } = string.Empty;

	[JsonProperty("now")]
	public string Now { get; set; } = string.Empty;

	[JsonProperty("all")]
	public List<string>? All { get; set; }

	[JsonProperty("history")]
	public List<ClashDelayHistory>? History { get; set; }

	[JsonIgnore]
	public bool IsGroup
	{
		get
		{
			switch (Type)
			{
			case "Selector":
			case "URLTest":
			case "Fallback":
			case "LoadBalance":
			case "Relay":
				return true;
			default:
				return false;
			}
		}
	}

	[JsonIgnore]
	public bool IsRealProxy
	{
		get
		{
			if (!IsGroup)
			{
				string type = Type;
				if (!(type == "Direct") && !(type == "Reject"))
				{
					return !(type == "RejectDrop");
				}
				return false;
			}
			return false;
		}
	}

	[JsonIgnore]
	public int Delay => (History?.LastOrDefault()?.Delay).GetValueOrDefault();
}
