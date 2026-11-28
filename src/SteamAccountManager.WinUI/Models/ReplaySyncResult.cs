using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplaySyncResult
{
	[JsonProperty("matches")]
	public List<ReplayMatch> Matches { get; set; } = new List<ReplayMatch>();

	[JsonProperty("added")]
	public int Added { get; set; }

	[JsonProperty("updated")]
	public int Updated { get; set; }

	[JsonProperty("stats")]
	public ReplayLibraryStats? Stats { get; set; }

	[JsonProperty("queued")]
	public List<ReplayTask> Queued { get; set; } = new List<ReplayTask>();
}
