using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayMatchListResponse
{
	[JsonProperty("matches")]
	public List<ReplayMatch> Matches { get; set; } = new List<ReplayMatch>();

	[JsonProperty("stats")]
	public ReplayLibraryStats? Stats { get; set; }

	[JsonProperty("tasks")]
	public List<ReplayTask> Tasks { get; set; } = new List<ReplayTask>();
}
